#ifndef MXPARSER_FUZZTEST_JSON_HPP
#define MXPARSER_FUZZTEST_JSON_HPP

#include <cstdint>
#include <filesystem>
#include <initializer_list>
#include <map>
#include <stdexcept>
#include <string>
#include <type_traits>
#include <utility>
#include <variant>
#include <vector>

namespace fuzztest {
    inline void require(bool valid, const std::string& message) {
        if (!valid) throw std::invalid_argument(message);
    }

    class Json {
    public:
        using Object = std::map<std::string, Json>;
        using Array = std::vector<Json>;

        Json() : value(nullptr) {}
        Json(std::nullptr_t) : value(nullptr) {}
        Json(bool input) : value(input) {}
        template<class Integer, std::enable_if_t<std::is_integral_v<Integer> && !std::is_same_v<Integer, bool>, int> = 0>
        Json(Integer input) : value(static_cast<std::int64_t>(input)) {}
        Json(double input) : value(input) {}
        Json(const char* input) : value(std::string(input)) {}
        Json(std::string input) : value(std::move(input)) {}
        Json(Array input) : value(std::move(input)) {}
        Json(Object input) : value(std::move(input)) {}

        template<class T>
        bool is() const { return std::holds_alternative<T>(value); }

        template<class T>
        const T& as() const {
            require(is<T>(), "Unexpected JSON value type");
            return std::get<T>(value);
        }

        const Json& at(const std::string& name) const { return as<Object>().at(name); }
        const Json& get(const std::string& name) const {
            auto& object = as<Object>();
            auto it = object.find(name);
            static const Json absent;
            return it == object.end() ? absent : it->second;
        }

        bool has(const std::string& name) const { return as<Object>().count(name) != 0; }

        Json& operator[](const std::string& name) {
            require(is<Object>(), "Expected a JSON object");
            return std::get<Object>(value)[name];
        }

        bool operator==(const Json& other) const { return value == other.value; }
        bool operator!=(const Json& other) const { return !(*this == other); }

    private:
        std::variant<std::nullptr_t, bool, std::int64_t, double, std::string, Array, Object> value;
    };

    using Object = Json::Object;
    using Array = Json::Array;

    inline const std::string& string(const Json& value) { return value.as<std::string>(); }
    inline std::int64_t integer(const Json& value) { return value.as<std::int64_t>(); }
    inline constexpr auto safeInteger = (std::int64_t(1) << 53) - 1;

    void keys(const Json& value, std::initializer_list<std::string> expected);
    Json readJson(const std::filesystem::path& path);
    std::string encode(const Json& value);
    std::string sha256(const std::string& value);
    Json observedNumber(double value);
}

#endif
