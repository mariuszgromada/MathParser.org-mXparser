/*
 * @(#)FuzzTestApi.java        6.2.0    2026-11-30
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

package org.mariuszgromada.math.mxparser.test;

import org.mariuszgromada.math.mxparser.Argument;
import org.mariuszgromada.math.mxparser.Constant;
import org.mariuszgromada.math.mxparser.Expression;
import org.mariuszgromada.math.mxparser.Function;
import org.mariuszgromada.math.mxparser.LaTeX;
import org.mariuszgromada.math.mxparser.MathJSON;

import java.io.IOException;
import java.lang.invoke.MethodType;
import java.lang.reflect.Array;
import java.lang.reflect.Constructor;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.nio.file.Path;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.net.URISyntaxException;
import java.math.BigInteger;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.TreeSet;
import java.util.function.DoubleUnaryOperator;
import java.util.jar.JarFile;
import java.util.stream.Collectors;
import java.util.stream.Stream;

import static org.mariuszgromada.math.mxparser.test.FuzzTestJson.fields;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.integer;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.objects;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.require;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.string;

/** Executes the exact public overload declared by an API scenario. */
final class FuzzTestApi {
    private static final String PACKAGE = "org.mariuszgromada.math.mxparser.";
    private static final Map<String, Method> METHODS = new HashMap<>();
    private static final Map<String, DoubleUnaryOperator> REAL_FUNCTIONS = realFunctions();
    private static final Set<String> ORACLES = new HashSet<>(Arrays.asList(
            "completion", "abs", "ceil", "floor", "sqrt", "sum", "product", "minimum", "maximum", "average",
            "square-at-point", "sample-square", "false", "true", "string-enum", "count-lines", "count-occurrences",
            "description", "argument-value", "constant-value", "serialized-value", "serialize-success", "ascii-byte",
            "fixture-square", "defined-function", "latex-linear", "mathjson-linear", "recursive-sum",
            "expression-value", "gcd", "lcm", "hex", "base-format", "digit-position", "root"));

    private FuzzTestApi() { }

    static void validate(Map<String, Object> step, boolean mainPackage) {
        String oracle = string(step.get("oracle"));
        require(ORACLES.contains(oracle) || REAL_FUNCTIONS.containsKey(oracle), "Unknown API oracle " + oracle);
        String owner = string(step.get("owner"));
        require(mainPackage ? mainOwner(owner) : libraryOwner(owner), "Owner is outside the public library API: " + owner);
        resolve(step);
    }

    static void validateInventory(List<Map<String, Object>> scenarios, boolean mainPackage) throws IOException {
        Set<String> declared = new HashSet<>();
        for (Map<String, Object> scenario : scenarios) {
            for (Map<String, Object> step : objects(scenario.get("steps"))) {
                if ("api.invoke".equals(step.get("op"))) {
                    declared.add(key(string(step.get("owner")), string(step.get("member")), string(step.get("signature"))));
                } else if (mainPackage && "api.construct".equals(step.get("op"))) {
                    declared.add(constructorProfile(string(step.get("owner")), string(step.get("signature")),
                            string(step.get("profile"))));
                }
            }
        }
        Set<String> inventory = new TreeSet<>();
        for (String entry : classEntries()) {
            String name = entry.replace('/', '.');
            if (!name.startsWith(PACKAGE) || !name.endsWith(".class")) continue;
            String owner = name.substring(PACKAGE.length(), name.length() - ".class".length());
            if (mainPackage ? !mainOwner(owner) : !libraryOwner(owner)) continue;
            Class<?> type = load(owner);
            if (!publicType(type)) continue;
            for (Method method : type.getDeclaredMethods()) {
                if (publicMethod(method)) inventory.add(key(owner, method.getName(), descriptor(method)));
            }
            if (mainPackage) {
                for (Constructor<?> constructor : type.getDeclaredConstructors()) {
                    if (!publicConstructor(constructor)) continue;
                    for (String profile : FuzzTestConstructors.profiles(constructor)) {
                        inventory.add(constructorProfile(owner, descriptor(constructor), profile));
                    }
                }
            }
        }
        require(!inventory.isEmpty(), "Public API inventory is empty");
        Set<String> unmatched = new TreeSet<>(declared);
        unmatched.removeAll(inventory);
        inventory.removeAll(declared);
        require(inventory.isEmpty() && unmatched.isEmpty(),
                "API catalog differs from compiled public inventory; missing=" + inventory + ", extra=" + unmatched);
    }

    private static List<String> classEntries() throws IOException {
        Path origin;
        try {
            origin = Paths.get(Expression.class.getProtectionDomain().getCodeSource().getLocation().toURI());
        } catch (URISyntaxException e) {
            throw new IOException("Cannot locate the compiled library API", e);
        }
        if (Files.isDirectory(origin)) {
            try (Stream<Path> paths = Files.walk(origin)) {
                return paths.filter(Files::isRegularFile).map(path -> origin.relativize(path).toString().replace('\\', '/'))
                        .collect(Collectors.toList());
            }
        }
        try (JarFile jar = new JarFile(origin.toFile())) {
            return jar.stream().map(entry -> entry.getName()).collect(Collectors.toList());
        }
    }

    private static Method resolve(Map<String, Object> step) {
        String owner = string(step.get("owner"));
        String member = string(step.get("member"));
        String signature = string(step.get("signature"));
        String id = key(owner, member, signature);
        Method cached = METHODS.get(id);
        if (cached != null) return cached;
        require(mainOwner(owner) || libraryOwner(owner), "Owner is outside the public library API: " + owner);
        Class<?> type = load(owner);
        require(publicType(type), "Inaccessible target: " + owner);
        for (Method candidate : type.getDeclaredMethods()) {
            if (candidate.getName().equals(member) && publicMethod(candidate) && signature.equals(descriptor(candidate))) {
                FuzzTestApiInputs.validate(candidate);
                METHODS.put(id, candidate);
                return candidate;
            }
        }
        throw new IllegalArgumentException("Unknown public API overload: " + id);
    }

    private static boolean libraryOwner(String owner) {
        return owner.matches("(?:mathcollection\\.|parsertokens\\.)?[A-Za-z][A-Za-z0-9]*(?:\\$[A-Za-z][A-Za-z0-9]*)*")
                && !owner.equals("Tutorial") && !owner.startsWith("Tutorial$");
    }

    static boolean mainOwner(String owner) {
        return !owner.isEmpty() && Character.isJavaIdentifierStart(owner.codePointAt(0))
                && owner.codePoints().allMatch(Character::isJavaIdentifierPart);
    }

    static Class<?> load(String owner) {
        try {
            return Class.forName(PACKAGE + owner, false, FuzzTestApi.class.getClassLoader());
        } catch (ClassNotFoundException e) {
            throw new IllegalArgumentException("Unknown public API target: " + owner, e);
        }
    }

    static boolean publicType(Class<?> type) {
        for (Class<?> owner = type; owner != null; owner = owner.getEnclosingClass()) {
            if (!Modifier.isPublic(owner.getModifiers()) || owner.isSynthetic()) return false;
        }
        return true;
    }

    private static boolean publicMethod(Method method) {
        int flags = method.getModifiers();
        return Modifier.isPublic(flags) && !Modifier.isAbstract(flags) && !method.isSynthetic();
    }

    static boolean publicConstructor(Constructor<?> constructor) {
        return Modifier.isPublic(constructor.getModifiers()) && !constructor.isSynthetic();
    }

    static String descriptor(Constructor<?> constructor) {
        return MethodType.methodType(void.class, constructor.getParameterTypes()).toMethodDescriptorString();
    }

    private static String descriptor(Method method) {
        return MethodType.methodType(method.getReturnType(), method.getParameterTypes()).toMethodDescriptorString();
    }

    private static String key(String owner, String member, String descriptor) {
        return owner + "#" + member + descriptor;
    }

    private static String constructorProfile(String owner, String signature, String profile) {
        return key(owner, "<init>", signature) + "@" + profile;
    }

    static boolean invoke(Map<String, Object> step, Map<String, Object> observation, Path caseFiles) throws Throwable {
        Method method = resolve(step);
        String oracle = string(step.get("oracle"));
        observation.put("api", fields("owner", step.get("owner"), "member", step.get("member"), "signature", step.get("signature")));
        observation.put("oracle", oracle);
        observation.put("phase", "fixture");
        try (FuzzTestApiInputs fixture = new FuzzTestApiInputs(method, (int) integer(step.get("value")), caseFiles)) {
            Object receiver = fixture.receiver();
            Object[] arguments = fixture.arguments();
            Object[] oracleInputs = arguments.clone();
            for (int i = 0; i < arguments.length; i++) {
                if (arguments[i] instanceof long[]) oracleInputs[i] = ((long[]) arguments[i]).clone();
                if (arguments[i] instanceof double[]) oracleInputs[i] = ((double[]) arguments[i]).clone();
            }
            List<Object> rendered = new ArrayList<>(arguments.length);
            for (Object item : arguments) rendered.add(describe(fixture.reportInput(item)));
            observation.put("arguments", rendered);
            observation.put("phase", "call");
            Object actual;
            try {
                actual = fixture.call(receiver, arguments);
            } catch (InvocationTargetException failure) {
                observation.put("invoked", true);
                throw failure.getCause();
            } catch (Throwable failure) {
                if (fixture.sampleEntered()) observation.put("invoked", true);
                throw failure;
            }
            observation.put("invoked", true);
            fixture.returned(actual);
            observation.put("phase", "oracle");
            observation.put("actual", describe(actual));
            return check(oracle, receiver, oracleInputs, actual, fixture, observation);
        }
    }

    private static boolean check(String oracle, Object receiver, Object[] args, Object result, FuzzTestApiInputs fixture,
                                 Map<String, Object> observation) {
        DoubleUnaryOperator reference = REAL_FUNCTIONS.get(oracle);
        if (reference != null) {
            double expected = reference.applyAsDouble(number(args[0]));
            double actual = number(result);
            observation.put("expected", describe(expected));
            return Math.abs(actual - expected) <= 1e-12 * Math.max(1.0, Math.abs(expected));
        }
        Object actual = result;
        Object expected;
        switch (oracle) {
            case "completion":
                observation.put("expected", "normal completion");
                return true;
            case "abs": expected = Math.abs(number(args[0])); break;
            case "ceil": expected = Math.ceil(number(args[0])); break;
            case "floor": expected = Math.floor(number(args[0])); break;
            case "sqrt": expected = Math.sqrt(number(args[0])); break;
            case "sum": expected = fold(args[0], 0, (a, b) -> a + b); break;
            case "product": expected = fold(args[0], 1, (a, b) -> a * b); break;
            case "minimum": expected = fold(args[0], Double.POSITIVE_INFINITY, Math::min); break;
            case "maximum": expected = fold(args[0], Double.NEGATIVE_INFINITY, Math::max); break;
            case "average": expected = fold(args[0], 0, (a, b) -> a + b) / Array.getLength(args[0]); break;
            case "square-at-point": expected = number(args[2]) * number(args[2]); break;
            case "sample-square": expected = new double[]{1, 4, 9}; break;
            case "fixture-square": expected = fixture.sample() * fixture.sample(); break;
            case "recursive-sum": expected = fixture.sample() * (fixture.sample() + 1) / 2; break;
            case "expression-value": expected = fixture.sample() + 5; break;
            case "root":
                observation.put("expected", fixture.sample());
                return Math.abs(number(result) - fixture.sample()) <= 1e-8;
            case "gcd": expected = integerFold(args, false); break;
            case "lcm": expected = integerFold(args, true); break;
            case "hex": expected = Long.toHexString(((Number) args[0]).longValue()); break;
            case "base-format":
                expected = Long.toString(((Number) args[0]).longValue(), ((Number) args[1]).intValue());
                actual = result instanceof String ? ((String) result).toLowerCase(java.util.Locale.ROOT) : result;
                break;
            case "digit-position":
                String digits = Long.toString(((Number) args[0]).longValue());
                expected = digits.charAt(((Number) args[1]).intValue() - 1) - '0';
                break;
            case "ascii-byte": expected = Character.toString((char) (int) number(args[0])); break;
            case "true": expected = true; break;
            case "false": expected = false; break;
            case "string-enum": expected = args[0]; actual = result instanceof Enum ? ((Enum<?>) result).name() : result; break;
            case "count-lines": expected = 2; break;
            case "count-occurrences": expected = 2; break;
            case "description": expected = args[0]; actual = fixture.getDescription(receiver); break;
            case "argument-value": expected = args[0]; actual = ((Argument) receiver).getArgumentValue(); break;
            case "constant-value": expected = args[0]; actual = ((Constant) receiver).getConstantValue(); break;
            case "defined-function":
                expected = 2 * fixture.sample();
                Function function = definedFunction(receiver, (String) args[0]);
                actual = function == null ? null : function.calculate((double) fixture.sample());
                break;
            case "latex-linear":
                expected = 3 * fixture.sample();
                LaTeX.Result<?> latex = (LaTeX.Result<?>) result;
                actual = latex.isSuccess() && latex.getValue() instanceof Expression ? ((Expression) latex.getValue()).calculate() : null;
                if (latex.getError() != null) observation.put("diagnostic", latex.getError().getCode());
                break;
            case "mathjson-linear":
                expected = 2 * fixture.sample();
                MathJSON.Result<?> mathJson = (MathJSON.Result<?>) result;
                actual = mathJson.isSuccess() && mathJson.getValue() instanceof Expression ? ((Expression) mathJson.getValue()).calculate() : null;
                if (mathJson.getError() != null) observation.put("diagnostic", mathJson.getError().getCode());
                break;
            case "serialized-value": expected = fixture.payload(); break;
            case "serialize-success":
                observation.put("expected", "nonempty serialized value");
                return result instanceof String && !((String) result).isEmpty()
                        || result instanceof byte[] && ((byte[]) result).length > 0;
            default: throw new IllegalArgumentException("Unknown API oracle " + oracle);
        }
        observation.put("expected", describe(expected));
        observation.put("checked", describe(actual));
        if (expected instanceof Number && actual instanceof Number) return number(expected) == number(actual);
        if (expected instanceof double[] && actual instanceof double[]) return Arrays.equals((double[]) expected, (double[]) actual);
        return expected.equals(actual);
    }

    private static Function definedFunction(Object receiver, String name) {
        if (receiver instanceof Argument) return ((Argument) receiver).getFunction(name);
        if (receiver instanceof Expression) return ((Expression) receiver).getFunction(name);
        return ((Function) receiver).getFunction(name);
    }

    private static Map<String, DoubleUnaryOperator> realFunctions() {
        Map<String, DoubleUnaryOperator> references = new HashMap<>();
        references.put("sin", Math::sin);
        references.put("cos", Math::cos);
        references.put("tan", Math::tan);
        references.put("asin", Math::asin);
        references.put("acos", Math::acos);
        references.put("atan", Math::atan);
        references.put("sinh", Math::sinh);
        references.put("cosh", Math::cosh);
        references.put("tanh", Math::tanh);
        references.put("exp", Math::exp);
        references.put("ln", Math::log);
        references.put("log10", Math::log10);
        references.put("log2", x -> Math.log(x) / Math.log(2.0));
        return references;
    }

    private static double fold(Object array, double start, java.util.function.DoubleBinaryOperator operation) {
        for (int i = 0; i < Array.getLength(array); i++) start = operation.applyAsDouble(start, number(Array.get(array, i)));
        return start;
    }

    private static long integerFold(Object[] arguments, boolean lcm) {
        boolean array = arguments[0].getClass().isArray();
        int length = array ? Array.getLength(arguments[0]) : 2;
        BigInteger result = lcm ? BigInteger.ONE : BigInteger.ZERO;
        for (int i = 0; i < length; i++) {
            Number value = (Number) (array ? Array.get(arguments[0], i) : arguments[i]);
            BigInteger n = BigInteger.valueOf(value.longValue()).abs();
            BigInteger gcd = result.gcd(n);
            result = lcm ? result.divide(gcd).multiply(n) : gcd;
        }
        return result.longValueExact();
    }

    private static double number(Object value) {
        return ((Number) value).doubleValue();
    }

    private static Object describe(Object value) {
        if (value == null || value instanceof Boolean || value instanceof Byte || value instanceof Short
                || value instanceof Integer || value instanceof Long) return value;
        if (value instanceof Double || value instanceof Float) {
            double number = ((Number) value).doubleValue();
            if (Double.isNaN(number)) return "NaN";
            if (number == Double.POSITIVE_INFINITY) return "+Infinity";
            if (number == Double.NEGATIVE_INFINITY) return "-Infinity";
            if (Double.doubleToRawLongBits(number) == Long.MIN_VALUE) return "-0";
            return number;
        }
        if (value instanceof String || value instanceof Character || value instanceof Enum) {
            String text = value.toString();
            return text.length() <= 256 ? text : fields("characters", text.length(), "sha256", FuzzTestJson.sha256(text));
        }
        if (value.getClass().isArray()) {
            int length = Array.getLength(value);
            if (value instanceof byte[] || length > 12) return fields("type", value.getClass().getTypeName(), "length", length);
            List<Object> items = new ArrayList<>(length);
            for (int i = 0; i < length; i++) items.add(describe(Array.get(value, i)));
            return items;
        }
        if (value instanceof Collection) return fields("type", "Collection", "size", ((Collection<?>) value).size());
        return fields("type", value.getClass().getName());
    }
}
