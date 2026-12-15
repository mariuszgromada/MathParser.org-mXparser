#include "org/mariuszgromada/math/mxparser/SyntaxChecker.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesFunctionsStd.hpp"

#include <fstream>
#include <iostream>
#include <string>

int main(int argc, char **argv) {
    using org::mariuszgromada::math::mxparser::UTF8toUTF16;
    using org::mariuszgromada::math::mxparser::syntaxchecker::SyntaxChecker;
    using Status = org::mariuszgromada::math::mxparser::syntaxchecker::SyntaxResult::Status;

    if (argc != 2) {
        std::cerr << "Usage: SyntaxCheckerTest path/to/SyntaxChecker.tsv\n";
        return 1;
    }

    std::ifstream cases(argv[1], std::ios::binary);
    std::string line;
    if (!std::getline(cases, line)
        || line != "input\tOK or start16,end16,encountered,expected (-1 absent; token kinds follow the grammar)") {
        std::cerr << "Missing or invalid SyntaxChecker case header in " << argv[1] << '\n';
        return 1;
    }

    SyntaxChecker checker;
    int checked = 0;
    while (std::getline(cases, line)) {
        const auto separator = line.find('\t');
        if (separator == std::string::npos) {
            std::cerr << "Missing tab in SyntaxChecker case at line " << checked + 2 << '\n';
            return 1;
        }
        const auto input = line.substr(0, separator);
        const auto expected = line.substr(separator + 1);
        const auto result = checker.validate(UTF8toUTF16(input));
        const auto expectedStatus = expected == "OK" ? Status::OK : Status::SYNTAX;
        if (result.status != expectedStatus) {
            std::cerr << "Unexpected SyntaxChecker status for \"" << input << "\" at line " << checked + 2 << '\n';
            return 1;
        }
        if (expectedStatus == Status::SYNTAX) {
            const auto actual = std::to_string(result.start16) + ',' + std::to_string(result.end16) + ','
                                + std::to_string(result.encountered) + ',' + std::to_string(result.expected.value_or(-1));
            if (actual != expected) {
                std::cerr << "SyntaxChecker case \"" << input << "\" expected " << expected
                          << ", got " << actual << '\n';
                return 1;
            }
        }
        ++checked;
    }
    if (!cases.eof() || checked == 0) {
        std::cerr << "Could not read SyntaxChecker cases from " << argv[1] << '\n';
        return 1;
    }
    std::cout << "SyntaxChecker: " << checked << " cases passed\n";
}
