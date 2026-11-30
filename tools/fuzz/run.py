#!/usr/bin/env python3
"""Run an on-demand FuzzTest worker and retain case records across process failures."""

import argparse
from bisect import bisect_left
from collections import Counter
from hashlib import sha256
import json
import math
from pathlib import Path
import secrets
import subprocess
import sys
import time


INDEX_LIMIT = 1 << 32
EXIT_CODES = {"PASS": 0, "ASSERTION_FAILED": 1, "UNEXPECTED_EXCEPTION": 3, "CRASH": 4}


def canonical(value):
    return json.dumps(value, ensure_ascii=True, sort_keys=True, separators=(",", ":"), allow_nan=False)


def digest(value):
    return sha256(canonical(value).encode("ascii")).hexdigest()


def require(condition, message):
    if not condition:
        raise ValueError(message)


class Selection:
    def __init__(self, args):
        self.args = args
        if args.replay:
            require(args.rules is None and args.cases is None and args.case is None
                    and args.seed is None and args.start is None and not args.scenario,
                    "--replay is exclusive with generation options")
            value = json.loads(args.replay.read_text(encoding="utf-8"))
            self.records = value if isinstance(value, list) else [value]
            require(self.records, "Replay requires at least one case")
            self.seed = self.records[0]["seed"]
            self.catalog = self.records[0]["catalog"]
            self.rules_hash = self.records[0]["rulesSha256"]
            self.count = len(self.records)
            self.description = {"indices": [case["index"] for case in self.records]}
            return

        require(args.rules is not None and (args.cases is not None or args.case is not None),
                "Generation requires --rules and --cases or --case")
        if args.case is not None:
            require(args.seed and args.start is None and not args.scenario,
                    "--case requires --rules and --seed only")
        rules = json.loads(args.rules.read_text(encoding="utf-8"))
        self.rules_hash = digest(rules)
        self.catalog = rules["catalog"]
        self.kind = rules["kind"]
        require(self.kind == ("control" if args.control else "normal"), "Catalog kind must match --control")
        self.names = [item["id"] for item in rules["scenarios"]]
        require(self.names, "Expected at least one scenario")
        require(set(args.scenario).issubset(self.names), "Unknown scenario filter")
        self.slots = [i for i, name in enumerate(self.names) if not args.scenario or name in args.scenario]
        self.records = None
        self.seed = args.seed or secrets.token_hex(8)
        self.count = args.cases if args.cases is not None else 1
        start = args.case if args.case is not None else args.start or 0
        cycle, slot = divmod(start, len(self.names))
        self.first = cycle * len(self.slots) + bisect_left(self.slots, slot)
        require(self.index(self.count - 1) < INDEX_LIMIT, "Selection exceeds the range of available case indices")
        self.description = {"start": start, "count": self.count, "slots": self.slots, "period": len(self.names)}

    def index(self, position):
        if self.records is not None:
            return self.records[position]["index"]
        cycle, slot = divmod(self.first + position, len(self.slots))
        return cycle * len(self.names) + self.slots[slot]

    def check(self, position, record):
        require(position < self.count and record["index"] == self.index(position), "Unexpected case index")
        if self.records is not None:
            require(record == self.records[position], "Worker changed the replay record")
        else:
            require(record["seed"] == self.seed and record["catalog"] == self.catalog
                    and record["kind"] == self.kind and record["rulesSha256"] == self.rules_hash
                    and record["scenario"] == self.names[record["index"] % len(self.names)],
                    "Worker case differs from the selected catalog or seed")

    def command(self, position, events):
        args = self.args
        command = [*args.worker, "--events", str(events)]
        if args.control:
            command.append("--control")
        if args.replay is not None:
            replay = args.replay
            if position:
                replay = events.with_suffix(".replay.json")
                replay.write_text(canonical(self.records[position:]), encoding="ascii")
            return [*command, "--replay", str(replay)]
        command.extend(("--rules", str(args.rules), "--seed", self.seed))
        if args.case is not None:
            return [*command, "--case", str(args.case)]
        command.extend(("--cases", str(self.count - position), "--start", str(self.index(position))))
        for name in args.scenario:
            command.extend(("--scenario", name))
        return command


class Protocol:
    """Track the active case and validate the worker's append-only event sequence."""

    def __init__(self, args, selection, report, name):
        self.args = args
        self.selection = selection
        self.report = report
        self.name = name
        self.start = None
        self.end = None
        self.record = None
        self.active = None
        self.pending = None
        self.last_step = None
        self.expected_step = None
        self.failure = None
        self.failure_step = None
        self.failure_observation = None
        self.case_started = None
        self.counts = Counter()
        self.started_at = time.monotonic()
        self.deadline = self.started_at + args.startup_timeout

    def accept(self, event, now):
        kind = event["event"]
        require(self.end is None, "Event after run.end")
        if kind == "run.start":
            require(self.start is None and event["protocol"] == 1 and event["seed"] == self.selection.seed,
                    "Invalid run.start")
            require(event["target"] == self.report.setdefault("target", event["target"]), "Target changed on restart")
            self.start = event
            self.startup_ms = round((now - self.started_at) * 1000, 3)
            self.deadline = now + self.args.prepare_timeout
            return
        require(self.start is not None, "Missing run.start")
        if kind == "run.end":
            require(self.active is None and event["runId"] == self.start["runId"], "Invalid run.end")
            expected = next((outcome for outcome in ("CRASH", "UNEXPECTED_EXCEPTION", "ASSERTION_FAILED")
                             if self.counts[outcome]), "PASS")
            counts = event["counts"]
            require(isinstance(counts, dict) and all(key in EXIT_CODES and type(count) is int and count >= 0
                                                    for key, count in counts.items()), "Invalid run.end counts")
            counts = {key: count for key, count in counts.items() if count != 0}
            require(event["outcome"] == expected and counts == dict(self.counts), "Incorrect run.end counts")
            self.end = event
            self.deadline = now + self.args.prepare_timeout
            return
        if kind == "case.prepared":
            require(self.active is None and not self.counts["UNEXPECTED_EXCEPTION"] and not self.counts["CRASH"],
                    "Unexpected case.prepared")
            record = event["case"]
            index = event["index"]
            require(type(index) is int and record["index"] == index and digest(record) == event["sha256"],
                    "Incorrect prepared case hash or index")
            self.selection.check(len(self.report["cases"]), record)
            self.record = record
            self.active = {"index": index, "scenario": record["scenario"], "sha256": event["sha256"], "worker": self.name,
                           "started": False, "ended": False}
            self.pending = self.last_step = self.failure = self.failure_step = self.failure_observation = None
            self.expected_step = -1
            self.case_started = now
            self.deadline = now + self.args.case_timeout
            return
        require(self.active is not None and event["index"] == self.active["index"], "Event outside the active case")
        if kind == "op.start":
            step = event["step"]
            require(type(step) is int and self.pending is None and self.expected_step is not None
                    and step == self.expected_step, "Unexpected op.start step")
            self.pending = self.last_step = step
            self.active["started"] = True
        elif kind == "op.end":
            step = event["step"]
            require(self.pending is not None and step == self.pending, "Unexpected op.end step")
            observation = event["observation"]
            op = {-1: "case.options", -2: "case.release"}.get(step)
            if op is None:
                op = self.record["steps"][step]["op"]
            require(observation["op"] == op, "Unexpected op.end operation")
            matches = observation["matches"]
            require(type(matches) is bool, "Invalid match flag")
            self.pending = None
            if not matches:
                self.failure_observation = observation
            if "exception" in observation:
                require(not matches, "Exception reported as a matching result")
                self.failure = "UNEXPECTED_EXCEPTION"
                self.failure_step = step
                self.expected_step = None
            elif "trap" in observation:
                require(not matches, "Trap reported as a matching result")
                self.failure = "CRASH"
                self.failure_step = step
                self.expected_step = None
            elif not matches:
                require(step >= 0, "Lifecycle phase cannot fail an assertion")
                self.failure = "ASSERTION_FAILED"
                self.failure_step = step
                self.expected_step = -2
            elif step == -2:
                self.expected_step = None
            else:
                self.expected_step = step + 1 if step + 1 < len(self.record["steps"]) else -2
        elif kind == "case.end":
            expected = self.failure or "PASS"
            require(self.pending is None and self.expected_step is None and event["outcome"] == expected,
                    "Premature or inconsistent case.end")
            require(event.get("detail", {}).get("step") == self.failure_step, "Incorrect case.end failure step")
            self.close_case(expected, self.failure_step, True, now)
            self.deadline = now + self.args.prepare_timeout
        else:
            raise ValueError(f"Unknown event {kind}")

    def close_case(self, outcome, step, ended, now):
        case = self.active
        case.update(outcome=outcome, step=step, ended=ended, elapsed_ms=round((now - self.case_started) * 1000, 3))
        if self.failure_observation is not None:
            case["observation"] = self.failure_observation
        self.report["cases"].append(case)
        self.counts[outcome] += 1
        record = self.record
        self.active = self.record = None
        if outcome != "PASS":
            replay = self.args.out / f"case-{case['index']}.json"
            replay.write_text(canonical(record), encoding="ascii")
            case["replay"] = replay.name


def read_events(path, reader, partial, protocol):
    if reader is None:
        if not path.exists():
            return reader, partial
        reader = path.open("rb")
    try:
        # Read the current snapshot of the file before judging the deadline. New writes wait for the next poll.
        remaining = path.stat().st_size - reader.tell()
        while remaining > 0:
            data = reader.read(min(remaining, 65536))
            if not data:
                break
            remaining -= len(data)
            *lines, partial = (partial + data).split(b"\n")
            for line in lines:
                protocol.accept(json.loads(line.decode("utf-8")), time.monotonic())
        return reader, partial
    except BaseException:
        reader.close()
        raise


def supervise(args, selection, report):
    name = f"worker-{len(report['workers']) + 1:04}"
    events = args.out / f"{name}.events.jsonl"
    stdout = args.out / f"{name}.stdout.log"
    stderr = args.out / f"{name}.stderr.log"
    command = selection.command(len(report["cases"]), events)
    protocol = Protocol(args, selection, report, name)
    worker = {"id": name, "command": command, "events": events.name, "stdout": stdout.name, "stderr": stderr.name}
    report["workers"].append(worker)
    reader = None
    partial = b""
    with stdout.open("wb") as output, stderr.open("wb") as errors:
        try:
            process = subprocess.Popen(command, stdin=subprocess.DEVNULL, stdout=output, stderr=errors)
        except OSError as error:
            worker.update(outcome="STARTUP_FAILURE", detail=str(error), exit=None, elapsed_ms=0)
            return False
        try:
            while True:
                code = process.poll()
                reader, partial = read_events(events, reader, partial, protocol)
                if code is not None:
                    if reader is not None and reader.tell() < events.stat().st_size:
                        continue
                    break
                if time.monotonic() >= protocol.deadline:
                    if protocol.active is not None:
                        protocol.close_case("TIMEOUT", protocol.last_step, False, time.monotonic())
                        worker["outcome"] = "TIMEOUT"
                    else:
                        worker["outcome"] = "STARTUP_FAILURE" if protocol.start is None else "HARNESS_ERROR"
                        worker["detail"] = "Worker exceeded the deadline outside a case"
                    break
                time.sleep(0.005)

            if "outcome" not in worker:
                if protocol.start is None:
                    worker["outcome"] = "STARTUP_FAILURE"
                elif protocol.active is not None:
                    protocol.close_case("CRASH", protocol.last_step, False, time.monotonic())
                    worker["outcome"] = "CRASH"
                else:
                    require(not partial and protocol.end is not None, "Worker stopped without a complete run.end")
                    outcome = protocol.end["outcome"]
                    require(code == EXIT_CODES[outcome], "Worker exit conflicts with run.end")
                    require(code in (3, 4) or len(report["cases"]) == selection.count, "Worker ended with cases pending")
                    worker["outcome"] = outcome
        except (Exception, KeyboardInterrupt) as error:
            worker.update(outcome="HARNESS_ERROR", detail=describe(error))
            if protocol.active is not None:
                try:
                    protocol.close_case("HARNESS_ERROR", protocol.last_step, False, time.monotonic())
                except OSError as replay_error:
                    worker["replay_error"] = str(replay_error)
        finally:
            if reader is not None:
                reader.close()
            if process.poll() is None:
                process.kill()
            worker["exit"] = process.wait()
            worker["elapsed_ms"] = round((time.monotonic() - protocol.started_at) * 1000, 3)
            if protocol.start is not None:
                worker["run"] = protocol.start
                worker["startup_ms"] = protocol.startup_ms
    return worker["outcome"] not in {"STARTUP_FAILURE", "HARNESS_ERROR"}


def parse(argv):
    parser = argparse.ArgumentParser(
        description=__doc__, usage="%(prog)s [options] -- WORKER [WORKER-ARG ...]")
    parser.add_argument("--out", required=True, type=Path, help="New directory for reports and replays")
    parser.add_argument("--rules", type=Path)
    parser.add_argument("--replay", type=Path)
    parser.add_argument("--control", action="store_true")
    parser.add_argument("--seed")
    parser.add_argument("--scenario", action="append", default=[])
    parser.add_argument("--start", type=int)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--cases", type=int)
    mode.add_argument("--case", type=int)
    parser.add_argument("--startup-timeout", default=30, type=float)
    parser.add_argument("--prepare-timeout", default=5, type=float)
    parser.add_argument("--case-timeout", default=5, type=float)
    parser.add_argument("--compare", type=Path, help="Check prepared case hashes against an earlier report")
    split = argv.index("--") if "--" in argv else len(argv)
    args = parser.parse_args(argv[:split])
    args.worker = argv[split + 1:]
    try:
        require(args.worker, "Provide the worker command after --")
        require(all(value is None or 0 <= value < INDEX_LIMIT for value in (args.start, args.case)), "Index out of range")
        require(args.cases is None or 1 <= args.cases <= INDEX_LIMIT, "Count out of range")
        if args.seed is not None:
            args.seed = args.seed.lower()
            require(len(args.seed) == 16 and all(c in "0123456789abcdef" for c in args.seed), "Invalid seed")
        require(all(math.isfinite(value) and value > 0 for value in
                    (args.startup_timeout, args.prepare_timeout, args.case_timeout)), "Timeouts must be finite and positive")
    except ValueError as error:
        parser.error(str(error))
    return args


def main(argv):
    args = parse(argv)
    try:
        selection = Selection(args)
        reference = None
        comparison = None
        if args.compare:
            comparison = json.loads(args.compare.read_text(encoding="utf-8"))
            require(comparison["exit"] in (0, 1), "Reference report did not finish its selection")
            reference = [(case["index"], case["sha256"]) for case in comparison["cases"]]
        args.out.mkdir(parents=True, exist_ok=False)
    except (Exception, KeyboardInterrupt) as error:
        print(f"FuzzTest launcher: {describe(error)}", file=sys.stderr)
        return 2
    report = {"protocol": 1, "seed": selection.seed, "selection": selection.description, "control": args.control,
              "catalog": selection.catalog, "rulesSha256": selection.rules_hash,
              "input": {"replay": str(args.replay)} if args.replay else {"rules": str(args.rules)},
              "cases": [], "workers": []}
    ok = True
    try:
        while ok and len(report["cases"]) < selection.count:
            ok = supervise(args, selection, report)
        if reference is not None:
            pairs = [(case["index"], case["sha256"]) for case in report["cases"]]
            same_catalog = all(comparison.get(key, report[key]) == report[key] for key in ("catalog", "rulesSha256"))
            matches = same_catalog and pairs == reference
            report["comparison"] = {"report": str(args.compare), "same_catalog": same_catalog, "matches": matches}
            ok = ok and matches
    except (Exception, KeyboardInterrupt) as error:
        report["error"] = describe(error)
        ok = False

    cases = report["cases"]
    outcomes = Counter(case["outcome"] for case in cases)
    report["counts"] = {"planned": selection.count, "prepared": len(cases),
                        "started": sum(case["started"] for case in cases), "ended": sum(case["ended"] for case in cases),
                        "passed": outcomes["PASS"], "failed": len(cases) - outcomes["PASS"], "outcomes": dict(outcomes)}
    exit_code = 2 if not ok or len(cases) != selection.count else int(len(cases) != outcomes["PASS"])
    report["exit"] = exit_code
    try:
        (args.out / "report.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    except OSError as error:
        print(f"FuzzTest launcher: {describe(error)}", file=sys.stderr)
        return 2
    print(f"{len(cases)}/{selection.count} accounted, {outcomes['PASS']} passed. {args.out / 'report.json'}")
    return exit_code


def describe(error):
    return "Interrupted by user" if isinstance(error, KeyboardInterrupt) else f"{type(error).__name__}: {error}"


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
