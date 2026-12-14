"""Compare two compiled mXparser Java trees through the public Expression API."""
import argparse
import base64
import os
from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[2]))
from verify import TESTS
from run import JAVAC, JVM, run

sys.path.insert(0, str(TESTS))
from application_cases import application_cases


def decode_result(row):
    values = row.split(b"\t")
    return [(values[i].decode(), base64.b64decode(values[i + 1]).decode("utf-8"))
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
    evidence.mkdir(parents=True, exist_ok=True)
    sources = TESTS / "java"
    run([*JAVAC, "--release", "8", "-cp", builds[0], "-d", evidence,
         sources / "ApplicationCheck.java", sources / "ApplicationTiming.java", sources / "DependencyCheck.java"])

    def command(classes, driver):
        return [*JVM, "-cp", os.pathsep.join(map(str, (evidence, classes))), driver]

    if args.timing:
        expected = None
        for index in (0, 1, 1, 0):
            print(("baseline", "candidate")[index], flush=True)
            report = run(command(builds[index], "ApplicationTiming"), timeout=180).decode("utf-8").strip()
            print(report, flush=True)
            results = [line.rsplit(", result ", 1)[1] for line in report.splitlines()]
            if expected is not None and results != expected:
                raise RuntimeError(f"Different benchmark results: {expected} and {results}")
            expected = results
        return

    items, expressions = application_cases()
    data = b"".join((b"1" if fix == "true" else b"0") + b"\t" + base64.b64encode(text.encode("utf-8")) + b"\n"
                    for text, fix in items)
    for language in ("en", "pl"):
        expected, actual = [run([*command(classes, "ApplicationCheck"), language], data, timeout=180).splitlines()
                            for classes in builds]
        if len(expected) != len(items) or len(actual) != len(items):
            raise RuntimeError(f"{language}: expected {len(items)} app rows, saw {len(expected)} and {len(actual)}")
        for label, rows in zip(("baseline", "candidate"), (expected, actual)):
            (evidence / f"application-{language}-{label}.tsv").write_bytes(b"\n".join(rows) + b"\n")
        if expected != actual:
            for index, (old, new) in enumerate(zip(expected, actual)):
                if old != new:
                    raise RuntimeError(f"{language}: input {items[index]!r}\nbaseline {decode_result(old)!r}\n"
                                       f"candidate {decode_result(new)!r}")
        by_input = dict(zip(items, actual))
        for name, text, fix, _, status in expressions:
            if by_input[text, fix].split(b"\t", 1)[0].decode("ascii") != status:
                raise RuntimeError(f"ExpressionTest {name}: {text!r}, fix={fix}, expected {status}")
        print(f"{language}: {len(items)} inputs, identical statuses and full diagnostics; "
              f"{len(expressions)} ExpressionTest admissibility checks", flush=True)
        dependencies = [run([*command(classes, "DependencyCheck"), language], timeout=30) for classes in builds]
        for label, rows in zip(("baseline", "candidate"), dependencies):
            (evidence / f"dependencies-{language}-{label}.tsv").write_bytes(rows)
        expected, actual = [data.splitlines() for data in dependencies]
        if len(expected) != 14 or len(actual) != 14:
            raise RuntimeError(f"{language}: expected 14 dependency scenarios, got {len(expected)} and {len(actual)}")
        if dependencies[0] != dependencies[1]:
            for old, new in zip(expected, actual):
                if old != new:
                    name, _, old_fields = old.partition(b"\t")
                    _, _, new_fields = new.partition(b"\t")
                    raise RuntimeError(f"{language}: {name.decode()}\nbaseline {decode_result(old_fields)!r}\n"
                                       f"candidate {decode_result(new_fields)!r}")
            raise RuntimeError(f"{language}: different dependency output bytes")
        print(f"{language}: 14 dependency scenarios, identical statuses and full diagnostics", flush=True)


if __name__ == "__main__":
    main()
