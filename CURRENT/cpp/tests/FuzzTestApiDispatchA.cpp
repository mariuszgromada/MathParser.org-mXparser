/*
 * @(#)FuzzTestApiDispatchA.cpp        6.2.0    2026-12-01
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

    static bool calculateSample(ApiFixture& fixture, Json& observation) {
        const auto expression = fixture.argument<ExpressionPtr>(0);
        const auto cancellation = fixture.argument<int>(1);
        Array inputs{describe(expression), cancellation};
        observation["arguments"] = inputs;
        observation["phase"] = "call";
        const double result = EvaluationContext::calculateNumerical(expression, [&] {
            observation["invoked"] = true;
            return EvaluationContext::current().calculateSample(expression, cancellation);
        });
        return fixture.finish(inputs, observedNumber(result), nullptr, observation);
    }

    static bool standalone(ApiFixture& fixture, Json& observation, const Array& inputs, bool allowStandalone) {
        observation["arguments"] = inputs;
        observation["phase"] = "call";
        observation["invoked"] = true;
        auto work = EvaluationContext::numericalWork(fixture.standalone, allowStandalone);
        return fixture.finish(inputs, describe(work), nullptr, observation);
    }

    static bool standaloneDefault(ApiFixture& fixture, Json& observation) {
        return standalone(fixture, observation, {}, true);
    }

    static bool standaloneWhenAllowed(ApiFixture& fixture, Json& observation) {
        const bool allowStandalone = fixture.argument<bool>(0);
        return standalone(fixture, observation, {allowStandalone}, allowStandalone);
    }

    // The catalog identity is followed by the exact overload selected in the C++ public headers.
    void registerMethodsA(ApiTable& table) {

        // Argument
        addApi(table, "Argument#addArguments([Lorg/mariuszgromada/math/mxparser/Argument;)V",
            static_cast<void (Argument::*)(const ListPtr<ArgumentPtr> &)>(&Argument::addArguments));
        addApi(table, "Argument#addConstants(Ljava/util/List;)V",
            static_cast<void (Argument::*)(const ListPtr<ConstantPtr> &)>(&Argument::addConstants));
        addApi(table, "Argument#addConstants([Lorg/mariuszgromada/math/mxparser/Constant;)V",
            static_cast<void (Argument::*)(const ListPtr<ConstantPtr> &)>(&Argument::addConstants));
        addApi(table, "Argument#addDefinitions([Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)V",
            static_cast<void (Argument::*)(const ListPtr<PrimitiveElementPtr> &)>(&Argument::addDefinitions));
        addApi(table, "Argument#addFunctions([Lorg/mariuszgromada/math/mxparser/Function;)V",
            static_cast<void (Argument::*)(const ListPtr<FunctionPtr> &)>(&Argument::addFunctions));
        addApi(table, "Argument#checkSyntax()Z",
            static_cast<bool (Argument::*)()>(&Argument::checkSyntax));
        addApi(table, "Argument#clone()Lorg/mariuszgromada/math/mxparser/Argument;",
            static_cast<ArgumentPtr (Argument::*)()>(&Argument::clone));
        addApi(table, "Argument#cloneForThreadSafe()Lorg/mariuszgromada/math/mxparser/Argument;",
            static_cast<ArgumentPtr (Argument::*)()>(&Argument::cloneForThreadSafe));
        addApi(table, "Argument#defineArgument(Ljava/lang/String;D)V",
            static_cast<void (Argument::*)(const StringPtr &, double)>(&Argument::defineArgument));
        addApi(table, "Argument#defineArguments([Ljava/lang/String;)V",
            static_cast<void (Argument::*)(const ListPtr<StringPtr> &)>(&Argument::defineArguments));
        addApi(table, "Argument#defineConstant(Ljava/lang/String;D)V",
            static_cast<void (Argument::*)(const StringPtr &, double)>(&Argument::defineConstant));
        addApi(table, "Argument#defineFunction(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)V",
            static_cast<void (Argument::*)(const StringPtr &, const StringPtr &, const ListPtr<StringPtr> &)>(&Argument::defineFunction));
        addApi(table, "Argument#getArgument(I)Lorg/mariuszgromada/math/mxparser/Argument;",
            static_cast<ArgumentPtr (Argument::*)(int) const>(&Argument::getArgument));
        addApi(table, "Argument#getArgument(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/Argument;",
            static_cast<ArgumentPtr (Argument::*)(const StringPtr &) const>(&Argument::getArgument));
        addApi(table, "Argument#getArgumentBodyType()I",
            static_cast<int (Argument::*)() const>(&Argument::getArgumentBodyType));
        addApi(table, "Argument#getArgumentExpressionString()Ljava/lang/String;",
            static_cast<StringPtr (Argument::*)() const>(&Argument::getArgumentExpressionString));
        addApi(table, "Argument#getArgumentIndex(Ljava/lang/String;)I",
            static_cast<int (Argument::*)(const StringPtr &) const>(&Argument::getArgumentIndex));
        addApi(table, "Argument#getArgumentName()Ljava/lang/String;",
            static_cast<StringPtr (Argument::*)() const>(&Argument::getArgumentName));
        addApi(table, "Argument#getArgumentType()I",
            static_cast<int (Argument::*)() const>(&Argument::getArgumentType));
        addApi(table, "Argument#getArgumentValue()D",
            static_cast<double (Argument::*)()>(&Argument::getArgumentValue));
        addApi(table, "Argument#getArgumentValue(Lorg/mariuszgromada/math/mxparser/CalcStepsRegister;)D",
            static_cast<double (Argument::*)(const CalcStepsRegisterPtr &)>(&Argument::getArgumentValue));
        addApi(table, "Argument#getArgumentValueWithCancel(I)D",
            static_cast<double (Argument::*)(int)>(&Argument::getArgumentValueWithCancel));
        addApi(table, "Argument#getArgumentValueWithCancel(Lorg/mariuszgromada/math/mxparser/CalcStepsRegister;I)D",
            static_cast<double (Argument::*)(const CalcStepsRegisterPtr &, int)>(&Argument::getArgumentValueWithCancel));
        addApi(table, "Argument#getArgumentsNumber()I",
            static_cast<int (Argument::*)() const>(&Argument::getArgumentsNumber));
        addApi(table, "Argument#getComputingTime()D",
            static_cast<double (Argument::*)() const>(&Argument::getComputingTime));
        addApi(table, "Argument#getConstant(I)Lorg/mariuszgromada/math/mxparser/Constant;",
            static_cast<ConstantPtr (Argument::*)(int) const>(&Argument::getConstant));
        addApi(table, "Argument#getConstant(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/Constant;",
            static_cast<ConstantPtr (Argument::*)(const StringPtr &) const>(&Argument::getConstant));
        addApi(table, "Argument#getConstantIndex(Ljava/lang/String;)I",
            static_cast<int (Argument::*)(const StringPtr &) const>(&Argument::getConstantIndex));
        addApi(table, "Argument#getConstantsNumber()I",
            static_cast<int (Argument::*)() const>(&Argument::getConstantsNumber));
        addApi(table, "Argument#getDescription()Ljava/lang/String;",
            static_cast<StringPtr (Argument::*)() const>(&Argument::getDescription));
        addApi(table, "Argument#getErrorMessage()Ljava/lang/String;",
            static_cast<StringPtr (Argument::*)() const>(&Argument::getErrorMessage));
        addApi(table, "Argument#getFunction(I)Lorg/mariuszgromada/math/mxparser/Function;",
            static_cast<FunctionPtr (Argument::*)(int) const>(&Argument::getFunction));
        addApi(table, "Argument#getFunction(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/Function;",
            static_cast<FunctionPtr (Argument::*)(const StringPtr &) const>(&Argument::getFunction));
        addApi(table, "Argument#getFunctionIndex(Ljava/lang/String;)I",
            static_cast<int (Argument::*)(const StringPtr &) const>(&Argument::getFunctionIndex));
        addApi(table, "Argument#getFunctionsNumber()I",
            static_cast<int (Argument::*)() const>(&Argument::getFunctionsNumber));
        addApi(table, "Argument#getRecursiveMode()Z",
            static_cast<bool (Argument::*)() const>(&Argument::getRecursiveMode));
        addApi(table, "Argument#getVerboseMode()Z",
            static_cast<bool (Argument::*)() const>(&Argument::getVerboseMode));
        addApi(table, "Argument#removeAllArguments()V",
            static_cast<void (Argument::*)()>(&Argument::removeAllArguments));
        addApi(table, "Argument#removeAllConstants()V",
            static_cast<void (Argument::*)()>(&Argument::removeAllConstants));
        addApi(table, "Argument#removeAllFunctions()V",
            static_cast<void (Argument::*)()>(&Argument::removeAllFunctions));
        addApi(table, "Argument#removeArguments([Ljava/lang/String;)V",
            static_cast<void (Argument::*)(const ListPtr<StringPtr> &)>(&Argument::removeArguments));
        addApi(table, "Argument#removeArguments([Lorg/mariuszgromada/math/mxparser/Argument;)V",
            static_cast<void (Argument::*)(const ListPtr<ArgumentPtr> &)>(&Argument::removeArguments));
        addApi(table, "Argument#removeConstants([Ljava/lang/String;)V",
            static_cast<void (Argument::*)(const ListPtr<StringPtr> &)>(&Argument::removeConstants));
        addApi(table, "Argument#removeConstants([Lorg/mariuszgromada/math/mxparser/Constant;)V",
            static_cast<void (Argument::*)(const ListPtr<ConstantPtr> &)>(&Argument::removeConstants));
        addApi(table, "Argument#removeDefinitions([Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)V",
            static_cast<void (Argument::*)(const ListPtr<PrimitiveElementPtr> &)>(&Argument::removeDefinitions));
        addApi(table, "Argument#removeFunctions([Ljava/lang/String;)V",
            static_cast<void (Argument::*)(const ListPtr<StringPtr> &)>(&Argument::removeFunctions));
        addApi(table, "Argument#removeFunctions([Lorg/mariuszgromada/math/mxparser/Function;)V",
            static_cast<void (Argument::*)(const ListPtr<FunctionPtr> &)>(&Argument::removeFunctions));
        addApi(table, "Argument#setArgumentExpressionString(Ljava/lang/String;)V",
            static_cast<void (Argument::*)(const StringPtr &)>(&Argument::setArgumentExpressionString));
        addApi(table, "Argument#setArgumentName(Ljava/lang/String;)V",
            static_cast<void (Argument::*)(const StringPtr &)>(&Argument::setArgumentName));
        addApi(table, "Argument#setArgumentValue(D)V",
            static_cast<void (Argument::*)(double)>(&Argument::setArgumentValue));
        addApi(table, "Argument#setDescription(Ljava/lang/String;)V",
            static_cast<void (Argument::*)(const StringPtr &)>(&Argument::setDescription));
        addApi(table, "Argument#setSilentMode()V",
            static_cast<void (Argument::*)()>(&Argument::setSilentMode));
        addApi(table, "Argument#setVerboseMode()V",
            static_cast<void (Argument::*)()>(&Argument::setVerboseMode));

        // CalcStepsRegister
        addApi(table, "CalcStepsRegister#consolePrint()V",
            static_cast<void (CalcStepsRegister::*)() const>(&CalcStepsRegister::consolePrint));
        addApi(table, "CalcStepsRegister#toString()Ljava/lang/String;",
            static_cast<StringPtr (CalcStepsRegister::*)() const>(&CalcStepsRegister::toString));

        // Constant
        addApi(table, "Constant#cloneForThreadSafe()Lorg/mariuszgromada/math/mxparser/Constant;",
            static_cast<ConstantPtr (Constant::*)()>(&Constant::cloneForThreadSafe));
        addApi(table, "Constant#getConstantName()Ljava/lang/String;",
            static_cast<StringPtr (Constant::*)()>(&Constant::getConstantName));
        addApi(table, "Constant#getConstantValue()D",
            static_cast<double (Constant::*)() const>(&Constant::getConstantValue));
        addApi(table, "Constant#getDescription()Ljava/lang/String;",
            static_cast<StringPtr (Constant::*)()>(&Constant::getDescription));
        addApi(table, "Constant#getErrorMessage()Ljava/lang/String;",
            static_cast<StringPtr (Constant::*)()>(&Constant::getErrorMessage));
        addApi(table, "Constant#getSyntaxStatus()Z",
            static_cast<bool (Constant::*)() const>(&Constant::getSyntaxStatus));
        addApi(table, "Constant#setConstantName(Ljava/lang/String;)V",
            static_cast<void (Constant::*)(const StringPtr &)>(&Constant::setConstantName));
        addApi(table, "Constant#setConstantValue(D)V",
            static_cast<void (Constant::*)(double)>(&Constant::setConstantValue));
        addApi(table, "Constant#setDescription(Ljava/lang/String;)V",
            static_cast<void (Constant::*)(const StringPtr &)>(&Constant::setDescription));

        // EvaluationContext
        addApi(table, "EvaluationContext#calculateNumerical(Lorg/mariuszgromada/math/mxparser/Expression;Ljava/util/function/DoubleSupplier;)D",
            static_cast<double (*)(const ExpressionPtr &, const std::function<double ()> &)>(&EvaluationContext::calculateNumerical));
        addApi(table, "EvaluationContext#calculateNumericalValues(Lorg/mariuszgromada/math/mxparser/Expression;Ljava/util/function/Supplier;)[D",
            static_cast<wrapper::ArrayPtr<double> (*)(const ExpressionPtr &, const std::function<wrapper::ArrayPtr<double> ()> &)>(&EvaluationContext::calculateNumericalValues));
        addApiAdapter(table, "EvaluationContext#calculateSample(Lorg/mariuszgromada/math/mxparser/Expression;I)D",
            calculateSample);
        addApi(table, "EvaluationContext#consumeNumericalWork(J)Z",
            static_cast<bool (*)(Long)>(&EvaluationContext::consumeNumericalWork));
        addApi(table, "EvaluationContext#consumeWork(J)V",
            static_cast<void (EvaluationContext::*)(Long)>(&EvaluationContext::consumeWork));
        addApi(table, "EvaluationContext#current()Lorg/mariuszgromada/math/mxparser/EvaluationContext;",
            &EvaluationContext::current);
        addApi(table, "EvaluationContext#hasActiveOperation()Z",
            static_cast<bool (*)()>(&EvaluationContext::hasActiveOperation));
        addApi(table, "EvaluationContext#limitWorkSize(I)I",
            static_cast<int (EvaluationContext::*)(int) const>(&EvaluationContext::limitWorkSize));
        addApiAdapter(table, "EvaluationContext#numericalWork()Lorg/mariuszgromada/math/mxparser/EvaluationContext;",
            standaloneDefault);
        addApiAdapter(table, "EvaluationContext#numericalWork(Z)Lorg/mariuszgromada/math/mxparser/EvaluationContext;",
            standaloneWhenAllowed);
        addApi(table, "EvaluationContext#reserveNumericalWorkBlock(I)I",
            static_cast<int (EvaluationContext::*)(int)>(&EvaluationContext::reserveNumericalWorkBlock));
        addApi(table, "EvaluationContext#tryConsumeNumericalWork(J)Z",
            static_cast<bool (EvaluationContext::*)(Long)>(&EvaluationContext::tryConsumeNumericalWork));

        // Expression
        addApi(table, "Expression#addArguments([Lorg/mariuszgromada/math/mxparser/Argument;)V",
            static_cast<void (Expression::*)(const ListPtr<ArgumentPtr> &)>(&Expression::addArguments));
        addApi(table, "Expression#addConstants(Ljava/util/List;)V",
            static_cast<void (Expression::*)(const ListPtr<ConstantPtr> &)>(&Expression::addConstants));
        addApi(table, "Expression#addConstants([Lorg/mariuszgromada/math/mxparser/Constant;)V",
            static_cast<void (Expression::*)(const ListPtr<ConstantPtr> &)>(&Expression::addConstants));
        addApi(table, "Expression#addDefinitions([Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)V",
            static_cast<void (Expression::*)(const ListPtr<PrimitiveElementPtr> &)>(&Expression::addDefinitions));
        addApi(table, "Expression#addFunctions([Lorg/mariuszgromada/math/mxparser/Function;)V",
            static_cast<void (Expression::*)(const ListPtr<FunctionPtr> &)>(&Expression::addFunctions));
        addApi(table, "Expression#calculate()D",
            static_cast<double (Expression::*)()>(&Expression::calculate));
        addApi(table, "Expression#calculate(Lorg/mariuszgromada/math/mxparser/CalcStepsRegister;)D",
            static_cast<double (Expression::*)(const CalcStepsRegisterPtr &)>(&Expression::calculate));
        addApi(table, "Expression#calculateWithCancel(I)D",
            static_cast<double (Expression::*)(int)>(&Expression::calculateWithCancel));
        addApi(table, "Expression#calculateWithCancel(Lorg/mariuszgromada/math/mxparser/CalcStepsRegister;I)D",
            static_cast<double (Expression::*)(const CalcStepsRegisterPtr &, int)>(&Expression::calculateWithCancel));
        addApi(table, "Expression#checkIfAttemptToFixExpStrMode()Z",
            static_cast<bool (Expression::*)() const>(&Expression::checkIfAttemptToFixExpStrMode));
        addApi(table, "Expression#checkIfImpliedMultiplicationMode()Z",
            static_cast<bool (Expression::*)() const>(&Expression::checkIfImpliedMultiplicationMode));
        addApi(table, "Expression#checkIfUnicodeBuiltinKeyWordsMode()Z",
            static_cast<bool (Expression::*)() const>(&Expression::checkIfUnicodeBuiltinKeyWordsMode));
        addApi(table, "Expression#checkLexSyntax()Z",
            static_cast<bool (Expression::*)()>(&Expression::checkLexSyntax));
        addApi(table, "Expression#checkSyntax()Z",
            static_cast<bool (Expression::*)()>(&Expression::checkSyntax));
        addApi(table, "Expression#clearDescription()V",
            static_cast<void (Expression::*)()>(&Expression::clearDescription));
        addApi(table, "Expression#clearExpressionString()V",
            static_cast<void (Expression::*)()>(&Expression::clearExpressionString));
        addApi(table, "Expression#cloneForThreadSafe()Lorg/mariuszgromada/math/mxparser/Expression;",
            static_cast<ExpressionPtr (Expression::*)()>(&Expression::cloneForThreadSafe));
        addApi(table, "Expression#consolePrintCopyOfInitialTokens()V",
            static_cast<void (Expression::*)()>(&Expression::consolePrintCopyOfInitialTokens));
        addApi(table, "Expression#defineArgument(Ljava/lang/String;D)V",
            static_cast<void (Expression::*)(const StringPtr &, double)>(&Expression::defineArgument));
        addApi(table, "Expression#defineArguments([Ljava/lang/String;)V",
            static_cast<void (Expression::*)(const ListPtr<StringPtr> &)>(&Expression::defineArguments));
        addApi(table, "Expression#defineConstant(Ljava/lang/String;D)V",
            static_cast<void (Expression::*)(const StringPtr &, double)>(&Expression::defineConstant));
        addApi(table, "Expression#defineFunction(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)V",
            static_cast<void (Expression::*)(const StringPtr &, const StringPtr &, const ListPtr<StringPtr> &)>(&Expression::defineFunction));
        addApi(table, "Expression#disableAttemptToFixExpStrMode()V",
            static_cast<void (Expression::*)()>(&Expression::disableAttemptToFixExpStrMode));
        addApi(table, "Expression#disableImpliedMultiplicationMode()V",
            static_cast<void (Expression::*)()>(&Expression::disableImpliedMultiplicationMode));
        addApi(table, "Expression#disableUnicodeBuiltinKeyWordsMode()V",
            static_cast<void (Expression::*)()>(&Expression::disableUnicodeBuiltinKeyWordsMode));
        addApi(table, "Expression#enableAttemptToFixExpStrMode()V",
            static_cast<void (Expression::*)()>(&Expression::enableAttemptToFixExpStrMode));
        addApi(table, "Expression#enableImpliedMultiplicationMode()V",
            static_cast<void (Expression::*)()>(&Expression::enableImpliedMultiplicationMode));
        addApi(table, "Expression#enableUnicodeBuiltinKeyWordsMode()V",
            static_cast<void (Expression::*)()>(&Expression::enableUnicodeBuiltinKeyWordsMode));
        addApi(table, "Expression#getArgument(I)Lorg/mariuszgromada/math/mxparser/Argument;",
            static_cast<ArgumentPtr (Expression::*)(int) const>(&Expression::getArgument));
        addApi(table, "Expression#getArgument(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/Argument;",
            static_cast<ArgumentPtr (Expression::*)(const StringPtr &) const>(&Expression::getArgument));
        addApi(table, "Expression#getArgumentIndex(Ljava/lang/String;)I",
            static_cast<int (Expression::*)(const StringPtr &) const>(&Expression::getArgumentIndex));
        addApi(table, "Expression#getArgumentValue(Ljava/lang/String;)D",
            static_cast<double (Expression::*)(const StringPtr &)>(&Expression::getArgumentValue));
        addApi(table, "Expression#getArgumentsNumber()I",
            static_cast<int (Expression::*)() const>(&Expression::getArgumentsNumber));
        addApi(table, "Expression#getCanonicalExpressionString()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getCanonicalExpressionString));
        addApi(table, "Expression#getComputingTime()D",
            static_cast<double (Expression::*)() const>(&Expression::getComputingTime));
        addApi(table, "Expression#getConstant(I)Lorg/mariuszgromada/math/mxparser/Constant;",
            static_cast<ConstantPtr (Expression::*)(int) const>(&Expression::getConstant));
        addApi(table, "Expression#getConstant(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/Constant;",
            static_cast<ConstantPtr (Expression::*)(const StringPtr &) const>(&Expression::getConstant));
        addApi(table, "Expression#getConstantIndex(Ljava/lang/String;)I",
            static_cast<int (Expression::*)(const StringPtr &) const>(&Expression::getConstantIndex));
        addApi(table, "Expression#getConstantsNumber()I",
            static_cast<int (Expression::*)() const>(&Expression::getConstantsNumber));
        addApi(table, "Expression#getCopyOfInitialTokens()Ljava/util/List;",
            static_cast<ListPtr<TokenPtr> (Expression::*)()>(&Expression::getCopyOfInitialTokens));
        addApi(table, "Expression#getDescription()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getDescription));
        addApi(table, "Expression#getErrorMessage()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)() const>(&Expression::getErrorMessage));
        addApi(table, "Expression#getExpressionAsLaTeX()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getExpressionAsLaTeX));
        addApi(table, "Expression#getExpressionAsMathJSON()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getExpressionAsMathJSON));
        addApi(table, "Expression#getExpressionString()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getExpressionString));
        addApi(table, "Expression#getFunction(I)Lorg/mariuszgromada/math/mxparser/Function;",
            static_cast<FunctionPtr (Expression::*)(int) const>(&Expression::getFunction));
        addApi(table, "Expression#getFunction(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/Function;",
            static_cast<FunctionPtr (Expression::*)(const StringPtr &) const>(&Expression::getFunction));
        addApi(table, "Expression#getFunctionIndex(Ljava/lang/String;)I",
            static_cast<int (Expression::*)(const StringPtr &) const>(&Expression::getFunctionIndex));
        addApi(table, "Expression#getFunctionsNumber()I",
            static_cast<int (Expression::*)() const>(&Expression::getFunctionsNumber));
        addApi(table, "Expression#getHelp()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getHelp));
        addApi(table, "Expression#getHelp(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &)>(&Expression::getHelp));
        addApi(table, "Expression#getHelp(Ljava/lang/String;ZZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &, bool, bool, const StringPtr &)>(&Expression::getHelp));
        addApi(table, "Expression#getHelp(ZZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(bool, bool, const StringPtr &)>(&Expression::getHelp));
        addApi(table, "Expression#getHelpAsCsv()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getHelpAsCsv));
        addApi(table, "Expression#getHelpAsCsv(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &)>(&Expression::getHelpAsCsv));
        addApi(table, "Expression#getHelpAsCsv(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Z)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &, const StringPtr &, const StringPtr &, bool)>(&Expression::getHelpAsCsv));
        addApi(table, "Expression#getHelpAsCsv(Ljava/lang/String;Ljava/lang/String;Z)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &, const StringPtr &, bool)>(&Expression::getHelpAsCsv));
        addApi(table, "Expression#getHelpAsHtmlTable()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getHelpAsHtmlTable));
        addApi(table, "Expression#getHelpAsHtmlTable(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &)>(&Expression::getHelpAsHtmlTable));
        addApi(table, "Expression#getHelpAsHtmlTable(Ljava/lang/String;ZZZLjava/lang/String;Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &, bool, bool, bool, const StringPtr &, const StringPtr &)>(&Expression::getHelpAsHtmlTable));
        addApi(table, "Expression#getHelpAsHtmlTable(ZZZLjava/lang/String;Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(bool, bool, bool, const StringPtr &, const StringPtr &)>(&Expression::getHelpAsHtmlTable));
        addApi(table, "Expression#getHelpAsJson()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getHelpAsJson));
        addApi(table, "Expression#getHelpAsJson(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &)>(&Expression::getHelpAsJson));
        addApi(table, "Expression#getHelpAsJson(Ljava/lang/String;ZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &, bool, const StringPtr &)>(&Expression::getHelpAsJson));
        addApi(table, "Expression#getHelpAsJson(ZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(bool, const StringPtr &)>(&Expression::getHelpAsJson));
        addApi(table, "Expression#getHelpAsMarkdownTable()Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)()>(&Expression::getHelpAsMarkdownTable));
        addApi(table, "Expression#getHelpAsMarkdownTable(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &)>(&Expression::getHelpAsMarkdownTable));
        addApi(table, "Expression#getHelpAsMarkdownTable(Ljava/lang/String;ZZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(const StringPtr &, bool, bool, const StringPtr &)>(&Expression::getHelpAsMarkdownTable));
        addApi(table, "Expression#getHelpAsMarkdownTable(ZZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (Expression::*)(bool, bool, const StringPtr &)>(&Expression::getHelpAsMarkdownTable));
        addApi(table, "Expression#getKeyWords()Ljava/util/List;",
            static_cast<ListPtr<KeyWordPtr> (Expression::*)()>(&Expression::getKeyWords));
        addApi(table, "Expression#getKeyWords(Ljava/lang/String;)Ljava/util/List;",
            static_cast<ListPtr<KeyWordPtr> (Expression::*)(const StringPtr &)>(&Expression::getKeyWords));
        addApi(table, "Expression#getMissingUserDefinedArguments()[Ljava/lang/String;",
            static_cast<ArrayPtr<StringPtr> (Expression::*)()>(&Expression::getMissingUserDefinedArguments));
        addApi(table, "Expression#getMissingUserDefinedFunctions()[Ljava/lang/String;",
            static_cast<ArrayPtr<StringPtr> (Expression::*)()>(&Expression::getMissingUserDefinedFunctions));
        addApi(table, "Expression#getMissingUserDefinedUnits()[Ljava/lang/String;",
            static_cast<ArrayPtr<StringPtr> (Expression::*)()>(&Expression::getMissingUserDefinedUnits));
        addApi(table, "Expression#getRecursiveMode()Z",
            static_cast<bool (Expression::*)() const>(&Expression::getRecursiveMode));
        addApi(table, "Expression#getSyntaxStatus()Z",
            static_cast<bool (Expression::*)() const>(&Expression::getSyntaxStatus));
        addApi(table, "Expression#getVerboseMode()Z",
            static_cast<bool (Expression::*)() const>(&Expression::getVerboseMode));
        addApi(table, "Expression#removeAllArguments()V",
            static_cast<void (Expression::*)()>(&Expression::removeAllArguments));
        addApi(table, "Expression#removeAllConstants()V",
            static_cast<void (Expression::*)()>(&Expression::removeAllConstants));
        addApi(table, "Expression#removeAllFunctions()V",
            static_cast<void (Expression::*)()>(&Expression::removeAllFunctions));
        addApi(table, "Expression#removeArguments([Ljava/lang/String;)V",
            static_cast<void (Expression::*)(const ListPtr<StringPtr> &)>(&Expression::removeArguments));
        addApi(table, "Expression#removeArguments([Lorg/mariuszgromada/math/mxparser/Argument;)V",
            static_cast<void (Expression::*)(const ListPtr<ArgumentPtr> &)>(&Expression::removeArguments));
        addApi(table, "Expression#removeConstants([Ljava/lang/String;)V",
            static_cast<void (Expression::*)(const ListPtr<StringPtr> &)>(&Expression::removeConstants));
        addApi(table, "Expression#removeConstants([Lorg/mariuszgromada/math/mxparser/Constant;)V",
            static_cast<void (Expression::*)(const ListPtr<ConstantPtr> &)>(&Expression::removeConstants));
        addApi(table, "Expression#removeDefinitions([Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)V",
            static_cast<void (Expression::*)(const ListPtr<PrimitiveElementPtr> &)>(&Expression::removeDefinitions));
        addApi(table, "Expression#removeFunctions([Ljava/lang/String;)V",
            static_cast<void (Expression::*)(const ListPtr<StringPtr> &)>(&Expression::removeFunctions));
        addApi(table, "Expression#removeFunctions([Lorg/mariuszgromada/math/mxparser/Function;)V",
            static_cast<void (Expression::*)(const ListPtr<FunctionPtr> &)>(&Expression::removeFunctions));
        addApi(table, "Expression#setArgumentValue(Ljava/lang/String;D)V",
            static_cast<void (Expression::*)(const StringPtr &, double)>(&Expression::setArgumentValue));
        addApi(table, "Expression#setDescription(Ljava/lang/String;)V",
            static_cast<void (Expression::*)(const StringPtr &)>(&Expression::setDescription));
        addApi(table, "Expression#setExpressionString(Ljava/lang/String;)V",
            static_cast<void (Expression::*)(const StringPtr &)>(&Expression::setExpressionString));
        addApi(table, "Expression#setSilentMode()V",
            static_cast<void (Expression::*)()>(&Expression::setSilentMode));
        addApi(table, "Expression#setVerboseMode()V",
            static_cast<void (Expression::*)()>(&Expression::setVerboseMode));

        // Function
        addApi(table, "Function#addArguments([Lorg/mariuszgromada/math/mxparser/Argument;)V",
            static_cast<void (Function::*)(const ListPtr<ArgumentPtr> &)>(&Function::addArguments));
        addApi(table, "Function#addConstants(Ljava/util/List;)V",
            static_cast<void (Function::*)(const ListPtr<ConstantPtr> &)>(&Function::addConstants));
        addApi(table, "Function#addConstants([Lorg/mariuszgromada/math/mxparser/Constant;)V",
            static_cast<void (Function::*)(const ListPtr<ConstantPtr> &)>(&Function::addConstants));
        addApi(table, "Function#addDefinitions([Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)V",
            static_cast<void (Function::*)(const ListPtr<PrimitiveElementPtr> &)>(&Function::addDefinitions));
        addApi(table, "Function#addFunctions([Lorg/mariuszgromada/math/mxparser/Function;)V",
            static_cast<void (Function::*)(const ListPtr<FunctionPtr> &)>(&Function::addFunctions));
        addApi(table, "Function#calculate()D",
            static_cast<double (Function::*)()>(&Function::calculate));
        addApi(table, "Function#calculate(Lorg/mariuszgromada/math/mxparser/CalcStepsRegister;)D",
            static_cast<double (Function::*)(const CalcStepsRegisterPtr &)>(&Function::calculate));
        addApi(table, "Function#calculate([D)D",
            static_cast<double (Function::*)(const ListPtr<double> &)>(&Function::calculate));
        addApi(table, "Function#calculate([Lorg/mariuszgromada/math/mxparser/Argument;)D",
            static_cast<double (Function::*)(const ListPtr<ArgumentPtr> &)>(&Function::calculate));
        addApi(table, "Function#calculateWithCancel(I)D",
            static_cast<double (Function::*)(int)>(&Function::calculateWithCancel));
        addApi(table, "Function#calculateWithCancel(Lorg/mariuszgromada/math/mxparser/CalcStepsRegister;I)D",
            static_cast<double (Function::*)(const CalcStepsRegisterPtr &, int)>(&Function::calculateWithCancel));
        addApi(table, "Function#calculateWithCancel([DI)D",
            static_cast<double (Function::*)(const ListPtr<double> &, int)>(&Function::calculateWithCancel));
        addApi(table, "Function#calculateWithCancel([Lorg/mariuszgromada/math/mxparser/Argument;I)D",
            static_cast<double (Function::*)(const ListPtr<ArgumentPtr> &, int)>(&Function::calculateWithCancel));
        addApi(table, "Function#checkSyntax()Z",
            static_cast<bool (Function::*)()>(&Function::checkSyntax));
        addApi(table, "Function#cloneForThreadSafe()Lorg/mariuszgromada/math/mxparser/Function;",
            static_cast<FunctionPtr (Function::*)()>(&Function::cloneForThreadSafe));
        addApi(table, "Function#defineArgument(Ljava/lang/String;D)V",
            static_cast<void (Function::*)(const StringPtr &, double)>(&Function::defineArgument));
        addApi(table, "Function#defineArguments([Ljava/lang/String;)V",
            static_cast<void (Function::*)(const ListPtr<StringPtr> &)>(&Function::defineArguments));
        addApi(table, "Function#defineConstant(Ljava/lang/String;D)V",
            static_cast<void (Function::*)(const StringPtr &, double)>(&Function::defineConstant));
        addApi(table, "Function#defineFunction(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)V",
            static_cast<void (Function::*)(const StringPtr &, const StringPtr &, const ListPtr<StringPtr> &)>(&Function::defineFunction));
        addApi(table, "Function#getArgument(I)Lorg/mariuszgromada/math/mxparser/Argument;",
            static_cast<ArgumentPtr (Function::*)(int) const>(&Function::getArgument));
        addApi(table, "Function#getArgument(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/Argument;",
            static_cast<ArgumentPtr (Function::*)(const StringPtr &) const>(&Function::getArgument));
        addApi(table, "Function#getArgumentIndex(Ljava/lang/String;)I",
            static_cast<int (Function::*)(const StringPtr &) const>(&Function::getArgumentIndex));
        addApi(table, "Function#getArgumentsNumber()I",
            static_cast<int (Function::*)() const>(&Function::getArgumentsNumber));
        addApi(table, "Function#getComputingTime()D",
            static_cast<double (Function::*)() const>(&Function::getComputingTime));
        addApi(table, "Function#getConstant(I)Lorg/mariuszgromada/math/mxparser/Constant;",
            static_cast<ConstantPtr (Function::*)(int) const>(&Function::getConstant));
        addApi(table, "Function#getConstant(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/Constant;",
            static_cast<ConstantPtr (Function::*)(const StringPtr &) const>(&Function::getConstant));
        addApi(table, "Function#getConstantIndex(Ljava/lang/String;)I",
            static_cast<int (Function::*)(const StringPtr &) const>(&Function::getConstantIndex));
        addApi(table, "Function#getConstantsNumber()I",
            static_cast<int (Function::*)() const>(&Function::getConstantsNumber));
        addApi(table, "Function#getDescription()Ljava/lang/String;",
            static_cast<StringPtr (Function::*)() const>(&Function::getDescription));
        addApi(table, "Function#getErrorMessage()Ljava/lang/String;",
            static_cast<StringPtr (Function::*)() const>(&Function::getErrorMessage));
        addApi(table, "Function#getFunction(I)Lorg/mariuszgromada/math/mxparser/Function;",
            static_cast<FunctionPtr (Function::*)(int) const>(&Function::getFunction));
        addApi(table, "Function#getFunction(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/Function;",
            static_cast<FunctionPtr (Function::*)(const StringPtr &) const>(&Function::getFunction));
        addApi(table, "Function#getFunctionBodyType()I",
            static_cast<int (Function::*)() const>(&Function::getFunctionBodyType));
        addApi(table, "Function#getFunctionExpressionString()Ljava/lang/String;",
            static_cast<StringPtr (Function::*)() const>(&Function::getFunctionExpressionString));
        addApi(table, "Function#getFunctionIndex(Ljava/lang/String;)I",
            static_cast<int (Function::*)(const StringPtr &) const>(&Function::getFunctionIndex));
        addApi(table, "Function#getFunctionName()Ljava/lang/String;",
            static_cast<StringPtr (Function::*)() const>(&Function::getFunctionName));
        addApi(table, "Function#getFunctionsNumber()I",
            static_cast<int (Function::*)()>(&Function::getFunctionsNumber));
        addApi(table, "Function#getParameterName(I)Ljava/lang/String;",
            static_cast<StringPtr (Function::*)(int) const>(&Function::getParameterName));
        addApi(table, "Function#getParametersNumber()I",
            static_cast<int (Function::*)() const>(&Function::getParametersNumber));
        addApi(table, "Function#getRecursiveMode()Z",
            static_cast<bool (Function::*)() const>(&Function::getRecursiveMode));
        addApi(table, "Function#getVerboseMode()Z",
            static_cast<bool (Function::*)() const>(&Function::getVerboseMode));
        addApi(table, "Function#removeAllArguments()V",
            static_cast<void (Function::*)()>(&Function::removeAllArguments));
        addApi(table, "Function#removeAllConstants()V",
            static_cast<void (Function::*)()>(&Function::removeAllConstants));
        addApi(table, "Function#removeAllFunctions()V",
            static_cast<void (Function::*)()>(&Function::removeAllFunctions));
        addApi(table, "Function#removeArguments([Ljava/lang/String;)V",
            static_cast<void (Function::*)(const ListPtr<StringPtr> &)>(&Function::removeArguments));
        addApi(table, "Function#removeArguments([Lorg/mariuszgromada/math/mxparser/Argument;)V",
            static_cast<void (Function::*)(const ListPtr<ArgumentPtr> &)>(&Function::removeArguments));
        addApi(table, "Function#removeConstants([Ljava/lang/String;)V",
            static_cast<void (Function::*)(const ListPtr<StringPtr> &)>(&Function::removeConstants));
        addApi(table, "Function#removeConstants([Lorg/mariuszgromada/math/mxparser/Constant;)V",
            static_cast<void (Function::*)(const ListPtr<ConstantPtr> &)>(&Function::removeConstants));
        addApi(table, "Function#removeDefinitions([Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)V",
            static_cast<void (Function::*)(const ListPtr<PrimitiveElementPtr> &)>(&Function::removeDefinitions));
        addApi(table, "Function#removeFunctions([Ljava/lang/String;)V",
            static_cast<void (Function::*)(const ListPtr<StringPtr> &)>(&Function::removeFunctions));
        addApi(table, "Function#removeFunctions([Lorg/mariuszgromada/math/mxparser/Function;)V",
            static_cast<void (Function::*)(const ListPtr<FunctionPtr> &)>(&Function::removeFunctions));
        addApi(table, "Function#setArgumentValue(ID)V",
            static_cast<void (Function::*)(int, double)>(&Function::setArgumentValue));
        addApi(table, "Function#setDescription(Ljava/lang/String;)V",
            static_cast<void (Function::*)(const StringPtr &)>(&Function::setDescription));
        addApi(table, "Function#setFunction(Ljava/lang/String;[Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)V",
            static_cast<void (Function::*)(const StringPtr &, const ListPtr<PrimitiveElementPtr> &)>(&Function::setFunction));
        addApi(table, "Function#setFunctionName(Ljava/lang/String;)V",
            static_cast<void (Function::*)(const StringPtr &)>(&Function::setFunctionName));
        addApi(table, "Function#setParametersNumber(I)V",
            static_cast<void (Function::*)(int)>(&Function::setParametersNumber));
        addApi(table, "Function#setSilentMode()V",
            static_cast<void (Function::*)()>(&Function::setSilentMode));
        addApi(table, "Function#setVerboseMode()V",
            static_cast<void (Function::*)()>(&Function::setVerboseMode));

        // LaTeX
        addApi(table, "LaTeX#exportExpression(Lorg/mariuszgromada/math/mxparser/Expression;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const ExpressionPtr &)>(&LaTeX::exportExpression));
        addApi(table, "LaTeX#exportExpressionWithDiagnostics(Lorg/mariuszgromada/math/mxparser/Expression;)Lorg/mariuszgromada/math/mxparser/LaTeX$Result;",
            static_cast<LaTeX::ResultPtr<StringPtr> (*)(const ExpressionPtr &)>(&LaTeX::exportExpressionWithDiagnostics));
        addApi(table, "LaTeX#importArgument(Ljava/lang/String;[Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Lorg/mariuszgromada/math/mxparser/LaTeX$Result;",
            static_cast<LaTeX::ResultPtr<ArgumentPtr> (*)(const StringPtr &, const wrapper::ListPtr<PrimitiveElementPtr> &)>(&LaTeX::importArgument));
        addApi(table, "LaTeX#importConstant(Ljava/lang/String;[Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Lorg/mariuszgromada/math/mxparser/LaTeX$Result;",
            static_cast<LaTeX::ResultPtr<ConstantPtr> (*)(const StringPtr &, const wrapper::ListPtr<PrimitiveElementPtr> &)>(&LaTeX::importConstant));
        addApi(table, "LaTeX#importDefinition(Ljava/lang/String;[Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Lorg/mariuszgromada/math/mxparser/LaTeX$Result;",
            static_cast<LaTeX::ResultPtr<PrimitiveElementPtr> (*)(const StringPtr &, const wrapper::ListPtr<PrimitiveElementPtr> &)>(&LaTeX::importDefinition));
        addApi(table, "LaTeX#importExpression(Ljava/lang/String;[Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Lorg/mariuszgromada/math/mxparser/LaTeX$Result;",
            static_cast<LaTeX::ResultPtr<ExpressionPtr> (*)(const StringPtr &, const wrapper::ListPtr<PrimitiveElementPtr> &)>(&LaTeX::importExpression));
        addApi(table, "LaTeX#importFunction(Ljava/lang/String;[Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Lorg/mariuszgromada/math/mxparser/LaTeX$Result;",
            static_cast<LaTeX::ResultPtr<FunctionPtr> (*)(const StringPtr &, const wrapper::ListPtr<PrimitiveElementPtr> &)>(&LaTeX::importFunction));

        // LaTeX$Diagnostic
        addApi(table, "LaTeX$Diagnostic#getCode()Ljava/lang/String;",
            static_cast<StringPtr (LaTeX::Diagnostic::*)() const>(&LaTeX::Diagnostic::getCode));
        addApi(table, "LaTeX$Diagnostic#getEndOffset()I",
            static_cast<int (LaTeX::Diagnostic::*)() const>(&LaTeX::Diagnostic::getEndOffset));
        addApi(table, "LaTeX$Diagnostic#getMessage()Ljava/lang/String;",
            static_cast<StringPtr (LaTeX::Diagnostic::*)() const>(&LaTeX::Diagnostic::getMessage));
        addApi(table, "LaTeX$Diagnostic#getOffset()I",
            static_cast<int (LaTeX::Diagnostic::*)() const>(&LaTeX::Diagnostic::getOffset));
        addApi(table, "LaTeX$Diagnostic#getTokenIndex()I",
            static_cast<int (LaTeX::Diagnostic::*)() const>(&LaTeX::Diagnostic::getTokenIndex));

        // LaTeX$Result
        addApi(table, "LaTeX$Result#getError()Lorg/mariuszgromada/math/mxparser/LaTeX$Diagnostic;",
            static_cast<LaTeX::DiagnosticPtr (LaTeX::Result<ExpressionPtr>::*)() const>(&LaTeX::Result<ExpressionPtr>::getError));
        addApi(table, "LaTeX$Result#getValue()Ljava/lang/Object;",
            static_cast<ExpressionPtr (LaTeX::Result<ExpressionPtr>::*)() const>(&LaTeX::Result<ExpressionPtr>::getValue));
        addApi(table, "LaTeX$Result#isSuccess()Z",
            static_cast<bool (LaTeX::Result<ExpressionPtr>::*)() const>(&LaTeX::Result<ExpressionPtr>::isSuccess));

        // License
        addApi(table, "License#checkIfUseTypeConfirmed()Z",
            static_cast<bool (*)()>(&License::checkIfUseTypeConfirmed));
        addApi(table, "License#consolePrintLicense()V",
            static_cast<void (*)()>(&License::consolePrintLicense));
        addApi(table, "License#geTermsOfAgreement()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&License::geTermsOfAgreement));
        addApi(table, "License#getErrorMessage()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&License::getErrorMessage));
        addApi(table, "License#getUseTypeConfirmationMessage()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&License::getUseTypeConfirmationMessage));
        addApi(table, "License#iConfirmCommercialUse(Ljava/lang/String;)Z",
            static_cast<bool (*)(const StringPtr &)>(&License::iConfirmCommercialUse));
        addApi(table, "License#iConfirmNonCommercialUse(Ljava/lang/String;)Z",
            static_cast<bool (*)(const StringPtr &)>(&License::iConfirmNonCommercialUse));

        // MathJSON
        addApi(table, "MathJSON#exportDefinition(Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const PrimitiveElementPtr &)>(&MathJSON::exportDefinition));
        addApi(table, "MathJSON#exportDefinitionWithDiagnostics(Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Lorg/mariuszgromada/math/mxparser/MathJSON$Result;",
            static_cast<MathJSON::ResultPtr<StringPtr> (*)(const PrimitiveElementPtr &)>(&MathJSON::exportDefinitionWithDiagnostics));
        addApi(table, "MathJSON#exportExpression(Lorg/mariuszgromada/math/mxparser/Expression;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const ExpressionPtr &)>(&MathJSON::exportExpression));
        addApi(table, "MathJSON#exportExpressionWithDiagnostics(Lorg/mariuszgromada/math/mxparser/Expression;)Lorg/mariuszgromada/math/mxparser/MathJSON$Result;",
            static_cast<MathJSON::ResultPtr<StringPtr> (*)(const ExpressionPtr &)>(&MathJSON::exportExpressionWithDiagnostics));
        addApi(table, "MathJSON#exportProgram(Lorg/mariuszgromada/math/mxparser/Expression;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const ExpressionPtr &)>(&MathJSON::exportProgram));
        addApi(table, "MathJSON#exportProgramWithDiagnostics(Lorg/mariuszgromada/math/mxparser/Expression;)Lorg/mariuszgromada/math/mxparser/MathJSON$Result;",
            static_cast<MathJSON::ResultPtr<StringPtr> (*)(const ExpressionPtr &)>(&MathJSON::exportProgramWithDiagnostics));
        addApi(table, "MathJSON#importDefinition(Ljava/lang/String;[Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Lorg/mariuszgromada/math/mxparser/MathJSON$Result;",
            static_cast<MathJSON::ResultPtr<PrimitiveElementPtr> (*)(const StringPtr &, const wrapper::ListPtr<PrimitiveElementPtr> &)>(&MathJSON::importDefinition));
        addApi(table, "MathJSON#importExpression(Ljava/lang/String;[Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Lorg/mariuszgromada/math/mxparser/MathJSON$Result;",
            static_cast<MathJSON::ResultPtr<ExpressionPtr> (*)(const StringPtr &, const wrapper::ListPtr<PrimitiveElementPtr> &)>(&MathJSON::importExpression));
        addApi(table, "MathJSON#importExpressionWithOptions(Ljava/lang/String;Lorg/mariuszgromada/math/mxparser/MathJSON$ImportOptions;[Lorg/mariuszgromada/math/mxparser/PrimitiveElement;)Lorg/mariuszgromada/math/mxparser/MathJSON$Result;",
            static_cast<MathJSON::ResultPtr<ExpressionPtr> (*)(const StringPtr &, const MathJSON::ImportOptionsPtr &, const wrapper::ListPtr<PrimitiveElementPtr> &)>(&MathJSON::importExpressionWithOptions));

        // MathJSON$Diagnostic
        addApi(table, "MathJSON$Diagnostic#getCode()Ljava/lang/String;",
            static_cast<StringPtr (MathJSON::Diagnostic::*)() const>(&MathJSON::Diagnostic::getCode));
        addApi(table, "MathJSON$Diagnostic#getMessage()Ljava/lang/String;",
            static_cast<StringPtr (MathJSON::Diagnostic::*)() const>(&MathJSON::Diagnostic::getMessage));
        addApi(table, "MathJSON$Diagnostic#getOffset()I",
            static_cast<int (MathJSON::Diagnostic::*)() const>(&MathJSON::Diagnostic::getOffset));
        addApi(table, "MathJSON$Diagnostic#getPath()Ljava/lang/String;",
            static_cast<StringPtr (MathJSON::Diagnostic::*)() const>(&MathJSON::Diagnostic::getPath));

        // MathJSON$ImportOptions
        addApi(table, "MathJSON$ImportOptions#defaults()Lorg/mariuszgromada/math/mxparser/MathJSON$ImportOptions;",
            static_cast<MathJSON::ImportOptionsPtr (*)()>(&MathJSON::ImportOptions::defaults));
        addApi(table, "MathJSON$ImportOptions#withKilometresAsScalar(Z)Lorg/mariuszgromada/math/mxparser/MathJSON$ImportOptions;",
            static_cast<MathJSON::ImportOptionsPtr (MathJSON::ImportOptions::*)(bool) const>(&MathJSON::ImportOptions::withKilometresAsScalar));

        // MathJSON$Result
        addApi(table, "MathJSON$Result#getDiagnostics()Ljava/util/List;",
            static_cast<wrapper::ListPtr<MathJSON::DiagnosticPtr> (MathJSON::Result<ExpressionPtr>::*)() const>(&MathJSON::Result<ExpressionPtr>::getDiagnostics));
        addApi(table, "MathJSON$Result#getError()Lorg/mariuszgromada/math/mxparser/MathJSON$Diagnostic;",
            static_cast<MathJSON::DiagnosticPtr (MathJSON::Result<ExpressionPtr>::*)() const>(&MathJSON::Result<ExpressionPtr>::getError));
        addApi(table, "MathJSON$Result#getValue()Ljava/lang/Object;",
            static_cast<ExpressionPtr (MathJSON::Result<ExpressionPtr>::*)() const>(&MathJSON::Result<ExpressionPtr>::getValue));
        addApi(table, "MathJSON$Result#isSuccess()Z",
            static_cast<bool (MathJSON::Result<ExpressionPtr>::*)() const>(&MathJSON::Result<ExpressionPtr>::isSuccess));

        // PrimitiveElement
        addApi(table, "PrimitiveElement#getMyTypeId()I",
            static_cast<int (PrimitiveElement::*)() const>(&PrimitiveElement::getMyTypeId));

        // RecursiveArgument
        addApi(table, "RecursiveArgument#addBaseCase(ID)V",
            static_cast<void (RecursiveArgument::*)(int, double) const>(&RecursiveArgument::addBaseCase));
        addApi(table, "RecursiveArgument#cloneForThreadSafe()Lorg/mariuszgromada/math/mxparser/RecursiveArgument;",
            static_cast<ArgumentPtr (RecursiveArgument::*)()>(&RecursiveArgument::cloneForThreadSafe));
        addApi(table, "RecursiveArgument#getArgumentValue(D)D",
            static_cast<double (RecursiveArgument::*)(double)>(&RecursiveArgument::getArgumentValue));
        addApi(table, "RecursiveArgument#getArgumentValueWithCancel(DI)D",
            static_cast<double (RecursiveArgument::*)(double, int)>(&RecursiveArgument::getArgumentValueWithCancel));
        addApi(table, "RecursiveArgument#resetAllCases()V",
            static_cast<void (RecursiveArgument::*)()>(&RecursiveArgument::resetAllCases));

        // SerializationUtils
        addApi(table, "SerializationUtils#checkLastOperationWasSuccessful()Z",
            static_cast<bool (*)()>(&SerializationUtils::checkLastOperationWasSuccessful));
        addApi(table, "SerializationUtils#deserializeFromBytes([B)Ljava/lang/Object;",
            static_cast<StdStringPtr (*)(const VectorPtr<char>&)>(&SerializationUtils::deserializeFromBytes<std::string>));
        addApi(table, "SerializationUtils#deserializeFromFile(Ljava/lang/String;)Ljava/lang/Object;",
            static_cast<StdStringPtr (*)(const StdStringPtr&)>(&SerializationUtils::deserializeFromFile<std::string>));
        addApi(table, "SerializationUtils#deserializeFromString(Ljava/lang/String;)Ljava/lang/Object;",
            static_cast<StdStringPtr (*)(const StdStringPtr&)>(&SerializationUtils::deserializeFromString<std::string>));
        addApi(table, "SerializationUtils#disableBinarySerialization()V",
            static_cast<void (*)()>(&SerializationUtils::disableBinarySerialization));
        addApi(table, "SerializationUtils#enableBinarySerializationIamAwareOfSecurityRisks()V",
            static_cast<void (*)()>(&SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks));
        addApi(table, "SerializationUtils#getLastOperationMessage()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&SerializationUtils::getLastOperationMessage));
        addApi(table, "SerializationUtils#isBinarySerializationEnabled()Z",
            static_cast<bool (*)()>(&SerializationUtils::isBinarySerializationEnabled));
        addApi(table, "SerializationUtils#serializeToBytes(Ljava/io/Serializable;)[B",
            static_cast<VectorPtr<char> (*)(const StdStringPtr&)>(&SerializationUtils::serializeToBytes<std::string>));
        addApi(table, "SerializationUtils#serializeToFile(Ljava/io/Serializable;Ljava/lang/String;)Z",
            static_cast<bool (*)(const StdStringPtr&, const StdStringPtr&)>(&SerializationUtils::serializeToFile<std::string>));
        addApi(table, "SerializationUtils#serializeToString(Ljava/io/Serializable;)Ljava/lang/String;",
            static_cast<StdStringPtr (*)(const StdStringPtr&)>(&SerializationUtils::serializeToString<std::string>));

        // StringModel
        addApi(table, "StringModel#getStringResources()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringModel::getStringResources));
        addApi(table, "StringModel#print()V",
            static_cast<void (*)()>(&StringModel::print));
        addApi(table, "StringModel#printDescriptions()V",
            static_cast<void (*)()>(&StringModel::printDescriptions));
        addApi(table, "StringModel#setDefaultEnglishStringResources()V",
            static_cast<void (*)()>(&StringModel::setDefaultEnglishStringResources));
        addApi(table, "StringModel#setDefaultStringResources()V",
            static_cast<void (*)()>(&StringModel::setDefaultStringResources));
        addApi(table, "StringModel#setStringResources(Lorg/mariuszgromada/math/mxparser/StringResources;)V",
            static_cast<void (*)(const StringResourcesPtr &)>(&StringModel::setStringResources));

        // StringResources
        addApi(table, "StringResources#bestMatchingLanguage()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::bestMatchingLanguage));
        addApi(table, "StringResources#bestMatchingLanguage(Ljava/lang/String;)Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)(const StringPtr &)>(&StringResources::bestMatchingLanguage));
        addApi(table, "StringResources#bestMatchingLanguage(Ljava/util/Locale;)Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)(const StringPtr &)>(&StringResources::bestMatchingLanguage));
        addApi(table, "StringResources#languageChinese()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::languageChinese));
        addApi(table, "StringResources#languageDefault()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::languageDefault));
        addApi(table, "StringResources#languageEnglish()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::languageEnglish));
        addApi(table, "StringResources#languageFrench()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::languageFrench));
        addApi(table, "StringResources#languageGerman()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::languageGerman));
        addApi(table, "StringResources#languageItalian()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::languageItalian));
        addApi(table, "StringResources#languagePolish()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::languagePolish));
        addApi(table, "StringResources#languagePortuguese()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::languagePortuguese));
        addApi(table, "StringResources#languageSpanish()Lorg/mariuszgromada/math/mxparser/StringResources;",
            static_cast<StringResourcesPtr (*)()>(&StringResources::languageSpanish));
        addApi(table, "StringResources#print()V",
            static_cast<void (StringResources::*)() const>(&StringResources::print));
        addApi(table, "StringResources#printInitSrc()V",
            static_cast<void (StringResources::*)() const>(&StringResources::printInitSrc));

        // StringUtils
        addApi(table, "StringUtils#countLines(Ljava/lang/String;)I",
            static_cast<int (*)(const StringPtr &)>(&stringutils::StringUtils::countLines));
        addApi(table, "StringUtils#countOccurrences(Ljava/lang/String;Ljava/lang/String;)I",
            static_cast<int (*)(const StringPtr &, const StringPtr &)>(&stringutils::StringUtils::countOccurrences));
        addApi(table, "StringUtils#hexString2AsciiString(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &)>(&stringutils::StringUtils::hexString2AsciiString));
        addApi(table, "StringUtils#numberToAsciiString(D)Ljava/lang/String;",
            static_cast<StringPtr (*)(double)>(&stringutils::StringUtils::numberToAsciiString));
        addApi(table, "StringUtils#numberToAsciiString(I)Ljava/lang/String;",
            static_cast<StringPtr (*)(int)>(&stringutils::StringUtils::numberToAsciiString));
        addApi(table, "StringUtils#numberToAsciiString(J)Ljava/lang/String;",
            static_cast<StringPtr (*)(Long)>(&stringutils::StringUtils::numberToAsciiString));
        addApi(table, "StringUtils#numberToHexString(D)Ljava/lang/String;",
            static_cast<StringPtr (*)(double)>(&stringutils::StringUtils::numberToHexString));
        addApi(table, "StringUtils#numberToHexString(I)Ljava/lang/String;",
            static_cast<StringPtr (*)(int)>(&stringutils::StringUtils::numberToHexString));
        addApi(table, "StringUtils#numberToHexString(J)Ljava/lang/String;",
            static_cast<StringPtr (*)(Long)>(&stringutils::StringUtils::numberToHexString));
        addApi(table, "StringUtils#regexMatch(Ljava/lang/String;Ljava/lang/String;)Z",
            static_cast<bool (*)(const StringPtr &, const StringPtr &)>(&stringutils::StringUtils::regexMatch));

        // Tutorial
        addApi(table, "Tutorial#main([Ljava/lang/String;)V",
            static_cast<void (*)()>(&Tutorial::start));

        // mXparser
        addApi(table, "mXparser#acquireCancellationTokenId()I",
            static_cast<int (*)()>(&mXparser::acquireCancellationTokenId));
        addApi(table, "mXparser#arrayList2double(Ljava/util/List;)[D",
            static_cast<ArrayPtr<double> (*)(const ListPtr<double> &)>(&mXparser::arrayList2double));
        addApi(table, "mXparser#cancelCalculation(I)V",
            static_cast<void (*)(int)>(&mXparser::cancelCalculation));
        addApi(table, "mXparser#cancelCurrentCalculation()V",
            static_cast<void (*)()>(&mXparser::cancelCurrentCalculation));
        addApi(table, "mXparser#changeLanguageTo(Ljava/lang/String;)V",
            static_cast<void (*)(const StringPtr &)>(&mXparser::changeLanguageTo));
        addApi(table, "mXparser#changeLanguageTo(Ljava/util/Locale;)V",
            static_cast<void (*)(const StringPtr &)>(&mXparser::changeLanguageTo));
        addApi(table, "mXparser#changeLanguageToBestMatching()V",
            static_cast<void (*)()>(&mXparser::changeLanguageToBestMatching));
        addApi(table, "mXparser#checkIfAlmostIntRounding()Z",
            static_cast<bool (*)()>(&mXparser::checkIfAlmostIntRounding));
        addApi(table, "mXparser#checkIfAttemptToFixExpStrMode()Z",
            static_cast<bool (*)()>(&mXparser::checkIfAttemptToFixExpStrMode));
        addApi(table, "mXparser#checkIfCanonicalRounding()Z",
            static_cast<bool (*)()>(&mXparser::checkIfCanonicalRounding));
        addApi(table, "mXparser#checkIfDegreesMode()Z",
            static_cast<bool (*)()>(&mXparser::checkIfDegreesMode));
        addApi(table, "mXparser#checkIfEpsilonMode()Z",
            static_cast<bool (*)()>(&mXparser::checkIfEpsilonMode));
        addApi(table, "mXparser#checkIfExactMode()Z",
            static_cast<bool (*)()>(&mXparser::checkIfExactMode));
        addApi(table, "mXparser#checkIfImpliedMultiplicationMode()Z",
            static_cast<bool (*)()>(&mXparser::checkIfImpliedMultiplicationMode));
        addApi(table, "mXparser#checkIfRadiansMode()Z",
            static_cast<bool (*)()>(&mXparser::checkIfRadiansMode));
        addApi(table, "mXparser#checkIfSelectBestMatchingLanguage()Z",
            static_cast<bool (*)()>(&mXparser::checkIfSelectBestMatchingLanguage));
        addApi(table, "mXparser#checkIfSpecialCases()Z",
            static_cast<bool (*)()>(&mXparser::checkIfSpecialCases));
        addApi(table, "mXparser#checkIfUlpRounding()Z",
            static_cast<bool (*)()>(&mXparser::checkIfUlpRounding));
        addApi(table, "mXparser#checkIfUnicodeBuiltinKeyWordsMode()Z",
            static_cast<bool (*)()>(&mXparser::checkIfUnicodeBuiltinKeyWordsMode));
        addApi(table, "mXparser#checkIfWarmedUpBeforeConcurrentUse()Z",
            static_cast<bool (*)()>(&mXparser::checkIfWarmedUpBeforeConcurrentUse));
        addApi(table, "mXparser#checkIfsetToOverrideBuiltinTokens()Z",
            static_cast<bool (*)()>(&mXparser::checkIfsetToOverrideBuiltinTokens));
        addApi(table, "mXparser#consolePrint(Ljava/lang/Object;)V",
            static_cast<void (*)(const StringPtr &)>(&mXparser::consolePrint<StringPtr>));
        addApi(table, "mXparser#consolePrint(Ljava/util/List;)V",
            static_cast<void (*)(const ListPtr<TokenPtr> &)>(&mXparser::consolePrint));
        addApi(table, "mXparser#consolePrintHelp()V",
            static_cast<void (*)()>(&mXparser::consolePrintHelp));
        addApi(table, "mXparser#consolePrintHelp(Ljava/lang/String;)V",
            static_cast<void (*)(const StringPtr &)>(&mXparser::consolePrintHelp));
        addApi(table, "mXparser#consolePrintLicense()V",
            static_cast<void (*)()>(&mXparser::consolePrintLicense));
        addApi(table, "mXparser#consolePrintSettings()V",
            static_cast<void (*)()>(&mXparser::consolePrintSettings));
        addApi(table, "mXparser#consolePrintSettings(Ljava/lang/String;)V",
            static_cast<void (*)(const StringPtr &)>(&mXparser::consolePrintSettings));
        addApi(table, "mXparser#consolePrintTokens(Ljava/util/List;)V",
            static_cast<void (*)(const ListPtr<TokenPtr> &)>(&mXparser::consolePrintTokens));
        addApi(table, "mXparser#consolePrintln()V",
            static_cast<void (*)()>(&mXparser::consolePrintln));
        addApi(table, "mXparser#consolePrintln(Ljava/lang/Object;)V",
            static_cast<void (*)(const StringPtr &)>(&mXparser::consolePrintln<StringPtr>));
        addApi(table, "mXparser#consolePrintln(Ljava/util/List;)V",
            static_cast<void (*)(const ListPtr<TokenPtr> &)>(&mXparser::consolePrintln));
        addApi(table, "mXparser#consolePrintln([Ljava/lang/String;)V",
            static_cast<void (*)(const ArrayPtr<StringPtr> &)>(&mXparser::consolePrintln));
        addApi(table, "mXparser#convDecimal2OthBase(DI)Ljava/lang/String;",
            static_cast<StringPtr (*)(double, int)>(&mXparser::convDecimal2OthBase));
        addApi(table, "mXparser#convDecimal2OthBase(DII)Ljava/lang/String;",
            static_cast<StringPtr (*)(double, int, int)>(&mXparser::convDecimal2OthBase));
        addApi(table, "mXparser#convOthBase2Decimal(D[D)D",
            static_cast<double (*)(double, const ListPtr<double> &)>(&mXparser::convOthBase2Decimal));
        addApi(table, "mXparser#convOthBase2Decimal(I[I)D",
            static_cast<double (*)(int, const ListPtr<int> &)>(&mXparser::convOthBase2Decimal));
        addApi(table, "mXparser#convOthBase2Decimal(Ljava/lang/String;)D",
            static_cast<double (*)(const StringPtr &)>(&mXparser::convOthBase2Decimal));
        addApi(table, "mXparser#convOthBase2Decimal(Ljava/lang/String;I)D",
            static_cast<double (*)(const StringPtr &, int)>(&mXparser::convOthBase2Decimal));
        addApi(table, "mXparser#disableAlmostIntRounding()V",
            static_cast<void (*)()>(&mXparser::disableAlmostIntRounding));
        addApi(table, "mXparser#disableAttemptToFixExpStrMode()V",
            static_cast<void (*)()>(&mXparser::disableAttemptToFixExpStrMode));
        addApi(table, "mXparser#disableCanonicalRounding()V",
            static_cast<void (*)()>(&mXparser::disableCanonicalRounding));
        addApi(table, "mXparser#disableImpliedMultiplicationMode()V",
            static_cast<void (*)()>(&mXparser::disableImpliedMultiplicationMode));
        addApi(table, "mXparser#disableSelectBestMatchingLanguage()V",
            static_cast<void (*)()>(&mXparser::disableSelectBestMatchingLanguage));
        addApi(table, "mXparser#disableSpecialCases()V",
            static_cast<void (*)()>(&mXparser::disableSpecialCases));
        addApi(table, "mXparser#disableUlpRounding()V",
            static_cast<void (*)()>(&mXparser::disableUlpRounding));
        addApi(table, "mXparser#disableUnicodeBuiltinKeyWordsMode()V",
            static_cast<void (*)()>(&mXparser::disableUnicodeBuiltinKeyWordsMode));
        addApi(table, "mXparser#enableAlmostIntRounding()V",
            static_cast<void (*)()>(&mXparser::enableAlmostIntRounding));
        addApi(table, "mXparser#enableAttemptToFixExpStrMode()V",
            static_cast<void (*)()>(&mXparser::enableAttemptToFixExpStrMode));
        addApi(table, "mXparser#enableCanonicalRounding()V",
            static_cast<void (*)()>(&mXparser::enableCanonicalRounding));
        addApi(table, "mXparser#enableImpliedMultiplicationMode()V",
            static_cast<void (*)()>(&mXparser::enableImpliedMultiplicationMode));
        addApi(table, "mXparser#enableSelectBestMatchingLanguage()V",
            static_cast<void (*)()>(&mXparser::enableSelectBestMatchingLanguage));
        addApi(table, "mXparser#enableSpecialCases()V",
            static_cast<void (*)()>(&mXparser::enableSpecialCases));
        addApi(table, "mXparser#enableUlpRounding()V",
            static_cast<void (*)()>(&mXparser::enableUlpRounding));
        addApi(table, "mXparser#enableUnicodeBuiltinKeyWordsMode()V",
            static_cast<void (*)()>(&mXparser::enableUnicodeBuiltinKeyWordsMode));
        addApi(table, "mXparser#fractionToString([D)Ljava/lang/String;",
            static_cast<StringPtr (*)(const ArrayPtr<double> &)>(&mXparser::fractionToString));
        addApi(table, "mXparser#getBuiltinTokensToModify()[[Ljava/lang/String;",
            static_cast<ArrayPtr<StringPtr> (*)()>(&mXparser::getBuiltinTokensToModify));
        addApi(table, "mXparser#getBuiltinTokensToRemove()[Ljava/lang/String;",
            static_cast<ArrayPtr<StringPtr> (*)()>(&mXparser::getBuiltinTokensToRemove));
        addApi(table, "mXparser#getConsoleOutput()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&mXparser::getConsoleOutput));
        addApi(table, "mXparser#getEpsilon()D",
            static_cast<double (*)()>(&mXparser::getEpsilon));
        addApi(table, "mXparser#getFunctionValue(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;D)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double)>(&mXparser::getFunctionValue));
        addApi(table, "mXparser#getFunctionValues(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDD)[D",
            static_cast<ArrayPtr<double> (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double)>(&mXparser::getFunctionValues));
        addApi(table, "mXparser#getHelp()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&mXparser::getHelp));
        addApi(table, "mXparser#getHelp(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &)>(&mXparser::getHelp));
        addApi(table, "mXparser#getHelp(Ljava/lang/String;ZZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &, bool, bool, const StringPtr &)>(&mXparser::getHelp));
        addApi(table, "mXparser#getHelp(ZZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(bool, bool, const StringPtr &)>(&mXparser::getHelp));
        addApi(table, "mXparser#getHelpAsCsv()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&mXparser::getHelpAsCsv));
        addApi(table, "mXparser#getHelpAsCsv(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &)>(&mXparser::getHelpAsCsv));
        addApi(table, "mXparser#getHelpAsCsv(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Z)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &, const StringPtr &, const StringPtr &, bool)>(&mXparser::getHelpAsCsv));
        addApi(table, "mXparser#getHelpAsCsv(Ljava/lang/String;Ljava/lang/String;Z)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &, const StringPtr &, bool)>(&mXparser::getHelpAsCsv));
        addApi(table, "mXparser#getHelpAsHtmlTable()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&mXparser::getHelpAsHtmlTable));
        addApi(table, "mXparser#getHelpAsHtmlTable(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &)>(&mXparser::getHelpAsHtmlTable));
        addApi(table, "mXparser#getHelpAsHtmlTable(Ljava/lang/String;ZZZLjava/lang/String;Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &, bool, bool, bool, const StringPtr &, const StringPtr &)>(&mXparser::getHelpAsHtmlTable));
        addApi(table, "mXparser#getHelpAsHtmlTable(ZZZLjava/lang/String;Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(bool, bool, bool, const StringPtr &, const StringPtr &)>(&mXparser::getHelpAsHtmlTable));
        addApi(table, "mXparser#getHelpAsJson()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&mXparser::getHelpAsJson));
        addApi(table, "mXparser#getHelpAsJson(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &)>(&mXparser::getHelpAsJson));
        addApi(table, "mXparser#getHelpAsJson(Ljava/lang/String;ZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &, bool, const StringPtr &)>(&mXparser::getHelpAsJson));
        addApi(table, "mXparser#getHelpAsJson(ZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(bool, const StringPtr &)>(&mXparser::getHelpAsJson));
        addApi(table, "mXparser#getHelpAsMarkdownTable()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&mXparser::getHelpAsMarkdownTable));
        addApi(table, "mXparser#getHelpAsMarkdownTable(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &)>(&mXparser::getHelpAsMarkdownTable));
        addApi(table, "mXparser#getHelpAsMarkdownTable(Ljava/lang/String;ZZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &, bool, bool, const StringPtr &)>(&mXparser::getHelpAsMarkdownTable));
        addApi(table, "mXparser#getHelpAsMarkdownTable(ZZLjava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(bool, bool, const StringPtr &)>(&mXparser::getHelpAsMarkdownTable));
        addApi(table, "mXparser#getKeyWords()Ljava/util/List;",
            static_cast<ListPtr<KeyWordPtr> (*)()>(&mXparser::getKeyWords));
        addApi(table, "mXparser#getKeyWords(Ljava/lang/String;)Ljava/util/List;",
            static_cast<ListPtr<KeyWordPtr> (*)(const StringPtr &)>(&mXparser::getKeyWords));
        addApi(table, "mXparser#getLicense()Ljava/lang/String;",
            static_cast<StringPtr (*)()>(&mXparser::getLicense));
        addApi(table, "mXparser#getMaxAllowedAutomaticBaseValues()I",
            static_cast<int (*)()>(&mXparser::getMaxAllowedAutomaticBaseValues));
        addApi(table, "mXparser#getMaxAllowedErrorMessageLength()I",
            static_cast<int (*)()>(&mXparser::getMaxAllowedErrorMessageLength));
        addApi(table, "mXparser#getMaxAllowedEvaluationDepth()I",
            static_cast<int (*)()>(&mXparser::getMaxAllowedEvaluationDepth));
        addApi(table, "mXparser#getMaxAllowedEvaluationWork()I",
            static_cast<int (*)()>(&mXparser::getMaxAllowedEvaluationWork));
        addApi(table, "mXparser#getMaxAllowedFunctionValuesSamples()I",
            static_cast<int (*)()>(&mXparser::getMaxAllowedFunctionValuesSamples));
        addApi(table, "mXparser#getMaxAllowedRecursionDepth()I",
            static_cast<int (*)()>(&mXparser::getMaxAllowedRecursionDepth));
        addApi(table, "mXparser#getMaxAllowedSyntaxDependencyDepth()I",
            static_cast<int (*)()>(&mXparser::getMaxAllowedSyntaxDependencyDepth));
        addApi(table, "mXparser#getMaxAllowedSyntaxNestingDepth()I",
            static_cast<int (*)()>(&mXparser::getMaxAllowedSyntaxNestingDepth));
        addApi(table, "mXparser#getMaxNumInPrimesCache()I",
            static_cast<int (*)()>(&mXparser::getMaxNumInPrimesCache));
        addApi(table, "mXparser#getShortSyntaxBufferSize()I",
            static_cast<int (*)()>(&mXparser::getShortSyntaxBufferSize));
        addApi(table, "mXparser#getThreadsNumber()I",
            static_cast<int (*)()>(&mXparser::getThreadsNumber));
        addApi(table, "mXparser#getToFractionInitSearchSize()J",
            static_cast<Long (*)()>(&mXparser::getToFractionInitSearchSize));
        addApi(table, "mXparser#getTokenTypeDescription(I)Ljava/lang/String;",
            static_cast<StringPtr (*)(int)>(&mXparser::getTokenTypeDescription));
        addApi(table, "mXparser#hexString2AsciiString(Ljava/lang/String;)Ljava/lang/String;",
            static_cast<StringPtr (*)(const StringPtr &)>(&mXparser::hexString2AsciiString));
        addApi(table, "mXparser#initPrimesCache()V",
            static_cast<void (*)()>(&mXparser::initPrimesCache));
        addApi(table, "mXparser#initPrimesCache(I)V",
            static_cast<void (*)(int)>(&mXparser::initPrimesCache));
        addApi(table, "mXparser#initPrimesCache(Lorg/mariuszgromada/math/mxparser/mathcollection/PrimesCache;)V",
            static_cast<void (*)(const PrimesCachePtr &)>(&mXparser::initPrimesCache));
        addApi(table, "mXparser#isCalculationCancelled(I)Z",
            static_cast<bool (*)(int)>(&mXparser::isCalculationCancelled));
        addApi(table, "mXparser#isCurrentCalculationCancelled()Z",
            static_cast<bool (*)()>(&mXparser::isCurrentCalculationCancelled));
        addApi(table, "mXparser#isInitPrimesCacheSuccessful()Z",
            static_cast<bool (*)()>(&mXparser::isInitPrimesCacheSuccessful));
        addApi(table, "mXparser#modifyBuiltinToken(Ljava/lang/String;Ljava/lang/String;)V",
            static_cast<void (*)(const StringPtr &, const StringPtr &)>(&mXparser::modifyBuiltinToken));
        addApi(table, "mXparser#modifyBuiltinToken(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V",
            static_cast<void (*)(const StringPtr &, const StringPtr &, const StringPtr &)>(&mXparser::modifyBuiltinToken));
        addApi(table, "mXparser#numberToAsciiString(D)Ljava/lang/String;",
            static_cast<StringPtr (*)(double)>(&mXparser::numberToAsciiString));
        addApi(table, "mXparser#numberToAsciiString(I)Ljava/lang/String;",
            static_cast<StringPtr (*)(int)>(&mXparser::numberToAsciiString));
        addApi(table, "mXparser#numberToAsciiString(J)Ljava/lang/String;",
            static_cast<StringPtr (*)(Long)>(&mXparser::numberToAsciiString));
        addApi(table, "mXparser#numberToHexString(D)Ljava/lang/String;",
            static_cast<StringPtr (*)(double)>(&mXparser::numberToHexString));
        addApi(table, "mXparser#numberToHexString(I)Ljava/lang/String;",
            static_cast<StringPtr (*)(int)>(&mXparser::numberToHexString));
        addApi(table, "mXparser#numberToHexString(J)Ljava/lang/String;",
            static_cast<StringPtr (*)(Long)>(&mXparser::numberToHexString));
        addApi(table, "mXparser#regexMatch(Ljava/lang/String;Ljava/lang/String;)Z",
            static_cast<bool (*)(const StringPtr &, const StringPtr &)>(&mXparser::regexMatch));
        addApi(table, "mXparser#releaseCancellationTokenId(I)V",
            static_cast<void (*)(int)>(&mXparser::releaseCancellationTokenId));
        addApi(table, "mXparser#removeBuiltinTokens([Ljava/lang/String;)V",
            static_cast<void (*)(const ListPtr<StringPtr> &)>(&mXparser::removeBuiltinTokens));
        addApi(table, "mXparser#reserveCancellationTokenId(I)Z",
            static_cast<bool (*)(int)>(&mXparser::reserveCancellationTokenId));
        addApi(table, "mXparser#resetCalculationCancellation(I)V",
            static_cast<void (*)(int)>(&mXparser::resetCalculationCancellation));
        addApi(table, "mXparser#resetCancelCurrentCalculationFlag()V",
            static_cast<void (*)()>(&mXparser::resetCancelCurrentCalculationFlag));
        addApi(table, "mXparser#resetConsoleOutput()V",
            static_cast<void (*)()>(&mXparser::resetConsoleOutput));
        addApi(table, "mXparser#setAlmostIntRounding(Z)V",
            static_cast<void (*)(bool)>(&mXparser::setAlmostIntRounding));
        addApi(table, "mXparser#setCanonicalRounding(Z)V",
            static_cast<void (*)(bool)>(&mXparser::setCanonicalRounding));
        addApi(table, "mXparser#setConsoleOutputPrefix(Ljava/lang/String;)V",
            static_cast<void (*)(const StringPtr &)>(&mXparser::setConsoleOutputPrefix));
        addApi(table, "mXparser#setConsolePrefix(Ljava/lang/String;)V",
            static_cast<void (*)(const StringPtr &)>(&mXparser::setConsolePrefix));
        addApi(table, "mXparser#setDefaultConsoleOutputPrefix()V",
            static_cast<void (*)()>(&mXparser::setDefaultConsoleOutputPrefix));
        addApi(table, "mXparser#setDefaultConsolePrefix()V",
            static_cast<void (*)()>(&mXparser::setDefaultConsolePrefix));
        addApi(table, "mXparser#setDefaultEpsilon()V",
            static_cast<void (*)()>(&mXparser::setDefaultEpsilon));
        addApi(table, "mXparser#setDefaultMaxAllowedAutomaticBaseValues()V",
            static_cast<void (*)()>(&mXparser::setDefaultMaxAllowedAutomaticBaseValues));
        addApi(table, "mXparser#setDefaultMaxAllowedErrorMessageLength()V",
            static_cast<void (*)()>(&mXparser::setDefaultMaxAllowedErrorMessageLength));
        addApi(table, "mXparser#setDefaultMaxAllowedEvaluationDepth()V",
            static_cast<void (*)()>(&mXparser::setDefaultMaxAllowedEvaluationDepth));
        addApi(table, "mXparser#setDefaultMaxAllowedEvaluationWork()V",
            static_cast<void (*)()>(&mXparser::setDefaultMaxAllowedEvaluationWork));
        addApi(table, "mXparser#setDefaultMaxAllowedFunctionValuesSamples()V",
            static_cast<void (*)()>(&mXparser::setDefaultMaxAllowedFunctionValuesSamples));
        addApi(table, "mXparser#setDefaultMaxAllowedRecursionDepth()V",
            static_cast<void (*)()>(&mXparser::setDefaultMaxAllowedRecursionDepth));
        addApi(table, "mXparser#setDefaultMaxAllowedSyntaxDependencyDepth()V",
            static_cast<void (*)()>(&mXparser::setDefaultMaxAllowedSyntaxDependencyDepth));
        addApi(table, "mXparser#setDefaultMaxAllowedSyntaxNestingDepth()V",
            static_cast<void (*)()>(&mXparser::setDefaultMaxAllowedSyntaxNestingDepth));
        addApi(table, "mXparser#setDefaultOptions()V",
            static_cast<void (*)()>(&mXparser::setDefaultOptions));
        addApi(table, "mXparser#setDefaultShortSyntaxBufferSize()V",
            static_cast<void (*)()>(&mXparser::setDefaultShortSyntaxBufferSize));
        addApi(table, "mXparser#setDefaultThreadsNumber()V",
            static_cast<void (*)()>(&mXparser::setDefaultThreadsNumber));
        addApi(table, "mXparser#setDegreesMode()V",
            static_cast<void (*)()>(&mXparser::setDegreesMode));
        addApi(table, "mXparser#setEpsilon(D)V",
            static_cast<void (*)(double)>(&mXparser::setEpsilon));
        addApi(table, "mXparser#setEpsilonComparison()V",
            static_cast<void (*)()>(&mXparser::setEpsilonComparison));
        addApi(table, "mXparser#setExactComparison()V",
            static_cast<void (*)()>(&mXparser::setExactComparison));
        addApi(table, "mXparser#setMaxAllowedAutomaticBaseValues(I)V",
            static_cast<void (*)(int)>(&mXparser::setMaxAllowedAutomaticBaseValues));
        addApi(table, "mXparser#setMaxAllowedErrorMessageLength(I)V",
            static_cast<void (*)(int)>(&mXparser::setMaxAllowedErrorMessageLength));
        addApi(table, "mXparser#setMaxAllowedEvaluationDepth(I)V",
            static_cast<void (*)(int)>(&mXparser::setMaxAllowedEvaluationDepth));
        addApi(table, "mXparser#setMaxAllowedEvaluationWork(I)V",
            static_cast<void (*)(int)>(&mXparser::setMaxAllowedEvaluationWork));
        addApi(table, "mXparser#setMaxAllowedFunctionValuesSamples(I)V",
            static_cast<void (*)(int)>(&mXparser::setMaxAllowedFunctionValuesSamples));
        addApi(table, "mXparser#setMaxAllowedRecursionDepth(I)V",
            static_cast<void (*)(int)>(&mXparser::setMaxAllowedRecursionDepth));
        addApi(table, "mXparser#setMaxAllowedSyntaxDependencyDepth(I)V",
            static_cast<void (*)(int)>(&mXparser::setMaxAllowedSyntaxDependencyDepth));
        addApi(table, "mXparser#setMaxAllowedSyntaxNestingDepth(I)V",
            static_cast<void (*)(int)>(&mXparser::setMaxAllowedSyntaxNestingDepth));
        addApi(table, "mXparser#setNoPrimesCache()V",
            static_cast<void (*)()>(&mXparser::setNoPrimesCache));
        addApi(table, "mXparser#setNotToOverrideBuiltinTokens()V",
            static_cast<void (*)()>(&mXparser::setNotToOverrideBuiltinTokens));
        addApi(table, "mXparser#setRadiansMode()V",
            static_cast<void (*)()>(&mXparser::setRadiansMode));
        addApi(table, "mXparser#setRandomGenerator(Ljava/util/Random;)V",
            static_cast<void (*)(const RandomPtr &)>(&mXparser::setRandomGenerator));
        addApi(table, "mXparser#setShortSyntaxBufferSize(I)V",
            static_cast<void (*)(int)>(&mXparser::setShortSyntaxBufferSize));
        addApi(table, "mXparser#setSpecialCases(Z)V",
            static_cast<void (*)(bool)>(&mXparser::setSpecialCases));
        addApi(table, "mXparser#setThreadsNumber(I)V",
            static_cast<void (*)(int)>(&mXparser::setThreadsNumber));
        addApi(table, "mXparser#setToFractionInitSearchSize(J)V",
            static_cast<void (*)(Long)>(&mXparser::setToFractionInitSearchSize));
        addApi(table, "mXparser#setToOverrideBuiltinTokens()V",
            static_cast<void (*)()>(&mXparser::setToOverrideBuiltinTokens));
        addApi(table, "mXparser#setUlpRounding(Z)V",
            static_cast<void (*)(bool)>(&mXparser::setUlpRounding));
        addApi(table, "mXparser#toFraction(D)[D",
            static_cast<ArrayPtr<double> (*)(double)>(&mXparser::toFraction));
        addApi(table, "mXparser#toFractionString(D)Ljava/lang/String;",
            static_cast<StringPtr (*)(double)>(&mXparser::toFractionString));
        addApi(table, "mXparser#toMixedFraction(D)[D",
            static_cast<ArrayPtr<double> (*)(double)>(&mXparser::toMixedFraction));
        addApi(table, "mXparser#toMixedFractionString(D)Ljava/lang/String;",
            static_cast<StringPtr (*)(double)>(&mXparser::toMixedFractionString));
        addApi(table, "mXparser#unmodifyAllBuiltinTokens()V",
            static_cast<void (*)()>(&mXparser::unmodifyAllBuiltinTokens));
        addApi(table, "mXparser#unmodifyBuiltinTokens([Ljava/lang/String;)V",
            static_cast<void (*)(const ListPtr<StringPtr> &)>(&mXparser::unmodifyBuiltinTokens));
        addApi(table, "mXparser#unremoveAllBuiltinTokens()V",
            static_cast<void (*)()>(&mXparser::unremoveAllBuiltinTokens));
        addApi(table, "mXparser#unremoveBuiltinTokens([Ljava/lang/String;)V",
            static_cast<void (*)(const ListPtr<StringPtr> &)>(&mXparser::unremoveBuiltinTokens));
        addApi(table, "mXparser#wait(I)V",
            static_cast<void (*)(int)>(&mXparser::wait));
        addApi(table, "mXparser#warmUpBeforeConcurrentUse()Z",
            static_cast<bool (*)()>(&mXparser::warmUpBeforeConcurrentUse));
    }
}
