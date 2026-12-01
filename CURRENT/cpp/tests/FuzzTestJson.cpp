#include "FuzzTestJson.hpp"

#include <cereal/external/rapidjson/document.h>
#include <cereal/external/rapidjson/stringbuffer.h>
#include <cereal/external/rapidjson/writer.h>

#include <cmath>
#include <fstream>
#include <iterator>

namespace fuzztest {
    void keys(const Json& value, std::initializer_list<std::string> expected) {
        const auto& object = value.as<Object>();
        require(object.size() == expected.size(), "Unexpected JSON fields");
        for (const auto& field : expected) require(value.has(field), "Missing JSON field " + field);
    }

    static std::string printable(const rapidjson::Value& input) {
        std::string text(input.GetString(), input.GetStringLength());
        for (unsigned char ch : text) require(ch >= 32 && ch <= 126, "Expected printable ASCII");
        return text;
    }

    static Json convert(const rapidjson::Value& input) {
        if (input.IsNull()) return nullptr;
        if (input.IsBool()) return input.GetBool();
        if (input.IsString()) return printable(input);
        if (input.IsArray()) {
            Array items;
            for (const auto& item : input.GetArray()) items.push_back(convert(item));
            return items;
        }
        if (input.IsObject()) {
            Object fields;
            std::string previous;
            bool first = true;
            for (const auto& entry : input.GetObject()) {
                auto name = printable(entry.name);
                require(first || previous < name, "Expected strictly ascending keys");
                fields.emplace(name, convert(entry.value));
                previous = std::move(name);
                first = false;
            }
            return fields;
        }
        require(input.IsInt64() && input.GetInt64() >= -safeInteger && input.GetInt64() <= safeInteger,
            "Expected a canonical safe integer");
        return input.GetInt64();
    }

    static std::string tokens(const std::string& input) {
        std::string result;
        bool quoted = false;
        bool escaped = false;
        for (char ch : input) {
            if (!quoted && (ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n')) continue;
            result.push_back(ch);
            if (escaped) escaped = false;
            else if (quoted && ch == '\\') escaped = true;
            else if (ch == '"') quoted = !quoted;
        }
        return result;
    }

    Json readJson(const std::filesystem::path& path) {
        std::ifstream file(path, std::ios::binary);
        require(file.is_open(), "Cannot open JSON file " + path.u8string());
        const std::string input{std::istreambuf_iterator<char>(file), std::istreambuf_iterator<char>()};
        rapidjson::Document parsed;
        parsed.Parse<rapidjson::kParseValidateEncodingFlag | rapidjson::kParseIterativeFlag>(input.data(), input.size());
        require(!parsed.HasParseError(), "Invalid JSON at offset " + std::to_string(parsed.GetErrorOffset()));
        Json value = convert(parsed);
        require(encode(value) == tokens(input), "Expected canonical FuzzTest JSON tokens");
        return value;
    }

    using Writer = rapidjson::Writer<rapidjson::StringBuffer>;

    static void write(Writer& sink, const Json& value) {
        if (value.is<std::nullptr_t>()) sink.Null();
        else if (value.is<bool>()) sink.Bool(value.as<bool>());
        else if (value.is<std::int64_t>()) sink.Int64(integer(value));
        else if (value.is<double>()) require(sink.Double(value.as<double>()), "Nonfinite JSON observation");
        else if (value.is<std::string>()) {
            const auto& text = string(value);
            sink.String(text.data(), static_cast<rapidjson::SizeType>(text.size()));
        } else if (value.is<Array>()) {
            sink.StartArray();
            for (const auto& member : value.as<Array>()) write(sink, member);
            sink.EndArray();
        } else {
            sink.StartObject();
            for (const auto& entry : value.as<Object>()) {
                sink.Key(entry.first.data(), static_cast<rapidjson::SizeType>(entry.first.size()));
                write(sink, entry.second);
            }
            sink.EndObject();
        }
    }

    std::string encode(const Json& value) {
        rapidjson::StringBuffer buffer;
        Writer sink(buffer);
        write(sink, value);
        return {buffer.GetString(), buffer.GetSize()};
    }

    Json observedNumber(double value) {
        if (std::isnan(value)) return "NaN";
        if (std::isinf(value)) return value > 0 ? "+Infinity" : "-Infinity";
        if (value == 0 && std::signbit(value)) return "-0";
        return value;
    }
}
