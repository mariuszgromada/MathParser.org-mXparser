/*
 * @(#)FuzzTestApiDispatchB.cpp        6.2.0    2026-12-01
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

#include "FuzzTestApi.hpp"

namespace fuzztest {

    // The catalog identity is followed by the exact overload selected in the C++ public headers.
    void registerMethodsB(ApiTable& table) {

        // mathcollection.BinaryRelations
        addApi(table, "mathcollection.BinaryRelations#checkIfEpsilonMode()Z",
            static_cast<bool (*)()>(&mathcollection::BinaryRelations::checkIfEpsilonMode));
        addApi(table, "mathcollection.BinaryRelations#checkIfExactMode()Z",
            static_cast<bool (*)()>(&mathcollection::BinaryRelations::checkIfExactMode));
        addApi(table, "mathcollection.BinaryRelations#eq(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BinaryRelations::eq));
        addApi(table, "mathcollection.BinaryRelations#geq(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BinaryRelations::geq));
        addApi(table, "mathcollection.BinaryRelations#getEpsilon()D",
            static_cast<double (*)()>(&mathcollection::BinaryRelations::getEpsilon));
        addApi(table, "mathcollection.BinaryRelations#gt(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BinaryRelations::gt));
        addApi(table, "mathcollection.BinaryRelations#isEqualOrAlmost(DD)Z",
            static_cast<bool (*)(double, double)>(&mathcollection::BinaryRelations::isEqualOrAlmost));
        addApi(table, "mathcollection.BinaryRelations#leq(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BinaryRelations::leq));
        addApi(table, "mathcollection.BinaryRelations#lt(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BinaryRelations::lt));
        addApi(table, "mathcollection.BinaryRelations#neq(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BinaryRelations::neq));
        addApi(table, "mathcollection.BinaryRelations#setDefaultEpsilon()V",
            static_cast<void (*)()>(&mathcollection::BinaryRelations::setDefaultEpsilon));
        addApi(table, "mathcollection.BinaryRelations#setEpsilon(D)V",
            static_cast<void (*)(double)>(&mathcollection::BinaryRelations::setEpsilon));
        addApi(table, "mathcollection.BinaryRelations#setEpsilonComparison()V",
            static_cast<void (*)()>(&mathcollection::BinaryRelations::setEpsilonComparison));
        addApi(table, "mathcollection.BinaryRelations#setExactComparison()V",
            static_cast<void (*)()>(&mathcollection::BinaryRelations::setExactComparison));

        // mathcollection.BooleanAlgebra
        addApi(table, "mathcollection.BooleanAlgebra#and(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::and_));
        addApi(table, "mathcollection.BooleanAlgebra#andVariadic([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::BooleanAlgebra::andVariadic));
        addApi(table, "mathcollection.BooleanAlgebra#andVariadicWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::BooleanAlgebra::andVariadicWithCancel));
        addApi(table, "mathcollection.BooleanAlgebra#cimp(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::cimp));
        addApi(table, "mathcollection.BooleanAlgebra#cnimp(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::cnimp));
        addApi(table, "mathcollection.BooleanAlgebra#double2IntBoolean(D)I",
            static_cast<int (*)(double)>(&mathcollection::BooleanAlgebra::double2IntBoolean));
        addApi(table, "mathcollection.BooleanAlgebra#eqv(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::eqv));
        addApi(table, "mathcollection.BooleanAlgebra#imp(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::imp));
        addApi(table, "mathcollection.BooleanAlgebra#nand(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::nand));
        addApi(table, "mathcollection.BooleanAlgebra#nimp(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::nimp));
        addApi(table, "mathcollection.BooleanAlgebra#nor(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::nor));
        addApi(table, "mathcollection.BooleanAlgebra#not(D)D",
            static_cast<double (*)(double)>(&mathcollection::BooleanAlgebra::not_));
        addApi(table, "mathcollection.BooleanAlgebra#or(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::or_));
        addApi(table, "mathcollection.BooleanAlgebra#orVariadic([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::BooleanAlgebra::orVariadic));
        addApi(table, "mathcollection.BooleanAlgebra#orVariadicWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::BooleanAlgebra::orVariadicWithCancel));
        addApi(table, "mathcollection.BooleanAlgebra#xnor(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::xnor));
        addApi(table, "mathcollection.BooleanAlgebra#xor(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::BooleanAlgebra::xor_));
        addApi(table, "mathcollection.BooleanAlgebra#xorVariadic([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::BooleanAlgebra::xorVariadic));
        addApi(table, "mathcollection.BooleanAlgebra#xorVariadicWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::BooleanAlgebra::xorVariadicWithCancel));

        // mathcollection.Calculus
        addApi(table, "mathcollection.Calculus#backwardDifference(Lorg/mariuszgromada/math/mxparser/Expression;DLorg/mariuszgromada/math/mxparser/Argument;)D",
            static_cast<double (*)(const ExpressionPtr &, double, const ArgumentPtr &)>(&mathcollection::Calculus::backwardDifference));
        addApi(table, "mathcollection.Calculus#backwardDifference(Lorg/mariuszgromada/math/mxparser/Expression;DLorg/mariuszgromada/math/mxparser/Argument;D)D",
            static_cast<double (*)(const ExpressionPtr &, double, const ArgumentPtr &, double)>(&mathcollection::Calculus::backwardDifference));
        addApi(table, "mathcollection.Calculus#backwardDifference(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &)>(&mathcollection::Calculus::backwardDifference));
        addApi(table, "mathcollection.Calculus#backwardDifference(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;D)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double)>(&mathcollection::Calculus::backwardDifference));
        addApi(table, "mathcollection.Calculus#backwardDifferenceWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;DLorg/mariuszgromada/math/mxparser/Argument;I)D",
            static_cast<double (*)(const ExpressionPtr &, double, const ArgumentPtr &, int)>(&mathcollection::Calculus::backwardDifferenceWithCancel));
        addApi(table, "mathcollection.Calculus#derivative(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DIDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, int, double, int)>(&mathcollection::Calculus::derivative));
        addApi(table, "mathcollection.Calculus#derivativeNth(Lorg/mariuszgromada/math/mxparser/Expression;DLorg/mariuszgromada/math/mxparser/Argument;DIDI)D",
            static_cast<double (*)(const ExpressionPtr &, double, const ArgumentPtr &, double, int, double, int)>(&mathcollection::Calculus::derivativeNth));
        addApi(table, "mathcollection.Calculus#derivativeNthWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;DLorg/mariuszgromada/math/mxparser/Argument;DIDII)D",
            static_cast<double (*)(const ExpressionPtr &, double, const ArgumentPtr &, double, int, double, int, int)>(&mathcollection::Calculus::derivativeNthWithCancel));
        addApi(table, "mathcollection.Calculus#derivativeWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DIDII)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, int, double, int, int)>(&mathcollection::Calculus::derivativeWithCancel));
        addApi(table, "mathcollection.Calculus#forwardDifference(Lorg/mariuszgromada/math/mxparser/Expression;DLorg/mariuszgromada/math/mxparser/Argument;)D",
            static_cast<double (*)(const ExpressionPtr &, double, const ArgumentPtr &)>(&mathcollection::Calculus::forwardDifference));
        addApi(table, "mathcollection.Calculus#forwardDifference(Lorg/mariuszgromada/math/mxparser/Expression;DLorg/mariuszgromada/math/mxparser/Argument;D)D",
            static_cast<double (*)(const ExpressionPtr &, double, const ArgumentPtr &, double)>(&mathcollection::Calculus::forwardDifference));
        addApi(table, "mathcollection.Calculus#forwardDifference(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &)>(&mathcollection::Calculus::forwardDifference));
        addApi(table, "mathcollection.Calculus#forwardDifference(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;D)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double)>(&mathcollection::Calculus::forwardDifference));
        addApi(table, "mathcollection.Calculus#forwardDifferenceWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;DLorg/mariuszgromada/math/mxparser/Argument;I)D",
            static_cast<double (*)(const ExpressionPtr &, double, const ArgumentPtr &, int)>(&mathcollection::Calculus::forwardDifferenceWithCancel));
        addApi(table, "mathcollection.Calculus#integralTrapezoid(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int)>(&mathcollection::Calculus::integralTrapezoid));
        addApi(table, "mathcollection.Calculus#integralTrapezoidWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDII)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int, int)>(&mathcollection::Calculus::integralTrapezoidWithCancel));
        addApi(table, "mathcollection.Calculus#solveBrent(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDD)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, double)>(&mathcollection::Calculus::solveBrent));
        addApi(table, "mathcollection.Calculus#solveBrentWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, double, int)>(&mathcollection::Calculus::solveBrentWithCancel));

        // mathcollection.Evaluate
        addApi(table, "mathcollection.Evaluate#p1evl(D[DI)D",
            static_cast<double (*)(double, const wrapper::Array<double> &, int)>(&mathcollection::Evaluate::p1evl));
        addApi(table, "mathcollection.Evaluate#polevl(D[DI)D",
            static_cast<double (*)(double, const wrapper::Array<double> &, int)>(&mathcollection::Evaluate::polevl));
        addApi(table, "mathcollection.Evaluate#polynomial(D[D)D",
            static_cast<double (*)(double, const wrapper::Array<double> &)>(&mathcollection::Evaluate::polynomial));

        // mathcollection.MathConstants
        addApi(table, "mathcollection.MathConstants#getConstantValue(I)D",
            static_cast<double (*)(int)>(&mathcollection::MathConstants::getConstantValue));

        // mathcollection.MathFunctions
        addApi(table, "mathcollection.MathFunctions#Stirling1Number(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::Stirling1Number));
        addApi(table, "mathcollection.MathFunctions#Stirling1Number(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::Stirling1Number));
        addApi(table, "mathcollection.MathFunctions#Stirling1NumberWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::Stirling1NumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#Stirling1NumberWithCancel(III)D",
            static_cast<double (*)(int, int, int)>(&mathcollection::MathFunctions::Stirling1NumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#Stirling2Number(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::Stirling2Number));
        addApi(table, "mathcollection.MathFunctions#Stirling2Number(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::Stirling2Number));
        addApi(table, "mathcollection.MathFunctions#Stirling2NumberWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::Stirling2NumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#Stirling2NumberWithCancel(III)D",
            static_cast<double (*)(int, int, int)>(&mathcollection::MathFunctions::Stirling2NumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#abs(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::abs));
        addApi(table, "mathcollection.MathFunctions#acos(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::acos));
        addApi(table, "mathcollection.MathFunctions#acosec(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::acosec));
        addApi(table, "mathcollection.MathFunctions#actan(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::actan));
        addApi(table, "mathcollection.MathFunctions#almostEqual(DD)Z",
            static_cast<bool (*)(double, double)>(&mathcollection::MathFunctions::almostEqual));
        addApi(table, "mathcollection.MathFunctions#arcosh(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::arcosh));
        addApi(table, "mathcollection.MathFunctions#arcoth(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::arcoth));
        addApi(table, "mathcollection.MathFunctions#arcsch(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::arcsch));
        addApi(table, "mathcollection.MathFunctions#arsech(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::arsech));
        addApi(table, "mathcollection.MathFunctions#arsinh(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::arsinh));
        addApi(table, "mathcollection.MathFunctions#artanh(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::artanh));
        addApi(table, "mathcollection.MathFunctions#asec(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::asec));
        addApi(table, "mathcollection.MathFunctions#asin(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::asin));
        addApi(table, "mathcollection.MathFunctions#atan(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::atan));
        addApi(table, "mathcollection.MathFunctions#atan2(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::atan2));
        addApi(table, "mathcollection.MathFunctions#bellNumber(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::bellNumber));
        addApi(table, "mathcollection.MathFunctions#bellNumber(I)D",
            static_cast<double (*)(int)>(&mathcollection::MathFunctions::bellNumber));
        addApi(table, "mathcollection.MathFunctions#bellNumberWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::bellNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#bellNumberWithCancel(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::bellNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#bernoulliNumber(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::bernoulliNumber));
        addApi(table, "mathcollection.MathFunctions#bernoulliNumber(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::bernoulliNumber));
        addApi(table, "mathcollection.MathFunctions#bernoulliNumberWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::bernoulliNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#bernoulliNumberWithCancel(III)D",
            static_cast<double (*)(int, int, int)>(&mathcollection::MathFunctions::bernoulliNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#binomCoeff(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::binomCoeff));
        addApi(table, "mathcollection.MathFunctions#binomCoeff(DJ)D",
            static_cast<double (*)(double, Long)>(&mathcollection::MathFunctions::binomCoeff));
        addApi(table, "mathcollection.MathFunctions#binomCoeffWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::binomCoeffWithCancel));
        addApi(table, "mathcollection.MathFunctions#binomCoeffWithCancel(DJI)D",
            static_cast<double (*)(double, Long, int)>(&mathcollection::MathFunctions::binomCoeffWithCancel));
        addApi(table, "mathcollection.MathFunctions#catalanNumber(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::catalanNumber));
        addApi(table, "mathcollection.MathFunctions#catalanNumber(I)D",
            static_cast<double (*)(int)>(&mathcollection::MathFunctions::catalanNumber));
        addApi(table, "mathcollection.MathFunctions#catalanNumberWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::catalanNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#ceil(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::ceil));
        addApi(table, "mathcollection.MathFunctions#chi(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::MathFunctions::chi));
        addApi(table, "mathcollection.MathFunctions#chi_L(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::MathFunctions::chi_L));
        addApi(table, "mathcollection.MathFunctions#chi_LR(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::MathFunctions::chi_LR));
        addApi(table, "mathcollection.MathFunctions#chi_R(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::MathFunctions::chi_R));
        addApi(table, "mathcollection.MathFunctions#coalesce([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::MathFunctions::coalesce));
        addApi(table, "mathcollection.MathFunctions#coalesceWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::MathFunctions::coalesceWithCancel));
        addApi(table, "mathcollection.MathFunctions#continuedFraction([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::MathFunctions::continuedFraction));
        addApi(table, "mathcollection.MathFunctions#continuedFractionWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::MathFunctions::continuedFractionWithCancel));
        addApi(table, "mathcollection.MathFunctions#continuedPolynomial([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::MathFunctions::continuedPolynomial));
        addApi(table, "mathcollection.MathFunctions#continuedPolynomialWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::MathFunctions::continuedPolynomialWithCancel));
        addApi(table, "mathcollection.MathFunctions#cos(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::cos));
        addApi(table, "mathcollection.MathFunctions#cosec(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::cosec));
        addApi(table, "mathcollection.MathFunctions#cosh(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::cosh));
        addApi(table, "mathcollection.MathFunctions#coth(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::coth));
        addApi(table, "mathcollection.MathFunctions#csch(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::csch));
        addApi(table, "mathcollection.MathFunctions#ctan(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::ctan));
        addApi(table, "mathcollection.MathFunctions#decimalDigitsBefore(D)I",
            static_cast<int (*)(double)>(&mathcollection::MathFunctions::decimalDigitsBefore));
        addApi(table, "mathcollection.MathFunctions#decimalNumberLength(D)I",
            static_cast<int (*)(double)>(&mathcollection::MathFunctions::decimalNumberLength));
        addApi(table, "mathcollection.MathFunctions#deg(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::deg));
        addApi(table, "mathcollection.MathFunctions#div(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::div));
        addApi(table, "mathcollection.MathFunctions#divQuotient(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::divQuotient));
        addApi(table, "mathcollection.MathFunctions#eulerNumber(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::eulerNumber));
        addApi(table, "mathcollection.MathFunctions#eulerNumber(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::eulerNumber));
        addApi(table, "mathcollection.MathFunctions#eulerNumberWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::eulerNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#eulerNumberWithCancel(III)D",
            static_cast<double (*)(int, int, int)>(&mathcollection::MathFunctions::eulerNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#eulerPolynomial(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::eulerPolynomial));
        addApi(table, "mathcollection.MathFunctions#eulerPolynomial(ID)D",
            static_cast<double (*)(int, double)>(&mathcollection::MathFunctions::eulerPolynomial));
        addApi(table, "mathcollection.MathFunctions#eulerPolynomialWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::eulerPolynomialWithCancel));
        addApi(table, "mathcollection.MathFunctions#eulerPolynomialWithCancel(IDI)D",
            static_cast<double (*)(int, double, int)>(&mathcollection::MathFunctions::eulerPolynomialWithCancel));
        addApi(table, "mathcollection.MathFunctions#exp(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::exp));
        addApi(table, "mathcollection.MathFunctions#factorial(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::factorial));
        addApi(table, "mathcollection.MathFunctions#factorial(I)D",
            static_cast<double (*)(int)>(&mathcollection::MathFunctions::factorial));
        addApi(table, "mathcollection.MathFunctions#factorialFalling(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::factorialFalling));
        addApi(table, "mathcollection.MathFunctions#factorialFallingWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::factorialFallingWithCancel));
        addApi(table, "mathcollection.MathFunctions#factorialRising(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::factorialRising));
        addApi(table, "mathcollection.MathFunctions#factorialRisingWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::factorialRisingWithCancel));
        addApi(table, "mathcollection.MathFunctions#factorialWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::factorialWithCancel));
        addApi(table, "mathcollection.MathFunctions#factorialWithCancel(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::factorialWithCancel));
        addApi(table, "mathcollection.MathFunctions#fibonacciNumber(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::fibonacciNumber));
        addApi(table, "mathcollection.MathFunctions#fibonacciNumber(I)D",
            static_cast<double (*)(int)>(&mathcollection::MathFunctions::fibonacciNumber));
        addApi(table, "mathcollection.MathFunctions#fibonacciNumberWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::fibonacciNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#fibonacciNumberWithCancel(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::fibonacciNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#floor(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::floor));
        addApi(table, "mathcollection.MathFunctions#fractionalPartLength(D)I",
            static_cast<int (*)(double)>(&mathcollection::MathFunctions::fractionalPartLength));
        addApi(table, "mathcollection.MathFunctions#generalizedHarmonicNumberWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::generalizedHarmonicNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#generalizedHarmonicNumberWithCancel(DII)D",
            static_cast<double (*)(double, int, int)>(&mathcollection::MathFunctions::generalizedHarmonicNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#getFunctionValue(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;D)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double)>(&mathcollection::MathFunctions::getFunctionValue));
        addApi(table, "mathcollection.MathFunctions#getFunctionValueWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, int)>(&mathcollection::MathFunctions::getFunctionValueWithCancel));
        addApi(table, "mathcollection.MathFunctions#getFunctionValues(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDD)[D",
            static_cast<ArrayPtr<double> (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double)>(&mathcollection::MathFunctions::getFunctionValues));
        addApi(table, "mathcollection.MathFunctions#getFunctionValuesWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDI)[D",
            static_cast<ArrayPtr<double> (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int)>(&mathcollection::MathFunctions::getFunctionValuesWithCancel));
        addApi(table, "mathcollection.MathFunctions#harmonicNumber(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::harmonicNumber));
        addApi(table, "mathcollection.MathFunctions#harmonicNumber(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::harmonicNumber));
        addApi(table, "mathcollection.MathFunctions#harmonicNumber(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::harmonicNumber));
        addApi(table, "mathcollection.MathFunctions#harmonicNumber(I)D",
            static_cast<double (*)(int)>(&mathcollection::MathFunctions::harmonicNumber));
        addApi(table, "mathcollection.MathFunctions#integerPart(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::integerPart));
        addApi(table, "mathcollection.MathFunctions#isAlmostInt(D)Z",
            static_cast<bool (*)(double)>(&mathcollection::MathFunctions::isAlmostInt));
        addApi(table, "mathcollection.MathFunctions#isInteger(D)Z",
            static_cast<bool (*)(double)>(&mathcollection::MathFunctions::isInteger));
        addApi(table, "mathcollection.MathFunctions#kroneckerDelta(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::kroneckerDelta));
        addApi(table, "mathcollection.MathFunctions#kroneckerDelta(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::kroneckerDelta));
        addApi(table, "mathcollection.MathFunctions#lengthRound(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::lengthRound));
        addApi(table, "mathcollection.MathFunctions#lengthRoundWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::lengthRoundWithCancel));
        addApi(table, "mathcollection.MathFunctions#ln(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::ln));
        addApi(table, "mathcollection.MathFunctions#log(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::log));
        addApi(table, "mathcollection.MathFunctions#log10(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::log10));
        addApi(table, "mathcollection.MathFunctions#log2(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::log2));
        addApi(table, "mathcollection.MathFunctions#lucasNumber(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::lucasNumber));
        addApi(table, "mathcollection.MathFunctions#lucasNumber(I)D",
            static_cast<double (*)(int)>(&mathcollection::MathFunctions::lucasNumber));
        addApi(table, "mathcollection.MathFunctions#lucasNumberWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::lucasNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#lucasNumberWithCancel(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::lucasNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#minus(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::minus));
        addApi(table, "mathcollection.MathFunctions#mod(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::mod));
        addApi(table, "mathcollection.MathFunctions#multiply(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::multiply));
        addApi(table, "mathcollection.MathFunctions#numberOfPermutations(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::numberOfPermutations));
        addApi(table, "mathcollection.MathFunctions#numberOfPermutations(DJ)D",
            static_cast<double (*)(double, Long)>(&mathcollection::MathFunctions::numberOfPermutations));
        addApi(table, "mathcollection.MathFunctions#numberOfPermutationsWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::numberOfPermutationsWithCancel));
        addApi(table, "mathcollection.MathFunctions#numberOfPermutationsWithCancel(DJI)D",
            static_cast<double (*)(double, Long, int)>(&mathcollection::MathFunctions::numberOfPermutationsWithCancel));
        addApi(table, "mathcollection.MathFunctions#ordinaryHarmonicNumberWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::ordinaryHarmonicNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#ordinaryHarmonicNumberWithCancel(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::ordinaryHarmonicNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#plus(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::plus));
        addApi(table, "mathcollection.MathFunctions#power(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::power));
        addApi(table, "mathcollection.MathFunctions#rad(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::rad));
        addApi(table, "mathcollection.MathFunctions#root(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::root));
        addApi(table, "mathcollection.MathFunctions#round(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::round));
        addApi(table, "mathcollection.MathFunctions#roundDown(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::roundDown));
        addApi(table, "mathcollection.MathFunctions#roundDownWithCancel(DII)D",
            static_cast<double (*)(double, int, int)>(&mathcollection::MathFunctions::roundDownWithCancel));
        addApi(table, "mathcollection.MathFunctions#roundHalfUp(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::MathFunctions::roundHalfUp));
        addApi(table, "mathcollection.MathFunctions#roundHalfUpWithCancel(DII)D",
            static_cast<double (*)(double, int, int)>(&mathcollection::MathFunctions::roundHalfUpWithCancel));
        addApi(table, "mathcollection.MathFunctions#roundUlp(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::roundUlp));
        addApi(table, "mathcollection.MathFunctions#roundWithCancel(DII)D",
            static_cast<double (*)(double, int, int)>(&mathcollection::MathFunctions::roundWithCancel));
        addApi(table, "mathcollection.MathFunctions#sa(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::sa));
        addApi(table, "mathcollection.MathFunctions#sec(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::sec));
        addApi(table, "mathcollection.MathFunctions#sech(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::sech));
        addApi(table, "mathcollection.MathFunctions#sgn(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::sgn));
        addApi(table, "mathcollection.MathFunctions#sin(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::sin));
        addApi(table, "mathcollection.MathFunctions#sinc(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::sinc));
        addApi(table, "mathcollection.MathFunctions#sinh(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::sinh));
        addApi(table, "mathcollection.MathFunctions#sqrt(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::sqrt));
        addApi(table, "mathcollection.MathFunctions#tan(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::tan));
        addApi(table, "mathcollection.MathFunctions#tanh(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::tanh));
        addApi(table, "mathcollection.MathFunctions#tetration(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::tetration));
        addApi(table, "mathcollection.MathFunctions#tetrationWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::tetrationWithCancel));
        addApi(table, "mathcollection.MathFunctions#ulp(D)D",
            static_cast<double (*)(double)>(&mathcollection::MathFunctions::ulp));
        addApi(table, "mathcollection.MathFunctions#ulpDecimalDigitsBefore(D)I",
            static_cast<int (*)(double)>(&mathcollection::MathFunctions::ulpDecimalDigitsBefore));
        addApi(table, "mathcollection.MathFunctions#worpitzkyNumber(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::MathFunctions::worpitzkyNumber));
        addApi(table, "mathcollection.MathFunctions#worpitzkyNumber(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::MathFunctions::worpitzkyNumber));
        addApi(table, "mathcollection.MathFunctions#worpitzkyNumberWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::MathFunctions::worpitzkyNumberWithCancel));
        addApi(table, "mathcollection.MathFunctions#worpitzkyNumberWithCancel(III)D",
            static_cast<double (*)(int, int, int)>(&mathcollection::MathFunctions::worpitzkyNumberWithCancel));

        // mathcollection.NumberTheory
        addApi(table, "mathcollection.NumberTheory#argmax([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::argmax));
        addApi(table, "mathcollection.NumberTheory#argmaxWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::argmaxWithCancel));
        addApi(table, "mathcollection.NumberTheory#argmin([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::argmin));
        addApi(table, "mathcollection.NumberTheory#argminWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::argminWithCancel));
        addApi(table, "mathcollection.NumberTheory#convDecimal2OthBase(DI)Ljava/lang/String;",
            static_cast<StringPtr (*)(double, int)>(&mathcollection::NumberTheory::convDecimal2OthBase));
        addApi(table, "mathcollection.NumberTheory#convDecimal2OthBase(DII)Ljava/lang/String;",
            static_cast<StringPtr (*)(double, int, int)>(&mathcollection::NumberTheory::convDecimal2OthBase));
        addApi(table, "mathcollection.NumberTheory#convOthBase2Decimal(D[D)D",
            static_cast<double (*)(double, const ArrayPtr<double> &)>(&mathcollection::NumberTheory::convOthBase2Decimal));
        addApi(table, "mathcollection.NumberTheory#convOthBase2Decimal(I[I)D",
            static_cast<double (*)(int, const ArrayPtr<int> &)>(&mathcollection::NumberTheory::convOthBase2Decimal));
        addApi(table, "mathcollection.NumberTheory#convOthBase2Decimal(Ljava/lang/String;)D",
            static_cast<double (*)(const StringPtr &)>(&mathcollection::NumberTheory::convOthBase2Decimal));
        addApi(table, "mathcollection.NumberTheory#convOthBase2Decimal(Ljava/lang/String;I)D",
            static_cast<double (*)(const StringPtr &, int)>(&mathcollection::NumberTheory::convOthBase2Decimal));
        addApi(table, "mathcollection.NumberTheory#convOthBase2Decimal([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::convOthBase2Decimal));
        addApi(table, "mathcollection.NumberTheory#convOthBase2Decimal([I)D",
            static_cast<double (*)(const ArrayPtr<int> &)>(&mathcollection::NumberTheory::convOthBase2Decimal));
        addApi(table, "mathcollection.NumberTheory#convOthBase2DecimalWithCancel(D[DI)D",
            static_cast<double (*)(double, const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::convOthBase2DecimalWithCancel));
        addApi(table, "mathcollection.NumberTheory#convOthBase2DecimalWithCancel(I[II)D",
            static_cast<double (*)(int, const ArrayPtr<int> &, int)>(&mathcollection::NumberTheory::convOthBase2DecimalWithCancel));
        addApi(table, "mathcollection.NumberTheory#convOthBase2DecimalWithCancel(Ljava/lang/String;II)D",
            static_cast<double (*)(const StringPtr &, int, int)>(&mathcollection::NumberTheory::convOthBase2DecimalWithCancel));
        addApi(table, "mathcollection.NumberTheory#convOthBase2DecimalWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::convOthBase2DecimalWithCancel));
        addApi(table, "mathcollection.NumberTheory#convOthBase2DecimalWithCancel([II)D",
            static_cast<double (*)(const ArrayPtr<int> &, int)>(&mathcollection::NumberTheory::convOthBase2DecimalWithCancel));
        addApi(table, "mathcollection.NumberTheory#decimalDigitAtPositionWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::NumberTheory::decimalDigitAtPositionWithCancel));
        addApi(table, "mathcollection.NumberTheory#digitAtPosition(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::NumberTheory::digitAtPosition));
        addApi(table, "mathcollection.NumberTheory#digitAtPosition(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::NumberTheory::digitAtPosition));
        addApi(table, "mathcollection.NumberTheory#digitAtPosition(JI)I",
            static_cast<int (*)(Long, int)>(&mathcollection::NumberTheory::digitAtPosition));
        addApi(table, "mathcollection.NumberTheory#digitAtPosition(JII)I",
            static_cast<int (*)(Long, int, int)>(&mathcollection::NumberTheory::digitAtPosition));
        addApi(table, "mathcollection.NumberTheory#digitAtPositionWithCancel(DDDI)D",
            static_cast<double (*)(double, double, double, int)>(&mathcollection::NumberTheory::digitAtPositionWithCancel));
        addApi(table, "mathcollection.NumberTheory#digitAtPositionWithCancel(JIII)I",
            static_cast<int (*)(Long, int, int, int)>(&mathcollection::NumberTheory::digitAtPositionWithCancel));
        addApi(table, "mathcollection.NumberTheory#digitChar(I)C",
            static_cast<Char (*)(int)>(&mathcollection::NumberTheory::digitChar));
        addApi(table, "mathcollection.NumberTheory#digitIndex(C)I",
            static_cast<int (*)(Char)>(&mathcollection::NumberTheory::digitIndex));
        addApi(table, "mathcollection.NumberTheory#formatNumberInBaseWithCancel(DII)Ljava/lang/String;",
            static_cast<StringPtr (*)(double, int, int)>(&mathcollection::NumberTheory::formatNumberInBaseWithCancel));
        addApi(table, "mathcollection.NumberTheory#fractionToString([D)Ljava/lang/String;",
            static_cast<StringPtr (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::fractionToString));
        addApi(table, "mathcollection.NumberTheory#gcd(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::NumberTheory::gcd));
        addApi(table, "mathcollection.NumberTheory#gcd(JJ)J",
            static_cast<Long (*)(Long, Long)>(&mathcollection::NumberTheory::gcd));
        addApi(table, "mathcollection.NumberTheory#gcd([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::gcd));
        addApi(table, "mathcollection.NumberTheory#gcd([J)J",
            static_cast<Long (*)(const ArrayPtr<Long> &)>(&mathcollection::NumberTheory::gcd));
        addApi(table, "mathcollection.NumberTheory#gcdWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::NumberTheory::gcdWithCancel));
        addApi(table, "mathcollection.NumberTheory#gcdWithCancel(JJI)J",
            static_cast<Long (*)(Long, Long, int)>(&mathcollection::NumberTheory::gcdWithCancel));
        addApi(table, "mathcollection.NumberTheory#gcdWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::gcdWithCancel));
        addApi(table, "mathcollection.NumberTheory#gcdWithCancel([JI)J",
            static_cast<Long (*)(const ArrayPtr<Long> &, int)>(&mathcollection::NumberTheory::gcdWithCancel));
        addApi(table, "mathcollection.NumberTheory#getDistValues([DZ)[[D",
            static_cast<ArrayPtr<double> (*)(const ArrayPtr<double> &, bool)>(&mathcollection::NumberTheory::getDistValues));
        addApi(table, "mathcollection.NumberTheory#getDistValuesWithCancel([DZI)[[D",
            static_cast<ArrayPtr<double> (*)(const ArrayPtr<double> &, bool, int)>(&mathcollection::NumberTheory::getDistValuesWithCancel));
        addApi(table, "mathcollection.NumberTheory#getNumeralSystemBase(Ljava/lang/String;)I",
            static_cast<int (*)(const StringPtr &)>(&mathcollection::NumberTheory::getNumeralSystemBase));
        addApi(table, "mathcollection.NumberTheory#getToFractionInitSearchSize()J",
            static_cast<Long (*)()>(&mathcollection::NumberTheory::getToFractionInitSearchSize));
        addApi(table, "mathcollection.NumberTheory#lcm(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::NumberTheory::lcm));
        addApi(table, "mathcollection.NumberTheory#lcm(JJ)J",
            static_cast<Long (*)(Long, Long)>(&mathcollection::NumberTheory::lcm));
        addApi(table, "mathcollection.NumberTheory#lcm([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::lcm));
        addApi(table, "mathcollection.NumberTheory#lcm([J)J",
            static_cast<Long (*)(const ArrayPtr<Long> &)>(&mathcollection::NumberTheory::lcm));
        addApi(table, "mathcollection.NumberTheory#lcmWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::NumberTheory::lcmWithCancel));
        addApi(table, "mathcollection.NumberTheory#lcmWithCancel(JJI)J",
            static_cast<Long (*)(Long, Long, int)>(&mathcollection::NumberTheory::lcmWithCancel));
        addApi(table, "mathcollection.NumberTheory#lcmWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::lcmWithCancel));
        addApi(table, "mathcollection.NumberTheory#lcmWithCancel([JI)J",
            static_cast<Long (*)(const ArrayPtr<Long> &, int)>(&mathcollection::NumberTheory::lcmWithCancel));
        addApi(table, "mathcollection.NumberTheory#max(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::NumberTheory::max));
        addApi(table, "mathcollection.NumberTheory#max(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDD)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double)>(&mathcollection::NumberTheory::max));
        addApi(table, "mathcollection.NumberTheory#max([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::max));
        addApi(table, "mathcollection.NumberTheory#maxWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int)>(&mathcollection::NumberTheory::maxWithCancel));
        addApi(table, "mathcollection.NumberTheory#maxWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::maxWithCancel));
        addApi(table, "mathcollection.NumberTheory#min(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::NumberTheory::min));
        addApi(table, "mathcollection.NumberTheory#min(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDD)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double)>(&mathcollection::NumberTheory::min));
        addApi(table, "mathcollection.NumberTheory#min([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::min));
        addApi(table, "mathcollection.NumberTheory#minWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int)>(&mathcollection::NumberTheory::minWithCancel));
        addApi(table, "mathcollection.NumberTheory#minWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::minWithCancel));
        addApi(table, "mathcollection.NumberTheory#numberOfDigits(D)D",
            static_cast<double (*)(double)>(&mathcollection::NumberTheory::numberOfDigits));
        addApi(table, "mathcollection.NumberTheory#numberOfDigits(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::NumberTheory::numberOfDigits));
        addApi(table, "mathcollection.NumberTheory#numberOfDigits(J)I",
            static_cast<int (*)(Long)>(&mathcollection::NumberTheory::numberOfDigits));
        addApi(table, "mathcollection.NumberTheory#numberOfDigits(JJ)J",
            static_cast<Long (*)(Long, Long)>(&mathcollection::NumberTheory::numberOfDigits));
        addApi(table, "mathcollection.NumberTheory#numberOfDigitsWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::NumberTheory::numberOfDigitsWithCancel));
        addApi(table, "mathcollection.NumberTheory#numberOfDigitsWithCancel(JJI)J",
            static_cast<Long (*)(Long, Long, int)>(&mathcollection::NumberTheory::numberOfDigitsWithCancel));
        addApi(table, "mathcollection.NumberTheory#numberOfDistValues([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::numberOfDistValues));
        addApi(table, "mathcollection.NumberTheory#numberOfDistValuesWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::numberOfDistValuesWithCancel));
        addApi(table, "mathcollection.NumberTheory#numberOfPrimeFactors(D)D",
            static_cast<double (*)(double)>(&mathcollection::NumberTheory::numberOfPrimeFactors));
        addApi(table, "mathcollection.NumberTheory#numberOfPrimeFactorsWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::NumberTheory::numberOfPrimeFactorsWithCancel));
        addApi(table, "mathcollection.NumberTheory#piProduct(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDD)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double)>(&mathcollection::NumberTheory::piProduct));
        addApi(table, "mathcollection.NumberTheory#piProductWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int)>(&mathcollection::NumberTheory::piProductWithCancel));
        addApi(table, "mathcollection.NumberTheory#primeCount(D)D",
            static_cast<double (*)(double)>(&mathcollection::NumberTheory::primeCount));
        addApi(table, "mathcollection.NumberTheory#primeCount(J)J",
            static_cast<Long (*)(Long)>(&mathcollection::NumberTheory::primeCount));
        addApi(table, "mathcollection.NumberTheory#primeCountWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::NumberTheory::primeCountWithCancel));
        addApi(table, "mathcollection.NumberTheory#primeCountWithCancel(JI)J",
            static_cast<Long (*)(Long, int)>(&mathcollection::NumberTheory::primeCountWithCancel));
        addApi(table, "mathcollection.NumberTheory#primeFactorExponent(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::NumberTheory::primeFactorExponent));
        addApi(table, "mathcollection.NumberTheory#primeFactorExponentWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::NumberTheory::primeFactorExponentWithCancel));
        addApi(table, "mathcollection.NumberTheory#primeFactorValue(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::NumberTheory::primeFactorValue));
        addApi(table, "mathcollection.NumberTheory#primeFactorValueWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::NumberTheory::primeFactorValueWithCancel));
        addApi(table, "mathcollection.NumberTheory#primeFactors(D)[D",
            static_cast<ArrayPtr<double> (*)(double)>(&mathcollection::NumberTheory::primeFactors));
        addApi(table, "mathcollection.NumberTheory#primeFactors(J)[J",
            static_cast<ArrayPtr<Long> (*)(Long)>(&mathcollection::NumberTheory::primeFactors));
        addApi(table, "mathcollection.NumberTheory#primeFactorsWithCancel(DI)[D",
            static_cast<ArrayPtr<double> (*)(double, int)>(&mathcollection::NumberTheory::primeFactorsWithCancel));
        addApi(table, "mathcollection.NumberTheory#primeFactorsWithCancel(JI)[J",
            static_cast<ArrayPtr<Long> (*)(Long, int)>(&mathcollection::NumberTheory::primeFactorsWithCancel));
        addApi(table, "mathcollection.NumberTheory#primeTest(D)D",
            static_cast<double (*)(double)>(&mathcollection::NumberTheory::primeTest));
        addApi(table, "mathcollection.NumberTheory#primeTest(J)Z",
            static_cast<bool (*)(Long)>(&mathcollection::NumberTheory::primeTest));
        addApi(table, "mathcollection.NumberTheory#primeTestWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::NumberTheory::primeTestWithCancel));
        addApi(table, "mathcollection.NumberTheory#primeTestWithCancel(JI)Z",
            static_cast<bool (*)(Long, int)>(&mathcollection::NumberTheory::primeTestWithCancel));
        addApi(table, "mathcollection.NumberTheory#prod([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::prod));
        addApi(table, "mathcollection.NumberTheory#prodWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::prodWithCancel));
        addApi(table, "mathcollection.NumberTheory#setToFractionInitSearchSize(J)V",
            static_cast<void (*)(Long)>(&mathcollection::NumberTheory::setToFractionInitSearchSize));
        addApi(table, "mathcollection.NumberTheory#sigmaSummation(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDD)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double)>(&mathcollection::NumberTheory::sigmaSummation));
        addApi(table, "mathcollection.NumberTheory#sigmaSummationWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int)>(&mathcollection::NumberTheory::sigmaSummationWithCancel));
        addApi(table, "mathcollection.NumberTheory#sortAsc([D)[I",
            static_cast<ArrayPtr<int> (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::sortAsc));
        addApi(table, "mathcollection.NumberTheory#sortAscWithCancel([DI)[I",
            static_cast<ArrayPtr<int> (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::sortAscWithCancel));
        addApi(table, "mathcollection.NumberTheory#sum([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::NumberTheory::sum));
        addApi(table, "mathcollection.NumberTheory#sumWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::NumberTheory::sumWithCancel));
        addApi(table, "mathcollection.NumberTheory#toFraction(D)[D",
            static_cast<ArrayPtr<double> (*)(double)>(&mathcollection::NumberTheory::toFraction));
        addApi(table, "mathcollection.NumberTheory#toFractionString(D)Ljava/lang/String;",
            static_cast<StringPtr (*)(double)>(&mathcollection::NumberTheory::toFractionString));
        addApi(table, "mathcollection.NumberTheory#toFractionWithCancel(DI)[D",
            static_cast<ArrayPtr<double> (*)(double, int)>(&mathcollection::NumberTheory::toFractionWithCancel));
        addApi(table, "mathcollection.NumberTheory#toMixedFraction(D)[D",
            static_cast<ArrayPtr<double> (*)(double)>(&mathcollection::NumberTheory::toMixedFraction));
        addApi(table, "mathcollection.NumberTheory#toMixedFractionString(D)Ljava/lang/String;",
            static_cast<StringPtr (*)(double)>(&mathcollection::NumberTheory::toMixedFractionString));

        // parsertokens.KeyWord
        addApi(table, "parsertokens.KeyWord#isFunctionForm(Lorg/mariuszgromada/math/mxparser/parsertokens/KeyWord;)Z",
            static_cast<bool (*)(const KeyWordPtr &)>(&parsertokens::KeyWord::isFunctionForm));
    }
}
