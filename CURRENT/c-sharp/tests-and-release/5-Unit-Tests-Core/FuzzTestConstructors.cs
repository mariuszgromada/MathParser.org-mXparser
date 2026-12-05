/*
 * @(#)FuzzTestConstructors.cs        6.2.0    2026-12-01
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
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;
using FuzzObject = System.Collections.Generic.Dictionary<string, object>;
using static org.mariuszgromada.math.mxparser.test.FuzzTestJson;
using static org.mariuszgromada.math.mxparser.test.FuzzTestRules;

namespace org.mariuszgromada.math.mxparser.test {
    internal static class FuzzTestConstructors {
        private static readonly string[] TextProfiles = { "valid", "boundary", "reject", "raw" };
        private static readonly string[] ObjectProfiles = { "object" };
        private static readonly int[] RawAlphabet = ("xyzXYZ019_.*+-/()[]=,;\r\n\t \0"
            + "\u00e9e\u0301\u03c0\u03b1\u4e2d\u00d7\u2212\u221a\ud83d\ude00\ufffd").EnumerateRunes().Select(r => r.Value).ToArray();

        internal static IEnumerable<string> Profiles(ConstructorInfo constructor) =>
            constructor.GetParameters().Any(p => p.ParameterType == typeof(string) || p.ParameterType == typeof(string[]))
                ? TextProfiles : ObjectProfiles;

        internal static void Validate(FuzzObject step) {
            ConstructorInfo constructor = FuzzTestApi.ResolveConstructor(step);
            Require(Profiles(constructor).Contains(String(step["profile"])), "Invalid constructor profile");
            Require(!constructor.DeclaringType.IsAbstract, "No constructor fixture for abstract type: " + constructor);
            foreach (ParameterInfo parameter in constructor.GetParameters()) {
                Type type = parameter.ParameterType;
                Require(type == typeof(string) || type == typeof(string[]) || type == typeof(PrimitiveElement[])
                        || type == typeof(Argument) || type == typeof(ArgumentExtension) || type == typeof(FunctionExtension)
                        || type == typeof(FunctionExtensionVariadic) || type == typeof(int) || type == typeof(double) || type == typeof(bool),
                        "Missing constructor argument fixture for " + constructor);
            }
        }

        internal static bool Invoke(FuzzObject step, FuzzObject observation) {
            ConstructorInfo constructor = FuzzTestApi.ResolveConstructor(step);
            string profile = String(step["profile"]);
            observation["api"] = Fields("owner", step["owner"], "member", "<init>", "signature", step["signature"]);
            observation["profile"] = profile;
            observation["phase"] = "fixture";
            var fixture = new Fixture(constructor, profile, Integer(step["value"]));
            object[] arguments = fixture.Arguments();
            observation["arguments"] = arguments.Select(DescribeArgument).ToArray();
            observation["phase"] = "call";
            object instance;
            try {
                instance = constructor.Invoke(arguments);
            } catch (TargetInvocationException failure) when (failure.InnerException != null) {
                observation["invoked"] = true;
                ExceptionDispatchInfo.Capture(failure.InnerException).Throw();
                throw;
            }
            observation["invoked"] = true;
            observation["phase"] = "oracle";
            return fixture.Check(instance, observation);
        }

        private static object DescribeArgument(object argument) {
            if (argument is null or string or int or double or bool or string[]) return argument;
            if (argument is PrimitiveElement[] elements) return elements.Select(DescribeArgument).ToArray();
            if (argument is Argument item)
                return Fields("type", "Argument", "name", item.getArgumentName(), "value", item.getArgumentValue());
            if (argument is FixedArgument fixedArgument) return Fields("type", "ArgumentExtension", "value", fixedArgument.Value);
            if (argument is FixedFunction fixedFunction) return Fields("type", "FunctionExtension", "offset", fixedFunction.Offset);
            if (argument is VariadicFunction variadic) return Fields("type", "FunctionExtensionVariadic", "offset", variadic.Offset);
            return Fields("type", argument.GetType().FullName);
        }

        private sealed class Fixture {
            private readonly Type owner;
            private readonly Type[] types;
            private readonly string profile;
            private readonly JavaRandom random;
            private readonly int input;
            private readonly int offset;
            private readonly int coefficient;
            private readonly int probe;
            private readonly string name;
            private readonly string parameter;
            private string description;
            private double expected;
            private bool checkDescription;
            private double[] functionParameters;
            private int invalidSlot = -1;

            internal Fixture(ConstructorInfo constructor, string profile, long seed) {
                owner = constructor.DeclaringType;
                types = constructor.GetParameters().Select(p => p.ParameterType).ToArray();
                this.profile = profile;
                random = new JavaRandom(seed);
                input = random.NextInt(257) - 128;
                offset = random.NextInt(8193) - 4096;
                coefficient = 1 + random.NextInt(31);
                probe = 1 + random.NextInt(8);
                bool boundary = profile == "boundary";
                name = Identifier(boundary ? 33 + random.NextInt(225) : 2 + random.NextInt(24));
                string parameterName = Identifier(boundary ? 11 + random.NextInt(53) : 2 + random.NextInt(14));
                parameter = name == parameterName ? parameterName + "p" : parameterName;
            }

            private string Identifier(int size) {
                var result = new StringBuilder("zz");
                while (result.Length < size) result.Append((char)('a' + random.NextInt(26)));
                return result.ToString();
            }

            internal object[] Arguments() {
                if (profile == "object") {
                    if (owner == typeof(PrimitiveElement)) return new object[] { input };
                    if (owner == typeof(Expression)) return new object[] { Dependencies() };
                    return Array.Empty<object>();
                }
                object[] result = ValidArguments();
                if (profile == "raw") {
                    for (int i = 0; i < result.Length; i++) {
                        if (types[i] == typeof(string)) result[i] = RawText();
                        if (types[i] == typeof(string[])) result[i] = new[] { RawText(), RawText() };
                    }
                } else if (profile == "reject") {
                    Reject(result);
                }
                return result;
            }

            private object[] ValidArguments() {
                if (owner == typeof(Expression)) return new object[] { Padded(Formula()), Dependencies() };
                if (owner == typeof(RecursiveArgument)) {
                    string body = parameter + "+" + name + "(" + parameter + "-1)";
                    expected = offset + probe * (probe + 1) / 2.0;
                    if (types.Length == 2) return new object[] { Padded(name + "(" + parameter + ")=" + body), Array.Empty<PrimitiveElement>() };
                    if (types.Length == 3) return new object[] { Padded(name), body, parameter };
                    return new object[] { Padded(name), body, new Argument(parameter, input), Array.Empty<PrimitiveElement>() };
                }
                if (types[1] == typeof(double)) {
                    expected = offset;
                    if (types.Length == 2) return new object[] { Padded(name), (double)offset };
                    description = RawText() ?? "";
                    checkDescription = true;
                    return new object[] { Padded(name), (double)offset, description };
                }
                if (types[1] == typeof(ArgumentExtension)) {
                    expected = offset;
                    return new object[] { Padded(name), new FixedArgument(offset) };
                }
                if (types[1] == typeof(FunctionExtension) || types[1] == typeof(FunctionExtensionVariadic)) {
                    expected = input + offset;
                    functionParameters = new double[] { input };
                    object extension = types[1] == typeof(FunctionExtension) ? new FixedFunction(parameter, offset) : new VariadicFunction(offset);
                    return new object[] { Padded(name), extension };
                }
                string formula = Formula();
                if (owner == typeof(Function)) {
                    if (types.Length == 2) {
                        if ((profile == "valid" || profile == "boundary") && random.NextBoolean()) {
                            functionParameters = new double[] { input, coefficient };
                            expected = input - 2 * coefficient + functionParameters.Length + offset;
                            string body = "par(1)-2*par(2)+[npar]+(" + offset.ToString(CultureInfo.InvariantCulture) + ")";
                            return new object[] { Padded(name + "(...)=" + body), Array.Empty<PrimitiveElement>() };
                        }
                        functionParameters = new double[] { input };
                        return new object[] { Padded(name + "(" + parameter + ")=" + formula), Array.Empty<PrimitiveElement>() };
                    }
                    if (types[2] == typeof(string[])) {
                        functionParameters = new double[] { input };
                        return new object[] { Padded(name), formula, new[] { parameter } };
                    }
                    return new object[] { Padded(name), formula, Dependencies() };
                }
                if (types.Length == 2) return new object[] { Padded(name + "=" + formula), Dependencies() };
                if (types[1] == typeof(bool)) return new object[] { Padded(name + "=" + formula), random.NextBoolean(), Dependencies() };
                return new object[] { Padded(name), formula, Dependencies() };
            }

            private string Formula() {
                bool boundary = profile == "boundary";
                string multiplication = boundary && random.NextBoolean() ? "\u00d7" : "*";
                string result;
                switch (random.NextInt(4)) {
                    case 0:
                        result = coefficient + multiplication + parameter;
                        expected = coefficient * input;
                        break;
                    case 1:
                        result = parameter + "^2";
                        expected = input * input;
                        break;
                    case 2:
                        result = "abs(" + parameter + ")";
                        expected = Math.Abs(input);
                        break;
                    default:
                        result = "min(" + parameter + "," + coefficient + ")";
                        expected = Math.Min(input, coefficient);
                        break;
                }
                string join = boundary ? "\t+\t" : "+";
                var text = new StringBuilder(result).Append(join).Append('(')
                    .Append(offset.ToString(CultureInfo.InvariantCulture)).Append(')');
                expected += offset;
                if (boundary) {
                    int terms = 20 + random.NextInt(109);
                    for (int i = 0; i < terms; i++) {
                        int term = random.NextInt(17) - 8;
                        text.Append(join).Append('(').Append(term.ToString(CultureInfo.InvariantCulture)).Append(')');
                        expected += term;
                    }
                    int depth = 1 + random.NextInt(48);
                    return new StringBuilder().Append('(', depth).Append(text).Append(')', depth).ToString();
                }
                return text.ToString();
            }

            private void Reject(object[] args) {
                var textSlots = new List<int>();
                for (int i = 0; i < types.Length; i++)
                    if (types[i] == typeof(string) || types[i] == typeof(string[])) textSlots.Add(i);
                invalidSlot = textSlots[random.NextInt(textSlots.Count)];
                if (types[invalidSlot] == typeof(string[])) {
                    switch (random.NextInt(5)) {
                        case 0: args[invalidSlot] = null; break;
                        case 1: args[invalidSlot] = Array.Empty<string>(); break;
                        case 2: args[invalidSlot] = new string[] { null }; break;
                        case 3: args[invalidSlot] = new[] { "(" + parameter + ")" }; break;
                        default: args[invalidSlot] = new[] { parameter, parameter }; break;
                    }
                    return;
                }
                if (random.NextInt(64) == 0 || owner == typeof(Constant) && invalidSlot == 2) {
                    args[invalidSlot] = null;
                } else {
                    string[] invalid = { "", " \t\r\n ", ")(", "(1+", "\u0000)", "0" + name + "+)" };
                    args[invalidSlot] = invalid[random.NextInt(invalid.Length)];
                }
            }

            private string RawText() {
                int kind = random.NextInt(128);
                if (kind == 0) return null;
                if (kind == 1) return "";
                int length = kind < 12 ? 257 + random.NextInt(512) : 1 + random.NextInt(96);
                var text = new StringBuilder();
                for (int i = 0; i < length; i++) text.Append(char.ConvertFromUtf32(RawAlphabet[random.NextInt(RawAlphabet.Length)]));
                return text.ToString();
            }

            private string Padded(string text) => profile == "boundary" ? "\r\n\t" + text + "\t \r\n" : text;
            private PrimitiveElement[] Dependencies() => new PrimitiveElement[] { new Argument(parameter, input) };

            internal bool Check(object value, FuzzObject observation) {
                if (profile == "object") {
                    if (value is Expression expression) {
                        expression.setExpressionString(parameter + "+(" + offset.ToString(CultureInfo.InvariantCulture) + ")");
                        expected = input + offset;
                    } else if (owner == typeof(PrimitiveElement)) {
                        int actualType = ((PrimitiveElement)value).getMyTypeId();
                        observation["expected"] = input;
                        observation["actual"] = actualType;
                        return actualType == input;
                    } else {
                        observation["expected"] = owner.FullName;
                        observation["actual"] = value?.GetType().FullName;
                        return owner.IsInstanceOfType(value);
                    }
                }
                if (value is RecursiveArgument recursive && profile != "reject" && profile != "raw")
                    recursive.addBaseCase(0, offset);
                bool syntax = Syntax(value);
                observation["syntax"] = syntax;
                if (profile == "raw") {
                    observation["expected"] = "constructor and syntax check finish";
                    return true;
                }
                if (profile == "reject") {
                    observation["invalidSlot"] = invalidSlot;
                    observation["expectedSyntax"] = false;
                    return !syntax;
                }
                observation["expectedSyntax"] = true;
                observation["expected"] = expected;
                if (!syntax) return false;
                double actual = Calculate(value);
                observation["actual"] = FuzzTest.ObservedNumber(actual);
                if (checkDescription) {
                    string actualDescription = ((Constant)value).getDescription();
                    observation["expectedDescription"] = description;
                    observation["actualDescription"] = actualDescription;
                    if (description != actualDescription) return false;
                }
                return expected == actual;
            }

            private static bool Syntax(object value) {
                if (value is Expression expression) return expression.checkSyntax();
                if (value is Argument argument) return argument.checkSyntax();
                if (value is Constant constant) return constant.getSyntaxStatus();
                return ((Function)value).checkSyntax();
            }

            private double Calculate(object value) {
                if (value is Expression expression) return expression.calculate();
                if (value is RecursiveArgument recursive) return recursive.getArgumentValue(probe);
                if (value is Argument argument) return argument.getArgumentValue();
                if (value is Constant constant) return constant.getConstantValue();
                var function = (Function)value;
                return functionParameters == null ? function.calculate() : function.calculate(functionParameters);
            }
        }

        // Match java.util.Random for the portable constructor seed in format 3.
        private sealed class JavaRandom {
            private const long Multiplier = 0x5deece66d;
            private const long Mask = (1L << 48) - 1;
            private long state;

            internal JavaRandom(long seed) {
                state = (seed ^ Multiplier) & Mask;
            }

            private int NextBits(int bits) {
                state = unchecked(state * Multiplier + 0xb) & Mask;
                return (int)(state >> (48 - bits));
            }

            internal bool NextBoolean() => NextBits(1) != 0;

            internal int NextInt(int bound) {
                if ((bound & (bound - 1)) == 0) return (int)((bound * (long)NextBits(31)) >> 31);
                int bits;
                int value;
                do {
                    bits = NextBits(31);
                    value = bits % bound;
                } while (unchecked(bits - value + (bound - 1)) < 0);
                return value;
            }
        }

        private sealed class FixedArgument : ArgumentExtension {
            internal readonly int Value;
            internal FixedArgument(int value) { Value = value; }
            public double getArgumentValue() => Value;
            public ArgumentExtension clone() => new FixedArgument(Value);
        }

        private sealed class FixedFunction : FunctionExtension {
            private readonly string name;
            internal readonly int Offset;
            private double value;
            internal FixedFunction(string name, int offset) { this.name = name; Offset = offset; }
            public int getParametersNumber() => 1;
            public string getParameterName(int index) => index == 0 ? name : "";
            public void setParameterValue(int index, double value) { this.value = value; }
            public double calculate() => value + Offset;
            public FunctionExtension clone() => new FixedFunction(name, Offset);
        }

        private sealed class VariadicFunction : FunctionExtensionVariadic {
            internal readonly int Offset;
            internal VariadicFunction(int offset) { Offset = offset; }
            public double calculate(params double[] values) {
                double result = Offset;
                foreach (double value in values) result += value;
                return result;
            }
            public FunctionExtensionVariadic clone() => new VariadicFunction(Offset);
        }
    }
}
