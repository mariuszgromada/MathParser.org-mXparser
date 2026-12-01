#include "FuzzTestRules.hpp"

#include <algorithm>
#include <charconv>
#include <fcntl.h>
#include <random>
#include <regex>
#ifdef _WIN32
#include <io.h>
#include <sys/stat.h>
#else
#include <unistd.h>
#endif

namespace fuzztest {
    static const std::regex idPattern("[A-Za-z0-9_.-]+");
    static const std::regex argumentPattern("[A-Za-z][A-Za-z0-9_]*");
    static const std::regex placeholder(R"(\{\{([^{}]*)\}\})");
    static const std::regex seedPattern("[0-9a-f]{16}");
    static const std::regex digestPattern("[0-9a-f]{64}");

    static const std::string& identifier(const Json& value) {
        const auto& id = string(value);
        require(std::regex_match(id, idPattern), "Invalid identifier " + id);
        return id;
    }

    std::uint64_t unsignedValue(const std::string& value, int base) {
        std::uint64_t parsed = 0;
        auto end = value.data() + value.size();
        auto result = std::from_chars(value.data(), end, parsed, base);
        require(result.ec == std::errc{} && result.ptr == end, "Invalid unsigned number: " + value);
        return parsed;
    }

    std::string randomHex() {
        std::random_device random;
        const std::uint64_t value = (std::uint64_t(random()) << 32) | random();
        constexpr char hex[] = "0123456789abcdef";
        std::string text;
        for (int shift = 60; shift >= 0; shift -= 4) text.push_back(hex[(value >> shift) & 15]);
        return text;
    }

    std::FILE* openNewFile(const std::filesystem::path& path) {
#ifdef _WIN32
        const int descriptor = _wopen(path.c_str(), _O_WRONLY | _O_CREAT | _O_EXCL | _O_BINARY, _S_IREAD | _S_IWRITE);
        if (descriptor == -1) return nullptr;
        auto* file = _fdopen(descriptor, "wb");
        if (!file) _close(descriptor);
#else
        const int descriptor = open(path.c_str(), O_WRONLY | O_CREAT | O_EXCL, 0666);
        if (descriptor == -1) return nullptr;
        auto* file = fdopen(descriptor, "wb");
        if (!file) close(descriptor);
#endif
        return file;
    }

    static std::int64_t header(const Json& value, bool control) {
        auto format = integer(value.at("format"));
        require((format == 1 || ((format == 2 || format == 3) && !control)) && integer(value.at("generator")) == 1,
            "Unsupported format or generator version");
        identifier(value.at("catalog"));
        require(string(value.at("kind")) == (control ? "control" : "normal"),
            control ? "--control requires a control catalog or record" : "Expected kind=normal; controls require --control");
        return format;
    }

    struct Range {
        std::int64_t low;
        std::int64_t high;

        Range(std::int64_t low, std::int64_t high) : low(low), high(high) {
            require(low >= -safeInteger && high <= safeInteger, "Expected calculation exceeds safe integer range");
        }
    };

    using Draws = std::map<std::string, Range>;

    static Range drawRange(const Json& draw) {
        if (draw.has("int")) {
            keys(draw, {"int", "name"});
            const auto& bounds = draw.at("int").as<Array>();
            require(bounds.size() == 2, "Expected two range endpoints");
            Range range(integer(bounds[0]), integer(bounds[1]));
            const auto width = range.high - range.low + 1;
            require(width >= 1 && width <= indexLimit, "Draw range is out of bounds");
            return range;
        }
        keys(draw, {"choose", "name"});
        const auto& choices = draw.at("choose").as<Array>();
        require(!choices.empty(), "Expected at least one draw choice");
        auto low = integer(choices[0]);
        auto high = low;
        for (const auto& choice : choices) {
            auto value = integer(choice);
            low = std::min(low, value);
            high = std::max(high, value);
        }
        return {low, high};
    }

    static Range number(const Json& value, const Draws& draws) {
        if (value.is<std::int64_t>()) return {integer(value), integer(value)};
        const auto& operation = value.as<Object>();
        require(operation.size() == 1, "Expected one numeric operator");
        const auto& entry = *operation.begin();
        if (entry.first == "ref") {
            const auto& name = identifier(entry.second);
            auto it = draws.find(name);
            require(it != draws.end(), "Unknown numeric draw: " + name);
            return it->second;
        }
        bool multiply = entry.first == "mul";
        require(multiply || entry.first == "add", "Unknown numeric operator " + entry.first);
        const auto& operands = entry.second.as<Array>();
        require(operands.size() == 2, "Expected two numeric operands");
        const auto a = number(operands[0], draws);
        const auto b = number(operands[1], draws);
        if (!multiply) return {a.low + b.low, a.high + b.high};
        std::int64_t low = safeInteger;
        std::int64_t high = -safeInteger;
        for (auto x : {a.low, a.high}) {
            for (auto y : {b.low, b.high}) {
                require(x == 0 || std::abs(y) <= safeInteger / std::abs(x), "Expected calculation exceeds safe integer range");
                const auto product = x * y;
                low = std::min(low, product);
                high = std::max(high, product);
            }
        }
        return {low, high};
    }

    static Range numericRange(const Json& value, const Draws& draws, bool resolved) {
        return resolved ? Range(integer(value), integer(value)) : number(value, draws);
    }

    bool isNan(const Json& value) {
        return value == Json(Object{{"nan", true}});
    }

    static std::string expand(const std::string& text, const Draws& draws) {
        std::string expanded;
        std::size_t end = 0;
        for (std::sregex_iterator it(text.begin(), text.end(), placeholder), stop; it != stop; ++it) {
            auto name = (*it)[1].str();
            auto range = draws.find(name);
            require(range != draws.end(), "Unknown draw in template: " + name);
            const auto pos = static_cast<std::size_t>(it->position());
            expanded.append(text, end, pos - end);
            expanded += std::to_string(range->second.low);
            end = pos + it->length();
        }
        expanded.append(text, end, std::string::npos);
        return expanded;
    }

    enum class Binding { None, Argument, Expression, Text };

    static void binding(const std::map<std::string, Binding>& bindings, const Json& key, Binding type) {
        const auto& name = identifier(key);
        auto it = bindings.find(name);
        require(it != bindings.end() && it->second == type, "Invalid binding " + name);
    }

    static void validateSteps(const Json& value, const Draws& draws, bool control, bool resolved, std::int64_t format) {
        const auto& steps = value.as<Array>();
        require(!steps.empty(), "Expected at least one step");
        std::map<std::string, Binding> bindings;
        for (const auto& step : steps) {
            const auto& op = string(step.at("op"));
            auto bound = Binding::None;
            const auto& expect = step.get("expect");
            if (op == "api.invoke") {
                require(format >= 2, "API invocation requires format 2 or later");
                keys(step, {"op", "owner", "member", "signature", "oracle", "value"});
                validateApi(step, format == 3);
                auto samples = numericRange(step.at("value"), draws, resolved);
                require(samples.low >= 1 && samples.high <= 8, "API fixture variation must be within 1..8");
            } else if (op == "api.construct") {
                require(format == 3, "Constructor invocation requires format 3");
                keys(step, {"op", "owner", "signature", "profile", "value"});
                validateConstructor(step);
                auto seeds = numericRange(step.at("value"), draws, resolved);
                require(seeds.low >= 0 && seeds.high <= 2147483647, "Constructor fixture seed must be within 0..2147483647");
            } else if (op == "argument.new") {
                keys(step, {"op", "as", "name", "value"});
                bound = Binding::Argument;
            } else if (op == "argument.set") {
                keys(step, {"op", "target", "value"});
                binding(bindings, step.at("target"), Binding::Argument);
            } else if (op == "expression.new") {
                keys(step, {"op", "arguments", "as", "text"});
                bound = Binding::Expression;
            } else if (op == "expression.setText") {
                keys(step, {"op", "target", "text"});
            } else if (op == "expression.checkSyntax") {
                keys(step, {"op", "target", "expect"});
                require(expect.is<bool>(), "Expected a boolean for " + op);
            } else if (op == "expression.calculate") {
                keys(step, {"op", "target", "expect"});
                if (!isNan(expect)) numericRange(expect, draws, resolved);
            } else if (op == "expression.clone") {
                keys(step, {"op", "target", "as"});
                bound = Binding::Expression;
            } else if (op == "expression.argument") {
                keys(step, {"op", "target", "name", "as"});
                bound = Binding::Argument;
            } else if (op == "mathjson.import" || op == "latex.import") {
                if (expect.at("result") == "success") {
                    keys(expect, {"result"});
                    keys(step, {"op", "arguments", "as", "expect", "text"});
                    bound = Binding::Expression;
                } else {
                    keys(expect, {"result", "code"});
                    require(expect.at("result") == "error", "Invalid import expectation");
                    identifier(expect.at("code"));
                    keys(step, {"op", "arguments", "expect", "text"});
                }
            } else if (op == "mathjson.export" || op == "latex.export") {
                keys(step, {"op", "target", "as", "expect"});
                require(expect == Json(Object{{"result", "success"}}), "Invalid export expectation");
                bound = Binding::Text;
            } else if (op == "fault.throw" || op == "fault.abort" || op == "fault.hang") {
                require(control, "Fault operations require --control");
                keys(step, {"op"});
            } else {
                throw std::invalid_argument("Unknown operation " + op);
            }

            if (step.has("target") && op != "argument.set") binding(bindings, step.at("target"), Binding::Expression);
            if (step.has("arguments"))
                for (const auto& arg : step.at("arguments").as<Array>()) binding(bindings, arg, Binding::Argument);
            if (step.has("name"))
                require(std::regex_match(string(step.at("name")), argumentPattern), "Invalid argument name");
            if (step.has("value")) numericRange(step.at("value"), draws, resolved);
            if (step.has("text")) {
                const auto& input = step.at("text");
                if (input.is<std::string>()) {
                    if (!resolved) expand(string(input), draws);
                } else {
                    keys(input, {"textRef"});
                    binding(bindings, input.at("textRef"), Binding::Text);
                }
            }
            if (bound != Binding::None) {
                const auto& name = identifier(step.at("as"));
                require(bindings.emplace(name, bound).second, "Duplicate binding " + name);
            }
        }
    }

    Catalog::Catalog(const std::filesystem::path& path, bool control) {
        Json catalog = readJson(path);
        keys(catalog, {"catalog", "format", "generator", "kind", "scenarios"});
        format = header(catalog, control);
        id = string(catalog.at("catalog"));
        kind = string(catalog.at("kind"));
        digest = sha256(encode(catalog));
        scenarios = catalog.at("scenarios").as<Array>();
        require(!scenarios.empty(), "Expected at least one scenario");
        std::set<std::string> names;
        for (const auto& scenario : scenarios) {
            keys(scenario, {"id", "draws", "steps"});
            const auto& name = identifier(scenario.at("id"));
            require(names.insert(name).second, "Duplicate scenario " + name);
            Draws ranges;
            for (const auto& draw : scenario.at("draws").as<Array>()) {
                const auto& drawName = identifier(draw.at("name"));
                require(ranges.emplace(drawName, drawRange(draw)).second, "Duplicate draw " + drawName);
            }
            try {
                validateSteps(scenario.at("steps"), ranges, control, false, format);
            } catch (const std::exception& failure) {
                throw std::invalid_argument(name + ": " + failure.what());
            }
        }
        if ((format == 2 && id == "mxparser-public-api-v2") || (format == 3 && id == "mxparser-main-api-v3"))
            validateInventory(scenarios, format == 3);
    }

    Selection Catalog::select(std::int64_t start, std::int64_t count, const std::set<std::string>& names) const {
        std::vector<std::int64_t> slots;
        auto unknown = names;
        std::int64_t available = 0;
        const auto period = static_cast<std::int64_t>(scenarios.size());
        for (std::int64_t slot = 0; slot < period; ++slot) {
            const auto& name = string(scenarios[static_cast<std::size_t>(slot)].at("id"));
            if (names.empty() || unknown.erase(name) != 0) {
                slots.push_back(slot);
                const auto offset = (slot - start) % period;
                const auto first = start + (offset < 0 ? offset + period : offset);
                if (first < indexLimit) available += 1 + (indexLimit - 1 - first) / period;
            }
        }
        require(unknown.empty(), unknown.empty() ? "" : "Unknown scenario: " + *unknown.begin());
        require(count > 0 && count <= available, "Selection exceeds the range of available case indices");
        return Selection(start, count, period, std::move(slots));
    }

    Selection::Selection(std::int64_t start, std::int64_t count, std::int64_t period, std::vector<std::int64_t> slots)
        : period(period), slots(std::move(slots)), remaining(count), base(start - start % period) {
        const auto offset = start % period;
        while (position < this->slots.size() && this->slots[position] < offset) ++position;
        moveToNextPeriod();
    }

    std::int64_t Selection::next() {
        const auto index = base + slots[position++];
        --remaining;
        moveToNextPeriod();
        return index;
    }

    void Selection::moveToNextPeriod() {
        if (position == slots.size()) {
            base += period;
            position = 0;
        }
    }

    class SplitMix64 {
    public:
        SplitMix64(std::uint64_t seed, std::int64_t index) : state(seed + (static_cast<std::uint64_t>(index) << 32)) {}

        std::int64_t nextUpperWord() {
            state += UINT64_C(0x9e3779b97f4a7c15);
            auto z = state;
            z = (z ^ (z >> 30)) * UINT64_C(0xbf58476d1ce4e5b9);
            z = (z ^ (z >> 27)) * UINT64_C(0x94d049bb133111eb);
            return static_cast<std::int64_t>((z ^ (z >> 31)) >> 32);
        }

        std::int64_t sample(std::int64_t size) {
            const auto limit = indexLimit - indexLimit % size;
            std::int64_t value;
            do {
                value = nextUpperWord();
            } while (value >= limit);
            return value % size;
        }

    private:
        std::uint64_t state;
    };

    Json Catalog::generate(const std::string& seed, std::int64_t index) const {
        const auto& scenario = scenarios[static_cast<std::size_t>(index) % scenarios.size()];
        SplitMix64 random(unsignedValue(seed, 16), index);
        Draws values;
        Array drawn;
        for (const auto& draw : scenario.at("draws").as<Array>()) {
            const auto& name = string(draw.at("name"));
            std::int64_t value;
            if (draw.has("int")) {
                const auto& endpoints = draw.at("int").as<Array>();
                const auto low = integer(endpoints[0]);
                value = low + random.sample(integer(endpoints[1]) - low + 1);
            } else {
                const auto& choices = draw.at("choose").as<Array>();
                value = integer(choices[static_cast<std::size_t>(random.sample(choices.size()))]);
            }
            values.emplace(name, Range(value, value));
            drawn.emplace_back(Array{name, value});
        }
        Array steps;
        for (auto step : scenario.at("steps").as<Array>()) {
            const auto& text = step.get("text");
            if (text.is<std::string>()) step["text"] = expand(string(text), values);
            if (step.has("value")) step["value"] = number(step.at("value"), values).low;
            if (step.at("op") == "expression.calculate" && !isNan(step.at("expect")))
                step["expect"] = number(step.at("expect"), values).low;
            steps.push_back(std::move(step));
        }
        return Object{{"catalog", id}, {"draws", std::move(drawn)}, {"format", format}, {"generator", 1}, {"index", index},
            {"kind", kind}, {"rulesSha256", digest}, {"scenario", scenario.at("id")}, {"seed", seed}, {"steps", std::move(steps)}};
    }

    Array replay(const std::filesystem::path& path, bool control) {
        auto data = readJson(path);
        Array cases = data.is<Array>() ? data.as<Array>() : Array{data};
        require(!cases.empty(), "Replay requires at least one case");
        const auto& first = cases.front();
        std::set<std::int64_t> indices;
        for (const auto& record : cases) {
            keys(record, {"catalog", "draws", "format", "generator", "index", "kind", "rulesSha256", "scenario", "seed", "steps"});
            auto format = header(record, control);
            require(std::regex_match(string(record.at("seed")), seedPattern), "Invalid replay seed");
            require(std::regex_match(string(record.at("rulesSha256")), digestPattern), "Invalid replay rulesSha256");
            for (const std::string key : {"seed", "rulesSha256", "catalog", "format"})
                require(first.at(key) == record.at(key), "Replay records must come from one run: " + key);
            identifier(record.at("scenario"));
            const auto index = integer(record.at("index"));
            require(index >= 0 && index < indexLimit && indices.insert(index).second, "Invalid or duplicate replay index");
            std::set<std::string> drawn;
            for (const auto& draw : record.at("draws").as<Array>()) {
                const auto& pair = draw.as<Array>();
                require(pair.size() == 2 && drawn.insert(identifier(pair[0])).second, "Invalid replay draw");
                integer(pair[1]);
            }
            validateSteps(record.at("steps"), {}, control, true, format);
        }
        return cases;
    }
}
