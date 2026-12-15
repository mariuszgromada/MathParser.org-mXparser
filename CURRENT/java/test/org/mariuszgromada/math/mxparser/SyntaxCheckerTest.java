package org.mariuszgromada.math.mxparser;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.nio.charset.StandardCharsets;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertTrue;

public final class SyntaxCheckerTest {
    @Test
    public void validatesSharedCases() throws IOException {
        SyntaxChecker checker = new SyntaxChecker();
        InputStream resource = SyntaxCheckerTest.class.getResourceAsStream("/SyntaxChecker.tsv");
        assertNotNull(resource, "Missing SyntaxChecker cases");

        int checked = 0;
        try (BufferedReader cases = new BufferedReader(new InputStreamReader(resource, StandardCharsets.UTF_8))) {
            assertEquals("input\tOK or start16,end16,encountered,expected (-1 absent; token kinds follow the grammar)",
                    cases.readLine());
            String line;
            while ((line = cases.readLine()) != null) {
                int separator = line.indexOf('\t');
                assertTrue(separator >= 0, line);
                String input = line.substring(0, separator);
                String expected = line.substring(separator + 1);
                SyntaxChecker.Result result = checker.validate(input);
                if (expected.equals("OK")) {
                    assertEquals(SyntaxChecker.Status.OK, result.status, input);
                } else {
                    assertEquals(SyntaxChecker.Status.SYNTAX, result.status, input);
                    int expectedKind = result.hasExpected ? result.expected : -1;
                    String actual = result.start16 + "," + result.end16 + "," + result.encountered + "," + expectedKind;
                    assertEquals(expected, actual, input);
                }
                checked++;
            }
        }
        assertTrue(checked > 0, "No SyntaxChecker cases executed");
    }
}
