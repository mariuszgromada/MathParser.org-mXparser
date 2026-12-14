"""Compare two compiled mXparser C# builds through the public Expression API."""
import argparse
import base64
from pathlib import Path
import re
import shutil
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[2]))
from verify import TESTS
from support import csharp_compiler
from run import run

sys.path.insert(0, str(TESTS))
from application_cases import application_cases


def decode_result(row):
    values = row.split(b"\t")
    return [(values[i].decode(), base64.b64decode(values[i + 1]).decode("utf-16-le", errors="surrogatepass"))
            for i in range(0, len(values), 2)]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("baseline", type=Path)
    parser.add_argument("candidate", type=Path)
    parser.add_argument("evidence", type=Path)
    parser.add_argument("--timing", action="store_true")
    args = parser.parse_args()
    builds = (args.baseline.resolve(), args.candidate.resolve())
    evidence = args.evidence.resolve()
    compile_program = csharp_compiler()
    sources = TESTS / "c-sharp"
    drivers = ("ApplicationTiming",) if args.timing else ("ApplicationCheck", "DependencyCheck")
    folders = [evidence / label for label in ("baseline", "candidate")]
    folders[0].mkdir(parents=True, exist_ok=True)
    folders[1].mkdir(parents=True, exist_ok=True)
    commands = {}
    for driver in drivers:
        files = [sources / (driver + ".cs")]
        if driver == "DependencyCheck":
            files.append(sources / "ApplicationCheck.cs")
        command = compile_program(folders[0], driver, files, extra_references=[builds[0]], entry=driver)
        assembly = command[-1]
        for path in (assembly, assembly.with_suffix(".runtimeconfig.json")):
            shutil.copyfile(path, folders[1] / path.name)
        commands[driver] = (command, [*command[:-1], folders[1] / assembly.name])
    for path, folder in zip(builds, folders):
        shutil.copyfile(path, folder / path.name)

    if args.timing:
        expected = None
        for index in (0, 1, 1, 0):
            print(("baseline", "candidate")[index], flush=True)
            report = run(commands["ApplicationTiming"][index], timeout=180).decode("utf-8").strip()
            print(report, flush=True)
            results = [line.rsplit(", result ", 1)[1] for line in report.splitlines()]
            if expected is not None and results != expected:
                raise RuntimeError(f"Different benchmark results: {expected} and {results}")
            expected = results
        command = compile_program(folders[1], "Timing", [sources / "Timing.cs"], extra_references=[builds[1]])
        print(run(command, timeout=180).decode("utf-8").strip(), flush=True)
        return

    items, expressions = application_cases()
    extra = ("\ufeff1+2", "\ufeff2+3)", "\ufeff", "\ufeff\ufeff1+2", "\ud835", "\udc65", "\ud835x\udc65",
             "\ufeff\ud835", "1+\ud835", "(\r\n\t1", "1\t\r\n)")
    items.extend((text, fix) for text in extra for fix in ("false", "true"))
    data = b"".join((b"1" if fix == "true" else b"0") + b"\t"
                    + base64.b64encode(text.encode("utf-16-le", errors="surrogatepass")) + b"\n"
                    for text, fix in items)
    for language in ("en", "pl"):
        expected, actual = [run([*command, language], data, timeout=180) for command in commands["ApplicationCheck"]]
        for label, rows in zip(("baseline", "candidate"), (expected, actual)):
            (evidence / f"application-{language}-{label}.tsv").write_bytes(rows)
        changed = compare(language, expected, actual, items)
        by_input = dict(zip(items, actual.splitlines()))
        for name, text, fix, _, status in expressions:
            if by_input[text, fix].split(b"\t", 1)[0].decode("ascii") != status:
                raise RuntimeError(f"ExpressionTest {name}: {text!r}, fix={fix}, expected {status}")
        print(f"{language}: {len(items)} inputs, identical statuses and diagnostic context; "
              f"{changed} legacy expectation lists replaced under R3; "
              f"{len(expressions)} ExpressionTest admissibility checks", flush=True)
        dependencies = [run([*command, language], timeout=30) for command in commands["DependencyCheck"]]
        for label, rows in zip(("baseline", "candidate"), dependencies):
            (evidence / f"dependencies-{language}-{label}.tsv").write_bytes(rows)
        first = dependencies[0].splitlines()
        if len(first) != 14:
            raise RuntimeError(f"{language}: expected 14 dependency scenarios, got {len(first)}")
        names = [row.partition(b"\t")[0] for row in first]
        changed = compare(language, *dependencies, names, labelled=True)
        print(f"{language}: 14 dependency scenarios, identical statuses and diagnostic context; "
              f"{changed} legacy expectation lists replaced under R3", flush=True)


def compare(language, expected, actual, cases, labelled=False):
    old_rows, new_rows = expected.splitlines(), actual.splitlines()
    if len(old_rows) != len(cases) or len(new_rows) != len(cases):
        raise RuntimeError(f"{language}: expected {len(cases)} app rows, saw {len(old_rows)} and {len(new_rows)}")
    one, many = (("Was expecting", "Was expecting one of") if language == "en"
                 else ("Oczekiwano", "Oczekiwano jednego z"))
    legacy = re.compile(r" " + re.escape(many) + r": (?P<newline>\r?\n)    "
                        + r"(?P<first>[^\r\n]+)(?:\r?\n    [^\r\n]+)+")
    changed = 0
    for case, old, new in zip(cases, old_rows, new_rows):
        if old == new:
            continue
        if labelled:
            old, new = old.partition(b"\t")[2], new.partition(b"\t")[2]
        old_fields, new_fields = decode_result(old), decode_result(new)
        if len(old_fields) == len(new_fields) == 4 and all(
                a_status == b_status and matches_r3(a, b, legacy, one)
                for (a_status, a), (b_status, b) in zip(old_fields, new_fields)):
            changed += 1
            continue
        raise RuntimeError(f"{language}: input {case!r}\nbaseline {old_fields!r}\ncandidate {new_fields!r}")
    return changed


def matches_r3(old, new, legacy, heading):
    """Keep the original message around each obsolete speculative list."""
    cursor = 0
    blocks = []
    for block in legacy.finditer(old):
        blocks.append(re.escape(old[cursor:block.start()]))
        first = f" {heading}: {block['newline']}    {block['first']}"
        blocks.append(f"(?:{re.escape(first)})?")
        cursor = block.end()
    blocks.append(re.escape(old[cursor:]))
    return re.fullmatch("".join(blocks), new) is not None


if __name__ == "__main__":
    main()
