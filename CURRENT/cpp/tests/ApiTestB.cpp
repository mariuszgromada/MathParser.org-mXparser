/*
 * @(#)ApiTestB.cpp        6.2.0    2026-12-05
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

#include <cstdint>
#include <cstdlib>
#include <cstring>
#include <array>
#include <iomanip>
#include <sstream>
#include "Miscellaneous.hpp"
#include "org/mariuszgromada/math/mxparser.hpp"
#include "org/mariuszgromada/math/mxparser/syntaxchecker/SyntaxChecker.hpp"
#include "org/mariuszgromada/math/mxparser/syntaxchecker/SyntaxCheckerTokenManager.hpp"
#include "org/mariuszgromada/math/mxparser/syntaxchecker/CharStream.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesFunctionsStd.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesStd.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesUser.hpp"
#include "org/mariuszgromada/math/mxparser/Argument.hpp"
#include "org/mariuszgromada/math/mxparser/ArgumentExtension.hpp"
#include "org/mariuszgromada/math/mxparser/CalcStepRecord.hpp"
#include "org/mariuszgromada/math/mxparser/CalcStepRecord.hpp"
#include "org/mariuszgromada/math/mxparser/CalcStepsRegister.hpp"
#include "org/mariuszgromada/math/mxparser/Constant.hpp"
#include "org/mariuszgromada/math/mxparser/Expression.hpp"
#include "org/mariuszgromada/math/mxparser/Expression.hpp"
#include "org/mariuszgromada/math/mxparser/Function.hpp"
#include "org/mariuszgromada/math/mxparser/FunctionExtension.hpp"
#include "org/mariuszgromada/math/mxparser/FunctionExtensionVariadic.hpp"
#include "org/mariuszgromada/math/mxparser/License.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/BinaryRelations.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/BooleanAlgebra.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/MathConstants.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/MathFunctions.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/NumberTheory.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/SpecialFunctions.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/SpecialValue.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/SpecialValueTrigonometric.hpp"
#include "org/mariuszgromada/math/mxparser/mXparser.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/BinaryRelation.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/BitwiseOperator.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/BooleanOperator.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/CalculusOperator.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Function1Arg.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Function2Arg.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Function3Arg.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/FunctionVariadic.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Operator.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/ParserSymbol.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/RandomVariable.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Unit.hpp"
#include "org/mariuszgromada/math/mxparser/RecursiveArgument.hpp"
#include "org/mariuszgromada/math/mxparser/SerializationUtils.hpp"
#include "org/mariuszgromada/math/mxparser/StringModel.hpp"
#include "org/mariuszgromada/math/mxparser/StringResources.hpp"
#include "org/mariuszgromada/math/mxparser/StringUtils.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/Double.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/List.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/List.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/Math.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/PtrsMap.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/PtrsSet.hpp"
#include <catch2/catch_test_macros.hpp>
#include <catch2/matchers/catch_matchers.hpp>
#include <catch2/internal/catch_assertion_handler.hpp>
#include <catch2/internal/catch_decomposer.hpp>
#include <catch2/internal/catch_preprocessor_internal_stringify.hpp>
#include <cereal/archives/binary.hpp>
#include <cereal/cereal.hpp>
#include <cereal/types/map.hpp>
#include <cereal/types/memory.hpp>
#include <cereal/types/memory.hpp>
#include <cereal/types/polymorphic.hpp>
#include <cereal/types/set.hpp>
#include <cereal/types/string.hpp>
#include <cereal/types/unordered_map.hpp>
#include <cereal/types/unordered_set.hpp>
#include <cereal/types/vector.hpp>
#include <cstdlib>
#include <filesystem>
#include <iostream>
#include <string>
#include <string>
#include <thread>
#include <stdexcept>
#include <functional>
#include <limits>
#include <cmath>

#include "ApiTestTools.hpp"
#include <cstdint>
#include <cstring>

using namespace org::mariuszgromada::math::mxparser;
using namespace org::mariuszgromada::math::mxparser::mathcollection;
using namespace org::mariuszgromada::math::mxparser::parsertokens;
using namespace org::mariuszgromada::math::mxparser::wrapper;

TEST_CASE("testApi0200", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Argument API - setDescription, getDescription";
	TestCommonTools::consolePrintTestApiStart(200, testDescr);
	ArgumentPtr a = new_Argument("a = 2");
	a->setDescription("b");
	if (*a->getDescription() == UTF("b"))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0201", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Argument API - setVerboseMode, setSilentMode, getVerboseMode";
	TestCommonTools::consolePrintTestApiStart(201, testDescr);
	ArgumentPtr a = new_Argument("a", "2+3");
	a->setVerboseMode();
	bool v1 = a->getVerboseMode();
	a->setSilentMode();
	bool v2 = a->getVerboseMode();
	if (v1 & !v2)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0202", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Expression API - error while calculate - behaviour test";
	TestCommonTools::consolePrintTestApiStart(202, testDescr);
	ArgumentPtr x = new_Argument("x = if(isNaN(x) || x> 3, 100, x/2)");
	x->addArguments(x);
	StringPtr e1 = x->getErrorMessage();
	bool syn = x->checkSyntax();
	StringPtr e2 = x->getErrorMessage();
	double v = x->getArgumentValue();
	StringPtr e3 = x->getErrorMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (StringUtils::contains(e1, stringResources->NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
	    && syn
	    && StringUtils::contains(e2, stringResources->NO_ERRORS_DETECTED)
	    && Double::isNaN(v)
	    && StringUtils::contains(e3, stringResources->RECURSION_CALLS_COUNTER_EXCEEDED)
	    && StringUtils::contains(e3, stringResources->ERROR_WHILE_EXECUTING_THE_CALCULATE)
	    && StringUtils::contains(e3, stringResources->EXCEPTION)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0203", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Argument API - public getComputingTime()";
	TestCommonTools::consolePrintTestApiStart(203, testDescr);
	ArgumentPtr a = new_Argument("a", 2);
	ArgumentPtr b = new_Argument("b", "sum(i, 1, 200000, i)");
	a->getArgumentValue();
	b->getArgumentValue();
	if (a->getComputingTime() == 0 && b->getComputingTime() > 0)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0204", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Argument API - public void setArgumentName(string argumentName)";
	TestCommonTools::consolePrintTestApiStart(204, testDescr);
	ArgumentPtr a = new_Argument("a", 2);
	a->setArgumentName((StringPtr) nullptr);
	ArgumentPtr b = new_Argument("1a2", 2);
	b->setArgumentName((StringPtr) nullptr);
	ArgumentPtr c = new_Argument("1a2", 2);
	c->setArgumentName("c");
	c->setArgumentValue(2);
	ArgumentPtr d = new_Argument("d", 2);
	d->setArgumentName("1a2");
	if (*a->getArgumentName() == UTF("a")
	    && a->checkSyntax()
	    && b->getArgumentName()->length() == 0
	    && *c->getArgumentName() == UTF("c")
	    && c->getArgumentValue() == 2
	    && *d->getArgumentName() == UTF("d")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0205",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Argument API - public void setArgumentExpressionString(string argumentExpressionString)";
	TestCommonTools::consolePrintTestApiStart(205, testDescr);
	ArgumentPtr a = new_Argument("a = 2");
	a->setArgumentExpressionString("2+3");
	ArgumentPtr b = new_Argument("b = 2");
	b->setArgumentExpressionString((StringPtr) nullptr);
	if (a->getArgumentType() == Argument::DEPENDENT_ARGUMENT
	    && a->getArgumentValue() == 5
	    && *a->getArgumentExpressionString() == UTF("2+3")
	    && b->getArgumentType() == Argument::FREE_ARGUMENT
	    && b->getArgumentValue() == 2
	    && *b->getArgumentExpressionString() == UTF("")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0206",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Argument API - public void addDefinitions(PrimitiveElement... elements), public void addArguments(Argument::.. arguments)";
	TestCommonTools::consolePrintTestApiStart(206, testDescr);
	ArgumentPtr x = new_Argument("x = a + b + f(4)");
	ArgumentPtr a = new_Argument("a = 2");
	ConstantPtr b = new_Constant("b = 3");
	FunctionPtr f = new_Function("f(x) = x");
	ArgumentPtr nullElements = nullptr;
	double v1 = x->getArgumentValue();
	StringPtr msg1 = x->getErrorMessage();
	x->addDefinitions(nullElements);
	x->addDefinitions(a, b, f);
	double v2 = x->getArgumentValue();
	StringPtr msg2 = x->getErrorMessage();
	x->removeDefinitions(a, b, f);
	x->removeDefinitions(nullElements);
	double v3 = x->getArgumentValue();
	StringPtr msg3 = x->getErrorMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (Double::isNaN(v1)
	    && StringUtils::contains(msg1, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg1, stringResources->ERRORS_HAVE_BEEN_FOUND)
	    && StringUtils::contains(msg1, "'a'") && StringUtils::contains(msg1, "'b'") &&
	    StringUtils::contains(msg1, "'f'") && !StringUtils::contains(msg1, "[f]")
	    && v2 == 9
	    && StringUtils::contains(msg2, stringResources->NO_ERRORS_DETECTED)
	    && !StringUtils::contains(msg2, "'a'") && !StringUtils::contains(msg2, "'b'") &&
	    StringUtils::contains(msg2, "'f'") && StringUtils::contains(msg2, "[f]")
	    && Double::isNaN(v3)
	    && StringUtils::contains(msg3, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg3, stringResources->ERRORS_HAVE_BEEN_FOUND)
	    && StringUtils::contains(msg3, "'a'") && StringUtils::contains(msg3, "'b'") &&
	    StringUtils::contains(msg3, "'f'") && !StringUtils::contains(msg3, "[f]")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0207",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Argument API - add/remove Arguments, add/remove Constants, add/remove Functions - objects";
	TestCommonTools::consolePrintTestApiStart(207, testDescr);
	ArgumentPtr x = new_Argument("x = a + b + f(4)");
	ArgumentPtr a = new_Argument("a = 2");
	ConstantPtr b = new_Constant("b = 3");
	FunctionPtr f = new_Function("f(x) = x");
	ArgumentPtr nullArg = nullptr;
	ListPtr<ConstantPtr> nullConst = nullptr;
	ListPtr<FunctionPtr> nullFun = nullptr;
	double v1 = x->getArgumentValue();
	StringPtr msg1 = x->getErrorMessage();
	x->addArguments(a);
	x->addArguments(nullArg);
	x->addConstants(b);
	x->addConstants(nullConst);
	x->addFunctions(f);
	x->addFunctions(nullFun);
	double v2 = x->getArgumentValue();
	StringPtr msg2 = x->getErrorMessage();
	x->removeArguments(a);
	x->removeArguments(nullArg);
	x->removeConstants(b);
	x->removeConstants(nullConst);
	x->removeFunctions(f);
	x->removeFunctions(nullFun);
	double v3 = x->getArgumentValue();
	StringPtr msg3 = x->getErrorMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (Double::isNaN(v1)
	    && StringUtils::contains(msg1, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg1, stringResources->ERRORS_HAVE_BEEN_FOUND)
	    && StringUtils::contains(msg1, "'a'") && StringUtils::contains(msg1, "'b'") &&
	    StringUtils::contains(msg1, "'f'") && !StringUtils::contains(msg1, "[f]")
	    && v2 == 9
	    && StringUtils::contains(msg2, stringResources->NO_ERRORS_DETECTED)
	    && !StringUtils::contains(msg2, "'a'") && !StringUtils::contains(msg2, "'b'") &&
	    StringUtils::contains(msg2, "'f'") && StringUtils::contains(msg2, "[f]")
	    && Double::isNaN(v3)
	    && StringUtils::contains(msg3, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg3, stringResources->ERRORS_HAVE_BEEN_FOUND)
	    && StringUtils::contains(msg3, "'a'") && StringUtils::contains(msg3, "'b'") &&
	    StringUtils::contains(msg3, "'f'") && !StringUtils::contains(msg3, "[f]")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0208",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Argument API - addConstants(ListPtr<ConstantPtr> constantsList) / getConstantIndex / getConstant / getConstantsNumber / removeAllConstants";
	TestCommonTools::consolePrintTestApiStart(208, testDescr);
	ArgumentPtr x = new_Argument("x = a + b + c + d");
	ConstantPtr a = new_Constant("a = 1");
	ConstantPtr b = new_Constant("b = 2");
	ConstantPtr c = new_Constant("c = 3");
	ConstantPtr d = new_Constant("d = 4");
	ListPtr<ConstantPtr> constList = new_List<ConstantPtr>();
	constList->add(a);
	constList->add(b);
	constList->add(c);
	constList->add(d);
	bool syn1 = x->checkSyntax();
	StringPtr msg1 = x->getErrorMessage();
	int nconst1 = x->getConstantsNumber();
	int apos0 = x->getConstantIndex((StringPtr) nullptr);
	int apos1 = x->getConstantIndex("a");
	ConstantPtr afound1 = x->getConstant(apos1);
	ConstantPtr afound11 = x->getConstant((StringPtr) nullptr);
	x->addConstants(constList);
	bool syn2 = x->checkSyntax();
	StringPtr msg2 = x->getErrorMessage();
	int nconst2 = x->getConstantsNumber();
	int apos2 = x->getConstantIndex("a");
	ConstantPtr afound2 = x->getConstant(apos2);
	ConstantPtr afound21 = x->getConstant("a");
	x->removeAllConstants();
	bool syn3 = x->checkSyntax();
	StringPtr msg3 = x->getErrorMessage();
	int nconst3 = x->getConstantsNumber();
	int apos3 = x->getConstantIndex("a");
	ConstantPtr afound3 = x->getConstant(apos3);
	ConstantPtr afound31 = x->getConstant("a");
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (!syn1
	    && StringUtils::contains(msg1, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg1, "'a'") && StringUtils::contains(msg1, "'b'") &&
	    StringUtils::contains(msg1, "'c'") && StringUtils::contains(msg1, "'d'")
	    && nconst1 == 0 && apos0 == -1
	    && afound1 == nullptr & afound11 == nullptr
	    && syn2
	    && StringUtils::contains(msg2, stringResources->NO_ERRORS_DETECTED)
	    && !StringUtils::contains(msg2, "'a'") && !StringUtils::contains(msg2, "'b'") && !
	    StringUtils::contains(msg2, "'c'") && !StringUtils::contains(msg2, "'d'")
	    && nconst2 == 4 && apos2 == 0
	    && afound2 == afound21 && *afound2->getConstantName() == UTF("a")
	    && !syn3
	    && StringUtils::contains(msg3, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg3, "'a'") && StringUtils::contains(msg3, "'b'") &&
	    StringUtils::contains(msg3, "'c'") && StringUtils::contains(msg3, "'d'")
	    && nconst3 == 0 && apos3 == -1
	    && afound3 == nullptr & afound31 == nullptr
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0209",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Argument API - defineArguments(String... argumentsNames / getArgumentIndex(string argumentName) / getArgument(string argumentName) / getArgument(int argumentIndex) / getArgumentsNumber() / removeAllArguments()";
	TestCommonTools::consolePrintTestApiStart(209, testDescr);
	ArgumentPtr x = new_Argument("x = a+b+c+d+e+f");
	ListPtr<StringPtr> nullStr = nullptr;
	x->defineArguments(nullStr);
	bool syn1 = x->checkSyntax();
	StringPtr msg1 = x->getErrorMessage();
	int narg1 = x->getArgumentsNumber();
	int apos0 = x->getArgumentIndex((StringPtr) nullptr);
	int apos1 = x->getArgumentIndex("a");
	ArgumentPtr afound1 = x->getArgument(apos1);
	ArgumentPtr afound11 = x->getArgument("a");
	x->defineArguments("c", "a", "b");
	bool syn2 = x->checkSyntax();
	StringPtr msg2 = x->getErrorMessage();
	int narg2 = x->getArgumentsNumber();
	int apos2 = x->getArgumentIndex("a");
	ArgumentPtr afound2 = x->getArgument(apos2);
	ArgumentPtr afound21 = x->getArgument("a");
	x->defineArguments(nullStr);
	x->defineArguments("d", "f");
	bool syn3 = x->checkSyntax();
	StringPtr msg3 = x->getErrorMessage();
	int narg3 = x->getArgumentsNumber();
	int apos3 = x->getArgumentIndex("a");
	ArgumentPtr afound3 = x->getArgument(apos3);
	ArgumentPtr afound31 = x->getArgument("a");
	x->removeAllArguments();
	x->defineArguments(nullStr);
	bool syn4 = x->checkSyntax();
	StringPtr msg4 = x->getErrorMessage();
	int narg4 = x->getArgumentsNumber();
	int apos4 = x->getArgumentIndex("a");
	ArgumentPtr afound4 = x->getArgument(apos4);
	ArgumentPtr afound41 = x->getArgument("a");
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (!syn1
	    && StringUtils::contains(msg1, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg1, "'a'") && StringUtils::contains(msg1, "'b'") &&
	    StringUtils::contains(msg1, "'c'") && StringUtils::contains(msg1, "'d'") && StringUtils::contains(msg1, "'f'")
	    && narg1 == 0 && apos0 == -1 && apos1 == -1
	    && afound1 == nullptr && afound11 == nullptr
	    && !syn2
	    && StringUtils::contains(msg2, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg2, "'d'") && StringUtils::contains(msg2, "'f'")
	    && narg2 == 3 && apos2 == 1
	    && afound2 == afound21 && *afound2->getArgumentName() == UTF("a")
	    && syn3
	    && StringUtils::contains(msg3, stringResources->NO_ERRORS_DETECTED)
	    && !StringUtils::contains(msg3, "'a'") && !StringUtils::contains(msg3, "'b'") && !
	    StringUtils::contains(msg3, "'c'") && !StringUtils::contains(msg3, "'d'") && !StringUtils::contains(msg3, "'f'")
	    && narg3 == 5 && apos3 == 1
	    && afound3 == afound31 && *afound3->getArgumentName() == UTF("a")
	    && !syn4
	    && StringUtils::contains(msg4, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg4, "'a'") && StringUtils::contains(msg4, "'b'") &&
	    StringUtils::contains(msg4, "'c'") && StringUtils::contains(msg4, "'d'") && StringUtils::contains(msg4, "'f'")
	    && narg4 == 0 && apos4 == -1
	    && afound4 == nullptr && afound41 == nullptr
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0210",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Argument API - defineArguments(String... getFunctionIndex / getFunction / getFunctionsNumber / removeAllFunctions";
	TestCommonTools::consolePrintTestApiStart(210, testDescr);
	ArgumentPtr x = new_Argument("x = a(1)+b(2)+c(3)+d(4)");
	FunctionPtr a = new_Function("a(x) = x");
	FunctionPtr b = new_Function("b(x) = x");
	FunctionPtr c = new_Function("c(x) = x");
	FunctionPtr d = new_Function("d(x) = x");
	int nfun0 = x->getFunctionsNumber();
	x->addFunctions(a, b, c, d);
	bool syn1 = x->checkSyntax();
	StringPtr msg1 = x->getErrorMessage();
	int nfun1 = x->getFunctionsNumber();
	FunctionPtr n1 = x->getFunction((StringPtr) nullptr);
	FunctionPtr n2 = x->getFunction(-1);
	FunctionPtr f = x->getFunction("f");
	int bpos = x->getFunctionIndex("b");
	FunctionPtr b1 = x->getFunction(bpos);
	x->removeAllFunctions();
	int nfun2 = x->getFunctionsNumber();
	bool syn2 = x->checkSyntax();
	StringPtr msg2 = x->getErrorMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (nfun0 == 0
	    && syn1
	    && StringUtils::contains(msg1, stringResources->NO_ERRORS_DETECTED)
	    && nfun1 == 4
	    && n1 == nullptr
	    && n2 == nullptr
	    && f == nullptr
	    && bpos == 1
	    && b1 == b
	    && nfun2 == 0
	    && !syn2
	    && StringUtils::contains(msg2, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg2, "'a'") && StringUtils::contains(msg2, "'b'") &&
	    StringUtils::contains(msg2, "'c'") && StringUtils::contains(msg2, "'d'")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0211", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Argument API - public Argument clone()";
	TestCommonTools::consolePrintTestApiStart(211, testDescr);
	ArgumentPtr xx = new_Argument("x = a(1)+b(2)+c(3)+d(4)");
	FunctionPtr a = new_Function("a(x) = x");
	FunctionPtr b = new_Function("b(x) = x");
	FunctionPtr c = new_Function("c(x) = x");
	FunctionPtr d = new_Function("d(x) = x");
	ArgumentPtr xc = xx->clone();
	if (*xx->getArgumentName() == *xc->getArgumentName()
	    && *xx->getArgumentExpressionString() == *xc->getArgumentExpressionString()
	    && *xx->getDescription() == *xc->getDescription()
	    && xx->getArgumentType() == xc->getArgumentType()
	    && xx->getArgumentBodyType() == xc->getArgumentBodyType()
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0212",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Function API - public Function(string functionName, string functionExpressionString, PrimitiveElement... elements)";
	TestCommonTools::consolePrintTestApiStart(212, testDescr);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	StringPtr nullStr = nullptr;
	ArgumentPtr nullElements = nullptr;
	StringPtr plus23Str = S("2+3");
	StringPtr fStr = S("f");
	ConstantPtr c = new_Constant("c = 1");
	FunctionPtr f1 = new_Function(nullStr, plus23Str, nullElements);
	FunctionPtr f2 = new_Function(fStr, nullStr, nullElements);
	FunctionPtr f3 = new_Function("f", "2+3", nullElements);
	FunctionPtr f4 = new_Function("1f", "2+3", c);
	FunctionPtr f5 = new_Function("f1(", "2+3", c);
	FunctionPtr f6 = new_Function("  f   ", "  2+3 ", c);
	bool syn1 = f1->checkSyntax();
	StringPtr msg1 = f1->getErrorMessage();
	bool syn2 = f2->checkSyntax();
	StringPtr msg2 = f2->getErrorMessage();
	bool syn3 = f3->checkSyntax();
	StringPtr msg3 = f3->getErrorMessage();
	StringPtr msg4 = f4->getErrorMessage();
	bool syn4 = f4->checkSyntax();
	StringPtr msg5 = f5->getErrorMessage();
	bool syn5 = f5->checkSyntax();
	StringPtr msg6 = f6->getErrorMessage();
	bool syn6 = f6->checkSyntax();
	if (!syn1 && StringUtils::contains(msg1, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn2 && StringUtils::contains(msg2, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn3 && StringUtils::contains(msg3, stringResources->PROVIDED_ELEMENTS_ARE_NULL)
	    && !syn4 && StringUtils::contains(msg4, stringResources->INVALID_FUNCTION_NAME)
	    && StringUtils::contains(msg4, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg4, stringResources->PATTERN_EXAMPLES)
	    && !syn5 && StringUtils::contains(msg5, stringResources->INVALID_FUNCTION_NAME)
	    && StringUtils::contains(msg5, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg5, stringResources->PATTERN_EXAMPLES)
	    && syn6 && StringUtils::contains(msg6, stringResources->NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
	    && *f6->getFunctionName() == UTF("f")
	    && *f6->getFunctionExpressionString() == UTF("2+3")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0213",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Function API - Function(string functionName, string  functionExpressionString, String... argumentsNames)";
	TestCommonTools::consolePrintTestApiStart(213, testDescr);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	StringPtr nullStr = nullptr;
	StringPtr fStr = S("f");
	ArgumentPtr nullElements = nullptr;
	FunctionPtr f1 = new_Function(nullStr, "2+3", nullElements);
	FunctionPtr f2 = new_Function(fStr, nullStr, nullElements);
	FunctionPtr f3 = new_Function("f", "2+3", nullElements);
	FunctionPtr f4 = new_Function("1f", "2+3*x", "x");
	FunctionPtr f5 = new_Function("f1( ", "2+3*x", "x");
	FunctionPtr f6 = new_Function("  f   ", "  2+3*x  ", "x");
	bool syn1 = f1->checkSyntax();
	StringPtr msg1 = f1->getErrorMessage();
	bool syn2 = f2->checkSyntax();
	StringPtr msg2 = f2->getErrorMessage();
	bool syn3 = f3->checkSyntax();
	StringPtr msg3 = f3->getErrorMessage();
	StringPtr msg4 = f4->getErrorMessage();
	bool syn4 = f4->checkSyntax();
	StringPtr msg5 = f5->getErrorMessage();
	bool syn5 = f5->checkSyntax();
	StringPtr msg6 = f6->getErrorMessage();
	bool syn6 = f6->checkSyntax();
	if (!syn1 && StringUtils::contains(msg1, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn2 && StringUtils::contains(msg2, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn3 && StringUtils::contains(msg3, stringResources->PROVIDED_ELEMENTS_ARE_NULL)
	    && !syn4 && StringUtils::contains(msg4, stringResources->INVALID_FUNCTION_NAME)
	    && StringUtils::contains(msg4, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg4, stringResources->PATTERN_EXAMPLES)
	    && !syn5 && StringUtils::contains(msg5, stringResources->INVALID_FUNCTION_NAME)
	    && StringUtils::contains(msg5, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg5, stringResources->PATTERN_EXAMPLES)
	    && syn6 && StringUtils::contains(msg6, stringResources->NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
	    && *f6->getFunctionName() == UTF("f")
	    && *f6->getFunctionExpressionString() == UTF("2+3*x")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0214",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - public Function(string functionDefinitionString, PrimitiveElement... elements)";
	TestCommonTools::consolePrintTestApiStart(214, testDescr);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	StringPtr nullStr = nullptr;
	ArgumentPtr nullElements = nullptr;
	ConstantPtr c = new_Constant("c = 1");
	FunctionPtr f1 = new_Function(nullStr, c);
	FunctionPtr f2 = new_Function("f(x) = 2", nullElements);
	FunctionPtr f3 = new_Function(nullStr, nullElements);
	FunctionPtr f4 = new_Function("f = 2+3*x", c);
	FunctionPtr f5 = new_Function(" 2+3*x", c);
	FunctionPtr f6 = new_Function("  f(x)   =   2+3*x   ", c);
	FunctionPtr f7 = new_Function("  f(...)   =   [npar]   ", c);
	bool syn1 = f1->checkSyntax();
	StringPtr msg1 = f1->getErrorMessage();
	bool syn2 = f2->checkSyntax();
	StringPtr msg2 = f2->getErrorMessage();
	bool syn3 = f3->checkSyntax();
	StringPtr msg3 = f3->getErrorMessage();
	StringPtr msg4 = f4->getErrorMessage();
	bool syn4 = f4->checkSyntax();
	StringPtr msg5 = f5->getErrorMessage();
	bool syn5 = f5->checkSyntax();
	StringPtr msg6 = f6->getErrorMessage();
	bool syn6 = f6->checkSyntax();
	StringPtr msg7 = f7->getErrorMessage();
	bool syn7 = f7->checkSyntax();
	if (!syn1 && StringUtils::contains(msg1, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn2 && StringUtils::contains(msg2, stringResources->PROVIDED_ELEMENTS_ARE_NULL)
	    && !syn3 && StringUtils::contains(msg3, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn4 && StringUtils::contains(msg4, stringResources->INVALID_FUNCTION_DEFINITION)
	    && StringUtils::contains(msg4, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg4, stringResources->PATTERN_EXAMPLES)
	    && !syn5 && StringUtils::contains(msg5, stringResources->INVALID_FUNCTION_DEFINITION)
	    && StringUtils::contains(msg5, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg5, stringResources->PATTERN_EXAMPLES)
	    && syn6 && StringUtils::contains(msg6, stringResources->NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
	    && *f6->getFunctionName() == UTF("f")
	    && *f6->getFunctionExpressionString() == UTF("2+3*x")
	    && syn7 && StringUtils::contains(msg7, stringResources->NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
	    && *f7->getFunctionName() == UTF("f")
	    && *f7->getFunctionExpressionString() == UTF("[npar]")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0215",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - public Function(string functionName, FunctionExtension functionExtension)";
	TestCommonTools::consolePrintTestApiStart(215, testDescr);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	StringPtr nullStr = nullptr;
	FunctionExtensionPtr funExtNull = nullptr;
	FunctionExtensionPtr funExt = new_FunExt();
	FunctionPtr f1 = new_Function(nullStr, funExt);
	FunctionPtr f2 = new_Function("f", funExtNull);
	FunctionPtr f3 = new_Function(nullStr, funExtNull);
	FunctionPtr f4 = new_Function("1f", funExt);
	FunctionPtr f5 = new_Function("f1(", funExt);
	FunctionPtr f6 = new_Function("f", funExt);
	bool syn1 = f1->checkSyntax();
	StringPtr msg1 = f1->getErrorMessage();
	bool syn2 = f2->checkSyntax();
	StringPtr msg2 = f2->getErrorMessage();
	bool syn3 = f3->checkSyntax();
	StringPtr msg3 = f3->getErrorMessage();
	StringPtr msg4 = f4->getErrorMessage();
	bool syn4 = f4->checkSyntax();
	StringPtr msg5 = f5->getErrorMessage();
	bool syn5 = f5->checkSyntax();
	StringPtr msg6 = f6->getErrorMessage();
	bool syn6 = f6->checkSyntax();
	if (!syn1 && StringUtils::contains(msg1, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn2 && StringUtils::contains(msg2, stringResources->PROVIDED_EXTENSION_IS_NULL)
	    && !syn3 && StringUtils::contains(msg3, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn4 && StringUtils::contains(msg4, stringResources->INVALID_FUNCTION_NAME)
	    && StringUtils::contains(msg4, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg4, stringResources->PATTERN_EXAMPLES)
	    && !syn5 && StringUtils::contains(msg5, stringResources->INVALID_FUNCTION_NAME)
	    && StringUtils::contains(msg5, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg5, stringResources->PATTERN_EXAMPLES)
	    && syn6 && StringUtils::contains(msg6, stringResources->NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
	    && *f6->getFunctionName() == UTF("f")
	    && f6->getFunctionBodyType() == Function::BODY_EXTENDED
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0216",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Function API - public Function(string functionName, FunctionExtensionVariadic functionExtensionVariadic) + checkSyntax + getErrorMessage";
	TestCommonTools::consolePrintTestApiStart(216, testDescr);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	StringPtr nullStr = nullptr;
	FunctionExtensionVariadicPtr funExtNull = nullptr;
	FunctionExtensionVariadicPtr funExt = new_FunExtVar();
	FunctionPtr f1 = new_Function(nullStr, funExt);
	FunctionPtr f2 = new_Function("f", funExtNull);
	FunctionPtr f3 = new_Function(nullStr, funExtNull);
	FunctionPtr f4 = new_Function("1f", funExt);
	FunctionPtr f5 = new_Function("f1(", funExt);
	FunctionPtr f6 = new_Function("f", funExt);
	bool syn1 = f1->checkSyntax();
	StringPtr msg1 = f1->getErrorMessage();
	bool syn2 = f2->checkSyntax();
	StringPtr msg2 = f2->getErrorMessage();
	bool syn3 = f3->checkSyntax();
	StringPtr msg3 = f3->getErrorMessage();
	StringPtr msg4 = f4->getErrorMessage();
	bool syn4 = f4->checkSyntax();
	StringPtr msg5 = f5->getErrorMessage();
	bool syn5 = f5->checkSyntax();
	StringPtr msg6 = f6->getErrorMessage();
	bool syn6 = f6->checkSyntax();
	if (!syn1 && StringUtils::contains(msg1, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn2 && StringUtils::contains(msg2, stringResources->PROVIDED_EXTENSION_IS_NULL)
	    && !syn3 && StringUtils::contains(msg3, stringResources->PROVIDED_STRING_IS_NULL)
	    && !syn4 && StringUtils::contains(msg4, stringResources->INVALID_FUNCTION_NAME)
	    && StringUtils::contains(msg4, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg4, stringResources->PATTERN_EXAMPLES)
	    && !syn5 && StringUtils::contains(msg5, stringResources->INVALID_FUNCTION_NAME)
	    && StringUtils::contains(msg5, stringResources->PATTERN_DOES_NOT_MATCH)
	    && StringUtils::contains(msg5, stringResources->PATTERN_EXAMPLES)
	    && syn6 && StringUtils::contains(msg6, stringResources->NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
	    && *f6->getFunctionName() == UTF("f")
	    && f6->getFunctionBodyType() == Function::BODY_EXTENDED
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0217",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Function API - setDescription /  setFunctionName / getDescription / getFunctionName / getFunctionExpressionstring / getFunctionBodyType";
	TestCommonTools::consolePrintTestApiStart(217, testDescr);
	FunctionPtr f = new_Function("f(x,y) = 2*x+3*y");
	f->setDescription("This is a new description");
	f->setFunctionName("g");
	f->setFunctionName("1g");
	f->setFunctionName((StringPtr) nullptr);
	f->setDescription((StringPtr) nullptr);
	if (*f->getDescription() == UTF("This is a new description")
	    && *f->getFunctionName() == UTF("g")
	    && *f->getFunctionExpressionString() == UTF("2*x+3*y")
	    && f->getFunctionBodyType() == Function::BODY_RUNTIME
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}


TEST_CASE("testApi0218", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - public double calculate(double... parameters) + getComputingTime";
	TestCommonTools::consolePrintTestApiStart(218, testDescr);
	FunctionPtr fErr = new_Function("f = 2+3");
	FunctionPtr f = new_Function("f(n) = sum(i, 1, n, i)");
	FunctionPtr fVar = new_Function("f(...) = sum(i, 1, par(1), i)");
	FunctionExtensionPtr longComputingFunExt = new_LongComputingFunExt();
	FunctionExtensionVariadicPtr longComputingFunExtVar = new_LongComputingFunExtVar();
	FunctionPtr fExt = new_Function("f", longComputingFunExt);
	FunctionPtr fExtVar = new_Function("f", longComputingFunExtVar);
	double range = 2000000;
	double result = 0;
	for (int i = 1; i <= range; i++)
		result += i;
	ListPtr<double> nullParams = nullptr;
	ListPtr<double> zerLengthParams = new_List<double>();
	double dErr = fErr->calculate(range);
	double tErr = fErr->getComputingTime();
	double dNullParams = f->calculate(nullParams);
	double tNullParams = f->getComputingTime();
	double dZerLengthParams = f->calculate(zerLengthParams);
	double tZerLengthParams = f->getComputingTime();
	double df = f->calculate(range);
	double tf = f->getComputingTime();
	double dfVar = fVar->calculate(range);
	double tfVar = fVar->getComputingTime();
	double dfExt = fExt->calculate(range);
	double tfExt = fExt->getComputingTime();
	double dfExtVar = fExtVar->calculate(range);
	double tfExtVar = fExtVar->getComputingTime();
	if (Double::isNaN(dErr) && tErr == 0
	    && Double::isNaN(dNullParams) && tNullParams == 0
	    && Double::isNaN(dZerLengthParams) && tZerLengthParams == 0
	    && df == result && tf > 0
	    && dfVar == result && tfVar > 0
	    && dfExt == result && tfExt > 0
	    && dfExtVar == result && tfExtVar > 0
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0219", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - public calculate(Argument::.. arguments) + getComputingTime";
	TestCommonTools::consolePrintTestApiStart(219, testDescr);
	FunctionPtr fErr = new_Function("f = 2+3");
	FunctionPtr f = new_Function("f(n) = sum(i, 1, n, i)");
	FunctionPtr fVar = new_Function("f(...) = sum(i, 1, par(1), i)");
	FunctionExtensionPtr longComputingFunExt = new_LongComputingFunExt();
	FunctionExtensionVariadicPtr longComputingFunExtVar = new_LongComputingFunExtVar();
	FunctionPtr fExt = new_Function("f", longComputingFunExt);
	FunctionPtr fExtVar = new_Function("f", longComputingFunExtVar);
	ArgumentPtr range = new_Argument("range = 2000000");
	double result = 0;
	double drange = range->getArgumentValue();
	for (int i = 1; i <= drange; i++)
		result += i;
	ArgumentPtr nullParams = nullptr;
	ListPtr<ArgumentPtr> zerLengthParams = new_List<ArgumentPtr>();
	double dErr = fErr->calculate(range);
	double tErr = fErr->getComputingTime();
	double dNullParams = f->calculate(nullParams);
	double tNullParams = f->getComputingTime();
	double dZerLengthParams = f->calculate(zerLengthParams);
	double tZerLengthParams = f->getComputingTime();
	double df = f->calculate(range);
	double tf = f->getComputingTime();
	double dfVar = fVar->calculate(range);
	double tfVar = fVar->getComputingTime();
	double dfExt = fExt->calculate(range);
	double tfExt = fExt->getComputingTime();
	double dfExtVar = fExtVar->calculate(range);
	double tfExtVar = fExtVar->getComputingTime();
	if (Double::isNaN(dErr) && tErr == 0
	    && Double::isNaN(dNullParams) && tNullParams == 0
	    && Double::isNaN(dZerLengthParams) && tZerLengthParams == 0
	    && df == result && tf > 0
	    && dfVar == result && tfVar > 0
	    && dfExt == result && tfExt > 0
	    && dfExtVar == result && tfExtVar > 0
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0220", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - calculate(CalcStepsRegisterPtr calcStepsRegister) + getComputingTime";
	TestCommonTools::consolePrintTestApiStart(220, testDescr);
	FunctionExtensionPtr longComputingFunExt = new_LongComputingFunExt();
	FunctionExtensionVariadicPtr longComputingFunExtVar = new_LongComputingFunExtVar();
	ArgumentPtr range = new_Argument("range = 2000000");
	FunctionPtr fErr = new_Function("f = 2+3");
	FunctionPtr f = new_Function("f(n) = sum(i, 1, n, i)");
	ExpressionPtr e = new_Expression("f(range)", range, f);
	FunctionPtr fVar = new_Function("f(...) = sum(i, 1, par(1), i)");
	ExpressionPtr eVar = new_Expression("f(range)", range, fVar);
	FunctionPtr fExt = new_Function("f", longComputingFunExt);
	ExpressionPtr eExt = new_Expression("f(range)", range, fExt);
	FunctionPtr fExtVar = new_Function("f", longComputingFunExtVar);
	ExpressionPtr eExtVar = new_Expression("f(range)", range, fExtVar);
	double result = 0;
	double drange = range->getArgumentValue();
	for (int i = 1; i <= drange; i++)
		result += i;
	CalcStepsRegisterPtr calcStepsRegister = nullptr;
	double dErr = fErr->calculate(calcStepsRegister);
	double tErr = fErr->getComputingTime();
	double df = e->calculate(calcStepsRegister);
	double tf = f->getComputingTime();
	double dfVar = eVar->calculate(calcStepsRegister);
	double tfVar = fVar->getComputingTime();
	double dfExt = eExt->calculate(calcStepsRegister);
	double tfExt = fExt->getComputingTime();
	double dfExtVar = eExtVar->calculate(calcStepsRegister);
	double tfExtVar = fExtVar->getComputingTime();
	if (Double::isNaN(dErr) && tErr == 0
	    && df == result && tf > 0
	    && dfVar == result && tfVar > 0
	    && dfExt == result && tfExt > 0
	    && dfExtVar == result && tfExtVar > 0
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0221", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - setArgumentValue";
	TestCommonTools::consolePrintTestApiStart(221, testDescr);
	FunctionPtr fErr = new_Function("f = 2+3");
	FunctionPtr f = new_Function("f(n) = sum(i, 1, n, i)");
	FunctionPtr fVar = new_Function("f(...) = sum(i, 1, par(1), i)");
	FunctionExtensionPtr longComputingFunExt = new_LongComputingFunExt();
	FunctionExtensionVariadicPtr longComputingFunExtVar = new_LongComputingFunExtVar();
	FunctionPtr fExt = new_Function("f", longComputingFunExt);
	FunctionPtr fExtVar = new_Function("f", longComputingFunExtVar);
	double range = 2000000;
	double result = 0;
	for (int i = 1; i <= range; i++)
		result += i;
	fErr->setArgumentValue(0, 1);
	f->setArgumentValue(0, range);
	f->setArgumentValue(-1, -1);
	f->setArgumentValue(10, 10);
	fVar->setArgumentValue(0, range);
	fVar->setArgumentValue(-1, -1);
	fVar->setArgumentValue(10, 10);
	fExt->setArgumentValue(0, range);
	fExt->setArgumentValue(-1, -1);
	fExt->setArgumentValue(10, 10);
	fExtVar->setArgumentValue(0, range);
	fExtVar->setArgumentValue(-1, -1);
	fExtVar->setArgumentValue(10, 10);
	double df = f->calculate();
	double dfVar = fVar->calculate();
	double dfExt = fExt->calculate();
	double dfExtVar = fExtVar->calculate(range);
	if (df == result
	    && Double::isNaN(dfVar)
	    && dfExt == result
	    && dfExtVar == result
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}


TEST_CASE("testApi0222", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - setVerboseMode, setSilentMode, getVerboseMode";
	TestCommonTools::consolePrintTestApiStart(222, testDescr);
	FunctionPtr a = new_Function("a", "2+3", "x");
	a->setVerboseMode();
	bool v1 = a->getVerboseMode();
	a->setSilentMode();
	bool v2 = a->getVerboseMode();
	if (v1 & !v2)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0223",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Function API - public void addDefinitions(PrimitiveElement... elements), public void addArguments(Argument::.. arguments)";
	TestCommonTools::consolePrintTestApiStart(206, testDescr);
	FunctionPtr x = new_Function("x(n) = a + b + f(n)");
	ArgumentPtr a = new_Argument("a = 2");
	ConstantPtr b = new_Constant("b = 3");
	FunctionPtr f = new_Function("f(x) = x");
	ArgumentPtr nullElements = nullptr;
	double v1 = x->calculate(4);
	StringPtr msg1 = x->getErrorMessage();
	x->addDefinitions(nullElements);
	x->addDefinitions(a, b, f);
	double v2 = x->calculate(4);
	StringPtr msg2 = x->getErrorMessage();
	x->removeDefinitions(a, b, f);
	x->removeDefinitions(nullElements);
	double v3 = x->calculate(4);
	StringPtr msg3 = x->getErrorMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (Double::isNaN(v1)
	    && StringUtils::contains(msg1, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg1, stringResources->ERRORS_HAVE_BEEN_FOUND)
	    && StringUtils::contains(msg1, "'a'") && StringUtils::contains(msg1, "'b'") &&
	    StringUtils::contains(msg1, "'f'") && !StringUtils::contains(msg1, "[f]")
	    && v2 == 9
	    && StringUtils::contains(msg2, stringResources->NO_ERRORS_DETECTED)
	    && !StringUtils::contains(msg2, "'a'") && !StringUtils::contains(msg2, "'b'") &&
	    StringUtils::contains(msg2, "'f'") && StringUtils::contains(msg2, "[f]")
	    && Double::isNaN(v3)
	    && StringUtils::contains(msg3, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg3, stringResources->ERRORS_HAVE_BEEN_FOUND)
	    && StringUtils::contains(msg3, "'a'") && StringUtils::contains(msg3, "'b'") &&
	    StringUtils::contains(msg3, "'f'") && !StringUtils::contains(msg3, "[f]")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0224",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - add/remove Arguments, add/remove Constants, add/remove Functions - objects";
	TestCommonTools::consolePrintTestApiStart(224, testDescr);
	FunctionPtr x = new_Function("x(n) = a + b + f(n)");
	ArgumentPtr a = new_Argument("a = 2");
	ConstantPtr b = new_Constant("b = 3");
	FunctionPtr f = new_Function("f(x) = x");
	ArgumentPtr nullArg = nullptr;
	ListPtr<ConstantPtr> nullConst = nullptr;
	ListPtr<FunctionPtr> nullFun = nullptr;
	double v1 = x->calculate(4);
	StringPtr msg1 = x->getErrorMessage();
	x->addArguments(a);
	x->addArguments(nullArg);
	x->addConstants(b);
	x->addConstants(nullConst);
	x->addFunctions(f);
	x->addFunctions(nullFun);
	double v2 = x->calculate(4);
	StringPtr msg2 = x->getErrorMessage();
	x->removeArguments(a);
	x->removeArguments(nullArg);
	x->removeConstants(b);
	x->removeConstants(nullConst);
	x->removeFunctions(f);
	x->removeFunctions(nullFun);
	double v3 = x->calculate(4);
	StringPtr msg3 = x->getErrorMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (Double::isNaN(v1)
	    && StringUtils::contains(msg1, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg1, stringResources->ERRORS_HAVE_BEEN_FOUND)
	    && StringUtils::contains(msg1, "'a'") && StringUtils::contains(msg1, "'b'") &&
	    StringUtils::contains(msg1, "'f'") && !StringUtils::contains(msg1, "[f]")
	    && v2 == 9
	    && StringUtils::contains(msg2, stringResources->NO_ERRORS_DETECTED)
	    && !StringUtils::contains(msg2, "'a'") && !StringUtils::contains(msg2, "'b'") &&
	    StringUtils::contains(msg2, "'f'") && StringUtils::contains(msg2, "[f]")
	    && Double::isNaN(v3)
	    && StringUtils::contains(msg3, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg3, stringResources->ERRORS_HAVE_BEEN_FOUND)
	    && StringUtils::contains(msg3, "'a'") && StringUtils::contains(msg3, "'b'") &&
	    StringUtils::contains(msg3, "'f'") && !StringUtils::contains(msg3, "[f]")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0225",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Function API - addConstants(ListPtr<ConstantPtr> constantsList) / getConstantIndex / getConstant / getConstantsNumber / removeAllConstants";
	TestCommonTools::consolePrintTestApiStart(225, testDescr);
	FunctionPtr x = new_Function("x(n) = a + b + c + d");
	ConstantPtr a = new_Constant("a = 1");
	ConstantPtr b = new_Constant("b = 2");
	ConstantPtr c = new_Constant("c = 3");
	ConstantPtr d = new_Constant("d = 4");
	ListPtr<ConstantPtr> constList = new_List<ConstantPtr>();
	constList->add(a);
	constList->add(b);
	constList->add(c);
	constList->add(d);
	bool syn1 = x->checkSyntax();
	StringPtr msg1 = x->getErrorMessage();
	int nconst1 = x->getConstantsNumber();
	int apos0 = x->getConstantIndex((StringPtr) nullptr);
	int apos1 = x->getConstantIndex("a");
	ConstantPtr afound1 = x->getConstant(apos1);
	ConstantPtr afound11 = x->getConstant((StringPtr) nullptr);
	x->addConstants(constList);
	bool syn2 = x->checkSyntax();
	StringPtr msg2 = x->getErrorMessage();
	int nconst2 = x->getConstantsNumber();
	int apos2 = x->getConstantIndex("a");
	ConstantPtr afound2 = x->getConstant(apos2);
	ConstantPtr afound21 = x->getConstant("a");
	x->removeAllConstants();
	bool syn3 = x->checkSyntax();
	StringPtr msg3 = x->getErrorMessage();
	int nconst3 = x->getConstantsNumber();
	int apos3 = x->getConstantIndex("a");
	ConstantPtr afound3 = x->getConstant(apos3);
	ConstantPtr afound31 = x->getConstant("a");
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (!syn1
	    && StringUtils::contains(msg1, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg1, "'a'") && StringUtils::contains(msg1, "'b'") &&
	    StringUtils::contains(msg1, "'c'") && StringUtils::contains(msg1, "'d'")
	    && nconst1 == 0 && apos0 == -1
	    && afound1 == nullptr & afound11 == nullptr
	    && syn2
	    && StringUtils::contains(msg2, stringResources->NO_ERRORS_DETECTED)
	    && !StringUtils::contains(msg2, "'a'") && !StringUtils::contains(msg2, "'b'") && !
	    StringUtils::contains(msg2, "'c'") && !StringUtils::contains(msg2, "'d'")
	    && nconst2 == 4 && apos2 == 0
	    && afound2 == afound21 && *afound2->getConstantName() == UTF("a")
	    && !syn3
	    && StringUtils::contains(msg3, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg3, "'a'") && StringUtils::contains(msg3, "'b'") &&
	    StringUtils::contains(msg3, "'c'") && StringUtils::contains(msg3, "'d'")
	    && nconst3 == 0 && apos3 == -1
	    && afound3 == nullptr & afound31 == nullptr
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0226",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Function API - defineArguments(String... argumentsNames) / getArgumentIndex(string argumentName) / getArgument(string argumentName) / getArgument(int argumentIndex) / getArgumentsNumber() / removeAllArguments()";
	TestCommonTools::consolePrintTestApiStart(226, testDescr);
	FunctionPtr x = new_Function("x(n) = a+b+c+d+e+f");
	ListPtr<StringPtr> nullStr = nullptr;
	x->defineArguments(nullStr);
	bool syn1 = x->checkSyntax();
	StringPtr msg1 = x->getErrorMessage();
	int narg1 = x->getArgumentsNumber();
	int apos0 = x->getArgumentIndex((StringPtr) nullptr);
	int apos1 = x->getArgumentIndex("a");
	ArgumentPtr afound1 = x->getArgument(apos1);
	ArgumentPtr afound11 = x->getArgument("a");
	x->defineArguments("c", "a", "b");
	bool syn2 = x->checkSyntax();
	StringPtr msg2 = x->getErrorMessage();
	int narg2 = x->getArgumentsNumber();
	int apos2 = x->getArgumentIndex("a");
	ArgumentPtr afound2 = x->getArgument(apos2);
	ArgumentPtr afound21 = x->getArgument("a");
	x->defineArguments(nullStr);
	x->defineArguments("d", "f");
	bool syn3 = x->checkSyntax();
	StringPtr msg3 = x->getErrorMessage();
	int narg3 = x->getArgumentsNumber();
	int apos3 = x->getArgumentIndex("a");
	ArgumentPtr afound3 = x->getArgument(apos3);
	ArgumentPtr afound31 = x->getArgument("a");
	x->removeAllArguments();
	x->defineArguments(nullStr);
	bool syn4 = x->checkSyntax();
	StringPtr msg4 = x->getErrorMessage();
	int narg4 = x->getArgumentsNumber();
	int apos4 = x->getArgumentIndex("a");
	ArgumentPtr afound4 = x->getArgument(apos4);
	ArgumentPtr afound41 = x->getArgument("a");
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (!syn1
	    && StringUtils::contains(msg1, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg1, "'a'") && StringUtils::contains(msg1, "'b'") &&
	    StringUtils::contains(msg1, "'c'") && StringUtils::contains(msg1, "'d'") && StringUtils::contains(msg1, "'f'")
	    && narg1 == 1 && apos0 == -1 && apos1 == -1
	    && afound1 == nullptr && afound11 == nullptr
	    && !syn2
	    && StringUtils::contains(msg2, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg2, "'d'") && StringUtils::contains(msg2, "'f'")
	    && narg2 == 4 && apos2 == 2
	    && afound2 == afound21 && *afound2->getArgumentName() == UTF("a")
	    && syn3
	    && StringUtils::contains(msg3, stringResources->NO_ERRORS_DETECTED)
	    && !StringUtils::contains(msg3, "'a'") && !StringUtils::contains(msg3, "'b'") && !
	    StringUtils::contains(msg3, "'c'") && !StringUtils::contains(msg3, "'d'") && !StringUtils::contains(msg3, "'f'")
	    && narg3 == 6 && apos3 == 2
	    && afound3 == afound31 && *afound3->getArgumentName() == UTF("a")
	    && !syn4
	    && StringUtils::contains(msg4, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg4, "'a'") && StringUtils::contains(msg4, "'b'") &&
	    StringUtils::contains(msg4, "'c'") && StringUtils::contains(msg4, "'d'") && StringUtils::contains(msg4, "'f'")
	    && narg4 == 0 && apos4 == -1
	    && afound4 == nullptr && afound41 == nullptr
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0227",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"Function API - defineArguments(String... getFunctionIndex / getFunction / getFunctionsNumber / removeAllFunctions";
	TestCommonTools::consolePrintTestApiStart(227, testDescr);
	FunctionPtr x = new_Function("x(n) = a(1)+b(2)+c(3)+d(4)");
	FunctionPtr a = new_Function("a(x) = x");
	FunctionPtr b = new_Function("b(x) = x");
	FunctionPtr c = new_Function("c(x) = x");
	FunctionPtr d = new_Function("d(x) = x");
	int nfun0 = x->getFunctionsNumber();
	x->addFunctions(a, b, c, d);
	bool syn1 = x->checkSyntax();
	StringPtr msg1 = x->getErrorMessage();
	int nfun1 = x->getFunctionsNumber();
	FunctionPtr n1 = x->getFunction((StringPtr) nullptr);
	FunctionPtr n2 = x->getFunction(-1);
	FunctionPtr f = x->getFunction("f");
	int bpos = x->getFunctionIndex("b");
	FunctionPtr b1 = x->getFunction(bpos);
	x->removeAllFunctions();
	int nfun2 = x->getFunctionsNumber();
	bool syn2 = x->checkSyntax();
	StringPtr msg2 = x->getErrorMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (nfun0 == 0
	    && syn1
	    && StringUtils::contains(msg1, stringResources->NO_ERRORS_DETECTED)
	    && nfun1 == 4
	    && n1 == nullptr
	    && n2 == nullptr
	    && f == nullptr
	    && bpos == 2
	    && b1 == b
	    && nfun2 == 0
	    && !syn2
	    && StringUtils::contains(msg2, stringResources->INVALID_TOKEN)
	    && StringUtils::contains(msg2, "'a'") && StringUtils::contains(msg2, "'b'") &&
	    StringUtils::contains(msg2, "'c'") && StringUtils::contains(msg2, "'d'")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0228", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - getRecursiveMode";
	TestCommonTools::consolePrintTestApiStart(228, testDescr);
	FunctionPtr f1 = new_Function("f1(n) = if(n > 1; n*f1(n-1); 1)");
	FunctionPtr f2 = new_Function("f2(n) = if(n > 1; n*sin(n-1); 1)");
	bool syn1 = f1->checkSyntax();
	bool syn2 = f2->checkSyntax();
	if (syn1 && syn2 && f1->getRecursiveMode() && !f2->getRecursiveMode())
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0229", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - getParametersNumber / setParametersNumber / getParameterName";
	TestCommonTools::consolePrintTestApiStart(229, testDescr);
	FunctionPtr f1 = new_Function("f1(x) = 2*x");
	FunctionPtr f2 = new_Function("f2(x,y) = x+y");
	FunctionPtr f3 = new_Function("f3(...) = [npar]");
	FunctionExtensionPtr funExt = new_FunExt();
	FunctionExtensionVariadicPtr funExtVar = new_FunExtVar();
	FunctionPtr f4 = new_Function("f4", funExt);
	FunctionPtr f5 = new_Function("f4", funExtVar);
	FunctionPtr f6 = new_Function("f6(x,y) = x+y");
	int n1 = f1->getParametersNumber();
	f1->calculate(1, 2, 3, 4, 5);
	int n11 = f1->getParametersNumber();
	int n2 = f2->getParametersNumber();
	f2->calculate(1, 2, 3, 4, 5);
	int n21 = f2->getParametersNumber();
	int n3 = f3->getParametersNumber();
	f3->calculate(1, 2, 3, 4, 5);
	int n31 = f3->getParametersNumber();
	int n4 = f4->getParametersNumber();
	f4->calculate(1, 2, 3, 4, 5);
	int n41 = f4->getParametersNumber();
	int n5 = f5->getParametersNumber();
	f5->calculate(1, 2, 3, 4, 5);
	int n51 = f5->getParametersNumber();
	int n6 = f6->getParametersNumber();
	f6->setParametersNumber(-1);
	int n61 = f6->getParametersNumber();
	f6->setParametersNumber(3);
	int n62 = f6->getParametersNumber();
	StringPtr x1 = f1->getParameterName(0);
	StringPtr x11 = f1->getParameterName(-1);
	StringPtr x12 = f1->getParameterName(10);
	StringPtr x2 = f2->getParameterName(0);
	StringPtr x21 = f2->getParameterName(1);
	StringPtr x22 = f2->getParameterName(10);
	StringPtr x3 = f3->getParameterName(0);
	StringPtr x31 = f3->getParameterName(-1);
	StringPtr x32 = f3->getParameterName(10);
	StringPtr x4 = f4->getParameterName(1);
	StringPtr x41 = f4->getParameterName(-1);
	StringPtr x42 = f4->getParameterName(10);
	StringPtr x5 = f5->getParameterName(1);
	StringPtr x51 = f5->getParameterName(-1);
	StringPtr x52 = f5->getParameterName(10);
	if (n1 == 1 && n11 == 1
	    && n2 == 2 && n21 == 2
	    && n3 == -1 && n31 == 5
	    && n4 == 2 && n41 == 2
	    && n5 == -1 && n51 == 5
	    && n6 == 2 && n61 == 2 && n62 == 3
	    && *x1 == UTF("x") && *x11 == UTF("") && *x12 == UTF("")
	    && *x2 == UTF("x") && *x21 == UTF("y") && *x22 == UTF("")
	    && *x3 == UTF("") && *x31 == UTF("") && *x32 == UTF("")
	    && *x4 == UTF("y") && *x41 == UTF("") && *x42 == UTF("")
	    && *x5 == UTF("") && *x51 == UTF("") && *x52 == UTF("")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0230", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "console print always true test - just for API use & test coverage";
	TestCommonTools::consolePrintTestApiStart(230, testDescr);
	mXparser::consolePrintln("test");
	mXparser::consolePrintln();
	mXparser::consolePrint("test");
	mXparser::consolePrintHelp();
	mXparser::consolePrintLicense();
	mXparser::consolePrintSettings();
	mXparser::consolePrintSettings("aaa");
	ArrayPtr<StringPtr> strArray = new_Array<StringPtr>(2);
	(*strArray)(0) = S("a");
	(*strArray)(1) = S("b");
	ListPtr<StringPtr> nullStrArray = nullptr;
	mXparser::consolePrintln(strArray);
	mXparser::consolePrintln(nullStrArray);
	mXparser::consolePrintHelp("sin");
	ArgumentPtr x = new_Argument("x = 2");
	ConstantPtr c = new_Constant("c  = 3");
	FunctionPtr f = new_Function("f(x,y,z)=x*y*z");
	RecursiveArgumentPtr r = new_RecursiveArgument("r(n) = n*r(n-1)");
	r->addBaseCase(1, 1);
	ExpressionPtr e = new_Expression("2+2 + x + c + f(1,2,3) + r(5)", x, c, f, r);
	mXparser::consolePrintTokens(e->getCopyOfInitialTokens());
	mXparser::consolePrintln(e->getCopyOfInitialTokens());
	e->consolePrintCopyOfInitialTokens();
	StringModel::getStringResources()->print();
	StringModel::getStringResources()->printInitSrc();
	StringModel::print();
	StringModel::printDescriptions();
	License::consolePrintLicense();
	mXparser::resetConsoleOutput();
	mXparser::setConsolePrefix("aaa");
	mXparser::setDefaultConsolePrefix();
	mXparser::setConsoleOutputPrefix("aaa");
	mXparser::setDefaultConsoleOutputPrefix();
	CalcStepsRegisterPtr calcStepsRegister = new_CalcStepsRegister();
	e->setVerboseMode();
	e->calculate(calcStepsRegister);
	e->setSilentMode();
	calcStepsRegister->consolePrint();
	testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0231", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - consolePrintln / consolePrintln / resetConsoleOutput / getConsoleOutput / setConsoleOutputPrefix";
	TestCommonTools::consolePrintTestApiStart(231, testDescr);
	mXparser::resetConsoleOutput();
	StringPtr cleanA = mXparser::getConsoleOutput();
	mXparser::setConsoleOutputPrefix("TEST A: ");
	mXparser::consolePrintln("A1");
	mXparser::consolePrintln("A2");
	StringPtr testA = mXparser::getConsoleOutput();
	mXparser::setConsoleOutputPrefix("TEST B: ");
	mXparser::consolePrint("B1");
	mXparser::consolePrintln("B2");
	StringPtr testB = mXparser::getConsoleOutput();
	mXparser::resetConsoleOutput();
	StringPtr cleanB = mXparser::getConsoleOutput();
	mXparser::setDefaultConsoleOutputPrefix();
	mXparser::consolePrintln("C1");
	mXparser::consolePrintln("C2");
	StringPtr testC = mXparser::getConsoleOutput();
	mXparser::resetConsoleOutput();
	StringPtr cleanC = mXparser::getConsoleOutput();
	StringPtr newLine = StringInvariant::NEW_LINE;
	StringPtr resultA =
			"TEST A: A1" + newLine +
			"TEST A: A2" + newLine +
			"TEST A: ";
	StringPtr resultB =
			"TEST A: A1" + newLine +
			"TEST A: A2" + newLine +
			"TEST A: B1B2" + newLine +
			"TEST B: ";
	StringPtr defaultPrefix = "[mXparser-v." + mXparser::VERSION + "] ";
	StringPtr resultC =
			defaultPrefix + "C1" + newLine +
			defaultPrefix + "C2" + newLine +
			defaultPrefix;
	if (*testA == *resultA && cleanA->length() == 0
	    && *testB == *resultB && cleanB->length() == 0
	    && *testC == *resultC && cleanC->length() == 0
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0232", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getLicense";
	TestCommonTools::consolePrintTestApiStart(232, testDescr);
	StringPtr license1 = License::geTermsOfAgreement();
	StringPtr license2 = License::MATHPARSERORG_MXPARSER_DUAL_LICENSE_AGREEMENT;
	StringPtr license3 = mXparser::LICENSE;
	StringPtr license4 = mXparser::getLicense();
	if (*license1 == *license2 && StringUtils::contains(license3, license1) &&
	    StringUtils::contains(license4, license1))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0233",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - mXparser::cancelCurrentCalculation / wait / resetCancelCurrentCalculationFlag";
	TestCommonTools::consolePrintTestApiStart(233, testDescr);
	mXparser::resetCancelCurrentCalculationFlag();
	bool isCancelled0 = mXparser::isCurrentCalculationCancelled();
	LongTestPtr runner = new_LongTest();
	bool isAlive0 = runner->isAlive;
	std::thread thread = std::thread(&LongTest::run, runner);
	mXparser::wait(300);
	bool isCancelled1 = mXparser::isCurrentCalculationCancelled();
	bool isAlive1 = runner->isAlive;
	double v1 = runner->v;
	mXparser::wait(1000);
	bool isCancelled2 = mXparser::isCurrentCalculationCancelled();
	bool isAlive2 = runner->isAlive;
	double v2 = runner->v;
	mXparser::wait(1000);
	double v3 = runner->v;
	bool isCancelled3 = mXparser::isCurrentCalculationCancelled();
	bool isAlive3 = runner->isAlive;
	mXparser::cancelCurrentCalculation();
	mXparser::wait(1000);
	bool isCancelled4 = mXparser::isCurrentCalculationCancelled();
	bool isAlive4 = runner->isAlive;
	double v4 = runner->v;
	mXparser::resetCancelCurrentCalculationFlag();
	bool isCancelled5 = mXparser::isCurrentCalculationCancelled();
	bool isAlive5 = runner->isAlive;
	thread.detach();
	if (!isCancelled0 && !isAlive0
	    && !isCancelled1 && v1 == 0 && isAlive1
	    && !isCancelled2 && v2 == 0 && isAlive2
	    && !isCancelled3 && v3 == 0 && isAlive3
	    && isCancelled4 && Double::isNaN(v4) && !isAlive4
	    && !isCancelled5 && !isAlive5
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0234", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Constant API - public Constant(string constantName, double constantValue)";
	TestCommonTools::consolePrintTestApiStart(234, testDescr);
	mXparser::resetCancelCurrentCalculationFlag();
	StringPtr nullStr = nullptr;
	ConstantPtr c1 = new_Constant(nullStr, 1);
	ConstantPtr c2 = new_Constant("1a", 1);
	ConstantPtr c3 = new_Constant("2+3", 1);
	ConstantPtr c4 = new_Constant("f(1)", 1);
	ConstantPtr c5 = new_Constant("a", 1);
	ConstantPtr c6 = new_Constant("a1", 2);
	ConstantPtr c7 = new_Constant(" [a1]   ", 3);
	StringPtr msg1 = c1->getErrorMessage();
	StringPtr msg2 = c2->getErrorMessage();
	StringPtr msg3 = c3->getErrorMessage();
	StringPtr msg4 = c4->getErrorMessage();
	StringPtr msg5 = c5->getErrorMessage();
	StringPtr msg6 = c6->getErrorMessage();
	StringPtr msg7 = c7->getErrorMessage();
	bool syn1 = c1->getSyntaxStatus();
	bool syn2 = c2->getSyntaxStatus();
	bool syn3 = c3->getSyntaxStatus();
	bool syn4 = c4->getSyntaxStatus();
	bool syn5 = c5->getSyntaxStatus();
	bool syn6 = c6->getSyntaxStatus();
	bool syn7 = c7->getSyntaxStatus();
	StringPtr n1 = c1->getConstantName();
	StringPtr n2 = c2->getConstantName();
	StringPtr n3 = c3->getConstantName();
	StringPtr n4 = c4->getConstantName();
	StringPtr n5 = c5->getConstantName();
	StringPtr n6 = c6->getConstantName();
	StringPtr n7 = c7->getConstantName();
	double v1 = c1->getConstantValue();
	double v2 = c2->getConstantValue();
	double v3 = c3->getConstantValue();
	double v4 = c4->getConstantValue();
	double v5 = c5->getConstantValue();
	double v6 = c6->getConstantValue();
	double v7 = c7->getConstantValue();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (!syn1 && StringUtils::contains(msg1, stringResources->PROVIDED_STRING_IS_NULL) && Double::isNaN(v1) && *n1 ==
	    UTF("")
	    && !syn2 && StringUtils::contains(msg2, stringResources->INVALID_CONSTANT_NAME) && Double::isNaN(v2) && *n2 ==
	    UTF("")
	    && !syn3 && StringUtils::contains(msg3, stringResources->INVALID_CONSTANT_NAME) && Double::isNaN(v3) && *n3 ==
	    UTF("")
	    && !syn4 && StringUtils::contains(msg4, stringResources->INVALID_CONSTANT_NAME) && Double::isNaN(v4) && *n4 ==
	    UTF("")
	    && syn5 && StringUtils::contains(msg5, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v5 == 1 &&
	    *n5 == UTF("a")
	    && syn6 && StringUtils::contains(msg6, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v6 == 2 &&
	    *n6 == UTF("a1")
	    && syn7 && StringUtils::contains(msg7, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v7 == 3 &&
	    *n7 == UTF("[a1]")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0235",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Constant API - public Constant(string constantName, double constantValue, string description)";
	TestCommonTools::consolePrintTestApiStart(235, testDescr);
	mXparser::resetCancelCurrentCalculationFlag();
	StringPtr nullStr = nullptr;
	StringPtr aStr = S("a");
	const char *description = "test description";
	StringPtr descriptionPtr = S(description);
	ConstantPtr c1 = new_Constant(nullStr, 1, descriptionPtr);
	ConstantPtr c2 = new_Constant(aStr, 1, nullStr);
	ConstantPtr c3 = new_Constant("2+3", 1, description);
	ConstantPtr c4 = new_Constant("f(1)", 1, description);
	ConstantPtr c5 = new_Constant("a", 1, description);
	ConstantPtr c6 = new_Constant("a1", 2, description);
	ConstantPtr c7 = new_Constant(" [a1]   ", 3, description);
	StringPtr msg1 = c1->getErrorMessage();
	StringPtr msg2 = c2->getErrorMessage();
	StringPtr msg3 = c3->getErrorMessage();
	StringPtr msg4 = c4->getErrorMessage();
	StringPtr msg5 = c5->getErrorMessage();
	StringPtr msg6 = c6->getErrorMessage();
	StringPtr msg7 = c7->getErrorMessage();
	bool syn1 = c1->getSyntaxStatus();
	bool syn2 = c2->getSyntaxStatus();
	bool syn3 = c3->getSyntaxStatus();
	bool syn4 = c4->getSyntaxStatus();
	bool syn5 = c5->getSyntaxStatus();
	bool syn6 = c6->getSyntaxStatus();
	bool syn7 = c7->getSyntaxStatus();
	StringPtr n1 = c1->getConstantName();
	StringPtr n2 = c2->getConstantName();
	StringPtr n3 = c3->getConstantName();
	StringPtr n4 = c4->getConstantName();
	StringPtr n5 = c5->getConstantName();
	StringPtr n6 = c6->getConstantName();
	StringPtr n7 = c7->getConstantName();
	StringPtr d1 = c1->getDescription();
	StringPtr d2 = c2->getDescription();
	StringPtr d3 = c3->getDescription();
	StringPtr d4 = c4->getDescription();
	StringPtr d5 = c5->getDescription();
	StringPtr d6 = c6->getDescription();
	StringPtr d7 = c7->getDescription();
	double v1 = c1->getConstantValue();
	double v2 = c2->getConstantValue();
	double v3 = c3->getConstantValue();
	double v4 = c4->getConstantValue();
	double v5 = c5->getConstantValue();
	double v6 = c6->getConstantValue();
	double v7 = c7->getConstantValue();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (!syn1 && StringUtils::contains(msg1, stringResources->PROVIDED_STRING_IS_NULL) && Double::isNaN(v1) && *n1 ==
	    UTF("") && *d1 == UTF("")
	    && !syn2 && StringUtils::contains(msg2, stringResources->PROVIDED_STRING_IS_NULL) && Double::isNaN(v2) && *n2 ==
	    UTF("") && *d2 == UTF("")
	    && !syn3 && StringUtils::contains(msg3, stringResources->INVALID_CONSTANT_NAME) && Double::isNaN(v3) && *n3 ==
	    UTF("") && *d3 == UTF("")
	    && !syn4 && StringUtils::contains(msg4, stringResources->INVALID_CONSTANT_NAME) && Double::isNaN(v4) && *n4 ==
	    UTF("") && *d4 == UTF("")
	    && syn5 && StringUtils::contains(msg5, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v5 == 1 &&
	    *n5 == UTF("a") && *d5 == SC(description)
	    && syn6 && StringUtils::contains(msg6, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v6 == 2 &&
	    *n6 == UTF("a1") && *d6 == SC(description)
	    && syn7 && StringUtils::contains(msg7, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v7 == 3 &&
	    *n7 == UTF("[a1]") && *d7 == SC(description)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0236",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Constant API - public Constant(string constantDefinitionString, PrimitiveElement...elements)";
	TestCommonTools::consolePrintTestApiStart(236, testDescr);
	mXparser::resetCancelCurrentCalculationFlag();
	StringPtr nullStr = nullptr;
	ArgumentPtr nullParams = nullptr;
	ConstantPtr x = new_Constant("x", 4);
	ConstantPtr c1 = new_Constant(nullStr, x);
	ConstantPtr c2 = new_Constant("a", nullParams);
	ConstantPtr c3 = new_Constant("2+3", x);
	ConstantPtr c4 = new_Constant("f(1)", x);
	ConstantPtr c5 = new_Constant("a = 2*x", x);
	ConstantPtr c6 = new_Constant("a1 = 3*x", x);
	ConstantPtr c7 = new_Constant(" [a1]   =   4*x  ", x);
	StringPtr msg1 = c1->getErrorMessage();
	StringPtr msg2 = c2->getErrorMessage();
	StringPtr msg3 = c3->getErrorMessage();
	StringPtr msg4 = c4->getErrorMessage();
	StringPtr msg5 = c5->getErrorMessage();
	StringPtr msg6 = c6->getErrorMessage();
	StringPtr msg7 = c7->getErrorMessage();
	bool syn1 = c1->getSyntaxStatus();
	bool syn2 = c2->getSyntaxStatus();
	bool syn3 = c3->getSyntaxStatus();
	bool syn4 = c4->getSyntaxStatus();
	bool syn5 = c5->getSyntaxStatus();
	bool syn6 = c6->getSyntaxStatus();
	bool syn7 = c7->getSyntaxStatus();
	StringPtr n1 = c1->getConstantName();
	StringPtr n2 = c2->getConstantName();
	StringPtr n3 = c3->getConstantName();
	StringPtr n4 = c4->getConstantName();
	StringPtr n5 = c5->getConstantName();
	StringPtr n6 = c6->getConstantName();
	StringPtr n7 = c7->getConstantName();
	double v1 = c1->getConstantValue();
	double v2 = c2->getConstantValue();
	double v3 = c3->getConstantValue();
	double v4 = c4->getConstantValue();
	double v5 = c5->getConstantValue();
	double v6 = c6->getConstantValue();
	double v7 = c7->getConstantValue();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (!syn1 && StringUtils::contains(msg1, stringResources->PROVIDED_STRING_IS_NULL) && Double::isNaN(v1) && *n1 ==
	    UTF("")
	    && !syn2 && StringUtils::contains(msg2, stringResources->PROVIDED_ELEMENTS_ARE_NULL) && Double::isNaN(v2) && *n2
	    == UTF("")
	    && !syn3 && StringUtils::contains(msg3, stringResources->INVALID_CONSTANT_DEFINITION) && Double::isNaN(v3) && *
	    n3 == UTF("")
	    && !syn4 && StringUtils::contains(msg4, stringResources->INVALID_CONSTANT_DEFINITION) && Double::isNaN(v4) && *
	    n4 == UTF("")
	    && syn5 && StringUtils::contains(msg5, stringResources->NO_ERRORS_DETECTED) && v5 == 8 && *n5 == UTF("a")
	    && syn6 && StringUtils::contains(msg6, stringResources->NO_ERRORS_DETECTED) && v6 == 12 && *n6 == UTF("a1")
	    && syn7 && StringUtils::contains(msg7, stringResources->NO_ERRORS_DETECTED) && v7 == 16 && *n7 == UTF("[a1]")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0237", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Constant API - setConstantName / setConstantValue / setDescription";
	TestCommonTools::consolePrintTestApiStart(237, testDescr);
	mXparser::resetCancelCurrentCalculationFlag();
	StringPtr nullStr = nullptr;
	ConstantPtr x = new_Constant("x", 4);
	ConstantPtr c1 = new_Constant(nullStr, x);
	ConstantPtr c2 = new_Constant("1a", 1);
	ConstantPtr c3 = new_Constant("2+3", x);
	ConstantPtr c4 = new_Constant("f(1)", x);
	ConstantPtr c5 = new_Constant("a = 2*x", x);
	ConstantPtr c6 = new_Constant("a1 = 3*x", x);
	ConstantPtr c7 = new_Constant(" [a1]   =   4*x  ", x);
	c1->setConstantName("[c1]");
	c2->setConstantName("c2");
	c3->setConstantName("c3");
	c4->setConstantName("c4");
	c5->setConstantName((StringPtr) nullStr);
	c6->setConstantName("a1");
	c7->setConstantName("1a");
	c1->setConstantValue(1);
	c2->setConstantValue(2);
	c3->setConstantValue(3);
	c4->setConstantValue(4);
	c5->setConstantValue(5);
	c6->setConstantValue(6);
	c7->setConstantValue(7);
	StringPtr msg1 = c1->getErrorMessage();
	StringPtr msg2 = c2->getErrorMessage();
	StringPtr msg3 = c3->getErrorMessage();
	StringPtr msg4 = c4->getErrorMessage();
	StringPtr msg5 = c5->getErrorMessage();
	StringPtr msg6 = c6->getErrorMessage();
	StringPtr msg7 = c7->getErrorMessage();
	bool syn1 = c1->getSyntaxStatus();
	bool syn2 = c2->getSyntaxStatus();
	bool syn3 = c3->getSyntaxStatus();
	bool syn4 = c4->getSyntaxStatus();
	bool syn5 = c5->getSyntaxStatus();
	bool syn6 = c6->getSyntaxStatus();
	bool syn7 = c7->getSyntaxStatus();
	StringPtr n1 = c1->getConstantName();
	StringPtr n2 = c2->getConstantName();
	StringPtr n3 = c3->getConstantName();
	StringPtr n4 = c4->getConstantName();
	StringPtr n5 = c5->getConstantName();
	StringPtr n6 = c6->getConstantName();
	StringPtr n7 = c7->getConstantName();
	double v1 = c1->getConstantValue();
	double v2 = c2->getConstantValue();
	double v3 = c3->getConstantValue();
	double v4 = c4->getConstantValue();
	double v5 = c5->getConstantValue();
	double v6 = c6->getConstantValue();
	double v7 = c7->getConstantValue();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (syn1 && StringUtils::contains(msg1, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v1 == 1 && *
	    n1 == UTF("[c1]")
	    && syn2 && StringUtils::contains(msg2, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v2 == 2 &&
	    *n2 == UTF("c2")
	    && syn3 && StringUtils::contains(msg3, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v3 == 3 &&
	    *n3 == UTF("c3")
	    && syn4 && StringUtils::contains(msg4, stringResources->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v4 == 4 &&
	    *n4 == UTF("c4")
	    && syn5 && StringUtils::contains(msg5, stringResources->NO_ERRORS_DETECTED) && v5 == 5 && *n5 == UTF("a")
	    && syn6 && StringUtils::contains(msg6, stringResources->NO_ERRORS_DETECTED) && v6 == 6 && *n6 == UTF("a1")
	    && syn7 && StringUtils::contains(msg7, stringResources->NO_ERRORS_DETECTED) && v7 == 7 && *n7 == UTF("[a1]")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0238", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "License API";
	TestCommonTools::consolePrintTestApiStart(238, testDescr);
	License::iConfirmNonCommercialUse("INFIMA1");
	bool useType1 = License::checkIfUseTypeConfirmed();
	StringPtr msg1 = License::getUseTypeConfirmationMessage();
	StringPtr err1 = License::getErrorMessage();
	License::iConfirmCommercialUse("INFIMA2");
	bool useType2 = License::checkIfUseTypeConfirmed();
	StringPtr msg2 = License::getUseTypeConfirmationMessage();
	StringPtr err2 = License::getErrorMessage();
	License::iConfirmNonCommercialUse("INFIMA3");
	bool useType3 = License::checkIfUseTypeConfirmed();
	StringPtr msg3 = License::getUseTypeConfirmationMessage();
	StringPtr err3 = License::getErrorMessage();
	License::iConfirmCommercialUse("INFI");
	bool useType4 = License::checkIfUseTypeConfirmed();
	StringPtr msg4 = License::getUseTypeConfirmationMessage();
	StringPtr err4 = License::getErrorMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	string warning = "WARNING";
	string nonCommercial = "confirmed the non-commercial";
	if (useType1 && useType2 && useType3 && useType4
	    && StringUtils::contains(msg1, "INFIMA1") && StringUtils::contains(msg2, "INFIMA1") &&
	    StringUtils::contains(msg3, "INFIMA1") && StringUtils::contains(msg4, "INFIMA1")
	    && err1->length() == 0 && StringUtils::contains(err2, warning) && StringUtils::contains(err3, warning) &&
	    StringUtils::contains(err4, warning)
	    && StringUtils::contains(msg1, nonCommercial) && StringUtils::contains(msg2, nonCommercial) &&
	    StringUtils::contains(msg3, nonCommercial) && StringUtils::contains(msg4, nonCommercial)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0239", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringModel / StringResources API";
	TestCommonTools::consolePrintTestApiStart(239, testDescr);
	TestStringResourcesPtr testStringResources = new_TestStringResources();
	TestStringResourcesPtr nullStringResources = nullptr;
	StringResourcesPtr stringResources1 = StringModel::getStringResources();
	StringModel::setStringResources(nullStringResources);
	StringResourcesPtr stringResources2 = StringModel::getStringResources();
	StringModel::setStringResources(testStringResources);
	StringResourcesPtr stringResources3 = StringModel::getStringResources();
	mXparser::resetConsoleOutput();
	mXparser::consolePrintHelp();
	StringPtr help1 = mXparser::getConsoleOutput();
	StringModel::setDefaultStringResources();
	StringResourcesPtr stringResources4 = StringModel::getStringResources();
	mXparser::resetConsoleOutput();
	mXparser::consolePrintHelp();
	StringPtr help2 = mXparser::getConsoleOutput();
	if (stringResources1 == stringResources2
	    && stringResources3 == testStringResources
	    && stringResources4 != testStringResources
	    && *help1 != *help2
	    && StringUtils::contains(help1, testStringResources->ALL_HELP_CONTENT)
	    && !StringUtils::contains(help2, testStringResources->ALL_HELP_CONTENT)
	    && !StringUtils::contains(help1, stringResources4->ALL_HELP_CONTENT)
	    && StringUtils::contains(help2, stringResources4->ALL_HELP_CONTENT)
	    && StringUtils::contains(help1, testStringResources->KEYWORD)
	    && !StringUtils::contains(help2, testStringResources->KEYWORD)
	    && !StringUtils::contains(help1, stringResources4->KEYWORD)
	    && StringUtils::contains(help2, stringResources4->KEYWORD)
	    && StringUtils::contains(help1, testStringResources->SYNTAX)
	    && !StringUtils::contains(help2, testStringResources->SYNTAX)
	    && !StringUtils::contains(help1, stringResources4->SYNTAX)
	    && StringUtils::contains(help2, stringResources4->SYNTAX)
	    && StringUtils::contains(help1, testStringResources->NUMBER_LITERAL)
	    && !StringUtils::contains(help2, testStringResources->NUMBER_LITERAL)
	    && !StringUtils::contains(help1, stringResources4->NUMBER_LITERAL)
	    && StringUtils::contains(help2, stringResources4->NUMBER_LITERAL)
	    && StringUtils::contains(help1, testStringResources->DESCRIPTION)
	    && !StringUtils::contains(help2, testStringResources->DESCRIPTION)
	    && !StringUtils::contains(help1, stringResources4->DESCRIPTION)
	    && StringUtils::contains(help2, stringResources4->DESCRIPTION)
	    && *testStringResources->USER_LANGUAGE != *stringResources4->USER_LANGUAGE
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0240", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "SerializationUtils API - enable / disable / isEnabled / status / message";
	TestCommonTools::consolePrintTestApiStart(240, testDescr);
	SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
	bool statusEnabled = SerializationUtils::checkLastOperationWasSuccessful();
	bool isEnabled = SerializationUtils::isBinarySerializationEnabled();
	StringPtr msgEnabled = SerializationUtils::getLastOperationMessage();
	SerializationUtils::disableBinarySerialization();
	bool isDisabled = !SerializationUtils::isBinarySerializationEnabled();
	bool statusDisabled = SerializationUtils::checkLastOperationWasSuccessful();
	StringPtr msgDisabled = SerializationUtils::getLastOperationMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (isEnabled && isDisabled
	    && statusEnabled && statusDisabled
	    && StringUtils::contains(msgEnabled, stringResources->BINARY_SERIALIZATION_ENABLED)
	    && StringUtils::contains(msgDisabled, stringResources->BINARY_SERIALIZATION_DISABLED)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}


TEST_CASE("testApi0241",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"SerializationUtils API - serializeToFile / nullFilePath + zerLengthPath + nullObject + wrongFilePath";
	TestCommonTools::consolePrintTestApiStart(241, testDescr);
	SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
	StdStringPtr nullFilePath = nullptr;
	string zerLengthPath = "";
	ArgumentPtr nullObject = nullptr;
	ArgumentPtr x = new_Argument("x");
	string wrongFilePath = "X:/XYZ";
	string tmpPath = getTempDir();
	bool nullFilePathExecuted = SerializationUtils::serializeToFile<Argument>(x, nullFilePath);
	StringPtr nullFilePathMsg = SerializationUtils::getLastOperationMessage();
	bool nullFilePathStatus = SerializationUtils::checkLastOperationWasSuccessful();
	bool zerLengthPathExecuted = SerializationUtils::serializeToFile<Argument>(x, zerLengthPath);
	StringPtr zerLengthPathPathMsg = SerializationUtils::getLastOperationMessage();
	bool zerLengthPathStatus = SerializationUtils::checkLastOperationWasSuccessful();
	bool nullObjectExecuted = SerializationUtils::serializeToFile(nullObject, tmpPath);
	StringPtr nullObjectPathMsg = SerializationUtils::getLastOperationMessage();
	bool nullObjectStatus = SerializationUtils::checkLastOperationWasSuccessful();
	bool wrongFilePathExecuted = SerializationUtils::serializeToFile<Argument>(x, wrongFilePath);
	StringPtr wrongFilePathPathMsg = SerializationUtils::getLastOperationMessage();
	bool wrongFilePathStatus = SerializationUtils::checkLastOperationWasSuccessful();
	SerializationUtils::disableBinarySerialization();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (!nullFilePathExecuted
	    && !nullFilePathStatus
	    && StringUtils::contains(nullFilePathMsg, stringResources->NULL_FILE_PATH_PROVIDED)
	    && !zerLengthPathExecuted
	    && !zerLengthPathStatus
	    && StringUtils::contains(zerLengthPathPathMsg, stringResources->FILE_PATH_ZERO_LENGTH_PROVIDED)
	    && !nullObjectExecuted
	    && !nullObjectStatus
	    && StringUtils::contains(nullObjectPathMsg, stringResources->NULL_OBJECT_PROVIDED)
	    && !wrongFilePathExecuted
	    && !wrongFilePathStatus
	    && StringUtils::contains(wrongFilePathPathMsg, stringResources->EXCEPTION)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0242", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "SerializationUtils API - serializeToBytes / nullObject";
	TestCommonTools::consolePrintTestApiStart(242, testDescr);
	SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
	ArgumentPtr nullObject = nullptr;
	VectorPtr<char> nullObjectExecuted = SerializationUtils::serializeToBytes<Argument>(nullObject);
	StringPtr nullObjectPathMsg = SerializationUtils::getLastOperationMessage();
	bool nullObjectStatus = SerializationUtils::checkLastOperationWasSuccessful();
	SerializationUtils::disableBinarySerialization();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (nullObjectExecuted == nullptr
	    && !nullObjectStatus
	    && StringUtils::contains(nullObjectPathMsg, stringResources->NULL_OBJECT_PROVIDED)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0243", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "SerializationUtils API - deserializeFromBytes / deserializeFromstring + nullData";
	TestCommonTools::consolePrintTestApiStart(243, testDescr);
	SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
	VectorPtr<char> nullData = nullptr;
	StdStringPtr nullStr = nullptr;
	ArgumentPtr nullDataX = SerializationUtils::deserializeFromBytes<Argument>(nullData);
	StringPtr nullDataMsg = SerializationUtils::getLastOperationMessage();
	bool nullDataStatus = SerializationUtils::checkLastOperationWasSuccessful();
	ArgumentPtr nullStrX = SerializationUtils::deserializeFromString<Argument>(nullStr);
	StringPtr nullStrMsg = SerializationUtils::getLastOperationMessage();
	bool nullStrStatus = SerializationUtils::checkLastOperationWasSuccessful();
	SerializationUtils::disableBinarySerialization();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (nullDataX == nullptr
	    && !nullDataStatus
	    && StringUtils::contains(nullDataMsg, stringResources->NULL_DATA_PROVIDED)
	    && nullStrX == nullptr
	    && !nullStrStatus
	    && StringUtils::contains(nullStrMsg, stringResources->NULL_DATA_PROVIDED)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0244",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"SerializationUtils API - deserializeFromFile / nullFilePath + zerLengthPath + nullObject + wrongFilePath";
	TestCommonTools::consolePrintTestApiStart(244, testDescr);
	SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
	StdStringPtr nullFilePath = nullptr;
	string zerLengthPath = "";
	string wrongFilePath = "X:/XYZ";
	string tmpPath = getTempDir();
	ArgumentPtr nullFilePathExecuted = SerializationUtils::deserializeFromFile<Argument>(nullFilePath);
	StringPtr nullFilePathMsg = SerializationUtils::getLastOperationMessage();
	bool nullFilePathStatus = SerializationUtils::checkLastOperationWasSuccessful();
	ArgumentPtr zerLengthPathExecuted = SerializationUtils::deserializeFromFile<Argument>(zerLengthPath);
	StringPtr zerLengthPathPathMsg = SerializationUtils::getLastOperationMessage();
	bool zerLengthPathStatus = SerializationUtils::checkLastOperationWasSuccessful();
	ArgumentPtr notAFileExecuted = SerializationUtils::deserializeFromFile<Argument>(tmpPath);
	StringPtr notAFilePathMsg = SerializationUtils::getLastOperationMessage();
	bool notAFileStatus = SerializationUtils::checkLastOperationWasSuccessful();
	ArgumentPtr wrongFilePathExecuted = SerializationUtils::deserializeFromFile<Argument>(wrongFilePath);
	StringPtr wrongFilePathPathMsg = SerializationUtils::getLastOperationMessage();
	bool wrongFilePathStatus = SerializationUtils::checkLastOperationWasSuccessful();
	SerializationUtils::disableBinarySerialization();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (nullFilePathExecuted == nullptr
	    && !nullFilePathStatus
	    && StringUtils::contains(nullFilePathMsg, stringResources->NULL_FILE_PATH_PROVIDED)
	    && zerLengthPathExecuted == nullptr
	    && !zerLengthPathStatus
	    && StringUtils::contains(zerLengthPathPathMsg, stringResources->FILE_PATH_ZERO_LENGTH_PROVIDED)
	    && notAFileExecuted == nullptr
	    && !notAFileStatus
	    && StringUtils::contains(notAFilePathMsg, stringResources->FILE_PATH_IS_NOT_A_FILE)
	    && wrongFilePathExecuted == nullptr
	    && !wrongFilePathStatus
	    && StringUtils::contains(wrongFilePathPathMsg, stringResources->FILE_PATH_NOT_EXISTS)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}


TEST_CASE("testApi0245", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Implied Multiplication & canonical expression string test";
	TestCommonTools::consolePrintTestApiStart(245, testDescr);
	testResult = testCanonicalString("2 x", "2*x");
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0246", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Implied Multiplication & canonical expression string test";
	TestCommonTools::consolePrintTestApiStart(246, testDescr);
	testResult = testCanonicalString("x 2 ", "x*2");
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0247", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Implied Multiplication & canonical expression string test";
	TestCommonTools::consolePrintTestApiStart(247, testDescr);
	testResult = testCanonicalString("2 x sin(x) ", "2*x*sin(x)");
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0248", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Implied Multiplication & canonical expression string test";
	TestCommonTools::consolePrintTestApiStart(248, testDescr);
	testResult = testCanonicalString("  (  2+3)  n x sin(  x )   ", "(2+3)*n*x*sin(x)");
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0249", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Implied Multiplication & canonical expression string test";
	TestCommonTools::consolePrintTestApiStart(249, testDescr);
	testResult = testCanonicalString("-  (-2+3)  -n -x sin(  -  x   )   ", "-(-2+3)-n-x*sin(-x)");
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0250", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsCsv()";
	TestCommonTools::consolePrintTestApiStart(250, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = mXparser::getHelpAsCsv();
	int linesNumber = StringUtils::countLines(help);
	String quote = UTF("\"");
	String dlm = UTF(";");
	String quoteDlm = quote + dlm + quote;
	int dlmOccurrences = StringUtils::countOccurrences(*help, quoteDlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 1
	    && elementsNumber > 500
	    && dlmOccurrences == linesNumber * 4
	    && StringUtils::contains(help, quote + stringResources->KEYWORD + quote)
	    && StringUtils::contains(help, quote + stringResources->TYPE + quote)
	    && StringUtils::contains(help, quote + stringResources->SYNTAX + quote)
	    && StringUtils::contains(help, quote + stringResources->SINCE + quote)
	    && StringUtils::contains(help, quote + stringResources->DESCRIPTION + quote)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0251", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsCsv(query)";
	TestCommonTools::consolePrintTestApiStart(251, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsCsv(query);
	int linesNumber = StringUtils::countLines(help);
	String quote = UTF("\"");
	String dlm = UTF(";");
	String quoteDlm = quote + dlm + quote;
	int dlmOccurrences = StringUtils::countOccurrences(*help, quoteDlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 1
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && dlmOccurrences == linesNumber * 4
	    && StringUtils::contains(help, quote + stringResources->KEYWORD + quote)
	    && StringUtils::contains(help, quote + stringResources->TYPE + quote)
	    && StringUtils::contains(help, quote + stringResources->SYNTAX + quote)
	    && StringUtils::contains(help, quote + stringResources->SINCE + quote)
	    && StringUtils::contains(help, quote + stringResources->DESCRIPTION + quote)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0252", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsCsv(asjfdkasjfdhkjhkasfdlkh)";
	TestCommonTools::consolePrintTestApiStart(252, testDescr);
	string query = "asjfdkasjfdhkjhkasfdlkh";
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsCsv(query);
	int linesNumber = StringUtils::countLines(help);
	String quote = UTF("\"");
	String dlm = UTF(";");
	String quoteDlm = quote + dlm + quote;
	int dlmOccurrences = StringUtils::countOccurrences(*help, quoteDlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 1
	    && elementsNumber == 0
	    && dlmOccurrences == linesNumber * 4
	    && StringUtils::contains(help, quote + stringResources->KEYWORD + quote)
	    && StringUtils::contains(help, quote + stringResources->TYPE + quote)
	    && StringUtils::contains(help, quote + stringResources->SYNTAX + quote)
	    && StringUtils::contains(help, quote + stringResources->SINCE + quote)
	    && StringUtils::contains(help, quote + stringResources->DESCRIPTION + quote)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0253", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsCsv(nullptr)";
	TestCommonTools::consolePrintTestApiStart(253, testDescr);
	StringPtr query = nullptr;
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsCsv(query);
	int linesNumber = StringUtils::countLines(help);
	String quote = UTF("\"");
	String dlm = UTF(";");
	String quoteDlm = quote + dlm + quote;
	int dlmOccurrences = StringUtils::countOccurrences(*help, quoteDlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 1
	    && elementsNumber > 500
	    && dlmOccurrences == linesNumber * 4
	    && StringUtils::contains(help, quote + stringResources->KEYWORD + quote)
	    && StringUtils::contains(help, quote + stringResources->TYPE + quote)
	    && StringUtils::contains(help, quote + stringResources->SYNTAX + quote)
	    && StringUtils::contains(help, quote + stringResources->SINCE + quote)
	    && StringUtils::contains(help, quote + stringResources->DESCRIPTION + quote)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0254", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsCsv(quote, delimiter, addHeader)";
	TestCommonTools::consolePrintTestApiStart(254, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	String quote = UTF("''");
	String dlm = UTF(";;");
	String quoteDlm = quote + dlm + quote;
	StringPtr help = mXparser::getHelpAsCsv(quote, dlm, false);
	int linesNumber = StringUtils::countLines(help);
	int dlmOccurrences = StringUtils::countOccurrences(*help, quoteDlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber
	    && elementsNumber > 500
	    && dlmOccurrences == linesNumber * 4
	    && !StringUtils::contains(help, quote + stringResources->KEYWORD + quote)
	    && !StringUtils::contains(help, quote + stringResources->TYPE + quote)
	    && !StringUtils::contains(help, quote + stringResources->SYNTAX + quote)
	    && !StringUtils::contains(help, quote + stringResources->SINCE + quote)
	    && !StringUtils::contains(help, quote + stringResources->DESCRIPTION + quote)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0255", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsCsv(query, quote, delimiter, addHeader)";
	TestCommonTools::consolePrintTestApiStart(255, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	String quote = UTF("''");
	String dlm = UTF(";;");
	String quoteDlm = quote + dlm + quote;
	StringPtr help = mXparser::getHelpAsCsv(query, quote, dlm, true);
	int linesNumber = StringUtils::countLines(help);
	int dlmOccurrences = StringUtils::countOccurrences(*help, quoteDlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 1
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && dlmOccurrences == linesNumber * 4
	    && StringUtils::contains(help, quote + stringResources->KEYWORD + quote)
	    && StringUtils::contains(help, quote + stringResources->TYPE + quote)
	    && StringUtils::contains(help, quote + stringResources->SYNTAX + quote)
	    && StringUtils::contains(help, quote + stringResources->SINCE + quote)
	    && StringUtils::contains(help, quote + stringResources->DESCRIPTION + quote)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0256", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsHtmlTable()";
	TestCommonTools::consolePrintTestApiStart(256, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = mXparser::getHelpAsHtmlTable();
	int linesNumber = StringUtils::countLines(help);
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table>");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	String cssClass = UTF("class=\"");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 6
	    && elementsNumber > 500
	    && figureLeftOccurrences == 0
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 1
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 5
	    && tdLeftOccurrences == elementsNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 0
	    && StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, stringResources->ALL_HELP_CONTENT)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0257", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsHtmlTable(sine)";
	TestCommonTools::consolePrintTestApiStart(257, testDescr);
	String query = UTF("sine");
	int elementNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsHtmlTable(query);
	int linesNumber = StringUtils::countLines(help);
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table>");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	String cssClass = UTF("class=\"");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 6
	    && elementNumber > 5
	    && elementNumber < 100
	    && figureLeftOccurrences == 0
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 1
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 5
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 0
	    && StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0258", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsHtmlTable(asjfdkasjfdhkjhkasfdlkh)";
	TestCommonTools::consolePrintTestApiStart(258, testDescr);
	string query = "asjfdkasjfdhkjhkasfdlkh";
	int elementNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsHtmlTable(query);
	int linesNumber = StringUtils::countLines(help);
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table>");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	String cssClass = UTF("class=\"");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 6
	    && elementNumber == 0
	    && figureLeftOccurrences == 0
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 1
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 5
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 0
	    && StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0259",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(addHeader = true, addCaption = true, addFigure = true, caption = '', cssClass = '')";
	TestCommonTools::consolePrintTestApiStart(259, testDescr);
	int elementNumber = mXparser::getKeyWords()->size();
	StringPtr help = mXparser::getHelpAsHtmlTable(true, true, true, UTF(""), UTF(""));
	int linesNumber = StringUtils::countLines(help);
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table>");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	String cssClass = UTF("class=\"");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 8
	    && elementNumber > 500
	    && figureLeftOccurrences == 1
	    && figcaptionLeftOccurrences == 1
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 0
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 5
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 0
	    && StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, stringResources->ALL_HELP_CONTENT)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0260",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(addHeader = true, addCaption = true, addFigure = true, caption = 'This is a caption', cssClass = 'wp-1')";
	TestCommonTools::consolePrintTestApiStart(260, testDescr);
	int elementNumber = mXparser::getKeyWords()->size();
	String captionText = UTF("This is a caption");
	String cssClassText = UTF("wp-1");
	StringPtr help = mXparser::getHelpAsHtmlTable(true, true, true, captionText, cssClassText);
	int linesNumber = StringUtils::countLines(help);
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table>");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String cssClass = UTF("class=\"") + cssClassText + UTF("\"");
	String figureLeft = UTF("<figure ") + cssClass + UTF(">");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 8
	    && elementNumber > 500
	    && figureLeftOccurrences == 1
	    && figcaptionLeftOccurrences == 1
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 0
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 5
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 1
	    && captionTextOccurrences == 1
	    && StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0261",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(addHeader = true, addCaption = true, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
	TestCommonTools::consolePrintTestApiStart(261, testDescr);
	int elementNumber = mXparser::getKeyWords()->size();
	String captionText = UTF("This is a caption");
	String cssClassText = UTF("wp-1");
	StringPtr help = mXparser::getHelpAsHtmlTable(true, true, false, captionText, cssClassText);
	int linesNumber = StringUtils::countLines(help);
	String cssClass = UTF("class=\"") + cssClassText + UTF("\"");
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table ") + cssClass + UTF(">");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 6
	    && elementNumber > 500
	    && figureLeftOccurrences == 0
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 1
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 5
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 1
	    && captionTextOccurrences == 1
	    && StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0262",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(addHeader = false, addCaption = true, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
	TestCommonTools::consolePrintTestApiStart(262, testDescr);
	int elementNumber = mXparser::getKeyWords()->size();
	String captionText = UTF("This is a caption");
	String cssClassText = UTF("wp-1");
	StringPtr help = mXparser::getHelpAsHtmlTable(false, true, false, captionText, cssClassText);
	int linesNumber = StringUtils::countLines(help);
	String cssClass = UTF("class=\"") + cssClassText + UTF("\"");
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table ") + cssClass + UTF(">");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 5
	    && elementNumber > 500
	    && figureLeftOccurrences == 0
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 1
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 0
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 1
	    && captionTextOccurrences == 1
	    && !StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0263",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(addHeader = false, addCaption = false, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
	TestCommonTools::consolePrintTestApiStart(263, testDescr);
	int elementNumber = mXparser::getKeyWords()->size();
	String captionText = UTF("This is a caption");
	String cssClassText = UTF("wp-1");
	StringPtr help = mXparser::getHelpAsHtmlTable(false, false, false, captionText, cssClassText);
	int linesNumber = StringUtils::countLines(help);
	String cssClass = UTF("class=\"") + cssClassText + UTF("\"");
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table ") + cssClass + UTF(">");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 4
	    && elementNumber > 500
	    && figureLeftOccurrences == 0
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 0
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 0
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 1
	    && captionTextOccurrences == 0
	    && !StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0264",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(addHeader = false, addCaption = false, addFigure = true, caption = 'This is a caption', cssClass = '')";
	TestCommonTools::consolePrintTestApiStart(264, testDescr);
	int elementNumber = mXparser::getKeyWords()->size();
	String captionText = UTF("This is a caption");
	StringPtr help = mXparser::getHelpAsHtmlTable(false, false, true, captionText, UTF(""));
	int linesNumber = StringUtils::countLines(help);
	String cssClass = UTF("class=\"");
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table>");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 6
	    && elementNumber > 500
	    && figureLeftOccurrences == 1
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 0
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 0
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 0
	    && captionTextOccurrences == 0
	    && !StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0265",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(query, addHeader = true, addCaption = true, addFigure = true, caption = '', cssClass = '')";
	TestCommonTools::consolePrintTestApiStart(265, testDescr);
	String query = UTF("sine");
	int elementNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsHtmlTable(query, true, true, true, UTF(""), UTF(""));
	int linesNumber = StringUtils::countLines(help);
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table>");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	String cssClass = UTF("class=\"");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 8
	    && elementNumber > 5
	    && elementNumber < 100
	    && figureLeftOccurrences == 1
	    && figcaptionLeftOccurrences == 1
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 0
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 5
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 0
	    && StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0266",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(query, addHeader = true, addCaption = true, addFigure = true, caption = 'This is a caption', cssClass = 'wp-1')";
	TestCommonTools::consolePrintTestApiStart(266, testDescr);
	String query = UTF("sine");
	int elementNumber = mXparser::getKeyWords(query)->size();
	String captionText = UTF("This is a caption");
	String cssClassText = UTF("wp-1");
	StringPtr help = mXparser::getHelpAsHtmlTable(query, true, true, true, captionText, cssClassText);
	int linesNumber = StringUtils::countLines(help);
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table>");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String cssClass = UTF("class=\"") + cssClassText + UTF("\"");
	String figureLeft = UTF("<figure ") + cssClass + UTF(">");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 8
	    && elementNumber > 5
	    && elementNumber < 100
	    && figureLeftOccurrences == 1
	    && figcaptionLeftOccurrences == 1
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 0
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 5
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 1
	    && captionTextOccurrences == 1
	    && StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0267",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(query, addHeader = true, addCaption = true, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
	TestCommonTools::consolePrintTestApiStart(267, testDescr);
	String query = UTF("sine");
	int elementNumber = mXparser::getKeyWords(query)->size();
	String captionText = UTF("This is a caption");
	String cssClassText = UTF("wp-1");
	StringPtr help = mXparser::getHelpAsHtmlTable(query, true, true, false, captionText, cssClassText);
	int linesNumber = StringUtils::countLines(help);
	String cssClass = UTF("class=\"") + cssClassText + UTF("\"");
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table ") + cssClass + UTF(">");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 6
	    && elementNumber > 5
	    && elementNumber < 100
	    && figureLeftOccurrences == 0
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 1
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 5
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 1
	    && captionTextOccurrences == 1
	    && StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0268",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(query, addHeader = false, addCaption = true, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
	TestCommonTools::consolePrintTestApiStart(268, testDescr);
	String query = UTF("sine");
	int elementNumber = mXparser::getKeyWords(query)->size();
	String captionText = UTF("This is a caption");
	String cssClassText = UTF("wp-1");
	StringPtr help = mXparser::getHelpAsHtmlTable(query, false, true, false, captionText, cssClassText);
	int linesNumber = StringUtils::countLines(help);
	String cssClass = UTF("class=\"") + cssClassText + UTF("\"");
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table ") + cssClass + UTF(">");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 5
	    && elementNumber > 5
	    && elementNumber < 100
	    && figureLeftOccurrences == 0
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 1
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 0
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 1
	    && captionTextOccurrences == 1
	    && !StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0269",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(query, addHeader = false, addCaption = false, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
	TestCommonTools::consolePrintTestApiStart(269, testDescr);
	String query = UTF("sine");
	int elementNumber = mXparser::getKeyWords(query)->size();
	String captionText = UTF("This is a caption");
	String cssClassText = UTF("wp-1");
	StringPtr help = mXparser::getHelpAsHtmlTable(query, false, false, false, captionText, cssClassText);
	int linesNumber = StringUtils::countLines(help);
	String cssClass = UTF("class=\"") + cssClassText + UTF("\"");
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table ") + cssClass + UTF(">");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 4
	    && elementNumber > 5
	    && elementNumber < 100
	    && figureLeftOccurrences == 0
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 0
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 0
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 1
	    && captionTextOccurrences == 0
	    && !StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0270",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsHtmlTable(query, addHeader = false, addCaption = false, addFigure = true, caption = 'This is a caption', cssClass = '')";
	TestCommonTools::consolePrintTestApiStart(270, testDescr);
	String query = UTF("sine");
	int elementNumber = mXparser::getKeyWords(query)->size();
	String captionText = UTF("This is a caption");
	StringPtr help = mXparser::getHelpAsHtmlTable(query, false, false, true, captionText, UTF(""));
	int linesNumber = StringUtils::countLines(help);
	String cssClass = UTF("class=\"");
	String tdLeft = UTF("<td>");
	String tdRight = UTF("</td>");
	String thLeft = UTF("<th>");
	String thRight = UTF("</th>");
	String tableLeft = UTF("<table>");
	String tableRight = UTF("</table>");
	String tbodyLeft = UTF("<tbody>");
	String tbodyRight = UTF("</tbody>");
	String captionLeft = UTF("<caption>");
	String captionRight = UTF("</caption>");
	String figureLeft = UTF("<figure>");
	String figureRight = UTF("</figure>");
	String figcaptionLeft = UTF("<figcaption>");
	String figcaptionRight = UTF("</figcaption>");
	int tdLeftOccurrences = StringUtils::countOccurrences(*help, tdLeft);
	int tdRightOccurrences = StringUtils::countOccurrences(*help, tdRight);
	int thLeftOccurrences = StringUtils::countOccurrences(*help, thLeft);
	int thRightOccurrences = StringUtils::countOccurrences(*help, thRight);
	int tableLeftOccurrences = StringUtils::countOccurrences(*help, tableLeft);
	int tableRightOccurrences = StringUtils::countOccurrences(*help, tableRight);
	int tbodyLeftOccurrences = StringUtils::countOccurrences(*help, tbodyLeft);
	int tbodyRightOccurrences = StringUtils::countOccurrences(*help, tbodyRight);
	int captionLeftOccurrences = StringUtils::countOccurrences(*help, captionLeft);
	int captionRightOccurrences = StringUtils::countOccurrences(*help, captionRight);
	int figureLeftOccurrences = StringUtils::countOccurrences(*help, figureLeft);
	int figureRightOccurrences = StringUtils::countOccurrences(*help, figureRight);
	int figcaptionLeftOccurrences = StringUtils::countOccurrences(*help, figcaptionLeft);
	int figcaptionRightOccurrences = StringUtils::countOccurrences(*help, figcaptionRight);
	int cssClassOccurrences = StringUtils::countOccurrences(*help, cssClass);
	int captionTextOccurrences = StringUtils::countOccurrences(*help, captionText);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementNumber + 6
	    && elementNumber > 5
	    && elementNumber < 100
	    && figureLeftOccurrences == 1
	    && figcaptionLeftOccurrences == 0
	    && tableLeftOccurrences == 1
	    && captionLeftOccurrences == 0
	    && tbodyLeftOccurrences == 1
	    && thLeftOccurrences == 0
	    && tdLeftOccurrences == elementNumber * 5
	    && tdLeftOccurrences == tdRightOccurrences
	    && thLeftOccurrences == thRightOccurrences
	    && tableLeftOccurrences == tableRightOccurrences
	    && tbodyLeftOccurrences == tbodyRightOccurrences
	    && captionLeftOccurrences == captionRightOccurrences
	    && figureLeftOccurrences == figureRightOccurrences
	    && figcaptionLeftOccurrences == figcaptionRightOccurrences
	    && cssClassOccurrences == 0
	    && captionTextOccurrences == 0
	    && !StringUtils::contains(help, thLeft + stringResources->KEYWORD + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->TYPE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SYNTAX + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->SINCE + thRight)
	    && !StringUtils::contains(help, thLeft + stringResources->DESCRIPTION + thRight)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0271", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsHtmlTable() - check clean for HTML";
	TestCommonTools::consolePrintTestApiStart(271, testDescr);
	StringPtr help = mXparser::getHelpAsHtmlTable();
	String ampPure = UTF("&");
	String ampHtml = UTF("&amp;");
	String ltPure = UTF("<");
	String ltHtml = UTF("&lt;");
	String gtPure = UTF(">");
	String gtHtml = UTF("&gt;");
	int ampPureOccurrences = StringUtils::countOccurrences(*help, ampPure);
	int ampHtmlOccurrences = StringUtils::countOccurrences(*help, ampHtml);
	int ltPureOccurrences = StringUtils::countOccurrences(*help, ltPure);
	int ltHtmlOccurrences = StringUtils::countOccurrences(*help, ltHtml);
	int gtPureOccurrences = StringUtils::countOccurrences(*help, gtPure);
	int gtHtmlRightOccurrences = StringUtils::countOccurrences(*help, gtHtml);
	int deltaLtGtureOccurrences = Math::abs(ltPureOccurrences - gtPureOccurrences);
	if (deltaLtGtureOccurrences == 0
	    && ampPureOccurrences == ampHtmlOccurrences + ltHtmlOccurrences + gtHtmlRightOccurrences
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0272", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsMarkdownTable()";
	TestCommonTools::consolePrintTestApiStart(272, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable());
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 500
	    && captionStartOccurrences == 1
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && StringUtils::contains(help, stringResources->ALL_HELP_CONTENT)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0273", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsMarkdownTable(sine)";
	TestCommonTools::consolePrintTestApiStart(273, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(query));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && captionStartOccurrences == 1
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0274", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsMarkdownTable(asjfdkasjfdhkjhkasfdlkh)";
	TestCommonTools::consolePrintTestApiStart(274, testDescr);
	string query = "asjfdkasjfdhkjhkasfdlkh";
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(query));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 3
	    && elementsNumber == 0
	    && captionStartOccurrences == 1
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0275",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsMarkdownTable(addHeader = true, addCaption = true, caption = '')";
	TestCommonTools::consolePrintTestApiStart(275, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(true, true, ""));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 500
	    && captionStartOccurrences == 1
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && StringUtils::contains(help, stringResources->ALL_HELP_CONTENT)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0276",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsMarkdownTable(addHeader = true, addCaption = true, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(276, testDescr);
	String captionText = UTF("This is a caption");
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(true, true, captionText));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 500
	    && captionStartOccurrences == 1
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0277",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsMarkdownTable(addHeader = true, addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(277, testDescr);
	String captionText = UTF("This is a caption");
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(true, false, captionText));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 2
	    && elementsNumber > 500
	    && captionStartOccurrences == 0
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0278",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsMarkdownTable(addHeader = false, addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(278, testDescr);
	String captionText = UTF("This is a caption");
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(false, false, captionText));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 2
	    && elementsNumber > 500
	    && captionStartOccurrences == 0
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && !StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0279",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsMarkdownTable(query, addHeader = true, addCaption = true, caption = '')";
	TestCommonTools::consolePrintTestApiStart(279, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(query, true, true, UTF("")));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && captionStartOccurrences == 1
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0280",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsMarkdownTable(query, addHeader = true, addCaption = true, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(280, testDescr);
	String captionText = UTF("This is a caption");
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(query, true, true, captionText));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && captionStartOccurrences == 1
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0281",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsMarkdownTable(query, addHeader = true, addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(281, testDescr);
	String captionText = UTF("This is a caption");
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(query, true, false, captionText));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 2
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && captionStartOccurrences == 0
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0282",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelpAsMarkdownTable(addHeader = false, addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(282, testDescr);
	String captionText = UTF("This is a caption");
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = cleanMarkdownBackslash(*mXparser::getHelpAsMarkdownTable(query, false, false, captionText));
	int linesNumber = StringUtils::countLines(help);
	String captionStart = UTF("### ");
	String headLeft = UTF("|---");
	String headRight = UTF("---|");
	String dlm = UTF("|");
	int captionStartOccurrences = StringUtils::countOccurrences(*help, captionStart);
	int headLeftOccurrences = StringUtils::countOccurrences(*help, headLeft);
	int headRightOccurrences = StringUtils::countOccurrences(*help, headRight);
	int dlmOccurrences = StringUtils::countOccurrences(*help, dlm);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (linesNumber == elementsNumber + 2
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && captionStartOccurrences == 0
	    && headLeftOccurrences == 5
	    && dlmOccurrences == (elementsNumber + 2) * 6
	    && headLeftOccurrences == headRightOccurrences
	    && !StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->DESCRIPTION + dlm)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0283", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsMarkdownTable() - check clean for MD";
	TestCommonTools::consolePrintTestApiStart(283, testDescr);
	StringPtr help = mXparser::getHelpAsMarkdownTable();
	int elementsNumber = mXparser::getKeyWords()->size();
	String pipePure = UTF("|");
	String pipeMd = UTF("\\|");
	String backslashMdPipe = UTF("\\\\|");
	int pipePureOccurrences = StringUtils::countOccurrences(*help, pipePure);
	int pipeMdOccurrences = StringUtils::countOccurrences(*help, pipeMd);
	int backslashMdPipeOccurrences = StringUtils::countOccurrences(*help, backslashMdPipe);
	if (pipePureOccurrences == (elementsNumber + 2) * 6 + (pipeMdOccurrences - backslashMdPipeOccurrences)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0284", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelp()";
	TestCommonTools::consolePrintTestApiStart(284, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = mXparser::getHelp();
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 500
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && StringUtils::contains(help, stringResources->ALL_HELP_CONTENT)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0285", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelp(addHeader = true, addCaption = true, caption = '')";
	TestCommonTools::consolePrintTestApiStart(285, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = mXparser::getHelp(true, true, UTF(""));
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 500
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && StringUtils::contains(help, stringResources->ALL_HELP_CONTENT)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0286",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelp(addHeader = true, addCaption = true, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(286, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	String captionText = UTF("This is a caption");
	StringPtr help = mXparser::getHelp(true, true, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 500
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0287",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelp(addHeader = true, addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(287, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	String captionText = UTF("This is a caption");
	StringPtr help = mXparser::getHelp(true, false, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber + 2
	    && elementsNumber > 500
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0288",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelp(addHeader = false, addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(288, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	String captionText = UTF("This is a caption");
	StringPtr help = mXparser::getHelp(false, false, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber
	    && elementsNumber > 500
	    && !StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0289", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelp(query)";
	TestCommonTools::consolePrintTestApiStart(289, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelp(query);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0290", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelp(query, addHeader = true, addCaption = true, caption = '')";
	TestCommonTools::consolePrintTestApiStart(290, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelp(query, true, true, UTF(""));
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0291",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelp(query, addHeader = true, addCaption = true, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(291, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	String captionText = UTF("This is a caption");
	StringPtr help = mXparser::getHelp(query, true, true, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber + 3
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0292",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelp(query, addHeader = true, addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(292, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	String captionText = UTF("This is a caption");
	StringPtr help = mXparser::getHelp(query, true, false, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber + 2
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0293",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser API - getHelp(query, addHeader = false, addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(293, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	String captionText = UTF("This is a caption");
	StringPtr help = mXparser::getHelp(query, false, false, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String dlm = UTF(" ");
	if (linesNumber == elementsNumber
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && !StringUtils::contains(help, dlm + stringResources->KEYWORD + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->TYPE + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->SYNTAX + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->SINCE + dlm)
	    && !StringUtils::contains(help, dlm + stringResources->DESCRIPTION)
	    && !StringUtils::contains(help, captionText)
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0294", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getKeyWords(query) - advanced search tag: key=";
	TestCommonTools::consolePrintTestApiStart(294, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	int tagNumber0 = mXparser::getKeyWords("key=")->size();
	int tagNumber1 = mXparser::getKeyWords("key")->size();
	int tagNumber2 = mXparser::getKeyWords("key=s")->size();
	int tagNumber3 = mXparser::getKeyWords("key=sin")->size();
	int tagNumber2ref = mXparser::getKeyWords("s")->size();
	int tagNumber3ref = mXparser::getKeyWords("sin")->size();
	if (tagNumber0 == 0
	    && tagNumber1 < elementsNumber
	    && tagNumber2 > 0
	    && tagNumber3 > 0
	    && tagNumber2 > tagNumber3
	    && tagNumber2ref > tagNumber3ref
	    && tagNumber2ref > tagNumber2
	    && tagNumber3ref > tagNumber3
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0295", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getKeyWords(query) - advanced search tag: desc=";
	TestCommonTools::consolePrintTestApiStart(295, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	int tagNumber0 = mXparser::getKeyWords("desc=")->size();
	int tagNumber1 = mXparser::getKeyWords("desc")->size();
	int tagNumber2 = mXparser::getKeyWords("desc=s")->size();
	int tagNumber3 = mXparser::getKeyWords("desc=sin")->size();
	int tagNumber2ref = mXparser::getKeyWords("s")->size();
	int tagNumber3ref = mXparser::getKeyWords("sin")->size();
	if (tagNumber0 == 0
	    && tagNumber1 < elementsNumber
	    && tagNumber2 > 0
	    && tagNumber3 > 0
	    && tagNumber2 > tagNumber3
	    && tagNumber2ref > tagNumber3ref
	    && tagNumber2ref > tagNumber2
	    && tagNumber3ref > tagNumber3
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0296", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getKeyWords(query) - advanced search tag: syn=";
	TestCommonTools::consolePrintTestApiStart(296, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	int tagNumber0 = mXparser::getKeyWords("syn=")->size();
	int tagNumber1 = mXparser::getKeyWords("syn")->size();
	int tagNumber2 = mXparser::getKeyWords("syn=s")->size();
	int tagNumber3 = mXparser::getKeyWords("syn=sin")->size();
	int tagNumber2ref = mXparser::getKeyWords("s")->size();
	int tagNumber3ref = mXparser::getKeyWords("sin")->size();
	if (tagNumber0 == 0
	    && tagNumber1 < elementsNumber
	    && tagNumber2 > 0
	    && tagNumber3 > 0
	    && tagNumber2 > tagNumber3
	    && tagNumber2ref > tagNumber3ref
	    && tagNumber2ref > tagNumber2
	    && tagNumber3ref > tagNumber3
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0297", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getKeyWords(query) - advanced search tag: since=";
	TestCommonTools::consolePrintTestApiStart(297, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	int tagNumber0 = mXparser::getKeyWords("since=")->size();
	int tagNumber1 = mXparser::getKeyWords("since")->size();
	int tagNumber2 = mXparser::getKeyWords("since=4")->size();
	int tagNumber3 = mXparser::getKeyWords("since=4.1")->size();
	int tagNumber2ref = mXparser::getKeyWords("4")->size();
	int tagNumber3ref = mXparser::getKeyWords("4.1")->size();
	if (tagNumber0 == 0
	    && tagNumber1 < elementsNumber
	    && tagNumber2 > 0
	    && tagNumber3 > 0
	    && tagNumber2 > tagNumber3
	    && tagNumber2ref > tagNumber3ref
	    && tagNumber2ref > tagNumber2
	    && tagNumber3ref > tagNumber3
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0298", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getKeyWords(query) - advanced search tag: type=";
	TestCommonTools::consolePrintTestApiStart(298, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	int tagNumber0 = mXparser::getKeyWords("type=")->size();
	int tagNumber1 = mXparser::getKeyWords("type")->size();
	int tagNumber2 = mXparser::getKeyWords("type=b")->size();
	int tagNumber3 = mXparser::getKeyWords("type=binary")->size();
	int tagNumber2ref = mXparser::getKeyWords("b")->size();
	int tagNumber3ref = mXparser::getKeyWords("binary")->size();
	if (tagNumber0 == 0
	    && tagNumber1 < elementsNumber
	    && tagNumber2 > 0
	    && tagNumber3 > 0
	    && tagNumber2 > tagNumber3
	    && tagNumber2ref > tagNumber3ref
	    && tagNumber2ref > tagNumber2
	    && tagNumber3ref > tagNumber3
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0299", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getKeyWords(query) - advanced search tag: type=";
	TestCommonTools::consolePrintTestApiStart(299, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	int tagNumber0 = mXparser::getKeyWords("typeid=")->size();
	int tagNumber1 = mXparser::getKeyWords("typeid")->size();
	int tagNumber2 = mXparser::getKeyWords("type=binary relation")->size();
	int tagNumber3 = mXparser::getKeyWords("typeid=3")->size();
	int tagNumber2ref = mXparser::getKeyWords("b")->size();
	int tagNumber3ref = mXparser::getKeyWords("binary")->size();
	if (tagNumber0 == 0
	    && tagNumber1 < elementsNumber
	    && tagNumber2 > 0
	    && tagNumber3 > 0
	    && tagNumber2 == tagNumber3
	    && tagNumber2ref > tagNumber3ref
	    && tagNumber2ref > tagNumber2
	    && tagNumber3ref > tagNumber3
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0300", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getKeyWords(query) - advanced search tag: keyid=";
	TestCommonTools::consolePrintTestApiStart(300, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	int tagNumber0 = mXparser::getKeyWords("keyid=")->size();
	int tagNumber1 = mXparser::getKeyWords("keyid")->size();
	StringPtr keyStr = mXparser::getKeyWords(S("keyid=") + Unit::SECOND_ARC_ID)->get(0)->wordString;
	if (tagNumber0 == 0
	    && tagNumber1 < elementsNumber
	    && *keyStr == *Unit::SECOND_ARC_STR
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0301", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsJson()";
	TestCommonTools::consolePrintTestApiStart(301, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = mXparser::getHelpAsJson();
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String q = UTF("\"");
	String qs = q + UTF(":");
	String caption = q + *stringResources->CAPTION + qs;
	String keyword = q + *stringResources->KEYWORD + qs;
	String type = q + *stringResources->TYPE + qs;
	String syntax = q + *stringResources->SYNTAX + qs;
	String since = q + *stringResources->SINCE + qs;
	String description = q + *stringResources->DESCRIPTION + qs;
	String recordStart = UTF("  {");
	String recordEnd1 = q + UTF(" },");
	String recordEnd2 = UTF("  }");
	String keyColon = qs + UTF(" ");
	String partEnd = q + UTF(",");
	String partEndCorrection = q + UTF(": ") + q + UTF(",") + q;
	int captionOccurrences = StringUtils::countOccurrences(*help, caption);
	int keywordOccurrences = StringUtils::countOccurrences(*help, keyword);
	int typeRightOccurrences = StringUtils::countOccurrences(*help, type);
	int syntaxOccurrences = StringUtils::countOccurrences(*help, syntax);
	int sinceOccurrences = StringUtils::countOccurrences(*help, since);
	int descriptionOccurrences = StringUtils::countOccurrences(*help, description);
	int recordStartOccurrences = StringUtils::countOccurrences(*help, recordStart);
	int recordEnd1Occurrences = StringUtils::countOccurrences(*help, recordEnd1);
	int recordEnd2Occurrences = StringUtils::countOccurrences(*help, recordEnd2);
	int keyColonOccurrences = StringUtils::countOccurrences(*help, keyColon);
	int partEndOccurrences = StringUtils::countOccurrences(*help, partEnd);
	int partEndCorrectionOccurrences = StringUtils::countOccurrences(*help, partEndCorrection);
	if (linesNumber == elementsNumber * 7 + 3
	    && elementsNumber > 500
	    && captionOccurrences == 1
	    && keywordOccurrences == elementsNumber
	    && typeRightOccurrences == elementsNumber
	    && syntaxOccurrences == elementsNumber
	    && sinceOccurrences == elementsNumber
	    && descriptionOccurrences == elementsNumber
	    && keyColonOccurrences == elementsNumber * 5 + 1
	    && partEndOccurrences - partEndCorrectionOccurrences == elementsNumber * 4
	    && recordStartOccurrences == recordEnd1Occurrences + recordEnd2Occurrences
	    && StringUtils::contains(help, stringResources->ALL_HELP_CONTENT)
	    && StringUtils::startsWith(help, UTF("["))
	    && StringUtils::endsWith(help, UTF("]"))
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0302", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsJson(addCaption = true, caption = '')";
	TestCommonTools::consolePrintTestApiStart(302, testDescr);
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = mXparser::getHelpAsJson(true, UTF(""));
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String q = UTF("\"");
	String qs = q + UTF(":");
	String caption = q + *stringResources->CAPTION + qs;
	String keyword = q + *stringResources->KEYWORD + qs;
	String type = q + *stringResources->TYPE + qs;
	String syntax = q + *stringResources->SYNTAX + qs;
	String since = q + *stringResources->SINCE + qs;
	String description = q + *stringResources->DESCRIPTION + qs;
	String recordStart = UTF("  {");
	String recordEnd1 = q + UTF(" },");
	String recordEnd2 = UTF("  }");
	String keyColon = qs + UTF(" ");
	String partEnd = q + UTF(",");
	String partEndCorrection = q + UTF(": ") + q + UTF(",") + q;
	int captionOccurrences = StringUtils::countOccurrences(*help, caption);
	int keywordOccurrences = StringUtils::countOccurrences(*help, keyword);
	int typeRightOccurrences = StringUtils::countOccurrences(*help, type);
	int syntaxOccurrences = StringUtils::countOccurrences(*help, syntax);
	int sinceOccurrences = StringUtils::countOccurrences(*help, since);
	int descriptionOccurrences = StringUtils::countOccurrences(*help, description);
	int recordStartOccurrences = StringUtils::countOccurrences(*help, recordStart);
	int recordEnd1Occurrences = StringUtils::countOccurrences(*help, recordEnd1);
	int recordEnd2Occurrences = StringUtils::countOccurrences(*help, recordEnd2);
	int keyColonOccurrences = StringUtils::countOccurrences(*help, keyColon);
	int partEndOccurrences = StringUtils::countOccurrences(*help, partEnd);
	int partEndCorrectionOccurrences = StringUtils::countOccurrences(*help, partEndCorrection);
	if (linesNumber == elementsNumber * 7 + 3
	    && elementsNumber > 500
	    && captionOccurrences == 1
	    && keywordOccurrences == elementsNumber
	    && typeRightOccurrences == elementsNumber
	    && syntaxOccurrences == elementsNumber
	    && sinceOccurrences == elementsNumber
	    && descriptionOccurrences == elementsNumber
	    && keyColonOccurrences == elementsNumber * 5 + 1
	    && partEndOccurrences - partEndCorrectionOccurrences == elementsNumber * 4
	    && recordStartOccurrences == recordEnd1Occurrences + recordEnd2Occurrences
	    && StringUtils::contains(help, stringResources->ALL_HELP_CONTENT)
	    && StringUtils::startsWith(help, UTF("["))
	    && StringUtils::endsWith(help, UTF("]"))
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0303", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsJson(addCaption = true, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(303, testDescr);
	String captionText = UTF("This is a caption");
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = mXparser::getHelpAsJson(true, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String q = UTF("\"");
	String qs = q + UTF(":");
	String caption = q + *stringResources->CAPTION + qs;
	String keyword = q + *stringResources->KEYWORD + qs;
	String type = q + *stringResources->TYPE + qs;
	String syntax = q + *stringResources->SYNTAX + qs;
	String since = q + *stringResources->SINCE + qs;
	String description = q + *stringResources->DESCRIPTION + qs;
	String recordStart = UTF("  {");
	String recordEnd1 = q + UTF(" },");
	String recordEnd2 = UTF("  }");
	String keyColon = qs + UTF(" ");
	String partEnd = q + UTF(",");
	String partEndCorrection = q + UTF(": ") + q + UTF(",") + q;
	int captionOccurrences = StringUtils::countOccurrences(*help, caption);
	int keywordOccurrences = StringUtils::countOccurrences(*help, keyword);
	int typeRightOccurrences = StringUtils::countOccurrences(*help, type);
	int syntaxOccurrences = StringUtils::countOccurrences(*help, syntax);
	int sinceOccurrences = StringUtils::countOccurrences(*help, since);
	int descriptionOccurrences = StringUtils::countOccurrences(*help, description);
	int recordStartOccurrences = StringUtils::countOccurrences(*help, recordStart);
	int recordEnd1Occurrences = StringUtils::countOccurrences(*help, recordEnd1);
	int recordEnd2Occurrences = StringUtils::countOccurrences(*help, recordEnd2);
	int keyColonOccurrences = StringUtils::countOccurrences(*help, keyColon);
	int partEndOccurrences = StringUtils::countOccurrences(*help, partEnd);
	int partEndCorrectionOccurrences = StringUtils::countOccurrences(*help, partEndCorrection);
	if (linesNumber == elementsNumber * 7 + 3
	    && elementsNumber > 500
	    && captionOccurrences == 1
	    && keywordOccurrences == elementsNumber
	    && typeRightOccurrences == elementsNumber
	    && syntaxOccurrences == elementsNumber
	    && sinceOccurrences == elementsNumber
	    && descriptionOccurrences == elementsNumber
	    && keyColonOccurrences == elementsNumber * 5 + 1
	    && partEndOccurrences - partEndCorrectionOccurrences == elementsNumber * 4
	    && recordStartOccurrences == recordEnd1Occurrences + recordEnd2Occurrences
	    && StringUtils::contains(help, captionText)
	    && StringUtils::startsWith(help, UTF("["))
	    && StringUtils::endsWith(help, UTF("]"))
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0304", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsJson(addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(304, testDescr);
	String captionText = UTF("This is a caption");
	int elementsNumber = mXparser::getKeyWords()->size();
	StringPtr help = mXparser::getHelpAsJson(false, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String q = UTF("\"");
	String qs = q + UTF(":");
	String caption = q + *stringResources->CAPTION + qs;
	String keyword = q + *stringResources->KEYWORD + qs;
	String type = q + *stringResources->TYPE + qs;
	String syntax = q + *stringResources->SYNTAX + qs;
	String since = q + *stringResources->SINCE + qs;
	String description = q + *stringResources->DESCRIPTION + qs;
	String recordStart = UTF("  {");
	String recordEnd1 = q + UTF(" },");
	String recordEnd2 = UTF("  }");
	String keyColon = qs + UTF(" ");
	String partEnd = q + UTF(",");
	String partEndCorrection = q + UTF(": ") + q + UTF(",") + q;
	int captionOccurrences = StringUtils::countOccurrences(*help, caption);
	int keywordOccurrences = StringUtils::countOccurrences(*help, keyword);
	int typeRightOccurrences = StringUtils::countOccurrences(*help, type);
	int syntaxOccurrences = StringUtils::countOccurrences(*help, syntax);
	int sinceOccurrences = StringUtils::countOccurrences(*help, since);
	int descriptionOccurrences = StringUtils::countOccurrences(*help, description);
	int recordStartOccurrences = StringUtils::countOccurrences(*help, recordStart);
	int recordEnd1Occurrences = StringUtils::countOccurrences(*help, recordEnd1);
	int recordEnd2Occurrences = StringUtils::countOccurrences(*help, recordEnd2);
	int keyColonOccurrences = StringUtils::countOccurrences(*help, keyColon);
	int partEndOccurrences = StringUtils::countOccurrences(*help, partEnd);
	int partEndCorrectionOccurrences = StringUtils::countOccurrences(*help, partEndCorrection);
	if (linesNumber == elementsNumber * 7 + 2
	    && elementsNumber > 500
	    && captionOccurrences == 0
	    && keywordOccurrences == elementsNumber
	    && typeRightOccurrences == elementsNumber
	    && syntaxOccurrences == elementsNumber
	    && sinceOccurrences == elementsNumber
	    && descriptionOccurrences == elementsNumber
	    && keyColonOccurrences == elementsNumber * 5
	    && partEndOccurrences - partEndCorrectionOccurrences == elementsNumber * 4
	    && recordStartOccurrences == recordEnd1Occurrences + recordEnd2Occurrences
	    && !StringUtils::contains(help, captionText)
	    && StringUtils::startsWith(help, UTF("["))
	    && StringUtils::endsWith(help, UTF("]"))
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0305", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsJson(query)";
	TestCommonTools::consolePrintTestApiStart(305, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsJson(query);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String q = UTF("\"");
	String qs = q + UTF(":");
	String caption = q + *stringResources->CAPTION + qs;
	String keyword = q + *stringResources->KEYWORD + qs;
	String type = q + *stringResources->TYPE + qs;
	String syntax = q + *stringResources->SYNTAX + qs;
	String since = q + *stringResources->SINCE + qs;
	String description = q + *stringResources->DESCRIPTION + qs;
	String recordStart = UTF("  {");
	String recordEnd1 = q + UTF(" },");
	String recordEnd2 = UTF("  }");
	String keyColon = qs + UTF(" ");
	String partEnd = q + UTF(",");
	String partEndCorrection = q + UTF(": ") + q + UTF(",") + q;
	int captionOccurrences = StringUtils::countOccurrences(*help, caption);
	int keywordOccurrences = StringUtils::countOccurrences(*help, keyword);
	int typeRightOccurrences = StringUtils::countOccurrences(*help, type);
	int syntaxOccurrences = StringUtils::countOccurrences(*help, syntax);
	int sinceOccurrences = StringUtils::countOccurrences(*help, since);
	int descriptionOccurrences = StringUtils::countOccurrences(*help, description);
	int recordStartOccurrences = StringUtils::countOccurrences(*help, recordStart);
	int recordEnd1Occurrences = StringUtils::countOccurrences(*help, recordEnd1);
	int recordEnd2Occurrences = StringUtils::countOccurrences(*help, recordEnd2);
	int keyColonOccurrences = StringUtils::countOccurrences(*help, keyColon);
	int partEndOccurrences = StringUtils::countOccurrences(*help, partEnd);
	int partEndCorrectionOccurrences = StringUtils::countOccurrences(*help, partEndCorrection);
	if (linesNumber == elementsNumber * 7 + 3
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && captionOccurrences == 1
	    && keywordOccurrences == elementsNumber
	    && typeRightOccurrences == elementsNumber
	    && syntaxOccurrences == elementsNumber
	    && sinceOccurrences == elementsNumber
	    && descriptionOccurrences == elementsNumber
	    && keyColonOccurrences == elementsNumber * 5 + 1
	    && partEndOccurrences - partEndCorrectionOccurrences == elementsNumber * 4
	    && recordStartOccurrences == recordEnd1Occurrences + recordEnd2Occurrences
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	    && StringUtils::startsWith(help, UTF("["))
	    && StringUtils::endsWith(help, UTF("]"))
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0306", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsJson(query, addCaption = true, caption = '')";
	TestCommonTools::consolePrintTestApiStart(306, testDescr);
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsJson(query, true, UTF(""));
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String q = UTF("\"");
	String qs = q + UTF(":");
	String caption = q + *stringResources->CAPTION + qs;
	String keyword = q + *stringResources->KEYWORD + qs;
	String type = q + *stringResources->TYPE + qs;
	String syntax = q + *stringResources->SYNTAX + qs;
	String since = q + *stringResources->SINCE + qs;
	String description = q + *stringResources->DESCRIPTION + qs;
	String recordStart = UTF("  {");
	String recordEnd1 = q + UTF(" },");
	String recordEnd2 = UTF("  }");
	String keyColon = qs + UTF(" ");
	String partEnd = q + UTF(",");
	String partEndCorrection = q + UTF(": ") + q + UTF(",") + q;
	int captionOccurrences = StringUtils::countOccurrences(*help, caption);
	int keywordOccurrences = StringUtils::countOccurrences(*help, keyword);
	int typeRightOccurrences = StringUtils::countOccurrences(*help, type);
	int syntaxOccurrences = StringUtils::countOccurrences(*help, syntax);
	int sinceOccurrences = StringUtils::countOccurrences(*help, since);
	int descriptionOccurrences = StringUtils::countOccurrences(*help, description);
	int recordStartOccurrences = StringUtils::countOccurrences(*help, recordStart);
	int recordEnd1Occurrences = StringUtils::countOccurrences(*help, recordEnd1);
	int recordEnd2Occurrences = StringUtils::countOccurrences(*help, recordEnd2);
	int keyColonOccurrences = StringUtils::countOccurrences(*help, keyColon);
	int partEndOccurrences = StringUtils::countOccurrences(*help, partEnd);
	int partEndCorrectionOccurrences = StringUtils::countOccurrences(*help, partEndCorrection);
	if (linesNumber == elementsNumber * 7 + 3
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && captionOccurrences == 1
	    && keywordOccurrences == elementsNumber
	    && typeRightOccurrences == elementsNumber
	    && syntaxOccurrences == elementsNumber
	    && sinceOccurrences == elementsNumber
	    && descriptionOccurrences == elementsNumber
	    && keyColonOccurrences == elementsNumber * 5 + 1
	    && partEndOccurrences - partEndCorrectionOccurrences == elementsNumber * 4
	    && recordStartOccurrences == recordEnd1Occurrences + recordEnd2Occurrences
	    && StringUtils::contains(help, stringResources->HELP_CONTENT_LIMITED_TO_QUERY)
	    && StringUtils::startsWith(help, UTF("["))
	    && StringUtils::endsWith(help, UTF("]"))
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0307",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsJson(query, addCaption = true, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(307, testDescr);
	String captionText = UTF("This is a caption");
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsJson(query, true, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String q = UTF("\"");
	String qs = q + UTF(":");
	String caption = q + *stringResources->CAPTION + qs;
	String keyword = q + *stringResources->KEYWORD + qs;
	String type = q + *stringResources->TYPE + qs;
	String syntax = q + *stringResources->SYNTAX + qs;
	String since = q + *stringResources->SINCE + qs;
	String description = q + *stringResources->DESCRIPTION + qs;
	String recordStart = UTF("  {");
	String recordEnd1 = q + UTF(" },");
	String recordEnd2 = UTF("  }");
	String keyColon = qs + UTF(" ");
	String partEnd = q + UTF(",");
	String partEndCorrection = q + UTF(": ") + q + UTF(",") + q;
	int captionOccurrences = StringUtils::countOccurrences(*help, caption);
	int keywordOccurrences = StringUtils::countOccurrences(*help, keyword);
	int typeRightOccurrences = StringUtils::countOccurrences(*help, type);
	int syntaxOccurrences = StringUtils::countOccurrences(*help, syntax);
	int sinceOccurrences = StringUtils::countOccurrences(*help, since);
	int descriptionOccurrences = StringUtils::countOccurrences(*help, description);
	int recordStartOccurrences = StringUtils::countOccurrences(*help, recordStart);
	int recordEnd1Occurrences = StringUtils::countOccurrences(*help, recordEnd1);
	int recordEnd2Occurrences = StringUtils::countOccurrences(*help, recordEnd2);
	int keyColonOccurrences = StringUtils::countOccurrences(*help, keyColon);
	int partEndOccurrences = StringUtils::countOccurrences(*help, partEnd);
	int partEndCorrectionOccurrences = StringUtils::countOccurrences(*help, partEndCorrection);
	if (linesNumber == elementsNumber * 7 + 3
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && captionOccurrences == 1
	    && keywordOccurrences == elementsNumber
	    && typeRightOccurrences == elementsNumber
	    && syntaxOccurrences == elementsNumber
	    && sinceOccurrences == elementsNumber
	    && descriptionOccurrences == elementsNumber
	    && keyColonOccurrences == elementsNumber * 5 + 1
	    && partEndOccurrences - partEndCorrectionOccurrences == elementsNumber * 4
	    && recordStartOccurrences == recordEnd1Occurrences + recordEnd2Occurrences
	    && StringUtils::contains(help, captionText)
	    && StringUtils::startsWith(help, UTF("["))
	    && StringUtils::endsWith(help, UTF("]"))
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0308",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser API - getHelpAsJson(query, addCaption = false, caption = 'This is a caption')";
	TestCommonTools::consolePrintTestApiStart(308, testDescr);
	String captionText = UTF("This is a caption");
	String query = UTF("sine");
	int elementsNumber = mXparser::getKeyWords(query)->size();
	StringPtr help = mXparser::getHelpAsJson(query, false, captionText);
	int linesNumber = StringUtils::countLines(help);
	StringResourcesPtr stringResources = StringModel::getStringResources();
	String q = UTF("\"");
	String qs = q + UTF(":");
	String caption = q + *stringResources->CAPTION + qs;
	String keyword = q + *stringResources->KEYWORD + qs;
	String type = q + *stringResources->TYPE + qs;
	String syntax = q + *stringResources->SYNTAX + qs;
	String since = q + *stringResources->SINCE + qs;
	String description = q + *stringResources->DESCRIPTION + qs;
	String recordStart = UTF("  {");
	String recordEnd1 = q + UTF(" },");
	String recordEnd2 = UTF("  }");
	String keyColon = qs + UTF(" ");
	String partEnd = q + UTF(",");
	String partEndCorrection = q + UTF(": ") + q + UTF(",") + q;
	int captionOccurrences = StringUtils::countOccurrences(*help, caption);
	int keywordOccurrences = StringUtils::countOccurrences(*help, keyword);
	int typeRightOccurrences = StringUtils::countOccurrences(*help, type);
	int syntaxOccurrences = StringUtils::countOccurrences(*help, syntax);
	int sinceOccurrences = StringUtils::countOccurrences(*help, since);
	int descriptionOccurrences = StringUtils::countOccurrences(*help, description);
	int recordStartOccurrences = StringUtils::countOccurrences(*help, recordStart);
	int recordEnd1Occurrences = StringUtils::countOccurrences(*help, recordEnd1);
	int recordEnd2Occurrences = StringUtils::countOccurrences(*help, recordEnd2);
	int keyColonOccurrences = StringUtils::countOccurrences(*help, keyColon);
	int partEndOccurrences = StringUtils::countOccurrences(*help, partEnd);
	int partEndCorrectionOccurrences = StringUtils::countOccurrences(*help, partEndCorrection);
	if (linesNumber == elementsNumber * 7 + 2
	    && elementsNumber > 5
	    && elementsNumber < 100
	    && captionOccurrences == 0
	    && keywordOccurrences == elementsNumber
	    && typeRightOccurrences == elementsNumber
	    && syntaxOccurrences == elementsNumber
	    && sinceOccurrences == elementsNumber
	    && descriptionOccurrences == elementsNumber
	    && keyColonOccurrences == elementsNumber * 5
	    && partEndOccurrences - partEndCorrectionOccurrences == elementsNumber * 4
	    && recordStartOccurrences == recordEnd1Occurrences + recordEnd2Occurrences
	    && !StringUtils::contains(help, captionText)
	    && StringUtils::startsWith(help, UTF("["))
	    && StringUtils::endsWith(help, UTF("]"))
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0309", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Argument API - cloneThreadSafe()";
	TestCommonTools::consolePrintTestApiStart(309, testDescr);
	FunctionPtr f = new_Function("f(x) = x^2");
	ConstantPtr c = new_Constant("c = 3");
	ArgumentPtr a = new_Argument("a = 2");
	a->setDescription("Clone");
	ArgumentPtr b = new_Argument("b = 2*a + f(c-c)", a, f, c);
	ArgumentPtr bc = b->cloneForThreadSafe();
	ArgumentPtr ac = bc->getArgument("a");
	StringPtr a_n1 = a->getArgumentName();
	StringPtr b_n1 = b->getArgumentName();
	StringPtr ac_n1 = ac->getArgumentName();
	StringPtr bc_n1 = bc->getArgumentName();
	double a_v1 = a->getArgumentValue();
	double b_v1 = b->getArgumentValue();
	double ac_v1 = ac->getArgumentValue();
	double bc_v1 = bc->getArgumentValue();
	a->setArgumentValue(3);
	double a_v2 = a->getArgumentValue();
	double b_v2 = b->getArgumentValue();
	double ac_v2 = ac->getArgumentValue();
	double bc_v2 = bc->getArgumentValue();
	ac->setArgumentValue(4);
	double a_v3 = a->getArgumentValue();
	double b_v3 = b->getArgumentValue();
	double ac_v3 = ac->getArgumentValue();
	double bc_v3 = bc->getArgumentValue();
	a->setArgumentName("b");
	StringPtr a_n2 = a->getArgumentName();
	StringPtr b_n2 = b->getArgumentName();
	StringPtr ac_n2 = ac->getArgumentName();
	StringPtr bc_n2 = bc->getArgumentName();
	bool a_s1 = a->checkSyntax();
	bool b_s1 = b->checkSyntax();
	StringPtr a_m1 = a->getErrorMessage();
	StringPtr b_m1 = b->getErrorMessage();
	bool ac_s1 = ac->checkSyntax();
	bool bc_s1 = bc->checkSyntax();
	StringPtr ac_m1 = ac->getErrorMessage();
	StringPtr bc_m1 = bc->getErrorMessage();
	ac->setArgumentName("c");
	StringPtr a_n3 = a->getArgumentName();
	StringPtr b_n3 = b->getArgumentName();
	StringPtr ac_n3 = ac->getArgumentName();
	StringPtr bc_n3 = bc->getArgumentName();
	bool a_s2 = a->checkSyntax();
	bool b_s2 = b->checkSyntax();
	StringPtr a_m2 = a->getErrorMessage();
	StringPtr b_m2 = b->getErrorMessage();
	bool ac_s2 = ac->checkSyntax();
	bool bc_s2 = bc->checkSyntax();
	StringPtr ac_m2 = ac->getErrorMessage();
	StringPtr bc_m2 = bc->getErrorMessage();
	StringResourcesPtr stringResources = StringModel::getStringResources();
	if (a != ac && b != bc
	    && *a->getDescription() == UTF("Clone")
	    && *ac->getDescription() == UTF("Clone")
	    && a->getArgumentType() == ac->getArgumentType()
	    && b->getArgumentType() == bc->getArgumentType()
	    && a->getArgumentBodyType() == ac->getArgumentBodyType()
	    && b->getArgumentBodyType() == bc->getArgumentBodyType()
	    && *a_n1 == *ac_n1
	    && *b_n1 == *bc_n1
	    && a_v1 == 2 && b_v1 == 4
	    && ac_v1 == 2 && bc_v1 == 4
	    && a_v2 == 3 && b_v2 == 6
	    && ac_v2 == 2 && bc_v2 == 4
	    && a_v3 == 3 && b_v3 == 6
	    && ac_v3 == 4 && bc_v3 == 8
	    && a_s1 && !b_s1
	    && StringUtils::contains(a_m1, stringResources->NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION) &&
	    StringUtils::contains(b_m1, stringResources->INVALID_TOKEN)
	    && ac_s1 && bc_s1
	    && StringUtils::contains(ac_m1, stringResources->NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION) &&
	    StringUtils::contains(bc_m1, stringResources->ALREADY_CHECKED_NO_ERRORS)
	    && *a_n2 != *ac_n2
	    && *b_n2 == *bc_n2
	    && a_s2 && !b_s2
	    && StringUtils::contains(a_m2, stringResources->NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION) &&
	    StringUtils::contains(b_m2, stringResources->INVALID_TOKEN)
	    && ac_s2 && !bc_s2
	    && StringUtils::contains(ac_m2, stringResources->NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION) &&
	    StringUtils::contains(bc_m2, stringResources->INVALID_TOKEN)
	    && *a_n3 != *ac_n3
	    && *b_n3 == *bc_n3
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0310", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Constant API - cloneThreadSafe()";
	TestCommonTools::consolePrintTestApiStart(310, testDescr);
	ConstantPtr a = new_Constant("a = 3");
	a->setDescription("Clone");
	ExpressionPtr e = new_Expression("a*a", a);
	ConstantPtr ac = a->cloneForThreadSafe();
	StringPtr a_n1 = a->getConstantName();
	StringPtr ac_n1 = ac->getConstantName();
	double a_v1 = a->getConstantValue();
	double ac_v1 = ac->getConstantValue();
	a->setConstantName("b");
	a->setConstantValue(4);
	StringPtr a_n2 = a->getConstantName();
	StringPtr ac_n2 = ac->getConstantName();
	double a_v2 = a->getConstantValue();
	double ac_v2 = ac->getConstantValue();
	ac->setConstantName("c");
	ac->setConstantValue(5);
	StringPtr a_n3 = a->getConstantName();
	StringPtr ac_n3 = ac->getConstantName();
	double a_v3 = a->getConstantValue();
	double ac_v3 = ac->getConstantValue();
	if (a != ac
	    && *a->getDescription() == UTF("Clone")
	    && *ac->getDescription() == UTF("Clone")
	    && *a_n1 == UTF("a") && *ac_n1 == UTF("a")
	    && a_v1 == 3 && ac_v1 == 3
	    && *a_n2 == UTF("b") && *ac_n2 == UTF("a")
	    && a_v2 == 4 && ac_v2 == 3
	    && *a_n3 == UTF("b") && *ac_n3 == UTF("c")
	    && a_v3 == 4 && ac_v3 == 5
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0311", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "RecursiveArgument API - cloneThreadSafe()";
	TestCommonTools::consolePrintTestApiStart(311, testDescr);
	ConstantPtr c = new_Constant("c = 2");
	ConstantPtr a = new_Constant("a = 2");
	FunctionPtr g = new_Function("g(x,y) = x - y");
	RecursiveArgumentPtr f = new_RecursiveArgument("fib(n) = fib(n-1)+fib(n-2) + g(c,a)", c, a, g);
	f->addBaseCase(0, 0);
	f->addBaseCase(1, 1);
	f->setDescription("Clone");
	StringPtr f_n1 = f->getArgumentName();
	double f_v1 = f->getArgumentValue(6);
	RecursiveArgumentPtr fc = PtrCast<RecursiveArgument, Argument>(f->cloneForThreadSafe());
	StringPtr fc_n1 = fc->getArgumentName();
	double fc_v1 = fc->getArgumentValue(6);
	double f_v2 = f->getArgumentValue(8);
	double fc_v2 = fc->getArgumentValue(8);
	double f_v3 = f->getArgumentValue(19);
	double fc_v3 = fc->getArgumentValue(19);
	if (f != fc
	    && *f->getDescription() == UTF("Clone")
	    && *fc->getDescription() == UTF("Clone")
	    && *f_n1 == UTF("fib") && *fc_n1 == UTF("fib")
	    && f_v1 == 8 && fc_v1 == 8
	    && f_v2 == 21 && fc_v2 == 21
	    && f_v3 == 4181 && fc_v3 == 4181
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0312", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Function API - cloneThreadSafe()";
	TestCommonTools::consolePrintTestApiStart(312, testDescr);
	ConstantPtr a = new_Constant("a = 0.001");
	FunctionPtr s = new_Function("s(x) = if( abs(x) < a, x, 2*s(x/2)*c(x/2) )", a);
	FunctionPtr c = new_Function("c(x) = if( abs(x) < a, 1, c(x/2)^2-s(x/2)^2 )", a);
	s->addDefinitions(c);
	c->addDefinitions(s);
	s->setDescription("Clone");
	c->setDescription("Clone");
	a->setDescription("Clone");
	double s_v1 = s->calculate(MathConstants::PIBY2);
	double c_v1 = c->calculate(MathConstants::PIBY2);
	FunctionPtr sc = s->cloneForThreadSafe();
	FunctionPtr cc = c->cloneForThreadSafe();
	double sc_v1 = sc->calculate(MathConstants::PIBY2);
	double cc_v1 = cc->calculate(MathConstants::PIBY2);
	double s_v2 = s->calculate(MathConstants::PI);
	double c_v2 = c->calculate(MathConstants::PI);
	double sc_v2 = sc->calculate(MathConstants::PI);
	double cc_v2 = cc->calculate(MathConstants::PI);
	FunctionPtr sc_c = sc->getFunction("c");
	FunctionPtr sc_c_s = sc_c->getFunction("s");
	ConstantPtr sc_a = sc->getConstant("a");
	ConstantPtr sc_c_a = sc_c->getConstant("a");
	FunctionPtr cc_s = cc->getFunction("s");
	FunctionPtr cc_s_c = cc_s->getFunction("c");
	ConstantPtr cc_a = cc->getConstant("a");
	ConstantPtr cc_s_a = cc_s->getConstant("a");
	if (s != sc && c != cc
	    && s_v1 == sc_v1
	    && c_v1 == cc_v1
	    && s_v2 == sc_v2
	    && c_v2 == cc_v2
	    && sc == sc_c_s
	    && cc == cc_s_c
	    && sc_a == sc_c_a
	    && cc_a == cc_s_a
	    && *s->getDescription() == UTF("Clone")
	    && *c->getDescription() == UTF("Clone")
	    && *a->getDescription() == UTF("Clone")
	    && *sc->getDescription() == UTF("Clone")
	    && *cc->getDescription() == UTF("Clone")
	    && *sc_a->getDescription() == UTF("Clone")
	    && *cc_a->getDescription() == UTF("Clone")
	    && *s->getFunctionName() == UTF("s")
	    && *c->getFunctionName() == UTF("c")
	    && *a->getConstantName() == UTF("a")
	    && *sc->getFunctionName() == UTF("s")
	    && *cc->getFunctionName() == UTF("c")
	    && *sc_a->getConstantName() == UTF("a")
	    && *cc_a->getConstantName() == UTF("a")
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0313", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "Expression API - cloneThreadSafe()";
	TestCommonTools::consolePrintTestApiStart(313, testDescr);
	ConstantPtr a = new_Constant("a = 3");
	ArgumentPtr x = new_Argument("x = 2");
	ArgumentPtr y = new_Argument("y = x^a + a^2", x, a);
	FunctionPtr f = new_Function("f(x) = 2*x + a", a);
	FunctionPtr g = new_Function("g(x,y) = f(x) + f(y)", f);
	RecursiveArgumentPtr fib = new_RecursiveArgument("fib(n) = fib(n-1)+fib(n-2) + a", a);
	fib->addBaseCase(0, 0);
	fib->addBaseCase(1, 1);
	ExpressionPtr e = new_Expression("y+g(2,3) + fib(10) + f(x) + f(a)", g, y, fib, f, x, a);
	double e_v1 = e->calculate();
	ExpressionPtr ec = e->cloneForThreadSafe();
	double ec_v1 = ec->calculate();
	ArgumentPtr y1 = ec->getArgument("y");
	ArgumentPtr x1 = ec->getArgument("x");
	ArgumentPtr fib1 = ec->getArgument("fib");
	FunctionPtr g1 = ec->getFunction("g");
	FunctionPtr f1 = ec->getFunction("f");
	ConstantPtr a1 = ec->getConstant("a");
	FunctionPtr f2 = g1->getFunction("f");
	ConstantPtr a2 = fib1->getConstant("a");
	ConstantPtr a3 = f1->getConstant("a");
	ArgumentPtr x2 = y1->getArgument("x");
	ConstantPtr a4 = y1->getConstant("a");
	bool s1 = ec->getSyntaxStatus();
	bool p1 = e->getSyntaxStatus();
	a1->setConstantName("b");
	bool s2 = ec->getSyntaxStatus();
	bool p2 = e->getSyntaxStatus();
	a1->setConstantName("c");
	bool s3 = ec->checkSyntax();
	bool p3 = e->checkSyntax();
	a1->setConstantName("a");
	bool s4 = ec->checkSyntax();
	bool p4 = e->checkSyntax();
	bool s5 = ec->getSyntaxStatus();
	bool p5 = e->getSyntaxStatus();
	x1->setArgumentName("z");
	bool s6 = ec->getSyntaxStatus();
	bool p6 = e->getSyntaxStatus();
	bool s7 = ec->checkSyntax();
	bool p7 = e->checkSyntax();
	x1->setArgumentName("x");
	bool s8 = ec->checkSyntax();
	bool p8 = e->checkSyntax();
	bool s9 = ec->getSyntaxStatus();
	bool p9 = e->getSyntaxStatus();
	StringPtr n1 = f1->getFunctionName();
	f1->setFunctionName("ff");
	bool s10 = ec->getSyntaxStatus();
	bool p10 = e->getSyntaxStatus();
	bool s11 = ec->checkSyntax();
	bool p11 = e->checkSyntax();
	f1->setFunctionName("f");
	StringPtr n2 = f1->getFunctionName();
	bool s12 = ec->checkSyntax();
	bool p12 = e->checkSyntax();
	double e_v2 = e->calculate();
	double ec_v2 = ec->calculate();
	if (e != ec
	    && e_v1 == ec_v1
	    && a != a1
	    && a1 == a2
	    && a1 == a3
	    && a1 == a4
	    && x != x1
	    && x1 == x2
	    && f != f1
	    && f1 == f2
	    && y != y1
	    && fib != fib1
	    && s1 && p1
	    && !s2 && p2
	    && !s3 && p3
	    && s4 && p4
	    && s5 && p5
	    && !s6 && p6
	    && !s7 && p7
	    && s8 && p8
	    && s9 && p9
	    && !s10 && p10
	    && !s11 && p11
	    && s12 && p12
	    && e_v2 == ec_v2
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0314", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string exprStr =
			"(2 + 6 - (13 * 24 + 5 / (123 - 364 + 23))) - (2 + 6 - (13 * 24 + 5 / (123 - 364 + 23))) + (2 + 6 - (13 * 24 + 5 / (123 - 364 + 23))) * 345 * ((897 - 323)/ 23)";
	string testDescr = "Expression + CalcStepsRegisterPtr + Full Compilation: " + exprStr;
	TestCommonTools::consolePrintTestApiStart(314, testDescr);
	CalcStepsRegisterPtr r1 = new_CalcStepsRegister();
	CalcStepsRegisterPtr r2 = new_CalcStepsRegister();
	CalcStepsRegisterPtr r3 = new_CalcStepsRegister();
	ExpressionPtr e = new_Expression(exprStr);
	double v1 = e->calculate(r1);
	double v2 = e->calculate(r2);
	double v3 = e->calculate(r3);
	if (v1 == v2
	    && v1 == v3
	    && r1->calcStepRecords->size() == r2->calcStepRecords->size()
	    && r1->calcStepRecords->size() == r3->calcStepRecords->size()
	    && *r1->toString() == *r2->toString()
	    && *r1->toString() == *r3->toString()
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0315", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string exprStr = "f(x,y)+z+(x*y)/z";
	string testDescr = "Expression + CalcStepsRegisterPtr + Full Compilation: " + exprStr;
	TestCommonTools::consolePrintTestApiStart(315, testDescr);
	CalcStepsRegisterPtr r1 = new_CalcStepsRegister();
	CalcStepsRegisterPtr r2 = new_CalcStepsRegister();
	CalcStepsRegisterPtr r3 = new_CalcStepsRegister();
	ArgumentPtr x = new_Argument("x", "2*rList(2,2,2,2,2)");
	ArgumentPtr y = new_Argument("y = 2*x", x);
	ArgumentPtr z = new_Argument("z = 3*y/x", x, y);
	FunctionPtr f = new_Function("f(a,b) = a*b");
	ExpressionPtr e = new_Expression(exprStr, x, y, z, f);
	double v1 = e->calculate(r1);
	double v2 = e->calculate(r2);
	double v3 = e->calculate(r3);
	if (v1 == v2
	    && v1 == v3
	    && r1->calcStepRecords->size() == r2->calcStepRecords->size()
	    && r1->calcStepRecords->size() == r3->calcStepRecords->size()
	    && *r1->toString() == *r2->toString()
	    && *r1->toString() == *r3->toString()
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0316", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string exprStr = "f(a,b) = g(a,b) * a*b";
	string testDescr = "Expression + CalcStepsRegisterPtr + Full Compilation: " + exprStr;
	TestCommonTools::consolePrintTestApiStart(316, testDescr);
	CalcStepsRegisterPtr r1 = new_CalcStepsRegister();
	CalcStepsRegisterPtr r2 = new_CalcStepsRegister();
	CalcStepsRegisterPtr r3 = new_CalcStepsRegister();
	FunctionPtr g = new_Function("g(a,b) = a*b");
	FunctionPtr f = new_Function("f(a,b) = g(a,b) * a*b", g);
	f->setArgumentValue(0, 1);
	f->setArgumentValue(1, 1);
	double v1 = f->calculate(r1);
	double v2 = f->calculate(r2);
	double v3 = f->calculate(r3);
	if (v1 == v2
	    && v1 == v3
	    && r1->calcStepRecords->size() == r2->calcStepRecords->size()
	    && r1->calcStepRecords->size() == r3->calcStepRecords->size()
	    && *r1->toString() == *r2->toString()
	    && *r1->toString() == *r3->toString()
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0317", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string exprStr = "z = 3*y/x";
	string testDescr = "Expression + CalcStepsRegisterPtr + Full Compilation: " + exprStr;
	TestCommonTools::consolePrintTestApiStart(317, testDescr);
	CalcStepsRegisterPtr r1 = new_CalcStepsRegister();
	CalcStepsRegisterPtr r2 = new_CalcStepsRegister();
	CalcStepsRegisterPtr r3 = new_CalcStepsRegister();
	ArgumentPtr x = new_Argument("x", "2*rList(2,2,2,2,2)");
	ArgumentPtr y = new_Argument("y = 2*x", x);
	ArgumentPtr z = new_Argument("z = 3*y/x", x, y);
	double v1 = z->getArgumentValue(r1);
	double v2 = z->getArgumentValue(r2);
	double v3 = z->getArgumentValue(r3);
	if (v1 == v2
	    && v1 == v3
	    && r1->calcStepRecords->size() == r2->calcStepRecords->size()
	    && r1->calcStepRecords->size() == r3->calcStepRecords->size()
	    && *r1->toString() == *r2->toString()
	    && *r1->toString() == *r3->toString()
	)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
}

TEST_CASE("testApi0318", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - French";
	TestCommonTools::consolePrintTestApiStart(318, testDescr);
	StringResourcesPtr French = StringResources::languageFrench();
	StringModel::setStringResources(French);
	StringPtr userLanguage = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::consolePrintln("USER_LANGUAGE = " + userLanguage);
	if (*userLanguage == UTF("Français"))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0319", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - German";
	TestCommonTools::consolePrintTestApiStart(319, testDescr);
	StringResourcesPtr German = StringResources::languageGerman();
	StringModel::setStringResources(German);
	StringPtr userLanguage = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::consolePrintln("USER_LANGUAGE = " + userLanguage);
	if (*userLanguage == UTF("Deutsch"))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0320", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - Italian";
	TestCommonTools::consolePrintTestApiStart(320, testDescr);
	StringResourcesPtr Italian = StringResources::languageItalian();
	StringModel::setStringResources(Italian);
	StringPtr userLanguage = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::consolePrintln("USER_LANGUAGE = " + userLanguage);
	if (*userLanguage == UTF("Italiano"))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0321", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - Polish";
	TestCommonTools::consolePrintTestApiStart(321, testDescr);
	StringResourcesPtr Polish = StringResources::languagePolish();
	StringModel::setStringResources(Polish);
	StringPtr userLanguage = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::consolePrintln("USER_LANGUAGE = " + userLanguage);
	if (*userLanguage == UTF("Polski"))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0322", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - Portuguese";
	TestCommonTools::consolePrintTestApiStart(322, testDescr);
	StringResourcesPtr Portuguese = StringResources::languagePortuguese();
	StringModel::setStringResources(Portuguese);
	StringPtr userLanguage = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::consolePrintln("USER_LANGUAGE = " + userLanguage);
	if (*userLanguage == UTF("Português"))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0323", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - Spanish";
	TestCommonTools::consolePrintTestApiStart(323, testDescr);
	StringResourcesPtr Spanish = StringResources::languageSpanish();
	StringModel::setStringResources(Spanish);
	StringPtr userLanguage = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::consolePrintln("USER_LANGUAGE = " + userLanguage);
	if (*userLanguage == UTF("Español"))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0324", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - English";
	TestCommonTools::consolePrintTestApiStart(324, testDescr);
	StringResourcesPtr English = StringResources::languageEnglish();
	StringModel::setStringResources(English);
	StringPtr userLanguage = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::consolePrintln("USER_LANGUAGE = " + userLanguage);
	if (*userLanguage == UTF("English"))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0325", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(String) - English";
	TestCommonTools::consolePrintTestApiStart(325, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("en");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageEnglish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0326", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(String) - French";
	TestCommonTools::consolePrintTestApiStart(326, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("fr");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageFrench()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0327", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(String) - German";
	TestCommonTools::consolePrintTestApiStart(327, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("de");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageGerman()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0328", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(String) - Italian";
	TestCommonTools::consolePrintTestApiStart(328, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("it");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageItalian()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0329", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(String) - Polish";
	TestCommonTools::consolePrintTestApiStart(329, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("pl");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languagePolish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0330", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(String) - Portuguese";
	TestCommonTools::consolePrintTestApiStart(330, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("pt");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languagePortuguese()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0331", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(String) - Spanish";
	TestCommonTools::consolePrintTestApiStart(331, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("es");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageSpanish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0332", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(String) - Not supported";
	TestCommonTools::consolePrintTestApiStart(332, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("xyz");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageEnglish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0333", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - UK";
	TestCommonTools::consolePrintTestApiStart(333, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("UK");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageEnglish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0334", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - US";
	TestCommonTools::consolePrintTestApiStart(334, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("US");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageEnglish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0335", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - ENGLISH";
	TestCommonTools::consolePrintTestApiStart(335, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("ENGLISH");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageEnglish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0336", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - CANADA";
	TestCommonTools::consolePrintTestApiStart(336, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("CANADA");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageEnglish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0337", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - FRENCH";
	TestCommonTools::consolePrintTestApiStart(337, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("FRENCH");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageFrench()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0338", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - FRANCE";
	TestCommonTools::consolePrintTestApiStart(338, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("FRANCE");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageFrench()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0339", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - CANADA_FRENCH";
	TestCommonTools::consolePrintTestApiStart(339, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("CANADA_FRENCH");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageFrench()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0340", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - GERMAN";
	TestCommonTools::consolePrintTestApiStart(340, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("GERMAN");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageGerman()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0341", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - GERMANY";
	TestCommonTools::consolePrintTestApiStart(341, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("GERMANY");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageGerman()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0342", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - ITALIAN";
	TestCommonTools::consolePrintTestApiStart(342, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("ITALIAN");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageItalian()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0343", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - ITALY";
	TestCommonTools::consolePrintTestApiStart(343, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("ITALY");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageItalian()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0344", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - pl-PL";
	TestCommonTools::consolePrintTestApiStart(344, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("pl-PL");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languagePolish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0345", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - pt-PT";
	TestCommonTools::consolePrintTestApiStart(345, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("pt_PT");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languagePortuguese()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0346", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - pt-BR";
	TestCommonTools::consolePrintTestApiStart(346, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("pt BR");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languagePortuguese()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0347", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - es-ES";
	TestCommonTools::consolePrintTestApiStart(347, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("esES");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageSpanish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0348", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - es-AR";
	TestCommonTools::consolePrintTestApiStart(348, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("es_AR");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageSpanish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0349", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - no-NO";
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("no-NO");
	TestCommonTools::consolePrintTestApiStart(349, testDescr);
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageEnglish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0350", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser - enableSelectBestMatchingLanguage + checkIfSelectBestMatchingLanguage";
	TestCommonTools::consolePrintTestApiStart(350, testDescr);
	mXparser::enableSelectBestMatchingLanguage();
	if (mXparser::checkIfSelectBestMatchingLanguage())
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0351", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser - disableSelectBestMatchingLanguage + checkIfSelectBestMatchingLanguage";
	TestCommonTools::consolePrintTestApiStart(351, testDescr);
	mXparser::disableSelectBestMatchingLanguage();
	if (!mXparser::checkIfSelectBestMatchingLanguage())
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0352",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser - enableSelectBestMatchingLanguage + disableSelectBestMatchingLanguage + enableSelectBestMatchingLanguage";
	TestCommonTools::consolePrintTestApiStart(352, testDescr);
	mXparser::enableSelectBestMatchingLanguage();
	StringPtr lang1 = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::disableSelectBestMatchingLanguage();
	mXparser::enableSelectBestMatchingLanguage();
	StringPtr lang2 = StringModel::getStringResources()->USER_LANGUAGE;
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("noNO");
	mXparser::consolePrintln("USER_LANGUAGE #1 = " + lang1 + ", USER_LANGUAGE #2 = " + lang2);
	if (*lang1 == *lang2)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0353",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr =
			"mXparser - disableSelectBestMatchingLanguage + enableSelectBestMatchingLanguage + disableSelectBestMatchingLanguage";
	TestCommonTools::consolePrintTestApiStart(352, testDescr);
	mXparser::disableSelectBestMatchingLanguage();
	StringPtr lang1 = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::enableSelectBestMatchingLanguage();
	mXparser::disableSelectBestMatchingLanguage();
	StringPtr lang2 = StringModel::getStringResources()->USER_LANGUAGE;
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("no NO");
	mXparser::consolePrintln("USER_LANGUAGE #1 = " + lang1 + ", USER_LANGUAGE #2 = " + lang2);
	mXparser::consolePrintln();
	if (*lang1 == *lang2 && *lang1 == *StringResources::languageEnglish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0354", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser - changeLanguageTo(String) - pl";
	TestCommonTools::consolePrintTestApiStart(354, testDescr);
	mXparser::changeLanguageTo("pl");
	StringResourcesPtr lang = StringModel::getStringResources();
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languagePolish()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}


TEST_CASE("testApi0355", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser - changeLanguageTo(Locale) - pt-PT";
	TestCommonTools::consolePrintTestApiStart(355, testDescr);
	mXparser::changeLanguageTo("pt-PT");
	StringResourcesPtr lang = StringModel::getStringResources();
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languagePortuguese()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0356", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser - disableSelectBestMatchingLanguage + changeLanguageToBestMatching";
	TestCommonTools::consolePrintTestApiStart(356, testDescr);
	string osLang = StringResources::getLanguageIso(SystemUtils::getDefaultOsLanguage());
	bool isSupportedLanguage = osLang == "fr" || osLang == "de" || osLang == "it" || osLang == "pl" || osLang == "pt" ||
	                           osLang == "es";
	mXparser::disableSelectBestMatchingLanguage();
	mXparser::changeLanguageToBestMatching();
	StringPtr userLang = StringModel::getStringResources()->USER_LANGUAGE;
	StringPtr englishLang = StringResources::languageEnglish()->USER_LANGUAGE;
	mXparser::consolePrintln("OS_LANGUAGE = " + osLang);
	mXparser::consolePrintln("USER_LANGUAGE = " + userLang);
	if (isSupportedLanguage && *userLang != *englishLang)
		testResult = true;
	if (!isSupportedLanguage && *userLang == *englishLang)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0357",
          "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "mXparser - getHelpAsMarkdownTable + case of wrongly escaping pipe in some MD engines |/\\|";
	TestCommonTools::consolePrintTestApiStart(357, testDescr);
	StringPtr helpString1 = mXparser::getHelpAsMarkdownTable();
	StringPtr helpString2 = mXparser::getHelpAsMarkdownTable("");
	StringPtr helpString3 = mXparser::getHelpAsMarkdownTable(true, true, "caption");
	StringPtr helpString4 = mXparser::getHelpAsMarkdownTable("", true, true, "caption");
	if (!StringUtils::contains(helpString1, "\\\\ |") && StringUtils::contains(helpString1, "\\\\|"))
		testResult = false;
	if (!StringUtils::contains(helpString2, "\\\\ |") && StringUtils::contains(helpString2, "\\\\|"))
		testResult = false;
	if (!StringUtils::contains(helpString3, "\\\\ |") && StringUtils::contains(helpString3, "\\\\|"))
		testResult = false;
	if (!StringUtils::contains(helpString4, "\\\\ |") && StringUtils::contains(helpString4, "\\\\|"))
		testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0358", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "Bitwise NAND translations";
	TestCommonTools::consolePrintTestApiStart(358, testDescr);
	StringPtr en = StringResources::languageEnglish()->BITWISE_OPERATOR_NAND;
	StringPtr fr = StringResources::languageFrench()->BITWISE_OPERATOR_NAND;
	StringPtr de = StringResources::languageGerman()->BITWISE_OPERATOR_NAND;
	StringPtr it = StringResources::languageItalian()->BITWISE_OPERATOR_NAND;
	StringPtr pl = StringResources::languagePolish()->BITWISE_OPERATOR_NAND;
	StringPtr pt = StringResources::languagePortuguese()->BITWISE_OPERATOR_NAND;
	StringPtr es = StringResources::languageSpanish()->BITWISE_OPERATOR_NAND;
	StringPtr zh = StringResources::languageChinese()->BITWISE_OPERATOR_NAND;
	if (*en == *fr) testResult = false;
	if (*en == *de) testResult = false;
	if (*en == *it) testResult = false;
	if (*en == *pl) testResult = false;
	if (*en == *pt) testResult = false;
	if (*en == *es) testResult = false;
	if (*en == *zh) testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0359", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "Bitwise NOR translations";
	TestCommonTools::consolePrintTestApiStart(359, testDescr);
	StringPtr en = StringResources::languageEnglish()->BITWISE_OPERATOR_NOR;
	StringPtr fr = StringResources::languageFrench()->BITWISE_OPERATOR_NOR;
	StringPtr de = StringResources::languageGerman()->BITWISE_OPERATOR_NOR;
	StringPtr it = StringResources::languageItalian()->BITWISE_OPERATOR_NOR;
	StringPtr pl = StringResources::languagePolish()->BITWISE_OPERATOR_NOR;
	StringPtr pt = StringResources::languagePortuguese()->BITWISE_OPERATOR_NOR;
	StringPtr es = StringResources::languageSpanish()->BITWISE_OPERATOR_NOR;
	StringPtr zh = StringResources::languageChinese()->BITWISE_OPERATOR_NOR;
	if (*en == *fr) testResult = false;
	if (*en == *de) testResult = false;
	if (*en == *it) testResult = false;
	if (*en == *pl) testResult = false;
	if (*en == *pt) testResult = false;
	if (*en == *es) testResult = false;
	if (*en == *zh) testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0360", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "Bitwise XNOR translations";
	TestCommonTools::consolePrintTestApiStart(360, testDescr);
	StringPtr en = StringResources::languageEnglish()->BITWISE_OPERATOR_XNOR;
	StringPtr fr = StringResources::languageFrench()->BITWISE_OPERATOR_XNOR;
	StringPtr de = StringResources::languageGerman()->BITWISE_OPERATOR_XNOR;
	StringPtr it = StringResources::languageItalian()->BITWISE_OPERATOR_XNOR;
	StringPtr pl = StringResources::languagePolish()->BITWISE_OPERATOR_XNOR;
	StringPtr pt = StringResources::languagePortuguese()->BITWISE_OPERATOR_XNOR;
	StringPtr es = StringResources::languageSpanish()->BITWISE_OPERATOR_XNOR;
	StringPtr zh = StringResources::languageChinese()->BITWISE_OPERATOR_XNOR;
	if (*en == *fr) testResult = false;
	if (*en == *de) testResult = false;
	if (*en == *it) testResult = false;
	if (*en == *pl) testResult = false;
	if (*en == *pt) testResult = false;
	if (*en == *es) testResult = false;
	if (*en == *zh) testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0361", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "Integer division translations";
	TestCommonTools::consolePrintTestApiStart(361, testDescr);
	StringPtr en = StringResources::languageEnglish()->OPERATOR_DIVIDE_QUOTIENT;
	StringPtr fr = StringResources::languageFrench()->OPERATOR_DIVIDE_QUOTIENT;
	StringPtr de = StringResources::languageGerman()->OPERATOR_DIVIDE_QUOTIENT;
	StringPtr it = StringResources::languageItalian()->OPERATOR_DIVIDE_QUOTIENT;
	StringPtr pl = StringResources::languagePolish()->OPERATOR_DIVIDE_QUOTIENT;
	StringPtr pt = StringResources::languagePortuguese()->OPERATOR_DIVIDE_QUOTIENT;
	StringPtr es = StringResources::languageSpanish()->OPERATOR_DIVIDE_QUOTIENT;
	StringPtr zh = StringResources::languageChinese()->OPERATOR_DIVIDE_QUOTIENT;
	if (*en == *fr) testResult = false;
	if (*en == *de) testResult = false;
	if (*en == *it) testResult = false;
	if (*en == *pl) testResult = false;
	if (*en == *pt) testResult = false;
	if (*en == *es) testResult = false;
	if (*en == *zh) testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0362", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "String Resources & Help test: Bitwise NAND";
	TestCommonTools::consolePrintTestApiStart(362, testDescr);
	StringPtr helpStr = mXparser::getHelpAsCsv("@~&");
	if (!StringUtils::contains(helpStr, BitwiseOperator::NAND_STR)) testResult = false;
	if (!StringUtils::contains(helpStr, BitwiseOperator::NAND_SINCE)) testResult = false;
	if (!StringUtils::contains(helpStr, BitwiseOperator::NAND_SYN)) testResult = false;
	StringResourcesPtr sr = StringModel::getStringResources();
	if (!StringUtils::contains(helpStr, sr->BITWISE_OPERATOR)) testResult = false;
	if (!StringUtils::contains(helpStr, sr->BITWISE_OPERATOR_NAND)) testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0363", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "String Resources & Help test: Bitwise NOR";
	TestCommonTools::consolePrintTestApiStart(363, testDescr);
	StringPtr helpStr = mXparser::getHelpAsCsv("@~|");
	if (!StringUtils::contains(helpStr, BitwiseOperator::NOR_STR)) testResult = false;
	if (!StringUtils::contains(helpStr, BitwiseOperator::NOR_SINCE)) testResult = false;
	if (!StringUtils::contains(helpStr, BitwiseOperator::NOR_SYN)) testResult = false;
	StringResourcesPtr sr = StringModel::getStringResources();
	if (!StringUtils::contains(helpStr, sr->BITWISE_OPERATOR)) testResult = false;
	if (!StringUtils::contains(helpStr, sr->BITWISE_OPERATOR_NOR)) testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0364", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "String Resources & Help test: Bitwise XNOR";
	TestCommonTools::consolePrintTestApiStart(364, testDescr);
	StringPtr helpStr = mXparser::getHelpAsCsv("@~^");
	if (!StringUtils::contains(helpStr, BitwiseOperator::XNOR_STR)) testResult = false;
	if (!StringUtils::contains(helpStr, BitwiseOperator::XNOR_SINCE)) testResult = false;
	if (!StringUtils::contains(helpStr, BitwiseOperator::XNOR_SYN)) testResult = false;
	StringResourcesPtr sr = StringModel::getStringResources();
	if (!StringUtils::contains(helpStr, sr->BITWISE_OPERATOR)) testResult = false;
	if (!StringUtils::contains(helpStr, sr->BITWISE_OPERATOR_XNOR)) testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0365", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "String Resources & Help test: Integer division";
	TestCommonTools::consolePrintTestApiStart(365, testDescr);
	StringPtr helpStr = mXparser::getHelpAsCsv("\\");
	if (!StringUtils::contains(helpStr, Operator::DIVIDE_QUOTIENT_STR)) testResult = false;
	if (!StringUtils::contains(helpStr, Operator::DIVIDE_QUOTIENT_SINCE)) testResult = false;
	if (!StringUtils::contains(helpStr, Operator::DIVIDE_QUOTIENT_SYN)) testResult = false;
	StringResourcesPtr sr = StringModel::getStringResources();
	if (!StringUtils::contains(helpStr, sr->OPERATOR)) testResult = false;
	if (!StringUtils::contains(helpStr, sr->OPERATOR_DIVIDE_QUOTIENT)) testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0366", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = true;
	string testDescr = "String Resources & Help test: division central & east europe";
	TestCommonTools::consolePrintTestApiStart(366, testDescr);
	StringPtr helpStr = mXparser::getHelpAsCsv(":");
	if (!StringUtils::contains(helpStr, Operator::DIVIDE_EUROPE_STR)) testResult = false;
	if (!StringUtils::contains(helpStr, Operator::DIVIDE_SINCE_EUROPE)) testResult = false;
	if (!StringUtils::contains(helpStr, Operator::DIVIDE_EUROPE_SYN)) testResult = false;
	StringResourcesPtr sr = StringModel::getStringResources();
	if (!StringUtils::contains(helpStr, sr->OPERATOR)) testResult = false;
	if (!StringUtils::contains(helpStr, sr->OPERATOR_DIVIDE)) testResult = false;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0367", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "disable / enable / check if Special Cases";
	TestCommonTools::consolePrintTestApiStart(367, testDescr);
	bool specialCases0 = mXparser::checkIfSpecialCases();
	mXparser::disableSpecialCases();
	bool specialCases1 = mXparser::checkIfSpecialCases();
	mXparser::setSpecialCases(false);
	bool specialCases2 = mXparser::checkIfSpecialCases();
	mXparser::enableSpecialCases();
	bool specialCases3 = mXparser::checkIfSpecialCases();
	mXparser::setSpecialCases(true);
	bool specialCases4 = mXparser::checkIfSpecialCases();
	mXparser::setSpecialCases(false);
	bool specialCases5 = mXparser::checkIfSpecialCases();

	if (specialCases0 && !specialCases1 && !specialCases2 && specialCases3 && specialCases4 && !specialCases5)
		testResult = true;

	CHECK(testResult);
}

TEST_CASE("testApi0368", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - Chinese";
	TestCommonTools::consolePrintTestApiStart(368, testDescr);
	StringResourcesPtr Chinese = StringResources::languageChinese();
	StringModel::setStringResources(Chinese);
	StringPtr userLanguage = StringModel::getStringResources()->USER_LANGUAGE;
	mXparser::consolePrintln("USER_LANGUAGE = " + userLanguage);
	if (*userLanguage == UTF("中文"))
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0369", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(String) - Chinese";
	TestCommonTools::consolePrintTestApiStart(369, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("zh");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageChinese()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0370", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "StringResources - BestMatchingLanguage(Locale) - zh-CN";
	TestCommonTools::consolePrintTestApiStart(370, testDescr);
	StringResourcesPtr lang = StringResources::bestMatchingLanguage("zh-CN");
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageChinese()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0371", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser - changeLanguageTo(String) - zh";
	TestCommonTools::consolePrintTestApiStart(371, testDescr);
	mXparser::changeLanguageTo("zh");
	StringResourcesPtr lang = StringModel::getStringResources();
	mXparser::consolePrintln("USER_LANGUAGE = " + lang->USER_LANGUAGE);
	if (*lang->USER_LANGUAGE == *StringResources::languageChinese()->USER_LANGUAGE)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

TEST_CASE("testApi0372", "[API]") {
	TestCommonTools::testApiSettingsInit();
	bool testResult = false;
	string testDescr = "mXparser - warmUpBeforeConcurrentUse()";
	TestCommonTools::consolePrintTestApiStart(372, testDescr);
	bool isWarmedUpFalse = mXparser::checkIfWarmedUpBeforeConcurrentUse();
	bool isWarmedUp = mXparser::warmUpBeforeConcurrentUse();
	bool isWarmedUpTrue = mXparser::checkIfWarmedUpBeforeConcurrentUse();
	if (!isWarmedUpFalse && isWarmedUp && isWarmedUpTrue)
		testResult = true;
	TestCommonTools::consolePrintTestApiEnd(testResult);
	CHECK(testResult);
	StringModel::setDefaultStringResources();
}

namespace {
class RecoveringArgumentSource final : public ArgumentExtension {
public:
	double value = 2;
	int failureKind = 0;
	double getArgumentValue() override {
		const int failure = failureKind;
		failureKind = 0;
		if (failure == 1) throw std::runtime_error("planned callback failure");
		if (failure == 2) throw 373;
		return value;
	}
	ArgumentExtensionPtr clone() override {
		return std::make_shared<RecoveringArgumentSource>(*this);
	}
};
class NestedRecoverySource final : public ArgumentExtension {
	ExpressionPtr expression;
public:
	explicit NestedRecoverySource(const ExpressionPtr &expression) : expression(expression) {}
	double getArgumentValue() override { return expression->calculate(); }
	ArgumentExtensionPtr clone() override {
		return std::make_shared<NestedRecoverySource>(expression->cloneForThreadSafe());
	}
};
}

TEST_CASE("testApi0373", "[API]") {
	TestCommonTools::testApiSettingsInit();
	TestCommonTools::consolePrintTestApiStart(373, "Repeated calculation after callback exceptions");
	for (bool compiled : {false, true}) {
		for (int failureKind : {1, 2}) {
			for (bool registerSteps : {false, true}) {
				auto source = std::make_shared<RecoveringArgumentSource>();
				ArgumentExtensionPtr extension = source;
				auto expression = new_Expression("recoveringValue+1", new_Argument("recoveringValue", extension));
				if (compiled) CHECK(expression->calculate() == 3);
				source->failureKind = failureKind;
				CHECK(Double::isNaN(expression->calculate(registerSteps ? new_CalcStepsRegister() : nullptr)));
				if (failureKind == 1)
					CHECK(expression->getErrorMessage()->find(UTF("planned callback failure")) != String::npos);
				else
					CHECK(expression->getErrorMessage()->find(*StringModel::getStringResources()->ERROR_WHILE_EXECUTING_THE_CALCULATE) != String::npos);
				for (double nextValue : {5.0, 8.0, 11.0}) {
					source->value = nextValue;
					CHECK(expression->calculate(registerSteps ? new_CalcStepsRegister() : nullptr) == nextValue + 1);
				}
				source->failureKind = failureKind;
				CHECK(Double::isNaN(expression->calculate()));
				for (double nextValue : {14.0, 17.0, 20.0}) {
					source->value = nextValue;
					CHECK(expression->calculate() == nextValue + 1);
				}
			}
		}
	}
	std::weak_ptr<Expression> originalObserver, cloneObserver, innerObserver, outerObserver;
	std::weak_ptr<Argument> argumentObserver;
	{
		auto source = std::make_shared<RecoveringArgumentSource>();
		auto base = new_Argument("baseValue", 1.0);
		ArgumentExtensionPtr extension = source;
		auto original = new_Expression("recoveringValue+baseValue", new_Argument("recoveringValue", extension), base);
		originalObserver = original;
		argumentObserver = base;
		CHECK(original->calculate() == 3);
		auto clone = original->cloneForThreadSafe();
		cloneObserver = clone;
		source->failureKind = 1;
		CHECK(Double::isNaN(original->calculate()));
		clone->getArgument("baseValue")->setArgumentValue(5);
		CHECK(clone->calculate() == 7);
		base->setArgumentValue(8);
		source->value = 3;
		CHECK(original->calculate() == 11);
		base->setArgumentValue(9);
		source->value = 4;
		CHECK(original->calculate() == 13);
		clone->getArgument("baseValue")->setArgumentValue(10);
		CHECK(clone->calculate() == 12);

		auto innerSource = std::make_shared<RecoveringArgumentSource>();
		ArgumentExtensionPtr innerExtension = innerSource;
		auto inner = new_Expression("recoveringValue+1", new_Argument("recoveringValue", innerExtension));
		ArgumentExtensionPtr outerExtension = std::make_shared<NestedRecoverySource>(inner);
		auto outer = new_Expression("nestedValue*2", new_Argument("nestedValue", outerExtension));
		innerObserver = inner;
		outerObserver = outer;
		innerSource->failureKind = 1;
		CHECK(Double::isNaN(outer->calculate()));
		innerSource->value = 5;
		CHECK(outer->calculate() == 12);
		innerSource->value = 8;
		CHECK(outer->calculate() == 18);
	}
	CHECK(originalObserver.expired());
	CHECK(cloneObserver.expired());
	CHECK(argumentObserver.expired());
	CHECK(innerObserver.expired());
	CHECK(outerObserver.expired());
	TestCommonTools::consolePrintTestApiEnd(true);
}

TEST_CASE("testApi0374", "[API]") {
	TestCommonTools::testApiSettingsInit();
	TestCommonTools::consolePrintTestApiStart(374, "Gamma recurrence without representable progress");
	using Gamma = double (*)(double, double);
	const Gamma regularized[] = {SpecialFunctions::regularizedGammaLowerP, SpecialFunctions::regularizedGammaUpperQ};
	for (int kind = 0; kind < 2; ++kind) {
		for (double shape : {Double::NEGATIVE_INFINITY, -Double::MAX_VALUE, -0x1.0p54}) {
			CHECK(shape + 1 == shape);
			for (double value : {1.0, 2.0, -1.0, Double::NaN})
				CHECK(Double::isNaN(regularized[kind](shape, value)));
			for (double value : {0.0, -0.0, BinaryRelations::DEFAULT_COMPARISON_EPSILON / 2, -BinaryRelations::DEFAULT_COMPARISON_EPSILON / 2})
				CHECK(regularized[kind](shape, value) == kind);
		}
		CHECK(Double::isNaN(regularized[kind](Double::NaN, 0)));
	}
	CHECK(Double::isNaN(SpecialFunctions::incompleteGammaLower(Double::NEGATIVE_INFINITY, 2)));
	CHECK(Double::isNaN(SpecialFunctions::incompleteGammaUpper(Double::NEGATIVE_INFINITY, 2)));
	for (const char *name : {"GammaL", "GammaU", "GammaRegL", "GammaRegU", "GammaP", "GammaQ"}) {
		const std::string functionName(name);
		const double expected = functionName == "GammaU" || functionName == "GammaRegU" || functionName == "GammaQ"
			? 0.1353352832366127 : 0.8646647167633873;
		for (bool compiled : {false, true}) {
			auto shape = new_Argument("shape", 1.0);
			std::string expressionText = functionName + "(shape,2)";
			auto expression = new_Expression(expressionText, shape);
			REQUIRE(expression->checkSyntax());
			if (compiled) CHECK(Math::abs(expression->calculate() - expected) <= 1e-14);
			for (int reuse = 0; reuse < 2; ++reuse) {
				shape->setArgumentValue(Double::NEGATIVE_INFINITY);
				CHECK(Double::isNaN(expression->calculate()));
				shape->setArgumentValue(1);
				CHECK(Math::abs(expression->calculate() - expected) <= 1e-14);
			}
		}
	}
	TestCommonTools::consolePrintTestApiEnd(true);
}

TEST_CASE("testOwnershipArgumentObservers", "[API][Ownership]") {
	TestCommonTools::testApiSettingsInit();
	std::weak_ptr<Argument> argument;
	std::weak_ptr<Expression> first, second;
	{
		auto x = new_Argument("x", 2.0);
		auto e1 = new_Expression("x+1", x);
		auto e2 = new_Expression("x+2", x);
		argument = x; first = e1; second = e2;
		x.reset();
		REQUIRE_FALSE(argument.expired());
		CHECK(e1->getArgument("x") == e2->getArgument("x"));
		CHECK(e1->calculate() == 3);
		CHECK(e2->calculate() == 4);
		e1.reset();
		CHECK(first.expired());
		e2->getArgument("x")->setArgumentName("y");
		e2->setExpressionString("y+2");
		CHECK(e2->calculate() == 4);
	}
	CHECK(first.expired());
	CHECK(second.expired());
	CHECK(argument.expired());
	{
		auto x = new_Argument("x", 2.0);
		{ auto e = new_Expression("x", x); first = e; }
		CHECK(first.expired());
		x->setArgumentName("y");
		CHECK(x->getArgumentValue() == 2);
	}
}

TEST_CASE("testOwnershipConstantObservers", "[API][Ownership]") {
	TestCommonTools::testApiSettingsInit();
	std::weak_ptr<Constant> constant;
	std::weak_ptr<Expression> expression;
	{
		auto c = new_Constant("cc", 2.0);
		auto e = new_Expression("cc+1", c);
		constant = c; expression = e;
		CHECK(e->calculate() == 3);
		c->setConstantName("dd");
		CHECK_FALSE(e->checkSyntax());
		e->setExpressionString("dd+1");
		CHECK(e->calculate() == 3);
		c.reset();
		REQUIRE_FALSE(constant.expired());
		CHECK(e->calculate() == 3);
	}
	CHECK(constant.expired());
	CHECK(expression.expired());
}

TEST_CASE("testOwnershipDependentArguments", "[API][Ownership]") {
	TestCommonTools::testApiSettingsInit();
	std::weak_ptr<Argument> source, dependent;
	std::weak_ptr<Expression> expression;
	{
		auto x = new_Argument("x", 2.0);
		auto y = new_Argument("y=x^2", x);
		auto e = new_Expression("x+y", x, y);
		source = x; dependent = y; expression = e;
		x.reset(); y.reset();
		CHECK(e->calculate() == 6);
		e->getArgument("x")->setArgumentValue(3);
		CHECK(e->calculate() == 12);
	}
	CHECK(source.expired()); CHECK(dependent.expired()); CHECK(expression.expired());
}

TEST_CASE("testOwnershipCloneDoesNotRetainOriginal", "[API][Ownership]") {
	TestCommonTools::testApiSettingsInit();
	std::weak_ptr<Expression> original, cloned;
	std::weak_ptr<Argument> source, clonedArgument;
	ExpressionPtr clone;
	{
		auto x = new_Argument("x", 2.0);
		auto e = new_Expression("x+1", x);
		CHECK(e->calculate() == 3);
		clone = e->cloneForThreadSafe();
		original = e; source = x; cloned = clone; clonedArgument = clone->getArgument("x");
		CHECK(clone->getArgument("x") != x);
		CHECK(clone->calculate() == 3);
	}
	CHECK(original.expired()); CHECK(source.expired());
	clone->getArgument("x")->setArgumentValue(8);
	CHECK(clone->calculate() == 9);
	clone.reset();
	CHECK(cloned.expired()); CHECK(clonedArgument.expired());
}

TEST_CASE("testOwnershipRemoveReaddAndDeserialize", "[API][Ownership]") {
	TestCommonTools::testApiSettingsInit();
	std::weak_ptr<Argument> removed, retained;
	std::weak_ptr<Expression> restored;
	{
		auto x = new_Argument("x", 2.0);
		auto e = new_Expression("x+1", x);
		removed = x;
		e->removeArguments(x); x.reset();
		CHECK(removed.expired());
		x = new_Argument("x", 4.0); e->addArguments(x);
		CHECK(e->calculate() == 5);
		SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
		auto bytes = SerializationUtils::serializeToBytes(e);
		SerializationUtils::disableBinarySerialization();
		REQUIRE(bytes != nullptr);
		SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
		auto copy = SerializationUtils::deserializeFromBytes<Expression>(bytes);
		SerializationUtils::disableBinarySerialization();
		REQUIRE(copy != nullptr);
		CHECK(copy->calculate() == 5);
		CHECK(copy->getArgument("x") != x);
		restored = copy; retained = copy->getArgument("x");
	}
	CHECK(restored.expired()); CHECK(retained.expired());
}

TEST_CASE("testFunctionNamedListConstructor", "[API]") {
	TestCommonTools::testApiSettingsInit();
	const ListPtr<StringPtr> names = new_List<StringPtr>();
	names->add(S("x")); names->add(S("y"));
	const StringPtr name = S("ff"), body = S("x+y");
	auto f = new_Function(name, body, names);
	REQUIRE(f->checkSyntax());
	CHECK(f->getParametersNumber() == 2);
	CHECK(f->getFunction("ff") == f);
	CHECK(f->calculate(1.0, 2.0) == 3);
	auto clone = f->cloneForThreadSafe();
	CHECK(clone->calculate(2.0, 3.0) == 5);
	const ListPtr<StringPtr> nullNames = nullptr;
	const StringPtr nullString = nullptr;
	CHECK_FALSE(new_Function(name, body, nullNames)->checkSyntax());
	CHECK_FALSE(new_Function(nullString, body, names)->checkSyntax());
	CHECK_FALSE(new_Function(name, nullString, names)->checkSyntax());
	CHECK_FALSE(new_Function(S("1!"), body, names)->checkSyntax());
}

TEST_CASE("testPolishResourceDescriptions", "[API][Localization]") {
	TestCommonTools::testApiSettingsInit();
	const StringResourcesPtr polish = StringResources::languagePolish();
	REQUIRE(polish != nullptr);
	REQUIRE(polish->DESCRIPTION != nullptr);
	CHECK(*polish->DESCRIPTION == UTF("Opis"));
	REQUIRE(polish->DESCRIPTION_SHORT != nullptr);
	CHECK(*polish->DESCRIPTION_SHORT == UTF("opis"));
	REQUIRE(polish->CONSTANT_VALUE_VENUS_RADIUS_MEAN != nullptr);
	CHECK(*polish->CONSTANT_VALUE_VENUS_RADIUS_MEAN == UTF("Średni promień Wenus"));
	REQUIRE(polish->CONSTANT_VALUE_VENUS_MASS != nullptr);
	CHECK(*polish->CONSTANT_VALUE_VENUS_MASS == UTF("Masa Wenus"));
	REQUIRE(polish->FUNCTION_1_ARG_SIN != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_SIN == UTF("Trygonometryczny sinus"));
	REQUIRE(polish->FUNCTION_1_ARG_COS != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_COS == UTF("Trygonometryczny cosinus"));
	REQUIRE(polish->FUNCTION_1_ARG_TAN != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_TAN == UTF("Trygonometryczny tangens"));
	REQUIRE(polish->FUNCTION_1_ARG_CTAN != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_CTAN == UTF("Trygonometryczny cotangens"));
	REQUIRE(polish->FUNCTION_1_ARG_SEC != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_SEC == UTF("Trygonometryczny secans"));
	REQUIRE(polish->FUNCTION_1_ARG_COSEC != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_COSEC == UTF("Trygonometryczny cosecans"));
	REQUIRE(polish->FUNCTION_1_ARG_ASIN != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ASIN == UTF("Odwrotny trygonometryczny sinus"));
	REQUIRE(polish->FUNCTION_1_ARG_ACOS != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ACOS == UTF("Odwrotny trygonometryczny cosinus"));
	REQUIRE(polish->FUNCTION_1_ARG_ATAN != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ATAN == UTF("Odwrotny trygonometryczny tangens"));
	REQUIRE(polish->FUNCTION_1_ARG_ACTAN != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ACTAN == UTF("Odwrotny trygonometryczny cotangens"));
	REQUIRE(polish->FUNCTION_1_ARG_SINH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_SINH == UTF("Hiperboliczny sinus"));
	REQUIRE(polish->FUNCTION_1_ARG_COSH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_COSH == UTF("Hiperboliczny cosinus"));
	REQUIRE(polish->FUNCTION_1_ARG_TANH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_TANH == UTF("Hiperboliczny tangens"));
	REQUIRE(polish->FUNCTION_1_ARG_COTH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_COTH == UTF("Hiperboliczny cotangens"));
	REQUIRE(polish->FUNCTION_1_ARG_SECH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_SECH == UTF("Hiperboliczny secans"));
	REQUIRE(polish->FUNCTION_1_ARG_CSCH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_CSCH == UTF("Hiperboliczny cosecans"));
	REQUIRE(polish->FUNCTION_1_ARG_ARSINH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ARSINH == UTF("Odwrotny hiperboliczny sinus"));
	REQUIRE(polish->FUNCTION_1_ARG_ARCOSH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ARCOSH == UTF("Odwrotny hiperboliczny cosinus"));
	REQUIRE(polish->FUNCTION_1_ARG_ARTANH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ARTANH == UTF("Odwrotny hiperboliczny tangens"));
	REQUIRE(polish->FUNCTION_1_ARG_ARCOTH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ARCOTH == UTF("Odwrotny hiperboliczny cotangens"));
	REQUIRE(polish->FUNCTION_1_ARG_ARSECH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ARSECH == UTF("Odwrotny hiperboliczny secans"));
	REQUIRE(polish->FUNCTION_1_ARG_ARCSCH != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ARCSCH == UTF("Odwrotny hiperboliczny cosecans"));
	REQUIRE(polish->FUNCTION_1_ARG_ARCSEC != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ARCSEC == UTF("Odwrotny trygonometryczny secans"));
	REQUIRE(polish->FUNCTION_1_ARG_ARCCSC != nullptr);
	CHECK(*polish->FUNCTION_1_ARG_ARCCSC == UTF("Odwrotny trygonometryczny cosecans"));
	REQUIRE(polish->PARSER_SYMBOL_LEFT_PARENTHESES != nullptr);
	CHECK(*polish->PARSER_SYMBOL_LEFT_PARENTHESES == UTF("Lewy nawias"));
	REQUIRE(polish->PARSER_SYMBOL_RIGHT_PARENTHESES != nullptr);
	CHECK(*polish->PARSER_SYMBOL_RIGHT_PARENTHESES == UTF("Prawy nawias"));
}

TEST_CASE("testNativeMathConversionPreconditions", "[API][NativePreconditions]") {
    auto check = [](bool value) { CHECK(value); };
    auto expect = [&](const char* operation, const char* type, const std::function<void()>& action) {
        bool caught = false;
        std::string message;
        try { action(); } catch (const std::invalid_argument& error) { caught = true; message = error.what(); }
        CHECK(caught);
        CHECK(message == std::string("Native MathFunctions.") + operation + " requires "
              + (std::string(type) == "int" ? "an " : "a ") + type + "-representable conversion value");
    };
    TestCommonTools::testApiSettingsInit();
    const double nan=Double::NaN,inf=Double::POSITIVE_INFINITY;
    using Unary=std::pair<const char*,std::function<double(double)>>;
    const Unary unary[]={
        {"factorial",[](double x){return MathFunctions::factorial(x);}},
        {"harmonicNumber",[](double x){return MathFunctions::harmonicNumber(x);}},
        {"catalanNumber",[](double x){return MathFunctions::catalanNumber(x);}},
        {"fibonacciNumber",[](double x){return MathFunctions::fibonacciNumber(x);}},
        {"lucasNumber",[](double x){return MathFunctions::lucasNumber(x);}}
    };
    using Binary=std::pair<const char*,std::function<double(double,double)>>;
    const Binary binary[]={
        {"eulerNumber",[](double n,double k){return MathFunctions::eulerNumber(n,k);}},
        {"bernoulliNumber",[](double n,double k){return MathFunctions::bernoulliNumber(n,k);}},
        {"Stirling1Number",[](double n,double k){return MathFunctions::Stirling1Number(n,k);}},
        {"Stirling2Number",[](double n,double k){return MathFunctions::Stirling2Number(n,k);}},
        {"worpitzkyNumber",[](double n,double k){return MathFunctions::worpitzkyNumber(n,k);}}
    };
    for(double bad:{inf,-inf,1e40}) {
        for(const auto& row:unary)expect(row.first,"int",[&]{row.second(bad);});
        for(const auto& row:binary) {
            expect(row.first,"int",[&]{row.second(bad,2.0);});
            expect(row.first,"int",[&]{row.second(2.0,bad);});
        }
        expect("harmonicNumber","int",[&]{MathFunctions::harmonicNumber(2.0,bad);});
        expect("eulerPolynomial","int",[&]{MathFunctions::eulerPolynomial(bad,2.0);});
        expect("binomCoeff","Long",[&]{MathFunctions::binomCoeff(2.0,bad);});
        expect("numberOfPermutations","Long",[&]{MathFunctions::numberOfPermutations(2.0,bad);});
    }
    // The fixed default-epsilon integer branch already makes this safe.
    check(MathFunctions::power(-2.0,1e-20)==1);
    expect("root","Long",[]{MathFunctions::root(1e40,2.0);});
    for(const auto& row:unary)check(Double::isNaN(row.second(nan)));
    for(const auto& row:binary) {
        check(Double::isNaN(row.second(nan,inf)));
        check(Double::isNaN(row.second(inf,nan)));
    }
    check(Double::isNaN(MathFunctions::harmonicNumber(nan,inf)));
    check(Double::isNaN(MathFunctions::harmonicNumber(2.0,nan)));
    check(Double::isNaN(MathFunctions::eulerPolynomial(inf,nan)));
    check(Double::isNaN(MathFunctions::eulerPolynomial(nan,2.0)));
    check(Double::isNaN(MathFunctions::binomCoeff(nan,inf)));
    check(Double::isNaN(MathFunctions::binomCoeff(2.0,nan)));
    check(Double::isNaN(MathFunctions::numberOfPermutations(nan,inf)));
    check(Double::isNaN(MathFunctions::numberOfPermutations(2.0,nan)));
    check(Double::isNaN(MathFunctions::root(inf,2.0)));
    check(Double::isNaN(MathFunctions::root(-inf,2.0)));
    check(Double::isNaN(MathFunctions::root(2.0,nan)));
    check(Double::isNaN(MathFunctions::power(nan,1e-20)));
    check(Double::isNaN(MathFunctions::power(-2.0,nan)));
    check(Double::isInfinite(MathFunctions::power(2.0,inf)));
    check(MathFunctions::power(2.0,-inf)==0);
    // Preserve the currently defined C++ rounding, including its known Java
    // discrepancy. This safety proposal does not silently change that policy.
    check(MathFunctions::factorial(2.5)==6);
    check(Double::isNaN(MathFunctions::factorial(-0.5)));
    check(MathFunctions::fibonacciNumber(5.0)==5);
    check(MathFunctions::root(3.0,-8.0)==-2);
    check(MathFunctions::power(-2.0,2.0)==4);
    check(Double::isNaN(MathFunctions::fibonacciNumber(-2147483648.0)));
    check(Double::isNaN(MathFunctions::fibonacciNumber(-2147483648.25)));
    check(Double::isNaN(MathFunctions::fibonacciNumber(2147483647.25)));
    check(Double::isNaN(MathFunctions::binomCoeff(2.0,-9223372036854775808.0)));
    const double belowUpper=std::nextafter(9223372036854775808.0,0.0);
    mXparser::cancelCurrentCalculation();
    check(Double::isNaN(MathFunctions::binomCoeff(2.0,belowUpper)));
    check(Double::isNaN(MathFunctions::numberOfPermutations(2.0,belowUpper)));
    mXparser::resetCancelCurrentCalculationFlag();
    std::weak_ptr<Expression> expressionObserver;
    std::weak_ptr<Argument> argumentObserver;
    {
        const auto argument=new_Argument("guardedValue",inf);
        const auto expression=new_Expression("Fib(guardedValue)",argument);
        expressionObserver=expression;argumentObserver=argument;
        check(expression->checkSyntax());
        check(Double::isNaN(expression->calculate()));
        check(expression->getErrorMessage()->find(UTF("Native MathFunctions.fibonacciNumber"))!=String::npos);
        argument->setArgumentValue(5);
        check(expression->calculate()==5);
    }
    check(expressionObserver.expired());check(argumentObserver.expired());
}

#include "NumericRuntimeChecks.hpp"
TEST_CASE("testNativeNumericRuntimeConversions", "[API][NativePreconditions]") {
    unsigned predicate=0;
    const auto count=numericRuntimeChecks([&](bool value){INFO("public numeric predicate " << ++predicate);CHECK(value);});
    CHECK(count>150);
}


TEST_CASE("testNativeMathNextUp", "[API][NativeMath]") {
    // Binary64 neighbors observed from the canonical JDK Math.nextUp.
    // NaN payload identity is not part of the contract; only NaN is required.
    struct Vector { std::uint64_t input; std::uint64_t expected; bool nan; };
    const Vector vectors[] = {
        {0x0000000000000000ULL, 0x0000000000000001ULL, false},
        {0x8000000000000000ULL, 0x0000000000000001ULL, false},
        {0x0000000000000001ULL, 0x0000000000000002ULL, false},
        {0x8000000000000001ULL, 0x8000000000000000ULL, false},
        {0x000fffffffffffffULL, 0x0010000000000000ULL, false},
        {0x800fffffffffffffULL, 0x800ffffffffffffeULL, false},
        {0x0010000000000000ULL, 0x0010000000000001ULL, false},
        {0x8010000000000000ULL, 0x800fffffffffffffULL, false},
        {0x3ff0000000000000ULL, 0x3ff0000000000001ULL, false},
        {0xbff0000000000000ULL, 0xbfefffffffffffffULL, false},
        {0x3fe0000000000000ULL, 0x3fe0000000000001ULL, false},
        {0xbfe0000000000000ULL, 0xbfdfffffffffffffULL, false},
        {0x3fffffffffffffffULL, 0x4000000000000000ULL, false},
        {0xbfffffffffffffffULL, 0xbffffffffffffffeULL, false},
        {0x4000000000000000ULL, 0x4000000000000001ULL, false},
        {0xc000000000000000ULL, 0xbfffffffffffffffULL, false},
        {0x7fefffffffffffffULL, 0x7ff0000000000000ULL, false},
        {0xffefffffffffffffULL, 0xffeffffffffffffeULL, false},
        {0x7ff0000000000000ULL, 0x7ff0000000000000ULL, false},
        {0xfff0000000000000ULL, 0xffefffffffffffffULL, false},
        {0x7ff8000000000000ULL, 0x7ff8000000000000ULL, true},
        {0xfff8000000000000ULL, 0xfff8000000000000ULL, true},
        {0x7ff8000000000123ULL, 0x7ff8000000000123ULL, true},
        {0xfff8000000000123ULL, 0xfff8000000000123ULL, true},
    };
    for (const auto& vector : vectors) {
        double input;
        std::memcpy(&input, &vector.input, sizeof(input));
        INFO("nextUp input bits " << std::hex << vector.input);
        const double actual = wrapper::Math::nextUp(input);
        if (vector.nan) CHECK(Double::isNaN(actual));
        else {
            std::uint64_t actualBits;
            std::memcpy(&actualBits, &actual, sizeof(actualBits));
            CHECK(actualBits == vector.expected);
        }
    }
}

TEST_CASE("testApi0375", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(375, "Function setFunction restores recursive self without duplicate registration");
    for (bool variadic : {false, true})
        for (bool suppliedSelf : {false, true})
            for (int overload = 0; overload < 3; ++overload) {
                auto function = new_Function("old(t)=t+1");
                std::weak_ptr<Function> weak = function;
                for (const std::string name : {"f", "g"}) {
                    const std::string definition = variadic
                        ? name + "(...)=if(par(1)>0,par(1)*" + name + "(par(1)-1),1)"
                        : name + "(t)=if(t>0,t*" + name + "(t-1),1)";
                    const StringPtr text = S(definition);
                    const String wide = *text;
                    if (overload == 0) {
                        if (suppliedSelf) function->setFunction<FunctionPtr&>(text, function);
                        else function->setFunction<>(text);
                    } else if (overload == 1) {
                        if (suppliedSelf) function->setFunction<FunctionPtr&>(wide, function);
                        else function->setFunction<>(wide);
                    } else {
                        const auto elements = new_List<PrimitiveElementPtr>();
                        if (suppliedSelf) elements->add(function);
                        function->setFunction(text, elements);
                    }
                    CHECK(function->getFunction(S(name)).get() == function.get());
                    REQUIRE(function->checkSyntax());
                    CHECK(function->calculate(5.0) == 120.0);
                    CHECK(function->calculate(3.0) == 6.0);
                }
                const StringPtr definition = S("h(t)=t+2");
                function->setFunction<>(definition);
                CHECK(function->getFunction(S("h")).get() == function.get());
                CHECK(function->calculate(5.0) == 7.0);
                function.reset();
                CHECK(weak.expired());
            }
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0376", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(376, "Other numeral base conversion from int and double digit parameters");
    for (int base : {2, 3, 8, 10, 16, 36}) {
        const double expected = base * base + 1;
        CHECK(mXparser::convOthBase2Decimal(base, 1, 0, 1) == expected);
        CHECK(mXparser::convOthBase2Decimal(CAST_DOUBLE(base), 1.0, 0.0, 1.0) == expected);
        const auto ints = new_List<int>();
        const auto doubles = new_List<double>();
        for (int digit : {1, 0, 1}) {
            ints->add(digit);
            doubles->add(CAST_DOUBLE(digit));
        }
        CHECK(std::invoke(static_cast<double(*)(int, const ListPtr<int>&)>(&mXparser::convOthBase2Decimal), base, ints) == expected);
        CHECK(std::invoke(static_cast<double(*)(double, const ListPtr<double>&)>(&mXparser::convOthBase2Decimal), CAST_DOUBLE(base), doubles) == expected);
        CHECK(mXparser::convOthBase2Decimal<const ListPtr<double>&>(base, doubles) == expected);
        CHECK(mXparser::convOthBase2Decimal<const ListPtr<int>&>(CAST_DOUBLE(base), ints) == expected);
    }
    CHECK(mXparser::convOthBase2Decimal(16, 15, 10) == 250.0);
    CHECK(mXparser::convOthBase2Decimal(16.0, 15.0, 10.0) == 250.0);
    CHECK(mXparser::convOthBase2Decimal(10, 0, 1, 2, 3) == 123.0);
    CHECK(mXparser::convOthBase2Decimal(10.0, 0.0, 1.0, 2.0, 3.0) == 123.0);
    CHECK(mXparser::convOthBase2Decimal(1, 1, 1, 1) == 3.0);
    CHECK(mXparser::convOthBase2Decimal(1.0, 1.0, 1.0, 1.0) == 3.0);
    CHECK(mXparser::convOthBase2Decimal(1) == 0.0);
    CHECK(mXparser::convOthBase2Decimal(1.0) == 0.0);
    CHECK(mXparser::convOthBase2Decimal(2.9, 1.9, 0.2, 1.8) == 5.0);
    CHECK(Double::isNaN(mXparser::convOthBase2Decimal(2)));
    CHECK(Double::isNaN(mXparser::convOthBase2Decimal(2.0)));
    const ListPtr<int> nullInts = nullptr;
    const ListPtr<double> nullDoubles = nullptr;
    CHECK(Double::isNaN(std::invoke(static_cast<double(*)(int, const ListPtr<int>&)>(&mXparser::convOthBase2Decimal), 2, nullInts)));
    CHECK(Double::isNaN(std::invoke(static_cast<double(*)(double, const ListPtr<double>&)>(&mXparser::convOthBase2Decimal), 2.0, nullDoubles)));
    CHECK(Double::isNaN(mXparser::convOthBase2Decimal(2, 1, 2)));
    CHECK(Double::isNaN(mXparser::convOthBase2Decimal(2.0, 1.0, 2.0)));
    CHECK(Double::isNaN(mXparser::convOthBase2Decimal(1, 1, 0)));
    CHECK(Double::isNaN(mXparser::convOthBase2Decimal(1.0, 1.0, 0.0)));
    CHECK(Double::isNaN(mXparser::convOthBase2Decimal(0, 1)));
    CHECK(Double::isNaN(mXparser::convOthBase2Decimal(0.0, 1.0)));
    CHECK(Double::isNaN(mXparser::convOthBase2Decimal(2.0, Double::NaN)));
    // C++ packs can admit doubles even with the int base overload. Guard the
    // newly reachable undefined casts; Java/C# int arrays cannot represent these.
    for (double digit : {Double::NaN, Double::POSITIVE_INFINITY, Double::NEGATIVE_INFINITY,
                         CAST_DOUBLE(Integer::MAX_VALUE) + 1.0, CAST_DOUBLE(Integer::MIN_VALUE) - 1.0}) {
        CHECK(Double::isNaN(mXparser::convOthBase2Decimal(2, digit)));
    }
    CHECK(mXparser::convOthBase2Decimal(2, 1.9, 0.2, 1.8) == 5.0);
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0377", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(377, "Native C++ string wrappers preserve text, nullable processor state and formatting exceptions");
    auto builder = new_StringBuilder();
    builder->append(UTF("ABβ🧮"));
    CHECK(*builder->toString() == String(UTF("ABβ🧮")));
    builder->clear();
    builder->append(UTF(""));
    CHECK(builder->length() == 0);
    CHECK_THROWS_AS(new_StringBuilder(StringPtr{}), std::invalid_argument);
    CHECK_THROWS_AS(builder->append(static_cast<const Char*>(nullptr)), std::invalid_argument);
    CHECK_THROWS_AS(builder->append(static_cast<const char*>(nullptr)), std::invalid_argument);
    const StringPtr nullText;
    const String wide = UTF("x");
    const std::string narrow = "y";
    VariadicProcessorString wideProcessor;
    wideProcessor.processArgs(nullText, wide);
    REQUIRE(wideProcessor.paramsString != nullptr);
    REQUIRE(wideProcessor.paramsString->size() == 2);
    CHECK(wideProcessor.paramsString->get(0) == nullptr);
    CHECK(*wideProcessor.paramsString->get(1) == wide);
    CHECK(wideProcessor.paramsStringNumberNull == 1);
    CHECK(wideProcessor.paramsStringNumberNotNull == 1);
    VariadicProcessorString narrowProcessor;
    narrowProcessor.processArgs(nullText, narrow);
    REQUIRE(narrowProcessor.paramsString != nullptr);
    CHECK(*narrowProcessor.paramsString->get(1) == String(UTF("y")));
    CHECK(narrowProcessor.paramsStringNumberNotNull == 1);
    VariadicProcessorString nullWideProcessor;
    const String* nullWide = nullptr;
    nullWideProcessor.processArgs(nullWide);
    CHECK(nullWideProcessor.paramsString == nullptr);
    CHECK(nullWideProcessor.paramsStringNumberNull == 1);
    VariadicProcessorString nullNarrowProcessor;
    const std::string* nullNarrow = nullptr;
    nullNarrowProcessor.processArgs(nullNarrow);
    CHECK(nullNarrowProcessor.paramsString == nullptr);
    CHECK(nullNarrowProcessor.paramsStringNumberNull == 1);
    CHECK_THROWS_AS(StringUtils::cleanForHtml(nullText), std::invalid_argument);
    CHECK_THROWS_AS(StringUtils::cleanForMarkdown(nullText), std::invalid_argument);
    CHECK_THROWS_AS(StringUtils::cleanForJson(nullText), std::invalid_argument);
    CHECK(*StringUtils::cleanForHtml(S("<&>")) == String(UTF("&lt;&amp;&gt;")));
    using Append = void(*)(const StringBuilderPtr&, const ListPtr<StringPtr>&);
    const Append appendParts = static_cast<Append>(&StringUtils::stringBuilderPartsAppend);
    const Append appendLines = static_cast<Append>(&StringUtils::stringBuilderLinesAppend);
    const ListPtr<StringPtr> noParts;
    const ListPtr<StringPtr> emptyParts = new_List<StringPtr>();
    const ListPtr<StringPtr> onePart = new_List<StringPtr>();
    onePart->add(S("x"));
    const StringBuilderPtr noBuilder;
    CHECK_THROWS_AS(appendParts(builder, noParts), std::invalid_argument);
    CHECK_THROWS_AS(appendLines(builder, noParts), std::invalid_argument);
    CHECK_NOTHROW(appendParts(noBuilder, emptyParts));
    CHECK_NOTHROW(appendLines(noBuilder, emptyParts));
    CHECK_THROWS_AS(appendParts(noBuilder, onePart), std::invalid_argument);
    CHECK_THROWS_AS(appendLines(noBuilder, onePart), std::invalid_argument);
    using Delimited = void(*)(const StringPtr&, const StringPtr&, const StringPtr&, bool, bool, bool, const StringBuilderPtr&, const ListPtr<StringPtr>&);
    const Delimited appendDelimited = static_cast<Delimited>(&StringUtils::stringBuilderPartsAppendDelimited);
    const StringPtr empty = S(UTF(""));
    CHECK_NOTHROW(appendDelimited(empty, empty, empty, false, false, false, noBuilder, emptyParts));
    CHECK_THROWS_AS(appendDelimited(empty, empty, empty, false, false, false, noBuilder, onePart), std::invalid_argument);
    using Row = void(*)(const StringPtr&, const StringPtr&, const StringPtr&, const StringPtr&, const StringPtr&, bool, bool, bool, const StringBuilderPtr&, const ListPtr<StringPtr>&);
    const Row appendRow = static_cast<Row>(&StringUtils::stringBuilderPartsAppendDelimitedRow);
    CHECK_NOTHROW(appendRow(empty, empty, empty, empty, empty, false, false, false, noBuilder, emptyParts));
    CHECK_THROWS_AS(appendRow(empty, empty, empty, S("["), empty, false, false, false, noBuilder, emptyParts), std::invalid_argument);
    CHECK_THROWS_AS(appendRow(empty, empty, empty, empty, S("]"), false, false, false, noBuilder, emptyParts), std::invalid_argument);
    builder->append(S("seed"));
    CHECK_THROWS_AS(appendRow(empty, empty, empty, S("["), S("]"), false, false, false, builder, noParts), std::invalid_argument);
    CHECK(*builder->toString() == String(UTF("seed[")));
    const ListPtr<StringPtr> mixed = new_List<StringPtr>();
    mixed->add(S("<&>"));
    mixed->add(nullptr);
    builder->clear();
    CHECK_THROWS_AS(appendDelimited(S("<p>"), S("</p>"), S("|"), true, false, false, builder, mixed), std::invalid_argument);
    CHECK(*builder->toString() == String(UTF("<p>&lt;&amp;&gt;</p>|<p>")));
    CHECK_THROWS_AS(StringUtils::stringBuilderPartsAppendMarkdownTableHead(false, builder, nullText), std::invalid_argument);
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0378", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(378, "C++ JSON help rejects reached null labels and preserves empty filtered output");
    const auto resources = StringModel::getStringResources();
    const auto keywords = new_List<KeyWordPtr>();
    keywords->add(new_KeyWord(S("jsonNullLabel"), S("description"), 1, S("jsonNullLabel"), S("1.0"), Function1Arg::TYPE_ID));
    const StringPtr empty = S("");
    const StringPtr noMatch = S("key=___jsonNullLabelNoMatch_378___");
    const StringPtr caption = S("custom caption");
    const StringPtr original = expressionutils::ExpressionUtils::getHelpAsJson(keywords, false, empty, empty);
    CHECK(StringUtils::contains(original, S("jsonNullLabel")));
    const StringPtr filtered = expressionutils::ExpressionUtils::getHelpAsJson(keywords, false, noMatch, empty);
    StringPtr StringResources::* fields[] = {&StringResources::KEYWORD, &StringResources::TYPE,
        &StringResources::SYNTAX, &StringResources::SINCE, &StringResources::DESCRIPTION};
    for (const auto field : fields) {
        struct Restore {
            StringPtr& target;
            StringPtr saved;
            ~Restore() { target = saved; }
        } restore{resources.get()->*field, resources.get()->*field};
        resources.get()->*field = nullptr;
        CHECK_THROWS_AS(expressionutils::ExpressionUtils::getHelpAsJson(keywords, false, empty, empty), std::invalid_argument);
        CHECK(*expressionutils::ExpressionUtils::getHelpAsJson(keywords, false, noMatch, empty) == *filtered);
    }
    CHECK(*expressionutils::ExpressionUtils::getHelpAsJson(keywords, false, empty, empty) == *original);
    const StringPtr captionLabel = resources->CAPTION;
    resources->CAPTION = nullptr;
    CHECK_THROWS_AS(expressionutils::ExpressionUtils::getHelpAsJson(keywords, true, empty, caption), std::invalid_argument);
    CHECK(*expressionutils::ExpressionUtils::getHelpAsJson(keywords, false, empty, caption) == *original);
    resources->CAPTION = captionLabel;
    const StringPtr allHelp = resources->ALL_HELP_CONTENT;
    resources->ALL_HELP_CONTENT = nullptr;
    CHECK_THROWS_AS(expressionutils::ExpressionUtils::getHelpAsJson(keywords, true, empty, empty), std::invalid_argument);
    CHECK_NOTHROW(expressionutils::ExpressionUtils::getHelpAsJson(keywords, true, empty, caption));
    CHECK(*expressionutils::ExpressionUtils::getHelpAsJson(keywords, false, empty, empty) == *original);
    resources->ALL_HELP_CONTENT = allHelp;
    CHECK(*expressionutils::ExpressionUtils::getHelpAsJson(keywords, false, empty, empty) == *original);
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0379", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(379, "C++ recursive argument wide-value definition factory matches StringPtr with empty and nonempty packs");
    const String definition = UTF("wideRecursive(n)=n+1");
    const auto wide = new_RecursiveArgument(definition);
    const auto pointer = new_RecursiveArgument(S(definition));
    CHECK(wide->checkSyntax());
    CHECK(pointer->checkSyntax());
    CHECK(*wide->getArgumentName() == *pointer->getArgumentName());
    CHECK(wide->getArgumentValue(4.0) == 5.0);
    CHECK(wide->getArgumentValue(4.0) == pointer->getArgumentValue(4.0));
    const auto argument = new_Argument("wideDependency", 2.0);
    const String dependentDefinition = UTF("wideDependent(n)=n+wideDependency");
    const auto wideDependent = new_RecursiveArgument(dependentDefinition, argument);
    const auto pointerDependent = new_RecursiveArgument(S(dependentDefinition), argument);
    CHECK(wideDependent->checkSyntax());
    CHECK(pointerDependent->checkSyntax());
    CHECK(wideDependent->getArgumentValue(4.0) == 6.0);
    CHECK(wideDependent->getArgumentValue(4.0) == pointerDependent->getArgumentValue(4.0));
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0380", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(380, "C++ null definition lists raise an exception without dereferencing a null list");
    const auto expression = new_Expression("2+3");
    const ListPtr<PrimitiveElementPtr> nullElements;
    CHECK_THROWS_AS(expression->addDefinitions(nullElements), std::invalid_argument);
    CHECK(expression->calculate() == 5.0);
    const PrimitiveElementPtr nullElement;
    CHECK_NOTHROW(expression->addDefinitions(nullElement));
    CHECK(expression->calculate() == 5.0);
    const auto elements = new_List<PrimitiveElementPtr>();
    const auto dependency = new_Argument("definitionListDependency", 2.0);
    elements->add(dependency);
    elements->add(nullptr);
    const auto dependent = new_Expression("definitionListDependency+1", elements);
    CHECK(dependent->calculate() == 3.0);
    dependency->setArgumentValue(7.0);
    CHECK(dependent->calculate() == 8.0);
    {
        struct Restore {
            ListPtr<PrimitiveElementPtr> saved;
            ~Restore() { VariadicProcessor::paramsPrimitiveElementEmpty = saved; }
        } restore{VariadicProcessor::paramsPrimitiveElementEmpty};
        VariadicProcessor::paramsPrimitiveElementEmpty = nullptr;
        const String definition = UTF("definitionListRecursive(n)=n+1");
        CHECK_THROWS_AS(new_RecursiveArgument(definition), std::invalid_argument);
        CHECK_THROWS_AS(new_RecursiveArgument(S(definition)), std::invalid_argument);
    }
    CHECK(expression->calculate() == 5.0);
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0381", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(381, "C++ character stream buffer cleanup is repeatable");
    auto stream = syntaxchecker::new_CharStream(S("ab"));
    const std::weak_ptr<syntaxchecker::CharStream> observer = stream;
    CHECK(stream->BeginToken() == UTF('a'));
    CHECK_NOTHROW(stream->DeleteBuffers());
    CHECK_NOTHROW(stream->DeleteBuffers());
    CHECK_NOTHROW(stream->ReInit(UTF("xy"), 1, 1));
    CHECK(stream->BeginToken() == UTF('x'));
    CHECK(stream->readChar() == UTF('y'));
    CHECK(stream->endOfInput());
    CHECK_NOTHROW(stream->DeleteBuffers());
    CHECK_NOTHROW(stream.reset());
    CHECK(observer.expired());
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0382", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(382, "C++ syntax checker cleanup is repeatable");
    const auto stream = syntaxchecker::new_CharStream(S("1+2"));
    auto manager = syntaxchecker::new_SyntaxCheckerTokenManager(stream);
    auto parser = syntaxchecker::new_SyntaxChecker(manager);
    const std::weak_ptr<syntaxchecker::SyntaxChecker> observer = parser;
    CHECK(parser->checkSyntax());
    CHECK_NOTHROW(parser->clear());
    CHECK_NOTHROW(parser->clear());
    CHECK_NOTHROW(stream->ReInit(UTF("2+3"), 1, 1));
    CHECK_NOTHROW(manager->ReInit(stream.get()));
    CHECK_NOTHROW(parser->ReInit(manager.get()));
    CHECK(parser->checkSyntax());
    CHECK_NOTHROW(parser->clear());
    CHECK_NOTHROW(parser.reset());
    CHECK(observer.expired());
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0383", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(383, "C++ Unicode syntax diagnostics preserve valid UTF-8");
    for (int code = 0x80; code < 0xff; code++) {
        const String text(1, static_cast<Char>(code));
        const auto escaped = syntaxchecker::addUnicodeEscapes(text);
        CHECK_NOTHROW(UTF8toUTF16(escaped));
        CHECK(escaped.size() == 6);
        for (const unsigned char byte : escaped) CHECK(byte < 0x80);
    }
    CHECK(syntaxchecker::addUnicodeEscapes(UTF("\u00ac")) == "\\u00ac");
    const auto stream = syntaxchecker::new_CharStream(S(UTF("\u00ac")));
    auto manager = syntaxchecker::new_SyntaxCheckerTokenManager(stream);
    const auto parser = syntaxchecker::new_SyntaxChecker(manager);
    CHECK_FALSE(parser->checkSyntax());
    CHECK(parser->errorMessages->size() > 0);
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0384", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(384, "C++ character stream positional adjustment follows Java increment order");
    const String inputs[] = {UTF("abcdefgh"), UTF("a\nbc\nxyz"), UTF("ab\r\ncdef")};
    const int expected[3][8][2] = {
        {{11, 20}, {10, 21}, {10, 22}, {10, 23}, {10, 24}, {10, 25}, {10, 26}, {10, 27}},
        {{13, 20}, {10, 21}, {11, 1}, {11, 2}, {11, 3}, {12, 1}, {12, 2}, {12, 3}},
        {{12, 20}, {10, 21}, {10, 22}, {10, 23}, {11, 1}, {11, 2}, {11, 3}, {11, 4}}
    };
    for (int mode = 0; mode < 3; mode++) {
        syntaxchecker::CharStream stream(inputs[mode], 1, 1, 8);
        CHECK(stream.BeginToken() == inputs[mode][0]);
        for (int index = 1; index < 8; index++) CHECK(stream.readChar() == inputs[mode][index]);
        // Initialize every position cell before adjustment can wrap the ring.
        CHECK_NOTHROW(stream.adjustBeginLineColumn(10, 20));
        stream.backup(8);
        for (int index = 0; index < 8; index++) {
            CHECK(stream.readChar() == inputs[mode][index]);
            CHECK(stream.getEndLine() == expected[mode][index][0]);
            CHECK(stream.getEndColumn() == expected[mode][index][1]);
        }
    }
    TestCommonTools::consolePrintTestApiEnd(true);
}


#include "org/mariuszgromada/math/mxparser/syntaxchecker/ParseException.hpp"

TEST_CASE("testApi0385", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(385, "C++ character stream initializes newly allocated position cells");
    class PositionStream : public syntaxchecker::CharStream {
    public:
        using syntaxchecker::CharStream::CharStream;
        int capacity() const { return bufsize; }
        int position() const { return bufpos; }
        bool zeroPositionsFrom(int first) const {
            for (int i = first; i < bufsize; i++)
                if (bufline[i] != 0 || bufcolumn[i] != 0) return false;
            return true;
        }
    };
    PositionStream partial(String(UTF("abcdefgh")), 1, 1, 8);
    CHECK(partial.zeroPositionsFrom(0));
    CHECK(partial.BeginToken() == UTF('a'));
    CHECK(partial.readChar() == UTF('b'));
    CHECK(partial.readChar() == UTF('c'));
    CHECK_NOTHROW(partial.adjustBeginLineColumn(10, 20));
    CHECK(partial.getBeginLine() == 10);
    CHECK(partial.getBeginColumn() == 20);
    CHECK(partial.getEndLine() == 10);
    CHECK(partial.getEndColumn() == 22);
    partial.ReInit(UTF("xy"), 2, 3, 8);
    CHECK(partial.zeroPositionsFrom(0));
    CHECK(partial.BeginToken() == UTF('x'));
    CHECK(partial.getEndLine() == 2);
    CHECK(partial.getEndColumn() == 3);

    const String input(10000, UTF('x'));
    PositionStream expanded(input, 1, 1, 8);
    CHECK(expanded.BeginToken() == UTF('x'));
    for (int i = 1; i <= 8; i++) CHECK(expanded.readChar() == UTF('x'));
    CHECK(expanded.capacity() == 2056);
    CHECK(expanded.position() == 8);
    CHECK(expanded.getEndColumn() == 9);
    CHECK(expanded.zeroPositionsFrom(9));

    PositionStream wrapped(input, 1, 1, 4096);
    for (int i = 0; i < 3000; i++) CHECK(wrapped.BeginToken() == UTF('x'));
    CHECK(wrapped.BeginToken() == UTF('x'));
    for (int i = 1; i <= 4096; i++) CHECK(wrapped.readChar() == UTF('x'));
    CHECK(wrapped.capacity() == 6144);
    CHECK(wrapped.position() == 4096);
    CHECK(wrapped.getBeginColumn() == 3001);
    CHECK(wrapped.getEndColumn() == 7097);
    CHECK(wrapped.zeroPositionsFrom(4097));
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0386", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(386, "C++ syntax checker reinitialization releases saved lookahead calls");
    const auto stream = syntaxchecker::new_CharStream(S("1+2"));
    auto manager = syntaxchecker::new_SyntaxCheckerTokenManager(stream);
    const auto parser = syntaxchecker::new_SyntaxChecker(manager);
    for (int iteration = 0; iteration < 8; iteration++) {
        stream->ReInit(UTF("1+2"), 1, 1);
        manager->ReInit(stream.get());
        parser->ReInit(manager.get());
        CHECK_NOTHROW(parser->jj_2_1(2));
        for (int repetition = 0; repetition < 3; repetition++) {
            parser->jj_save(0, 3);
            parser->jj_save(153, 3);
            parser->jj_save(154, 3);
        }
        stream->ReInit(UTF("3+4"), 1, 1);
        manager->ReInit(stream.get());
        CHECK_NOTHROW(parser->ReInit(manager.get()));
        CHECK(parser->token->kind == 0);
        CHECK_NOTHROW(parser->jj_rescan_token());
        CHECK(parser->checkSyntax());
    }
    TestCommonTools::consolePrintTestApiEnd(true);
}


TEST_CASE("testApi0387", "[API]") {
    TestCommonTools::testApiSettingsInit();
    TestCommonTools::consolePrintTestApiStart(387, "C++ parse exception constructor safely preserves borrowed native inputs");
    int row[] = {1, 0};
    int *expected[] = {row};
    syntaxchecker::JJString images[] = {UTF("<EOF>"), UTF("token")};
    syntaxchecker::JavaCCToken current(0, UTF("current")), unexpected(1, UTF("unexpected"));
    current.next = &unexpected;
    for (int iteration = 0; iteration < 32; iteration++) {
        const syntaxchecker::ParseException exception(current, expected, images);
        CHECK(exception.currentToken.kind == 0);
        CHECK(exception.currentToken.image == UTF("current"));
        CHECK(exception.currentToken.next == &unexpected);
        CHECK(exception.expectedTokenSequences == expected);
        CHECK(exception.tokenImage == images);
        CHECK(exception.expectedTokenSequences[0][0] == 1);
        CHECK(exception.tokenImage[1] == UTF("token"));
    }
    CHECK(current.next == &unexpected);
    CHECK(unexpected.image == UTF("unexpected"));
    CHECK(row[0] == 1);
    TestCommonTools::consolePrintTestApiEnd(true);
}

#include "org/mariuszgromada/math/mxparser/LaTeXUtils.hpp"
#include <future>

namespace {
using latex_detail::Text; using latex_detail::TextBuilder; using latex_detail::Map; using latex_detail::Set; using latex_detail::Stack; using latex_detail::Pattern;
using IllegalStateException = std::logic_error;
using IllegalArgumentException = std::invalid_argument;
using UnsupportedOperationException = std::logic_error;
const String& textArg(const Text& text) { return text.str(); }
Text latexMessage(const std::exception& error) { return Text(SC(error.what())); }
Text charText(Char c) { return String(1,c); }
Text textFromChars(const std::vector<Char>& chars) { return String(chars.begin(),chars.end()); }
void fillChars(std::vector<Char>& chars, Char c) { std::fill(chars.begin(),chars.end(),c); }
std::string latexContext(const Text& text) {
    std::string context;
    const char* hex = "0123456789abcdef";
    for (Char c : text.str()) {
        if (c >= 32 && c <= 126) context.push_back(static_cast<char>(c));
        else { context += "\\u"; for (int shift = 12; shift >= 0; shift -= 4) context.push_back(hex[(static_cast<unsigned>(c) >> shift) & 15]); }
    }
    return context;
}
template<class E, class A> void latexEquals(const E& expected, const A& actual, Text context = Text(UTF(""))) { INFO(latexContext(context)); CHECK(expected == actual); }
inline void latexEquals(double expected, double actual, double delta, Text context = Text(UTF(""))) { INFO(latexContext(context)); CHECK((expected == actual || std::isnan(expected) && std::isnan(actual) || std::abs(expected - actual) <= delta)); }
void latexTrue(bool value, Text context = Text(UTF(""))) { INFO(latexContext(context)); CHECK(value); }
void latexFalse(bool value, Text context = Text(UTF(""))) { INFO(latexContext(context)); CHECK_FALSE(value); }
template<class E, class F> E latexThrows(F action, Text context = Text(UTF(""))) { INFO(latexContext(context)); try { action(); } catch (const E& error) { return error; } FAIL("Expected exception"); throw std::logic_error("Expected exception"); }
struct LatexRandomRestore { ~LatexRandomRestore() { mXparser::resetCancelCurrentCalculationFlag(); mXparser::setRandomGenerator(new_Random()); } };
    // LaTeX API IDs 0388-0422 are reserved for matching Java/C#/C++ scenarios.

    static Text latexCalculusExpected(int id, int count);
    static ListPtr<KeyWordPtr> latexKeywords() { return mXparser::getKeyWords(); }

    static ExpressionPtr latexExpression(Text source) {
        ExpressionPtr e = new_Expression(textArg(source));
        if (source.equals(Text(UTF("a(b+c)")))) e->addArguments(new_Argument(textArg(Text(UTF("a")))));
        if (source.equals(Text(UTF("[my_unit]")))) e->addConstants(new_Constant(textArg(Text(UTF("[my_unit]"))), 1));
        return e;
    }
    static Text latexExport(Text source) {
        Text text = LaTeX::exportExpression(latexExpression(source));
        return text;
    }
    static Long latexTokenKey(int type, int id) { return ((Long)type * 4294967296LL) | (id & 0xffffffffLL); }
    TEST_CASE("testApi0388", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: public token inventory and equivalent square root rules"));
        TestCommonTools::consolePrintTestApiStart(388, UTF16toUTF8(testDescr.str()));
        ListPtr<KeyWordPtr> keywords = latexKeywords();
        Set<Long> actual;
        for (KeyWordPtr kw : *keywords) actual.add(latexTokenKey(kw->wordTypeId, kw->wordId));
        // The two additional UDF-context keys are not in the public ordinary-expression vocabulary.
        latexEquals(530, keywords->size());
        latexEquals(415, actual.size());
        latexEquals(latexExport(Text(UTF("sqrt(x+1)"))), latexExport(Text(UTF("√(x+1)"))));
        latexEquals(Text(UTF("\\sqrt[{3}]{x}")), latexExport(Text(UTF("root(3,x)"))));
        latexEquals(Text(UTF("\\sqrt[3]{x}")), latexExport(Text(UTF("∛x"))));
        latexEquals(Text(UTF("\\sqrt[{4}]{x}")), latexExport(Text(UTF("root(4,x)"))));
        latexEquals(Text(UTF("\\sqrt[4]{x}")), latexExport(Text(UTF("∜x"))));
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    static Text latexCalculusArguments(int id, int count) {
        if (id == CalculusOperator::INT_ID || id == CalculusOperator::SOLVE_ID) return Text(UTF("f(x),x,a,b"));
        if (id == CalculusOperator::DERN_ID) return count == 3 ? Text(UTF("f(x),n,x")) : Text(UTF("f(x),n,x,eps,m"));
        if (id == CalculusOperator::DER_ID || id == CalculusOperator::DER_LEFT_ID || id == CalculusOperator::DER_RIGHT_ID)
            return count == 2 ? Text(UTF("f(x),x")) : count == 3 ? Text(UTF("f(x),x,p")) : count == 4 ? Text(UTF("f(x),x,eps,m")) : Text(UTF("f(x),x,p,eps,m"));
        if (id == CalculusOperator::FORW_DIFF_ID || id == CalculusOperator::BACKW_DIFF_ID) return count == 2 ? Text(UTF("f(x),x")) : Text(UTF("f(x),x,h"));
        return count == 4 ? Text(UTF("i,a,b,f(i)")) : Text(UTF("i,a,b,f(i),h"));
    }
    static std::vector<int> latexCalculusArities(int id) {
        if (id == CalculusOperator::INT_ID || id == CalculusOperator::SOLVE_ID) return std::vector<int>{4};
        if (id == CalculusOperator::DERN_ID) return std::vector<int>{3, 5};
        if (id == CalculusOperator::DER_ID || id == CalculusOperator::DER_LEFT_ID || id == CalculusOperator::DER_RIGHT_ID) return std::vector<int>{2, 3, 4, 5};
        if (id == CalculusOperator::FORW_DIFF_ID || id == CalculusOperator::BACKW_DIFF_ID) return std::vector<int>{2, 3};
        return std::vector<int>{4, 5};
    }
    static Text latexAliasInput(KeyWordPtr kw) {
        int t = kw->wordTypeId, id = kw->wordId;
        Text w = Text(kw->wordString);
        if (t == ParserSymbol::NUMBER_TYPE_ID) return Text(UTF("2.10"));
        if (t == ParserSymbol::TYPE_ID) return id == ParserSymbol::BLANK_ID ? Text(UTF(" ")) : id == ParserSymbol::COMMA_ID ? Text(UTF("f(a")) + w + Text(UTF("b)")) : Text(UTF("(a)"));
        if (t == Function1Arg::TYPE_ID) return w + Text(UTF("(x)"));
        if (t == Function2Arg::TYPE_ID) return w + Text(UTF("(a,b)"));
        if (t == Function3Arg::TYPE_ID) return w + Text(UTF("(a,b,c)"));
        if (t == FunctionVariadic::TYPE_ID) return w + (id == FunctionVariadic::IFF_ID ? Text(UTF("(a,b,c,x)")) : Text(UTF("(a,b,c)")));
        if (t == CalculusOperator::TYPE_ID) return w + Text(UTF("(")) + latexCalculusArguments(id, latexCalculusArities(id)[0]) + Text(UTF(")"));
        TokenPtr token = new_Token(); token->tokenTypeId = t; token->tokenId = id;
        if (Token::isUnaryLeftOperator(token)) return w + Text(UTF("a"));
        if (Token::isUnaryRightOperator(token)) return Text(UTF("a")) + w;
        if (Token::isBinaryOperator(token)) return Text(UTF("a")) + w + Text(UTF("b"));
        return w;
    }
    TEST_CASE("testApi0389", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: builtin aliases and calculus arity variants"));
        TestCommonTools::consolePrintTestApiStart(389, UTF16toUTF8(testDescr.str()));
        Map<Long, Text> canonical = {};
        const ListPtr<KeyWordPtr> keywords = latexKeywords();
        for (KeyWordPtr kw : *keywords) {
            Long key = latexTokenKey(kw->wordTypeId, kw->wordId);
            Text input = latexAliasInput(kw);
            canonical.putIfAbsent(key, input);
            Text reference = canonical.get(key);
            Text scenario = Text(UTF("Alias ")) + kw->wordTypeId + Text(UTF(":")) + kw->wordId + Text(UTF(" ")) + Text(kw->wordString);
            Text actual = latexExport(input), expected = latexExport(reference);
            latexEquals(expected, actual, scenario);
            latexFalse(actual.contains(Text(UTF("@+"))), scenario);
            latexFalse(actual.contains(Text(UTF("@-"))), scenario);
            if (kw->wordTypeId == CalculusOperator::TYPE_ID) {
                for (int count : latexCalculusArities(kw->wordId)) {
                    Text variant = Text(kw->wordString) + Text(UTF("(")) + latexCalculusArguments(kw->wordId, count) + Text(UTF(")"));
                    latexEquals(latexCalculusExpected(kw->wordId, count), latexExport(variant), Text(UTF("Calculus arity ")) + variant);
                }
            }
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    static Text latexCalculusExpected(int id, int count) {
        if (id == CalculusOperator::INT_ID) return Text(UTF("\\int_a^bf(x)\\,\\mathrm{d}x"));
        if (id == CalculusOperator::SOLVE_ID) return Text(UTF("\\operatorname{root}_{x\\in[a,b]}(f(x)=0)"));
        if (id == CalculusOperator::DERN_ID) return Text(UTF("\\frac{\\mathrm d^{n}}{\\mathrm d x^{n}}[f(x)]"));
        if (id == CalculusOperator::DER_ID || id == CalculusOperator::DER_LEFT_ID || id == CalculusOperator::DER_RIGHT_ID) {
            Text derivative = id == CalculusOperator::DER_ID ? Text(UTF("\\frac{\\mathrm d}{\\mathrm d x}[f(x)]"))
                    : Text(UTF("D_x^")) + (id == CalculusOperator::DER_LEFT_ID ? Text(UTF("-")) : Text(UTF("+"))) + Text(UTF("[f(x)]"));
            return count == 3 || count == 5 ? Text(UTF("\\left.")) + derivative + Text(UTF("\\right\\rvert_{x=p}")) : derivative;
        }
        if (id == CalculusOperator::FORW_DIFF_ID || id == CalculusOperator::BACKW_DIFF_ID)
            return (id == CalculusOperator::FORW_DIFF_ID ? Text(UTF("\\Delta")) : Text(UTF("\\nabla"))) + Text(UTF("_{x,")) + (count == 2 ? Text(UTF("1")) : Text(UTF("h"))) + Text(UTF("}[f(x)]"));
        Text range = count == 4 ? Text(UTF("_{i=a}^{b}")) : Text(UTF("_{\\substack{i=a+k\\cdot h\\\\k\\in\\mathbb Z,\\;0\\le k\\le\\frac{b-a}{h}}}"));
        if (id == CalculusOperator::SUM_ID) return Text(UTF("\\sum")) + range + Text(UTF("f(i)"));
        if (id == CalculusOperator::PROD_ID) return Text(UTF("\\prod")) + range + Text(UTF("f(i)"));
        if (id == CalculusOperator::MIN_ID) return Text(UTF("\\min")) + range + Text(UTF("f(i)"));
        if (id == CalculusOperator::MAX_ID) return Text(UTF("\\max")) + range + Text(UTF("f(i)"));
        Text statistic = id == CalculusOperator::AVG_ID ? Text(UTF("\\operatorname{mean}")) : id == CalculusOperator::VAR_ID ? Text(UTF("s^2")) : Text(UTF("s"));
        return statistic + Text(UTF("\\left((f(i))")) + range + Text(UTF("\\right)"));
    }
    static const std::vector<std::vector<Text>> LATEX_REFERENCE = {
        {Text(UTF("(a+b)/c")), Text(UTF("\\frac{a+b}{c}"))},
        {Text(UTF("a/(b+c)")), Text(UTF("\\frac{a}{b+c}"))},
        {Text(UTF("a*b/c")), Text(UTF("\\frac{a\\cdot b}{c}"))},
        {Text(UTF("a/b*c")), Text(UTF("\\frac{a}{b}\\cdot c"))},
        {Text(UTF("a/(b*c)")), Text(UTF("\\frac{a}{b\\cdot c}"))},
        {Text(UTF("a/b^c")), Text(UTF("\\frac{a}{b^{c}}"))},
        {Text(UTF("a/(b/c)")), Text(UTF("\\frac{a}{\\frac{b}{c}}"))},
        {Text(UTF("(a/b)/c")), Text(UTF("\\frac{\\frac{a}{b}}{c}"))},
        {Text(UTF("a^b^c")), Text(UTF("a^{b^{c}}"))},
        {Text(UTF("(a^b)^c")), Text(UTF("(a^{b})^{c}"))},
        {Text(UTF("-a^2")), Text(UTF("-a^{2}"))},
        {Text(UTF("(-a)^2")), Text(UTF("(-a)^{2}"))},
        {Text(UTF("2x^2")), Text(UTF("2x^{2}"))},
        {Text(UTF("a(b+c)")), Text(UTF("a\\cdot(b+c)"))},
        {Text(UTF("sin(x)")), Text(UTF("\\sin x"))},
        {Text(UTF("(sin(x))^2")), Text(UTF("\\sin^{2}x"))},
        {Text(UTF("(sin(x+2))^2")), Text(UTF("\\sin^{2}(x+2)"))},
        {Text(UTF("sin(x)^n")), Text(UTF("\\sin^{n}x"))},
        {Text(UTF("sin(x^2)")), Text(UTF("\\sin(x^{2})"))},
        {Text(UTF("sin(x^2)^3")), Text(UTF("\\sin^{3}(x^{2})"))},
        {Text(UTF("((sin((x))))^2")), Text(UTF("\\sin^{2}x"))},
        {Text(UTF("sin(cos(x)^2)^3")), Text(UTF("\\sin^{3}(\\cos^{2}x)"))},
        {Text(UTF("sin(2*x)")), Text(UTF("\\sin 2x"))},
        {Text(UTF("sin(2*x)+y")), Text(UTF("\\sin 2x+y"))},
        {Text(UTF("sin(2*x)*y")), Text(UTF("\\sin(2x)\\cdot y"))},
        {Text(UTF("sin(x)/cos(x)^2")), Text(UTF("\\frac{\\sin x}{\\cos^{2}x}"))},
        {Text(UTF("sin(x/y)")), Text(UTF("\\sin\\left(\\frac{x}{y}\\right)"))},
        {Text(UTF("sin(x)*cos(y)")), Text(UTF("\\sin(x)\\cdot\\cos(y)"))},
        {Text(UTF("-sin(x)^2")), Text(UTF("-\\sin^{2}x"))},
        {Text(UTF("(-sin(x))^2")), Text(UTF("(-\\sin x)^{2}"))},
        {Text(UTF("sin(x)^(-1)")), Text(UTF("(\\sin x)^{-1}"))},
        {Text(UTF("sin(x)^(-n)")), Text(UTF("(\\sin x)^{-n}"))},
        {Text(UTF("sin(x)^(n+1)")), Text(UTF("(\\sin x)^{n+1}"))},
        {Text(UTF("sin(x)^2^3")), Text(UTF("(\\sin x)^{2^{3}}"))},
        {Text(UTF("(sin(x)^2)^3")), Text(UTF("(\\sin^{2}x)^{3}"))},
        {Text(UTF("asin(x)")), Text(UTF("\\arcsin x"))},
        {Text(UTF("asin(x)^2")), Text(UTF("(\\arcsin x)^{2}"))},
        {Text(UTF("ctg(x)^2")), Text(UTF("\\cot^{2}x"))},
        {Text(UTF("tgh(x)^3")), Text(UTF("\\tanh^{3}x"))},
        {Text(UTF("cosech(x)^2")), Text(UTF("\\operatorname{csch}^{2}x"))},
        {Text(UTF("sin(x+2)")), Text(UTF("\\sin(x+2)"))},
        {Text(UTF("sin(x)^2+cos(x)^2")), Text(UTF("\\sin^{2}x+\\cos^{2}x"))},
        {Text(UTF("sin(x)*y")), Text(UTF("\\sin(x)\\cdot y"))},
        {Text(UTF("sqrt(x^2+y^2)")), Text(UTF("\\sqrt{x^{2}+y^{2}}"))},
        {Text(UTF("sqrt(x+1)")), Text(UTF("\\sqrt{x+1}"))},
        {Text(UTF("√(x+1)")), Text(UTF("\\sqrt{x+1}"))},
        {Text(UTF("root(3,x+y)")), Text(UTF("\\sqrt[{3}]{x+y}"))},
        {Text(UTF("abs(x-2)")), Text(UTF("\\left\\lvert x-2\\right\\rvert"))},
        {Text(UTF("log(2,x+y)")), Text(UTF("\\log_{2}(x+y)"))},
        {Text(UTF("mod(-5,3)")), Text(UTF("\\operatorname{rem}(-5,3)"))},
        {Text(UTF("C(n,k)")), Text(UTF("\\binom{n}{k}"))},
        {Text(UTF("Bern(2,n)")), Text(UTF("B_2(n)"))},
        {Text(UTF("Stirl1(n,k)")), Text(UTF("\\left[\\genfrac{}{}{0pt}{}{n}{k}\\right]"))},
        {Text(UTF("EulerPol(m,x)")), Text(UTF("E_m(x)"))},
        {Text(UTF("Gamma(0)")), Text(UTF("\\Gamma(0)"))},
        {Text(UTF("logGamma(x)")), Text(UTF("\\ln\\left\\lvert\\Gamma(x)\\right\\rvert"))},
        {Text(UTF("LambW1(z)")), Text(UTF("W_{-1}(z)"))},
        {Text(UTF("GammaRegU(s,x)")), Text(UTF("Q(s,x)"))},
        {Text(UTF("BetaInc(x,a,b)")), Text(UTF("B_x(a,b)"))},
        {Text(UTF("BetaI(x,a,b)")), Text(UTF("I_x(a,b)"))},
        {Text(UTF("sum(i,1,5,i^2)")), Text(UTF("\\sum_{i=1}^{5}i^{2}"))},
        {Text(UTF("prod(i,5,1,f(i),-2)")), Text(UTF("\\prod_{\\substack{i=5-2k\\\\k\\in\\mathbb Z_{\\ge0},\\,i\\ge1}}f(i)"))},
        {Text(UTF("int(sin(x),x,a,b)")), Text(UTF("\\int_a^b\\sin(x)\\,\\mathrm{d}x"))},
        {Text(UTF("der-(f(x),x,p)")), Text(UTF("\\left.D_x^-[f(x)]\\right\\rvert_{x=p}"))},
        {Text(UTF("der(f(x),x,p,eps,m)")), Text(UTF("\\left.\\frac{\\mathrm d}{\\mathrm d x}[f(x)]\\right\\rvert_{x=p}"))},
        {Text(UTF("diff(f(x),x,h)")), Text(UTF("\\Delta_{x,h}[f(x)]"))},
        {Text(UTF("solve(f(x),x,a,b)")), Text(UTF("\\operatorname{root}_{x\\in[a,b]}(f(x)=0)"))},
        {Text(UTF("if(x,1,-1)")), Text(UTF("\\begin{cases}1&\\text{if }x\\ne0\\\\-1&\\text{otherwise}\\end{cases}"))},
        {Text(UTF("iff(x<0,-1,x>0,1)")), Text(UTF("\\begin{cases}-1&\\text{if }x<0\\\\1&\\text{else if }x>0\\\\\\text{undefined}&\\text{otherwise}\\end{cases}"))},
        {Text(UTF("ConFrac(a,b,c)")), Text(UTF("a+\\frac{1}{b+\\frac{1}{c}}"))},
        {Text(UTF("ConPol(a,b,c)")), Text(UTF("K_{3}(a,b,c)"))},
        {Text(UTF("mean(a,b,c)")), Text(UTF("\\frac{a+b+c}{3}"))},
        {Text(UTF("var(a,b,c)")), Text(UTF("s^2(a,b,c)"))},
        {Text(UTF("pNor(x,mu,sigma)")), Text(UTF("f_{\\mathcal N(\\mathit{mu},\\mathit{sigma}^{2})}(x)"))},
        {Text(UTF("qStud(p,v)")), Text(UTF("Q_{t_v}(p)"))},
        {Text(UTF("rList(1,1,2)")), Text(UTF("\\operatorname{draw}(\\mathcal U_{\\mathrm{list}}(1,1,2))"))},
        {Text(UTF("[Int3]")), Text(UTF("\\operatorname{draw}(\\mathcal U_{\\mathbb Z}[-10^{3},10^{3}])"))},
        {Text(UTF("xor(a,b,c)")), Text(UTF("\\operatorname{exactlyOne}(a,b,c)"))},
        {Text(UTF("a @>> b")), Text(UTF("\\operatorname{ashr}(a,b)"))},
        {Text(UTF("CHi(x,a,b)")), Text(UTF("\\mathbf{1}_{[a,b]}(x)"))},
        {Text(UTF("[Mb]")), Text(UTF("\\mathrm{Mibit}"))},
        {Text(UTF("[MB]")), Text(UTF("\\mathrm{MiB}"))},
        {Text(UTF("2*[km/h]")), Text(UTF("2\\,\\mathrm{km}/\\mathrm{h}"))},
        {Text(UTF("my_Function(x; y)")), Text(UTF("\\operatorname{my\\_Function}(x,y)"))}
    };
    TEST_CASE("testApi0390", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: mathematical reference expressions"));
        TestCommonTools::consolePrintTestApiStart(390, UTF16toUTF8(testDescr.str()));
        for (std::vector<Text> c : LATEX_REFERENCE) latexEquals(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0391", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: observable binding of powers, signs and postfixes"));
        TestCommonTools::consolePrintTestApiStart(391, UTF16toUTF8(testDescr.str()));
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("a^b!")), Text(UTF("(a^{b})!"))}, {Text(UTF("a*-b")), Text(UTF("a\\cdot(-b)"))},
            {Text(UTF("a#b*c")), Text(UTF("\\operatorname{rem}(a,b)\\cdot c"))},
            {Text(UTF("a^^b^c")), Text(UTF("(\\mathord{{}^{b}\\!a})^{c}"))},
            {Text(UTF("f(a,g(b,c);sin(a+b))")), Text(UTF("f(a,g(b,c),\\sin(a+b))"))}
        };
        for (std::vector<Text> c : cases) latexEquals(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0392", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: argument separators and token levels"));
        TestCommonTools::consolePrintTestApiStart(392, UTF16toUTF8(testDescr.str()));
        latexEquals(Text(UTF("f(a,g(b,c),a+b)")), latexExport(Text(UTF("f(a;g(b,c),a+b)"))));
        latexEquals(latexExport(Text(UTF("f(a,g(b,c),a+b)"))), latexExport(Text(UTF("f(a;g(b;c);a+b)"))));
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0393", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: structure reconstruction preserves copied tokens"));
        TestCommonTools::consolePrintTestApiStart(393, UTF16toUTF8(testDescr.str()));
        ExpressionPtr expression = new_Expression(textArg(Text(UTF("sin(x)^2+x/y"))));
        ListPtr<TokenPtr> tokens = expression->getCopyOfInitialTokens();
        TextBuilder before = TextBuilder();
        for (TokenPtr t : *tokens) before.append(Text(t->tokenStr)).append(UTF(':')).append(t->tokenTypeId).append(UTF(':'))
                .append(t->tokenId).append(UTF(':')).append(t->tokenLevel).append(UTF(':')).append(t->tokenValue).append(UTF(';'));
        latexEquals(Text(UTF("\\sin^{2}x+\\frac{x}{y}")), expression->getExpressionAsLaTeX());
        TextBuilder after = TextBuilder();
        for (TokenPtr t : *tokens) after.append(Text(t->tokenStr)).append(UTF(':')).append(t->tokenTypeId).append(UTF(':'))
                .append(t->tokenId).append(UTF(':')).append(t->tokenLevel).append(UTF(':')).append(t->tokenValue).append(UTF(';'));
        latexEquals(before.toString(), after.toString());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0394", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: malformed expression structure diagnostics"));
        TestCommonTools::consolePrintTestApiStart(394, UTF16toUTF8(testDescr.str()));
        for (Text s : std::vector<Text>{Text(UTF("a/(b")), Text(UTF("sin(,a)")), Text(UTF("a**b")), Text(UTF("f(a,,b)")), Text(UTF("a,b")), Text(UTF("()"))})
            (void)latexThrows<std::logic_error>([&] { return latexExport(s); }, s);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0395", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: mathematical typography and numeric notation"));
        TestCommonTools::consolePrintTestApiStart(395, UTF16toUTF8(testDescr.str()));
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("")), Text(UTF(""))}, {Text(UTF("   ")), Text(UTF(""))}, {Text(UTF("002.10")), Text(UTF("002.10"))}, {Text(UTF(".25")), Text(UTF("0.25"))},
            {Text(UTF("2.30e-4")), Text(UTF("2.30\\times 10^{-4}"))}, {Text(UTF("14_3")), Text(UTF("\\frac{14}{3}"))},
            {Text(UTF("2_1_3")), Text(UTF("2\\,\\frac{1}{3}"))}, {Text(UTF("b1.")), Text(UTF("(\\varepsilon)_{1}"))},
            {Text(UTF("h.af1")), Text(UTF("(\\mathrm{af1})_{16}"))}, {Text(UTF("B36.z")), Text(UTF("(\\mathrm{z})_{36}"))},
            {Text(UTF("sin(x)!")), Text(UTF("(\\sin x)!"))}, {Text(UTF("sin(x)%")), Text(UTF("(\\sin x)\\%"))},
            {Text(UTF("sin(x)^2*y")), Text(UTF("\\sin^{2}(x)\\cdot y"))}, {Text(UTF("-sin(x)*y")), Text(UTF("-\\sin(x)\\cdot y"))},
            {Text(UTF("sin(-x)")), Text(UTF("\\sin(-x)"))}, {Text(UTF("sin(x)^0")), Text(UTF("(\\sin x)^{0}"))},
            {Text(UTF("sin(x)^2.5")), Text(UTF("(\\sin x)^{2.5}"))}, {Text(UTF("ln(x)^2")), Text(UTF("(\\ln x)^{2}"))},
            {Text(UTF("not(a|b)")), Text(UTF("\\neg (a\\lor b)"))}, {Text(UTF("a<(b<c)")), Text(UTF("a<(b<c)"))},
            {Text(UTF("(a<b)<c")), Text(UTF("(a<b)<c"))}, {Text(UTF("a-(b-c)")), Text(UTF("a-(b-c)"))},
            {Text(UTF("2*3")), Text(UTF("2\\cdot 3"))}, {Text(UTF("ab*cd")), Text(UTF("\\mathit{ab}\\cdot \\mathit{cd}"))},
            {Text(UTF("30*[deg]")), Text(UTF("30^{\\circ}"))}, {Text(UTF("2*[km]")), Text(UTF("2\\,\\mathrm{km}"))},
            {Text(UTF("[km/h]^2")), Text(UTF("(\\mathrm{km}/\\mathrm{h})^{2}"))}, {Text(UTF("[k]^2")), Text(UTF("(10^{3})^{2}"))},
            {Text(UTF("sin([km/h])")), Text(UTF("\\sin(\\mathrm{km}/\\mathrm{h})"))}, {Text(UTF("sin([k])")), Text(UTF("\\sin(10^{3})"))},
            {Text(UTF("logGamma(x+y)")), Text(UTF("\\ln\\left\\lvert\\Gamma(x+y)\\right\\rvert"))},
            {Text(UTF("GammaL(s,x)")), Text(UTF("\\gamma(s,x)"))}, {Text(UTF("GammaU(s,x)")), Text(UTF("\\Gamma(s,x)"))},
            {Text(UTF("GammaP(s,x)")), Text(UTF("P(s,x)"))}, {Text(UTF("diGamma(x)")), Text(UTF("\\psi(x)"))},
            {Text(UTF("rNor(mu,sigma+1)")), Text(UTF("\\operatorname{draw}(\\mathcal N(\\mathit{mu},(\\mathit{sigma}+1)^{2}))"))},
            {Text(UTF("ConFrac(a)")), Text(UTF("a"))}, {Text(UTF("ConFrac(a,b,c,d)")), Text(UTF("a+\\frac{1}{b+\\frac{1}{c+\\frac{1}{d}}}"))},
            {Text(UTF("mean(a,b+c,d)")), Text(UTF("\\frac{a+b+c+d}{3}"))},
            {Text(UTF("sum(i,1,n,x+y)")), Text(UTF("\\sum_{i=1}^{n}(x+y)"))},
            {Text(UTF("sum(i,1,n,f(i))*x")), Text(UTF("(\\sum_{i=1}^{n}f(i))\\cdot x"))},
            {Text(UTF("dern(f(x),n,x)")), Text(UTF("\\frac{\\mathrm d^{n}}{\\mathrm d x^{n}}[f(x)]"))},
            {Text(UTF("der+(f(x),x,p)")), Text(UTF("\\left.D_x^+[f(x)]\\right\\rvert_{x=p}"))},
            {Text(UTF("der(f(x),x,eps,m)")), Text(UTF("\\frac{\\mathrm d}{\\mathrm d x}[f(x)]"))},
            {Text(UTF("difb(f(x),x)")), Text(UTF("\\nabla_{x,1}[f(x)]"))},
            {Text(UTF("x_1+y2")), Text(UTF("\\mathit{x\\_1}+\\mathit{y2}"))},
            {Text(UTF("α+ς+Γ")), Text(UTF("\\alpha+\\varsigma+\\Gamma"))},
            {Text(UTF("[my_unit]")), Text(UTF("[\\mathrm{my\\_unit}]"))},
            {Text(UTF("f(a,b,c,d,x,y,z)")), Text(UTF("f(a,b,c,d,x,y,z)"))}
        };
        for (std::vector<Text> c : cases) {
            try { latexEquals(c[1], latexExport(c[0]), c[0]); } catch (std::logic_error ex) {
                TextBuilder detail = TextBuilder(c[0]);
                const ListPtr<TokenPtr> detailTokens = latexExpression(c[0])->getCopyOfInitialTokens();
                for (TokenPtr t : *detailTokens) detail.append(Text(UTF(" ["))).append(Text(t->tokenStr)).append(Text(UTF(":"))).append(t->tokenTypeId).append(Text(UTF("]")));
                throw latex_detail::logicError(detail.toString());
            }
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0396", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: invalid builtin arities and calculus variables"));
        TestCommonTools::consolePrintTestApiStart(396, UTF16toUTF8(testDescr.str()));
        Set<Long> seen;
        const ListPtr<KeyWordPtr> keywords = latexKeywords();
        for (KeyWordPtr kw : *keywords) {
            if (!seen.add(latexTokenKey(kw->wordTypeId, kw->wordId))) continue;
            if (kw->wordTypeId == Function1Arg::TYPE_ID || kw->wordTypeId == Function2Arg::TYPE_ID
                    || kw->wordTypeId == Function3Arg::TYPE_ID || kw->wordTypeId == FunctionVariadic::TYPE_ID
                    || kw->wordTypeId == CalculusOperator::TYPE_ID) {
                if (kw->wordTypeId == Function1Arg::TYPE_ID && kw->wordId == Function1Arg::PARAM_ID) continue;
                Text source = Text(kw->wordString) + Text(UTF("()"));
                (void)latexThrows<std::logic_error>([&] { return latexExport(source); }, Text(UTF("Invalid arity ")) + source);
            }
        }
        for (Text s : std::vector<Text>{Text(UTF("sin(a,b)")), Text(UTF("log(a)")), Text(UTF("if(a,b)")), Text(UTF("iff(a,b,c)")), Text(UTF("der(a)")), Text(UTF("dern(a,b,c,d)")), Text(UTF("int(a,b,c)")), Text(UTF("sum(i,a,b)")), Text(UTF("sum(2,a,b,f(i))")), Text(UTF("diff(f(x),x+1)"))})
            (void)latexThrows<std::logic_error>([&] { return latexExport(s); }, s);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0397", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: compiled expressions, dependencies and calculation history"));
        TestCommonTools::consolePrintTestApiStart(397, UTF16toUTF8(testDescr.str()));
        ArgumentPtr x = new_Argument(textArg(Text(UTF("x=2"))));
        ArgumentPtr y = new_Argument(textArg(Text(UTF("y=3*x"))), x);
        FunctionPtr f = new_Function(textArg(Text(UTF("f(t)=t^2"))));
        ExpressionPtr e = new_Expression(textArg(Text(UTF("f(y)+sin(x)"))), x, y, f);
        CalcStepsRegisterPtr steps = new_CalcStepsRegister();
        double before = e->calculate(steps);
        Text history = steps->toString();
        Text diagnostic = e->getErrorMessage();
        double time = e->getComputingTime();
        bool syntax = e->getSyntaxStatus();
        Text text = e->getExpressionAsLaTeX();
        for (int i = 0; i < 10; i++) latexEquals(text, e->getExpressionAsLaTeX());
        latexEquals(diagnostic, e->getErrorMessage());
        latexEquals(time, e->getComputingTime());
        latexEquals(syntax, e->getSyntaxStatus());
        latexEquals(history, steps->toString());
        latexEquals(before, e->calculate());
        x->setArgumentValue(3);
        latexEquals(text, e->getExpressionAsLaTeX());
        latexEquals(81 + std::sin(3), e->calculate(), 1e-12);
        e->setExpressionString(Text(UTF("sqrt(x)")));
        latexEquals(Text(UTF("\\sqrt{x}")), e->getExpressionAsLaTeX());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    struct LaTeXFunctionExtension : FunctionExtension {
        int calculations = 0, assignments = 0, metadata = 0;
        bool failMetadata = false;
        int getParametersNumber() override { return 1; }
        void setParameterValue(int index, double value) override { assignments++; }
        StringPtr getParameterName(int index) override {
            metadata++;
            if (failMetadata) throw std::logic_error("test metadata failure");
            return S(UTF("x"));
        }
        double calculate() override { calculations++; return 42; }
        FunctionExtensionPtr clone() override { return std::make_shared<LaTeXFunctionExtension>(); }
    };
    TEST_CASE("testApi0398", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: token metadata callbacks without evaluation"));
        TestCommonTools::consolePrintTestApiStart(398, UTF16toUTF8(testDescr.str()));
        Ptr<LaTeXFunctionExtension> extension = std::make_shared<LaTeXFunctionExtension>();
        const FunctionExtensionPtr callback = extension;
        FunctionPtr f = new_Function(textArg(Text(UTF("custom"))), callback);
        ExpressionPtr e = new_Expression(textArg(Text(UTF("custom(x)"))), f);
        int metadataBefore = extension->metadata;
        latexEquals(Text(UTF("\\operatorname{custom}(x)")), e->getExpressionAsLaTeX());
        latexTrue(extension->metadata > metadataBefore);
        latexEquals(0, extension->calculations);
        latexEquals(0, extension->assignments);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0399", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: random stream and cancellation state"));
        TestCommonTools::consolePrintTestApiStart(399, UTF16toUTF8(testDescr.str()));
        RandomPtr expected = new_Random(12345);
        mXparser::setRandomGenerator(new_Random(12345));
        LatexRandomRestore restore;
        {
            ExpressionPtr e = new_Expression(textArg(Text(UTF("[Uni]+rNor(0,1)"))));
            Text once = e->getExpressionAsLaTeX();
            latexEquals(once, e->getExpressionAsLaTeX());
            latexEquals(expected->nextDouble(), new_Expression(textArg(Text(UTF("[Uni]"))))->calculate());
            mXparser::cancelCurrentCalculation();
            latexEquals(Text(UTF("\\sin x")), latexExport(Text(UTF("sin(x)"))));
            latexTrue(mXparser::isCurrentCalculationCancelled());
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0400", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: deterministic independent parallel exports"));
        TestCommonTools::consolePrintTestApiStart(400, UTF16toUTF8(testDescr.str()));
        std::vector<std::future<Text>> calls;
        for (int i = 0; i < 32; i++) calls.push_back(std::async(std::launch::async, [] { return latexExport(Text(UTF("sin(x)^n+sqrt(y/z)"))); }));
        for (auto& value : calls) latexEquals(Text(UTF("\\sin^{n}x+\\sqrt{\\frac{y}{z}}")), value.get());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0401", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: resource budgets and untrusted identifier safety"));
        TestCommonTools::consolePrintTestApiStart(401, UTF16toUTF8(testDescr.str()));
        TextBuilder deep = TextBuilder();
        for (int i = 0; i < 300; i++) deep.append(UTF('('));
        deep.append(UTF('x')); for (int i = 0; i < 300; i++) deep.append(UTF(')'));
        (void)latexThrows<std::logic_error>([&] { return latexExport(deep.toString()); });
        TextBuilder flat = TextBuilder(Text(UTF("x")));
        for (int i = 0; i < 5999; i++) flat.append(Text(UTF("+x")));
        latexEquals(flat.toString(), latexExport(flat.toString()));
        // A valid flat scope close to the token limit must also remain usable.
        TextBuilder nearLimit = TextBuilder(Text(UTF("x")));
        for (int i = 1; i < 50000; i++) nearLimit.append(Text(UTF("+x")));
        latexEquals(nearLimit.toString(), latexExport(nearLimit.toString()));
        nearLimit.append(Text(UTF("+x")));
        (void)latexThrows<std::logic_error>([&] { return latexExport(nearLimit.toString()); });
        TextBuilder continued = TextBuilder(Text(UTF("ConFrac(x")));
        for (int i = 0; i < 300; i++) continued.append(Text(UTF(",x")));
        continued.append(UTF(')'));
        (void)latexThrows<std::logic_error>([&] { return latexExport(continued.toString()); });
        for (Text malicious : std::vector<Text>{Text(UTF("\\input{secret}")), Text(UTF("a_b}")), Text(UTF("a$")), Text(UTF("a#"))})
            (void)latexThrows<std::logic_error>([&] { return latexExport(malicious); });
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    static ExpressionPtr latexImport(const Text& source,
            const ListPtr<PrimitiveElementPtr>& definitions = new_List<PrimitiveElementPtr>()) {
        INFO(latexContext(source));
        const auto result = LaTeX::importExpression(source.pointer(), definitions);
        REQUIRE(result);
        if (result->getError()) {
            INFO(latexContext(result->getError()->getCode()));
            REQUIRE(result->isSuccess());
        }
        REQUIRE(result->isSuccess());
        REQUIRE_FALSE(result->getError());
        REQUIRE(result->getValue());
        REQUIRE(result->getValue()->checkLexSyntax());
        return result->getValue();
    }

    template<class T>
    static void latexImportError(const LaTeX::ResultPtr<T>& result, const Text& code, int start, int end) {
        REQUIRE(result);
        latexFalse(result->isSuccess());
        latexFalse(result->getValue() != nullptr);
        const auto error = result->getError();
        REQUIRE(error);
        latexEquals(code, error->getCode());
        latexEquals(start, error->getOffset());
        latexEquals(end, error->getEndOffset());
        latexEquals(-1, error->getTokenIndex());
        latexFalse(error->getMessage()->empty());
    }

    template<class T>
    static StringPtr latexImportCode(const LaTeX::ResultPtr<T>& result) {
        REQUIRE(result);
        REQUIRE_FALSE(result->isSuccess());
        REQUIRE(result->getError());
        return result->getError()->getCode();
    }

    static ListPtr<PrimitiveElementPtr> importDefinitions(std::initializer_list<PrimitiveElementPtr> elements) {
        ListPtr<PrimitiveElementPtr> definitions = new_List<PrimitiveElementPtr>();
        for (const auto& element : elements) definitions->add(element);
        return definitions;
    }

    static Text repeatLaTeX(const Text& text, int count) {
        TextBuilder repeated;
        for (int i = 0; i < count; i++) repeated.append(text);
        return repeated.toString();
    }

    template<class T>
    static void checkLaTeXImportFailure(const LaTeX::ResultPtr<T>& result, int length) {
        REQUIRE(result);
        latexFalse(result->getValue() != nullptr);
        const auto error = result->getError();
        REQUIRE(error);
        latexFalse(error->getMessage()->empty());
        latexEquals(-1, error->getTokenIndex());
        latexTrue(error->getOffset() >= 0 && error->getEndOffset() >= error->getOffset() && error->getEndOffset() <= length);
    }

    TEST_CASE("testApi0402", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX export and import: arithmetic binding compared with native evaluator";
        TestCommonTools::consolePrintTestApiStart(402, testDescr);
        ArgumentPtr a = new_Argument(textArg(Text(UTF("a"))), 2), b = new_Argument(textArg(Text(UTF("b"))), 3), c = new_Argument(textArg(Text(UTF("c"))), 2);
        std::vector<Text> operators = {Operator::PLUS_STR, Operator::MINUS_STR, Operator::MULTIPLY_STR,
                Operator::DIVIDE_STR, Operator::DIVIDE_QUOTIENT_STR, Operator::MOD_STR, Operator::POWER_STR};
        for (Text first : operators) for (Text second : operators) {
            for (Text source : std::vector<Text>{Text(UTF("a")) + first + Text(UTF("b")) + second + Text(UTF("c")),
                    Text(UTF("(a")) + first + Text(UTF("b)")) + second + Text(UTF("c")), Text(UTF("a")) + first + Text(UTF("(b")) + second + Text(UTF("c)"))}) {
                ExpressionPtr e = new_Expression(textArg(source), a, b, c);
                latexTrue(e->checkSyntax(), source);
                latexEquals(e->calculate(), latexImport(e->getExpressionAsLaTeX(), importDefinitions({a, b, c}))->calculate(), 1e-10, source);
            }
        }
        for (Text source : std::vector<Text>{Text(UTF("-a^2")), Text(UTF("(-a)^2")), Text(UTF("a*-b")), Text(UTF("a^-b^c")), Text(UTF("a^b!")), Text(UTF("-2^2")), Text(UTF("2^-3!")), Text(UTF("a%*b"))}) {
            ExpressionPtr e = new_Expression(textArg(source), a, b, c);
            latexTrue(e->checkSyntax(), source);
            latexEquals(e->calculate(), latexImport(e->getExpressionAsLaTeX(), importDefinitions({a, b, c}))->calculate(), 1e-10, source);
        }
        Text harmonicSource = Text(UTF("2(1+sin(pi/2)) + sum(i,1,100,1/i)"));
        ExpressionPtr original = new_Expression(textArg(harmonicSource));
        latexTrue(original->checkSyntax(), harmonicSource);
        ExpressionPtr imported = latexImport(LaTeX::exportExpression(original));
        latexTrue(imported->checkSyntax(), harmonicSource);
        double originalValue = original->calculate();
        latexEquals(9.18737751763962, originalValue, 1e-10, harmonicSource);
        latexEquals(originalValue, imported->calculate(), 1e-10, harmonicSource);
        latexEquals(Text(UTF("a/(b/c)")), latexImport(Text(UTF("a/\\frac{b}{c}")))->getExpressionString());
        latexEquals(Text(UTF("(a^b)^c")), latexImport(Text(UTF("(a^b)^c")))->getExpressionString());
        latexEquals(Text(UTF("-(a^2)")), latexImport(Text(UTF("-a^2")))->getExpressionString());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0403", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: renamed builtins and user function overrides"));
        TestCommonTools::consolePrintTestApiStart(403, UTF16toUTF8(testDescr.str()));
        mXparser::modifyBuiltinToken(Function1Arg::SIN_STR, Text(UTF("sine")));
        latexEquals(Text(UTF("\\sin^{2}x")), latexExport(Text(UTF("sine(x)^2"))));
        mXparser::unmodifyBuiltinTokens();
        mXparser::setToOverrideBuiltinTokens();
        FunctionPtr f = new_Function(textArg(Text(UTF("sin(x)=x+1"))));
        latexEquals(Text(UTF("\\operatorname{sin}(x)")), new_Expression(textArg(Text(UTF("sin(x)"))), f)->getExpressionAsLaTeX());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0404", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: minimum variadic arities and mathematical notation"));
        TestCommonTools::consolePrintTestApiStart(404, UTF16toUTF8(testDescr.str()));
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("iff(x,y)")), Text(UTF("\\begin{cases}y&\\text{if }x\\ne0\\\\\\text{undefined}&\\text{otherwise}\\end{cases}"))},
            {Text(UTF("min(x)")), Text(UTF("\\min(x)"))}, {Text(UTF("max(x)")), Text(UTF("\\max(x)"))}, {Text(UTF("ConFrac(x)")), Text(UTF("x"))},
            {Text(UTF("ConPol(x)")), Text(UTF("K_{1}(x)"))}, {Text(UTF("gcd(x)")), Text(UTF("\\gcd(x)"))}, {Text(UTF("lcm(x)")), Text(UTF("\\operatorname{lcm}(x)"))},
            {Text(UTF("add(x)")), Text(UTF("x"))}, {Text(UTF("multi(x)")), Text(UTF("x"))}, {Text(UTF("mean(x)")), Text(UTF("\\frac{x}{1}"))},
            {Text(UTF("var(x)")), Text(UTF("s^2(x)"))}, {Text(UTF("std(x)")), Text(UTF("s(x)"))},
            {Text(UTF("rList(x)")), Text(UTF("\\operatorname{draw}(\\mathcal U_{\\mathrm{list}}(x))"))},
            {Text(UTF("coalesce(x)")), Text(UTF("\\operatorname{first}_{\\ne\\mathrm{NaN}}(x)"))},
            {Text(UTF("or(x)")), Text(UTF("x\\ne0"))}, {Text(UTF("and(x)")), Text(UTF("x\\ne0"))}, {Text(UTF("xor(x)")), Text(UTF("\\operatorname{exactlyOne}(x)"))},
            {Text(UTF("argmin(x)")), Text(UTF("\\operatorname*{arg\\,min}_{\\mathrm{first},\\,1}(x)"))},
            {Text(UTF("argmax(x)")), Text(UTF("\\operatorname*{arg\\,max}_{\\mathrm{first},\\,1}(x)"))},
            {Text(UTF("med(x)")), Text(UTF("\\operatorname{median}(x)"))}, {Text(UTF("mode(x)")), Text(UTF("\\operatorname{mode}(x)"))},
            {Text(UTF("base(x)")), Text(UTF("\\operatorname{value}_x(\\varepsilon)"))}, {Text(UTF("ndist(x)")), Text(UTF("\\operatorname{nDistinct}(x)"))}
        };
        latexEquals(23, cases.size());
        for (std::vector<Text> c : cases) latexEquals(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0405", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: all builtin rules in powers and function arguments"));
        TestCommonTools::consolePrintTestApiStart(405, UTF16toUTF8(testDescr.str()));
        std::vector<Text> contexts = {Text(UTF("X")), Text(UTF("(X)^2")), Text(UTF("(X)*c")), Text(UTF("c-(X)")), Text(UTF("(X)!")), Text(UTF("c/(X)")), Text(UTF("sin(X)")),
                Text(UTF("-(X)")), Text(UTF("sin(X)^2")), Text(UTF("2*(X)")), Text(UTF("rNor(0,X)")), Text(UTF("(X)+c")), Text(UTF("c^(X)"))};
        Set<Long> seen;
        int rows = 0;
        const ListPtr<KeyWordPtr> keywords = latexKeywords();
        for (KeyWordPtr kw : *keywords) {
            seen.add(latexTokenKey(kw->wordTypeId, kw->wordId));
            Text source = kw->wordTypeId == ParserSymbol::TYPE_ID && kw->wordId == ParserSymbol::BLANK_ID ? Text(UTF(" a ")) : latexAliasInput(kw);
            for (Text context : contexts) {
                Text input = context.replace(Text(UTF("X")), source);
                Text actual = latexExport(input);
                latexFalse(actual.contains(Text(UTF("@+"))), input);
                latexFalse(actual.contains(Text(UTF("@-"))), input);
                // Ordinary numbered test output, consumed separately by real-renderer QA.
                // No lifecycle hook, private access, process property or test artifact writer.
                mXparser::consolePrintln(textArg(Text(UTF("LATEX-CONTEXT\t")) + input + Text(UTF("\t=> ")) + actual));
                rows++;
            }
        }
        latexEquals(415, seen.size());
        latexEquals(530 * contexts.size(), rows);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0406", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: review regressions: command boundaries, scopes and compound numbers"));
        TestCommonTools::consolePrintTestApiStart(406, UTF16toUTF8(testDescr.str()));
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("2*x%")), Text(UTF("2\\cdot x\\%"))},
            {Text(UTF("a*b%")), Text(UTF("a\\cdot b\\%"))},
            {Text(UTF("100*r%")), Text(UTF("100\\cdot r\\%"))},
            {Text(UTF("sum(i,1,n,i,2)")), Text(UTF("\\sum_{\\substack{i=1+2k\\\\k\\in\\mathbb Z_{\\ge0},\\,i\\le n}}i"))},
            {Text(UTF("prod(i,10,a,i,-1)")), Text(UTF("\\prod_{\\substack{i=10-k\\\\k\\in\\mathbb Z_{\\ge0},\\,i\\ge a}}i"))},
            {Text(UTF("sum(i,0.5,n,i)")), Text(UTF("\\sum_{\\substack{i=0.5+k\\\\k\\in\\mathbb Z_{\\ge0},\\,i\\le n}}i"))},
            {Text(UTF("ConFrac(a+b)*c")), Text(UTF("(a+b)\\cdot c"))},
            {Text(UTF("c-ConFrac(a+b)")), Text(UTF("c-(a+b)"))},
            {Text(UTF("rNor(0,1e3)")), Text(UTF("\\operatorname{draw}(\\mathcal N(0,(1\\times 10^{3})^{2}))"))},
            {Text(UTF("rNor(0,2_1_3)")), Text(UTF("\\operatorname{draw}(\\mathcal N(0,(2\\,\\frac{1}{3})^{2}))"))},
            {Text(UTF("pNor(x,0,14_3)")), Text(UTF("f_{\\mathcal N(0,(\\frac{14}{3})^{2})}(x)"))},
            {Text(UTF("(a/b)^2")), Text(UTF("(\\frac{a}{b})^{2}"))},
            {Text(UTF("(a/b)!")), Text(UTF("(\\frac{a}{b})!"))},
            {Text(UTF("2e3!")), Text(UTF("(2\\times 10^{3})!"))},
            {Text(UTF("2*[k]")), Text(UTF("2\\cdot 10^{3}"))},
            {Text(UTF("3*[%]")), Text(UTF("3\\cdot 10^{-2}"))}
        };
        for (std::vector<Text> c : cases) latexEquals(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0407", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: review regressions: glyph identity, signs and iterated operator scope"));
        TestCommonTools::consolePrintTestApiStart(407, UTF16toUTF8(testDescr.str()));
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("c*[c]")), Text(UTF("{c}_{\\mathrm{user}}\\cdot c"))},
            {Text(UTF("γ*[gam]")), Text(UTF("{\\gamma}_{\\mathrm{user}}\\cdot\\gamma"))},
            {Text(UTF("φ+[phi]")), Text(UTF("{\\varphi}_{\\mathrm{user}}+\\varphi"))},
            {Text(UTF("Ω*[Om]")), Text(UTF("{\\Omega}_{\\mathrm{user}}\\cdot\\Omega"))},
            {Text(UTF("-(-a)")), Text(UTF("-(-a)"))},
            {Text(UTF("a+(+b)")), Text(UTF("a+(+b)"))},
            {Text(UTF("add(a,-b)")), Text(UTF("a+(-b)"))},
            {Text(UTF("mean(a,-b)")), Text(UTF("\\frac{a+(-b)}{2}"))},
            {Text(UTF("a*(-b)")), Text(UTF("a\\cdot(-b)"))},
            {Text(UTF("sum(i,1,n,i)+1")), Text(UTF("(\\sum_{i=1}^{n}i)+1"))},
            {Text(UTF("1+sum(i,1,n,i)")), Text(UTF("1+(\\sum_{i=1}^{n}i)"))}
        };
        for (std::vector<Text> c : cases) latexEquals(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0408", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: review regressions: predicates and professional self-delimiting notation"));
        TestCommonTools::consolePrintTestApiStart(408, UTF16toUTF8(testDescr.str()));
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("if(and(a,b),1,0)")), Text(UTF("\\begin{cases}1&\\text{if }a\\ne0\\land b\\ne0\\\\0&\\text{otherwise}\\end{cases}"))},
            {Text(UTF("if(or(a,b),1,0)")), Text(UTF("\\begin{cases}1&\\text{if }a\\ne0\\lor b\\ne0\\\\0&\\text{otherwise}\\end{cases}"))},
            {Text(UTF("if(xor(a,b),1,0)")), Text(UTF("\\begin{cases}1&\\text{if }\\operatorname{exactlyOne}(a,b)\\\\0&\\text{otherwise}\\end{cases}"))},
            {Text(UTF("if([true],1,0)")), Text(UTF("\\begin{cases}1&\\text{if }\\mathrm{true}\\\\0&\\text{otherwise}\\end{cases}"))},
            {Text(UTF("a*(b#c)")), Text(UTF("a\\cdot\\operatorname{rem}(b,c)"))},
            {Text(UTF("@~a+b")), Text(UTF("\\operatorname{bitNot}(a)+b"))},
            {Text(UTF("abs(x)^2")), Text(UTF("\\left\\lvert x\\right\\rvert^{2}"))},
            {Text(UTF("-sin(x)*y")), Text(UTF("-\\sin(x)\\cdot y"))},
            {Text(UTF("mean(a,b+c,d)")), Text(UTF("\\frac{a+b+c+d}{3}"))},
            {Text(UTF("base(x)")), Text(UTF("\\operatorname{value}_x(\\varepsilon)"))},
            {Text(UTF("logGamma(x)^2")), Text(UTF("(\\ln\\left\\lvert\\Gamma(x)\\right\\rvert)^{2}"))},
            {Text(UTF("logBeta(a,b)^2")), Text(UTF("(\\ln B(a,b))^{2}"))}
        };
        for (std::vector<Text> c : cases) latexEquals(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0409", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: diagnostics refer to existing offending tokens"));
        TestCommonTools::consolePrintTestApiStart(409, UTF16toUTF8(testDescr.str()));
        std::logic_error missing = latexThrows<std::logic_error>([&] { return latexExport(Text(UTF("a*"))); });
        latexTrue(latexMessage(missing).contains(Text(UTF("token 1"))), latexMessage(missing));
        std::logic_error middle = latexThrows<std::logic_error>([&] { return latexExport(Text(UTF("a+*b"))); });
        latexTrue(latexMessage(middle).contains(Text(UTF("token 1"))) || latexMessage(middle).contains(Text(UTF("token 2"))), latexMessage(middle));
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0410", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: protected root degree with nested radicals and bracketed symbols"));
        TestCommonTools::consolePrintTestApiStart(410, UTF16toUTF8(testDescr.str()));
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("root(root(3,n),x)")), Text(UTF("\\sqrt[{\\sqrt[{3}]{n}}]{x}"))},
            {Text(UTF("root([my_unit],x)")), Text(UTF("\\sqrt[{[\\mathrm{my\\_unit}]}]{x}"))},
            {Text(UTF("root([Int3],x)")), Text(UTF("\\sqrt[{\\operatorname{draw}(\\mathcal U_{\\mathbb Z}[-10^{3},10^{3}])}]{x}"))},
            {Text(UTF("root(3,root(n,x))")), Text(UTF("\\sqrt[{3}]{\\sqrt[{n}]{x}}"))},
            {Text(UTF("root(root(root(2,n),m),x)")), Text(UTF("\\sqrt[{\\sqrt[{\\sqrt[{2}]{n}}]{m}}]{x}"))},
            {Text(UTF("root(n+1,x+y)")), Text(UTF("\\sqrt[{n+1}]{x+y}"))},
            {Text(UTF("root(n/x,y)")), Text(UTF("\\sqrt[{\\frac{n}{x}}]{y}"))},
            {Text(UTF("root(∛n,x)")), Text(UTF("\\sqrt[{\\sqrt[3]{n}}]{x}"))}
        };
        for (std::vector<Text> c : cases) latexEquals(c[1], new_Expression(textArg(c[0]), new_Constant(textArg(Text(UTF("[my_unit]"))), 1))->getExpressionAsLaTeX(), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0411", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        Text testDescr = Text(UTF("LaTeX export: complete scope of iterated minima and maxima"));
        TestCommonTools::consolePrintTestApiStart(411, UTF16toUTF8(testDescr.str()));
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("mini(i,1,n,i)*2")), Text(UTF("(\\min_{i=1}^{n}i)\\cdot 2"))},
            {Text(UTF("2*mini(i,1,n,i)")), Text(UTF("2\\cdot(\\min_{i=1}^{n}i)"))},
            {Text(UTF("mini(i,1,n,i)+1")), Text(UTF("(\\min_{i=1}^{n}i)+1"))},
            {Text(UTF("1+mini(i,1,n,i)")), Text(UTF("1+(\\min_{i=1}^{n}i)"))},
            {Text(UTF("mini(i,1,n,i)-1")), Text(UTF("(\\min_{i=1}^{n}i)-1"))},
            {Text(UTF("1-mini(i,1,n,i)")), Text(UTF("1-(\\min_{i=1}^{n}i)"))},
            {Text(UTF("(mini(i,1,n,i))^2")), Text(UTF("(\\min_{i=1}^{n}i)^{2}"))},
            {Text(UTF("(mini(i,1,n,i))!")), Text(UTF("(\\min_{i=1}^{n}i)!"))},
            {Text(UTF("add(mini(i,1,n,i),1)")), Text(UTF("(\\min_{i=1}^{n}i)+1"))},
            {Text(UTF("mean(mini(i,1,n,i),1)")), Text(UTF("\\frac{(\\min_{i=1}^{n}i)+1}{2}"))},
            {Text(UTF("ConFrac(mini(i,1,n,i))+1")), Text(UTF("(\\min_{i=1}^{n}i)+1"))},
            {Text(UTF("sin(mini(i,1,n,i))")), Text(UTF("\\sin(\\min_{i=1}^{n}i)"))},
            {Text(UTF("maxi(i,1,n,i)*2")), Text(UTF("(\\max_{i=1}^{n}i)\\cdot 2"))},
            {Text(UTF("2*maxi(i,1,n,i)")), Text(UTF("2\\cdot(\\max_{i=1}^{n}i)"))},
            {Text(UTF("maxi(i,1,n,i)+1")), Text(UTF("(\\max_{i=1}^{n}i)+1"))},
            {Text(UTF("1+maxi(i,1,n,i)")), Text(UTF("1+(\\max_{i=1}^{n}i)"))},
            {Text(UTF("maxi(i,1,n,i)-1")), Text(UTF("(\\max_{i=1}^{n}i)-1"))},
            {Text(UTF("1-maxi(i,1,n,i)")), Text(UTF("1-(\\max_{i=1}^{n}i)"))},
            {Text(UTF("(maxi(i,1,n,i))^2")), Text(UTF("(\\max_{i=1}^{n}i)^{2}"))},
            {Text(UTF("(maxi(i,1,n,i))!")), Text(UTF("(\\max_{i=1}^{n}i)!"))},
            {Text(UTF("add(maxi(i,1,n,i),1)")), Text(UTF("(\\max_{i=1}^{n}i)+1"))},
            {Text(UTF("mean(maxi(i,1,n,i),1)")), Text(UTF("\\frac{(\\max_{i=1}^{n}i)+1}{2}"))},
            {Text(UTF("ConFrac(maxi(i,1,n,i))+1")), Text(UTF("(\\max_{i=1}^{n}i)+1"))},
            {Text(UTF("sin(maxi(i,1,n,i))")), Text(UTF("\\sin(\\max_{i=1}^{n}i)"))}
        };
        for (std::vector<Text> c : cases) latexEquals(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }
    TEST_CASE("testApi0412", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: arithmetic structure and grouping";
        TestCommonTools::consolePrintTestApiStart(412, testDescr);
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("\\frac{x+1}{y-2}")), Text(UTF("(x+1)/(y-2)"))},
            {Text(UTF("\\frac{a}{b}\\cdot c")), Text(UTF("a/b*c"))},
            {Text(UTF("a/\\frac{b}{c}")), Text(UTF("a/(b/c)"))},
            {Text(UTF("2(x+1)")), Text(UTF("2*(x+1)"))},
            {Text(UTF("(a+b)c")), Text(UTF("(a+b)*c"))},
            {Text(UTF("\\left\\lfloor\\frac{-a}{b}\\right\\rfloor")), Text(UTF("floor(-a/b)"))},
            {Text(UTF("\\lfloor x+1\\rfloor")), Text(UTF("floor(x+1)"))},
            {Text(UTF("\\operatorname{rem}(a,b)")), Text(Function2Arg::MOD_STR) + Text(UTF("(a,b)"))},
            {Text(UTF("\\operatorname{rem}\\left(a,b\\right)")), Text(Function2Arg::MOD_STR) + Text(UTF("(a,b)"))},
            {Text(UTF("a\\,\\cdot\\!b")), Text(UTF("a*b"))},
            {Text(UTF("\\left(a+b\\right)/c")), Text(UTF("(a+b)/c"))}
        };
        for (std::vector<Text> c : cases) latexEquals(c[1], latexImport(c[0])->getExpressionString(), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0413", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: TeX scripts, signs and juxtaposition";
        TestCommonTools::consolePrintTestApiStart(413, testDescr);
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("x^12")), Text(UTF("x^1*2"))}, {Text(UTF("x^{12}")), Text(UTF("x^12"))},
            {Text(UTF("x^{y^{z}}")), Text(UTF("x^(y^z)"))}, {Text(UTF("(x^y)^z")), Text(UTF("(x^y)^z"))},
            {Text(UTF("-x^2")), Text(UTF("-(x^2)"))}, {Text(UTF("(-x)^2")), Text(UTF("(-x)^2"))},
            {Text(UTF("x!^2")), Text(UTF("(x!)^2"))}, {Text(UTF("x^2!")), Text(UTF("(x^2)!"))}, {Text(UTF("x^{2!}")), Text(UTF("x^(2!)"))},
            {Text(UTF("xy")), Text(UTF("x*y"))}, {Text(UTF("\\mathit{xy}")), Text(UTF("xy"))}, {Text(UTF("1e3")), Text(UTF("1*e*3"))},
            {Text(UTF("1\\times10^{-3}")), Text(UTF("1*10^(-3)"))}, {Text(UTF("+x\\%")), Text(UTF("+x%"))},
            {Text(UTF("-2^2")), Text(UTF("-(2^2)"))}, {Text(UTF("5!=120")), Text(UTF("(5!)=120"))}, {Text(UTF("(2!)\\%")), Text(UTF("(2!)%"))},
            {Text(UTF("(50\\%)!")), Text(UTF("(50%)!"))}, {Text(UTF("\\neg(\\neg p)")), Text(UTF("~(~p)"))}
        };
        for (std::vector<Text> c : cases) latexEquals(c[1], latexImport(c[0])->getExpressionString(), c[0]);
        latexEquals(-4, latexImport(Text(UTF("-2^2")))->calculate());
        latexEquals(1, latexImport(Text(UTF("5!=120")))->calculate());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0414", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: names, numbers and exact error ranges";
        TestCommonTools::consolePrintTestApiStart(414, testDescr);
        latexEquals(Text(UTF("x_1+.250")), latexImport(Text(UTF("  ( \\mathit{x\\_1} + .250 )  ")))->getExpressionString());
        latexEquals(Text(UTF("km")), latexImport(Text(UTF("\\mathrm{km}")))->getExpressionString());
        latexEquals(Text(UTF("α")), latexImport(Text(UTF("α")))->getExpressionString());
        latexEquals(Text(UTF("a_b")), latexImport(Text(UTF("a_b")))->getExpressionString());
        latexEquals(Text(UTF("x_max")), latexImport(Text(UTF("x_{max}")))->getExpressionString());
        latexImportError(LaTeX::importExpression(Text(UTF("\xD835\xDC65"))), Text(UTF("INVALID_SYNTAX")), 0, 2);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0415", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: supported grammar, unsupported macros and located failures";
        TestCommonTools::consolePrintTestApiStart(415, testDescr);
        std::vector<Text> invalid = {Text(UTF("")), Text(UTF("  ")), Text(UTF("a+")), Text(UTF("()")), Text(UTF("\\frac{x}")), Text(UTF("\\frac{}{y}")),
            Text(UTF("x^{2}^{3}")), Text(UTF("x^")), Text(UTF("x^-1")), Text(UTF("a%b")), Text(UTF("\\mathit{}")), Text(UTF("\\left(a)")), Text(UTF("(a\\right)")), Text(UTF("1 2")), Text(UTF("x!!")), Text(UTF("\xD800"))};
        for (Text source : invalid)
            latexEquals(Text(UTF("INVALID_SYNTAX")), latexImportCode(LaTeX::importExpression(source)), source);
        for (Text source : std::vector<Text>{Text(UTF("\\input{secret}")), Text(UTF("\\write18{cmd}")), Text(UTF("\\def\\x{x}")), Text(UTF("\\cdotx")), Text(UTF("\\fracx{x}{y}"))})
            latexEquals(Text(UTF("UNSUPPORTED_NOTATION")), latexImportCode(LaTeX::importExpression(source)), source);
        latexImportError(LaTeX::importExpression(nullptr), Text(UTF("INVALID_ARGUMENT")), -1, -1);
        latexImportError(LaTeX::importExpression(Text(UTF("a+"))), Text(UTF("INVALID_SYNTAX")), 2, 2);
        latexImportError(LaTeX::importExpression(Text(UTF("a+}"))), Text(UTF("INVALID_SYNTAX")), 2, 3);
        latexImportError(LaTeX::importExpression(Text(UTF("\\frac{x}"))), Text(UTF("INVALID_SYNTAX")), 8, 8);
        latexEquals(Text(UTF("AMBIGUOUS_NOTATION")), latexImportCode(LaTeX::importExpression(Text(UTF("f^{2}(x)")))));
        for (Text source : std::vector<Text>{Text(UTF("f(x)")), Text(UTF("2f(x)")), Text(UTF("-f(x)")), Text(UTF("\\sin x")), Text(UTF("\\sqrt{x}")), Text(UTF("$x$")), Text(UTF("$$x$$")), Text(UTF("\\(x\\)")), Text(UTF("\\[x\\]"))})
            latexImport(source);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0416", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: bounded recursive syntax and large flat expressions";
        TestCommonTools::consolePrintTestApiStart(416, testDescr);
        TextBuilder flat = TextBuilder(Text(UTF("x")));
        for (int i = 1; i < 50000; i++) flat.append(Text(UTF("+x")));
        latexEquals(flat.toString(), latexImport(flat.toString())->getExpressionString());
        flat.append(Text(UTF("+x")));
        latexEquals(Text(UTF("RESOURCE_LIMIT")), latexImportCode(LaTeX::importExpression(flat.toString())));
        TextBuilder deep = TextBuilder(Text(UTF("x")));
        for (int i = 0; i < 300; i++) { deep.insert(0, UTF('(')); deep.append(UTF(')')); }
        latexEquals(Text(UTF("RESOURCE_LIMIT")), latexImportCode(LaTeX::importExpression(deep.toString())));
        TextBuilder signs; for (int i = 0; i < 300; i++) signs.append(UTF('-')); signs.append(UTF('x'));
        latexEquals(Text(UTF("RESOURCE_LIMIT")), latexImportCode(LaTeX::importExpression(signs.toString())));
        Text huge = String(1000001, UTF(' '));
        latexImportError(LaTeX::importExpression(huge), Text(UTF("RESOURCE_LIMIT")), 1000000, 1000001);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0417", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: literals, missing names and domain errors";
        TestCommonTools::consolePrintTestApiStart(417, testDescr);
        ExpressionPtr unbound = latexImport(Text(UTF("\\mathit{unboundName}^{99999999999999999999999999999}")));
        latexEquals(Text(UTF("unboundName^99999999999999999999999999999")), unbound->getExpressionString());
        latexFalse(unbound->checkSyntax());
        latexEquals(1, unbound->getMissingUserDefinedArguments()->length);
        latexEquals(Text(UTF("unboundName")), (*unbound->getMissingUserDefinedArguments())(0));
        latexEquals(Text(UTF("0002.300")), latexImport(Text(UTF("0002.300")))->getExpressionString());
        latexTrue(Double::isNaN(latexImport(Text(UTF("\\frac{1}{0}")))->calculate()));
        latexTrue(Double::isNaN(latexImport(Text(UTF("0/0")))->calculate()));
        latexEquals(Text(UTF("x+1")), latexImport(Text(UTF("x+1")))->getExpressionString());
        latexEquals(Text(UTF("y+2")), latexImport(Text(UTF("y+2")))->getExpressionString());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0418", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: independent parallel conversions";
        TestCommonTools::consolePrintTestApiStart(418, testDescr);
        std::vector<std::future<StringPtr>> calls;
        for (int i = 0; i < 32; i++) calls.push_back(std::async(std::launch::async, [] {
            const auto result = LaTeX::importExpression(S(UTF("\\frac{x+1}{y}^{2}")));
            return result->isSuccess() && result->getValue()->checkLexSyntax()
                    ? result->getValue()->getExpressionString() : StringPtr{};
        }));
        for (auto& value : calls) latexEquals(Text(UTF("((x+1)/y)^2")), value.get());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0419", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: mathematical names and font boundaries";
        TestCommonTools::consolePrintTestApiStart(419, testDescr);
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("e")), Text(UTF("e"))}, {Text(UTF("\\mathrm{e}")), Text(UTF("e"))}, {Text(UTF("\\mathit{e}")), Text(UTF("e"))}, {Text(UTF("\\mathrm e")), Text(UTF("e"))}, {Text(UTF("\\mathit e")), Text(UTF("e"))},
            {Text(UTF("\\mathrm{km}")), Text(UTF("km"))}, {Text(UTF("\\mathit{km}")), Text(UTF("km"))}, {Text(UTF("(\\mathrm e)")), Text(UTF("e"))}, {Text(UTF("{\\mathit{e}}")), Text(UTF("e"))},
            {Text(UTF("\\left(\\mathrm{km}\\right)")), Text(UTF("km"))}, {Text(UTF("\\mathrm α")), Text(UTF("α"))}, {Text(UTF("\\mathit{\\_}")), Text(UTF("_"))},
            {Text(UTF("\\mathrm e^{2}")), Text(UTF("e^2"))}, {Text(UTF("ax^2+bx+c")), Text(UTF("a*x^2+b*x+c"))}, {Text(UTF("F_1")), Text(UTF("F_1"))}, {Text(UTF("B(a,b)")), Text(UTF("B(a,b)"))},
            {Text(UTF("\\gamma+\\varphi+\\Omega")), Text(UTF("γ+φ+Ω"))}, {Text(UTF("\\pi(x)")), Text(UTF("pi*x"))}, {Text(UTF("\\operatorname{Pi}(x)")), Text(UTF("Pi(x)"))}
        };
        for (std::vector<Text> c : cases) latexEquals(c[1], latexImport(c[0])->getExpressionString(), c[0]);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0420", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: exhaustive BMP names match parser metadata";
        TestCommonTools::consolePrintTestApiStart(420, testDescr);
        const Pattern reference(ParserSymbol::nameOnlyTokenRegExp);
        int symbols = 0, unicode = 0, numbers = 0;
        for (int code = 0; code <= 0xffff; code++) {
            Text input = charText(static_cast<Char>(code));
            if (reference.matches(input)) {
                latexEquals(input, latexImport(input)->getExpressionString(), Text(UTF("Character ")) + code);
                symbols++; if (code > 127) unicode++;
            } else if (code >= UTF('0') && code <= UTF('9')) {
                latexEquals(input, latexImport(input)->getExpressionString()); numbers++;
            } else latexFalse(LaTeX::importExpression(input)->isSuccess(), Text(UTF("Character ")) + code);
        }
        latexEquals(113, symbols);
        latexEquals(60, unicode);
        latexEquals(10, numbers);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0421", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: whole names, whitespace and registered units";
        TestCommonTools::consolePrintTestApiStart(421, testDescr);
        std::vector<Text> names = {Text(UTF("x")), Text(UTF("speed")), Text(UTF("ABC123")), Text(UTF("x_1")), Text(UTF("_")), Text(UTF("_123")), Text(UTF("α")), Text(UTF("∑")), Text(UTF("ⅇ"))};
        for (Text name : names) {
            latexTrue(name.matches(ParserSymbol::nameOnlyTokenRegExp), name);
            latexEquals(name, latexImport(Text(UTF("\\mathit{")) + name.replace(UTF("_"), UTF("\\_")) + Text(UTF("}")))->getExpressionString());
        }
        latexEquals(Text(UTF("k*m")), latexImport(Text(UTF("\\mathrm km")))->getExpressionString());
        for (Text source : std::vector<Text>{Text(UTF("2\\mathrm{km}")), Text(UTF("2 \\mathrm{km}")), Text(UTF("2\\,\\mathrm{km}"))})
            latexEquals(Text(UTF("2*km")), latexImport(source)->getExpressionString());
        latexEquals(Text(UTF("2*")) + Text(Unit::KILOMETRE_STR), latexImport(Text(UTF("2[\\mathrm{km}]")))->getExpressionString());
        latexEquals(Text(UTF("1/")) + Text(Unit::KILOMETRE_PER_HOUR_STR), latexImport(Text(UTF("1/\\mathrm{km}/\\mathrm{h}")))->getExpressionString());
        latexEquals(Text(Unit::GALLON_STR), latexImport(Text(UTF("\\mathrm{gal}_{\\mathrm{US}}")))->getExpressionString());
        std::vector<Text> invalid = {Text(UTF("\\mathrm")), Text(UTF("\\mathit")), Text(UTF("\\mathrmex")), Text(UTF("\\mathrm 3")), Text(UTF("\\mathit{x٣}")),
            Text(UTF("\\mathit{ł}")), Text(UTF("\\mathrm{中}")), Text(UTF("\\mathit{ℵ}")), Text(UTF("\\mathit{αx}")), Text(UTF("\\mathit{xα}")), Text(UTF("\\mathit{αβ}")),
            Text(UTF("\\mathrm{1x}")), Text(UTF("\\mathit{\\input{x}}")), Text(UTF("\\mathrm\\quad e")), Text(UTF("\\mathrm\\,e")), Text(UTF("\\mathit\\quad\\_"))};
        for (Text input : invalid) latexFalse(LaTeX::importExpression(input)->isSuccess(), input);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0422", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: ASCII whitespace and UTF-16 error offsets";
        TestCommonTools::consolePrintTestApiStart(422, testDescr);
        for (Char c : std::vector<Char>{UTF(' '), UTF('\t'), UTF('\n'), UTF('\r'), UTF('\f'), UTF('\u000b')})
            latexEquals(Text(UTF("x+1")), latexImport(c + Text(UTF("x")) + c + Text(UTF("+")) + c + Text(UTF("1")) + c)->getExpressionString());
        for (Text input : std::vector<Text>{Text(UTF("x\u00a0+1")), Text(UTF("x\u2003+1")), Text(UTF("x\u3000+1")), Text(UTF("x+\xD835\xDC65")), Text(UTF("x+\xDC65")), Text(UTF("x+中"))}) {
            int expectedOffset = input.charAt(1) == UTF('+') ? 2 : 1;
            int width = input.equals(Text(UTF("x+\xD835\xDC65"))) ? 2 : 1;
            latexImportError(LaTeX::importExpression(input), Text(UTF("INVALID_SYNTAX")), expectedOffset, expectedOffset + width);
        }
        latexImportError(LaTeX::importExpression(Text(UTF("\\(x+\xD835\xDC65\\)"))), Text(UTF("INVALID_SYNTAX")), 4, 6);
        latexImportError(LaTeX::importExpression(Text(UTF("$x+$"))), Text(UTF("INVALID_SYNTAX")), 3, 3);
        latexEquals(Text(UTF("x+1")), latexImport(Text(UTF("x\\quad+\\qquad 1")))->getExpressionString());
        for (Text input : std::vector<Text>{Text(UTF("x^\\quad2")), Text(UTF("x^\\,2")), Text(UTF("\\frac\\quad{x}{y}")), Text(UTF("\\frac{x}\\quad{y}")), Text(UTF("\\operatorname\\quad{rem}(x,y)"))})
            latexFalse(LaTeX::importExpression(input)->isSuccess(), input);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

}

#include <atomic>
#include <condition_variable>
#include <future>
#include <set>
#include "org/mariuszgromada/math/mxparser/wrapper/Random.hpp"

namespace org::mariuszgromada::math::mxparser {
    // Same test-only friend convention as the existing ownership scenarios.
    struct CancellationTestAccess {
        static bool hasCompiledPlan(const ExpressionPtr &e) { return e->isFullyCompiled; }
        static int frame(const ExpressionPtr &e) { return e->activeCancelId; }
        static void frame(const ExpressionPtr &e, int id) { e->activeCancelId = id; }
        static ExpressionPtr shallow(const ExpressionPtr &e) { return e->clone(); }
        static bool syntax(const ExpressionPtr &e, int id) { return e->checkSyntaxWithCancel(S(UTF("")), false, id); }
        static_assert(std::is_same<decltype(mXparser::cancelCurrentCalculationFlag), std::atomic<bool>>::value, "atomic global signal");
    };
}

namespace {
    struct CancelDomain {
        const int id = mXparser::acquireCancellationTokenId();
        ~CancelDomain() { mXparser::releaseCancellationTokenId(id); }
        CancelDomain() = default;
        CancelDomain(const CancelDomain &) = delete;
        CancelDomain &operator=(const CancelDomain &) = delete;
    };
    struct CancelFinally {
        std::function<void()> action;
        ~CancelFinally() { action(); }
    };
    struct CancelLatch {
        std::mutex mutex;
        std::condition_variable changed;
        int count;
        explicit CancelLatch(int count = 1) : count(count) {}
        void countDown() { std::lock_guard<std::mutex> lock(mutex); if (count > 0) --count; changed.notify_all(); }
        bool await() { std::unique_lock<std::mutex> lock(mutex); return changed.wait_for(lock, std::chrono::seconds(15), [&] { return count == 0; }); }
        int getCount() { std::lock_guard<std::mutex> lock(mutex); return count; }
    };
    struct CancelCounter {
        std::atomic<int> value{0};
        int get() const { return value.load(); }
        int incrementAndGet() { return ++value; }
    };
    struct CancelArmed {
        std::atomic<bool> value{false};
        void set(bool set) { value.store(set); }
        bool get() const { return value.load(); }
        bool compareAndSet(bool expected, bool desired) { return value.compare_exchange_strong(expected, desired); }
    };
    struct CancelGateState {
        CancelLatch entered, proceed;
        CancelArmed armed;
        CancelCounter calls;
        std::function<void()> action;
        int skipCalls = 0;
        void visit() {
            calls.incrementAndGet();
            if (armed.get() && skipCalls > 0) { skipCalls--; return; }
            if (!armed.compareAndSet(true, false)) return;
            entered.countDown();
            if (action) { action(); return; }
            if (!proceed.await()) throw std::runtime_error("Cancellation callback release timed out");
        }
    };
    struct CancelGate : FunctionExtension {
        Ptr<CancelGateState> state;
        double value = 0;
        explicit CancelGate(const Ptr<CancelGateState> &state) : state(state) {}
        int getParametersNumber() override { return 1; }
        StringPtr getParameterName(int) override { return S(UTF("x")); }
        void setParameterValue(int, double parameter) override { value = parameter; }
        double calculate() override { state->visit(); return value; }
        FunctionExtensionPtr clone() override { return std::make_shared<CancelGate>(state); }
    };
    struct CancelRandom : Random {
        int id;
        CancelCounter &calls;
        CancelRandom(int id, CancelCounter &calls) : id(id), calls(calls) {}
        double nextDouble() override { if (calls.incrementAndGet() == 2) mXparser::cancelCalculation(id); return 0; }
    };
    FunctionExtensionPtr cancelExtension(const Ptr<CancelGateState> &state) { return std::make_shared<CancelGate>(state); }
    FunctionPtr cancelFunction(const char *name, const Ptr<CancelGateState> &state) {
        const FunctionExtensionPtr callback = cancelExtension(state);
        return new_Function(name, callback);
    }
    template<typename T> ArrayPtr<T> cancelArray(std::initializer_list<T> values) {
        auto result = new_Array<T>(static_cast<int>(values.size()));
        int index = 0; for (const auto &value : values) (*result)(index++) = value;
        return result;
    }
    template<typename T> ListPtr<T> cancelList(std::initializer_list<T> values) {
        auto result = new_List<T>(); for (const auto &value : values) result->add(value); return result;
    }
    void cancelTrue(bool value) { REQUIRE(value); }
    template<typename Message> void cancelTrue(bool value, const Message &) { REQUIRE(value); }
    void cancelFalse(bool value) { REQUIRE_FALSE(value); }
    template<typename T> void cancelNull(const T &value) { REQUIRE(value == nullptr); }
    template<typename T> void cancelNotNull(const T &value) { REQUIRE(value != nullptr); }
    template<typename A, typename B> void cancelEquals(const A &a, const B &b) { REQUIRE(a == b); }
    void cancelEquals(const StringPtr &a, const StringPtr &b) { REQUIRE(a != nullptr); REQUIRE(b != nullptr); REQUIRE(*a == *b); }
    void cancelEquals(double a, double b, double tolerance) { REQUIRE(std::fabs(a - b) <= tolerance); }
    template<typename A, typename B> void cancelEquals(const A &a, const B &b, const char *) { REQUIRE(a == b); }
    template<typename A, typename B> void cancelArrayEquals(const ArrayPtr<A> &a, const ArrayPtr<B> &b) {
        REQUIRE(a != nullptr); REQUIRE(b != nullptr); REQUIRE(a->length == b->length);
        for (int i = 0; i < a->length; ++i) REQUIRE((*a)(i) == (*b)(i));
    }
    template<typename A, typename B> void cancelArrayEquals(const std::vector<A> &a, const std::vector<B> &b) { REQUIRE(a == b); }
    template<typename Error, typename F> void cancelThrows(F call) { REQUIRE_THROWS_AS(call(), Error); }
    void cancelNaN(double value) { REQUIRE(Double::isNaN(value)); }
    int cancelFrame(const ExpressionPtr &e) { return CancellationTestAccess::frame(e); }
    void cancelAwait(CancelLatch &latch) { if (!latch.await()) throw std::runtime_error("Worker never reached callback"); }
    template<typename T> T cancelResult(std::future<T> &future) {
        if (future.wait_for(std::chrono::seconds(15)) != std::future_status::ready) throw std::runtime_error("Worker did not finish");
        return future.get();
    }
    double cancelDuring(std::function<double()> calculation, const Ptr<CancelGateState> &state, int id) {
        state->armed.set(true);
        auto result = std::async(std::launch::async, calculation);
        CancelFinally cleanup{[&] { state->proceed.countDown(); if (result.valid()) cancelResult(result); }};
        cancelAwait(state->entered);
        mXparser::cancelCalculation(id);
        state->proceed.countDown();
        return cancelResult(result);
    }
    std::vector<double> cancelPair(int first, int second, bool global) {
        auto a = std::make_shared<CancelGateState>(), b = std::make_shared<CancelGateState>();
        auto ea = new_Expression("sum(i,1,100,gate(i))", cancelFunction("gate", a));
        auto eb = new_Expression("sum(i,1,100,gate(i))", cancelFunction("gate", b));
        a->armed.set(true); b->armed.set(true);
        auto fa = std::async(std::launch::async, [&] { return first < 0 ? ea->calculate() : ea->calculateWithCancel(first); });
        auto fb = std::async(std::launch::async, [&] { return second < 0 ? eb->calculate() : eb->calculateWithCancel(second); });
        CancelFinally cleanup{[&] { a->proceed.countDown(); b->proceed.countDown(); if (fa.valid()) cancelResult(fa); if (fb.valid()) cancelResult(fb); if (global) mXparser::resetCancelCurrentCalculationFlag(); }};
        cancelAwait(a->entered); cancelAwait(b->entered);
        if (global) mXparser::cancelCurrentCalculation(); else mXparser::cancelCalculation(first < 0 ? second : first);
        a->proceed.countDown(); b->proceed.countDown();
        return {cancelResult(fa), cancelResult(fb)};
    }
}

    TEST_CASE("testApi0423", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: legacy signatures, null, varargs and ID0";
        TestCommonTools::consolePrintTestApiStart(423, testDescr);
        ExpressionPtr e= new_Expression("2+2");
        CalcStepsRegisterPtr csr= new_CalcStepsRegister();
        cancelEquals(4, e->calculate());
        cancelEquals(4,e->calculate(0));cancelEquals(4,e->calculate(NULL));cancelEquals(4,e->calculate(nullptr));
        cancelEquals(4, e->calculate(CalcStepsRegister::Null));
        cancelEquals(4, e->calculate(csr));
        cancelFalse(csr->calcStepRecords->isEmpty());
        cancelEquals(4, e->calculateWithCancel(0));
        cancelEquals(4, e->calculateWithCancel(csr, 0));
        ArgumentPtr a= new_Argument("a=2+2");
        cancelEquals(a->getArgumentValue(), a->getArgumentValueWithCancel(CalcStepsRegister::Null, 0));
        FunctionPtr f= new_Function("f(x)=x*x");
        cancelEquals(4, f->calculate(2));
        cancelEquals(4, f->calculateWithCancel(cancelList<double>({2}), 0));
        cancelEquals(4, f->calculateWithCancel(cancelList<ArgumentPtr>({new_Argument("x",2)}), 0));
        cancelNaN(f->calculate(CONST_LIST_DOUBLE(ListPtr<double>{})));
        cancelNaN(f->calculateWithCancel(ListPtr<double>{}, 0));
        std::function<double()> oldReference = [&] { return e->calculate(); };
        cancelEquals(4, oldReference());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0424", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: all 143 public calculation entries validate ID before work";
        TestCommonTools::consolePrintTestApiStart(424, testDescr);
        {
        auto expression = new_Expression("2+2"); auto dependent = new_Argument("a",4);
        auto function = new_Function("f(x)=x*x"); auto recursive = new_RecursiveArgument("r(n)=n");
        std::vector<std::function<void(int)>> canonicalEntries = {
            [&](int invalid) { const CalcStepsRegisterPtr p0{}; (void)dependent->getArgumentValueWithCancel(p0, invalid); },
            [&](int invalid) { const CalcStepsRegisterPtr p0{}; (void)expression->calculateWithCancel(p0, invalid); },
            [&](int invalid) { const CalcStepsRegisterPtr p0{}; (void)function->calculateWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)function->calculateWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<ArgumentPtr> p0{}; (void)function->calculateWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)BooleanAlgebra::andVariadicWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)BooleanAlgebra::orVariadicWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)BooleanAlgebra::xorVariadicWithCancel(p0, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; int p5{}; (void)Calculus::integralTrapezoidWithCancel(p0, p1, p2, p3, p4, p5, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; int p3{}; double p4{}; int p5{}; (void)Calculus::derivativeWithCancel(p0, p1, p2, p3, p4, p5, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; double p1{}; const ArgumentPtr p2{}; double p3{}; int p4{}; double p5{}; int p6{}; (void)Calculus::derivativeNthWithCancel(p0, p1, p2, p3, p4, p5, p6, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; double p1{}; const ArgumentPtr p2{}; (void)Calculus::forwardDifferenceWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; double p1{}; const ArgumentPtr p2{}; (void)Calculus::backwardDifferenceWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; double p5{}; (void)Calculus::solveBrentWithCancel(p0, p1, p2, p3, p4, p5, invalid); },
            [&](int invalid) { int p0{}; (void)MathFunctions::bellNumberWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)MathFunctions::bellNumberWithCancel(p0, invalid); },
            [&](int invalid) { int p0{}; int p1{}; (void)MathFunctions::eulerNumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::eulerNumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; (void)MathFunctions::factorialWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)MathFunctions::factorialWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::factorialFallingWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::factorialRisingWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; Long p1{}; (void)MathFunctions::binomCoeffWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::binomCoeffWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; Long p1{}; (void)MathFunctions::numberOfPermutationsWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::numberOfPermutationsWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; int p1{}; (void)MathFunctions::bernoulliNumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::bernoulliNumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; int p1{}; (void)MathFunctions::Stirling1NumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::Stirling1NumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; int p1{}; (void)MathFunctions::Stirling2NumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::Stirling2NumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; int p1{}; (void)MathFunctions::worpitzkyNumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::worpitzkyNumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; (void)MathFunctions::ordinaryHarmonicNumberWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)MathFunctions::ordinaryHarmonicNumberWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; int p1{}; (void)MathFunctions::generalizedHarmonicNumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::generalizedHarmonicNumberWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; (void)MathFunctions::fibonacciNumberWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)MathFunctions::catalanNumberWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)MathFunctions::fibonacciNumberWithCancel(p0, invalid); },
            [&](int invalid) { int p0{}; (void)MathFunctions::lucasNumberWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)MathFunctions::lucasNumberWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)MathFunctions::continuedFractionWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)MathFunctions::continuedPolynomialWithCancel(p0, invalid); },
            [&](int invalid) { int p0{}; double p1{}; (void)MathFunctions::eulerPolynomialWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::eulerPolynomialWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)MathFunctions::tetrationWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; int p1{}; (void)MathFunctions::roundWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; int p1{}; (void)MathFunctions::roundHalfUpWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; int p1{}; (void)MathFunctions::roundDownWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; (void)MathFunctions::lengthRoundWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)MathFunctions::coalesceWithCancel(p0, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; (void)MathFunctions::getFunctionValueWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)MathFunctions::getFunctionValuesWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::minWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::argminWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::maxWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::argmaxWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::sortAscWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; bool p1{}; (void)NumberTheory::getDistValuesWithCancel(p0, p1, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::numberOfDistValuesWithCancel(p0, invalid); },
            [&](int invalid) { Long p0{}; Long p1{}; (void)NumberTheory::gcdWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)NumberTheory::gcdWithCancel(p0, p1, invalid); },
            [&](int invalid) { const ArrayPtr<Long> p0{}; (void)NumberTheory::gcdWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::gcdWithCancel(p0, invalid); },
            [&](int invalid) { Long p0{}; Long p1{}; (void)NumberTheory::lcmWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)NumberTheory::lcmWithCancel(p0, p1, invalid); },
            [&](int invalid) { const ArrayPtr<Long> p0{}; (void)NumberTheory::lcmWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::lcmWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::sumWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::prodWithCancel(p0, invalid); },
            [&](int invalid) { Long p0{}; (void)NumberTheory::primeTestWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)NumberTheory::primeTestWithCancel(p0, invalid); },
            [&](int invalid) { Long p0{}; (void)NumberTheory::primeCountWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)NumberTheory::primeCountWithCancel(p0, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)NumberTheory::sigmaSummationWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)NumberTheory::piProductWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)NumberTheory::minWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)NumberTheory::maxWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { const StringPtr p0{}; int p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; const ArrayPtr<int> p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; const ArrayPtr<double> p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { const ArrayPtr<int> p0{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; int p1{}; (void)NumberTheory::formatNumberInBaseWithCancel(p0, p1, invalid); },
            [&](int invalid) { Long p0{}; Long p1{}; (void)NumberTheory::numberOfDigitsWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)NumberTheory::numberOfDigitsWithCancel(p0, p1, invalid); },
            [&](int invalid) { Long p0{}; int p1{}; int p2{}; (void)NumberTheory::digitAtPositionWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { double p0{}; double p1{}; double p2{}; (void)NumberTheory::digitAtPositionWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)NumberTheory::decimalDigitAtPositionWithCancel(p0, p1, invalid); },
            [&](int invalid) { Long p0{}; (void)NumberTheory::primeFactorsWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)NumberTheory::primeFactorsWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)NumberTheory::numberOfPrimeFactorsWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)NumberTheory::primeFactorValueWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)NumberTheory::primeFactorExponentWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; (void)NumberTheory::toFractionWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; double p1{}; const RandomPtr p2{}; (void)ProbabilityDistributions::rndNormalWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)ProbabilityDistributions::pdfStudentTWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)ProbabilityDistributions::cdfStudentTWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)ProbabilityDistributions::qntStudentTWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; (void)ProbabilityDistributions::rndStudentTWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)ProbabilityDistributions::pdfChiSquaredWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)ProbabilityDistributions::cdfChiSquaredWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)ProbabilityDistributions::qntChiSquaredWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; (void)ProbabilityDistributions::rndChiSquaredWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; double p1{}; double p2{}; (void)ProbabilityDistributions::pdfSnedecordFWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { double p0{}; double p1{}; double p2{}; (void)ProbabilityDistributions::cdfSnedecordFWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { double p0{}; double p1{}; double p2{}; (void)ProbabilityDistributions::qntSnedecordFWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)ProbabilityDistributions::rndSnedecordFWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; (void)ProbabilityDistributions::getRandomVariableValueWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)SpecialFunctions::exponentialIntegralEiWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)SpecialFunctions::logarithmicIntegralLiWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)SpecialFunctions::offsetLogarithmicIntegralLiWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)SpecialFunctions::gammaWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)SpecialFunctions::lanchosGammaWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)SpecialFunctions::logGammaWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)SpecialFunctions::sgnGammaWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)SpecialFunctions::regularizedGammaLowerPWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)SpecialFunctions::inverseRegularizedGammaLowerPWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)SpecialFunctions::incompleteGammaLowerWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)SpecialFunctions::regularizedGammaUpperQWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)SpecialFunctions::incompleteGammaUpperWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; (void)SpecialFunctions::diGammaWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)SpecialFunctions::logBetaWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)SpecialFunctions::betaWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; double p2{}; (void)SpecialFunctions::incompleteBetaWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { double p0{}; double p1{}; double p2{}; (void)SpecialFunctions::regularizedBetaWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { double p0{}; double p1{}; double p2{}; (void)SpecialFunctions::inverseRegularizedBetaWithCancel(p0, p1, p2, invalid); },
            [&](int invalid) { double p0{}; double p1{}; (void)SpecialFunctions::lambertWWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; double p1{}; double p2{}; double p3{}; double p4{}; double p5{}; (void)SpecialFunctions::hypergeometricFWithCancel(p0, p1, p2, p3, p4, p5, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)Statistics::avgWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)Statistics::varWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { const ExpressionPtr p0{}; const ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)Statistics::stdWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)Statistics::avgWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)Statistics::varWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)Statistics::stdWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)Statistics::medianWithCancel(p0, invalid); },
            [&](int invalid) { const ArrayPtr<double> p0{}; (void)Statistics::modeWithCancel(p0, invalid); },
            [&](int invalid) { double p0{}; (void)recursive->getArgumentValueWithCancel(p0, invalid); },
            [&](int invalid) {  (void)expression->calculateWithCancel(invalid); },
            [&](int invalid) {  (void)dependent->getArgumentValueWithCancel(invalid); },
            [&](int invalid) {  (void)function->calculateWithCancel(invalid); }
        };
        cancelEquals(143,static_cast<int>(canonicalEntries.size()));
        for (auto &entry : canonicalEntries) for (int invalid : std::vector<int>{-1,32768,(std::numeric_limits<int>::min)(),(std::numeric_limits<int>::max)()})
            cancelThrows<std::invalid_argument>([&] { entry(invalid); });
        std::vector<std::function<void(int)>> nativeEntries = {
            [&](int invalid) { const ListPtr<double> p0{}; (void)NumberTheory::minWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)NumberTheory::argminWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)NumberTheory::maxWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)NumberTheory::argmaxWithCancel(p0, invalid); },
            [&](int invalid) { CalcStepsRegisterPtr p0{}; (void)dependent->getArgumentValueWithCancel(p0, invalid); },
            [&](int invalid) { CalcStepsRegisterPtr p0{}; (void)expression->calculateWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)function->calculateWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<ArgumentPtr> p0{}; (void)function->calculateWithCancel(p0, invalid); },
            [&](int invalid) { CalcStepsRegisterPtr p0{}; (void)function->calculateWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)NumberTheory::minWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::minWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)NumberTheory::argminWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::argminWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)NumberTheory::maxWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::maxWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)NumberTheory::argmaxWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::argmaxWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)NumberTheory::numberOfDistValuesWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)NumberTheory::numberOfDistValuesWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::numberOfDistValuesWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)NumberTheory::gcdWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)NumberTheory::gcdWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::gcdWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)NumberTheory::lcmWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)NumberTheory::lcmWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::lcmWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)NumberTheory::sumWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)NumberTheory::sumWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::sumWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)NumberTheory::prodWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)NumberTheory::prodWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::prodWithCancel(p0, invalid); },
            [&](int invalid) { ExpressionPtr p0{}; ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)NumberTheory::sigmaSummationWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { ExpressionPtr p0{}; ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)NumberTheory::piProductWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { ExpressionPtr p0{}; ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)NumberTheory::minWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { ExpressionPtr p0{}; ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)NumberTheory::maxWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { StringPtr p0{}; int p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { const String p0{}; int p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { const std::string p0{}; int p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { const Char* p0{}; int p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { const char* p0{}; int p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; const ListPtr<int> p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; ListPtr<int> p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { int p0{}; ArrayPtr<int> p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; const ListPtr<double> p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; ListPtr<double> p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { double p0{}; ArrayPtr<double> p1{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, p1, invalid); },
            [&](int invalid) { ArrayPtr<int> p0{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)NumberTheory::convOthBase2DecimalWithCancel(p0, invalid); },
            [&](int invalid) { ExpressionPtr p0{}; ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)Statistics::avgWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { ExpressionPtr p0{}; ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)Statistics::varWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { ExpressionPtr p0{}; ArgumentPtr p1{}; double p2{}; double p3{}; double p4{}; (void)Statistics::stdWithCancel(p0, p1, p2, p3, p4, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)Statistics::avgWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)Statistics::avgWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)Statistics::avgWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)Statistics::varWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)Statistics::varWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)Statistics::varWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)Statistics::stdWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)Statistics::stdWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)Statistics::stdWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)Statistics::medianWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)Statistics::medianWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)Statistics::medianWithCancel(p0, invalid); },
            [&](int invalid) { const ListPtr<double> p0{}; (void)Statistics::modeWithCancel(p0, invalid); },
            [&](int invalid) { ListPtr<double> p0{}; (void)Statistics::modeWithCancel(p0, invalid); },
            [&](int invalid) { ArrayPtr<double> p0{}; (void)Statistics::modeWithCancel(p0, invalid); }
        };
        cancelEquals(67,static_cast<int>(nativeEntries.size()));
        for (auto &entry : nativeEntries) for (int invalid : std::vector<int>{-1,32768,(std::numeric_limits<int>::min)(),(std::numeric_limits<int>::max)()})
            cancelThrows<std::invalid_argument>([&] { entry(invalid); });
        }
        // Invalid IDs must be rejected before evaluating user callbacks or dependent parameters.
        auto callback=std::make_shared<CancelGateState>();
        FunctionPtr gate= cancelFunction("gate",callback);
        ExpressionPtr expression= new_Expression("gate(1)", gate);
        ArgumentPtr dependent= new_Argument("a=gate(1)", gate);
        FunctionPtr function= new_Function("f(x)=gate(x)", gate);
        RecursiveArgumentPtr recursive= new_RecursiveArgument("r(n)=gate(n)", gate);
        for(int invalid:std::vector<int>{-1, 32768, (std::numeric_limits<int>::min)(), (std::numeric_limits<int>::max)()}) {
            cancelThrows<std::invalid_argument>( [&] { return expression->calculateWithCancel(invalid); });
            cancelThrows<std::invalid_argument>( [&] { return expression->calculateWithCancel(new_CalcStepsRegister(), invalid); });
            cancelThrows<std::invalid_argument>( [&] { return dependent->getArgumentValueWithCancel(invalid); });
            cancelThrows<std::invalid_argument>( [&] { return dependent->getArgumentValueWithCancel(new_CalcStepsRegister(), invalid); });
            cancelThrows<std::invalid_argument>( [&] { return function->calculateWithCancel(invalid); });
            cancelThrows<std::invalid_argument>( [&] { return function->calculateWithCancel(new_CalcStepsRegister(), invalid); });
            cancelThrows<std::invalid_argument>( [&] { return function->calculateWithCancel(cancelList<double>({1}), invalid); });
            cancelThrows<std::invalid_argument>( [&] { return function->calculateWithCancel(cancelList<ArgumentPtr>({dependent}), invalid); });
            cancelThrows<std::invalid_argument>( [&] { return gate->calculateWithCancel(cancelList<double>({1}), invalid); });
            cancelThrows<std::invalid_argument>( [&] { return recursive->getArgumentValueWithCancel(1.0, invalid); });
            cancelEquals(0, callback->calls.get(), "Invalid ID executed a user callback");
        }
        cancelEquals(1, expression->calculateWithCancel(0));
        cancelTrue(callback->calls.get() > 0, "Positive control must execute the same callback");

        for(int invalid:std::vector<int>{-1,32768,(std::numeric_limits<int>::min)(),(std::numeric_limits<int>::max)()}) {
            cancelThrows<std::invalid_argument>( [&] { return mXparser::cancelCalculation(invalid); });
            cancelThrows<std::invalid_argument>( [&] { return mXparser::resetCalculationCancellation(invalid); });
            cancelThrows<std::invalid_argument>( [&] { return mXparser::isCalculationCancelled(invalid); });
            cancelThrows<std::invalid_argument>( [&] { return mXparser::reserveCancellationTokenId(invalid); });
            cancelThrows<std::invalid_argument>( [&] { return mXparser::releaseCancellationTokenId(invalid); });
        }
        cancelThrows<std::invalid_argument>( [&] { return mXparser::reserveCancellationTokenId(0); });
        cancelThrows<std::invalid_argument>( [&] { return mXparser::releaseCancellationTokenId(0); });
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0425", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: global OR domain, sticky state and default options";
        TestCommonTools::consolePrintTestApiStart(425, testDescr);
        { CancelDomain a; CancelDomain b;
            cancelFalse(mXparser::isCalculationCancelled(a.id));
            mXparser::cancelCalculation(a.id);
            cancelTrue(mXparser::isCalculationCancelled(a.id));
            cancelFalse(mXparser::isCalculationCancelled(b.id));
            cancelFalse(mXparser::isCurrentCalculationCancelled());
            mXparser::cancelCurrentCalculation();
            cancelTrue(mXparser::isCalculationCancelled(b.id));
            for(int invalid:std::vector<int>{-1, 32768, (std::numeric_limits<int>::min)(), (std::numeric_limits<int>::max)()})
                cancelThrows<std::invalid_argument>( [&] { return mXparser::isCalculationCancelled(invalid); });
            mXparser::setDefaultOptions();
            cancelFalse(mXparser::isCalculationCancelled(b.id));
            cancelTrue(mXparser::isCalculationCancelled(a.id));
            cancelFalse(mXparser::reserveCancellationTokenId(a.id));
            cancelNaN(new_Expression("sum(i,1,10,i)")->calculateWithCancel(a.id));
            cancelTrue(mXparser::isCalculationCancelled(a.id));
            mXparser::resetCalculationCancellation(a.id);
            cancelFalse(mXparser::isCalculationCancelled(a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0426", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: cross-thread publication and adjacent atomic bits";
        TestCommonTools::consolePrintTestApiStart(426, testDescr);
        std::vector<int> ids={1,2,3,4,31,32,63,64,32767};
        for(int id:ids) cancelTrue(mXparser::reserveCancellationTokenId(id));
        CancelFinally release{[&] { for(int id:ids)mXparser::releaseCancellationTokenId(id); }};
        std::vector<std::future<void>> work;CancelLatch start;
        for(int id:ids)work.push_back(std::async(std::launch::async,[&,id] {cancelAwait(start);mXparser::cancelCalculation(id);}));
        start.countDown();for(auto &f:work)cancelResult(f);
        for(int id:ids)cancelTrue(mXparser::isCalculationCancelled(id));work.clear();
        for(int id:ids)work.push_back(std::async(std::launch::async,[id] {mXparser::resetCalculationCancellation(id);}));
        for(auto &f:work)cancelResult(f);for(int id:ids)cancelFalse(mXparser::isCalculationCancelled(id));
        CancelLatch listening;
        auto consumer=std::async(std::launch::async,[&] {listening.countDown();auto deadline=std::chrono::steady_clock::now()+std::chrono::seconds(10);while(!mXparser::isCalculationCancelled(31))if(std::chrono::steady_clock::now()>deadline)return false;return true;});
        cancelAwait(listening);mXparser::cancelCalculation(31);cancelTrue(cancelResult(consumer));
        for(bool legacy:std::vector<bool>{true,false}) {
            CancelLatch globalListening;
            auto globalConsumer=std::async(std::launch::async,[&] {globalListening.countDown();auto deadline=std::chrono::steady_clock::now()+std::chrono::seconds(10);while(!mXparser::isCurrentCalculationCancelled())if(std::chrono::steady_clock::now()>deadline)return false;return mXparser::isCalculationCancelled(0)&&mXparser::isCalculationCancelled(32);});
            cancelAwait(globalListening);if(legacy)mXparser::cancelCurrentCalculation();else mXparser::cancelCalculation(0);
            cancelTrue(cancelResult(globalConsumer));if(legacy)mXparser::resetCalculationCancellation(0);else mXparser::resetCancelCurrentCalculationFlag();
            cancelFalse(mXparser::isCurrentCalculationCancelled());cancelFalse(mXparser::isCalculationCancelled(0));cancelFalse(mXparser::isCalculationCancelled(32));cancelTrue(mXparser::isCalculationCancelled(31));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0427", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: reserve/acquire clear only successfully claimed signals";
        TestCommonTools::consolePrintTestApiStart(427, testDescr);
        int id = 31;
        mXparser::cancelCalculation(id);
        cancelTrue(mXparser::reserveCancellationTokenId(id));
        { CancelFinally finally1{[&] { mXparser::releaseCancellationTokenId(id); }};
            cancelFalse(mXparser::isCalculationCancelled(id));
            mXparser::cancelCalculation(id);
            cancelFalse(mXparser::reserveCancellationTokenId(id));
            cancelTrue(mXparser::isCalculationCancelled(id));
        }
        for (int i=1;i<=32767;i++) mXparser::cancelCalculation(i);
        { CancelFinally finally2{[&] { for (int i=1;i<=32767;i++) mXparser::resetCalculationCancellation(i); }}; CancelDomain acquired;
            cancelFalse(mXparser::isCalculationCancelled(acquired.id));
            cancelTrue(mXparser::isCalculationCancelled(acquired.id == 1 ? 2 : 1));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0428", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: exhaustion, reuse and simultaneous unique acquire";
        TestCommonTools::consolePrintTestApiStart(428, testDescr);
        std::set<int> reserved;
        {
            CancelFinally cleanup{[&] {for(int id:reserved)mXparser::releaseCancellationTokenId(id);}};
            for(int i=1;i<=32767;i++)cancelTrue(reserved.insert(mXparser::acquireCancellationTokenId()).second);
            cancelThrows<std::logic_error>([&] {mXparser::acquireCancellationTokenId();});
            mXparser::releaseCancellationTokenId(32);reserved.erase(32);
            cancelEquals(32,mXparser::acquireCancellationTokenId());reserved.insert(32);
        }
        reserved.clear();CancelLatch start;std::vector<std::future<int>> futures;
        CancelFinally cleanup{[&] {start.countDown();for(auto &f:futures)if(f.valid())reserved.insert(cancelResult(f));for(int id:reserved)mXparser::releaseCancellationTokenId(id);}};
        for(int i=0;i<8;i++)futures.push_back(std::async(std::launch::async,[&] {cancelAwait(start);return mXparser::acquireCancellationTokenId();}));
        start.countDown();for(auto &f:futures)cancelTrue(reserved.insert(cancelResult(f)).second);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0429", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: release order, neighbours and unreserved rejection";
        TestCommonTools::consolePrintTestApiStart(429, testDescr);
        cancelTrue(mXparser::reserveCancellationTokenId(31));
        cancelTrue(mXparser::reserveCancellationTokenId(30));
        { CancelFinally finally3{[&] { mXparser::releaseCancellationTokenId(31); mXparser::releaseCancellationTokenId(30); }};
            mXparser::cancelCalculation(31); mXparser::cancelCalculation(30);
            mXparser::releaseCancellationTokenId(31);
            cancelTrue(mXparser::reserveCancellationTokenId(31));
            cancelFalse(mXparser::isCalculationCancelled(31));
            cancelTrue(mXparser::isCalculationCancelled(30));
        }
        mXparser::cancelCalculation(31);
        cancelThrows<std::logic_error>( [&] { return mXparser::releaseCancellationTokenId(31); });
        cancelTrue(mXparser::isCalculationCancelled(31));
        mXparser::resetCalculationCancellation(31);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0430", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: two workers with independent domains";
        TestCommonTools::consolePrintTestApiStart(430, testDescr);
        { CancelDomain a; CancelDomain b;
            std::vector<double> values=cancelPair(a.id,b.id,false);
            cancelNaN(values[0]);cancelEquals(5050,values[1]);
            cancelFalse(mXparser::isCurrentCalculationCancelled());
            cancelFalse(mXparser::isCalculationCancelled(b.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0431", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: a separate controller globally cancels both workers";
        TestCommonTools::consolePrintTestApiStart(431, testDescr);
        { CancelDomain a; CancelDomain b;
            std::vector<double> values=cancelPair(a.id,b.id,true);cancelNaN(values[0]);cancelNaN(values[1]);
            cancelFalse(mXparser::isCalculationCancelled(a.id));
            cancelFalse(mXparser::isCalculationCancelled(b.id));
            cancelEquals(55,new_Expression("sum(i,1,10,i)")->calculateWithCancel(a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0432", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: legacy and token calculations side by side";
        TestCommonTools::consolePrintTestApiStart(432, testDescr);
        { CancelDomain a;
            std::vector<double> values=cancelPair(-1,a.id,false);cancelEquals(5050,values[0]);cancelNaN(values[1]);
            mXparser::resetCalculationCancellation(a.id);
            values=cancelPair(-1,a.id,true);cancelNaN(values[0]);cancelNaN(values[1]);
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0433", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: deliberate shared ID group and explicit reset";
        TestCommonTools::consolePrintTestApiStart(433, testDescr);
        { CancelDomain a;
            std::vector<double> values=cancelPair(a.id,a.id,false);cancelNaN(values[0]);cancelNaN(values[1]);
            cancelTrue(mXparser::isCalculationCancelled(a.id));mXparser::resetCalculationCancellation(a.id);
            cancelEquals(5050,new_Expression("sum(i,1,100,i)")->calculateWithCancel(a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0434", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: pre-cancel first reduction and reset";
        TestCommonTools::consolePrintTestApiStart(434, testDescr);
        { CancelDomain a;
            mXparser::cancelCalculation(a.id);cancelNaN(new_Expression("sum(i,1,10,i)")->calculateWithCancel(a.id));
            mXparser::resetCalculationCancellation(a.id);cancelEquals(55,new_Expression("sum(i,1,10,i)")->calculateWithCancel(a.id));
            mXparser::cancelCurrentCalculation();cancelNaN(new_Expression("sum(i,1,10,i)")->calculate());
            mXparser::resetCancelCurrentCalculationFlag();
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0435", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: cached literal, free and recursive base fast returns";
        TestCommonTools::consolePrintTestApiStart(435, testDescr);
        { CancelDomain a;
            ExpressionPtr e=new_Expression("7");e->calculateWithCancel(a.id);e->calculateWithCancel(a.id);
            RecursiveArgumentPtr r=new_RecursiveArgument("r(n)=n");r->addBaseCase(2,7);
            mXparser::cancelCalculation(a.id);
            cancelEquals(7,e->calculateWithCancel(a.id));
            cancelEquals(7,new_Argument("a",7)->getArgumentValueWithCancel(a.id));
            cancelEquals(7,r->getArgumentValueWithCancel(2.0,a.id));
            cancelTrue(mXparser::isCalculationCancelled(a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0436", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: replay propagates existing negative evaluator result";
        TestCommonTools::consolePrintTestApiStart(436, testDescr);
        { CancelDomain a;
            for(int id:std::vector<int>{a.id,0}) {
                auto s=std::make_shared<CancelGateState>();s->action=[&] { return mXparser::cancelCalculation(id); };
                ExpressionPtr e=new_Expression("gate(1)+2",cancelFunction("gate",s));
                cancelEquals(3,e->calculateWithCancel(id));
                s->armed.set(true);cancelNaN(e->calculateWithCancel(id));
                mXparser::resetCalculationCancellation(id);cancelEquals(3,e->calculateWithCancel(id));
            }
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0437", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: active frame restored after result, cancellation and exception";
        TestCommonTools::consolePrintTestApiStart(437, testDescr);
        { CancelDomain a; CancelDomain b;
            auto s=std::make_shared<CancelGateState>();ExpressionPtr e=new_Expression("gate(1)+2",cancelFunction("gate",s));
            cancelEquals(3,e->calculateWithCancel(a.id));cancelEquals(0,cancelFrame(e));
            s->action=[&] { return mXparser::cancelCalculation(a.id); };s->armed.set(true);cancelNaN(e->calculateWithCancel(a.id));
            cancelEquals(0,cancelFrame(e));
            s->action=[&] {throw std::logic_error("test callback");};s->armed.set(true);
            cancelNaN(e->calculateWithCancel(b.id));cancelEquals(0,cancelFrame(e));
            cancelEquals(3,e->calculateWithCancel(b.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0438", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: nested independent expression retains its own ID on the same worker";
        TestCommonTools::consolePrintTestApiStart(438, testDescr);
        { CancelDomain a; CancelDomain b;
            auto s=std::make_shared<CancelGateState>();ExpressionPtr inner=new_Expression("sum(i,1,10,i)");
            s->action=[&] {mXparser::cancelCalculation(a.id);cancelEquals(55,inner->calculateWithCancel(b.id));};
            s->armed.set(true);ExpressionPtr outer=new_Expression("gate(1)+2",cancelFunction("gate",s));
            cancelNaN(outer->calculateWithCancel(a.id));cancelEquals(0,cancelFrame(inner));cancelEquals(0,cancelFrame(outer));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0439", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: active ID excluded from clones and trusted serialization";
        TestCommonTools::consolePrintTestApiStart(439, testDescr);
        { CancelDomain a; CancelDomain b;
            ExpressionPtr e=new_Expression("2+2");CancellationTestAccess::frame(e,a.id);
            ExpressionPtr shallow=CancellationTestAccess::shallow(e), independent=e->cloneForThreadSafe();
            cancelEquals(0,cancelFrame(shallow));cancelEquals(0,cancelFrame(independent));
            cancelEquals(4,independent->calculateWithCancel(b.id));
            SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
            { CancelFinally finally4{[&] {SerializationUtils::disableBinarySerialization();CancellationTestAccess::frame(e,0);}};
                ExpressionPtr restored=SerializationUtils::deserializeFromBytes<Expression>(SerializationUtils::serializeToBytes(e));
                cancelNotNull(restored);cancelEquals(0,cancelFrame(restored));cancelEquals(4,restored->calculateWithCancel(b.id));
            }
            auto s=std::make_shared<CancelGateState>();Ptr<CancelGate> original=std::make_shared<CancelGate>(s);Ptr<CancelGate> copied=std::static_pointer_cast<CancelGate>(original->clone());
            cancelEquals(original->state,copied->state);s->action=[&] {};s->armed.set(true);original->calculate();copied->calculate();
            cancelEquals(0,s->entered.getCount());cancelFalse(s->armed.get());
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0440", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: dependent Argument and runtime Function propagation with trace";
        TestCommonTools::consolePrintTestApiStart(440, testDescr);
        { CancelDomain a;
            auto s=std::make_shared<CancelGateState>();FunctionPtr gate=cancelFunction("gate",s);
            ArgumentPtr x=new_Argument("x=sum(i,1,100,gate(i))",gate);FunctionPtr f=new_Function("f(t)=x+t");f->addDefinitions(x);
            cancelEquals(5050,x->getArgumentValueWithCancel(a.id));cancelEquals(5051,f->calculateWithCancel(cancelList<double>({1}),a.id));
            cancelNaN(cancelDuring([&] { return x->getArgumentValueWithCancel(new_CalcStepsRegister(),a.id); },s,a.id));
            mXparser::resetCalculationCancellation(a.id);
            auto t=std::make_shared<CancelGateState>();ArgumentPtr y=new_Argument("y=sum(i,1,100,gate(i))",cancelFunction("gate",t));
            FunctionPtr g=new_Function("g(t)=y+t");g->addDefinitions(y);g->setArgumentValue(0,1);
            cancelNaN(cancelDuring([&] { return g->calculateWithCancel(new_CalcStepsRegister(),a.id); },t,a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0441", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: all typed Function entries and dependent argument arrays";
        TestCommonTools::consolePrintTestApiStart(441, testDescr);
        { CancelDomain a;
            for(int variant=0;variant<4;variant++) {
                auto s=std::make_shared<CancelGateState>();FunctionPtr f=new_Function("f(x)=sum(i,1,x,gate(i))",cancelFunction("gate",s));f->setArgumentValue(0,100);
                const int v=variant;
                std::function<double()> call=[&] { return v==0?f->calculateWithCancel(cancelList<double>({100}),a.id):v==1?f->calculateWithCancel(cancelList<ArgumentPtr>({new_Argument("x",100)}),a.id):v==2?f->calculateWithCancel(new_CalcStepsRegister(),a.id):f->calculateWithCancel(a.id); };
                cancelEquals(5050,call());cancelNaN(cancelDuring(call,s,a.id));mXparser::resetCalculationCancellation(a.id);
            }
            auto s=std::make_shared<CancelGateState>();ArgumentPtr dependent=new_Argument("x=sum(i,1,100,gate(i))",cancelFunction("gate",s));
            FunctionPtr f=new_Function("f(x)=x");cancelNaN(cancelDuring([&] { return f->calculateWithCancel(cancelList<ArgumentPtr>({dependent}),a.id); },s,a.id));
            cancelNaN(f->calculateWithCancel(ListPtr<double>{},a.id));cancelNaN(f->calculateWithCancel(new_List<double>(),a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0442", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: recursive Argument and Function including cloned callback rendezvous";
        TestCommonTools::consolePrintTestApiStart(442, testDescr);
        { CancelDomain a;
            auto s=std::make_shared<CancelGateState>();FunctionPtr gate=cancelFunction("gate",s);
            RecursiveArgumentPtr r=new_RecursiveArgument("r(n)=r(n-1)+gate(n)",gate);r->addBaseCase(0,0);
            cancelEquals(55,r->getArgumentValueWithCancel(10.0,a.id));
            r=new_RecursiveArgument("r(n)=r(n-1)+gate(n)",gate);r->addBaseCase(0,0);RecursiveArgumentPtr cold=r;
            cancelNaN(cancelDuring([&] { return cold->getArgumentValueWithCancel(10.0,a.id); },s,a.id));mXparser::resetCalculationCancellation(a.id);
            auto t=std::make_shared<CancelGateState>();FunctionPtr recursive=new_Function("f(n)=if(n<=0,0,f(n-1)+gate(n))",cancelFunction("gate",t));
            cancelEquals(55,recursive->calculateWithCancel(cancelList<double>({10}),a.id));
            cancelNaN(cancelDuring([&] { return recursive->calculateWithCancel(cancelList<double>({10}),a.id); },t,a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0443", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: IF/IFF preserve lazy inactive branches";
        TestCommonTools::consolePrintTestApiStart(443, testDescr);
        { CancelDomain a;
            for(std::string text:std::vector<std::string>{"if(1,sum(i,1,10,gate(i)),other(99))","iff(1,sum(i,1,10,gate(i)),1,other(99))"}) {
                auto s=std::make_shared<CancelGateState>();auto other=std::make_shared<CancelGateState>();
                ExpressionPtr e=new_Expression(text,cancelFunction("gate",s),cancelFunction("other",other));
                cancelEquals(55,e->calculateWithCancel(a.id));cancelEquals(0,other->calls.get());
                cancelNaN(cancelDuring([&] { return e->calculateWithCancel(a.id); },s,a.id));cancelEquals(0,other->calls.get());mXparser::resetCalculationCancellation(a.id);
            }
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0444", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: iteration, sample variance and range parameter expressions";
        TestCommonTools::consolePrintTestApiStart(444, testDescr);
        { CancelDomain a;
            std::vector<std::string> operators={"sum","prod","avg","vari","stdi"};std::vector<double> expected={15,120,3,2.5,std::sqrt(2.5)};
            for(int i=0;i<operators.size();i++) {
                auto s=std::make_shared<CancelGateState>();const std::string expressionText=operators[i]+"(i,1,5,gate(i))";ExpressionPtr e=new_Expression(expressionText,cancelFunction("gate",s));
                cancelEquals(expected[i],e->calculateWithCancel(a.id),1e-12);
                double cancelledValue=cancelDuring([&] { return e->calculateWithCancel(a.id); },s,a.id);
                cancelTrue(Double::isNaN(cancelledValue),operators[i]+" returned "+std::to_string(cancelledValue));
                mXparser::resetCalculationCancellation(a.id);
            }
            for(std::string range:std::vector<std::string>{"sum(i,gate(1),10,i)","sum(i,1,gate(10),i)","sum(i,1,10,i,gate(1))"}) {
                auto s=std::make_shared<CancelGateState>();ExpressionPtr e=new_Expression(range,cancelFunction("gate",s));
                cancelNaN(cancelDuring([&] { return e->calculateWithCancel(a.id); },s,a.id));mXparser::resetCalculationCancellation(a.id);
            }
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0445", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: calculus helpers and all expression-valued calculus parameters";
        TestCommonTools::consolePrintTestApiStart(445, testDescr);
        { CancelDomain a;
            for(int variant=0;variant<4;variant++) {
                auto s=std::make_shared<CancelGateState>();ArgumentPtr x=new_Argument("x",0.5);
                ExpressionPtr f=new_Expression(variant==2?"gate(x)-0.5":variant==3?"gate(x)^2":"gate(x)",x,cancelFunction("gate",s));
                const int v=variant;
                std::function<double()> call=[&] { return v==0?Calculus::derivativeWithCancel(f,x,0.5,Calculus::GENERAL_DERIVATIVE,1e-8,20,a.id):v==1?Calculus::integralTrapezoidWithCancel(f,x,0,1,1e-8,20,a.id):v==2?Calculus::solveBrentWithCancel(f,x,0,1,1e-8,20,a.id):Calculus::derivativeNthWithCancel(f,2,x,0.5,Calculus::RIGHT_DERIVATIVE,1e-8,20,a.id); };
                cancelEquals(std::vector<double>{1,0.5,0.5,2}[variant],call(),1e-5);
                if (variant == 2) s->skipCalls = 2; // Reach Brent's iteration, past its endpoint/early-return paths.
                cancelNaN(cancelDuring(call,s,a.id));mXparser::resetCalculationCancellation(a.id);
            }
            for(std::string text:std::vector<std::string>{"der(x,x,gate(0.5))","der(x,x,0.5,gate(0.00000001),20)","der(x,x,0.5,0.00000001,gate(20))","dern(x^2,gate(2),x)","int(x,x,gate(0),1)","solve(x-0.5,x,0,gate(1))","diff(x,x,gate(1))"}) {
                auto s=std::make_shared<CancelGateState>();ExpressionPtr e=new_Expression(text,new_Argument("x",0.5),cancelFunction("gate",s));
                cancelTrue(e->checkSyntax(),e->getErrorMessage());
                double cancelledValue=cancelDuring([&] { return e->calculateWithCancel(a.id); },s,a.id);
                if (text.rfind("solve(",0)==0) {
                    // A cancelled bound can leave Brent with NaN endpoint values, skip its
                    // controlled loop and return b. Preserve this existing global behaviour.
                    cancelEquals(1,cancelledValue);
                    cancelTrue(mXparser::isCalculationCancelled(a.id));
                    auto legacyState=std::make_shared<CancelGateState>();
                    ExpressionPtr legacy=new_Expression(text,new_Argument("x",0.5),cancelFunction("gate",legacyState));
                    { CancelFinally finally5{[&] { mXparser::resetCancelCurrentCalculationFlag(); }}; cancelEquals(cancelledValue,cancelDuring([&] { return legacy->calculate(); },legacyState,0)); }
                } else cancelTrue(Double::isNaN(cancelledValue),text+" returned "+std::to_string(cancelledValue));
                mXparser::resetCalculationCancellation(a.id);
            }
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0446", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: foreign expression syntax frame and base conversion";
        TestCommonTools::consolePrintTestApiStart(446, testDescr);
        { CancelDomain a;

            ExpressionPtr foreign=new_Expression("b2.101");cancelTrue(CancellationTestAccess::syntax(foreign,a.id));cancelEquals(0,cancelFrame(foreign));
            ArgumentPtr arg=new_Argument("a=b2.101");FunctionPtr fun=new_Function("f(x)=x+b2.101");RecursiveArgumentPtr recursive=new_RecursiveArgument("r(n)=n+b2.101");
            ExpressionPtr e=new_Expression("a+f(1)+r(1)",arg,fun,recursive);cancelEquals(17,e->calculateWithCancel(a.id));
            mXparser::cancelCalculation(a.id);ExpressionPtr pending=new_Expression("a+f(1)+r(1)",new_Argument("a=b2.101"),new_Function("f(x)=x+b2.101"),new_RecursiveArgument("r(n)=n+b2.101"));
            cancelNaN(pending->calculateWithCancel(a.id));cancelEquals(0,cancelFrame(pending));
            mXparser::resetCalculationCancellation(a.id);cancelTrue(new_Expression("b2.101")->checkSyntax());
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0447", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: getFunctionValues forwards ID without adding count-loop polls";
        TestCommonTools::consolePrintTestApiStart(447, testDescr);
        { CancelDomain a;
            ArgumentPtr x=new_Argument("x");ExpressionPtr f=new_Expression("gate(x)+1",x,cancelFunction("gate",std::make_shared<CancelGateState>()));
            cancelArrayEquals(cancelArray<double>({1,2,3}),MathFunctions::getFunctionValuesWithCancel(f,x,0,2,1,a.id));
            cancelArrayEquals(cancelArray<double>({3,2,1}),MathFunctions::getFunctionValuesWithCancel(f,x,2,0,-1,a.id));
            cancelArrayEquals(cancelArray<double>({2}),MathFunctions::getFunctionValuesWithCancel(f,x,1,1,1,a.id));
            cancelNull(MathFunctions::getFunctionValuesWithCancel(f,x,0,2,0,a.id));
            mXparser::cancelCalculation(a.id);ArrayPtr<double> samples=MathFunctions::getFunctionValuesWithCancel(f,x,0,2,1,a.id);
            cancelEquals(3,samples->length);for(double sample:*samples)cancelNaN(sample);
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0448", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: NumberTheory rounding modes, sorting, bases and typed factor sentinels";
        TestCommonTools::consolePrintTestApiStart(448, testDescr);
        { CancelDomain a;
            for(bool canonical:std::vector<bool>{true,false}) {
                if(canonical)mXparser::enableCanonicalRounding();else mXparser::disableCanonicalRounding();
                cancelEquals(6,NumberTheory::sumWithCancel(cancelArray<double>({1,2,3}),a.id));
                mXparser::cancelCalculation(a.id);cancelNaN(NumberTheory::sumWithCancel(cancelArray<double>({1,2,3}),a.id));mXparser::resetCalculationCancellation(a.id);
            }
            cancelArrayEquals(cancelArray<Long>({2,2,3}),NumberTheory::primeFactorsWithCancel(12LL,a.id));
            cancelArrayEquals(cancelArray<double>({2,2,3}),NumberTheory::primeFactorsWithCancel(12.0,a.id));
            auto sorted=cancelArray<double>({3,1,2});cancelArrayEquals(cancelArray<int>({1,2,0}),NumberTheory::sortAscWithCancel(sorted,a.id));cancelArrayEquals(cancelArray<double>({1,2,3}),sorted);
            cancelEquals(5,NumberTheory::convOthBase2DecimalWithCancel(2.0,cancelArray<double>({1,0,1}),a.id));
            mXparser::cancelCalculation(a.id);cancelEquals(0,NumberTheory::primeFactorsWithCancel(12LL,a.id)->length);cancelEquals(0,NumberTheory::primeFactorsWithCancel(12.0,a.id)->length);
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0449", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: mathematical families, exact integral sentinels and lcm exception";
        TestCommonTools::consolePrintTestApiStart(449, testDescr);
        { CancelDomain a;
            cancelEquals(3628800,MathFunctions::factorialWithCancel(10,a.id));
            cancelEquals(MathFunctions::binomCoeff(30,15LL),MathFunctions::binomCoeffWithCancel(30,15LL,a.id));
            cancelEquals(MathFunctions::harmonicNumber(10),MathFunctions::ordinaryHarmonicNumberWithCancel(10,a.id));
            cancelEquals(MathFunctions::harmonicNumber(2.0,10),MathFunctions::generalizedHarmonicNumberWithCancel(2.0,10,a.id));
            cancelEquals(MathFunctions::eulerNumber(10,4),MathFunctions::eulerNumberWithCancel(10,4,a.id));
            cancelEquals(MathFunctions::Stirling1Number(10,4),MathFunctions::Stirling1NumberWithCancel(10,4,a.id));
            cancelEquals(MathFunctions::Stirling2Number(10,4),MathFunctions::Stirling2NumberWithCancel(10,4,a.id));
            cancelEquals(6765,MathFunctions::fibonacciNumberWithCancel(20,a.id));cancelEquals(15127,MathFunctions::lucasNumberWithCancel(20,a.id));
            cancelEquals(1,BooleanAlgebra::andVariadicWithCancel(cancelArray<double>({1,1}),a.id));cancelEquals(2.5,Statistics::varWithCancel(cancelArray<double>({1,2,3,4,5}),a.id));
            cancelEquals(SpecialFunctions::exponentialIntegralEi(2),SpecialFunctions::exponentialIntegralEiWithCancel(2,a.id));
            cancelEquals(6,NumberTheory::gcdWithCancel(12LL,18LL,a.id));cancelEquals(6,NumberTheory::gcdWithCancel(cancelArray<Long>({12,18,24}),a.id));
            cancelEquals(72,NumberTheory::lcmWithCancel(cancelArray<Long>({12,18,24}),a.id));cancelEquals(4,NumberTheory::primeCountWithCancel(10LL,a.id));
            cancelEquals(7,NumberTheory::numberOfDigitsWithCancel(123LL,2LL,a.id));cancelEquals(2,NumberTheory::digitAtPositionWithCancel(123LL,2,10,a.id));
            for(int id:std::vector<int>{a.id,0}) {
                mXparser::cancelCalculation(id);
                cancelEquals(0LL,NumberTheory::gcdWithCancel(12LL,18LL,id));cancelEquals(0LL,NumberTheory::gcdWithCancel(cancelArray<Long>({12,18,24}),id));
                cancelEquals(0LL,NumberTheory::lcmWithCancel(cancelArray<Long>({12,18,24}),id));cancelEquals(0LL,NumberTheory::primeCountWithCancel(10LL,id));
                cancelEquals(0LL,NumberTheory::numberOfDigitsWithCancel(123LL,2LL,id));cancelEquals(0,NumberTheory::digitAtPositionWithCancel(123LL,2,10,id));
                cancelThrows<std::invalid_argument>([&] { return NumberTheory::lcmWithCancel(12LL,18LL,id); });
                if(id==0)cancelThrows<std::invalid_argument>([&] { return NumberTheory::lcm(12LL,18LL); });
                cancelNaN(MathFunctions::factorialWithCancel(10,id));cancelNaN(MathFunctions::eulerNumberWithCancel(10,4,id));cancelNaN(MathFunctions::Stirling1NumberWithCancel(10,4,id));cancelNaN(MathFunctions::Stirling2NumberWithCancel(10,4,id));
                cancelNaN(MathFunctions::fibonacciNumberWithCancel(20,id));cancelNaN(MathFunctions::lucasNumberWithCancel(20,id));cancelNaN(MathFunctions::ordinaryHarmonicNumberWithCancel(10,id));cancelNaN(MathFunctions::generalizedHarmonicNumberWithCancel(2.0,10,id));
                cancelNaN(BooleanAlgebra::andVariadicWithCancel(cancelArray<double>({1,1}),id));cancelNaN(Statistics::varWithCancel(cancelArray<double>({1,2,3}),id));cancelNaN(SpecialFunctions::exponentialIntegralEiWithCancel(2,id));
                cancelNaN(new_Expression("lcm(12,18)")->calculateWithCancel(id));mXparser::resetCalculationCancellation(id);
            }
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0450", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: rejection sampling retains RNG identity and draw order";
        TestCommonTools::consolePrintTestApiStart(450, testDescr);
        { CancelDomain a;
            CancelCounter calls;
            RandomPtr random=std::make_shared<CancelRandom>(a.id,calls);
            cancelNaN(ProbabilityDistributions::rndNormalWithCancel(0,1,random,a.id));cancelEquals(2,calls.get());
            cancelEquals(3,ProbabilityDistributions::rndNormalWithCancel(3,0,random,a.id));cancelEquals(2,calls.get());
            mXparser::resetCalculationCancellation(a.id);
            cancelEquals(ProbabilityDistributions::rndNormal(0,1,new_Random(123)),ProbabilityDistributions::rndNormalWithCancel(0,1,new_Random(123),a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0451", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: syntax errors, corrected definitions and frame restoration";
        TestCommonTools::consolePrintTestApiStart(451, testDescr);
        mXparser::disableAttemptToFixExpStrMode(); // Keep the intended malformed input malformed in both APIs.
        { CancelDomain a;
            ExpressionPtr legacy=new_Expression("1+"),token=new_Expression("1+");cancelNaN(legacy->calculate());cancelNaN(token->calculateWithCancel(a.id));
            cancelEquals(legacy->getErrorMessage(),token->getErrorMessage());cancelEquals(0,cancelFrame(token));
            ArgumentPtr bad=new_Argument("a=1+");ExpressionPtr e=new_Expression("a",bad);cancelNaN(e->calculateWithCancel(a.id));
            bad->setArgumentExpressionString("2+2");cancelEquals(4,e->calculateWithCancel(a.id));
            token->setExpressionString("2+2");cancelTrue(token->checkSyntax());cancelEquals(4,token->calculateWithCancel(a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0452", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: exact nine legacy dispatch boundaries and positive private cores";
        TestCommonTools::consolePrintTestApiStart(452, testDescr);
        ExpressionPtr e=new_Expression("2+2");ArgumentPtr a=new_Argument("a=2+2");
        FunctionPtr f=new_Function("f(x)=x*x");f->setArgumentValue(0,2);RecursiveArgumentPtr r=new_RecursiveArgument("r(n)=n+100");
        std::vector<double> actual={e->calculateWithCancel(0),e->calculateWithCancel(CalcStepsRegister::Null,0),a->getArgumentValueWithCancel(0),a->getArgumentValueWithCancel(CalcStepsRegister::Null,0),f->calculateWithCancel(0),f->calculateWithCancel(CalcStepsRegister::Null,0),f->calculateWithCancel(cancelList<double>({2}),0),f->calculateWithCancel(cancelList<ArgumentPtr>({new_Argument("x",2)}),0),r->getArgumentValueWithCancel(2.0,0)};
        cancelArrayEquals(std::vector<double>{4,4,4,4,4,4,4,4,102},actual);
        { CancelDomain id;
            cancelEquals(4,e->calculateWithCancel(id.id));cancelEquals(4,e->calculateWithCancel(CalcStepsRegister::Null,id.id));
            cancelEquals(4,a->getArgumentValueWithCancel(id.id));cancelEquals(4,a->getArgumentValueWithCancel(CalcStepsRegister::Null,id.id));
            cancelEquals(4,f->calculateWithCancel(id.id));cancelEquals(4,f->calculateWithCancel(CalcStepsRegister::Null,id.id));
            cancelEquals(4,f->calculateWithCancel(cancelList<double>({2}),id.id));cancelEquals(4,f->calculateWithCancel(cancelList<ArgumentPtr>({new_Argument("x",2)}),id.id));
            cancelEquals(102,r->getArgumentValueWithCancel(2.0,id.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0453", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: explicit mathematical names and inherited no-index RecursiveArgument getter";
        TestCommonTools::consolePrintTestApiStart(453, testDescr);
        { CancelDomain a;
            cancelEquals(MathFunctions::harmonicNumber(2.0,3),MathFunctions::generalizedHarmonicNumberWithCancel(2.0,3,a.id));
            cancelEquals(MathFunctions::harmonicNumber(2),MathFunctions::ordinaryHarmonicNumberWithCancel(2,a.id));
            cancelEquals(6,NumberTheory::sum(1,2,3));cancelEquals(6,NumberTheory::sumWithCancel(cancelArray<double>({1,2,3}),a.id));
            cancelEquals(5,NumberTheory::convOthBase2DecimalWithCancel("101",2,a.id));
            cancelEquals(NumberTheory::convDecimal2OthBase(5,2),NumberTheory::formatNumberInBaseWithCancel(5,2,a.id));
            cancelEquals(NumberTheory::digitAtPosition(123.0,2.0),NumberTheory::decimalDigitAtPositionWithCancel(123.0,2,a.id));
            ArgumentPtr n=new_Argument("n",2);RecursiveArgumentPtr r=new_RecursiveArgument("r","n+100",n);r->addBaseCase(2,999);
            cancelEquals(102,r->getArgumentValueWithCancel(a.id));cancelEquals(999,r->getArgumentValueWithCancel(2.0,a.id));
            n->setArgumentValue(5);cancelEquals(105,r->getArgumentValueWithCancel(a.id));cancelEquals(105,r->getArgumentValueWithCancel(5.0,a.id));
            n->setArgumentValue(8);cancelEquals(108,r->getArgumentValueWithCancel(a.id));cancelEquals(105,r->getArgumentValueWithCancel(5.0,a.id));
            cancelEquals(108,r->getArgumentValueWithCancel(CalcStepsRegister::Null,a.id));
            // C++ implicit conversion:2.5 selects inherited ID2, never the indexed getter.
            cancelEquals(108,r->getArgumentValueWithCancel(2.5));
            cancelEquals(999,r->getArgumentValueWithCancel(2.0,a.id));
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }

    TEST_CASE("testApi0454", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        std::string testDescr = "cancellation: repeated pool ownership, cancellation, join and reuse";
        TestCommonTools::consolePrintTestApiStart(454, testDescr);
        for(int round=0;round<8;round++) {
            { CancelDomain a; CancelDomain b;
                std::vector<double> values=cancelPair(a.id,b.id,false);cancelNaN(values[0]);cancelEquals(5050,values[1]);
                mXparser::resetCalculationCancellation(a.id);cancelEquals(55,new_Expression("sum(i,1,10,i)")->calculateWithCancel(a.id));
            }
        }
        int reused=mXparser::acquireCancellationTokenId();mXparser::releaseCancellationTokenId(reused);
        cancelTrue(mXparser::reserveCancellationTokenId(reused));mXparser::releaseCancellationTokenId(reused);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        cancelTrue(testResult);
    }



// Maintainer's functional adaptation check; intentionally unnumbered.
TEST_CASE("testSyntaxCheckerAdaptation", "[API]") {
    using namespace org::mariuszgromada::math::mxparser::syntaxchecker;
    using ErrorType = ErrorMessage::ErrorType;
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::cout << "Syntax checker adaptation: C++ ownership, diagnostics and stream reuse" << std::endl;

    // CPP-04/09/13: every factory overload feeds the real wide-character parser.
    StringPtr sharedText = S(UTF("1+2"));
    std::vector<CharStreamPtr> streams = {
        new_CharStream(sharedText), new_CharStream(String(UTF("1+2"))),
        new_CharStream(std::string("1+2")), new_CharStream(UTF("1+2")), new_CharStream("1+2")
    };
    for (const CharStreamPtr &stream : streams) {
        auto manager = new_SyntaxCheckerTokenManager(stream);
        auto parser = new_SyntaxChecker(manager);
        REQUIRE(parser->checkSyntax());
        REQUIRE(parser->errorMessages->empty());
        REQUIRE(manager->errorMessages->empty());
    }
    auto utf8Stream = new_CharStream(std::string("\xcf\x80"));
    REQUIRE(utf8Stream->BeginToken() == L'\u03c0');
    auto decimalStream = new_CharStream(UTF("2.5"));
    auto decimalManager = new_SyntaxCheckerTokenManager(decimalStream);
    std::unique_ptr<JavaCCToken> decimal(decimalManager->getNextToken());
    REQUIRE(decimal->kind == DECIMAL_NUMBER);
    REQUIRE(decimal->image == UTF("2.5"));
    REQUIRE(decimal->beginLine == 0);
    REQUIRE(decimal->beginColumn == 0);

    // CPP-06: each of the three independent error sources must make syntax false.
    struct ParserWithErrorFlag : SyntaxChecker {
        explicit ParserWithErrorFlag(TokenManager *manager) : SyntaxChecker(manager) {}
        void markError() { hasError = true; }
    };
    auto flagStream = new_CharStream(UTF("1+2"));
    auto flagManager = new_SyntaxCheckerTokenManager(flagStream);
    ParserWithErrorFlag flagged(flagManager.get());
    flagged.markError();
    REQUIRE_FALSE(flagged.checkSyntax());
    REQUIRE(flagged.errorMessages->empty());
    REQUIRE(flagManager->errorMessages->empty());

    auto errorStream = new_CharStream(UTF("1+2"));
    auto errorManager = new_SyntaxCheckerTokenManager(errorStream);
    auto errorParser = new_SyntaxChecker(errorManager);
    ErrorHandler parserHandler;
    parserHandler.handleOtherError(UTF("parser-only error"), errorParser.get());
    REQUIRE(errorParser->errorMessages->size() == 1);
    REQUIRE(errorParser->errorMessages->at(0)->errorType == ErrorType::OtherError);
    REQUIRE(errorParser->errorMessages->at(0)->error == UTF("parser-only error"));
    REQUIRE(errorManager->errorMessages->empty());
    REQUIRE_FALSE(errorParser->checkSyntax());

    auto lexicalStream = new_CharStream(UTF("1+2"));
    auto lexicalManager = new_SyntaxCheckerTokenManager(lexicalStream);
    auto lexicalParser = new_SyntaxChecker(lexicalManager);
    TokenManagerErrorHandler lexicalHandler;
    lexicalHandler.lexicalError(UTF("lexer-only error"), lexicalManager.get());
    REQUIRE(lexicalParser->errorMessages->empty());
    REQUIRE(lexicalManager->errorMessages->size() == 1);
    REQUIRE(lexicalManager->errorMessages->at(0)->errorType == ErrorType::LexicalErrorGeneral);
    REQUIRE(lexicalManager->errorMessages->at(0)->error == UTF("lexer-only error"));
    REQUIRE_FALSE(lexicalParser->checkSyntax());

    // CPP-07/08/16: callbacks preserve error type, position, escaping and narrow fixEOF.
    JavaCCToken unexpected(UNICODE_NAME, UTF("\u03c0"));
    unexpected.beginLine = 7;
    unexpected.beginColumn = 9;
    parserHandler.handleUnexpectedToken(_EOF, UTF("EOF"), &unexpected, errorParser.get());
    ErrorMessagePtr message = errorParser->errorMessages->back();
    REQUIRE(message->errorType == ErrorType::UnexpectedToken);
    REQUIRE(message->encounteredOrExpecting == UTF("EOL"));
    REQUIRE(message->butGotOrWhileParsingOrAfter == UTF("\\u03c0"));
    REQUIRE(message->atLine == 7);
    REQUIRE(message->atColumn == 9);
    unexpected.image = UTF("<EOF>");
    parserHandler.handleUnexpectedToken(_EOF, UTF("<EOF>"), &unexpected, errorParser.get());
    message = errorParser->errorMessages->back();
    REQUIRE(message->encounteredOrExpecting == UTF("<EOF>"));
    REQUIRE(message->butGotOrWhileParsingOrAfter == UTF("<EOF>"));
    parserHandler.handleParseError(nullptr, &unexpected, "expression", errorParser.get());
    message = errorParser->errorMessages->back();
    REQUIRE(message->errorType == ErrorType::ParseError);
    REQUIRE(message->encounteredOrExpecting == UTF("<EOF>"));
    REQUIRE(message->butGotOrWhileParsingOrAfter == UTF("expression"));
    REQUIRE(parserHandler.getErrorCount() == 3);
    lexicalHandler.lexicalError(true, 0, 4, 5, UTF("prefix"), L'\u00e9', lexicalManager.get());
    message = lexicalManager->errorMessages->back();
    REQUIRE(message->errorType == ErrorType::LexicalErrorDetails);
    REQUIRE(message->EOFSeen);
    REQUIRE(message->atLine == 4);
    REQUIRE(message->atColumn == 5);
    REQUIRE(message->encounteredOrExpecting == UTF("\u00e9"));
    REQUIRE(message->butGotOrWhileParsingOrAfter == UTF("prefix"));
    REQUIRE(addUnicodeEscapes(JJString(1, L'\x7f')) == std::string(1, '\x7f'));
    REQUIRE(addUnicodeEscapes(UTF("\u0080\u00e9\u03c0")) == "\\u0080\\u00e9\\u03c0");

    // CPP-10/11: tiny buffers must grow and preserve adjusted positions across a newline.
    String text = String(5000, L'a') + UTF("\t\nb");
    CharStream chars(text, 0, 0, 8);
    chars.BeginToken();
    for (size_t i = 1; i < text.size(); ++i) chars.readChar();
    chars.adjustBeginLineColumn(7, 9);
    REQUIRE(chars.getBeginLine() == 7);
    REQUIRE(chars.getBeginColumn() == 9);
    REQUIRE(chars.getEndLine() == 8);
    REQUIRE(chars.getEndColumn() == 1);

    // CPP-12: keep dependencies alive during repeated valid parses, ReInit and clear.
    auto reuseStream = new_CharStream(UTF("f(1,2)+3"));
    auto reuseManager = new_SyntaxCheckerTokenManager(reuseStream);
    auto reuseParser = new_SyntaxChecker(reuseManager);
    for (int round = 0; round < 16; ++round) {
        REQUIRE(reuseParser->checkSyntax());
        auto nextStream = new_CharStream(round % 2 == 0 ? UTF("1+2") : UTF("f(1,2)+3"));
        reuseManager->ReInit(nextStream.get());
        reuseParser->ReInit(reuseManager.get());
        reuseStream = nextStream;
    }
    REQUIRE(reuseParser->checkSyntax());
    reuseParser->clear();
    reuseParser->clear();

    // A real malformed expression must also be rejected through the public integration.
    mXparser::disableAttemptToFixExpStrMode();
    auto malformed = new_Expression("1+");
    REQUIRE_FALSE(malformed->checkLexSyntax());
    REQUIRE_FALSE(malformed->getErrorMessage()->empty());
    testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0455", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    string testDescr = "NaN-coalescing and atan2 metadata in all supported languages";
    TestCommonTools::consolePrintTestApiStart(455, testDescr);
    std::vector<StringResourcesPtr> languages = {StringResources::languageEnglish(), StringResources::languageChinese(),
            StringResources::languageFrench(), StringResources::languageGerman(), StringResources::languageItalian(),
            StringResources::languagePolish(), StringResources::languagePortuguese(), StringResources::languageSpanish(),
            StringResources::languageJapanese(), StringResources::languageRussian(),
            StringResources::languageTurkish(), StringResources::languageKorean(), StringResources::languageCzech(), StringResources::languageUkrainian(), StringResources::languageArabic(), StringResources::languageDutch(), StringResources::languageIndonesian(), StringResources::languageVietnamese(), StringResources::languageChineseTraditional()};
    bool ok = true;
    for (const StringResourcesPtr& language : languages) {
        StringModel::setStringResources(language);
        int found = 0;
        const ListPtr<KeyWordPtr> keywords = mXparser::getKeyWords();
        for (const KeyWordPtr& kw : *keywords) {
            if ((*kw->wordString == UTF("??"))) {
                INFO("language=" << UTF16toUTF8(*language->USER_LANGUAGE) << " syntax=" << UTF16toUTF8(*kw->syntax)
                     << " since=" << UTF16toUTF8(*kw->since) << " description=" << UTF16toUTF8(*kw->description)
                     << " expected=" << UTF16toUTF8(*language->OPERATOR_NAN_COALESCE));
                found++; ok &= kw->wordId == Operator::NAN_COALESCE_ID && kw->wordTypeId == Operator::TYPE_ID
                        && (*kw->syntax == UTF("a ?? b")) && (*kw->since == UTF("6.2")) && (*kw->description == *(language->OPERATOR_NAN_COALESCE + StringInvariant::SEPARATOR + language->OPERATOR));
                CHECK(ok);
            }
            if ((*kw->wordString == UTF("atan2"))) {
                INFO("language=" << UTF16toUTF8(*language->USER_LANGUAGE) << " syntax=" << UTF16toUTF8(*kw->syntax)
                     << " since=" << UTF16toUTF8(*kw->since) << " description=" << UTF16toUTF8(*kw->description)
                     << " expected=" << UTF16toUTF8(*language->FUNCTION_2_ARG_ATAN2));
                found++; ok &= kw->wordId == Function2Arg::ATAN2_ID && kw->wordTypeId == Function2Arg::TYPE_ID
                        && (*kw->syntax == UTF("atan2(y, x)")) && (*kw->since == UTF("6.2")) && StringUtils::startsWith(kw->description, language->FUNCTION_2_ARG_ATAN2);
                CHECK(ok);
            }
        }
        ok &= found == 2 && !language->OPERATOR_NAN_COALESCE->empty() && !language->FUNCTION_2_ARG_ATAN2->empty();
        CHECK(found == 2);
        ok &= (mXparser::getHelpAsCsv()->find(*language->OPERATOR_NAN_COALESCE) != String::npos)
                && (mXparser::getHelpAsHtmlTable()->find(*language->FUNCTION_2_ARG_ATAN2) != String::npos)
                && (mXparser::getHelpAsJson()->find(UTF("atan2")) != String::npos) && (mXparser::getHelpAsMarkdownTable()->find(UTF("??")) != String::npos);
    }
    StringModel::setDefaultStringResources();
    testResult = ok;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0456", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    string testDescr = "atan2 API IEEE special values, extreme magnitudes and angular modes";
    TestCommonTools::consolePrintTestApiStart(456, testDescr);
    std::vector<double> values = {0.0, -0.0, 1, -1, Double::POSITIVE_INFINITY, Double::NEGATIVE_INFINITY, Double::NaN,
            std::numeric_limits<double>::denorm_min(), -std::numeric_limits<double>::denorm_min(), std::numeric_limits<double>::max(), -std::numeric_limits<double>::max()};
    bool ok = true;
    for (double y : values) for (double x : values) {
        double expected = std::atan2(y, x);
        double actual = MathFunctions::atan2(y, x);
        ok &= Double::isNaN(expected) ? Double::isNaN(actual)
                : expected == actual && (actual != 0 || std::signbit(expected) == std::signbit(actual));
    }
    mXparser::setDegreesMode();
    ok &= std::signbit(MathFunctions::atan2(-0.0, 1))
            && MathFunctions::atan2(1, -1) == 135 && MathFunctions::atan2(-1, -1) == -135;
    mXparser::setRadiansMode();
    testResult = ok;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0457", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    string testDescr = "New keywords preserve LaTeX export and operand grouping";
    TestCommonTools::consolePrintTestApiStart(457, testDescr);
    testResult = new_Expression("atan2(y,x)")->getExpressionAsLaTeX()->compare(UTF("\\operatorname{atan2}(y,x)")) == 0
            && new_Expression("a??b+c")->getExpressionAsLaTeX()->compare(UTF("\\operatorname{first}_{\\ne\\mathrm{NaN}}(a,b+c)")) == 0;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0458", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    string testDescr = "Token classification and returned copy independence";
    TestCommonTools::consolePrintTestApiStart(458, testDescr);
    ExpressionPtr e = new_Expression("missing339+[unit339]+fun339(missing339)");
    ListPtr<TokenPtr> first = e->getCopyOfInitialTokens();
    int count = first->size();
    int arguments = 0;
    int units = 0;
    int functions = 0;
    for (const TokenPtr& token : *first) {
        if (*token->tokenStr == UTF("missing339") && *token->looksLike == UTF("argument")) arguments++;
        if (*token->tokenStr == UTF("[unit339]") && *token->looksLike == UTF("unit/const")) units++;
        if (*token->tokenStr == UTF("fun339") && *token->looksLike == UTF("function")) functions++;
    }
    TokenPtr firstToken = first->get(0);
    firstToken->tokenStr = S(UTF("changed339"));
    firstToken->looksLike = S(UTF("changed339"));
    first->clear();
    ListPtr<TokenPtr> second = e->getCopyOfInitialTokens();
    testResult = arguments == 2 && units == 1 && functions == 1 && first->size() == 0
            && second->size() == count && second->getRef(0) != firstToken
            && *second->getRef(0)->tokenStr == UTF("missing339") && *second->getRef(0)->looksLike == UTF("argument");
    bool unicodeArgument = false;
    bool errorToken = false;
    ListPtr<TokenPtr> unicodeTokens = new_Expression("α+?")->getCopyOfInitialTokens();
    for (const TokenPtr& token : *unicodeTokens) {
        if (*token->tokenStr == UTF("α") && *token->looksLike == UTF("argument")) unicodeArgument = true;
        if (*token->tokenStr == UTF("?") && *token->looksLike == UTF("error")) errorToken = true;
    }
    bool knownTokens = true;
    ListPtr<TokenPtr> knownTokensList = new_Expression("2+3")->getCopyOfInitialTokens();
    for (const TokenPtr& token : *knownTokensList)
        knownTokens &= token->tokenTypeId != parsertokens::Token::NOT_MATCHED && token->looksLike->empty();
    testResult &= unicodeArgument && errorToken && knownTokens;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0459", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    string testDescr = "Bell row boundaries and cancellation";
    TestCommonTools::consolePrintTestApiStart(459, testDescr);
    testResult = MathFunctions::bellNumber(0) == 1 && MathFunctions::bellNumber(2) == 2
            && MathFunctions::bellNumber(25) == 4638590332229999353.0
            && MathFunctions::bellNumber(26) == 4.963124652361876e19
            && Double::isNaN(MathFunctions::bellNumber(46341));
    {
        CancelDomain cancel;
        mXparser::cancelCalculation(cancel.id);
        testResult &= Double::isNaN(MathFunctions::bellNumberWithCancel(26, cancel.id));
        testResult &= MathFunctions::bellNumberWithCancel(1, cancel.id) == 1;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0460", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    string testDescr = "Median sorts values in place and public sort retains the permutation";
    TestCommonTools::consolePrintTestApiStart(460, testDescr);
    ArrayPtr<double> values = std::make_shared<Array<double>>(std::initializer_list<double>{9, 2, 7, 2, -1});
    testResult = Statistics::median(values) == 2
            && (*values)(0) == -1 && (*values)(1) == 2 && (*values)(2) == 2 && (*values)(3) == 7 && (*values)(4) == 9;
    ArrayPtr<double> ordered = std::make_shared<Array<double>>(std::initializer_list<double>{9, 2, 7});
    ArrayPtr<int> permutation = NumberTheory::sortAsc(ordered);
    testResult &= (*permutation)(0) == 1 && (*permutation)(1) == 2 && (*permutation)(2) == 0;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0461", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    string testDescr = "Exact binary relations preserve special values and epsilon mode remains available";
    TestCommonTools::consolePrintTestApiStart(461, testDescr);
    mXparser::setExactComparison();
    double next = 1.0000000000000002;
    testResult = BinaryRelations::eq(1, next) == 0 && BinaryRelations::neq(1, next) == 1
            && BinaryRelations::lt(1, next) == 1 && BinaryRelations::gt(1, next) == 0
            && BinaryRelations::leq(1, next) == 1 && BinaryRelations::geq(1, next) == 0
            && BinaryRelations::eq(-0.0, 0.0) == 1
            && BinaryRelations::eq(Double::POSITIVE_INFINITY, Double::POSITIVE_INFINITY) == 1
            && Double::isNaN(BinaryRelations::lt(Double::NaN, 1));
    mXparser::setEpsilonComparison();
    testResult &= BinaryRelations::eq(1, next) == 1 && BinaryRelations::lt(1, next) == 0;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0462", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    string testDescr = "Distinct count matches the public groups and their in-place ordering";
    TestCommonTools::consolePrintTestApiStart(462, testDescr);
    double epsilon = mXparser::getEpsilon();
    std::initializer_list<double> values = {3, 1 + 1.5 * epsilon, 1, 1 + 0.75 * epsilon, 3, -0.0, 0.0};
    testResult = true;
    for (int mode = 0; mode < 2; mode++) {
        if (mode == 0) mXparser::setEpsilonComparison();
        else mXparser::setExactComparison();
        ArrayPtr<double> grouped = cancelArray<double>(values);
        ArrayPtr<double> counted = cancelArray<double>(values);
        int expected = NumberTheory::getDistValues(grouped, false)->rows;
        testResult &= NumberTheory::numberOfDistValues(counted) == expected;
        for (int i = 0; i < grouped->length; i++)
            testResult &= (*grouped)(i) == (*counted)(i) && std::signbit((*grouped)(i)) == std::signbit((*counted)(i));
    }
    mXparser::setEpsilonComparison();
    const ArrayPtr<double> nanValues = cancelArray<double>({Double::NaN, 1});
    testResult &= Double::isNaN(NumberTheory::numberOfDistValues(nanValues));
    {
        CancelDomain domain;
        mXparser::cancelCalculation(domain.id);
        testResult &= Double::isNaN(NumberTheory::numberOfDistValuesWithCancel(cancelArray<double>(values), domain.id));
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0463", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Definition headers preserve names, parameter order and diagnostics";
    TestCommonTools::consolePrintTestApiStart(463, testDescr);
    const char *definitions[] = {"f(x,y)=x+2*y+offset", "f(x, y) = x+2*y+offset", " f ( x , y ) = x+2*y+offset ", "f(α,β)=α+2*β+offset", "f(x1,_y)=x1+2*_y+offset"};
    testResult = true;
    for (const char *definition : definitions) {
        FunctionPtr f = new_Function(definition, new_Constant("offset", 4));
        testResult &= *f->getFunctionName() == UTF("f") && f->getParametersNumber() == 2
                && f->checkSyntax() && f->calculate(3.0, 7.0) == 21;
    }
    FunctionPtr renamed = new_Function("f(x,y)=x+2*y");
    renamed->setFunction(S("g(a,b)=a+2*b"));
    testResult &= *renamed->getFunctionName() == UTF("g") && renamed->checkSyntax() && renamed->calculate(3.0, 7.0) == 17;
    FunctionPtr broken = new_Function("f(x,,y)=x+y");
    testResult &= !broken->checkSyntax() && !broken->getErrorMessage()->empty();
    ArgumentPtr argument = new_Argument("value_1=2+3");
    ConstantPtr constant = new_Constant("bias_1=2+3");
    ConstantPtr unit = new_Constant("[bias]=2+3");
    testResult &= *argument->getArgumentName() == UTF("value_1") && argument->getArgumentValue() == 5;
    testResult &= *constant->getConstantName() == UTF("bias_1") && constant->getConstantValue() == 5;
    testResult &= *unit->getConstantName() == UTF("[bias]") && unit->getConstantValue() == 5;
    RecursiveArgumentPtr recursive = new_RecursiveArgument("rec(n)=rec(n-1)+n");
    recursive->addBaseCase(0, 0);
    testResult &= *recursive->getArgumentName() == UTF("rec") && recursive->checkSyntax() && recursive->getArgumentValue(4) == 10;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0464", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "A shared dependency invalidates both paths through a diamond";
    TestCommonTools::consolePrintTestApiStart(464, testDescr);
    ConstantPtr shared = new_Constant("sharedValue", 2);
    FunctionPtr left = new_Function("left(x)=x+sharedValue", shared);
    FunctionPtr right = new_Function("right(x)=x*sharedValue", shared);
    ExpressionPtr e = new_Expression("left(3)+right(4)", left, right);
    bool testResult = e->calculate() == 13 && e->getSyntaxStatus();
    shared->setConstantValue(3);
    testResult &= e->getSyntaxStatus() && e->calculate() == 18;
    shared->setConstantName("renamedValue");
    testResult &= !e->getSyntaxStatus() && Double::isNaN(e->calculate());
    shared->setConstantName("sharedValue");
    testResult &= e->calculate() == 18 && e->getSyntaxStatus();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0465", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Numeric tokens retain decimal stream conversion bits in the native tokenizer";
    TestCommonTools::consolePrintTestApiStart(465, testDescr);
    const char *inputs[] = {"0", "-0", "(+00)", "-999999999999999", "1000000000000000", "9007199254740993",
                            "000000000000001", "0.1", "-2.5e-10", "1e308", "2x+003", "x*-0"};
    bool testResult = true;
    ArgumentPtr x = new_Argument("x", 2.0);
    for (const char *input : inputs) {
        bool found = false;
        ExpressionPtr e = new_Expression(input, x);
        ListPtr<TokenPtr> tokens = e->getCopyOfInitialTokens();
        for (const TokenPtr &token : *tokens) {
            if (token->tokenTypeId != ParserSymbol::NUMBER_TYPE_ID) continue;
            double expected = Double::parseDouble(token->tokenStr);
            std::uint64_t expectedBits = 0, actualBits = 0;
            std::memcpy(&expectedBits, &expected, sizeof(expected));
            std::memcpy(&actualBits, &token->tokenValue, sizeof(token->tokenValue));
            testResult &= expectedBits == actualBits;
            found = true;
        }
        testResult &= found;
    }
    {
        struct OffsetNumberFacet : std::num_get<Char> {
            iter_type do_get(iter_type begin, iter_type end, std::ios_base &stream,
                             std::ios_base::iostate &state, double &value) const override {
                iter_type current = std::num_get<Char>::do_get(begin, end, stream, state, value);
                value += 1000;
                return current;
            }
        };
        struct RestoreLocale {
            LocalePtr original = SystemUtils::classicLocale;
            std::locale value = *original;
            ~RestoreLocale() {
                *original = value;
                SystemUtils::classicLocale = original;
            }
        } restore;
        std::locale custom(std::locale::classic(), new OffsetNumberFacet);
        SystemUtils::classicLocale = std::make_shared<std::locale>(custom);
        ListPtr<TokenPtr> replacement = new_Expression("17")->getCopyOfInitialTokens();
        testResult &= replacement->size() == 1 && replacement->getRef(0)->tokenValue == 1017;
        SystemUtils::classicLocale = restore.original;
        *SystemUtils::classicLocale = custom;
        ListPtr<TokenPtr> edited = new_Expression("17")->getCopyOfInitialTokens();
        testResult &= edited->size() == 1 && edited->getRef(0)->tokenValue == 1017;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0466", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Canonical integer powers and exact quotients preserve edge cases";
    TestCommonTools::consolePrintTestApiStart(466, testDescr);
    mXparser::enableCanonicalRounding();
    bool testResult = MathFunctions::power(-3, 2) == 9
            && MathFunctions::power(-3, 3) == -27 && MathFunctions::power(3, 4) == 81
            && MathFunctions::power(16777216, 2) == 281474976710656.0
            && MathFunctions::power(-65536, 3) == -281474976710656.0
            && MathFunctions::power(4096, 4) == 281474976710656.0
            && MathFunctions::power(0.5, 3) == 0.125 && MathFunctions::power(2, -3) == 0.125
            && MathFunctions::power(-0.0, 3) == 0 && std::signbit(MathFunctions::power(-0.0, 3))
            && MathFunctions::div(-20, 4) == -5 && MathFunctions::div(67108864, 2) == 33554432
            && MathFunctions::div(21, 4) == 5.25 && Double::isNaN(MathFunctions::div(1, 0));
    mXparser::disableCanonicalRounding();
    testResult &= MathFunctions::div(-0.0, 4) == 0 && std::signbit(MathFunctions::div(-0.0, 4))
            && MathFunctions::power(-3, 3) == -27;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0467", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Syntax validation keeps the first ordinal duplicate after a keyword change";
    TestCommonTools::consolePrintTestApiStart(467, testDescr);
    bool testResult = new_Expression("1+2")->checkSyntax() && new_Expression("sin(1)")->checkSyntax();
    {
        struct RestoreKeywords {
            ~RestoreKeywords() { mXparser::unmodifyAllBuiltinTokens(); }
        } restore;
        mXparser::modifyBuiltinToken("sin", "cos");
        mXparser::modifyBuiltinToken("tan", "abs");
        ExpressionPtr expression = new_Expression("1+2");
        testResult &= !expression->checkSyntax() && expression->getErrorMessage()->find(UTF("'abs'")) != String::npos;
    }
    testResult &= new_Expression("sin(1)")->checkSyntax();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0468", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Trigonometry uses the first live special interval and its inclusive boundaries";
    TestCommonTools::consolePrintTestApiStart(468, testDescr);
    mXparser::enableSpecialCases();
    auto &values = SpecialValueTrigonometric::valuesListTrig;
    // Keep the fixtures outside the domains that populate the inverse tables.
    auto first = new_SpecialValueTrigonometric(32, 123, 0, 0, 0, 0, 0);
    auto second = new_SpecialValueTrigonometric(32, 456, 0, 0, 0, 0, 0);
    bool testResult;
    {
        struct RestoreIntervals {
            SpecialValueTrigonometricPtr previousFirst = SpecialValueTrigonometric::valuesListTrig[0];
            SpecialValueTrigonometricPtr previousSecond = SpecialValueTrigonometric::valuesListTrig[1];
            ~RestoreIntervals() {
                SpecialValueTrigonometric::valuesListTrig[0] = previousFirst;
                SpecialValueTrigonometric::valuesListTrig[1] = previousSecond;
                mXparser::enableSpecialCases();
            }
        } restore;
        first->xradFrom = second->xradFrom = 100;
        first->xradTo = second->xradTo = 101;
        values[0] = first;
        values[1] = second;
        testResult = SpecialValueTrigonometric::getSpecialValueTrigonometric(100) == first
                && SpecialValueTrigonometric::getSpecialValueTrigonometric(101) == first
                && MathFunctions::sin(100) == 123;
        first->xradFrom = 100.5;
        testResult &= MathFunctions::sin(100) == 456;
        mXparser::disableSpecialCases();
        volatile double ordinaryAngle = 100;
        testResult &= MathFunctions::sin(100) == std::sin(ordinaryAngle);
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0469", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "ULP rounding preserves exact nonzero integers and rounds fractions";
    TestCommonTools::consolePrintTestApiStart(469, testDescr);
    mXparser::enableUlpRounding();
    ArgumentPtr x = new_Argument("x", 17);
    ArgumentPtr y = new_Argument("y", 7);
    ExpressionPtr expression = new_Expression("x+3*y", x, y);
    bool testResult = expression->calculate() == 38
            && MathFunctions::roundWithCancel(-67108864, 8, 0) == -67108864
            && MathFunctions::roundWithCancel(67108865, 0, 0) == 67108865
            && MathFunctions::roundWithCancel(-1.125, 2, 0) == -1.13;
    x->setArgumentValue(-25);
    testResult &= expression->calculate() == -4;
    mXparser::disableUlpRounding();
    testResult &= expression->calculate() == -4;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0470", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Mode keeps frequency ties, input ordering and the custom epsilon path";
    TestCommonTools::consolePrintTestApiStart(470, testDescr);
    ArrayPtr<double> ties = new_double(4);
    (*ties)(0) = 5;
    (*ties)(1) = 3;
    (*ties)(2) = 3;
    (*ties)(3) = 5;
    ArrayPtr<double> three = new_double(3);
    (*three)(0) = 2;
    (*three)(1) = 1;
    (*three)(2) = 3;
    bool testResult = Statistics::mode(ties) == 5 && (*ties)(0) == 3 && (*ties)(1) == 3
            && (*ties)(2) == 5 && (*ties)(3) == 5 && Statistics::mode(three) == 2;
    mXparser::setEpsilonComparison();
    mXparser::setEpsilon(1.5);
    {
        struct ResetEpsilon {
            ~ResetEpsilon() { mXparser::setDefaultEpsilon(); }
        } reset;
        const double input[] = {8, 4, 5.4, 1, 7.5};
        ArrayPtr<double> values = new_double(5);
        ArrayPtr<double> reference = new_double(5);
        for (int i = 0; i < 5; i++) (*values)(i) = (*reference)(i) = input[i];
        double expected = (*NumberTheory::getDistValues(reference, true))(0, 0);
        testResult &= Statistics::mode(values) == expected;
        for (int i = 0; i < 5; i++) testResult &= (*values)(i) == (*reference)(i);
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0471", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Lazy conditions preserve nested branch order across repeated calculations";
    TestCommonTools::consolePrintTestApiStart(471, testDescr);
    ArgumentPtr x = new_Argument("x", 3);
    ExpressionPtr expression = new_Expression("if(x>0,iff(x>2,x+4,x>0,x-4),2*x)", x);
    bool testResult = expression->calculate() == 7;
    x->setArgumentValue(1);
    testResult &= expression->calculate() == -3;
    x->setArgumentValue(-2);
    testResult &= expression->calculate(new_CalcStepsRegister()) == -4;
    expression->setExpressionString("iff(x>0,x^2,x<0,if(x<-1,5,9))");
    testResult &= expression->calculate() == 5;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0472", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Canonical rounding preserves short and high-precision fractions";
    TestCommonTools::consolePrintTestApiStart(472, testDescr);
    mXparser::enableCanonicalRounding();
    mXparser::disableUlpRounding();
    mXparser::disableAlmostIntRounding();
    ArgumentPtr x = new_Argument("x", 0.25);
    ArgumentPtr y = new_Argument("y", -0.125);
    ExpressionPtr expression = new_Expression("x+y", x, y);
    bool testResult = expression->calculate() == 0.125
            && MathFunctions::plus(0.25, 0.5) == 0.75
            && MathFunctions::minus(-2.75, -0.5) == -2.25
            && MathFunctions::multiply(-1.25, 0.75) == -0.9375
            && MathFunctions::lengthRound(0.0009765625) == 0.0009765625
            && MathFunctions::fractionalPartLength(0.0009765625) == 10
            && MathFunctions::fractionalPartLength(0.12345678912345) >= 11
            && MathFunctions::lengthRound(0.12345678912345) == 0.12345678912345
            && MathFunctions::lengthRound(-0.0) == 0.0
            && std::signbit(MathFunctions::lengthRound(-0.0));
    x->setArgumentValue(-1024.125);
    y->setArgumentValue(0.25);
    testResult &= expression->calculate() == -1023.875;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0473", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Decimal digit counts preserve strict powers-of-ten boundaries";
    TestCommonTools::consolePrintTestApiStart(473, testDescr);
    const int fractionalPlaces[] = {1, 2, 10, 16, 20, 49, 50, 100, 200, 308, 322};
    const double fractionalThresholds[] = {1e-1, 1e-2, 1e-10, 1e-16, 1e-20, 1e-49, 1e-50, 1e-100, 1e-200, 1e-308, 1e-322};
    bool testResult = MathFunctions::decimalDigitsBefore(-0.0) == 322
            && MathFunctions::decimalDigitsBefore(std::numeric_limits<double>::denorm_min()) == 322
            && MathFunctions::decimalDigitsBefore(Double::NaN) == -1
            && MathFunctions::decimalDigitsBefore(Double::NEGATIVE_INFINITY) == -1
            && NumberTheory::numberOfDigits(-0.0) == 1
            && Double::isNaN(NumberTheory::numberOfDigits(Double::NaN))
            && NumberTheory::numberOfDigits(Double::NEGATIVE_INFINITY) == Double::POSITIVE_INFINITY;
    for (size_t i = 0; i < std::size(fractionalPlaces); i++) {
        double threshold = fractionalThresholds[i];
        int places = fractionalPlaces[i];
        testResult &= MathFunctions::decimalDigitsBefore(std::nextafter(threshold, 0.0)) == places
                && MathFunctions::decimalDigitsBefore(-threshold) == places - 1
                && MathFunctions::decimalDigitsBefore(std::nextafter(threshold, Double::POSITIVE_INFINITY)) == places - 1;
    }
    const int integerPlaces[] = {1, 2, 10, 16, 20, 49, 50, 100};
    const double integerThresholds[] = {1e1, 1e2, 1e10, 1e16, 1e20, 1e49, 1e50, 1e100};
    for (size_t i = 0; i < std::size(integerPlaces); i++) {
        double threshold = integerThresholds[i];
        int places = integerPlaces[i];
        testResult &= NumberTheory::numberOfDigits(std::nextafter(threshold, 0.0)) == places
                && NumberTheory::numberOfDigits(-threshold) == places + 1
                && NumberTheory::numberOfDigits(std::nextafter(threshold, Double::POSITIVE_INFINITY)) == places + 1;
    }
    // C++ historically saturates at 309 digits starting at 1e200.
    testResult &= NumberTheory::numberOfDigits(std::nextafter(1e200, 0.0)) == 200
            && NumberTheory::numberOfDigits(-1e200) == 309
            && NumberTheory::numberOfDigits(std::nextafter(1e200, Double::POSITIVE_INFINITY)) == 309
            && NumberTheory::numberOfDigits(std::nextafter(1e308, 0.0)) == 309
            && NumberTheory::numberOfDigits(-1e308) == 309
            && NumberTheory::numberOfDigits(std::nextafter(1e308, Double::POSITIVE_INFINITY)) == 309;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0474", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Textual integer argument definitions preserve the trial calculation contract";
    TestCommonTools::consolePrintTestApiStart(474, testDescr);
    ArgumentPtr literal = new_Argument("x=000000005");
    ArgumentPtr dependent = new_Argument("y=2*x+1", literal);
    ArgumentPtr forced = new_Argument("z=5", true);
    bool testResult = literal->getArgumentType() == Argument::FREE_ARGUMENT && literal->getArgumentValue() == 5
            && dependent->getArgumentType() == Argument::DEPENDENT_ARGUMENT && dependent->getArgumentValue() == 11
            && forced->getArgumentType() == Argument::DEPENDENT_ARGUMENT && forced->getArgumentValue() == 5;

    mXparser::cancelCurrentCalculation();
    ArgumentPtr cancelled;
    {
        CancelFinally reset{[] { mXparser::resetCancelCurrentCalculationFlag(); }};
        cancelled = new_Argument("x=5");
    }
    testResult &= cancelled->getArgumentType() == Argument::DEPENDENT_ARGUMENT && cancelled->getArgumentValue() == 5;

    const ListPtr<KeyWordPtr> keywords = mXparser::getKeyWords();
    for (const KeyWordPtr &keyword : *keywords) {
        if (*keyword->wordString != SC("sin")) continue;
        const String original = *keyword->wordString;
        CancelFinally restore{[&] { *keyword->wordString = original; }};
        *keyword->wordString = SC("cos");
        ArgumentPtr duplicate = new_Argument("x=5");
        testResult &= duplicate->getArgumentType() == Argument::DEPENDENT_ARGUMENT
                && Double::isNaN(duplicate->getArgumentValue());
        break;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

namespace {
namespace mathjson_test {
const String& text(const String& value) { return value; }
const String& text(const StringPtr& value) {
    static const String empty;
    return value ? *value : empty;
}
const wchar_t* text(const wchar_t* value) { return value; }
}

template<class T> String mathJsonText(const T& value) { return mathjson_test::text(value); }

template<class A, class B> bool mathJsonEqual(const A& left, const B& right) {
    return mathJsonText(left) == mathJsonText(right);
}

bool mathJsonStartsWith(const String& text, const String& prefix) {
    return text.compare(0, prefix.size(), prefix) == 0;
}

template<class T> bool mathJsonContains(const T& text, const String& part) {
    return mathJsonText(text).find(part) != String::npos;
}

String mathJsonReplace(String text, const String& oldValue, const String& newValue) {
    auto position = text.find(oldValue);
    if (position != String::npos) text.replace(position, oldValue.size(), newValue);
    return text;
}

template<class... DefinitionTypes>
auto mathJsonDefinitions(const DefinitionTypes&... definitions) {
    auto list = new_List<PrimitiveElementPtr>();
    (list->add(std::static_pointer_cast<PrimitiveElement>(definitions)), ...);
    return list;
}

template<class Text, class... Definitions>
auto mathJsonImport(const Text& json, const Definitions&... definitions) {
    return MathJSON::importExpression(json, definitions...);
}

template<class Text, class... Definitions>
auto mathJsonImportWithDiagnostics(const Text& json, const MathJSON::ImportOptionsPtr& options,
                                   const Definitions&... definitions) {
    return MathJSON::importExpressionWithOptions(json, options, definitions...);
}

template<class Text, class... Definitions>
auto mathJsonImportDefinition(const Text& json, const Definitions&... definitions) {
    return MathJSON::importDefinition(json, definitions...);
}

template<class T> bool mathJsonWarning(const MathJSON::ResultPtr<T>& result, std::size_t index, const String& code, const String& path) {
    return index < result->getDiagnostics()->size() && mathJsonEqual(code, result->getDiagnostics()->get(index)->getCode())
            && mathJsonEqual(path, result->getDiagnostics()->get(index)->getPath());
}

template<class T> bool mathJsonError(const MathJSON::ResultPtr<T>& result, const String& code) {
    return !result->isSuccess() && result->getValue() == nullptr && result->getDiagnostics()->isEmpty()
        && result->getError() != nullptr && code == *result->getError()->getCode();
}

template<class T> T mathJsonValue(const MathJSON::ResultPtr<T>& result) {
    if (!result->isSuccess()) {
        INFO(UTF16toUTF8(*result->getError()->getCode()) + ": " + UTF16toUTF8(*result->getError()->getMessage()));
        REQUIRE(result->isSuccess());
    }
    return result->getValue();
}

std::uint64_t mathJsonBits(double value) {
    static_assert(sizeof(double) == sizeof(std::uint64_t));
    std::uint64_t bits;
    std::memcpy(&bits, &value, sizeof(bits));
    return bits;
}

double mathJsonFromBits(std::uint64_t bits) {
    double value;
    std::memcpy(&value, &bits, sizeof(value));
    return value;
}

template<class Action> struct MathJsonCleanup {
    Action action;
    ~MathJsonCleanup() { action(); }
};

template<class Action> MathJsonCleanup<Action> mathJsonOnExit(Action action) { return {std::move(action)}; }
}

TEST_CASE("testApi0475", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON expression round trip and exact exported operator binding";
    TestCommonTools::consolePrintTestApiStart(475, testDescr);
    const std::vector<std::vector<String>> examples = {
            {L"x+2*3", L"[\"Add\",\"x\",[\"Multiply\",2,3]]"},
            {L"2^3!", L"[\"Factorial\",[\"Power\",2,3]]"},
            {L"2^(3!)", L"[\"Power\",2,[\"Factorial\",3]]"},
            {L"2^3!+2^-x", L"[\"Add\",[\"Power\",2,[\"Factorial\",3]],[\"Power\",2,[\"Negate\",\"x\"]]]"},
            {L"2^-x^2", L"[\"Power\",2,[\"Negate\",[\"Power\",\"x\",2]]]"},
            {L"-2^2", L"[\"Power\",-2,2]"},
            {L"-x^2", L"[\"Negate\",[\"Power\",\"x\",2]]"},
            {L"(-x)^2", L"[\"Power\",[\"Negate\",\"x\"],2]"},
            {L"-2_1_3^2", L"[\"Negate\",[\"Power\",[\"Rational\",7,3],2]]"},
            {L"h.ff", L"255"},
            {L"2x", L"[\"Multiply\",2,\"x\"]"}
    };
    bool testResult = true;
    for (const auto& example : examples) {
        ArgumentPtr originalX = new_Argument(L"x", 1);
        ExpressionPtr original = new_Expression(example[0], originalX);
        double expected = original->calculate();
        String exported = mathJsonText(original->getExpressionAsMathJSON());
        ExpressionPtr restored = mathJsonValue(mathJsonImport(exported, new_Argument(L"x", 1)));
        double received = restored->calculate();
        testResult &= mathJsonEqual(example[1], exported) && std::isfinite(expected);
        if (mathJsonEqual(example[0], L"-2_1_3^2")) {
            // A fraction is one token before export and an evaluated division after import.
            double mathematical = -49.0 / 9.0;
            testResult &= std::abs(expected - mathematical) <= 2e-14
                    && std::abs(received - mathematical) <= 2e-14;
            mXparser::disableUlpRounding();
            mXparser::disableCanonicalRounding();
            mXparser::disableAlmostIntRounding();
            {
                const auto restore = mathJsonOnExit([&] {
                    mXparser::enableUlpRounding();
                    mXparser::enableCanonicalRounding();
                    mXparser::enableAlmostIntRounding();
                });
                testResult &= original->calculate() == restored->calculate();
            }
        } else testResult &= expected == received;
        mXparser::consolePrintln(example[0] + L" -> " + exported + L" -> " + std::to_wstring(received));
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0476", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON imports fixed reference results without external evaluation";
    TestCommonTools::consolePrintTestApiStart(476, testDescr);
    std::vector<String> inputs = {
        L"[\"Add\",2,3,4]", L"[\"Subtract\",7,2]", L"[\"Multiply\",2,3,4]", L"[\"Divide\",1,2]",
        L"[\"Rational\",2,3]", L"[\"Square\",4]", L"[\"Negate\",2]", L"[\"Abs\",-2]",
        L"[\"Sqrt\",4]", L"[\"Ln\",1]", L"[\"Log\",8,2]", L"[\"Root\",27,3]",
        L"[\"Floor\",2.8]", L"[\"Ceil\",2.2]", L"{\"fn\":[\"Power\",2,[\"Factorial\",3]],\"comment\":\"ignored\"}",
        L"[\"If\",[\"LessEqual\",2,2],4,9]", L"[\"If\",\"False\",4,9]",
        L"[\"Sum\",[\"Power\",\"i\",2],[\"Limits\",\"i\",1,3]]",
        L"[\"Sum\",[\"Power\",\"i\",2],[\"Element\",\"i\",[\"Range\",1,3]]]",
        L"[\"Product\",\"i\",[\"Limits\",\"i\",1,3]]", L"\"Pi\"", L"\"ExponentialE\""
    };
    std::vector<double> expected = {9, 5, 24, 0.5, 2.0 / 3, 16, -2, 2, 2, 0, 3, 3, 2, 3, 64,
            4, 9, 14, 14, 6, MathConstants::PI, MathConstants::E};
    bool testResult = true;
    for (std::size_t i = 0; i < inputs.size(); i++) {
        double received = mathJsonValue(mathJsonImport(inputs[i]))->calculate();
        double tolerance = i == 4 ? 1e-14 : 0;
        testResult &= std::isfinite(received) && std::abs(expected[i] - received) <= tolerance;
        mXparser::consolePrintln(inputs[i] + L" -> " + std::to_wstring(received));
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0477", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON declarations and a Block with direct recursion";
    TestCommonTools::consolePrintTestApiStart(477, testDescr);
    String block = L"[\"Block\",[\"Declare\",\"x\",{\"dict\":{\"value\":5}}],"
            L"[\"Declare\",\"k\",[\"Dictionary\",[\"KeyValuePair\",\"value\",2],[\"KeyValuePair\",\"constant\",\"True\"]]],"
            L"[\"DefineFunction\",\"fact\",[\"Function\",[\"If\",[\"LessEqual\",\"n\",1],1,"
            L"[\"Multiply\",\"n\",[\"fact\",[\"Subtract\",\"n\",1]]]],\"n\"]],[\"Add\",\"k\",[\"fact\",\"x\"]]]";
    ExpressionPtr imported = mathJsonValue(mathJsonImport(block));
    double importedResult = imported->calculate();
    String exported = mathJsonText(MathJSON::exportProgram(imported));
    ExpressionPtr restored = mathJsonValue(mathJsonImport(exported));
    FunctionPtr recursion = imported->getFunction(L"fact");
    PrimitiveElementPtr declared = mathJsonValue(mathJsonImportDefinition(MathJSON::exportDefinition(imported->getConstant(L"k"))));
    PrimitiveElementPtr function = mathJsonValue(mathJsonImportDefinition(MathJSON::exportDefinition(recursion)));
    bool testResult = importedResult == 122 && restored->calculate() == importedResult
            && std::dynamic_pointer_cast<Constant>(declared) && std::static_pointer_cast<Constant>(declared)->getConstantValue() == 2
            && std::dynamic_pointer_cast<Function>(function) && std::static_pointer_cast<Function>(function)->calculate(5) == 120
            && static_cast<const Function&>(*recursion).getFunction(0) == recursion;
    String ordered = L"[\"Block\",[\"DefineFunction\",\"orderedF\",[\"Function\",[\"Subtract\",\"z\",\"a\"],\"z\",\"a\"]],[\"orderedF\",8,3]]";
    auto orderedModel = mathJsonImport(ordered);
    testResult &= orderedModel->isSuccess() && orderedModel->getValue()->calculate() == 5
            && mathJsonEqual(ordered, MathJSON::exportProgram(orderedModel->getValue()));
    auto unorderedAttributes = mathJsonImportDefinition(
            L"[\"Declare\",\"valueX\",{\"dict\":{\"badZ\":0,\"badA\":0,\"value\":2}}]");
    testResult &= mathJsonError(unorderedAttributes, L"INVALID_SHAPE")
            && mathJsonEqual(L"/2/dict/badZ", unorderedAttributes->getError()->getPath());
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0478", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON keeps caller bindings live and honours local and lazy evaluation";
    TestCommonTools::consolePrintTestApiStart(478, testDescr);
    ArgumentPtr x = new_Argument(L"x", 0);
    ExpressionPtr guarded = mathJsonValue(mathJsonImport(
            L"[\"If\",[\"Equal\",\"x\",0],7,[\"Divide\",1,\"x\"]]", x));
    bool testResult = guarded->getArgument(L"x") == x && guarded->calculate() == 7;
    x->setArgumentValue(4);
    testResult &= guarded->calculate() == 0.25;
    ExpressionPtr open = mathJsonValue(mathJsonImport(L"\"openName\""));
    testResult &= open->getArgumentsNumber() == 0;
    open->addArguments(new_Argument(L"openName", 3));
    testResult &= open->calculate() == 3;
    ExpressionPtr sum = new_Expression(L"sum(i,1,2,sum(j,1,2,i+j))");
    ExpressionPtr restored = mathJsonValue(mathJsonImport(sum->getExpressionAsMathJSON()));
    testResult &= sum->calculate() == 12 && restored->calculate() == 12;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0479", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON native double conversion and optional projections";
    TestCommonTools::consolePrintTestApiStart(479, testDescr);
    bool testResult = mathJsonValue(mathJsonImport(L"{\"num\":\"9007199254740992\"}"))->calculate() == 9007199254740992.0;
    PrimitiveElementPtr negativeZero = mathJsonValue(mathJsonImportDefinition(
            L"[\"Declare\",\"z\",{\"dict\":{\"value\":{\"num\":\"-0\"}}}]"));
    testResult &= mathJsonBits(std::static_pointer_cast<Argument>(negativeZero)->getArgumentValue()) == UINT64_C(0x8000000000000000);
    ExpressionPtr subnormal = mathJsonValue(mathJsonImport(L"{\"num\":\"5e-324\"}"));
    testResult &= mathJsonBits(subnormal->getCopyOfInitialTokens()->get(0)->tokenValue) == 1;
    std::vector<String> roundedInputs = {L"9007199254740993", L"{\"num\":\"9007199254740995\"}", L"-9007199254740993"};
    double roundedValues[] = {9007199254740992.0, 9007199254740996.0, -9007199254740992.0};
    for (std::size_t i = 0; i < roundedInputs.size(); i++) {
        auto rounded = mathJsonImport(roundedInputs[i]);
        testResult &= rounded->isSuccess() && rounded->getDiagnostics()->isEmpty()
                && rounded->getValue()->calculate() == roundedValues[i];
    }
    auto roundedDefinition = mathJsonImportDefinition(
            L"[\"Declare\",\"largeValue\",{\"dict\":{\"value\":9007199254740993}}]");
    testResult &= roundedDefinition->isSuccess()
            && std::static_pointer_cast<Argument>(roundedDefinition->getValue())->getArgumentValue() == roundedValues[0];
    std::vector<String> roundedSources = {L"9007199254740993", L"9007199254740995", L"h.20000000000001"};
    double expectedExports[] = {9007199254740992.0, 9007199254740996.0, 9007199254740992.0};
    for (std::size_t i = 0; i < roundedSources.size(); i++) {
        ExpressionPtr original = new_Expression(roundedSources[i]);
        auto exported = MathJSON::exportExpressionWithDiagnostics(original);
        testResult &= exported->isSuccess() && original->calculate() == expectedExports[i];
        if (exported->isSuccess()) {
            auto restored = mathJsonImport(exported->getValue());
            testResult &= restored->isSuccess() && restored->getValue()->calculate() == expectedExports[i];
        }
    }
    std::vector<String> inputs = {L"{\"num\":\"0.(3)\"}", L"{\"num\":\"0.1(6)e1\"}", L"\"-1.(6)\"", L"{\"num\":\"0.(9)\"}"};
    std::vector<double> expected = {1.0 / 3, 5.0 / 3, -5.0 / 3, 1};
    for (std::size_t i = 0; i < inputs.size(); i++) {
        auto result = mathJsonImport(inputs[i]);
        testResult &= result->isSuccess() && std::abs(result->getValue()->calculate() - expected[i]) <= 1e-14
                && result->getDiagnostics()->isEmpty();
    }
    auto quantity = mathJsonImportWithDiagnostics(L"[\"Quantity\",2,{\"str\":\"km\"}]",
            MathJSON::ImportOptions::defaults()->withKilometresAsScalar(true));
    testResult &= quantity->isSuccess() && quantity->getValue()->calculate() == 2000
            && quantity->getDiagnostics()->size() == 1 && mathJsonWarning(quantity, 0, L"UNIT_PROJECTED_TO_SCALAR", L"");
    auto periodicDeclaration = mathJsonImportDefinition(
            L"[\"Declare\",\"x\",{\"dict\":{\"value\":{\"num\":\"0.(3)\"}}}]");
    testResult &= periodicDeclaration->isSuccess() && periodicDeclaration->getDiagnostics()->isEmpty()
            && std::dynamic_pointer_cast<Argument>(periodicDeclaration->getValue())->getArgumentValue() == 1.0 / 3;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0480", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON rejects unsupported forms and points to the original input";
    TestCommonTools::consolePrintTestApiStart(480, testDescr);
    const std::vector<std::vector<String>> cases = {
            {L"[\"Rational\",1,0]", L"UNSUPPORTED_NUMBER", L"/2"},
            {L"1e400", L"UNSUPPORTED_NUMBER", L""},
            {L"[\"List\",0]", L"UNSUPPORTED_NODE", L""},
            {L"[\"Add\",1,]", L"INVALID_JSON", L"/2"},
            {L"{\"num\":\"2\",\"num\":\"3\"}", L"INVALID_JSON", L"/num"},
            {L"{\"sym\":\"\\uD800\"}", L"INVALID_JSON", L"/sym"},
            {L"[\"Add\",[\"List\",1,0],2]", L"UNSUPPORTED_NODE", L"/1"}
    };
    bool testResult = true;
    for (const auto& example : cases) {
        auto rejected = mathJsonImport(example[0]);
        auto error = rejected->getError();
        String status = error == nullptr ? L"success" : mathJsonText(error->getCode()) + L" at " + mathJsonText(error->getPath());
        mXparser::consolePrintln(example[0] + L" -> " + status);
        testResult &= mathJsonError(rejected, example[1]) && mathJsonEqual(example[2], mathJsonText(error->getPath()));
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0481", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON rejects stateful or non-exchangeable source without evaluating it";
    TestCommonTools::consolePrintTestApiStart(481, testDescr);
    const String overflow = L"1797693134862315808" + String(290, L'0') + L".5";
    const String oversizedName(300, L'z');
    const std::vector<std::vector<String>> cases = {
            {L"1_0", L"UNSUPPORTED_NUMBER"},
            {L"x??1", L"UNSUPPORTED_NODE"},
            {oversizedName, L"RESOURCE_LIMIT"}, {L"[" + oversizedName + L"]", L"RESOURCE_LIMIT"},
            {L"sum(i,1,3,sum(i,1,2,i)+i)", L"UNSUPPORTED_BINDING"},
            {L"sum(i,1,3,i,2)", L"UNSUPPORTED_DOMAIN"}
    };
    bool testResult = true;
    for (const auto& example : cases) {
        ExpressionPtr expression = new_Expression(example[0], new_Argument(L"x", 1));
        testResult &= mathJsonError(MathJSON::exportExpressionWithDiagnostics(expression), example[1]);
    }
    for (const String& literal : std::vector<String>{L"1e400", overflow, L"-" + overflow}) {
        ExpressionPtr original = new_Expression(literal);
        double nativeValue = original->getCopyOfInitialTokens()->get(0)->tokenValue;
        auto exported = MathJSON::exportExpressionWithDiagnostics(original);
        if (!std::isfinite(nativeValue)) {
            testResult &= mathJsonError(exported, L"UNSUPPORTED_NUMBER");
        } else {
            auto restored = mathJsonImport(exported->getValue());
            testResult &= exported->isSuccess() && restored->isSuccess()
                    && restored->getValue()->calculate() == nativeValue;
        }
    }
    ExpressionPtr underflow = new_Expression(L"1e-400");
    testResult &= underflow->calculate() == 0 && mathJsonEqual(L"0", MathJSON::exportExpression(underflow));
    const String nearMaximum = L"17976931348623157" + String(292, L'0') + L".5";
    auto maximum = MathJSON::exportExpressionWithDiagnostics(new_Expression(nearMaximum.c_str()));
    auto restoredMaximum = MathJSON::importExpression(maximum->getValue());
    testResult &= maximum->isSuccess() && restoredMaximum->isSuccess()
            && restoredMaximum->getValue()->calculate() == (std::numeric_limits<double>::max)();
    const String maximumName = oversizedName.substr(0, 256);
    auto withMaximumName = mathJsonImport((L"\"" + maximumName + L"\"").c_str(), new_Argument(maximumName.c_str(), 7.0));
    testResult &= withMaximumName->isSuccess() && withMaximumName->getValue()->calculate() == 7;
    ArgumentPtr shared = new_Argument(L"shared", 3);
    FunctionPtr f = new_Function(L"modelF", L"shared", mathJsonDefinitions(shared));
    f->setParametersNumber(1);
    ExpressionPtr expression = new_Expression(L"modelF(4)+shared", f, shared);
    testResult &= mathJsonError(MathJSON::exportProgramWithDiagnostics(expression), L"UNSUPPORTED_PROGRAM")
            && shared->getArgumentValue() == 3;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0482", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON preserves negative atoms in conditionals, limits and function calls";
    TestCommonTools::consolePrintTestApiStart(482, testDescr);
    ExpressionPtr conditional = mathJsonValue(mathJsonImport(
            L"[\"If\",[\"Less\",\"x\",0],-1,1]", new_Argument(L"x", -3)));
    ExpressionPtr sum = mathJsonValue(mathJsonImport(L"[\"Sum\",\"i\",[\"Limits\",\"i\",-2,2]]"));
    FunctionPtr function = new_Function(L"f", L"a+b", L"a", L"b");
    ExpressionPtr call = mathJsonValue(mathJsonImport(L"[\"f\",1,-2]", function));
    bool testResult = conditional->calculate() == -1 && sum->calculate() == 0 && call->calculate() == -1;
    testResult &= mathJsonContains(conditional->getExpressionAsMathJSON(), L",-1,");
    testResult &= mathJsonContains(sum->getExpressionAsMathJSON(), L"\"i\",-2,2");
    testResult &= mathJsonEqual(L"[\"f\",1,-2]", call->getExpressionAsMathJSON());
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0483", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON names, lexical scope and changed mXparser vocabulary";
    TestCommonTools::consolePrintTestApiStart(483, testDescr);
    bool testResult = mathJsonValue(mathJsonImport(L"[\"Add\",{\"sym\":\"λ\"},2]", new_Argument(L"λ", 3)))->calculate() == 5;
    auto greek = mathJsonImport(L"[\"Add\",\"`\\u2126`\",{\"sym\":\"\\u1FBE\"}]",
            new_Argument(L"\u03A9", 2), new_Argument(L"\u03B9", 3));
    testResult &= greek->isSuccess() && greek->getValue()->calculate() == 5
            && mathJsonEqual(L"[\"Add\",\"\u03A9\",\"\u03B9\"]", MathJSON::exportExpression(greek->getValue()));
    auto kelvin = mathJsonImport(L"[\"Add\",{\"sym\":\"\\u212AA\"},{\"sym\":\"\\u039A\"}]",
            new_Argument(L"KA", 3), new_Argument(L"\u039A", 7));
    testResult &= kelvin->isSuccess() && kelvin->getValue()->calculate() == 10
            && mathJsonEqual(L"[\"Add\",\"KA\",\"\u039A\"]", MathJSON::exportExpression(kelvin->getValue()));
    String longName;
    for (int i = 0; i < 255; i++) longName.push_back(L'a');
    testResult &= mathJsonError(
            mathJsonImport(L"{\"sym\":\"" + longName + L"e\\u0301\"}"), L"RESOURCE_LIMIT");
    const std::vector<std::vector<String>> cases = {
            {L"{\"fn\":1}", L"INVALID_SHAPE"},
            {L"{\"fn\":[[\"Add\",1,2],3]}", L"INVALID_SHAPE"},
            {L"{\"sym\":\"bad)name\"}", L"INVALID_NAME"},
            {L"{\"sym\":\"cafe\\u0301\"}", L"INVALID_NAME"},
            {L"[\"DefineFunction\",\"f\",[\"Function\",1,\"Ω\",\"\\u2126\"]]", L"NAME_COLLISION"}
    };
    for (const auto& example : cases) {
        bool rejected = mathJsonStartsWith(example[0], L"[\"Declare\"")
                || mathJsonStartsWith(example[0], L"[\"DefineFunction\"")
                ? mathJsonError(mathJsonImportDefinition(example[0]), example[1]) : mathJsonError(mathJsonImport(example[0]), example[1]);
        testResult &= rejected;
    }
    auto local = mathJsonImport(L"[\"Sum\",\"i\",[\"Limits\",\"i\",1,3]]", new_Argument(L"i", 5));
    testResult &= local->isSuccess() && local->getValue()->calculate() == 6 && local->getValue()->getArgument(L"i") == nullptr;
    mXparser::modifyBuiltinToken(Function1Arg::SQRT_STR, S(L"testSqrt"));
    {
        const auto restore = mathJsonOnExit([&] {
            mXparser::unmodifyBuiltinTokens(Function1Arg::SQRT_STR);
        });
        auto renamed = mathJsonImport(L"[\"Sqrt\",4]");
        auto exported = MathJSON::exportExpressionWithDiagnostics(new_Expression(L"testSqrt(4)"));
        testResult &= renamed->isSuccess() && renamed->getValue()->calculate() == 2
                && exported->isSuccess() && mathJsonEqual(L"[\"Sqrt\",4]", exported->getValue());
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0484", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON failed import is atomic and rejects disallowed recursion and shared parameters";
    TestCommonTools::consolePrintTestApiStart(484, testDescr);
    ArgumentPtr x = new_Argument(L"x", 5);
    const auto observers = OwnershipTestAccess::body(x).lock();
    int initialObservers = OwnershipTestAccess::observerSlots(observers);
    String invalid = L"[\"Block\",[\"DefineFunction\",\"f\",[\"Function\",[\"Add\",\"x\",\"a\"],\"a\"]],[\"Rational\",1,0]]";
    bool testResult = mathJsonError(mathJsonImport(invalid, x), L"UNSUPPORTED_NUMBER")
            && OwnershipTestAccess::observerSlots(observers) == initialObservers && x->getArgumentValue() == 5;
    FunctionPtr g = new_Function(L"g", L"x*2", L"x");
    for (const String& source : std::vector<String>{L"x+g(3)", L"g(3)+x"}) {
        auto exported = MathJSON::exportProgramWithDiagnostics(new_Expression(source, x, g));
        auto restored = mathJsonImport(mathJsonText(exported->getValue()));
        testResult &= exported->isSuccess() && restored->isSuccess() && restored->getValue()->calculate() == 11;
    }
    ArgumentPtr shared = new_Argument(L"shared", 3);
    FunctionPtr f = new_Function(L"f", L"shared", mathJsonDefinitions(shared));
    f->setParametersNumber(1);
    for (const String& source : std::vector<String>{L"shared+f(4)", L"f(4)+shared"}) {
        auto rejected = MathJSON::exportProgramWithDiagnostics(new_Expression(source, shared, f));
        auto error = rejected->getError();
        testResult &= mathJsonError(rejected, L"UNSUPPORTED_PROGRAM") && mathJsonText(error->getPath()).empty() && error->getOffset() == -1;
    }
    auto referenced = mathJsonImport(L"[\"Add\",[\"f\",4],\"shared\"]", f, shared);
    testResult &= referenced->isSuccess() && referenced->getValue()->getFunction(L"f") == f
            && referenced->getValue()->getArgument(L"shared") == shared && shared->getArgumentValue() == 3;
    FunctionPtr left = new_Function(L"leftF", L"rightF(a)", L"a");
    FunctionPtr right = new_Function(L"rightF", L"leftF(b)", L"b");
    left->addFunctions(right);
    right->addFunctions(left);
    const auto releaseCycle = mathJsonOnExit([&] {
        left->removeFunctions(right);
        right->removeFunctions(left);
    });
    testResult &= mathJsonError(MathJSON::exportProgramWithDiagnostics(new_Expression(L"leftF(2)", left)), L"UNSUPPORTED_PROGRAM");
    int beforeSuccess = OwnershipTestAccess::observers(observers);
    ExpressionPtr success = mathJsonValue(mathJsonImport(L"[\"Add\",\"x\",1]", x));
    testResult &= success->calculate() == 6 && OwnershipTestAccess::observers(observers) == beforeSuccess + 1;
    x->setArgumentName(L"renamedX");
    testResult &= !success->checkSyntax();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0485", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON declaration round trips, native rounding and diagnostic locations";
    TestCommonTools::consolePrintTestApiStart(485, testDescr);
    std::vector<std::uint64_t> bits = {0ULL, UINT64_C(0x8000000000000000), 1ULL, 0x0010000000000000ULL, 0x43f0000000000000ULL};
    bool testResult = true;
    for (std::uint64_t bitsIn : bits) {
        String exported = mathJsonText(MathJSON::exportDefinition(new_Argument(L"valuex", mathJsonFromBits(bitsIn))));
        ArgumentPtr restored = std::static_pointer_cast<Argument>(mathJsonValue(mathJsonImportDefinition(exported)));
        testResult &= mathJsonBits(restored->getArgumentValue()) == bitsIn;
        if (bitsIn == UINT64_C(0x8000000000000000)) testResult &= mathJsonContains(exported, L"{\"num\":\"-0\"}");
        if (bitsIn == 0x43f0000000000000ULL) testResult &= mathJsonContains(exported, L"{\"num\":");
    }
    std::vector<String> midpoints = {L"1.00000000000000011102230246251565404236316680908203125",
            L"1.00000000000000033306690738754696212708950042724609375"};
    for (std::size_t i = 0; i < midpoints.size(); i++) {
        ArgumentPtr result = std::static_pointer_cast<Argument>(mathJsonValue(mathJsonImportDefinition(L"[\"Declare\",\"valuex\",[\"Dictionary\","
                L"[\"Tuple\",{\"str\":\"value\"},{\"num\":\"" + midpoints[i] + L"\"}]]]")));
        double nativeValue = new_Expression(midpoints[i])->getCopyOfInitialTokens()->get(0)->tokenValue;
        testResult &= result->getArgumentValue() == nativeValue;
    }
    testResult &= mathJsonEqual(L"10", MathJSON::exportExpression(new_Expression(L"b2.1010")));
    testResult &= mathJsonEqual(L"15", MathJSON::exportExpression(new_Expression(L"o.17")));
    testResult &= mathJsonEqual(L"3", MathJSON::exportExpression(new_Expression(L"b1.111")));
    MathJSON::ImportOptionsPtr options = MathJSON::ImportOptions::defaults()->withKilometresAsScalar(true);
    auto projected = mathJsonImportWithDiagnostics(
            L"[\"Quantity\",9007199254740993,{\"str\":\"km\"}]", options);
    ListPtr<MathJSON::DiagnosticPtr> diagnostics = projected->getDiagnostics();
    testResult &= projected->isSuccess() && diagnostics->size() == 1 && mathJsonText(diagnostics->get(0)->getPath()).empty()
            && mathJsonEqual(L"UNIT_PROJECTED_TO_SCALAR", mathJsonText(diagnostics->get(0)->getCode()));
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0486", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON resource bounds and structural rejection";
    TestCommonTools::consolePrintTestApiStart(486, testDescr);
    String deep;
    for (int i = 0; i < 255; i++) deep.append(L"[\"Negate\",");
    deep.push_back(L'1');
    for (int i = 0; i < 255; i++) deep.push_back(L']');
    bool testResult = mathJsonValue(mathJsonImport(deep))->calculate() == -1;
    String many(L"{\"num\":\"0\",\"comment\":[0");
    for (int i = 0; i < 250000; i++) many.append(L",0");
    many.append(L"]}");
    String digits(1025, L'1');
    String name(257, L'x');
    const std::vector<std::vector<String>> cases = {
            {L"[\"Negate\"," + deep + L"]", L"RESOURCE_LIMIT"},
            {many, L"RESOURCE_LIMIT"},
            {L"{\"num\":\"" + digits + L"\"}", L"RESOURCE_LIMIT"},
            {L"\"" + name + L"\"", L"RESOURCE_LIMIT"},
            {L"{\"num\":\"1e9999999999999999999999\"}", L"UNSUPPORTED_NUMBER"},
            {L"\"PositiveInfinity\"", L"UNSUPPORTED_NUMBER"},
            {L"\"NegativeInfinity\"", L"UNSUPPORTED_NUMBER"},
            {L"[\"Rational\",[\"Add\",1,2],3]", L"UNSUPPORTED_NUMBER"}
    };
    for (const auto& example : cases) {
        testResult &= mathJsonError(mathJsonImport(example[0]), example[1]);
    }
    testResult &= mathJsonError(mathJsonImportDefinition(L"[\"Add\",1e400,1]"), L"INVALID_ROOT");
    testResult &= mathJsonError(mathJsonImport(L"{\"num\":\"1(3)\"}"), L"UNSUPPORTED_NUMBER");
    const std::vector<std::vector<String>> unsupported = {
            {L"iff(1=1,2)", L"UNSUPPORTED_NODE"}
    };
    for (const auto& example : unsupported) {
        testResult &= mathJsonError(MathJSON::exportExpressionWithDiagnostics(new_Expression(example[0])), example[1]);
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0487", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON contextual powers in two log calls passed to a user function";
    TestCommonTools::consolePrintTestApiStart(487, testDescr);
    ArgumentPtr originalX = new_Argument(L"x", 1);
    ArgumentPtr importedX = new_Argument(L"x", 1);
    FunctionPtr originalFold = new_Function(L"foldV6", L"a+2*b", L"a", L"b");
    FunctionPtr importedFold = new_Function(L"foldV6", L"a+2*b", L"a", L"b");
    ExpressionPtr original = new_Expression(L"foldV6(log(2^3!,2^-x),log(2^-x,2^3!))", originalX, originalFold);
    String expectedTree = L"[\"foldV6\",[\"Log\",[\"Power\",2,[\"Negate\",\"x\"]],[\"Power\",2,[\"Factorial\",3]]],"
            L"[\"Log\",[\"Factorial\",[\"Power\",2,3]],[\"Power\",2,[\"Negate\",\"x\"]]]]";
    String exported = mathJsonText(MathJSON::exportExpression(original));
    ExpressionPtr imported = mathJsonValue(mathJsonImport(exported, importedX, importedFold));
    bool testResult = mathJsonEqual(expectedTree, exported);
    for (int x : std::vector<int>{1, 3}) {
        originalX->setArgumentValue(x);
        importedX->setArgumentValue(x);
        // The first log has base 64 and the second has base 2^-x.
        double expected = -x / 6.0 - 2 * std::log(40320) / (x * std::log(2));
        double before = original->calculate();
        double after = imported->calculate();
        testResult &= std::abs(before - expected) <= 1e-12 && std::abs(after - before) <= 1e-12;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0488", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON Block combines a constant root degree, recursion, sum and product";
    TestCommonTools::consolePrintTestApiStart(488, testDescr);
    String block = L"[\"Block\","
            L"[\"Declare\",\"grade\",[\"Dictionary\",[\"KeyValuePair\",\"value\",2],[\"KeyValuePair\",\"constant\",\"True\"]]],"
            L"[\"DefineFunction\",\"rootWrap\",[\"Function\",[\"Root\",\"t\",\"grade\"],\"t\"]],"
            L"[\"DefineFunction\",\"series\",[\"Function\",[\"If\",[\"LessEqual\",\"n\",0],0,"
            L"[\"Add\",[\"rootWrap\",[\"Power\",\"n\",2]],[\"series\",[\"Subtract\",\"n\",1]]]],\"n\"]],"
            L"[\"Add\",[\"Sum\",[\"series\",\"j\"],[\"Limits\",\"j\",1,3]],"
            L"[\"Product\",[\"Power\",\"k\",2],[\"Limits\",\"k\",1,2]]]]";
    ExpressionPtr original = mathJsonValue(mathJsonImport(block));
    double before = original->calculate();
    String exported = mathJsonText(MathJSON::exportProgram(original));
    ExpressionPtr restored = mathJsonValue(mathJsonImport(exported));
    // The triangular numbers 1, 3, 6 and the product 1 * 4 give 14.
    bool testResult = before == 14 && restored->calculate() == before && mathJsonEqual(block, exported)
            && restored->getFunction(L"series")->calculate(3) == 6;
    // With first roots the partial sums become 1, 5, 14, while the product stays 4.
    restored->getConstant(L"grade")->setConstantValue(1);
    testResult &= restored->calculate() == 24 && original->calculate() == 14;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0489", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON object-form If combines explicit projections, diagnostics and lazy evaluation";
    TestCommonTools::consolePrintTestApiStart(489, testDescr);
    String json = L"{\"fn\":[\"If\",[\"Equal\",{\"sym\":\"probeX\"},0],"
            L"[\"Add\",[\"Quantity\",{\"num\":\"0.(3)\"},{\"str\":\"km\"}],"
            L"[\"Subtract\",{\"num\":\"9007199254740993\"},{\"num\":\"9007199254740992\"}],[\"Rational\",-2,3]],"
            L"[\"Divide\",1,{\"sym\":\"probeX\"}]],\"comment\":\"offline MathJSON fixture\"}";
    ArgumentPtr probeX = new_Argument(L"probeX", 0);
    MathJSON::ImportOptionsPtr options = MathJSON::ImportOptions::defaults()->withKilometresAsScalar(true);
    auto imported = mathJsonImportWithDiagnostics(json, options, probeX);
    ExpressionPtr expression = mathJsonValue(imported);
    // The integer subtraction becomes zero, leaving 1000/3 - 2/3.
    bool testResult = std::abs(expression->calculate() - 998.0 / 3) <= 1e-12;
    String path = L"/fn/2/1";
    testResult &= imported->getDiagnostics()->size() == 1 && mathJsonWarning(imported, 0, L"UNIT_PROJECTED_TO_SCALAR", path)
            && imported->getDiagnostics()->get(0)->getOffset() == json.find(L"[\"Quantity\"");
    String projected = mathJsonText(MathJSON::exportExpression(expression));
    ArgumentPtr restoredX = new_Argument(L"probeX", 0);
    ExpressionPtr restored = mathJsonValue(mathJsonImport(projected, restoredX));
    testResult &= std::abs(restored->calculate() - 998.0 / 3) <= 1e-12;
    probeX->setArgumentValue(4);
    restoredX->setArgumentValue(4);
    testResult &= expression->calculate() == 0.25 && restored->calculate() == 0.25;
    auto rejected = mathJsonImport(json, probeX);
    auto error = rejected->getError();
    testResult &= mathJsonError(rejected, L"UNSUPPORTED_NODE") && mathJsonEqual(path, mathJsonText(error->getPath()));
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0490", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON renamed built-in inside a user function used with a conditional and powers";
    TestCommonTools::consolePrintTestApiStart(490, testDescr);
    String source = L"if(1<2,kernel(3)+2^(3!),0)";
    String expectedFormula = L"[\"If\",[\"Less\",1,2],[\"Add\",[\"kernel\",3],[\"Power\",2,[\"Factorial\",3]]],0]";
    bool testResult = true;
    mXparser::modifyBuiltinToken(Function1Arg::SQRT_STR, S(L"shiftedSqrt"));
    {
        const auto restore = mathJsonOnExit([&] {
            mXparser::unmodifyBuiltinTokens(Function1Arg::SQRT_STR);
        });
        FunctionPtr kernel = new_Function(L"kernel", L"shiftedSqrt(t^2)+1", L"t");
        ExpressionPtr original = new_Expression(source, kernel);
        String formula = mathJsonText(MathJSON::exportExpression(original));
        testResult &= original->calculate() == 68 && mathJsonEqual(expectedFormula, formula)
                && mathJsonValue(mathJsonImport(formula, kernel))->calculate() == 68;
        auto renamedProgram = MathJSON::exportProgramWithDiagnostics(original);
        auto reimported = mathJsonImport(renamedProgram->getValue());
        testResult &= renamedProgram->isSuccess() && reimported->isSuccess() && reimported->getValue()->calculate() == 68;
        auto renamedImport = mathJsonImport(L"[\"If\",\"False\",[\"Sqrt\",9],4]");
        testResult &= renamedImport->isSuccess() && renamedImport->getValue()->calculate() == 4;
    }
    ExpressionPtr restoredVocabulary = new_Expression(source, new_Function(L"kernel", L"sqrt(t^2)+1", L"t"));
    String block = mathJsonText(MathJSON::exportProgram(restoredVocabulary));
    String expectedBlock = L"[\"Block\",[\"DefineFunction\",\"kernel\","
            L"[\"Function\",[\"Add\",[\"Sqrt\",[\"Power\",\"t\",2]],1],\"t\"]]," + expectedFormula + L"]";
    testResult &= mathJsonEqual(expectedBlock, block) && mathJsonValue(mathJsonImport(block))->calculate() == 68;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0491", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON validates the inactive branch of a Block function with a constant sum limit";
    TestCommonTools::consolePrintTestApiStart(491, testDescr);
    String valid = L"[\"Block\",[\"Declare\",\"steps\",[\"Dictionary\",[\"KeyValuePair\",\"value\",3],"
            L"[\"KeyValuePair\",\"constant\",\"True\"]]],"
            L"[\"DefineFunction\",\"selected\",[\"Function\",[\"If\",[\"GreaterEqual\",\"argT\",0],"
            L"[\"Sum\",[\"Power\",\"i\",2],[\"Limits\",\"i\",1,\"steps\"]],[\"Divide\",1,[\"Rational\",5,5]]],\"argT\"]],"
            L"[\"selected\",3]]";
    ExpressionPtr imported = mathJsonValue(mathJsonImport(valid));
    bool testResult = imported->calculate() == 14 && imported->getFunction(L"selected")->calculate(-1) == 1;
    String zeroDivisor = mathJsonReplace(valid, L"[\"Rational\",5,5]", L"[\"Rational\",0,5]");
    auto conditional = mathJsonImport(zeroDivisor);
    testResult &= conditional->isSuccess() && conditional->getValue()->calculate() == 14
            && std::isnan(conditional->getValue()->getFunction(L"selected")->calculate(-1));
    String invalid = mathJsonReplace(valid, L"[\"Rational\",5,5]", L"[\"Rational\",5,0]");
    auto rejected = mathJsonImport(invalid);
    auto error = rejected->getError();
    testResult &= mathJsonError(rejected, L"UNSUPPORTED_NUMBER") && mathJsonEqual(L"/2/2/1/3/2/2", mathJsonText(error->getPath()))
            && error->getOffset() == invalid.find(L"[\"Rational\",5,0]") + String(L"[\"Rational\",5,").size();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}
TEST_CASE("testApi0492", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON export returns a standard Error node or a typed diagnostic";
    TestCommonTools::consolePrintTestApiStart(492, testDescr);
    ExpressionPtr unsupported = new_Expression(L"x??1", new_Argument(L"x", 2));
    String expected = L"[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:UNSUPPORTED_NODE\"},"
            L"{\"str\":\"Unsupported MathJSON construct\"},{\"str\":\"\"},-1]]";
    String formula = mathJsonText(MathJSON::exportExpression(unsupported));
    auto result = MathJSON::exportExpressionWithDiagnostics(unsupported);
    bool testResult = mathJsonEqual(expected, formula) && mathJsonEqual(expected, unsupported->getExpressionAsMathJSON())
            && mathJsonEqual(expected, MathJSON::exportProgram(unsupported))
            && mathJsonError(result, L"UNSUPPORTED_NODE")
            && mathJsonEqual(L"Unsupported MathJSON construct", mathJsonText(result->getError()->getMessage()));
    String invalidDefinition = L"[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:INVALID_ARGUMENT\"},"
            L"{\"str\":\"Invalid MathJSON conversion argument\"},{\"str\":\"\"},-1]]";
    testResult &= mathJsonEqual(invalidDefinition, MathJSON::exportDefinition(nullptr))
            && mathJsonError(MathJSON::exportDefinitionWithDiagnostics(nullptr), L"INVALID_ARGUMENT")
            && mathJsonError(mathJsonImport(formula), L"INPUT_ERROR");
    ExpressionPtr supported = new_Expression(L"2+3");
    auto exported = MathJSON::exportExpressionWithDiagnostics(supported);
    auto program = MathJSON::exportProgramWithDiagnostics(supported);
    ConstantPtr constant = new_Constant(L"exampleValue", 5);
    auto declaration = MathJSON::exportDefinitionWithDiagnostics(constant);
    testResult &= exported->isSuccess() && exported->getError() == nullptr && exported->getDiagnostics()->isEmpty()
            && mathJsonEqual(L"[\"Add\",2,3]", exported->getValue())
            && program->isSuccess() && mathJsonEqual(MathJSON::exportProgram(supported), program->getValue())
            && declaration->isSuccess() && mathJsonEqual(MathJSON::exportDefinition(constant), declaration->getValue());
    String lexicalError = mathJsonText(MathJSON::exportExpression(new_Expression(L"1+\"")));
    testResult &= mathJsonStartsWith(lexicalError, L"[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:INVALID_MXPARSER_SOURCE\"}")
            && mathJsonContains(lexicalError, L"\\\"") && mathJsonContains(lexicalError, L"\\n")
            && mathJsonError(mathJsonImport(lexicalError), L"INPUT_ERROR");
    String longName(1200, L'z');
    String source = longName + L"(1)";
    ExpressionPtr unknown = new_Expression(source.c_str());
    auto unknownResult = MathJSON::exportExpressionWithDiagnostics(unknown);
    String shortened = mathJsonText(MathJSON::exportExpression(unknown));
    testResult &= mathJsonError(unknownResult, L"RESOURCE_LIMIT")
            && mathJsonError(mathJsonImport(shortened), L"INPUT_ERROR");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0493", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON import returns failures, warnings and usable results without exceptions";
    TestCommonTools::consolePrintTestApiStart(493, testDescr);
    String invalid = L"[\"Add\",[\"Quantity\",2,{\"str\":\"km\"}],[\"Rational\",1,0]]";
    MathJSON::ImportOptionsPtr options = MathJSON::ImportOptions::defaults()->withKilometresAsScalar(true);
    auto failed = mathJsonImportWithDiagnostics(invalid, options);
    bool testResult = mathJsonError(failed, L"UNSUPPORTED_NUMBER")
            && mathJsonEqual(L"/2/2", mathJsonText(failed->getError()->getPath()))
            && failed->getError()->getOffset() == invalid.rfind(L'0');
    String remote = L" {\"fn\":[\"Error\",{\"str\":\"external-error\"}]}";
    auto remoteFailure = mathJsonImportDefinition(remote);
    testResult &= mathJsonError(remoteFailure, L"INPUT_ERROR") && mathJsonText(remoteFailure->getError()->getPath()).empty()
            && remoteFailure->getError()->getOffset() == 1;
    testResult &= mathJsonError(MathJSON::importExpression(StringPtr{}), L"INVALID_ARGUMENT")
            && mathJsonError(mathJsonImportWithDiagnostics(L"1", nullptr), L"INVALID_ARGUMENT")
            && mathJsonError(MathJSON::importDefinition(S(L"1"), ListPtr<PrimitiveElementPtr>{}), L"INVALID_ARGUMENT");
    auto clean = mathJsonImport(L"[\"Add\",2,3]");
    auto projected = mathJsonImportWithDiagnostics(
            L"[\"Quantity\",2,{\"str\":\"km\"}]", options);
    auto definition = mathJsonImportDefinition(
            L"[\"Declare\",\"exampleValue\",{\"dict\":{\"value\":5}}]");
    testResult &= clean->isSuccess() && clean->getError() == nullptr && clean->getValue()->calculate() == 5
            && projected->isSuccess() && projected->getError() == nullptr && projected->getValue()->calculate() == 2000
            && projected->getDiagnostics()->size() == 1
            && mathJsonEqual(L"UNIT_PROJECTED_TO_SCALAR", mathJsonText(projected->getDiagnostics()->get(0)->getCode()))
            && definition->isSuccess() && definition->getError() == nullptr
            && std::dynamic_pointer_cast<Argument>(definition->getValue()) && std::static_pointer_cast<Argument>(definition->getValue())->getArgumentValue() == 5;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0494", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON errors and warnings use the active mXparser StringResources";
    TestCommonTools::consolePrintTestApiStart(494, testDescr);
    std::vector<String> languages = {L"en", L"pl", L"de", L"fr", L"es", L"it", L"pt", L"zh", L"ja", L"ru", L"tr", L"ko", L"cs", L"uk", L"ar", L"nl", L"id", L"vi", L"zh-Hant"};
    std::vector<String> messages = {
            L"Unsupported MathJSON construct", L"Nieobsługiwana konstrukcja MathJSON",
            L"Nicht unterstützte MathJSON-Konstruktion", L"Construction MathJSON non prise en charge",
            L"Construcción MathJSON no admitida", L"Costrutto MathJSON non supportato",
            L"Construção MathJSON não suportada", L"不支持的 MathJSON 结构", L"対応していない MathJSON の構造です。",
            L"Неподдерживаемая конструкция MathJSON",
            L"Desteklenmeyen MathJSON yapısı",
            L"지원되지 않는 MathJSON 구문 요소",
            L"Nepodporovaná konstrukce MathJSON",
            L"Непідтримувана конструкція MathJSON",
            L"بنية MathJSON غير مدعومة",
            L"Niet-ondersteunde MathJSON-constructie",
            L"Konstruksi MathJSON tidak didukung",
            L"Cấu trúc MathJSON không được hỗ trợ",
            L"不支援此 MathJSON 結構"
    };
    std::vector<String> warningMessages = {
            L"Quantity converted to metres", L"Przeliczono wielkość na metry",
            L"Größe in Meter umgerechnet", L"Quantité convertie en mètres",
            L"Magnitud convertida a metros", L"Quantità convertita in metri",
            L"Grandeza convertida em metros", L"量值已换算为米", L"単位付きの量をメートルに換算しました。",
            L"Величина переведена в метры",
            L"Nicelik metreye dönüştürüldü",
            L"물리량을 미터로 환산했습니다",
            L"Veličina byla převedena na metry",
            L"Величину переведено в метри",
            L"حُوّلت الكمية إلى أمتار",
            L"De grootheid is omgerekend naar meters",
            L"Besaran dikonversi ke meter",
            L"Đại lượng đã được đổi sang mét",
            L"已將量值換算為公尺"
    };
    String foreign = L"[\"Add\",1,[\"List\",0]]";
    String quantity = L"[\"Quantity\",2,{\"str\":\"km\"}]";
    ExpressionPtr unsupported = new_Expression(L"x??1", new_Argument(L"x", 2));
    ExpressionPtr supported = new_Expression(L"2+3");
    MathJSON::ImportOptionsPtr options = MathJSON::ImportOptions::defaults()->withKilometresAsScalar(true);
    StringResourcesPtr saved = StringModel::getStringResources();
    bool testResult = true;
    {
        const auto restore = mathJsonOnExit([&] {
            StringModel::setStringResources(saved);
        });
        for (std::size_t i = 0; i < languages.size(); i++) {
            mXparser::changeLanguageTo(S(languages[i]));
            auto imported = mathJsonImport(foreign);
            auto importError = imported->getError();
            testResult &= mathJsonError(imported, L"UNSUPPORTED_NODE") && mathJsonEqual(messages[i], mathJsonText(importError->getMessage()))
                    && mathJsonEqual(L"/2", mathJsonText(importError->getPath())) && importError->getOffset() == foreign.find(L"[\"List\"");
            auto exported = MathJSON::exportExpressionWithDiagnostics(unsupported);
            auto exportError = exported->getError();
            String errorJson = L"[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:UNSUPPORTED_NODE\"},"
                    L"{\"str\":\"" + messages[i] + L"\"},{\"str\":\"\"},-1]]";
            testResult &= mathJsonError(exported, L"UNSUPPORTED_NODE") && mathJsonEqual(messages[i], mathJsonText(exportError->getMessage()))
                    && mathJsonText(exportError->getPath()).empty() && exportError->getOffset() == -1
                    && mathJsonEqual(errorJson, MathJSON::exportExpression(unsupported))
                    && mathJsonEqual(L"[\"Add\",2,3]", MathJSON::exportExpression(supported));
            auto projected = mathJsonImportWithDiagnostics(quantity, options);
            testResult &= projected->isSuccess() && projected->getDiagnostics()->size() == 1;
            if (projected->getDiagnostics()->size() == 1) {
                auto warning = projected->getDiagnostics()->get(0);
                testResult &= mathJsonEqual(L"UNIT_PROJECTED_TO_SCALAR", mathJsonText(warning->getCode()))
                        && mathJsonEqual(warningMessages[i], mathJsonText(warning->getMessage()))
                        && mathJsonText(warning->getPath()).empty() && warning->getOffset() == 0;
            }
        }
        StringResourcesPtr custom = StringResources::languagePolish();
        custom->MATHJSON_UNRESOLVED_REFERENCE = S(L"Brak funkcji „{0}” ({0}).");
        StringModel::setStringResources(custom);
        auto missing = mathJsonImport(L"[\"sampleFunction\",1]");
        testResult &= missing->isSuccess() && mathJsonWarning(missing, 0, L"UNRESOLVED_FUNCTION", L"")
                && mathJsonEqual(L"Brak funkcji „sampleFunction” (sampleFunction).", mathJsonText(missing->getDiagnostics()->get(0)->getMessage()));
        auto rational = mathJsonImport(L"[\"Rational\",1,0]");
        testResult &= mathJsonError(rational, L"UNSUPPORTED_NUMBER")
                && mathJsonEqual(L"Nieobsługiwana liczba przy konwersji MathJSON", mathJsonText(rational->getError()->getMessage()));
        custom->MATHJSON_UNSUPPORTED_NUMBER = nullptr;
        custom->MATHJSON_UNSUPPORTED_CONSTRUCT = nullptr;
        custom->MATHJSON_UNIT_PROJECTED_TO_SCALAR = nullptr;
        auto noErrorText = mathJsonImport(L"[\"Rational\",1,0]");
        auto noWarningText = mathJsonImportWithDiagnostics(quantity, options);
        testResult &= mathJsonError(noErrorText, L"UNSUPPORTED_NUMBER") && mathJsonText(noErrorText->getError()->getMessage()).empty()
                && mathJsonEqual(L"/2", mathJsonText(noErrorText->getError()->getPath())) && noErrorText->getError()->getOffset() == 14
                && mathJsonEqual(L"[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:UNSUPPORTED_NODE\"},{\"str\":\"\"},{\"str\":\"\"},-1]]", MathJSON::exportExpression(unsupported))
                && noWarningText->isSuccess() && noWarningText->getDiagnostics()->size() == 1
                && mathJsonEqual(L"UNIT_PROJECTED_TO_SCALAR", mathJsonText(noWarningText->getDiagnostics()->get(0)->getCode()))
                && mathJsonText(noWarningText->getDiagnostics()->get(0)->getMessage()).empty();
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0495", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON leaves ordinary operation domains to mXparser on import and export";
    TestCommonTools::consolePrintTestApiStart(495, testDescr);
    const std::vector<std::vector<String>> cases = {
            {L"19!", L"[\"Factorial\",19]"},
            {L"root(3,-8)", L"[\"Root\",[\"Negate\",8],3]"},
            {L"1/0", L"[\"Divide\",1,0]"},
            {L"sqrt(-1)", L"[\"Sqrt\",-1]"},
            {L"ln(0)", L"[\"Ln\",0]"},
            {L"log(1,8)", L"[\"Log\",8,1]"},
            {L"0^0", L"[\"Power\",0,0]"},
            {L"if(1.25<1.5,7,8)", L"[\"If\",[\"Less\",{\"num\":\"1.25\"},{\"num\":\"1.5\"}],7,8]"},
            {L"if(1=1,7,1/0)", L"[\"If\",[\"Equal\",1,1],7,[\"Divide\",1,0]]"}
    };
    const double nan = std::numeric_limits<double>::quiet_NaN();
    const double expected[] = {121645100408832000.0, -2, nan, nan, -std::numeric_limits<double>::infinity(),
            nan, 1, 7, 7};
    bool testResult = true;
    for (std::size_t i = 0; i < cases.size(); i++) {
        ExpressionPtr original = new_Expression(cases[i][0]);
        auto exported = MathJSON::exportExpressionWithDiagnostics(original);
        auto imported = mathJsonImport(cases[i][1]);
        testResult &= exported->isSuccess() && mathJsonEqual(cases[i][1], exported->getValue())
                && imported->isSuccess();
        if (imported->isSuccess()) {
            double originalValue = original->calculate();
            double importedValue = imported->getValue()->calculate();
            testResult &= std::isnan(expected[i])
                    ? std::isnan(originalValue) && std::isnan(importedValue)
                    : originalValue == expected[i] && importedValue == expected[i];
        }
    }
    String powerJson = L"[\"Power\",\"x\",\"y\"]";
    ArgumentPtr x = new_Argument(L"x", 2);
    ArgumentPtr y = new_Argument(L"y", 3);
    ExpressionPtr original = new_Expression(L"x^y", x, y);
    auto power = mathJsonImport(powerJson, x, y);
    testResult &= mathJsonEqual(powerJson, MathJSON::exportExpression(original)) && power->isSuccess();
    if (power->isSuccess()) {
        testResult &= original->calculate() == 8 && power->getValue()->calculate() == 8;
        y->setArgumentValue(-3);
        testResult &= original->calculate() == 0.125 && power->getValue()->calculate() == 0.125;
    }
    auto negativeRoot = mathJsonImport(L"[\"Root\",-8,3]");
    testResult &= negativeRoot->isSuccess() && negativeRoot->getValue()->calculate() == -2;
    auto rationalBase = mathJsonImport(L"[\"Power\",[\"Rational\",0,1],0]");
    testResult &= rationalBase->isSuccess() && rationalBase->getValue()->calculate() == 1;
    auto longSum = mathJsonImport(L"[\"Sum\",\"i\",[\"Limits\",\"i\",1,1001]]");
    testResult &= longSum->isSuccess() && longSum->getValue()->calculate() == 501501;
    testResult &= MathJSON::exportExpressionWithDiagnostics(new_Expression(L"sum(i,1,1001,i)"))->isSuccess();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0496", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON delegates Sum and Product bounds to mXparser";
    TestCommonTools::consolePrintTestApiStart(496, testDescr);
    ArgumentPtr n = new_Argument(L"n", 5);
    const std::vector<std::vector<String>> examples = {
            {L"sum(i,1,n,i)", L"[\"Sum\",\"i\",[\"Limits\",\"i\",1,\"n\"]]"},
            {L"prod(i,1,n,i)", L"[\"Product\",\"i\",[\"Limits\",\"i\",1,\"n\"]]"},
            {L"sum(i,3,1,i)", L"[\"Sum\",\"i\",[\"Limits\",\"i\",3,1]]"},
            {L"sum(i,1,2.5,i)", L"[\"Sum\",\"i\",[\"Limits\",\"i\",1,2.5]]"},
            {L"sum(i,1,2,sum(j,1,i,j))", L"[\"Sum\",[\"Sum\",\"j\",[\"Limits\",\"j\",1,\"i\"]],[\"Limits\",\"i\",1,2]]"}
    };
    const double expected[] = {15, 120, 6, 3, 4};
    bool testResult = true;
    for (std::size_t i = 0; i < examples.size(); i++) {
        ExpressionPtr original = new_Expression(examples[i][0], n);
        auto imported = mathJsonImport(examples[i][1], n);
        auto exported = MathJSON::exportExpressionWithDiagnostics(original);
        testResult &= original->calculate() == expected[i] && imported->isSuccess()
                && imported->getValue()->calculate() == expected[i] && exported->isSuccess();
        if (exported->isSuccess()) {
            auto restored = mathJsonImport(exported->getValue(), n);
            testResult &= restored->isSuccess() && restored->getValue()->calculate() == expected[i];
        }
    }
    auto dynamic = mathJsonImport(examples[0][1], n);
    n->setArgumentValue(6);
    testResult &= dynamic->isSuccess() && dynamic->getValue()->calculate() == 21;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

namespace {
class MathJsonHostArgument final : public Argument {
public:
    MathJsonHostArgument() : Argument(L"hostSubclass", 1.0) {}
};
}

TEST_CASE("testApi0497", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON validates supplied definitions on reference";
    TestCommonTools::consolePrintTestApiStart(497, testDescr);
    ArgumentPtr x = new_Argument(L"x", 10);
    ArgumentPtr dependent = new_Argument(L"valueY", L"x+2", x);
    ArgumentPtr duplicate1 = new_Argument(L"valueZ", 1);
    ArgumentPtr duplicate2 = new_Argument(L"valueZ", 2);
    auto host = std::make_shared<RecoveringArgumentSource>();
    host->failureKind = 1;
    ArgumentExtensionPtr extension = host;
    ArgumentPtr extended = new_Argument(L"hostValue", extension);
    auto ignored = mathJsonImport(L"[\"Add\",\"x\",2]", dependent, duplicate1, duplicate2, extended, x,
            PrimitiveElementPtr{}, new_Expression(L"7"));
    bool testResult = ignored->isSuccess() && ignored->getValue()->calculate() == 12;
    auto linkedDependent = mathJsonImport(L"\"valueY\"", dependent);
    testResult &= linkedDependent->isSuccess() && linkedDependent->getValue()->getArgument(L"valueY") == dependent
            && linkedDependent->getValue()->calculate() == 12;
    auto linkedHost = mathJsonImport(L"\"hostValue\"", extended);
    testResult &= linkedHost->isSuccess() && linkedHost->getValue()->getArgument(L"hostValue") == extended
            && mathJsonWarning(linkedHost, 0, L"EXTERNAL_DEFINITION", L"") && host->failureKind == 1;
    auto duplicate = mathJsonImport(L"[\"Add\",1,\"valueZ\"]", duplicate1, duplicate2);
    testResult &= mathJsonError(duplicate, L"NAME_COLLISION") && mathJsonEqual(L"/2", duplicate->getError()->getPath());
    auto repeated = mathJsonImport(L"\"x\"", x, x);
    testResult &= repeated->isSuccess() && repeated->getValue()->calculate() == 10;
    ArgumentPtr subclass = std::make_shared<MathJsonHostArgument>();
    auto ignoredSubclass = mathJsonImport(L"1", subclass);
    testResult &= ignoredSubclass->isSuccess() && ignoredSubclass->getValue()->calculate() == 1
            && mathJsonEqual(L"1", MathJSON::exportExpression(new_Expression(L"1", subclass)));
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0498", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON unary associative operations and large integral Rational atoms";
    TestCommonTools::consolePrintTestApiStart(498, testDescr);
    ArgumentPtr x = new_Argument(L"x", 7);
    auto unary = mathJsonImport(L"[\"Multiply\",[\"Add\",\"x\"]]", x);
    bool testResult = unary->isSuccess() && unary->getValue()->calculate() == 7
            && mathJsonEqual(L"\"x\"", MathJSON::exportExpression(unary->getValue()));
    const std::vector<String> rationals = {L"[\"Rational\",9007199254740992,2]",
            L"[\"Rational\",{\"num\":\"1.8014398509481984e16\"},-2]"};
    const double expected[] = {4503599627370496.0, -9007199254740992.0};
    for (std::size_t i = 0; i < rationals.size(); i++) {
        auto rational = mathJsonImport(rationals[i]);
        testResult &= rational->isSuccess() && rational->getValue()->calculate() == expected[i];
    }
    testResult &= mathJsonError(mathJsonImport(L"[\"Add\"]"), L"INVALID_ARITY");
    testResult &= mathJsonError(mathJsonImport(L"[\"Multiply\"]"), L"INVALID_ARITY");
    testResult &= mathJsonError(mathJsonImport(L"[\"Rational\",1.5,2]"), L"UNSUPPORTED_NUMBER");
    testResult &= mathJsonError(mathJsonImport(L"[\"Rational\",2,0]"), L"UNSUPPORTED_NUMBER");
    ExpressionPtr fraction = new_Expression(L"9007199254740992_2");
    auto exported = MathJSON::exportExpressionWithDiagnostics(fraction);
    testResult &= exported->isSuccess() && mathJsonStartsWith(mathJsonText(exported->getValue()), L"[\"Rational\",");
    if (exported->isSuccess()) {
        auto restored = mathJsonImport(exported->getValue());
        testResult &= restored->isSuccess() && restored->getValue()->calculate() == expected[0];
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0499", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON shares messages while retaining diagnostic codes and positions";
    TestCommonTools::consolePrintTestApiStart(499, testDescr);
    auto first = mathJsonImport(L"1 true");
    auto second = mathJsonImport(L"[1,]");
    bool testResult = mathJsonError(first, L"INVALID_JSON") && mathJsonError(second, L"INVALID_JSON")
            && mathJsonEqual(L"Invalid JSON syntax", first->getError()->getMessage())
            && mathJsonEqual(first->getError()->getMessage(), second->getError()->getMessage())
            && mathJsonText(first->getError()->getPath()).empty() && first->getError()->getOffset() == 2
            && mathJsonEqual(L"/1", second->getError()->getPath()) && second->getError()->getOffset() == 3;
    auto shape = mathJsonImport(L"[\"Add\",1,true]");
    auto root = mathJsonImportDefinition(L"1");
    testResult &= mathJsonError(shape, L"INVALID_SHAPE") && mathJsonError(root, L"INVALID_ROOT")
            && mathJsonEqual(L"Invalid MathJSON structure", shape->getError()->getMessage())
            && mathJsonEqual(shape->getError()->getMessage(), root->getError()->getMessage())
            && mathJsonEqual(L"/2", shape->getError()->getPath()) && shape->getError()->getOffset() == 9
            && mathJsonText(root->getError()->getPath()).empty() && root->getError()->getOffset() == 0;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0500", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON direct recursion follows the mXparser recursion limit";
    TestCommonTools::consolePrintTestApiStart(500, testDescr);
    const std::vector<String> definitions = {L"walk(n)=if(n<=0,1,n*walk(n-1))", L"walk(n)=walk(n)",
            L"walk(n)=1+walk(n-1)", L"walk(n)=if(n<=0,walk(n+1),walk(n-1))", L"walk(n)=if(walk(n)>0,1,0)",
            L"walk(n)=sum(i,1,1,walk(n))", L"walk(n)=sum(i,1,walk(n),i)", L"walk(n)=prod(i,1,1,walk(n))",
            L"walk(n)=if(n<=0,0,sum(i,1,1,walk(n)))"};
    const std::vector<String> bodies = {L"[\"If\",[\"LessEqual\",\"n\",0],1,[\"Multiply\",\"n\",[\"walk\",[\"Subtract\",\"n\",1]]]]",
            L"[\"walk\",\"n\"]", L"[\"Add\",1,[\"walk\",[\"Subtract\",\"n\",1]]]",
            L"[\"If\",[\"LessEqual\",\"n\",0],[\"walk\",[\"Add\",\"n\",1]],[\"walk\",[\"Subtract\",\"n\",1]]]",
            L"[\"If\",[\"Greater\",[\"walk\",\"n\"],0],1,0]",
            L"[\"Sum\",[\"walk\",\"n\"],[\"Limits\",\"i\",1,1]]", L"[\"Sum\",\"i\",[\"Limits\",\"i\",1,[\"walk\",\"n\"]]]",
            L"[\"Product\",[\"walk\",\"n\"],[\"Limits\",\"i\",1,1]]",
            L"[\"If\",[\"LessEqual\",\"n\",0],0,[\"Sum\",[\"walk\",\"n\"],[\"Limits\",\"i\",1,1]]]"};
    bool testResult = true;
    int saved = mXparser::getMaxAllowedRecursionDepth();
    {
        const auto restore = mathJsonOnExit([&] {
            mXparser::setMaxAllowedRecursionDepth(saved);
        });
        mXparser::setMaxAllowedRecursionDepth(48);
        for (std::size_t i = 0; i < definitions.size(); i++) {
            ExpressionPtr original = new_Expression(L"walk(4)", new_Function(definitions[i].c_str()));
            String wire = L"[\"Block\",[\"DefineFunction\",\"walk\",[\"Function\"," + bodies[i] + L",\"n\"]],[\"walk\",4]]";
            auto imported = mathJsonImport(wire);
            auto exported = MathJSON::exportProgramWithDiagnostics(original);
            if (i >= 4) {
                testResult &= original->checkSyntax() && mathJsonError(imported, L"UNSUPPORTED_PROGRAM")
                        && mathJsonError(exported, L"UNSUPPORTED_PROGRAM");
                if (i == 4 && imported->getError() != nullptr)
                    testResult &= mathJsonEqual(L"/1/2/1/1/1", imported->getError()->getPath());
                continue;
            }
            testResult &= original->checkSyntax() && imported->isSuccess() && exported->isSuccess();
            if (!imported->isSuccess() || !exported->isSuccess()) continue;
            auto restored = mathJsonImport(exported->getValue());
            testResult &= restored->isSuccess();
            if (!restored->isSuccess()) continue;
            for (const ExpressionPtr& expression : {original, imported->getValue(), restored->getValue()}) {
                FunctionPtr function = expression->getFunction(L"walk");
                testResult &= function != nullptr && function->getFunction(L"walk") == function;
                double first = expression->calculate(), second = expression->calculate();
                testResult &= i == 0 ? first == 24 && second == 24 : std::isnan(first) && std::isnan(second);
            }
        }
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0501", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON export ignores unused extensions without invoking callbacks";
    TestCommonTools::consolePrintTestApiStart(501, testDescr);
    auto argumentSource = std::make_shared<RecoveringArgumentSource>();
    const ArgumentExtensionPtr argumentExtension = argumentSource;
    ArgumentPtr extra = new_Argument(L"unusedArg", argumentExtension);
    auto functionSource = std::make_shared<LaTeXFunctionExtension>();
    const FunctionExtensionPtr functionExtension = functionSource;
    FunctionPtr extraFunction = new_Function(L"unusedFn", functionExtension);
    ArgumentPtr x = new_Argument(L"x", 2);
    FunctionPtr inc = new_Function(L"inc(t)=t+1");
    ExpressionPtr plain = new_Expression(L"inc(x)", x, inc);
    ExpressionPtr augmented = new_Expression(L"inc(x)", extra, extraFunction, x, inc);
    FunctionPtr outer = new_Function(L"outer(t)=t+1");
    outer->addDefinitions(extra, extraFunction);
    ExpressionPtr usesArgument = new_Expression(L"unusedArg+1", extra);
    ExpressionPtr usesFunction = new_Expression(L"unusedFn(1)", extraFunction);
    int metadataBefore = functionSource->metadata;
    argumentSource->failureKind = 1;
    auto formula = MathJSON::exportExpressionWithDiagnostics(augmented);
    auto program = MathJSON::exportProgramWithDiagnostics(augmented);
    bool testResult = formula->isSuccess() && mathJsonEqual(L"[\"inc\",\"x\"]", formula->getValue())
            && program->isSuccess() && mathJsonEqual(MathJSON::exportProgram(plain), program->getValue());
    auto definition = MathJSON::exportDefinitionWithDiagnostics(outer);
    testResult &= definition->isSuccess()
            && mathJsonEqual(MathJSON::exportDefinition(new_Function(L"outer(t)=t+1")), definition->getValue());
    auto referencedArgument = MathJSON::exportExpressionWithDiagnostics(usesArgument);
    auto referencedFunction = MathJSON::exportExpressionWithDiagnostics(usesFunction);
    testResult &= referencedArgument->isSuccess() && mathJsonEqual(L"[\"Add\",\"unusedArg\",1]", referencedArgument->getValue())
            && mathJsonWarning(referencedArgument, 0, L"EXTERNAL_DEFINITION", L"");
    testResult &= referencedFunction->isSuccess() && mathJsonEqual(L"[\"unusedFn\",1]", referencedFunction->getValue())
            && mathJsonWarning(referencedFunction, 0, L"EXTERNAL_DEFINITION", L"");
    testResult &= mathJsonError(MathJSON::exportProgramWithDiagnostics(usesArgument), L"UNSUPPORTED_PROGRAM")
            && mathJsonError(MathJSON::exportProgramWithDiagnostics(usesFunction), L"UNSUPPORTED_PROGRAM");
    testResult &= argumentSource->failureKind == 1 && functionSource->metadata == metadataBefore
            && functionSource->calculations == 0 && functionSource->assignments == 0;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0502", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON rounds decimal underflow to zero";
    TestCommonTools::consolePrintTestApiStart(502, testDescr);
    const std::vector<String> examples = {L"1e-400", L"-1e-400", L"{\"num\":\"1E-400\"}", L"{\"num\":\"-1E-400\"}",
            L"[\"Rational\",-1e-400,2]"};
    bool testResult = true;
    for (const String& example : examples) {
        auto imported = mathJsonImport(example);
        testResult &= imported->isSuccess() && imported->getDiagnostics()->isEmpty();
        if (imported->isSuccess()) {
            double value = imported->getValue()->calculate();
            testResult &= value == 0 && !std::signbit(value);
        }
    }
    auto positive = mathJsonImportDefinition(L"[\"Declare\",\"valueX\",{\"dict\":{\"value\":1e-400}}]");
    auto negative = mathJsonImportDefinition(L"[\"Declare\",\"valueX\",{\"dict\":{\"value\":-1e-400}}]");
    testResult &= positive->isSuccess() && negative->isSuccess();
    if (positive->isSuccess()) {
        double value = std::static_pointer_cast<Argument>(positive->getValue())->getArgumentValue();
        testResult &= value == 0 && !std::signbit(value);
    }
    if (negative->isSuccess()) {
        double value = std::static_pointer_cast<Argument>(negative->getValue())->getArgumentValue();
        testResult &= value == 0 && std::signbit(value);
    }
    testResult &= mathJsonError(mathJsonImport(L"[\"Rational\",1,1e-400]"), L"UNSUPPORTED_NUMBER")
            && mathJsonError(mathJsonImport(L"-1e400"), L"UNSUPPORTED_NUMBER");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0503", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON exchanges shared functions, conditional bodies and angle units";
    TestCommonTools::consolePrintTestApiStart(503, testDescr);
    const std::vector<std::vector<String>> cases = {
            {L"sin(pi/2)", L"[\"Sin\",[\"Divide\",\"Pi\",2]]"}, {L"cos(0)", L"[\"Cos\",0]"},
            {L"tg(pi/4)", L"[\"Tan\",[\"Divide\",\"Pi\",4]]"}, {L"exp(1)", L"[\"Exp\",1]"},
            {L"Gamma(5)", L"[\"Gamma\",5]"}, {L"min(8,3,4)", L"[\"Min\",8,3,4]"}, {L"max(8,3,4)", L"[\"Max\",8,3,4]"},
            {L"1+if(1<2,3,1/0)", L"[\"Add\",1,[\"If\",[\"Less\",1,2],3,[\"Divide\",1,0]]]"},
            {L"min(cos(0),2)", L"[\"Min\",[\"Cos\",0],2]"},
            {L"if(if(1<2,3,4)>2,1,0)", L"[\"If\",[\"Greater\",[\"If\",[\"Less\",1,2],3,4],2],1,0]"},
            {L"sum(i,1,3,if(i<3,1,0))", L"[\"Sum\",[\"If\",[\"Less\",\"i\",3],1,0],[\"Limits\",\"i\",1,3]]"}
    };
    const std::vector<double> expected = {1, 1, 1, std::exp(1.0), 24, 3, 8, 4, 1, 1, 2};
    bool testResult = true;
    for (int i = 0; i < static_cast<int>(cases.size()); i++) {
        ExpressionPtr original = new_Expression(cases[i][0]);
        auto exported = MathJSON::exportExpressionWithDiagnostics(original);
        auto imported = mathJsonImport(cases[i][1]);
        testResult &= std::abs(original->calculate() - expected[i]) <= 1e-14;
        testResult &= exported->isSuccess() && exported->getDiagnostics()->isEmpty() && mathJsonEqual(cases[i][1], exported->getValue());
        testResult &= imported->isSuccess() && imported->getDiagnostics()->isEmpty()
                && std::abs(imported->getValue()->calculate() - expected[i]) <= 1e-14;
    }
    mXparser::setDegreesMode();
    {
        const auto restore = mathJsonOnExit([] { mXparser::setRadiansMode(); });
        auto degrees = MathJSON::exportExpressionWithDiagnostics(new_Expression(L"sin(30)"));
        testResult &= degrees->isSuccess() && degrees->getDiagnostics()->isEmpty()
                && mathJsonEqual(L"[\"Sin\",[\"Degrees\",30]]", degrees->getValue());
        auto imported = mathJsonImport(L"[\"Sin\",[\"Divide\",\"Pi\",2]]");
        testResult &= imported->isSuccess() && std::abs(imported->getValue()->calculate() - 1) <= 1e-14;
        auto restored = mathJsonImport(degrees->getValue());
        testResult &= restored->isSuccess() && std::abs(restored->getValue()->calculate() - 0.5) <= 1e-14;
        auto cos = mathJsonImport(L"[\"Cos\",[\"Degrees\",60]]");
        auto tan = mathJsonImport(L"[\"Tan\",[\"Degrees\",45]]");
        testResult &= cos->isSuccess() && std::abs(cos->getValue()->calculate() - 0.5) <= 1e-14
                && tan->isSuccess() && std::abs(tan->getValue()->calculate() - 1) <= 1e-14;
        auto nested = MathJSON::exportExpressionWithDiagnostics(new_Expression(L"sin(rad(30))"));
        testResult &= nested->isSuccess() && mathJsonEqual(L"[\"Sin\",[\"Degrees\",[\"Degrees\",30]]]", nested->getValue());
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0504", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON open formulas can be completed without reimport";
    TestCommonTools::consolePrintTestApiStart(504, testDescr);
    String json = L"[\"Add\",[\"score\",2],\"offset\"]";
    auto imported = mathJsonImport(json);
    bool testResult = imported->isSuccess() && mathJsonWarning(imported, 0, L"UNRESOLVED_FUNCTION", L"/1")
            && mathJsonWarning(imported, 1, L"UNRESOLVED_SYMBOL", L"/2") && imported->getDiagnostics()->size() == 2;
    if (imported->isSuccess()) {
        ExpressionPtr expression = imported->getValue();
        auto missingFunctions = expression->getMissingUserDefinedFunctions();
        auto missingArguments = expression->getMissingUserDefinedArguments();
        testResult &= !expression->checkSyntax()
                && missingFunctions->length == 1 && mathJsonEqual(L"score", (*missingFunctions)(0))
                && missingArguments->length == 1 && mathJsonEqual(L"offset", (*missingArguments)(0));
        auto exported = MathJSON::exportExpressionWithDiagnostics(expression);
        testResult &= exported->isSuccess() && mathJsonEqual(json, exported->getValue()) && exported->getDiagnostics()->size() == 2;
        expression->addDefinitions(new_Function(L"score(t)=t^2"), new_Constant(L"offset", 1));
        testResult &= expression->checkSyntax() && expression->calculate() == 5;
    }
    auto variadic = mathJsonImport(L"[\"Add\",[\"score\",2],[\"score\",2,3]]");
    testResult &= variadic->isSuccess() && variadic->getDiagnostics()->size() == 1;
    if (variadic->isSuccess()) {
        variadic->getValue()->addDefinitions(new_Function(L"score(...)= [npar]"));
        testResult &= variadic->getValue()->checkSyntax() && variadic->getValue()->calculate() == 3;
    }
    const std::vector<String> nested = {L"[\"score\",[\"offset\",2]]", L"[\"Sin\",[\"score\",2]]",
            L"[\"If\",\"True\",[\"score\",2],0]", L"[\"Sum\",[\"score\",\"j\"],[\"Limits\",\"j\",1,2]]"};
    const std::vector<double> expected = {81, std::sin(4), 4, 5};
    for (int i = 0; i < static_cast<int>(nested.size()); i++) {
        auto result = mathJsonImport(nested[i]);
        testResult &= result->isSuccess();
        if (result->isSuccess()) {
            result->getValue()->addDefinitions(new_Function(L"score(t)=t^2"), new_Function(L"offset(t)=t+7"));
            testResult &= result->getValue()->checkSyntax() && std::abs(result->getValue()->calculate() - expected[i]) <= 1e-14;
        }
    }
    testResult &= mathJsonError(mathJsonImport(L"[\"Block\",[\"score\",2]]"), L"UNRESOLVED_FUNCTION");
    testResult &= mathJsonError(mathJsonImport(L"[\"List\",1,2]"), L"UNSUPPORTED_NODE");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0505", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON links host arguments and functions without calling them during conversion";
    TestCommonTools::consolePrintTestApiStart(505, testDescr);
    auto argumentSource = std::make_shared<RecoveringArgumentSource>();
    const ArgumentExtensionPtr argumentExtension = argumentSource;
    ArgumentPtr extra = new_Argument(L"hostValue", argumentExtension);
    auto functionSource = std::make_shared<LaTeXFunctionExtension>();
    const FunctionExtensionPtr functionExtension = functionSource;
    FunctionPtr function = new_Function(L"hostFn", functionExtension);
    int metadata = functionSource->metadata;
    argumentSource->failureKind = 1;
    String json = L"[\"Add\",\"hostValue\",[\"hostFn\",1]]";
    auto imported = mathJsonImport(json, extra, function);
    bool testResult = imported->isSuccess() && mathJsonWarning(imported, 0, L"EXTERNAL_DEFINITION", L"/1")
            && mathJsonWarning(imported, 1, L"EXTERNAL_DEFINITION", L"/2");
    if (imported->isSuccess()) {
        ExpressionPtr expression = imported->getValue();
        testResult &= expression->getArgument(L"hostValue") == extra && expression->getFunction(L"hostFn") == function;
        auto exported = MathJSON::exportExpressionWithDiagnostics(expression);
        testResult &= exported->isSuccess() && mathJsonEqual(json, exported->getValue()) && exported->getDiagnostics()->size() == 2;
        testResult &= argumentSource->failureKind == 1 && functionSource->metadata == metadata
                && functionSource->calculations == 0 && functionSource->assignments == 0;
        argumentSource->failureKind = 0;
        testResult &= expression->calculate() == 44 && functionSource->calculations == 1;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0506", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON preserves standard and overridden builtin bindings";
    TestCommonTools::consolePrintTestApiStart(506, testDescr);
    ArgumentPtr tan = new_Argument(L"Tan", 2);
    auto scalar = mathJsonImport(L"[\"Add\",\"Tan\",1]", tan);
    bool testResult = scalar->isSuccess() && scalar->getValue()->calculate() == 3;
    FunctionPtr custom = new_Function(L"Tan(t)=t+1");
    StringPtr declaration = MathJSON::exportDefinition(custom);
    auto definition = mathJsonImportDefinition(declaration);
    testResult &= definition->isSuccess() && std::dynamic_pointer_cast<Function>(definition->getValue())->calculate(2) == 3;
    testResult &= mathJsonError(mathJsonImport(L"[\"Sum\",\"Pi\",[\"Limits\",\"Pi\",1,3]]"), L"NAME_COLLISION");
    testResult &= mathJsonError(mathJsonImportDefinition(L"[\"DefineFunction\",\"turn\",[\"Function\",\"Pi\",\"Pi\"]]"), L"NAME_COLLISION");
    ArgumentPtr i = new_Argument(L"i", 2);
    auto symbol = MathJSON::exportExpressionWithDiagnostics(new_Expression(L"i+1", i));
    testResult &= symbol->isSuccess() && mathJsonEqual(L"[\"Add\",[\"MxParserSymbol\",\"i\"],1]", symbol->getValue())
            && mathJsonWarning(symbol, 1, L"MXPARSER_EXTENSION", L"");
    auto restoredSymbol = mathJsonImport(symbol->getValue(), i);
    testResult &= restoredSymbol->isSuccess() && restoredSymbol->getValue()->calculate() == 3;
    String recursive = L"[\"Block\",[\"DefineFunction\",\"Sum\",[\"Function\",\"t\",\"t\"]],"
            L"[\"DefineFunction\",\"walk\",[\"Function\",[\"If\",[\"Less\",\"n\",1],0,"
            L"[\"MxParserCall\",\"Sum\",[\"walk\",[\"Subtract\",\"n\",1]]]],\"n\"]],[\"walk\",3]]";
    auto recursion = mathJsonImport(recursive);
    testResult &= recursion->isSuccess() && recursion->getValue()->calculate() == 0;
    mXparser::setToOverrideBuiltinTokens();
    {
        const auto restore = mathJsonOnExit([] {
            mXparser::unmodifyBuiltinTokens(Function1Arg::SIN_STR);
            mXparser::setNotToOverrideBuiltinTokens();
        });
        FunctionPtr sin = new_Function(L"sin(t)=t+1");
        ExpressionPtr overridden = new_Expression(L"sin(0)", sin);
        auto exported = MathJSON::exportExpressionWithDiagnostics(overridden);
        testResult &= overridden->calculate() == 1 && exported->isSuccess()
                && mathJsonEqual(L"[\"MxParserCall\",\"sin\",0]", exported->getValue())
                && mathJsonWarning(exported, 1, L"MXPARSER_EXTENSION", L"");
        auto restored = mathJsonImport(exported->getValue(), sin);
        testResult &= restored->isSuccess() && restored->getValue()->calculate() == 1;
        String mixed = L"[\"Add\",[\"Sin\",0],[\"MxParserCall\",\"sin\",0]]";
        testResult &= mathJsonError(mathJsonImport(mixed, sin), L"BUILTIN_UNAVAILABLE");
        mXparser::modifyBuiltinToken(Function1Arg::SIN_STR, S(L"sine"));
        auto renamed = mathJsonImport(mixed, sin);
        testResult &= renamed->isSuccess() && renamed->getValue()->calculate() == 1;
        auto standard = MathJSON::exportExpressionWithDiagnostics(new_Expression(L"sine(0)"));
        testResult &= standard->isSuccess() && standard->getDiagnostics()->isEmpty() && mathJsonEqual(L"[\"Sin\",0]", standard->getValue());
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0507", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON carries explicit mXparser operators with a portability warning";
    TestCommonTools::consolePrintTestApiStart(507, testDescr);
    ExpressionPtr original = new_Expression(L"2^^3+1");
    auto exported = MathJSON::exportExpressionWithDiagnostics(original);
    bool testResult = exported->isSuccess() && mathJsonEqual(L"[\"Add\",[\"MxParserTetration\",2,3],1]", exported->getValue())
            && exported->getDiagnostics()->size() == 1 && mathJsonWarning(exported, 0, L"MXPARSER_EXTENSION", L"");
    auto imported = mathJsonImport(exported->getValue());
    testResult &= original->calculate() == 17 && imported->isSuccess() && imported->getValue()->calculate() == 17;
    testResult &= mathJsonError(mathJsonImport(L"[\"MxParserTetration\",2]"), L"INVALID_ARITY");
    const std::vector<String> chains = {L"2^^2^^2", L"2^^3!", L"2^-3^^2", L"2^^-1*3"};
    const std::vector<double> expected = {65536, 20922789888000.0, 0.9746546091224311, std::numeric_limits<double>::quiet_NaN()};
    for (int i = 0; i < static_cast<int>(chains.size()); i++) {
        ExpressionPtr chain = new_Expression(chains[i]);
        auto encoded = MathJSON::exportExpressionWithDiagnostics(chain);
        auto decoded = mathJsonImport(encoded->getValue());
        if (encoded->isSuccess() && decoded->isSuccess()) {
            double value = decoded->getValue()->calculate();
            testResult &= std::isnan(expected[i]) ? std::isnan(value) && std::isnan(chain->calculate())
                    : std::abs(value - expected[i]) <= 1e-14 && std::abs(chain->calculate() - expected[i]) <= 1e-14;
        } else testResult = false;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0508", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON exports a single function with external references";
    TestCommonTools::consolePrintTestApiStart(508, testDescr);
    FunctionPtr g = new_Function(L"g(t)=t??1");
    FunctionPtr f = new_Function(L"f(t)=g(t)+g(t)");
    f->addDefinitions(g, new_Function(L"unused(t)=t??3"));
    String wire = L"[\"DefineFunction\",\"f\",[\"Function\",[\"Add\",[\"g\",\"t\"],[\"g\",\"t\"]],\"t\"]]";
    auto exported = MathJSON::exportDefinitionWithDiagnostics(f);
    bool testResult = f->calculate(2) == 4 && exported->isSuccess() && mathJsonEqual(wire, exported->getValue())
            && exported->getDiagnostics()->size() == 1 && mathJsonWarning(exported, 0, L"EXTERNAL_DEFINITION", L"");
    auto imported = mathJsonImportDefinition(exported->getValue(), g);
    testResult &= imported->isSuccess() && std::dynamic_pointer_cast<Function>(imported->getValue())->getFunction(L"g") == g
            && std::dynamic_pointer_cast<Function>(imported->getValue())->calculate(2) == 4;
    auto open = mathJsonImportDefinition(wire);
    testResult &= open->isSuccess() && open->getDiagnostics()->size() == 1
            && mathJsonWarning(open, 0, L"UNRESOLVED_FUNCTION", L"/2/1/1");
    testResult &= mathJsonError(MathJSON::exportDefinitionWithDiagnostics(new_Function(L"missing(t)=g(t)")), L"UNRESOLVED_FUNCTION");
    FunctionPtr wrongArity = new_Function(L"wrong(t)=g(t,t)");
    wrongArity->addDefinitions(g);
    testResult &= mathJsonError(MathJSON::exportDefinitionWithDiagnostics(wrongArity), L"INVALID_ARITY");
    testResult &= mathJsonError(MathJSON::exportDefinitionWithDiagnostics(g), L"UNSUPPORTED_NODE");
    testResult &= mathJsonError(MathJSON::exportProgramWithDiagnostics(new_Expression(L"f(2)", f)), L"UNSUPPORTED_NODE");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0509", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON normalizes formula zeros and preserves declaration signs";
    TestCommonTools::consolePrintTestApiStart(509, testDescr);
    const std::vector<String> examples = {L"-0", L"-0.0", L"{\"num\":\"-0e-400\"}", L"[\"Multiply\",2,-0]", L"[\"Rational\",-0,2]"};
    bool testResult = true;
    for (const String& example : examples) {
        auto imported = mathJsonImport(example);
        testResult &= imported->isSuccess() && imported->getDiagnostics()->isEmpty()
                && mathJsonBits(imported->getValue()->calculate()) == 0;
    }
    ExpressionPtr original = new_Expression(L"2*(-0.0)");
    auto exported = MathJSON::exportExpressionWithDiagnostics(original);
    auto restored = mathJsonImport(exported->getValue());
    testResult &= exported->isSuccess() && mathJsonEqual(L"[\"Multiply\",2,0]", exported->getValue())
            && restored->isSuccess() && original->calculate() == restored->getValue()->calculate();
    ExpressionPtr signedPower = new_Expression(L"(-0.0)^(-1)");
    StringPtr normalizedPower = MathJSON::exportExpression(signedPower);
    auto restoredPower = mathJsonImport(normalizedPower);
    testResult &= std::isinf(signedPower->calculate())
            && mathJsonEqual(L"[\"Power\",0,-1]", normalizedPower)
            && restoredPower->isSuccess() && restoredPower->getValue()->calculate() == std::numeric_limits<double>::infinity();
    testResult &= mathJsonError(mathJsonImport(L"[\"Rational\",1,-0]"), L"UNSUPPORTED_NUMBER");
    ArgumentPtr signedValue = new_Argument(L"z", -0.0);
    String declaration = L"[\"Declare\",\"z\",[\"Dictionary\",[\"KeyValuePair\",\"value\",{\"num\":\"-0\"}]]]";
    testResult &= mathJsonEqual(declaration, MathJSON::exportDefinition(signedValue));
    auto imported = mathJsonImportDefinition(declaration);
    testResult &= imported->isSuccess()
            && mathJsonBits(std::dynamic_pointer_cast<Argument>(imported->getValue())->getArgumentValue()) == UINT64_C(0x8000000000000000);
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0510", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON qualified user names stay distinct from numeric atoms";
    TestCommonTools::consolePrintTestApiStart(510, testDescr);
    ArgumentPtr symbol = new_Argument(L"NaN", 7);
    auto exported = MathJSON::exportExpressionWithDiagnostics(new_Expression(L"NaN+1", symbol));
    bool testResult = exported->isSuccess()
            && mathJsonEqual(L"[\"Add\",[\"MxParserSymbol\",{\"sym\":\"NaN\"}],1]", exported->getValue())
            && mathJsonWarning(exported, 1, L"MXPARSER_EXTENSION", L"");
    const std::vector<String> references = {mathJsonText(exported->getValue()), L"[\"Add\",[\"MxParserSymbol\",\"NaN\"],1]"};
    for (const String& reference : references) {
        auto imported = mathJsonImport(reference, symbol);
        testResult &= imported->isSuccess() && imported->getValue()->getArgument(L"NaN") == symbol
                && imported->getValue()->calculate() == 8;
    }
    auto program = MathJSON::exportProgramWithDiagnostics(new_Expression(L"NaN+1", symbol));
    auto restoredProgram = mathJsonImport(program->getValue());
    testResult &= program->isSuccess() && mathJsonContains(program->getValue(), L"[\"Declare\",{\"sym\":\"NaN\"},")
            && restoredProgram->isSuccess() && restoredProgram->getValue()->calculate() == 8;
    FunctionPtr function = new_Function(L"Infinity(t)=t+1");
    String call = L"[\"MxParserCall\",{\"sym\":\"Infinity\"},2]";
    auto qualified = MathJSON::exportExpressionWithDiagnostics(new_Expression(L"Infinity(2)", function));
    testResult &= qualified->isSuccess() && mathJsonEqual(call, qualified->getValue())
            && mathJsonWarning(qualified, 1, L"MXPARSER_EXTENSION", L"");
    for (const String& reference : std::vector<String>{call, L"[\"MxParserCall\",\"Infinity\",2]"}) {
        auto imported = mathJsonImport(reference, function);
        testResult &= imported->isSuccess() && imported->getValue()->getFunction(L"Infinity") == function
                && imported->getValue()->calculate() == 3;
    }
    FunctionPtr wrapper = new_Function(L"MxParserSymbol(t)=t+1");
    testResult &= mathJsonEqual(L"[\"MxParserCall\",\"MxParserSymbol\",2]",
            MathJSON::exportExpression(new_Expression(L"MxParserSymbol(2)", wrapper)));
    testResult &= mathJsonError(mathJsonImport(L"[\"MxParserSymbol\",{\"num\":\"NaN\"}]", symbol), L"INVALID_SHAPE")
            && mathJsonError(mathJsonImport(L"{\"num\":\"NaN\"}"), L"UNSUPPORTED_NUMBER");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0511", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON keeps function parameters local";
    TestCommonTools::consolePrintTestApiStart(511, testDescr);
    ArgumentPtr x = new_Argument(L"x", 99);
    FunctionPtr f = new_Function(L"f(x)=x+1");
    String declaration = L"[\"DefineFunction\",\"f\",[\"Function\",[\"Add\",\"x\",1],\"x\"]]";
    String scalar = L"[\"Declare\",\"x\",[\"Dictionary\",[\"KeyValuePair\",\"value\",99]]]";
    String body = L"[\"Add\",\"x\",[\"f\",2]]";
    ExpressionPtr original = new_Expression(L"x+f(2)", x, f);
    String exported = mathJsonText(MathJSON::exportProgram(original));
    bool testResult = original->calculate() == 102 && x->getArgumentValue() == 99
            && mathJsonEqual(L"[\"Block\"," + scalar + L"," + declaration + L"," + body + L"]", exported);
    std::vector<String> blocks = {exported, L"[\"Block\"," + declaration + L"," + scalar + L"," + body + L"]"};
    for (const String& block : blocks) {
        auto imported = mathJsonImport(block);
        testResult &= imported->isSuccess() && imported->getValue()->calculate() == 102
                && imported->getValue()->getArgument(S(L"x"))->getArgumentValue() == 99;
    }
    auto imported = mathJsonImportDefinition(declaration, x);
    testResult &= imported->isSuccess() && std::dynamic_pointer_cast<Function>(imported->getValue())->calculate(2) == 3
            && x->getArgumentValue() == 99;
    testResult &= mathJsonError(mathJsonImportDefinition(L"[\"DefineFunction\",\"f\",[\"Function\",\"x\",\"x\",\"x\"]]"), L"NAME_COLLISION");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0512", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON preserves comparisons in scalar and predicate positions";
    TestCommonTools::consolePrintTestApiStart(512, testDescr);
    std::vector<String> sources = {L"1<2", L"1+(1<2)", L"3<2<1", L"if(1<2,3,4)", L"5>3=3", L"if(3<2<1,5,6)"};
    std::vector<String> wires = {L"[\"Boole\",[\"Less\",1,2]]", L"[\"Add\",1,[\"Boole\",[\"Less\",1,2]]]",
            L"[\"Boole\",[\"Less\",[\"Boole\",[\"Less\",3,2]],1]]", L"[\"If\",[\"Less\",1,2],3,4]",
            L"[\"Boole\",[\"Greater\",5,[\"Boole\",[\"Equal\",3,3]]]]", L"[\"If\",[\"Less\",[\"Boole\",[\"Less\",3,2]],1],5,6]"};
    std::vector<double> expected = {1, 2, 1, 3, 1, 5};
    bool testResult = true;
    for (std::size_t i = 0; i < sources.size(); i++) {
        ExpressionPtr original = new_Expression(sources[i]);
        String exported = mathJsonText(MathJSON::exportExpression(original));
        auto imported = mathJsonImport(exported);
        testResult &= original->calculate() == expected[i] && mathJsonEqual(wires[i], exported)
                && imported->isSuccess() && imported->getValue()->calculate() == expected[i];
    }
    auto bare = mathJsonImport(L"[\"Less\",2,1]");
    std::vector<String> literals = {L"True", L"False"};
    for (std::size_t i = 0; i < literals.size(); i++) {
        String bareLiteral = L"\"" + literals[i] + L"\"";
        String scalarWire = L"[\"Boole\"," + bareLiteral + L"]";
        auto scalar = mathJsonImport(scalarWire);
        auto literal = mathJsonImport(bareLiteral);
        testResult &= scalar->isSuccess() && scalar->getValue()->calculate() == 1 - i
                && mathJsonEqual(scalarWire, MathJSON::exportExpression(scalar->getValue()))
                && literal->isSuccess() && literal->getValue()->calculate() == 1 - i;
    }
    auto embedded = mathJsonImport(L"[\"Add\",1,[\"Less\",1,2]]");
    testResult &= bare->isSuccess() && bare->getValue()->calculate() == 0
            && embedded->isSuccess() && embedded->getValue()->calculate() == 2
            && mathJsonError(mathJsonImport(L"[\"Less\",1,2,3]"), L"INVALID_ARITY")
            && mathJsonError(mathJsonImport(L"[\"Boole\"]"), L"INVALID_ARITY")
            && mathJsonError(mathJsonImport(L"[\"Boole\",\"True\",\"False\"]"), L"INVALID_ARITY")
            && mathJsonError(mathJsonImport(L"[\"Boole\",2]"), L"UNSUPPORTED_DOMAIN");
    FunctionPtr host = new_Function(L"Boole(t)=t+1");
    String qualified = mathJsonText(MathJSON::exportExpression(new_Expression(L"Boole(2)", host)));
    auto restoredHost = mathJsonImport(qualified, host);
    auto standard = mathJsonImport(L"[\"Boole\",\"True\"]", host);
    testResult &= mathJsonEqual(L"[\"MxParserCall\",\"Boole\",2]", qualified)
            && restoredHost->isSuccess() && restoredHost->getValue()->calculate() == 3
            && standard->isSuccess() && standard->getValue()->calculate() == 1;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0513", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON exports a parenthesized unit step";
    TestCommonTools::consolePrintTestApiStart(513, testDescr);
    std::vector<String> sources = {L"sum(i,1,3,i,(1))", L"prod(i,1,3,i,((1)))"};
    std::vector<String> wires = {L"[\"Sum\",\"i\",[\"Limits\",\"i\",1,3]]", L"[\"Product\",\"i\",[\"Limits\",\"i\",1,3]]"};
    bool testResult = true;
    for (std::size_t i = 0; i < sources.size(); i++) {
        ExpressionPtr original = new_Expression(sources[i]);
        String exported = mathJsonText(MathJSON::exportExpression(original));
        auto imported = mathJsonImport(exported);
        testResult &= original->calculate() == 6 && mathJsonEqual(wires[i], exported)
                && imported->isSuccess() && imported->getValue()->calculate() == 6;
    }
    testResult &= mathJsonError(MathJSON::exportExpressionWithDiagnostics(new_Expression(L"sum(i,1,3,i,(2-1))")), L"UNSUPPORTED_DOMAIN");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0514", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON checks iterator names against installed definitions";
    TestCommonTools::consolePrintTestApiStart(514, testDescr);
    ArgumentPtr i = new_Argument(L"i", 7);
    String sum = L"[\"Sum\",\"i\",[\"Limits\",\"i\",1,3]]";
    String tupleSum = L"[\"Sum\",\"i\",[\"Tuple\",\"i\",1,3]]";
    String tupleProduct = L"[\"Product\",\"i\",[\"Tuple\",\"i\",1,3]]";
    bool testResult = true;
    for (const String& wire : std::vector<String>{sum, tupleSum, tupleProduct}) {
        auto result = mathJsonImport(wire, i);
        testResult &= result->isSuccess() && result->getValue()->calculate() == 6
                && result->getValue()->getArgument(L"i") == nullptr && i->getArgumentValue() == 7;
    }
    auto collision = mathJsonImport(L"[\"Add\",\"i\"," + tupleSum + L"]", i);
    testResult &= mathJsonError(collision, L"NAME_COLLISION") && mathJsonEqual(L"/2/2/1", collision->getError()->getPath());
    testResult &= mathJsonError(mathJsonImport(L"[\"Block\",[\"Declare\",\"i\",{\"dict\":{\"value\":7}}]," + sum + L"]"), L"NAME_COLLISION");
    String function = L"[\"DefineFunction\",\"localSum\",[\"Function\",[\"Multiply\",\"n\"," + tupleSum + L"],\"n\"]]";
    auto result = mathJsonImportDefinition(function, i);
    testResult &= result->isSuccess() && std::dynamic_pointer_cast<Function>(result->getValue())->calculate(2) == 12;
    testResult &= mathJsonError(mathJsonImportDefinition(L"[\"DefineFunction\",\"i\",[\"Function\"," + sum + L",\"n\"]]"), L"NAME_COLLISION")
            && mathJsonError(mathJsonImport(L"[\"Sum\",\"i\",[\"Tuple\",\"i\",1]]"), L"INVALID_ARITY");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0515", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON reads explicit Boolean declaration attributes";
    TestCommonTools::consolePrintTestApiStart(515, testDescr);
    String prefix = L"[\"Declare\",\"x\",";
    std::vector<String> arguments = {L"{\"dict\":{\"value\":7,\"constant\":false}}", L"{\"dict\":{\"value\":7,\"constant\":\"False\"}}",
            L"[\"Dictionary\",[\"Tuple\",\"constant\",\"False\"],[\"Tuple\",\"value\",7]]"};
    bool testResult = true;
    for (const String& attributes : arguments) {
        auto result = mathJsonImportDefinition(prefix + attributes + L"]");
        ArgumentPtr argument = std::dynamic_pointer_cast<Argument>(result->getValue());
        testResult &= result->isSuccess() && argument && argument->getArgumentValue() == 7 && result->getDiagnostics()->isEmpty();
    }
    auto constant = mathJsonImportDefinition(prefix + L"{\"dict\":{\"value\":7,\"constant\":true}}]");
    ConstantPtr constantValue = std::dynamic_pointer_cast<Constant>(constant->getValue());
    testResult &= constant->isSuccess() && constantValue && constantValue->getConstantValue() == 7;
    testResult &= mathJsonError(mathJsonImportDefinition(prefix + L"{\"dict\":{\"value\":7,\"constant\":0}}]"), L"INVALID_SHAPE")
            && mathJsonError(mathJsonImportDefinition(prefix + L"[\"Dictionary\",[\"Tuple\",\"value\",7],[\"Tuple\",\"constant\",\"False\"],[\"Tuple\",\"constant\",\"True\"]]]"), L"INVALID_SHAPE")
            && mathJsonError(mathJsonImport(L"[\"If\",true,3,4]"), L"INVALID_SHAPE");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0516", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON exports numeric literal conditions with native rounding";
    TestCommonTools::consolePrintTestApiStart(516, testDescr);
    std::vector<String> sources = {L"if(2,3,4)", L"if(0,3,4)", L"if(-(2),3,4)", L"if(1e-15,3,4)"};
    std::vector<String> wires = {L"[\"If\",\"True\",3,4]", L"[\"If\",\"False\",3,4]", L"[\"If\",\"True\",3,4]", L"[\"If\",\"False\",3,4]"};
    std::vector<double> expected = {3, 4, 3, 4};
    bool testResult = true;
    for (std::size_t j = 0; j < sources.size(); j++) {
        ExpressionPtr source = new_Expression(sources[j]);
        String exported = mathJsonText(MathJSON::exportExpression(source));
        auto restored = mathJsonImport(exported);
        testResult &= source->calculate() == expected[j] && mathJsonEqual(wires[j], exported)
                && restored->isSuccess() && restored->getValue()->calculate() == expected[j];
    }
    mXparser::disableAlmostIntRounding();
    mXparser::disableCanonicalRounding();
    ExpressionPtr small = new_Expression(L"if(1e-15,3,4)");
    testResult &= small->calculate() == 3 && mathJsonEqual(wires[0], MathJSON::exportExpression(small));
    mXparser::enableAlmostIntRounding();
    mXparser::enableCanonicalRounding();
    FunctionPtr negate = new_Function(L"Negate(t)=t+1");
    testResult &= mathJsonError(mathJsonImport(L"[\"If\",2,3,4]"), L"UNSUPPORTED_DOMAIN")
            && mathJsonError(MathJSON::exportExpressionWithDiagnostics(new_Expression(L"if(Negate(2),3,4)", negate)), L"UNSUPPORTED_DOMAIN");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

class MathJsonUnusedArgument final : public Argument {
public:
    MathJsonUnusedArgument() : Argument(L"x", 7.0) {}
};

TEST_CASE("testApi0517", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON checks definition types only when used";
    TestCommonTools::consolePrintTestApiStart(517, testDescr);
    ArgumentPtr custom = std::make_shared<MathJsonUnusedArgument>();
    ExpressionPtr source = new_Expression(L"1+2", custom);
    auto imported = mathJsonImport(L"[\"Add\",1,2]", custom);
    bool testResult = source->calculate() == 3 && mathJsonEqual(L"[\"Add\",1,2]", MathJSON::exportExpression(source))
            && imported->isSuccess() && imported->getValue()->calculate() == 3
            && imported->getValue()->getArgument(L"x") == nullptr && imported->getDiagnostics()->isEmpty();
    testResult &= mathJsonError(MathJSON::exportDefinitionWithDiagnostics(custom), L"UNSUPPORTED_PROGRAM");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0518", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON imports standalone functions with unresolved references";
    TestCommonTools::consolePrintTestApiStart(518, testDescr);
    FunctionPtr source = new_Function(L"f", L"x+y+g(x)", L"x");
    ArgumentPtr y = new_Argument(L"y", 4.0);
    FunctionPtr g = new_Function(L"g(t)=2*t");
    source->addArguments(y);
    source->addFunctions(g);
    String wire = mathJsonText(MathJSON::exportDefinition(source));
    auto imported = mathJsonImportDefinition(wire);
    bool testResult = source->calculate(3) == 13 && imported->isSuccess()
            && imported->getDiagnostics()->size() == 2
            && mathJsonWarning(imported, 0, L"UNRESOLVED_SYMBOL", L"/2/1/2")
            && mathJsonWarning(imported, 1, L"UNRESOLVED_FUNCTION", L"/2/1/3");
    if (imported->isSuccess()) {
        FunctionPtr restored = std::dynamic_pointer_cast<Function>(imported->getValue());
        testResult &= !restored->checkSyntax();
        restored->addArguments(y);
        restored->addFunctions(g);
        testResult &= restored->checkSyntax() && restored->calculate(3) == 13;
    }
    auto complete = mathJsonImportDefinition(wire, y, g);
    testResult &= complete->isSuccess() && complete->getDiagnostics()->isEmpty()
            && std::dynamic_pointer_cast<Function>(complete->getValue())->calculate(3) == 13
            && mathJsonError(mathJsonImport(L"[\"Block\"," + wire + L",[\"f\",3]]"), L"UNRESOLVED_SYMBOL");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0519", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON wide flat arithmetic preserves native infix order";
    TestCommonTools::consolePrintTestApiStart(519, testDescr);
    mXparser::disableCanonicalRounding();
    mXparser::disableAlmostIntRounding();
    mXparser::disableUlpRounding();
    String add = L"[\"Add\",1e16,1,-1e16";
    String multiply = L"[\"Multiply\",1e-200,1e-200,1e200";
    String nativeAdd = L"1e16+1+(-1e16)";
    String nativeMultiply = L"1e-200*1e-200*1e200";
    String tooDeep = L"1";
    for (int i = 0; i < 300; i++) {
        add.append(L",1");
        multiply.append(L",1");
        nativeAdd.append(L"+1");
        nativeMultiply.append(L"*1");
        tooDeep = L"[\"Abs\"," + tooDeep + L"]";
    }
    String wires[] = {L"[\"Abs\"," + add.append(L"]") + L"]", multiply.append(L"]")};
    String sources[] = {L"abs(" + nativeAdd + L")", nativeMultiply};
    double expected[] = {300, 0};
    bool testResult = true;
    for (int j = 0; j < 2; j++) {
        auto imported = mathJsonImport(wires[j]);
        testResult &= new_Expression(sources[j])->calculate() == expected[j]
                && imported->isSuccess() && imported->getValue()->calculate() == expected[j];
        if (imported->isSuccess()) {
            auto restored = mathJsonImport(MathJSON::exportExpression(imported->getValue()));
            testResult &= restored->isSuccess() && restored->getValue()->calculate() == expected[j];
        }
    }
    auto grouped = mathJsonImport(L"[\"Add\",1e16,[\"Add\",-1e16,1]]");
    testResult &= grouped->isSuccess() && grouped->getValue()->calculate() == 0
            && mathJsonError(mathJsonImport(tooDeep), L"RESOURCE_LIMIT");
    mXparser::enableCanonicalRounding();
    mXparser::enableAlmostIntRounding();
    mXparser::enableUlpRounding();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0520", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON reads active builtin names from mXparser";
    TestCommonTools::consolePrintTestApiStart(520, testDescr);
    String cosineWire = L"[\"Cos\",0]";
    String shiftedDeclaration = L"[\"Declare\",\"shifted\",{\"dict\":{\"value\":2}}]";
    bool testResult = true;
    mXparser::modifyBuiltinToken(Function1Arg::COS_STR, S(L"shifted"));
    mXparser::modifyBuiltinToken(S(L"shifted"), S(L"fresh"));
    {
        const auto restore = mathJsonOnExit([] { mXparser::unmodifyBuiltinTokens(Function1Arg::COS_STR, L"shifted"); });
        int activeNames = 0;
        for (const String& name : std::vector<String>{L"shifted", L"fresh"}) {
            const String callText = name + L"(0)";
            ExpressionPtr nativeCall = new_Expression(callText);
            String declaration = L"[\"Declare\",\"" + name + L"\",{\"dict\":{\"value\":2}}]";
            if (nativeCall->checkSyntax()) {
                activeNames++;
                testResult &= nativeCall->calculate() == 1 && mathJsonError(mathJsonImportDefinition(declaration), L"NAME_COLLISION");
            } else {
                ArgumentPtr argument = new_Argument(name, 2.0);
                const String sourceText = name + L"+1";
                ExpressionPtr source = new_Expression(sourceText, argument);
                String wire = L"[\"Add\",\"" + name + L"\",1]";
                auto exported = MathJSON::exportExpressionWithDiagnostics(source);
                auto imported = mathJsonImport(wire, argument);
                auto definition = mathJsonImportDefinition(declaration);
                testResult &= source->calculate() == 3 && exported->isSuccess() && mathJsonEqual(wire, exported->getValue())
                        && imported->isSuccess() && imported->getValue()->calculate() == 3
                        && definition->isSuccess() && std::dynamic_pointer_cast<Argument>(definition->getValue())->getArgumentValue() == 2;
            }
        }
        auto cosine = mathJsonImport(cosineWire);
        testResult &= activeNames == 1 && cosine->isSuccess() && cosine->getValue()->calculate() == 1;
    }
    mXparser::removeBuiltinTokens(Function1Arg::COS_STR);
    mXparser::modifyBuiltinToken(Function1Arg::COS_STR, S(L"shifted"));
    {
        const auto restore = mathJsonOnExit([] {
            mXparser::unmodifyBuiltinTokens(Function1Arg::COS_STR);
            mXparser::unremoveBuiltinTokens(Function1Arg::COS_STR);
        });
        auto cosine = mathJsonImport(cosineWire);
        testResult &= new_Expression(L"shifted(0)")->calculate() == 1 && cosine->isSuccess() && cosine->getValue()->calculate() == 1
                && mathJsonError(mathJsonImportDefinition(shiftedDeclaration), L"NAME_COLLISION");
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0521", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON imports renamed builtin constants in brackets";
    TestCommonTools::consolePrintTestApiStart(521, testDescr);
    mXparser::modifyBuiltinToken(ConstantValue::TRUE_STR, S(L"[testTrue]"));
    mXparser::modifyBuiltinToken(ConstantValue::FALSE_STR, S(L"[testFalse]"));
    std::vector<String> sources = {L"if([testTrue],3,4)", L"if([testFalse],3,4)"};
    std::vector<String> wires = {L"[\"If\",\"True\",3,4]", L"[\"If\",\"False\",3,4]"};
    std::vector<double> expected = {3, 4};
    bool testResult = true;
    for (std::size_t i = 0; i < sources.size(); i++) {
        ExpressionPtr source = new_Expression(sources[i]);
        auto exported = MathJSON::exportExpressionWithDiagnostics(source);
        auto imported = mathJsonImport(exported->getValue());
        testResult &= source->calculate() == expected[i] && exported->isSuccess() && mathJsonEqual(wires[i], exported->getValue())
                && imported->isSuccess() && imported->getValue()->calculate() == expected[i];
    }
    mXparser::unmodifyBuiltinTokens(ConstantValue::TRUE_STR, ConstantValue::FALSE_STR);
    mXparser::removeBuiltinTokens(ConstantValue::TRUE_STR);
    testResult &= mathJsonError(mathJsonImport(L"[\"If\",\"True\",3,4]"), L"BUILTIN_UNAVAILABLE");
    mXparser::unremoveBuiltinTokens(ConstantValue::TRUE_STR);
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0522", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON budgets long decimal atoms by processed text length";
    TestCommonTools::consolePrintTestApiStart(522, testDescr);
    String digits = L"1.";
    for (int i = 0; i < 1022; ++i) digits += L'0';
    const String decimal = digits;
    String atom = L"{\"num\":\"" + decimal + L"\"}";
    String wire = L"[\"Add\"";
    for (int i = 0; i < 800; ++i) wire += L',' + atom;
    wire += L']';
    auto imported = mathJsonImport(wire);
    auto exported = MathJSON::exportExpressionWithDiagnostics(new_Expression(decimal));
    bool testResult = imported->isSuccess() && imported->getValue()->calculate() == 800
            && exported->isSuccess() && mathJsonEqual(L"1", exported->getValue())
            && mathJsonError(mathJsonImport(L"{\"num\":\"" + decimal + L"0\"}"), L"RESOURCE_LIMIT");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

namespace {
class MathJsonReferenceArgument final : public Argument {
public:
    MathJsonReferenceArgument(const Char* name, double value) : Argument(name, value) {}
};

class MathJsonReferenceConstant final : public Constant {
public:
    MathJsonReferenceConstant() : Constant(L"constK", 3.0) {}
};

class MathJsonReferenceFunction final : public Function {
public:
    MathJsonReferenceFunction() : Function(L"funF(t)=t+1") {}
};
}

TEST_CASE("testApi0523", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON formula references preserve supplied subclass instances";
    TestCommonTools::consolePrintTestApiStart(523, testDescr);
    ArgumentPtr x = std::make_shared<MathJsonReferenceArgument>(L"argX", 2);
    ConstantPtr k = std::make_shared<MathJsonReferenceConstant>();
    FunctionPtr f = std::make_shared<MathJsonReferenceFunction>();
    x->postConstructorSync();
    k->postConstructorSync();
    f->postConstructorSync();
    ExpressionPtr source = new_Expression(L"argX+constK*funF(2)", x, k, f);
    String wire = L"[\"Add\",\"argX\",[\"Multiply\",\"constK\",[\"funF\",2]]]";
    auto exported = MathJSON::exportExpressionWithDiagnostics(source);
    auto imported = mathJsonImport(wire, x, k, f);
    bool testResult = source->calculate() == 11 && exported->isSuccess() && mathJsonEqual(wire, exported->getValue())
            && exported->getDiagnostics()->size() == 3 && imported->isSuccess() && imported->getDiagnostics()->size() == 3;
    for (int i = 0; i < 3 && testResult; i++)
        testResult &= mathJsonEqual(L"EXTERNAL_DEFINITION", exported->getDiagnostics()->get(i)->getCode())
                && mathJsonEqual(L"EXTERNAL_DEFINITION", imported->getDiagnostics()->get(i)->getCode());
    if (imported->isSuccess()) {
        ExpressionPtr restored = imported->getValue();
        testResult &= restored->getArgument(L"argX") == x && restored->getConstant(L"constK") == k
                && restored->getFunction(L"funF") == f && restored->calculate() == 11;
        x->setArgumentValue(7);
        k->setConstantValue(4);
        testResult &= restored->calculate() == 19 && source->calculate() == 19;
    }
    ArgumentPtr other = std::make_shared<MathJsonReferenceArgument>(L"otherX", 5);
    other->postConstructorSync();
    String pairWire = L"[\"Add\",\"argX\",\"otherX\"]";
    auto pairExport = MathJSON::exportExpressionWithDiagnostics(new_Expression(L"argX+otherX", x, other));
    auto pairImport = mathJsonImport(pairWire, x, other);
    testResult &= *x == *other && pairExport->isSuccess() && mathJsonEqual(pairWire, pairExport->getValue())
            && pairExport->getDiagnostics()->size() == 2 && pairImport->isSuccess()
            && pairImport->getValue()->getArgument(L"argX") == x && pairImport->getValue()->getArgument(L"otherX") == other
            && pairImport->getDiagnostics()->size() == 2 && pairImport->getValue()->calculate() == 12;
    auto unresolved = mathJsonImport(wire);
    testResult &= unresolved->isSuccess() && unresolved->getDiagnostics()->size() == 3
            && !unresolved->getValue()->checkSyntax();
    testResult &= mathJsonError(mathJsonImport(L"[\"funF\",1,2]", f), L"INVALID_ARITY");
    testResult &= mathJsonError(MathJSON::exportDefinitionWithDiagnostics(x), L"UNSUPPORTED_PROGRAM")
            && mathJsonError(MathJSON::exportDefinitionWithDiagnostics(k), L"UNSUPPORTED_PROGRAM")
            && mathJsonError(MathJSON::exportDefinitionWithDiagnostics(f), L"UNSUPPORTED_PROGRAM")
            && mathJsonError(MathJSON::exportProgramWithDiagnostics(source), L"UNSUPPORTED_PROGRAM")
            && mathJsonError(mathJsonImport(L"[\"Block\"," + wire + L"]", x, k, f), L"UNSUPPORTED_PROGRAM");
    String definition = L"[\"DefineFunction\",\"funG\",[\"Function\",[\"Add\",\"t\",\"argX\"],\"t\"]]";
    FunctionPtr declarationSource = new_Function(L"funG(t)=t+argX");
    declarationSource->addDefinitions(x);
    testResult &= declarationSource->calculate(2) == 9
            && mathJsonError(mathJsonImportDefinition(definition, x), L"UNSUPPORTED_PROGRAM")
            && mathJsonError(MathJSON::exportDefinitionWithDiagnostics(declarationSource), L"UNSUPPORTED_PROGRAM");
    RecursiveArgumentPtr recursive = new_RecursiveArgument(L"recR(n)=n");
    testResult &= mathJsonError(mathJsonImport(L"\"recR\"", recursive), L"UNSUPPORTED_PROGRAM");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0524", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON reports input and function arity errors at their validation stage";
    TestCommonTools::consolePrintTestApiStart(524, testDescr);
    FunctionPtr f = new_Function(L"curveF(t)=2*t");
    String wire = L"[\"curveF\",2]";
    ExpressionPtr source = new_Expression(L"curveF(2)", f);
    auto exported = MathJSON::exportExpressionWithDiagnostics(source);
    auto imported = mathJsonImport(wire, f);
    bool testResult = source->calculate() == 4 && exported->isSuccess() && mathJsonEqual(wire, exported->getValue())
            && mathJsonWarning(exported, 0, L"EXTERNAL_DEFINITION", L"")
            && imported->isSuccess() && imported->getValue()->getFunction(L"curveF") == f
            && imported->getValue()->calculate() == 4;
    testResult &= mathJsonError(MathJSON::exportExpressionWithDiagnostics(new_Expression(L"curveF(2,3)", f)), L"INVALID_ARITY")
            && mathJsonError(mathJsonImport(L"[\"curveF\",2,3]", f), L"INVALID_ARITY")
            && mathJsonError(MathJSON::exportDefinitionWithDiagnostics(new_Function(L"outerF(t)=curveF(t,3)", f)), L"INVALID_ARITY")
            && mathJsonError(MathJSON::exportExpressionWithDiagnostics(new_Expression(L"sin(2,3)")), L"INVALID_ARITY");
    testResult &= mathJsonError(mathJsonImport(L"[", f), L"INVALID_JSON")
            && mathJsonError(mathJsonImportDefinition(L"[", f), L"INVALID_JSON")
            && mathJsonError(mathJsonImport(L"[\"Error\"]", f), L"INPUT_ERROR")
            && mathJsonError(mathJsonImportDefinition(L"[\"Error\"]", f), L"INPUT_ERROR");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0525", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON rejects an invalid root before processing definitions";
    TestCommonTools::consolePrintTestApiStart(525, testDescr);
    ArgumentPtr x = new_Argument(L"x", 2);
    String declaration = L"[\"Declare\",\"x\",{\"dict\":{\"value\":3}}]";
    bool testResult = mathJsonError(mathJsonImport(declaration, x), L"INVALID_ROOT")
            && mathJsonError(mathJsonImportDefinition(L"[\"Add\",\"x\",1]", x), L"INVALID_ROOT")
            && mathJsonError(mathJsonImportDefinition(L"[\"Block\",1]", x), L"INVALID_ROOT")
            && mathJsonError(mathJsonImport(L"[\"Block\"]", x), L"INVALID_ROOT")
            && mathJsonError(mathJsonImport(L"[\"Block\",[\"Block\",1]]", x), L"INVALID_ROOT")
            && mathJsonError(mathJsonImport(L"[\"Block\"," + declaration + L"," + declaration + L"]", x), L"INVALID_ROOT")
            && x->getArgumentValue() == 2;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0526", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON exchanges names that start with an underscore";
    TestCommonTools::consolePrintTestApiStart(526, testDescr);
    ArgumentPtr offset = new_Argument(L"_offset", 2);
    bool testResult = true;
    for (const String& name : {String(L"_scale"), String(L"_mxp0")}) {
        const String definitionSource = name + L"(_v)=2*_v";
        FunctionPtr scale = new_Function(definitionSource);
        String wire = L"[\"Add\",\"_offset\",[\"" + name + L"\",3]]";
        const String expressionSource = L"_offset+" + name + L"(3)";
        ExpressionPtr source = new_Expression(expressionSource, offset, scale);
        auto exported = MathJSON::exportExpressionWithDiagnostics(source);
        auto imported = mathJsonImport(wire, offset, scale);
        auto block = mathJsonImport(L"[\"Block\"," + wire + L"]", offset, scale);
        auto program = mathJsonImport(MathJSON::exportProgram(source));
        String declaration = L"[\"DefineFunction\",\"outerF\",[\"Function\",[\"" + name + L"\",\"t\"],\"t\"]]";
        auto definition = mathJsonImportDefinition(declaration, scale);
        testResult &= source->calculate() == 8 && exported->isSuccess() && mathJsonEqual(wire, exported->getValue())
                && imported->isSuccess() && imported->getValue()->getArgument(L"_offset") == offset
                && imported->getValue()->getFunction(name) == scale && imported->getValue()->calculate() == 8
                && block->isSuccess() && block->getValue()->calculate() == 8
                && program->isSuccess() && program->getValue()->calculate() == 8
                && definition->isSuccess() && std::dynamic_pointer_cast<Function>(definition->getValue())->calculate(3) == 6;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0527", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON retains flat arithmetic and explicit grouping";
    TestCommonTools::consolePrintTestApiStart(527, testDescr);
    std::vector<String> wires = {L"[\"Add\",1,2,3]", L"[\"Multiply\",2,3,4]",
            L"[\"Add\",[\"Add\",1,2],3]", L"[\"Multiply\",2,[\"Multiply\",3,4]]"};
    double expected[] = {6, 24, 6, 24};
    bool testResult = true;
    for (std::size_t i = 0; i < wires.size(); i++) {
        auto imported = mathJsonImport(wires[i]);
        testResult &= imported->isSuccess() && imported->getValue()->calculate() == expected[i]
                && mathJsonEqual(wires[i], MathJSON::exportExpression(imported->getValue()));
    }
    ArgumentPtr x = new_Argument(L"x", 3);
    FunctionPtr f = new_Function(L"f", L"x", mathJsonDefinitions(x));
    FunctionPtr g = new_Function(L"g", L"x", mathJsonDefinitions(x));
    f->setParametersNumber(1);
    g->setParametersNumber(1);
    ExpressionPtr source = new_Expression(L"(x)+(f(4))+((x)+(g(9)))", x, f, g);
    String wire = L"[\"Add\",\"x\",[\"f\",4],[\"Add\",\"x\",[\"g\",9]]]";
    auto exported = MathJSON::exportExpressionWithDiagnostics(source);
    testResult &= exported->isSuccess() && mathJsonEqual(wire, exported->getValue())
            && source->calculate() == 19 && x->getArgumentValue() == 4;
    x->setArgumentValue(3);
    auto restored = mathJsonImport(exported->getValue(), x, f, g);
    testResult &= restored->isSuccess() && restored->getValue()->calculate() == 19 && x->getArgumentValue() == 4;
    x->setArgumentValue(3);
    String grouped = L"[\"Add\",[\"Add\",\"x\",[\"f\",4]],[\"Add\",\"x\",[\"g\",9]]]";
    auto importedGroup = mathJsonImport(grouped, x, f, g);
    testResult &= importedGroup->isSuccess() && importedGroup->getValue()->calculate() == 19
            && x->getArgumentValue() == 9 && mathJsonEqual(grouped, MathJSON::exportExpression(importedGroup->getValue()));
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0528", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON emits simple operands without changing operator grouping";
    TestCommonTools::consolePrintTestApiStart(528, testDescr);
    std::vector<String> wires = {L"[\"Multiply\",2,[\"Add\",1,[\"Sin\",[\"Divide\",\"Pi\",2]]]]",
            L"[\"Subtract\",8,[\"Subtract\",4,1]]", L"[\"Power\",-2,2]",
            L"[\"Add\",2,[\"Multiply\",3,4]]", L"[\"Divide\",[\"Negate\",\"Pi\"],\"Pi\"]",
            L"[\"Power\",2,[\"Factorial\",3]]"};
    std::vector<String> sources = {L"2*(1+sin(pi/2))", L"8-(4-1)", L"(-2)^2", L"2+(3*4)", L"(-(pi))/pi", L"2^((3)!)"};
    double values[] = {4, 5, 4, 14, -1, 64};
    bool testResult = true;
    for (std::size_t i = 0; i < wires.size(); i++) {
        auto imported = mathJsonImport(wires[i]);
        testResult &= imported->isSuccess() && mathJsonEqual(sources[i], imported->getValue()->getExpressionString())
                && imported->getValue()->calculate() == values[i];
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0529", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON preserves evaluation order for functions sharing a parameter";
    TestCommonTools::consolePrintTestApiStart(529, testDescr);
    ArgumentPtr x = new_Argument(L"x", 3);
    ArgumentPtr y = new_Argument(L"y", 0);
    FunctionPtr g = new_Function(L"g", L"x", mathJsonDefinitions(x));
    FunctionPtr h = new_Function(L"h", L"x+0*y", mathJsonDefinitions(y, x));
    g->setParametersNumber(1);
    h->setParametersNumber(1);
    String wire = L"[\"Add\",[\"Abs\",[\"h\",0]],[\"Max\",[\"Add\",[\"g\",9],0]]]";
    auto imported = mathJsonImport(wire, x, g, h);
    bool testResult = imported->isSuccess()
            && mathJsonEqual(L"(abs(h(0)))+(max((g(9))+(0)))", imported->getValue()->getExpressionString())
            && imported->getValue()->calculate() == 18 && x->getArgumentValue() == 9;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0530", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "RecursiveArgument bounds automatic memoization";
    TestCommonTools::consolePrintTestApiStart(530, testDescr);
    ArgumentPtr offset = new_Argument("offset", 1.0);
    RecursiveArgumentPtr r = new_RecursiveArgument("r(n)=n+offset", offset);
    int limit = 65536;
    double firstSmall = r->getArgumentValue(8);
    double firstLarge = r->getArgumentValue(limit);
    offset->setArgumentValue(2);
    double cachedSmall = r->getArgumentValue(8);
    double recalculatedLarge = r->getArgumentValue(limit);
    r->addBaseCase(limit + 1, 42);
    double explicitLarge = r->getArgumentValue(limit + 1);
    double firstInExistingSlot = r->getArgumentValue(limit);
    offset->setArgumentValue(3);
    double cachedInExistingSlot = r->getArgumentValue(limit);
    r->resetAllCases();
    double afterReset = r->getArgumentValue(limit + 1);
    bool testResult = firstSmall == 9 && firstLarge == limit + 1
            && cachedSmall == 9 && recalculatedLarge == limit + 2
            && explicitLarge == 42 && firstInExistingSlot == limit + 2
            && cachedInExistingSlot == limit + 2 && afterReset == limit + 4;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0531", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Iterated operators check progress and bound sample collection";
    TestCommonTools::consolePrintTestApiStart(531, testDescr);
    ArgumentPtr index = new_Argument(UTF("i"), 0.0);
    ExpressionPtr value = new_Expression(UTF("i"), index);
    ExpressionPtr one = new_Expression(UTF("1"));
    double tinyStep = 2.7755575615628914e-17;
    bool testResult = true;
    for (int direction : {1, -1}) {
        double from = direction > 0 ? 1 : 2;
        double to = direction > 0 ? 2 : 1;
        double delta = direction * tinyStep;
        testResult &= Double::isNaN(NumberTheory::sigmaSummation(value, index, from, to, delta));
        testResult &= Double::isNaN(NumberTheory::piProduct(value, index, from, to, delta));
        testResult &= Double::isNaN(NumberTheory::min(value, index, from, to, delta));
        testResult &= Double::isNaN(NumberTheory::max(value, index, from, to, delta));
        testResult &= Double::isNaN(Statistics::avg(value, index, from, to, delta));
        testResult &= Double::isNaN(Statistics::var(value, index, from, to, delta));
        testResult &= Double::isNaN(Statistics::std(value, index, from, to, delta));
        testResult &= MathFunctions::getFunctionValues(value, index, from, to, delta) == nullptr;
    }
    mXparser::disableCanonicalRounding();
    testResult &= Double::isNaN(NumberTheory::sigmaSummation(value, index, 1.0, 2.0, tinyStep));
    testResult &= Double::isNaN(NumberTheory::sigmaSummation(value, index, 2.0, 1.0, -tinyStep));
    testResult &= Double::isNaN(NumberTheory::piProduct(value, index, 1.0, 2.0, tinyStep));
    testResult &= Double::isNaN(NumberTheory::piProduct(value, index, 2.0, 1.0, -tinyStep));
    testResult &= NumberTheory::sigmaSummation(value, index, 1.0, 4.0, 2.0) == 4;
    testResult &= NumberTheory::piProduct(value, index, 4.0, 1.0, -2.0) == 8;
    testResult &= Statistics::avg(value, index, 1.0, 4.0, 2.0) == 2;
    testResult &= NumberTheory::sigmaSummation(value, index, 1.0, 4.0, Double::POSITIVE_INFINITY) == 1;
    testResult &= NumberTheory::max(value, index, 1.0, 4.0, Double::POSITIVE_INFINITY) == 4;
    testResult &= Double::isNaN(NumberTheory::min(one, index, Double::NEGATIVE_INFINITY, 4.0, 1.0));
    ArrayPtr<double> ascending = MathFunctions::getFunctionValues(value, index, 1.0, 4.0, 2.0);
    testResult &= ascending != nullptr && ascending->length == 3
            && (*ascending)(0) == 1 && (*ascending)(1) == 3 && (*ascending)(2) == 4;
    ArrayPtr<double> descending = MathFunctions::getFunctionValues(value, index, 4.0, 1.0, -2.0);
    testResult &= descending != nullptr && descending->length == 3
            && (*descending)(0) == 4 && (*descending)(1) == 2 && (*descending)(2) == 1;
    testResult &= MathFunctions::getFunctionValues(one, index, 1.0, 1'000'001.0, 1.0) == nullptr;
    testResult &= one->calculate() == 1;
    {
        CancelDomain domain;
        index->setArgumentValue(7);
        mXparser::cancelCalculation(domain.id);
        testResult &= Double::isNaN(Statistics::stdWithCancel(one, index, 1.0, 3.0, 1.0, domain.id));
        testResult &= index->getArgumentValue() == 7;
        testResult &= Statistics::varWithCancel(one, index, 2.0, 2.0, 1.0, domain.id) == 0;
        testResult &= index->getArgumentValue() == 2;
        mXparser::resetCalculationCancellation(domain.id);
        Ptr<CancelGateState> state = std::make_shared<CancelGateState>();
        ExpressionPtr gated = new_Expression(UTF("gate(i)"), index, cancelFunction("gate", state));
        double stopped = cancelDuring([&] { return Statistics::varWithCancel(gated, index, 1.0, 3.0, 1.0, domain.id); }, state, domain.id);
        testResult &= Double::isNaN(stopped) && index->getArgumentValue() == 1;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0532", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Global syntax settings revalidate cached expressions and preserve buffer-independent syntax";
    TestCommonTools::consolePrintTestApiStart(532, testDescr);
    bool testResult = mXparser::getMaxAllowedSyntaxNestingDepth() == 256
            && mXparser::getMaxAllowedSyntaxDependencyDepth() == 256
            && mXparser::getShortSyntaxBufferSize() == 256;
    StringPtr reason = StringModel::getStringResources()->RECURSION_CALLS_COUNTER_EXCEEDED;
    ExpressionPtr nested = new_Expression(UTF("((1+1))"));
    testResult &= nested->checkLexSyntax() && nested->calculate() == 2 && nested->calculate() == 2;
    for (int bufferSize : {1, 2, 3, 4, 255, 256, 257, 4096}) {
        mXparser::setShortSyntaxBufferSize(bufferSize);
        testResult &= mXparser::getShortSyntaxBufferSize() == bufferSize && nested->checkLexSyntax();
        testResult &= new_Expression(UTF("1"))->checkLexSyntax() && new_Expression(UTF("1+1"))->checkLexSyntax();
    }
    const String term = UTF("sin([m])+(1(+)0)+12+");
    for (int bufferSize : {512, 4096}) {
        for (int length : {bufferSize - 1, bufferSize}) {
            String builder;
            builder.reserve(length);
            while (builder.length() + term.length() < static_cast<std::size_t>(length)) builder += term;
            while (builder.length() < static_cast<std::size_t>(length)) builder += UTF('1');
            const String valid = std::move(builder);
            const String invalid = valid.substr(0, length - 1) + UTF(")");
            for (const String &text : {valid, invalid}) {
                bool expected = text == valid;
                mXparser::setShortSyntaxBufferSize(1);
                ExpressionPtr longPath = new_Expression(text.c_str());
                bool lex = longPath->checkLexSyntax();
                const String lexMessage = *longPath->getErrorMessage();
                bool syntax = longPath->checkSyntax();
                const String syntaxMessage = *longPath->getErrorMessage();

                mXparser::setShortSyntaxBufferSize(bufferSize);
                ExpressionPtr configuredPath = new_Expression(text.c_str());
                testResult &= configuredPath->checkLexSyntax() == lex
                        && *configuredPath->getErrorMessage() == lexMessage;
                testResult &= configuredPath->checkSyntax() == syntax
                        && *configuredPath->getErrorMessage() == syntaxMessage;
                testResult &= lex == expected && syntax == expected;
            }
        }
    }
    mXparser::setShortSyntaxBufferSize(512);
    testResult &= mXparser::getShortSyntaxBufferSize() == 512 && nested->checkLexSyntax();
    mXparser::setShortSyntaxBufferSize(4097);
    testResult &= mXparser::getShortSyntaxBufferSize() == 512;

    mXparser::setMaxAllowedSyntaxNestingDepth(1);
    mXparser::setMaxAllowedSyntaxNestingDepth(257);
    testResult &= mXparser::getMaxAllowedSyntaxNestingDepth() == 1 && new_Expression(UTF("(1+1)"))->checkLexSyntax();
    testResult &= !nested->checkLexSyntax() && StringUtils::contains(nested->getErrorMessage(), reason);
    testResult &= !nested->checkSyntax() && StringUtils::contains(nested->getErrorMessage(), reason) && Double::isNaN(nested->calculate());
    mXparser::setDefaultMaxAllowedSyntaxNestingDepth();
    mXparser::setDefaultShortSyntaxBufferSize();
    testResult &= nested->checkSyntax() && nested->calculate() == 2 && mXparser::getShortSyntaxBufferSize() == 256;

    SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
    ExpressionPtr restored = SerializationUtils::deserializeFromBytes<Expression>(SerializationUtils::serializeToBytes(nested));
    SerializationUtils::disableBinarySerialization();
    testResult &= restored != nullptr && restored->checkSyntax()
            && !StringUtils::contains(restored->getErrorMessage(), StringModel::getStringResources()->ALREADY_CHECKED_NO_ERRORS);

    ArgumentPtr leaf = new_Argument(UTF("cfg0"), UTF("1"));
    ArgumentPtr middle = new_Argument(UTF("cfg1"), UTF("cfg0"), leaf);
    ExpressionPtr dependent = new_Expression(UTF("cfg1"), middle);
    testResult &= dependent->checkSyntax();
    mXparser::setMaxAllowedSyntaxDependencyDepth(1);
    mXparser::setMaxAllowedSyntaxDependencyDepth(0);
    testResult &= mXparser::getMaxAllowedSyntaxDependencyDepth() == 1;
    testResult &= !dependent->checkSyntax() && StringUtils::contains(dependent->getErrorMessage(), reason);
    mXparser::setDefaultMaxAllowedSyntaxDependencyDepth();
    testResult &= dependent->checkSyntax() && dependent->calculate() == 1;

    mXparser::setMaxAllowedSyntaxNestingDepth(1);
    mXparser::setMaxAllowedSyntaxDependencyDepth(1);
    mXparser::setShortSyntaxBufferSize(512);
    mXparser::setDefaultOptions();
    testResult &= mXparser::getMaxAllowedSyntaxNestingDepth() == 256
            && mXparser::getMaxAllowedSyntaxDependencyDepth() == 256
            && mXparser::getShortSyntaxBufferSize() == 256;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0533", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult;
    std::string testDescr = "Numerical derivative order limit and convergent integration";
    TestCommonTools::consolePrintTestApiStart(533, testDescr);

    ArgumentPtr x = new_Argument(UTF("x"), 2.0);
    ArgumentPtr order = new_Argument(UTF("order"), 10.4);
    ExpressionPtr expression = new_Expression(UTF("dern(1, order, x)"), order, x);
    ExpressionPtr constant = new_Expression(UTF("1"), x);
    StringResourcesPtr saved = StringModel::getStringResources();
    StringModel::setStringResources(StringResources::languagePolish());
    testResult = expression->calculate() == 0;
    StringPtr previousDiagnostic = S(*expression->getErrorMessage());
    order->setArgumentValue(10.6);
    testResult &= Double::isNaN(expression->calculate()) && expression->getSyntaxStatus() && x->getArgumentValue() == 2;
    testResult &= StringUtils::startsWith(expression->getErrorMessage(), previousDiagnostic)
            && StringUtils::contains(expression->getErrorMessage(), UTF("Rząd pochodnej przekracza dopuszczalne maksimum."));
    order->setArgumentValue(2.4);
    testResult &= expression->calculate() == 0;
    testResult &= Calculus::derivativeNth(constant, 2, x, 0, Calculus::RIGHT_DERIVATIVE, 1e-8, 2) == 0;
    testResult &= Calculus::derivativeNth(constant, 3, x, 0, Calculus::RIGHT_DERIVATIVE, 1e-8, 2) == 0;
    testResult &= Calculus::integralTrapezoid(constant, x, 0, 1, 1e-8, 31) == 1;
    StringModel::setStringResources(saved);

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

namespace {
    bool rechecksBuiltinTokenConfiguration(const ExpressionPtr &expression) {
        StringPtr alreadyChecked = StringModel::getStringResources()->ALREADY_CHECKED_NO_ERRORS;
        return expression->checkSyntax() && !StringUtils::contains(expression->getErrorMessage(), alreadyChecked)
                && expression->checkSyntax() && StringUtils::contains(expression->getErrorMessage(), alreadyChecked);
    }

    class TokenSnapshotChange final : public FunctionExtension {
        double value = 0;

    public:
        int getParametersNumber() override { return 1; }
        StringPtr getParameterName(int index) override { return S(UTF("x")); }
        void setParameterValue(int index, double value) override { this->value = value; }
        double calculate() override {
            mXparser::unmodifyBuiltinTokens(UTF("cos"));
            return value;
        }
        FunctionExtensionPtr clone() override { return std::make_shared<TokenSnapshotChange>(); }
    };
}

TEST_CASE("testApi0534", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult;
    std::string testDescr = "Built-in token configuration stays coherent across parsing and cache updates";
    TestCommonTools::consolePrintTestApiStart(534, testDescr);

    mXparser::unremoveAllBuiltinTokens();
    ExpressionPtr expression = new_Expression(UTF("cos(0)+1"));
    testResult = rechecksBuiltinTokenConfiguration(expression) && expression->calculate() == 2;
    StringPtr removedName = S(UTF("cos"));
    mXparser::removeBuiltinTokens(removedName);
    *removedName = UTF("tan");
    ArrayPtr<StringPtr> removed = mXparser::getBuiltinTokensToRemove();
    testResult &= removed->length == 1 && *(*removed)(0) == UTF("cos");
    if (removed->length == 1) *(*removed)(0) = UTF("sin");
    testResult &= !expression->checkSyntax();
    mXparser::unremoveBuiltinTokens(UTF("cos"));
    testResult &= rechecksBuiltinTokenConfiguration(expression);

    mXparser::setToOverrideBuiltinTokens();
    testResult &= mXparser::checkIfsetToOverrideBuiltinTokens() && rechecksBuiltinTokenConfiguration(expression);
    mXparser::setNotToOverrideBuiltinTokens();
    testResult &= !mXparser::checkIfsetToOverrideBuiltinTokens() && rechecksBuiltinTokenConfiguration(expression);
    mXparser::setMaxAllowedSyntaxNestingDepth(8);
    testResult &= rechecksBuiltinTokenConfiguration(expression);
    mXparser::setDefaultMaxAllowedSyntaxNestingDepth();
    testResult &= rechecksBuiltinTokenConfiguration(expression);

    StringPtr newToken = S(UTF("snapshotcos"));
    mXparser::modifyBuiltinToken(S(UTF("cos")), newToken, S(UTF("snapshot description")));
    *newToken = UTF("unused");
    ArrayPtr<StringPtr> modified = mXparser::getBuiltinTokensToModify();
    testResult &= modified->rows == 1 && *(*modified)(0, 0) == UTF("cos")
            && *(*modified)(0, 1) == UTF("snapshotcos") && *(*modified)(0, 2) == UTF("snapshot description");
    if (modified->rows == 1) *(*modified)(0, 1) = UTF("unused");
    ExpressionPtr renamed = new_Expression(UTF("snapshotcos(0)+1"));
    testResult &= rechecksBuiltinTokenConfiguration(renamed) && renamed->calculate() == 2;
    mXparser::setDefaultOptions();
    testResult &= !renamed->checkSyntax() && rechecksBuiltinTokenConfiguration(expression);

    mXparser::modifyBuiltinToken(UTF("cos"), UTF("snapshotcos"));
    const FunctionExtensionPtr callback = std::make_shared<TokenSnapshotChange>();
    FunctionPtr gate = new_Function(UTF("snapshotgate"), callback);
    ExpressionPtr nested = new_Expression(UTF("sum(i,snapshotgate(1),1,snapshotcos(0))"), gate);
    testResult &= nested->calculate() == 1;
    testResult &= !nested->checkSyntax();
    mXparser::unmodifyAllBuiltinTokens();

    std::promise<void> start;
    std::future<void> ready = start.get_future();
    bool writerFailed = false;
    std::thread writer([&] {
        try {
            ready.wait();
            for (int i = 0; i < 64; i++) {
                mXparser::removeBuiltinTokens(UTF("sin"), UTF("cos"));
                mXparser::unremoveBuiltinTokens(UTF("sin"), UTF("cos"));
            }
        } catch (...) {
            writerFailed = true;
        }
    });
    start.set_value();
    for (int i = 0; i < 64; i++) {
        ArrayPtr<StringPtr> current = mXparser::getBuiltinTokensToRemove();
        testResult &= current->length == 0 || current->length == 2 && *(*current)(0) == UTF("sin") && *(*current)(1) == UTF("cos");
        testResult &= new_Expression(UTF("2+abs(1)"))->calculate() == 3;
    }
    writer.join();
    testResult &= !writerFailed;
    testResult &= mXparser::getBuiltinTokensToRemove()->length == 0 && rechecksBuiltinTokenConfiguration(expression);

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

namespace {
    class EvaluationDepthProbe final : public FunctionExtension {
        const ExpressionPtr nested = new_Expression(UTF("2+2"));

    public:
        int samples = 0;
        bool receivedNaN = false;

        int getParametersNumber() override { return 1; }
        StringPtr getParameterName(int index) override { return S(UTF("x")); }
        void setParameterValue(int index, double value) override {}
        double calculate() override {
            samples++;
            mXparser::setMaxAllowedEvaluationDepth(1);
            double result = nested->calculate();
            receivedNaN = Double::isNaN(result);
            return result;
        }
        FunctionExtensionPtr clone() override { return std::make_shared<EvaluationDepthProbe>(); }
    };
}

TEST_CASE("testApi0535", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult;
    std::string testDescr = "Local recursion limit permits the last level and releases the object";
    TestCommonTools::consolePrintTestApiStart(535, testDescr);

    FunctionPtr f = new_Function(UTF("f(n) = if(n > 0, f(n-1) + 1, 0)"));
    FunctionPtr g = new_Function(UTF("g(n) = if(n > 0, g(n-1) + 1, 0)"));
    mXparser::setMaxAllowedRecursionDepth(3);
    ExpressionPtr atLimit = new_Expression(UTF("f(1) + g(0)"), f, g);
    testResult = atLimit->calculate() == 1 && atLimit->calculate() == 1;

    ArgumentPtr n = new_Argument(UTF("n"), 2.0);
    ExpressionPtr fallback = new_Expression(UTF("f(n) ?? 7"), f, n);
    testResult &= fallback->calculate() == 7 && StringUtils::contains(fallback->getErrorMessage(),
            StringModel::getStringResources()->RECURSION_CALLS_COUNTER_EXCEEDED);
    n->setArgumentValue(1);
    testResult &= fallback->calculate() == 1 && fallback->calculate() == 1
            && !StringUtils::contains(fallback->getErrorMessage(), StringModel::getStringResources()->RECURSION_CALLS_COUNTER_EXCEEDED);
    mXparser::setDefaultMaxAllowedRecursionDepth();

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0536", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult;
    std::string testDescr = "Evaluation depth applies to the whole operation and every numerical sample";
    TestCommonTools::consolePrintTestApiStart(536, testDescr);

    int defaultDepth = mXparser::getMaxAllowedEvaluationDepth();
    StringPtr reason = StringModel::getStringResources()->EVALUATION_DEPTH_LIMIT_EXCEEDED;
    ExpressionPtr sums = new_Expression(UTF("sum(i,1,2,sum(j,1,2,i+j)) ?? 7"));
    mXparser::setMaxAllowedEvaluationDepth(3);
    mXparser::setMaxAllowedEvaluationDepth(0);
    testResult = mXparser::getMaxAllowedEvaluationDepth() == 3 && sums->calculate() == 12;
    mXparser::setMaxAllowedEvaluationDepth(2);
    testResult &= Double::isNaN(sums->calculate()) && StringUtils::contains(sums->getErrorMessage(), reason);
    mXparser::setMaxAllowedEvaluationDepth(3);
    testResult &= sums->calculate() == 12 && !StringUtils::contains(sums->getErrorMessage(), reason);

    ArgumentPtr x = new_Argument(UTF("x"), 0.0);
    auto probe = std::make_shared<EvaluationDepthProbe>();
    const FunctionExtensionPtr extension = probe;
    FunctionPtr sample = new_Function(UTF("depthprobe"), extension);
    ExpressionPtr integrand = new_Expression(UTF("depthprobe(x)"), sample, x);
    mXparser::setMaxAllowedEvaluationDepth(2);
    testResult &= Calculus::integralTrapezoid(integrand, x, 0, 1, 1e-8, 1) == 4;
    int samples = probe->samples;
    testResult &= samples > 1 && mXparser::getMaxAllowedEvaluationDepth() == 1;
    testResult &= Double::isNaN(Calculus::integralTrapezoid(integrand, x, 0, 1, 1e-8, 1))
            && probe->samples == samples + 1 && probe->receivedNaN && StringUtils::contains(integrand->getErrorMessage(), reason);
    mXparser::setMaxAllowedEvaluationDepth(2);
    testResult &= Calculus::integralTrapezoid(integrand, x, 0, 1, 1e-8, 1) == 4
            && !StringUtils::contains(integrand->getErrorMessage(), reason);
    samples = probe->samples;
    mXparser::setMaxAllowedEvaluationDepth(1);
    testResult &= Double::isNaN(NumberTheory::sigmaSummation(integrand, x, 1, 2, 1))
            && probe->samples == samples + 1 && StringUtils::contains(integrand->getErrorMessage(), reason);
    samples = probe->samples;
    x->setArgumentValue(9);
    testResult &= Double::isNaN(Calculus::forwardDifference(integrand, 1, x, 0))
            && probe->samples == samples + 1 && x->getArgumentValue() == 9;

    mXparser::setDefaultMaxAllowedEvaluationDepth();
    testResult &= mXparser::getMaxAllowedEvaluationDepth() == defaultDepth;
    mXparser::setMaxAllowedEvaluationDepth(1);
    mXparser::setDefaultOptions();
    testResult &= mXparser::getMaxAllowedEvaluationDepth() == defaultDepth;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0537", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Global resource limits can be changed, disabled and restored";
    TestCommonTools::consolePrintTestApiStart(537, testDescr);
    bool testResult = mXparser::getMaxAllowedFunctionValuesSamples() == 1000000
            && mXparser::getMaxAllowedAutomaticBaseValues() == 65536
            && mXparser::getMaxAllowedErrorMessageLength() == 10000;

    ArgumentPtr index = new_Argument(UTF("i"), 0.0);
    ExpressionPtr value = new_Expression(UTF("i"), index);
    mXparser::setMaxAllowedFunctionValuesSamples(2);
    mXparser::setMaxAllowedFunctionValuesSamples(-1);
    testResult &= mXparser::getMaxAllowedFunctionValuesSamples() == 2;
    ArrayPtr<double> samples = MathFunctions::getFunctionValues(value, index, 1, 2, 1);
    testResult &= samples != nullptr && samples->length == 2 && (*samples)(0) == 1 && (*samples)(1) == 2;
    testResult &= MathFunctions::getFunctionValues(value, index, 1, 3, 1) == nullptr;
    mXparser::setMaxAllowedFunctionValuesSamples(0);
    samples = MathFunctions::getFunctionValues(value, index, 1, 3, 1);
    testResult &= samples != nullptr && samples->length == 3 && (*samples)(0) == 1 && (*samples)(1) == 2 && (*samples)(2) == 3;

    ArgumentPtr offset = new_Argument(UTF("offset"), 1.0);
    RecursiveArgumentPtr r = new_RecursiveArgument(UTF("r(n)=n+offset"), offset);
    mXparser::setMaxAllowedAutomaticBaseValues(3);
    mXparser::setMaxAllowedAutomaticBaseValues(-1);
    testResult &= mXparser::getMaxAllowedAutomaticBaseValues() == 3;
    testResult &= r->getArgumentValue(2) == 3 && r->getArgumentValue(3) == 4;
    offset->setArgumentValue(2);
    testResult &= r->getArgumentValue(2) == 3 && r->getArgumentValue(3) == 5;
    mXparser::setMaxAllowedAutomaticBaseValues(0);
    testResult &= r->getArgumentValue(3) == 5;
    offset->setArgumentValue(3);
    testResult &= r->getArgumentValue(3) == 5;

    mXparser::setMaxAllowedEvaluationDepth(1);
    for (int limit : {1, 2, 3, 8, 64}) {
        mXparser::setMaxAllowedErrorMessageLength(limit);
        mXparser::setMaxAllowedErrorMessageLength(-1);
        ExpressionPtr invalid = new_Expression(UTF("unknownName+1"));
        ExpressionPtr stopped = new_Expression(UTF("sum(i,1,2,i)"));
        testResult &= mXparser::getMaxAllowedErrorMessageLength() == limit;
        testResult &= !invalid->checkSyntax() && invalid->getErrorMessage()->length() <= static_cast<std::size_t>(limit);
        testResult &= Double::isNaN(stopped->calculate()) && stopped->getErrorMessage()->length() <= static_cast<std::size_t>(limit);
    }
    mXparser::setMaxAllowedErrorMessageLength(0);
    ExpressionPtr invalid = new_Expression(UTF("unknownName+1"));
    testResult &= !invalid->checkSyntax() && invalid->getErrorMessage()->length() > 64;

    mXparser::setDefaultMaxAllowedFunctionValuesSamples();
    mXparser::setDefaultMaxAllowedAutomaticBaseValues();
    mXparser::setDefaultMaxAllowedErrorMessageLength();
    testResult &= mXparser::getMaxAllowedFunctionValuesSamples() == 1000000
            && mXparser::getMaxAllowedAutomaticBaseValues() == 65536
            && mXparser::getMaxAllowedErrorMessageLength() == 10000;
    mXparser::setMaxAllowedFunctionValuesSamples(0);
    mXparser::setMaxAllowedAutomaticBaseValues(0);
    mXparser::setMaxAllowedErrorMessageLength(0);
    mXparser::setDefaultOptions();
    testResult &= mXparser::getMaxAllowedFunctionValuesSamples() == 1000000
            && mXparser::getMaxAllowedAutomaticBaseValues() == 65536
            && mXparser::getMaxAllowedErrorMessageLength() == 10000;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

namespace {
    class BudgetCallbackProbe final : public FunctionExtension {
    public:
        bool receivedNaN = false;

        int getParametersNumber() override { return 1; }
        StringPtr getParameterName(int index) override { return S(UTF("x")); }
        void setParameterValue(int index, double value) override {}
        double calculate() override {
            receivedNaN = Double::isNaN(MathFunctions::harmonicNumber(40));
            return 17;
        }
        FunctionExtensionPtr clone() override { return std::make_shared<BudgetCallbackProbe>(); }
    };
}

TEST_CASE("testApi0538", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Evaluation work is shared and restored per operation";
    TestCommonTools::consolePrintTestApiStart(538, testDescr);
    int defaultWork = mXparser::getMaxAllowedEvaluationWork();
    StringPtr exhausted = StringModel::getStringResources()->EVALUATION_WORK_LIMIT_EXCEEDED;
    ExpressionPtr expression = new_Expression(UTF("2+3"));
    ExpressionPtr nested = new_Expression(UTF("sum(i,1,3,sum(j,1,3,i+j))"));
    ArgumentPtr index = new_Argument(UTF("i"), 0.0);
    ExpressionPtr sample = new_Expression(UTF("i"), index);
    RecursiveArgumentPtr recursive = new_RecursiveArgument(UTF("r(n)=n+1"));
    ExpressionPtr recursiveExpression = new_Expression(UTF("r(42)"), recursive);
    auto probe = std::make_shared<BudgetCallbackProbe>();
    const FunctionExtensionPtr extension = probe;
    ExpressionPtr fromCallback = new_Expression(UTF("budgetProbe(1)"), new_Function(UTF("budgetProbe"), extension));
    bool testResult = defaultWork > 0;

    mXparser::setMaxAllowedEvaluationWork(3);
    testResult &= Double::isNaN(expression->calculate()) && StringUtils::contains(expression->getErrorMessage(), exhausted);
    mXparser::setMaxAllowedEvaluationWork(4);
    testResult &= expression->calculate() == 5;
    mXparser::setMaxAllowedEvaluationWork(2);
    mXparser::setMaxAllowedEvaluationWork(-1);
    testResult &= mXparser::getMaxAllowedEvaluationWork() == 2 && expression->calculate() == 5;
    mXparser::setMaxAllowedEvaluationWork(1);
    testResult &= Double::isNaN(expression->calculate()) && StringUtils::contains(expression->getErrorMessage(), exhausted);
    mXparser::setMaxAllowedEvaluationWork(8);
    testResult &= Double::isNaN(nested->calculate()) && StringUtils::contains(nested->getErrorMessage(), exhausted);
    mXparser::setMaxAllowedEvaluationWork(3);
    testResult &= MathFunctions::getFunctionValues(sample, index, 1, 3, 1) == nullptr
            && StringUtils::contains(sample->getErrorMessage(), exhausted);
    mXparser::setMaxAllowedEvaluationWork(32);
    testResult &= Double::isNaN(recursive->getArgumentValue(42));
    testResult &= Double::isNaN(recursiveExpression->calculate()) && StringUtils::contains(recursiveExpression->getErrorMessage(), exhausted);
    testResult &= Double::isNaN(fromCallback->calculate()) && StringUtils::contains(fromCallback->getErrorMessage(), exhausted)
            && probe->receivedNaN;

    mXparser::setMaxAllowedEvaluationWork(0);
    testResult &= expression->calculate() == 5 && !StringUtils::contains(expression->getErrorMessage(), exhausted);
    testResult &= nested->calculate() == 36;
    ArrayPtr<double> values = MathFunctions::getFunctionValues(sample, index, 1, 3, 1);
    testResult &= values != nullptr && values->length == 3 && (*values)(0) == 1 && (*values)(1) == 2 && (*values)(2) == 3;
    testResult &= recursive->getArgumentValue(42) == 43;
    testResult &= !mXparser::isCurrentCalculationCancelled();
    mXparser::setDefaultMaxAllowedEvaluationWork();
    testResult &= mXparser::getMaxAllowedEvaluationWork() == defaultWork;
    mXparser::setMaxAllowedEvaluationWork(1);
    mXparser::setDefaultOptions();
    testResult &= mXparser::getMaxAllowedEvaluationWork() == defaultWork;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0539", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Combinatorial values preserve depth, work and cancellation boundaries";
    TestCommonTools::consolePrintTestApiStart(539, testDescr);
    bool testResult = MathFunctions::eulerNumber(6, 3) == 302
            && MathFunctions::Stirling1Number(6, 3) == 225 && MathFunctions::Stirling2Number(6, 3) == 90;

    mXparser::setMaxAllowedRecursionDepth(6);
    testResult &= Double::isNaN(MathFunctions::eulerNumber(6, 3));
    testResult &= Double::isNaN(MathFunctions::Stirling1Number(6, 3));
    testResult &= Double::isNaN(MathFunctions::Stirling2Number(6, 3));
    mXparser::setMaxAllowedRecursionDepth(7);
    testResult &= MathFunctions::eulerNumber(6, 3) == 302;
    mXparser::setMaxAllowedEvaluationWork(19);
    testResult &= Double::isNaN(MathFunctions::Stirling1Number(6, 3));
    testResult &= Double::isNaN(MathFunctions::Stirling2Number(6, 3));
    mXparser::setMaxAllowedEvaluationWork(20);
    testResult &= MathFunctions::Stirling1Number(6, 3) == 225 && MathFunctions::Stirling2Number(6, 3) == 90;
    mXparser::setMaxAllowedEvaluationWork(22);
    testResult &= Double::isNaN(MathFunctions::eulerNumber(6, 3));
    mXparser::setMaxAllowedEvaluationWork(23);
    testResult &= MathFunctions::eulerNumber(6, 3) == 302;
    mXparser::cancelCurrentCalculation();
    testResult &= Double::isNaN(MathFunctions::eulerNumber(6, 3)) && MathFunctions::eulerNumber(0, 0) == 1;
    mXparser::resetCancelCurrentCalculationFlag();
    mXparser::setDefaultOptions();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0540", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Standalone numerical work is bounded before evaluation";
    TestCommonTools::consolePrintTestApiStart(540, testDescr);
    double harmonic = MathFunctions::harmonicNumber(40);
    bool testResult = std::isfinite(harmonic) && MathFunctions::bellNumber(6) == 203;
    mXparser::setMaxAllowedEvaluationWork(38);
    testResult &= Double::isNaN(MathFunctions::harmonicNumber(40));
    mXparser::setMaxAllowedEvaluationWork(39);
    testResult &= MathFunctions::harmonicNumber(40) == harmonic;
    mXparser::setMaxAllowedEvaluationWork(20);
    testResult &= Double::isNaN(MathFunctions::bellNumber(6));
    testResult &= Double::isNaN(NumberTheory::primeCount(40.0));
    mXparser::setMaxAllowedEvaluationWork(0);
    testResult &= MathFunctions::bellNumber(6) == 203;
    testResult &= NumberTheory::primeCount(40.0) == 12;
    testResult &= !mXparser::isCurrentCalculationCancelled();
    {
        struct RestorePrimesCache {
            PrimesCachePtr savedPrimesCache = mXparser::primesCache;
            ~RestorePrimesCache() { mXparser::initPrimesCache(savedPrimesCache); }
        } restorePrimesCache;
        mXparser::setNoPrimesCache();
        mXparser::setMaxAllowedEvaluationWork(1);
        testResult &= NumberTheory::primeTest(CAST_LONG(65537));
        testResult &= Double::isNaN(NumberTheory::primeTest(65537.0));
    }
    mXparser::setDefaultOptions();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

namespace {
    class NumericalArgumentFailure final : public ArgumentExtension {
    public:
        double getArgumentValue() override { throw 13; }
        ArgumentExtensionPtr clone() override { return std::make_shared<NumericalArgumentFailure>(); }
    };

    class RecoverNumericalFailure final : public FunctionExtension {
    public:
        int getParametersNumber() override { return 1; }
        StringPtr getParameterName(int index) override { return S(UTF("x")); }
        void setParameterValue(int index, double value) override {}
        double calculate() override {
            const ArgumentExtensionPtr extension = std::make_shared<NumericalArgumentFailure>();
            ArgumentPtr argument = new_Argument(UTF("x"), extension);
            ExpressionPtr expression = new_Expression(UTF("x+1"), argument);
            try {
                return Calculus::forwardDifference(expression, argument);
            } catch (int value) {
                return value == 13 ? 7 : -1;
            }
        }
        FunctionExtensionPtr clone() override { return std::make_shared<RecoverNumericalFailure>(); }
    };
}

TEST_CASE("testApi0541", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "A numerical operation preserves the native callback exception type";
    TestCommonTools::consolePrintTestApiStart(541, testDescr);
    const FunctionExtensionPtr extension = std::make_shared<RecoverNumericalFailure>();
    FunctionPtr function = new_Function(UTF("recovercalc"), extension);
    ExpressionPtr expression = new_Expression(UTF("recovercalc(1)+1"), function);
    bool testResult = expression->calculate() == 8 && expression->calculate() == 8;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0542", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Bounded log gamma preserves its result under a small work budget";
    TestCommonTools::consolePrintTestApiStart(542, testDescr);
    ExpressionPtr logarithm = new_Expression(UTF("logGamma(84)"));
    mXparser::setMaxAllowedEvaluationWork(0);
    double direct = SpecialFunctions::logGamma(84);
    double evaluated = logarithm->calculate();
    bool testResult = std::isfinite(direct) && std::isfinite(evaluated);

    mXparser::setMaxAllowedEvaluationWork(32);
    testResult &= SpecialFunctions::logGamma(84) == direct && logarithm->calculate() == evaluated;
    testResult &= new_Expression(UTF("logGamma(84)"))->calculate() == evaluated;
    testResult &= Double::isNaN(MathFunctions::factorial(83)) && Double::isNaN(SpecialFunctions::gamma(84));
    mXparser::cancelCurrentCalculation();
    testResult &= Double::isNaN(SpecialFunctions::logGamma(84));
    mXparser::resetCancelCurrentCalculationFlag();
    mXparser::setDefaultOptions();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0543", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "LaTeX export: signed power reduction and left-associated NaN coalescing";
    TestCommonTools::consolePrintTestApiStart(543, testDescr);
    ArgumentPtr a = new_Argument(UTF("a"), 3);
    ArgumentPtr b = new_Argument(UTF("b"), 2);
    ArgumentPtr c = new_Argument(UTF("c"), 4);
    ArgumentPtr x = new_Argument(UTF("x"), 1);
    const double values[] = {0.375, 24, std::pow(3, 0.125), 2.0 / 27, 9 - 1.0 / 64,
            std::pow(3, std::pow(2, 1.0 / 64)), 64.5, 40320.5, 40320, 0.25, 1,
            16.375, 64, 40320, 40320, 40320, 40320};
    const std::vector<std::pair<Text, Text>> powers = {
            {Text(UTF("2^-a*3")), Text(UTF("(2^(-a))*3"))},
            {Text(UTF("2^+a*3")), Text(UTF("(2^(+a))*3"))},
            {Text(UTF("a^b^-a")), Text(UTF("a^(b^(-a))"))},
            {Text(UTF("2a^-a")), Text(UTF("2*(a^(-a))"))},
            {Text(UTF("a^b-c^-a")), Text(UTF("a^b-c^(-a)"))},
            {Text(UTF("a^b^c^-a")), Text(UTF("a^(b^(c^(-a)))"))},
            {Text(UTF("2^3!+2^-x")), Text(UTF("2^(3!)+2^(-x)"))},
            {Text(UTF("2^3!+(2^-x)")), Text(UTF("(2^3)!+2^(-x)"))},
            {Text(UTF("2^3!")), Text(UTF("(2^3)!"))},
            {Text(UTF("2^-b!")), Text(UTF("2^(-(b!))"))},
            {Text(UTF("2^-3!")), Text(UTF("(2^(-3))!"))},
            {Text(UTF("2^-a*3+b^c")), Text(UTF("(2^(-a))*3+b^c"))},
            {Text(UTF("max(2^3!,2^-x)")), Text(UTF("max(2^(3!),2^(-x))"))},
            {Text(UTF("max(2^3!,(2^-x))")), Text(UTF("max((2^3)!,2^(-x))"))},
            {Text(UTF("if(1,2^3!,2^-x)")), Text(UTF("if(1,(2^3)!,2^(-x))"))},
            {Text(UTF("iff(1,2^3!,1,2^-x)")), Text(UTF("iff(1,(2^3)!,1,2^(-x))"))},
            {Text(UTF("sum(i,1,1,2^3!,2^-x)")), Text(UTF("sum(i,1,1,(2^3)!,2^(-x))"))}
    };
    for (std::size_t i = 0; i < powers.size(); i++) {
        const Text& source = powers[i].first;
        ExpressionPtr expression = new_Expression(textArg(source), a, b, c, x);
        ExpressionPtr grouped = new_Expression(textArg(powers[i].second), a, b, c, x);
        latexEquals(values[i], expression->calculate(), 1e-10, source);
        latexEquals(values[i], grouped->calculate(), 1e-10, powers[i].second);
        latexEquals(Text(grouped->getExpressionAsLaTeX()), expression->getExpressionAsLaTeX(), source);
    }
    latexEquals(Text(UTF("2^{-a}\\cdot 3")), latexExport(Text(UTF("2^-a*3"))));
    latexEquals(Text(UTF("2^{3!}+2^{-x}")), latexExport(Text(UTF("2^3!+2^-x"))));
    latexEquals(Text(UTF("(2^{-3})!")), latexExport(Text(UTF("2^-3!"))));
    latexEquals(Text(UTF("\\max(2^{3!},2^{-x})")), latexExport(Text(UTF("max(2^3!,2^-x)"))));
    Text coalesce = Operator::NAN_COALESCE_STR;
    Text left = Text(UTF("(a")) + coalesce + Text(UTF("b)")) + coalesce + Text(UTF("c"));
    Text right = Text(UTF("a")) + coalesce + Text(UTF("(b")) + coalesce + Text(UTF("c)"));
    Text first = Text(UTF("\\operatorname{first}_{\\ne\\mathrm{NaN}}("));
    latexEquals(first + first + Text(UTF("a,b),c)")), latexExport(left));
    latexEquals(latexExport(left), latexExport(Text(UTF("a")) + coalesce + Text(UTF("b")) + coalesce + Text(UTF("c"))));
    latexEquals(first + Text(UTF("a,")) + first + Text(UTF("b,c))")), latexExport(right));
    testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

static LaTeX::DiagnosticPtr assertLaTeXError(const LaTeX::ResultPtr<StringPtr>& result, Text code, int tokenIndex) {
    REQUIRE(result);
    latexFalse(result->isSuccess());
    REQUIRE(result->getValue() == nullptr);
    LaTeX::DiagnosticPtr error = result->getError();
    REQUIRE(error != nullptr);
    latexEquals(code, error->getCode());
    latexEquals(-1, error->getOffset());
    latexEquals(-1, error->getEndOffset());
    latexEquals(tokenIndex, error->getTokenIndex());
    return error;
}

TEST_CASE("testApi0544", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "LaTeX export facade: compatible rendering and token metadata";
    TestCommonTools::consolePrintTestApiStart(544, testDescr);
    for (Text source : {Text(UTF("")), Text(UTF("2^-a*3")), Text(UTF("max(2^3!,2^-x)")), Text(UTF("root(3,x)"))}) {
        ExpressionPtr expression = new_Expression(textArg(source));
        Text expected = expression->getExpressionAsLaTeX();
        latexEquals(expected, LaTeX::exportExpression(expression));
        LaTeX::ResultPtr<StringPtr> result = LaTeX::exportExpressionWithDiagnostics(expression);
        REQUIRE(result);
        latexTrue(result->isSuccess());
        latexEquals(expected, result->getValue());
        REQUIRE(result->getError() == nullptr);
    }
    latexEquals(Text(UTF("")), LaTeX::exportExpressionWithDiagnostics(new_Expression(UTF("")))->getValue());
    Ptr<LaTeXFunctionExtension> extension = std::make_shared<LaTeXFunctionExtension>();
    const FunctionExtensionPtr callback = extension;
    FunctionPtr f = new_Function(textArg(Text(UTF("custom"))), callback);
    ExpressionPtr expression = new_Expression(UTF("custom(x)"), f);
    int before = extension->metadata;
    expression->getCopyOfInitialTokens();
    int expectedCalls = extension->metadata - before;
    latexTrue(expectedCalls > 0);
    before = extension->metadata;
    latexEquals(Text(UTF("\\operatorname{custom}(x)")), LaTeX::exportExpression(expression));
    latexEquals(expectedCalls, extension->metadata - before);
    before = extension->metadata;
    latexEquals(Text(UTF("\\operatorname{custom}(x)")), LaTeX::exportExpressionWithDiagnostics(expression)->getValue());
    latexEquals(expectedCalls, extension->metadata - before);
    latexEquals(0, extension->calculations);
    latexEquals(0, extension->assignments);
    extension->failMetadata = true;
    assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(expression), Text(UTF("INVALID_MXPARSER_SOURCE")), -1);
    latexEquals(std::string("test metadata failure"), latexThrows<std::logic_error>(
            [&] { (void)expression->getExpressionAsLaTeX(); }).what());
    testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0545", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "LaTeX export facade: localized structured conversion errors";
    TestCommonTools::consolePrintTestApiStart(545, testDescr);
    REQUIRE_THROWS_AS((void)LaTeX::exportExpression(nullptr), std::invalid_argument);
    StringResourcesPtr resources = StringModel::getStringResources();
    latexEquals(Text(resources->LATEX_INVALID_ARGUMENT),
            assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(nullptr), Text(UTF("INVALID_ARGUMENT")), -1)->getMessage());
    ExpressionPtr noSource = new_Expression(UTF("1"));
    noSource->setExpressionString(StringPtr{});
    latexEquals(Text(resources->LATEX_INVALID_MXPARSER_SOURCE),
            assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(noSource), Text(UTF("INVALID_MXPARSER_SOURCE")), -1)->getMessage());
    noSource->setExpressionString(S(UTF("1")));
    latexEquals(Text(UTF("1")), LaTeX::exportExpressionWithDiagnostics(noSource)->getValue());
    ExpressionPtr malformed = new_Expression(UTF("a*"));
    latexEquals(std::string("LaTeX export: missing operand or adjacent expressions (token 1)"),
            latexThrows<std::logic_error>([&] { (void)LaTeX::exportExpression(malformed); }).what());
    latexEquals(Text(resources->LATEX_INVALID_MXPARSER_SOURCE),
            assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(malformed), Text(UTF("INVALID_MXPARSER_SOURCE")), 1)->getMessage());
    assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(new_Expression(UTF("f(1+,,2)"))), Text(UTF("INVALID_MXPARSER_SOURCE")), 5);
    String nested;
    for (int i = 0; i < 10000; i++) nested.push_back(UTF('('));
    nested.push_back(UTF('x'));
    for (int i = 0; i < 10000; i++) nested.push_back(UTF(')'));
    latexEquals(Text(resources->LATEX_RESOURCE_LIMIT),
            assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(nested)))), Text(UTF("RESOURCE_LIMIT")), 256)->getMessage());
    String flat = UTF("x");
    for (int i = 0; i < 50000; i++) flat.append(UTF("+x"));
    assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(flat)))), Text(UTF("RESOURCE_LIMIT")), -1);
    String continued = UTF("ConFrac(x");
    for (int i = 0; i < 300; i++) continued.append(UTF(",x"));
    continued.push_back(UTF(')'));
    assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(continued)))), Text(UTF("RESOURCE_LIMIT")), -1);
    String digits, name;
    for (int i = 0; i < 4096; i++) {
        digits.push_back(UTF('1'));
        name.push_back(UTF('x'));
    }
    latexEquals(Text(digits), LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(digits))))->getValue());
    latexEquals(Text(UTF("\\sin ") + digits), LaTeX::exportExpressionWithDiagnostics(
            new_Expression(textArg(Text(UTF("sin(") + digits + UTF(")")))))->getValue());
    latexEquals(Text(digits + UTF("\\times 10^{2}")), LaTeX::exportExpressionWithDiagnostics(
            new_Expression(textArg(Text(digits + UTF("e2")))))->getValue());
    latexEquals(Text(UTF("\\frac{") + digits + UTF("}{2}")), LaTeX::exportExpressionWithDiagnostics(
            new_Expression(textArg(Text(digits + UTF("_2")))))->getValue());
    ExpressionPtr longName = new_Expression(textArg(Text(name)));
    longName->disableImpliedMultiplicationMode();
    latexEquals(Text(UTF("\\mathit{") + name + UTF("}")), LaTeX::exportExpressionWithDiagnostics(longName)->getValue());
    for (int i = 4096; i <= 100000; i++) {
        digits.push_back(UTF('1'));
        name.push_back(UTF('x'));
    }
    ExpressionPtr oversizedNumber = new_Expression(textArg(Text(digits)));
    assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(oversizedNumber), Text(UTF("RESOURCE_LIMIT")), 0);
    latexEquals(std::string("LaTeX export: literal budget exceeded (token 0)"),
            latexThrows<std::logic_error>([&] { (void)LaTeX::exportExpression(oversizedNumber); }).what());
    longName->setExpressionString(name);
    assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(longName), Text(UTF("RESOURCE_LIMIT")), 0);
    latexEquals(std::string("LaTeX export: invalid identifier (token 0)"),
            latexThrows<std::logic_error>([&] { (void)LaTeX::exportExpression(longName); }).what());
    for (int length : {128, 129}) {
        String decimal = digits.substr(0, length);
        String numerator = digits.substr(0, length - 2);
        String identifier = name.substr(0, length);
        longName->setExpressionString(identifier);
        latexEquals(Text(decimal), LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(decimal))))->getValue());
        latexEquals(Text(UTF("\\frac{") + numerator + UTF("}{2}")),
                LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(numerator + UTF("_2")))))->getValue());
        latexEquals(Text(UTF("\\mathit{") + identifier + UTF("}")), LaTeX::exportExpressionWithDiagnostics(longName)->getValue());
    }
    String zeros;
    String hex;
    for (int i = 0; i < 4096; i++) zeros.push_back(UTF('0'));
    for (int i = 0; i < 600; i++) hex.push_back(UTF('F'));
    String exponent = digits.substr(0, 4096);
    String sine = *Function1Arg::SIN_STR + UTF("(x)") + *Operator::POWER_STR;
    latexEquals(Text(UTF("\\sin^{") + exponent + UTF("}x")),
            LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(sine + exponent))))->getValue());
    latexEquals(Text(UTF("(\\sin x)^{") + zeros + UTF("}")),
            LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(sine + zeros))))->getValue());
    String bits = digits.substr(0, 600);
    String binaryLaTeX = UTF("(\\mathrm{") + bits + UTF("})_{2}");
    String hexLaTeX = UTF("(\\mathrm{") + hex + UTF("})_{16}");
    latexEquals(Text(binaryLaTeX), LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(UTF("b2.") + bits))))->getValue());
    latexEquals(Text(hexLaTeX), LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(UTF("h.") + hex))))->getValue());
    latexEquals(Text(binaryLaTeX + UTF("\\cdot 2")),
            LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(UTF("b2.") + bits + UTF("2")))))->getValue());
    latexEquals(Text(hexLaTeX + UTF("\\cdot Z")),
            LaTeX::exportExpressionWithDiagnostics(new_Expression(textArg(Text(UTF("h.") + hex + UTF("Z")))))->getValue());
    {
        struct RestoreResources {
            const StringResourcesPtr& original;
            ~RestoreResources() { StringModel::setStringResources(original); }
        } restore{resources};
        StringResourcesPtr translated = StringResources::languagePolish();
        StringModel::setStringResources(translated);
        LaTeX::DiagnosticPtr error = assertLaTeXError(LaTeX::exportExpressionWithDiagnostics(nullptr), Text(UTF("INVALID_ARGUMENT")), -1);
        latexEquals(Text(UTF("Nieprawidłowy argument konwersji LaTeX")), error->getMessage());
        latexEquals(Text(error->getMessage()), LaTeX::importExpression(nullptr)->getError()->getMessage());
        latexEquals(Text(UTF("Przekroczono limit zasobów konwersji LaTeX")),
                LaTeX::importExpression(S(nested))->getError()->getMessage());
        translated->LATEX_INVALID_ARGUMENT = nullptr;
        latexEquals(Text(UTF("")), LaTeX::exportExpressionWithDiagnostics(nullptr)->getError()->getMessage());
        latexEquals(Text(UTF("Nieprawidłowy argument konwersji LaTeX")), error->getMessage());
    }
    testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

    TEST_CASE("testApi0546", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import definitions: types, local parameters and live dependencies";
        TestCommonTools::consolePrintTestApiStart(546, testDescr);
        latexTrue(std::dynamic_pointer_cast<Argument>(LaTeX::importDefinition(Text(UTF("a=2")))->getValue()) != nullptr);
        latexTrue(std::dynamic_pointer_cast<Function>(LaTeX::importDefinition(Text(UTF("f(x)=x^2")))->getValue()) != nullptr);
        latexTrue(std::dynamic_pointer_cast<Constant>(LaTeX::importDefinition(Text(UTF("[\\mathrm{u}]=5")))->getValue()) != nullptr);
        latexEquals(-2, LaTeX::importArgument(Text(UTF("a=-2")))->getValue()->getArgumentValue());
        latexTrue(Double::isNaN(LaTeX::importArgument(Text(UTF("a=\\mathrm{NaN}")))->getValue()->getArgumentValue()));
        ConstantPtr constant = LaTeX::importConstant(Text(UTF("[\\mathrm{u}]=-5")))->getValue();
        latexEquals(Text(UTF("[u]")), constant->getConstantName());
        latexEquals(-5, constant->getConstantValue());
        ArgumentPtr a = new_Argument(textArg(Text(UTF("a"))), 3), ignored = new_Argument(textArg(Text(UTF("x"))), 99);
        FunctionPtr f = LaTeX::importFunction(Text(UTF("f(x)=a*x")), importDefinitions({a, ignored, nullptr}))->getValue();
        latexEquals(1, f->getParametersNumber());
        latexEquals(Text(UTF("x")), f->getParameterName(0));
        latexEquals(12, f->calculate(4));
        latexEquals(99, ignored->getArgumentValue());
        a->setArgumentValue(5);
        latexEquals(20, f->calculate(4));
        FunctionPtr variadic = LaTeX::importFunction(Text(UTF("f(\\ldots)=n_{\\mathrm{args}}+\\operatorname{par}(1)")))->getValue();
        latexEquals(7, variadic->calculate(4, 5, 6));
        ArgumentPtr dependent = LaTeX::importArgument(Text(UTF("y=2x")), importDefinitions({ignored}))->getValue();
        latexEquals(Argument::DEPENDENT_ARGUMENT, dependent->getArgumentType());
        latexEquals(198, dependent->getArgumentValue());
        latexEquals(Argument::DEPENDENT_ARGUMENT, LaTeX::importArgument(Text(UTF("a=2\\times10^3")))->getValue()->getArgumentType());
        latexEquals(Argument::DEPENDENT_ARGUMENT, LaTeX::importArgument(Text(UTF("a=2+3")))->getValue()->getArgumentType());
        latexEquals(1, LaTeX::importArgument(Text(UTF("b=(a=5)")), importDefinitions({a}))->getValue()->getArgumentValue());
        latexImportError(LaTeX::importFunction(Text(UTF("a=2"))), Text(UTF("INVALID_SYNTAX")), 0, 1);
        latexImportError(LaTeX::importArgument(Text(UTF("f(x)=x^2"))), Text(UTF("INVALID_SYNTAX")), 0, 4);
        latexImportError(LaTeX::importConstant(Text(UTF("f(x)=x^2"))), Text(UTF("INVALID_SYNTAX")), 0, 4);
        latexImportError(LaTeX::importArgument(Text(UTF("[\\mathrm{u}]=5"))), Text(UTF("INVALID_SYNTAX")), 0, 12);
        latexImportError(LaTeX::importArgument(Text(UTF("a=\\frac{x}"))), Text(UTF("INVALID_SYNTAX")), 10, 10);
        latexImportError(LaTeX::importFunction(Text(UTF("f(x)=\\frac{x}"))), Text(UTF("INVALID_SYNTAX")), 13, 13);
        latexImportError(LaTeX::importConstant(Text(UTF("[\\mathrm{u}]=\\frac{x}"))), Text(UTF("INVALID_SYNTAX")), 21, 21);
        latexImportError(LaTeX::importDefinition(Text(UTF("a=x=2"))), Text(UTF("INVALID_SYNTAX")), 3, 4);
        latexImportError(LaTeX::importDefinition(Text(UTF("a=2")), nullptr), Text(UTF("INVALID_ARGUMENT")), -1, -1);
        latexImportError(LaTeX::importFunction(Text(UTF("f(\\pi)=\\pi"))), Text(UTF("INVALID_SYNTAX")), 2, 5);
        latexEquals(Text(UTF("π")), LaTeX::importFunction(Text(UTF("f(\\mathit{\\pi})=\\mathit{\\pi}^2")))->getValue()->getParameterName(0));
        latexFalse(LaTeX::importConstant(Text(UTF("[\\mathrm{u}]=2+3")))->isSuccess());
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0547", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import: compact heads, native bindings, calculus and cases";
        TestCommonTools::consolePrintTestApiStart(547, testDescr);
        std::vector<std::vector<Text>> cases = {
            {Text(UTF("\\sin 2x")), Text(Function1Arg::SIN_STR) + Text(UTF("(2*x)"))},
            {Text(UTF("\\sin 2\\pi")), Text(Function1Arg::SIN_STR) + Text(UTF("(2*")) + Text(ConstantValue::PI_STR) + Text(UTF(")"))},
            {Text(UTF("\\ln 2x")), Text(Function1Arg::LN_STR) + Text(UTF("(2*x)"))}, {Text(UTF("\\ln B(a,b)")), Text(Function1Arg::LN_STR) + Text(UTF("(B(a,b))"))},
            {Text(UTF("\\sin x\\cdot y")), Text(Function1Arg::SIN_STR) + Text(UTF("(x)*y"))},
            {Text(UTF("\\sin \\cos x")), Text(Function1Arg::SIN_STR) + Text(UTF("(")) + Text(Function1Arg::COS_STR) + Text(UTF("(x))"))},
            {Text(UTF("\\sin^{-1}x")), Text(Function1Arg::ASIN_STR) + Text(UTF("(x)"))}, {Text(UTF("\\sin^{2}x")), Text(Function1Arg::SIN_STR) + Text(UTF("(x)^2"))},
            {Text(UTF("(\\sin x)^{-1}")), Text(Function1Arg::SIN_STR) + Text(UTF("(x)^(-1)"))},
            {Text(UTF("\\log_2 x")), Text(Function1Arg::LOG2_STR) + Text(UTF("(x)"))}, {Text(UTF("\\log_{10}(x)")), Text(Function1Arg::LOG10_STR) + Text(UTF("(x)"))},
            {Text(UTF("\\log_{b}\\left(x\\right)")), Text(Function2Arg::LOG_STR) + Text(UTF("(b,x)"))},
            {Text(UTF("1/2\\times10^{3}")), Text(UTF("1/2*10^3"))}, {Text(UTF("2e-1")), Text(UTF("2*e-1"))}, {Text(UTF("2\\,\\frac{1}{3}")), Text(UTF("2*(1/3)"))},
            {Text(UTF("0<x\\le1")), Text(UTF("(0<x)&(x<=1)"))}, {Text(UTF("0<x\\le1<y")), Text(UTF("(0<x)&(x<=1)&(1<y)"))},
            {Text(UTF("\\int_0^1 x\\,dx")), Text(CalculusOperator::INT_STR) + Text(UTF("(x,x,0,1)"))},
            {Text(UTF("\\int_0^1 x\\,\\mathrm{d}x")), Text(CalculusOperator::INT_STR) + Text(UTF("(x,x,0,1)"))},
            {Text(UTF("\\int_0^1 \\sin x\\,dx")), Text(CalculusOperator::INT_STR) + Text(UTF("(")) + Text(Function1Arg::SIN_STR) + Text(UTF("(x),x,0,1)"))},
            {Text(UTF("\\int_0^1 \\sum_{i=1}^{3} x^i\\,dx")), Text(CalculusOperator::INT_STR) + Text(UTF("(")) + Text(CalculusOperator::SUM_STR) + Text(UTF("(i,1,3,x^i),x,0,1)"))},
            {Text(UTF("\\int_1^2 \\log_2 x\\,dx")), Text(CalculusOperator::INT_STR) + Text(UTF("(")) + Text(Function1Arg::LOG2_STR) + Text(UTF("(x),x,1,2)"))},
            {Text(UTF("\\frac{d}{dx}(x^2)")), Text(CalculusOperator::DER_STR) + Text(UTF("(x^2,x)"))},
            {Text(UTF("\\frac{\\mathrm d^{2}}{\\mathrm d x^{2}}[x^2]")), Text(CalculusOperator::DERN_STR) + Text(UTF("(x^2,2,x)"))},
            {Text(UTF("\\left.\\frac{\\mathrm d}{\\mathrm d x}[x^{2}]\\right\\rvert_{x=2}")), Text(CalculusOperator::DER_STR) + Text(UTF("(x^2,x,2)"))},
            {Text(UTF("\\begin{cases}3&\\text{if }1<2\\\\4&\\text{otherwise}\\end{cases}")), Text(Function3Arg::IF_STR) + Text(UTF("(1<2,3,4)"))},
            {Text(UTF("\\begin{cases}3&1<2\\\\4&\\text{else if }2<1\\\\5&\\text{otherwise}\\end{cases}")), Text(FunctionVariadic::IFF_STR) + Text(UTF("(1<2,3,2<1,4,1,5)"))},
            {Text(UTF("\\begin{cases}3&1<2\\\\\\text{undefined}&\\text{otherwise}\\end{cases}")), Text(FunctionVariadic::IFF_STR) + Text(UTF("(1<2,3)"))}
        };
        for (std::vector<Text> row : cases) latexEquals(row[1], latexImport(row[0])->getExpressionString(), row[0]);
        ArgumentPtr i = new_Argument(textArg(Text(UTF("i"))), 99);
        latexEquals(6, latexImport(Text(UTF("\\sum_{i=1}^{3} i")), importDefinitions({i}))->calculate());
        latexEquals(99, i->getArgumentValue());
        latexEquals(24, latexImport(Text(UTF("\\prod_{i=1}^{4} i")))->calculate());
        latexEquals(500, latexImport(Text(UTF("1/2\\times10^3")))->calculate());
        mXparser::setRadiansMode();
        latexEquals(0.5, latexImport(Text(UTF("\\sin(30^{\\circ})")))->calculate(), 1e-12);
        mXparser::setDegreesMode();
        latexEquals(0.0091384, latexImport(Text(UTF("\\sin(30^{\\circ})")))->calculate(), 1e-6);
        mXparser::setRadiansMode();
        ExpressionPtr open = latexImport(Text(UTF("\\mathit{beta}+\\operatorname{custom}(2)+[\\mathrm{qvc}]")));
        latexFalse(open->checkSyntax());
        latexEquals(1, open->getMissingUserDefinedArguments()->length);
        latexEquals(Text(UTF("beta")), (*open->getMissingUserDefinedArguments())(0));
        latexEquals(1, open->getMissingUserDefinedFunctions()->length);
        latexEquals(Text(UTF("custom")), (*open->getMissingUserDefinedFunctions())(0));
        latexEquals(1, open->getMissingUserDefinedUnits()->length);
        latexEquals(Text(UTF("[qvc]")), (*open->getMissingUserDefinedUnits())(0));
        open->addDefinitions(new_Argument(textArg(Text(UTF("beta"))), 3), new_Function(textArg(Text(UTF("custom(x)=x^2")))), new_Constant(textArg(Text(UTF("[qvc]"))), 4));
        latexEquals(11, open->calculate());
        latexFalse(latexImport(Text(UTF("\\operatorname{atan2}(1)")))->checkSyntax());
        auto callback = std::make_shared<LaTeXFunctionExtension>();
        const FunctionExtensionPtr extension = callback;
        FunctionPtr custom = new_Function(textArg(Text(UTF("custom"))), extension);
        int metadata = callback->metadata;
        latexTrue(LaTeX::importFunction(Text(UTF("f(x)=\\operatorname{custom}(x)")), importDefinitions({custom}))->isSuccess());
        latexTrue(LaTeX::importArgument(Text(UTF("a=\\operatorname{custom}(2)")), importDefinitions({custom}))->isSuccess());
        latexTrue(LaTeX::importExpression(Text(UTF("\\operatorname{custom}(2)")), importDefinitions({custom}))->isSuccess());
        latexEquals(metadata, callback->metadata);
        latexEquals(0, callback->calculations);
        latexEquals(0, callback->assignments);
        ArgumentPtr a = new_Argument(textArg(Text(UTF("a"))), 1), b = new_Argument(textArg(Text(UTF("b"))), 2);
        ArgumentPtr p = new_Argument(textArg(Text(UTF("p"))), 0), q = new_Argument(textArg(Text(UTF("q"))), 2);
        latexEquals(1, latexImport(Text(UTF("\\operatorname{bitAnd}(a,b)<1")), importDefinitions({a, b}))->calculate());
        latexEquals(0, latexImport(Text(UTF("\\operatorname{bitAnd}(a,b)\\land q")), importDefinitions({a, b, q}))->calculate());
        latexEquals(1, latexImport(Text(UTF("\\neg p<q")), importDefinitions({p, q}))->calculate());
        ExpressionPtr bit = new_Expression(textArg(Text(UTF("(a")) + Text(BitwiseOperator::AND_STR) + Text(UTF("b)")) + Text(BinaryRelation::LT_STR) + Text(UTF("1"))), a, b);
        ExpressionPtr negation = new_Expression(textArg(Text(BooleanOperator::NEG_STR) + Text(UTF("p")) + Text(BinaryRelation::LT_STR) + Text(UTF("q"))), p, q);
        latexEquals(bit->calculate(), latexImport(LaTeX::exportExpression(bit), importDefinitions({a, b}))->calculate());
        latexEquals(negation->calculate(), latexImport(LaTeX::exportExpression(negation), importDefinitions({p, q}))->calculate());
        ArgumentPtr x = new_Argument(textArg(Text(UTF("x"))), 0.5);
        {
            struct RestoreRename { ~RestoreRename() { mXparser::unmodifyBuiltinTokens(Function1Arg::SIN_STR); } } restore;
            mXparser::modifyBuiltinToken(Function1Arg::SIN_STR, Text(UTF("sine")));
            latexEquals(Text(UTF("sine(x)")), latexImport(Text(UTF("\\sin x")), importDefinitions({x}))->getExpressionString());
            ExpressionPtr openSin = latexImport(Text(UTF("\\operatorname{sin}(x)")), importDefinitions({x}));
            latexEquals(Text(Function1Arg::SIN_STR) + Text(UTF("(x)")), openSin->getExpressionString());
            latexFalse(openSin->checkSyntax());
            latexEquals(std::sin(0.5), latexImport(Text(UTF("\\operatorname{sine}(x)")), importDefinitions({x}))->calculate(), 1e-12);
            FunctionPtr sin = new_Function(textArg(Text(Function1Arg::SIN_STR) + Text(UTF("(x)=10+x"))));
            ExpressionPtr original = new_Expression(textArg(Text(Function1Arg::SIN_STR) + Text(UTF("(x)"))), x, sin);
            latexEquals(original->calculate(), latexImport(LaTeX::exportExpression(original), importDefinitions({x, sin}))->calculate());
        }
        {
            struct RestoreRemovals { ~RestoreRemovals() { mXparser::unremoveAllBuiltinTokens(); } } restore;
            mXparser::removeBuiltinTokens(Function1Arg::TAN_STR, Function1Arg::SIN_STR);
            latexEquals(Text(Function1Arg::TG_STR) + Text(UTF("(x)")), latexImport(Text(UTF("\\tan x")), importDefinitions({x}))->getExpressionString());
            FunctionPtr sin = new_Function(textArg(Text(Function1Arg::SIN_STR) + Text(UTF("(x)=10+x"))));
            latexImportError(LaTeX::importExpression(Text(UTF("\\sin x")), importDefinitions({x, sin})), Text(UTF("INVALID_SYNTAX")), 0, 6);
            latexEquals(10.5, latexImport(Text(UTF("\\operatorname{sin}(x)")), importDefinitions({x, sin}))->calculate());
        }
        {
            struct RestoreOverride { ~RestoreOverride() { mXparser::setNotToOverrideBuiltinTokens(); } } restore;
            mXparser::setToOverrideBuiltinTokens();
            FunctionPtr tan = new_Function(textArg(Text(Function1Arg::TAN_STR) + Text(UTF("(x)=10+x"))));
            latexEquals(std::tan(0.5), latexImport(Text(UTF("\\tan x")), importDefinitions({x, tan}))->calculate(), 1e-12);
            latexEquals(10.5, latexImport(Text(UTF("\\operatorname{tan}(x)")), importDefinitions({x, tan}))->calculate());
            FunctionPtr sin = new_Function(textArg(Text(Function1Arg::SIN_STR) + Text(UTF("(x)=10+x"))));
            latexImportError(LaTeX::importExpression(Text(UTF("\\sin x")), importDefinitions({x, sin})), Text(UTF("INVALID_SYNTAX")), 0, 6);
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0548", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import diagnostics: malformed corpus, bounded input and localized messages";
        TestCommonTools::consolePrintTestApiStart(548, testDescr);
        std::vector<std::vector<Text>> invalid = {
            {Text(UTF("")), Text(UTF("INVALID_SYNTAX"))}, {Text(UTF(" ")), Text(UTF("INVALID_SYNTAX"))}, {Text(UTF("\\")), Text(UTF("INVALID_SYNTAX"))}, {Text(UTF("\\frac{x}")), Text(UTF("INVALID_SYNTAX"))},
            {Text(UTF("\\left(x")), Text(UTF("INVALID_SYNTAX"))}, {Text(UTF("\\begin{cases}1&x>0")), Text(UTF("INVALID_SYNTAX"))},
            {Text(UTF("$x")), Text(UTF("INVALID_SYNTAX"))}, {Text(UTF("\\(x\\]")), Text(UTF("INVALID_SYNTAX"))}, {Text(UTF("x+\xD800")), Text(UTF("INVALID_SYNTAX"))},
            {Text(UTF("\\???")), Text(UTF("UNSUPPORTED_NOTATION"))}, {Text(UTF("\\begin{matrix}1\\end{matrix}")), Text(UTF("UNSUPPORTED_NOTATION"))},
            {Text(UTF("\\begin{pmatrix}1\\end{pmatrix}")), Text(UTF("UNSUPPORTED_NOTATION"))}, {Text(UTF("\\begin{bmatrix}1\\end{bmatrix}")), Text(UTF("UNSUPPORTED_NOTATION"))},
            {Text(UTF("\\log x")), Text(UTF("AMBIGUOUS_NOTATION"))}, {Text(UTF("f^{-1}(x)")), Text(UTF("AMBIGUOUS_NOTATION"))}, {Text(UTF("\\ln^{-1}(x)")), Text(UTF("AMBIGUOUS_NOTATION"))},
            {Text(UTF("x=y=z")), Text(UTF("INVALID_SYNTAX"))}, {Text(UTF("x\\ne y<z")), Text(UTF("INVALID_SYNTAX"))}, {Text(UTF("\\frac{d^2}{dx^3}(x)")), Text(UTF("INVALID_SYNTAX"))}
        };
        for (std::vector<Text> row : invalid) {
            latexEquals(row[1], latexImportCode(LaTeX::importExpression(row[0])), row[0]);
            latexEquals(row[1], latexImportCode(LaTeX::importDefinition(Text(UTF("a=")) + row[0])), row[0]);
        }
        latexImportError(LaTeX::importDefinition(nullptr), Text(UTF("INVALID_ARGUMENT")), -1, -1);
        latexImportError(LaTeX::importExpression(Text(UTF("1")), nullptr), Text(UTF("INVALID_ARGUMENT")), -1, -1);
        Text deep = repeatLaTeX(Text(UTF("(")), 10000) + Text(UTF("x")) + repeatLaTeX(Text(UTF(")")), 10000);
        latexEquals(Text(UTF("RESOURCE_LIMIT")), latexImportCode(LaTeX::importExpression(deep)));
        latexEquals(Text(UTF("RESOURCE_LIMIT")), latexImportCode(LaTeX::importDefinition(Text(UTF("a=")) + deep)));
        latexFalse(LaTeX::importExpression(repeatLaTeX(Text(UTF("1")), 4096) + Text(UTF(".")))->isSuccess());
        latexEquals(repeatLaTeX(Text(UTF("1")), 4096), latexImport(repeatLaTeX(Text(UTF("1")), 4096))->getExpressionString());
        std::vector<Text> fragments = {Text(UTF("(")), Text(UTF(")")), Text(UTF("{")), Text(UTF("}")), Text(UTF("$")), Text(UTF("\\")), Text(UTF("\\frac")), Text(UTF("\\mathrm")), Text(UTF("x")), Text(UTF("1")), Text(UTF("=")), Text(UTF("\xD800")), Text(UTF("\xDC65")), Text(UTF("\u00a0")), Text(UTF("+"))};
        uint32_t seed = 0x273;
        for (int i = 0; i < 240; i++) {
            TextBuilder text;
            for (int j = 0; j <= i % 9; j++) {
                seed = seed * 1664525u + 1013904223u;
                text.append(fragments[(seed >> 16) % fragments.size()]);
            }
            Text input = text.toString();
            LaTeX::ResultPtr<ExpressionPtr> expression = LaTeX::importExpression(input);
            REQUIRE(expression);
            if (expression->isSuccess()) {
                REQUIRE_FALSE(expression->getError());
                latexTrue(expression->getValue()->checkLexSyntax());
            } else checkLaTeXImportFailure(expression, input.length());
            LaTeX::ResultPtr<PrimitiveElementPtr> definition = LaTeX::importDefinition(Text(UTF("a=")) + input);
            REQUIRE(definition);
            if (definition->isSuccess()) {
                REQUIRE_FALSE(definition->getError());
                latexTrue(std::dynamic_pointer_cast<Argument>(definition->getValue()) != nullptr);
            } else checkLaTeXImportFailure(definition, input.length() + 2);
        }
        StringResourcesPtr previous = StringModel::getStringResources(), custom = StringResources::languagePolish();
        {
            struct RestoreResources {
                const StringResourcesPtr& previous;
                ~RestoreResources() { StringModel::setStringResources(previous); }
            } restore{previous};
            StringModel::setStringResources(custom);
            LaTeX::DiagnosticPtr error = LaTeX::importExpression(Text(UTF("a+")))->getError();
            latexEquals(Text(UTF("Nieprawidłowa składnia LaTeX")), error->getMessage());
            custom->LATEX_INVALID_SYNTAX = nullptr;
            latexEquals(Text(UTF("")), LaTeX::importExpression(Text(UTF("a+")))->getError()->getMessage());
            latexEquals(Text(UTF("Nieprawidłowa składnia LaTeX")), error->getMessage());
        }
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

    TEST_CASE("testApi0549", "[API]") {
        TestCommonTools::testApiSettingsInit();
        bool testResult = false;
        const char* testDescr = "LaTeX import in C++: UTF-8 overloads, shared results and definitions";
        TestCommonTools::consolePrintTestApiStart(549, testDescr);
        const ArgumentPtr a = new_Argument("a", 3);
        const ListPtr<PrimitiveElementPtr> definitions = importDefinitions({a});

        const ExpressionPtr expression = LaTeX::importExpression(u8"α+1")->getValue();
        REQUIRE(expression);
        latexEquals(Text(UTF("α+1")), expression->getExpressionString());
        const ExpressionPtr dependentExpression = LaTeX::importExpression("2a", definitions)->getValue();
        REQUIRE(dependentExpression);
        latexEquals(6, dependentExpression->calculate());

        const ArgumentPtr definition = std::dynamic_pointer_cast<Argument>(LaTeX::importDefinition("b=4")->getValue());
        REQUIRE(definition);
        latexEquals(4, definition->getArgumentValue());
        const ArgumentPtr dependentDefinition = std::dynamic_pointer_cast<Argument>(
                LaTeX::importDefinition("b=a+1", definitions)->getValue());
        REQUIRE(dependentDefinition);
        latexEquals(4, dependentDefinition->getArgumentValue());

        const ArgumentPtr argument = LaTeX::importArgument("b=-2")->getValue();
        REQUIRE(argument);
        latexEquals(-2, argument->getArgumentValue());
        const ArgumentPtr dependentArgument = LaTeX::importArgument("b=2a", definitions)->getValue();
        REQUIRE(dependentArgument);
        latexEquals(6, dependentArgument->getArgumentValue());

        const FunctionPtr function = LaTeX::importFunction("f(x)=x^2")->getValue();
        REQUIRE(function);
        latexEquals(25, function->calculate(5));
        LaTeX::ResultPtr<FunctionPtr> functionResult = LaTeX::importFunction("f(x)=a*x", definitions);
        REQUIRE(functionResult);
        const LaTeX::ResultPtr<FunctionPtr> sharedResult = functionResult;
        functionResult.reset();
        REQUIRE(sharedResult->isSuccess());
        REQUIRE(sharedResult->getError() == nullptr);
        const FunctionPtr dependentFunction = sharedResult->getValue();
        REQUIRE(dependentFunction);
        latexEquals(12, dependentFunction->calculate(4));
        a->setArgumentValue(5);
        latexEquals(20, dependentFunction->calculate(4));

        const ConstantPtr constant = LaTeX::importConstant(R"([\mathrm{custom}]=-5)")->getValue();
        REQUIRE(constant);
        latexEquals(-5, constant->getConstantValue());
        const ConstantPtr constantWithDefinitions = LaTeX::importConstant(R"([\mathrm{custom}]=8)", definitions)->getValue();
        REQUIRE(constantWithDefinitions);
        latexEquals(8, constantWithDefinitions->getConstantValue());

        const char* missing = nullptr;
        latexImportError(LaTeX::importFunction(nullptr), Text(UTF("INVALID_ARGUMENT")), -1, -1);
        latexImportError(LaTeX::importFunction(missing, definitions), Text(UTF("INVALID_ARGUMENT")), -1, -1);
        latexImportError(LaTeX::importFunction("f(x)=x^2", nullptr), Text(UTF("INVALID_ARGUMENT")), -1, -1);
        latexImportError(LaTeX::importExpression("a+"), Text(UTF("INVALID_SYNTAX")), 2, 2);
        latexImportError(LaTeX::importExpression(u8"α+"), Text(UTF("INVALID_SYNTAX")), 2, 2);

        const Text invalidSyntax(UTF("INVALID_SYNTAX"));
        latexImportError(LaTeX::importExpression("\xFF"), invalidSyntax, -1, -1);
        latexImportError(LaTeX::importExpression("\xC0\xB1", definitions), invalidSyntax, -1, -1);
        latexImportError(LaTeX::importDefinition("a=\xC3"), invalidSyntax, -1, -1);
        latexImportError(LaTeX::importDefinition("a=\xF0\x9F", definitions), invalidSyntax, -1, -1);
        latexImportError(LaTeX::importArgument("a=\x80"), invalidSyntax, -1, -1);
        latexImportError(LaTeX::importArgument("a=\xC3", definitions), invalidSyntax, -1, -1);
        latexImportError(LaTeX::importFunction("f(x)=\xFF"), invalidSyntax, -1, -1);
        latexImportError(LaTeX::importFunction("f(x)=\x80", definitions), invalidSyntax, -1, -1);
        latexImportError(LaTeX::importConstant("[\\mathrm{custom}]=\xC3"), invalidSyntax, -1, -1);
        latexImportError(LaTeX::importConstant("[\\mathrm{custom}]=\xF0\x9F", definitions), invalidSyntax, -1, -1);
        testResult = true;
        TestCommonTools::consolePrintTestApiEnd(testResult);
        latexTrue(testResult);
    }

TEST_CASE("testApi0550", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON C++ text overloads, direct definitions and shared conversion reports";
    TestCommonTools::consolePrintTestApiStart(550, testDescr);

    ArgumentPtr x = new_Argument("x", 2);
    ConstantPtr offset = new_Constant("offsetMJ", 3);
    FunctionPtr square = new_Function("squareMJ(t)=t^2");
    const char* narrow = R"(["Add","x","offsetMJ",["squareMJ",2]])";
    const Char* wide = LR"(["Add","x","offsetMJ",["squareMJ",2]])";
    const auto definitions = mathJsonDefinitions(x, offset, square);
    MathJSON::ResultPtr<ExpressionPtr> imported = MathJSON::importExpression(narrow, x, offset, square);
    ExpressionPtr expression = mathJsonValue(imported);
    bool testResult = expression->getArgument("x") == x && expression->calculate() == 9
            && mathJsonValue(MathJSON::importExpression(wide, definitions))->calculate() == 9
            && mathJsonValue(MathJSON::importExpression(std::string(narrow), x, offset, square))->calculate() == 9
            && mathJsonValue(MathJSON::importExpression(String(wide), definitions))->calculate() == 9
            && mathJsonValue(MathJSON::importExpression(S(wide), definitions))->calculate() == 9
            && mathJsonValue(MathJSON::importExpression(R"(["Add",2,3])"))->calculate() == 5;
    MathJSON::ResultPtr<ExpressionPtr> retained = imported;
    imported.reset();
    x->setArgumentValue(4);
    testResult &= retained->getValue()->calculate() == 11;

    const auto options = MathJSON::ImportOptions::defaults()->withKilometresAsScalar(true);
    const auto projected = MathJSON::importExpressionWithOptions(
            R"(["Add",["Quantity",2,{"str":"km"}],"x"])", options, x);
    testResult &= mathJsonValue(projected)->calculate() == 2004
            && mathJsonValue(MathJSON::importExpressionWithOptions(LR"(["Add",2,3])", options))->calculate() == 5;
    auto warnings = projected->getDiagnostics();
    testResult &= warnings->size() == 1 && mathJsonWarning(projected, 0, L"UNIT_PROJECTED_TO_SCALAR", L"/1");
    warnings->clear();
    testResult &= warnings->isEmpty() && projected->getDiagnostics()->size() == 1;

    const MathJSON::ResultPtr<PrimitiveElementPtr> definition = MathJSON::importDefinition(
            R"(["DefineFunction","shiftMJ",["Function",["Add","t","x"],"t"]])", x);
    const FunctionPtr shift = std::dynamic_pointer_cast<Function>(mathJsonValue(definition));
    testResult &= shift != nullptr && shift->calculate(2) == 6;

    const MathJSON::ResultPtr<StringPtr> exported = MathJSON::exportExpressionWithDiagnostics(new_Expression("2+3"));
    testResult &= mathJsonEqual(L"[\"Add\",2,3]", mathJsonValue(exported));
    const char* missingNarrow = nullptr;
    const Char* missingWide = nullptr;
    testResult &= mathJsonValue(MathJSON::importExpression(narrow, ArgumentPtr{}, x, offset, square))->calculate() == 11;
    testResult &= mathJsonError(MathJSON::importExpression(nullptr), L"INVALID_ARGUMENT")
            && mathJsonError(MathJSON::importExpression(missingNarrow, x), L"INVALID_ARGUMENT")
            && mathJsonError(MathJSON::importDefinition(missingWide, definitions), L"INVALID_ARGUMENT")
            && mathJsonError(MathJSON::importExpression(S(wide), nullptr), L"INVALID_ARGUMENT")
            && mathJsonError(MathJSON::importExpressionWithOptions(narrow, nullptr), L"INVALID_ARGUMENT")
            && mathJsonError(MathJSON::importExpressionWithOptions(narrow, options, nullptr), L"INVALID_ARGUMENT")
            && mathJsonError(MathJSON::importExpression(std::string("\xFF")), L"INVALID_ARGUMENT")
            && mathJsonError(MathJSON::importExpression("{\"num\":\"5\",\"comment\":\"\xED\xA0\x80\"}"), L"INVALID_ARGUMENT")
            && mathJsonError(MathJSON::importExpression("\xC0\xB1"), L"INVALID_ARGUMENT");
    testResult &= mathJsonValue(MathJSON::importExpression(u8"{\"num\":\"5\",\"comment\":\"\u03C0\U0001F600\"}"))->calculate() == 5;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0551", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "An existing price formula follows changes to the function's named definitions";
    TestCommonTools::consolePrintTestApiStart(551, testDescr);
    FunctionPtr price = new_Function("price", "subtotal(n)+fee+adjustment", "n");
    price->defineFunction(S("subtotal"), S("2*n"), "n");
    price->defineConstant(S("fee"), 3);
    price->defineArgument(S("adjustment"), 0);
    // Only n is a call parameter. By default Function counts all its arguments.
    price->setParametersNumber(1);
    ExpressionPtr invoice = new_Expression("price(10)", price);
    std::array<bool, 7> syntax{};
    std::array<double, 7> values{};
    syntax[0] = invoice->checkSyntax();
    values[0] = invoice->calculate();
    price->removeConstants("fee");
    syntax[1] = invoice->checkSyntax();
    values[1] = invoice->calculate();
    price->defineConstant(S("fee"), 4);
    syntax[2] = invoice->checkSyntax();
    values[2] = invoice->calculate();
    price->removeFunctions("subtotal");
    syntax[3] = invoice->checkSyntax();
    values[3] = invoice->calculate();
    price->defineFunction(S("subtotal"), S("3*n"), "n");
    syntax[4] = invoice->checkSyntax();
    values[4] = invoice->calculate();
    price->removeArguments("adjustment");
    syntax[5] = invoice->checkSyntax();
    values[5] = invoice->calculate();
    price->defineArgument(S("adjustment"), 5);
    price->setParametersNumber(1);
    syntax[6] = invoice->checkSyntax();
    values[6] = invoice->calculate();
    const std::array<bool, 7> expectedSyntax = {true, false, true, false, true, false, true};
    const std::array<double, 7> expected = {23, Double::NaN, 24, Double::NaN, 34, Double::NaN, 39};
    testResult = expectedSyntax == syntax;
    for (std::size_t i = 0; i < expected.size(); i++)
        testResult &= expected[i] == values[i] || (Double::isNaN(expected[i]) && Double::isNaN(values[i]));
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CAPTURE(expected, values, expectedSyntax, syntax);
    REQUIRE(testResult);
}

TEST_CASE("testApi0552", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "MathJSON escaped names retain their binding after a failed import";
    TestCommonTools::consolePrintTestApiStart(552, testDescr);
    ArgumentPtr load = new_Argument("load", 5);
    auto imported = MathJSON::importExpression(R"(["Add","\u006c\u006Fad",2])", load);
    ExpressionPtr expression = mathJsonValue(imported);
    bool sameArgument = expression->getArgument("load") == load;
    double initial = expression->calculate();
    load->setArgumentValue(15);
    double updated = expression->calculate();
    auto rejected = MathJSON::importExpression(R"(["Add","\uDC00",2])", load);
    double afterRejection = expression->calculate();
    load->setArgumentValue(20);
    double afterChange = expression->calculate();
    auto error = rejected->getError();
    testResult = sameArgument && initial == 7 && updated == 17 && afterRejection == 17 && afterChange == 22
            && mathJsonError(rejected, L"INVALID_JSON") && mathJsonEqual(L"/1", error->getPath());
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CAPTURE(sameArgument, initial, updated, afterRejection, afterChange);
    INFO((error ? UTF16toUTF8(*error->getCode()) + " at " + UTF16toUTF8(*error->getPath()) : "no diagnostic"));
    REQUIRE(testResult);
}

TEST_CASE("testApi0553", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "LaTeX round-trip preserves acceleration units and their SI values";
    TestCommonTools::consolePrintTestApiStart(553, testDescr);
    const std::array<const Char*, 3> units = {UTF("[m/s2]"), UTF("[km/h2]"), UTF("[mi/h2]")};
    double squareHour = 3600.0 * 3600;
    const double expectedUnits[] = {1, 1000.0 / squareHour, 1609.344 / squareHour};
    std::ostringstream failures;
    for (std::size_t i = 0; i < units.size(); i++) {
        ExpressionPtr source = new_Expression(units[i]);
        ExpressionPtr restored = latexImport(Text(source->getExpressionAsLaTeX()));
        double before = source->calculate();
        double after = restored->calculate();
        if (!mathJsonEqual(units[i], restored->getExpressionString()) || !(std::abs(before - expectedUnits[i]) <= 1e-12)
                || !(std::abs(after - expectedUnits[i]) <= 1e-12))
            failures << UTF16toUTF8(units[i]) << " expected " << std::setprecision(17) << expectedUnits[i] << ", got "
                     << before << " before export and " << after << " after import as "
                     << UTF16toUTF8(*restored->getExpressionString()) << '\n';
    }
    ExpressionPtr source = new_Expression("9.81*[m/s2]+2*[km/h2]+3*[mi/h2]");
    ExpressionPtr restored = latexImport(Text(source->getExpressionAsLaTeX()));
    double expected = 9.81 + (2 * 1000 + 3 * 1609.344) / squareHour;
    double before = source->calculate();
    double after = restored->calculate();
    if (!(std::abs(before - expected) <= 1e-12) || !(std::abs(after - expected) <= 1e-12))
        failures << "Combined formula expected " << std::setprecision(17) << expected << ", got " << before
                 << " before export and " << after << " after import";
    testResult = failures.str().empty();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    INFO(failures.str());
    REQUIRE(testResult);
}

namespace {
class NonSerializableQuote final : public FunctionExtension {
    // This application callback has no cereal registration.
    double quantity = 0;

public:
    int getParametersNumber() override { return 1; }
    void setParameterValue(int, double parameterValue) override { quantity = parameterValue; }
    StringPtr getParameterName(int) override { return S(UTF("quantity")); }
    double calculate() override { return quantity + 4; }
    FunctionExtensionPtr clone() override { return std::make_shared<NonSerializableQuote>(); }
};
}

TEST_CASE("testApi0554", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "A failed expression snapshot preserves calculation and a portable quote can be restored";
    TestCommonTools::consolePrintTestApiStart(554, testDescr);
    FunctionExtensionPtr extension = std::make_shared<NonSerializableQuote>();
    ExpressionPtr invoice = new_Expression("quote(3)", new_Function("quote", extension));
    double initial = invoice->calculate();
    VectorPtr<char> rejected;
    bool rejectedStatus;
    StringPtr failureMessage;
    double live;
    VectorPtr<char> snapshot;
    bool saved;
    ExpressionPtr restored;
    bool loaded;
    bool serializationEnabled = SerializationUtils::isBinarySerializationEnabled();
    SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
    try {
        rejected = SerializationUtils::serializeToBytes(invoice);
        rejectedStatus = SerializationUtils::checkLastOperationWasSuccessful();
        failureMessage = SerializationUtils::getLastOperationMessage();
        live = invoice->calculate();
        ExpressionPtr portable = new_Expression("quote(3)", new_Function("quote(quantity)=quantity+4"));
        snapshot = SerializationUtils::serializeToBytes(portable);
        saved = SerializationUtils::checkLastOperationWasSuccessful();
        restored = snapshot == nullptr ? nullptr : SerializationUtils::deserializeFromBytes<Expression>(snapshot);
        loaded = snapshot != nullptr && SerializationUtils::checkLastOperationWasSuccessful();
    } catch (...) {
        if (!serializationEnabled) SerializationUtils::disableBinarySerialization();
        throw;
    }
    if (!serializationEnabled) SerializationUtils::disableBinarySerialization();
    double restoredValue = restored == nullptr ? Double::NaN : restored->calculate();
    testResult = initial == 7 && rejected == nullptr && !rejectedStatus
            && failureMessage != nullptr && !StringUtils::trim(failureMessage)->empty()
            && live == 7 && snapshot != nullptr && saved && loaded && restoredValue == 7;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CAPTURE(initial, live, restoredValue, rejectedStatus, saved, loaded);
    INFO((failureMessage ? UTF16toUTF8(*failureMessage) : "no diagnostic"));
    REQUIRE(testResult);
}

TEST_CASE("testApi0555", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "A LaTeX volume conversion can be exchanged as a MathJSON scalar formula";
    TestCommonTools::consolePrintTestApiStart(555, testDescr);
    ArgumentPtr v = new_Argument("v", 1);
    ExpressionPtr standard = latexImport(Text(UTF("v\\mathrm{gal}_{\\mathrm{US}}/\\mathrm{pint}_{\\mathrm{US}}")),
            importDefinitions({v}));
    ArgumentPtr site = new_Argument("pint_site", 0.001);
    ExpressionPtr custom = latexImport(Text(UTF("v\\mathrm{gal}_{\\mathrm{US}}/\\mathrm{pint}_{\\mathrm{site}}")),
            importDefinitions({v, site}));
    double oneGallonInPints = standard->calculate();
    double firstCustom = custom->calculate();
    v->setArgumentValue(2);
    site->setArgumentValue(0.002);
    double twoGallonsInPints = standard->calculate();
    double secondCustom = custom->calculate();

    auto rejected = MathJSON::exportExpressionWithDiagnostics(standard);
    double afterRejection = standard->calculate();
    ArgumentPtr scale = new_Argument("scale", 8);
    ExpressionPtr portable = new_Expression("v*scale", v, scale);
    auto exported = MathJSON::exportExpressionWithDiagnostics(portable);
    auto imported = MathJSON::importExpression(mathJsonValue(exported), v, scale);
    ExpressionPtr restoredFormula = mathJsonValue(imported);
    double restored = restoredFormula->calculate();
    v->setArgumentValue(3);
    double updated = restoredFormula->calculate();
    // NIST Handbook 44: one U.S. liquid gallon is eight liquid pints, or 3.785411784 litres.
    const std::array<double, 7> expected = {8, 3.785411784, 16, 3.785411784, 16, 16, 24};
    const std::array<double, 7> values = {oneGallonInPints, firstCustom, twoGallonsInPints, secondCustom,
            afterRejection, restored, updated};
    testResult = mathJsonError(rejected, L"UNSUPPORTED_NODE");
    for (std::size_t i = 0; i < expected.size(); i++)
        testResult &= std::abs(values[i] - expected[i]) <= 1e-7;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CAPTURE(expected, values);
    INFO((rejected->getError() ? UTF16toUTF8(*rejected->getError()->getCode()) : "no diagnostic"));
    REQUIRE(testResult);
}

TEST_CASE("testApi0556", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "LaTeX round trip preserves signed operands after addition and subtraction";
    TestCommonTools::consolePrintTestApiStart(556, testDescr);
    ArgumentPtr x = new_Argument("x", 32);
    ExpressionPtr original = new_Expression("(2)*x+(-23)", x);
    original->disableAttemptToFixExpStrMode();
    auto exported = LaTeX::exportExpressionWithDiagnostics(original);
    const std::array<StringPtr, 8> source = {exported->getValue(), S(UTF("2x-(-23)")), S(UTF("2x+(+3)")),
            S(UTF("2x-(+3)")), S(UTF("2x+(-x)")), S(UTF("2x+(-x^2)")), S(UTF("2x+(-x)^2")), S(UTF("2x+(-x)/(-2)"))};
    const std::array<double, 8> expected = {41, 87, 67, 61, 32, -960, 1088, 80};
    std::ostringstream failures;
    if (!exported->isSuccess()) failures << "LaTeX export failed. ";
    const ListPtr<PrimitiveElementPtr> definitions = importDefinitions({x});
    for (std::size_t i = 0; i < source.size(); i++) {
        auto imported = LaTeX::importExpression(source[i], definitions);
        std::string input = source[i] ? UTF16toUTF8(*source[i]) : "null";
        if (!imported->isSuccess()) {
            failures << input << ": " << UTF16toUTF8(*imported->getError()->getCode()) << ". ";
        } else {
            double actual = imported->getValue()->calculate();
            if (actual != expected[i])
                failures << input << ": expected " << expected[i] << ", got " << actual << ". ";
        }
    }
    auto definition = LaTeX::importFunction("f(t)=2t+(-3)");
    if (!definition->isSuccess() || definition->getValue()->calculate(4) != 5)
        failures << "Signed operand in a function definition. ";
    testResult = failures.str().empty();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    INFO(failures.str());
    REQUIRE(testResult);
}

TEST_CASE("testApi0557", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Text from different line-ending conventions has the same line count";
    TestCommonTools::consolePrintTestApiStart(557, testDescr);
    const std::array<StringPtr, 7> text = {S(UTF("line4\nlast")), S(UTF("line4\r\nlast")), S(UTF("heading\nfirst\r\n")),
            S(UTF("\n\r\n")), S(UTF("")), S(UTF("one line")), nullptr};
    const std::array<int, 7> expected = {2, 2, 3, 3, 0, 1, -1};
    std::array<int, 7> actual{};
    for (std::size_t i = 0; i < text.size(); i++)
        actual[i] = StringUtils::countLines(text[i]);
    testResult = expected == actual;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CAPTURE(expected, actual);
    REQUIRE(testResult);
}

TEST_CASE("testApi0558", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Numeric ASCII conversions keep whole byte pairs, including a leading zero nibble";
    TestCommonTools::consolePrintTestApiStart(558, testDescr);
    String lowByte(1, static_cast<Char>(3));
    String twoBytes{static_cast<Char>(1), static_cast<Char>(0x23)};
    testResult = *StringUtils::numberToAsciiString(0) == String(1, static_cast<Char>(0))
            && *StringUtils::numberToAsciiString(3) == lowByte
            && *StringUtils::numberToAsciiString(static_cast<Long>(0x123)) == twoBytes
            && *StringUtils::numberToAsciiString(0x123 + 0.75) == twoBytes
            && *mXparser::numberToAsciiString(3) == lowByte
            && *mXparser::numberToAsciiString(static_cast<Long>(0x123)) == twoBytes
            && *mXparser::numberToAsciiString(0x123 + 0.75) == twoBytes
            && *StringUtils::numberToAsciiString(static_cast<Long>(0x48656c6c6fLL)) == UTF("Hello");
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0559", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Brent solving accepts an exact trial, tracks the bracket and reports exhausted iterations";
    TestCommonTools::consolePrintTestApiStart(559, testDescr);
    ArgumentPtr x = new_Argument("x", 42);
    double exact = Calculus::solveBrent(new_Expression("x-3", x), x, 0, 4, 1e-8, 1);
    double reversed = Calculus::solveBrentWithCancel(new_Expression("x-1", x), x, 4, 0, 1e-8, 1, 0);
    mXparser::disableAlmostIntRounding();
    mXparser::disableCanonicalRounding();
    double scaled;
    try {
        scaled = Calculus::solveBrent(new_Expression("1e-170*(x-3)", x), x, 0, 4, 1e-175, 20);
    } catch (...) {
        mXparser::enableCanonicalRounding();
        mXparser::enableAlmostIntRounding();
        throw;
    }
    mXparser::enableCanonicalRounding();
    mXparser::enableAlmostIntRounding();
    ExpressionPtr cubic = new_Expression("x^3-x-2", x);
    double eps = 1e-10;
    double root = Calculus::solveBrent(cubic, x, 0, 2, eps, 20);
    double exhausted = Calculus::solveBrent(cubic, x, 0, 2, eps, 1);
    x->setArgumentValue(42);
    double fromExpression = new_Expression("solve(x^2-2,x,0,2)", x)->calculate();
    testResult = exact == 3 && reversed == 1 && std::abs(scaled - 3) <= 1e-12
            && std::abs(root - 1.5213797068045676) <= eps && std::isnan(exhausted)
            && std::abs(fromExpression - std::sqrt(2)) <= 1e-9 && x->getArgumentValue() == 42;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CAPTURE(exact, reversed, scaled, root, exhausted, fromExpression, x->getArgumentValue());
    REQUIRE(testResult);
}

TEST_CASE("testApi0560", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "A null expression reports a syntax error and can be changed and evaluated again";
    TestCommonTools::consolePrintTestApiStart(560, testDescr);
    const StringPtr missing = nullptr;
    const auto x = new_Argument("x", 3);
    const ListPtr<PrimitiveElementPtr> definitions = importDefinitions({x});
    const auto expression = new_Expression(missing, definitions);
    const bool initialLexSyntax = expression->checkLexSyntax();
    expression->setVerboseMode();
    const double initialValue = expression->calculate();
    expression->setSilentMode();
    const bool emptyExpressionMessage = StringUtils::contains(expression->getErrorMessage(),
            StringModel::getStringResources()->EXPRESSION_STRING_IS_EMPTY);
    const bool initialSyntax = expression->checkSyntax();
    expression->setExpressionString("x+2");
    const bool firstRecovery = expression->checkSyntax();
    const double firstValue = expression->calculate();
    expression->setExpressionString(missing);
    const double afterReset = expression->calculate();
    const bool syntaxAfterReset = expression->checkSyntax();
    expression->setExpressionString("x*2");
    const double secondValue = expression->calculate();
    testResult = !initialLexSyntax && !initialSyntax && emptyExpressionMessage && std::isnan(initialValue)
            && firstRecovery && firstValue == 5 && std::isnan(afterReset) && !syntaxAfterReset && secondValue == 6;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CAPTURE(initialLexSyntax, initialSyntax, emptyExpressionMessage, initialValue, firstRecovery, firstValue,
            afterReset, syntaxAfterReset, secondValue);
    REQUIRE(testResult);
}

TEST_CASE("testApi0561", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Long definition text is accepted by definitions and rejected for invalid headers or missing bodies";
    TestCommonTools::consolePrintTestApiStart(561, testDescr);
    String tail;
    for (int i = 0; i < 160; ++i) tail += UTF("\t+\t(1)");
    const auto x = new_Argument("x", 3);
    const ListPtr<PrimitiveElementPtr> definitions = importDefinitions({x});
    const ListPtr<PrimitiveElementPtr> empty = importDefinitions({});
    const auto freeDefinition = S(String(UTF("a = 3")) + tail);
    const auto dependentDefinition = S(String(UTF("b = x")) + tail);
    const auto constantDefinition = S(String(UTF("[customUnit] = 3")) + tail);
    const auto functionDefinition = S(String(UTF("f (β, t) = β+t")) + tail);
    const auto variadicDefinition = S(String(UTF("g ( ... ) = [npar]")) + tail);
    const auto recursiveDefinition = S(String(UTF("r (n) = n+r(n-1)")) + tail);
    const auto free = new_Argument(freeDefinition, empty);
    const auto dependent = new_Argument(dependentDefinition, true, definitions);
    const auto constant = new_Constant(constantDefinition, empty);
    const auto function = new_Function(functionDefinition, empty);
    const auto variadic = new_Function(variadicDefinition, empty);
    const auto recursive = new_RecursiveArgument(recursiveDefinition, empty);
    recursive->addBaseCase(0, 0);
    const std::array<double, 6> actual = {free->getArgumentValue(), dependent->getArgumentValue(),
            constant->getConstantValue(), function->calculate(2, 3), variadic->calculate(2, 3),
            recursive->getArgumentValue(3)};
    const std::array<double, 6> expected = {163, 163, 163, 165, 162, 486};
    const auto redefined = new_Function("f(t)=t");
    redefined->setFunction(functionDefinition, empty);
    const double redefinedValue = redefined->calculate(2, 3);
    CHECK_THROWS_AS(redefined->setFunction(StringPtr{}, empty), std::invalid_argument);
    const double afterRejectedRedefinition = redefined->calculate(2, 3);

    const auto fixedPattern = ParserSymbol::functionDefStrRegExp;
    const String savedFixedPattern = *fixedPattern;
    *fixedPattern = UTF("customNameOnly");
    const bool customPatternRejects = !new_Function("ordinary(t)=t")->checkSyntax();
    *fixedPattern = savedFixedPattern;
    const bool restoredPatternAccepts = new_Function("ordinary(t)=t")->checkSyntax();

    const auto badParameter = S(String(UTF("f(t,) = 1")) + tail);
    const auto badRecursive = S(String(UTF("r(n,t) = n")) + tail);
    const auto multilineBody = S(String(UTF("f(t) = 1\n+2")) + tail);
    testResult = actual == expected && redefinedValue == 165 && afterRejectedRedefinition == 165
            && customPatternRejects && restoredPatternAccepts
            && !new_Function(badParameter, empty)->checkSyntax()
            && !new_RecursiveArgument(badRecursive, empty)->checkSyntax()
            && !new_Function(multilineBody, empty)->checkSyntax()
            && !new_Argument("a = ")->checkSyntax()
            && !new_Constant("[customUnit] = ")->getSyntaxStatus();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CAPTURE(expected, actual, redefinedValue, afterRejectedRedefinition, customPatternRejects, restoredPatternAccepts);
    REQUIRE(testResult);
}

TEST_CASE("testApi0563", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Compiled expression revalidates after token settings and trusted archive load";
    TestCommonTools::consolePrintTestApiStart(563, testDescr);

    const auto expression = new_Expression("x+2", importDefinitions({new_Argument("x", 3)}));
    const double first = expression->calculate();
    const bool firstPlan = CancellationTestAccess::hasCompiledPlan(expression);
    {
        SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
        const CancelFinally restoreSettings{[] {
            SerializationUtils::disableBinarySerialization();
            mXparser::unmodifyBuiltinTokens("sin");
            mXparser::unremoveBuiltinTokens("cos");
        }};
        const auto data = SerializationUtils::serializeToBytes(expression);
        const auto restored = SerializationUtils::deserializeFromBytes<Expression>(data);
        const bool archiveInvalidated = restored != nullptr && !CancellationTestAccess::hasCompiledPlan(restored);
        mXparser::modifyBuiltinToken("sin", "plansine");
        const bool renameInvalidated = expression->checkSyntax() && !CancellationTestAccess::hasCompiledPlan(expression);
        const double afterRename = renameInvalidated ? expression->calculate() : Double::NaN;
        mXparser::removeBuiltinTokens("cos");
        const bool removalInvalidated = expression->checkSyntax() && !CancellationTestAccess::hasCompiledPlan(expression);
        const double afterRemoval = removalInvalidated ? expression->calculate() : Double::NaN;
        expression->getArgument("x")->setArgumentValue(5);
        testResult = first == 5 && firstPlan && afterRename == 5 && afterRemoval == 5
                && expression->calculate() == 7 && expression->calculate() == 7
                && archiveInvalidated && restored->calculate() == 5 && restored->calculate() == 5;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0564", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Continued polynomial preserves the recurrence and checks cancellation";
    TestCommonTools::consolePrintTestApiStart(564, testDescr);

    const auto zeros = new_double(100);
    const auto values = new_double(3);
    (*values)(0) = 2;
    (*values)(1) = 3;
    (*values)(2) = 4;
    const double large = MathFunctions::continuedPolynomial(zeros);
    const double small = MathFunctions::continuedPolynomial(values);
    {
        const CancelDomain cancellation;
        mXparser::cancelCalculation(cancellation.id);
        testResult = large == 1.0 && small == 30.0
                && std::isnan(MathFunctions::continuedPolynomialWithCancel(zeros, cancellation.id));
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0567", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Help exporters keep text within its field";
    TestCommonTools::consolePrintTestApiStart(567, testDescr);

    const auto punctuation = S(UTF("A & B < C > D \" '"));
    const auto description = S(UTF("Quoted \"text\"; A | B\\C\r\nNext\tline\f\b\x01"));
    mXparser::modifyBuiltinToken(S(UTF("sin")), S(UTF("formattingexample")), description);
    {
        const CancelFinally restoreTokens{[] { mXparser::unmodifyBuiltinTokens("sin"); }};
        const auto query = S(UTF("key=formattingexample"));
        const String html = *mXparser::getHelpAsHtmlTable(query, true, true, false, punctuation, punctuation);
        const String figure = *mXparser::getHelpAsHtmlTable(query, true, true, true, punctuation, punctuation);
        const String queryHtml = *mXparser::getHelpAsHtmlTable("A & B < C");
        const String json = *mXparser::getHelpAsJson(query, true, description);
        const String csv = *mXparser::getHelpAsCsv(query, S(UTF("\"")), S(UTF(";")), false);
        const String markdown = *mXparser::getHelpAsMarkdownTable(query, true, true, S(UTF("First\r\nSecond")));
        const String safeHtml = UTF("A &amp; B &lt; C &gt; D \" '");
        const String safeAttribute = UTF(" class=\"A &amp; B &lt; C &gt; D &quot; &#39;\"");
        const String safeJson = UTF("Quoted \\\"text\\\"; A | B\\\\C\\r\\nNext\\tline\\f\\b\\u0001");
        testResult = html.find(UTF("<table") + safeAttribute + UTF(">")) == 0
                && html.find(UTF("<caption>") + safeHtml + UTF("</caption>")) != String::npos
                && figure.find(UTF("<figure") + safeAttribute + UTF(">")) == 0
                && figure.find(UTF("<figcaption>") + safeHtml + UTF("</figcaption>")) != String::npos
                && queryHtml.find(UTF("A &amp; B &lt; C")) != String::npos
                && json.find(UTF("\"") + safeJson + UTF("\"")) != String::npos
                && json.find(safeJson) != json.rfind(safeJson)
                && csv.find(UTF("\"Quoted \"\"text\"\"; A | B\\C\r\nNext")) != String::npos
                && markdown.find(UTF("### First Second")) == 0
                && markdown.find(UTF("A \\| B\\\\C Next")) != String::npos;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0568", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Prime cache status after a complete or cancelled initialization";
    TestCommonTools::consolePrintTestApiStart(568, testDescr);

    const PrimesCache complete;
    {
        const CancelFinally restoreCancellation{[] { mXparser::resetCancelCurrentCalculationFlag(); }};
        mXparser::cancelCurrentCalculation();
        const PrimesCache cancelled;
        const PrimesCache cancelledWithLimit(1000);
        testResult = complete.isInitSuccessful() && complete.getCacheStatus() == PrimesCache::CACHING_FINISHED
                && complete.getNumberOfPrimes() == 664579
                && !cancelled.isInitSuccessful() && cancelled.getCacheStatus() == PrimesCache::CACHE_EMPTY
                && cancelled.getNumberOfPrimes() == 0 && cancelled.getMaxNumInCache() == 0
                && !cancelledWithLimit.isInitSuccessful() && cancelledWithLimit.getCacheStatus() == PrimesCache::CACHE_EMPTY
                && cancelledWithLimit.getNumberOfPrimes() == 0 && cancelledWithLimit.getMaxNumInCache() == 0;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0569", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Invalid recursive definitions and negative base case positions";
    TestCommonTools::consolePrintTestApiStart(569, testDescr);

    const auto invalid = new_RecursiveArgument("invalid definition");
    invalid->addBaseCase(0, 7);
    invalid->resetAllCases();
    const auto normal = new_RecursiveArgument("fib(n)=fib(n-1)+fib(n-2)");
    normal->addBaseCase(-1, 100);
    normal->addBaseCase(0, 0);
    normal->addBaseCase(1, 1);
    testResult = normal->getArgumentValue(6) == 8;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0573", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native file archive keeps operation status consistent";
    TestCommonTools::consolePrintTestApiStart(573, testDescr);

    const auto uniqueStamp = std::chrono::steady_clock::now().time_since_epoch().count();
    const auto directory = std::filesystem::temp_directory_path() / ("mxparser-testApi0573-" + std::to_string(uniqueStamp));
    if (std::filesystem::create_directory(directory)) {
        const auto archive = directory / "expression.bin";
        const CancelFinally cleanup{[&] {
            SerializationUtils::disableBinarySerialization();
            std::error_code error;
            std::filesystem::remove(archive, error);
            std::filesystem::remove(directory, error);
        }};
        SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
        const auto expression = new_Expression("2+3");
        const bool saved = SerializationUtils::serializeToFile(expression, archive.string());
        const auto restored = SerializationUtils::deserializeFromFile<Expression>(archive.string());
        const bool loaded = SerializationUtils::checkLastOperationWasSuccessful();
        const bool rejectedWrite = !SerializationUtils::serializeToFile(expression, directory.string());
        const bool failedWrite = !SerializationUtils::checkLastOperationWasSuccessful();
        std::filesystem::resize_file(archive, 1);
        const bool rejectedShortRead = SerializationUtils::deserializeFromFile<Expression>(archive.string()) == nullptr;
        const bool failedShortRead = !SerializationUtils::checkLastOperationWasSuccessful();
        std::ofstream(archive, std::ios::trunc).close();
        const bool rejectedRead = SerializationUtils::deserializeFromFile<Expression>(archive.string()) == nullptr;
        const bool failedRead = !SerializationUtils::checkLastOperationWasSuccessful();
        testResult = saved && loaded && restored != nullptr && restored->calculate() == 5
                && rejectedWrite && failedWrite && rejectedShortRead && failedShortRead && rejectedRead && failedRead;
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0574", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native digit position bounds and floating point digit buffer";
    TestCommonTools::consolePrintTestApiStart(574, testDescr);

    testResult = NumberTheory::numberOfDigits(static_cast<Long>(9999999999LL)) == 10
            && NumberTheory::numberOfDigits(static_cast<Long>(10000000000LL)) == 11
            && NumberTheory::numberOfDigits(static_cast<Long>(10000000000LL), static_cast<Long>(10)) == 11
            && NumberTheory::numberOfDigits(std::numeric_limits<Long>::max()) == 19
            && NumberTheory::digitAtPosition(static_cast<Long>(1234567890), 1, 10) == 1
            && NumberTheory::digitAtPosition(static_cast<Long>(1234567890), 11, 10) == -1
            && NumberTheory::digitAtPosition(999999999999999.0, 1.0, 10.0) == 9.0
            && NumberTheory::digitAtPosition(1e20, 1.0, 10.0) == 1.0
            && std::isnan(NumberTheory::digitAtPosition(999999999999999.0, 16.0, 10.0));

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0575", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native core API checks input bounds and nullable introspection";
    TestCommonTools::consolePrintTestApiStart(575, testDescr);

    const auto absent = new_Expression(StringPtr{}, importDefinitions({}));
    const auto expression = new_Expression("x", importDefinitions({new_Argument("x", 2)}));
    const double calculated = expression->calculate();
    expression->setDescription(StringPtr{});
    const int recursionDepth = mXparser::getMaxAllowedRecursionDepth();
    mXparser::setMaxAllowedRecursionDepth(0);
    mXparser::setMaxAllowedRecursionDepth(std::numeric_limits<int>::max());
    const auto coefficients = new_double(2);
    (*coefficients)(0) = 1;
    (*coefficients)(1) = 3;
    testResult = absent->getCopyOfInitialTokens()->size() == 0
            && calculated == 2.0 && expression->getDescription() == nullptr
            && mXparser::getMaxAllowedRecursionDepth() == recursionDepth
            && *StringUtils::hexString2AsciiString(S(UTF("417a"))) == UTF("Az")
            && StringUtils::hexString2AsciiString(S(UTF("4")))->empty()
            && StringUtils::hexString2AsciiString(S(UTF("Aq")))->empty()
            && Evaluate::p1evl(2, *coefficients, 2) == 9
            && std::isnan(Evaluate::p1evl(2, *coefficients, 3))
            && std::isnan(Evaluate::polevl(2, *coefficients, 2));

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0576", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native collection capacity and nullable pointer lookup";
    TestCommonTools::consolePrintTestApiStart(576, testDescr);

    const auto array = new_Array<int>(65536, 65536);
    const auto emptyList = new_List<double>(-1);
    const auto list = new_List<StringPtr>();
    const auto text = S(UTF("value"));
    const bool empty = emptyList->size() == 0;
    list->add(nullptr);
    list->add(text);
    const auto sameText = S(UTF("value"));
    const bool found = list->containsByPtrDeref(sameText);
    const bool nullMatches = list->containsByPtrDeref(nullptr);
    list->removeByPtrDeref(nullptr);
    list->removeByPtrDeref(sameText);
    testResult = array->length == 0 && empty && found && !nullMatches
            && list->size() == 1 && list->get(0) == nullptr;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0577", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Trapezoid integration validates inputs and stops on a nonfinite sum";
    TestCommonTools::consolePrintTestApiStart(577, testDescr);

    auto x = new_Argument(UTF("x"), -1.0);
    auto finite = new_Expression(UTF("2"), x);
    testResult = Double::isNaN(Calculus::integralTrapezoid(finite, x, Double::NEGATIVE_INFINITY, 1, 0, 2))
            && Double::isNaN(Calculus::integralTrapezoid(finite, x, 0, Double::NaN, 0, 2))
            && Double::isNaN(Calculus::integralTrapezoid(finite, x, 0, 1, Double::POSITIVE_INFINITY, 2))
            && Double::isNaN(Calculus::integralTrapezoid(finite, x, 0, 1, Double::NaN, 2))
            && Double::isNaN(Calculus::integralTrapezoid(finite, x, 0, 1, -1, 2))
            && x->getArgumentValue() == -1;
    testResult &= Calculus::integralTrapezoid(finite, x, 0, 1, 0, 2) == 2
            && Calculus::integralTrapezoid(finite, x, 1, 0, 0, 2) == -2
            && Calculus::integralTrapezoid(finite, x, 1, 1, 0, 2) == 0;
    auto undefined = new_Expression(UTF("sqrt(-1)"), x);
    testResult &= Double::isNaN(Calculus::integralTrapezoid(undefined, x, 0, 1, 0, 2))
            && x->getArgumentValue() == 0.5;
    auto overflowing = new_Expression(UTF("exp(1000)"), x);
    testResult &= Calculus::integralTrapezoid(overflowing, x, 0, 1, 0, 2) == Double::POSITIVE_INFINITY
            && x->getArgumentValue() == 0.5;
    auto refined = new_Expression(UTF("sqrt((x-0.2)*(x-0.3))"), x);
    testResult &= Double::isNaN(Calculus::integralTrapezoid(refined, x, 0, 1, 0, 2))
            && x->getArgumentValue() == 0.25;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0578", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Comparison epsilon accepts only positive finite values";
    TestCommonTools::consolePrintTestApiStart(578, testDescr);

    mXparser::setEpsilon(0.125);
    testResult = mXparser::getEpsilon() == 0.125;
    for (double invalid : {Double::POSITIVE_INFINITY, Double::NEGATIVE_INFINITY, Double::NaN, 0.0, -1.0}) {
        mXparser::setEpsilon(invalid);
        testResult &= mXparser::getEpsilon() == 0.125;
    }
    mXparser::setDefaultEpsilon();

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0579", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "An expression can be checked and evaluated after correcting a syntax error";
    TestCommonTools::consolePrintTestApiStart(579, testDescr);

    auto expression = new_Expression(UTF("sin("));
    testResult = !expression->checkSyntax();
    expression->setExpressionString(UTF("sin(0)+3"));
    testResult &= expression->checkSyntax() && expression->calculate() == 3;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0581", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native APIs handle absent arrays, text and clone inputs";
    TestCommonTools::consolePrintTestApiStart(581, testDescr);

    const ArrayPtr<double> noNumbers;
    const ArrayPtr<Long> noIntegers;
    const StringPtr noText;
    testResult = Double::isNaN(BooleanAlgebra::andVariadic(noNumbers))
            && Double::isNaN(BooleanAlgebra::orVariadic(noNumbers))
            && Double::isNaN(BooleanAlgebra::xorVariadic(noNumbers))
            && Double::isNaN(NumberTheory::min(noNumbers))
            && Double::isNaN(NumberTheory::argmin(noNumbers))
            && Double::isNaN(NumberTheory::max(noNumbers))
            && Double::isNaN(NumberTheory::argmax(noNumbers))
            && Double::isNaN(NumberTheory::numberOfDistValues(noNumbers))
            && NumberTheory::gcd(noIntegers) == -1
            && NumberTheory::lcm(noIntegers) == -1
            && Double::isNaN(NumberTheory::gcd(noNumbers))
            && Double::isNaN(NumberTheory::lcm(noNumbers))
            && Double::isNaN(NumberTheory::sum(noNumbers))
            && Double::isNaN(NumberTheory::prod(noNumbers))
            && NumberTheory::getNumeralSystemBase(noText) == -1
            && !StringUtils::regexMatch(noText, S(UTF("a")))
            && !StringUtils::regexMatch(S(UTF("a")), noText);
    Token token{TokenPtr{}};
    const auto constant = new_Constant(ConstantPtr{});
    const auto function = new_Function(FunctionPtr{}, false, nullptr);
    testResult &= token.tokenId == Token::NOT_MATCHED && token.tokenStr == nullptr
            && !constant->getSyntaxStatus() && !function->checkSyntax()
            && Double::isNaN(BigDecimal(noText).doubleValue())
            && Double::isNaN(BigDecimal(S(UTF("missing"))).doubleValue())
            && BigDecimal(S(UTF("12.5"))).doubleValue() == 12.5;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0582", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native UTF-8 conversion validates scalar encoding";
    TestCommonTools::consolePrintTestApiStart(582, testDescr);

    const std::string valid = "A\xC2\xA2\xE2\x82\xAC\xF0\x9F\x98\x80";
    testResult = UTF16toUTF8(UTF8toUTF16(valid)) == valid;
    for (const std::string invalid : {"\xC0\x80", "\xE0\x81\x81", "\xF0\x80\x82\x80", "\xED\xA0\x80"}) {
        bool rejected = false;
        try {
            (void) UTF8toUTF16(invalid);
        } catch (const std::runtime_error &) {
            rejected = true;
        }
        testResult &= rejected;
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0584", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = true;
    std::string testDescr = "Iterative sorting retains original positions and statistics results";
    TestCommonTools::consolePrintTestApiStart(584, testDescr);

    const int size = 4096;
    const auto input = new_double(size);
    const auto sorted = new_double(size);
    for (int i = 0; i < size; i++) {
        (*input)(i) = (i * 257) % size - size / 2;
        (*sorted)(i) = (*input)(i);
    }
    const auto order = NumberTheory::sortAsc(sorted);
    for (int i = 0; i < size; i++)
        testResult &= (*sorted)(i) == i - size / 2 && (*sorted)(i) == (*input)((*order)(i));
    const auto frequent = new_double(5);
    (*frequent)(0) = 9;
    (*frequent)(1) = 2;
    (*frequent)(2) = 7;
    (*frequent)(3) = 2;
    (*frequent)(4) = -1;
    testResult &= Statistics::median(input) == -0.5
            && Statistics::mode(frequent) == 2
            && NumberTheory::numberOfDistValues(frequent) == 4;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0585", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Numeral formatting bounds unary output and retains digit order";
    TestCommonTools::consolePrintTestApiStart(585, testDescr);

    testResult = *NumberTheory::convDecimal2OthBase(-3, 1) == UTF("-111")
            && *NumberTheory::convDecimal2OthBase(1000001, 1) == UTF("NaN")
            && *NumberTheory::convDecimal2OthBase(-1000001, 1, 1) == UTF("NaN")
            && *NumberTheory::convDecimal2OthBase(-6719, 16, 2) == UTF("-h.1A3F")
            && *NumberTheory::convDecimal2OthBase(85, 2) == UTF("1010101");

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0586", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Prime cache rejects oversized ranges and still caches ordinary requests";
    TestCommonTools::consolePrintTestApiStart(586, testDescr);

    const auto excessive = new_PrimesCache(100000001);
    const auto ordinary = new_PrimesCache(1000);
    testResult = excessive->getCacheStatus() == PrimesCache::CACHE_EMPTY
            && excessive->getMaxNumInCache() == 0 && excessive->getNumberOfPrimes() == 0
            && ordinary->getCacheStatus() == PrimesCache::CACHING_FINISHED
            && ordinary->getMaxNumInCache() == 1000 && ordinary->getNumberOfPrimes() == 168;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0587", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Explicit recursive base cases retain valid sparse indices within the allocation bound";
    TestCommonTools::consolePrintTestApiStart(587, testDescr);

    const auto recursive = new_RecursiveArgument(UTF("r(n)=n+1"));
    recursive->addBaseCase(1, 42);
    recursive->addBaseCase(65537, 43);
    recursive->addBaseCase(1000001, 44);
    testResult = recursive->getArgumentValue(1) == 42
            && recursive->getArgumentValue(65537) == 43
            && recursive->getArgumentValue(1000001) == 1000002;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0588", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Numerical loops observe cancellation before taking their next sample";
    TestCommonTools::consolePrintTestApiStart(588, testDescr);

    {
        const auto previousCache = std::atomic_load(&mXparser::primesCache);
        CancelFinally restoreCache{[&] { mXparser::initPrimesCache(previousCache); }};
        mXparser::setNoPrimesCache();
        CancelDomain domain;
        const auto x = new_Argument(UTF("x"), -1);
        const auto f = new_Expression(UTF("x^2"), x);
        mXparser::cancelCalculation(domain.id);
        testResult = NumberTheory::primeFactorsWithCancel(static_cast<Long>(9973), domain.id)->length == 0
                && NumberTheory::primeFactorsWithCancel(9973.0, domain.id)->length == 0
                && std::isnan(SpecialFunctions::incompleteBetaWithCancel(4, 1e-16, 0.5, domain.id))
                && std::isnan(Calculus::derivativeNthWithCancel(f, 2, x, 0, Calculus::RIGHT_DERIVATIVE, 1e-8, 2, domain.id))
                && x->getArgumentValue() == -1;
        mXparser::resetCalculationCancellation(domain.id);
        testResult &= (*NumberTheory::primeFactorsWithCancel(static_cast<Long>(9973), domain.id))(0) == 9973
                && std::isfinite(SpecialFunctions::incompleteBetaWithCancel(4, 1e-16, 0.5, domain.id));
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0589", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "A reserved cancellation domain has exactly one successful release";
    TestCommonTools::consolePrintTestApiStart(589, testDescr);

    const int id = 15;
    const int neighbor = 14;
    REQUIRE(mXparser::reserveCancellationTokenId(id));
    REQUIRE(mXparser::reserveCancellationTokenId(neighbor));
    {
        CancelLatch start;
        std::future<bool> first, second;
        CancelFinally cleanup{[&] {
            start.countDown();
            if (first.valid()) first.wait();
            if (second.valid()) second.wait();
            mXparser::reserveCancellationTokenId(id);
            mXparser::releaseCancellationTokenId(id);
            mXparser::releaseCancellationTokenId(neighbor);
        }};
        mXparser::cancelCalculation(id);
        mXparser::cancelCalculation(neighbor);
        const auto release = [&] {
            cancelAwait(start);
            try {
                mXparser::releaseCancellationTokenId(id);
                return true;
            } catch (const std::logic_error &) {
                return false;
            }
        };
        first = std::async(std::launch::async, release);
        second = std::async(std::launch::async, release);
        start.countDown();
        testResult = cancelResult(first) != cancelResult(second);
        testResult &= !mXparser::isCalculationCancelled(id) && mXparser::isCalculationCancelled(neighbor)
                && mXparser::reserveCancellationTokenId(id);
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0590", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Thread-safe expression clones isolate argument values and retain compiled results";
    TestCommonTools::consolePrintTestApiStart(590, testDescr);

    const auto original = new_Expression(UTF("2*x + 1"), new_Argument(UTF("x"), 2));
    testResult = original->calculate() == 5 && original->calculate() == 5;
    const auto copy = original->cloneForThreadSafe();
    auto first = std::async(std::launch::async, [&] {
        original->getArgument(UTF("x"))->setArgumentValue(3);
        return original->calculate();
    });
    auto second = std::async(std::launch::async, [&] {
        copy->getArgument(UTF("x"))->setArgumentValue(4);
        return copy->calculate();
    });
    testResult &= cancelResult(first) == 7 && cancelResult(second) == 9;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0592", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Linear definition and numeral validation keep the accepted spellings";
    TestCommonTools::consolePrintTestApiStart(592, testDescr);

    String name;
    for (int i = 0; i < 120; i++) name += UTF("item_");
    testResult = StringUtils::regexMatch(S(name), ParserSymbol::nameOnlyTokenRegExp)
            && StringUtils::regexMatch(S(UTF("f (x, \u03b2) = 2")), ParserSymbol::functionDefStrRegExp)
            && !StringUtils::regexMatch(S(UTF("f (x, \u03b2) = 2")), ParserSymbol::function1ArgDefStrRegExp)
            && !StringUtils::regexMatch(S(UTF("f(x,) = 2")), ParserSymbol::functionDefStrRegExp)
            && StringUtils::regexMatch(S(UTF("[unit] = 2")), ParserSymbol::constUnitgDefStrRegExp)
            && NumberTheory::getNumeralSystemBase("+B36.Zy") == 36
            && NumberTheory::getNumeralSystemBase("-b1.") == 1
            && NumberTheory::getNumeralSystemBase("b02.10") == -1
            && NumberTheory::getNumeralSystemBase("h.") == -1;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0593", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "MathJSON bounds diagnostic paths and LaTeX keeps derivative order text";
    TestCommonTools::consolePrintTestApiStart(593, testDescr);

    const auto oversized = MathJSON::importExpression("{\"" + std::string(4096, 'k') + "\":1}");
    const auto derivative = new_Expression(UTF("dern(x^3,2,x)"))->getExpressionAsLaTeX();
    const auto imported = LaTeX::importExpression(derivative);
    testResult = !oversized->isSuccess() && *oversized->getError()->getCode() == UTF("RESOURCE_LIMIT")
            && oversized->getError()->getPath()->empty()
            && derivative->find(UTF("d^{2}}{\\mathrm d x^{2}}")) != String::npos && imported->isSuccess();

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0596", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = true;
    std::string testDescr = "Concurrent probability calculations retain valid results";
    TestCommonTools::consolePrintTestApiStart(596, testDescr);

    std::vector<std::future<bool>> results;
    for (int i = 0; i < 4; i++) {
        const double probability = 0.6 + i * 0.05;
        const int degrees = 10 + i;
        results.push_back(std::async(std::launch::async, [=] {
            for (int sample = 0; sample < 1000; sample++) {
                const double normal = ProbabilityDistributions::rndNormal(1, 5);
                const double integer = ProbabilityDistributions::rndInteger(-7, 7);
                const double uniform = ProbabilityDistributions::randomUniformContinuous();
                if (!std::isfinite(normal) || !(integer >= -7 && integer <= 7)
                        || !(uniform >= 0 && uniform < 1)) return false;
            }
            const double quantile = ProbabilityDistributions::qntStudentT(probability, degrees);
            return std::abs(ProbabilityDistributions::cdfStudentT(quantile, degrees) - probability) <= 1e-8;
        }));
    }
    for (auto &result : results) testResult &= cancelResult(result);

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0597", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Console reads and prime lookups survive concurrent configuration updates";
    TestCommonTools::consolePrintTestApiStart(597, testDescr);

    const auto previousCache = std::atomic_load(&mXparser::primesCache);
    const auto smallCache = new_PrimesCache(1000);
    {
        CancelFinally cleanup{[&] {
            mXparser::initPrimesCache(previousCache);
            mXparser::setDefaultConsolePrefix();
        }};
        mXparser::setConsolePrefix(StringPtr{});
        CHECK_THROWS_AS(mXparser::consolePrintln(), std::invalid_argument);
        mXparser::setDefaultConsolePrefix();
        auto publisher = std::async(std::launch::async, [&] {
            for (int i = 0; i < 32; i++) {
                mXparser::initPrimesCache(smallCache);
                mXparser::consolePrintln("cache " + std::to_string(i));
                mXparser::setNoPrimesCache();
            }
            return true;
        });
        auto reader = std::async(std::launch::async, [&] {
            for (int i = 0; i < 32; i++) {
                if (!mXparser::getConsoleOutput() || !NumberTheory::primeTest(static_cast<Long>(997))
                        || NumberTheory::primeTest(static_cast<Long>(999))) return false;
            }
            return true;
        });
        testResult = cancelResult(publisher) && cancelResult(reader)
                && mXparser::getConsoleOutput()->find(UTF("cache 31")) != String::npos;
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0598", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native variadic arguments preserve the original shared ownership";
    TestCommonTools::consolePrintTestApiStart(598, testDescr);

    const auto argument = new_Argument(UTF("x"), 2);
    const auto expression = new_Expression(UTF("2*x+1"), argument.get());
    const auto retained = expression->getArgument(UTF("x"));
    testResult = retained.get() == argument.get() && !retained.owner_before(argument)
            && !argument.owner_before(retained) && expression->calculate() == 5;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0599", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native syntax checker retains its position at end of input";
    TestCommonTools::consolePrintTestApiStart(599, testDescr);

    syntaxchecker::CharStream stream(String(UTF("x")), 1, 1, 8);
    testResult = stream.BeginToken() == UTF('x') && stream.endOfInput()
            && stream.readChar() == 0 && stream.readChar() == 0 && stream.getEndColumn() == 1;
    stream.ReInit(String(), 1, 1, 8);
    testResult &= stream.endOfInput() && stream.BeginToken() == 0 && stream.GetImage().empty();

    const String supplementary = UTF8toUTF16("\xF0\xAA\x80\x80");
    testResult &= syntaxchecker::addUnicodeEscapes(supplementary) == "\\ud868\\udc00";

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0600", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native numeral validation honors an explicitly replaced public pattern";
    TestCommonTools::consolePrintTestApiStart(600, testDescr);

    {
        const auto previous = ParserSymbol::BASE2_REG_EXP;
        CancelFinally restorePattern{[&] { ParserSymbol::BASE2_REG_EXP = previous; }};
        ParserSymbol::BASE2_REG_EXP = S(UTF("bits:[01]+"));
        testResult = NumberTheory::getNumeralSystemBase("bits:101") == 2
                && NumberTheory::getNumeralSystemBase("b2.10") == -1
                && NumberTheory::getNumeralSystemBase("h.1F") == 16;
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0601", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = true;
    std::string testDescr = "Native keyword lookup retains the exported list fields";
    TestCommonTools::consolePrintTestApiStart(601, testDescr);

    using expressionutils::ExpressionUtils;
    const std::array<ListPtr<KeyWordPtr>, 8> lists{
        ExpressionUtils::baseKeyWordsListParUdfUni000, ExpressionUtils::baseKeyWordsListParUdfUni001,
        ExpressionUtils::baseKeyWordsListParUdfUni010, ExpressionUtils::baseKeyWordsListParUdfUni011,
        ExpressionUtils::baseKeyWordsListParUdfUni100, ExpressionUtils::baseKeyWordsListParUdfUni101,
        ExpressionUtils::baseKeyWordsListParUdfUni110, ExpressionUtils::baseKeyWordsListParUdfUni111
    };
    for (unsigned int index = 0; index < lists.size(); index++)
        testResult &= lists[index] != nullptr
                && ExpressionUtils::getBaseKeyWordsList((index & 4u) != 0, (index & 2u) != 0, (index & 1u) != 0) == lists[index];
    {
        CancelFinally restoreList{[&] { ExpressionUtils::baseKeyWordsListParUdfUni000 = lists[0]; }};
        const auto replacement = new_List<KeyWordPtr>();
        ExpressionUtils::baseKeyWordsListParUdfUni000 = replacement;
        testResult &= ExpressionUtils::getBaseKeyWordsList(false, false, false) == replacement;
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0602", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Trusted native archives preserve null expression text and recursive base cases";
    TestCommonTools::consolePrintTestApiStart(602, testDescr);

    {
        SerializationUtils::enableBinarySerializationIamAwareOfSecurityRisks();
        CancelFinally disableSerialization{[] { SerializationUtils::disableBinarySerialization(); }};
        const auto empty = new_Expression(StringPtr{});
        const auto restored = SerializationUtils::deserializeFromBytes<Expression>(SerializationUtils::serializeToBytes(empty));
        testResult = restored != nullptr && SerializationUtils::checkLastOperationWasSuccessful()
                && !restored->checkSyntax() && std::isnan(restored->calculate());
        if (restored != nullptr) {
            restored->setExpressionString(UTF("2+3"));
            testResult &= restored->calculate() == 5;
        }

        const auto recursive = new_RecursiveArgument(UTF("r(n)=r(n-1)+1"));
        recursive->addBaseCase(0, 3);
        const auto restoredRecursive = SerializationUtils::deserializeFromBytes<RecursiveArgument>(
                SerializationUtils::serializeToBytes(recursive));
        testResult &= restoredRecursive != nullptr && SerializationUtils::checkLastOperationWasSuccessful()
                && restoredRecursive->getArgumentValue(2) == 5;
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0603", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Native language resources and keyword descriptions refresh concurrently";
    TestCommonTools::consolePrintTestApiStart(603, testDescr);

    const auto previous = StringModel::getStringResources();
    const auto alternate = new_StringResources();
    {
        CancelFinally restoreResources{[&] { StringModel::setStringResources(previous); }};
        auto publisher = std::async(std::launch::async, [&] {
            for (int i = 0; i < 12; i++) {
                StringModel::setStringResources(alternate);
                StringModel::setStringResources(previous);
            }
            return true;
        });
        auto refresher = std::async(std::launch::async, [] {
            for (int i = 0; i < 12; i++) {
                if (!StringModel::setLanguageSpecificDescriptions() || new_Expression(UTF("1+2"))->calculate() != 3)
                    return false;
            }
            return true;
        });
        testResult = cancelResult(publisher) && cancelResult(refresher);
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0604", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult;
    std::string testDescr = "Definition invalidation resumes across deep chains and branches";
    TestCommonTools::consolePrintTestApiStart(604, testDescr);

    ConstantPtr source = new_Constant(UTF("source"), 2);
    std::vector<ArgumentPtr> chain(5000);
    chain[0] = new_Argument(UTF("layer0"), UTF("source"), source);
    for (std::size_t i = 1; i < chain.size(); i++)
        chain[i] = new_Argument(S("layer" + std::to_string(i))->c_str(), UTF("1"), chain[i - 1]);
    ExpressionPtr terminal = new_Expression(UTF("layer4999"), chain[4999]);
    ExpressionPtr branch = new_Expression(UTF("layer0"), chain[0]);
    ExpressionPtr shared = new_Expression(UTF("1"), chain[4999], chain[0]);
    {
        CancelFinally cleanup{[&] {
            for (std::size_t i = chain.size() - 1; i > 0; i--)
                chain[i]->removeArguments(chain[i - 1]);
            mXparser::setDefaultMaxAllowedDefinitionRecursionDepth();
        }};
        testResult = terminal->calculate() == 1 && branch->calculate() == 2 && shared->calculate() == 1;
        mXparser::setMaxAllowedDefinitionRecursionDepth(1);
        source->setConstantName(UTF("renamed"));
        testResult &= !terminal->getSyntaxStatus() && !branch->getSyntaxStatus() && !shared->getSyntaxStatus()
                && terminal->calculate() == 1 && std::isnan(branch->calculate()) && shared->calculate() == 1;

        mXparser::setDefaultMaxAllowedDefinitionRecursionDepth();
        source->setConstantName(UTF("source"));
        testResult &= !terminal->getSyntaxStatus() && !shared->getSyntaxStatus()
                && terminal->calculate() == 1 && branch->calculate() == 2 && shared->calculate() == 1;
        try {
            terminal->cloneForThreadSafe();
            testResult = false;
        } catch (const std::runtime_error &ex) {
            testResult &= std::string(ex.what()) == "Maximum definition recursion depth exceeded while cloning.";
        }
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0605", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult;
    std::string testDescr = "Definition recursion setting bounds cloning and preserves shared clone identity";
    TestCommonTools::consolePrintTestApiStart(605, testDescr);

    ConstantPtr source = new_Constant(UTF("source"), 2);
    ArgumentPtr left = new_Argument(UTF("left"), UTF("source"), source);
    ArgumentPtr right = new_Argument(UTF("right"), UTF("source"), source);
    ExpressionPtr original = new_Expression(UTF("left+right"), left, right);
    {
        CancelFinally cleanup{[] { mXparser::setDefaultMaxAllowedDefinitionRecursionDepth(); }};
        testResult = mXparser::getMaxAllowedDefinitionRecursionDepth() == 128;
        mXparser::setMaxAllowedDefinitionRecursionDepth(3);
        mXparser::setMaxAllowedDefinitionRecursionDepth(0);
        mXparser::setMaxAllowedDefinitionRecursionDepth(129);
        testResult &= mXparser::getMaxAllowedDefinitionRecursionDepth() == 3;
        try {
            original->cloneForThreadSafe();
            testResult = false;
        } catch (const std::runtime_error &ex) {
            testResult &= std::string(ex.what()) == "Maximum definition recursion depth exceeded while cloning.";
        }
        mXparser::setMaxAllowedDefinitionRecursionDepth(4);
        ExpressionPtr clone = original->cloneForThreadSafe();
        ConstantPtr clonedSource = clone->getArgument(UTF("left"))->getConstant(UTF("source"));
        testResult &= clone->calculate() == 4 && clonedSource != source
                && clonedSource == clone->getArgument(UTF("right"))->getConstant(UTF("source"));
        clonedSource->setConstantValue(3);
        testResult &= clone->calculate() == 6 && original->calculate() == 4;
        mXparser::setDefaultOptions();
        testResult &= mXparser::getMaxAllowedDefinitionRecursionDepth() == 128;
    }

    TestCommonTools::consolePrintTestApiEnd(testResult);
    REQUIRE(testResult);
}

TEST_CASE("testApi0606", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Japanese";
    TestCommonTools::consolePrintTestApiStart(606, testDescr);
    StringResourcesPtr japanese = StringResources::languageJapanese();
    StringModel::setStringResources(japanese);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == japanese && *active->USER_LANGUAGE == UTF("日本語")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("定数の定義にエラーは見つかりませんでした。"))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0607", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Japanese";
    TestCommonTools::consolePrintTestApiStart(607, testDescr);
    StringResourcesPtr japanese = StringResources::bestMatchingLanguage("ja");
    if (*japanese->USER_LANGUAGE == UTF("日本語"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0608", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - ja-JP";
    TestCommonTools::consolePrintTestApiStart(608, testDescr);
    StringResourcesPtr japanese = StringResources::bestMatchingLanguage("ja-JP");
    if (*japanese->USER_LANGUAGE == UTF("日本語"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0609", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Japanese help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(609, testDescr);
    mXparser::changeLanguageTo("ja");
    StringResourcesPtr japanese = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    StringPtr densityHelp = mXparser::getHelpAsMarkdownTable("key=pNor");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*japanese->USER_LANGUAGE == UTF("日本語") && StringUtils::contains(help, UTF("キーワード"))
            && StringUtils::contains(help, UTF("二引数の逆正接")) && StringUtils::contains(constant->getErrorMessage(), UTF("定数の定義"))
            && StringUtils::contains(densityHelp, UTF("確率密度関数"))
            && *japanese->FUNCTION_VARIADIC_CONT_POL == UTF("コンティニュアント多項式")
            && *japanese->FUNCTION_VARIADIC_ARGMIN == UTF("最初に最小値をとる引数の位置（1 始まり）")
            && *japanese->FUNCTION_VARIADIC_ARGMAX == UTF("最初に最大値をとる引数の位置（1 始まり）")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("無効なトークン"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0610", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "Localized help uses the expected mathematical terms and constant diagnostics";
    TestCommonTools::consolePrintTestApiStart(610, testDescr);
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    StringPtr englishMessage = constant->getErrorMessage();
    StringPtr englishSquareRoot = StringModel::getStringResources()->FUNCTION_1_ARG_SQRT;
    mXparser::changeLanguageTo("pl");
    StringResourcesPtr polish = StringModel::getStringResources();
    if (StringUtils::contains(englishMessage, UTF("constant definition")) && *englishSquareRoot == UTF("Square root")
            && *polish->FUNCTION_VARIADIC_CONT_FRAC == UTF("Ułamek łańcuchowy")
            && *polish->FUNCTION_VARIADIC_VAR == UTF("Skorygowana wariancja z próby")
            && StringUtils::contains(new_Constant(UTF("c"), 2)->getErrorMessage(), UTF("definicji stałej")))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0611", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Russian";
    TestCommonTools::consolePrintTestApiStart(611, testDescr);
    StringResourcesPtr russian = StringResources::languageRussian();
    StringModel::setStringResources(russian);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == russian && *active->USER_LANGUAGE == UTF("Русский")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("В определении константы ошибок не обнаружено."))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0612", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Russian";
    TestCommonTools::consolePrintTestApiStart(612, testDescr);
    StringResourcesPtr russian = StringResources::bestMatchingLanguage("ru");
    if (*russian->USER_LANGUAGE == UTF("Русский"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0613", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - ru-RU";
    TestCommonTools::consolePrintTestApiStart(613, testDescr);
    StringResourcesPtr russian = StringResources::bestMatchingLanguage("ru-RU");
    if (*russian->USER_LANGUAGE == UTF("Русский"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0614", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Russian help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(614, testDescr);
    mXparser::changeLanguageTo("ru");
    StringResourcesPtr russian = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*russian->USER_LANGUAGE == UTF("Русский") && StringUtils::contains(help, UTF("Ключевое слово"))
            && StringUtils::contains(help, UTF("Двухаргументный арктангенс")) && StringUtils::contains(constant->getErrorMessage(), UTF("определении константы"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("Многочлен-континуант"))
            && *russian->FUNCTION_VARIADIC_ARGMIN == UTF("Позиция первого минимума (нумерация с 1)")
            && *russian->FUNCTION_VARIADIC_ARGMAX == UTF("Позиция первого максимума (нумерация с 1)")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("Недопустимый токен"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0615", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Turkish";
    TestCommonTools::consolePrintTestApiStart(615, testDescr);
    StringResourcesPtr turkish = StringResources::languageTurkish();
    StringModel::setStringResources(turkish);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == turkish && *active->USER_LANGUAGE == UTF("Türkçe")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("Sabit tanımında hata bulunmadı."))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0616", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Turkish";
    TestCommonTools::consolePrintTestApiStart(616, testDescr);
    StringResourcesPtr turkish = StringResources::bestMatchingLanguage("tr");
    if (*turkish->USER_LANGUAGE == UTF("Türkçe"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0617", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - tr-TR";
    TestCommonTools::consolePrintTestApiStart(617, testDescr);
    StringResourcesPtr turkish = StringResources::bestMatchingLanguage("tr-TR");
    if (*turkish->USER_LANGUAGE == UTF("Türkçe"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0618", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Turkish help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(618, testDescr);
    mXparser::changeLanguageTo("tr");
    StringResourcesPtr turkish = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*turkish->USER_LANGUAGE == UTF("Türkçe") && StringUtils::contains(help, UTF("Anahtar sözcük"))
            && StringUtils::contains(help, UTF("İki argümanlı arktanjant")) && StringUtils::contains(constant->getErrorMessage(), UTF("Sabit tanımında"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("Sürekli kesrin pay polinomu (continuant)"))
            && *turkish->FUNCTION_VARIADIC_ARGMIN == UTF("En küçük değerin ilk konumu (1'den başlayarak)")
            && *turkish->FUNCTION_VARIADIC_ARGMAX == UTF("En büyük değerin ilk konumu (1'den başlayarak)")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("Geçersiz belirteç"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0619", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Korean";
    TestCommonTools::consolePrintTestApiStart(619, testDescr);
    StringResourcesPtr korean = StringResources::languageKorean();
    StringModel::setStringResources(korean);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == korean && *active->USER_LANGUAGE == UTF("한국어")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("상수 정의에서 오류가 발견되지 않았습니다."))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0620", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Korean";
    TestCommonTools::consolePrintTestApiStart(620, testDescr);
    StringResourcesPtr korean = StringResources::bestMatchingLanguage("ko");
    if (*korean->USER_LANGUAGE == UTF("한국어"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0621", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - ko-KR";
    TestCommonTools::consolePrintTestApiStart(621, testDescr);
    StringResourcesPtr korean = StringResources::bestMatchingLanguage("ko-KR");
    if (*korean->USER_LANGUAGE == UTF("한국어"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0622", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Korean help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(622, testDescr);
    mXparser::changeLanguageTo("ko");
    StringResourcesPtr korean = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*korean->USER_LANGUAGE == UTF("한국어") && StringUtils::contains(help, UTF("키워드"))
            && StringUtils::contains(help, UTF("두 인수의 아크탄젠트")) && StringUtils::contains(constant->getErrorMessage(), UTF("상수 정의"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("연분수의 분자 다항식(continuant)"))
            && *korean->FUNCTION_VARIADIC_ARGMIN == UTF("최솟값이 처음 나타나는 인수의 위치(1부터 시작)")
            && *korean->FUNCTION_VARIADIC_ARGMAX == UTF("최댓값이 처음 나타나는 인수의 위치(1부터 시작)")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("잘못된 토큰입니다"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0623", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Czech";
    TestCommonTools::consolePrintTestApiStart(623, testDescr);
    StringResourcesPtr czech = StringResources::languageCzech();
    StringModel::setStringResources(czech);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == czech && *active->USER_LANGUAGE == UTF("Čeština")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("V definici konstanty nebyly zjištěny žádné chyby."))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0624", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Czech";
    TestCommonTools::consolePrintTestApiStart(624, testDescr);
    StringResourcesPtr czech = StringResources::bestMatchingLanguage("cs");
    if (*czech->USER_LANGUAGE == UTF("Čeština"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0625", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - cs-CZ";
    TestCommonTools::consolePrintTestApiStart(625, testDescr);
    StringResourcesPtr czech = StringResources::bestMatchingLanguage("cs-CZ");
    if (*czech->USER_LANGUAGE == UTF("Čeština"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0626", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Czech help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(626, testDescr);
    mXparser::changeLanguageTo("cs");
    StringResourcesPtr czech = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*czech->USER_LANGUAGE == UTF("Čeština") && StringUtils::contains(help, UTF("Klíčové slovo"))
            && StringUtils::contains(help, UTF("Dvouargumentový arkus tangens")) && StringUtils::contains(constant->getErrorMessage(), UTF("definici konstanty"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("Polynom v čitateli řetězového zlomku (kontinuant)"))
            && *czech->FUNCTION_VARIADIC_ARGMIN == UTF("Pozice prvního výskytu minima (číslováno od 1)")
            && *czech->FUNCTION_VARIADIC_ARGMAX == UTF("Pozice prvního výskytu maxima (číslováno od 1)")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("Neplatný token"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0627", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Ukrainian";
    TestCommonTools::consolePrintTestApiStart(627, testDescr);
    StringResourcesPtr ukrainian = StringResources::languageUkrainian();
    StringModel::setStringResources(ukrainian);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == ukrainian && *active->USER_LANGUAGE == UTF("Українська")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("У визначенні сталої помилок не виявлено."))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0628", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Ukrainian";
    TestCommonTools::consolePrintTestApiStart(628, testDescr);
    StringResourcesPtr ukrainian = StringResources::bestMatchingLanguage("uk");
    if (*ukrainian->USER_LANGUAGE == UTF("Українська"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0629", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - uk-UA";
    TestCommonTools::consolePrintTestApiStart(629, testDescr);
    StringResourcesPtr ukrainian = StringResources::bestMatchingLanguage("uk-UA");
    if (*ukrainian->USER_LANGUAGE == UTF("Українська"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0630", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Ukrainian help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(630, testDescr);
    mXparser::changeLanguageTo("uk");
    StringResourcesPtr ukrainian = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*ukrainian->USER_LANGUAGE == UTF("Українська") && StringUtils::contains(help, UTF("Ключове слово"))
            && StringUtils::contains(help, UTF("Арктангенс двох аргументів")) && StringUtils::contains(constant->getErrorMessage(), UTF("визначенні сталої"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("Многочлен у чисельнику ланцюгового дробу (континуант)"))
            && *ukrainian->FUNCTION_VARIADIC_ARGMIN == UTF("Позиція першого входження мінімуму (нумерація від 1)")
            && *ukrainian->FUNCTION_VARIADIC_ARGMAX == UTF("Позиція першого входження максимуму (нумерація від 1)")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("Неприпустимий токен"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0631", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Arabic";
    TestCommonTools::consolePrintTestApiStart(631, testDescr);
    StringResourcesPtr arabic = StringResources::languageArabic();
    StringModel::setStringResources(arabic);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == arabic && *active->USER_LANGUAGE == UTF("العربية")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("لم تُكتشف أخطاء في تعريف الثابت."))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0632", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Arabic";
    TestCommonTools::consolePrintTestApiStart(632, testDescr);
    StringResourcesPtr arabic = StringResources::bestMatchingLanguage("ar");
    if (*arabic->USER_LANGUAGE == UTF("العربية"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0633", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - ar-SA";
    TestCommonTools::consolePrintTestApiStart(633, testDescr);
    StringResourcesPtr arabic = StringResources::bestMatchingLanguage("ar-SA");
    if (*arabic->USER_LANGUAGE == UTF("العربية"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0634", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Arabic help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(634, testDescr);
    mXparser::changeLanguageTo("ar");
    StringResourcesPtr arabic = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*arabic->USER_LANGUAGE == UTF("العربية") && StringUtils::contains(help, UTF("الكلمة المفتاحية"))
            && StringUtils::contains(help, UTF("قوس الظل بوسيطين")) && StringUtils::contains(constant->getErrorMessage(), UTF("تعريف الثابت"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("كثير الحدود في بسط الكسر المستمر (continuant)"))
            && *arabic->FUNCTION_VARIADIC_ARGMIN == UTF("موضع أول ظهور لأصغر قيمة (يبدأ الترقيم من 1)")
            && *arabic->FUNCTION_VARIADIC_ARGMAX == UTF("موضع أول ظهور لأكبر قيمة (يبدأ الترقيم من 1)")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("وحدة معجمية غير صالحة"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0635", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Dutch";
    TestCommonTools::consolePrintTestApiStart(635, testDescr);
    StringResourcesPtr dutch = StringResources::languageDutch();
    StringModel::setStringResources(dutch);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == dutch && *active->USER_LANGUAGE == UTF("Nederlands")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("Geen fouten gevonden in de definitie van de constante."))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0636", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Dutch";
    TestCommonTools::consolePrintTestApiStart(636, testDescr);
    StringResourcesPtr dutch = StringResources::bestMatchingLanguage("nl");
    if (*dutch->USER_LANGUAGE == UTF("Nederlands"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0637", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - nl-NL and nl-BE";
    TestCommonTools::consolePrintTestApiStart(637, testDescr);
    StringResourcesPtr netherlandsDutch = StringResources::bestMatchingLanguage("nl-NL");
    StringResourcesPtr belgianDutch = StringResources::bestMatchingLanguage("nl-BE");
    if (*netherlandsDutch->USER_LANGUAGE == UTF("Nederlands")
            && *belgianDutch->USER_LANGUAGE == UTF("Nederlands"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0638", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Dutch help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(638, testDescr);
    mXparser::changeLanguageTo("nl");
    StringResourcesPtr dutch = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*dutch->USER_LANGUAGE == UTF("Nederlands") && StringUtils::contains(help, UTF("Trefwoord"))
            && StringUtils::contains(help, UTF("Arctangens met twee argumenten")) && StringUtils::contains(constant->getErrorMessage(), UTF("definitie van de constante"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("Polynoom in de teller van een kettingbreuk (continuant)"))
            && *dutch->FUNCTION_VARIADIC_ARGMIN == UTF("Positie van het eerste voorkomen van het minimum (geteld vanaf 1)")
            && *dutch->FUNCTION_VARIADIC_ARGMAX == UTF("Positie van het eerste voorkomen van het maximum (geteld vanaf 1)")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("Ongeldig token"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0639", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Indonesian";
    TestCommonTools::consolePrintTestApiStart(639, testDescr);
    StringResourcesPtr indonesian = StringResources::languageIndonesian();
    StringModel::setStringResources(indonesian);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == indonesian && *active->USER_LANGUAGE == UTF("Bahasa Indonesia")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("Tidak ditemukan kesalahan pada definisi konstanta."))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0640", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - id and legacy in";
    TestCommonTools::consolePrintTestApiStart(640, testDescr);
    StringResourcesPtr indonesian = StringResources::bestMatchingLanguage("id");
    StringResourcesPtr legacy = StringResources::bestMatchingLanguage("in");
    if (*indonesian->USER_LANGUAGE == UTF("Bahasa Indonesia")
            && *legacy->USER_LANGUAGE == UTF("Bahasa Indonesia"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0641", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - id-ID";
    TestCommonTools::consolePrintTestApiStart(641, testDescr);
    StringResourcesPtr indonesian = StringResources::bestMatchingLanguage("id-ID");
    if (*indonesian->USER_LANGUAGE == UTF("Bahasa Indonesia"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0642", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Indonesian help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(642, testDescr);
    mXparser::changeLanguageTo("id");
    StringResourcesPtr indonesian = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*indonesian->USER_LANGUAGE == UTF("Bahasa Indonesia") && StringUtils::contains(help, UTF("Kata kunci"))
            && StringUtils::contains(help, UTF("Arkus tangen dua argumen")) && StringUtils::contains(constant->getErrorMessage(), UTF("definisi konstanta"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("Polinomial pembilang pecahan berlanjut (continuant)"))
            && *indonesian->FUNCTION_VARIADIC_ARGMIN == UTF("Posisi kemunculan pertama nilai minimum (dihitung dari 1)")
            && *indonesian->FUNCTION_VARIADIC_ARGMAX == UTF("Posisi kemunculan pertama nilai maksimum (dihitung dari 1)")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("Token tidak valid"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0643", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Vietnamese";
    TestCommonTools::consolePrintTestApiStart(643, testDescr);
    StringResourcesPtr vietnamese = StringResources::languageVietnamese();
    StringModel::setStringResources(vietnamese);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == vietnamese && *active->USER_LANGUAGE == UTF("Tiếng Việt")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("Không phát hiện lỗi trong định nghĩa hằng số."))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0644", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Vietnamese";
    TestCommonTools::consolePrintTestApiStart(644, testDescr);
    StringResourcesPtr vietnamese = StringResources::bestMatchingLanguage("vi");
    if (*vietnamese->USER_LANGUAGE == UTF("Tiếng Việt"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0645", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - vi-VN";
    TestCommonTools::consolePrintTestApiStart(645, testDescr);
    StringResourcesPtr vietnamese = StringResources::bestMatchingLanguage("vi-VN");
    if (*vietnamese->USER_LANGUAGE == UTF("Tiếng Việt"))
        testResult = true;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0646", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Vietnamese help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(646, testDescr);
    mXparser::changeLanguageTo("vi");
    StringResourcesPtr vietnamese = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*vietnamese->USER_LANGUAGE == UTF("Tiếng Việt") && StringUtils::contains(help, UTF("Từ khóa"))
            && StringUtils::contains(help, UTF("Hàm arctan hai đối số")) && StringUtils::contains(constant->getErrorMessage(), UTF("định nghĩa hằng số"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("Đa thức tử số của liên phân số (continuant)"))
            && *vietnamese->FUNCTION_VARIADIC_ARGMIN == UTF("Vị trí xuất hiện đầu tiên của giá trị nhỏ nhất (đếm từ 1)")
            && *vietnamese->FUNCTION_VARIADIC_ARGMAX == UTF("Vị trí xuất hiện đầu tiên của giá trị lớn nhất (đếm từ 1)")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("Token không hợp lệ"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0647", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - Traditional Chinese";
    TestCommonTools::consolePrintTestApiStart(647, testDescr);
    StringResourcesPtr traditional = StringResources::languageChineseTraditional();
    StringModel::setStringResources(traditional);
    StringResourcesPtr active = StringModel::getStringResources();
    if (active == traditional && *active->USER_LANGUAGE == UTF("繁體中文")
            && *active->NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION == UTF("常數定義未發現錯誤。"))
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0648", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(String) - Chinese scripts and regions";
    TestCommonTools::consolePrintTestApiStart(648, testDescr);
    std::vector<std::string> languageCodes = {"zh", "zh-Hans", "zh-Hant", "zh-hant", "zh-TW", "zh-HK", "zh-MO",
                "zh-CN", "zh-SG", "zh-Hans-HK", "zh-Hant-CN", "zh-Unknown"};
    String simplified = *StringResources::languageChinese()->USER_LANGUAGE;
    String traditional = UTF("繁體中文");
    std::vector<String> expected = {simplified, simplified, traditional, traditional, traditional, traditional, traditional,
                simplified, simplified, simplified, traditional, UTF("English")};
    testResult = true;
    for (std::size_t i = 0; i < languageCodes.size(); i++) {
        if (*StringResources::bestMatchingLanguage(languageCodes[i])->USER_LANGUAGE != expected[i]) {
            testResult = false;
            break;
        }
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0649", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "StringResources - BestMatchingLanguage(Locale) - Chinese scripts and regions";
    TestCommonTools::consolePrintTestApiStart(649, testDescr);
    std::vector<std::string> languageTags = {"zh", "zh-TW", "zh-HK", "zh-MO", "zh-CN", "zh-SG", "zh-Hans-HK", "zh-Hant-CN", "zh-US"};
    String simplified = *StringResources::languageChinese()->USER_LANGUAGE;
    String traditional = UTF("繁體中文");
    std::vector<String> expected = {simplified, traditional, traditional, traditional, simplified, simplified, simplified,
                traditional, simplified};
    testResult = true;
    for (std::size_t i = 0; i < languageTags.size(); i++) {
        const std::string &locale = languageTags[i];
        if (*StringResources::bestMatchingLanguage(locale)->USER_LANGUAGE != expected[i]) {
            testResult = false;
            break;
        }
    }
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0650", "[API]") {
    TestCommonTools::testApiSettingsInit();
    bool testResult = false;
    std::string testDescr = "mXparser - changeLanguageTo(String) - Traditional Chinese help and diagnostics";
    TestCommonTools::consolePrintTestApiStart(650, testDescr);
    mXparser::changeLanguageTo("zh-Hant");
    StringResourcesPtr traditional = StringModel::getStringResources();
    StringPtr help = mXparser::getHelpAsHtmlTable("atan2");
    ConstantPtr constant = new_Constant(UTF("c"), 2);
    ExpressionPtr malformed = new_Expression(UTF("unknownName+1"));
    if (*traditional->USER_LANGUAGE == UTF("繁體中文") && StringUtils::contains(help, UTF("關鍵字"))
            && StringUtils::contains(help, UTF("雙引數反正切函數")) && StringUtils::contains(constant->getErrorMessage(), UTF("常數定義未發現錯誤"))
            && StringUtils::contains(mXparser::getHelpAsMarkdownTable("ConPol"), UTF("連分數的分子多項式（continuant）"))
            && *traditional->FUNCTION_VARIADIC_ARGMIN == UTF("最小值首次出現的位置（從 1 起算）")
            && *traditional->FUNCTION_VARIADIC_ARGMAX == UTF("最大值首次出現的位置（從 1 起算）")
            && !malformed->checkSyntax() && StringUtils::contains(malformed->getErrorMessage(), UTF("詞元無效。"))
            && new_Expression(UTF("2+3"))->calculate() == 5.0)
        testResult = true;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0651", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "mXparser - original translations preserve mathematical meaning in composed help";
    TestCommonTools::consolePrintTestApiStart(651, testDescr);
    mXparser::changeLanguageTo("fr");
    StringPtr booleanHelp = mXparser::getHelpAsMarkdownTable("key=[false]");
    mXparser::changeLanguageTo("pl");
    StringPtr prefixHelp = mXparser::getHelpAsMarkdownTable("key=[T]");
    StringPtr zettaHelp = mXparser::getHelpAsMarkdownTable("key=[Z]");
    CalcStepsRegisterPtr steps = new_CalcStepsRegister();
    new_Expression(UTF("2+3"))->calculate(steps);
    StringPtr stepReport = steps->toString();
    mXparser::changeLanguageTo("en");
    StringPtr densityHelp = mXparser::getHelpAsMarkdownTable("key=pNor");
    bool testResult = StringUtils::contains(booleanHelp, UTF("Booléen Faux représenté par 0"))
            && StringUtils::contains(prefixHelp, UTF("Bilion / Tera")) && StringUtils::contains(prefixHelp, UTF("10¹²"))
            && StringUtils::contains(zettaHelp, UTF("Tryliard / Zetta")) && StringUtils::contains(zettaHelp, UTF("10²¹"))
            && StringUtils::startsWith(stepReport, UTF("Rejestr kroków obliczeń: Wyrażenie 2+3"))
            && StringUtils::contains(densityHelp, UTF("Probability density function"));
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0652", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "StringResources and mXparser select translations for language tags";
    TestCommonTools::consolePrintTestApiStart(652, testDescr);
    String spanish = *StringResources::languageSpanish()->USER_LANGUAGE;
    String polish = *StringResources::languagePolish()->USER_LANGUAGE;
    String german = *StringResources::languageGerman()->USER_LANGUAGE;
    String simplified = *StringResources::languageChinese()->USER_LANGUAGE;
    String traditional = *StringResources::languageChineseTraditional()->USER_LANGUAGE;
    String ukrainian = *StringResources::languageUkrainian()->USER_LANGUAGE;
    std::vector<std::string> tags = {"es-419", "ES_419", "pl-Latn-PL", "de-DE-u-co-phonebk", "zh_Hant_CN", "zh-Hans-HK",
                "zh-US", "zh-Unknown", "UK-UA", "UK", "xx-DE", "es--419", "es-419,fr"};
    std::vector<String> expected = {spanish, spanish, polish, german, traditional, simplified,
                simplified, UTF("English"), ukrainian, UTF("English"), UTF("English"), UTF("English"), UTF("English")};
    bool testResult = true;
    for (std::size_t i = 0; i < tags.size(); i++) {
        if (*StringResources::bestMatchingLanguage(tags[i])->USER_LANGUAGE != expected[i]) {
            testResult = false;
            break;
        }
    }
    mXparser::changeLanguageTo("es-419");
    testResult = testResult && *StringModel::getStringResources()->USER_LANGUAGE == spanish;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

#if defined(__unix__) && !defined(__APPLE__) && !defined(__EMSCRIPTEN__)
TEST_CASE("testApi0653", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "mXparser - explicit language selection reads the current locale";
    TestCommonTools::consolePrintTestApiStart(653, testDescr);
    const char* previous = std::getenv("LC_ALL");
    bool hadPrevious = previous != nullptr;
    std::string previousValue = hadPrevious ? previous : "";
    auto restoreLocale = [&]() {
        return (hadPrevious ? ::setenv("LC_ALL", previousValue.c_str(), 1) : ::unsetenv("LC_ALL")) == 0;
    };
    mXparser::disableSelectBestMatchingLanguage();
    bool testResult;
    try {
        bool spanishLocaleSet = ::setenv("LC_ALL", "es-419", 1) == 0;
        mXparser::changeLanguageToBestMatching();
        String spanish = *StringModel::getStringResources()->USER_LANGUAGE;
        bool traditionalLocaleSet = ::setenv("LC_ALL", "zh-Hant-HK", 1) == 0;
        mXparser::changeLanguageToBestMatching();
        String traditional = *StringModel::getStringResources()->USER_LANGUAGE;
        testResult = spanishLocaleSet && traditionalLocaleSet
                && spanish == *StringResources::languageSpanish()->USER_LANGUAGE
                && traditional == *StringResources::languageChineseTraditional()->USER_LANGUAGE
                && !mXparser::checkIfSelectBestMatchingLanguage();
    } catch (...) {
        restoreLocale();
        StringModel::setDefaultStringResources();
        throw;
    }
    testResult = restoreLocale() && testResult;
    StringModel::setDefaultStringResources();
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}
#endif

TEST_CASE("testApi0654", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Expression keywords exclude unnamed definitions without shifting valid definitions";
    TestCommonTools::consolePrintTestApiStart(654, testDescr);

    ExpressionPtr expression = new_Expression(UTF("freeValue+baseValue+doubleIt(4)"),
            new_Argument(UTF(""), 0.0), new_Argument(UTF("freeValue"), 2.0),
            new_Constant(UTF(""), 0.0), new_Constant(UTF("baseValue"), 3.0),
            new_Function(UTF(""), UTF("t"), UTF("t")), new_Function(UTF("doubleIt"), UTF("2*t"), UTF("t")));
    const ListPtr<KeyWordPtr> keywords = expression->getKeyWords();
    bool testResult = true;
    for (const KeyWordPtr& keyword : *keywords)
        testResult &= !keyword->wordString->empty();
    testResult = testResult && expression->checkSyntax() && expression->calculate() == 13;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0656", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "LaTeX import preserves equality after a factorial";
    TestCommonTools::consolePrintTestApiStart(656, testDescr);

    ExpressionPtr nestedFactorial = latexImport(Text(UTF("2+3! = 10")));
    ExpressionPtr directFactorial = latexImport(Text(UTF("3! = 6")));
    ExpressionPtr plainEquality = latexImport(Text(UTF("2+3 = 5")));
    bool testResult = nestedFactorial->calculate() == 0
            && directFactorial->calculate() == 1 && plainEquality->calculate() == 1;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0657", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Localized number help leaves identifier parsing independent of language";
    TestCommonTools::consolePrintTestApiStart(657, testDescr);

    mXparser::changeLanguageTo("de");
    ArgumentPtr argument = new_Argument(UTF("basisZahlenliteral = 3"));
    bool testResult = *argument->getArgumentName() == UTF("basisZahlenliteral")
            && argument->getArgumentValue() == 3
            && new_Expression(UTF("basisZahlenliteral+2.5"), argument)->calculate() == 5.5
            && mXparser::getHelpAsMarkdownTable("key=Zahlenliteral")->find(UTF("Zahlenliteral")) != String::npos;
    StringModel::setDefaultStringResources();

    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0659", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Variadic parameter indices are checked before indexing";
    TestCommonTools::consolePrintTestApiStart(659, testDescr);

    FunctionPtr last = new_Function(UTF("pickLast(...) = par(-1)"));
    FunctionPtr outside = new_Function(UTF("outside(...) = par(-2147483648)"));
    bool testResult = last->calculate(4, 8) == 8
            && Double::isNaN(outside->calculate(4, 8))
            && outside->getErrorMessage()->find(*StringModel::getStringResources()->EXCEPTION) == String::npos;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0660", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "MathJSON escapes object keys in nested diagnostic paths";
    TestCommonTools::consolePrintTestApiStart(660, testDescr);

    auto rejected = MathJSON::importExpression("{\"part/~\":[2,]}");
    auto error = rejected->getError();
    bool testResult = mathJsonError(rejected, L"INVALID_JSON")
            && mathJsonEqual(L"/part~1~0/1", error->getPath()) && error->getOffset() == 13;

    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0661", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "A long flat MathJSON sum round-trips";
    TestCommonTools::consolePrintTestApiStart(661, testDescr);

    String text = UTF("1");
    for (int i = 1; i < 2800; i++) text += UTF("+1");
    auto exported = MathJSON::exportExpressionWithDiagnostics(new_Expression(text));
    auto imported = exported->isSuccess() ? MathJSON::importExpression(exported->getValue()) : nullptr;
    bool testResult = imported != nullptr && imported->isSuccess()
            && imported->getValue()->calculate() == 2800
            && mathJsonEqual(*exported->getValue(), MathJSON::exportExpressionWithDiagnostics(imported->getValue())->getValue());

    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0662", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Long expressions use the work limit before grammar checking";
    TestCommonTools::consolePrintTestApiStart(662, testDescr);

    String text = UTF("1");
    for (int i = 0; i < 160; i++) text += UTF("+1");
    int previousWork = mXparser::getMaxAllowedEvaluationWork();
    mXparser::setMaxAllowedEvaluationWork(256);
    String incompleteText = text + UTF("+(");
    ExpressionPtr incomplete = new_Expression(incompleteText);
    bool testResult = !incomplete->checkSyntax() && incomplete->getErrorMessage()->find(
            *StringModel::getStringResources()->EVALUATION_WORK_LIMIT_EXCEEDED) != String::npos;
    mXparser::setMaxAllowedEvaluationWork(previousWork);
    testResult = testResult && new_Expression(text)->calculate() == 161;
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0664", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Hypergeometric series converges for positive arguments inside the unit disk";
    TestCommonTools::consolePrintTestApiStart(664, testDescr);
    bool testResult = true;
    for (double z : {-0.75, 0.25, 0.5, 0.75}) {
        // 2F1(1,1;2;z) = -ln(1-z)/z.
        double expected = -std::log1p(-z) / z;
        for (int iterations : {60, 160}) {
            double tolerance = iterations == 60 ? 1e-8 : 1e-12;
            double actual = SpecialFunctions::hypergeometricF(1, 1, 2, z, iterations, 1e-14);
            if (!(std::abs(actual - expected) <= tolerance)) {
                mXparser::consolePrintln("z=" + std::to_string(z) + ", iterations=" + std::to_string(iterations)
                        + ", expected=" + std::to_string(expected) + ", actual=" + std::to_string(actual));
                testResult = false;
            }
        }
    }
    // For b=30.5, 2F1(1,b;2;z) = ((1-z)^(1-b)-1)/((b-1)*z).
    for (double z : {0.5, 0.6, 0.7}) {
        double expected = (std::pow(1 - z, -29.5) - 1) / (29.5 * z);
        double actual = SpecialFunctions::hypergeometricF(1, 30.5, 2, z, 60, 1e-14);
        if (!(std::abs(actual - expected) <= 1e-10 * std::abs(expected))) {
            mXparser::consolePrintln("b=30.5, z=" + std::to_string(z) + ", expected=" + std::to_string(expected)
                    + ", actual=" + std::to_string(actual));
            testResult = false;
        }
    }
    // At z=3/4, 2F1(1,3/2;2;z) = 2*((1-z)^(-1/2)-1)/z = 8/3.
    for (int iterations : {60, 160}) {
        double expected = 8.0 / 3;
        double tolerance = iterations == 60 ? 1e-8 : 1e-12;
        double actual = SpecialFunctions::hypergeometricF(1, 1.5, 2, 0.75, iterations, 1e-14);
        if (!(std::abs(actual - expected) <= tolerance)) {
            mXparser::consolePrintln("b=1.5, z=0.75, iterations=" + std::to_string(iterations)
                    + ", expected=" + std::to_string(expected) + ", actual=" + std::to_string(actual));
            testResult = false;
        }
    }
    // Large b outside the new branch must keep the accuracy of the positive Pfaff terms.
    double largeBReference = (std::pow(2, 59.5) - 1) / (59.5 / 2);
    double largeBValue = SpecialFunctions::hypergeometricF(1, 60.5, 2, 0.5, 60, 1e-14);
    if (!(std::abs(largeBValue - largeBReference) <= 1e-12 * std::abs(largeBReference))) {
        mXparser::consolePrintln("b=60.5, z=0.5, expected=" + std::to_string(largeBReference)
                + ", actual=" + std::to_string(largeBValue));
        testResult = false;
    }
    // A short terminating Pfaff series stays accurate near 1 with the same iteration limit.
    double z = 0.99;
    double distance = 1 - z;
    const double expected[] = {1 / distance, (1 - z / 2) / (distance * distance), 1 - 3 * z + 2 * z * z};
    const double parameters[][2] = {{1, 2}, {1, 3}, {-2, 3}};
    for (std::size_t i = 0; i < std::size(parameters); i++) {
        double a = parameters[i][0];
        double b = parameters[i][1];
        double actual = SpecialFunctions::hypergeometricF(a, b, 2, z, 60, 1e-14);
        if (!(std::abs(actual - expected[i]) <= 1e-12 * std::max(1.0, std::abs(expected[i])))) {
            mXparser::consolePrintln("a=" + std::to_string(a) + ", b=" + std::to_string(b) + ", z=" + std::to_string(z)
                    + ", expected=" + std::to_string(expected[i]) + ", actual=" + std::to_string(actual));
            testResult = false;
        }
    }
    mXparser::cancelCurrentCalculation();
    double cancelled = SpecialFunctions::hypergeometricF(1, 1, 2, 0.75, 60, 1e-14);
    mXparser::resetCancelCurrentCalculationFlag();
    testResult &= Double::isNaN(cancelled);
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0665", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Hypergeometric Euler exponent retains the small difference in either argument order";
    TestCommonTools::consolePrintTestApiStart(665, testDescr);
    double c = 1e16;
    // The exact value lies in [64 - 1152/c, 64]. Allow finite-series and rounding error.
    double first = SpecialFunctions::hypergeometricF(3, c - 2, c, 0.75, 220, 1e-14);
    double second = SpecialFunctions::hypergeometricF(c - 2, 3, c, 0.75, 220, 1e-14);
    bool testResult = std::abs(first - 64) <= 1e-12 && std::abs(second - 64) <= 1e-12;
    std::ostringstream result;
    result << "Expected approximately 64 in both orders, got " << first << " and " << second;
    mXparser::consolePrintln(result.str());
    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}

TEST_CASE("testApi0666", "[API]") {
    TestCommonTools::testApiSettingsInit();
    std::string testDescr = "Prime cache flags across byte and sieve block boundaries";
    TestCommonTools::consolePrintTestApiStart(666, testDescr);

    bool testResult = true;
    auto previousCache = mXparser::primesCache;
    try {
        for (int limit : {7, 8, 63, 64, 65553}) {
            auto cache = new_PrimesCache(limit);
            testResult &= cache->isInitSuccessful() && cache->getCacheStatus() == PrimesCache::CACHING_FINISHED
                    && cache->getMaxNumInCache() == limit
                    && cache->primeTest(-1) == PrimesCache::IS_NOT_PRIME
                    && cache->primeTest(limit + 1) == PrimesCache::NOT_IN_CACHE;
            int expectedCount = 0;
            for (int n = 0; n <= limit; n++) {
                bool prime = n >= 2;
                for (int divisor = 2; prime && divisor * divisor <= n; divisor++)
                    prime = n % divisor != 0;
                if (prime) expectedCount++;
                testResult &= cache->primeTest(n) == (prime ? PrimesCache::IS_PRIME : PrimesCache::IS_NOT_PRIME);
            }
            testResult &= cache->getNumberOfPrimes() == expectedCount;
            if (limit == 65553) {
                mXparser::initPrimesCache(cache);
                testResult &= NumberTheory::primeTest(CAST_LONG(65537)) && !NumberTheory::primeTest(CAST_LONG(4295098369LL));
            }
        }
    } catch (...) {
        mXparser::initPrimesCache(previousCache);
        throw;
    }
    mXparser::initPrimesCache(previousCache);

    TestCommonTools::consolePrintTestApiEnd(testResult);
    CHECK(testResult);
}
