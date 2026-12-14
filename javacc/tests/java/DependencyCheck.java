import java.nio.charset.StandardCharsets;
import java.util.Base64;
import java.util.function.BooleanSupplier;
import java.util.function.Supplier;
import org.mariuszgromada.math.mxparser.Argument;
import org.mariuszgromada.math.mxparser.Expression;
import org.mariuszgromada.math.mxparser.Function;
import org.mariuszgromada.math.mxparser.mXparser;

/** Compares diagnostics and rechecks through dependent arguments and functions. */
public final class DependencyCheck {
    public static void main(String[] args) {
        mXparser.changeLanguageTo(args[0]);
        for (boolean fix : new boolean[] {false, true}) {
            if (fix) mXparser.enableAttemptToFixExpStrMode();
            else mXparser.disableAttemptToFixExpStrMode();

            Function invalid = new Function("f(x)=x++1");
            compare(fix + ":function", new Expression("f(2)+1", invalid), invalid::checkSyntax, invalid::getErrorMessage);

            Argument argument = new Argument("a=1+");
            Expression direct = new Expression("2*a", argument);
            compare(fix + ":argument", direct, argument::checkSyntax, argument::getErrorMessage);
            argument.setArgumentExpressionString("1+1");
            compare(fix + ":argument repaired", direct, argument::checkSyntax, argument::getErrorMessage);

            Argument child = new Argument("b=(1");
            Argument parent = new Argument("a=b+1", child);
            Expression chain = new Expression("a", parent, child);
            compare(fix + ":chain", chain, parent::checkSyntax, parent::getErrorMessage);
            compare(fix + ":leaf", chain, child::checkSyntax, child::getErrorMessage);
            parent.setArgumentExpressionString("1+1");
            compare(fix + ":chain repaired", chain, parent::checkSyntax, parent::getErrorMessage);

            StringBuilder deep = new StringBuilder();
            for (int i = 0; i < 600; i++) deep.append('(');
            deep.append('x');
            for (int i = 0; i < 600; i++) deep.append(')');
            Function nested = new Function("f", deep.toString(), "x");
            compare(fix + ":depth", new Expression("f(2)+1", nested), nested::checkSyntax, nested::getErrorMessage);
        }
    }

    private static void compare(String name, Expression expression, BooleanSupplier dependentSyntax,
                                Supplier<String> dependentMessage) {
        System.out.println(name + "\t" + fields(expression.checkSyntax(), expression.getErrorMessage())
                + "\t" + fields(expression.checkLexSyntax(), expression.getErrorMessage())
                + "\t" + fields(dependentSyntax.getAsBoolean(), dependentMessage.get())
                + "\t" + fields(expression.checkSyntax(), expression.getErrorMessage()));
    }

    private static String fields(boolean status, String message) {
        return status + "\t" + Base64.getEncoder().encodeToString(message.getBytes(StandardCharsets.UTF_8));
    }
}
