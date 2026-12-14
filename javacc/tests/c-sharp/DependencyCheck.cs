using System;
using System.Text;
using org.mariuszgromada.math.mxparser;

/** Compares diagnostics and rechecks through dependent arguments and functions. */
public static class DependencyCheck {
    public static void Main(string[] args) {
        mXparser.changeLanguageTo(args[0]);
        foreach (bool fix in new bool[] {false, true}) {
            if (fix) mXparser.enableAttemptToFixExpStrMode();
            else mXparser.disableAttemptToFixExpStrMode();

            Function invalid = new Function("f(x)=x++1");
            compare(fix + ":function", new Expression("f(2)+1", invalid), invalid.checkSyntax, invalid.getErrorMessage);

            Argument argument = new Argument("a=1+");
            Expression direct = new Expression("2*a", argument);
            compare(fix + ":argument", direct, argument.checkSyntax, argument.getErrorMessage);
            argument.setArgumentExpressionString("1+1");
            compare(fix + ":argument repaired", direct, argument.checkSyntax, argument.getErrorMessage);

            Argument child = new Argument("b=(1");
            Argument parent = new Argument("a=b+1", child);
            Expression chain = new Expression("a", parent, child);
            compare(fix + ":chain", chain, parent.checkSyntax, parent.getErrorMessage);
            compare(fix + ":leaf", chain, child.checkSyntax, child.getErrorMessage);
            parent.setArgumentExpressionString("1+1");
            compare(fix + ":chain repaired", chain, parent.checkSyntax, parent.getErrorMessage);

            StringBuilder deep = new StringBuilder();
            for (int i = 0; i < 600; i++) deep.Append('(');
            deep.Append('x');
            for (int i = 0; i < 600; i++) deep.Append(')');
            Function nested = new Function("f", deep.ToString(), "x");
            compare(fix + ":depth", new Expression("f(2)+1", nested), nested.checkSyntax, nested.getErrorMessage);
        }
    }

    private static void compare(string name, Expression expression, Func<bool> dependentSyntax,
                                Func<string> dependentMessage) {
        Console.WriteLine(name + "\t" + ApplicationCheck.fields(expression.checkSyntax(), expression.getErrorMessage())
                + "\t" + ApplicationCheck.fields(expression.checkLexSyntax(), expression.getErrorMessage())
                + "\t" + ApplicationCheck.fields(dependentSyntax(), dependentMessage())
                + "\t" + ApplicationCheck.fields(expression.checkSyntax(), expression.getErrorMessage()));
    }
}
