package org.mariuszgromada.math.mxparser.syntaxchecker;

import java.util.Arrays;
import java.util.Locale;

public final class Timing {
    private static final String[] INPUTS = {"1+1", "sin(x)", "π+√2", "f(2*x,3)", "x+", "2+3)", "1++2", "sin("};
    private static volatile int sink;

    public static void main(String[] args) {
        SyntaxChecker checker = new SyntaxChecker();
        for (int i = 0; i < 3; i++) sink = validate(checker);
        long[] times = new long[7];
        int accepted = 0;
        for (int i = 0; i < times.length; i++) {
            long start = System.nanoTime();
            int current = validate(checker);
            times[i] = System.nanoTime() - start;
            accepted += current;
        }
        Arrays.sort(times);
        System.out.printf(Locale.ROOT, "direct validate %.1f ns/op [%.1f, %.1f], %d accepted%n",
                times[3] / 80000.0, times[0] / 80000.0, times[6] / 80000.0, accepted);
    }

    private static int validate(SyntaxChecker checker) {
        int accepted = 0;
        for (int i = 0; i < 80000; i++) {
            if (checker.validate(INPUTS[i % INPUTS.length]).status == SyntaxChecker.Status.OK) accepted++;
        }
        return accepted;
    }
}
