using System;
using System.Globalization;
using System.Text;
using System.Threading;

namespace org.mariuszgromada.math.mxparser.syntaxchecker {
public static class Check {
    public static void Main(string[] args) {
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = new UTF8Encoding(false);
        if (args.Length != 0 && args[0] == "--images") {
            for (int kind = 0; kind < 133; kind++) Console.WriteLine(SyntaxChecker.tokenImage(kind));
            return;
        }
        SyntaxChecker checker = new SyntaxChecker();
        if (args.Length != 0 && args[0] == "--edges") {
            Thread worker = new Thread(() => edges(checker), 1024 * 1024);
            worker.Start();
            worker.Join();
            return;
        }
        bool lex = args.Length == 0;
        string line;
        while ((line = Console.ReadLine()) != null) {
            StringBuilder text = new StringBuilder();
            if (line.Length != 0) {
                foreach (string unit in line.Split(' ')) text.Append((char)int.Parse(unit));
            }
            string input = text.ToString();
            if (lex) Console.Write(tokens(checker, input));
            Console.WriteLine(result(checker.Validate(input)));
        }
    }

    private static string tokens(SyntaxChecker checker, string text) {
        checker.reset(text);
        StringBuilder output = new StringBuilder();
        while (checker.lex()) {
            output.Append(checker.lexKind).Append(',').Append(checker.lexStart)
                  .Append(',').Append(checker.lexEnd).Append(':');
            for (int i = checker.lexStart; i < checker.lexEnd; i++) output.Append((int)text[i]).Append('/');
            output.Append(';');
            if (checker.lexKind == 0) return output.ToString();
        }
        return output.Append(result(checker.error)).Append(';').ToString();
    }

    private static string result(SyntaxChecker.Result result) {
        switch (result.status) {
            case SyntaxChecker.Status.OK: return "OK";
            case SyntaxChecker.Status.LEXICAL: return "LEX," + result.offset16 + "," + (int)result.unit;
            case SyntaxChecker.Status.SYNTAX: return "SYN," + result.start16 + "," + result.end16 + ","
                    + result.encountered + "," + (result.hasExpected ? result.expected : -1);
            case SyntaxChecker.Status.NO_PROGRESS: return "NOP";
            default: return "DEPTH";
        }
    }

    private static void edges(SyntaxChecker checker) {
        foreach (string prefix in new string[] {"(", "f(", "1+2√a√f(1,", "1+2(1)√2√a√f(1,"}) {
            foreach (int depth in new int[] {256, 600}) {
                StringBuilder text = new StringBuilder();
                for (int i = 0; i < depth; i++) text.Append(prefix);
                text.Append('x');
                for (int i = 0; i < depth; i++) text.Append(')');
                require(checker, text.ToString(), depth == 256 ? "OK" : "DEPTH");
                require(checker, "1+1", "OK");
            }
        }
    }

    private static void require(SyntaxChecker checker, string text, string expected) {
        string actual = result(checker.Validate(text));
        if (actual != expected) throw new InvalidOperationException("Expected " + expected + ", got " + actual + " for " + text);
    }
}
}
