#include "FuzzTestRules.hpp"
#include "org/mariuszgromada/math/mxparser.hpp"
#include "org/mariuszgromada/math/mxparser/Tutorial.hpp"

#include <algorithm>
#include <array>
#include <cmath>

namespace fuzztest {
    static const std::string library = "Lorg/mariuszgromada/math/mxparser/";
    static const std::string textType = "Ljava/lang/String;";
    static const std::string elementsType = "[" + library + "PrimitiveElement;";

    static const std::map<std::string, std::set<std::string>>& constructors() {
        static const std::map<std::string, std::set<std::string>> inventory{
            {"Argument", {"(" + textType + "D)V", "(" + textType + library + "ArgumentExtension;)V",
                "(" + textType + textType + elementsType + ")V", "(" + textType + "Z" + elementsType + ")V", "(" + textType + elementsType + ")V"}},
            {"CalcStepRecord", {"()V"}}, {"CalcStepsRegister", {"()V"}},
            {"Constant", {"(" + textType + "D)V", "(" + textType + "D" + textType + ")V", "(" + textType + elementsType + ")V"}},
            {"Expression", {"(" + textType + elementsType + ")V", "(" + elementsType + ")V"}},
            {"Function", {"(" + textType + library + "FunctionExtension;)V", "(" + textType + library + "FunctionExtensionVariadic;)V",
                "(" + textType + textType + elementsType + ")V", "(" + textType + textType + "[" + textType + ")V",
                "(" + textType + elementsType + ")V"}},
            {"License", {"()V"}}, {"PrimitiveElement", {"(I)V"}},
            {"RecursiveArgument", {"(" + textType + textType + library + "Argument;" + elementsType + ")V",
                "(" + textType + textType + textType + ")V", "(" + textType + elementsType + ")V"}},
            {"SerializationUtils", {"()V"}}, {"StringModel", {"()V"}}, {"StringResources", {"()V"}}, {"StringUtils", {"()V"}},
            {"Tutorial", {"()V"}}, {"mXparser", {"()V"}}
        };
        return inventory;
    }

    std::set<std::string> constructorInventory() {
        std::set<std::string> inventory;
        for (const auto& owner : constructors()) {
            for (const auto& signature : owner.second) {
                if (signature.find(textType) != std::string::npos) {
                    for (const std::string profile : {"valid", "boundary", "reject", "raw"})
                        inventory.insert(owner.first + "#" + signature + "@" + profile);
                } else {
                    inventory.insert(owner.first + "#" + signature + "@object");
                }
            }
        }
        return inventory;
    }

    void validateConstructor(const Json& step) {
        const auto& owner = string(step.at("owner"));
        const auto& signature = string(step.at("signature"));
        const auto& profile = string(step.at("profile"));
        auto it = constructors().find(owner);
        require(it != constructors().end() && it->second.count(signature) == 1, "Unknown public constructor: " + owner + signature);
        bool hasText = signature.find(textType) != std::string::npos;
        require(hasText ? profile == "valid" || profile == "boundary" || profile == "reject" || profile == "raw"
            : profile == "object", "Invalid constructor profile");
    }

    class JavaRandom {
    public:
        explicit JavaRandom(std::uint64_t seed) : state((seed ^ multiplier) & mask) {}

        int nextInt(int bound) {
            if ((bound & (bound - 1)) == 0) return static_cast<int>((bound * std::int64_t(nextBits(31))) >> 31);
            int bits;
            int value;
            do {
                bits = nextBits(31);
                value = bits % bound;
            } while (std::int64_t(bits) - value + bound - 1 > INT32_MAX);
            return value;
        }

        bool nextBoolean() { return nextBits(1) != 0; }

    private:
        static constexpr auto multiplier = UINT64_C(0x5deece66d);
        static constexpr auto mask = (UINT64_C(1) << 48) - 1;
        std::uint64_t state;

        int nextBits(int bits) {
            state = (state * multiplier + 0xb) & mask;
            return static_cast<int>(state >> (48 - bits));
        }
    };

    using Definitions = wrapper::ListPtr<PrimitiveElementPtr>;

    class FixtureElement final : public PrimitiveElement {
    public:
        explicit FixtureElement(int typeId) : PrimitiveElement(typeId) {}

    protected:
        void addRelatedExpression(const ExpressionPtr&) override {}
    };

    class FixedArgument final : public ArgumentExtension {
    public:
        explicit FixedArgument(int value) : value(value) {}
        double getArgumentValue() override { return value; }
        ArgumentExtensionPtr clone() override { return std::make_shared<FixedArgument>(value); }

    private:
        int value;
    };

    class FixedFunction final : public FunctionExtension {
    public:
        FixedFunction(std::string name, int offset) : name(std::move(name)), offset(offset) {}
        int getParametersNumber() override { return 1; }
        StringPtr getParameterName(int index) override { return S(index == 0 ? name : ""); }
        void setParameterValue(int, double next) override { value = next; }
        double calculate() override { return value + offset; }
        FunctionExtensionPtr clone() override { return std::make_shared<FixedFunction>(name, offset); }

    private:
        std::string name;
        int offset;
        double value = 0;
    };

    class VariadicFunction final : public FunctionExtensionVariadic {
    public:
        explicit VariadicFunction(int offset) : offset(offset) {}
        double calculate(const ListPtr<double>& values) override {
            double result = offset;
            for (int i = 0; i < values->size(); ++i) result += values->get(i);
            return result;
        }
        FunctionExtensionVariadicPtr clone() override { return std::make_shared<VariadicFunction>(offset); }

    private:
        int offset;
    };

    static std::vector<std::string> parseTypes(const std::string& signature) {
        std::vector<std::string> types;
        for (std::size_t begin = 1; signature[begin] != ')';) {
            std::size_t end = begin;
            if (signature[end] == '[') ++end;
            end = signature[end] == 'L' ? signature.find(';', end) + 1 : end + 1;
            types.push_back(signature.substr(begin, end - begin));
            begin = end;
        }
        return types;
    }

    class ConstructorFixture {
    public:
        ConstructorFixture(const std::string& owner, const std::string& signature, const std::string& profile, std::int64_t seed)
            : owner(owner), types(parseTypes(signature)), profile(profile), random(seed),
              input(random.nextInt(257) - 128), offset(random.nextInt(8193) - 4096), coefficient(1 + random.nextInt(31)),
              probe(1 + random.nextInt(8)), name(identifier(profile == "boundary" ? 33 + random.nextInt(225) : 2 + random.nextInt(24))) {
            parameter = identifier(profile == "boundary" ? 11 + random.nextInt(53) : 2 + random.nextInt(14));
            if (name == parameter) parameter += "p";
        }

        Array arguments() {
            if (profile == "object") {
                if (owner == "PrimitiveElement") return {input};
                if (owner == "Expression") return {dependency()};
                return {};
            }
            Array result = validArguments();
            if (profile == "raw") {
                for (std::size_t i = 0; i < result.size(); ++i) {
                    if (types[i] == textType) result[i] = rawText();
                    if (types[i] == "[" + textType) result[i] = Array{rawText(), rawText()};
                }
            } else if (profile == "reject") {
                reject(result);
            }
            return result;
        }

        bool invoke(const Array& args, Json& observation) {
            if (profile == "object" && owner != "Expression" && owner != "PrimitiveElement")
                return objectConstructor(observation);
            auto value = construct(args, observation);
            observation["phase"] = "oracle";
            if (profile == "object") {
                if (owner == "PrimitiveElement") {
                    const auto actual = value->getMyTypeId();
                    observation["expected"] = input;
                    observation["actual"] = actual;
                    return actual == input;
                }
                std::static_pointer_cast<Expression>(value)->setExpressionString(S(parameter + "+(" + std::to_string(offset) + ")"));
                expected = input + offset;
            }
            if (owner == "RecursiveArgument" && profile != "reject" && profile != "raw")
                std::static_pointer_cast<RecursiveArgument>(value)->addBaseCase(0, offset);

            const bool syntax = syntaxOf(value);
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
            const double actual = calculate(value);
            observation["actual"] = observedNumber(actual);
            if (checkDescription) {
                auto returned = std::static_pointer_cast<Constant>(value)->getDescription();
                observation["expectedDescription"] = description;
                observation["actualDescription"] = returned ? Json(UTF16toUTF8(*returned)) : Json(nullptr);
                if (observation.at("actualDescription") != description) return false;
            }
            return expected == actual;
        }

    private:
        std::string owner;
        std::vector<std::string> types;
        std::string profile;
        JavaRandom random;
        int input;
        int offset;
        int coefficient;
        int probe;
        std::string name;
        std::string parameter;
        Json description;
        double expected = 0;
        bool checkDescription = false;
        ListPtr<double> functionParameters;
        int invalidSlot = -1;

        std::string identifier(int size) {
            std::string result = "zz";
            while (result.size() < static_cast<std::size_t>(size)) result.push_back(static_cast<char>('a' + random.nextInt(26)));
            return result;
        }

        Json argument() const { return Object{{"type", "Argument"}, {"name", parameter}, {"value", input}}; }
        Json dependency() const { return Array{argument()}; }

        std::string padded(const std::string& text) const {
            return profile == "boundary" ? "\r\n\t" + text + "\t \r\n" : text;
        }

        std::string formula() {
            const bool boundary = profile == "boundary";
            const std::string multiplication = boundary && random.nextBoolean() ? u8"\u00d7" : "*";
            std::string result;
            switch (random.nextInt(4)) {
                case 0:
                    result = std::to_string(coefficient) + multiplication + parameter;
                    expected = coefficient * input;
                    break;
                case 1:
                    result = parameter + "^2";
                    expected = input * input;
                    break;
                case 2:
                    result = "abs(" + parameter + ")";
                    expected = std::abs(input);
                    break;
                default:
                    result = "min(" + parameter + "," + std::to_string(coefficient) + ")";
                    expected = std::min(input, coefficient);
                    break;
            }
            const std::string join = boundary ? "\t+\t" : "+";
            std::string text = result + join + "(" + std::to_string(offset) + ")";
            expected += offset;
            if (boundary) {
                const int terms = 20 + random.nextInt(109);
                for (int i = 0; i < terms; ++i) {
                    const int term = random.nextInt(17) - 8;
                    text += join + "(" + std::to_string(term) + ")";
                    expected += term;
                }
                const int depth = 1 + random.nextInt(48);
                return std::string(depth, '(') + text + std::string(depth, ')');
            }
            return text;
        }

        Array validArguments() {
            if (owner == "Expression") return {padded(formula()), dependency()};
            if (owner == "RecursiveArgument") {
                const std::string body = parameter + "+" + name + "(" + parameter + "-1)";
                expected = offset + probe * (probe + 1) / 2.0;
                if (types.size() == 2) return {padded(name + "(" + parameter + ")=" + body), Array{}};
                if (types.size() == 3) return {padded(name), body, parameter};
                return {padded(name), body, argument(), Array{}};
            }
            if (types[1] == "D") {
                expected = offset;
                if (types.size() == 2) return {padded(name), double(offset)};
                description = rawText();
                if (description.is<std::nullptr_t>()) description = "";
                checkDescription = true;
                return {padded(name), double(offset), description};
            }
            if (types[1] == library + "ArgumentExtension;") {
                expected = offset;
                return {padded(name), Object{{"type", "ArgumentExtension"}, {"value", offset}}};
            }
            if (types[1] == library + "FunctionExtension;" || types[1] == library + "FunctionExtensionVariadic;") {
                expected = input + offset;
                functionParameters = wrapper::new_List<double>();
                functionParameters->add(input);
                return {padded(name), Object{{"type", types[1] == library + "FunctionExtension;" ? "FunctionExtension" : "FunctionExtensionVariadic"},
                    {"offset", offset}}};
            }
            const std::string body = formula();
            if (owner == "Function") {
                if (types.size() == 2) {
                    functionParameters = wrapper::new_List<double>();
                    functionParameters->add(input);
                    if ((profile == "valid" || profile == "boundary") && random.nextBoolean()) {
                        functionParameters->add(coefficient);
                        expected = input - 2 * coefficient + functionParameters->size() + offset;
                        const std::string variadic = "par(1)-2*par(2)+[npar]+(" + std::to_string(offset) + ")";
                        return {padded(name + "(...)=" + variadic), Array{}};
                    }
                    return {padded(name + "(" + parameter + ")=" + body), Array{}};
                }
                if (types[2] == "[" + textType) {
                    functionParameters = wrapper::new_List<double>();
                    functionParameters->add(input);
                    return {padded(name), body, Array{parameter}};
                }
                return {padded(name), body, dependency()};
            }
            if (types.size() == 2) return {padded(name + "=" + body), dependency()};
            if (types[1] == "Z") return {padded(name + "=" + body), random.nextBoolean(), dependency()};
            return {padded(name), body, dependency()};
        }

        void reject(Array& args) {
            std::vector<int> textSlots;
            for (int i = 0; i < static_cast<int>(types.size()); ++i)
                if (types[i] == textType || types[i] == "[" + textType) textSlots.push_back(i);
            invalidSlot = textSlots[random.nextInt(static_cast<int>(textSlots.size()))];
            if (types[invalidSlot] == "[" + textType) {
                switch (random.nextInt(5)) {
                    case 0: args[invalidSlot] = nullptr; break;
                    case 1: args[invalidSlot] = Array{}; break;
                    case 2: args[invalidSlot] = Array{nullptr}; break;
                    case 3: args[invalidSlot] = Array{"(" + parameter + ")"}; break;
                    default: args[invalidSlot] = Array{parameter, parameter}; break;
                }
                return;
            }
            if (random.nextInt(64) == 0 || (owner == "Constant" && invalidSlot == 2)) {
                args[invalidSlot] = nullptr;
            } else {
                const std::array<std::string, 6> invalid{"", " \t\r\n ", ")(", "(1+", std::string("\0)", 2), "0" + name + "+)"};
                args[invalidSlot] = invalid[random.nextInt(static_cast<int>(invalid.size()))];
            }
        }

        Json rawText() {
            constexpr char32_t alphabet[] = U"xyzXYZ019_.*+-/()[]=,;\r\n\t \0"
                U"\u00e9e\u0301\u03c0\u03b1\u4e2d\u00d7\u2212\u221a\U0001f600\ufffd";
            const int kind = random.nextInt(128);
            if (kind == 0) return nullptr;
            if (kind == 1) return "";
            const int length = kind < 12 ? 257 + random.nextInt(512) : 1 + random.nextInt(96);
            String text;
            for (int i = 0; i < length; ++i) {
                const auto code = alphabet[random.nextInt(static_cast<int>(std::size(alphabet)) - 1)];
                if (sizeof(Char) == 2 && code > 0xffff) {
                    auto supplement = code - 0x10000;
                    text.push_back(static_cast<Char>(0xd800 + (supplement >> 10)));
                    text.push_back(static_cast<Char>(0xdc00 + (supplement & 0x3ff)));
                } else {
                    text.push_back(static_cast<Char>(code));
                }
            }
            return UTF16toUTF8(text);
        }

        static StringPtr inputText(const Json& value) {
            return value.is<std::nullptr_t>() ? nullptr : S(string(value));
        }

        static ArgumentPtr inputArgument(const Json& value) {
            return new_Argument(S(string(value.at("name"))), static_cast<double>(integer(value.at("value"))));
        }

        static Definitions inputDefinitions(const Json& value) {
            auto result = wrapper::new_List<PrimitiveElementPtr>();
            for (const Json& item : value.as<Array>()) result->add(inputArgument(item));
            return result;
        }

        static ListPtr<StringPtr> inputStrings(const Json& value) {
            if (value.is<std::nullptr_t>()) return nullptr;
            auto list = wrapper::new_List<StringPtr>();
            for (const Json& item : value.as<Array>()) list->add(inputText(item));
            return list;
        }

        PrimitiveElementPtr construct(const Array& args, Json& observation) const {
            observation["phase"] = "call";
            observation["invoked"] = true;
            if (profile == "object") {
                if (owner == "Expression") return new_Expression(inputDefinitions(args[0]));
                return std::make_shared<FixtureElement>(static_cast<int>(integer(args[0])));
            }
            const auto first = inputText(args[0]);
            if (owner == "Expression") return new_Expression(first, inputDefinitions(args[1]));
            if (owner == "RecursiveArgument") {
                if (types.size() == 2) return new_RecursiveArgument(first, inputDefinitions(args[1]));
                const auto body = inputText(args[1]);
                if (types.size() == 3) {
                    const auto indexName = inputText(args[2]);
                    return new_RecursiveArgument(first, body, indexName);
                }
                const auto index = inputArgument(args[2]);
                const auto definitions = inputDefinitions(args[3]);
                return new_RecursiveArgument(first, body, index, definitions);
            }
            if (owner == "Constant") {
                if (types.size() == 3) {
                    const auto descriptionText = inputText(args[2]);
                    return new_Constant(first, args[1].as<double>(), descriptionText);
                }
                if (types[1] == "D") return new_Constant(first, args[1].as<double>());
                return new_Constant(first, inputDefinitions(args[1]));
            }
            if (owner == "Argument") {
                if (types[1] == "D") return new_Argument(first, args[1].as<double>());
                if (types[1] == library + "ArgumentExtension;") {
                    const ArgumentExtensionPtr extension = std::make_shared<FixedArgument>(offset);
                    return new_Argument(first, extension);
                }
                if (types.size() == 2) return new_Argument(first, inputDefinitions(args[1]));
                if (types[1] == "Z") return new_Argument(first, args[1].as<bool>(), inputDefinitions(args[2]));
                const auto body = inputText(args[1]);
                const auto definitions = inputDefinitions(args[2]);
                return new_Argument(first, body, definitions);
            }
            if (types[1] == library + "FunctionExtension;") {
                const FunctionExtensionPtr extension = std::make_shared<FixedFunction>(parameter, offset);
                return new_Function(first, extension);
            }
            if (types[1] == library + "FunctionExtensionVariadic;") {
                const FunctionExtensionVariadicPtr extension = std::make_shared<VariadicFunction>(offset);
                return new_Function(first, extension);
            }
            if (types.size() == 2) return new_Function(first, inputDefinitions(args[1]));
            const auto body = inputText(args[1]);
            if (types[2] == "[" + textType) {
                const auto names = inputStrings(args[2]);
                return new_Function(first, body, names);
            }
            const auto definitions = inputDefinitions(args[2]);
            return new_Function(first, body, definitions);
        }

        template<class T>
        bool defaultConstructor(Json& observation) const {
            if constexpr (!std::is_default_constructible_v<T>) {
                observation["applicable"] = false;
                observation["invoked"] = false;
                observation["reason"] = "C++ has no public default constructor for " + owner;
                return true;
            } else {
                observation["phase"] = "call";
                observation["invoked"] = true;
                const T object{};
                observation["phase"] = "oracle";
                observation["expected"] = owner;
                observation["actual"] = owner;
                return typeid(object) == typeid(T);
            }
        }

        bool objectConstructor(Json& observation) const {
            if (owner == "CalcStepRecord") return defaultConstructor<CalcStepRecord>(observation);
            if (owner == "CalcStepsRegister") return defaultConstructor<CalcStepsRegister>(observation);
            if (owner == "License") return defaultConstructor<License>(observation);
            if (owner == "SerializationUtils") return defaultConstructor<SerializationUtils>(observation);
            if (owner == "StringModel") return defaultConstructor<StringModel>(observation);
            if (owner == "StringResources") return defaultConstructor<StringResources>(observation);
            if (owner == "StringUtils") return defaultConstructor<stringutils::StringUtils>(observation);
            if (owner == "Tutorial") return defaultConstructor<Tutorial>(observation);
            return defaultConstructor<mXparser>(observation);
        }

        bool syntaxOf(const PrimitiveElementPtr& value) const {
            if (owner == "Expression") return std::static_pointer_cast<Expression>(value)->checkSyntax();
            if (owner == "Argument" || owner == "RecursiveArgument") return std::static_pointer_cast<Argument>(value)->checkSyntax();
            if (owner == "Constant") return std::static_pointer_cast<Constant>(value)->getSyntaxStatus();
            return std::static_pointer_cast<Function>(value)->checkSyntax();
        }

        double calculate(const PrimitiveElementPtr& value) const {
            if (owner == "Expression") return std::static_pointer_cast<Expression>(value)->calculate();
            if (owner == "RecursiveArgument") return std::static_pointer_cast<RecursiveArgument>(value)->getArgumentValue(probe);
            if (owner == "Argument") return std::static_pointer_cast<Argument>(value)->getArgumentValue();
            if (owner == "Constant") return std::static_pointer_cast<Constant>(value)->getConstantValue();
            auto function = std::static_pointer_cast<Function>(value);
            return functionParameters ? function->calculate(functionParameters) : function->calculate();
        }
    };

    bool invokeConstructor(const Json& step, Json& observation) {
        const auto& owner = string(step.at("owner"));
        const auto& signature = string(step.at("signature"));
        const auto& profile = string(step.at("profile"));
        observation["api"] = Object{{"owner", owner}, {"member", "<init>"}, {"signature", signature}};
        observation["profile"] = profile;
        observation["phase"] = "fixture";
        ConstructorFixture fixture(owner, signature, profile, integer(step.at("value")));
        auto arguments = fixture.arguments();
        observation["arguments"] = arguments;
        return fixture.invoke(arguments, observation);
    }
}
