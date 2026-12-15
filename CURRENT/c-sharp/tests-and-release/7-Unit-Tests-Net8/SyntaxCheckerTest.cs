using System;
using System.IO;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace org.mariuszgromada.math.mxparser {
    [TestClass]
    public sealed class SyntaxCheckerTest {
        [TestMethod]
        public void validatesSharedCases() {
            SyntaxChecker checker = new SyntaxChecker();
            using Stream resource = typeof(SyntaxCheckerTest).Assembly.GetManifestResourceStream("SyntaxChecker.tsv");
            Assert.IsNotNull(resource, "Missing SyntaxChecker cases");

            int checkedCases = 0;
            using StreamReader cases = new StreamReader(resource, new UTF8Encoding(false, true),
                    detectEncodingFromByteOrderMarks: false);
            Assert.AreEqual("input\tOK or start16,end16,encountered,expected (-1 absent; token kinds follow the grammar)",
                    cases.ReadLine());
            string line;
            while ((line = cases.ReadLine()) != null) {
                int separator = line.IndexOf('\t');
                Assert.IsTrue(separator >= 0, line);
                string input = line.Substring(0, separator);
                string expected = line.Substring(separator + 1);
                SyntaxChecker.Result result = checker.Validate(input);
                if (expected == "OK") {
                    Assert.AreEqual(SyntaxChecker.Status.OK, result.status, input);
                } else {
                    Assert.AreEqual(SyntaxChecker.Status.SYNTAX, result.status, input);
                    int expectedKind = result.hasExpected ? result.expected : -1;
                    string actual = FormattableString.Invariant($"{result.start16},{result.end16},{result.encountered},{expectedKind}");
                    Assert.AreEqual(expected, actual, input);
                }
                checkedCases++;
            }
            Assert.IsTrue(checkedCases > 0, "No SyntaxChecker cases executed");
        }
    }
}
