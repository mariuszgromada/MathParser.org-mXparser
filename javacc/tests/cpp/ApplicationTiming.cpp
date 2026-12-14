#include "org/mariuszgromada/math/mxparser.hpp"

#include <algorithm>
#include <array>
#include <chrono>
#include <cmath>
#include <cstdint>
#include <cstring>
#include <iomanip>
#include <iostream>
#include <stdexcept>
#include <string_view>

namespace mx = org::mariuszgromada::math::mxparser;

namespace {

const std::array<mx::String, 8> shortInputs{L"1+1", L"sin(x)", L"π+√2", L"f(2*x,3)", L"x+", L"2+3)", L"1++2", L"sin("};
const std::array<mx::String, 4> numericInputs{L"x+1", L"sin(x)", L"π+√2+x", L"(x+2)*3"};
volatile std::uint64_t sink;

mx::String repeat(std::wstring_view part, int count) {
    mx::String result;
    result.reserve(part.size() * count);
    for (int i = 0; i < count; i++) result.append(part);
    return result;
}

template<std::size_t N> std::uint64_t validate(const std::array<mx::String, N> &inputs, int count, bool fresh) {
    auto expression = mx::new_Expression(inputs[0]);
    expression->disableAttemptToFixExpStrMode();
    std::uint64_t accepted = 0;
    for (int i = 0; i < count; i++) {
        const auto &text = inputs[i % N];
        if (fresh) {
            expression = mx::new_Expression(text);
            expression->disableAttemptToFixExpStrMode();
        } else {
            expression->setExpressionString(text);
        }
        if (expression->checkLexSyntax()) accepted++;
    }
    return accepted;
}

std::uint64_t calculate(int count, bool fresh) {
    auto argument = mx::new_Argument("x", 0);
    std::array<mx::ExpressionPtr, numericInputs.size()> expressions;
    for (std::size_t i = 0; i < expressions.size(); i++) expressions[i] = mx::new_Expression(numericInputs[i], argument);
    double sum = 0;
    for (int i = 0; i < count; i++) {
        std::size_t index = i % expressions.size();
        argument->setArgumentValue(i % 41);
        auto expression = fresh ? mx::new_Expression(numericInputs[index], argument) : expressions[index];
        const double result = expression->calculate();
        if (std::isnan(result)) throw std::runtime_error("Numeric benchmark expression failed");
        sum += result;
    }
    std::uint64_t bits;
    std::memcpy(&bits, &sum, sizeof(bits));
    return bits;
}

template<class Operation> void measure(std::string_view name, int count, Operation operation) {
    using Clock = std::chrono::steady_clock;
    const auto expected = operation();
    for (int i = 0; i < 3; i++) sink = operation();
    std::array<double, 7> times;
    for (double &time : times) {
        const auto start = Clock::now();
        auto result = operation();
        time = std::chrono::duration<double, std::nano>(Clock::now() - start).count() / count;
        if (result != expected) throw std::runtime_error("Unstable result");
    }
    std::sort(times.begin(), times.end());
    std::cout << name << ' ' << std::fixed << std::setprecision(1) << times[3] << " ns/op ["
              << times.front() << ", " << times.back() << "], result " << expected << '\n';
}

}

int main(int argc, char **argv) {
    const std::array<mx::String, 4> longInputs{repeat(L"1+", 200) + L"x", repeat(L"1+", 200),
        repeat(L"f(", 96) + L"x" + repeat(L")", 96), repeat(L"1+2√a√f(1,", 96) + L"x" + repeat(L")", 95)};
    if (argc == 2 && std::string_view(argv[1]) == "--long-cases") {
        const std::array<const char *, 4> labels{"long flat valid", "long flat invalid", "long nested valid", "long nested invalid"};
        for (std::size_t i = 0; i < longInputs.size(); i++) {
            const std::array<mx::String, 1> input{longInputs[i]};
            measure(labels[i], 1000, [&] { return validate(input, 1000, false); });
        }
        return 0;
    }
    if (argc != 1) return 1;
    measure("fresh checkLexSyntax", 40000, [] { return validate(shortInputs, 40000, true); });
    measure("reuse checkLexSyntax", 40000, [] { return validate(shortInputs, 40000, false); });
    measure("long checkLexSyntax", 3000, [&] { return validate(longInputs, 3000, false); });
    measure("first calculate", 16000, [] { return calculate(16000, true); });
    measure("subsequent calculate", 16000, [] { return calculate(16000, false); });
}
