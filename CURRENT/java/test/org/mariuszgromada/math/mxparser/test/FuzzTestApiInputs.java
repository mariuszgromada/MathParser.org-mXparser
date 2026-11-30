package org.mariuszgromada.math.mxparser.test;

import org.mariuszgromada.math.mxparser.Argument;
import org.mariuszgromada.math.mxparser.CalcStepsRegister;
import org.mariuszgromada.math.mxparser.Constant;
import org.mariuszgromada.math.mxparser.EvaluationContext;
import org.mariuszgromada.math.mxparser.Expression;
import org.mariuszgromada.math.mxparser.Function;
import org.mariuszgromada.math.mxparser.LaTeX;
import org.mariuszgromada.math.mxparser.MathJSON;
import org.mariuszgromada.math.mxparser.PrimitiveElement;
import org.mariuszgromada.math.mxparser.RecursiveArgument;
import org.mariuszgromada.math.mxparser.SerializationUtils;
import org.mariuszgromada.math.mxparser.StringModel;
import org.mariuszgromada.math.mxparser.StringResources;
import org.mariuszgromada.math.mxparser.mXparser;
import org.mariuszgromada.math.mxparser.mathcollection.Calculus;
import org.mariuszgromada.math.mxparser.mathcollection.MathConstants;
import org.mariuszgromada.math.mxparser.mathcollection.PrimesCache;
import org.mariuszgromada.math.mxparser.mathcollection.Units;
import org.mariuszgromada.math.mxparser.parsertokens.ConstantValue;
import org.mariuszgromada.math.mxparser.parsertokens.KeyWord;
import org.mariuszgromada.math.mxparser.parsertokens.RandomVariable;
import org.mariuszgromada.math.mxparser.parsertokens.Token;
import org.mariuszgromada.math.mxparser.parsertokens.Unit;

import java.io.IOException;
import java.io.Serializable;
import java.lang.reflect.Array;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Locale;
import java.util.Random;
import java.util.Set;
import java.util.function.DoubleSupplier;
import java.util.function.Supplier;

import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.require;

/** Bounded inputs for public API signatures. File and mutable library state belong to a single case. */
final class FuzzTestApiInputs implements AutoCloseable {
    private static final Set<Class<?>> PARAMETERS = new HashSet<>(Arrays.asList(
            String.class, Object.class, Serializable.class, List.class, Locale.class, Random.class, DoubleSupplier.class,
            Supplier.class, Expression.class, Argument.class, Constant.class, Function.class, PrimitiveElement.class,
            CalcStepsRegister.class, Token.class, KeyWord.class, MathJSON.ImportOptions.class, StringResources.class,
            PrimesCache.class));
    private static final Set<Class<?>> RECEIVERS = new HashSet<>(Arrays.asList(
            Argument.class, Constant.class, Expression.class, Function.class, RecursiveArgument.class,
            PrimitiveElement.class, EvaluationContext.class, PrimesCache.class, CalcStepsRegister.class, Token.class,
            LaTeX.Result.class, LaTeX.Diagnostic.class, MathJSON.Result.class, MathJSON.Diagnostic.class,
            MathJSON.ImportOptions.class, StringResources.class));
    private static final Set<String> CANCELLATION = new HashSet<>(Arrays.asList(
            "cancelCalculation", "isCalculationCancelled", "releaseCancellationTokenId",
            "reserveCancellationTokenId", "resetCalculationCancellation"));
    private static final Set<String> DISCRETE_MATH = new HashSet<>(Arrays.asList(
            "bellNumber", "eulerNumber", "factorial", "factorialFalling", "factorialRising", "binomCoeff",
            "numberOfPermutations", "bernoulliNumber", "Stirling1Number", "Stirling2Number", "worpitzkyNumber",
            "ordinaryHarmonicNumber", "generalizedHarmonicNumber", "fibonacciNumber", "lucasNumber"));
    private static final String CANCEL_SUFFIX = "WithCancel";

    private final Method method;
    private final String name;
    private final String operation;
    private final int inputs;
    private final Class<?> owner;
    private final int sample;
    private final int originalThreads;
    private final Path caseFiles;
    private Argument argument;
    private Constant constant;
    private Function function;
    private int cancellation = -1;
    private boolean sampleEntered;
    private Path file;

    FuzzTestApiInputs(Method method, int sample, Path caseFiles) {
        this.method = method;
        name = method.getName();
        boolean withCancel = name.endsWith(CANCEL_SUFFIX);
        operation = withCancel ? name.substring(0, name.length() - CANCEL_SUFFIX.length()) : name;
        inputs = method.getParameterCount() - (withCancel ? 1 : 0);
        owner = method.getDeclaringClass();
        this.sample = sample;
        this.caseFiles = caseFiles;
        originalThreads = owner == mXparser.class && name.endsWith("ThreadsNumber") ? mXparser.getThreadsNumber() : -1;
    }

    static void validate(Method method) {
        require(Modifier.isStatic(method.getModifiers()) || RECEIVERS.contains(method.getDeclaringClass()),
                "Missing API receiver fixture for " + method);
        Class<?>[] parameters = method.getParameterTypes();
        if (method.getName().endsWith(CANCEL_SUFFIX)) {
            require(parameters.length > 0 && parameters[parameters.length - 1] == int.class,
                    "Expected a trailing cancel ID in " + method);
        }
        for (Class<?> parameter : parameters) {
            Class<?> component = parameter.isArray() ? parameter.getComponentType() : parameter;
            require(component.isPrimitive() || PARAMETERS.contains(component), "Missing API argument fixture for " + method);
        }
    }

    Object receiver() {
        if (Modifier.isStatic(method.getModifiers())) return null;
        if (owner == Expression.class) return new Expression("x+c+f(2)", x(), c(), f());
        if (owner == Argument.class || owner == PrimitiveElement.class) return new Argument("a=x+c+f(2)", x(), c(), f());
        if (owner == Constant.class) return c();
        if (owner == Function.class) return new Function("g(t)=t+x+c+f(2)", x(), c(), f());
        if (owner == RecursiveArgument.class) {
            RecursiveArgument recursive = new RecursiveArgument("r(n)=n+r(n-1)");
            recursive.addBaseCase(0, 0);
            return recursive;
        }
        if (owner == Token.class) return token();
        if (owner == PrimesCache.class) return new PrimesCache(31 + sample);
        if (owner == EvaluationContext.class) return EvaluationContext.numericalWork();
        if (owner == StringResources.class) return StringResources.languageEnglish();
        if (owner == CalcStepsRegister.class) {
            CalcStepsRegister steps = new CalcStepsRegister();
            square().calculate(steps);
            return steps;
        }
        if (owner == LaTeX.Result.class) return LaTeX.importExpression(name.equals("getValue") ? "2+3" : "(");
        if (owner == MathJSON.Result.class) return MathJSON.importExpression(name.equals("getValue") ? "2" : "[");
        if (owner == LaTeX.Diagnostic.class) return LaTeX.importExpression("(").getError();
        if (owner == MathJSON.Diagnostic.class) return MathJSON.importExpression("[").getError();
        if (owner == MathJSON.ImportOptions.class) return MathJSON.ImportOptions.defaults();
        throw new IllegalArgumentException("Missing API receiver fixture for " + method);
    }

    Object call(Object receiver, Object[] args) throws ReflectiveOperationException {
        if (owner == EvaluationContext.class && name.equals("calculateSample")) {
            Expression expression = (Expression) args[0];
            int cancelId = (Integer) args[1];
            return EvaluationContext.calculateNumerical(expression, () -> {
                sampleEntered = true;
                return EvaluationContext.current().calculateSample(expression, cancelId);
            });
        }
        return method.invoke(receiver, args);
    }

    Object[] arguments() throws IOException {
        if (owner == SerializationUtils.class && (name.startsWith("serialize") || name.startsWith("deserialize"))) {
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
        }
        if (owner.getSimpleName().equals("ProbabilityDistributions")) mXparser.setRandomGenerator(new Random(sample));
        Class<?>[] types = method.getParameterTypes();
        Object[] values = new Object[types.length];
        for (int i = 0; i < values.length; i++) values[i] = argument(types[i], i);
        return values;
    }

    private Object argument(Class<?> type, int index) throws IOException {
        if (type.isArray()) return array(type.getComponentType(), index);
        if (type == String.class) return text(index);
        if (type == boolean.class) return (sample + index) % 2 == 0;
        if (type == char.class) return (char) ('a' + sample - 1);
        if (type == int.class) return whole(index);
        if (type == long.class) return (long) whole(index);
        if (type == short.class) return (short) whole(index);
        if (type == byte.class) return (byte) whole(index);
        if (type == float.class) return (float) decimal(index);
        if (type == double.class) return decimal(index);
        if (type == Expression.class) return operation.equals("solveBrent") ? new Expression("x-" + sample, x()) : square();
        if (type == Argument.class) return x();
        if (type == Constant.class) return c();
        if (type == Function.class) return f();
        if (type == PrimitiveElement.class) return c();
        if (type == CalcStepsRegister.class) return new CalcStepsRegister();
        if (type == Token.class) return token();
        if (type == KeyWord.class) return new KeyWord("f", "sample", 1, "f(x)", "", 1);
        if (type == PrimesCache.class) return new PrimesCache(31 + sample);
        if (type == Locale.class) return sample % 2 == 0 ? Locale.ENGLISH : Locale.FRENCH;
        if (type == Random.class) return new Random(sample * 31L + index);
        if (type == StringResources.class) return StringResources.languageEnglish();
        if (type == MathJSON.ImportOptions.class) return MathJSON.ImportOptions.defaults();
        if (type == DoubleSupplier.class) return (DoubleSupplier) () -> sample * sample;
        if (type == Supplier.class) return (Supplier<double[]>) () -> new double[]{sample, sample + 1};
        if (type == Object.class || type == Serializable.class) return payload();
        if (type == List.class) {
            if (name.equals("addConstants")) return Collections.singletonList(c());
            if (name.equals("arrayList2double")) return Arrays.asList((double) sample, (double) sample + 1);
            return Collections.singletonList(token());
        }
        throw new IllegalArgumentException("Missing API argument fixture for " + method);
    }

    private Object array(Class<?> element, int index) throws IOException {
        if (element == byte.class) return SerializationUtils.serializeToBytes(payload());
        if (element == double.class) {
            if (operation.equals("fractionToString")) return new double[]{1, sample, 2};
            if (operation.equals("calculate") || owner == Function.class) return new double[]{sample};
            if (operation.equals("convOthBase2Decimal")) return inputs == 1 ? new double[]{base(), 1, 0, 1} : new double[]{1, 0, 1};
            return new double[]{sample, -2, 3};
        }
        if (element == int.class) {
            return operation.equals("convOthBase2Decimal") && inputs == 1 ? new int[]{base(), 1, 0, 1} : new int[]{1, 0, 1};
        }
        if (element == long.class) return new long[]{sample, 2, 3};
        if (element == String.class) {
            if (name.equals("defineFunction")) return new String[]{"t"};
            if (name.equals("defineArguments")) return new String[]{"y" + sample, "z" + sample};
            if (name.contains("Constants")) return new String[]{"c"};
            if (name.contains("Functions")) return new String[]{"f"};
            if (name.endsWith("BuiltinTokens")) return new String[]{"sin"};
            return new String[]{"x"};
        }
        if (element == PrimitiveElement.class && name.startsWith("import")) return new PrimitiveElement[]{x(), c()};
        Object value = argument(element, index);
        Object array = Array.newInstance(element, 1);
        Array.set(array, 0, value);
        return array;
    }

    private int whole(int index) {
        if (index == inputs || operation.equals("calculateSample")) return 0;
        if (owner == mXparser.class && CANCELLATION.contains(name)) {
            cancellation = name.equals("reserveCancellationTokenId") ? sample + 128 : mXparser.acquireCancellationTokenId();
            return cancellation;
        }
        if ((owner == Argument.class || owner == Expression.class || owner == Function.class)
                && (operation.startsWith("getArgument") || operation.startsWith("getConstant")
                || operation.startsWith("getFunction") || operation.equals("getParameterName") || operation.equals("setArgumentValue"))) return 0;
        if (operation.equals("wait")) return 0;
        if (operation.equals("initPrimesCache")) return 31 + sample;
        if (operation.equals("setThreadsNumber")) return 1 + sample % 2;
        if (operation.equals("convOthBase2Decimal") || operation.equals("formatNumberInBase")) return base();
        if (operation.equals("convDecimal2OthBase")) return index == 1 ? base() : 0;
        if (operation.equals("polevl") || operation.equals("p1evl")) return 2;
        if (operation.equals("numberToAsciiString")) return sample == 1 ? 7 : 65 + sample;
        if (owner == RecursiveArgument.class) return sample;
        if (owner == MathConstants.class) return sample % 2 == 0 ? ConstantValue.PI_ID : ConstantValue.EULER_ID;
        if (owner == Units.class) return sample % 2 == 0 ? Unit.METRE_ID : Unit.KILOMETRE_ID;
        if (operation.equals("getRandomVariableValue")) return RandomVariable.UNIFORM_ID;
        if (operation.equals("digitAtPosition")) {
            if (index == 0) return 123 + sample;
            return index == 1 ? 1 + sample % 2 : base();
        }
        if (operation.equals("numberOfDigits")) return index == 0 ? 123 + sample : base();
        if (DISCRETE_MATH.contains(operation)) return index == 0 ? 4 + sample % 4 : 1 + sample % 3;
        if (owner == Calculus.class) return calculusWhole(index);
        return 2 + (sample + index) % 5;
    }

    private double decimal(int index) {
        if (operation.equals("getFunctionValues")) return index == 3 ? 3 : 1;
        if (operation.equals("getFunctionValue")) return sample;
        if (operation.equals("convOthBase2Decimal")) return base();
        if (operation.equals("numberToAsciiString")) return whole(index);
        if (operation.equals("convDecimal2OthBase") || operation.equals("formatNumberInBase")
                || operation.equals("numberToHexString")) return 65 + sample;
        if (owner == Calculus.class) return calculusDecimal(index);
        if (owner == RecursiveArgument.class) return sample;
        if (inputs == 5 && method.getParameterTypes()[0] == Expression.class) return index == 3 ? 2 + sample % 4 : 1;
        if (owner.getSimpleName().equals("NumberTheory")) {
            if (operation.equals("decimalDigitAtPosition")) return index == 0 ? 123 + sample : sample % 3 + 1;
            return whole(index);
        }
        if (DISCRETE_MATH.contains(operation)) return whole(index);
        if (owner.getSimpleName().equals("ProbabilityDistributions") && operation.startsWith("qnt") && index == 0) return sample / 10.0;
        if (operation.equals("asin") || operation.equals("acos")) return (sample - 4) / 8.0;
        double amount = 0.5 + (sample + index) * 0.125;
        return operation.equals("abs") && sample % 2 == 0 ? -amount : amount;
    }

    private int base() {
        return 2 + sample % 7;
    }

    private int calculusWhole(int index) {
        if (operation.equals("derivative") && index == 3 || operation.equals("derivativeNth") && index == 4) {
            return sample % 2 == 0 ? Calculus.GENERAL_DERIVATIVE : Calculus.RIGHT_DERIVATIVE;
        }
        return 10 + sample;
    }

    private double calculusDecimal(int index) {
        switch (operation) {
            case "integralTrapezoid":
                if (index == 2) return 1;
                return index == 3 ? 2 + sample % 4 : 1e-5;
            case "derivative":
                return index == 2 ? sample : 1e-5;
            case "derivativeNth":
                if (index == 1) return 1 + sample % 3;
                return index == 3 ? sample : 1e-5;
            case "solveBrent":
                if (index == 2) return 0;
                if (index == 3) return sample + 1;
                if (index == 4) return 1e-8;
                return sample <= 4 ? 20 : 80;
            default:
                return 0.5 + sample * 0.125;
        }
    }

    private String text(int index) throws IOException {
        if (owner.getSimpleName().equals("License")) return sample % 2 == 0 ? "" : " ";
        if (owner == SerializationUtils.class) {
            if (name.equals("deserializeFromString")) return SerializationUtils.serializeToString(payload());
            if (file == null) file = Files.createTempFile(caseFiles, "mxparser-fuzz-", ".bin");
            if (name.equals("deserializeFromFile")) SerializationUtils.serializeToFile(payload(), file.toString());
            return file.toString();
        }
        if (owner == LaTeX.class) return latex();
        if (owner == MathJSON.class) return name.equals("importDefinition") ? "[\"Declare\",\"y\"," + sample + "]"
                : "[\"Add\", \"x\", " + sample + "]";
        if (owner.isEnum()) return new String[]{"Expression", "Argument", "Function", "Unknown"}[(sample - 1) % 4];
        if (name.startsWith("getHelp") || name.equals("consolePrintHelp")) return helpText(index);
        if (name.equals("regexMatch")) return index == 0 ? "x" + sample : "[a-z][0-9]";
        if (name.equals("countLines")) return "line" + sample + (sample % 2 == 0 ? "\r\n" : "\n") + "last";
        if (name.equals("countOccurrences")) return index == 0 ? "x" + sample + "+x" : "x";
        if (name.equals("hexString2AsciiString")) return sample % 2 == 0 ? "4142" : "4344";
        if (operation.equals("convOthBase2Decimal")) return inputs == 1 ? "b2.101" : "101";
        if (name.equals("changeLanguageTo") || name.equals("bestMatchingLanguage")) return sample % 2 == 0 ? "en" : "pl";
        if (name.equals("modifyBuiltinToken")) return index == 0 ? "sin" : index == 1 ? "sin" + sample : payload();
        if (name.equals("setFunction")) return "g(t)=t+" + sample;
        if (name.equals("defineFunction")) return index == 0 ? "h" + sample : "t+" + sample;
        if (name.equals("setExpressionString") || name.equals("setArgumentExpressionString")) return "x+" + sample;
        if (name.equals("defineConstant") || name.equals("setConstantName")) return "k" + sample;
        if (name.equals("defineArgument") || name.equals("setArgumentName") || name.equals("setFunctionName")) return "y" + sample;
        if (name.startsWith("getConstant")) return "c";
        if (name.startsWith("getFunction")) return "f";
        if (name.startsWith("getArgument") || name.equals("setArgumentValue")) return "x";
        if (name.equals("getKeyWords")) return "sin";
        return payload();
    }

    private String helpText(int index) {
        boolean csv = name.equals("getHelpAsCsv");
        Class<?>[] types = method.getParameterTypes();
        if (csv && types.length > 1) {
            if (types.length == 4 && index == 0) return "sin";
            return index == types.length - 3 ? "\"" : ";";
        }
        return index == 0 ? "sin" : payload();
    }

    private String latex() {
        switch (name) {
            case "importArgument": return "y=" + sample;
            case "importConstant": return "k=" + sample;
            case "importFunction": return "g(t)=t+" + sample;
            case "importDefinition": return "y=" + sample;
            default: return "2x+" + sample;
        }
    }

    String payload() {
        return "fuzz-" + sample;
    }

    int sample() {
        return sample;
    }

    boolean sampleEntered() {
        return sampleEntered;
    }

    Object reportInput(Object input) {
        return file != null && file.toString().equals(input) ? "<case-file>" : input;
    }

    String getDescription(Object receiver) {
        if (owner == Argument.class) return ((Argument) receiver).getDescription();
        if (owner == Constant.class) return ((Constant) receiver).getDescription();
        if (owner == Function.class) return ((Function) receiver).getDescription();
        return ((Expression) receiver).getDescription();
    }

    void returned(Object result) {
        if (owner == mXparser.class && name.equals("acquireCancellationTokenId")) cancellation = (Integer) result;
        if (owner == mXparser.class && name.equals("releaseCancellationTokenId")) cancellation = -1;
    }

    private Argument x() {
        if (argument == null) argument = new Argument("x", sample);
        return argument;
    }

    private Constant c() {
        if (constant == null) constant = new Constant("c", 2);
        return constant;
    }

    private Function f() {
        if (function == null) function = new Function("f(t)=t+1");
        return function;
    }

    private Expression square() {
        return new Expression("x*x", x());
    }

    private Token token() {
        return Token.makeNumberToken(sample, 0);
    }

    @Override
    public void close() throws IOException {
        if (file != null) Files.deleteIfExists(file);
        if (cancellation >= 0) mXparser.releaseCancellationTokenId(cancellation);
        if (originalThreads > 0) mXparser.setThreadsNumber(originalThreads);
        if (owner == SerializationUtils.class) SerializationUtils.disableBinarySerialization();
        if (owner == StringModel.class || owner == mXparser.class && name.startsWith("changeLanguage")) StringModel.setDefaultEnglishStringResources();
        if (owner == mXparser.class && (name.endsWith("BuiltinToken") || name.endsWith("BuiltinTokens"))) {
            mXparser.unremoveAllBuiltinTokens();
            mXparser.unmodifyAllBuiltinTokens();
        }
        if (owner == mXparser.class && name.contains("PrimesCache")) mXparser.setNoPrimesCache();
        mXparser.resetConsoleOutput();
        if (owner == mXparser.class && name.endsWith("Prefix")) {
            mXparser.setDefaultConsolePrefix();
            mXparser.setDefaultConsoleOutputPrefix();
        }
    }
}
