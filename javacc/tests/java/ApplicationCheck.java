import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.nio.charset.StandardCharsets;
import java.util.Base64;
import org.mariuszgromada.math.mxparser.Expression;
import org.mariuszgromada.math.mxparser.mXparser;

/** Emits public mXparser results for comparison across two builds of the library. */
public final class ApplicationCheck {
    public static void main(String[] args) throws Exception {
        mXparser.changeLanguageTo(args[0]);
        BufferedReader reader = new BufferedReader(new InputStreamReader(System.in, StandardCharsets.US_ASCII));
        String row;
        while ((row = reader.readLine()) != null) {
            boolean fix = row.charAt(0) == '1';
            String text = new String(Base64.getDecoder().decode(row.substring(2)), StandardCharsets.UTF_8);
            Expression lexical = expression(text, fix);
            Expression full = expression(text, fix);
            boolean lexResult = lexical.checkLexSyntax();
            String first = fields(lexResult, lexical);
            boolean fullResult = full.checkSyntax();
            String complete = fields(fullResult, full);
            String repeated = fields(lexical.checkLexSyntax(), lexical);
            lexical.setExpressionString("1+1");
            String after = fields(lexical.checkLexSyntax(), lexical);
            System.out.println(first + "\t" + complete + "\t" + repeated + "\t" + after);
        }
    }

    private static Expression expression(String text, boolean fix) {
        Expression result = new Expression(text);
        if (fix) result.enableAttemptToFixExpStrMode();
        else result.disableAttemptToFixExpStrMode();
        return result;
    }

    private static String fields(boolean status, Expression expression) {
        String message = Base64.getEncoder().encodeToString(expression.getErrorMessage().getBytes(StandardCharsets.UTF_8));
        return status + "\t" + message;
    }
}
