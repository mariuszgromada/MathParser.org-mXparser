#ifndef MXPARSER_FUZZTEST_RULES_HPP
#define MXPARSER_FUZZTEST_RULES_HPP

#include "FuzzTestJson.hpp"
#include <cstdio>
#include <set>

namespace fuzztest {
    inline constexpr auto indexLimit = std::int64_t(1) << 32;

    class Selection {
    public:
        Selection(std::int64_t start, std::int64_t count, std::int64_t period, std::vector<std::int64_t> slots);
        bool hasNext() const { return remaining > 0; }
        std::int64_t next();

    private:
        std::int64_t period;
        std::vector<std::int64_t> slots;
        std::int64_t remaining;
        std::int64_t base;
        std::size_t position = 0;
        void moveToNextPeriod();
    };

    class Catalog {
    public:
        Catalog(const std::filesystem::path& path, bool control);
        Selection select(std::int64_t start, std::int64_t count, const std::set<std::string>& names) const;
        Json generate(const std::string& seed, std::int64_t index) const;

    private:
        std::string id;
        std::string kind;
        std::string digest;
        std::int64_t format;
        Array scenarios;
    };

    Array replay(const std::filesystem::path& path, bool control);
    bool isNan(const Json& value);
    std::uint64_t unsignedValue(const std::string& value, int base);
    std::string randomHex();
    std::FILE* openNewFile(const std::filesystem::path& path);
    void validateApi(const Json& step, bool mainPackage);
    void validateConstructor(const Json& step);
    void validateInventory(const Array& scenarios, bool mainPackage);
}

#endif
