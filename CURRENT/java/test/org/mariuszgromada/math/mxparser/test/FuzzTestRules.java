/*
 * @(#)FuzzTestRules.java        6.2.0    2026-11-30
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

import java.io.IOException;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

import static org.mariuszgromada.math.mxparser.test.FuzzTestJson.fields;

/** Catalog validation, case generation and replay. All arithmetic here is independent of mXparser. */
final class FuzzTestRules {
    static final long INDEX_LIMIT = 1L << 32;
    private static final Pattern ID = Pattern.compile("[A-Za-z0-9_.-]+");
    private static final Pattern ARGUMENT = Pattern.compile("[A-Za-z][A-Za-z0-9_]*");
    private static final Pattern PLACEHOLDER = Pattern.compile("\\{\\{([^{}]*)}}");
    private static final Pattern SEED = Pattern.compile("[0-9a-f]{16}");
    private static final Pattern DIGEST = Pattern.compile("[0-9a-f]{64}");

    private FuzzTestRules() { }

    static final class Catalog {
        final String id;
        final String kind;
        final String digest;
        final long format;
        final List<Map<String, Object>> scenarios;

        Catalog(Path path, boolean control) throws IOException {
            Map<String, Object> catalog = object(FuzzTestJson.read(path));
            keys(catalog, "catalog", "format", "generator", "kind", "scenarios");
            format = header(catalog, control);
            id = string(catalog.get("catalog"));
            kind = string(catalog.get("kind"));
            digest = FuzzTestJson.sha256(FuzzTestJson.encode(catalog));
            scenarios = objects(catalog.get("scenarios"));
            require(!scenarios.isEmpty(), "Expected at least one scenario");
            Set<String> names = new HashSet<>();
            for (Map<String, Object> scenario : scenarios) {
                keys(scenario, "id", "draws", "steps");
                String name = identifier(scenario.get("id"));
                require(names.add(name), "Duplicate scenario " + name);
                Map<String, Range> ranges = new HashMap<>();
                for (Map<String, Object> draw : objects(scenario.get("draws"))) {
                    String drawName = identifier(draw.get("name"));
                    require(ranges.putIfAbsent(drawName, drawRange(draw)) == null, "Duplicate draw " + drawName);
                }
                try {
                    validateSteps(scenario.get("steps"), ranges, control, false, format);
                } catch (IllegalArgumentException e) {
                    throw new IllegalArgumentException(name + ": " + e.getMessage(), e);
                }
            }
            if (format == 2 && id.equals("mxparser-public-api-v2")) FuzzTestApi.validateInventory(scenarios, false);
            if (format == 3 && id.equals("mxparser-main-api-v3")) FuzzTestApi.validateInventory(scenarios, true);
        }

        Selection select(long start, long count, Set<String> names) {
            List<Integer> slots = new ArrayList<>();
            Set<String> unknown = new HashSet<>(names);
            long available = 0;
            for (int slot = 0; slot < scenarios.size(); slot++) {
                String id = string(scenarios.get(slot).get("id"));
                if (names.isEmpty() || unknown.remove(id)) {
                    slots.add(slot);
                    long first = start + Math.floorMod(slot - start, (long) scenarios.size());
                    if (first < INDEX_LIMIT) available += 1 + (INDEX_LIMIT - 1 - first) / scenarios.size();
                }
            }
            require(unknown.isEmpty(), "Unknown scenario: " + unknown);
            require(count > 0 && count <= available, "Selection exceeds the range of available case indices");
            return new Selection(start, count, scenarios.size(), slots);
        }

        Map<String, Object> generate(String seed, long index) {
            Map<String, Object> scenario = scenarios.get((int) (index % scenarios.size()));
            SplitMix64 random = new SplitMix64(Long.parseUnsignedLong(seed, 16), index);
            Map<String, Range> values = new HashMap<>();
            List<List<Object>> drawn = new ArrayList<>();
            for (Map<String, Object> draw : objects(scenario.get("draws"))) {
                String name = string(draw.get("name"));
                long value;
                if (draw.containsKey("int")) {
                    List<?> endpoints = list(draw.get("int"));
                    long low = integer(endpoints.get(0));
                    value = low + sample(integer(endpoints.get(1)) - low + 1, random::nextUpperWord);
                } else {
                    List<?> choices = list(draw.get("choose"));
                    value = integer(choices.get((int) sample(choices.size(), random::nextUpperWord)));
                }
                values.put(name, new Range(value, value));
                drawn.add(Arrays.asList(name, value));
            }
            List<Map<String, Object>> steps = new ArrayList<>();
            for (Map<String, Object> template : objects(scenario.get("steps"))) {
                Map<String, Object> step = new LinkedHashMap<>(template);
                if (step.get("text") instanceof String) {
                    step.put("text", expand((String) step.get("text"), values));
                }
                if (step.containsKey("value")) step.put("value", number(step.get("value"), values).low);
                if ("expression.calculate".equals(step.get("op")) && !isNan(step.get("expect"))) {
                    step.put("expect", number(step.get("expect"), values).low);
                }
                steps.add(step);
            }
            return fields("catalog", id, "draws", drawn, "format", format, "generator", 1, "index", index,
                    "kind", kind, "rulesSha256", digest, "scenario", scenario.get("id"), "seed", seed, "steps", steps);
        }
    }

    static final class Selection {
        private final int period;
        private final List<Integer> slots;
        private long remaining;
        private long base;
        private int position;

        Selection(long start, long count, int period, List<Integer> slots) {
            this.period = period;
            this.slots = slots;
            remaining = count;
            base = start - start % period;
            int offset = (int) (start % period);
            while (position < slots.size() && slots.get(position) < offset) position++;
            moveToNextPeriod();
        }

        boolean hasNext() {
            return remaining > 0;
        }

        long next() {
            long index = base + slots.get(position++);
            remaining--;
            moveToNextPeriod();
            return index;
        }

        private void moveToNextPeriod() {
            if (position == slots.size()) {
                base += period;
                position = 0;
            }
        }
    }

    static List<Map<String, Object>> replay(Path path, boolean control) throws IOException {
        Object data = FuzzTestJson.read(path);
        List<Map<String, Object>> cases = data instanceof List ? objects(data) : Collections.singletonList(object(data));
        require(!cases.isEmpty(), "Replay requires at least one case");
        Map<String, Object> first = cases.get(0);
        Set<Long> indices = new HashSet<>();
        for (Map<String, Object> record : cases) {
            keys(record, "catalog", "draws", "format", "generator", "index", "kind", "rulesSha256", "scenario", "seed", "steps");
            long format = header(record, control);
            String seed = string(record.get("seed"));
            String digest = string(record.get("rulesSha256"));
            require(SEED.matcher(seed).matches(), "Invalid replay seed");
            require(DIGEST.matcher(digest).matches(), "Invalid replay rulesSha256");
            for (String key : Arrays.asList("seed", "rulesSha256", "catalog", "format")) {
                require(first.get(key).equals(record.get(key)), "Replay records must come from one run: " + key);
            }
            identifier(record.get("scenario"));
            long index = integer(record.get("index"));
            require(index >= 0 && index < INDEX_LIMIT && indices.add(index), "Invalid or duplicate replay index");
            Set<String> drawn = new HashSet<>();
            for (Object value : list(record.get("draws"))) {
                List<?> pair = list(value);
                require(pair.size() == 2 && drawn.add(identifier(pair.get(0))), "Invalid replay draw");
                integer(pair.get(1));
            }
            validateSteps(record.get("steps"), Collections.emptyMap(), control, true, format);
        }
        return cases;
    }

    private static long header(Map<String, Object> value, boolean control) {
        long format = integer(value.get("format"));
        require((format == 1 || (format == 2 || format == 3) && !control) && integer(value.get("generator")) == 1,
                "Unsupported format or generator version");
        identifier(value.get("catalog"));
        require((control ? "control" : "normal").equals(value.get("kind")),
                control ? "--control requires a control catalog or record" : "Expected kind=normal; controls require --control");
        return format;
    }

    private static Range drawRange(Map<String, Object> draw) {
        if (draw.containsKey("int")) {
            keys(draw, "int", "name");
            List<?> bounds = list(draw.get("int"));
            require(bounds.size() == 2, "Expected two range endpoints");
            Range range = new Range(integer(bounds.get(0)), integer(bounds.get(1)));
            long width = range.high - range.low + 1;
            require(width >= 1 && width <= INDEX_LIMIT, "Draw range is out of bounds");
            return range;
        }
        keys(draw, "choose", "name");
        List<?> choices = list(draw.get("choose"));
        require(!choices.isEmpty(), "Expected at least one draw choice");
        long low = integer(choices.get(0));
        long high = low;
        for (Object choice : choices) {
            long value = integer(choice);
            low = Math.min(low, value);
            high = Math.max(high, value);
        }
        return new Range(low, high);
    }

    private enum Binding { ARGUMENT, EXPRESSION, TEXT }

    private static void validateSteps(Object value, Map<String, Range> draws, boolean control, boolean resolved, long format) {
        List<Map<String, Object>> steps = objects(value);
        require(!steps.isEmpty(), "Expected at least one step");
        Map<String, Binding> bindings = new HashMap<>();
        for (Map<String, Object> step : steps) {
            String op = string(step.get("op"));
            Binding bound = null;
            Object expect = step.get("expect");
            switch (op) {
                case "api.invoke":
                    require(format >= 2, "API invocation requires format 2 or later");
                    keys(step, "op", "owner", "member", "signature", "oracle", "value");
                    FuzzTestApi.validate(step, format == 3);
                    Range samples = resolved ? new Range(integer(step.get("value")), integer(step.get("value")))
                            : number(step.get("value"), draws);
                    require(samples.low >= 1 && samples.high <= 8, "API fixture variation must be within 1..8");
                    break;
                case "api.construct":
                    require(format == 3, "Constructor invocation requires format 3");
                    keys(step, "op", "owner", "signature", "profile", "value");
                    FuzzTestConstructors.validate(step);
                    Range constructorSamples = resolved ? new Range(integer(step.get("value")), integer(step.get("value")))
                            : number(step.get("value"), draws);
                    require(constructorSamples.low >= 0 && constructorSamples.high <= Integer.MAX_VALUE,
                            "Constructor fixture seed must be within 0..2147483647");
                    break;
                case "argument.new":
                    keys(step, "op", "as", "name", "value");
                    bound = Binding.ARGUMENT;
                    break;
                case "argument.set":
                    keys(step, "op", "target", "value");
                    binding(bindings, step.get("target"), Binding.ARGUMENT);
                    break;
                case "expression.new":
                    keys(step, "op", "arguments", "as", "text");
                    bound = Binding.EXPRESSION;
                    break;
                case "expression.setText":
                    keys(step, "op", "target", "text");
                    break;
                case "expression.checkSyntax":
                    keys(step, "op", "target", "expect");
                    require(expect instanceof Boolean, "Expected a boolean for " + op);
                    break;
                case "expression.calculate":
                    keys(step, "op", "target", "expect");
                    if (!isNan(expect)) validateNumber(expect, draws, resolved);
                    break;
                case "expression.clone":
                    keys(step, "op", "target", "as");
                    bound = Binding.EXPRESSION;
                    break;
                case "expression.argument":
                    keys(step, "op", "target", "name", "as");
                    bound = Binding.ARGUMENT;
                    break;
                case "mathjson.import":
                case "latex.import":
                    Map<String, Object> result = object(expect);
                    if ("success".equals(result.get("result"))) {
                        keys(result, "result");
                        keys(step, "op", "arguments", "as", "expect", "text");
                        bound = Binding.EXPRESSION;
                    } else {
                        keys(result, "result", "code");
                        require("error".equals(result.get("result")), "Invalid import expectation");
                        identifier(result.get("code"));
                        keys(step, "op", "arguments", "expect", "text");
                    }
                    break;
                case "mathjson.export":
                case "latex.export":
                    keys(step, "op", "target", "as", "expect");
                    require(Collections.singletonMap("result", "success").equals(expect), "Invalid export expectation");
                    bound = Binding.TEXT;
                    break;
                case "fault.throw":
                case "fault.abort":
                case "fault.hang":
                    require(control, "Fault operations require --control");
                    keys(step, "op");
                    break;
                default:
                    throw new IllegalArgumentException("Unknown operation " + op);
            }
            if (step.containsKey("target") && !"argument.set".equals(op)) {
                binding(bindings, step.get("target"), Binding.EXPRESSION);
            }
            if (step.containsKey("arguments")) {
                for (Object arg : list(step.get("arguments"))) binding(bindings, arg, Binding.ARGUMENT);
            }
            if (step.containsKey("name")) {
                require(ARGUMENT.matcher(string(step.get("name"))).matches(), "Invalid argument name");
            }
            if (step.containsKey("value")) validateNumber(step.get("value"), draws, resolved);
            if (step.containsKey("text")) {
                Object input = step.get("text");
                if (input instanceof String) {
                    if (!resolved) expand((String) input, draws);
                } else {
                    Map<String, Object> ref = object(input);
                    keys(ref, "textRef");
                    binding(bindings, ref.get("textRef"), Binding.TEXT);
                }
            }
            if (bound != null) {
                String name = identifier(step.get("as"));
                require(bindings.putIfAbsent(name, bound) == null, "Duplicate binding " + name);
            }
        }
    }

    private static String expand(String text, Map<String, Range> draws) {
        Matcher template = PLACEHOLDER.matcher(text);
        StringBuffer result = new StringBuffer();
        while (template.find()) {
            String name = template.group(1);
            Range range = draws.get(name);
            require(range != null, "Unknown draw in template: " + name);
            template.appendReplacement(result, Long.toString(range.low));
        }
        return template.appendTail(result).toString();
    }

    private static void validateNumber(Object value, Map<String, Range> draws, boolean resolved) {
        if (resolved) integer(value);
        else number(value, draws);
    }

    static boolean isNan(Object value) {
        return Collections.singletonMap("nan", true).equals(value);
    }

    private static Range number(Object value, Map<String, Range> draws) {
        if (value instanceof Long) {
            long number = integer(value);
            return new Range(number, number);
        }
        Map<String, Object> operation = object(value);
        require(operation.size() == 1, "Expected one numeric operator");
        Map.Entry<String, Object> entry = operation.entrySet().iterator().next();
        if ("ref".equals(entry.getKey())) {
            String name = identifier(entry.getValue());
            Range range = draws.get(name);
            require(range != null, "Unknown numeric draw: " + name);
            return range;
        }
        boolean multiply = "mul".equals(entry.getKey());
        require(multiply || "add".equals(entry.getKey()), "Unknown numeric operator " + entry.getKey());
        List<?> operands = list(entry.getValue());
        require(operands.size() == 2, "Expected two numeric operands");
        Range a = number(operands.get(0), draws);
        Range b = number(operands.get(1), draws);
        if (!multiply) return new Range(a.low + b.low, a.high + b.high);
        long low = Long.MAX_VALUE;
        long high = Long.MIN_VALUE;
        try {
            for (long x : new long[]{a.low, a.high}) {
                for (long y : new long[]{b.low, b.high}) {
                    long product = Math.multiplyExact(x, y);
                    low = Math.min(low, product);
                    high = Math.max(high, product);
                }
            }
        } catch (ArithmeticException e) {
            throw new IllegalArgumentException("Expected calculation exceeds safe integer range", e);
        }
        return new Range(low, high);
    }

    private static final class Range {
        final long low;
        final long high;

        Range(long low, long high) {
            require(low >= -FuzzTestJson.SAFE_INTEGER && high <= FuzzTestJson.SAFE_INTEGER,
                    "Expected calculation exceeds safe integer range");
            this.low = low;
            this.high = high;
        }
    }

    static final class SplitMix64 {
        private long state;

        SplitMix64(long seed, long index) {
            state = seed + (index << 32);
        }

        long next() {
            state += 0x9e3779b97f4a7c15L;
            long z = state;
            z = (z ^ (z >>> 30)) * 0xbf58476d1ce4e5b9L;
            z = (z ^ (z >>> 27)) * 0x94d049bb133111ebL;
            return z ^ (z >>> 31);
        }

        long nextUpperWord() {
            return next() >>> 32;
        }
    }

    static long sample(long n, java.util.function.LongSupplier words) {
        long limit = INDEX_LIMIT - INDEX_LIMIT % n;
        long value;
        do {
            value = words.getAsLong();
        } while (value >= limit);
        return value % n;
    }

    private static void binding(Map<String, Binding> bindings, Object key, Binding type) {
        String name = identifier(key);
        require(bindings.get(name) == type, "Expected " + type + " binding " + name);
    }

    private static String identifier(Object value) {
        String id = string(value);
        require(ID.matcher(id).matches(), "Invalid identifier " + id);
        return id;
    }

    static void keys(Map<String, Object> object, String... expected) {
        require(object.size() == expected.length && object.keySet().containsAll(Arrays.asList(expected)),
                "Expected fields " + Arrays.toString(expected) + ", received " + object.keySet());
    }

    @SuppressWarnings("unchecked") // FuzzTestJson only parses string keys.
    static Map<String, Object> object(Object value) {
        require(value instanceof Map, "Expected a JSON object");
        return (Map<String, Object>) value;
    }

    static List<?> list(Object value) {
        require(value instanceof List, "Expected a JSON array");
        return (List<?>) value;
    }

    static List<Map<String, Object>> objects(Object value) {
        List<Map<String, Object>> result = new ArrayList<>();
        for (Object item : list(value)) result.add(object(item));
        return result;
    }

    static String string(Object value) {
        require(value instanceof String, "Expected a JSON string");
        return (String) value;
    }

    static long integer(Object value) {
        require(value instanceof Long, "Expected a JSON integer");
        return (Long) value;
    }

    static void require(boolean valid, String message) {
        if (!valid) throw new IllegalArgumentException(message);
    }
}
