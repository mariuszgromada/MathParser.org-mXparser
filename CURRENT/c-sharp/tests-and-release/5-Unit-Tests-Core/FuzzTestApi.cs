/*
 * @(#)FuzzTestApi.cs        6.2.0    2026-12-01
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
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.RegularExpressions;
using FuzzObject = System.Collections.Generic.Dictionary<string, object>;
using static org.mariuszgromada.math.mxparser.test.FuzzTestJson;
using static org.mariuszgromada.math.mxparser.test.FuzzTestRules;

namespace org.mariuszgromada.math.mxparser.test {
    // The catalog uses JVM descriptors as portable overload identifiers.
    internal static class FuzzTestApi {
        private const string Package = "org.mariuszgromada.math.mxparser.";
        private const string Library = "Lorg/mariuszgromada/math/mxparser/";
        private const string Stamp = "CalcStepRecord$StepType";
        private const BindingFlags DeclaredPublic = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        private static readonly Regex MainOwner = new Regex(@"\A[A-Za-z][A-Za-z0-9]*(?:\$[A-Za-z][A-Za-z0-9]*)*\z");
        private static readonly Regex LibraryOwner = new Regex(@"\A(?:mathcollection\.|parsertokens\.)?[A-Za-z][A-Za-z0-9]*(?:\$[A-Za-z][A-Za-z0-9]*)*\z");
        private static readonly Dictionary<string, MethodInfo> Methods = new Dictionary<string, MethodInfo>();
        private static readonly Dictionary<string, ConstructorInfo> Constructors = new Dictionary<string, ConstructorInfo>();
        private static readonly HashSet<string> NativeOnly = new HashSet<string> {
            "mXparser#currentTimeMillis()J",
            "mathcollection.MathFunctions#canonicalRound(D)D",
            "mathcollection.MathFunctions#canonicalRound(LSystem/Decimal;)D"
        };
        private static readonly HashSet<string> JavaOnly = new HashSet<string> {
            "EvaluationContext#calculateNumerical(" + Library + "Expression;Ljava/util/function/DoubleSupplier;)D",
            "EvaluationContext#calculateNumericalValues(" + Library + "Expression;Ljava/util/function/Supplier;)[D",
            "EvaluationContext#calculateSample(" + Library + "Expression;I)D",
            "EvaluationContext#consumeNumericalWork(J)Z", "EvaluationContext#consumeWork(J)V",
            "EvaluationContext#current()" + Library + "EvaluationContext;", "EvaluationContext#hasActiveOperation()Z",
            "EvaluationContext#limitWorkSize(I)I", "EvaluationContext#numericalWork()" + Library + "EvaluationContext;",
            "EvaluationContext#numericalWork(Z)" + Library + "EvaluationContext;",
            "EvaluationContext#reserveNumericalWorkBlock(I)I", "EvaluationContext#tryConsumeNumericalWork(J)Z",
            "SerializationUtils#getSerialVersionUID(I)J"
        };
        private static readonly string EnumParse = Key(Stamp, "valueOf", "(Ljava/lang/String;)" + Library + Stamp + ";");
        private static readonly string EnumValues = Key(Stamp, "values", "()[" + Library + Stamp + ";");
        private static readonly Dictionary<string, Func<double, double>> RealFunctions = new Dictionary<string, Func<double, double>> {
            ["sin"] = Math.Sin, ["cos"] = Math.Cos, ["tan"] = Math.Tan, ["asin"] = Math.Asin, ["acos"] = Math.Acos,
            ["atan"] = Math.Atan, ["sinh"] = Math.Sinh, ["cosh"] = Math.Cosh, ["tanh"] = Math.Tanh, ["exp"] = Math.Exp,
            ["ln"] = Math.Log, ["log10"] = Math.Log10, ["log2"] = x => Math.Log(x) / Math.Log(2.0)
        };
        private static readonly HashSet<string> Oracles = new HashSet<string> {
            "completion", "abs", "ceil", "floor", "sqrt", "sum", "product", "minimum", "maximum", "average",
            "square-at-point", "sample-square", "false", "true", "string-enum", "count-lines", "count-occurrences",
            "description", "argument-value", "constant-value", "serialized-value", "serialize-success", "ascii-byte",
            "fixture-square", "defined-function", "latex-linear", "mathjson-linear", "recursive-sum",
            "expression-value", "gcd", "lcm", "hex", "base-format", "digit-position", "root",
            "clock-millis", "identity"
        };

        internal static void Validate(FuzzObject step, bool mainPackage) {
            string oracle = String(step["oracle"]);
            Require(Oracles.Contains(oracle) || RealFunctions.ContainsKey(oracle), "Unknown API oracle " + oracle);
            string owner = String(step["owner"]);
            Require((mainPackage ? MainOwner : LibraryOwner).IsMatch(owner), "Owner is outside the public library API: " + owner);
            string id = MethodKey(step);
            if (JavaOnly.Contains(id)) {
                Require(oracle == (String(step["member"]) == "calculateSample" ? "fixture-square" : "completion"),
                    "Unexpected oracle for Java-only method: " + id);
                return;
            }
            if (id == EnumParse || id == EnumValues) {
                Require(oracle == (id == EnumParse ? "string-enum" : "completion"), "Invalid enum oracle");
                return;
            }
            if (NativeOnly.Contains(id))
                Require(oracle == (String(step["member"]) == "currentTimeMillis" ? "clock-millis" : "identity"),
                    "Invalid C#-specific oracle");
            ResolveMethod(step);
        }

        internal static void ValidateInventory(List<FuzzObject> scenarios, bool mainPackage, bool platformOnly = false) {
            var declared = new HashSet<string>();
            foreach (FuzzObject scenario in scenarios) {
                foreach (FuzzObject step in Objects(scenario["steps"])) {
                    if (Equals(step["op"], "api.invoke"))
                        Require(declared.Add(MethodKey(step)), "Duplicate API overload in the catalog: " + MethodKey(step));
                    if (mainPackage && Equals(step["op"], "api.construct")) {
                        string id = ConstructorKey(step) + "@" + String(step["profile"]);
                        Require(declared.Add(id), "Duplicate constructor profile in the catalog: " + id);
                    }
                }
            }
            var inventory = new HashSet<string>();
            foreach (Type rawType in typeof(Expression).Assembly.GetTypes()) {
                string space = rawType.Namespace;
                if (!rawType.IsVisible || space == null || !space.StartsWith(Package.TrimEnd('.'), StringComparison.Ordinal)) continue;
                Type type = CloseType(rawType);
                string owner = Owner(type);
                if (!(mainPackage ? MainOwner : LibraryOwner).IsMatch(owner)) continue;
                if (!mainPackage && owner == "Tutorial") continue;
                foreach (MethodInfo method in type.GetMethods(DeclaredPublic)) {
                    if (!method.IsAbstract) inventory.Add(NativeKey(method));
                }
                if (mainPackage) {
                    foreach (ConstructorInfo constructor in type.GetConstructors(DeclaredPublic)) {
                        foreach (string profile in FuzzTestConstructors.Profiles(constructor))
                            inventory.Add(Key(owner, "<init>", Descriptor(constructor)) + "@" + profile);
                    }
                }
            }
            Require(NativeOnly.IsSubsetOf(inventory) || mainPackage && inventory.Contains("mXparser#currentTimeMillis()J"),
                "C# platform-specific API inventory changed");
            if (platformOnly) {
                inventory.IntersectWith(NativeOnly);
            } else {
                inventory.ExceptWith(NativeOnly);
                inventory.UnionWith(JavaOnly);
                inventory.Add(EnumParse);
                inventory.Add(EnumValues);
            }
            var missing = inventory.Except(declared).OrderBy(id => id).ToArray();
            var extra = declared.Except(inventory).OrderBy(id => id).ToArray();
            Require(inventory.Count > 0 && missing.Length == 0 && extra.Length == 0,
                "API catalog differs from compiled inventory; missing=" + string.Join(", ", missing)
                + ", extra=" + string.Join(", ", extra));
        }

        private static MethodInfo ResolveMethod(FuzzObject step) {
            string id = MethodKey(step);
            if (Methods.TryGetValue(id, out MethodInfo cached)) return cached;
            string owner = String(step["owner"]);
            Type type = Load(owner);
            MethodInfo selected = null;
            foreach (MethodInfo candidate in type.GetMethods(DeclaredPublic)) {
                if (candidate.IsAbstract || NativeKey(candidate) != id) continue;
                Require(selected == null, "Ambiguous public API overload: " + id);
                selected = candidate;
            }
            Require(selected != null, "Unknown public API overload: " + id);
            if (selected.IsGenericMethodDefinition) {
                Require(type == typeof(SerializationUtils) && selected.Name.StartsWith("deserialize", StringComparison.Ordinal),
                    "No generic API fixture for " + selected);
                selected = selected.MakeGenericMethod(typeof(string));
            }
            FuzzTestApiInputs.Validate(selected);
            Methods.Add(id, selected);
            return selected;
        }

        internal static ConstructorInfo ResolveConstructor(FuzzObject step) {
            string owner = String(step["owner"]);
            Require(MainOwner.IsMatch(owner), "Constructor owner is outside the main library package: " + owner);
            string id = ConstructorKey(step);
            if (Constructors.TryGetValue(id, out ConstructorInfo cached)) return cached;
            Type type = Load(owner);
            foreach (ConstructorInfo constructor in type.GetConstructors(DeclaredPublic)) {
                if (Key(owner, "<init>", Descriptor(constructor)) != id) continue;
                Constructors.Add(id, constructor);
                return constructor;
            }
            throw new ArgumentException("Unknown public constructor: " + id);
        }

        private static Type Load(string owner) {
            Type type = owner switch {
                "LaTeX$Result" => typeof(LaTeX.Result<Expression>),
                "MathJSON$Result" => typeof(MathJSON.Result<Expression>),
                _ => typeof(Expression).Assembly.GetType(Package + owner.Replace('$', '+'))
            };
            Require(type != null && type.IsVisible, "Inaccessible public API target: " + owner);
            return type;
        }

        private static Type CloseType(Type type) {
            if (type == typeof(LaTeX.Result<>)) return typeof(LaTeX.Result<Expression>);
            if (type == typeof(MathJSON.Result<>)) return typeof(MathJSON.Result<Expression>);
            return type;
        }

        private static string Owner(Type type) {
            string name = (type.IsGenericType ? type.GetGenericTypeDefinition() : type).FullName.Substring(Package.Length);
            int arity = name.IndexOf((char)96);
            return (arity >= 0 ? name.Substring(0, arity) : name).Replace('+', '$');
        }

        private static string MethodKey(FuzzObject step) => Key(String(step["owner"]), String(step["member"]), String(step["signature"]));
        private static string ConstructorKey(FuzzObject step) => Key(String(step["owner"]), "<init>", String(step["signature"]));
        private static string Key(string owner, string member, string descriptor) => owner + "#" + member + descriptor;

        private static string NativeKey(MethodInfo method) {
            string owner = Owner(method.DeclaringType);
            string name = method.Name;
            string descriptor = Descriptor(method);
            if (owner == "CalcStepsRegister" && name == "ToString") name = "toString";
            if (owner == "mXparser" && (name == "dgetFunctionValue" || name == "dgetFunctionValues"))
                name = name.Substring(1);
            if (owner == "Tutorial" && name == "Start" && descriptor == "()V") {
                name = "main";
                descriptor = "([Ljava/lang/String;)V";
            }
            if (owner == "SerializationUtils" && name.StartsWith("serialize", StringComparison.Ordinal))
                descriptor = descriptor.Replace("Ljava/lang/Object;", "Ljava/io/Serializable;");
            if ((owner == "LaTeX$Result" || owner == "MathJSON$Result") && name == "getValue") descriptor = "()Ljava/lang/Object;";
            return Key(owner, name, descriptor);
        }

        private static string Descriptor(MethodBase method) => "(" + string.Concat(method.GetParameters().Select(p => Descriptor(p.ParameterType)))
            + ")" + (method is MethodInfo m ? Descriptor(m.ReturnType) : "V");

        private static string Descriptor(Type type) {
            if (type.IsArray) return new string('[', type.GetArrayRank()) + Descriptor(type.GetElementType());
            if (type == typeof(bool)) return "Z";
            if (type == typeof(byte)) return "B";
            if (type == typeof(char)) return "C";
            if (type == typeof(int)) return "I";
            if (type == typeof(long)) return "J";
            if (type == typeof(double)) return "D";
            if (type == typeof(void)) return "V";
            if (type == typeof(string)) return "Ljava/lang/String;";
            if (type == typeof(object) || type.IsGenericParameter) return "Ljava/lang/Object;";
            if (type == typeof(CultureInfo)) return "Ljava/util/Locale;";
            if (type == typeof(Random)) return "Ljava/util/Random;";
            if (type == typeof(decimal)) return "LSystem/Decimal;";
            if (type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(List<>) || type.GetGenericTypeDefinition() == typeof(IList<>)))
                return "Ljava/util/List;";
            Require(type.Assembly == typeof(Expression).Assembly, "Unhandled public API descriptor type: " + type);
            return Library + Owner(type).Replace('.', '/') + ";";
        }

        internal static bool Invoke(FuzzObject step, FuzzObject observation, string caseFiles) {
            string owner = String(step["owner"]);
            string member = String(step["member"]);
            string signature = String(step["signature"]);
            string oracle = String(step["oracle"]);
            int sample = (int)Integer(step["value"]);
            string id = Key(owner, member, signature);
            observation["api"] = Fields("owner", owner, "member", member, "signature", signature);
            observation["oracle"] = oracle;
            if (JavaOnly.Contains(id)) {
                observation["applicable"] = false;
                observation["invoked"] = false;
                observation["reason"] = owner == "EvaluationContext" ? "EvaluationContext is internal in C#"
                    : "C# has no Java serialization version identifier";
                return true;
            }
            if (id == EnumParse || id == EnumValues) return InvokeEnum(id, sample, observation);

            MethodInfo method = ResolveMethod(step);
            if (method.Name != member)
                observation["nativeMember"] = method.Name;
            observation["phase"] = "fixture";
            using var fixture = new FuzzTestApiInputs(method, member, sample, caseFiles);
            object receiver = fixture.Receiver();
            object[] arguments = fixture.Arguments();
            var oracleInputs = (object[])arguments.Clone();
            for (int i = 0; i < arguments.Length; i++)
                if (arguments[i] is long[] or double[]) oracleInputs[i] = ((Array)arguments[i]).Clone();
            observation["arguments"] = arguments.Select(item => Describe(fixture.ReportInput(item))).ToArray();
            observation["phase"] = "call";
            object actual;
            try {
                actual = method.Invoke(receiver, arguments);
            } catch (TargetInvocationException failure) when (failure.InnerException != null) {
                observation["invoked"] = true;
                ExceptionDispatchInfo.Capture(failure.InnerException).Throw();
                throw;
            }
            observation["invoked"] = true;
            fixture.Returned(actual);
            observation["phase"] = "oracle";
            observation["actual"] = Describe(actual);
            return Check(oracle, receiver, oracleInputs, actual, fixture, observation);
        }

        private static bool InvokeEnum(string id, int sample, FuzzObject observation) {
            string[] names = { "Expression", "Argument", "Function", "Unknown" };
            if (id == EnumParse) {
                string expected = names[(sample - 1) % names.Length];
                observation["arguments"] = new[] { expected };
                observation["nativeMember"] = "System.Enum.Parse";
                observation["phase"] = "call";
                var actual = Enum.Parse<CalcStepRecord.StepType>(expected);
                observation["invoked"] = true;
                observation["phase"] = "oracle";
                observation["actual"] = actual.ToString();
                observation["expected"] = expected;
                return expected == actual.ToString();
            }
            observation["arguments"] = Array.Empty<string>();
            observation["nativeMember"] = "System.Enum.GetValues";
            observation["phase"] = "call";
            var values = Enum.GetValues<CalcStepRecord.StepType>();
            observation["invoked"] = true;
            observation["phase"] = "oracle";
            string[] observed = values.Select(value => value.ToString()).ToArray();
            observation["actual"] = observed;
            observation["expected"] = names;
            return names.SequenceEqual(observed);
        }

        private static bool Check(string oracle, object receiver, object[] args, object result,
                                  FuzzTestApiInputs fixture, FuzzObject observation) {
            if (RealFunctions.TryGetValue(oracle, out Func<double, double> reference)) {
                double target = reference(Number(args[0]));
                observation["expected"] = Describe(target);
                return Math.Abs(Number(result) - target) <= 1e-12 * Math.Max(1.0, Math.Abs(target));
            }
            object actual = result;
            object expected;
            switch (oracle) {
                case "completion":
                    observation["expected"] = "normal completion";
                    return true;
                case "abs": expected = Math.Abs(Number(args[0])); break;
                case "ceil": expected = Math.Ceiling(Number(args[0])); break;
                case "floor": expected = Math.Floor(Number(args[0])); break;
                case "sqrt": expected = Math.Sqrt(Number(args[0])); break;
                case "sum": expected = Fold(args[0], 0, (a, b) => a + b); break;
                case "product": expected = Fold(args[0], 1, (a, b) => a * b); break;
                case "minimum": expected = Fold(args[0], double.PositiveInfinity, Math.Min); break;
                case "maximum": expected = Fold(args[0], double.NegativeInfinity, Math.Max); break;
                case "average": expected = Fold(args[0], 0, (a, b) => a + b) / ((Array)args[0]).Length; break;
                case "square-at-point": expected = Number(args[2]) * Number(args[2]); break;
                case "sample-square": expected = new double[] { 1, 4, 9 }; break;
                case "fixture-square": expected = fixture.Sample * fixture.Sample; break;
                case "recursive-sum": expected = fixture.Sample * (fixture.Sample + 1) / 2; break;
                case "expression-value": expected = fixture.Sample + 5; break;
                case "root":
                    observation["expected"] = fixture.Sample;
                    return Math.Abs(Number(result) - fixture.Sample) <= 1e-8;
                case "gcd": expected = IntegerFold(args, false); break;
                case "lcm": expected = IntegerFold(args, true); break;
                case "hex": expected = ((long)Number(args[0])).ToString("x", CultureInfo.InvariantCulture); break;
                case "base-format":
                    expected = FormatBase((long)Number(args[0]), (int)Number(args[1]));
                    actual = (result as string)?.ToLowerInvariant();
                    break;
                case "digit-position":
                    string digits = ((long)Number(args[0])).ToString(CultureInfo.InvariantCulture);
                    expected = digits[(int)Number(args[1]) - 1] - '0';
                    break;
                case "ascii-byte": expected = ((char)(int)Number(args[0])).ToString(); break;
                case "true": expected = true; break;
                case "false": expected = false; break;
                case "count-lines":
                case "count-occurrences": expected = 2; break;
                case "description": expected = args[0]; actual = fixture.GetDescription(receiver); break;
                case "argument-value": expected = args[0]; actual = ((Argument)receiver).getArgumentValue(); break;
                case "constant-value": expected = args[0]; actual = ((Constant)receiver).getConstantValue(); break;
                case "defined-function":
                    expected = 2 * fixture.Sample;
                    Function function = DefinedFunction(receiver, (string)args[0]);
                    actual = function?.calculate((double)fixture.Sample);
                    break;
                case "latex-linear":
                    expected = 3 * fixture.Sample;
                    var latex = (LaTeX.Result<Expression>)result;
                    actual = latex.isSuccess() ? latex.getValue()?.calculate() : null;
                    if (latex.getError() != null) observation["diagnostic"] = latex.getError().getCode();
                    break;
                case "mathjson-linear":
                    expected = 2 * fixture.Sample;
                    var mathJson = (MathJSON.Result<Expression>)result;
                    actual = mathJson.isSuccess() ? mathJson.getValue()?.calculate() : null;
                    if (mathJson.getError() != null) observation["diagnostic"] = mathJson.getError().getCode();
                    break;
                case "serialized-value": expected = fixture.Payload(); break;
                case "serialize-success":
                    observation["expected"] = "nonempty serialized value";
                    return result is string text && text.Length != 0 || result is byte[] data && data.Length != 0;
                case "clock-millis":
                    observation["expected"] = "current Unix time in milliseconds";
                    return result is long millis && Math.Abs((double)millis - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) < 60000;
                case "identity": expected = args[0]; break;
                default: throw new ArgumentException("Unknown API oracle " + oracle);
            }
            observation["expected"] = Describe(expected);
            observation["checked"] = Describe(actual);
            if (IsNumber(expected) && IsNumber(actual)) return Number(expected) == Number(actual);
            if (expected is double[] expectedArray && actual is double[] actualArray) return expectedArray.SequenceEqual(actualArray);
            return Equals(expected, actual);
        }

        private static Function DefinedFunction(object receiver, string name) {
            if (receiver is Argument argument) return argument.getFunction(name);
            if (receiver is Expression expression) return expression.getFunction(name);
            return ((Function)receiver).getFunction(name);
        }

        private static string FormatBase(long number, int radix) {
            const string digits = "0123456789abcdefghijklmnopqrstuvwxyz";
            var result = new StringBuilder();
            do {
                result.Insert(0, digits[(int)(number % radix)]);
                number /= radix;
            } while (number > 0);
            return result.ToString();
        }

        private static double Fold(object array, double start, Func<double, double, double> operation) {
            foreach (object value in (Array)array) start = operation(start, Number(value));
            return start;
        }

        private static long IntegerFold(object[] arguments, bool lcm) {
            var array = arguments[0] as Array;
            int length = array?.Length ?? 2;
            BigInteger result = lcm ? BigInteger.One : BigInteger.Zero;
            for (int i = 0; i < length; i++) {
                var value = new BigInteger((long)Number(array == null ? arguments[i] : array.GetValue(i)));
                BigInteger n = BigInteger.Abs(value);
                BigInteger gcd = BigInteger.GreatestCommonDivisor(result, n);
                result = lcm ? result / gcd * n : gcd;
            }
            return (long)result;
        }

        private static bool IsNumber(object value) => value is byte or short or int or long or float or double or decimal;
        private static double Number(object value) {
            Require(IsNumber(value), "Expected a numeric API observation");
            return Convert.ToDouble(value, CultureInfo.InvariantCulture);
        }

        private static object Describe(object value) {
            if (value is null or bool or byte or short or int or long or decimal) return value;
            if (value is double or float) return FuzzTest.ObservedNumber(Number(value));
            if (value is string or char or Enum) {
                string text = value.ToString();
                return text.Length <= 256 ? text : Fields("characters", text.Length, "sha256", Sha256(text));
            }
            if (value is Array array) {
                if (array is byte[] || array.Length > 12 || array.Rank != 1)
                    return Fields("type", array.GetType().FullName, "length", array.Length);
                return array.Cast<object>().Select(Describe).ToArray();
            }
            if (value is ICollection collection) return Fields("type", "Collection", "size", collection.Count);
            return Fields("type", value.GetType().FullName);
        }
    }
}
