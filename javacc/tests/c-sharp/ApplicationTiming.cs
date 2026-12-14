using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading;
using org.mariuszgromada.math.mxparser;

/** A warmed A/B of fresh, reused and invalid expression inputs through the public entry points. */
public static class ApplicationTiming {
    private static readonly string[] SHORT = {"1+1", "sin(x)", "π+√2", "f(2*x,3)", "x+", "2+3)", "1++2", "sin("};
    private static readonly string[] LONG = {repeated("1+", 200) + "x", repeated("1+", 200),
        repeated("f(", 96) + "x" + repeated(")", 96), repeated("1+2√a√f(1,", 96) + "x" + repeated(")", 95)};
    private static readonly string[] NUMERIC = {"x+1", "sin(x)", "π+√2+x", "(x+2)*3"};
    private static long sink;

    public static void Main(string[] args) {
        measure("fresh checkLexSyntax", 40000, () => validate(SHORT, 40000, true));
        measure("reuse checkLexSyntax", 40000, () => validate(SHORT, 40000, false));
        measure("long checkLexSyntax", 3000, () => validate(LONG, 3000, false));
        measure("first calculate", 16000, () => calculate(16000, true));
        measure("subsequent calculate", 16000, () => calculate(16000, false));
    }

    private static string repeated(string part, int count) {
        StringBuilder text = new StringBuilder(part.Length * count);
        for (int i = 0; i < count; i++) text.Append(part);
        return text.ToString();
    }

    private static void measure(string name, int count, Func<long> operation) {
        long expected = operation();
        for (int i = 0; i < 3; i++) Interlocked.Exchange(ref sink, operation());
        long[] times = new long[7];
        for (int i = 0; i < times.Length; i++) {
            long start = Stopwatch.GetTimestamp();
            long current = operation();
            times[i] = Stopwatch.GetTimestamp() - start;
            if (current != expected) throw new InvalidOperationException("Unstable result for " + name);
        }
        Array.Sort(times);
        double nanos = 1e9 / Stopwatch.Frequency / count;
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} {1:F1} ns/op [{2:F1}, {3:F1}], result {4}",
                name, times[3] * nanos, times[0] * nanos, times[6] * nanos, expected));
    }

    private static int validate(string[] inputs, int count, bool fresh) {
        Expression expression = new Expression(inputs[0]);
        expression.disableAttemptToFixExpStrMode();
        int accepted = 0;
        for (int i = 0; i < count; i++) {
            string text = inputs[i % inputs.Length];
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

    private static long calculate(int count, bool fresh) {
        Argument argument = new Argument("x", 0);
        Expression[] expressions = new Expression[NUMERIC.Length];
        for (int i = 0; i < NUMERIC.Length; i++) expressions[i] = new Expression(NUMERIC[i], argument);
        double sum = 0;
        for (int i = 0; i < count; i++) {
            int index = i % NUMERIC.Length;
            argument.setArgumentValue(i % 41);
            Expression expression = fresh ? new Expression(NUMERIC[index], argument) : expressions[index];
            double result = expression.calculate();
            if (double.IsNaN(result)) throw new InvalidOperationException(NUMERIC[index]);
            sum += result;
        }
        return BitConverter.DoubleToInt64Bits(sum);
    }
}
