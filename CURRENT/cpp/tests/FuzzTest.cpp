/*
 * @(#)FuzzTest.cpp        6.2.0    2026-12-01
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

#include "FuzzTestRules.hpp"
#include "org/mariuszgromada/math/mxparser.hpp"

#include <algorithm>
#include <chrono>
#include <cctype>
#include <cmath>
#include <cstdio>
#include <cstdlib>
#include <iostream>
#include <optional>
#include <regex>
#include <thread>

namespace fuzztest {
    bool invokeApi(const Json& step, Json& observation, const std::filesystem::path& caseFiles);
    bool invokeConstructor(const Json& step, Json& observation);

    static constexpr char usage[] = "FuzzTest --events FILE [--control] "
        "(--rules FILE (--cases N [--start I] [--scenario ID]... [--seed HEX] | --case I --seed HEX) | --replay FILE)";

    struct Options {
        std::filesystem::path rules;
        std::filesystem::path replay;
        std::filesystem::path events;
        std::string seed;
        std::optional<std::int64_t> index;
        std::int64_t start = 0;
        std::int64_t count = 0;
        bool control = false;
        std::set<std::string> scenarios;

        Options(int argc, char** argv) {
            std::set<std::string> seen;
            for (int i = 1; i < argc; ++i) {
                const std::string option = argv[i];
                require(option == "--scenario" || seen.insert(option).second, "Duplicate option " + option);
                if (option == "--control") {
                    control = true;
                    continue;
                }
                require(i + 1 < argc && std::string_view(argv[i + 1]).substr(0, 2) != "--", "Missing value for " + option);
                const std::string value = argv[++i];
                if (option == "--events") events = std::filesystem::u8path(value);
                else if (option == "--rules") rules = std::filesystem::u8path(value);
                else if (option == "--replay") replay = std::filesystem::u8path(value);
                else if (option == "--seed") {
                    require(std::regex_match(value, std::regex("[0-9a-fA-F]{16}")), "Expected a 16-digit hexadecimal seed");
                    seed = value;
                    std::transform(seed.begin(), seed.end(), seed.begin(), [](unsigned char ch) {
                        return static_cast<char>(std::tolower(ch));
                    });
                } else if (option == "--case") index = unsignedDecimal(value, indexLimit - 1);
                else if (option == "--start") start = unsignedDecimal(value, indexLimit - 1);
                else if (option == "--cases") count = unsignedDecimal(value, indexLimit);
                else if (option == "--scenario") scenarios.insert(value);
                else throw std::invalid_argument("Unknown option " + option);
            }
            require(!events.empty(), "--events is required");
            const bool selection = seen.count("--cases") != 0 || seen.count("--start") != 0 || !scenarios.empty();
            if (!replay.empty()) {
                require(rules.empty() && seed.empty() && !index && !selection, "--replay is exclusive with generation options");
            } else if (index) {
                require(!rules.empty() && !seed.empty() && !selection, "--case requires --rules and --seed only");
            } else {
                require(!rules.empty() && count > 0, "Generation requires --rules and a positive --cases");
            }
        }

        static std::int64_t unsignedDecimal(const std::string& value, std::int64_t upperBound) {
            auto result = unsignedValue(value, 10);
            require(result <= static_cast<std::uint64_t>(upperBound), "Number out of range: " + value);
            return static_cast<std::int64_t>(result);
        }
    };

    class Events {
    public:
        explicit Events(const std::filesystem::path& path) {
            file.reset(openNewFile(path));
            require(file != nullptr, "Cannot create new events file " + path.u8string());
        }

        void write(const char* type, Json event) {
            event["event"] = type;
            auto line = encode(event) + "\n";
            if (std::fwrite(line.data(), 1, line.size(), file.get()) != line.size() || std::fflush(file.get()) != 0)
                throw std::runtime_error("Cannot write FuzzTest events");
        }

    private:
        std::unique_ptr<std::FILE, decltype(&std::fclose)> file{nullptr, &std::fclose};
    };

    using Bindings = std::map<std::string, std::variant<ArgumentPtr, ExpressionPtr, StringPtr>>;
    using Definitions = wrapper::ListPtr<PrimitiveElementPtr>;

    static Json textValue(const StringPtr& value) {
        return value ? Json(UTF16toUTF8(*value)) : Json(nullptr);
    }

    static Definitions arguments(const Json& step, const Bindings& bindings) {
        auto args = wrapper::new_List<PrimitiveElementPtr>();
        for (const auto& name : step.at("arguments").as<Array>())
            args->add(std::get<ArgumentPtr>(bindings.at(string(name))));
        return args;
    }

    static StringPtr text(const Json& step, const Bindings& bindings) {
        const auto& input = step.at("text");
        return input.is<std::string>() ? S(string(input)) : std::get<StringPtr>(bindings.at(string(input.at("textRef"))));
    }

    static Json diagnostic(const MathJSON::DiagnosticPtr& error) {
        if (!error) return nullptr;
        return Object{{"code", textValue(error->getCode())}, {"message", textValue(error->getMessage())},
            {"offset", error->getOffset()}, {"path", textValue(error->getPath())}};
    }

    static Json diagnostic(const LaTeX::DiagnosticPtr& error) {
        if (!error) return nullptr;
        return Object{{"code", textValue(error->getCode())}, {"message", textValue(error->getMessage())},
            {"offset", error->getOffset()}, {"endOffset", error->getEndOffset()}};
    }

    template<class T>
    static bool bindResult(const std::string& name, const T& value, const char* type, Bindings& bindings, Json& observation) {
        observation["expected"] = type;
        observation["actual"] = value ? Json(type) : Json(nullptr);
        bindings[name] = value;
        return static_cast<bool>(value);
    }

    template<class Result>
    static bool imported(const Json& slot, const Result& result, const Json& expected, Bindings& bindings, Json& observation) {
        if (!result) {
            observation["actual"] = nullptr;
            return false;
        }
        const auto expression = result->getValue();
        const Json error = diagnostic(result->getError());
        if (!slot.is<std::nullptr_t>()) bindings[string(slot)] = expression;
        observation["actual"] = Object{{"success", result->isSuccess()}, {"value", expression ? Json("Expression") : Json(nullptr)}, {"error", error}};
        if (expected.at("result") == "success") return result->isSuccess() && expression && error.is<std::nullptr_t>();
        return !result->isSuccess() && !expression && !error.is<std::nullptr_t>() && expected.at("code") == error.at("code");
    }

    template<class Result>
    static bool exported(const std::string& slot, const Result& result, Bindings& bindings, Json& observation) {
        if (!result) {
            observation["actual"] = nullptr;
            return false;
        }
        const auto value = result->getValue();
        const Json error = diagnostic(result->getError());
        bindings[slot] = value;
        observation["actual"] = Object{{"success", result->isSuccess()}, {"error", error}};
        observation["text"] = textValue(value);
        return result->isSuccess() && value && !value->empty() && error.is<std::nullptr_t>();
    }

    static bool executeOp(const std::string& op, const Json& step, Bindings& bindings, Json& observation,
                          const std::filesystem::path& caseFiles) {
        const auto& slot = step.get("as");
        const auto& expect = step.get("expect");
        if (step.has("expect")) observation["expected"] = expect;
        if (op == "api.invoke") return invokeApi(step, observation, caseFiles);
        if (op == "api.construct") return invokeConstructor(step, observation);
        if (op == "argument.new") {
            bindings[string(slot)] = new_Argument(S(string(step.at("name"))), static_cast<double>(integer(step.at("value"))));
            return true;
        }
        if (op == "argument.set") {
            auto value = std::get<ArgumentPtr>(bindings.at(string(step.at("target"))));
            value->setArgumentValue(static_cast<double>(integer(step.at("value"))));
            return true;
        }
        if (op == "expression.new") {
            const auto exprText = text(step, bindings);
            const auto args = arguments(step, bindings);
            bindings[string(slot)] = new_Expression(exprText, args);
            return true;
        }
        if (op == "mathjson.import" || op == "latex.import") {
            const auto input = text(step, bindings);
            observation["text"] = textValue(input);
            const auto args = arguments(step, bindings);
            if (op == "mathjson.import") return imported(slot, MathJSON::importExpression(input, args), expect, bindings, observation);
            return imported(slot, LaTeX::importExpression(input, args), expect, bindings, observation);
        }
        if (op == "fault.throw") throw std::logic_error("FuzzTest exception control");
        if (op == "fault.abort") std::_Exit(70);
        if (op == "fault.hang") {
            for (;;) std::this_thread::sleep_for(std::chrono::hours(1));
        }
        const auto target = std::get<ExpressionPtr>(bindings.at(string(step.at("target"))));
        if (op == "expression.setText") {
            target->setExpressionString(text(step, bindings));
            return true;
        }
        if (op == "expression.checkSyntax") {
            const auto syntax = target->checkSyntax();
            observation["actual"] = syntax;
            return expect == syntax;
        }
        if (op == "expression.calculate") {
            const double value = target->calculate();
            observation["actual"] = observedNumber(value);
            return isNan(expect) ? std::isnan(value) : value == static_cast<double>(integer(expect));
        }
        if (op == "expression.clone") return bindResult(string(slot), target->cloneForThreadSafe(), "Expression", bindings, observation);
        if (op == "expression.argument") return bindResult(string(slot), target->getArgument(S(string(step.at("name")))), "Argument", bindings, observation);
        if (op == "mathjson.export") return exported(string(slot), MathJSON::exportExpressionWithDiagnostics(target), bindings, observation);
        if (op == "latex.export") return exported(string(slot), LaTeX::exportExpressionWithDiagnostics(target), bindings, observation);
        throw std::logic_error("Unvalidated operation " + op);
    }

    enum class Outcome { Pass = 0, AssertionFailed = 1, UnexpectedException = 3 };

    static const char* outcomeName(Outcome outcome) {
        if (outcome == Outcome::UnexpectedException) return "UNEXPECTED_EXCEPTION";
        if (outcome == Outcome::AssertionFailed) return "ASSERTION_FAILED";
        return "PASS";
    }

    static Outcome executeCase(Events& events, const Json& record, const std::filesystem::path& caseFiles) {
        const auto index = integer(record.at("index"));
        events.write("case.prepared", Object{{"index", index}, {"sha256", sha256(encode(record))}, {"case", record}});
        Bindings bindings;
        const auto& steps = record.at("steps").as<Array>();
        Outcome outcome = Outcome::Pass;
        std::optional<int> failureStep;
        for (int step = -1; step < static_cast<int>(steps.size()); ++step) {
            const auto op = step == -1 ? "case.options" : string(steps[step].at("op"));
            events.write("op.start", Object{{"index", index}, {"step", step}});
            Json observation = Object{{"op", op}};
            try {
                if (step == -1) {
                    mXparser::setDefaultOptions();
                    mXparser::disableAttemptToFixExpStrMode();
                } else if (!executeOp(op, steps[step], bindings, observation, caseFiles)) {
                    outcome = Outcome::AssertionFailed;
                }
            } catch (const std::exception& failure) {
                outcome = Outcome::UnexpectedException;
                observation["exception"] = Object{{"type", typeid(failure).name()}, {"message", failure.what()}};
                std::cerr << failure.what() << '\n';
            } catch (...) {
                outcome = Outcome::UnexpectedException;
                observation["exception"] = Object{{"type", "C++ exception"}, {"message", nullptr}};
            }
            observation["matches"] = outcome == Outcome::Pass;
            events.write("op.end", Object{{"index", index}, {"step", step}, {"observation", std::move(observation)}});
            if (outcome != Outcome::Pass) {
                failureStep = step;
                break;
            }
        }
        if (outcome != Outcome::UnexpectedException) {
            events.write("op.start", Object{{"index", index}, {"step", -2}});
            bindings.clear();
            events.write("op.end", Object{{"index", index}, {"step", -2},
                {"observation", Object{{"op", "case.release"}, {"matches", true}}}});
        }
        Json ended = Object{{"index", index}, {"outcome", outcomeName(outcome)}};
        if (failureStep) ended["detail"] = Object{{"step", *failureStep}};
        events.write("case.end", std::move(ended));
        return outcome;
    }

    static int run(const Options& options) {
        std::string seed;
        std::optional<Catalog> catalog;
        std::optional<Selection> selection;
        Array records;
        if (!options.replay.empty()) {
            records = replay(options.replay, options.control);
            seed = string(records.front().at("seed"));
        } else {
            catalog.emplace(options.rules, options.control);
            seed = options.seed.empty() ? randomHex() : options.seed;
            if (options.index) records.push_back(catalog->generate(seed, *options.index));
            else selection.emplace(catalog->select(options.start, options.count, options.scenarios));
        }
        const std::string runId = randomHex() + randomHex();
        const auto caseFiles = std::filesystem::absolute(options.events).parent_path();
        Events events(options.events);
        events.write("run.start", Object{{"protocol", 1}, {"runId", runId}, {"target", "cpp"}, {"seed", seed},
            {"build", Object{{"library", textValue(mXparser::VERSION)}, {"compiler", MXPARSER_BUILD_CMAKE_CXX_COMPILER_ID},
                {"compilerVersion", MXPARSER_BUILD_CMAKE_CXX_COMPILER_VERSION}, {"os", MXPARSER_BUILD_CMAKE_SYSTEM_NAME},
                {"arch", MXPARSER_BUILD_CMAKE_SYSTEM_PROCESSOR}}}});
        std::int64_t passed = 0, mismatched = 0, exceptions = 0;
        std::size_t next = 0;
        while (exceptions == 0 && (selection ? selection->hasNext() : next < records.size())) {
            auto record = selection ? catalog->generate(seed, selection->next()) : std::move(records[next++]);
            switch (executeCase(events, record, caseFiles)) {
                case Outcome::Pass: ++passed; break;
                case Outcome::AssertionFailed: ++mismatched; break;
                case Outcome::UnexpectedException: ++exceptions; break;
            }
        }
        const auto result = exceptions != 0 ? Outcome::UnexpectedException : mismatched != 0 ? Outcome::AssertionFailed : Outcome::Pass;
        events.write("run.end", Object{{"runId", runId}, {"outcome", outcomeName(result)},
            {"counts", Object{{"PASS", passed}, {"ASSERTION_FAILED", mismatched}, {"UNEXPECTED_EXCEPTION", exceptions}}}});
        return static_cast<int>(result);
    }
}

int main(int argc, char** argv) {
    if (argc == 2 && std::string_view(argv[1]) == "--help") {
        std::cout << fuzztest::usage << '\n';
        return 0;
    }
    try {
        return fuzztest::run(fuzztest::Options(argc, argv));
    } catch (const std::exception& failure) {
        std::cerr << "FuzzTest: " << failure.what() << '\n';
        return 2;
    }
}
