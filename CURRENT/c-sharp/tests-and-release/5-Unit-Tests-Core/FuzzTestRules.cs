using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using FuzzObject = System.Collections.Generic.Dictionary<string, object>;
using static org.mariuszgromada.math.mxparser.test.FuzzTestJson;

namespace org.mariuszgromada.math.mxparser.test {
    // All input generation and expected arithmetic are independent of mXparser.
    internal static class FuzzTestRules {
        internal const long IndexLimit = 1L << 32;
        private static readonly Regex Id = new Regex(@"\A[A-Za-z0-9_.-]+\z");
        private static readonly Regex ArgumentName = new Regex(@"\A[A-Za-z][A-Za-z0-9_]*\z");
        private static readonly Regex Placeholder = new Regex(@"\{\{([^{}]*)}}");

        internal sealed class Catalog {
            private readonly string id;
            private readonly string kind;
            private readonly string digest;
            private readonly long format;
            private readonly List<FuzzObject> scenarios;

            internal Catalog(string path, bool control) {
                FuzzObject catalog = Object(Read(path));
                Keys(catalog, "catalog", "format", "generator", "kind", "scenarios");
                format = Header(catalog, control);
                id = String(catalog["catalog"]);
                kind = String(catalog["kind"]);
                digest = Sha256(Encode(catalog));
                scenarios = Objects(catalog["scenarios"]);
                Require(scenarios.Count > 0, "Expected at least one scenario");
                var names = new HashSet<string>();
                foreach (FuzzObject scenario in scenarios) {
                    Keys(scenario, "id", "draws", "steps");
                    string name = Identifier(scenario["id"]);
                    Require(names.Add(name), "Duplicate scenario " + name);
                    var ranges = new Dictionary<string, Range>();
                    foreach (FuzzObject draw in Objects(scenario["draws"])) {
                        string drawName = Identifier(Get(draw, "name"));
                        Require(ranges.TryAdd(drawName, DrawRange(draw)), "Duplicate draw " + drawName);
                    }
                    try {
                        ValidateSteps(scenario["steps"], ranges, control, false, format);
                    } catch (ArgumentException failure) {
                        throw new ArgumentException(name + ": " + failure.Message, failure);
                    }
                }
                if ((format == 2 && id == "mxparser-public-api-v2") || (format == 3 && id == "mxparser-main-api-v3"))
                    FuzzTestApi.ValidateInventory(scenarios, format == 3);
                if (format == 2 && id == "mxparser-csharp-api-v2")
                    FuzzTestApi.ValidateInventory(scenarios, false, platformOnly: true);
            }

            internal IEnumerable<FuzzObject> Select(string seed, long start, long count, HashSet<string> names) {
                var slots = new List<int>();
                var unknown = new HashSet<string>(names);
                long available = 0;
                for (int slot = 0; slot < scenarios.Count; slot++) {
                    if (names.Count != 0 && !unknown.Remove(String(scenarios[slot]["id"]))) continue;
                    slots.Add(slot);
                    long offset = (slot - start) % scenarios.Count;
                    long first = start + (offset < 0 ? offset + scenarios.Count : offset);
                    if (first < IndexLimit) available += 1 + (IndexLimit - 1 - first) / scenarios.Count;
                }
                Require(unknown.Count == 0, "Unknown scenario: " + string.Join(", ", unknown));
                Require(count > 0 && count <= available, "Selection exceeds the range of available case indices");
                return SelectedCases(seed, start, count, slots);
            }

            private IEnumerable<FuzzObject> SelectedCases(string seed, long start, long count, List<int> slots) {
                long periodStart = start - start % scenarios.Count;
                int position = 0;
                while (position < slots.Count && periodStart + slots[position] < start) position++;
                while (count > 0) {
                    if (position == slots.Count) {
                        periodStart += scenarios.Count;
                        position = 0;
                    }
                    yield return Generate(seed, periodStart + slots[position++]);
                    count--;
                }
            }

            internal FuzzObject Generate(string seed, long index) {
                FuzzObject scenario = scenarios[(int)(index % scenarios.Count)];
                var random = new SplitMix64(ulong.Parse(seed, NumberStyles.HexNumber, CultureInfo.InvariantCulture), index);
                var values = new Dictionary<string, Range>();
                var drawn = new List<object[]>();
                foreach (FuzzObject draw in Objects(scenario["draws"])) {
                    string name = String(draw["name"]);
                    long value;
                    if (draw.TryGetValue("int", out object interval)) {
                        List<object> endpoints = List(interval);
                        long low = Integer(endpoints[0]);
                        value = low + Sample(Integer(endpoints[1]) - low + 1, random.NextUpperWord);
                    } else {
                        List<object> choices = List(draw["choose"]);
                        value = Integer(choices[(int)Sample(choices.Count, random.NextUpperWord)]);
                    }
                    values.Add(name, new Range(value, value));
                    drawn.Add(new object[] { name, value });
                }
                var steps = new List<FuzzObject>();
                foreach (FuzzObject template in Objects(scenario["steps"])) {
                    var step = new FuzzObject(template, StringComparer.Ordinal);
                    if (Get(step, "text") is string text) step["text"] = Expand(text, values);
                    if (step.ContainsKey("value")) step["value"] = Number(step["value"], values).Low;
                    if (Equals(step["op"], "expression.calculate") && !IsNan(step["expect"]))
                        step["expect"] = Number(step["expect"], values).Low;
                    steps.Add(step);
                }
                return Fields("catalog", id, "draws", drawn, "format", format, "generator", 1, "index", index,
                        "kind", kind, "rulesSha256", digest, "scenario", scenario["id"], "seed", seed, "steps", steps);
            }
        }

        internal static List<FuzzObject> Replay(string path, bool control) {
            object data = Read(path);
            List<FuzzObject> cases = data is List<object> ? Objects(data) : new List<FuzzObject> { Object(data) };
            Require(cases.Count > 0, "Replay requires at least one case");
            FuzzObject first = cases[0];
            var indices = new HashSet<long>();
            foreach (FuzzObject record in cases) {
                Keys(record, "catalog", "draws", "format", "generator", "index", "kind", "rulesSha256", "scenario", "seed", "steps");
                long format = Header(record, control);
                Require(Regex.IsMatch(String(record["seed"]), @"\A[0-9a-f]{16}\z"), "Invalid replay seed");
                Require(Regex.IsMatch(String(record["rulesSha256"]), @"\A[0-9a-f]{64}\z"), "Invalid replay rulesSha256");
                foreach (string field in new[] { "seed", "rulesSha256", "catalog", "format" })
                    Require(Equals(first[field], record[field]), "Replay records must come from one run: " + field);
                Identifier(record["scenario"]);
                long index = Integer(record["index"]);
                Require(index >= 0 && index < IndexLimit && indices.Add(index), "Invalid or duplicate replay index");
                var drawn = new HashSet<string>();
                foreach (object value in List(record["draws"])) {
                    List<object> pair = List(value);
                    Require(pair.Count == 2 && drawn.Add(Identifier(pair[0])), "Invalid replay draw");
                    Integer(pair[1]);
                }
                ValidateSteps(record["steps"], new Dictionary<string, Range>(), control, true, format);
            }
            return cases;
        }

        private static long Header(FuzzObject value, bool control) {
            long format = Integer(Get(value, "format"));
            Require((format == 1 || (format == 2 || format == 3) && !control) && Integer(Get(value, "generator")) == 1,
                    "Unsupported format or generator version");
            Identifier(Get(value, "catalog"));
            Require(Equals(control ? "control" : "normal", Get(value, "kind")),
                    control ? "--control requires a control catalog or record" : "Expected kind=normal; controls require --control");
            return format;
        }

        private static Range DrawRange(FuzzObject draw) {
            if (draw.TryGetValue("int", out object interval)) {
                Keys(draw, "int", "name");
                List<object> bounds = List(interval);
                Require(bounds.Count == 2, "Expected two range endpoints");
                var range = new Range(Integer(bounds[0]), Integer(bounds[1]));
                long width = range.High - range.Low + 1;
                Require(width >= 1 && width <= IndexLimit, "Draw range is out of bounds");
                return range;
            }
            Keys(draw, "choose", "name");
            List<object> choices = List(draw["choose"]);
            Require(choices.Count > 0, "Expected at least one draw choice");
            return new Range(choices.Min(Integer), choices.Max(Integer));
        }

        private enum Binding { Argument, Expression, Text }

        private static void ValidateSteps(object value, Dictionary<string, Range> draws, bool control, bool resolved, long format) {
            List<FuzzObject> steps = Objects(value);
            Require(steps.Count > 0, "Expected at least one step");
            var bindings = new Dictionary<string, Binding>();
            foreach (FuzzObject step in steps) {
                string op = String(Get(step, "op"));
                Binding? bound = null;
                object expect = Get(step, "expect");
                switch (op) {
                    case "api.invoke":
                        Require(format >= 2, "API invocation requires format 2 or later");
                        Keys(step, "op", "owner", "member", "signature", "oracle", "value");
                        FuzzTestApi.Validate(step, format == 3);
                        Range samples = NumericRange(step["value"], draws, resolved);
                        Require(samples.Low >= 1 && samples.High <= 8, "API fixture variation must be within 1..8");
                        break;
                    case "api.construct":
                        Require(format == 3, "Constructor invocation requires format 3");
                        Keys(step, "op", "owner", "signature", "profile", "value");
                        FuzzTestConstructors.Validate(step);
                        Range seeds = NumericRange(step["value"], draws, resolved);
                        Require(seeds.Low >= 0 && seeds.High <= int.MaxValue, "Constructor fixture seed must be within 0..2147483647");
                        break;
                    case "argument.new":
                        Keys(step, "op", "as", "name", "value");
                        bound = Binding.Argument;
                        break;
                    case "argument.set":
                        Keys(step, "op", "target", "value");
                        RequireBinding(bindings, step["target"], Binding.Argument);
                        break;
                    case "expression.new":
                        Keys(step, "op", "arguments", "as", "text");
                        bound = Binding.Expression;
                        break;
                    case "expression.setText":
                        Keys(step, "op", "target", "text");
                        break;
                    case "expression.checkSyntax":
                        Keys(step, "op", "target", "expect");
                        Require(expect is bool, "Expected a boolean for " + op);
                        break;
                    case "expression.calculate":
                        Keys(step, "op", "target", "expect");
                        if (!IsNan(expect)) NumericRange(expect, draws, resolved);
                        break;
                    case "expression.clone":
                        Keys(step, "op", "target", "as");
                        bound = Binding.Expression;
                        break;
                    case "expression.argument":
                        Keys(step, "op", "target", "name", "as");
                        bound = Binding.Argument;
                        break;
                    case "mathjson.import":
                    case "latex.import":
                        FuzzObject result = Object(expect);
                        if (Equals(Get(result, "result"), "success")) {
                            Keys(result, "result");
                            Keys(step, "op", "arguments", "as", "expect", "text");
                            bound = Binding.Expression;
                        } else {
                            Keys(result, "result", "code");
                            Require(Equals(result["result"], "error"), "Invalid import expectation");
                            Identifier(result["code"]);
                            Keys(step, "op", "arguments", "expect", "text");
                        }
                        break;
                    case "mathjson.export":
                    case "latex.export":
                        Keys(step, "op", "target", "as", "expect");
                        FuzzObject expected = Object(expect);
                        Keys(expected, "result");
                        Require(Equals(expected["result"], "success"), "Invalid export expectation");
                        bound = Binding.Text;
                        break;
                    case "fault.throw":
                    case "fault.abort":
                    case "fault.hang":
                        Require(control, "Fault operations require --control");
                        Keys(step, "op");
                        break;
                    default: throw new ArgumentException("Unknown operation " + op);
                }
                if (step.TryGetValue("target", out object target) && op != "argument.set")
                    RequireBinding(bindings, target, Binding.Expression);
                if (step.TryGetValue("arguments", out object arguments))
                    foreach (object argument in List(arguments)) RequireBinding(bindings, argument, Binding.Argument);
                if (step.TryGetValue("name", out object name))
                    Require(ArgumentName.IsMatch(String(name)), "Invalid argument name");
                if (step.TryGetValue("value", out object number)) NumericRange(number, draws, resolved);
                if (step.TryGetValue("text", out object input)) {
                    if (input is string text) {
                        if (!resolved) Expand(text, draws);
                    } else {
                        FuzzObject reference = Object(input);
                        Keys(reference, "textRef");
                        RequireBinding(bindings, reference["textRef"], Binding.Text);
                    }
                }
                if (bound.HasValue) {
                    string binding = Identifier(step["as"]);
                    Require(bindings.TryAdd(binding, bound.Value), "Duplicate binding " + binding);
                }
            }
        }

        private static string Expand(string text, Dictionary<string, Range> draws) => Placeholder.Replace(text, match => {
            string name = match.Groups[1].Value;
            Require(draws.TryGetValue(name, out Range range), "Unknown draw in template: " + name);
            return range.Low.ToString(CultureInfo.InvariantCulture);
        });

        private static Range NumericRange(object value, Dictionary<string, Range> draws, bool resolved) =>
            resolved ? new Range(Integer(value), Integer(value)) : Number(value, draws);

        internal static bool IsNan(object value) =>
            value is FuzzObject fields && fields.Count == 1 && Equals(Get(fields, "nan"), true);

        private static Range Number(object value, Dictionary<string, Range> draws) {
            if (value is long number) return new Range(number, number);
            FuzzObject operation = Object(value);
            Require(operation.Count == 1, "Expected one numeric operator");
            KeyValuePair<string, object> entry = operation.First();
            if (entry.Key == "ref") {
                string name = Identifier(entry.Value);
                Require(draws.TryGetValue(name, out Range range), "Unknown numeric draw: " + name);
                return range;
            }
            bool multiply = entry.Key == "mul";
            Require(multiply || entry.Key == "add", "Unknown numeric operator " + entry.Key);
            List<object> operands = List(entry.Value);
            Require(operands.Count == 2, "Expected two numeric operands");
            Range a = Number(operands[0], draws);
            Range b = Number(operands[1], draws);
            if (!multiply) return new Range(a.Low + b.Low, a.High + b.High);
            long low = long.MaxValue;
            long high = long.MinValue;
            foreach (long x in new[] { a.Low, a.High }) {
                foreach (long y in new[] { b.Low, b.High }) {
                    long product = checked(x * y);
                    low = Math.Min(low, product);
                    high = Math.Max(high, product);
                }
            }
            return new Range(low, high);
        }

        private readonly struct Range {
            internal readonly long Low;
            internal readonly long High;

            internal Range(long low, long high) {
                Require(low >= -SafeInteger && high <= SafeInteger, "Expected calculation exceeds safe integer range");
                Low = low;
                High = high;
            }
        }

        private sealed class SplitMix64 {
            private ulong state;

            internal SplitMix64(ulong seed, long index) {
                state = unchecked(seed + ((ulong)index << 32));
            }

            internal long NextUpperWord() {
                unchecked {
                    state += 0x9e3779b97f4a7c15UL;
                    ulong z = state;
                    z = (z ^ (z >> 30)) * 0xbf58476d1ce4e5b9UL;
                    z = (z ^ (z >> 27)) * 0x94d049bb133111ebUL;
                    return (long)((z ^ (z >> 31)) >> 32);
                }
            }
        }

        private static long Sample(long size, Func<long> words) {
            long limit = IndexLimit - IndexLimit % size;
            long value;
            do {
                value = words();
            } while (value >= limit);
            return value % size;
        }

        private static void RequireBinding(Dictionary<string, Binding> bindings, object key, Binding type) {
            string name = Identifier(key);
            Require(bindings.TryGetValue(name, out Binding actual) && actual == type, "Expected " + type + " binding " + name);
        }

        private static string Identifier(object value) {
            string name = String(value);
            Require(Id.IsMatch(name), "Invalid identifier " + name);
            return name;
        }

        internal static void Keys(FuzzObject fields, params string[] expected) {
            Require(fields.Count == expected.Length && expected.All(fields.ContainsKey),
                    "Expected fields " + string.Join(", ", expected) + ", received " + string.Join(", ", fields.Keys));
        }

        internal static object Get(FuzzObject fields, string name) => fields.GetValueOrDefault(name);
        internal static FuzzObject Object(object value) => value as FuzzObject ?? throw new ArgumentException("Expected a JSON object");
        internal static List<object> List(object value) => value as List<object> ?? throw new ArgumentException("Expected a JSON array");

        internal static List<FuzzObject> Objects(object value) {
            if (value is List<FuzzObject> generated) return generated;
            return List(value).Select(Object).ToList();
        }

        internal static string String(object value) => value as string ?? throw new ArgumentException("Expected a JSON string");
        internal static long Integer(object value) => value is long integer ? integer : throw new ArgumentException("Expected a JSON integer");

        internal static void Require(bool valid, string message) {
            if (!valid) throw new ArgumentException(message);
        }
    }
}
