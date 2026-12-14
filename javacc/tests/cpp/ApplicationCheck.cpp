#include "org/mariuszgromada/math/mxparser.hpp"

#include <cstdint>
#include <iomanip>
#include <iostream>
#include <sstream>
#include <string_view>

namespace mx = org::mariuszgromada::math::mxparser;

std::string fields(bool status, const mx::StringPtr &message) {
    std::ostringstream result;
    result << (status ? "true" : "false") << '\t' << std::hex << std::setfill('0');
    for (wchar_t character : *message) {
        auto unit = static_cast<std::uint32_t>(character);
        if (unit <= 0xffff) {
            result << std::setw(4) << unit;
        } else {
            unit -= 0x10000;
            result << std::setw(4) << (0xd800 + (unit >> 10));
            result << std::setw(4) << (0xdc00 + (unit & 0x3ff));
        }
    }
    return result.str();
}

template<class T> void compare(const std::string &name, const mx::ExpressionPtr &expression,
                               const std::shared_ptr<T> &dependent) {
    std::cout << name;
    bool syntax = expression->checkSyntax();
    std::cout << '\t' << fields(syntax, expression->getErrorMessage());
    syntax = expression->checkLexSyntax();
    std::cout << '\t' << fields(syntax, expression->getErrorMessage());
    syntax = dependent->checkSyntax();
    std::cout << '\t' << fields(syntax, dependent->getErrorMessage());
    syntax = expression->checkSyntax();
    std::cout << '\t' << fields(syntax, expression->getErrorMessage()) << '\n';
}

void dependencies() {
    for (bool fix : {false, true}) {
        if (fix) mx::mXparser::enableAttemptToFixExpStrMode();
        else mx::mXparser::disableAttemptToFixExpStrMode();
        const std::string label = fix ? "true:" : "false:";

        auto invalid = mx::new_Function("f(x)=x++1");
        compare(label + "function", mx::new_Expression("f(2)+1", invalid), invalid);

        auto argument = mx::new_Argument("a=1+");
        auto direct = mx::new_Expression("2*a", argument);
        compare(label + "argument", direct, argument);
        argument->setArgumentExpressionString("1+1");
        compare(label + "argument repaired", direct, argument);

        auto child = mx::new_Argument("b=(1");
        auto parent = mx::new_Argument("a=b+1", child);
        auto chain = mx::new_Expression("a", parent, child);
        compare(label + "chain", chain, parent);
        compare(label + "leaf", chain, child);
        parent->setArgumentExpressionString("1+1");
        compare(label + "chain repaired", chain, parent);

        const mx::String deep = mx::String(600, L'(') + L"x" + mx::String(600, L')');
        auto nested = mx::new_Function(L"f(x)=" + deep);
        compare(label + "depth", mx::new_Expression("f(2)+1", nested), nested);
    }
}

int main(int argc, char **argv) {
    if (argc != 2 && argc != 3) return 1;
    mx::mXparser::changeLanguageTo(argv[1]);
    if (argc == 3) {
        if (std::string_view(argv[2]) != "--dependencies") return 1;
        dependencies();
        return 0;
    }
    std::string row;
    while (std::getline(std::cin, row)) {
        bool fix = row[0] == '1';
        std::istringstream units(row.substr(2));
        std::wstring text;
        unsigned unit;
        while (units >> unit) text.push_back(static_cast<wchar_t>(unit));
        if constexpr (sizeof(wchar_t) == 4) {
            std::wstring wide;
            for (std::size_t i = 0; i < text.size(); i++) {
                if (text[i] >= 0xd800 && text[i] <= 0xdbff && i + 1 < text.size()
                    && text[i + 1] >= 0xdc00 && text[i + 1] <= 0xdfff) {
                    wide.push_back(static_cast<wchar_t>(0x10000 + ((text[i] - 0xd800) << 10) + text[i + 1] - 0xdc00));
                    i++;
                } else {
                    wide.push_back(text[i]);
                }
            }
            text = std::move(wide);
        }
        auto lexical = mx::new_Expression(text);
        auto full = mx::new_Expression(text);
        if (fix) {
            lexical->enableAttemptToFixExpStrMode();
            full->enableAttemptToFixExpStrMode();
        } else {
            lexical->disableAttemptToFixExpStrMode();
            full->disableAttemptToFixExpStrMode();
        }
        bool lexResult = lexical->checkLexSyntax();
        std::string first = fields(lexResult, lexical->getErrorMessage());
        bool fullResult = full->checkSyntax();
        std::string complete = fields(fullResult, full->getErrorMessage());
        bool repeatedResult = lexical->checkLexSyntax();
        std::string repeated = fields(repeatedResult, lexical->getErrorMessage());
        lexical->setExpressionString("1+1");
        bool afterResult = lexical->checkLexSyntax();
        std::string after = fields(afterResult, lexical->getErrorMessage());
        std::cout << first << '\t' << complete << '\t' << repeated << '\t' << after << '\n';
    }
}
