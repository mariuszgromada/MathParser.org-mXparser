package org.mariuszgromada.math.mxparser.test;

import org.mariuszgromada.math.mxparser.Argument;
import org.mariuszgromada.math.mxparser.ArgumentExtension;
import org.mariuszgromada.math.mxparser.Constant;
import org.mariuszgromada.math.mxparser.Expression;
import org.mariuszgromada.math.mxparser.Function;
import org.mariuszgromada.math.mxparser.FunctionExtension;
import org.mariuszgromada.math.mxparser.FunctionExtensionVariadic;
import org.mariuszgromada.math.mxparser.PrimitiveElement;
import org.mariuszgromada.math.mxparser.RecursiveArgument;

import java.lang.reflect.Constructor;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Modifier;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Random;

import static org.mariuszgromada.math.mxparser.test.FuzzTestJson.fields;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.integer;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.require;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.string;

/** Reproducible main-package constructor profiles and independent expectations. */
final class FuzzTestConstructors {
    private static final List<String> TEXT_PROFILES = Arrays.asList("valid", "boundary", "reject", "raw");
    private static final Map<String, Constructor<?>> CONSTRUCTORS = new HashMap<>();
    private static final int[] RAW_ALPHABET = ("xyzXYZ019_.*+-/()[]=,;\r\n\t \0"
            + "\u00e9e\u0301\u03c0\u03b1\u4e2d\u00d7\u2212\u221a\ud83d\ude00\ufffd").codePoints().toArray();

    private FuzzTestConstructors() { }

    static List<String> profiles(Constructor<?> constructor) {
        for (Class<?> type : constructor.getParameterTypes()) {
            if (type == String.class || type == String[].class) return TEXT_PROFILES;
        }
        return Collections.singletonList("object");
    }

    static void validate(Map<String, Object> step) {
        Constructor<?> constructor = resolve(step);
        require(profiles(constructor).contains(string(step.get("profile"))), "Invalid constructor profile");
        require(!Modifier.isAbstract(constructor.getDeclaringClass().getModifiers()),
                "No constructor fixture for abstract type: " + constructor);
        for (Class<?> type : constructor.getParameterTypes()) {
            require(type == String.class || type == String[].class || type == PrimitiveElement[].class
                    || type == Argument.class || type == ArgumentExtension.class || type == FunctionExtension.class
                    || type == FunctionExtensionVariadic.class || type == int.class || type == double.class || type == boolean.class,
                    "Missing constructor argument fixture for " + constructor);
        }
    }

    private static Constructor<?> resolve(Map<String, Object> step) {
        String owner = string(step.get("owner"));
        String signature = string(step.get("signature"));
        String key = owner + signature;
        Constructor<?> cached = CONSTRUCTORS.get(key);
        if (cached != null) return cached;
        require(FuzzTestApi.mainOwner(owner), "Constructor owner is outside the main library package: " + owner);
        Class<?> type = FuzzTestApi.load(owner);
        require(FuzzTestApi.publicType(type), "Inaccessible constructor type: " + owner);
        for (Constructor<?> candidate : type.getDeclaredConstructors()) {
            if (FuzzTestApi.publicConstructor(candidate) && signature.equals(FuzzTestApi.descriptor(candidate))) {
                CONSTRUCTORS.put(key, candidate);
                return candidate;
            }
        }
        throw new IllegalArgumentException("Unknown public constructor: " + key);
    }

    static boolean invoke(Map<String, Object> step, Map<String, Object> observation) throws Throwable {
        Constructor<?> constructor = resolve(step);
        String profile = string(step.get("profile"));
        observation.put("api", fields("owner", step.get("owner"), "member", "<init>", "signature", step.get("signature")));
        observation.put("profile", profile);
        observation.put("phase", "fixture");
        Fixture fixture = new Fixture(constructor, profile, integer(step.get("value")));
        Object[] arguments = fixture.arguments();
        List<Object> inputs = new ArrayList<>(arguments.length);
        for (Object value : arguments) inputs.add(describeArgument(value));
        observation.put("arguments", inputs);
        observation.put("phase", "call");
        Object instance;
        try {
            instance = constructor.newInstance(arguments);
        } catch (InvocationTargetException failure) {
            observation.put("invoked", true);
            throw failure.getCause();
        }
        observation.put("invoked", true);
        observation.put("phase", "oracle");
        return fixture.check(instance, observation);
    }

    private static Object describeArgument(Object argument) {
        if (argument == null || argument instanceof String || argument instanceof Number || argument instanceof Boolean) return argument;
        if (argument instanceof String[]) return Arrays.asList((String[]) argument);
        if (argument instanceof PrimitiveElement[]) {
            List<Object> items = new ArrayList<>();
            for (PrimitiveElement element : (PrimitiveElement[]) argument) items.add(describeArgument(element));
            return items;
        }
        if (argument instanceof Argument) {
            Argument item = (Argument) argument;
            return fields("type", "Argument", "name", item.getArgumentName(), "value", item.getArgumentValue());
        }
        if (argument instanceof FixedArgument) return fields("type", "ArgumentExtension", "value", ((FixedArgument) argument).value);
        if (argument instanceof FixedFunction) return fields("type", "FunctionExtension", "offset", ((FixedFunction) argument).offset);
        if (argument instanceof VariadicFunction) return fields("type", "FunctionExtensionVariadic", "offset", ((VariadicFunction) argument).offset);
        return fields("type", argument.getClass().getName());
    }

    private static final class Fixture {
        private final Class<?> owner;
        private final Class<?>[] types;
        private final String profile;
        private final Random random;
        private final int input;
        private final int offset;
        private final int coefficient;
        private final int probe;
        private final String name;
        private final String parameter;
        private String description;
        private double expected;
        private boolean checkDescription;
        private double[] functionParameters;
        private int invalidSlot = -1;

        Fixture(Constructor<?> constructor, String profile, long seed) {
            owner = constructor.getDeclaringClass();
            types = constructor.getParameterTypes();
            this.profile = profile;
            random = new Random(seed);
            input = random.nextInt(257) - 128;
            offset = random.nextInt(8193) - 4096;
            coefficient = 1 + random.nextInt(31);
            probe = 1 + random.nextInt(8);
            boolean boundary = profile.equals("boundary");
            name = identifier(boundary ? 33 + random.nextInt(225) : 2 + random.nextInt(24));
            String parameterName = identifier(boundary ? 11 + random.nextInt(53) : 2 + random.nextInt(14));
            // A function or recursive argument and its parameter must have distinct names.
            parameter = name.equals(parameterName) ? parameterName + "p" : parameterName;
        }

        private String identifier(int size) {
            StringBuilder result = new StringBuilder("zz");
            while (result.length() < size) {
                result.append((char) ('a' + random.nextInt(26)));
            }
            return result.toString();
        }

        Object[] arguments() {
            if (profile.equals("object")) {
                if (owner == PrimitiveElement.class) return new Object[]{input};
                if (owner == Expression.class) return new Object[]{dependencies()};
                return new Object[0];
            }
            Object[] result = validArguments();
            if (profile.equals("raw")) {
                for (int i = 0; i < result.length; i++) {
                    if (types[i] == String.class) result[i] = rawText();
                    if (types[i] == String[].class) result[i] = new String[]{rawText(), rawText()};
                }
            } else if (profile.equals("reject")) {
                reject(result);
            }
            return result;
        }

        private Object[] validArguments() {
            if (owner == Expression.class) return new Object[]{padded(formula()), dependencies()};
            if (owner == RecursiveArgument.class) {
                String body = parameter + "+" + name + "(" + parameter + "-1)";
                expected = offset + probe * (probe + 1) / 2.0;
                if (types.length == 2) return new Object[]{padded(name + "(" + parameter + ")=" + body), emptyDefinitions()};
                if (types.length == 3) return new Object[]{padded(name), body, parameter};
                return new Object[]{padded(name), body, new Argument(parameter, input), emptyDefinitions()};
            }
            if (types[1] == double.class) {
                expected = offset;
                if (types.length == 2) return new Object[]{padded(name), (double) offset};
                description = rawText();
                if (description == null) description = "";
                checkDescription = true;
                return new Object[]{padded(name), (double) offset, description};
            }
            if (types[1] == ArgumentExtension.class) {
                expected = offset;
                return new Object[]{padded(name), new FixedArgument(offset)};
            }
            if (types[1] == FunctionExtension.class || types[1] == FunctionExtensionVariadic.class) {
                expected = input + offset;
                functionParameters = new double[]{input};
                Object extension = types[1] == FunctionExtension.class ? new FixedFunction(parameter, offset) : new VariadicFunction(offset);
                return new Object[]{padded(name), extension};
            }
            String formula = formula();
            if (owner == Function.class) {
                if (types.length == 2) {
                    if ((profile.equals("valid") || profile.equals("boundary")) && random.nextBoolean()) {
                        functionParameters = new double[]{input, coefficient};
                        expected = input - 2 * coefficient + functionParameters.length + offset;
                        String body = "par(1)-2*par(2)+[npar]+(" + offset + ")";
                        return new Object[]{padded(name + "(...)=" + body), emptyDefinitions()};
                    }
                    functionParameters = new double[]{input};
                    return new Object[]{padded(name + "(" + parameter + ")=" + formula), emptyDefinitions()};
                }
                if (types[2] == String[].class) {
                    functionParameters = new double[]{input};
                    return new Object[]{padded(name), formula, new String[]{parameter}};
                }
                return new Object[]{padded(name), formula, dependencies()};
            }
            if (types.length == 2) return new Object[]{padded(name + "=" + formula), dependencies()};
            if (types[1] == boolean.class) return new Object[]{padded(name + "=" + formula), random.nextBoolean(), dependencies()};
            return new Object[]{padded(name), formula, dependencies()};
        }

        private String formula() {
            boolean boundary = profile.equals("boundary");
            final String multiplication = boundary && random.nextBoolean() ? "\u00d7" : "*";
            String result;
            switch (random.nextInt(4)) {
                case 0:
                    result = coefficient + multiplication + parameter;
                    expected = coefficient * input;
                    break;
                case 1:
                    result = parameter + "^2";
                    expected = input * input;
                    break;
                case 2:
                    result = "abs(" + parameter + ")";
                    expected = Math.abs(input);
                    break;
                default:
                    result = "min(" + parameter + "," + coefficient + ")";
                    expected = Math.min(input, coefficient);
                    break;
            }
            String join = boundary ? "\t+\t" : "+";
            StringBuilder text = new StringBuilder(result).append(join).append('(').append(offset).append(')');
            expected += offset;
            if (boundary) {
                int terms = 20 + random.nextInt(109);
                for (int i = 0; i < terms; i++) {
                    int term = random.nextInt(17) - 8;
                    text.append(join).append('(').append(term).append(')');
                    expected += term;
                }
                int depth = 1 + random.nextInt(48);
                StringBuilder wrapped = new StringBuilder();
                for (int i = 0; i < depth; i++) wrapped.append('(');
                wrapped.append(text);
                for (int i = 0; i < depth; i++) wrapped.append(')');
                return wrapped.toString();
            }
            return text.toString();
        }

        private void reject(Object[] args) {
            List<Integer> textSlots = new ArrayList<>();
            for (int i = 0; i < types.length; i++) {
                if (types[i] == String.class || types[i] == String[].class) textSlots.add(i);
            }
            invalidSlot = textSlots.get(random.nextInt(textSlots.size()));
            if (types[invalidSlot] == String[].class) {
                switch (random.nextInt(5)) {
                    case 0: args[invalidSlot] = null; break;
                    case 1: args[invalidSlot] = new String[0]; break;
                    case 2: args[invalidSlot] = new String[]{null}; break;
                    case 3: args[invalidSlot] = new String[]{"(" + parameter + ")"}; break;
                    default: args[invalidSlot] = new String[]{parameter, parameter}; break;
                }
                return;
            }
            if (random.nextInt(64) == 0 || owner == Constant.class && invalidSlot == 2) {
                args[invalidSlot] = null;
            } else {
                // Every nonblank choice is malformed as both a name and a formula.
                String[] invalid = {"", " \t\r\n ", ")(", "(1+", "\u0000)", "0" + name + "+)"};
                args[invalidSlot] = invalid[random.nextInt(invalid.length)];
            }
        }

        private String rawText() {
            int kind = random.nextInt(128);
            if (kind == 0) return null;
            if (kind == 1) return "";
            int length = kind < 12 ? 257 + random.nextInt(512) : 1 + random.nextInt(96);
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < length; i++) text.appendCodePoint(RAW_ALPHABET[random.nextInt(RAW_ALPHABET.length)]);
            return text.toString();
        }

        private String padded(String text) {
            return profile.equals("boundary") ? "\r\n\t" + text + "\t \r\n" : text;
        }

        private PrimitiveElement[] dependencies() {
            return new PrimitiveElement[]{new Argument(parameter, input)};
        }

        private PrimitiveElement[] emptyDefinitions() {
            return new PrimitiveElement[0];
        }

        boolean check(Object value, Map<String, Object> observation) {
            if (profile.equals("object")) {
                if (value instanceof Expression) {
                    Expression expression = (Expression) value;
                    expression.setExpressionString(parameter + "+" + "(" + offset + ")");
                    expected = input + offset;
                } else if (owner == PrimitiveElement.class) {
                    int actual = ((PrimitiveElement) value).getMyTypeId();
                    observation.put("expected", input);
                    observation.put("actual", actual);
                    return actual == input;
                } else {
                    observation.put("expected", owner.getName());
                    observation.put("actual", value.getClass().getName());
                    return owner.isInstance(value);
                }
            }
            if (value instanceof RecursiveArgument && !profile.equals("reject") && !profile.equals("raw")) {
                ((RecursiveArgument) value).addBaseCase(0, offset);
            }
            boolean syntax = syntax(value);
            observation.put("syntax", syntax);
            if (profile.equals("raw")) {
                observation.put("expected", "constructor and syntax check finish");
                return true;
            }
            if (profile.equals("reject")) {
                observation.put("invalidSlot", invalidSlot);
                observation.put("expectedSyntax", false);
                return !syntax;
            }
            observation.put("expectedSyntax", true);
            observation.put("expected", expected);
            if (!syntax) return false;
            double actual = calculate(value);
            observation.put("actual", Double.isFinite(actual) ? actual : Double.toString(actual));
            if (checkDescription) {
                String actualDescription = ((Constant) value).getDescription();
                observation.put("expectedDescription", description);
                observation.put("actualDescription", actualDescription);
                if (!description.equals(actualDescription)) return false;
            }
            return expected == actual;
        }

        private boolean syntax(Object value) {
            if (value instanceof Expression) return ((Expression) value).checkSyntax();
            if (value instanceof Argument) return ((Argument) value).checkSyntax();
            if (value instanceof Constant) return ((Constant) value).getSyntaxStatus();
            return ((Function) value).checkSyntax();
        }

        private double calculate(Object value) {
            if (value instanceof Expression) return ((Expression) value).calculate();
            if (value instanceof RecursiveArgument) return ((RecursiveArgument) value).getArgumentValue(probe);
            if (value instanceof Argument) return ((Argument) value).getArgumentValue();
            if (value instanceof Constant) return ((Constant) value).getConstantValue();
            Function function = (Function) value;
            return functionParameters == null ? function.calculate() : function.calculate(functionParameters);
        }
    }

    private static final class FixedArgument implements ArgumentExtension {
        private static final long serialVersionUID = 1L;
        private final int value;

        FixedArgument(int value) { this.value = value; }
        public double getArgumentValue() { return value; }
        public ArgumentExtension clone() { return new FixedArgument(value); }
    }

    private static final class FixedFunction implements FunctionExtension {
        private static final long serialVersionUID = 1L;
        private final String name;
        private final int offset;
        private double value;

        FixedFunction(String name, int offset) { this.name = name; this.offset = offset; }
        public int getParametersNumber() { return 1; }
        public String getParameterName(int index) { return index == 0 ? name : ""; }
        public void setParameterValue(int index, double value) { this.value = value; }
        public double calculate() { return value + offset; }
        public FunctionExtension clone() { return new FixedFunction(name, offset); }
    }

    private static final class VariadicFunction implements FunctionExtensionVariadic {
        private static final long serialVersionUID = 1L;
        private final int offset;

        VariadicFunction(int offset) { this.offset = offset; }
        public double calculate(double... values) {
            double result = offset;
            for (double value : values) result += value;
            return result;
        }
        public FunctionExtensionVariadic clone() { return new VariadicFunction(offset); }
    }
}
