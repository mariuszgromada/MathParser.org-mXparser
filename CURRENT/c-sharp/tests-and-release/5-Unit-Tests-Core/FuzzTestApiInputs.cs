/*
 * @(#)FuzzTestApiInputs.cs        6.2.0    2026-12-01
 *
 * MathParser.org-mXparser DUAL LICENSE AGREEMENT as of date 2024-05-19
 * The most up-to-date license is available at the below link:
 * - https://mathparser.org/mxparser-license
 *
 * AUTHOR: Copyright 2010 - 2026 Mariusz Gromada - All rights reserved
 * PUBLISHER: INFIMA - https://payhip.com/infima
 *
 * SOFTWARE means source code and/or binary form and/or documentation.
 * PRODUCT: MathParser.org-mXparser SOFTWARE
 * LICENSE: DUAL LICENSE AGREEMENT
 *
 * BY INSTALLING, COPYING, OR OTHERWISE USING THE PRODUCT, YOU AGREE TO BE
 * BOUND BY ALL OF THE TERMS AND CONDITIONS OF THE DUAL LICENSE AGREEMENT.
 *
 * The AUTHOR & PUBLISHER provide the PRODUCT under the DUAL LICENSE AGREEMENT
 * model designed to meet the needs of both non-commercial use and commercial
 * use.
 *
 * NON-COMMERCIAL USE means any use or activity where a fee is not charged
 * and the purpose is not the sale of a good or service, and the use or
 * activity is not intended to produce a profit. Examples of NON-COMMERCIAL USE
 * include:
 *
 * 1. Non-commercial open-source software.
 * 2. Non-commercial mobile applications.
 * 3. Non-commercial desktop software.
 * 4. Non-commercial web applications/solutions.
 * 5. Non-commercial use in research, scholarly and educational context.
 *
 * The above list is non-exhaustive and illustrative only.
 *
 * COMMERCIAL USE means any use or activity where a fee is charged or the
 * purpose is the sale of a good or service, or the use or activity is
 * intended to produce a profit. COMMERCIAL USE examples:
 *
 * 1. OEMs (Original Equipment Manufacturers).
 * 2. ISVs (Independent Software Vendors).
 * 3. VARs (Value Added Resellers).
 * 4. Other distributors that combine and distribute commercially licensed
 *    software.
 *
 * The above list is non-exhaustive and illustrative only.
 *
 * IN CASE YOU WANT TO USE THE PRODUCT COMMERCIALLY, YOU MUST PURCHASE THE
 * APPROPRIATE LICENSE FROM "INFIMA" ONLINE STORE, STORE ADDRESS:
 *
 * 1. https://mathparser.org/order-commercial-license
 * 2. https://payhip.com/infima
 *
 * NON-COMMERCIAL LICENSE
 *
 * Redistribution and use of the PRODUCT in source and/or binary forms,
 * with or without modification, are permitted provided that the following
 * conditions are met:
 *
 * 1. Redistributions of source code must retain the unmodified content of
 *    the entire MathParser.org-mXparser DUAL LICENSE AGREEMENT, including
 *    the definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE,
 *    the NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
 *    and the following DISCLAIMER.
 * 2. Redistributions in binary form must reproduce the entire content of
 *    MathParser.org-mXparser DUAL LICENSE AGREEMENT in the documentation
 *    and/or other materials provided with the distribution, including the
 *    definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE, the
 *    NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
 *    and the following DISCLAIMER.
 * 3. Any form of redistribution requires confirmation and signature of
 *    the NON-COMMERCIAL USE by successfully calling the method:
 *       License.iConfirmNonCommercialUse(...)
 *    The method call is used only internally for logging purposes, and
 *    there is no connection with other external services, and no data is
 *    sent or collected. The lack of a method call (or its successful call)
 *    does not affect the operation of the PRODUCT in any way. Please see
 *    the API documentation.
 *
 * COMMERCIAL LICENSE
 *
 *  1. Before purchasing a commercial license, the AUTHOR & PUBLISHER allow
 *     you to download, install, and use up to three copies of the PRODUCT to
 *     perform integration tests, confirm the quality of the PRODUCT, and
 *     its suitability. The testing period should be limited to fourteen
 *     days. Tests should be performed under the test environments conditions
 *     and not for profit generation.
 *  2. Provided that you purchased a license from "INFIMA" online store
 *     (store address: https://mathparser.org/order-commercial-license or
 *     https://payhip.com/infima), and you comply with all terms and
 *     conditions below, and you have acknowledged and understood the
 *     following DISCLAIMER, the AUTHOR & PUBLISHER grant you a nonexclusive
 *     license with the following rights:
 *  3. The license is granted only to you, the person or entity that made
 *     the purchase, identified and confirmed by the data provided during
 *     the purchase.
 *  4. If you purchased a license in the "ONE-TIME PURCHASE" model, the
 *     license is granted only for the PRODUCT version specified in the
 *     purchase. The upgrade policy gives you additional rights, described
 *     in the dedicated section below.
 *  5. If you purchased a license in the "SUBSCRIPTION" model, you may
 *     install and use any version of the PRODUCT during the subscription
 *     validity period.
 *  6. If you purchased a "SINGLE LICENSE" you may install and use the
 *     PRODUCT on/from one workstation that is located/accessible at/from
 *     any of your premises.
 *  7. Additional copies of the PRODUCT may be installed and used on/from
 *     more than one workstation, limited to the number of workstations
 *     purchased per order.
 *  8. If you purchased a "SITE LICENSE", the PRODUCT may be installed
 *     and used on/from all workstations located/accessible at/from any
 *     of your premises.
 *  9. You may incorporate the unmodified PRODUCT into your own products
 *     and software.
 * 10. If you purchased a license with the "SOURCE CODE" option, you may
 *     modify the PRODUCT's source code and incorporate the modified source
 *     code into your own products and/or software.
 * 11. Provided that the license validity period has not expired, you may
 *     distribute your product and/or software with the incorporated
 *     PRODUCT royalty-free.
 * 12. You may make copies of the PRODUCT for backup and archival purposes.
 * 13. Any form of redistribution requires confirmation and signature of
 *     the COMMERCIAL USE by successfully calling the method:
 *        License.iConfirmCommercialUse(...)
 *     The method call is used only internally for logging purposes, and
 *     there is no connection with other external services, and no data is
 *     sent or collected. The lack of a method call (or its successful call)
 *     does not affect the operation of the PRODUCT in any way. Please see
 *     the API documentation.
 * 14. The AUTHOR & PUBLISHER reserve all rights not expressly granted to
 *     you in this agreement.
 *
 * ADDITIONAL CLARIFICATION ON WORKSTATION
 *
 * A workstation is a device, a remote device, or a virtual device, used by
 * you, your employees, or other entities to whom you have commissioned
 * tasks. For example, the number of workstations may refer to the number
 * of software developers, engineers, architects, scientists, and other
 * professionals who use the PRODUCT on your behalf. The number of
 * workstations is not the number of copies of your end-product that you
 * distribute to your end-users.
 *
 * By purchasing the COMMERCIAL LICENSE, you only pay for the number of
 * workstations, while the number of copies/users of your final product
 * (delivered to your end-users) is not limited.
 *
 * Below are some examples to help you select the right license size:
 *
 * Example 1: Single Workstation License
 * Only one developer works on the development of your application. You do
 * not use separate environments for testing, meaning you design, create,
 * test, and compile your final application on one environment. In this
 * case, you need a license for a single workstation.
 *
 * Example 2: Up to 5 Workstations License
 * Two developers are working on the development of your application.
 * Additionally, one tester conducts tests in a separate environment.
 * You use three workstations in total, so you need a license for up to
 * five workstations.
 *
 * Example 3: Up to 20 Workstations License
 * Ten developers are working on the development of your application.
 * Additionally, five testers conduct tests in separate environments.
 * You use fifteen workstations in total, so you need a license for
 * up to twenty workstations.
 *
 * Example 4: Site License
 * Several dozen developers and testers work on the development of your
 * application using multiple environments. You have a large,
 * multi-disciplinary team involved in creating your solution. As your team
 * is growing and you want to avoid licensing limitations, the best choice
 * would be a site license.
 *
 * UPGRADE POLICY
 *
 * The PRODUCT is versioned according to the following convention:
 *
 *    [MAJOR].[MINOR].[PATCH]
 *
 * 1. COMMERCIAL LICENSE holders can install and use the updated version
 *    for bug fixes free of charge, i.e. if you have purchased a license
 *    for the [MAJOR].[MINOR] version (e.g., 5.0), you can freely install
 *    all releases specified in the [PATCH] version (e.g., 5.0.2).
 *    The license terms remain unchanged after the update.
 * 2. COMMERCIAL LICENSE holders for the [MAJOR].[MINOR] version (e.g., 5.0)
 *    can install and use the updated version [MAJOR].[MINOR + 1] free of
 *    charge, i.e., plus one release in the [MINOR] range (e.g., 5.1). The
 *    license terms remain unchanged after the update.
 * 3. COMMERCIAL LICENSE holders who wish to upgrade their version, but are
 *    not eligible for the free upgrade, can claim a discount when
 *    purchasing the upgrade. For this purpose, please contact us via e-mail.
 *
 * DISCLAIMER
 *
 * THIS PRODUCT IS PROVIDED BY THE AUTHOR & PUBLISHER "AS IS" AND ANY EXPRESS
 * OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
 * WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
 * DISCLAIMED. IN NO EVENT SHALL AUTHOR OR PUBLISHER OR CONTRIBUTORS BE
 * LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR
 * CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF
 * SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
 * INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN
 * CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE)
 * ARISING IN ANY WAY OUT OF THE USE OF THIS PRODUCT, EVEN IF ADVISED OF
 * THE POSSIBILITY OF SUCH DAMAGE.
 *
 * THE VIEWS AND CONCLUSIONS CONTAINED IN THE PRODUCT AND DOCUMENTATION ARE
 * THOSE OF THE AUTHORS AND SHOULD NOT BE INTERPRETED AS REPRESENTING
 * OFFICIAL POLICIES, EITHER EXPRESSED OR IMPLIED, OF THE AUTHOR OR PUBLISHER.
 *
 * CONTACT
 *
 * - e-mail: info@mathparser.org
 * - website: https://mathparser.org
 * - source code: https://github.com/mariuszgromada/MathParser.org-mXparser
 * - online store: https://mathparser.org/order-commercial-license
 * - online store: https://payhip.com/infima
 */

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
