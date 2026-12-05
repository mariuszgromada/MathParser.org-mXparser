/*
 * @(#)FuzzTestApi.hpp        6.2.0    2026-12-01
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

#ifndef MXPARSER_FUZZTEST_API_HPP
#define MXPARSER_FUZZTEST_API_HPP

#include "FuzzTestRules.hpp"
#include "org/mariuszgromada/math/mxparser.hpp"
#include "org/mariuszgromada/math/mxparser/EvaluationContext.hpp"
#include "org/mariuszgromada/math/mxparser/Tutorial.hpp"

#include <functional>
#include <optional>
#include <tuple>

namespace fuzztest {
    using namespace mathcollection;
    using namespace parsertokens;

    inline Json describe(const StringPtr& value) {
        if (!value) return nullptr;
        auto text = UTF16toUTF8(*value);
        return value->size() <= 256 ? Json(std::move(text)) : Json(Object{{"characters", value->size()}, {"sha256", sha256(text)}});
    }
    inline Json describe(const StdStringPtr& value) {
        return value ? Json(*value) : Json(nullptr);
    }
    inline Json describe(const VectorPtr<char>& value) {
        return value ? Json(Object{{"type", "bytes"}, {"length", value->size()}}) : Json(nullptr);
    }
    inline Json describe(bool value) { return value; }
    inline Json describe(double value) { return observedNumber(value); }
    inline Json describe(long double value) { return observedNumber(static_cast<double>(value)); }
    inline Json describe(Char value) { return UTF16toUTF8(String(1, value)); }
    inline Json describe(const EvaluationContext&) { return Object{{"type", "EvaluationContext"}}; }
    inline Json describe(const EvaluationContext* value) {
        return value ? describe(*value) : Json(nullptr);
    }
    template<class Integer, std::enable_if_t<std::is_integral_v<Integer>, int> = 0>
    Json describe(Integer value) { return value; }
    template<class T>
    Json describe(const std::shared_ptr<T>& value) {
        return value ? Json(Object{{"type", typeid(T).name()}}) : Json(nullptr);
    }
    template<class T>
    Json describe(const std::function<T()>&) { return Object{{"type", "callback"}}; }
    template<class T>
    Json describe(const wrapper::Array<T>& value) {
        if (value.length > 12 || value.columns != 1)
            return Object{{"type", "Array"}, {"length", value.length}, {"rows", value.rows}, {"columns", value.columns}};
        Array items;
        for (int i = 0; i < value.length; ++i) items.push_back(describe(value.data[i]));
        return items;
    }
    template<class T>
    Json describe(const wrapper::ArrayPtr<T>& value) {
        return value ? describe(*value) : Json(nullptr);
    }
    template<class T>
    Json describe(const wrapper::ListPtr<T>& value) {
        if (!value) return nullptr;
        if constexpr (std::is_same_v<T, double> || std::is_same_v<T, int> || std::is_same_v<T, StringPtr>) {
            Array items;
            for (int i = 0; i < value->size() && i < 12; ++i) items.push_back(describe(value->get(i)));
            if (value->size() <= 12) return items;
        }
        return Object{{"type", "Collection"}, {"size", value->size()}};
    }

    template<class>
    inline constexpr bool missingFixture = false;

    class ApiFixture {
    public:
        ApiFixture(const Json& step, std::filesystem::path caseFiles);
        ~ApiFixture();

        const std::string owner;
        const std::string name;
        const std::string signature;
        const std::string oracle;
        const int sample;
        std::optional<EvaluationContext> standalone;

        void configure();
        std::string payload() const;
        Json reportInput(const Json& value) const;
        bool check(const Array& args, const Json& value, Json& observation) const;
        bool finish(const Array& args, const Json& value, const Json& checked, Json& observation);
        Json checkedResult(const LaTeX::ResultPtr<ExpressionPtr>& result, Json& observation) const;
        Json checkedResult(const MathJSON::ResultPtr<ExpressionPtr>& result, Json& observation) const;

        template<class T>
        Json checkedResult(const T&, Json&) const { return nullptr; }

        template<class Owner>
        Json afterCall(Owner& receiver, const Array& args) const {
            if constexpr (std::is_same_v<Owner, Argument> || std::is_same_v<Owner, Constant>
                || std::is_same_v<Owner, Function> || std::is_same_v<Owner, Expression>) {
                if (oracle == "description") return describe(receiver.getDescription());
            }
            if constexpr (std::is_same_v<Owner, Argument>) {
                if (oracle == "argument-value") return observedNumber(receiver.getArgumentValue());
            }
            if constexpr (std::is_same_v<Owner, Constant>) {
                if (oracle == "constant-value") return observedNumber(receiver.getConstantValue());
            }
            if constexpr (std::is_same_v<Owner, Argument> || std::is_same_v<Owner, Function> || std::is_same_v<Owner, Expression>) {
                if (oracle == "defined-function") {
                    auto function = receiver.getFunction(S(string(args.at(0))));
                    return function ? observedNumber(function->calculate(static_cast<double>(sample))) : Json(nullptr);
                }
            }
            return nullptr;
        }

        template<class T>
        std::shared_ptr<T> receiver() {
            using Class = std::remove_const_t<T>;
            if constexpr (std::is_same_v<Class, Expression>) return expression("x+c+f(2)", {x(), c(), f()});
            else if constexpr (std::is_same_v<Class, Argument> || std::is_same_v<Class, PrimitiveElement>) {
                const auto definition = S("a=x+c+f(2)");
                const auto dependencies = makeList(std::vector<PrimitiveElementPtr>{x(), c(), f()});
                return new_Argument(definition, dependencies);
            }
            else if constexpr (std::is_same_v<Class, Constant>) return c();
            else if constexpr (std::is_same_v<Class, Function>) return new_Function(S("g(t)=t+x+c+f(2)"), x(), c(), f());
            else if constexpr (std::is_same_v<Class, RecursiveArgument>) {
                auto recursive = new_RecursiveArgument(S("r(n)=n+r(n-1)"));
                recursive->addBaseCase(0, 0);
                return recursive;
            }
            else if constexpr (std::is_same_v<Class, PrimesCache>) return std::make_shared<PrimesCache>(31 + sample);
            else if constexpr (std::is_same_v<Class, EvaluationContext>)
                return std::shared_ptr<T>(std::shared_ptr<T>{}, EvaluationContext::numericalWork(standalone));
            else if constexpr (std::is_same_v<Class, StringResources>) return StringResources::languageEnglish();
            else if constexpr (std::is_same_v<Class, CalcStepsRegister>) {
                auto steps = new_CalcStepsRegister();
                square()->calculate(steps);
                return steps;
            }
            else if constexpr (std::is_same_v<Class, LaTeX::Result<ExpressionPtr>>)
                return LaTeX::importExpression(S(name == "getValue" ? "2+3" : "("));
            else if constexpr (std::is_same_v<Class, MathJSON::Result<ExpressionPtr>>)
                return MathJSON::importExpression(S(name == "getValue" ? "2" : "["));
            else if constexpr (std::is_same_v<Class, LaTeX::Diagnostic>) return LaTeX::importExpression(S("("))->getError();
            else if constexpr (std::is_same_v<Class, MathJSON::Diagnostic>) return MathJSON::importExpression(S("["))->getError();
            else if constexpr (std::is_same_v<Class, MathJSON::ImportOptions>) return MathJSON::ImportOptions::defaults();
            else static_assert(missingFixture<T>, "Missing public API receiver fixture");
        }

        template<class T>
        T argument(std::size_t index) {
            if constexpr (std::is_same_v<T, StringPtr>) return S(text(index));
            else if constexpr (std::is_same_v<T, StdStringPtr>) return stdString(index);
            else if constexpr (std::is_same_v<T, VectorPtr<char>>) return SerializationUtils::serializeToBytes(new_StdString(payload()));
            else if constexpr (std::is_same_v<T, bool>) return (sample + index) % 2 == 0;
            else if constexpr (std::is_same_v<T, Char>) return static_cast<Char>('a' + sample - 1);
            else if constexpr (std::is_integral_v<T>) return static_cast<T>(whole(index));
            else if constexpr (std::is_floating_point_v<T>) return static_cast<T>(decimal(index));
            else if constexpr (std::is_same_v<T, ExpressionPtr>)
                return operation == "solveBrent" ? expression("x-" + std::to_string(sample), {x()}) : square();
            else if constexpr (std::is_same_v<T, ArgumentPtr>) return x();
            else if constexpr (std::is_same_v<T, ConstantPtr> || std::is_same_v<T, PrimitiveElementPtr>) return c();
            else if constexpr (std::is_same_v<T, FunctionPtr>) return f();
            else if constexpr (std::is_same_v<T, CalcStepsRegisterPtr>) return new_CalcStepsRegister();
            else if constexpr (std::is_same_v<T, TokenPtr>) return Token::makeNumberToken(sample, 0);
            else if constexpr (std::is_same_v<T, KeyWordPtr>) return std::make_shared<KeyWord>(S("f"), S("sample"), 1, S("f(x)"), S(""), 1);
            else if constexpr (std::is_same_v<T, PrimesCachePtr>) return std::make_shared<PrimesCache>(31 + sample);
            else if constexpr (std::is_same_v<T, RandomPtr>) return wrapper::new_Random(sample * 31 + static_cast<unsigned>(index));
            else if constexpr (std::is_same_v<T, StringResourcesPtr>) return StringResources::languageEnglish();
            else if constexpr (std::is_same_v<T, MathJSON::ImportOptionsPtr>) return MathJSON::ImportOptions::defaults();
            else if constexpr (std::is_same_v<T, std::function<double()>>) return [value = sample] { return double(value * value); };
            else if constexpr (std::is_same_v<T, std::function<wrapper::ArrayPtr<double>()>>)
                return [value = sample] { return makeArray(std::vector<double>{double(value), double(value + 1)}); };
            else if constexpr (std::is_same_v<T, wrapper::ArrayPtr<double>>) return makeArray(doubleValues());
            else if constexpr (std::is_same_v<T, wrapper::Array<double>>) return *makeArray(doubleValues());
            else if constexpr (std::is_same_v<T, wrapper::ArrayPtr<Long>>) return makeArray(std::vector<Long>{sample, 2, 3});
            else if constexpr (std::is_same_v<T, wrapper::ArrayPtr<int>>) return makeArray(intValues());
            else if constexpr (std::is_same_v<T, wrapper::ArrayPtr<StringPtr>>) return makeArray(strings());
            else if constexpr (std::is_same_v<T, wrapper::ListPtr<int>>) return makeList(intValues());
            else if constexpr (std::is_same_v<T, wrapper::ListPtr<double>>) {
                if (name == "arrayList2double") return makeList(std::vector<double>{double(sample), double(sample + 1)});
                return makeList(doubleValues());
            }
            else if constexpr (std::is_same_v<T, wrapper::ListPtr<StringPtr>>) return makeList(strings());
            else if constexpr (std::is_same_v<T, wrapper::ListPtr<ArgumentPtr>>) return makeList(std::vector<ArgumentPtr>{x()});
            else if constexpr (std::is_same_v<T, wrapper::ListPtr<ConstantPtr>>) return makeList(std::vector<ConstantPtr>{c()});
            else if constexpr (std::is_same_v<T, wrapper::ListPtr<FunctionPtr>>) return makeList(std::vector<FunctionPtr>{f()});
            else if constexpr (std::is_same_v<T, wrapper::ListPtr<TokenPtr>>)
                return makeList(std::vector<TokenPtr>{Token::makeNumberToken(sample, 0)});
            else if constexpr (std::is_same_v<T, wrapper::ListPtr<PrimitiveElementPtr>>) {
                if (name.find("import") == 0) return makeList(std::vector<PrimitiveElementPtr>{x(), c()});
                return makeList(std::vector<PrimitiveElementPtr>{c()});
            }
            else static_assert(missingFixture<T>, "Missing public API argument fixture");
        }

        template<class T>
        static wrapper::ArrayPtr<T> makeArray(const std::vector<T>& values) {
            auto result = wrapper::new_Array<T>(values.size());
            for (std::size_t i = 0; i < values.size(); ++i) (*result)(i) = values[i];
            return result;
        }

        template<class T>
        static wrapper::ListPtr<T> makeList(const std::vector<T>& values) {
            auto result = wrapper::new_List<T>();
            for (const auto& value : values) result->add(value);
            return result;
        }

    private:
        const std::string operation;
        const std::size_t inputs;
        const int originalThreads;
        const std::filesystem::path caseFiles;
        ArgumentPtr argumentX;
        ConstantPtr constantC;
        FunctionPtr functionF;
        int cancellation = -1;
        std::filesystem::path file;

        int base() const { return 2 + sample % 7; }
        int whole(std::size_t index);
        double decimal(std::size_t index);
        std::string text(std::size_t index) const;
        std::string help(std::size_t index) const;
        StdStringPtr stdString(std::size_t index);
        std::vector<int> intValues() const;
        std::vector<double> doubleValues();
        std::vector<StringPtr> strings() const;
        ArgumentPtr x();
        ConstantPtr c();
        FunctionPtr f();
        static ExpressionPtr expression(const std::string& text, const std::vector<PrimitiveElementPtr>& dependencies);
        ExpressionPtr square();
    };

    using ApiCall = std::function<bool(ApiFixture&, Json&)>;
    using ApiTable = std::map<std::string, ApiCall>;

    inline void addApiAdapter(ApiTable& table, const char* key, ApiCall call) {
        require(table.emplace(key, std::move(call)).second, std::string("Duplicate API overload ") + key);
    }

    template<class... Args, std::size_t... I>
    auto apiArgs(ApiFixture& fixture, std::index_sequence<I...>) {
        return std::tuple<std::decay_t<Args>...>{fixture.argument<std::decay_t<Args>>(I)...};
    }

    template<class... Args>
    Array observeArgs(ApiFixture& fixture, const std::tuple<Args...>& args) {
        return std::apply([&](const auto&... values) {
            return Array{fixture.reportInput(describe(values))...};
        }, args);
    }

    template<class Result, class... Args>
    void addApi(ApiTable& table, const char* key, Result (*call)(Args...)) {
        addApiAdapter(table, key, [call](ApiFixture& fixture, Json& observation) {
            auto args = apiArgs<Args...>(fixture, std::index_sequence_for<Args...>{});
            auto input = observeArgs(fixture, args);
            observation["arguments"] = input;
            observation["phase"] = "call";
            observation["invoked"] = true;
            if constexpr (std::is_void_v<Result>) {
                std::apply(call, args);
                return fixture.finish(input, nullptr, nullptr, observation);
            } else {
                decltype(auto) result = std::apply(call, args);
                if (fixture.owner == "SerializationUtils" && fixture.name == "serializeToString") {
                    if constexpr (std::is_same_v<Result, StdStringPtr>) {
                        auto represented = result ? Json(Object{{"type", "bytes"}, {"length", result->size()}}) : Json(nullptr);
                        return fixture.finish(input, represented, nullptr, observation);
                    }
                }
                return fixture.finish(input, describe(result), fixture.checkedResult(result, observation), observation);
            }
        });
    }

    template<class Owner, class... Args, class Method>
    void addMember(ApiTable& table, const char* key, Method call) {
        addApiAdapter(table, key, [call](ApiFixture& fixture, Json& observation) {
            auto receiver = fixture.receiver<Owner>();
            auto args = apiArgs<Args...>(fixture, std::index_sequence_for<Args...>{});
            auto input = observeArgs(fixture, args);
            observation["arguments"] = input;
            auto invocation = [&](auto&... values) -> decltype(auto) { return std::invoke(call, *receiver, values...); };
            observation["phase"] = "call";
            observation["invoked"] = true;
            if constexpr (std::is_void_v<std::invoke_result_t<Method, Owner&, std::decay_t<Args>&...>>) {
                std::apply(invocation, args);
                return fixture.finish(input, nullptr, fixture.afterCall(*receiver, input), observation);
            } else {
                decltype(auto) result = std::apply(invocation, args);
                return fixture.finish(input, describe(result), fixture.afterCall(*receiver, input), observation);
            }
        });
    }

    template<class Owner, class Result, class... Args>
    void addApi(ApiTable& table, const char* key, Result (Owner::*call)(Args...)) {
        addMember<Owner, Args...>(table, key, call);
    }
    template<class Owner, class Result, class... Args>
    void addApi(ApiTable& table, const char* key, Result (Owner::*call)(Args...) const) {
        addMember<const Owner, Args...>(table, key, call);
    }

    void registerMethodsA(ApiTable&);
    void registerMethodsB(ApiTable&);
    void registerMethodsC(ApiTable&);
}

#endif
