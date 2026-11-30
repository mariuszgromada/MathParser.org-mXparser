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
