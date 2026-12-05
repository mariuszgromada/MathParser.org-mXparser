/*
 * @(#)FuzzTest.java        6.2.0    2026-11-30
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

package org.mariuszgromada.math.mxparser.test;

import org.mariuszgromada.math.mxparser.Argument;
import org.mariuszgromada.math.mxparser.Expression;
import org.mariuszgromada.math.mxparser.LaTeX;
import org.mariuszgromada.math.mxparser.MathJSON;
import org.mariuszgromada.math.mxparser.PrimitiveElement;
import org.mariuszgromada.math.mxparser.mXparser;

import java.io.BufferedWriter;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.nio.file.StandardOpenOption;
import java.security.SecureRandom;
import java.util.Collections;
import java.util.HashMap;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Set;
import java.util.UUID;
import java.util.concurrent.CountDownLatch;

import static org.mariuszgromada.math.mxparser.test.FuzzTestJson.fields;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.integer;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.list;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.object;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.objects;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.require;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.string;

/** On-demand FuzzTest worker. See tools/fuzz/README.md for supervised and direct execution. */
public final class FuzzTest {
    private static final String USAGE = "FuzzTest --events FILE [--control] "
            + "(--rules FILE (--cases N [--start I] [--scenario ID]... [--seed HEX] | --case I --seed HEX)"
            + " | --replay FILE)";

    private FuzzTest() { }

    public static void main(String[] args) {
        if (args.length == 1 && "--help".equals(args[0])) {
            System.out.println(USAGE);
            return;
        }
        int exit;
        try {
            exit = run(new Options(args));
        } catch (IOException | IllegalArgumentException | ClassNotFoundException e) {
            System.err.println("FuzzTest: " + e.getMessage());
            exit = 2;
        } catch (Throwable e) {
            e.printStackTrace(System.err);
            exit = 2;
        }
        System.exit(exit);
    }

    private static int run(Options options) throws IOException, ClassNotFoundException {
        String seed;
        Iterator<Map<String, Object>> cases;
        if (options.replay != null) {
            List<Map<String, Object>> replay = FuzzTestRules.replay(options.replay, options.control);
            seed = string(replay.get(0).get("seed"));
            cases = replay.iterator();
        } else {
            FuzzTestRules.Catalog catalog = new FuzzTestRules.Catalog(options.rules, options.control);
            seed = options.seed == null ? String.format(Locale.ROOT, "%016x", new SecureRandom().nextLong()) : options.seed;
            if (options.index != null) {
                cases = Collections.singletonList(catalog.generate(seed, options.index)).iterator();
            } else {
                FuzzTestRules.Selection selection = catalog.select(options.start, options.count, options.scenarios);
                cases = new Iterator<Map<String, Object>>() {
                    public boolean hasNext() { return selection.hasNext(); }
                    public Map<String, Object> next() { return catalog.generate(seed, selection.next()); }
                };
            }
        }
        String runId = UUID.randomUUID().toString();
        Path caseFiles = options.events.toAbsolutePath().getParent();
        try (BufferedWriter file = Files.newBufferedWriter(options.events, StandardCharsets.UTF_8, StandardOpenOption.CREATE_NEW,
                StandardOpenOption.WRITE)) {
            Class.forName(mXparser.class.getName());
            Events events = new Events(file);
            events.write("run.start", fields("protocol", 1, "runId", runId, "target", "java", "seed", seed,
                    "build", fields("library", mXparser.VERSION, "runtime", System.getProperty("java.runtime.version"),
                            "vendor", System.getProperty("java.vendor"), "os", System.getProperty("os.name"),
                            "arch", System.getProperty("os.arch"))));
            long passed = 0;
            long mismatched = 0;
            long exceptions = 0;
            while (cases.hasNext() && exceptions == 0) {
                Outcome outcome = executeCase(events, cases.next(), caseFiles);
                switch (outcome) {
                    case PASS: passed++; break;
                    case ASSERTION_FAILED: mismatched++; break;
                    case UNEXPECTED_EXCEPTION: exceptions++; break;
                }
            }
            Outcome result = exceptions != 0 ? Outcome.UNEXPECTED_EXCEPTION
                    : mismatched != 0 ? Outcome.ASSERTION_FAILED : Outcome.PASS;
            events.write("run.end", fields("runId", runId, "outcome", result.name(), "counts",
                    fields("PASS", passed, "ASSERTION_FAILED", mismatched, "UNEXPECTED_EXCEPTION", exceptions)));
            return result.exitCode;
        }
    }

    private enum Outcome {
        PASS(0), ASSERTION_FAILED(1), UNEXPECTED_EXCEPTION(3);

        final int exitCode;

        Outcome(int exitCode) {
            this.exitCode = exitCode;
        }
    }

    private static Outcome executeCase(Events events, Map<String, Object> record, Path caseFiles) throws IOException {
        long index = integer(record.get("index"));
        events.write("case.prepared", fields("index", index, "sha256", FuzzTestJson.sha256(FuzzTestJson.encode(record)),
                "case", record));

        Map<String, Object> bindings = new HashMap<>();
        List<Map<String, Object>> steps = objects(record.get("steps"));
        Outcome outcome = Outcome.PASS;
        Integer failureStep = null;
        for (int step = -1; step < steps.size(); step++) {
            String op = step == -1 ? "case.options" : string(steps.get(step).get("op"));
            events.write("op.start", fields("index", index, "step", step));
            Map<String, Object> observation = fields("op", op);
            try {
                if (step == -1) {
                    mXparser.setDefaultOptions();
                    mXparser.disableAttemptToFixExpStrMode();
                } else if (!executeOp(op, steps.get(step), bindings, observation, caseFiles)) {
                    outcome = Outcome.ASSERTION_FAILED;
                }
            } catch (Throwable e) {
                outcome = Outcome.UNEXPECTED_EXCEPTION;
                observation.put("exception", fields("type", e.getClass().getName(), "message", e.getMessage()));
                e.printStackTrace(System.err);
            }
            observation.put("matches", outcome == Outcome.PASS);
            events.write("op.end", fields("index", index, "step", step, "observation", observation));
            if (outcome != Outcome.PASS) {
                failureStep = step;
                break;
            }
        }
        if (outcome != Outcome.UNEXPECTED_EXCEPTION) {
            events.write("op.start", fields("index", index, "step", -2));
            bindings.clear();
            events.write("op.end", fields("index", index, "step", -2, "observation", fields("op", "case.release", "matches", true)));
        }
        Map<String, Object> ended = fields("index", index, "outcome", outcome.name());
        if (failureStep != null) ended.put("detail", fields("step", failureStep));
        events.write("case.end", ended);
        return outcome;
    }

    private static boolean executeOp(String op, Map<String, Object> step, Map<String, Object> bindings,
                                     Map<String, Object> observation, Path caseFiles) throws Throwable {
        String name = (String) step.get("name");
        String slot = (String) step.get("as");
        Object target = bindings.get(step.get("target"));
        Object expect = step.get("expect");
        if (step.containsKey("expect")) observation.put("expected", expect);
        switch (op) {
            case "api.invoke":
                return FuzzTestApi.invoke(step, observation, caseFiles);
            case "api.construct":
                return FuzzTestConstructors.invoke(step, observation);
            case "argument.new":
                bindings.put(slot, new Argument(name, integer(step.get("value"))));
                return true;
            case "argument.set":
                ((Argument) target).setArgumentValue(integer(step.get("value")));
                return true;
            case "expression.new":
                bindings.put(slot, new Expression(text(step, bindings), arguments(step, bindings)));
                return true;
            case "expression.setText":
                ((Expression) target).setExpressionString(text(step, bindings));
                return true;
            case "expression.checkSyntax":
                boolean syntax = ((Expression) target).checkSyntax();
                observation.put("actual", syntax);
                return expect.equals(syntax);
            case "expression.calculate":
                double value = ((Expression) target).calculate();
                observation.put("actual", observedNumber(value));
                return FuzzTestRules.isNan(expect) ? Double.isNaN(value) : value == integer(expect);
            case "expression.clone":
                return bind(slot, ((Expression) target).cloneForThreadSafe(), Expression.class, bindings, observation);
            case "expression.argument":
                return bind(slot, ((Expression) target).getArgument(name), Argument.class, bindings, observation);
            case "mathjson.import":
            case "latex.import":
                String input = text(step, bindings);
                observation.put("text", input);
                PrimitiveElement[] args = arguments(step, bindings);
                if ("mathjson.import".equals(op)) {
                    MathJSON.Result<Expression> result = MathJSON.importExpression(input, args);
                    if (result == null) return missingResult(observation);
                    return imported(slot, result.isSuccess(), result.getValue(), diagnostic(result.getError()),
                            object(expect), bindings, observation);
                }
                LaTeX.Result<Expression> result = LaTeX.importExpression(input, args);
                if (result == null) return missingResult(observation);
                return imported(slot, result.isSuccess(), result.getValue(), diagnostic(result.getError()),
                        object(expect), bindings, observation);
            case "mathjson.export":
                MathJSON.Result<String> json = MathJSON.exportExpressionWithDiagnostics((Expression) target);
                if (json == null) return missingResult(observation);
                return exported(slot, json.isSuccess(), json.getValue(), diagnostic(json.getError()), bindings, observation);
            case "latex.export":
                LaTeX.Result<String> latex = LaTeX.exportExpressionWithDiagnostics((Expression) target);
                if (latex == null) return missingResult(observation);
                return exported(slot, latex.isSuccess(), latex.getValue(), diagnostic(latex.getError()), bindings, observation);
            case "fault.throw":
                throw new IllegalStateException("FuzzTest exception control");
            case "fault.abort":
                Runtime.getRuntime().halt(70);
                throw new IllegalStateException("FuzzTest abort control returned");
            case "fault.hang":
                try {
                    new CountDownLatch(1).await();
                } catch (InterruptedException e) {
                    Thread.currentThread().interrupt();
                    throw new IllegalStateException("FuzzTest timeout control was interrupted", e);
                }
                return true;
            default:
                throw new IllegalStateException("Unvalidated operation " + op);
        }
    }

    private static Object observedNumber(double value) {
        if (Double.isNaN(value)) return "NaN";
        if (value == Double.POSITIVE_INFINITY) return "+Infinity";
        if (value == Double.NEGATIVE_INFINITY) return "-Infinity";
        if (Double.doubleToRawLongBits(value) == Long.MIN_VALUE) return "-0";
        return value;
    }

    private static boolean bind(String name, Object value, Class<?> type, Map<String, Object> bindings,
                                Map<String, Object> observation) {
        observation.put("expected", type.getSimpleName());
        observation.put("actual", valueType(value));
        bindings.put(name, value);
        return type.isInstance(value);
    }

    private static String valueType(Object value) {
        return value == null ? null : value.getClass().getSimpleName();
    }

    private static boolean missingResult(Map<String, Object> observation) {
        observation.put("actual", null);
        return false;
    }

    private static boolean imported(String name, boolean success, Expression expression, Map<String, Object> error,
                                    Map<String, Object> expected, Map<String, Object> bindings, Map<String, Object> observation) {
        if (name != null) bindings.put(name, expression);
        observation.put("actual", fields("success", success, "value", valueType(expression), "error", error));
        if ("success".equals(expected.get("result"))) return success && expression != null && error == null;
        return !success && expression == null && error != null && expected.get("code").equals(error.get("code"));
    }

    private static boolean exported(String name, boolean success, String text, Map<String, Object> error,
                                    Map<String, Object> bindings, Map<String, Object> observation) {
        bindings.put(name, text);
        observation.put("actual", fields("success", success, "error", error));
        observation.put("text", text);
        return success && text != null && !text.isEmpty() && error == null;
    }

    private static Map<String, Object> diagnostic(MathJSON.Diagnostic error) {
        return error == null ? null : fields("code", error.getCode(), "message", error.getMessage(),
                "offset", error.getOffset(), "path", error.getPath());
    }

    private static Map<String, Object> diagnostic(LaTeX.Diagnostic error) {
        return error == null ? null : fields("code", error.getCode(), "message", error.getMessage(),
                "offset", error.getOffset(), "endOffset", error.getEndOffset());
    }

    private static PrimitiveElement[] arguments(Map<String, Object> step, Map<String, Object> bindings) {
        List<?> names = list(step.get("arguments"));
        PrimitiveElement[] args = new PrimitiveElement[names.size()];
        for (int i = 0; i < args.length; i++) args[i] = (Argument) bindings.get(names.get(i));
        return args;
    }

    private static String text(Map<String, Object> step, Map<String, Object> bindings) {
        Object input = step.get("text");
        return input instanceof String ? (String) input : (String) bindings.get(object(input).get("textRef"));
    }

    private static final class Events {
        private final BufferedWriter file;

        Events(BufferedWriter file) {
            this.file = file;
        }

        void write(String type, Map<String, Object> event) throws IOException {
            event.put("event", type);
            file.write(FuzzTestJson.encode(event));
            file.write('\n');
            file.flush();
        }
    }

    private static final class Options {
        Path rules;
        Path replay;
        Path events;
        String seed;
        Long index;
        long start;
        long count;
        boolean control;
        final Set<String> scenarios = new LinkedHashSet<>();

        Options(String[] args) {
            Set<String> seen = new LinkedHashSet<>();
            for (int i = 0; i < args.length; i++) {
                String option = args[i];
                require("--scenario".equals(option) || seen.add(option), "Duplicate option " + option);
                if ("--control".equals(option)) {
                    control = true;
                    continue;
                }
                require(i + 1 < args.length && !args[i + 1].startsWith("--"), "Missing value for " + option);
                String value = args[++i];
                switch (option) {
                    case "--events": events = Paths.get(value); break;
                    case "--rules": rules = Paths.get(value); break;
                    case "--replay": replay = Paths.get(value); break;
                    case "--seed":
                        require(value.matches("[0-9a-fA-F]{16}"), "Expected a 16-digit hexadecimal seed");
                        seed = value.toLowerCase(Locale.ROOT);
                        break;
                    case "--case": index = unsigned(value, FuzzTestRules.INDEX_LIMIT - 1); break;
                    case "--start": start = unsigned(value, FuzzTestRules.INDEX_LIMIT - 1); break;
                    case "--cases": count = unsigned(value, FuzzTestRules.INDEX_LIMIT); break;
                    case "--scenario": scenarios.add(value); break;
                    default: throw new IllegalArgumentException("Unknown option " + option);
                }
            }
            require(events != null, "--events is required");
            if (replay != null) {
                require(rules == null && seed == null && index == null && !seen.contains("--cases")
                        && !seen.contains("--start") && scenarios.isEmpty(), "--replay is exclusive with generation options");
            } else if (index != null) {
                require(rules != null && seed != null && !seen.contains("--cases")
                        && !seen.contains("--start") && scenarios.isEmpty(), "--case requires --rules and --seed only");
            } else {
                require(rules != null && count > 0, "Generation requires --rules and a positive --cases");
            }
        }

        private static long unsigned(String value, long upperBound) {
            require(value.matches("[0-9]+"), "Expected an unsigned decimal number: " + value);
            long result = Long.parseLong(value);
            require(result <= upperBound, "Number out of range: " + value);
            return result;
        }
    }
}
