import java.util.Arrays;
import java.util.function.LongSupplier;
import org.mariuszgromada.math.mxparser.Argument;
import org.mariuszgromada.math.mxparser.Expression;

/** A warmed A/B of fresh, reused and invalid expression inputs through the public entry points. */
public final class ApplicationTiming {
    private static final String[] SHORT = {"1+1", "sin(x)", "π+√2", "f(2*x,3)", "x+", "2+3)", "1++2", "sin("};
    private static final String[] LONG = {repeated("1+", 200) + "x", repeated("1+", 200),
        repeated("f(", 96) + "x" + repeated(")", 96), repeated("1+2√a√f(1,", 96) + "x" + repeated(")", 95)};
    private static final String[] NUMERIC = {"x+1", "sin(x)", "π+√2+x", "(x+2)*3"};
    private static volatile long sink;

    public static void main(String[] args) {
        measure("fresh checkLexSyntax", 40000, () -> validate(SHORT, 40000, true));
        measure("reuse checkLexSyntax", 40000, () -> validate(SHORT, 40000, false));
        measure("long checkLexSyntax", 3000, () -> validate(LONG, 3000, false));
        measure("first calculate", 16000, () -> calculate(16000, true));
        measure("subsequent calculate", 16000, () -> calculate(16000, false));
    }

    private static String repeated(String part, int count) {
        StringBuilder text = new StringBuilder(part.length() * count);
        for (int i = 0; i < count; i++) text.append(part);
        return text.toString();
    }

    private static void measure(String name, int count, LongSupplier operation) {
        long expected = operation.getAsLong();
        for (int i = 0; i < 3; i++) sink = operation.getAsLong();
        long[] times = new long[7];
        for (int i = 0; i < times.length; i++) {
            long start = System.nanoTime();
            long current = operation.getAsLong();
            times[i] = System.nanoTime() - start;
            if (current != expected) throw new AssertionError("Unstable result for " + name);
        }
        Arrays.sort(times);
        System.out.printf(java.util.Locale.ROOT, "%s %.1f ns/op [%.1f, %.1f], result %d%n", name,
                (double) times[3] / count, (double) times[0] / count, (double) times[6] / count, expected);
    }

    private static int validate(String[] inputs, int count, boolean fresh) {
        Expression expression = new Expression(inputs[0]);
        expression.disableAttemptToFixExpStrMode();
        int accepted = 0;
        for (int i = 0; i < count; i++) {
            String text = inputs[i % inputs.length];
            if (fresh) {
                expression = new Expression(text);
                expression.disableAttemptToFixExpStrMode();
            } else {
                expression.setExpressionString(text);
            }
            if (expression.checkLexSyntax()) accepted++;
        }
        return accepted;
    }

    private static long calculate(int count, boolean fresh) {
        Argument argument = new Argument("x", 0);
        Expression[] expressions = new Expression[NUMERIC.length];
        for (int i = 0; i < NUMERIC.length; i++) expressions[i] = new Expression(NUMERIC[i], argument);
        double sum = 0;
        for (int i = 0; i < count; i++) {
            int index = i % NUMERIC.length;
            argument.setArgumentValue(i % 41);
            Expression expression = fresh ? new Expression(NUMERIC[index], argument) : expressions[index];
            double result = expression.calculate();
            if (Double.isNaN(result)) throw new AssertionError(NUMERIC[index]);
            sum += result;
        }
        return Double.doubleToLongBits(sum);
    }
}
