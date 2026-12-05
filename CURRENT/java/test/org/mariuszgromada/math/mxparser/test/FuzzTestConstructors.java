/*
 * @(#)FuzzTestConstructors.java        6.2.0    2026-11-30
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
import org.mariuszgromada.math.mxparser.ArgumentExtension;
import org.mariuszgromada.math.mxparser.Constant;
import org.mariuszgromada.math.mxparser.Expression;
import org.mariuszgromada.math.mxparser.Function;
import org.mariuszgromada.math.mxparser.FunctionExtension;
import org.mariuszgromada.math.mxparser.FunctionExtensionVariadic;
import org.mariuszgromada.math.mxparser.PrimitiveElement;
import org.mariuszgromada.math.mxparser.RecursiveArgument;

import java.lang.reflect.Constructor;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Modifier;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Random;

import static org.mariuszgromada.math.mxparser.test.FuzzTestJson.fields;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.integer;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.require;
import static org.mariuszgromada.math.mxparser.test.FuzzTestRules.string;

/** Reproducible main-package constructor profiles and independent expectations. */
final class FuzzTestConstructors {
    private static final List<String> TEXT_PROFILES = Arrays.asList("valid", "boundary", "reject", "raw");
    private static final Map<String, Constructor<?>> CONSTRUCTORS = new HashMap<>();
    private static final int[] RAW_ALPHABET = ("xyzXYZ019_.*+-/()[]=,;\r\n\t \0"
            + "\u00e9e\u0301\u03c0\u03b1\u4e2d\u00d7\u2212\u221a\ud83d\ude00\ufffd").codePoints().toArray();

    private FuzzTestConstructors() { }

    static List<String> profiles(Constructor<?> constructor) {
        for (Class<?> type : constructor.getParameterTypes()) {
            if (type == String.class || type == String[].class) return TEXT_PROFILES;
        }
        return Collections.singletonList("object");
    }

    static void validate(Map<String, Object> step) {
        Constructor<?> constructor = resolve(step);
        require(profiles(constructor).contains(string(step.get("profile"))), "Invalid constructor profile");
        require(!Modifier.isAbstract(constructor.getDeclaringClass().getModifiers()),
                "No constructor fixture for abstract type: " + constructor);
        for (Class<?> type : constructor.getParameterTypes()) {
            require(type == String.class || type == String[].class || type == PrimitiveElement[].class
                    || type == Argument.class || type == ArgumentExtension.class || type == FunctionExtension.class
                    || type == FunctionExtensionVariadic.class || type == int.class || type == double.class || type == boolean.class,
                    "Missing constructor argument fixture for " + constructor);
        }
    }

    private static Constructor<?> resolve(Map<String, Object> step) {
        String owner = string(step.get("owner"));
        String signature = string(step.get("signature"));
        String key = owner + signature;
        Constructor<?> cached = CONSTRUCTORS.get(key);
        if (cached != null) return cached;
        require(FuzzTestApi.mainOwner(owner), "Constructor owner is outside the main library package: " + owner);
        Class<?> type = FuzzTestApi.load(owner);
        require(FuzzTestApi.publicType(type), "Inaccessible constructor type: " + owner);
        for (Constructor<?> candidate : type.getDeclaredConstructors()) {
            if (FuzzTestApi.publicConstructor(candidate) && signature.equals(FuzzTestApi.descriptor(candidate))) {
                CONSTRUCTORS.put(key, candidate);
                return candidate;
            }
        }
        throw new IllegalArgumentException("Unknown public constructor: " + key);
    }

    static boolean invoke(Map<String, Object> step, Map<String, Object> observation) throws Throwable {
        Constructor<?> constructor = resolve(step);
        String profile = string(step.get("profile"));
        observation.put("api", fields("owner", step.get("owner"), "member", "<init>", "signature", step.get("signature")));
        observation.put("profile", profile);
        observation.put("phase", "fixture");
        Fixture fixture = new Fixture(constructor, profile, integer(step.get("value")));
        Object[] arguments = fixture.arguments();
        List<Object> inputs = new ArrayList<>(arguments.length);
        for (Object value : arguments) inputs.add(describeArgument(value));
        observation.put("arguments", inputs);
        observation.put("phase", "call");
        Object instance;
        try {
            instance = constructor.newInstance(arguments);
        } catch (InvocationTargetException failure) {
            observation.put("invoked", true);
            throw failure.getCause();
        }
        observation.put("invoked", true);
        observation.put("phase", "oracle");
        return fixture.check(instance, observation);
    }

    private static Object describeArgument(Object argument) {
        if (argument == null || argument instanceof String || argument instanceof Number || argument instanceof Boolean) return argument;
        if (argument instanceof String[]) return Arrays.asList((String[]) argument);
        if (argument instanceof PrimitiveElement[]) {
            List<Object> items = new ArrayList<>();
            for (PrimitiveElement element : (PrimitiveElement[]) argument) items.add(describeArgument(element));
            return items;
        }
        if (argument instanceof Argument) {
            Argument item = (Argument) argument;
            return fields("type", "Argument", "name", item.getArgumentName(), "value", item.getArgumentValue());
        }
        if (argument instanceof FixedArgument) return fields("type", "ArgumentExtension", "value", ((FixedArgument) argument).value);
        if (argument instanceof FixedFunction) return fields("type", "FunctionExtension", "offset", ((FixedFunction) argument).offset);
        if (argument instanceof VariadicFunction) return fields("type", "FunctionExtensionVariadic", "offset", ((VariadicFunction) argument).offset);
        return fields("type", argument.getClass().getName());
    }

    private static final class Fixture {
        private final Class<?> owner;
        private final Class<?>[] types;
        private final String profile;
        private final Random random;
        private final int input;
        private final int offset;
        private final int coefficient;
        private final int probe;
        private final String name;
        private final String parameter;
        private String description;
        private double expected;
        private boolean checkDescription;
        private double[] functionParameters;
        private int invalidSlot = -1;

        Fixture(Constructor<?> constructor, String profile, long seed) {
            owner = constructor.getDeclaringClass();
            types = constructor.getParameterTypes();
            this.profile = profile;
            random = new Random(seed);
            input = random.nextInt(257) - 128;
            offset = random.nextInt(8193) - 4096;
            coefficient = 1 + random.nextInt(31);
            probe = 1 + random.nextInt(8);
            boolean boundary = profile.equals("boundary");
            name = identifier(boundary ? 33 + random.nextInt(225) : 2 + random.nextInt(24));
            String parameterName = identifier(boundary ? 11 + random.nextInt(53) : 2 + random.nextInt(14));
            // A function or recursive argument and its parameter must have distinct names.
            parameter = name.equals(parameterName) ? parameterName + "p" : parameterName;
        }

        private String identifier(int size) {
            StringBuilder result = new StringBuilder("zz");
            while (result.length() < size) {
                result.append((char) ('a' + random.nextInt(26)));
            }
            return result.toString();
        }

        Object[] arguments() {
            if (profile.equals("object")) {
                if (owner == PrimitiveElement.class) return new Object[]{input};
                if (owner == Expression.class) return new Object[]{dependencies()};
                return new Object[0];
            }
            Object[] result = validArguments();
            if (profile.equals("raw")) {
                for (int i = 0; i < result.length; i++) {
                    if (types[i] == String.class) result[i] = rawText();
                    if (types[i] == String[].class) result[i] = new String[]{rawText(), rawText()};
                }
            } else if (profile.equals("reject")) {
                reject(result);
            }
            return result;
        }

        private Object[] validArguments() {
            if (owner == Expression.class) return new Object[]{padded(formula()), dependencies()};
            if (owner == RecursiveArgument.class) {
                String body = parameter + "+" + name + "(" + parameter + "-1)";
                expected = offset + probe * (probe + 1) / 2.0;
                if (types.length == 2) return new Object[]{padded(name + "(" + parameter + ")=" + body), emptyDefinitions()};
                if (types.length == 3) return new Object[]{padded(name), body, parameter};
                return new Object[]{padded(name), body, new Argument(parameter, input), emptyDefinitions()};
            }
            if (types[1] == double.class) {
                expected = offset;
                if (types.length == 2) return new Object[]{padded(name), (double) offset};
                description = rawText();
                if (description == null) description = "";
                checkDescription = true;
                return new Object[]{padded(name), (double) offset, description};
            }
            if (types[1] == ArgumentExtension.class) {
                expected = offset;
                return new Object[]{padded(name), new FixedArgument(offset)};
            }
            if (types[1] == FunctionExtension.class || types[1] == FunctionExtensionVariadic.class) {
                expected = input + offset;
                functionParameters = new double[]{input};
                Object extension = types[1] == FunctionExtension.class ? new FixedFunction(parameter, offset) : new VariadicFunction(offset);
                return new Object[]{padded(name), extension};
            }
            String formula = formula();
            if (owner == Function.class) {
                if (types.length == 2) {
                    if ((profile.equals("valid") || profile.equals("boundary")) && random.nextBoolean()) {
                        functionParameters = new double[]{input, coefficient};
                        expected = input - 2 * coefficient + functionParameters.length + offset;
                        String body = "par(1)-2*par(2)+[npar]+(" + offset + ")";
                        return new Object[]{padded(name + "(...)=" + body), emptyDefinitions()};
                    }
                    functionParameters = new double[]{input};
                    return new Object[]{padded(name + "(" + parameter + ")=" + formula), emptyDefinitions()};
                }
                if (types[2] == String[].class) {
                    functionParameters = new double[]{input};
                    return new Object[]{padded(name), formula, new String[]{parameter}};
                }
                return new Object[]{padded(name), formula, dependencies()};
            }
            if (types.length == 2) return new Object[]{padded(name + "=" + formula), dependencies()};
            if (types[1] == boolean.class) return new Object[]{padded(name + "=" + formula), random.nextBoolean(), dependencies()};
            return new Object[]{padded(name), formula, dependencies()};
        }

        private String formula() {
            boolean boundary = profile.equals("boundary");
            final String multiplication = boundary && random.nextBoolean() ? "\u00d7" : "*";
            String result;
            switch (random.nextInt(4)) {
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
                    expected = Math.abs(input);
                    break;
                default:
                    result = "min(" + parameter + "," + coefficient + ")";
                    expected = Math.min(input, coefficient);
                    break;
            }
            String join = boundary ? "\t+\t" : "+";
            StringBuilder text = new StringBuilder(result).append(join).append('(').append(offset).append(')');
            expected += offset;
            if (boundary) {
                int terms = 20 + random.nextInt(109);
                for (int i = 0; i < terms; i++) {
                    int term = random.nextInt(17) - 8;
                    text.append(join).append('(').append(term).append(')');
                    expected += term;
                }
                int depth = 1 + random.nextInt(48);
                StringBuilder wrapped = new StringBuilder();
                for (int i = 0; i < depth; i++) wrapped.append('(');
                wrapped.append(text);
                for (int i = 0; i < depth; i++) wrapped.append(')');
                return wrapped.toString();
            }
            return text.toString();
        }

        private void reject(Object[] args) {
            List<Integer> textSlots = new ArrayList<>();
            for (int i = 0; i < types.length; i++) {
                if (types[i] == String.class || types[i] == String[].class) textSlots.add(i);
            }
            invalidSlot = textSlots.get(random.nextInt(textSlots.size()));
            if (types[invalidSlot] == String[].class) {
                switch (random.nextInt(5)) {
                    case 0: args[invalidSlot] = null; break;
                    case 1: args[invalidSlot] = new String[0]; break;
                    case 2: args[invalidSlot] = new String[]{null}; break;
                    case 3: args[invalidSlot] = new String[]{"(" + parameter + ")"}; break;
                    default: args[invalidSlot] = new String[]{parameter, parameter}; break;
                }
                return;
            }
            if (random.nextInt(64) == 0 || owner == Constant.class && invalidSlot == 2) {
                args[invalidSlot] = null;
            } else {
                // Every nonblank choice is malformed as both a name and a formula.
                String[] invalid = {"", " \t\r\n ", ")(", "(1+", "\u0000)", "0" + name + "+)"};
                args[invalidSlot] = invalid[random.nextInt(invalid.length)];
            }
        }

        private String rawText() {
            int kind = random.nextInt(128);
            if (kind == 0) return null;
            if (kind == 1) return "";
            int length = kind < 12 ? 257 + random.nextInt(512) : 1 + random.nextInt(96);
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < length; i++) text.appendCodePoint(RAW_ALPHABET[random.nextInt(RAW_ALPHABET.length)]);
            return text.toString();
        }

        private String padded(String text) {
            return profile.equals("boundary") ? "\r\n\t" + text + "\t \r\n" : text;
        }

        private PrimitiveElement[] dependencies() {
            return new PrimitiveElement[]{new Argument(parameter, input)};
        }

        private PrimitiveElement[] emptyDefinitions() {
            return new PrimitiveElement[0];
        }

        boolean check(Object value, Map<String, Object> observation) {
            if (profile.equals("object")) {
                if (value instanceof Expression) {
                    Expression expression = (Expression) value;
                    expression.setExpressionString(parameter + "+" + "(" + offset + ")");
                    expected = input + offset;
                } else if (owner == PrimitiveElement.class) {
                    int actual = ((PrimitiveElement) value).getMyTypeId();
                    observation.put("expected", input);
                    observation.put("actual", actual);
                    return actual == input;
                } else {
                    observation.put("expected", owner.getName());
                    observation.put("actual", value.getClass().getName());
                    return owner.isInstance(value);
                }
            }
            if (value instanceof RecursiveArgument && !profile.equals("reject") && !profile.equals("raw")) {
                ((RecursiveArgument) value).addBaseCase(0, offset);
            }
            boolean syntax = syntax(value);
            observation.put("syntax", syntax);
            if (profile.equals("raw")) {
                observation.put("expected", "constructor and syntax check finish");
                return true;
            }
            if (profile.equals("reject")) {
                observation.put("invalidSlot", invalidSlot);
                observation.put("expectedSyntax", false);
                return !syntax;
            }
            observation.put("expectedSyntax", true);
            observation.put("expected", expected);
            if (!syntax) return false;
            double actual = calculate(value);
            observation.put("actual", Double.isFinite(actual) ? actual : Double.toString(actual));
            if (checkDescription) {
                String actualDescription = ((Constant) value).getDescription();
                observation.put("expectedDescription", description);
                observation.put("actualDescription", actualDescription);
                if (!description.equals(actualDescription)) return false;
            }
            return expected == actual;
        }

        private boolean syntax(Object value) {
            if (value instanceof Expression) return ((Expression) value).checkSyntax();
            if (value instanceof Argument) return ((Argument) value).checkSyntax();
            if (value instanceof Constant) return ((Constant) value).getSyntaxStatus();
            return ((Function) value).checkSyntax();
        }

        private double calculate(Object value) {
            if (value instanceof Expression) return ((Expression) value).calculate();
            if (value instanceof RecursiveArgument) return ((RecursiveArgument) value).getArgumentValue(probe);
            if (value instanceof Argument) return ((Argument) value).getArgumentValue();
            if (value instanceof Constant) return ((Constant) value).getConstantValue();
            Function function = (Function) value;
            return functionParameters == null ? function.calculate() : function.calculate(functionParameters);
        }
    }

    private static final class FixedArgument implements ArgumentExtension {
        private static final long serialVersionUID = 1L;
        private final int value;

        FixedArgument(int value) { this.value = value; }
        public double getArgumentValue() { return value; }
        public ArgumentExtension clone() { return new FixedArgument(value); }
    }

    private static final class FixedFunction implements FunctionExtension {
        private static final long serialVersionUID = 1L;
        private final String name;
        private final int offset;
        private double value;

        FixedFunction(String name, int offset) { this.name = name; this.offset = offset; }
        public int getParametersNumber() { return 1; }
        public String getParameterName(int index) { return index == 0 ? name : ""; }
        public void setParameterValue(int index, double value) { this.value = value; }
        public double calculate() { return value + offset; }
        public FunctionExtension clone() { return new FixedFunction(name, offset); }
    }

    private static final class VariadicFunction implements FunctionExtensionVariadic {
        private static final long serialVersionUID = 1L;
        private final int offset;

        VariadicFunction(int offset) { this.offset = offset; }
        public double calculate(double... values) {
            double result = offset;
            for (double value : values) result += value;
            return result;
        }
        public FunctionExtensionVariadic clone() { return new VariadicFunction(offset); }
    }
}
