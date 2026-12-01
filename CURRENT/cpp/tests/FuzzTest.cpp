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
