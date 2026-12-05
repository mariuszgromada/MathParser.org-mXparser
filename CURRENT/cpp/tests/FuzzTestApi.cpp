/*
 * @(#)FuzzTestApi.cpp        6.2.0    2026-12-01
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

#include "FuzzTestApi.hpp"

#include <algorithm>
#include <cmath>
#include <cstdio>
#include <numeric>
#include <regex>

namespace fuzztest {
    static bool starts(const std::string& value, std::string_view prefix) {
        return value.compare(0, prefix.size(), prefix) == 0;
    }

    static bool ends(const std::string& value, std::string_view suffix) {
        return value.size() >= suffix.size() && value.compare(value.size() - suffix.size(), suffix.size(), suffix) == 0;
    }

    static std::size_t arity(const std::string& descriptor) {
        std::size_t count = 0;
        for (std::size_t i = 1; i < descriptor.size() && descriptor[i] != ')'; ++count) {
            while (descriptor[i] == '[') ++i;
            i = descriptor[i] == 'L' ? descriptor.find(';', i) + 1 : i + 1;
        }
        return count;
    }

    static const std::set<std::string> cancellationMethods{
        "cancelCalculation", "isCalculationCancelled", "releaseCancellationTokenId",
        "reserveCancellationTokenId", "resetCalculationCancellation"
    };
    static const std::set<std::string> discreteMath{
        "bellNumber", "eulerNumber", "factorial", "factorialFalling", "factorialRising", "binomCoeff",
        "numberOfPermutations", "bernoulliNumber", "Stirling1Number", "Stirling2Number", "worpitzkyNumber",
        "ordinaryHarmonicNumber", "generalizedHarmonicNumber", "fibonacciNumber", "lucasNumber"
    };

    ApiFixture::ApiFixture(const Json& step, std::filesystem::path caseFiles)
        : owner(string(step.at("owner"))), name(string(step.at("member"))), signature(string(step.at("signature"))),
          oracle(string(step.at("oracle"))), sample(static_cast<int>(integer(step.at("value")))),
          operation(ends(name, "WithCancel") ? name.substr(0, name.size() - 10) : name),
          inputs(arity(signature) - (ends(name, "WithCancel") ? 1 : 0)),
          originalThreads(owner == "mXparser" && ends(name, "ThreadsNumber") ? mXparser::getThreadsNumber() : -1),
          caseFiles(std::move(caseFiles)) {}

    ApiFixture::~ApiFixture() {
        if (cancellation >= 0) mXparser::releaseCancellationTokenId(cancellation);
        if (originalThreads > 0) mXparser::setThreadsNumber(originalThreads);
        if (owner == "SerializationUtils") SerializationUtils::disableBinarySerialization();
        if (owner == "StringModel" || (owner == "mXparser" && starts(name, "changeLanguage")))
            StringModel::setDefaultEnglishStringResources();
        if (owner == "mXparser" && (ends(name, "BuiltinToken") || ends(name, "BuiltinTokens"))) {
            mXparser::unremoveAllBuiltinTokens();
            mXparser::unmodifyAllBuiltinTokens();
        }
        if (owner == "mXparser" && name.find("PrimesCache") != std::string::npos) mXparser::setNoPrimesCache();
        mXparser::resetConsoleOutput();
        if (owner == "mXparser" && ends(name, "Prefix")) {
            mXparser::setDefaultConsolePrefix();
            mXparser::setDefaultConsoleOutputPrefix();
        }
        if (!file.empty()) {
            std::error_code error;
            std::filesystem::remove(file, error);
            if (error) std::cerr << "FuzzTest case file cleanup: " << error.message() << '\n';
        }
    }

    void ApiFixture::configure() {
        if (owner == "SerializationUtils" && (starts(name, "serialize") || starts(name, "deserialize")))
            SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
        if (owner == "mathcollection.ProbabilityDistributions") mXparser::setRandomGenerator(wrapper::new_Random(sample));
    }

    std::string ApiFixture::payload() const { return "fuzz-" + std::to_string(sample); }

    ArgumentPtr ApiFixture::x() {
        if (!argumentX) argumentX = new_Argument(S("x"), static_cast<double>(sample));
        return argumentX;
    }
    ConstantPtr ApiFixture::c() {
        if (!constantC) constantC = new_Constant(S("c"), 2);
        return constantC;
    }
    FunctionPtr ApiFixture::f() {
        if (!functionF) functionF = new_Function(S("f(t)=t+1"));
        return functionF;
    }
    ExpressionPtr ApiFixture::expression(const std::string& text, const std::vector<PrimitiveElementPtr>& dependencies) {
        const auto source = S(text);
        const auto definitions = makeList(dependencies);
        return new_Expression(source, definitions);
    }
    ExpressionPtr ApiFixture::square() { return expression("x*x", {x()}); }

    int ApiFixture::whole(std::size_t index) {
        if (index == inputs || operation == "calculateSample") return 0;
        if (owner == "mXparser" && cancellationMethods.count(name) != 0) {
            cancellation = name == "reserveCancellationTokenId" ? sample + 128 : mXparser::acquireCancellationTokenId();
            return cancellation;
        }
        if ((owner == "Argument" || owner == "Expression" || owner == "Function")
                && (starts(operation, "getArgument") || starts(operation, "getConstant") || starts(operation, "getFunction")
                || operation == "getParameterName" || operation == "setArgumentValue")) return 0;
        if (operation == "wait") return 0;
        if (operation == "initPrimesCache") return 31 + sample;
        if (operation == "setThreadsNumber") return 1 + sample % 2;
        if (operation == "convOthBase2Decimal" || operation == "formatNumberInBase") return base();
        if (operation == "convDecimal2OthBase") return index == 1 ? base() : 0;
        if (operation == "polevl" || operation == "p1evl") return 2;
        if (operation == "numberToAsciiString") return sample == 1 ? 7 : 65 + sample;
        if (owner == "RecursiveArgument") return sample;
        if (owner == "mathcollection.MathConstants") return sample % 2 == 0 ? ConstantValue::PI_ID : ConstantValue::EULER_ID;
        if (owner == "mathcollection.Units") return sample % 2 == 0 ? Unit::METRE_ID : Unit::KILOMETRE_ID;
        if (operation == "getRandomVariableValue") return RandomVariable::UNIFORM_ID;
        if (operation == "digitAtPosition") {
            if (index == 0) return 123 + sample;
            return index == 1 ? 1 + sample % 2 : base();
        }
        if (operation == "numberOfDigits") return index == 0 ? 123 + sample : base();
        if (discreteMath.count(operation) != 0) return index == 0 ? 4 + sample % 4 : 1 + sample % 3;
        if (owner == "mathcollection.Calculus") {
            if ((operation == "derivative" && index == 3) || (operation == "derivativeNth" && index == 4))
                return sample % 2 == 0 ? Calculus::GENERAL_DERIVATIVE : Calculus::RIGHT_DERIVATIVE;
            return 10 + sample;
        }
        return 2 + (sample + static_cast<int>(index)) % 5;
    }

    double ApiFixture::decimal(std::size_t index) {
        if (operation == "getFunctionValues") return index == 3 ? 3 : 1;
        if (operation == "getFunctionValue") return sample;
        if (operation == "convOthBase2Decimal") return base();
        if (operation == "numberToAsciiString") return whole(index);
        if (operation == "convDecimal2OthBase" || operation == "formatNumberInBase" || operation == "numberToHexString") return 65 + sample;
        if (owner == "mathcollection.Calculus") {
            if (operation == "integralTrapezoid") {
                if (index == 2) return 1;
                return index == 3 ? 2 + sample % 4 : 1e-5;
            }
            if (operation == "derivative") return index == 2 ? sample : 1e-5;
            if (operation == "derivativeNth") {
                if (index == 1) return 1 + sample % 3;
                return index == 3 ? sample : 1e-5;
            }
            if (operation == "solveBrent") {
                if (index == 2) return 0;
                if (index == 3) return sample + 1;
                if (index == 4) return 1e-8;
                return sample <= 4 ? 20 : 80;
            }
            return 0.5 + sample * 0.125;
        }
        if (owner == "RecursiveArgument") return sample;
        if (inputs == 5 && starts(signature, "(Lorg/mariuszgromada/math/mxparser/Expression;")) return index == 3 ? 2 + sample % 4 : 1;
        if (owner == "mathcollection.NumberTheory") {
            if (operation == "decimalDigitAtPosition") return index == 0 ? 123 + sample : sample % 3 + 1;
            return whole(index);
        }
        if (discreteMath.count(operation) != 0) return whole(index);
        if (owner == "mathcollection.ProbabilityDistributions" && starts(operation, "qnt") && index == 0) return sample / 10.0;
        if (operation == "asin" || operation == "acos") return (sample - 4) / 8.0;
        double amount = 0.5 + (sample + index) * 0.125;
        return operation == "abs" && sample % 2 == 0 ? -amount : amount;
    }

    std::string ApiFixture::help(std::size_t index) const {
        if (name == "getHelpAsCsv" && inputs > 1) {
            if (inputs == 4 && index == 0) return "sin";
            return index + 3 == inputs ? "\"" : ";";
        }
        return index == 0 ? "sin" : payload();
    }

    std::string ApiFixture::text(std::size_t index) const {
        const auto n = std::to_string(sample);
        if (owner == "License") return sample % 2 == 0 ? "" : " ";
        if (owner == "LaTeX") {
            if (name == "importArgument" || name == "importDefinition") return "y=" + n;
            if (name == "importConstant") return "k=" + n;
            if (name == "importFunction") return "g(t)=t+" + n;
            return "2x+" + n;
        }
        if (owner == "MathJSON") return name == "importDefinition" ? "[\"Declare\",\"y\"," + n + "]" : "[\"Add\", \"x\", " + n + "]";
        if (starts(name, "getHelp") || name == "consolePrintHelp") return help(index);
        if (name == "regexMatch") return index == 0 ? "x" + n : "[a-z][0-9]";
        if (name == "countLines") return "line" + n + (sample % 2 == 0 ? "\r\n" : "\n") + "last";
        if (name == "countOccurrences") return index == 0 ? "x" + n + "+x" : "x";
        if (name == "hexString2AsciiString") return sample % 2 == 0 ? "4142" : "4344";
        if (operation == "convOthBase2Decimal") return inputs == 1 ? "b2.101" : "101";
        if (name == "changeLanguageTo" || name == "bestMatchingLanguage") {
            if (starts(signature, "(Ljava/util/Locale;")) return sample % 2 == 0 ? "en" : "fr";
            return sample % 2 == 0 ? "en" : "pl";
        }
        if (name == "modifyBuiltinToken") return index == 0 ? "sin" : index == 1 ? "sin" + n : payload();
        if (name == "setFunction") return "g(t)=t+" + n;
        if (name == "defineFunction") return index == 0 ? "h" + n : "t+" + n;
        if (name == "setExpressionString" || name == "setArgumentExpressionString") return "x+" + n;
        if (name == "defineConstant" || name == "setConstantName") return "k" + n;
        if (name == "defineArgument" || name == "setArgumentName" || name == "setFunctionName") return "y" + n;
        if (starts(name, "getConstant")) return "c";
        if (starts(name, "getFunction")) return "f";
        if (starts(name, "getArgument") || name == "setArgumentValue") return "x";
        if (name == "getKeyWords") return "sin";
        return payload();
    }

    StdStringPtr ApiFixture::stdString(std::size_t index) {
        if (owner != "SerializationUtils") return new_StdString(text(index));
        if (name == "deserializeFromString") return SerializationUtils::serializeToString(new_StdString(payload()));
        if (name == "serializeToFile" && index == 0 || name == "serializeToString" || name == "serializeToBytes")
            return new_StdString(payload());
        if (file.empty()) {
            auto path = caseFiles / ("mxparser-fuzz-" + randomHex() + ".bin");
            auto* handle = openNewFile(path);
            require(handle != nullptr, "Cannot reserve serialization case file");
            std::fclose(handle);
            file = std::move(path);
        }
        auto filename = new_StdString(file.u8string());
        if (name == "deserializeFromFile") SerializationUtils::serializeToFile(new_StdString(payload()), filename);
        return filename;
    }

    std::vector<int> ApiFixture::intValues() const {
        if (operation == "convOthBase2Decimal" && inputs == 1) return {base(), 1, 0, 1};
        return {1, 0, 1};
    }

    std::vector<double> ApiFixture::doubleValues() {
        if (operation == "fractionToString") return {1, double(sample), 2};
        if (operation == "calculate" || owner == "Function") return {double(sample)};
        if (operation == "convOthBase2Decimal") {
            if (inputs == 1) return {double(base()), 1, 0, 1};
            return {1, 0, 1};
        }
        return {double(sample), -2, 3};
    }

    std::vector<StringPtr> ApiFixture::strings() const {
        if (name == "defineFunction") return {S("t")};
        if (name == "defineArguments") return {S("y" + std::to_string(sample)), S("z" + std::to_string(sample))};
        if (name.find("Constants") != std::string::npos) return {S("c")};
        if (name.find("Functions") != std::string::npos) return {S("f")};
        if (ends(name, "BuiltinTokens")) return {S("sin")};
        return {S("x")};
    }

    Json ApiFixture::reportInput(const Json& value) const {
        if (owner == "SerializationUtils" && name == "deserializeFromString" && value.is<std::string>())
            return Object{{"type", "bytes"}, {"length", string(value).size()}};
        return !file.empty() && value == file.u8string() ? Json("<case-file>") : value;
    }

    Json ApiFixture::checkedResult(const LaTeX::ResultPtr<ExpressionPtr>& result, Json& observation) const {
        if (oracle != "latex-linear" || !result) return nullptr;
        if (result->getError()) observation["diagnostic"] = describe(result->getError()->getCode());
        return result->isSuccess() && result->getValue() ? observedNumber(result->getValue()->calculate()) : Json(nullptr);
    }

    Json ApiFixture::checkedResult(const MathJSON::ResultPtr<ExpressionPtr>& result, Json& observation) const {
        if (oracle != "mathjson-linear" || !result) return nullptr;
        if (result->getError()) observation["diagnostic"] = describe(result->getError()->getCode());
        return result->isSuccess() && result->getValue() ? observedNumber(result->getValue()->calculate()) : Json(nullptr);
    }

    static bool numeric(const Json& value) { return value.is<std::int64_t>() || value.is<double>(); }

    static double number(const Json& value) {
        if (value.is<double>()) return value.as<double>();
        if (value.is<std::int64_t>()) return static_cast<double>(integer(value));
        if (value == "-0") return -0.0;
        if (value == "+Infinity") return std::numeric_limits<double>::infinity();
        if (value == "-Infinity") return -std::numeric_limits<double>::infinity();
        return std::numeric_limits<double>::quiet_NaN();
    }

    static bool same(const Json& expected, const Json& actual) {
        if (numeric(expected)) return number(expected) == number(actual);
        if (expected.is<Array>() && actual.is<Array>()) {
            const auto& a = expected.as<Array>();
            const auto& b = actual.as<Array>();
            return a.size() == b.size() && std::equal(a.begin(), a.end(), b.begin(), same);
        }
        return actual == expected;
    }

    static std::string formatBase(std::int64_t value, int base) {
        require(base >= 2 && base <= 36 && value >= 0, "Invalid base fixture");
        constexpr char digits[] = "0123456789abcdefghijklmnopqrstuvwxyz";
        std::string output;
        do {
            output.push_back(digits[value % base]);
            value /= base;
        } while (value > 0);
        std::reverse(output.begin(), output.end());
        return output;
    }

    using Real = double (*)(double);
    static const std::map<std::string, Real> realFunctions{
        {"sin", std::sin}, {"cos", std::cos}, {"tan", std::tan}, {"asin", std::asin}, {"acos", std::acos}, {"atan", std::atan},
        {"sinh", std::sinh}, {"cosh", std::cosh}, {"tanh", std::tanh}, {"exp", std::exp}, {"ln", std::log},
        {"log10", std::log10}, {"log2", +[](double x) { return std::log(x) / std::log(2.0); }}
    };

    static const std::set<std::string> knownOracles{
        "completion", "abs", "ceil", "floor", "sqrt", "sum", "product", "minimum", "maximum", "average",
        "square-at-point", "sample-square", "false", "true", "string-enum", "count-lines", "count-occurrences",
        "description", "argument-value", "constant-value", "serialized-value", "serialize-success", "ascii-byte",
        "fixture-square", "defined-function", "latex-linear", "mathjson-linear", "recursive-sum",
        "expression-value", "gcd", "lcm", "hex", "base-format", "digit-position", "root"
    };

    static std::int64_t integerFold(const Array& input, bool lcm) {
        const auto& values = input.at(0).is<Array>() ? input.at(0).as<Array>() : input;
        const std::size_t count = input.at(0).is<Array>() ? values.size() : 2;
        std::int64_t result = lcm ? 1 : 0;
        for (std::size_t i = 0; i < count; ++i) {
            const auto item = std::abs(static_cast<std::int64_t>(number(values.at(i))));
            const auto divisor = std::gcd(result, item);
            result = lcm ? (divisor == 0 ? 0 : result / divisor * item) : divisor;
        }
        return result;
    }

    bool ApiFixture::check(const Array& args, const Json& result, Json& observation) const {
        const auto real = realFunctions.find(oracle);
        if (real != realFunctions.end()) {
            const auto expected = real->second(number(args.at(0)));
            observation["expected"] = observedNumber(expected);
            return std::abs(number(result) - expected) <= 1e-12 * std::max(1.0, std::abs(expected));
        }
        if (oracle == "completion") {
            observation["expected"] = "normal completion";
            return true;
        }
        if (oracle == "root") {
            observation["expected"] = sample;
            return std::abs(number(result) - sample) <= 1e-8;
        }
        if (oracle == "serialize-success") {
            observation["expected"] = "nonempty serialized value";
            return result.is<std::string>() ? !string(result).empty()
                : result.is<Object>() && integer(result.at("length")) > 0;
        }
        Json expected;
        if (oracle == "abs") expected = std::abs(number(args.at(0)));
        else if (oracle == "ceil") expected = std::ceil(number(args.at(0)));
        else if (oracle == "floor") expected = std::floor(number(args.at(0)));
        else if (oracle == "sqrt") expected = std::sqrt(number(args.at(0)));
        else if (oracle == "sum" || oracle == "product" || oracle == "minimum" || oracle == "maximum" || oracle == "average") {
            const auto& values = args.at(0).as<Array>();
            double accumulated = 0;
            if (oracle == "product") accumulated = 1;
            if (oracle == "minimum") accumulated = std::numeric_limits<double>::infinity();
            if (oracle == "maximum") accumulated = -std::numeric_limits<double>::infinity();
            for (const auto& value : values) {
                if (oracle == "product") accumulated *= number(value);
                else if (oracle == "minimum") accumulated = std::min(accumulated, number(value));
                else if (oracle == "maximum") accumulated = std::max(accumulated, number(value));
                else accumulated += number(value);
            }
            expected = oracle == "average" ? accumulated / values.size() : accumulated;
        } else if (oracle == "square-at-point") expected = number(args.at(2)) * number(args.at(2));
        else if (oracle == "sample-square") expected = Array{1, 4, 9};
        else if (oracle == "fixture-square") expected = sample * sample;
        else if (oracle == "recursive-sum") expected = sample * (sample + 1) / 2;
        else if (oracle == "expression-value") expected = sample + 5;
        else if (oracle == "gcd" || oracle == "lcm") expected = integerFold(args, oracle == "lcm");
        else if (oracle == "hex") expected = formatBase(static_cast<std::int64_t>(number(args.at(0))), 16);
        else if (oracle == "base-format") expected = formatBase(static_cast<std::int64_t>(number(args.at(0))), static_cast<int>(number(args.at(1))));
        else if (oracle == "digit-position") {
            const auto digits = std::to_string(static_cast<std::int64_t>(number(args.at(0))));
            expected = digits.at(static_cast<std::size_t>(number(args.at(1))) - 1) - '0';
        } else if (oracle == "ascii-byte") expected = std::string(1, static_cast<char>(number(args.at(0))));
        else if (oracle == "true" || oracle == "false") expected = oracle == "true";
        else if (oracle == "count-lines" || oracle == "count-occurrences") expected = 2;
        else if (oracle == "description" || oracle == "argument-value" || oracle == "constant-value") expected = args.at(0);
        else if (oracle == "defined-function" || oracle == "mathjson-linear") expected = 2 * sample;
        else if (oracle == "latex-linear") expected = 3 * sample;
        else if (oracle == "serialized-value") expected = payload();
        else throw std::invalid_argument("Unknown API oracle " + oracle);
        observation["expected"] = expected;
        observation["checked"] = result;
        if (oracle == "base-format" && result.is<std::string>()) {
            auto lower = string(result);
            for (char& ch : lower) if (ch >= 'A' && ch <= 'Z') ch = static_cast<char>(ch - 'A' + 'a');
            return expected == lower;
        }
        return same(expected, result);
    }

    bool ApiFixture::finish(const Array& args, const Json& value, const Json& checked, Json& observation) {
        if (owner == "mXparser" && name == "acquireCancellationTokenId") cancellation = static_cast<int>(integer(value));
        if (owner == "mXparser" && name == "releaseCancellationTokenId") cancellation = -1;
        observation["phase"] = "oracle";
        observation["actual"] = value;
        const bool usesChecked = oracle == "description" || oracle == "argument-value" || oracle == "constant-value"
            || oracle == "defined-function" || oracle == "mathjson-linear" || oracle == "latex-linear";
        return check(args, usesChecked ? checked : value, observation);
    }

    static std::string key(const Json& step) {
        return string(step.at("owner")) + "#" + string(step.at("member")) + string(step.at("signature"));
    }

    static constexpr char stamp[] = "Lorg/mariuszgromada/math/mxparser/CalcStepRecord$StepType;";
    static const std::set<std::string> javaOnly{
        std::string("CalcStepRecord$StepType#valueOf(Ljava/lang/String;)") + stamp,
        std::string("CalcStepRecord$StepType#values()[") + stamp,
        "SerializationUtils#getSerialVersionUID(I)J"
    };

    std::set<std::string> constructorInventory();

    static const ApiTable& api() {
        static const ApiTable table = [] {
            ApiTable result;
            registerMethodsA(result);
            registerMethodsB(result);
            registerMethodsC(result);
            return result;
        }();
        return table;
    }

    void validateApi(const Json& step, bool mainPackage) {
        const auto& owner = string(step.at("owner"));
        const auto& oracle = string(step.at("oracle"));
        auto id = key(step);
        require(!mainPackage || owner.find('.') == std::string::npos, "Owner is outside the main library package");
        require(knownOracles.count(oracle) != 0 || realFunctions.count(oracle) != 0, "Unknown API oracle " + oracle);
        require(javaOnly.count(id) != 0 || api().count(id) != 0, "Unknown public API overload: " + id);
    }

    void validateInventory(const Array& scenarios, bool mainPackage) {
        std::set<std::string> inventory = mainPackage ? constructorInventory() : std::set<std::string>();
        const auto include = [mainPackage](const std::string& id) {
            const auto owner = id.substr(0, id.find('#'));
            return mainPackage ? owner.find('.') == std::string::npos : owner != "Tutorial";
        };
        for (const auto& method : api()) if (include(method.first)) inventory.insert(method.first);
        for (const auto& id : javaOnly) if (include(id)) inventory.insert(id);

        std::set<std::string> declared;
        for (const auto& scenario : scenarios) {
            for (const auto& step : scenario.at("steps").as<Array>()) {
                auto operation = step.at("op");
                if (operation == "api.invoke") require(declared.insert(key(step)).second, "Duplicate API overload " + key(step));
                if (operation == "api.construct") {
                    auto id = string(step.at("owner")) + "#" + string(step.at("signature")) + "@" + string(step.at("profile"));
                    require(declared.insert(id).second, "Duplicate constructor profile " + id);
                }
            }
        }
        for (const auto& id : inventory) require(declared.count(id) != 0, "Missing catalog API: " + id);
        for (const auto& id : declared) require(inventory.count(id) != 0, "Unexpected catalog API: " + id);
    }

    bool invokeApi(const Json& step, Json& observation, const std::filesystem::path& caseFiles) {
        observation["api"] = Object{{"owner", step.at("owner")}, {"member", step.at("member")}, {"signature", step.at("signature")}};
        observation["oracle"] = step.at("oracle");
        const auto id = key(step);
        if (javaOnly.count(id) != 0) {
            observation["applicable"] = false;
            observation["invoked"] = false;
            observation["reason"] = starts(id, "CalcStepRecord") ? "C++ enum has no generated reflection methods"
                : "C++ has no Java serialization version query";
            return true;
        }
        observation["phase"] = "fixture";
        ApiFixture fixture(step, caseFiles);
        fixture.configure();
        return api().at(id)(fixture, observation);
    }
}
