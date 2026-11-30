package org.mariuszgromada.math.mxparser.test;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;

/** The FuzzTest wire format is independent of the MathJSON code under test. */
final class FuzzTestJson {
    static final long SAFE_INTEGER = (1L << 53) - 1;
    private static final String HEX = "0123456789abcdef";

    private FuzzTestJson() { }

    static Object read(Path file) throws IOException {
        String input = new String(Files.readAllBytes(file), StandardCharsets.UTF_8);
        Reader reader = new Reader(input);
        Object value = reader.value();
        reader.skipSpace();
        if (reader.position != input.length() || !encode(value).contentEquals(reader.tokens)) {
            throw reader.error("Expected canonical v1 JSON tokens");
        }
        return value;
    }

    static Map<String, Object> fields(Object... pairs) {
        Map<String, Object> result = new LinkedHashMap<>();
        for (int i = 0; i < pairs.length; i += 2) {
            result.put((String) pairs[i], pairs[i + 1]);
        }
        return result;
    }

    static String encode(Object value) {
        StringBuilder result = new StringBuilder();
        write(result, value);
        return result.toString();
    }

    static String sha256(String value) {
        try {
            byte[] digest = MessageDigest.getInstance("SHA-256").digest(value.getBytes(StandardCharsets.UTF_8));
            StringBuilder hex = new StringBuilder(64);
            for (byte b : digest) {
                hex.append(HEX.charAt((b & 0xff) >>> 4)).append(HEX.charAt(b & 0xf));
            }
            return hex.toString();
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException("Java requires SHA-256 support", e);
        }
    }

    @SuppressWarnings("unchecked") // JSON objects parsed or constructed here have string keys.
    private static void write(StringBuilder result, Object value) {
        if (value == null || value instanceof Boolean || value instanceof Number) {
            result.append(value);
        } else if (value instanceof String) {
            writeString(result, (String) value);
        } else if (value instanceof Map) {
            result.append('{');
            boolean first = true;
            for (Map.Entry<String, Object> item : new TreeMap<>((Map<String, Object>) value).entrySet()) {
                if (!first) result.append(',');
                writeString(result, item.getKey());
                result.append(':');
                write(result, item.getValue());
                first = false;
            }
            result.append('}');
        } else if (value instanceof List) {
            result.append('[');
            boolean first = true;
            for (Object element : (List<?>) value) {
                if (!first) result.append(',');
                write(result, element);
                first = false;
            }
            result.append(']');
        } else {
            throw new IllegalArgumentException("Unsupported JSON value " + value.getClass().getName());
        }
    }

    private static void writeString(StringBuilder result, String value) {
        result.append('"');
        for (int i = 0; i < value.length(); i++) {
            char c = value.charAt(i);
            if (c == '"' || c == '\\') result.append('\\');
            if (c < 32 || Character.isSurrogate(c)) {
                result.append("\\u");
                result.append(HEX.charAt(c >>> 12)).append(HEX.charAt((c >>> 8) & 15));
                result.append(HEX.charAt((c >>> 4) & 15)).append(HEX.charAt(c & 15));
            } else {
                result.append(c);
            }
        }
        result.append('"');
    }

    private static final class Reader {
        final String input;
        final StringBuilder tokens = new StringBuilder();
        int position;

        Reader(String input) {
            this.input = input;
        }

        Object value() {
            skipSpace();
            char c = peek();
            switch (c) {
                case '{': return object();
                case '[': return array();
                case '"': return string();
                case 't': return literal("true", true);
                case 'f': return literal("false", false);
                case 'n': return literal("null", null);
                default: return integer();
            }
        }

        Map<String, Object> object() {
            Map<String, Object> result = new LinkedHashMap<>();
            take('{');
            if (take('}')) return result;
            String previous = null;
            do {
                skipSpace();
                String key = string();
                if (previous != null && previous.compareTo(key) >= 0) {
                    throw error("Expected strictly ascending keys");
                }
                previous = key;
                require(':');
                result.put(key, value());
            } while (take(','));
            require('}');
            return result;
        }

        List<Object> array() {
            List<Object> result = new ArrayList<>();
            take('[');
            if (take(']')) return result;
            do {
                result.add(value());
            } while (take(','));
            require(']');
            return result;
        }

        String string() {
            int start = position;
            if (peek() != '"') throw error("Expected a string");
            position++;
            StringBuilder result = new StringBuilder();
            while (position < input.length()) {
                char c = input.charAt(position++);
                if (c == '"') {
                    tokens.append(input, start, position);
                    return result.toString();
                }
                if (c == '\\') {
                    c = peek();
                    if (c != '"' && c != '\\') throw error("Invalid v1 string escape");
                    position++;
                }
                if (c < 32 || c > 126) throw error("Expected printable ASCII");
                result.append(c);
            }
            throw error("Unterminated string");
        }

        Long integer() {
            int start = position;
            if (peek() == '-') position++;
            int digits = position;
            while (peek() >= '0' && peek() <= '9') position++;
            if (position == digits) throw error("Expected an integer");
            String raw = input.substring(start, position);
            try {
                long number = Long.parseLong(raw);
                if (number >= -SAFE_INTEGER && number <= SAFE_INTEGER && raw.equals(Long.toString(number))) {
                    tokens.append(raw);
                    return number;
                }
            } catch (NumberFormatException ignored) {
                // An integer outside the Java long range is also outside the v1 range.
            }
            throw error("Expected a canonical safe integer");
        }

        Object literal(String word, Object value) {
            if (!input.startsWith(word, position)) throw error("Expected " + word);
            position += word.length();
            tokens.append(word);
            return value;
        }

        boolean take(char c) {
            skipSpace();
            if (peek() != c) return false;
            position++;
            tokens.append(c);
            return true;
        }

        void require(char c) {
            if (!take(c)) throw error("Expected '" + c + "'");
        }

        void skipSpace() {
            while (peek() == ' ' || peek() == '\t' || peek() == '\r' || peek() == '\n') position++;
        }

        char peek() {
            return position < input.length() ? input.charAt(position) : '\0';
        }

        IllegalArgumentException error(String message) {
            return new IllegalArgumentException(message + " at JSON character " + position);
        }
    }
}
