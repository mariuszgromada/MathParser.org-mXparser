"""Verify the mXparser grammar, templates, and R3 fixtures."""
import argparse
import base64
from concurrent.futures import ThreadPoolExecutor
from functools import partial
import hashlib
import os
from pathlib import Path
import shutil
import sys
import tempfile

ROOT = Path(__file__).resolve().parent
TESTS = ROOT / "tests"
GRAMMAR = ROOT / "SyntaxChecker.jj"
TEMPLATES = ROOT / "templates"
GENERATOR = Path(os.environ["JAVACC_GENERATOR"]).resolve() if "JAVACC_GENERATOR" in os.environ else None
if GENERATOR is None or not (GENERATOR / "run.py").is_file():
    raise SystemExit("Set JAVACC_GENERATOR to the javacc-mxparser checkout")
sys.path[:0] = [str(GENERATOR), str(GENERATOR / "tests")]

import micro
from run import BACKENDS, build_generator, compare, generate, generate_args, run
from support import (check_unsupported, compile_cpp, compile_java, compile_rust, csharp_compiler,
                     prepare_microcases, reference, units, verify_reference_jars)


def corpus():
    fixtures = TESTS / "fixtures"
    original = [base64.b64decode(row, validate=True).decode("utf-8")
                for row in (fixtures / "inputs.b64").read_bytes().splitlines()]
    expressions = [row.split("\t") for row in
                   (fixtures / "ExpressionTest.tsv").read_text(encoding="utf-8").splitlines()[1:]]
    if len(original) != 5002 or len(expressions) != 1546 or len({r[0] for r in expressions}) != 1469:
        raise RuntimeError("Incomplete R3 corpus")
    unique = list(dict.fromkeys(original + [row[3] for row in expressions]))
    if len(unique) != 6463:
        raise RuntimeError(f"Expected 6463 corpus inputs, found {len(unique)}")
    # Standalone UTF-16 inputs cannot be represented as UTF-8.
    cases = unique + ["\ud835", "\udc65", "\ud835x\udc65"]
    stdin = "".join(" ".join(map(str, units(text))) + "\n" for text in cases).encode("ascii")
    return cases, expressions, stdin


def check_reference(work, cases, expressions, stdin):
    with ThreadPoolExecutor(max_workers=2) as pool:
        default = pool.submit(reference, work, GRAMMAR, stdin, nfa=False)
        no_dfa = pool.submit(reference, work, GRAMMAR, stdin, nfa=True)
        expected, images = default.result()
        nfa_expected, nfa_images = no_dfa.result()
    compare(expected, nfa_expected, "Java default vs NO_DFA")
    compare(images, nfa_images, "Java token images")
    lines = expected.splitlines()
    if len(lines) != len(cases) or len(images.splitlines()) != 133:
        raise RuntimeError("Missing Java result or token image")
    by_input = dict(zip(cases, lines))
    for name, raw, fix, text, status in expressions:
        # The application rejects empty input before reaching the grammar.
        if (bool(text) and by_input[text].endswith(b";OK")) != (status == "true"):
            raise RuntimeError(f"ExpressionTest {name}: {raw!r}, fix={fix}, expected {status}")
    corpus_result = b"\n".join(lines[:6463])
    tokens = corpus_result.count(b";")
    accepted = sum(row.endswith(b";OK") for row in lines[:6463])
    print(f"Java 8.1.0 default = NO_DFA: 6463 expressions ({accepted} OK), {tokens} tokens with EOF, "
          "3 extra UTF-16 cases, 133 token images", flush=True)
    legacy_images = (TESTS / "fixtures/token-images.txt").read_bytes()
    if len(legacy_images.splitlines()) != 133:
        raise RuntimeError("Missing mXparser token images")
    return expected, legacy_images


def generate_rust(jar, out, *, template=TEMPLATES / "rust/parser.rs.in"):
    return run(generate_args(jar, "Rust", GRAMMAR, out, template=template))


def verify_port(micro, jar, work, module, expected, images, stdin, language):
    backend, filename = BACKENDS[language]
    source_template = TEMPLATES / language / (filename + ".in")
    name = {"java": "Java", "c-sharp": "C#", "cpp": "C++"}[language]
    if language == "java":
        declaration = b"public final class"
        compile_checker = partial(compile_java, checker=TESTS / "java/Check.java",
                                  main="org.mariuszgromada.math.mxparser.syntaxchecker.Check")
    elif language == "cpp":
        declaration = b"class SyntaxChecker"
        compile_checker = partial(compile_cpp, checker=TESTS / "cpp/Check.cpp")
    else:
        declaration = b"public sealed class"
        compile_program = csharp_compiler()

        def compile_checker(target):
            return compile_program(target, "Check", [target / filename, TESTS / "c-sharp/Check.cs"])
    folder = work / language
    run(generate_args(jar, backend, GRAMMAR, folder, template=source_template))
    compare(module, (folder / filename).read_bytes(), f"deterministic {name} validator")
    template = work / source_template.name
    marker = b"// integration header\n" + declaration
    template.write_bytes(source_template.read_bytes().replace(declaration, marker, 1))
    run(generate_args(jar, backend, GRAMMAR, folder, template=template))
    compare(module.replace(declaration, marker, 1), (folder / filename).read_bytes(), f"{name} template integration")
    print(f"{name} {filename} SHA-256 {hashlib.sha256(module).hexdigest()}", flush=True)
    check = compile_checker(folder)
    compare(expected, run(check, stdin), f"{backend} vs JavaCC parser and lexer")
    compare(images, run([*check, "--images"]), f"all 133 {name} token images vs mXparser")
    run([*check, "--edges"], timeout=20)
    print(f"Generation checks: {check_unsupported(micro, jar, work, language)} unsupported cases rejected", flush=True)
    small = prepare_microcases(micro, jar, work, language, compile_checker, source_template)
    comparisons = sum(count for group, _, count in small if group != "eof")
    guards = sum(count for group, _, count in small if group == "eof")
    stack = "platform stack" if language == "cpp" else "1 MiB stack"
    print(f"{name}: {len(stdin.splitlines())} inputs, {stack}, {comparisons} microcases and {guards} EOF checks", flush=True)
    print(f"PASS | R3 | {name}", flush=True)


def verify_rust(micro, jar, work, module, expected, images, stdin, rust_compilers):
    rust = work / "rust"
    template = work / "parser.rs.in"
    template.write_bytes(b"// integration header\r\n  /* GENERATED_PARSER */\r\nconst _: u8 = 0;\r\n")
    generate_rust(jar, rust)
    compare(module, (rust / "parser.rs").read_bytes(), "deterministic module")
    generate_rust(jar, rust, template=template)
    compare(b"// integration header\n" + module + b"const _: u8 = 0;\n",
            (rust / "parser.rs").read_bytes(), "template integration")
    print("Rust parser.rs SHA-256 " + hashlib.sha256(module).hexdigest(), flush=True)
    for driver in ("check", "edges"):
        shutil.copyfile(TESTS / (driver + ".rs"), rust / (driver + ".rs"))
    print(f"Generation checks: {check_unsupported(micro, jar, work)} unsupported cases rejected", flush=True)
    small = prepare_microcases(micro, jar, work)
    comparisons = sum(count for group, _, count in small if group != "eof")
    guards = sum(count for group, _, count in small if group == "eof")
    print("Small grammars generated and Java lookahead reference checked", flush=True)
    for rustc in rust_compilers:
        version = run([rustc, "-vV"]).decode("utf-8")
        host = next(line for line in version.splitlines() if line.startswith("host: "))
        for flags in ([], ["-O"]):
            check = compile_rust(rustc, rust, "check", flags)
            compare(expected, run([check], stdin, timeout=60), "Rust vs Java parser and lexer")
            compare(images, run([check, "--images"]), "all 133 Rust token images vs mXparser")
            edges = compile_rust(rustc, rust, "edges", flags)
            run([edges], timeout=20)
            def check_small(folder):
                exe = compile_rust(rustc, folder, "main", flags)
                run([exe], timeout=15)
            with ThreadPoolExecutor(max_workers=4) as pool:
                list(pool.map(check_small, [folder for _, folder, _ in small]))
            profile = "optimized" if flags else "debug"
            print(f"{version.splitlines()[0]} ({host}) {profile}: 6466 inputs, UTF-8/UTF-16, "
                  f"1 MiB stack, {comparisons} microcases and {guards} EOF checks", flush=True)
    print("PASS | R3", flush=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--reference-only", action="store_true")
    parser.add_argument("--language", choices=[*BACKENDS, "all"], default="rust")
    parser.add_argument("--build-dir", type=Path, default=ROOT.parent / "out/javacc-r3-verify")
    parser.add_argument("--rustc", action="append", help="repeat to verify multiple compiler versions")
    args = parser.parse_args()
    verify_reference_jars()
    build = args.build_dir.resolve()
    build.mkdir(parents=True, exist_ok=True)
    languages = tuple(BACKENDS) if args.language == "all" else (args.language,)
    print("R3 | Independent JavaCC 8.1.0 reference", flush=True)
    with tempfile.TemporaryDirectory(dir=build) as directory:
        work = Path(directory)
        cases, expressions, stdin = corpus()
        expected, images = check_reference(work, cases, expressions, stdin)
        if args.reference_only:
            return
        jar = build_generator(build)
        generate(jar, GRAMMAR, build, languages, TEMPLATES)
        for language in languages:
            folder = work / (language + "-checks")
            folder.mkdir()
            module = (build / BACKENDS[language][1]).read_bytes()
            if language == "rust":
                verify_rust(micro, jar, folder, module, expected, images, stdin, args.rustc or ["rustc"])
            else:
                verify_port(micro, jar, folder, module, expected, images, stdin, language)


if __name__ == "__main__":
    main()
