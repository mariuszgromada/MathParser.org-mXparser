package org.mariuszgromada.math.mxparser.syntaxchecker;

import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.nio.charset.StandardCharsets;

public final class Check {
    public static void main(String[] args) throws Exception {
        if (args.length != 0 && args[0].equals("--images")) {
            for (int kind = 0; kind < 133; kind++) System.out.println(SyntaxChecker.tokenImage(kind));
            return;
        }
        SyntaxChecker checker = new SyntaxChecker();
        if (args.length != 0 && args[0].equals("--edges")) {
            edges(checker);
            return;
        }
        boolean lex = args.length == 0;
        BufferedReader in = new BufferedReader(new InputStreamReader(System.in, StandardCharsets.US_ASCII));
        String line;
        while ((line = in.readLine()) != null) {
            StringBuilder text = new StringBuilder();
            if (!line.isEmpty()) {
                for (String unit : line.split(" ")) text.append((char) Integer.parseInt(unit));
            }
            String input = text.toString();
            if (lex) System.out.print(tokens(checker, input));
            System.out.println(result(checker.validate(input)));
        }
    }

    private static String tokens(SyntaxChecker checker, String text) {
        checker.reset(text);
        StringBuilder out = new StringBuilder();
        while (checker.lex()) {
            out.append(checker.lexKind).append(',').append(checker.lexStart)
               .append(',').append(checker.lexEnd).append(':');
            for (int i = checker.lexStart; i < checker.lexEnd; i++) out.append((int) text.charAt(i)).append('/');
            out.append(';');
            if (checker.lexKind == 0) return out.toString();
        }
        return out.append(result(checker.error)).append(';').toString();
    }

    private static String result(SyntaxChecker.Result result) {
        switch (result.status) {
            case OK: return "OK";
            case LEXICAL: return "LEX," + result.offset16 + "," + (int) result.unit;
            case SYNTAX: return "SYN," + result.start16 + "," + result.end16 + ","
                    + result.encountered + "," + (result.hasExpected ? result.expected : -1);
            case NO_PROGRESS: return "NOP";
            default: return "DEPTH";
        }
    }

    private static void edges(SyntaxChecker checker) {
        for (String prefix : new String[] {"(", "f(", "1+2√a√f(1,", "1+2(1)√2√a√f(1,"}) {
            for (int depth : new int[] {256, 600}) {
                StringBuilder text = new StringBuilder();
                for (int i = 0; i < depth; i++) text.append(prefix);
                text.append('x');
                for (int i = 0; i < depth; i++) text.append(')');
                require(checker, text.toString(), depth == 256 ? "OK" : "DEPTH");
                require(checker, "1+1", "OK");
            }
        }
    }

    private static void require(SyntaxChecker checker, String text, String expected) {
        String actual = result(checker.validate(text));
        if (!actual.equals(expected))
            throw new AssertionError("Expected " + expected + ", got " + actual + " for " + text);
    }
}
