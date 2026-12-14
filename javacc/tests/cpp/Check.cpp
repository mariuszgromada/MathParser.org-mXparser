#include "SyntaxChecker.hpp"

#include <iostream>
#include <sstream>
#include <stdexcept>

namespace org::mariuszgromada::math::mxparser::syntaxchecker {

using Result = SyntaxChecker::Result;

std::string result(const Result &result) {
    switch (result.status) {
        case SyntaxChecker::Status::OK: return "OK";
        case SyntaxChecker::Status::LEXICAL: return "LEX," + std::to_string(result.offset16)
                                                + "," + std::to_string(result.unit);
        case SyntaxChecker::Status::SYNTAX: return "SYN," + std::to_string(result.start16)
                                                + "," + std::to_string(result.end16)
                                                + "," + std::to_string(result.encountered)
                                                + "," + std::to_string(result.expected.value_or(-1));
        case SyntaxChecker::Status::NO_PROGRESS: return "NOP";
        default: return "DEPTH";
    }
}

struct ValidatorTestAccess {
    static std::string tokens(SyntaxChecker &checker, const std::wstring &text) {
        checker.reset(text);
        std::ostringstream out;
        while (checker.lex()) {
            const auto &token = checker.current;
            out << token.kind << ',' << token.start << ',' << token.end << ':';
            for (std::size_t i = token.start; i < token.end; i++) out << static_cast<int>(checker.unitAt(i)) << '/';
            out << ';';
            if (token.kind == 0) return out.str();
        }
        out << result(checker.error) << ';';
        return out.str();
    }
};

void require(SyntaxChecker &checker, const std::wstring &text, const std::string &expected) {
    std::string actual = result(checker.validate(text));
    if (actual != expected) throw std::runtime_error("Expected " + expected + ", got " + actual);
}

void edges(SyntaxChecker &checker) {
    for (const wchar_t *prefix : {L"(", L"f(", L"1+2√a√f(1,", L"1+2(1)√2√a√f(1,"}) {
        for (int depth : {256, 600}) {
            std::wstring text;
            for (int i = 0; i < depth; i++) text += prefix;
            text.push_back(L'x');
            text.append(depth, L')');
            require(checker, text, depth == 256 ? "OK" : "DEPTH");
            require(checker, L"1+1", "OK");
        }
    }
    const std::wstring supplementary = sizeof(wchar_t) == 4 ? std::wstring(1, static_cast<wchar_t>(0x1d465))
                                                             : std::wstring{static_cast<wchar_t>(0xd835), static_cast<wchar_t>(0xdc65)};
    if (ValidatorTestAccess::tokens(checker, supplementary) != "132,0,1:55349/;132,1,2:56421/;0,2,2:;") {
        throw std::runtime_error("Supplementary input did not produce two UTF-16 units");
    }
    require(checker, supplementary, "SYN,0,1,132,-1");
    require(checker, L"1+1", "OK");
}

}

using namespace org::mariuszgromada::math::mxparser::syntaxchecker;

int main(int argc, char **argv) {
    std::string_view mode = argc > 1 ? argv[1] : "";
    if (mode == "--images") {
        for (int kind = 0; kind < 133; kind++) {
            for (wchar_t c : SyntaxChecker::tokenImage(kind)) {
                if (c > 127) throw std::runtime_error("Expected escaped token image");
                std::cout << static_cast<char>(c);
            }
            std::cout << '\n';
        }
        return 0;
    }
    SyntaxChecker checker;
    if (mode == "--edges") {
        edges(checker);
        return 0;
    }
    std::string line;
    while (std::getline(std::cin, line)) {
        std::wstring text;
        std::istringstream units(line);
        int unit;
        while (units >> unit) text.push_back(static_cast<wchar_t>(unit));
        if (mode.empty()) std::cout << ValidatorTestAccess::tokens(checker, text);
        std::cout << result(checker.validate(text)) << '\n';
    }
}
