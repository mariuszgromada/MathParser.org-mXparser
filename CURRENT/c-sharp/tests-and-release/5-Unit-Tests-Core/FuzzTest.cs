using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using FuzzObject = System.Collections.Generic.Dictionary<string, object>;
using static org.mariuszgromada.math.mxparser.test.FuzzTestJson;
using static org.mariuszgromada.math.mxparser.test.FuzzTestRules;

namespace org.mariuszgromada.math.mxparser.test {
    internal static class FuzzTest {
        private const string Usage = "FuzzTest --events FILE [--control] "
            + "(--rules FILE (--cases N [--start I] [--scenario ID]... [--seed HEX] | --case I --seed HEX)"
            + " | --replay FILE)";

        public static int Main(string[] args) {
            if (args.Length == 1 && args[0] == "--help") {
                Console.WriteLine(Usage);
                return 0;
            }
            try {
                return Run(new Options(args));
            } catch (Exception failure) {
                Console.Error.WriteLine("FuzzTest: " + failure.Message);
                return 2;
            }
        }

        private static int Run(Options options) {
            string seed;
            IEnumerable<FuzzObject> records;
            if (options.Replay != null) {
                List<FuzzObject> replay = FuzzTestRules.Replay(options.Replay, options.Control);
                seed = String(replay[0]["seed"]);
                records = replay;
            } else {
                var catalog = new Catalog(options.Rules, options.Control);
                seed = options.Seed ?? Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
                records = options.Index.HasValue
                    ? new[] { catalog.Generate(seed, options.Index.Value) }
                    : catalog.Select(seed, options.Start, options.Count, options.Scenarios);
            }
            string runId = Guid.NewGuid().ToString();
            string caseFiles = Path.GetDirectoryName(Path.GetFullPath(options.Events));
            using var events = new StreamWriter(new FileStream(options.Events, FileMode.CreateNew, FileAccess.Write, FileShare.Read),
                new UTF8Encoding(false, true)) { NewLine = "\n", AutoFlush = true };
            Write(events, "run.start", Fields("protocol", 1, "runId", runId, "target", "csharp", "seed", seed,
                    "build", Fields("library", mXparser.VERSION, "runtime", RuntimeInformation.FrameworkDescription,
                            "os", RuntimeInformation.OSDescription, "arch", RuntimeInformation.ProcessArchitecture.ToString())));
            long passed = 0;
            long mismatched = 0;
            long exceptions = 0;
            using IEnumerator<FuzzObject> cases = records.GetEnumerator();
            while (exceptions == 0 && cases.MoveNext()) {
                switch (ExecuteCase(events, cases.Current, caseFiles)) {
                    case Outcome.PASS: passed++; break;
                    case Outcome.ASSERTION_FAILED: mismatched++; break;
                    case Outcome.UNEXPECTED_EXCEPTION: exceptions++; break;
                }
            }
            Outcome result = exceptions != 0 ? Outcome.UNEXPECTED_EXCEPTION
                : mismatched != 0 ? Outcome.ASSERTION_FAILED : Outcome.PASS;
            Write(events, "run.end", Fields("runId", runId, "outcome", result.ToString(), "counts",
                    Fields("PASS", passed, "ASSERTION_FAILED", mismatched, "UNEXPECTED_EXCEPTION", exceptions)));
            return (int)result;
        }

        private enum Outcome { PASS = 0, ASSERTION_FAILED = 1, UNEXPECTED_EXCEPTION = 3 }

        private static Outcome ExecuteCase(StreamWriter events, FuzzObject record, string caseFiles) {
            long index = Integer(record["index"]);
            Write(events, "case.prepared", Fields("index", index, "sha256", Sha256(Encode(record)), "case", record));
            var bindings = new FuzzObject();
            List<FuzzObject> steps = Objects(record["steps"]);
            Outcome outcome = Outcome.PASS;
            int? failureStep = null;
            for (int step = -1; step < steps.Count; step++) {
                string op = step == -1 ? "case.options" : String(steps[step]["op"]);
                Write(events, "op.start", Fields("index", index, "step", step));
                FuzzObject observation = Fields("op", op);
                try {
                    if (step == -1) {
                        mXparser.setDefaultOptions();
                        mXparser.disableAttemptToFixExpStrMode();
                    } else if (!ExecuteOp(op, steps[step], bindings, observation, caseFiles)) {
                        outcome = Outcome.ASSERTION_FAILED;
                    }
                } catch (Exception failure) {
                    outcome = Outcome.UNEXPECTED_EXCEPTION;
                    observation["exception"] = Fields("type", failure.GetType().FullName, "message", failure.Message);
                    Console.Error.WriteLine(failure);
                }
                observation["matches"] = outcome == Outcome.PASS;
                Write(events, "op.end", Fields("index", index, "step", step, "observation", observation));
                if (outcome != Outcome.PASS) {
                    failureStep = step;
                    break;
                }
            }
            if (outcome != Outcome.UNEXPECTED_EXCEPTION) {
                Write(events, "op.start", Fields("index", index, "step", -2));
                bindings.Clear();
                Write(events, "op.end", Fields("index", index, "step", -2,
                        "observation", Fields("op", "case.release", "matches", true)));
            }
            FuzzObject ended = Fields("index", index, "outcome", outcome.ToString());
            if (failureStep.HasValue) ended["detail"] = Fields("step", failureStep.Value);
            Write(events, "case.end", ended);
            return outcome;
        }

        private static bool ExecuteOp(string op, FuzzObject step, FuzzObject bindings, FuzzObject observation, string caseFiles) {
            string name = (string)Get(step, "name");
            string slot = (string)Get(step, "as");
            object target = step.TryGetValue("target", out object targetName) ? bindings[String(targetName)] : null;
            object expect = Get(step, "expect");
            if (step.ContainsKey("expect")) observation["expected"] = expect;
            switch (op) {
                case "api.invoke":
                    return FuzzTestApi.Invoke(step, observation, caseFiles);
                case "api.construct":
                    return FuzzTestConstructors.Invoke(step, observation);
                case "argument.new":
                    bindings[slot] = new Argument(name, Integer(step["value"]));
                    return true;
                case "argument.set":
                    ((Argument)target).setArgumentValue(Integer(step["value"]));
                    return true;
                case "expression.new":
                    bindings[slot] = new Expression(Text(step, bindings), Arguments(step, bindings));
                    return true;
                case "expression.setText":
                    ((Expression)target).setExpressionString(Text(step, bindings));
                    return true;
                case "expression.checkSyntax":
                    bool syntax = ((Expression)target).checkSyntax();
                    observation["actual"] = syntax;
                    return Equals(expect, syntax);
                case "expression.calculate":
                    double value = ((Expression)target).calculate();
                    observation["actual"] = ObservedNumber(value);
                    return IsNan(expect) ? double.IsNaN(value) : value == Integer(expect);
                case "expression.clone":
                    return Bind<Expression>(slot, ((Expression)target).cloneForThreadSafe(), bindings, observation);
                case "expression.argument":
                    return Bind<Argument>(slot, ((Expression)target).getArgument(name), bindings, observation);
                case "mathjson.import":
                case "latex.import":
                    string input = Text(step, bindings);
                    observation["text"] = input;
                    PrimitiveElement[] args = Arguments(step, bindings);
                    if (op == "mathjson.import") {
                        MathJSON.Result<Expression> result = MathJSON.importExpression(input, args);
                        if (result == null) return MissingResult(observation);
                        return Imported(slot, result.isSuccess(), result.getValue(), Diagnostic(result.getError()),
                            Object(expect), bindings, observation);
                    }
                    LaTeX.Result<Expression> imported = LaTeX.importExpression(input, args);
                    if (imported == null) return MissingResult(observation);
                    return Imported(slot, imported.isSuccess(), imported.getValue(), Diagnostic(imported.getError()),
                        Object(expect), bindings, observation);
                case "mathjson.export":
                    MathJSON.Result<string> json = MathJSON.exportExpressionWithDiagnostics((Expression)target);
                    if (json == null) return MissingResult(observation);
                    return Exported(slot, json.isSuccess(), json.getValue(), Diagnostic(json.getError()), bindings, observation);
                case "latex.export":
                    LaTeX.Result<string> latex = LaTeX.exportExpressionWithDiagnostics((Expression)target);
                    if (latex == null) return MissingResult(observation);
                    return Exported(slot, latex.isSuccess(), latex.getValue(), Diagnostic(latex.getError()), bindings, observation);
                case "fault.throw":
                    throw new InvalidOperationException("FuzzTest exception control");
                case "fault.abort":
                    Environment.Exit(70);
                    throw new InvalidOperationException("FuzzTest abort control returned");
                case "fault.hang":
                    Thread.Sleep(Timeout.Infinite);
                    return true;
                default:
                    throw new InvalidOperationException("Unvalidated operation " + op);
            }
        }

        internal static object ObservedNumber(double value) {
            if (double.IsNaN(value)) return "NaN";
            if (double.IsPositiveInfinity(value)) return "+Infinity";
            if (double.IsNegativeInfinity(value)) return "-Infinity";
            if (BitConverter.DoubleToInt64Bits(value) == long.MinValue) return "-0";
            return value;
        }

        private static bool Bind<T>(string name, object value, FuzzObject bindings, FuzzObject observation) {
            observation["expected"] = typeof(T).Name;
            observation["actual"] = ValueType(value);
            bindings[name] = value;
            return value is T;
        }

        internal static string ValueType(object value) => value?.GetType().Name;

        private static bool MissingResult(FuzzObject observation) {
            observation["actual"] = null;
            return false;
        }

        private static bool Imported(string name, bool success, Expression expression, FuzzObject error, FuzzObject expected,
                                     FuzzObject bindings, FuzzObject observation) {
            if (name != null) bindings[name] = expression;
            observation["actual"] = Fields("success", success, "value", ValueType(expression), "error", error);
            if (Equals(expected["result"], "success")) return success && expression != null && error == null;
            return !success && expression == null && error != null && Equals(expected["code"], error["code"]);
        }

        private static bool Exported(string name, bool success, string text, FuzzObject error, FuzzObject bindings, FuzzObject observation) {
            bindings[name] = text;
            observation["actual"] = Fields("success", success, "error", error);
            observation["text"] = text;
            return success && !string.IsNullOrEmpty(text) && error == null;
        }

        private static FuzzObject Diagnostic(MathJSON.Diagnostic error) =>
            error == null ? null : Fields("code", error.getCode(), "message", error.getMessage(), "offset", error.getOffset(),
                    "path", error.getPath());

        private static FuzzObject Diagnostic(LaTeX.Diagnostic error) =>
            error == null ? null : Fields("code", error.getCode(), "message", error.getMessage(), "offset", error.getOffset(),
                    "endOffset", error.getEndOffset());

        private static PrimitiveElement[] Arguments(FuzzObject step, FuzzObject bindings) {
            List<object> names = List(step["arguments"]);
            var args = new PrimitiveElement[names.Count];
            for (int i = 0; i < args.Length; i++) args[i] = (Argument)bindings[String(names[i])];
            return args;
        }

        private static string Text(FuzzObject step, FuzzObject bindings) =>
            step["text"] is string text ? text : (string)bindings[String(Object(step["text"])["textRef"])];

        private static void Write(StreamWriter file, string type, FuzzObject fields) {
            fields.Add("event", type);
            file.WriteLine(Encode(fields));
        }

        private sealed class Options {
            internal string Rules { get; private set; }
            internal string Replay { get; private set; }
            internal string Events { get; private set; }
            internal string Seed { get; private set; }
            internal long? Index { get; private set; }
            internal long Start { get; private set; }
            internal long Count { get; private set; }
            internal bool Control { get; private set; }
            internal readonly HashSet<string> Scenarios = new HashSet<string>();

            internal Options(string[] args) {
                var seen = new HashSet<string>();
                for (int i = 0; i < args.Length; i++) {
                    string option = args[i];
                    Require(option == "--scenario" || seen.Add(option), "Duplicate option " + option);
                    if (option == "--control") {
                        Control = true;
                        continue;
                    }
                    Require(i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal), "Missing value for " + option);
                    string value = args[++i];
                    switch (option) {
                        case "--events": Events = value; break;
                        case "--rules": Rules = value; break;
                        case "--replay": Replay = value; break;
                        case "--seed":
                            Require(Regex.IsMatch(value, @"\A[0-9a-fA-F]{16}\z"), "Expected a 16-digit hexadecimal seed");
                            Seed = value.ToLowerInvariant();
                            break;
                        case "--case": Index = Unsigned(value, IndexLimit - 1); break;
                        case "--start": Start = Unsigned(value, IndexLimit - 1); break;
                        case "--cases": Count = Unsigned(value, IndexLimit); break;
                        case "--scenario": Scenarios.Add(value); break;
                        default: throw new ArgumentException("Unknown option " + option);
                    }
                }
                Require(Events != null, "--events is required");
                if (Replay != null)
                    Require(Rules == null && Seed == null && !Index.HasValue && !seen.Contains("--cases")
                            && !seen.Contains("--start") && Scenarios.Count == 0, "--replay is exclusive with generation options");
                else if (Index.HasValue)
                    Require(Rules != null && Seed != null && !seen.Contains("--cases") && !seen.Contains("--start")
                            && Scenarios.Count == 0, "--case requires --rules and --seed only");
                else
                    Require(Rules != null && Count > 0, "Generation requires --rules and a positive --cases");
            }

            private static long Unsigned(string value, long upperBound) {
                Require(Regex.IsMatch(value, @"\A[0-9]+\z"), "Expected an unsigned decimal number: " + value);
                Require(long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out long result)
                        && result <= upperBound, "Number out of range: " + value);
                return result;
            }
        }
    }
}
