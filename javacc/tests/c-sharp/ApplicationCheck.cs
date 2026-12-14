using System;
using org.mariuszgromada.math.mxparser;

/** Emits public mXparser results for comparison across two builds of the library. */
public static class ApplicationCheck {
    public static void Main(string[] args) {
        mXparser.changeLanguageTo(args[0]);
        string row;
        while ((row = Console.ReadLine()) != null) {
            bool fix = row[0] == '1';
            byte[] bytes = Convert.FromBase64String(row.Substring(2));
            char[] text = new char[bytes.Length / 2];
            for (int i = 0; i < text.Length; i++) text[i] = (char)(bytes[2 * i] | (bytes[2 * i + 1] << 8));
            Expression lexical = expression(new string(text), fix);
            Expression full = expression(new string(text), fix);
            bool lexResult = lexical.checkLexSyntax();
            string first = fields(lexResult, lexical.getErrorMessage());
            bool fullResult = full.checkSyntax();
            string complete = fields(fullResult, full.getErrorMessage());
            string repeated = fields(lexical.checkLexSyntax(), lexical.getErrorMessage());
            lexical.setExpressionString("1+1");
            string after = fields(lexical.checkLexSyntax(), lexical.getErrorMessage());
            Console.WriteLine(first + "\t" + complete + "\t" + repeated + "\t" + after);
        }
    }

    private static Expression expression(string text, bool fix) {
        Expression result = new Expression(text);
        if (fix) result.enableAttemptToFixExpStrMode();
        else result.disableAttemptToFixExpStrMode();
        return result;
    }

    internal static string fields(bool status, string message) {
        byte[] bytes = new byte[message.Length * 2];
        for (int i = 0; i < message.Length; i++) {
            bytes[2 * i] = (byte)message[i];
            bytes[2 * i + 1] = (byte)(message[i] >> 8);
        }
        return (status ? "true" : "false") + "\t" + Convert.ToBase64String(bytes);
    }
}
