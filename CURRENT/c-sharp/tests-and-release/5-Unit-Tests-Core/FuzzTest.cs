/*
 * @(#)FuzzTest.cs        6.2.0    2026-12-01
 *
 * MathParser.org-mXparser DUAL LICENSE AGREEMENT as of date 2024-05-19
 * The most up-to-date license is available at the below link:
 * - https://mathparser.org/mxparser-license
 *
 * AUTHOR: Copyright 2010 - 2026 Mariusz Gromada - All rights reserved
 * PUBLISHER: INFIMA - https://payhip.com/infima
 *
 * SOFTWARE means source code and/or binary form and/or documentation.
 * PRODUCT: MathParser.org-mXparser SOFTWARE
 * LICENSE: DUAL LICENSE AGREEMENT
 *
 * BY INSTALLING, COPYING, OR OTHERWISE USING THE PRODUCT, YOU AGREE TO BE
 * BOUND BY ALL OF THE TERMS AND CONDITIONS OF THE DUAL LICENSE AGREEMENT.
 *
 * The AUTHOR & PUBLISHER provide the PRODUCT under the DUAL LICENSE AGREEMENT
 * model designed to meet the needs of both non-commercial use and commercial
 * use.
 *
 * NON-COMMERCIAL USE means any use or activity where a fee is not charged
 * and the purpose is not the sale of a good or service, and the use or
 * activity is not intended to produce a profit. Examples of NON-COMMERCIAL USE
 * include:
 *
 * 1. Non-commercial open-source software.
 * 2. Non-commercial mobile applications.
 * 3. Non-commercial desktop software.
 * 4. Non-commercial web applications/solutions.
 * 5. Non-commercial use in research, scholarly and educational context.
 *
 * The above list is non-exhaustive and illustrative only.
 *
 * COMMERCIAL USE means any use or activity where a fee is charged or the
 * purpose is the sale of a good or service, or the use or activity is
 * intended to produce a profit. COMMERCIAL USE examples:
 *
 * 1. OEMs (Original Equipment Manufacturers).
 * 2. ISVs (Independent Software Vendors).
 * 3. VARs (Value Added Resellers).
 * 4. Other distributors that combine and distribute commercially licensed
 *    software.
 *
 * The above list is non-exhaustive and illustrative only.
 *
 * IN CASE YOU WANT TO USE THE PRODUCT COMMERCIALLY, YOU MUST PURCHASE THE
 * APPROPRIATE LICENSE FROM "INFIMA" ONLINE STORE, STORE ADDRESS:
 *
 * 1. https://mathparser.org/order-commercial-license
 * 2. https://payhip.com/infima
 *
 * NON-COMMERCIAL LICENSE
 *
 * Redistribution and use of the PRODUCT in source and/or binary forms,
 * with or without modification, are permitted provided that the following
 * conditions are met:
 *
 * 1. Redistributions of source code must retain the unmodified content of
 *    the entire MathParser.org-mXparser DUAL LICENSE AGREEMENT, including
 *    the definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE,
 *    the NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
 *    and the following DISCLAIMER.
 * 2. Redistributions in binary form must reproduce the entire content of
 *    MathParser.org-mXparser DUAL LICENSE AGREEMENT in the documentation
 *    and/or other materials provided with the distribution, including the
 *    definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE, the
 *    NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
 *    and the following DISCLAIMER.
 * 3. Any form of redistribution requires confirmation and signature of
 *    the NON-COMMERCIAL USE by successfully calling the method:
 *       License.iConfirmNonCommercialUse(...)
 *    The method call is used only internally for logging purposes, and
 *    there is no connection with other external services, and no data is
 *    sent or collected. The lack of a method call (or its successful call)
 *    does not affect the operation of the PRODUCT in any way. Please see
 *    the API documentation.
 *
 * COMMERCIAL LICENSE
 *
 *  1. Before purchasing a commercial license, the AUTHOR & PUBLISHER allow
 *     you to download, install, and use up to three copies of the PRODUCT to
 *     perform integration tests, confirm the quality of the PRODUCT, and
 *     its suitability. The testing period should be limited to fourteen
 *     days. Tests should be performed under the test environments conditions
 *     and not for profit generation.
 *  2. Provided that you purchased a license from "INFIMA" online store
 *     (store address: https://mathparser.org/order-commercial-license or
 *     https://payhip.com/infima), and you comply with all terms and
 *     conditions below, and you have acknowledged and understood the
 *     following DISCLAIMER, the AUTHOR & PUBLISHER grant you a nonexclusive
 *     license with the following rights:
 *  3. The license is granted only to you, the person or entity that made
 *     the purchase, identified and confirmed by the data provided during
 *     the purchase.
 *  4. If you purchased a license in the "ONE-TIME PURCHASE" model, the
 *     license is granted only for the PRODUCT version specified in the
 *     purchase. The upgrade policy gives you additional rights, described
 *     in the dedicated section below.
 *  5. If you purchased a license in the "SUBSCRIPTION" model, you may
 *     install and use any version of the PRODUCT during the subscription
 *     validity period.
 *  6. If you purchased a "SINGLE LICENSE" you may install and use the
 *     PRODUCT on/from one workstation that is located/accessible at/from
 *     any of your premises.
 *  7. Additional copies of the PRODUCT may be installed and used on/from
 *     more than one workstation, limited to the number of workstations
 *     purchased per order.
 *  8. If you purchased a "SITE LICENSE", the PRODUCT may be installed
 *     and used on/from all workstations located/accessible at/from any
 *     of your premises.
 *  9. You may incorporate the unmodified PRODUCT into your own products
 *     and software.
 * 10. If you purchased a license with the "SOURCE CODE" option, you may
 *     modify the PRODUCT's source code and incorporate the modified source
 *     code into your own products and/or software.
 * 11. Provided that the license validity period has not expired, you may
 *     distribute your product and/or software with the incorporated
 *     PRODUCT royalty-free.
 * 12. You may make copies of the PRODUCT for backup and archival purposes.
 * 13. Any form of redistribution requires confirmation and signature of
 *     the COMMERCIAL USE by successfully calling the method:
 *        License.iConfirmCommercialUse(...)
 *     The method call is used only internally for logging purposes, and
 *     there is no connection with other external services, and no data is
 *     sent or collected. The lack of a method call (or its successful call)
 *     does not affect the operation of the PRODUCT in any way. Please see
 *     the API documentation.
 * 14. The AUTHOR & PUBLISHER reserve all rights not expressly granted to
 *     you in this agreement.
 *
 * ADDITIONAL CLARIFICATION ON WORKSTATION
 *
 * A workstation is a device, a remote device, or a virtual device, used by
 * you, your employees, or other entities to whom you have commissioned
 * tasks. For example, the number of workstations may refer to the number
 * of software developers, engineers, architects, scientists, and other
 * professionals who use the PRODUCT on your behalf. The number of
 * workstations is not the number of copies of your end-product that you
 * distribute to your end-users.
 *
 * By purchasing the COMMERCIAL LICENSE, you only pay for the number of
 * workstations, while the number of copies/users of your final product
 * (delivered to your end-users) is not limited.
 *
 * Below are some examples to help you select the right license size:
 *
 * Example 1: Single Workstation License
 * Only one developer works on the development of your application. You do
 * not use separate environments for testing, meaning you design, create,
 * test, and compile your final application on one environment. In this
 * case, you need a license for a single workstation.
 *
 * Example 2: Up to 5 Workstations License
 * Two developers are working on the development of your application.
 * Additionally, one tester conducts tests in a separate environment.
 * You use three workstations in total, so you need a license for up to
 * five workstations.
 *
 * Example 3: Up to 20 Workstations License
 * Ten developers are working on the development of your application.
 * Additionally, five testers conduct tests in separate environments.
 * You use fifteen workstations in total, so you need a license for
 * up to twenty workstations.
 *
 * Example 4: Site License
 * Several dozen developers and testers work on the development of your
 * application using multiple environments. You have a large,
 * multi-disciplinary team involved in creating your solution. As your team
 * is growing and you want to avoid licensing limitations, the best choice
 * would be a site license.
 *
 * UPGRADE POLICY
 *
 * The PRODUCT is versioned according to the following convention:
 *
 *    [MAJOR].[MINOR].[PATCH]
 *
 * 1. COMMERCIAL LICENSE holders can install and use the updated version
 *    for bug fixes free of charge, i.e. if you have purchased a license
 *    for the [MAJOR].[MINOR] version (e.g., 5.0), you can freely install
 *    all releases specified in the [PATCH] version (e.g., 5.0.2).
 *    The license terms remain unchanged after the update.
 * 2. COMMERCIAL LICENSE holders for the [MAJOR].[MINOR] version (e.g., 5.0)
 *    can install and use the updated version [MAJOR].[MINOR + 1] free of
 *    charge, i.e., plus one release in the [MINOR] range (e.g., 5.1). The
 *    license terms remain unchanged after the update.
 * 3. COMMERCIAL LICENSE holders who wish to upgrade their version, but are
 *    not eligible for the free upgrade, can claim a discount when
 *    purchasing the upgrade. For this purpose, please contact us via e-mail.
 *
 * DISCLAIMER
 *
 * THIS PRODUCT IS PROVIDED BY THE AUTHOR & PUBLISHER "AS IS" AND ANY EXPRESS
 * OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
 * WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
 * DISCLAIMED. IN NO EVENT SHALL AUTHOR OR PUBLISHER OR CONTRIBUTORS BE
 * LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR
 * CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF
 * SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
 * INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN
 * CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE)
 * ARISING IN ANY WAY OUT OF THE USE OF THIS PRODUCT, EVEN IF ADVISED OF
 * THE POSSIBILITY OF SUCH DAMAGE.
 *
 * THE VIEWS AND CONCLUSIONS CONTAINED IN THE PRODUCT AND DOCUMENTATION ARE
 * THOSE OF THE AUTHORS AND SHOULD NOT BE INTERPRETED AS REPRESENTING
 * OFFICIAL POLICIES, EITHER EXPRESSED OR IMPLIED, OF THE AUTHOR OR PUBLISHER.
 *
 * CONTACT
 *
 * - e-mail: info@mathparser.org
 * - website: https://mathparser.org
 * - source code: https://github.com/mariuszgromada/MathParser.org-mXparser
 * - online store: https://mathparser.org/order-commercial-license
 * - online store: https://payhip.com/infima
 */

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
