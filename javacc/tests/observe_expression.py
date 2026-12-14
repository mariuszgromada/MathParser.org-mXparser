"""Prepare an isolated native test tree that checks syntax after numeric ExpressionTest calls."""
import argparse
from pathlib import Path
import re
import shutil


FILES = {
    "java": ("java", "test/org/mariuszgromada/math/mxparser/test/ExpressionTest.java"),
    "c-sharp": ("cs", "tests-and-release/5-Unit-Tests-Core/ExpressionTest.cs"),
}
TESTS = Path(__file__).resolve().parent


def observe_cpp(source, destination):
    test = Path("tests/ExpressionTest.cpp")
    original = (source / test).read_text(encoding="utf-8-sig")
    cases = re.split(r'(?m)(^TEST_CASE\("([^"]+)"[^\n]*\n)', original)
    expression = r'new_Expression\((?:[^()"\n]|"[^"\n]*")*\)'
    receiver = re.compile(r'(\(' + expression + r'\)|' + expression + r'|\b\w+)->calculate\(')
    count = 0
    observed = [cases[0]]
    for header, name, body in zip(cases[1::3], cases[2::3], cases[3::3]):
        rewritten, calls = receiver.subn(lambda m: f'R3Observation({m[1]}, "{name}").calculate(', body)
        observed.extend((header, rewritten))
        count += calls
    rewritten = "".join(observed)
    if rewritten.count("->calculate(") != 0:
        raise RuntimeError(f"One or more calculate calls in {test} were not instrumented")
    marker = "static void checkRegressionResult"
    hook = (TESTS / "cpp/ExpressionObservation.cpp.in").read_text(encoding="utf-8").rstrip()
    output = destination / test
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(rewritten.replace(marker, hook + "\n\n" + marker, 1), encoding="utf-8")
    print(f"{count} observed call sites in {output}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("language", choices=(*FILES, "cpp"))
    parser.add_argument("native_source", type=Path)
    parser.add_argument("isolated_copy", type=Path)
    args = parser.parse_args()
    source = args.native_source.resolve()
    destination = args.isolated_copy.resolve()
    if destination.is_relative_to(source):
        raise RuntimeError("The test copy must be outside the native source tree")
    if args.language == "cpp":
        observe_cpp(source, destination)
        return
    extension, test = FILES[args.language]
    expression = Path(f"src/org/mariuszgromada/math/mxparser/Expression.{extension}")
    marker = "public double calculate(CalcStepsRegister calcStepsRegister) {"
    original = (source / expression).read_text(encoding="utf-8-sig")
    if original.count(marker) != 1:
        raise RuntimeError(f"Could not identify the calculate overload in {expression}")
    offset = original.index(marker)
    indent = original[original.rfind("\n", 0, offset) + 1:offset]
    hook = (TESTS / args.language / f"ExpressionObservation.{extension}.in").read_text(encoding="utf-8").rstrip()
    shutil.copytree(source, destination, ignore=shutil.ignore_patterns("bin", "obj", "target", "TestResults", ".vs"))
    (destination / expression).write_text(original.replace(marker, hook + "\n\n" + indent + marker), encoding="utf-8")
    tests = (source / test).read_text(encoding="utf-8-sig")
    (destination / test).write_text(tests.replace(".calculate(", ".r3ObservedCalculate("), encoding="utf-8")
    print(f"{tests.count('.calculate(')} observed call sites in {destination / test}")


if __name__ == "__main__":
    main()
