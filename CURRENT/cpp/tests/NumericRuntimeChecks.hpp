/*
 * @(#)NumericRuntimeChecks.hpp        6.2.0    2026-11-04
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

#ifndef MXPARSER_TEST_NUMERIC_RUNTIME_CHECKS_HPP
#define MXPARSER_TEST_NUMERIC_RUNTIME_CHECKS_HPP
#include "org/mariuszgromada/math/mxparser.hpp"
#include "NullableNumericalRuntimeChecks.hpp"
#include <cmath>
#include <cstdint>
#include <cstring>
#include <functional>
#include <limits>
#include <stdexcept>
#include <string>

// Public native behavior checks shared by Catch2 and the standalone UBSan driver.
// Golden bit values come from the retained canonical Java runtime observations.
inline unsigned numericRuntimeChecks(const std::function<void(bool)>& assertion) {
    using namespace org::mariuszgromada::math::mxparser;
    using namespace org::mariuszgromada::math::mxparser::mathcollection;
    using namespace org::mariuszgromada::math::mxparser::wrapper;
    unsigned checks=0;
    const auto check=[&](bool ok){++checks;assertion(ok);};
    const auto invalid=[&](const std::function<void()>& action){
        bool caught=false;
        try { action(); } catch(const std::invalid_argument&) {caught=true;}
        check(caught);
    };
    mXparser::resetCancelCurrentCalculationFlag();
    mXparser::setDefaultOptions();
    for(double bad:{Double::POSITIVE_INFINITY,Double::NEGATIVE_INFINITY,1e40}) {
        invalid([&]{NumberTheory::primeTest(bad);});
        invalid([&]{NumberTheory::primeCount(bad);});
        invalid([&]{ProbabilityDistributions::rndInteger(bad,2.0,new_Random());});
        invalid([&]{ProbabilityDistributions::rndInteger(2.0,bad,new_Random());});
    }
    check(NumberTheory::primeCount(Double::NaN)==0.0);
    check(Double::isNaN(NumberTheory::primeTest(Double::NaN)));
    check(Double::isNaN(ProbabilityDistributions::rndInteger(Double::NaN,2.0,new_Random())));
    invalid([]{SpecialFunctions::gamma(1e40);});
    invalid([]{SpecialFunctions::logGamma(1e40);});
    invalid([]{SpecialFunctions::logGamma(-1e40);});
    invalid([]{SpecialFunctions::sgnGamma(-1e40);});
    invalid([]{SpecialFunctions::incompleteBeta(1e40,2.0,0.5);});
    invalid([]{SpecialFunctions::incompleteBeta(2.0,1e40,0.5);});
    invalid([]{NumberTheory::numberOfDigits(1e40,1.0);});
    invalid([]{NumberTheory::convDecimal2OthBase(1e40,1);});
    invalid([]{NumberTheory::convDecimal2OthBase(Double::POSITIVE_INFINITY,16);});
    invalid([]{NumberTheory::convDecimal2OthBase(Double::NEGATIVE_INFINITY,16);});
    const auto digits=new_double(1);(*digits)(0)=1.0;
    invalid([&]{NumberTheory::convOthBase2Decimal(1e40,digits);});
    (*digits)(0)=1e40;
    invalid([&]{NumberTheory::convOthBase2Decimal(2.0,digits);});
    check(NumberTheory::primeTest(13.9)==1.0);
    check(NumberTheory::primeCount(10.9)==4.0);
    check(ProbabilityDistributions::rndInteger(-2147483648.75,-2147483648.75,new_Random())==-2147483648.0);
    check(ProbabilityDistributions::rndInteger(2147483647.75,2147483647.75,new_Random())==2147483647.0);
    check(SpecialFunctions::gamma(5.0)==24.0);
    check(NumberTheory::numberOfDigits(12.75,1.0)==12.0);
    check(*NumberTheory::convDecimal2OthBase(3.0,1)==UTF("111"));
    check(*StringUtils::numberToHexString(Double::NaN)==UTF("0"));
    check(*StringUtils::numberToHexString(Double::POSITIVE_INFINITY)==UTF("7fffffffffffffff"));
    check(*StringUtils::numberToHexString(Double::NEGATIVE_INFINITY)==UTF("8000000000000000"));
    struct BitRow {const char* text;double input;std::uint64_t expected;};
    const BitRow bits[]={
        {"@~x", Double::NaN, 0xbff0000000000000ULL},
        {"x@&1", Double::NaN, 0x0ULL},
        {"x@|1", Double::NaN, 0x3ff0000000000000ULL},
        {"x@^1", Double::NaN, 0x3ff0000000000000ULL},
        {"x@~&1", Double::NaN, 0xbff0000000000000ULL},
        {"x@~|1", Double::NaN, 0xc000000000000000ULL},
        {"x@~^1", Double::NaN, 0xc000000000000000ULL},
        {"@~x", Double::POSITIVE_INFINITY, 0xc3e0000000000000ULL},
        {"x@&1", Double::POSITIVE_INFINITY, 0x3ff0000000000000ULL},
        {"x@|1", Double::POSITIVE_INFINITY, 0x43e0000000000000ULL},
        {"x@^1", Double::POSITIVE_INFINITY, 0x43e0000000000000ULL},
        {"x@~&1", Double::POSITIVE_INFINITY, 0xc000000000000000ULL},
        {"x@~|1", Double::POSITIVE_INFINITY, 0xc3e0000000000000ULL},
        {"x@~^1", Double::POSITIVE_INFINITY, 0xc3e0000000000000ULL},
        {"@~x", Double::NEGATIVE_INFINITY, 0x43e0000000000000ULL},
        {"x@&1", Double::NEGATIVE_INFINITY, 0x0ULL},
        {"x@|1", Double::NEGATIVE_INFINITY, 0xc3e0000000000000ULL},
        {"x@^1", Double::NEGATIVE_INFINITY, 0xc3e0000000000000ULL},
        {"x@~&1", Double::NEGATIVE_INFINITY, 0xbff0000000000000ULL},
        {"x@~|1", Double::NEGATIVE_INFINITY, 0x43e0000000000000ULL},
        {"x@~^1", Double::NEGATIVE_INFINITY, 0x43e0000000000000ULL},
        {"@~x", 1.0E40, 0xc3e0000000000000ULL},
        {"x@&1", 1.0E40, 0x3ff0000000000000ULL},
        {"x@|1", 1.0E40, 0x43e0000000000000ULL},
        {"x@^1", 1.0E40, 0x43e0000000000000ULL},
        {"x@~&1", 1.0E40, 0xc000000000000000ULL},
        {"x@~|1", 1.0E40, 0xc3e0000000000000ULL},
        {"x@~^1", 1.0E40, 0xc3e0000000000000ULL},
        {"1@<<64", 0.0, 0x3ff0000000000000ULL},
        {"1@<<(-1)", 0.0, 0xc3e0000000000000ULL},
        {"(-1)@<<1", 0.0, 0xc000000000000000ULL},
        {"1@>>64", 0.0, 0x3ff0000000000000ULL},
        {"1@>>(-1)", 0.0, 0x0ULL},
    };
    for(const auto& row:bits) {
        auto x=new_Argument("x",row.input);
        const StringPtr text=S(row.text);
        const auto definitions=new_List<PrimitiveElementPtr>();definitions->add(x);
        const auto e=new_Expression(text,definitions);
        check(e->checkSyntax());
        for(int i=0;i<2;++i) {
            const double result=e->calculate();
            std::uint64_t actual;std::memcpy(&actual,&result,sizeof(actual));
            check(actual==row.expected);
        }
    }
    const auto round=new_Expression("round(1.25,1e40)");
    check(round->checkSyntax());check(round->calculate()==1.25);check(round->calculate()==1.25);
    const auto function=new_Function("castProbe(...)=par(1e40)");
    check(function->checkSyntax());check(Double::isNaN(function->calculate(1.0,2.0)));
    const auto negative=new_Function("negativeProbe(...)=par(-2147483648)");
    check(negative->checkSyntax());check(Double::isNaN(negative->calculate(1.0,2.0)));
    const auto recursive=new_RecursiveArgument("r(n)=n");
    recursive->addBaseCase(0,42);
    for(double bad:{Double::NaN,Double::POSITIVE_INFINITY,Double::NEGATIVE_INFINITY,1e40}) {
        invalid([&]{recursive->getArgumentValue(bad);});
        check(recursive->getArgumentValue(0)==42);
    }
    auto values=new_Long(3);(*values)(0)=12;(*values)(1)=8;(*values)(2)=6;
    mXparser::cancelCurrentCalculation();
    check(NumberTheory::gcd(Long(12),Long(8))==0);
    check(static_cast<Long(*)(const ArrayPtr<Long>&)>(&NumberTheory::gcd)(values)==0);
    check(static_cast<Long(*)(const ArrayPtr<Long>&)>(&NumberTheory::lcm)(values)==0);
    check(NumberTheory::primeCount(Long(3))==0);
    check(NumberTheory::numberOfDigits(Long(12),Long(2))==0);
    check(NumberTheory::digitAtPosition(Long(12),1,10)==0);
    mXparser::resetCancelCurrentCalculationFlag();
    check(NumberTheory::gcd(Long(12),Long(8))==4);
    const Long minimum=(std::numeric_limits<Long>::min)(),maximum=(std::numeric_limits<Long>::max)();
    const auto nativeInvalid=[&](const char* method,const std::function<void()>& action){
        bool caught=false;
        try {action();} catch(const std::invalid_argument& error) {
            caught=std::string(error.what()).find(std::string("NumberTheory.")+method+" requires ")==0;
        }
        check(caught);
    };
    nativeInvalid("gcd",[&]{NumberTheory::gcd(minimum,Long{1});});
    nativeInvalid("gcd",[&]{NumberTheory::gcd(Long{1},minimum);});
    nativeInvalid("lcm",[&]{NumberTheory::lcm(minimum,Long{1});});
    nativeInvalid("lcm",[&]{NumberTheory::lcm(Long{1},minimum);});
    const auto singleton=new_Long(1);(*singleton)(0)=minimum;
    nativeInvalid("gcd",[&]{static_cast<Long(*)(const ArrayPtr<Long>&)>(&NumberTheory::gcd)(singleton);});
    nativeInvalid("lcm",[&]{static_cast<Long(*)(const ArrayPtr<Long>&)>(&NumberTheory::lcm)(singleton);});
    nativeInvalid("numberOfDigits",[&]{NumberTheory::numberOfDigits(minimum);});
    nativeInvalid("numberOfDigits",[&]{NumberTheory::numberOfDigits(minimum,Long{2});});
    nativeInvalid("digitAtPosition",[&]{NumberTheory::digitAtPosition(minimum,1,10);});
    nativeInvalid("primeFactors",[&]{NumberTheory::primeFactors(minimum);});
    nativeInvalid("lcm",[&]{NumberTheory::lcm(maximum,maximum);});
    nativeInvalid("lcm",[&]{NumberTheory::lcm(maximum,Long{2});});
    mXparser::cancelCurrentCalculation();
    nativeInvalid("lcm",[]{NumberTheory::lcm(Long{12},Long{8});});
    mXparser::resetCancelCurrentCalculationFlag();
    check(NumberTheory::lcm(maximum/2,Long{2})==maximum-1);
    check(NumberTheory::gcd(maximum,maximum-1)==1);
    for(int position:{0,1}) {
        check(NumberTheory::digitAtPosition(Long{0},position,10)==0);
        const double digit=NumberTheory::digitAtPosition(0.0,static_cast<double>(position),10.0);
        check(digit==0.0&&!std::signbit(digit));
    }
    const auto outside=[&](const std::function<void()>& action){
        bool caught=false;
        try {action();} catch(const std::out_of_range& error) {
            caught=std::string(error.what())=="NumberTheory.digitAtPosition digit index outside the native array";
        }
        check(caught);
    };
    for(Long magnitude:{Long{10000000000LL},Long{1000000000000LL},maximum})for(Long value:{magnitude,-magnitude}) {
        outside([&]{NumberTheory::digitAtPosition(value,1,10);});
        check(NumberTheory::digitAtPosition(Long{12345},1,10)==1);
        outside([&]{NumberTheory::digitAtPosition(value,1);});
        check(NumberTheory::digitAtPosition(Long{12345},1)==1);
    }
    check(NumberTheory::digitAtPosition(Long{2147483648LL},1,1)==-1);
    nullableNumericalRuntimeChecks(check);
    mXparser::setDefaultOptions();
    return checks;
}
#endif
