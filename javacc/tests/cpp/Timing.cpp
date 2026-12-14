#include "SyntaxChecker.hpp"

#include <algorithm>
#include <array>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <stdexcept>

namespace {

using org::mariuszgromada::math::mxparser::syntaxchecker::SyntaxChecker;

volatile int sink;

std::wstring repeat(std::wstring_view part, int count) {
    std::wstring result;
    result.reserve(part.size() * count);
    for (int i = 0; i < count; i++) result.append(part);
    return result;
}

template<std::size_t N> int validate(SyntaxChecker &checker, const std::array<std::wstring, N> &texts, int count) {
    int accepted = 0;
    for (int i = 0; i < count; i++) {
        if (checker.validate(texts[i % N]).status == SyntaxChecker::Status::OK) accepted++;
    }
    return accepted;
}

template<std::size_t N> void measure(std::string_view label, SyntaxChecker &checker,
                                    const std::array<std::wstring, N> &texts, int count) {
    using Clock = std::chrono::steady_clock;
    for (int i = 0; i < 3; i++) {
        sink = validate(checker, texts, count);
        if (sink != count / 2) throw std::runtime_error("Unexpected validation count during warm-up");
    }
    std::array<double, 7> times;
    int accepted = 0;
    for (double &time : times) {
        const auto start = Clock::now();
        const int current = validate(checker, texts, count);
        time = std::chrono::duration<double, std::nano>(Clock::now() - start).count() / count;
        if (current != count / 2) throw std::runtime_error("Unexpected validation count during measurement");
        accepted += current;
    }
    std::sort(times.begin(), times.end());
    std::cout << "direct validate " << label << ' ' << std::fixed << std::setprecision(1) << times[3]
              << " ns/op [" << times.front() << ", " << times.back() << "], " << accepted << " accepted\n";
}

}

int main() {
    const std::array<std::wstring, 8> shortInputs{L"1+1", L"sin(x)", L"π+√2", L"f(2*x,3)", L"x+", L"2+3)", L"1++2", L"sin("};
    const std::array<std::wstring, 4> longInputs{repeat(L"1+", 200) + L"x", repeat(L"1+", 200),
        repeat(L"f(", 96) + L"x" + repeat(L")", 96), repeat(L"1+2√a√f(1,", 96) + L"x" + repeat(L")", 95)};
    SyntaxChecker checker;
    measure("short", checker, shortInputs, 80000);
    measure("long", checker, longInputs, 4000);
}
