using System;
using System.Diagnostics;
using System.Globalization;
using org.mariuszgromada.math.mxparser.syntaxchecker;

public static class Timing {
    private static readonly string[] INPUTS = {"1+1", "sin(x)", "π+√2", "f(2*x,3)", "x+", "2+3)", "1++2", "sin("};
    private static volatile int sink;

    public static void Main(string[] args) {
        SyntaxChecker checker = new SyntaxChecker();
        for (int i = 0; i < 3; i++) sink = validate(checker);
        long[] times = new long[7];
        int accepted = 0;
        for (int i = 0; i < times.Length; i++) {
            long start = Stopwatch.GetTimestamp();
            int current = validate(checker);
            times[i] = Stopwatch.GetTimestamp() - start;
            accepted += current;
        }
        Array.Sort(times);
        double nanos = 1e9 / Stopwatch.Frequency / 80000;
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture,
                "direct validate {0:F1} ns/op [{1:F1}, {2:F1}], {3} accepted",
                times[3] * nanos, times[0] * nanos, times[6] * nanos, accepted));
    }

    private static int validate(SyntaxChecker checker) {
        int accepted = 0;
        for (int i = 0; i < 80000; i++) {
            if (checker.Validate(INPUTS[i % INPUTS.Length]).status == SyntaxChecker.Status.OK) accepted++;
        }
        return accepted;
    }
}
