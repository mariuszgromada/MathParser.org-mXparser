/*
 * @(#)NullableNumericalRuntimeChecks.hpp        6.2.0    2026-11-04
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

#ifndef MXPARSER_NULLABLE_NUMERICAL_RUNTIME_CHECKS_HPP
#define MXPARSER_NULLABLE_NUMERICAL_RUNTIME_CHECKS_HPP
#include "org/mariuszgromada/math/mxparser.hpp"
#include <functional>
#include <iostream>
#include <limits>
#include <stdexcept>
#include <string>
namespace nullable_numerical_test_detail {
using namespace org::mariuszgromada::math::mxparser;
using namespace org::mariuszgromada::math::mxparser::mathcollection;
struct Counter final:ArgumentExtension {int calls=0;double getArgumentValue()override{++calls;return Double::NaN;}ArgumentExtensionPtr clone()override{return std::make_shared<Counter>();}};
struct CustomRandom final:IRandom {Long last=42;Long nextInt(Long bound)override{last=bound;return 0;}double nextDouble()override{return .5;}void setSeed(unsigned int)override{}};
}
inline unsigned nullableNumericalRuntimeChecks(const std::function<void(bool)>& assertion){
 using namespace org::mariuszgromada::math::mxparser;
 using namespace org::mariuszgromada::math::mxparser::mathcollection;
 using namespace org::mariuszgromada::math::mxparser::wrapper;
 unsigned checks=0;const char* current="setup";
 const auto check=[&](bool value){++checks;if(!value)std::cerr<<"NULL_NUMERICAL_FAILED "<<current<<"\n";assertion(value);};
 const auto reject=[&](const std::string& message,const std::function<void()>& action){bool caught=false;try{action();}catch(const std::invalid_argument& error){caught=message==error.what();}check(caught);};
 const ExpressionPtr noneF;const ArgumentPtr noneX;const RandomPtr noneR;
 auto x=new_Argument("x",3.0);auto f=new_Expression("x^2",x);
 auto random=new_Random(123),twin=new_Random(123);
 auto customState=std::make_shared<nullable_numerical_test_detail::CustomRandom>();RandomPtr custom=customState;
 auto counter=std::make_shared<nullable_numerical_test_detail::Counter>();const ArgumentExtensionPtr counterExtension=counter;auto counterArgument=new_Argument(S("counter"),counterExtension);
 const auto original=ProbabilityDistributions::randomGenerator;
 struct Restore {RandomPtr value;~Restore(){ProbabilityDistributions::randomGenerator=value;}} restore{original};
 mXparser::resetCancelCurrentCalculationFlag();
 {current="integral/null-expression";reject("MathFunctions.getFunctionValue requires a non-null expression",[&]{Calculus::integralTrapezoid(noneF,x,0,1,1e-5,4);});}
 {current="derivative/null-index";reject("MathFunctions.getFunctionValue requires a non-null argument",[&]{Calculus::derivative(f,noneX,2,3,1e-5,4);});}
 {current="nth/null-expression";reject("MathFunctions.getFunctionValue requires a non-null expression",[&]{Calculus::derivativeNth(noneF,2,x,2,2,1e-5,4);});}
 {current="solver/null-expression";reject("MathFunctions.getFunctionValue requires a non-null expression",[&]{Calculus::solveBrent(noneF,x,0,1,1e-5,4);});}
 {current="forwardDifference/explicit-point/null-index";reject("Calculus difference requires a non-null argument",[&]{Calculus::forwardDifference(noneF,noneX,2);});}
 {current="forwardDifference/implicit-point/null-index";reject("Calculus difference requires a non-null argument",[&]{Calculus::forwardDifference(noneF,noneX);});}
 {current="forwardDifference/h-explicit-point/null-index";reject("Calculus difference requires a non-null argument",[&]{Calculus::forwardDifference(noneF,.25,noneX,2);});}
 {current="forwardDifference/h-implicit-point/null-index";reject("Calculus difference requires a non-null argument",[&]{Calculus::forwardDifference(noneF,.25,noneX);});}
 {current="forwardDifference/implicit/null-expression";reject("Calculus difference requires a non-null expression",[&]{Calculus::forwardDifference(noneF,x);});}
 {current="forwardDifference/h-implicit/null-expression";reject("Calculus difference requires a non-null expression",[&]{Calculus::forwardDifference(noneF,.25,x);});}
 {current="forwardDifference/defined-NaN-point";check(Double::isNaN(Calculus::forwardDifference(noneF,noneX,Double::NaN)));}
 {current="forwardDifference/defined-h-NaN-point";check(Double::isNaN(Calculus::forwardDifference(noneF,.25,noneX,Double::NaN)));}
 {current="backwardDifference/explicit-point/null-index";reject("Calculus difference requires a non-null argument",[&]{Calculus::backwardDifference(noneF,noneX,2);});}
 {current="backwardDifference/implicit-point/null-index";reject("Calculus difference requires a non-null argument",[&]{Calculus::backwardDifference(noneF,noneX);});}
 {current="backwardDifference/h-explicit-point/null-index";reject("Calculus difference requires a non-null argument",[&]{Calculus::backwardDifference(noneF,.25,noneX,2);});}
 {current="backwardDifference/h-implicit-point/null-index";reject("Calculus difference requires a non-null argument",[&]{Calculus::backwardDifference(noneF,.25,noneX);});}
 {current="backwardDifference/implicit/null-expression";reject("Calculus difference requires a non-null expression",[&]{Calculus::backwardDifference(noneF,x);});}
 {current="backwardDifference/h-implicit/null-expression";reject("Calculus difference requires a non-null expression",[&]{Calculus::backwardDifference(noneF,.25,x);});}
 {current="backwardDifference/defined-NaN-point";check(Double::isNaN(Calculus::backwardDifference(noneF,noneX,Double::NaN)));}
 {current="backwardDifference/defined-h-NaN-point";check(Double::isNaN(Calculus::backwardDifference(noneF,.25,noneX,Double::NaN)));}
 {current="ordinary-expression/recovers-after-errors";x->setArgumentValue(3);check(f->calculate()==9);}
 {current="values/null-expression";reject("MathFunctions.getFunctionValue requires a non-null expression",[&]{MathFunctions::getFunctionValues(noneF,x,0,1,1);});}
 {current="mx-values/null-expression";reject("MathFunctions.getFunctionValue requires a non-null expression",[&]{mXparser::getFunctionValues(noneF,x,0,1,1);});}
 {current="values/null-index";reject("MathFunctions.getFunctionValue requires a non-null argument",[&]{MathFunctions::getFunctionValues(f,noneX,0,1,1);});}
 {current="values/reversed-null-index";reject("MathFunctions.getFunctionValue requires a non-null argument",[&]{MathFunctions::getFunctionValues(f,noneX,1,0,-1);});}
 {current="values/defined-null/direction";check((MathFunctions::getFunctionValues(noneF,noneX,1,0,1))==(nullptr));}
 {current="values/defined-null/NaN-range";check((MathFunctions::getFunctionValues(noneF,noneX,Double::NaN,1,1))==(nullptr));}
 {current="values/defined-null/zero-step";check((MathFunctions::getFunctionValues(noneF,noneX,0,1,0))==(nullptr));}
 {current="statistics/avg/null-expression";reject("MathFunctions.getFunctionValue requires a non-null expression",[&]{(static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::avg))(noneF,x,0,1,1);});}
 {current="statistics/avg/single-point-null-index";reject("MathFunctions.getFunctionValue requires a non-null argument",[&]{(static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::avg))(noneF,noneX,1,1,1);});}
 {current="statistics/avg/wrong-direction";check(Double::isNaN((static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::avg))(noneF,noneX,1,0,1)));}
 {current="statistics/avg/defined-zero-step";check(Double::isNaN((static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::avg))(noneF,noneX,0,1,0)));}
 {current="statistics/var/null-expression";reject("MathFunctions.getFunctionValue requires a non-null expression",[&]{(static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::var))(noneF,x,0,1,1);});}
 {current="statistics/var/single-point-null-index";reject("MathFunctions.getFunctionValue requires a non-null argument",[&]{(static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::var))(noneF,noneX,1,1,1);});}
 {current="statistics/var/wrong-direction";check(Double::isNaN((static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::var))(noneF,noneX,1,0,1)));}
 {current="statistics/var/defined-zero-step";check(Double::isNaN((static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::var))(noneF,noneX,0,1,0)));}
 {current="statistics/std/null-expression";reject("MathFunctions.getFunctionValue requires a non-null expression",[&]{(static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::std))(noneF,x,0,1,1);});}
 {current="statistics/std/single-point-null-index";reject("MathFunctions.getFunctionValue requires a non-null argument",[&]{(static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::std))(noneF,noneX,1,1,1);});}
 {current="statistics/std/wrong-direction";check(Double::isNaN((static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::std))(noneF,noneX,1,0,1)));}
 {current="statistics/std/defined-zero-step";check(Double::isNaN((static_cast<double(*)(const ExpressionPtr&,const ArgumentPtr&,double,double,double)>(&Statistics::std))(noneF,noneX,0,1,0)));}
 {current="random/null-generator/uniform-positive";reject("ProbabilityDistributions.rndUniformContinuous requires a non-null random generator",[&]{ProbabilityDistributions::rndUniformContinuous(0,1,noneR);});}
 {current="random/null-generator/uniform-unit";reject("ProbabilityDistributions.rndUniformContinuous requires a non-null random generator",[&]{ProbabilityDistributions::rndUniformContinuous(noneR);});}
 {current="random/null-generator/integer-positive";reject("ProbabilityDistributions.rndInteger requires a non-null random generator",[&]{ProbabilityDistributions::rndInteger(0,1,noneR);});}
 {current="random/null-generator/integer-unit";reject("ProbabilityDistributions.rndInteger requires a non-null random generator",[&]{ProbabilityDistributions::rndInteger(noneR);});}
 {current="random/null-generator/index-positive";reject("ProbabilityDistributions.rndIndex requires a non-null random generator",[&]{ProbabilityDistributions::rndIndex(1,noneR);});}
 {current="uniform/defined-equal-limits";check((ProbabilityDistributions::rndUniformContinuous(2,2,noneR))==(2));}
 {current="uniform/defined-reversed-limits";check(Double::isNaN(ProbabilityDistributions::rndUniformContinuous(1,0,noneR)));}
 {current="uniform/defined-NaN";check(Double::isNaN(ProbabilityDistributions::rndUniformContinuous(Double::NaN,1,noneR)));}
 {current="integer/defined-equal-limits";check((ProbabilityDistributions::rndInteger(2,2,noneR))==(2));}
 {current="integer/defined-reversed-limits";check(Double::isNaN(ProbabilityDistributions::rndInteger(1,0,noneR)));}
 {current="integer/defined-NaN";check(Double::isNaN(ProbabilityDistributions::rndInteger(Double::NaN,1.0,noneR)));}
 {current="index/defined-negative-bound";check((ProbabilityDistributions::rndIndex(-1,noneR))==(-1));}
 {current="normal/defined-null-generator";check(Double::isNaN(ProbabilityDistributions::rndNormal(2,0,noneR)));}
 {current="concrete/index-zero-rejected";reject("Random.nextInt requires a nonzero bound with a representable signed64 absolute value",[&]{ProbabilityDistributions::rndIndex(0,random);});}
 {current="concrete/direct-zero-rejected";reject("Random.nextInt requires a nonzero bound with a representable signed64 absolute value",[&]{random->nextInt(0);});}
 {current="concrete/direct-minimum-rejected";reject("Random.nextInt requires a nonzero bound with a representable signed64 absolute value",[&]{random->nextInt(std::numeric_limits<Long>::min());});}
 {current="concrete/rejection-consumes-no-rng-state";check(ProbabilityDistributions::rndIndex(5,random)==ProbabilityDistributions::rndIndex(5,twin));}
 {current="custom/full-signed64-forwarding";check((custom->nextInt(std::numeric_limits<Long>::min()))==(Long{0}));}
 {current="custom/full-signed64-observed";check((customState->last)==(std::numeric_limits<Long>::min()));}
 {current="custom/zero-index-forwarding";check((ProbabilityDistributions::rndIndex(0,custom))==(0));}
 {current="custom/zero-index-observed";check((customState->last)==(Long{0}));}
 {current="global/null-generator-setup";ProbabilityDistributions::randomGenerator=nullptr;}
 {current="global/null-generator/uniform";reject("ProbabilityDistributions.rndUniformContinuous requires a non-null random generator",[&]{ProbabilityDistributions::randomUniformContinuous();});}
 {current="global/null-generator/integer";reject("ProbabilityDistributions.rndInteger requires a non-null random generator",[&]{ProbabilityDistributions::rndInteger();});}
 {current="global/null-generator/index";reject("ProbabilityDistributions.rndIndex requires a non-null random generator",[&]{ProbabilityDistributions::rndIndex(1);});}
 {current="global/null-generator/student";reject("ProbabilityDistributions.rndStudentT requires a non-null random generator",[&]{ProbabilityDistributions::rndStudentT(2);});}
 {current="global/null-generator/chi";reject("ProbabilityDistributions.rndChiSquared requires a non-null random generator",[&]{ProbabilityDistributions::rndChiSquared(2);});}
 {current="global/null-generator/f";reject("ProbabilityDistributions.rndSnedecordF requires a non-null random generator",[&]{ProbabilityDistributions::rndSnedecordF(1,2);});}
 {current="global/defined-null/student";check(Double::isNaN(ProbabilityDistributions::rndStudentT(0)));}
 {current="global/defined-null/chi";check(Double::isNaN(ProbabilityDistributions::rndChiSquared(0)));}
 {current="global/defined-null/f";check(Double::isNaN(ProbabilityDistributions::rndSnedecordF(0,1)));}
 {current="global/defined-null/normal";check(Double::isNaN(ProbabilityDistributions::rndNormal(0,1)));}
 {current="global/defined-null/equal-uniform";check((ProbabilityDistributions::rndUniformContinuous(2,2))==(2));}
 {current="global/defined-null/negative-index";check((ProbabilityDistributions::rndIndex(-1))==(-1));}
 {current="global/restore";ProbabilityDistributions::randomGenerator=original;}
 {current="nth/defined-negative-order";check((Calculus::derivativeNth(noneF,-1,noneX,2,2,1e-5,12))==(0));}
 {current="nth/defined-existing-NaN-order";check(Double::isNaN(Calculus::derivativeNth(noneF,Double::NaN,noneX,2,2,1e-5,12)));}
 {current="callback/defined-NaN/0";check(Double::isNaN(Calculus::forwardDifference(noneF,counterArgument)));}
 {current="callback/exactly-once/0";check((counter->calls)==(1));}
 {current="callback/defined-NaN/1";check(Double::isNaN(Calculus::backwardDifference(noneF,counterArgument)));}
 {current="callback/exactly-once/1";check((counter->calls)==(2));}
 {current="callback/defined-NaN/2";check(Double::isNaN(Calculus::forwardDifference(noneF,.25,counterArgument)));}
 {current="callback/exactly-once/2";check((counter->calls)==(3));}
 {current="callback/defined-NaN/3";check(Double::isNaN(Calculus::backwardDifference(noneF,.25,counterArgument)));}
 {current="callback/exactly-once/3";check((counter->calls)==(4));}
 return checks;
}
#endif
