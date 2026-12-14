"""Compare public diagnostics from C++ drivers linked to two mXparser builds."""
import argparse
import json
from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[2]))
from verify import TESTS
from support import units
from run import run

sys.path.insert(0, str(TESTS))
from application_cases import application_cases


def rows(output, labelled):
    result = []
    for line in output.splitlines():
        fields = line.split(b"\t")
        label = fields.pop(0).decode("ascii") if labelled else None
        if len(fields) != 8 or any(flag not in (b"true", b"false") for flag in fields[::2]):
            raise RuntimeError(f"Invalid application row: {line!r}")
        pairs = [(flag == b"true", bytes.fromhex(message.decode("ascii")).decode("utf-16-be", "surrogatepass"))
                 for flag, message in zip(fields[::2], fields[1::2])]
        result.append((label, pairs))
    return result


def compare(paths, evidence, language, cases, data=b"", labelled=False):
    group = "dependencies" if labelled else "application"
    arguments = [language, "--dependencies"] if labelled else [language]
    outputs = [rows(run([path, *arguments], data, cwd=path.parent, timeout=180), labelled) for path in paths]
    for label, recorded in zip(("baseline", "candidate"), outputs):
        (evidence / f"{group}-{language}-{label}.json").write_text(json.dumps(recorded, indent=2), encoding="utf-8")
    before, after = outputs
    if len(before) != len(cases) or len(after) != len(cases):
        raise RuntimeError(f"{language}: expected {len(cases)} records, got {len(before)} and {len(after)}")
    counts = [0, 0, 0, 0]
    for case, (old_label, old), (new_label, new) in zip(cases, before, after):
        if old_label != new_label or [flag for flag, _ in old] != [flag for flag, _ in new]:
            raise RuntimeError(f"{language}: different syntax statuses for {new_label or case!r}")
        for index, (previous, current) in enumerate(zip(old, new)):
            if previous != current:
                counts[index] += 1
        if not labelled and old[-1] != new[-1]:
            raise RuntimeError(f"{language}: different recovery diagnostic for {case!r}")
    print(f"{language}: {len(cases)} {group} records, identical statuses, changed messages {counts}", flush=True)
    return [pairs for _, pairs in after]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("baseline", type=Path, help="Baseline ApplicationCheck executable")
    parser.add_argument("candidate", type=Path, help="Candidate ApplicationCheck executable")
    parser.add_argument("evidence", type=Path)
    args = parser.parse_args()
    paths = (args.baseline.resolve(), args.candidate.resolve())
    evidence = args.evidence.resolve()
    evidence.mkdir(parents=True, exist_ok=True)
    cases, expressions = application_cases()
    data = "".join(("1" if fix == "true" else "0") + "\t" + " ".join(map(str, units(text))) + "\n"
                   for text, fix in cases).encode("ascii")
    (evidence / "application-inputs.json").write_text(json.dumps(cases, indent=2), encoding="utf-8")
    for language in ("en", "pl"):
        application = compare(paths, evidence, language, cases, data)
        by_input = dict(zip(cases, application))
        for name, text, fix, _, status in expressions:
            if by_input[text, fix][0][0] != (status == "true"):
                raise RuntimeError(f"{name}: expected {status} for {text!r}, fix={fix}")
        print(f"{language}: {len(expressions)} ExpressionTest admissibility checks", flush=True)
        compare(paths, evidence, language, range(14), labelled=True)


if __name__ == "__main__":
    main()
