/*
 * @(#)SyntaxChecker.hpp        6.2.1    2026-12-02
 *
 * MathParser.org-mXparser DUAL LICENSE AGREEMENT as of date 2024-05-19
 * The most up-to-date license is available at the below link:
 * - https://mathparser.org/mxparser-license
 *
 * AUTHOR: Copyright 2010 - 2026 Mariusz Gromada - All rights reserved
 * PUBLISHER: INFIMA - https://payhip.com/infima
 *
 * SOFTWARE means source code and/or binary form and/or documentation.
 * PRODUCT: MathParser.org-mXparser SOFTWARE
 * LICENSE: DUAL LICENSE AGREEMENT
 *
 * BY INSTALLING, COPYING, OR OTHERWISE USING THE PRODUCT, YOU AGREE TO BE
 * BOUND BY ALL OF THE TERMS AND CONDITIONS OF THE DUAL LICENSE AGREEMENT.
 *
 * The AUTHOR & PUBLISHER provide the PRODUCT under the DUAL LICENSE AGREEMENT
 * model designed to meet the needs of both non-commercial use and commercial
 * use.
 *
 * NON-COMMERCIAL USE means any use or activity where a fee is not charged
 * and the purpose is not the sale of a good or service, and the use or
 * activity is not intended to produce a profit. Examples of NON-COMMERCIAL USE
 * include:
 *
 * 1. Non-commercial open-source software.
 * 2. Non-commercial mobile applications.
 * 3. Non-commercial desktop software.
 * 4. Non-commercial web applications/solutions.
 * 5. Non-commercial use in research, scholarly and educational context.
 *
 * The above list is non-exhaustive and illustrative only.
 *
 * COMMERCIAL USE means any use or activity where a fee is charged or the
 * purpose is the sale of a good or service, or the use or activity is
 * intended to produce a profit. COMMERCIAL USE examples:
 *
 * 1. OEMs (Original Equipment Manufacturers).
 * 2. ISVs (Independent Software Vendors).
 * 3. VARs (Value Added Resellers).
 * 4. Other distributors that combine and distribute commercially licensed
 *    software.
 *
 * The above list is non-exhaustive and illustrative only.
 *
 * IN CASE YOU WANT TO USE THE PRODUCT COMMERCIALLY, YOU MUST PURCHASE THE
 * APPROPRIATE LICENSE FROM "INFIMA" ONLINE STORE, STORE ADDRESS:
 *
 * 1. https://mathparser.org/order-commercial-license
 * 2. https://payhip.com/infima
 *
 * NON-COMMERCIAL LICENSE
 *
 * Redistribution and use of the PRODUCT in source and/or binary forms,
 * with or without modification, are permitted provided that the following
 * conditions are met:
 *
 * 1. Redistributions of source code must retain the unmodified content of
 *    the entire MathParser.org-mXparser DUAL LICENSE AGREEMENT, including
 *    the definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE,
 *    the NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
 *    and the following DISCLAIMER.
 * 2. Redistributions in binary form must reproduce the entire content of
 *    MathParser.org-mXparser DUAL LICENSE AGREEMENT in the documentation
 *    and/or other materials provided with the distribution, including the
 *    definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE, the
 *    NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
 *    and the following DISCLAIMER.
 * 3. Any form of redistribution requires confirmation and signature of
 *    the NON-COMMERCIAL USE by successfully calling the method:
 *       License.iConfirmNonCommercialUse(...)
 *    The method call is used only internally for logging purposes, and
 *    there is no connection with other external services, and no data is
 *    sent or collected. The lack of a method call (or its successful call)
 *    does not affect the operation of the PRODUCT in any way. Please see
 *    the API documentation.
 *
 * COMMERCIAL LICENSE
 *
 *  1. Before purchasing a commercial license, the AUTHOR & PUBLISHER allow
 *     you to download, install, and use up to three copies of the PRODUCT to
 *     perform integration tests, confirm the quality of the PRODUCT, and
 *     its suitability. The testing period should be limited to fourteen
 *     days. Tests should be performed under the test environments conditions
 *     and not for profit generation.
 *  2. Provided that you purchased a license from "INFIMA" online store
 *     (store address: https://mathparser.org/order-commercial-license or
 *     https://payhip.com/infima), and you comply with all terms and
 *     conditions below, and you have acknowledged and understood the
 *     following DISCLAIMER, the AUTHOR & PUBLISHER grant you a nonexclusive
 *     license with the following rights:
 *  3. The license is granted only to you, the person or entity that made
 *     the purchase, identified and confirmed by the data provided during
 *     the purchase.
 *  4. If you purchased a license in the "ONE-TIME PURCHASE" model, the
 *     license is granted only for the PRODUCT version specified in the
 *     purchase. The upgrade policy gives you additional rights, described
 *     in the dedicated section below.
 *  5. If you purchased a license in the "SUBSCRIPTION" model, you may
 *     install and use any version of the PRODUCT during the subscription
 *     validity period.
 *  6. If you purchased a "SINGLE LICENSE" you may install and use the
 *     PRODUCT on/from one workstation that is located/accessible at/from
 *     any of your premises.
 *  7. Additional copies of the PRODUCT may be installed and used on/from
 *     more than one workstation, limited to the number of workstations
 *     purchased per order.
 *  8. If you purchased a "SITE LICENSE", the PRODUCT may be installed
 *     and used on/from all workstations located/accessible at/from any
 *     of your premises.
 *  9. You may incorporate the unmodified PRODUCT into your own products
 *     and software.
 * 10. If you purchased a license with the "SOURCE CODE" option, you may
 *     modify the PRODUCT's source code and incorporate the modified source
 *     code into your own products and/or software.
 * 11. Provided that the license validity period has not expired, you may
 *     distribute your product and/or software with the incorporated
 *     PRODUCT royalty-free.
 * 12. You may make copies of the PRODUCT for backup and archival purposes.
 * 13. Any form of redistribution requires confirmation and signature of
 *     the COMMERCIAL USE by successfully calling the method:
 *        License.iConfirmCommercialUse(...)
 *     The method call is used only internally for logging purposes, and
 *     there is no connection with other external services, and no data is
 *     sent or collected. The lack of a method call (or its successful call)
 *     does not affect the operation of the PRODUCT in any way. Please see
 *     the API documentation.
 * 14. The AUTHOR & PUBLISHER reserve all rights not expressly granted to
 *     you in this agreement.
 *
 * ADDITIONAL CLARIFICATION ON WORKSTATION
 *
 * A workstation is a device, a remote device, or a virtual device, used by
 * you, your employees, or other entities to whom you have commissioned
 * tasks. For example, the number of workstations may refer to the number
 * of software developers, engineers, architects, scientists, and other
 * professionals who use the PRODUCT on your behalf. The number of
 * workstations is not the number of copies of your end-product that you
 * distribute to your end-users.
 *
 * By purchasing the COMMERCIAL LICENSE, you only pay for the number of
 * workstations, while the number of copies/users of your final product
 * (delivered to your end-users) is not limited.
 *
 * Below are some examples to help you select the right license size:
 *
 * Example 1: Single Workstation License
 * Only one developer works on the development of your application. You do
 * not use separate environments for testing, meaning you design, create,
 * test, and compile your final application on one environment. In this
 * case, you need a license for a single workstation.
 *
 * Example 2: Up to 5 Workstations License
 * Two developers are working on the development of your application.
 * Additionally, one tester conducts tests in a separate environment.
 * You use three workstations in total, so you need a license for up to
 * five workstations.
 *
 * Example 3: Up to 20 Workstations License
 * Ten developers are working on the development of your application.
 * Additionally, five testers conduct tests in separate environments.
 * You use fifteen workstations in total, so you need a license for
 * up to twenty workstations.
 *
 * Example 4: Site License
 * Several dozen developers and testers work on the development of your
 * application using multiple environments. You have a large,
 * multi-disciplinary team involved in creating your solution. As your team
 * is growing and you want to avoid licensing limitations, the best choice
 * would be a site license.
 *
 * UPGRADE POLICY
 *
 * The PRODUCT is versioned according to the following convention:
 *
 *    [MAJOR].[MINOR].[PATCH]
 *
 * 1. COMMERCIAL LICENSE holders can install and use the updated version
 *    for bug fixes free of charge, i.e. if you have purchased a license
 *    for the [MAJOR].[MINOR] version (e.g., 5.0), you can freely install
 *    all releases specified in the [PATCH] version (e.g., 5.0.2).
 *    The license terms remain unchanged after the update.
 * 2. COMMERCIAL LICENSE holders for the [MAJOR].[MINOR] version (e.g., 5.0)
 *    can install and use the updated version [MAJOR].[MINOR + 1] free of
 *    charge, i.e., plus one release in the [MINOR] range (e.g., 5.1). The
 *    license terms remain unchanged after the update.
 * 3. COMMERCIAL LICENSE holders who wish to upgrade their version, but are
 *    not eligible for the free upgrade, can claim a discount when
 *    purchasing the upgrade. For this purpose, please contact us via e-mail.
 *
 * DISCLAIMER
 *
 * THIS PRODUCT IS PROVIDED BY THE AUTHOR & PUBLISHER "AS IS" AND ANY EXPRESS
 * OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
 * WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
 * DISCLAIMED. IN NO EVENT SHALL AUTHOR OR PUBLISHER OR CONTRIBUTORS BE
 * LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR
 * CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF
 * SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
 * INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN
 * CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE)
 * ARISING IN ANY WAY OUT OF THE USE OF THIS PRODUCT, EVEN IF ADVISED OF
 * THE POSSIBILITY OF SUCH DAMAGE.
 *
 * THE VIEWS AND CONCLUSIONS CONTAINED IN THE PRODUCT AND DOCUMENTATION ARE
 * THOSE OF THE AUTHORS AND SHOULD NOT BE INTERPRETED AS REPRESENTING
 * OFFICIAL POLICIES, EITHER EXPRESSED OR IMPLIED, OF THE AUTHOR OR PUBLISHER.
 *
 * CONTACT
 *
 * - e-mail: info@mathparser.org
 * - website: https://mathparser.org
 * - source code: https://github.com/mariuszgromada/MathParser.org-mXparser
 * - online store: https://mathparser.org/order-commercial-license
 * - online store: https://payhip.com/infima
 */

#ifndef ORG_MARIUSZGROMADA_MATH_MXPARSER_SYNTAXCHECKER_SYNTAXCHECKER_H
#define ORG_MARIUSZGROMADA_MATH_MXPARSER_SYNTAXCHECKER_SYNTAXCHECKER_H

#include <algorithm>
#include <array>
#include <cstddef>
#include <cstdint>
#include <limits>
#include <optional>
#include <string>
#include <string_view>
#include <vector>

namespace org::mariuszgromada::math::mxparser::syntaxchecker {

struct SyntaxResult {
    enum class Status { OK, LEXICAL, SYNTAX, DEPTH_LIMIT, NO_PROGRESS };
    Status status = Status::OK;
    std::size_t start16 = 0;
    std::size_t end16 = 0;
    int encountered = 0;
    std::optional<int> expected = std::nullopt;
    std::size_t offset16 = 0;
    char16_t unit = 0;
};

class SyntaxChecker {
// Generated by javacc-mxparser from a JavaCC grammar.
public:
    using Result = SyntaxResult;
    using Status = Result::Status;

    // Validates the complete string and reuses the working arrays on the next call.
    Result validate(const std::wstring &text) {
        InputReset clear{*this};
        reset(text);
        if (parseEntry() != MATCHED) return error;
        if (!peek(next)) return error;
        std::size_t index = (std::min)(next, tokens.size() - 1);
        return tokens[index].kind == 0 ? OK : syntax(index, 0);
    }

    static std::wstring_view tokenImage(int kind) {
        return TOKEN_IMAGE[kind];
    }

    static void utf16(std::wstring_view text, std::u16string &units) {
        units.clear();
        units.reserve(text.size());
        for (wchar_t character : text) {
            if constexpr (sizeof(wchar_t) == sizeof(char16_t)) {
                units.push_back(static_cast<char16_t>(character));
            } else {
                auto scalar = static_cast<std::uint32_t>(character);
                if (scalar <= 0xffff) {
                    units.push_back(static_cast<char16_t>(scalar));
                } else if (scalar <= 0x10ffff) {
                    scalar -= 0x10000;
                    units.push_back(static_cast<char16_t>(0xd800 + (scalar >> 10)));
                    units.push_back(static_cast<char16_t>(0xdc00 + (scalar & 0x3ff)));
                } else {
                    units.push_back(u'\ufffd');
                }
            }
        }
    }

private:
    friend struct ValidatorTestAccess;

    struct Token {
        int kind = 0;
        std::size_t start = 0;
        std::size_t end = 0;
    };

    struct InputReset {
        SyntaxChecker &checker;
        ~InputReset() {
            checker.data = {};
            checker.expanded.clear();
        }
    };

    inline static constexpr Result OK{};
    inline static constexpr Result DEPTH_LIMIT{Status::DEPTH_LIMIT};
    inline static constexpr Result NO_PROGRESS{Status::NO_PROGRESS};
    inline static constexpr int NONE = (std::numeric_limits<int>::max)();
    inline static constexpr int MAX_CALLS = 2400;
    inline static constexpr int MATCHED = 0;
    inline static constexpr int PREFIX_ACCEPTED = 1;
    inline static constexpr int MISS = 2;
    inline static constexpr int FAILED = 3;

    std::vector<int> active = std::vector<int>(ACCEPT.size());
    std::vector<int> nextStates = std::vector<int>(ACCEPT.size());
    std::vector<Token> tokens;
    std::wstring_view data;
    std::u16string expanded;
    std::size_t cursor = 0;
    std::size_t next = 0;
    Result error;
    Token current;

    void reset(std::wstring_view text) {
        data = text;
        if constexpr (sizeof(wchar_t) != sizeof(char16_t)) utf16(text, expanded);
        cursor = 0;
        tokens.clear();
        next = 0;
        error = OK;
    }

    std::size_t length() const {
        if constexpr (sizeof(wchar_t) == sizeof(char16_t)) return data.size();
        else return expanded.size();
    }

    char16_t unitAt(std::size_t i) const {
        if constexpr (sizeof(wchar_t) == sizeof(char16_t)) return static_cast<char16_t>(data[i]);
        else return expanded[i];
    }

    bool lex() {
        const std::size_t size = length();
        while (cursor < size) {
            std::size_t start = cursor;
            int kind = WILD;
            std::size_t end = WILD == NONE ? start : start + 1;
            char16_t unit = unitAt(start);
            std::size_t activeCount;
            if (unit < 128) {
                int begin = ASCII_OFFSETS[unit];
                activeCount = ASCII_OFFSETS[unit + 1] - begin;
                if constexpr (!ASCII_STATES.empty()) {
                    std::copy_n(ASCII_STATES.begin() + begin, activeCount, active.begin());
                }
            } else {
                activeCount = START.size();
                if constexpr (!START.empty()) std::copy(START.begin(), START.end(), active.begin());
            }
            for (std::size_t i = start; i < size && activeCount != 0; i++) {
                char16_t c = unitAt(i);
                std::size_t nextCount = 0;
                for (std::size_t n = 0; n < activeCount; n++) {
                    int state = active[n];
                    if (!inRange(state, c)) continue;
                    int candidate = ACCEPT[state];
                    if (candidate != NONE && (i + 1 > end || (i + 1 == end && candidate < kind))) {
                        end = i + 1;
                        kind = candidate;
                    }
                    for (int dest = NEXT_OFFSETS[state]; dest < NEXT_OFFSETS[state + 1]; dest++) {
                        int target = NEXT_STATES[dest];
                        if (!contains(nextStates.data(), nextCount, target)) nextStates[nextCount++] = target;
                    }
                }
                active.swap(nextStates);
                activeCount = nextCount;
            }
            if (kind == NONE) {
                error = Result{Status::LEXICAL, 0, 0, 0, std::nullopt, start, unit};
                return false;
            }
            if (end <= start) {
                error = NO_PROGRESS;
                return false;
            }
            cursor = end;
            if (!contains(SKIP.data(), SKIP.size(), kind)) {
                current = Token{kind, start, end};
                return true;
            }
        }
        current = Token{0, cursor, cursor};
        return true;
    }

    static bool contains(const int *array, std::size_t size, int value) {
        for (std::size_t i = 0; i < size; i++) if (array[i] == value) return true;
        return false;
    }

    static bool inRange(int state, char16_t unit) {
        for (int i = RANGE_OFFSETS[state]; i < RANGE_OFFSETS[state + 1]; i += 2) {
            if (RANGES[i] <= unit && unit <= RANGES[i + 1]) return true;
        }
        return false;
    }

    bool peek(std::size_t pos) {
        while (pos >= tokens.size()) {
            if (!tokens.empty() && tokens.back().kind == 0) return true;
            if (!lex()) return false;
            tokens.push_back(current);
        }
        return true;
    }

    int depthLimit() {
        error = DEPTH_LIMIT;
        return FAILED;
    }

    bool advanced(std::size_t pos) {
        if (next > pos && pos < tokens.size() && tokens[pos].kind != 0) return true;
        error = NO_PROGRESS;
        return false;
    }

    int matched(std::size_t position) {
        next = position;
        return MATCHED;
    }

    Result syntax(std::size_t index, std::optional<int> expected) const {
        const Token &token = tokens[index];
        return Result{Status::SYNTAX, token.start, token.end, token.kind, expected};
    }

    int mismatch(std::size_t pos) {
        if (peek(pos)) error = syntax((std::min)(pos, tokens.size() - 1), std::nullopt);
        return FAILED;
    }

    // A positive stop is the shared absolute boundary for one speculative scan.
    int terminal(std::size_t pos, std::size_t stop, int kind) {
        if (!peek(pos)) return FAILED;
        std::size_t index = (std::min)(pos, tokens.size() - 1);
        if (tokens[index].kind == kind) return pos + 1 == stop ? PREFIX_ACCEPTED : matched(pos + 1);
        if (stop != 0) return MISS;
        error = syntax(index, kind);
        return FAILED;
    }

    inline static constexpr std::array<std::wstring_view, 133> TOKEN_IMAGE = {
        L"<EOF>",
        L"\" \"",
        L"\"\\t\"",
        L"\"\\n\"",
        L"\"\\r\"",
        L"<WHITESPACE>",
        L"<LETTER>",
        L"<DIGIT>",
        L"\"1\"",
        L"<DIGIT_B2>",
        L"<DIGIT_B3>",
        L"<DIGIT_B4>",
        L"<DIGIT_B5>",
        L"<DIGIT_B6>",
        L"<DIGIT_B7>",
        L"<DIGIT_B8>",
        L"<DIGIT_B9>",
        L"<DIGIT_B10>",
        L"<DIGIT_B11>",
        L"<DIGIT_B12>",
        L"<DIGIT_B13>",
        L"<DIGIT_B14>",
        L"<DIGIT_B15>",
        L"<DIGIT_B16>",
        L"<DIGIT_B17>",
        L"<DIGIT_B18>",
        L"<DIGIT_B19>",
        L"<DIGIT_B20>",
        L"<DIGIT_B21>",
        L"<DIGIT_B22>",
        L"<DIGIT_B23>",
        L"<DIGIT_B24>",
        L"<DIGIT_B25>",
        L"<DIGIT_B26>",
        L"<DIGIT_B27>",
        L"<DIGIT_B28>",
        L"<DIGIT_B29>",
        L"<DIGIT_B30>",
        L"<DIGIT_B31>",
        L"<DIGIT_B32>",
        L"<DIGIT_B33>",
        L"<DIGIT_B34>",
        L"<DIGIT_B35>",
        L"<DIGIT_B36>",
        L"<LETTERS>",
        L"<INTEGER>",
        L"<DEC_FRACT>",
        L"<DEC_FRACT_OR_INT>",
        L"<DECIMAL>",
        L"<BASE1>",
        L"<BASE2>",
        L"<BASE3>",
        L"<BASE4>",
        L"<BASE5>",
        L"<BASE6>",
        L"<BASE7>",
        L"<BASE8>",
        L"<BASE9>",
        L"<BASE10>",
        L"<BASE11>",
        L"<BASE12>",
        L"<BASE13>",
        L"<BASE14>",
        L"<BASE15>",
        L"<BASE16>",
        L"<BASE17>",
        L"<BASE18>",
        L"<BASE19>",
        L"<BASE20>",
        L"<BASE21>",
        L"<BASE22>",
        L"<BASE23>",
        L"<BASE24>",
        L"<BASE25>",
        L"<BASE26>",
        L"<BASE27>",
        L"<BASE28>",
        L"<BASE29>",
        L"<BASE30>",
        L"<BASE31>",
        L"<BASE32>",
        L"<BASE33>",
        L"<BASE34>",
        L"<BASE35>",
        L"<BASE36>",
        L"<BINARY>",
        L"<OCTAL>",
        L"<HEXADECIMAL>",
        L"<FRACTION>",
        L"\"(\"",
        L"\")\"",
        L"\",\"",
        L"\";\"",
        L"\"+\"",
        L"\"-\"",
        L"<MULTIPLY>",
        L"<DIV>",
        L"\"^\"",
        L"\"^^\"",
        L"\"#\"",
        L"\"!\"",
        L"\"%\"",
        L"<EQ>",
        L"<NEQ>",
        L"\"<\"",
        L"<LEQ>",
        L"\">\"",
        L"<GEQ>",
        L"<OR>",
        L"<AND>",
        L"<NOT>",
        L"<UNICODE_ROOT>",
        L"\"@~\"",
        L"<IMP>",
        L"<CIMP>",
        L"<NIMP>",
        L"<CNIMP>",
        L"<NAND>",
        L"<EQV>",
        L"<NOR>",
        L"<BITWISE>",
        L"<XOR>",
        L"\"??\"",
        L"<IDENTIFIER>",
        L"<LEFT_OR_RIGHT_DER>",
        L"<UNICODE_NAME>",
        L"<OTHER_CHAR>",
        L"\"[%]\"",
        L"\"[%%]\"",
        L"\"[\"",
        L"\"]\"",
        L"<INVALID_TOKEN>",
        L"<UNEXPECTED_CHAR>",
    };
    inline static constexpr int WILD = 132;
    inline static constexpr std::array<int, 63> START = {
        0, 1, 2, 3, 4, 9, 12, 15, 18, 19, 20, 21,
        22, 23, 24, 26, 27, 28, 29, 30, 32, 34, 35, 36,
        37, 38, 39, 41, 42, 43, 45, 47, 48, 50, 52, 53,
        54, 55, 56, 57, 58, 59, 60, 63, 64, 66, 67, 71,
        72, 73, 74, 75, 82, 83, 219, 247, 252, 255, 264, 275,
        287, 292, 298,
    };
    inline static constexpr std::array<int, 4> SKIP = {
        1, 2, 3, 4,
    };
    inline static constexpr std::array<int, 129> ASCII_OFFSETS = {
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2,
        2, 2, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
        3, 3, 3, 3, 3, 3, 3, 3, 3, 4, 6, 6,
        8, 9, 10, 12, 13, 15, 16, 17, 18, 19, 21, 23,
        26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 38,
        40, 42, 44, 46, 48, 50, 51, 54, 55, 56, 57, 58,
        59, 61, 62, 63, 64, 65, 66, 67, 69, 70, 71, 72,
        73, 74, 75, 76, 77, 78, 79, 80, 82, 85, 86, 88,
        89, 90, 91, 94, 95, 97, 98, 99, 100, 102, 103, 104,
        105, 106, 107, 108, 110, 111, 112, 113, 114, 115, 116, 117,
        118, 119, 120, 121, 121, 123, 123, 125, 125,
    };
    inline static constexpr std::array<int, 125> ASCII_STATES = {
        1, 2, 3, 0, 28, 34, 27, 72, 72, 29, 48, 50,
        72, 18, 63, 19, 22, 247, 20, 252, 287, 4, 72, 23,
        52, 72, 298, 298, 298, 298, 298, 298, 298, 298, 298, 298,
        23, 72, 21, 72, 37, 255, 30, 32, 39, 41, 66, 72,
        72, 275, 67, 9, 67, 219, 67, 67, 67, 67, 67, 15,
        67, 67, 67, 67, 67, 67, 67, 12, 67, 67, 67, 67,
        67, 67, 67, 67, 67, 67, 67, 67, 73, 292, 23, 47,
        72, 74, 24, 26, 67, 72, 67, 9, 67, 83, 67, 67,
        75, 67, 67, 67, 15, 67, 67, 67, 67, 67, 67, 67,
        12, 67, 67, 67, 67, 67, 67, 67, 67, 67, 67, 67,
        67, 43, 45, 35, 264,
    };
    inline static constexpr std::array<int, 307> RANGE_OFFSETS = {
        0, 2, 4, 6, 8, 10, 12, 16, 20, 22, 26, 28,
        30, 34, 36, 38, 42, 44, 50, 52, 54, 56, 58, 66,
        74, 76, 78, 80, 82, 84, 86, 88, 90, 92, 94, 96,
        98, 100, 102, 106, 108, 110, 112, 116, 120, 122, 124, 126,
        128, 132, 134, 136, 138, 140, 142, 144, 146, 148, 150, 152,
        154, 156, 158, 160, 162, 164, 166, 168, 174, 176, 182, 188,
        214, 228, 230, 232, 234, 236, 238, 240, 242, 244, 246, 248,
        250, 252, 254, 256, 258, 260, 262, 264, 266, 268, 270, 272,
        274, 276, 278, 280, 282, 284, 286, 288, 290, 292, 294, 296,
        298, 300, 302, 304, 306, 308, 310, 312, 314, 316, 322, 324,
        326, 328, 334, 336, 338, 340, 346, 348, 350, 352, 358, 360,
        362, 364, 370, 372, 374, 376, 382, 384, 386, 388, 394, 396,
        398, 400, 406, 408, 410, 412, 418, 420, 422, 424, 430, 432,
        434, 436, 442, 444, 446, 448, 454, 456, 458, 460, 466, 468,
        470, 472, 478, 480, 482, 484, 490, 492, 494, 496, 502, 504,
        506, 508, 514, 516, 518, 520, 526, 528, 530, 532, 538, 540,
        542, 544, 550, 552, 554, 556, 562, 564, 566, 568, 574, 576,
        578, 580, 586, 588, 590, 592, 598, 600, 602, 604, 610, 612,
        614, 616, 622, 624, 626, 628, 630, 632, 634, 636, 638, 640,
        642, 644, 646, 648, 650, 652, 654, 656, 658, 660, 662, 664,
        666, 668, 670, 672, 674, 676, 678, 680, 682, 688, 690, 696,
        698, 700, 706, 712, 714, 716, 718, 720, 722, 724, 726, 728,
        730, 734, 738, 740, 742, 744, 746, 750, 752, 754, 756, 758,
        760, 762, 764, 766, 768, 770, 772, 774, 776, 778, 780, 782,
        784, 786, 788, 790, 792, 794, 796, 798, 800, 802, 804, 806,
        808, 810, 812, 814, 816, 818, 820,
    };
    inline static constexpr std::array<int, 820> RANGES = {
        32, 32, 9, 9, 10, 10, 13, 13, 46, 46, 48, 57,
        69, 69, 101, 101, 43, 43, 45, 45, 48, 57, 66, 66,
        98, 98, 46, 46, 48, 49, 79, 79, 111, 111, 46, 46,
        48, 55, 72, 72, 104, 104, 46, 46, 48, 57, 65, 70,
        97, 102, 40, 40, 41, 41, 44, 44, 59, 59, 42, 42,
        215, 215, 8729, 8729, 10761, 10761, 47, 47, 58, 58, 92, 92,
        247, 247, 94, 94, 94, 94, 94, 94, 35, 35, 33, 33,
        37, 37, 61, 61, 61, 61, 61, 61, 61, 61, 33, 33,
        126, 126, 8800, 8800, 60, 60, 8804, 8804, 8924, 8924, 62, 62,
        61, 61, 62, 62, 8805, 8805, 8925, 8925, 124, 124, 8744, 8744,
        124, 124, 124, 124, 47, 47, 92, 92, 38, 38, 8743, 8743,
        38, 38, 38, 38, 92, 92, 47, 47, 8730, 8732, 8658, 8658,
        8656, 8656, 8655, 8655, 8653, 8653, 8892, 8892, 8660, 8660, 8893, 8893,
        41, 41, 43, 43, 40, 40, 8891, 8891, 63, 63, 63, 63,
        65, 90, 95, 95, 97, 122, 48, 57, 65, 90, 95, 95,
        97, 122, 65, 90, 95, 95, 97, 122, 913, 929, 931, 937,
        945, 969, 8455, 8455, 8495, 8495, 8508, 8508, 8511, 8511, 8519, 8519,
        8706, 8706, 8710, 8711, 8719, 8719, 8721, 8721, 8747, 8747, 35, 36,
        39, 39, 46, 47, 58, 59, 63, 64, 92, 92, 96, 96,
        91, 91, 93, 93, 100, 100, 43, 43, 114, 114, 101, 101,
        45, 45, 114, 114, 101, 101, 8706, 8706, 98, 98, 49, 49,
        46, 46, 49, 49, 50, 50, 46, 46, 48, 49, 51, 51,
        46, 46, 48, 50, 52, 52, 46, 46, 48, 51, 53, 53,
        46, 46, 48, 52, 54, 54, 46, 46, 48, 53, 55, 55,
        46, 46, 48, 54, 56, 56, 46, 46, 48, 55, 57, 57,
        46, 46, 48, 56, 48, 48, 46, 46, 48, 57, 49, 49,
        49, 49, 46, 46, 48, 57, 65, 65, 97, 97, 49, 49,
        50, 50, 46, 46, 48, 57, 65, 66, 97, 98, 49, 49,
        51, 51, 46, 46, 48, 57, 65, 67, 97, 99, 49, 49,
        52, 52, 46, 46, 48, 57, 65, 68, 97, 100, 49, 49,
        53, 53, 46, 46, 48, 57, 65, 69, 97, 101, 49, 49,
        54, 54, 46, 46, 48, 57, 65, 70, 97, 102, 49, 49,
        55, 55, 46, 46, 48, 57, 65, 71, 97, 103, 49, 49,
        56, 56, 46, 46, 48, 57, 65, 72, 97, 104, 49, 49,
        57, 57, 46, 46, 48, 57, 65, 73, 97, 105, 49, 49,
        48, 48, 46, 46, 48, 57, 65, 74, 97, 106, 50, 50,
        49, 49, 46, 46, 48, 57, 65, 75, 97, 107, 50, 50,
        50, 50, 46, 46, 48, 57, 65, 76, 97, 108, 50, 50,
        51, 51, 46, 46, 48, 57, 65, 77, 97, 109, 50, 50,
        52, 52, 46, 46, 48, 57, 65, 78, 97, 110, 50, 50,
        53, 53, 46, 46, 48, 57, 65, 79, 97, 111, 50, 50,
        54, 54, 46, 46, 48, 57, 65, 80, 97, 112, 50, 50,
        55, 55, 46, 46, 48, 57, 65, 81, 97, 113, 50, 50,
        56, 56, 46, 46, 48, 57, 65, 82, 97, 114, 50, 50,
        57, 57, 46, 46, 48, 57, 65, 83, 97, 115, 50, 50,
        48, 48, 46, 46, 48, 57, 65, 84, 97, 116, 51, 51,
        49, 49, 46, 46, 48, 57, 65, 85, 97, 117, 51, 51,
        50, 50, 46, 46, 48, 57, 65, 86, 97, 118, 51, 51,
        51, 51, 46, 46, 48, 57, 65, 87, 97, 119, 51, 51,
        52, 52, 46, 46, 48, 57, 65, 88, 97, 120, 51, 51,
        53, 53, 46, 46, 48, 57, 65, 89, 97, 121, 51, 51,
        54, 54, 46, 46, 48, 57, 65, 90, 97, 122, 51, 51,
        66, 66, 49, 49, 49, 49, 49, 49, 49, 49, 49, 49,
        49, 49, 49, 49, 49, 49, 49, 49, 49, 49, 50, 50,
        50, 50, 50, 50, 50, 50, 50, 50, 50, 50, 50, 50,
        50, 50, 50, 50, 50, 50, 51, 51, 51, 51, 51, 51,
        51, 51, 51, 51, 51, 51, 51, 51, 43, 43, 9, 10,
        13, 13, 32, 32, 43, 43, 9, 10, 13, 13, 32, 32,
        45, 45, 45, 45, 9, 10, 13, 13, 32, 32, 9, 10,
        13, 13, 32, 32, 60, 60, 62, 62, 61, 61, 45, 45,
        45, 45, 45, 45, 47, 47, 62, 62, 45, 45, 126, 126,
        172, 172, 38, 38, 8743, 8743, 38, 38, 38, 38, 92, 92,
        47, 47, 124, 124, 8744, 8744, 124, 124, 124, 124, 47, 47,
        92, 92, 64, 64, 126, 126, 38, 38, 126, 126, 94, 94,
        126, 126, 124, 124, 126, 126, 60, 60, 60, 60, 62, 62,
        62, 62, 45, 45, 62, 62, 45, 45, 62, 62, 47, 47,
        91, 91, 93, 93, 37, 37, 93, 93, 37, 37, 37, 37,
        48, 57, 48, 57, 48, 57, 48, 57, 95, 95, 48, 57,
        95, 95, 48, 57,
    };
    inline static constexpr std::array<int, 307> NEXT_OFFSETS = {
        0, 0, 0, 0, 0, 1, 3, 5, 6, 7, 8, 9,
        10, 11, 12, 13, 14, 15, 16, 16, 16, 16, 16, 16,
        16, 16, 16, 17, 17, 17, 17, 17, 17, 18, 18, 19,
        20, 20, 20, 20, 20, 20, 21, 21, 21, 21, 22, 22,
        23, 23, 23, 24, 24, 25, 25, 25, 25, 25, 25, 25,
        25, 25, 25, 26, 27, 27, 27, 28, 30, 32, 34, 37,
        37, 37, 37, 37, 39, 39, 40, 41, 41, 42, 43, 45,
        81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 91, 92,
        93, 94, 95, 96, 97, 98, 99, 100, 101, 102, 103, 104,
        105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116,
        117, 118, 119, 120, 121, 122, 123, 124, 125, 126, 127, 128,
        129, 130, 131, 132, 133, 134, 135, 136, 137, 138, 139, 140,
        141, 142, 143, 144, 145, 146, 147, 148, 149, 150, 151, 152,
        153, 154, 155, 156, 157, 158, 159, 160, 161, 162, 163, 164,
        165, 166, 167, 168, 169, 170, 171, 172, 173, 174, 175, 176,
        177, 178, 179, 180, 181, 182, 183, 184, 185, 186, 187, 188,
        189, 190, 191, 192, 193, 194, 195, 196, 197, 198, 199, 200,
        201, 202, 203, 204, 205, 206, 207, 208, 209, 210, 211, 212,
        213, 214, 215, 216, 252, 253, 254, 255, 256, 257, 258, 259,
        260, 261, 262, 263, 264, 265, 266, 267, 268, 269, 270, 271,
        272, 273, 274, 275, 276, 277, 278, 279, 283, 285, 285, 287,
        287, 291, 293, 295, 300, 300, 300, 300, 301, 301, 302, 302,
        303, 309, 309, 309, 310, 310, 311, 311, 311, 312, 312, 313,
        322, 322, 322, 323, 323, 324, 324, 325, 325, 326, 326, 327,
        329, 329, 330, 330, 331, 333, 333, 334, 334, 335, 336, 344,
        346, 348, 350, 351, 353, 354, 355,
    };
    inline static constexpr std::array<int, 355> NEXT_STATES = {
        5, 5, 6, 7, 8, 8, 8, 10, 11, 11, 13, 14,
        14, 16, 17, 17, 25, 31, 33, 33, 40, 44, 46, 49,
        51, 61, 62, 65, 68, 70, 68, 69, 68, 69, 68, 69,
        70, 78, 81, 76, 77, 79, 80, 76, 79, 84, 87, 90,
        93, 96, 99, 102, 105, 108, 114, 118, 122, 126, 130, 134,
        138, 142, 146, 150, 154, 158, 162, 166, 170, 174, 178, 182,
        186, 190, 194, 198, 202, 206, 210, 214, 218, 85, 86, 86,
        88, 89, 89, 91, 92, 92, 94, 95, 95, 97, 98, 98,
        100, 101, 101, 103, 104, 104, 106, 107, 107, 109, 110, 110,
        112, 113, 113, 111, 116, 117, 117, 115, 120, 121, 121, 119,
        124, 125, 125, 123, 128, 129, 129, 127, 132, 133, 133, 131,
        136, 137, 137, 135, 140, 141, 141, 139, 144, 145, 145, 143,
        148, 149, 149, 147, 152, 153, 153, 151, 156, 157, 157, 155,
        160, 161, 161, 159, 164, 165, 165, 163, 168, 169, 169, 167,
        172, 173, 173, 171, 176, 177, 177, 175, 180, 181, 181, 179,
        184, 185, 185, 183, 188, 189, 189, 187, 192, 193, 193, 191,
        196, 197, 197, 195, 200, 201, 201, 199, 204, 205, 205, 203,
        208, 209, 209, 207, 212, 213, 213, 211, 216, 217, 217, 215,
        84, 87, 90, 93, 96, 99, 102, 105, 108, 220, 221, 222,
        223, 224, 225, 226, 227, 228, 229, 230, 231, 232, 233, 234,
        235, 236, 237, 238, 239, 240, 241, 242, 243, 244, 245, 246,
        111, 115, 119, 123, 127, 131, 135, 139, 143, 147, 151, 155,
        159, 163, 167, 171, 175, 179, 183, 187, 191, 195, 199, 203,
        207, 211, 215, 248, 249, 250, 251, 248, 249, 250, 251, 249,
        251, 253, 254, 251, 253, 249, 254, 256, 257, 259, 261, 263,
        258, 260, 262, 265, 267, 269, 270, 272, 274, 266, 268, 271,
        273, 276, 277, 278, 279, 280, 281, 282, 284, 286, 277, 279,
        281, 283, 285, 289, 291, 288, 290, 294, 297, 293, 295, 296,
        4, 6, 299, 300, 301, 302, 303, 304, 4, 299, 6, 300,
        301, 302, 303, 303, 304, 305, 305,
    };
    inline static constexpr std::array<int, 306> ACCEPT = {
        1, 2, 3, 4, 2147483647, 48, 2147483647, 2147483647, 48, 2147483647, 2147483647, 85,
        2147483647, 2147483647, 86, 2147483647, 2147483647, 87, 89, 90, 91, 92, 95, 96,
        97, 98, 2147483647, 99, 100, 101, 102, 102, 2147483647, 103, 2147483647, 2147483647,
        103, 104, 105, 106, 107, 2147483647, 107, 108, 108, 2147483647, 108, 2147483647,
        109, 109, 2147483647, 109, 2147483647, 111, 113, 114, 115, 116, 117, 118,
        119, 121, 2147483647, 2147483647, 121, 122, 2147483647, 123, 123, 123, 123, 125,
        126, 129, 130, 2147483647, 124, 2147483647, 2147483647, 124, 2147483647, 2147483647, 2147483647, 2147483647,
        2147483647, 49, 49, 2147483647, 2147483647, 50, 2147483647, 2147483647, 51, 2147483647, 2147483647, 52,
        2147483647, 2147483647, 53, 2147483647, 2147483647, 54, 2147483647, 2147483647, 55, 2147483647, 2147483647, 56,
        2147483647, 2147483647, 57, 2147483647, 2147483647, 58, 2147483647, 2147483647, 2147483647, 59, 2147483647, 2147483647,
        2147483647, 60, 2147483647, 2147483647, 2147483647, 61, 2147483647, 2147483647, 2147483647, 62, 2147483647, 2147483647,
        2147483647, 63, 2147483647, 2147483647, 2147483647, 64, 2147483647, 2147483647, 2147483647, 65, 2147483647, 2147483647,
        2147483647, 66, 2147483647, 2147483647, 2147483647, 67, 2147483647, 2147483647, 2147483647, 68, 2147483647, 2147483647,
        2147483647, 69, 2147483647, 2147483647, 2147483647, 70, 2147483647, 2147483647, 2147483647, 71, 2147483647, 2147483647,
        2147483647, 72, 2147483647, 2147483647, 2147483647, 73, 2147483647, 2147483647, 2147483647, 74, 2147483647, 2147483647,
        2147483647, 75, 2147483647, 2147483647, 2147483647, 76, 2147483647, 2147483647, 2147483647, 77, 2147483647, 2147483647,
        2147483647, 78, 2147483647, 2147483647, 2147483647, 79, 2147483647, 2147483647, 2147483647, 80, 2147483647, 2147483647,
        2147483647, 81, 2147483647, 2147483647, 2147483647, 82, 2147483647, 2147483647, 2147483647, 83, 2147483647, 2147483647,
        2147483647, 84, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647,
        2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647,
        2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 2147483647, 93, 2147483647, 131, 2147483647, 131,
        94, 2147483647, 2147483647, 2147483647, 103, 105, 114, 2147483647, 116, 2147483647, 118, 2147483647,
        110, 117, 117, 2147483647, 117, 2147483647, 119, 119, 2147483647, 119, 2147483647, 2147483647,
        112, 120, 2147483647, 120, 2147483647, 120, 2147483647, 120, 2147483647, 120, 2147483647, 2147483647,
        113, 2147483647, 115, 2147483647, 2147483647, 127, 2147483647, 128, 2147483647, 2147483647, 48, 2147483647,
        48, 2147483647, 2147483647, 2147483647, 2147483647, 88,
    };

    inline static constexpr int K = 2;

    int parseEntry() {
        return rule_start_0(0, 0, 0);
    }

    int rule_start_0(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (stop == 0) {
            int result = expansion_18(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_18(pos, 0, depth);
        } else {
            int result = expansion_18(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_19(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_19(pos, 0, depth);
        } else {
            int result = expansion_19(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int rule_expression_1(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        return rule_binaryExpression_2(pos, stop, depth);
    }

    int rule_binaryExpression_2(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        {
            int result = rule_unaryRigthExpression_3(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_20(pos, stop, depth);
    }

    int rule_unaryRigthExpression_3(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        {
            int result = rule_unaryLeftExpression_4(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_21(pos, stop, depth);
    }

    int rule_unaryLeftExpression_4(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        {
            int result = expansion_22(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return rule_itemExpression_8(pos, stop, depth);
    }

    int rule_binaryOperator_5(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (!peek(pos)) return FAILED;
        switch (tokens[(std::min)(pos, tokens.size() - 1)].kind) {
            case 93:
            case 94:
            case 95:
            case 96:
            case 99:
            case 97:
            case 98:
            case 102:
            case 103:
            case 106:
            case 107:
            case 104:
            case 105:
            case 108:
            case 109:
            case 119:
            case 117:
            case 121:
            case 113:
            case 114:
            case 115:
            case 116:
            case 118:
            case 120:
            case 122:
                return pos + 1 == stop ? PREFIX_ACCEPTED : matched(pos + 1);
            default:
                return stop != 0 ? MISS : mismatch(pos);
        }
    }

    int rule_unaryRigthOperator_6(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (!peek(pos)) return FAILED;
        switch (tokens[(std::min)(pos, tokens.size() - 1)].kind) {
            case 100:
            case 101:
                return pos + 1 == stop ? PREFIX_ACCEPTED : matched(pos + 1);
            default:
                return stop != 0 ? MISS : mismatch(pos);
        }
    }

    int rule_unaryLeftOperator_7(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (stop == 0) {
            int result = expansion_23(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_23(pos, 0, depth);
        } else {
            int result = expansion_23(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_24(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_24(pos, 0, depth);
        } else {
            int result = expansion_24(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_25(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_25(pos, 0, depth);
        } else {
            int result = expansion_25(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int rule_itemExpression_8(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        {
            int result = expansion_26(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_27(pos, stop, depth);
    }

    int rule_bracketedExpressionOptionalImpliedMultiplication_9(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        {
            int result = rule_bracketedExpression_10(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_28(pos, stop, depth);
    }

    int rule_bracketedExpression_10(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        {
            int result = expansion_29(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        {
            int result = rule_expression_1(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_30(pos, stop, depth);
    }

    int rule_itemOrFunctionOptionalImpliedMultiplication_11(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (stop == 0) {
            int result = expansion_31(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_31(pos, 0, depth);
        } else {
            int result = expansion_31(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_32(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_32(pos, 0, depth);
        } else {
            int result = expansion_32(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int rule_itemOrFunctionImpliedMultiplication_12(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (stop == 0) {
            int result = expansion_33(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_33(pos, 0, depth);
        } else {
            int result = expansion_33(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = rule_otherBaseNumber_14(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_otherBaseNumber_14(pos, 0, depth);
        } else {
            int result = rule_otherBaseNumber_14(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int rule_itemOrFunction_13(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (stop == 0) {
            int result = rule_unitOrSpecialConstant_16(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_unitOrSpecialConstant_16(pos, 0, depth);
        } else {
            int result = rule_unitOrSpecialConstant_16(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_34(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_34(pos, 0, depth);
        } else {
            int result = expansion_34(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int rule_otherBaseNumber_14(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (!peek(pos)) return FAILED;
        switch (tokens[(std::min)(pos, tokens.size() - 1)].kind) {
            case 87:
            case 86:
            case 85:
            case 49:
            case 50:
            case 51:
            case 52:
            case 53:
            case 54:
            case 55:
            case 56:
            case 57:
            case 58:
            case 59:
            case 60:
            case 61:
            case 62:
            case 63:
            case 64:
            case 65:
            case 66:
            case 67:
            case 68:
            case 69:
            case 70:
            case 71:
            case 72:
            case 73:
            case 74:
            case 75:
            case 76:
            case 77:
            case 78:
            case 79:
            case 80:
            case 81:
            case 82:
            case 83:
            case 84:
            case 88:
                return pos + 1 == stop ? PREFIX_ACCEPTED : matched(pos + 1);
            default:
                return stop != 0 ? MISS : mismatch(pos);
        }
    }

    int rule_itemName_15(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (!peek(pos)) return FAILED;
        switch (tokens[(std::min)(pos, tokens.size() - 1)].kind) {
            case 123:
            case 124:
            case 125:
                return pos + 1 == stop ? PREFIX_ACCEPTED : matched(pos + 1);
            default:
                return stop != 0 ? MISS : mismatch(pos);
        }
    }

    int rule_unitOrSpecialConstant_16(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        if (stop == 0) {
            int result = expansion_35(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_35(pos, 0, depth);
        } else {
            int result = expansion_35(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_36(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_36(pos, 0, depth);
        } else {
            int result = expansion_36(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_37(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_37(pos, 0, depth);
        } else {
            int result = expansion_37(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int rule_argumentList_17(std::size_t pos, std::size_t stop, int depth) {
        if (depth >= MAX_CALLS) return depthLimit();
        depth++;
        {
            int result = expansion_38(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        {
            int result = rule_expression_1(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        {
            int result = expansion_39(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_40(pos, stop, depth);
    }

    int expansion_18(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = rule_expression_1(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_41(pos, stop, depth);
    }

    int expansion_19(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 0);
    }

    int expansion_20(std::size_t pos, std::size_t stop, int depth) {
        bool required = false;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_42(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_42(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_21(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_unaryRigthOperator_6(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = rule_unaryRigthOperator_6(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_22(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_unaryLeftOperator_7(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = rule_unaryLeftOperator_7(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_23(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 110);
    }

    int expansion_24(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 112);
    }

    int expansion_25(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_43(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_43(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_26(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_44(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = expansion_44(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_27(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_45(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_45(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_28(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_46(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = expansion_46(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_29(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 89);
    }

    int expansion_30(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 90);
    }

    int expansion_31(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_47(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        {
            int result = expansion_48(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_49(pos, stop, depth);
    }

    int expansion_32(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = rule_itemOrFunctionImpliedMultiplication_12(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_50(pos, stop, depth);
    }

    int expansion_33(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = rule_itemOrFunction_13(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_51(pos, stop, depth);
    }

    int expansion_34(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = rule_itemName_15(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_52(pos, stop, depth);
    }

    int expansion_35(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 127);
    }

    int expansion_36(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 128);
    }

    int expansion_37(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_53(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        {
            int result = expansion_54(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_55(pos, stop, depth);
    }

    int expansion_38(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 89);
    }

    int expansion_39(std::size_t pos, std::size_t stop, int depth) {
        bool required = false;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_56(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_56(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_40(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 90);
    }

    int expansion_41(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 0);
    }

    int expansion_42(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = rule_binaryOperator_5(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return rule_unaryRigthExpression_3(pos, stop, depth);
    }

    int expansion_43(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 111);
    }

    int expansion_44(std::size_t pos, std::size_t stop, int depth) {
        if (!peek(pos)) return FAILED;
        switch (tokens[(std::min)(pos, tokens.size() - 1)].kind) {
            case 93:
            case 94:
                return pos + 1 == stop ? PREFIX_ACCEPTED : matched(pos + 1);
            default:
                return stop != 0 ? MISS : mismatch(pos);
        }
    }

    int expansion_45(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_57(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_57(pos, 0, depth);
        } else {
            int result = expansion_57(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_58(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_58(pos, 0, depth);
        } else {
            int result = expansion_58(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_46(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_bracketedExpression_10(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_bracketedExpression_10(pos, 0, depth);
        } else {
            int result = rule_bracketedExpression_10(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_59(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_59(pos, 0, depth);
        } else {
            int result = expansion_59(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_47(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 48);
    }

    int expansion_48(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_60(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = expansion_60(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_49(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_61(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = expansion_61(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_50(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_62(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = expansion_62(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_51(std::size_t pos, std::size_t stop, int depth) {
        bool required = false;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_63(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_63(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_52(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_argumentList_17(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = rule_argumentList_17(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_53(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 129);
    }

    int expansion_54(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_64(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_64(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_55(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 130);
    }

    int expansion_56(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_65(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return rule_expression_1(pos, stop, depth);
    }

    int expansion_57(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = rule_itemOrFunctionOptionalImpliedMultiplication_11(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        {
            int result = expansion_66(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_67(pos, stop, depth);
    }

    int expansion_58(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = rule_bracketedExpressionOptionalImpliedMultiplication_9(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_68(pos, stop, depth);
    }

    int expansion_59(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_69(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return rule_bracketedExpression_10(pos, stop, depth);
    }

    int expansion_60(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_itemOrFunctionImpliedMultiplication_12(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_itemOrFunctionImpliedMultiplication_12(pos, 0, depth);
        } else {
            int result = rule_itemOrFunctionImpliedMultiplication_12(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_70(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_70(pos, 0, depth);
        } else {
            int result = expansion_70(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_61(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_71(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_71(pos, 0, depth);
        } else {
            int result = expansion_71(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_72(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_72(pos, 0, depth);
        } else {
            int result = expansion_72(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_62(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_73(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_73(pos, 0, depth);
        } else {
            int result = expansion_73(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_74(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_74(pos, 0, depth);
        } else {
            int result = expansion_74(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_63(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_itemOrFunction_13(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_itemOrFunction_13(pos, 0, depth);
        } else {
            int result = rule_itemOrFunction_13(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_75(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_75(pos, 0, depth);
        } else {
            int result = expansion_75(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_64(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_76(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_77(pos, stop, depth);
    }

    int expansion_65(std::size_t pos, std::size_t stop, int depth) {
        if (!peek(pos)) return FAILED;
        switch (tokens[(std::min)(pos, tokens.size() - 1)].kind) {
            case 91:
            case 92:
                return pos + 1 == stop ? PREFIX_ACCEPTED : matched(pos + 1);
            default:
                return stop != 0 ? MISS : mismatch(pos);
        }
    }

    int expansion_66(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_78(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = expansion_78(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_67(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_79(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = expansion_79(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_68(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = expansion_80(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == MISS) return matched(pos);
            if (result == FAILED) return FAILED;
        }
        int result = expansion_80(pos, stop, depth);
        return result == MISS ? matched(pos) : result;
    }

    int expansion_69(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_81(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_81(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_70(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_82(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_83(pos, stop, depth);
    }

    int expansion_71(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 48);
    }

    int expansion_72(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_84(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_85(pos, stop, depth);
    }

    int expansion_73(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 48);
    }

    int expansion_74(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_86(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_87(pos, stop, depth);
    }

    int expansion_75(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_88(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return expansion_89(pos, stop, depth);
    }

    int expansion_76(std::size_t pos, std::size_t stop, int depth) {
        if (!peek(pos)) return FAILED;
        switch (tokens[(std::min)(pos, tokens.size() - 1)].kind) {
            case 126:
            case 123:
            case 125:
                return pos + 1 == stop ? PREFIX_ACCEPTED : matched(pos + 1);
            default:
                return stop != 0 ? MISS : mismatch(pos);
        }
    }

    int expansion_77(std::size_t pos, std::size_t stop, int depth) {
        bool required = false;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_90(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_90(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_78(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_bracketedExpressionOptionalImpliedMultiplication_9(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_bracketedExpressionOptionalImpliedMultiplication_9(pos, 0, depth);
        } else {
            int result = rule_bracketedExpressionOptionalImpliedMultiplication_9(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_91(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_91(pos, 0, depth);
        } else {
            int result = expansion_91(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_79(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_itemOrFunctionOptionalImpliedMultiplication_11(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_itemOrFunctionOptionalImpliedMultiplication_11(pos, 0, depth);
        } else {
            int result = rule_itemOrFunctionOptionalImpliedMultiplication_11(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_92(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_92(pos, 0, depth);
        } else {
            int result = expansion_92(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_80(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_itemOrFunctionOptionalImpliedMultiplication_11(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_itemOrFunctionOptionalImpliedMultiplication_11(pos, 0, depth);
        } else {
            int result = rule_itemOrFunctionOptionalImpliedMultiplication_11(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_93(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_93(pos, 0, depth);
        } else {
            int result = expansion_93(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_81(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 111);
    }

    int expansion_82(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_94(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_94(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_83(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_itemOrFunctionImpliedMultiplication_12(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_itemOrFunctionImpliedMultiplication_12(pos, 0, depth);
        } else {
            int result = rule_itemOrFunctionImpliedMultiplication_12(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_95(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_95(pos, 0, depth);
        } else {
            int result = expansion_95(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_84(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_96(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_96(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_85(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 48);
    }

    int expansion_86(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_97(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_97(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_87(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 48);
    }

    int expansion_88(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_98(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_98(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_89(std::size_t pos, std::size_t stop, int depth) {
        if (stop == 0) {
            int result = rule_itemOrFunction_13(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_itemOrFunction_13(pos, 0, depth);
        } else {
            int result = rule_itemOrFunction_13(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = expansion_99(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return expansion_99(pos, 0, depth);
        } else {
            int result = expansion_99(pos, stop, depth);
            if (result != MISS) return result;
        }
        if (stop == 0) {
            int result = rule_otherBaseNumber_14(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
            if (result == FAILED) return FAILED;
            if (result != MISS) return rule_otherBaseNumber_14(pos, 0, depth);
        } else {
            int result = rule_otherBaseNumber_14(pos, stop, depth);
            if (result != MISS) return result;
        }
        return stop != 0 ? MISS : mismatch(pos);
    }

    int expansion_90(std::size_t pos, std::size_t stop, int depth) {
        if (!peek(pos)) return FAILED;
        switch (tokens[(std::min)(pos, tokens.size() - 1)].kind) {
            case 110:
            case 99:
            case 97:
            case 109:
            case 95:
            case 96:
            case 89:
            case 90:
            case 94:
            case 93:
            case 91:
            case 108:
            case 106:
            case 104:
            case 48:
                return pos + 1 == stop ? PREFIX_ACCEPTED : matched(pos + 1);
            default:
                return stop != 0 ? MISS : mismatch(pos);
        }
    }

    int expansion_91(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_100(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return rule_bracketedExpressionOptionalImpliedMultiplication_9(pos, stop, depth);
    }

    int expansion_92(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_101(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return rule_itemOrFunctionOptionalImpliedMultiplication_11(pos, stop, depth);
    }

    int expansion_93(std::size_t pos, std::size_t stop, int depth) {
        {
            int result = expansion_102(pos, stop, depth);
            if (result != MATCHED) return result;
            pos = next;
        }
        return rule_itemOrFunctionOptionalImpliedMultiplication_11(pos, stop, depth);
    }

    int expansion_94(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 111);
    }

    int expansion_95(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 48);
    }

    int expansion_96(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 111);
    }

    int expansion_97(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 111);
    }

    int expansion_98(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 111);
    }

    int expansion_99(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 48);
    }

    int expansion_100(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_103(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_103(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_101(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_104(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_104(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_102(std::size_t pos, std::size_t stop, int depth) {
        bool required = true;
        while (true) {
            if (stop == 0 && !required) {
                int result = expansion_105(pos, pos > (std::numeric_limits<std::size_t>::max)() - K ? (std::numeric_limits<std::size_t>::max)() : pos + K, depth);
                if (result == MISS) return matched(pos);
                if (result == FAILED) return FAILED;
            }
            int result = expansion_105(pos, stop, depth);
            if (result == MISS) return required ? MISS : matched(pos);
            if (result != MATCHED) return result;
            if (!advanced(pos)) return FAILED;
            pos = next;
            required = false;
        }
    }

    int expansion_103(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 111);
    }

    int expansion_104(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 111);
    }

    int expansion_105(std::size_t pos, std::size_t stop, int depth) {
        return terminal(pos, stop, 111);
    }
};

}

#endif
