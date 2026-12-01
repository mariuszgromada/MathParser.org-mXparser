#include "FuzzTestJson.hpp"

#include <array>
#include <cstddef>

namespace fuzztest {
    static constexpr std::array<std::uint32_t, 64> roundConstants{
        0x428a2f98, 0x71374491, 0xb5c0fbcf, 0xe9b5dba5, 0x3956c25b, 0x59f111f1, 0x923f82a4, 0xab1c5ed5,
        0xd807aa98, 0x12835b01, 0x243185be, 0x550c7dc3, 0x72be5d74, 0x80deb1fe, 0x9bdc06a7, 0xc19bf174,
        0xe49b69c1, 0xefbe4786, 0x0fc19dc6, 0x240ca1cc, 0x2de92c6f, 0x4a7484aa, 0x5cb0a9dc, 0x76f988da,
        0x983e5152, 0xa831c66d, 0xb00327c8, 0xbf597fc7, 0xc6e00bf3, 0xd5a79147, 0x06ca6351, 0x14292967,
        0x27b70a85, 0x2e1b2138, 0x4d2c6dfc, 0x53380d13, 0x650a7354, 0x766a0abb, 0x81c2c92e, 0x92722c85,
        0xa2bfe8a1, 0xa81a664b, 0xc24b8b70, 0xc76c51a3, 0xd192e819, 0xd6990624, 0xf40e3585, 0x106aa070,
        0x19a4c116, 0x1e376c08, 0x2748774c, 0x34b0bcb5, 0x391c0cb3, 0x4ed8aa4a, 0x5b9cca4f, 0x682e6ff3,
        0x748f82ee, 0x78a5636f, 0x84c87814, 0x8cc70208, 0x90befffa, 0xa4506ceb, 0xbef9a3f7, 0xc67178f2
    };

    static std::uint32_t rotateRight(std::uint32_t word, unsigned bits) {
        return (word >> bits) | (word << (32 - bits));
    }

    std::string sha256(const std::string& value) {
        std::string padded = value;
        padded.push_back(static_cast<char>(0x80));
        while (padded.size() % 64 != 56) padded.push_back('\0');
        const auto bitLength = static_cast<std::uint64_t>(value.size()) * 8;
        for (int shift = 56; shift >= 0; shift -= 8)
            padded.push_back(static_cast<char>((bitLength >> shift) & 0xff));

        std::array<std::uint32_t, 8> hash{
            0x6a09e667, 0xbb67ae85, 0x3c6ef372, 0xa54ff53a, 0x510e527f, 0x9b05688c, 0x1f83d9ab, 0x5be0cd19
        };
        for (std::size_t offset = 0; offset < padded.size(); offset += 64) {
            std::array<std::uint32_t, 64> words{};
            for (std::size_t index = 0; index < 16; ++index) {
                for (std::size_t byte = 0; byte < 4; ++byte)
                    words[index] = (words[index] << 8) | static_cast<unsigned char>(padded[offset + 4 * index + byte]);
            }
            for (std::size_t index = 16; index < words.size(); ++index) {
                const auto x = words[index - 15];
                const auto y = words[index - 2];
                const auto sigma0 = rotateRight(x, 7) ^ rotateRight(x, 18) ^ (x >> 3);
                const auto sigma1 = rotateRight(y, 17) ^ rotateRight(y, 19) ^ (y >> 10);
                words[index] = words[index - 16] + sigma0 + words[index - 7] + sigma1;
            }

            auto [a, b, c, d, e, f, g, h] = hash;
            for (std::size_t index = 0; index < words.size(); ++index) {
                const auto sigma1 = rotateRight(e, 6) ^ rotateRight(e, 11) ^ rotateRight(e, 25);
                const auto choose = (e & f) ^ (~e & g);
                const auto term1 = h + sigma1 + choose + roundConstants[index] + words[index];
                const auto sigma0 = rotateRight(a, 2) ^ rotateRight(a, 13) ^ rotateRight(a, 22);
                const auto majority = (a & b) ^ (a & c) ^ (b & c);
                const auto term2 = sigma0 + majority;
                h = g;
                g = f;
                f = e;
                e = d + term1;
                d = c;
                c = b;
                b = a;
                a = term1 + term2;
            }
            const std::array<std::uint32_t, 8> chunk{a, b, c, d, e, f, g, h};
            for (std::size_t i = 0; i < hash.size(); ++i) hash[i] += chunk[i];
        }
        constexpr char hex[] = "0123456789abcdef";
        std::string digest;
        for (const auto word : hash)
            for (int shift = 28; shift >= 0; shift -= 4)
                digest.push_back(hex[(word >> shift) & 15]);
        return digest;
    }
}
