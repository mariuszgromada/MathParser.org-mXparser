using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FuzzObject = System.Collections.Generic.Dictionary<string, object>;

namespace org.mariuszgromada.math.mxparser.test {
    // Keep the wire format independent of the MathJSON implementation under test.
    internal static class FuzzTestJson {
        internal const long SafeInteger = (1L << 53) - 1;
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);

        internal static object Read(string path) {
            string input = Utf8.GetString(File.ReadAllBytes(path));
            using JsonDocument document = JsonDocument.Parse(input);
            object value = ReadValue(document.RootElement);
            FuzzTestRules.Require(Encode(value) == Tokens(input), "Expected canonical FuzzTest JSON tokens");
            return value;
        }

        private static object ReadValue(JsonElement element) {
            switch (element.ValueKind) {
                case JsonValueKind.Null: return null;
                case JsonValueKind.False: return false;
                case JsonValueKind.True: return true;
                case JsonValueKind.String: return Printable(element.GetString());
                case JsonValueKind.Number:
                    FuzzTestRules.Require(element.TryGetInt64(out long number) && number >= -SafeInteger
                            && number <= SafeInteger, "Expected a canonical safe integer");
                    return number;
                case JsonValueKind.Array:
                    var values = new List<object>();
                    foreach (JsonElement value in element.EnumerateArray()) values.Add(ReadValue(value));
                    return values;
                case JsonValueKind.Object:
                    var fields = new FuzzObject(StringComparer.Ordinal);
                    string previous = null;
                    foreach (JsonProperty property in element.EnumerateObject()) {
                        string name = Printable(property.Name);
                        FuzzTestRules.Require(previous == null || string.CompareOrdinal(previous, name) < 0,
                                "Expected strictly ascending keys");
                        fields.Add(name, ReadValue(property.Value));
                        previous = name;
                    }
                    return fields;
                default: throw new ArgumentException("Expected a FuzzTest JSON value");
            }
        }

        private static string Printable(string value) {
            foreach (char character in value)
                FuzzTestRules.Require(character >= 32 && character <= 126, "Expected printable ASCII");
            return value;
        }

        private static string Tokens(string source) {
            var result = new StringBuilder(source.Length);
            bool quoted = false;
            bool escaped = false;
            foreach (char character in source) {
                if (!quoted && (character == ' ' || character == '\t' || character == '\r' || character == '\n'))
                    continue;
                result.Append(character);
                if (escaped) escaped = false;
                else if (quoted && character == '\\') escaped = true;
                else if (character == '"') quoted = !quoted;
            }
            return result.ToString();
        }

        internal static FuzzObject Fields(params object[] pairs) {
            var result = new FuzzObject(StringComparer.Ordinal);
            for (int i = 0; i < pairs.Length; i += 2) result.Add((string)pairs[i], pairs[i + 1]);
            return result;
        }

        internal static string Encode(object value) {
            var result = new StringBuilder();
            Write(result, value);
            return result.ToString();
        }

        internal static string Sha256(string value) =>
            Convert.ToHexString(SHA256.HashData(Utf8.GetBytes(value))).ToLowerInvariant();

        private static void Write(StringBuilder result, object value) {
            switch (value) {
                case null: result.Append("null"); break;
                case bool logical: result.Append(logical ? "true" : "false"); break;
                case string text: WriteString(result, text); break;
                case FuzzObject fields:
                    result.Append('{');
                    bool firstField = true;
                    foreach (var field in new SortedDictionary<string, object>(fields, StringComparer.Ordinal)) {
                        if (!firstField) result.Append(',');
                        WriteString(result, field.Key);
                        result.Append(':');
                        Write(result, field.Value);
                        firstField = false;
                    }
                    result.Append('}');
                    break;
                case IEnumerable items:
                    result.Append('[');
                    bool firstItem = true;
                    foreach (object item in items) {
                        if (!firstItem) result.Append(',');
                        Write(result, item);
                        firstItem = false;
                    }
                    result.Append(']');
                    break;
                case IFormattable number when value is sbyte or byte or short or ushort or int or uint or long or ulong
                        or float or double or decimal:
                    result.Append(number.ToString(null, CultureInfo.InvariantCulture));
                    break;
                default: throw new ArgumentException("Unsupported JSON value " + value.GetType().Name);
            }
        }

        private static void WriteString(StringBuilder result, string value) {
            result.Append('"');
            foreach (char character in value) {
                if (character == '"' || character == '\\') result.Append('\\');
                if (character < 32 || char.IsSurrogate(character))
                    result.Append("\\u").Append(((int)character).ToString("x4", CultureInfo.InvariantCulture));
                else
                    result.Append(character);
            }
            result.Append('"');
        }
    }
}
