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
