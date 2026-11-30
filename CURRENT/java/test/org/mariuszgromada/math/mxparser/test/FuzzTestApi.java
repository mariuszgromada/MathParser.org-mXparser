package org.mariuszgromada.math.mxparser.test;

import org.mariuszgromada.math.mxparser.Argument;
import org.mariuszgromada.math.mxparser.Constant;
import org.mariuszgromada.math.mxparser.Expression;
import org.mariuszgromada.math.mxparser.Function;
import org.mariuszgromada.math.mxparser.LaTeX;
import org.mariuszgromada.math.mxparser.MathJSON;

import java.io.IOException;
import java.lang.invoke.MethodType;
import java.lang.reflect.Array;
import java.lang.reflect.Constructor;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.nio.file.Path;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.net.URISyntaxException;
import java.math.BigInteger;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.TreeSet;
import java.util.function.DoubleUnaryOperator;
import java.util.jar.JarFile;
import java.util.stream.Collectors;
import java.util.stream.Stream;

import static org.mariuszgromada.math.mxparser.test.FuzzTestJson.fields;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.integer;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.objects;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.require;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.string;

/** Executes the exact public overload declared by an API scenario. */
final class FuzzTestApi {
    private static final String PACKAGE = "org.mariuszgromada.math.mxparser.";
    private static final Map<String, Method> METHODS = new HashMap<>();
    private static final Map<String, DoubleUnaryOperator> REAL_FUNCTIONS = realFunctions();
    private static final Set<String> ORACLES = new HashSet<>(Arrays.asList(
            "completion", "abs", "ceil", "floor", "sqrt", "sum", "product", "minimum", "maximum", "average",
            "square-at-point", "sample-square", "false", "true", "string-enum", "count-lines", "count-occurrences",
            "description", "argument-value", "constant-value", "serialized-value", "serialize-success", "ascii-byte",
            "fixture-square", "defined-function", "latex-linear", "mathjson-linear", "recursive-sum",
            "expression-value", "gcd", "lcm", "hex", "base-format", "digit-position", "root"));

    private FuzzTestApi() { }

    static void validate(Map<String, Object> step, boolean mainPackage) {
        String oracle = string(step.get("oracle"));
        require(ORACLES.contains(oracle) || REAL_FUNCTIONS.containsKey(oracle), "Unknown API oracle " + oracle);
        String owner = string(step.get("owner"));
        require(mainPackage ? mainOwner(owner) : libraryOwner(owner), "Owner is outside the public library API: " + owner);
        resolve(step);
    }

    static void validateInventory(List<Map<String, Object>> scenarios, boolean mainPackage) throws IOException {
        Set<String> declared = new HashSet<>();
        for (Map<String, Object> scenario : scenarios) {
            for (Map<String, Object> step : objects(scenario.get("steps"))) {
                if ("api.invoke".equals(step.get("op"))) {
                    declared.add(key(string(step.get("owner")), string(step.get("member")), string(step.get("signature"))));
                } else if (mainPackage && "api.construct".equals(step.get("op"))) {
                    declared.add(constructorProfile(string(step.get("owner")), string(step.get("signature")),
                            string(step.get("profile"))));
                }
            }
        }
        Set<String> inventory = new TreeSet<>();
        for (String entry : classEntries()) {
            String name = entry.replace('/', '.');
            if (!name.startsWith(PACKAGE) || !name.endsWith(".class")) continue;
            String owner = name.substring(PACKAGE.length(), name.length() - ".class".length());
            if (mainPackage ? !mainOwner(owner) : !libraryOwner(owner)) continue;
            Class<?> type = load(owner);
            if (!publicType(type)) continue;
            for (Method method : type.getDeclaredMethods()) {
                if (publicMethod(method)) inventory.add(key(owner, method.getName(), descriptor(method)));
            }
            if (mainPackage) {
                for (Constructor<?> constructor : type.getDeclaredConstructors()) {
                    if (!publicConstructor(constructor)) continue;
                    for (String profile : FuzzTestConstructors.profiles(constructor)) {
                        inventory.add(constructorProfile(owner, descriptor(constructor), profile));
                    }
                }
            }
        }
        require(!inventory.isEmpty(), "Public API inventory is empty");
        Set<String> unmatched = new TreeSet<>(declared);
        unmatched.removeAll(inventory);
        inventory.removeAll(declared);
        require(inventory.isEmpty() && unmatched.isEmpty(),
                "API catalog differs from compiled public inventory; missing=" + inventory + ", extra=" + unmatched);
    }

    private static List<String> classEntries() throws IOException {
        Path origin;
        try {
            origin = Paths.get(Expression.class.getProtectionDomain().getCodeSource().getLocation().toURI());
        } catch (URISyntaxException e) {
            throw new IOException("Cannot locate the compiled library API", e);
        }
        if (Files.isDirectory(origin)) {
            try (Stream<Path> paths = Files.walk(origin)) {
                return paths.filter(Files::isRegularFile).map(path -> origin.relativize(path).toString().replace('\\', '/'))
                        .collect(Collectors.toList());
            }
        }
        try (JarFile jar = new JarFile(origin.toFile())) {
            return jar.stream().map(entry -> entry.getName()).collect(Collectors.toList());
        }
    }

    private static Method resolve(Map<String, Object> step) {
        String owner = string(step.get("owner"));
        String member = string(step.get("member"));
        String signature = string(step.get("signature"));
        String id = key(owner, member, signature);
        Method cached = METHODS.get(id);
        if (cached != null) return cached;
        require(mainOwner(owner) || libraryOwner(owner), "Owner is outside the public library API: " + owner);
        Class<?> type = load(owner);
        require(publicType(type), "Inaccessible target: " + owner);
        for (Method candidate : type.getDeclaredMethods()) {
            if (candidate.getName().equals(member) && publicMethod(candidate) && signature.equals(descriptor(candidate))) {
                FuzzTestApiInputs.validate(candidate);
                METHODS.put(id, candidate);
                return candidate;
            }
        }
        throw new IllegalArgumentException("Unknown public API overload: " + id);
    }

    private static boolean libraryOwner(String owner) {
        return owner.matches("(?:mathcollection\\.|parsertokens\\.)?[A-Za-z][A-Za-z0-9]*(?:\\$[A-Za-z][A-Za-z0-9]*)*")
                && !owner.equals("Tutorial") && !owner.startsWith("Tutorial$");
    }

    static boolean mainOwner(String owner) {
        return !owner.isEmpty() && Character.isJavaIdentifierStart(owner.codePointAt(0))
                && owner.codePoints().allMatch(Character::isJavaIdentifierPart);
    }

    static Class<?> load(String owner) {
        try {
            return Class.forName(PACKAGE + owner, false, FuzzTestApi.class.getClassLoader());
        } catch (ClassNotFoundException e) {
            throw new IllegalArgumentException("Unknown public API target: " + owner, e);
        }
    }

    static boolean publicType(Class<?> type) {
        for (Class<?> owner = type; owner != null; owner = owner.getEnclosingClass()) {
            if (!Modifier.isPublic(owner.getModifiers()) || owner.isSynthetic()) return false;
        }
        return true;
    }

    private static boolean publicMethod(Method method) {
        int flags = method.getModifiers();
        return Modifier.isPublic(flags) && !Modifier.isAbstract(flags) && !method.isSynthetic();
    }

    static boolean publicConstructor(Constructor<?> constructor) {
        return Modifier.isPublic(constructor.getModifiers()) && !constructor.isSynthetic();
    }

    static String descriptor(Constructor<?> constructor) {
        return MethodType.methodType(void.class, constructor.getParameterTypes()).toMethodDescriptorString();
    }

    private static String descriptor(Method method) {
        return MethodType.methodType(method.getReturnType(), method.getParameterTypes()).toMethodDescriptorString();
    }

    private static String key(String owner, String member, String descriptor) {
        return owner + "#" + member + descriptor;
    }

    private static String constructorProfile(String owner, String signature, String profile) {
        return key(owner, "<init>", signature) + "@" + profile;
    }

    static boolean invoke(Map<String, Object> step, Map<String, Object> observation, Path caseFiles) throws Throwable {
        Method method = resolve(step);
        String oracle = string(step.get("oracle"));
        observation.put("api", fields("owner", step.get("owner"), "member", step.get("member"), "signature", step.get("signature")));
        observation.put("oracle", oracle);
        observation.put("phase", "fixture");
        try (FuzzTestApiInputs fixture = new FuzzTestApiInputs(method, (int) integer(step.get("value")), caseFiles)) {
            Object receiver = fixture.receiver();
            Object[] arguments = fixture.arguments();
            Object[] oracleInputs = arguments.clone();
            for (int i = 0; i < arguments.length; i++) {
                if (arguments[i] instanceof long[]) oracleInputs[i] = ((long[]) arguments[i]).clone();
                if (arguments[i] instanceof double[]) oracleInputs[i] = ((double[]) arguments[i]).clone();
            }
            List<Object> rendered = new ArrayList<>(arguments.length);
            for (Object item : arguments) rendered.add(describe(fixture.reportInput(item)));
            observation.put("arguments", rendered);
            observation.put("phase", "call");
            Object actual;
            try {
                actual = fixture.call(receiver, arguments);
            } catch (InvocationTargetException failure) {
                observation.put("invoked", true);
                throw failure.getCause();
            } catch (Throwable failure) {
                if (fixture.sampleEntered()) observation.put("invoked", true);
                throw failure;
            }
            observation.put("invoked", true);
            fixture.returned(actual);
            observation.put("phase", "oracle");
            observation.put("actual", describe(actual));
            return check(oracle, receiver, oracleInputs, actual, fixture, observation);
        }
    }

    private static boolean check(String oracle, Object receiver, Object[] args, Object result, FuzzTestApiInputs fixture,
                                 Map<String, Object> observation) {
        DoubleUnaryOperator reference = REAL_FUNCTIONS.get(oracle);
        if (reference != null) {
            double expected = reference.applyAsDouble(number(args[0]));
            double actual = number(result);
            observation.put("expected", describe(expected));
            return Math.abs(actual - expected) <= 1e-12 * Math.max(1.0, Math.abs(expected));
        }
        Object actual = result;
        Object expected;
        switch (oracle) {
            case "completion":
                observation.put("expected", "normal completion");
                return true;
            case "abs": expected = Math.abs(number(args[0])); break;
            case "ceil": expected = Math.ceil(number(args[0])); break;
            case "floor": expected = Math.floor(number(args[0])); break;
            case "sqrt": expected = Math.sqrt(number(args[0])); break;
            case "sum": expected = fold(args[0], 0, (a, b) -> a + b); break;
            case "product": expected = fold(args[0], 1, (a, b) -> a * b); break;
            case "minimum": expected = fold(args[0], Double.POSITIVE_INFINITY, Math::min); break;
            case "maximum": expected = fold(args[0], Double.NEGATIVE_INFINITY, Math::max); break;
            case "average": expected = fold(args[0], 0, (a, b) -> a + b) / Array.getLength(args[0]); break;
            case "square-at-point": expected = number(args[2]) * number(args[2]); break;
            case "sample-square": expected = new double[]{1, 4, 9}; break;
            case "fixture-square": expected = fixture.sample() * fixture.sample(); break;
            case "recursive-sum": expected = fixture.sample() * (fixture.sample() + 1) / 2; break;
            case "expression-value": expected = fixture.sample() + 5; break;
            case "root":
                observation.put("expected", fixture.sample());
                return Math.abs(number(result) - fixture.sample()) <= 1e-8;
            case "gcd": expected = integerFold(args, false); break;
            case "lcm": expected = integerFold(args, true); break;
            case "hex": expected = Long.toHexString(((Number) args[0]).longValue()); break;
            case "base-format":
                expected = Long.toString(((Number) args[0]).longValue(), ((Number) args[1]).intValue());
                actual = result instanceof String ? ((String) result).toLowerCase(java.util.Locale.ROOT) : result;
                break;
            case "digit-position":
                String digits = Long.toString(((Number) args[0]).longValue());
                expected = digits.charAt(((Number) args[1]).intValue() - 1) - '0';
                break;
            case "ascii-byte": expected = Character.toString((char) (int) number(args[0])); break;
            case "true": expected = true; break;
            case "false": expected = false; break;
            case "string-enum": expected = args[0]; actual = result instanceof Enum ? ((Enum<?>) result).name() : result; break;
            case "count-lines": expected = 2; break;
            case "count-occurrences": expected = 2; break;
            case "description": expected = args[0]; actual = fixture.getDescription(receiver); break;
            case "argument-value": expected = args[0]; actual = ((Argument) receiver).getArgumentValue(); break;
            case "constant-value": expected = args[0]; actual = ((Constant) receiver).getConstantValue(); break;
            case "defined-function":
                expected = 2 * fixture.sample();
                Function function = definedFunction(receiver, (String) args[0]);
                actual = function == null ? null : function.calculate((double) fixture.sample());
                break;
            case "latex-linear":
                expected = 3 * fixture.sample();
                LaTeX.Result<?> latex = (LaTeX.Result<?>) result;
                actual = latex.isSuccess() && latex.getValue() instanceof Expression ? ((Expression) latex.getValue()).calculate() : null;
                if (latex.getError() != null) observation.put("diagnostic", latex.getError().getCode());
                break;
            case "mathjson-linear":
                expected = 2 * fixture.sample();
                MathJSON.Result<?> mathJson = (MathJSON.Result<?>) result;
                actual = mathJson.isSuccess() && mathJson.getValue() instanceof Expression ? ((Expression) mathJson.getValue()).calculate() : null;
                if (mathJson.getError() != null) observation.put("diagnostic", mathJson.getError().getCode());
                break;
            case "serialized-value": expected = fixture.payload(); break;
            case "serialize-success":
                observation.put("expected", "nonempty serialized value");
                return result instanceof String && !((String) result).isEmpty()
                        || result instanceof byte[] && ((byte[]) result).length > 0;
            default: throw new IllegalArgumentException("Unknown API oracle " + oracle);
        }
        observation.put("expected", describe(expected));
        observation.put("checked", describe(actual));
        if (expected instanceof Number && actual instanceof Number) return number(expected) == number(actual);
        if (expected instanceof double[] && actual instanceof double[]) return Arrays.equals((double[]) expected, (double[]) actual);
        return expected.equals(actual);
    }

    private static Function definedFunction(Object receiver, String name) {
        if (receiver instanceof Argument) return ((Argument) receiver).getFunction(name);
        if (receiver instanceof Expression) return ((Expression) receiver).getFunction(name);
        return ((Function) receiver).getFunction(name);
    }

    private static Map<String, DoubleUnaryOperator> realFunctions() {
        Map<String, DoubleUnaryOperator> references = new HashMap<>();
        references.put("sin", Math::sin);
        references.put("cos", Math::cos);
        references.put("tan", Math::tan);
        references.put("asin", Math::asin);
        references.put("acos", Math::acos);
        references.put("atan", Math::atan);
        references.put("sinh", Math::sinh);
        references.put("cosh", Math::cosh);
        references.put("tanh", Math::tanh);
        references.put("exp", Math::exp);
        references.put("ln", Math::log);
        references.put("log10", Math::log10);
        references.put("log2", x -> Math.log(x) / Math.log(2.0));
        return references;
    }

    private static double fold(Object array, double start, java.util.function.DoubleBinaryOperator operation) {
        for (int i = 0; i < Array.getLength(array); i++) start = operation.applyAsDouble(start, number(Array.get(array, i)));
        return start;
    }

    private static long integerFold(Object[] arguments, boolean lcm) {
        boolean array = arguments[0].getClass().isArray();
        int length = array ? Array.getLength(arguments[0]) : 2;
        BigInteger result = lcm ? BigInteger.ONE : BigInteger.ZERO;
        for (int i = 0; i < length; i++) {
            Number value = (Number) (array ? Array.get(arguments[0], i) : arguments[i]);
            BigInteger n = BigInteger.valueOf(value.longValue()).abs();
            BigInteger gcd = result.gcd(n);
            result = lcm ? result.divide(gcd).multiply(n) : gcd;
        }
        return result.longValueExact();
    }

    private static double number(Object value) {
        return ((Number) value).doubleValue();
    }

    private static Object describe(Object value) {
        if (value == null || value instanceof Boolean || value instanceof Byte || value instanceof Short
                || value instanceof Integer || value instanceof Long) return value;
        if (value instanceof Double || value instanceof Float) {
            double number = ((Number) value).doubleValue();
            if (Double.isNaN(number)) return "NaN";
            if (number == Double.POSITIVE_INFINITY) return "+Infinity";
            if (number == Double.NEGATIVE_INFINITY) return "-Infinity";
            if (Double.doubleToRawLongBits(number) == Long.MIN_VALUE) return "-0";
            return number;
        }
        if (value instanceof String || value instanceof Character || value instanceof Enum) {
            String text = value.toString();
            return text.length() <= 256 ? text : fields("characters", text.length(), "sha256", FuzzTestJson.sha256(text));
        }
        if (value.getClass().isArray()) {
            int length = Array.getLength(value);
            if (value instanceof byte[] || length > 12) return fields("type", value.getClass().getTypeName(), "length", length);
            List<Object> items = new ArrayList<>(length);
            for (int i = 0; i < length; i++) items.add(describe(Array.get(value, i)));
            return items;
        }
        if (value instanceof Collection) return fields("type", "Collection", "size", ((Collection<?>) value).size());
        return fields("type", value.getClass().getName());
    }
}
