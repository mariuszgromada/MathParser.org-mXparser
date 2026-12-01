using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using org.mariuszgromada.math.mxparser.mathcollection;
using org.mariuszgromada.math.mxparser.parsertokens;
using static org.mariuszgromada.math.mxparser.test.FuzzTestRules;

namespace org.mariuszgromada.math.mxparser.test {
    // A case owns its temporary resources and the global library settings that it modifies.
    internal sealed class FuzzTestApiInputs : IDisposable {
        private static readonly HashSet<Type> Parameters = new HashSet<Type> {
            typeof(string), typeof(object), typeof(List<Constant>), typeof(List<double>), typeof(List<Token>),
            typeof(CultureInfo), typeof(Random), typeof(Expression), typeof(Argument), typeof(Constant), typeof(Function),
            typeof(PrimitiveElement), typeof(CalcStepsRegister), typeof(Token), typeof(KeyWord),
            typeof(MathJSON.ImportOptions), typeof(StringResources), typeof(PrimesCache), typeof(decimal)
        };
        private static readonly HashSet<Type> Receivers = new HashSet<Type> {
            typeof(Argument), typeof(Constant), typeof(Expression), typeof(Function), typeof(RecursiveArgument),
            typeof(PrimitiveElement), typeof(PrimesCache), typeof(CalcStepsRegister), typeof(Token),
            typeof(LaTeX.Result<Expression>), typeof(LaTeX.Diagnostic), typeof(MathJSON.Result<Expression>),
            typeof(MathJSON.Diagnostic), typeof(MathJSON.ImportOptions), typeof(StringResources)
        };
        private static readonly HashSet<string> Cancellation = new HashSet<string> {
            "cancelCalculation", "isCalculationCancelled", "releaseCancellationTokenId",
            "reserveCancellationTokenId", "resetCalculationCancellation"
        };
        private static readonly HashSet<string> DiscreteMath = new HashSet<string> {
            "bellNumber", "eulerNumber", "factorial", "factorialFalling", "factorialRising", "binomCoeff",
            "numberOfPermutations", "bernoulliNumber", "Stirling1Number", "Stirling2Number", "worpitzkyNumber",
            "ordinaryHarmonicNumber", "generalizedHarmonicNumber", "fibonacciNumber", "lucasNumber"
        };
        private const string CancelSuffix = "WithCancel";

        private readonly MethodInfo method;
        private readonly string name;
        private readonly string operation;
        private readonly int inputs;
        private readonly Type owner;
        internal readonly int Sample;
        private readonly int originalThreads;
        private readonly string caseFiles;
        private Argument argument;
        private Constant constant;
        private Function function;
        private int cancellation = -1;
        private string file;

        internal FuzzTestApiInputs(MethodInfo method, string name, int sample, string caseFiles) {
            this.method = method;
            this.name = name;
            bool withCancel = name.EndsWith(CancelSuffix, StringComparison.Ordinal);
            operation = withCancel ? name.Substring(0, name.Length - CancelSuffix.Length) : name;
            inputs = method.GetParameters().Length - (withCancel ? 1 : 0);
            owner = method.DeclaringType;
            Sample = sample;
            this.caseFiles = caseFiles;
            originalThreads = owner == typeof(mXparser) && name.EndsWith("ThreadsNumber", StringComparison.Ordinal)
                ? mXparser.getThreadsNumber() : -1;
        }

        internal static void Validate(MethodInfo method) {
            Require(method.IsStatic || Receivers.Contains(method.DeclaringType), "Missing API receiver fixture for " + method);
            ParameterInfo[] parameters = method.GetParameters();
            if (method.Name.EndsWith(CancelSuffix, StringComparison.Ordinal))
                Require(parameters.Length > 0 && parameters[^1].ParameterType == typeof(int), "Expected a trailing cancel ID in " + method);
            foreach (ParameterInfo parameter in parameters) {
                Type type = parameter.ParameterType;
                Type component = type.IsArray ? type.GetElementType() : type;
                Require(component.IsPrimitive || Parameters.Contains(component), "Missing API argument fixture for " + method);
            }
        }

        internal object Receiver() {
            if (method.IsStatic) return null;
            if (owner == typeof(Expression)) return new Expression("x+c+f(2)", X(), C(), F());
            if (owner == typeof(Argument) || owner == typeof(PrimitiveElement)) return new Argument("a=x+c+f(2)", X(), C(), F());
            if (owner == typeof(Constant)) return C();
            if (owner == typeof(Function)) return new Function("g(t)=t+x+c+f(2)", X(), C(), F());
            if (owner == typeof(RecursiveArgument)) {
                var recursive = new RecursiveArgument("r(n)=n+r(n-1)");
                recursive.addBaseCase(0, 0);
                return recursive;
            }
            if (owner == typeof(Token)) return MakeToken();
            if (owner == typeof(PrimesCache)) return new PrimesCache(31 + Sample);
            if (owner == typeof(StringResources)) return StringResources.languageEnglish();
            if (owner == typeof(CalcStepsRegister)) {
                var steps = new CalcStepsRegister();
                Square().calculate(steps);
                return steps;
            }
            if (owner == typeof(LaTeX.Result<Expression>)) return LaTeX.importExpression(name == "getValue" ? "2+3" : "(");
            if (owner == typeof(MathJSON.Result<Expression>)) return MathJSON.importExpression(name == "getValue" ? "2" : "[");
            if (owner == typeof(LaTeX.Diagnostic)) return LaTeX.importExpression("(").getError();
            if (owner == typeof(MathJSON.Diagnostic)) return MathJSON.importExpression("[").getError();
            if (owner == typeof(MathJSON.ImportOptions)) return MathJSON.ImportOptions.defaults();
            throw new ArgumentException("Missing API receiver fixture for " + method);
        }

        internal object[] Arguments() {
            if (owner == typeof(SerializationUtils) && (name.StartsWith("serialize") || name.StartsWith("deserialize")))
                SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            if (owner == typeof(ProbabilityDistributions)) mXparser.setRandomGenerator(new Random(Sample));
            ParameterInfo[] parameters = method.GetParameters();
            var values = new object[parameters.Length];
            for (int i = 0; i < values.Length; i++) values[i] = ArgumentValue(parameters[i].ParameterType, i);
            return values;
        }

        private object ArgumentValue(Type type, int index) {
            if (type.IsArray) return ArrayValue(type.GetElementType(), index);
            if (type == typeof(string)) return Text(index);
            if (type == typeof(bool)) return (Sample + index) % 2 == 0;
            if (type == typeof(char)) return (char)('a' + Sample - 1);
            if (type == typeof(int)) return Whole(index);
            if (type == typeof(long)) return (long)Whole(index);
            if (type == typeof(short)) return (short)Whole(index);
            if (type == typeof(byte)) return (byte)Whole(index);
            if (type == typeof(float)) return (float)Decimal(index);
            if (type == typeof(double)) return Decimal(index);
            if (type == typeof(decimal)) return (decimal)Decimal(index);
            if (type == typeof(Expression)) return operation == "solveBrent" ? new Expression("x-" + Sample, X()) : Square();
            if (type == typeof(Argument)) return X();
            if (type == typeof(Constant)) return C();
            if (type == typeof(Function)) return F();
            if (type == typeof(PrimitiveElement)) return C();
            if (type == typeof(CalcStepsRegister)) return new CalcStepsRegister();
            if (type == typeof(Token)) return MakeToken();
            if (type == typeof(KeyWord)) return new KeyWord("f", "sample", 1, "f(x)", "", 1);
            if (type == typeof(PrimesCache)) return new PrimesCache(31 + Sample);
            if (type == typeof(CultureInfo)) return CultureInfo.GetCultureInfo(Sample % 2 == 0 ? "en" : "fr");
            if (type == typeof(Random)) return new Random(Sample * 31 + index);
            if (type == typeof(StringResources)) return StringResources.languageEnglish();
            if (type == typeof(MathJSON.ImportOptions)) return MathJSON.ImportOptions.defaults();
            if (type == typeof(object)) return Payload();
            if (type == typeof(List<Constant>)) return new List<Constant> { C() };
            if (type == typeof(List<double>)) return new List<double> { Sample, Sample + 1 };
            if (type == typeof(List<Token>)) return new List<Token> { MakeToken() };
            throw new ArgumentException("Missing API argument fixture for " + method);
        }

        private object ArrayValue(Type element, int index) {
            if (element == typeof(byte)) return SerializationUtils.serializeToBytes(Payload());
            if (element == typeof(double)) {
                if (operation == "fractionToString") return new double[] { 1, Sample, 2 };
                if (operation == "calculate" || owner == typeof(Function)) return new double[] { Sample };
                if (operation == "convOthBase2Decimal")
                    return inputs == 1 ? new double[] { Base(), 1, 0, 1 } : new double[] { 1, 0, 1 };
                return new double[] { Sample, -2, 3 };
            }
            if (element == typeof(int))
                return operation == "convOthBase2Decimal" && inputs == 1 ? new[] { Base(), 1, 0, 1 } : new[] { 1, 0, 1 };
            if (element == typeof(long)) return new long[] { Sample, 2, 3 };
            if (element == typeof(string)) {
                if (name == "defineFunction") return new[] { "t" };
                if (name == "defineArguments") return new[] { "y" + Sample, "z" + Sample };
                if (name.Contains("Constants")) return new[] { "c" };
                if (name.Contains("Functions")) return new[] { "f" };
                if (name.EndsWith("BuiltinTokens")) return new[] { "sin" };
                return new[] { "x" };
            }
            if (element == typeof(PrimitiveElement) && name.StartsWith("import")) return new PrimitiveElement[] { X(), C() };
            object value = ArgumentValue(element, index);
            Array array = Array.CreateInstance(element, 1);
            array.SetValue(value, 0);
            return array;
        }

        private int Whole(int index) {
            if (index == inputs) return 0;
            if (owner == typeof(mXparser) && Cancellation.Contains(name)) {
                cancellation = name == "reserveCancellationTokenId" ? Sample + 128 : mXparser.acquireCancellationTokenId();
                return cancellation;
            }
            if ((owner == typeof(Argument) || owner == typeof(Expression) || owner == typeof(Function))
                    && (operation.StartsWith("getArgument") || operation.StartsWith("getConstant")
                    || operation.StartsWith("getFunction") || operation == "getParameterName" || operation == "setArgumentValue")) return 0;
            if (operation == "wait") return 0;
            if (operation == "initPrimesCache") return 31 + Sample;
            if (operation == "setThreadsNumber") return 1 + Sample % 2;
            if (operation == "convOthBase2Decimal" || operation == "formatNumberInBase") return Base();
            if (operation == "convDecimal2OthBase") return index == 1 ? Base() : 0;
            if (operation == "polevl" || operation == "p1evl") return 2;
            if (operation == "numberToAsciiString") return Sample == 1 ? 7 : 65 + Sample;
            if (owner == typeof(RecursiveArgument)) return Sample;
            if (owner == typeof(MathConstants)) return Sample % 2 == 0 ? ConstantValue.PI_ID : ConstantValue.EULER_ID;
            if (owner == typeof(Units)) return Sample % 2 == 0 ? Unit.METRE_ID : Unit.KILOMETRE_ID;
            if (operation == "getRandomVariableValue") return RandomVariable.UNIFORM_ID;
            if (operation == "digitAtPosition") {
                if (index == 0) return 123 + Sample;
                return index == 1 ? 1 + Sample % 2 : Base();
            }
            if (operation == "numberOfDigits") return index == 0 ? 123 + Sample : Base();
            if (DiscreteMath.Contains(operation)) return index == 0 ? 4 + Sample % 4 : 1 + Sample % 3;
            if (owner == typeof(Calculus)) return CalculusWhole(index);
            return 2 + (Sample + index) % 5;
        }

        private double Decimal(int index) {
            if (operation == "getFunctionValues") return index == 3 ? 3 : 1;
            if (operation == "getFunctionValue") return Sample;
            if (operation == "convOthBase2Decimal") return Base();
            if (operation == "numberToAsciiString") return Whole(index);
            if (operation == "convDecimal2OthBase" || operation == "formatNumberInBase" || operation == "numberToHexString") return 65 + Sample;
            if (owner == typeof(Calculus)) return CalculusDecimal(index);
            if (owner == typeof(RecursiveArgument)) return Sample;
            if (inputs == 5 && method.GetParameters()[0].ParameterType == typeof(Expression)) return index == 3 ? 2 + Sample % 4 : 1;
            if (owner == typeof(NumberTheory)) {
                if (operation == "decimalDigitAtPosition") return index == 0 ? 123 + Sample : Sample % 3 + 1;
                return Whole(index);
            }
            if (DiscreteMath.Contains(operation)) return Whole(index);
            if (owner == typeof(ProbabilityDistributions) && operation.StartsWith("qnt") && index == 0) return Sample / 10.0;
            if (operation == "asin" || operation == "acos") return (Sample - 4) / 8.0;
            double amount = 0.5 + (Sample + index) * 0.125;
            return operation == "abs" && Sample % 2 == 0 ? -amount : amount;
        }

        private int Base() => 2 + Sample % 7;

        private int CalculusWhole(int index) {
            if (operation == "derivative" && index == 3 || operation == "derivativeNth" && index == 4)
                return Sample % 2 == 0 ? Calculus.GENERAL_DERIVATIVE : Calculus.RIGHT_DERIVATIVE;
            return 10 + Sample;
        }

        private double CalculusDecimal(int index) {
            switch (operation) {
                case "integralTrapezoid":
                    if (index == 2) return 1;
                    return index == 3 ? 2 + Sample % 4 : 1e-5;
                case "derivative":
                    return index == 2 ? Sample : 1e-5;
                case "derivativeNth":
                    if (index == 1) return 1 + Sample % 3;
                    return index == 3 ? Sample : 1e-5;
                case "solveBrent":
                    if (index == 2) return 0;
                    if (index == 3) return Sample + 1;
                    if (index == 4) return 1e-8;
                    return Sample <= 4 ? 20 : 80;
                default:
                    return 0.5 + Sample * 0.125;
            }
        }

        private string Text(int index) {
            if (owner == typeof(License)) return Sample % 2 == 0 ? "" : " ";
            if (owner == typeof(SerializationUtils)) {
                if (name == "deserializeFromString") return SerializationUtils.serializeToString(Payload());
                if (file == null) {
                    string path = Path.Combine(caseFiles, "mxparser-fuzz-" + Guid.NewGuid().ToString("N") + ".bin");
                    using (new FileStream(path, FileMode.CreateNew, FileAccess.Write)) { }
                    file = path;
                }
                if (name == "deserializeFromFile") SerializationUtils.serializeToFile(Payload(), file);
                return file;
            }
            if (owner == typeof(LaTeX)) return Latex();
            if (owner == typeof(MathJSON)) return name == "importDefinition" ? "[\"Declare\",\"y\"," + Sample + "]"
                    : "[\"Add\", \"x\", " + Sample + "]";
            if (name.StartsWith("getHelp") || name == "consolePrintHelp") return HelpText(index);
            if (name == "regexMatch") return index == 0 ? "x" + Sample : "[a-z][0-9]";
            if (name == "countLines") return "line" + Sample + (Sample % 2 == 0 ? "\r\n" : "\n") + "last";
            if (name == "countOccurrences") return index == 0 ? "x" + Sample + "+x" : "x";
            if (name == "hexString2AsciiString") return Sample % 2 == 0 ? "4142" : "4344";
            if (operation == "convOthBase2Decimal") return inputs == 1 ? "b2.101" : "101";
            if (name == "changeLanguageTo" || name == "bestMatchingLanguage") return Sample % 2 == 0 ? "en" : "pl";
            if (name == "modifyBuiltinToken") return index == 0 ? "sin" : index == 1 ? "sin" + Sample : Payload();
            if (name == "setFunction") return "g(t)=t+" + Sample;
            if (name == "defineFunction") return index == 0 ? "h" + Sample : "t+" + Sample;
            if (name == "setExpressionString" || name == "setArgumentExpressionString") return "x+" + Sample;
            if (name == "defineConstant" || name == "setConstantName") return "k" + Sample;
            if (name == "defineArgument" || name == "setArgumentName" || name == "setFunctionName") return "y" + Sample;
            if (name.StartsWith("getConstant")) return "c";
            if (name.StartsWith("getFunction")) return "f";
            if (name.StartsWith("getArgument") || name == "setArgumentValue") return "x";
            if (name == "getKeyWords") return "sin";
            return Payload();
        }

        private string HelpText(int index) {
            int length = method.GetParameters().Length;
            if (name == "getHelpAsCsv" && length > 1) {
                if (length == 4 && index == 0) return "sin";
                return index == length - 3 ? "\"" : ";";
            }
            return index == 0 ? "sin" : Payload();
        }

        private string Latex() {
            switch (name) {
                case "importArgument": return "y=" + Sample;
                case "importConstant": return "k=" + Sample;
                case "importFunction": return "g(t)=t+" + Sample;
                case "importDefinition": return "y=" + Sample;
                default: return "2x+" + Sample;
            }
        }

        internal string Payload() => "fuzz-" + Sample;

        internal object ReportInput(object input) => file != null && Equals(file, input) ? "<case-file>" : input;

        internal string GetDescription(object receiver) {
            if (owner == typeof(Argument)) return ((Argument)receiver).getDescription();
            if (owner == typeof(Constant)) return ((Constant)receiver).getDescription();
            if (owner == typeof(Function)) return ((Function)receiver).getDescription();
            return ((Expression)receiver).getDescription();
        }

        internal void Returned(object result) {
            if (owner == typeof(mXparser) && name == "acquireCancellationTokenId") cancellation = (int)result;
            if (owner == typeof(mXparser) && name == "releaseCancellationTokenId") cancellation = -1;
        }

        private Argument X() => argument ??= new Argument("x", Sample);
        private Constant C() => constant ??= new Constant("c", 2);
        private Function F() => function ??= new Function("f(t)=t+1");
        private Expression Square() => new Expression("x*x", X());
        private Token MakeToken() => Token.makeNumberToken(Sample, 0);

        public void Dispose() {
            if (file != null) File.Delete(file);
            if (cancellation >= 0) mXparser.releaseCancellationTokenId(cancellation);
            if (originalThreads > 0) mXparser.setThreadsNumber(originalThreads);
            if (owner == typeof(SerializationUtils)) SerializationUtils.disableBinarySerialization();
            if (owner == typeof(StringModel) || owner == typeof(mXparser) && name.StartsWith("changeLanguage"))
                StringModel.setDefaultEnglishStringResources();
            if (owner == typeof(mXparser) && (name.EndsWith("BuiltinToken") || name.EndsWith("BuiltinTokens"))) {
                mXparser.unremoveAllBuiltinTokens();
                mXparser.unmodifyAllBuiltinTokens();
            }
            if (owner == typeof(mXparser) && name.Contains("PrimesCache")) mXparser.setNoPrimesCache();
            mXparser.resetConsoleOutput();
            if (owner == typeof(mXparser) && name.EndsWith("Prefix")) {
                mXparser.setDefaultConsolePrefix();
                mXparser.setDefaultConsoleOutputPrefix();
            }
        }
    }
}
