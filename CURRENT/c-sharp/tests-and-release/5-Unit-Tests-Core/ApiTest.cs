/*
 * @(#)ApiTest.cs        6.2.0    2026-12-05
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

using Sc = org.mariuszgromada.math.mxparser.syntaxchecker;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using org.mariuszgromada.math.mxparser.mathcollection;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser.test {
	/**
	 * Unit tests covering API
	 *
	 * @author         <b>Mariusz Gromada</b><br>
	 *                 <a href="https://mathparser.org" target="_blank">MathParser.org - mXparser project page</a><br>
	 *                 <a href="https://github.com/mariuszgromada/MathParser.org-mXparser" target="_blank">mXparser on GitHub</a><br>
	 *                 <a href="https://payhip.com/INFIMA" target="_blank">INFIMA place to purchase a commercial MathParser.org-mXparser software license</a><br>
	 *                 <a href="mailto:info@mathparser.org">info@mathparser.org</a><br>
	 *                 <a href="https://scalarmath.org/" target="_blank">ScalarMath.org - a powerful math engine and math scripting language</a><br>
	 *                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.lite" target="_blank">Scalar Lite</a><br>
	 *                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.pro" target="_blank">Scalar Pro</a><br>
	 *                 <a href="https://mathspace.pl" target="_blank">MathSpace.pl</a><br>
	 *
	 * @version        6.2.0
	 *
	 */
	[TestClass]
    public class ApiTest {
		[TestMethod]
		public void testApi0000() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Expression(), getExpressionString()";
			TestCommonTools.consolePrintTestApiStart(0, testDescr);
			Expression e = new Expression();
			if (e.getExpressionString().Equals("")
			&& e.getArgumentsNumber() == 0
			&& e.getConstantsNumber() == 0
			&& e.getFunctionsNumber() == 0)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0001() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getExpressionString(), getArgumentsNumber()";
			TestCommonTools.consolePrintTestApiStart(1, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Expression e = new Expression("a1+c2", a1, a2, a3, a4, a5);
			if (e.getExpressionString().Equals("a1+c2")
			&& e.getArgumentsNumber() == 5
			&& e.getConstantsNumber() == 0
			&& e.getFunctionsNumber() == 0)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0002() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getExpressionString(), getArgumentsNumber(), getFunctionsNumber()";
			TestCommonTools.consolePrintTestApiStart(2, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Function f4 = new Function("f4","4","x");
			Function f3 = new Function("f3","3","x");
			Function f2 = new Function("f2","2","x");
			Function f1 = new Function("f1","1","x");
			Expression e = new Expression("a1+c2", a1, f1, a2, f2, a3, a4, f3, a5, f4);
			if (e.getExpressionString().Equals("a1+c2")
			&& e.getArgumentsNumber() == 5
			&& e.getConstantsNumber() == 0
			&& e.getFunctionsNumber() == 4)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0003() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getExpressionString(), getArgumentsNumber(), getFunctionsNumber()";
			TestCommonTools.consolePrintTestApiStart(3, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Function f4 = new Function("f4","4","x");
			Function f3 = new Function("f3","3","x");
			Function f2 = new Function("f2","2","x");
			Function f1 = new Function("f1","1","x");
			Constant c5 = new Constant("c5",5);
			Constant c2 = new Constant("c2",2);
			Constant c1 = new Constant("c1",1);
			Expression e = new Expression("a1+c2", a1, a2, c1, c2, a3, a4, c5, a5, f1, f2, f3, f4);
			if (e.getExpressionString().Equals("a1+c2")
			&& e.getArgumentsNumber() == 5
			&& e.getConstantsNumber() == 3
			&& e.getFunctionsNumber() == 4)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0004() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "setExpressionString(), getExpressionString(), clearExpressionString()";
			TestCommonTools.consolePrintTestApiStart(4, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Function f4 = new Function("f4","4","x");
			Function f3 = new Function("f3","3","x");
			Function f2 = new Function("f2","2","x");
			Function f1 = new Function("f1","1","x");
			Constant c5 = new Constant("c5",5);
			Constant c2 = new Constant("c2",2);
			Constant c1 = new Constant("c1",1);
			Expression e = new Expression("a1+c2", a1, a2, c1, c2, a3, a4, c5, a5, f1, f2, f3, f4);
			bool syn1 = e.checkSyntax();
			e.setExpressionString("c2+a1");
			bool syn2 = e.getSyntaxStatus();
			bool syn3 = e.checkSyntax();
			String s1 = e.getExpressionString();
			bool syn4 = e.getSyntaxStatus();
			bool syn5 = e.checkSyntax();
			e.clearExpressionString();
			bool syn6 = e.getSyntaxStatus();
			bool syn7 = e.checkSyntax();
			String s2 = e.getExpressionString();
			bool syn8 = e.getSyntaxStatus();
			if (s1.Equals("c2+a1")
			&& s2.Equals("")
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.SYNTAX_ERROR
			&& syn3 == Expression.NO_SYNTAX_ERRORS
			&& syn4 == Expression.NO_SYNTAX_ERRORS
			&& syn5 == Expression.NO_SYNTAX_ERRORS
			&& syn6 == Expression.SYNTAX_ERROR
			&& syn7 == Expression.SYNTAX_ERROR
			&& syn8 == Expression.SYNTAX_ERROR
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0005() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "setDescription(), getDescription(), clearDescription()";
			TestCommonTools.consolePrintTestApiStart(5, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Function f4 = new Function("f4","4","x");
			Function f3 = new Function("f3","3","x");
			Function f2 = new Function("f2","2","x");
			Function f1 = new Function("f1","1","x");
			Constant c5 = new Constant("c5",5);
			Constant c2 = new Constant("c2",2);
			Constant c1 = new Constant("c1",1);
			Expression e = new Expression("a1+c2", a1, a2, c1, c2, a3, a4, c5, a5, f1, f2, f3, f4);
			e.setExpressionString("c1+a2");
			bool syn1 = e.checkSyntax();
			e.setDescription("opis");
			String s1 = e.getDescription();
			e.clearDescription();
			String s2 = e.getDescription();
			bool syn2 = e.getSyntaxStatus();
			if (s1.Equals("opis")
			&& s2.Equals("")
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.NO_SYNTAX_ERRORS
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0006() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "setVerboseMode(), getVerboseMode(), setSilentMode()";
			TestCommonTools.consolePrintTestApiStart(6, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Function f4 = new Function("f4","4","x");
			Function f3 = new Function("f3","3","x");
			Function f2 = new Function("f2","2","x");
			Function f1 = new Function("f1","1","x");
			Constant c5 = new Constant("c5",5);
			Constant c2 = new Constant("c2",2);
			Constant c1 = new Constant("c1",1);
			Expression e = new Expression("a1+c2", a1, a2, c1, c2, a3, a4, c5, a5, f1, f2, f3, f4);
			e.setExpressionString("c1+a2");
			bool syn1 = e.checkSyntax();
			bool b1 = e.getVerboseMode();
			e.setVerboseMode();
			bool b2 = e.getVerboseMode();
			e.setSilentMode();
			bool b3 = e.getVerboseMode();
			bool syn2 = e.getSyntaxStatus();
			if (b1 == false
			&& b2 == true
			&& b3 == false
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.NO_SYNTAX_ERRORS
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0007() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getRecursiveMode()";
			TestCommonTools.consolePrintTestApiStart(7, testDescr);
			Function fa = new Function("f(x,y)=sin(x)+cos(y)");
			Function fb = new Function("f(x,y)=sin(x)+cos(y)+f(1,2)");
			bool syn1 = fa.checkSyntax();
			bool syn2 = fb.checkSyntax();
			bool b1 = fa.getRecursiveMode();
			bool b2 = fb.getRecursiveMode();
			if (b1 == false
			&& b2 == true
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.NO_SYNTAX_ERRORS
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0008() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Expression(String expressionString)";
			TestCommonTools.consolePrintTestApiStart(8, testDescr);
			Expression e = new Expression("1+2");
			if (e.getExpressionString().Equals("1+2")
			&& e.getArgumentsNumber() == 0
			&& e.getConstantsNumber() == 0
			&& e.getFunctionsNumber() == 0)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0009() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Expression(String expressionString)";
			TestCommonTools.consolePrintTestApiStart(9, testDescr);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Expression e = new Expression("1+2", a1, a2, a3);
			if (e.getExpressionString().Equals("1+2")
			&& e.getArgumentsNumber() == 3
			&& e.getConstantsNumber() == 0
			&& e.getFunctionsNumber() == 0)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0010() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "addArguments(Argument... arguments), addArguments( List<Argument> argumentsList), defineArguments(String... argumentsNames), defineArgument(String argumentName, double argumentValue)";
			TestCommonTools.consolePrintTestApiStart(10, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Argument a7 = new Argument("a7",7);
			Argument a6 = new Argument("a6",6);
			Expression e = new Expression("1+2");
			bool syn1 = e.checkSyntax();
			e.addDefinitions(a6, a7);
			bool syn2 = e.getSyntaxStatus();
			bool syn3 = e.checkSyntax();
			e.addDefinitions(a1, a2, a3, a4, a5);
			bool syn4 = e.getSyntaxStatus();
			bool syn5 = e.checkSyntax();
			e.defineArguments("x1", "x2", "x3");
			bool syn6 = e.getSyntaxStatus();
			bool syn7 = e.checkSyntax();
			e.defineArgument("x", 1);
			bool syn8 = e.getSyntaxStatus();
			if (e.getExpressionString().Equals("1+2")
			&& e.getArgumentsNumber() == 11
			&& e.getConstantsNumber() == 0
			&& e.getFunctionsNumber() == 0
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.SYNTAX_ERROR
			&& syn3 == Expression.NO_SYNTAX_ERRORS
			&& syn4 == Expression.SYNTAX_ERROR
			&& syn5 == Expression.NO_SYNTAX_ERRORS
			&& syn6 == Expression.SYNTAX_ERROR
			&& syn7 == Expression.NO_SYNTAX_ERRORS
			&& syn8 == Expression.SYNTAX_ERROR
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0011() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "int getArgumentIndex(String argumentName), Argument getArgument(String argumentName), getArgument(int argumentIndex), getArgumentsNumber()";
			TestCommonTools.consolePrintTestApiStart(11, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Argument a7 = new Argument("a7",7);
			Argument a6 = new Argument("a6",6);
			Expression e = new Expression("1+2");
			e.addDefinitions(a6, a7);
			e.addDefinitions(a1, a2, a3, a4, a5);
			e.defineArguments("x1", "x2", "x3");
			e.defineArgument("x", 1);
			bool syn1 = e.checkSyntax();
			int i1 = e.getArgumentIndex("asdsa"); //-1
			int i2 = e.getArgumentIndex("x1"); //7
			Argument A1 = e.getArgument("asasas"); //null
			Argument A2 = e.getArgument("a2"); //a2
			Argument A3 = e.getArgument(-1); //null
			Argument A4 = e.getArgument(23);//null
			Argument A5 = e.getArgument(1);//a7
			int n1 = e.getArgumentsNumber();//11
			bool syn2 = e.getSyntaxStatus();
			if (i1 == -1
			&& i2 == 7
			&& A1 == null
			&& A2 == a2
			&& A3 == null
			&& A4 == null
			&& A5 == a7
			&& n1 == 11
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.NO_SYNTAX_ERRORS
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0012() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "setArgumentValue(), getArgumentValue()";
			TestCommonTools.consolePrintTestApiStart(12, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Argument a7 = new Argument("a7",7);
			Argument a6 = new Argument("a6",6);
			Expression e = new Expression("1+2");
			e.addDefinitions(a6, a7);
			e.addDefinitions(a1, a2, a3, a4, a5);
			e.defineArguments("x1", "x2", "x3");
			e.defineArgument("x", 1);
			bool syn1 = e.checkSyntax();
			double d1 = e.getArgumentValue("a1");
			bool syn2 = e.getSyntaxStatus();
			e.setArgumentValue("asds", 1);
			bool syn3 = e.getSyntaxStatus();
			bool syn4 = e.checkSyntax();
			e.setArgumentValue("a1", 10);
			syn4 = e.getSyntaxStatus();
			double d2 = e.getArgumentValue("asdfasdf");
			double d3 = e.getArgumentValue("a1");
			bool syn5 = e.getSyntaxStatus();
			if (d1 == 1
			&& Double.IsNaN(d2)
			&& d3 == 10
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.NO_SYNTAX_ERRORS
			&& syn3 == Expression.NO_SYNTAX_ERRORS
			&& syn4 == Expression.NO_SYNTAX_ERRORS
			&& syn5 == Expression.NO_SYNTAX_ERRORS
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0013() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "removeArguments(String... argumentsNames), removeArguments(Argument... arguments), removeAllArguments()";
			TestCommonTools.consolePrintTestApiStart(13, testDescr);
			Argument a5 = new Argument("a5",5);
			Argument a4 = new Argument("a4",4);
			Argument a3 = new Argument("a3",3);
			Argument a2 = new Argument("a2",2);
			Argument a1 = new Argument("a1",1);
			Argument a7 = new Argument("a7",7);
			Argument a6 = new Argument("a6",6);
			Expression e = new Expression("1+2");
			e.addDefinitions(a6, a7);
			e.addDefinitions(a1, a2, a3, a4, a5);
			e.defineArguments("x1", "x2", "x3");
			e.defineArgument("x", 1);
			e.setExpressionString("1+2");
			bool syn1 = e.checkSyntax();
			int n1 = e.getArgumentsNumber();
			e.removeArguments("asfdf");
			bool syn2 = e.getSyntaxStatus();
			int n2 = e.getArgumentsNumber();
			e.removeArguments("x1", "x2");
			int n3 = e.getArgumentsNumber();
			bool syn3 = e.checkSyntax();
			e.removeArguments(a3);
			int n4 = e.getArgumentsNumber();
			e.removeArguments(a1, a2);
			bool syn4 = e.getSyntaxStatus();
			int n5 = e.getArgumentsNumber();
			bool syn5 = e.checkSyntax();
			e.removeAllArguments();
			int n6 = e.getArgumentsNumber();
			bool syn6 = e.getSyntaxStatus();
			if (n2 == n1
			&& n2 - n3 == 2
			&& n3 - n4 == 1
			&& n4 - n5 == 2
			&& n6 == 0
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.SYNTAX_ERROR
			&& syn3 == Expression.NO_SYNTAX_ERRORS
			&& syn4 == Expression.SYNTAX_ERROR
			&& syn5 == Expression.NO_SYNTAX_ERRORS
			&& syn6 == Expression.SYNTAX_ERROR
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0014() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "addConstants(Constant... constants), addConstants( List<Constant> constantsList), defineConstant(String constantName, double constantValue)";
			TestCommonTools.consolePrintTestApiStart(14, testDescr);
			Constant c3 = new Constant("c3",3);
			Constant c2 = new Constant("c2",2);
			Constant c1 = new Constant("c1",1);
			Constant c6 = new Constant("c6",6);
			Constant c5 = new Constant("c5",5);
			Expression e = new Expression("1+2", new Constant("a=5"));
			bool syn1 = e.checkSyntax();
			e.addDefinitions(c5, c6);
			bool syn2 = e.getSyntaxStatus();
			bool syn3 = e.checkSyntax();
			e.addDefinitions(c1, c2, c3, c5, c6);
			bool syn4 = e.getSyntaxStatus();
			bool syn5 = e.checkSyntax();
			e.defineConstant("cx1", 1);
			e.removeDefinitions(c5, c6);
			bool syn6 = e.checkSyntax();
			e.removeDefinitions(c5, c6);
			if (e.getExpressionString().Equals("1+2")
			&& e.getArgumentsNumber() == 0
			&& e.getConstantsNumber() == 5
			&& e.getFunctionsNumber() == 0
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.SYNTAX_ERROR
			&& syn3 == Expression.NO_SYNTAX_ERRORS
			&& syn4 == Expression.SYNTAX_ERROR
			&& syn5 == Expression.SYNTAX_ERROR
			&& syn6 == Expression.NO_SYNTAX_ERRORS
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0015() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getConstantIndex(String constantName), getConstant(String constantName), getConstant(int constantIndex), getConstantsNumber()";
			TestCommonTools.consolePrintTestApiStart(15, testDescr);
			Constant c3 = new Constant("c3",3);
			Constant c2 = new Constant("c2",2);
			Constant c1 = new Constant("c1",1);
			Expression e = new Expression("1+2", new Constant("a=5"));
			e.addDefinitions(c1, c2, c3);
			e.defineConstant("cx1", 1);
			bool syn1 = e.checkSyntax();
			int i1 = e.getConstantIndex("asdsa"); //-1
			int i2 = e.getConstantIndex("c6"); //-1
			Constant C1 = e.getConstant("asasas"); //null
			Constant C2 = e.getConstant("c1"); //c1
			Constant C3 = e.getConstant(-1); //null
			Constant C4 = e.getConstant(23);//null
			Constant C5 = e.getConstant(1);//c1
			int n1 = e.getConstantsNumber();//5
			bool syn2 = e.getSyntaxStatus();
			if (i1 == -1
			&& i2 == -1
			&& C1 == null
			&& C2 == c1
			&& C3 == null
			&& C4 == null
			&& C5 == c1
			&& n1 == 5
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.NO_SYNTAX_ERRORS
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0016() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "removeConstants(String... constantsNames), removeConstants(Constant... constants), removeAllConstants()";
			TestCommonTools.consolePrintTestApiStart(16, testDescr);
			Constant c3 = new Constant("c3",3);
			Constant c2 = new Constant("c2",2);
			Constant c1 = new Constant("c1",1);
			Expression e = new Expression("1+2", new Constant("a=5"));
			e.addDefinitions(c1, c2, c3);
			e.defineConstant("cx1", 1);
			e.defineConstant("cx2", 1);
			e.setExpressionString("1+2");
			bool syn1 = e.checkSyntax();
			int n1 = e.getConstantsNumber();
			e.removeConstants("asfdf");
			bool syn2 = e.getSyntaxStatus();
			int n2 = e.getConstantsNumber();
			e.removeConstants("cx1", "cx2");
			int n3 = e.getConstantsNumber();
			bool syn3 = e.checkSyntax();
			e.removeConstants(c1);
			int n4 = e.getConstantsNumber();
			e.removeConstants(c2, c3);
			bool syn4 = e.getSyntaxStatus();
			int n5 = e.getConstantsNumber();
			bool syn5 = e.checkSyntax();
			e.removeAllConstants();
			int n6 = e.getConstantsNumber();
			bool syn6 = e.getSyntaxStatus();
			if (n2 == n1
			&& n2 - n3 == 2
			&& n3 - n4 == 1
			&& n4 - n5 == 2
			&& n6 == 0
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.SYNTAX_ERROR
			&& syn3 == Expression.NO_SYNTAX_ERRORS
			&& syn4 == Expression.SYNTAX_ERROR
			&& syn5 == Expression.NO_SYNTAX_ERRORS
			&& syn6 == Expression.SYNTAX_ERROR
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0017() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "addFunctions(Function... functions), addFunctions( List<Function> functionsList), defineFunction(String functionName, String  functionExpressionString,...";
			TestCommonTools.consolePrintTestApiStart(17, testDescr);
			Function f4 = new Function("f4","4","x");
			Function f3 = new Function("f3","3","x");
			Function f2 = new Function("f2","2","x");
			Function f1 = new Function("f1","1","x");
			Function f7 = new Function("f7","7","x");
			Function f6 = new Function("f6","6","x");
			Expression e = new Expression("1+2");
			bool syn1 = e.checkSyntax();
			e.addDefinitions(f6, f7);
			bool syn2 = e.getSyntaxStatus();
			bool syn3 = e.checkSyntax();
			e.addDefinitions(f1, f2, f3, f4, f6);
			bool syn4 = e.getSyntaxStatus();
			e.removeDefinitions(f6);
			bool syn5 = e.checkSyntax();
			e.defineFunction("ff1", "1", "x");
			bool syn6 = e.getSyntaxStatus();
			if (e.getExpressionString().Equals("1+2")
			&& e.getArgumentsNumber() == 0
			&& e.getConstantsNumber() == 0
			&& e.getFunctionsNumber() == 7
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.SYNTAX_ERROR
			&& syn3 == Expression.NO_SYNTAX_ERRORS
			&& syn4 == Expression.SYNTAX_ERROR
			&& syn5 == Expression.NO_SYNTAX_ERRORS
			&& syn6 == Expression.SYNTAX_ERROR
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0018() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getFunctionIndex(String functionName), getFunction(String functionName), getFunction(int functionIndex), getFunctionsNumber()";
			TestCommonTools.consolePrintTestApiStart(18, testDescr);
			Function f4 = new Function("f4","4","x");
			Function f3 = new Function("f3","3","x");
			Function f2 = new Function("f2","2","x");
			Function f1 = new Function("f1","1","x");
			Function f7 = new Function("f7","7","x");
			Function f6 = new Function("f6","6","x");
			Expression e = new Expression("1+2");
			e.addDefinitions(f6, f7);
			e.addDefinitions(f1, f2, f3, f4, f6);
			e.removeDefinitions(f6);
			e.defineFunction("ff1", "1", "x");
			bool syn1 = e.checkSyntax();
			int i1 = e.getFunctionIndex("asdsa"); //-1
			int i2 = e.getFunctionIndex("f7"); //0
			Function F1 = e.getFunction("asasas"); //null
			Function F2 = e.getFunction("f1"); //f1
			Function F3 = e.getFunction(-1); //null
			Function F4 = e.getFunction(23);//null
			Function F5 = e.getFunction(0);//f7
			int n1 = e.getFunctionsNumber();//7
			bool syn2 = e.getSyntaxStatus();
			if (i1 == -1
			&& i2 == 0
			&& F1 == null
			&& F2 == f1
			&& F3 == null
			&& F4 == null
			&& F5 == f7
			&& n1 == 7
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.NO_SYNTAX_ERRORS
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0019() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "removeFunctions(String... functionsNames), removeFunctions(Function... functions), removeAllFunctions()";
			TestCommonTools.consolePrintTestApiStart(19, testDescr);
			Function f4 = new Function("f4","4","x");
			Function f3 = new Function("f3","3","x");
			Function f2 = new Function("f2","2","x");
			Function f1 = new Function("f1","1","x");
			Function f7 = new Function("f7","7","x");
			Function f6 = new Function("f6","6","x");
			Expression e = new Expression("1+2");
			e.addDefinitions(f6, f7);
			e.addDefinitions(f1, f2, f3, f4, f6);
			e.removeDefinitions(f6);
			e.defineFunction("ff1", "1", "x");
			e.setExpressionString("1+2");
			bool syn1 = e.checkSyntax();
			int n1 = e.getFunctionsNumber();
			e.removeFunctions("asfdf");
			bool syn2 = e.getSyntaxStatus();
			int n2 = e.getFunctionsNumber();
			e.removeFunctions("f1", "f2");
			int n3 = e.getFunctionsNumber();
			bool syn3 = e.checkSyntax();
			e.removeFunctions(f3);
			int n4 = e.getFunctionsNumber();
			e.removeFunctions(f6, f7);
			bool syn4 = e.getSyntaxStatus();
			int n5 = e.getFunctionsNumber();
			bool syn5 = e.checkSyntax();
			e.removeAllFunctions();
			int n6 = e.getFunctionsNumber();
			bool syn6 = e.getSyntaxStatus();
			if (n2 == n1
			&& n2 - n3 == 2
			&& n3 - n4 == 1
			&& n4 - n5 == 2
			&& n6 == 0
			&& syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.SYNTAX_ERROR
			&& syn3 == Expression.NO_SYNTAX_ERRORS
			&& syn4 == Expression.SYNTAX_ERROR
			&& syn5 == Expression.NO_SYNTAX_ERRORS
			&& syn6 == Expression.SYNTAX_ERROR
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0020() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "double calculate(), getHelp(), getHelp(String word), getLicense()";
			TestCommonTools.consolePrintTestApiStart(20, testDescr);
			Function f4 = new Function("f4","4","x");
			Function f3 = new Function("f3","3","x");
			Function f2 = new Function("f2","2","x");
			Function f1 = new Function("f1","1","x");
			Function f7 = new Function("f7","7","x");
			Function f6 = new Function("f6","6","x");
			Expression e = new Expression("1+2");
			e.addDefinitions(f6, f7);
			e.addDefinitions(f1, f2, f3, f4, f6);
			e.removeDefinitions(f6);
			e.defineFunction("ff1", "1", "x");
			e.setExpressionString("1+2");
			e.removeFunctions("asfdf");
			e.removeFunctions("f1", "f2");
			e.removeFunctions(f3);
			e.removeFunctions(f6, f7);
			e.removeAllFunctions();
			bool syn1 = e.checkSyntax();
			double d1 = e.calculate();
			bool syn2 = e.getSyntaxStatus();
			if (syn1 == Expression.NO_SYNTAX_ERRORS
			&& syn2 == Expression.NO_SYNTAX_ERRORS
			&& d1 == 3)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0021() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getCopyOfInitialTokens()";
			TestCommonTools.consolePrintTestApiStart(21, testDescr);
			Expression e = new Expression("1+(2+3)-sin(10)");
			List<Token> tokens = e.getCopyOfInitialTokens();
			mXparser.consolePrintTokens(tokens);
			if (
			(tokens[0].tokenStr.Equals("1")) &&
			(tokens[1].tokenStr.Equals("+")) &&
			(tokens[2].tokenStr.Equals("(")) &&
			(tokens[3].tokenStr.Equals("2")) &&
			(tokens[4].tokenStr.Equals("+")) &&
			(tokens[5].tokenStr.Equals("3")) &&
			(tokens[6].tokenStr.Equals(")")) &&
			(tokens[7].tokenStr.Equals("-")) &&
			(tokens[8].tokenStr.Equals("sin")) &&
			(tokens[9].tokenStr.Equals("(")) &&
			(tokens[10].tokenStr.Equals("10")) &&
			(tokens[11].tokenStr.Equals(")")) &&
			
			(tokens[0].tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) &&
			(tokens[1].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[2].tokenTypeId == ParserSymbol.TYPE_ID) &&
			(tokens[3].tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) &&
			(tokens[4].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[5].tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) &&
			(tokens[6].tokenTypeId == ParserSymbol.TYPE_ID) &&
			(tokens[7].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[8].tokenTypeId == Function1Arg.TYPE_ID) &&
			(tokens[9].tokenTypeId == ParserSymbol.TYPE_ID) &&
			(tokens[10].tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) &&
			(tokens[11].tokenTypeId == ParserSymbol.TYPE_ID) &&
			
			(tokens[0].tokenLevel == 0) &&
			(tokens[1].tokenLevel == 0) &&
			(tokens[2].tokenLevel == 1) &&
			(tokens[3].tokenLevel == 1) &&
			(tokens[4].tokenLevel == 1) &&
			(tokens[5].tokenLevel == 1) &&
			(tokens[6].tokenLevel == 1) &&
			(tokens[7].tokenLevel == 0) &&
			(tokens[8].tokenLevel == 1) &&
			(tokens[9].tokenLevel == 2) &&
			(tokens[10].tokenLevel == 2) &&
			(tokens[11].tokenLevel == 2)
			
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0022() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Invalid tokens, getCopyOfInitialTokens()";
			TestCommonTools.consolePrintTestApiStart(22, testDescr);
			Expression e = new Expression("token1+toke2n*sin(token3-t3^t5)^t45+pi-pie+e");
			e.disableImpliedMultiplicationMode();
			List<Token> tokens = e.getCopyOfInitialTokens();
			mXparser.consolePrintTokens(tokens);
			if (
			(tokens[0].tokenStr.Equals("token1")) &&
			(tokens[1].tokenStr.Equals("+")) &&
			(tokens[2].tokenStr.Equals("toke2n")) &&
			(tokens[3].tokenStr.Equals("*")) &&
			(tokens[4].tokenStr.Equals("sin")) &&
			(tokens[5].tokenStr.Equals("(")) &&
			(tokens[6].tokenStr.Equals("token3")) &&
			(tokens[7].tokenStr.Equals("-")) &&
			(tokens[8].tokenStr.Equals("t3")) &&
			(tokens[9].tokenStr.Equals("^")) &&
			(tokens[10].tokenStr.Equals("t5")) &&
			(tokens[11].tokenStr.Equals(")")) &&
			(tokens[12].tokenStr.Equals("^")) &&
			(tokens[13].tokenStr.Equals("t45")) &&
			(tokens[14].tokenStr.Equals("+")) &&
			(tokens[15].tokenStr.Equals("pi")) &&
			(tokens[16].tokenStr.Equals("-")) &&
			(tokens[17].tokenStr.Equals("pie")) &&
			(tokens[18].tokenStr.Equals("+")) &&
			(tokens[19].tokenStr.Equals("e")) &&
			
			(tokens[0].tokenTypeId == Token.NOT_MATCHED) &&
			(tokens[1].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[2].tokenTypeId == Token.NOT_MATCHED) &&
			(tokens[3].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[4].tokenTypeId == Function1Arg.TYPE_ID) &&
			(tokens[5].tokenTypeId == ParserSymbol.TYPE_ID) &&
			(tokens[6].tokenTypeId == Token.NOT_MATCHED) &&
			(tokens[7].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[8].tokenTypeId == Token.NOT_MATCHED) &&
			(tokens[9].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[10].tokenTypeId == Token.NOT_MATCHED) &&
			(tokens[11].tokenTypeId == ParserSymbol.TYPE_ID) &&
			(tokens[12].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[13].tokenTypeId == Token.NOT_MATCHED) &&
			(tokens[14].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[15].tokenTypeId == ConstantValue.TYPE_ID) &&
			(tokens[16].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[17].tokenTypeId == Token.NOT_MATCHED) &&
			(tokens[18].tokenTypeId == Operator.TYPE_ID) &&
			(tokens[19].tokenTypeId == ConstantValue.TYPE_ID) &&
			
			(tokens[0].tokenLevel == 0) &&
			(tokens[1].tokenLevel == 0) &&
			(tokens[2].tokenLevel == 0) &&
			(tokens[3].tokenLevel == 0) &&
			(tokens[4].tokenLevel == 1) &&
			(tokens[5].tokenLevel == 2) &&
			(tokens[6].tokenLevel == 2) &&
			(tokens[7].tokenLevel == 2) &&
			(tokens[8].tokenLevel == 2) &&
			(tokens[9].tokenLevel == 2) &&
			(tokens[10].tokenLevel == 2) &&
			(tokens[11].tokenLevel == 2) &&
			(tokens[12].tokenLevel == 0) &&
			(tokens[13].tokenLevel == 0) &&
			(tokens[14].tokenLevel == 0) &&
			(tokens[15].tokenLevel == 0) &&
			(tokens[16].tokenLevel == 0) &&
			(tokens[17].tokenLevel == 0) &&
			(tokens[18].tokenLevel == 0) &&
			(tokens[19].tokenLevel == 0)
			
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0023() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function Extension - calculate()";
			TestCommonTools.consolePrintTestApiStart(23, testDescr);
			Function ff = new Function("ff", new FunExt());
			if (ff.calculate(2, 3) == 6) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0024() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "FunctionExtension - setArgumentValue - calculate";
			TestCommonTools.consolePrintTestApiStart(24, testDescr);
			Function ff = new Function("ff", new FunExt());
			ff.setArgumentValue(0, 3);
			ff.setArgumentValue(1, 4);
			if (ff.calculate() == 12) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0025() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "FunctionExtension - parameters";
			TestCommonTools.consolePrintTestApiStart(25, testDescr);
			Function ff = new Function("ff", new FunExt());
			if (
			(ff.getParametersNumber() == 2) &&
			(ff.getFunctionBodyType() == Function.BODY_EXTENDED) &&
			(ff.checkSyntax() == Function.NO_SYNTAX_ERRORS)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0026() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "FunctionExtension - calculate";
			TestCommonTools.consolePrintTestApiStart(26, testDescr);
			Function ff = new Function("ff", new FunExt());
			Argument x = new Argument("x = 5");
			Argument y = new Argument("y = 6");
			if (ff.calculate(x, y) == 30) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0027() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Invalid tokens looks like, getCopyOfInitialTokens()";
			TestCommonTools.consolePrintTestApiStart(27, testDescr);
			Expression e = new Expression("1pi+2pi3+((_d1(a)+(_d^_g)))))");
			List<Token> tokens = e.getCopyOfInitialTokens();
			mXparser.consolePrintTokens(tokens);
			if (
			(tokens[0].tokenStr.Equals("1")) &&
			(tokens[1].tokenStr.Equals("*")) &&
			(tokens[2].tokenStr.Equals("pi")) &&
			(tokens[3].tokenStr.Equals("+")) &&
			(tokens[4].tokenStr.Equals("2")) &&
			(tokens[5].tokenStr.Equals("*")) &&
			(tokens[6].tokenStr.Equals("pi3")) &&
			(tokens[7].tokenStr.Equals("+")) &&
			(tokens[8].tokenStr.Equals("(")) &&
			(tokens[9].tokenStr.Equals("(")) &&
			(tokens[10].tokenStr.Equals("_d1")) &&
			(tokens[11].tokenStr.Equals("(")) &&
			(tokens[12].tokenStr.Equals("a")) &&
			(tokens[13].tokenStr.Equals(")")) &&
			(tokens[14].tokenStr.Equals("+")) &&
			(tokens[15].tokenStr.Equals("(")) &&
			(tokens[16].tokenStr.Equals("_d")) &&
			(tokens[17].tokenStr.Equals("^")) &&
			(tokens[18].tokenStr.Equals("_g")) &&
			(tokens[19].tokenStr.Equals(")")) &&
			(tokens[20].tokenStr.Equals(")")) &&
			(tokens[21].tokenStr.Equals(")")) &&
			(tokens[22].tokenStr.Equals(")")) &&
			(tokens[23].tokenStr.Equals(")")) &&
			
			
			(tokens[10].looksLike.Equals("function")) &&
			(tokens[12].looksLike.Equals("argument")) &&
			(tokens[16].looksLike.Equals("argument")) &&
			(tokens[18].looksLike.Equals("argument"))
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0028() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "checkSyntax()";
			TestCommonTools.consolePrintTestApiStart(28, testDescr);
			Expression e = new Expression("1+2+3+(4+5)+a+b");
			if (
			(e.checkSyntax() == Expression.SYNTAX_ERROR) &&
			(e.checkLexSyntax() == Expression.NO_SYNTAX_ERRORS)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0029() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "checkSyntax()";
			TestCommonTools.consolePrintTestApiStart(29, testDescr);
			Expression e = new Expression("1+2+3+(4+5)+a)+b");
			if (
			(e.checkSyntax() == Expression.SYNTAX_ERROR) &&
			(e.checkLexSyntax() == Expression.SYNTAX_ERROR)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0030() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Tokens to remove, removeBuiltinTokens(), unremoveBuiltinTokens(), getBuiltinTokensToRemove(),";
			TestCommonTools.consolePrintTestApiStart(30, testDescr);
			String t = null;
			mXparser.removeBuiltinTokens("sin");
			mXparser.removeBuiltinTokens("sin");
			mXparser.removeBuiltinTokens("cos");
			mXparser.removeBuiltinTokens("sin");
			mXparser.removeBuiltinTokens("sin", "cos", t, "", "tg");
			mXparser.removeBuiltinTokens(t);
			mXparser.unremoveBuiltinTokens(t);
			mXparser.unremoveBuiltinTokens(t, "");
			mXparser.unremoveBuiltinTokens("sin", "tg");
			String[] tokensToRemove1 = mXparser.getBuiltinTokensToRemove();
			mXparser.unremoveAllBuiltinTokens();
			String[] tokensToRemove2 = mXparser.getBuiltinTokensToRemove();
			if (
			(tokensToRemove1.Length == 1) &&
			(tokensToRemove1[0].Equals("cos")) &&
			(tokensToRemove2.Length == 0)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0031() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Tokens to modify, modifyBuiltinToken(), getBuiltinTokensToModify(), getHelp()";
			TestCommonTools.consolePrintTestApiStart(31, testDescr);
			String u = null;
			mXparser.modifyBuiltinToken("sin", "SIN");
			mXparser.modifyBuiltinToken("cos", "");
			mXparser.modifyBuiltinToken("tan", u);
			mXparser.modifyBuiltinToken(u, u);
			mXparser.modifyBuiltinToken(u, "TAN");
			mXparser.modifyBuiltinToken("tg", "TG", "NEW TG");
			mXparser.modifyBuiltinToken("", "TG", "NEW TG");
			mXparser.modifyBuiltinToken(u, "TG", "NEW TG");
			mXparser.modifyBuiltinToken("sin", "TG", "NEW TG");
			mXparser.modifyBuiltinToken("cos", "COS", "NEW COS");
			mXparser.modifyBuiltinToken("cos", "COS1", "NEW COS1");
			String help = mXparser.getHelp("COS");
			String[,] tokensToModify1 = mXparser.getBuiltinTokensToModify();
			mXparser.unmodifyBuiltinTokens("", u, "SIN", "tg");
			String[,] tokensToModify2 = mXparser.getBuiltinTokensToModify();
			mXparser.unmodifyAllBuiltinTokens();
			String[,] tokensToModify3 = mXparser.getBuiltinTokensToModify();
			if (
			(tokensToModify1.GetLength(0) == 3) && (tokensToModify1.GetLength(1) == 3) &&
			(tokensToModify2.GetLength(0) == 1) && (tokensToModify2.GetLength(1) == 3) &&
			(tokensToModify3.GetLength(0) == 0) &&
			(tokensToModify1[0,0].Equals("sin")) &&
			(tokensToModify1[0,1].Equals("SIN")) &&
			(tokensToModify1[0,2] == null) &&
			(tokensToModify1[1,0].Equals("tg")) &&
			(tokensToModify1[1,1].Equals("TG")) &&
			(tokensToModify1[1,2].Equals("NEW TG")) &&
			(tokensToModify1[2,0].Equals("cos")) &&
			(tokensToModify1[2,1].Equals("COS")) &&
			(tokensToModify1[2,2].Equals("NEW COS")) &&
			(tokensToModify2[0,0].Equals("cos")) &&
			(tokensToModify2[0,1].Equals("COS")) &&
			(tokensToModify2[0,2].Equals("NEW COS")) &&
			(help.Contains("COS(x)"))
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0032() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Recursion counter, setMaxAllowedRecursionDepth(), getMaxAllowedRecursionDepth()";
			TestCommonTools.consolePrintTestApiStart(32, testDescr);
			mXparser.setMaxAllowedRecursionDepth(100);
			int rc100 = mXparser.getMaxAllowedRecursionDepth();
			mXparser.setMaxAllowedRecursionDepth(200);
			int rc200 = mXparser.getMaxAllowedRecursionDepth();
			if ((rc100 == 100) && (rc200 == 200))
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0033() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Override built-in tokens, setToOverrideBuiltinTokens(), setNotToOverrideBuiltinTokens(), checkIfsetToOverrideBuiltinTokens()";
			TestCommonTools.consolePrintTestApiStart(33, testDescr);
			mXparser.setToOverrideBuiltinTokens();
			bool over1 = mXparser.checkIfsetToOverrideBuiltinTokens();
			mXparser.setNotToOverrideBuiltinTokens();
			bool over2 = mXparser.checkIfsetToOverrideBuiltinTokens();
			mXparser.setToOverrideBuiltinTokens();
			bool over3 = mXparser.checkIfsetToOverrideBuiltinTokens();
			mXparser.setNotToOverrideBuiltinTokens();
			bool over4 = mXparser.checkIfsetToOverrideBuiltinTokens();
			if ((over1 == true) && (over2 == false) && (over3 == true) && (over4 == false))
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0034() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getKeyWords()";
			TestCommonTools.consolePrintTestApiStart(34, testDescr);
			List<KeyWord> keyWords = mXparser.getKeyWords("sin ");
			if ((keyWords.Count == 4) &&
			(keyWords[0].wordString.Equals("sin")) &&
			(keyWords[1].wordString.Equals("asin")) &&
			(keyWords[2].wordString.Equals("arsin")) &&
			(keyWords[3].wordString.Equals("arcsin"))
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0035() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getTokenTypeDescription()";
			TestCommonTools.consolePrintTestApiStart(35, testDescr);
			if ((Token.getTokenTypeDescription(BinaryRelation.TYPE_ID).Equals(BinaryRelation.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(BitwiseOperator.TYPE_ID).Equals(BitwiseOperator.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(BooleanOperator.TYPE_ID).Equals(BooleanOperator.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(CalculusOperator.TYPE_ID).Equals(CalculusOperator.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(ConstantValue.TYPE_ID).Equals(ConstantValue.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(Function1Arg.TYPE_ID).Equals(Function1Arg.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(Function2Arg.TYPE_ID).Equals(Function2Arg.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(Function3Arg.TYPE_ID).Equals(Function3Arg.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(FunctionVariadic.TYPE_ID).Equals(FunctionVariadic.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(Operator.TYPE_ID).Equals(Operator.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(ParserSymbol.TYPE_ID).Equals(ParserSymbol.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(RandomVariable.TYPE_ID).Equals(RandomVariable.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(Unit.TYPE_ID).Equals(Unit.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(Argument.TYPE_ID).Equals(Argument.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(Constant.TYPE_ID).Equals(Constant.TYPE_DESC)) &&
			(Token.getTokenTypeDescription(RecursiveArgument.TYPE_ID_RECURSIVE).Equals(RecursiveArgument.TYPE_DESC_RECURSIVE)) &&
			(Token.getTokenTypeDescription(Function.TYPE_ID).Equals(Function.TYPE_DESC))
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0036() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convOthBase2Decimal()";
			TestCommonTools.consolePrintTestApiStart(36, testDescr);
			if (
			(NumberTheory.convOthBase2Decimal("11", 2) == 3.0) &&
			(NumberTheory.convOthBase2Decimal("011", 2) == 3.0) &&
			(NumberTheory.convOthBase2Decimal("000011", 2) == 3.0) &&
			(NumberTheory.convOthBase2Decimal("12", 3) == 5.0) &&
			(NumberTheory.convOthBase2Decimal("012", 3) == 5.0) &&
			(NumberTheory.convOthBase2Decimal("0012", 3) == 5.0) &&
			(NumberTheory.convOthBase2Decimal("123", 4) == 27.0) &&
			(NumberTheory.convOthBase2Decimal("0123", 4) == 27.0) &&
			(NumberTheory.convOthBase2Decimal("00123", 4) == 27.0) &&
			(NumberTheory.convOthBase2Decimal("1234", 5) == 194.0) &&
			(NumberTheory.convOthBase2Decimal("01234", 5) == 194.0) &&
			(NumberTheory.convOthBase2Decimal("001234", 5) == 194.0) &&
			(NumberTheory.convOthBase2Decimal("12345", 6) == 1865.0) &&
			(NumberTheory.convOthBase2Decimal("012345", 6) == 1865.0) &&
			(NumberTheory.convOthBase2Decimal("0012345", 6) == 1865.0) &&
			(NumberTheory.convOthBase2Decimal("123456", 7) == 22875.0) &&
			(NumberTheory.convOthBase2Decimal("0123456", 7) == 22875.0) &&
			(NumberTheory.convOthBase2Decimal("00123456", 7) == 22875.0) &&
			(NumberTheory.convOthBase2Decimal("1234567", 8) == 342391.0) &&
			(NumberTheory.convOthBase2Decimal("01234567", 8) == 342391.0) &&
			(NumberTheory.convOthBase2Decimal("01234567", 8) == 342391.0) &&
			(NumberTheory.convOthBase2Decimal("12345678", 9) == 6053444.0) &&
			(NumberTheory.convOthBase2Decimal("012345678", 9) == 6053444.0) &&
			(NumberTheory.convOthBase2Decimal("0012345678", 9) == 6053444.0) &&
			(NumberTheory.convOthBase2Decimal("123456789", 10) == 123456789.0) &&
			(NumberTheory.convOthBase2Decimal("0123456789", 10) == 123456789.0) &&
			(NumberTheory.convOthBase2Decimal("00123456789", 10) == 123456789.0) &&
			(NumberTheory.convOthBase2Decimal("123456789A", 11) == 2853116705.0) &&
			(NumberTheory.convOthBase2Decimal("0123456789A", 11) == 2853116705.0) &&
			(NumberTheory.convOthBase2Decimal("00123456789A", 11) == 2853116705.0) &&
			(NumberTheory.convOthBase2Decimal("123456789Ab", 12) == 73686780563.0) &&
			(NumberTheory.convOthBase2Decimal("0123456789Ab", 12) == 73686780563.0) &&
			(NumberTheory.convOthBase2Decimal("00123456789Ab", 12) == 73686780563.0) &&
			(NumberTheory.convOthBase2Decimal("123456789AbC", 13) == 2103299351334.0) &&
			(NumberTheory.convOthBase2Decimal("0123456789AbC", 13) == 2103299351334.0) &&
			(NumberTheory.convOthBase2Decimal("00123456789AbC", 13) == 2103299351334.0) &&
			(NumberTheory.convOthBase2Decimal("123456789AbCd", 14) == 65751519677857.0) &&
			(NumberTheory.convOthBase2Decimal("0123456789AbCd", 14) == 65751519677857.0) &&
			(NumberTheory.convOthBase2Decimal("00123456789AbCd", 14) == 65751519677857.0)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0037() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convOthBase2Decimal() - loop";
			TestCommonTools.consolePrintTestApiStart(37, testDescr);
			testResult = true;
			for (int decimalNumber = -10000; decimalNumber < 10000; decimalNumber++)
				for (int numeralSystemBase = 1; numeralSystemBase <= 36; numeralSystemBase++) {
					if (NumberTheory.convOthBase2Decimal(NumberTheory.convDecimal2OthBase(decimalNumber, numeralSystemBase), numeralSystemBase) != decimalNumber) {
						testResult = false;
						break;
					}
				}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0038() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convert2Decimal() and other - special cases";
			TestCommonTools.consolePrintTestApiStart(38, testDescr);
			char dc_1 = NumberTheory.digitChar(-1);
			char dc37 = NumberTheory.digitChar(37);
			int di = NumberTheory.digitIndex(' ');
			double dec1 = NumberTheory.convOthBase2Decimal("", 1);
			double decNaN1 = NumberTheory.convOthBase2Decimal("1101", 0);
			double decNaN2 = NumberTheory.convOthBase2Decimal("1101", 37);
			double decNaN3 = NumberTheory.convOthBase2Decimal(null, 3);
			double decNaN4 = NumberTheory.convOthBase2Decimal("", 3);
			double decNaN5 = NumberTheory.convOthBase2Decimal("1234", 4);
			String strNaN1 = NumberTheory.convDecimal2OthBase(Double.NaN, 2);
			String strNaN2 = NumberTheory.convDecimal2OthBase(2, 0);
			String strNaN3 = NumberTheory.convDecimal2OthBase(2, 37);
			if ((dc_1 == '?') &&
			(dc37 == '?') &&
			(di == -1) &&
			(dec1 == 0) &&
			(Double.IsNaN(decNaN1)) &&
			(Double.IsNaN(decNaN2)) &&
			(Double.IsNaN(decNaN3)) &&
			(Double.IsNaN(decNaN4)) &&
			(Double.IsNaN(decNaN5)) &&
			(strNaN1.Equals("NaN")) &&
			(strNaN2.Equals("NaN")) &&
			(strNaN3.Equals("NaN"))
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0039() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convert2Decimal() - loop";
			TestCommonTools.consolePrintTestApiStart(39, testDescr);
			testResult = true;
			for (int decimalNumber = -10000; decimalNumber < 10000; decimalNumber++)
				for (int numeralSystemBase = 1; numeralSystemBase <= 36; numeralSystemBase++) {
					if (NumberTheory.convOthBase2Decimal(NumberTheory.convDecimal2OthBase(decimalNumber, numeralSystemBase, 1)) != decimalNumber) {
						testResult = false;
						break;
					}
				}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0040() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convert2Decimal() - loop";
			TestCommonTools.consolePrintTestApiStart(40, testDescr);
			testResult = true;
			for (int decimalNumber = -10000; decimalNumber < 10000; decimalNumber++)
				for (int numeralSystemBase = 1; numeralSystemBase <= 36; numeralSystemBase++) {
					if (NumberTheory.convOthBase2Decimal(NumberTheory.convDecimal2OthBase(decimalNumber, numeralSystemBase, 2)) != decimalNumber) {
						testResult = false;
						break;
					}
				}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0041() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convert2Decimal() - loop";
			TestCommonTools.consolePrintTestApiStart(41, testDescr);
			testResult = true;
			for (int decimalNumber = -10000; decimalNumber < 10000; decimalNumber++)
				for (int numeralSystemBase = 1; numeralSystemBase <= 36; numeralSystemBase++) {
					if (NumberTheory.convOthBase2Decimal(NumberTheory.convDecimal2OthBase(decimalNumber, numeralSystemBase, 0), numeralSystemBase) != decimalNumber) {
						testResult = false;
						break;
					}
				}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0042() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getNumeralSystemBase()";
			TestCommonTools.consolePrintTestApiStart(42, testDescr);
			if (
			(NumberTheory.getNumeralSystemBase("h.1234567890aBcDeF") == 16) &&
			(NumberTheory.getNumeralSystemBase("o.12345670") == 8) &&
			(NumberTheory.getNumeralSystemBase("b.101010") == 2) &&
			(NumberTheory.getNumeralSystemBase("b1.") == 1) &&
			(NumberTheory.getNumeralSystemBase("b2.01") == 2) &&
			(NumberTheory.getNumeralSystemBase("b3.012") == 3) &&
			(NumberTheory.getNumeralSystemBase("b4.0123") == 4) &&
			(NumberTheory.getNumeralSystemBase("b5.01234") == 5) &&
			(NumberTheory.getNumeralSystemBase("b6.012345") == 6) &&
			(NumberTheory.getNumeralSystemBase("b7.0123456") == 7) &&
			(NumberTheory.getNumeralSystemBase("b8.01234567") == 8) &&
			(NumberTheory.getNumeralSystemBase("b9.012345678") == 9) &&
			(NumberTheory.getNumeralSystemBase("b10.0123456789") == 10) &&
			(NumberTheory.getNumeralSystemBase("b11.0123456789a") == 11) &&
			(NumberTheory.getNumeralSystemBase("b12.0123456789ab") == 12) &&
			(NumberTheory.getNumeralSystemBase("b13.0123456789abc") == 13) &&
			(NumberTheory.getNumeralSystemBase("b14.0123456789abcd") == 14) &&
			(NumberTheory.getNumeralSystemBase("b15.0123456789abcde") == 15) &&
			(NumberTheory.getNumeralSystemBase("b16.0123456789abcdef") == 16) &&
			(NumberTheory.getNumeralSystemBase("b16.0123456789abcdef") == 16) &&
			(NumberTheory.getNumeralSystemBase("b17.0123456789abcdefg") == 17) &&
			(NumberTheory.getNumeralSystemBase("b18.0123456789abcdefgh") == 18) &&
			(NumberTheory.getNumeralSystemBase("b19.0123456789abcdefghi") == 19) &&
			(NumberTheory.getNumeralSystemBase("b20.0123456789abcdefghij") == 20) &&
			(NumberTheory.getNumeralSystemBase("b21.0123456789abcdefghijk") == 21) &&
			(NumberTheory.getNumeralSystemBase("b22.0123456789abcdefghijkl") == 22) &&
			(NumberTheory.getNumeralSystemBase("b23.0123456789abcdefghijklm") == 23) &&
			(NumberTheory.getNumeralSystemBase("b24.0123456789abcdefghijklmn") == 24) &&
			(NumberTheory.getNumeralSystemBase("b25.0123456789abcdefghijklmno") == 25) &&
			(NumberTheory.getNumeralSystemBase("b26.0123456789abcdefghijklmnop") == 26) &&
			(NumberTheory.getNumeralSystemBase("b27.0123456789abcdefghijklmnopq") == 27) &&
			(NumberTheory.getNumeralSystemBase("b28.0123456789abcdefghijklmnopqr") == 28) &&
			(NumberTheory.getNumeralSystemBase("b29.0123456789abcdefghijklmnopqrs") == 29) &&
			(NumberTheory.getNumeralSystemBase("b30.0123456789abcdefghijklmnopqrst") == 30) &&
			(NumberTheory.getNumeralSystemBase("b31.0123456789abcdefghijklmnopqrstu") == 31) &&
			(NumberTheory.getNumeralSystemBase("b32.0123456789abcdefghijklmnopqrstuv") == 32) &&
			(NumberTheory.getNumeralSystemBase("b33.0123456789abcdefghijklmnopqrstuvw") == 33) &&
			(NumberTheory.getNumeralSystemBase("b34.0123456789abcdefghijklmnopqrstuvwx") == 34) &&
			(NumberTheory.getNumeralSystemBase("b35.0123456789abcdefghijklmnopqrstuvwxy") == 35) &&
			(NumberTheory.getNumeralSystemBase("b36.0123456789abcdefghijklmnopqrstuvwxyz") == 36) &&
			(NumberTheory.getNumeralSystemBase("H.001234567890aBcDeF") == 16) &&
			(NumberTheory.getNumeralSystemBase("O.0012345670") == 8) &&
			(NumberTheory.getNumeralSystemBase("B.000101010") == 2) &&
			(NumberTheory.getNumeralSystemBase("B1.111") == 1) &&
			(NumberTheory.getNumeralSystemBase("B2.0101") == 2) &&
			(NumberTheory.getNumeralSystemBase("B3.0012") == 3) &&
			(NumberTheory.getNumeralSystemBase("B4.00123") == 4) &&
			(NumberTheory.getNumeralSystemBase("B5.001234") == 5) &&
			(NumberTheory.getNumeralSystemBase("B6.0012345") == 6) &&
			(NumberTheory.getNumeralSystemBase("B7.00123456") == 7) &&
			(NumberTheory.getNumeralSystemBase("B8.001234567") == 8) &&
			(NumberTheory.getNumeralSystemBase("B9.0012345678") == 9) &&
			(NumberTheory.getNumeralSystemBase("B10.00123456789") == 10) &&
			(NumberTheory.getNumeralSystemBase("B11.00123456789A") == 11) &&
			(NumberTheory.getNumeralSystemBase("B12.00123456789AB") == 12) &&
			(NumberTheory.getNumeralSystemBase("B13.00123456789ABC") == 13) &&
			(NumberTheory.getNumeralSystemBase("B14.00123456789ABCD") == 14) &&
			(NumberTheory.getNumeralSystemBase("B15.00123456789ABCDE") == 15) &&
			(NumberTheory.getNumeralSystemBase("B16.00123456789ABCDEF") == 16) &&
			(NumberTheory.getNumeralSystemBase("B16.00123456789ABCDEF") == 16) &&
			(NumberTheory.getNumeralSystemBase("B17.00123456789ABCDEFG") == 17) &&
			(NumberTheory.getNumeralSystemBase("B18.00123456789ABCDEFGH") == 18) &&
			(NumberTheory.getNumeralSystemBase("B19.00123456789ABCDEFGI") == 19) &&
			(NumberTheory.getNumeralSystemBase("B20.00123456789ABCDEFGIJ") == 20) &&
			(NumberTheory.getNumeralSystemBase("B21.00123456789ABCDEFGIJK") == 21) &&
			(NumberTheory.getNumeralSystemBase("B22.00123456789ABCDEFGIJKL") == 22) &&
			(NumberTheory.getNumeralSystemBase("B23.00123456789ABCDEFGIJKLM") == 23) &&
			(NumberTheory.getNumeralSystemBase("B24.00123456789ABCDEFGIJKLMN") == 24) &&
			(NumberTheory.getNumeralSystemBase("B25.00123456789ABCDEFGIJKLMNO") == 25) &&
			(NumberTheory.getNumeralSystemBase("B26.00123456789ABCDEFGIJKLMNOP") == 26) &&
			(NumberTheory.getNumeralSystemBase("B27.00123456789ABCDEFGIJKLMNOPQ") == 27) &&
			(NumberTheory.getNumeralSystemBase("B28.00123456789ABCDEFGIJKLMNOPQR") == 28) &&
			(NumberTheory.getNumeralSystemBase("B29.00123456789ABCDEFGIJKLMNOPQRS") == 29) &&
			(NumberTheory.getNumeralSystemBase("B30.00123456789ABCDEFGIJKLMNOPQRST") == 30) &&
			(NumberTheory.getNumeralSystemBase("B31.00123456789ABCDEFGIJKLMNOPQRSTU") == 31) &&
			(NumberTheory.getNumeralSystemBase("B32.00123456789ABCDEFGIJKLMNOPQRSTUV") == 32) &&
			(NumberTheory.getNumeralSystemBase("B33.00123456789ABCDEFGIJKLMNOPQRSTUVW") == 33) &&
			(NumberTheory.getNumeralSystemBase("B34.00123456789ABCDEFGIJKLMNOPQRSTUVWX") == 34) &&
			(NumberTheory.getNumeralSystemBase("B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY") == 35) &&
			(NumberTheory.getNumeralSystemBase("B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ") == 36) &&
			(NumberTheory.getNumeralSystemBase("-h.1234567890aBcDeF") == 16) &&
			(NumberTheory.getNumeralSystemBase("-o.12345670") == 8) &&
			(NumberTheory.getNumeralSystemBase("-b.101010") == 2) &&
			(NumberTheory.getNumeralSystemBase("-b1.") == 1) &&
			(NumberTheory.getNumeralSystemBase("-b2.01") == 2) &&
			(NumberTheory.getNumeralSystemBase("-b3.012") == 3) &&
			(NumberTheory.getNumeralSystemBase("-b4.0123") == 4) &&
			(NumberTheory.getNumeralSystemBase("-b5.01234") == 5) &&
			(NumberTheory.getNumeralSystemBase("-b6.012345") == 6) &&
			(NumberTheory.getNumeralSystemBase("-b7.0123456") == 7) &&
			(NumberTheory.getNumeralSystemBase("-b8.01234567") == 8) &&
			(NumberTheory.getNumeralSystemBase("-b9.012345678") == 9) &&
			(NumberTheory.getNumeralSystemBase("-b10.0123456789") == 10) &&
			(NumberTheory.getNumeralSystemBase("-b11.0123456789a") == 11) &&
			(NumberTheory.getNumeralSystemBase("-b12.0123456789ab") == 12) &&
			(NumberTheory.getNumeralSystemBase("-b13.0123456789abc") == 13) &&
			(NumberTheory.getNumeralSystemBase("-b14.0123456789abcd") == 14) &&
			(NumberTheory.getNumeralSystemBase("-b15.0123456789abcde") == 15) &&
			(NumberTheory.getNumeralSystemBase("-b16.0123456789abcdef") == 16) &&
			(NumberTheory.getNumeralSystemBase("-b16.0123456789abcdef") == 16) &&
			(NumberTheory.getNumeralSystemBase("-b17.0123456789abcdefg") == 17) &&
			(NumberTheory.getNumeralSystemBase("-b18.0123456789abcdefgh") == 18) &&
			(NumberTheory.getNumeralSystemBase("-b19.0123456789abcdefghi") == 19) &&
			(NumberTheory.getNumeralSystemBase("-b20.0123456789abcdefghij") == 20) &&
			(NumberTheory.getNumeralSystemBase("-b21.0123456789abcdefghijk") == 21) &&
			(NumberTheory.getNumeralSystemBase("-b22.0123456789abcdefghijkl") == 22) &&
			(NumberTheory.getNumeralSystemBase("-b23.0123456789abcdefghijklm") == 23) &&
			(NumberTheory.getNumeralSystemBase("-b24.0123456789abcdefghijklmn") == 24) &&
			(NumberTheory.getNumeralSystemBase("-b25.0123456789abcdefghijklmno") == 25) &&
			(NumberTheory.getNumeralSystemBase("-b26.0123456789abcdefghijklmnop") == 26) &&
			(NumberTheory.getNumeralSystemBase("-b27.0123456789abcdefghijklmnopq") == 27) &&
			(NumberTheory.getNumeralSystemBase("-b28.0123456789abcdefghijklmnopqr") == 28) &&
			(NumberTheory.getNumeralSystemBase("-b29.0123456789abcdefghijklmnopqrs") == 29) &&
			(NumberTheory.getNumeralSystemBase("-b30.0123456789abcdefghijklmnopqrst") == 30) &&
			(NumberTheory.getNumeralSystemBase("-b31.0123456789abcdefghijklmnopqrstu") == 31) &&
			(NumberTheory.getNumeralSystemBase("-b32.0123456789abcdefghijklmnopqrstuv") == 32) &&
			(NumberTheory.getNumeralSystemBase("-b33.0123456789abcdefghijklmnopqrstuvw") == 33) &&
			(NumberTheory.getNumeralSystemBase("-b34.0123456789abcdefghijklmnopqrstuvwx") == 34) &&
			(NumberTheory.getNumeralSystemBase("-b35.0123456789abcdefghijklmnopqrstuvwxy") == 35) &&
			(NumberTheory.getNumeralSystemBase("-b36.0123456789abcdefghijklmnopqrstuvwxyz") == 36) &&
			(NumberTheory.getNumeralSystemBase("-H.001234567890aBcDeF") == 16) &&
			(NumberTheory.getNumeralSystemBase("-O.0012345670") == 8) &&
			(NumberTheory.getNumeralSystemBase("-B.000101010") == 2) &&
			(NumberTheory.getNumeralSystemBase("-B1.111") == 1) &&
			(NumberTheory.getNumeralSystemBase("-B2.0101") == 2) &&
			(NumberTheory.getNumeralSystemBase("-B3.0012") == 3) &&
			(NumberTheory.getNumeralSystemBase("-B4.00123") == 4) &&
			(NumberTheory.getNumeralSystemBase("-B5.001234") == 5) &&
			(NumberTheory.getNumeralSystemBase("-B6.0012345") == 6) &&
			(NumberTheory.getNumeralSystemBase("-B7.00123456") == 7) &&
			(NumberTheory.getNumeralSystemBase("-B8.001234567") == 8) &&
			(NumberTheory.getNumeralSystemBase("-B9.0012345678") == 9) &&
			(NumberTheory.getNumeralSystemBase("-B10.00123456789") == 10) &&
			(NumberTheory.getNumeralSystemBase("-B11.00123456789A") == 11) &&
			(NumberTheory.getNumeralSystemBase("-B12.00123456789AB") == 12) &&
			(NumberTheory.getNumeralSystemBase("-B13.00123456789ABC") == 13) &&
			(NumberTheory.getNumeralSystemBase("-B14.00123456789ABCD") == 14) &&
			(NumberTheory.getNumeralSystemBase("-B15.00123456789ABCDE") == 15) &&
			(NumberTheory.getNumeralSystemBase("-B16.00123456789ABCDEF") == 16) &&
			(NumberTheory.getNumeralSystemBase("-B16.00123456789ABCDEF") == 16) &&
			(NumberTheory.getNumeralSystemBase("-B17.00123456789ABCDEFG") == 17) &&
			(NumberTheory.getNumeralSystemBase("-B18.00123456789ABCDEFGH") == 18) &&
			(NumberTheory.getNumeralSystemBase("-B19.00123456789ABCDEFGI") == 19) &&
			(NumberTheory.getNumeralSystemBase("-B20.00123456789ABCDEFGIJ") == 20) &&
			(NumberTheory.getNumeralSystemBase("-B21.00123456789ABCDEFGIJK") == 21) &&
			(NumberTheory.getNumeralSystemBase("-B22.00123456789ABCDEFGIJKL") == 22) &&
			(NumberTheory.getNumeralSystemBase("-B23.00123456789ABCDEFGIJKLM") == 23) &&
			(NumberTheory.getNumeralSystemBase("-B24.00123456789ABCDEFGIJKLMN") == 24) &&
			(NumberTheory.getNumeralSystemBase("-B25.00123456789ABCDEFGIJKLMNO") == 25) &&
			(NumberTheory.getNumeralSystemBase("-B26.00123456789ABCDEFGIJKLMNOP") == 26) &&
			(NumberTheory.getNumeralSystemBase("-B27.00123456789ABCDEFGIJKLMNOPQ") == 27) &&
			(NumberTheory.getNumeralSystemBase("-B28.00123456789ABCDEFGIJKLMNOPQR") == 28) &&
			(NumberTheory.getNumeralSystemBase("-B29.00123456789ABCDEFGIJKLMNOPQRS") == 29) &&
			(NumberTheory.getNumeralSystemBase("-B30.00123456789ABCDEFGIJKLMNOPQRST") == 30) &&
			(NumberTheory.getNumeralSystemBase("-B31.00123456789ABCDEFGIJKLMNOPQRSTU") == 31) &&
			(NumberTheory.getNumeralSystemBase("-B32.00123456789ABCDEFGIJKLMNOPQRSTUV") == 32) &&
			(NumberTheory.getNumeralSystemBase("-B33.00123456789ABCDEFGIJKLMNOPQRSTUVW") == 33) &&
			(NumberTheory.getNumeralSystemBase("-B34.00123456789ABCDEFGIJKLMNOPQRSTUVWX") == 34) &&
			(NumberTheory.getNumeralSystemBase("-B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY") == 35) &&
			(NumberTheory.getNumeralSystemBase("-B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ") == 36) &&
			(NumberTheory.getNumeralSystemBase("+h.1234567890aBcDeF") == 16) &&
			(NumberTheory.getNumeralSystemBase("+o.12345670") == 8) &&
			(NumberTheory.getNumeralSystemBase("+b.101010") == 2) &&
			(NumberTheory.getNumeralSystemBase("+b1.") == 1) &&
			(NumberTheory.getNumeralSystemBase("+b2.01") == 2) &&
			(NumberTheory.getNumeralSystemBase("+b3.012") == 3) &&
			(NumberTheory.getNumeralSystemBase("+b4.0123") == 4) &&
			(NumberTheory.getNumeralSystemBase("+b5.01234") == 5) &&
			(NumberTheory.getNumeralSystemBase("+b6.012345") == 6) &&
			(NumberTheory.getNumeralSystemBase("+b7.0123456") == 7) &&
			(NumberTheory.getNumeralSystemBase("+b8.01234567") == 8) &&
			(NumberTheory.getNumeralSystemBase("+b9.012345678") == 9) &&
			(NumberTheory.getNumeralSystemBase("+b10.0123456789") == 10) &&
			(NumberTheory.getNumeralSystemBase("+b11.0123456789a") == 11) &&
			(NumberTheory.getNumeralSystemBase("+b12.0123456789ab") == 12) &&
			(NumberTheory.getNumeralSystemBase("+b13.0123456789abc") == 13) &&
			(NumberTheory.getNumeralSystemBase("+b14.0123456789abcd") == 14) &&
			(NumberTheory.getNumeralSystemBase("+b15.0123456789abcde") == 15) &&
			(NumberTheory.getNumeralSystemBase("+b16.0123456789abcdef") == 16) &&
			(NumberTheory.getNumeralSystemBase("+b16.0123456789abcdef") == 16) &&
			(NumberTheory.getNumeralSystemBase("+b17.0123456789abcdefg") == 17) &&
			(NumberTheory.getNumeralSystemBase("+b18.0123456789abcdefgh") == 18) &&
			(NumberTheory.getNumeralSystemBase("+b19.0123456789abcdefghi") == 19) &&
			(NumberTheory.getNumeralSystemBase("+b20.0123456789abcdefghij") == 20) &&
			(NumberTheory.getNumeralSystemBase("+b21.0123456789abcdefghijk") == 21) &&
			(NumberTheory.getNumeralSystemBase("+b22.0123456789abcdefghijkl") == 22) &&
			(NumberTheory.getNumeralSystemBase("+b23.0123456789abcdefghijklm") == 23) &&
			(NumberTheory.getNumeralSystemBase("+b24.0123456789abcdefghijklmn") == 24) &&
			(NumberTheory.getNumeralSystemBase("+b25.0123456789abcdefghijklmno") == 25) &&
			(NumberTheory.getNumeralSystemBase("+b26.0123456789abcdefghijklmnop") == 26) &&
			(NumberTheory.getNumeralSystemBase("+b27.0123456789abcdefghijklmnopq") == 27) &&
			(NumberTheory.getNumeralSystemBase("+b28.0123456789abcdefghijklmnopqr") == 28) &&
			(NumberTheory.getNumeralSystemBase("+b29.0123456789abcdefghijklmnopqrs") == 29) &&
			(NumberTheory.getNumeralSystemBase("+b30.0123456789abcdefghijklmnopqrst") == 30) &&
			(NumberTheory.getNumeralSystemBase("+b31.0123456789abcdefghijklmnopqrstu") == 31) &&
			(NumberTheory.getNumeralSystemBase("+b32.0123456789abcdefghijklmnopqrstuv") == 32) &&
			(NumberTheory.getNumeralSystemBase("+b33.0123456789abcdefghijklmnopqrstuvw") == 33) &&
			(NumberTheory.getNumeralSystemBase("+b34.0123456789abcdefghijklmnopqrstuvwx") == 34) &&
			(NumberTheory.getNumeralSystemBase("+b35.0123456789abcdefghijklmnopqrstuvwxy") == 35) &&
			(NumberTheory.getNumeralSystemBase("+b36.0123456789abcdefghijklmnopqrstuvwxyz") == 36) &&
			(NumberTheory.getNumeralSystemBase("+H.001234567890aBcDeF") == 16) &&
			(NumberTheory.getNumeralSystemBase("+O.0012345670") == 8) &&
			(NumberTheory.getNumeralSystemBase("+B.000101010") == 2) &&
			(NumberTheory.getNumeralSystemBase("+B1.111") == 1) &&
			(NumberTheory.getNumeralSystemBase("+B2.0101") == 2) &&
			(NumberTheory.getNumeralSystemBase("+B3.0012") == 3) &&
			(NumberTheory.getNumeralSystemBase("+B4.00123") == 4) &&
			(NumberTheory.getNumeralSystemBase("+B5.001234") == 5) &&
			(NumberTheory.getNumeralSystemBase("+B6.0012345") == 6) &&
			(NumberTheory.getNumeralSystemBase("+B7.00123456") == 7) &&
			(NumberTheory.getNumeralSystemBase("+B8.001234567") == 8) &&
			(NumberTheory.getNumeralSystemBase("+B9.0012345678") == 9) &&
			(NumberTheory.getNumeralSystemBase("+B10.00123456789") == 10) &&
			(NumberTheory.getNumeralSystemBase("+B11.00123456789A") == 11) &&
			(NumberTheory.getNumeralSystemBase("+B12.00123456789AB") == 12) &&
			(NumberTheory.getNumeralSystemBase("+B13.00123456789ABC") == 13) &&
			(NumberTheory.getNumeralSystemBase("+B14.00123456789ABCD") == 14) &&
			(NumberTheory.getNumeralSystemBase("+B15.00123456789ABCDE") == 15) &&
			(NumberTheory.getNumeralSystemBase("+B16.00123456789ABCDEF") == 16) &&
			(NumberTheory.getNumeralSystemBase("+B16.00123456789ABCDEF") == 16) &&
			(NumberTheory.getNumeralSystemBase("+B17.00123456789ABCDEFG") == 17) &&
			(NumberTheory.getNumeralSystemBase("+B18.00123456789ABCDEFGH") == 18) &&
			(NumberTheory.getNumeralSystemBase("+B19.00123456789ABCDEFGI") == 19) &&
			(NumberTheory.getNumeralSystemBase("+B20.00123456789ABCDEFGIJ") == 20) &&
			(NumberTheory.getNumeralSystemBase("+B21.00123456789ABCDEFGIJK") == 21) &&
			(NumberTheory.getNumeralSystemBase("+B22.00123456789ABCDEFGIJKL") == 22) &&
			(NumberTheory.getNumeralSystemBase("+B23.00123456789ABCDEFGIJKLM") == 23) &&
			(NumberTheory.getNumeralSystemBase("+B24.00123456789ABCDEFGIJKLMN") == 24) &&
			(NumberTheory.getNumeralSystemBase("+B25.00123456789ABCDEFGIJKLMNO") == 25) &&
			(NumberTheory.getNumeralSystemBase("+B26.00123456789ABCDEFGIJKLMNOP") == 26) &&
			(NumberTheory.getNumeralSystemBase("+B27.00123456789ABCDEFGIJKLMNOPQ") == 27) &&
			(NumberTheory.getNumeralSystemBase("+B28.00123456789ABCDEFGIJKLMNOPQR") == 28) &&
			(NumberTheory.getNumeralSystemBase("+B29.00123456789ABCDEFGIJKLMNOPQRS") == 29) &&
			(NumberTheory.getNumeralSystemBase("+B30.00123456789ABCDEFGIJKLMNOPQRST") == 30) &&
			(NumberTheory.getNumeralSystemBase("+B31.00123456789ABCDEFGIJKLMNOPQRSTU") == 31) &&
			(NumberTheory.getNumeralSystemBase("+B32.00123456789ABCDEFGIJKLMNOPQRSTUV") == 32) &&
			(NumberTheory.getNumeralSystemBase("+B33.00123456789ABCDEFGIJKLMNOPQRSTUVW") == 33) &&
			(NumberTheory.getNumeralSystemBase("+B34.00123456789ABCDEFGIJKLMNOPQRSTUVWX") == 34) &&
			(NumberTheory.getNumeralSystemBase("+B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY") == 35) &&
			(NumberTheory.getNumeralSystemBase("+B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ") == 36)
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0043() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convOthBase2Decimal()";
			TestCommonTools.consolePrintTestApiStart(43, testDescr);
			if (
			(NumberTheory.convOthBase2Decimal("b1.") == 0) &&
			(NumberTheory.convOthBase2Decimal("b1.111") == 3) &&
			(NumberTheory.convOthBase2Decimal("b2.101") == 5) &&
			(NumberTheory.convOthBase2Decimal("b3.121") == 16) &&
			(NumberTheory.convOthBase2Decimal("b4.123") == 27) &&
			(NumberTheory.convOthBase2Decimal("b5.341") == 96) &&
			(NumberTheory.convOthBase2Decimal("b6.352") == 140) &&
			(NumberTheory.convOthBase2Decimal("b7.256") == 139) &&
			(NumberTheory.convOthBase2Decimal("b8.376") == 254) &&
			(NumberTheory.convOthBase2Decimal("o.376") == 254) &&
			(NumberTheory.convOthBase2Decimal("b.101") == 5) &&
			(NumberTheory.convOthBase2Decimal("b9.821") == 667) &&
			(NumberTheory.convOthBase2Decimal("b10.394") == 394) &&
			(NumberTheory.convOthBase2Decimal("b11.3A7") == 480) &&
			(NumberTheory.convOthBase2Decimal("b12.A5B") == 1511) &&
			(NumberTheory.convOthBase2Decimal("b13.ACB") == 1857) &&
			(NumberTheory.convOthBase2Decimal("b14.2AD") == 545) &&
			(NumberTheory.convOthBase2Decimal("b15.BE4") == 2689) &&
			(NumberTheory.convOthBase2Decimal("b16.FA2") == 4002) &&
			(NumberTheory.convOthBase2Decimal("h.FA2") == 4002) &&
			(NumberTheory.convOthBase2Decimal("b17.AG6") == 3168) &&
			(NumberTheory.convOthBase2Decimal("b18.FGH") == 5165) &&
			(NumberTheory.convOthBase2Decimal("b19.2I3") == 1067) &&
			(NumberTheory.convOthBase2Decimal("b20.9CJ") == 3859) &&
			(NumberTheory.convOthBase2Decimal("b21.K5F") == 8940) &&
			(NumberTheory.convOthBase2Decimal("b22.FL5") == 7727) &&
			(NumberTheory.convOthBase2Decimal("b23.1AM") == 781) &&
			(NumberTheory.convOthBase2Decimal("b24.5ND") == 3445) &&
			(NumberTheory.convOthBase2Decimal("b25.5ND5C") == 2320762) &&
			(NumberTheory.convOthBase2Decimal("b26.3KPB5") == 1739639) &&
			(NumberTheory.convOthBase2Decimal("b27.IQH67") == 10090258) &&
			(NumberTheory.convOthBase2Decimal("b28.RKHB2") == 17048390) &&
			(NumberTheory.convOthBase2Decimal("b29.8BIFS") == 5942128) &&
			(NumberTheory.convOthBase2Decimal("b30.2TGJB") == 2417981) &&
			(NumberTheory.convOthBase2Decimal("b31.6PUC0") == 6315103) &&
			(NumberTheory.convOthBase2Decimal("b32.C0PV0") == 12609504) &&
			(NumberTheory.convOthBase2Decimal("b33.V000W") == 36763583) &&
			(NumberTheory.convOthBase2Decimal("b34.NP2XW") == 31721794) &&
			(NumberTheory.convOthBase2Decimal("b35.120Y0") == 1587565) &&
			(NumberTheory.convOthBase2Decimal("b36.ZZZZZ") == 60466175) &&
			(NumberTheory.convOthBase2Decimal("B1.") == 0) &&
			(NumberTheory.convOthBase2Decimal("B1.111") == 3) &&
			(NumberTheory.convOthBase2Decimal("B2.00101") == 5) &&
			(NumberTheory.convOthBase2Decimal("B3.00121") == 16) &&
			(NumberTheory.convOthBase2Decimal("B4.00123") == 27) &&
			(NumberTheory.convOthBase2Decimal("B5.00341") == 96) &&
			(NumberTheory.convOthBase2Decimal("B6.00352") == 140) &&
			(NumberTheory.convOthBase2Decimal("B7.00256") == 139) &&
			(NumberTheory.convOthBase2Decimal("B8.00376") == 254) &&
			(NumberTheory.convOthBase2Decimal("O.00376") == 254) &&
			(NumberTheory.convOthBase2Decimal("B.00101") == 5) &&
			(NumberTheory.convOthBase2Decimal("B9.00821") == 667) &&
			(NumberTheory.convOthBase2Decimal("B10.00394") == 394) &&
			(NumberTheory.convOthBase2Decimal("B11.003a7") == 480) &&
			(NumberTheory.convOthBase2Decimal("B12.00a5b") == 1511) &&
			(NumberTheory.convOthBase2Decimal("B13.00acb") == 1857) &&
			(NumberTheory.convOthBase2Decimal("B14.002ad") == 545) &&
			(NumberTheory.convOthBase2Decimal("B15.00be4") == 2689) &&
			(NumberTheory.convOthBase2Decimal("B16.00fa2") == 4002) &&
			(NumberTheory.convOthBase2Decimal("H.00fa2") == 4002) &&
			(NumberTheory.convOthBase2Decimal("B17.00ag6") == 3168) &&
			(NumberTheory.convOthBase2Decimal("B18.00fgh") == 5165) &&
			(NumberTheory.convOthBase2Decimal("B19.002i3") == 1067) &&
			(NumberTheory.convOthBase2Decimal("B20.009cj") == 3859) &&
			(NumberTheory.convOthBase2Decimal("B21.00k5f") == 8940) &&
			(NumberTheory.convOthBase2Decimal("B22.00fl5") == 7727) &&
			(NumberTheory.convOthBase2Decimal("B23.001am") == 781) &&
			(NumberTheory.convOthBase2Decimal("B24.005nd") == 3445) &&
			(NumberTheory.convOthBase2Decimal("B25.005nd5c") == 2320762) &&
			(NumberTheory.convOthBase2Decimal("B26.003kpb5") == 1739639) &&
			(NumberTheory.convOthBase2Decimal("B27.00iqh67") == 10090258) &&
			(NumberTheory.convOthBase2Decimal("B28.00rkhb2") == 17048390) &&
			(NumberTheory.convOthBase2Decimal("B29.008bifs") == 5942128) &&
			(NumberTheory.convOthBase2Decimal("B30.002tgjb") == 2417981) &&
			(NumberTheory.convOthBase2Decimal("B31.006puc0") == 6315103) &&
			(NumberTheory.convOthBase2Decimal("B32.00c0pv0") == 12609504) &&
			(NumberTheory.convOthBase2Decimal("B33.00v000w") == 36763583) &&
			(NumberTheory.convOthBase2Decimal("B34.00np2xw") == 31721794) &&
			(NumberTheory.convOthBase2Decimal("B35.00120y0") == 1587565) &&
			(NumberTheory.convOthBase2Decimal("B36.00zzzzz") == 60466175) &&
			(NumberTheory.convOthBase2Decimal("+b1.") == 0) &&
			(NumberTheory.convOthBase2Decimal("+b1.111") == 3) &&
			(NumberTheory.convOthBase2Decimal("+b2.101") == 5) &&
			(NumberTheory.convOthBase2Decimal("+b3.121") == 16) &&
			(NumberTheory.convOthBase2Decimal("+b4.123") == 27) &&
			(NumberTheory.convOthBase2Decimal("+b5.341") == 96) &&
			(NumberTheory.convOthBase2Decimal("+b6.352") == 140) &&
			(NumberTheory.convOthBase2Decimal("+b7.256") == 139) &&
			(NumberTheory.convOthBase2Decimal("+b8.376") == 254) &&
			(NumberTheory.convOthBase2Decimal("+o.376") == 254) &&
			(NumberTheory.convOthBase2Decimal("+b.101") == 5) &&
			(NumberTheory.convOthBase2Decimal("+b9.821") == 667) &&
			(NumberTheory.convOthBase2Decimal("+b10.394") == 394) &&
			(NumberTheory.convOthBase2Decimal("+b11.3A7") == 480) &&
			(NumberTheory.convOthBase2Decimal("+b12.A5B") == 1511) &&
			(NumberTheory.convOthBase2Decimal("+b13.ACB") == 1857) &&
			(NumberTheory.convOthBase2Decimal("+b14.2AD") == 545) &&
			(NumberTheory.convOthBase2Decimal("+b15.BE4") == 2689) &&
			(NumberTheory.convOthBase2Decimal("+b16.FA2") == 4002) &&
			(NumberTheory.convOthBase2Decimal("+h.FA2") == 4002) &&
			(NumberTheory.convOthBase2Decimal("+b17.AG6") == 3168) &&
			(NumberTheory.convOthBase2Decimal("+b18.FGH") == 5165) &&
			(NumberTheory.convOthBase2Decimal("+b19.2I3") == 1067) &&
			(NumberTheory.convOthBase2Decimal("+b20.9CJ") == 3859) &&
			(NumberTheory.convOthBase2Decimal("+b21.K5F") == 8940) &&
			(NumberTheory.convOthBase2Decimal("+b22.FL5") == 7727) &&
			(NumberTheory.convOthBase2Decimal("+b23.1AM") == 781) &&
			(NumberTheory.convOthBase2Decimal("+b24.5ND") == 3445) &&
			(NumberTheory.convOthBase2Decimal("+b25.5ND5C") == 2320762) &&
			(NumberTheory.convOthBase2Decimal("+b26.3KPB5") == 1739639) &&
			(NumberTheory.convOthBase2Decimal("+b27.IQH67") == 10090258) &&
			(NumberTheory.convOthBase2Decimal("+b28.RKHB2") == 17048390) &&
			(NumberTheory.convOthBase2Decimal("+b29.8BIFS") == 5942128) &&
			(NumberTheory.convOthBase2Decimal("+b30.2TGJB") == 2417981) &&
			(NumberTheory.convOthBase2Decimal("+b31.6PUC0") == 6315103) &&
			(NumberTheory.convOthBase2Decimal("+b32.C0PV0") == 12609504) &&
			(NumberTheory.convOthBase2Decimal("+b33.V000W") == 36763583) &&
			(NumberTheory.convOthBase2Decimal("+b34.NP2XW") == 31721794) &&
			(NumberTheory.convOthBase2Decimal("+b35.120Y0") == 1587565) &&
			(NumberTheory.convOthBase2Decimal("+b36.ZZZZZ") == 60466175) &&
			(NumberTheory.convOthBase2Decimal("+B1.") == 0) &&
			(NumberTheory.convOthBase2Decimal("+B1.111") == 3) &&
			(NumberTheory.convOthBase2Decimal("+B2.00101") == 5) &&
			(NumberTheory.convOthBase2Decimal("+B3.00121") == 16) &&
			(NumberTheory.convOthBase2Decimal("+B4.00123") == 27) &&
			(NumberTheory.convOthBase2Decimal("+B5.00341") == 96) &&
			(NumberTheory.convOthBase2Decimal("+B6.00352") == 140) &&
			(NumberTheory.convOthBase2Decimal("+B7.00256") == 139) &&
			(NumberTheory.convOthBase2Decimal("+B8.00376") == 254) &&
			(NumberTheory.convOthBase2Decimal("+O.00376") == 254) &&
			(NumberTheory.convOthBase2Decimal("+B.00101") == 5) &&
			(NumberTheory.convOthBase2Decimal("+B9.00821") == 667) &&
			(NumberTheory.convOthBase2Decimal("+B10.00394") == 394) &&
			(NumberTheory.convOthBase2Decimal("+B11.003a7") == 480) &&
			(NumberTheory.convOthBase2Decimal("+B12.00a5b") == 1511) &&
			(NumberTheory.convOthBase2Decimal("+B13.00acb") == 1857) &&
			(NumberTheory.convOthBase2Decimal("+B14.002ad") == 545) &&
			(NumberTheory.convOthBase2Decimal("+B15.00be4") == 2689) &&
			(NumberTheory.convOthBase2Decimal("+B16.00fa2") == 4002) &&
			(NumberTheory.convOthBase2Decimal("+H.00fa2") == 4002) &&
			(NumberTheory.convOthBase2Decimal("+B17.00ag6") == 3168) &&
			(NumberTheory.convOthBase2Decimal("+B18.00fgh") == 5165) &&
			(NumberTheory.convOthBase2Decimal("+B19.002i3") == 1067) &&
			(NumberTheory.convOthBase2Decimal("+B20.009cj") == 3859) &&
			(NumberTheory.convOthBase2Decimal("+B21.00k5f") == 8940) &&
			(NumberTheory.convOthBase2Decimal("+B22.00fl5") == 7727) &&
			(NumberTheory.convOthBase2Decimal("+B23.001am") == 781) &&
			(NumberTheory.convOthBase2Decimal("+B24.005nd") == 3445) &&
			(NumberTheory.convOthBase2Decimal("+B25.005nd5c") == 2320762) &&
			(NumberTheory.convOthBase2Decimal("+B26.003kpb5") == 1739639) &&
			(NumberTheory.convOthBase2Decimal("+B27.00iqh67") == 10090258) &&
			(NumberTheory.convOthBase2Decimal("+B28.00rkhb2") == 17048390) &&
			(NumberTheory.convOthBase2Decimal("+B29.008bifs") == 5942128) &&
			(NumberTheory.convOthBase2Decimal("+B30.002tgjb") == 2417981) &&
			(NumberTheory.convOthBase2Decimal("+B31.006puc0") == 6315103) &&
			(NumberTheory.convOthBase2Decimal("+B32.00c0pv0") == 12609504) &&
			(NumberTheory.convOthBase2Decimal("+B33.00v000w") == 36763583) &&
			(NumberTheory.convOthBase2Decimal("+B34.00np2xw") == 31721794) &&
			(NumberTheory.convOthBase2Decimal("+B35.00120y0") == 1587565) &&
			(NumberTheory.convOthBase2Decimal("+B36.00zzzzz") == 60466175) &&
			(NumberTheory.convOthBase2Decimal("-b1.") == -0) &&
			(NumberTheory.convOthBase2Decimal("-b1.111") == -3) &&
			(NumberTheory.convOthBase2Decimal("-b2.101") == -5) &&
			(NumberTheory.convOthBase2Decimal("-b3.121") == -16) &&
			(NumberTheory.convOthBase2Decimal("-b4.123") == -27) &&
			(NumberTheory.convOthBase2Decimal("-b5.341") == -96) &&
			(NumberTheory.convOthBase2Decimal("-b6.352") == -140) &&
			(NumberTheory.convOthBase2Decimal("-b7.256") == -139) &&
			(NumberTheory.convOthBase2Decimal("-b8.376") == -254) &&
			(NumberTheory.convOthBase2Decimal("-o.376") == -254) &&
			(NumberTheory.convOthBase2Decimal("-b.101") == -5) &&
			(NumberTheory.convOthBase2Decimal("-b9.821") == -667) &&
			(NumberTheory.convOthBase2Decimal("-b10.394") == -394) &&
			(NumberTheory.convOthBase2Decimal("-b11.3A7") == -480) &&
			(NumberTheory.convOthBase2Decimal("-b12.A5B") == -1511) &&
			(NumberTheory.convOthBase2Decimal("-b13.ACB") == -1857) &&
			(NumberTheory.convOthBase2Decimal("-b14.2AD") == -545) &&
			(NumberTheory.convOthBase2Decimal("-b15.BE4") == -2689) &&
			(NumberTheory.convOthBase2Decimal("-b16.FA2") == -4002) &&
			(NumberTheory.convOthBase2Decimal("-h.FA2") == -4002) &&
			(NumberTheory.convOthBase2Decimal("-b17.AG6") == -3168) &&
			(NumberTheory.convOthBase2Decimal("-b18.FGH") == -5165) &&
			(NumberTheory.convOthBase2Decimal("-b19.2I3") == -1067) &&
			(NumberTheory.convOthBase2Decimal("-b20.9CJ") == -3859) &&
			(NumberTheory.convOthBase2Decimal("-b21.K5F") == -8940) &&
			(NumberTheory.convOthBase2Decimal("-b22.FL5") == -7727) &&
			(NumberTheory.convOthBase2Decimal("-b23.1AM") == -781) &&
			(NumberTheory.convOthBase2Decimal("-b24.5ND") == -3445) &&
			(NumberTheory.convOthBase2Decimal("-b25.5ND5C") == -2320762) &&
			(NumberTheory.convOthBase2Decimal("-b26.3KPB5") == -1739639) &&
			(NumberTheory.convOthBase2Decimal("-b27.IQH67") == -10090258) &&
			(NumberTheory.convOthBase2Decimal("-b28.RKHB2") == -17048390) &&
			(NumberTheory.convOthBase2Decimal("-b29.8BIFS") == -5942128) &&
			(NumberTheory.convOthBase2Decimal("-b30.2TGJB") == -2417981) &&
			(NumberTheory.convOthBase2Decimal("-b31.6PUC0") == -6315103) &&
			(NumberTheory.convOthBase2Decimal("-b32.C0PV0") == -12609504) &&
			(NumberTheory.convOthBase2Decimal("-b33.V000W") == -36763583) &&
			(NumberTheory.convOthBase2Decimal("-b34.NP2XW") == -31721794) &&
			(NumberTheory.convOthBase2Decimal("-b35.120Y0") == -1587565) &&
			(NumberTheory.convOthBase2Decimal("-b36.ZZZZZ") == -60466175) &&
			(NumberTheory.convOthBase2Decimal("-B1.") == -0) &&
			(NumberTheory.convOthBase2Decimal("-B1.111") == -3) &&
			(NumberTheory.convOthBase2Decimal("-B2.00101") == -5) &&
			(NumberTheory.convOthBase2Decimal("-B3.00121") == -16) &&
			(NumberTheory.convOthBase2Decimal("-B4.00123") == -27) &&
			(NumberTheory.convOthBase2Decimal("-B5.00341") == -96) &&
			(NumberTheory.convOthBase2Decimal("-B6.00352") == -140) &&
			(NumberTheory.convOthBase2Decimal("-B7.00256") == -139) &&
			(NumberTheory.convOthBase2Decimal("-B8.00376") == -254) &&
			(NumberTheory.convOthBase2Decimal("-O.00376") == -254) &&
			(NumberTheory.convOthBase2Decimal("-B.00101") == -5) &&
			(NumberTheory.convOthBase2Decimal("-B9.00821") == -667) &&
			(NumberTheory.convOthBase2Decimal("-B10.00394") == -394) &&
			(NumberTheory.convOthBase2Decimal("-B11.003a7") == -480) &&
			(NumberTheory.convOthBase2Decimal("-B12.00a5b") == -1511) &&
			(NumberTheory.convOthBase2Decimal("-B13.00acb") == -1857) &&
			(NumberTheory.convOthBase2Decimal("-B14.002ad") == -545) &&
			(NumberTheory.convOthBase2Decimal("-B15.00be4") == -2689) &&
			(NumberTheory.convOthBase2Decimal("-B16.00fa2") == -4002) &&
			(NumberTheory.convOthBase2Decimal("-H.00fa2") == -4002) &&
			(NumberTheory.convOthBase2Decimal("-B17.00ag6") == -3168) &&
			(NumberTheory.convOthBase2Decimal("-B18.00fgh") == -5165) &&
			(NumberTheory.convOthBase2Decimal("-B19.002i3") == -1067) &&
			(NumberTheory.convOthBase2Decimal("-B20.009cj") == -3859) &&
			(NumberTheory.convOthBase2Decimal("-B21.00k5f") == -8940) &&
			(NumberTheory.convOthBase2Decimal("-B22.00fl5") == -7727) &&
			(NumberTheory.convOthBase2Decimal("-B23.001am") == -781) &&
			(NumberTheory.convOthBase2Decimal("-B24.005nd") == -3445) &&
			(NumberTheory.convOthBase2Decimal("-B25.005nd5c") == -2320762) &&
			(NumberTheory.convOthBase2Decimal("-B26.003kpb5") == -1739639) &&
			(NumberTheory.convOthBase2Decimal("-B27.00iqh67") == -10090258) &&
			(NumberTheory.convOthBase2Decimal("-B28.00rkhb2") == -17048390) &&
			(NumberTheory.convOthBase2Decimal("-B29.008bifs") == -5942128) &&
			(NumberTheory.convOthBase2Decimal("-B30.002tgjb") == -2417981) &&
			(NumberTheory.convOthBase2Decimal("-B31.006puc0") == -6315103) &&
			(NumberTheory.convOthBase2Decimal("-B32.00c0pv0") == -12609504) &&
			(NumberTheory.convOthBase2Decimal("-B33.00v000w") == -36763583) &&
			(NumberTheory.convOthBase2Decimal("-B34.00np2xw") == -31721794) &&
			(NumberTheory.convOthBase2Decimal("-B35.00120y0") == -1587565) &&
			(NumberTheory.convOthBase2Decimal("-B36.00zzzzz") == -60466175)
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0044() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convDecimal2OthBase()";
			TestCommonTools.consolePrintTestApiStart(44, testDescr);
			if (
			(NumberTheory.convDecimal2OthBase(0, 1).Equals("")) &&
			(NumberTheory.convDecimal2OthBase(3, 1).Equals("111")) &&
			(NumberTheory.convDecimal2OthBase(5, 2).Equals("101")) &&
			(NumberTheory.convDecimal2OthBase(16, 3).Equals("121")) &&
			(NumberTheory.convDecimal2OthBase(27, 4).Equals("123")) &&
			(NumberTheory.convDecimal2OthBase(96, 5).Equals("341")) &&
			(NumberTheory.convDecimal2OthBase(140, 6).Equals("352")) &&
			(NumberTheory.convDecimal2OthBase(139, 7).Equals("256")) &&
			(NumberTheory.convDecimal2OthBase(254, 8).Equals("376")) &&
			(NumberTheory.convDecimal2OthBase(667, 9).Equals("821")) &&
			(NumberTheory.convDecimal2OthBase(394, 10).Equals("394")) &&
			(NumberTheory.convDecimal2OthBase(480, 11).Equals("3A7")) &&
			(NumberTheory.convDecimal2OthBase(1511, 12).Equals("A5B")) &&
			(NumberTheory.convDecimal2OthBase(1857, 13).Equals("ACB")) &&
			(NumberTheory.convDecimal2OthBase(545, 14).Equals("2AD")) &&
			(NumberTheory.convDecimal2OthBase(2689, 15).Equals("BE4")) &&
			(NumberTheory.convDecimal2OthBase(4002, 16).Equals("FA2")) &&
			(NumberTheory.convDecimal2OthBase(3168, 17).Equals("AG6")) &&
			(NumberTheory.convDecimal2OthBase(5165, 18).Equals("FGH")) &&
			(NumberTheory.convDecimal2OthBase(1067, 19).Equals("2I3")) &&
			(NumberTheory.convDecimal2OthBase(3859, 20).Equals("9CJ")) &&
			(NumberTheory.convDecimal2OthBase(8940, 21).Equals("K5F")) &&
			(NumberTheory.convDecimal2OthBase(7727, 22).Equals("FL5")) &&
			(NumberTheory.convDecimal2OthBase(781, 23).Equals("1AM")) &&
			(NumberTheory.convDecimal2OthBase(3445, 24).Equals("5ND")) &&
			(NumberTheory.convDecimal2OthBase(2320762, 25).Equals("5ND5C")) &&
			(NumberTheory.convDecimal2OthBase(1739639, 26).Equals("3KPB5")) &&
			(NumberTheory.convDecimal2OthBase(10090258, 27).Equals("IQH67")) &&
			(NumberTheory.convDecimal2OthBase(17048390, 28).Equals("RKHB2")) &&
			(NumberTheory.convDecimal2OthBase(5942128, 29).Equals("8BIFS")) &&
			(NumberTheory.convDecimal2OthBase(2417981, 30).Equals("2TGJB")) &&
			(NumberTheory.convDecimal2OthBase(6315103, 31).Equals("6PUC0")) &&
			(NumberTheory.convDecimal2OthBase(12609504, 32).Equals("C0PV0")) &&
			(NumberTheory.convDecimal2OthBase(36763583, 33).Equals("V000W")) &&
			(NumberTheory.convDecimal2OthBase(31721794, 34).Equals("NP2XW")) &&
			(NumberTheory.convDecimal2OthBase(1587565, 35).Equals("120Y0")) &&
			(NumberTheory.convDecimal2OthBase(60466175, 36).Equals("ZZZZZ")) &&
			(NumberTheory.convDecimal2OthBase(-0, 1).Equals("")) &&
			(NumberTheory.convDecimal2OthBase(-3, 1).Equals("-111")) &&
			(NumberTheory.convDecimal2OthBase(-5, 2).Equals("-101")) &&
			(NumberTheory.convDecimal2OthBase(-16, 3).Equals("-121")) &&
			(NumberTheory.convDecimal2OthBase(-27, 4).Equals("-123")) &&
			(NumberTheory.convDecimal2OthBase(-96, 5).Equals("-341")) &&
			(NumberTheory.convDecimal2OthBase(-140, 6).Equals("-352")) &&
			(NumberTheory.convDecimal2OthBase(-139, 7).Equals("-256")) &&
			(NumberTheory.convDecimal2OthBase(-254, 8).Equals("-376")) &&
			(NumberTheory.convDecimal2OthBase(-667, 9).Equals("-821")) &&
			(NumberTheory.convDecimal2OthBase(-394, 10).Equals("-394")) &&
			(NumberTheory.convDecimal2OthBase(-480, 11).Equals("-3A7")) &&
			(NumberTheory.convDecimal2OthBase(-1511, 12).Equals("-A5B")) &&
			(NumberTheory.convDecimal2OthBase(-1857, 13).Equals("-ACB")) &&
			(NumberTheory.convDecimal2OthBase(-545, 14).Equals("-2AD")) &&
			(NumberTheory.convDecimal2OthBase(-2689, 15).Equals("-BE4")) &&
			(NumberTheory.convDecimal2OthBase(-4002, 16).Equals("-FA2")) &&
			(NumberTheory.convDecimal2OthBase(-3168, 17).Equals("-AG6")) &&
			(NumberTheory.convDecimal2OthBase(-5165, 18).Equals("-FGH")) &&
			(NumberTheory.convDecimal2OthBase(-1067, 19).Equals("-2I3")) &&
			(NumberTheory.convDecimal2OthBase(-3859, 20).Equals("-9CJ")) &&
			(NumberTheory.convDecimal2OthBase(-8940, 21).Equals("-K5F")) &&
			(NumberTheory.convDecimal2OthBase(-7727, 22).Equals("-FL5")) &&
			(NumberTheory.convDecimal2OthBase(-781, 23).Equals("-1AM")) &&
			(NumberTheory.convDecimal2OthBase(-3445, 24).Equals("-5ND")) &&
			(NumberTheory.convDecimal2OthBase(-2320762, 25).Equals("-5ND5C")) &&
			(NumberTheory.convDecimal2OthBase(-1739639, 26).Equals("-3KPB5")) &&
			(NumberTheory.convDecimal2OthBase(-10090258, 27).Equals("-IQH67")) &&
			(NumberTheory.convDecimal2OthBase(-17048390, 28).Equals("-RKHB2")) &&
			(NumberTheory.convDecimal2OthBase(-5942128, 29).Equals("-8BIFS")) &&
			(NumberTheory.convDecimal2OthBase(-2417981, 30).Equals("-2TGJB")) &&
			(NumberTheory.convDecimal2OthBase(-6315103, 31).Equals("-6PUC0")) &&
			(NumberTheory.convDecimal2OthBase(-12609504, 32).Equals("-C0PV0")) &&
			(NumberTheory.convDecimal2OthBase(-36763583, 33).Equals("-V000W")) &&
			(NumberTheory.convDecimal2OthBase(-31721794, 34).Equals("-NP2XW")) &&
			(NumberTheory.convDecimal2OthBase(-1587565, 35).Equals("-120Y0")) &&
			(NumberTheory.convDecimal2OthBase(-60466175, 36).Equals("-ZZZZZ")))
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0045() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convDecimal2OthBase() - format 0";
			TestCommonTools.consolePrintTestApiStart(45, testDescr);
			if (
			(NumberTheory.convDecimal2OthBase(0, 1, 0).Equals("")) &&
			(NumberTheory.convDecimal2OthBase(3, 1, 0).Equals("111")) &&
			(NumberTheory.convDecimal2OthBase(5, 2, 0).Equals("101")) &&
			(NumberTheory.convDecimal2OthBase(16, 3, 0).Equals("121")) &&
			(NumberTheory.convDecimal2OthBase(27, 4, 0).Equals("123")) &&
			(NumberTheory.convDecimal2OthBase(96, 5, 0).Equals("341")) &&
			(NumberTheory.convDecimal2OthBase(140, 6, 0).Equals("352")) &&
			(NumberTheory.convDecimal2OthBase(139, 7, 0).Equals("256")) &&
			(NumberTheory.convDecimal2OthBase(254, 8, 0).Equals("376")) &&
			(NumberTheory.convDecimal2OthBase(667, 9, 0).Equals("821")) &&
			(NumberTheory.convDecimal2OthBase(394, 10, 0).Equals("394")) &&
			(NumberTheory.convDecimal2OthBase(480, 11, 0).Equals("3A7")) &&
			(NumberTheory.convDecimal2OthBase(1511, 12, 0).Equals("A5B")) &&
			(NumberTheory.convDecimal2OthBase(1857, 13, 0).Equals("ACB")) &&
			(NumberTheory.convDecimal2OthBase(545, 14, 0).Equals("2AD")) &&
			(NumberTheory.convDecimal2OthBase(2689, 15, 0).Equals("BE4")) &&
			(NumberTheory.convDecimal2OthBase(4002, 16, 0).Equals("FA2")) &&
			(NumberTheory.convDecimal2OthBase(3168, 17, 0).Equals("AG6")) &&
			(NumberTheory.convDecimal2OthBase(5165, 18, 0).Equals("FGH")) &&
			(NumberTheory.convDecimal2OthBase(1067, 19, 0).Equals("2I3")) &&
			(NumberTheory.convDecimal2OthBase(3859, 20, 0).Equals("9CJ")) &&
			(NumberTheory.convDecimal2OthBase(8940, 21, 0).Equals("K5F")) &&
			(NumberTheory.convDecimal2OthBase(7727, 22, 0).Equals("FL5")) &&
			(NumberTheory.convDecimal2OthBase(781, 23, 0).Equals("1AM")) &&
			(NumberTheory.convDecimal2OthBase(3445, 24, 0).Equals("5ND")) &&
			(NumberTheory.convDecimal2OthBase(2320762, 25, 0).Equals("5ND5C")) &&
			(NumberTheory.convDecimal2OthBase(1739639, 26, 0).Equals("3KPB5")) &&
			(NumberTheory.convDecimal2OthBase(10090258, 27, 0).Equals("IQH67")) &&
			(NumberTheory.convDecimal2OthBase(17048390, 28, 0).Equals("RKHB2")) &&
			(NumberTheory.convDecimal2OthBase(5942128, 29, 0).Equals("8BIFS")) &&
			(NumberTheory.convDecimal2OthBase(2417981, 30, 0).Equals("2TGJB")) &&
			(NumberTheory.convDecimal2OthBase(6315103, 31, 0).Equals("6PUC0")) &&
			(NumberTheory.convDecimal2OthBase(12609504, 32, 0).Equals("C0PV0")) &&
			(NumberTheory.convDecimal2OthBase(36763583, 33, 0).Equals("V000W")) &&
			(NumberTheory.convDecimal2OthBase(31721794, 34, 0).Equals("NP2XW")) &&
			(NumberTheory.convDecimal2OthBase(1587565, 35, 0).Equals("120Y0")) &&
			(NumberTheory.convDecimal2OthBase(60466175, 36, 0).Equals("ZZZZZ")) &&
			(NumberTheory.convDecimal2OthBase(-0, 1, 0).Equals("")) &&
			(NumberTheory.convDecimal2OthBase(-3, 1, 0).Equals("-111")) &&
			(NumberTheory.convDecimal2OthBase(-5, 2, 0).Equals("-101")) &&
			(NumberTheory.convDecimal2OthBase(-16, 3, 0).Equals("-121")) &&
			(NumberTheory.convDecimal2OthBase(-27, 4, 0).Equals("-123")) &&
			(NumberTheory.convDecimal2OthBase(-96, 5, 0).Equals("-341")) &&
			(NumberTheory.convDecimal2OthBase(-140, 6, 0).Equals("-352")) &&
			(NumberTheory.convDecimal2OthBase(-139, 7, 0).Equals("-256")) &&
			(NumberTheory.convDecimal2OthBase(-254, 8, 0).Equals("-376")) &&
			(NumberTheory.convDecimal2OthBase(-667, 9, 0).Equals("-821")) &&
			(NumberTheory.convDecimal2OthBase(-394, 10, 0).Equals("-394")) &&
			(NumberTheory.convDecimal2OthBase(-480, 11, 0).Equals("-3A7")) &&
			(NumberTheory.convDecimal2OthBase(-1511, 12, 0).Equals("-A5B")) &&
			(NumberTheory.convDecimal2OthBase(-1857, 13, 0).Equals("-ACB")) &&
			(NumberTheory.convDecimal2OthBase(-545, 14, 0).Equals("-2AD")) &&
			(NumberTheory.convDecimal2OthBase(-2689, 15, 0).Equals("-BE4")) &&
			(NumberTheory.convDecimal2OthBase(-4002, 16, 0).Equals("-FA2")) &&
			(NumberTheory.convDecimal2OthBase(-3168, 17, 0).Equals("-AG6")) &&
			(NumberTheory.convDecimal2OthBase(-5165, 18, 0).Equals("-FGH")) &&
			(NumberTheory.convDecimal2OthBase(-1067, 19, 0).Equals("-2I3")) &&
			(NumberTheory.convDecimal2OthBase(-3859, 20, 0).Equals("-9CJ")) &&
			(NumberTheory.convDecimal2OthBase(-8940, 21, 0).Equals("-K5F")) &&
			(NumberTheory.convDecimal2OthBase(-7727, 22, 0).Equals("-FL5")) &&
			(NumberTheory.convDecimal2OthBase(-781, 23, 0).Equals("-1AM")) &&
			(NumberTheory.convDecimal2OthBase(-3445, 24, 0).Equals("-5ND")) &&
			(NumberTheory.convDecimal2OthBase(-2320762, 25, 0).Equals("-5ND5C")) &&
			(NumberTheory.convDecimal2OthBase(-1739639, 26, 0).Equals("-3KPB5")) &&
			(NumberTheory.convDecimal2OthBase(-10090258, 27, 0).Equals("-IQH67")) &&
			(NumberTheory.convDecimal2OthBase(-17048390, 28, 0).Equals("-RKHB2")) &&
			(NumberTheory.convDecimal2OthBase(-5942128, 29, 0).Equals("-8BIFS")) &&
			(NumberTheory.convDecimal2OthBase(-2417981, 30, 0).Equals("-2TGJB")) &&
			(NumberTheory.convDecimal2OthBase(-6315103, 31, 0).Equals("-6PUC0")) &&
			(NumberTheory.convDecimal2OthBase(-12609504, 32, 0).Equals("-C0PV0")) &&
			(NumberTheory.convDecimal2OthBase(-36763583, 33, 0).Equals("-V000W")) &&
			(NumberTheory.convDecimal2OthBase(-31721794, 34, 0).Equals("-NP2XW")) &&
			(NumberTheory.convDecimal2OthBase(-1587565, 35, 0).Equals("-120Y0")) &&
			(NumberTheory.convDecimal2OthBase(-60466175, 36, 0).Equals("-ZZZZZ")))
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0046() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convDecimal2OthBase() - format 1";
			TestCommonTools.consolePrintTestApiStart(46, testDescr);
			if (
			(NumberTheory.convDecimal2OthBase(0, 1, 1).Equals("b1.")) &&
			(NumberTheory.convDecimal2OthBase(3, 1, 1).Equals("b1.111")) &&
			(NumberTheory.convDecimal2OthBase(5, 2, 1).Equals("b2.101")) &&
			(NumberTheory.convDecimal2OthBase(16, 3, 1).Equals("b3.121")) &&
			(NumberTheory.convDecimal2OthBase(27, 4, 1).Equals("b4.123")) &&
			(NumberTheory.convDecimal2OthBase(96, 5, 1).Equals("b5.341")) &&
			(NumberTheory.convDecimal2OthBase(140, 6, 1).Equals("b6.352")) &&
			(NumberTheory.convDecimal2OthBase(139, 7, 1).Equals("b7.256")) &&
			(NumberTheory.convDecimal2OthBase(254, 8, 1).Equals("b8.376")) &&
			(NumberTheory.convDecimal2OthBase(667, 9, 1).Equals("b9.821")) &&
			(NumberTheory.convDecimal2OthBase(394, 10, 1).Equals("b10.394")) &&
			(NumberTheory.convDecimal2OthBase(480, 11, 1).Equals("b11.3A7")) &&
			(NumberTheory.convDecimal2OthBase(1511, 12, 1).Equals("b12.A5B")) &&
			(NumberTheory.convDecimal2OthBase(1857, 13, 1).Equals("b13.ACB")) &&
			(NumberTheory.convDecimal2OthBase(545, 14, 1).Equals("b14.2AD")) &&
			(NumberTheory.convDecimal2OthBase(2689, 15, 1).Equals("b15.BE4")) &&
			(NumberTheory.convDecimal2OthBase(4002, 16, 1).Equals("b16.FA2")) &&
			(NumberTheory.convDecimal2OthBase(3168, 17, 1).Equals("b17.AG6")) &&
			(NumberTheory.convDecimal2OthBase(5165, 18, 1).Equals("b18.FGH")) &&
			(NumberTheory.convDecimal2OthBase(1067, 19, 1).Equals("b19.2I3")) &&
			(NumberTheory.convDecimal2OthBase(3859, 20, 1).Equals("b20.9CJ")) &&
			(NumberTheory.convDecimal2OthBase(8940, 21, 1).Equals("b21.K5F")) &&
			(NumberTheory.convDecimal2OthBase(7727, 22, 1).Equals("b22.FL5")) &&
			(NumberTheory.convDecimal2OthBase(781, 23, 1).Equals("b23.1AM")) &&
			(NumberTheory.convDecimal2OthBase(3445, 24, 1).Equals("b24.5ND")) &&
			(NumberTheory.convDecimal2OthBase(2320762, 25, 1).Equals("b25.5ND5C")) &&
			(NumberTheory.convDecimal2OthBase(1739639, 26, 1).Equals("b26.3KPB5")) &&
			(NumberTheory.convDecimal2OthBase(10090258, 27, 1).Equals("b27.IQH67")) &&
			(NumberTheory.convDecimal2OthBase(17048390, 28, 1).Equals("b28.RKHB2")) &&
			(NumberTheory.convDecimal2OthBase(5942128, 29, 1).Equals("b29.8BIFS")) &&
			(NumberTheory.convDecimal2OthBase(2417981, 30, 1).Equals("b30.2TGJB")) &&
			(NumberTheory.convDecimal2OthBase(6315103, 31, 1).Equals("b31.6PUC0")) &&
			(NumberTheory.convDecimal2OthBase(12609504, 32, 1).Equals("b32.C0PV0")) &&
			(NumberTheory.convDecimal2OthBase(36763583, 33, 1).Equals("b33.V000W")) &&
			(NumberTheory.convDecimal2OthBase(31721794, 34, 1).Equals("b34.NP2XW")) &&
			(NumberTheory.convDecimal2OthBase(1587565, 35, 1).Equals("b35.120Y0")) &&
			(NumberTheory.convDecimal2OthBase(60466175, 36, 1).Equals("b36.ZZZZZ")) &&
			(NumberTheory.convDecimal2OthBase(-0, 1, 1).Equals("b1.")) &&
			(NumberTheory.convDecimal2OthBase(-3, 1, 1).Equals("-b1.111")) &&
			(NumberTheory.convDecimal2OthBase(-5, 2, 1).Equals("-b2.101")) &&
			(NumberTheory.convDecimal2OthBase(-16, 3, 1).Equals("-b3.121")) &&
			(NumberTheory.convDecimal2OthBase(-27, 4, 1).Equals("-b4.123")) &&
			(NumberTheory.convDecimal2OthBase(-96, 5, 1).Equals("-b5.341")) &&
			(NumberTheory.convDecimal2OthBase(-140, 6, 1).Equals("-b6.352")) &&
			(NumberTheory.convDecimal2OthBase(-139, 7, 1).Equals("-b7.256")) &&
			(NumberTheory.convDecimal2OthBase(-254, 8, 1).Equals("-b8.376")) &&
			(NumberTheory.convDecimal2OthBase(-667, 9, 1).Equals("-b9.821")) &&
			(NumberTheory.convDecimal2OthBase(-394, 10, 1).Equals("-b10.394")) &&
			(NumberTheory.convDecimal2OthBase(-480, 11, 1).Equals("-b11.3A7")) &&
			(NumberTheory.convDecimal2OthBase(-1511, 12, 1).Equals("-b12.A5B")) &&
			(NumberTheory.convDecimal2OthBase(-1857, 13, 1).Equals("-b13.ACB")) &&
			(NumberTheory.convDecimal2OthBase(-545, 14, 1).Equals("-b14.2AD")) &&
			(NumberTheory.convDecimal2OthBase(-2689, 15, 1).Equals("-b15.BE4")) &&
			(NumberTheory.convDecimal2OthBase(-4002, 16, 1).Equals("-b16.FA2")) &&
			(NumberTheory.convDecimal2OthBase(-3168, 17, 1).Equals("-b17.AG6")) &&
			(NumberTheory.convDecimal2OthBase(-5165, 18, 1).Equals("-b18.FGH")) &&
			(NumberTheory.convDecimal2OthBase(-1067, 19, 1).Equals("-b19.2I3")) &&
			(NumberTheory.convDecimal2OthBase(-3859, 20, 1).Equals("-b20.9CJ")) &&
			(NumberTheory.convDecimal2OthBase(-8940, 21, 1).Equals("-b21.K5F")) &&
			(NumberTheory.convDecimal2OthBase(-7727, 22, 1).Equals("-b22.FL5")) &&
			(NumberTheory.convDecimal2OthBase(-781, 23, 1).Equals("-b23.1AM")) &&
			(NumberTheory.convDecimal2OthBase(-3445, 24, 1).Equals("-b24.5ND")) &&
			(NumberTheory.convDecimal2OthBase(-2320762, 25, 1).Equals("-b25.5ND5C")) &&
			(NumberTheory.convDecimal2OthBase(-1739639, 26, 1).Equals("-b26.3KPB5")) &&
			(NumberTheory.convDecimal2OthBase(-10090258, 27, 1).Equals("-b27.IQH67")) &&
			(NumberTheory.convDecimal2OthBase(-17048390, 28, 1).Equals("-b28.RKHB2")) &&
			(NumberTheory.convDecimal2OthBase(-5942128, 29, 1).Equals("-b29.8BIFS")) &&
			(NumberTheory.convDecimal2OthBase(-2417981, 30, 1).Equals("-b30.2TGJB")) &&
			(NumberTheory.convDecimal2OthBase(-6315103, 31, 1).Equals("-b31.6PUC0")) &&
			(NumberTheory.convDecimal2OthBase(-12609504, 32, 1).Equals("-b32.C0PV0")) &&
			(NumberTheory.convDecimal2OthBase(-36763583, 33, 1).Equals("-b33.V000W")) &&
			(NumberTheory.convDecimal2OthBase(-31721794, 34, 1).Equals("-b34.NP2XW")) &&
			(NumberTheory.convDecimal2OthBase(-1587565, 35, 1).Equals("-b35.120Y0")) &&
			(NumberTheory.convDecimal2OthBase(-60466175, 36, 1).Equals("-b36.ZZZZZ"))
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0047() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convDecimal2OthBase() - format 2";
			TestCommonTools.consolePrintTestApiStart(47, testDescr);
			if (
			(NumberTheory.convDecimal2OthBase(0, 1, 2).Equals("b1.")) &&
			(NumberTheory.convDecimal2OthBase(3, 1, 2).Equals("b1.111")) &&
			(NumberTheory.convDecimal2OthBase(5, 2, 2).Equals("b.101")) &&
			(NumberTheory.convDecimal2OthBase(16, 3, 2).Equals("b3.121")) &&
			(NumberTheory.convDecimal2OthBase(27, 4, 2).Equals("b4.123")) &&
			(NumberTheory.convDecimal2OthBase(96, 5, 2).Equals("b5.341")) &&
			(NumberTheory.convDecimal2OthBase(140, 6, 2).Equals("b6.352")) &&
			(NumberTheory.convDecimal2OthBase(139, 7, 2).Equals("b7.256")) &&
			(NumberTheory.convDecimal2OthBase(254, 8, 2).Equals("o.376")) &&
			(NumberTheory.convDecimal2OthBase(667, 9, 2).Equals("b9.821")) &&
			(NumberTheory.convDecimal2OthBase(394, 10, 2).Equals("b10.394")) &&
			(NumberTheory.convDecimal2OthBase(480, 11, 2).Equals("b11.3A7")) &&
			(NumberTheory.convDecimal2OthBase(1511, 12, 2).Equals("b12.A5B")) &&
			(NumberTheory.convDecimal2OthBase(1857, 13, 2).Equals("b13.ACB")) &&
			(NumberTheory.convDecimal2OthBase(545, 14, 2).Equals("b14.2AD")) &&
			(NumberTheory.convDecimal2OthBase(2689, 15, 2).Equals("b15.BE4")) &&
			(NumberTheory.convDecimal2OthBase(4002, 16, 2).Equals("h.FA2")) &&
			(NumberTheory.convDecimal2OthBase(3168, 17, 2).Equals("b17.AG6")) &&
			(NumberTheory.convDecimal2OthBase(5165, 18, 2).Equals("b18.FGH")) &&
			(NumberTheory.convDecimal2OthBase(1067, 19, 2).Equals("b19.2I3")) &&
			(NumberTheory.convDecimal2OthBase(3859, 20, 2).Equals("b20.9CJ")) &&
			(NumberTheory.convDecimal2OthBase(8940, 21, 2).Equals("b21.K5F")) &&
			(NumberTheory.convDecimal2OthBase(7727, 22, 2).Equals("b22.FL5")) &&
			(NumberTheory.convDecimal2OthBase(781, 23, 2).Equals("b23.1AM")) &&
			(NumberTheory.convDecimal2OthBase(3445, 24, 2).Equals("b24.5ND")) &&
			(NumberTheory.convDecimal2OthBase(2320762, 25, 2).Equals("b25.5ND5C")) &&
			(NumberTheory.convDecimal2OthBase(1739639, 26, 2).Equals("b26.3KPB5")) &&
			(NumberTheory.convDecimal2OthBase(10090258, 27, 2).Equals("b27.IQH67")) &&
			(NumberTheory.convDecimal2OthBase(17048390, 28, 2).Equals("b28.RKHB2")) &&
			(NumberTheory.convDecimal2OthBase(5942128, 29, 2).Equals("b29.8BIFS")) &&
			(NumberTheory.convDecimal2OthBase(2417981, 30, 2).Equals("b30.2TGJB")) &&
			(NumberTheory.convDecimal2OthBase(6315103, 31, 2).Equals("b31.6PUC0")) &&
			(NumberTheory.convDecimal2OthBase(12609504, 32, 2).Equals("b32.C0PV0")) &&
			(NumberTheory.convDecimal2OthBase(36763583, 33, 2).Equals("b33.V000W")) &&
			(NumberTheory.convDecimal2OthBase(31721794, 34, 2).Equals("b34.NP2XW")) &&
			(NumberTheory.convDecimal2OthBase(1587565, 35, 2).Equals("b35.120Y0")) &&
			(NumberTheory.convDecimal2OthBase(60466175, 36, 2).Equals("b36.ZZZZZ")) &&
			(NumberTheory.convDecimal2OthBase(-0, 1, 2).Equals("b1.")) &&
			(NumberTheory.convDecimal2OthBase(-3, 1, 2).Equals("-b1.111")) &&
			(NumberTheory.convDecimal2OthBase(-5, 2, 2).Equals("-b.101")) &&
			(NumberTheory.convDecimal2OthBase(-16, 3, 2).Equals("-b3.121")) &&
			(NumberTheory.convDecimal2OthBase(-27, 4, 2).Equals("-b4.123")) &&
			(NumberTheory.convDecimal2OthBase(-96, 5, 2).Equals("-b5.341")) &&
			(NumberTheory.convDecimal2OthBase(-140, 6, 2).Equals("-b6.352")) &&
			(NumberTheory.convDecimal2OthBase(-139, 7, 2).Equals("-b7.256")) &&
			(NumberTheory.convDecimal2OthBase(-254, 8, 2).Equals("-o.376")) &&
			(NumberTheory.convDecimal2OthBase(-667, 9, 2).Equals("-b9.821")) &&
			(NumberTheory.convDecimal2OthBase(-394, 10, 2).Equals("-b10.394")) &&
			(NumberTheory.convDecimal2OthBase(-480, 11, 2).Equals("-b11.3A7")) &&
			(NumberTheory.convDecimal2OthBase(-1511, 12, 2).Equals("-b12.A5B")) &&
			(NumberTheory.convDecimal2OthBase(-1857, 13, 2).Equals("-b13.ACB")) &&
			(NumberTheory.convDecimal2OthBase(-545, 14, 2).Equals("-b14.2AD")) &&
			(NumberTheory.convDecimal2OthBase(-2689, 15, 2).Equals("-b15.BE4")) &&
			(NumberTheory.convDecimal2OthBase(-4002, 16, 2).Equals("-h.FA2")) &&
			(NumberTheory.convDecimal2OthBase(-3168, 17, 2).Equals("-b17.AG6")) &&
			(NumberTheory.convDecimal2OthBase(-5165, 18, 2).Equals("-b18.FGH")) &&
			(NumberTheory.convDecimal2OthBase(-1067, 19, 2).Equals("-b19.2I3")) &&
			(NumberTheory.convDecimal2OthBase(-3859, 20, 2).Equals("-b20.9CJ")) &&
			(NumberTheory.convDecimal2OthBase(-8940, 21, 2).Equals("-b21.K5F")) &&
			(NumberTheory.convDecimal2OthBase(-7727, 22, 2).Equals("-b22.FL5")) &&
			(NumberTheory.convDecimal2OthBase(-781, 23, 2).Equals("-b23.1AM")) &&
			(NumberTheory.convDecimal2OthBase(-3445, 24, 2).Equals("-b24.5ND")) &&
			(NumberTheory.convDecimal2OthBase(-2320762, 25, 2).Equals("-b25.5ND5C")) &&
			(NumberTheory.convDecimal2OthBase(-1739639, 26, 2).Equals("-b26.3KPB5")) &&
			(NumberTheory.convDecimal2OthBase(-10090258, 27, 2).Equals("-b27.IQH67")) &&
			(NumberTheory.convDecimal2OthBase(-17048390, 28, 2).Equals("-b28.RKHB2")) &&
			(NumberTheory.convDecimal2OthBase(-5942128, 29, 2).Equals("-b29.8BIFS")) &&
			(NumberTheory.convDecimal2OthBase(-2417981, 30, 2).Equals("-b30.2TGJB")) &&
			(NumberTheory.convDecimal2OthBase(-6315103, 31, 2).Equals("-b31.6PUC0")) &&
			(NumberTheory.convDecimal2OthBase(-12609504, 32, 2).Equals("-b32.C0PV0")) &&
			(NumberTheory.convDecimal2OthBase(-36763583, 33, 2).Equals("-b33.V000W")) &&
			(NumberTheory.convDecimal2OthBase(-31721794, 34, 2).Equals("-b34.NP2XW")) &&
			(NumberTheory.convDecimal2OthBase(-1587565, 35, 2).Equals("-b35.120Y0")) &&
			(NumberTheory.convDecimal2OthBase(-60466175, 36, 2).Equals("-b36.ZZZZZ"))
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0048() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "convOthBase2Decimal() - special cases";
			TestCommonTools.consolePrintTestApiStart(48, testDescr);
			double potNaN1 = NumberTheory.convOthBase2Decimal((String)null);
			double potNaN2 = NumberTheory.convOthBase2Decimal("1");
			double potNaN3 = NumberTheory.convOthBase2Decimal("12");
			double potNaN4 = NumberTheory.convOthBase2Decimal("b1.123");
			double potNaN5 = NumberTheory.convOthBase2Decimal("b37.123");
			if (
			(Double.IsNaN(potNaN1)) &&
			(Double.IsNaN(potNaN2)) &&
			(Double.IsNaN(potNaN3)) &&
			(Double.IsNaN(potNaN4)) &&
			(Double.IsNaN(potNaN5))
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0049() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getMissingUserDefinedArguments()";
			TestCommonTools.consolePrintTestApiStart(49, testDescr);
			Expression e = new Expression("sin(x) + cos(x) + f(x,y) + x + y / z + 2*pi");
			String[] misArgs = e.getMissingUserDefinedArguments();
			if (
			(misArgs[0].Equals("x")) &&
			(misArgs[1].Equals("y")) &&
			(misArgs[2].Equals("z")) &&
			(misArgs.Length == 3)
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0050() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "getMissingUserDefinedFunctions()";
			TestCommonTools.consolePrintTestApiStart(50, testDescr);
			Expression e = new Expression("sin(x) + cos(x) + f(x,y) + x + y / z + 2*pi");
			String[] misFun = e.getMissingUserDefinedFunctions();
			if (
			(misFun[0].Equals("f")) &&
			(misFun.Length == 1)
			)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0051() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Default radian / degrees mode";
			TestCommonTools.consolePrintTestApiStart(51, testDescr);
			if ((mXparser.checkIfRadiansMode() == true) && (mXparser.checkIfDegreesMode() == false))
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0052() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Set to degrees mode";
			TestCommonTools.consolePrintTestApiStart(52, testDescr);
			mXparser.setDegreesMode();
			if ((mXparser.checkIfRadiansMode() == false) && (mXparser.checkIfDegreesMode() == true))
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0053() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Set to degrees mode";
			TestCommonTools.consolePrintTestApiStart(53, testDescr);
			mXparser.setRadiansMode();
			if ((mXparser.checkIfRadiansMode() == true) && (mXparser.checkIfDegreesMode() == false))
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0054() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "roundHalfUp";
			TestCommonTools.consolePrintTestApiStart(54, testDescr);
			if (
			(MathFunctions.roundHalfUp(0.0, 0) == 0.0) &&
			(MathFunctions.roundHalfUp(0.0, 1) == 0.0) &&
			(MathFunctions.roundHalfUp(0.0, 2) == 0.0) &&
			(MathFunctions.roundHalfUp(0.0, 100) == 0.0) &&
			(Double.IsNaN(MathFunctions.roundHalfUp(0.0, -1))) &&
			(MathFunctions.roundHalfUp(1.0, 0) == 1.0) &&
			(MathFunctions.roundHalfUp(1.0, 1) == 1.0) &&
			(MathFunctions.roundHalfUp(1.0, 2) == 1.0) &&
			(MathFunctions.roundHalfUp(1.0, 100) == 1.0) &&
			(Double.IsNaN(MathFunctions.roundHalfUp(1.0, -1))) &&
			(MathFunctions.roundHalfUp(9856.0, 0) == 9856.0) &&
			(MathFunctions.roundHalfUp(9856.0, 1) == 9856.0) &&
			(MathFunctions.roundHalfUp(9856.0, 2) == 9856.0) &&
			(MathFunctions.roundHalfUp(9856.0, 100) == 9856.0) &&
			(Double.IsNaN(MathFunctions.roundHalfUp(9856.0, -1))) &&
			(MathFunctions.roundHalfUp(9.856E303, 0) == 9.856E303) &&
			(MathFunctions.roundHalfUp(9.856E303, 1) == 9.856E303) &&
			(MathFunctions.roundHalfUp(9.856E303, 2) == 9.856E303) &&
			(MathFunctions.roundHalfUp(9.856E303, 100) == 9.856E303) &&
			(Double.IsNaN(MathFunctions.roundHalfUp(9.856E303, -1))) &&
			(MathFunctions.roundHalfUp(-1.0, 0) == -1.0) &&
			(MathFunctions.roundHalfUp(-1.0, 1) == -1.0) &&
			(MathFunctions.roundHalfUp(-1.0, 2) == -1.0) &&
			(MathFunctions.roundHalfUp(-1.0, 100) == -1.0) &&
			(Double.IsNaN(MathFunctions.roundHalfUp(-1.0, -1))) &&
			(MathFunctions.roundHalfUp(-9856.0, 0) == -9856.0) &&
			(MathFunctions.roundHalfUp(-9856.0, 1) == -9856.0) &&
			(MathFunctions.roundHalfUp(-9856.0, 2) == -9856.0) &&
			(MathFunctions.roundHalfUp(-9856.0, 100) == -9856.0) &&
			(Double.IsNaN(MathFunctions.roundHalfUp(-9856.0, -1))) &&
			(MathFunctions.roundHalfUp(-9.856E303, 0) == -9.856E303) &&
			(MathFunctions.roundHalfUp(-9.856E303, 1) == -9.856E303) &&
			(MathFunctions.roundHalfUp(-9.856E303, 2) == -9.856E303) &&
			(MathFunctions.roundHalfUp(-9.856E303, 100) == -9.856E303) &&
			(Double.IsNaN(MathFunctions.roundHalfUp(-9.856E303, -1))) &&
			(MathFunctions.roundHalfUp(1.0E-5, 5) == 1.0E-5) &&
			(MathFunctions.roundHalfUp(1.0E-5, 6) == 1.0E-5) &&
			(MathFunctions.roundHalfUp(1.0E-5, 100) == 1.0E-5) &&
			(MathFunctions.roundHalfUp(1.0E-5, 500) == 1.0E-5) &&
			(MathFunctions.roundHalfUp(1.0E-5, 4) == 0.0) &&
			(MathFunctions.roundHalfUp(1.0E-5, 3) == 0.0) &&
			(MathFunctions.roundHalfUp(1.0E-5, 2) == 0.0) &&
			(MathFunctions.roundHalfUp(1.0E-5, 1) == 0.0) &&
			(MathFunctions.roundHalfUp(1.0E-5, 0) == 0.0) &&
			(MathFunctions.roundHalfUp(-1.0E-5, 5) == -1.0E-5) &&
			(MathFunctions.roundHalfUp(-1.0E-5, 6) == -1.0E-5) &&
			(MathFunctions.roundHalfUp(-1.0E-5, 100) == -1.0E-5) &&
			(MathFunctions.roundHalfUp(-1.0E-5, 500) == -1.0E-5) &&
			(MathFunctions.roundHalfUp(-1.0E-5, 4) == -0.0) &&
			(MathFunctions.roundHalfUp(-1.0E-5, 3) == -0.0) &&
			(MathFunctions.roundHalfUp(-1.0E-5, 2) == -0.0) &&
			(MathFunctions.roundHalfUp(-1.0E-5, 1) == -0.0) &&
			(MathFunctions.roundHalfUp(-1.0E-5, 0) == -0.0) &&
			(MathFunctions.roundHalfUp(10.000000000123, 14) == 10.000000000123) &&
			(MathFunctions.roundHalfUp(10.000000000123, 13) == 10.000000000123) &&
			(MathFunctions.roundHalfUp(10.000000000123, 12) == 10.000000000123) &&
			(MathFunctions.roundHalfUp(10.000000000123, 11) == 10.00000000012) &&
			(MathFunctions.roundHalfUp(10.000000000123, 10) == 10.0000000001) &&
			(MathFunctions.roundHalfUp(10.000000000123, 9) == 10.0) &&
			(MathFunctions.roundHalfUp(10.000000000123, 3) == 10.0) &&
			(MathFunctions.roundHalfUp(10.000000000123, 0) == 10.0) &&
			(MathFunctions.roundHalfUp(-10.000000000123, 14) == -10.000000000123) &&
			(MathFunctions.roundHalfUp(-10.000000000123, 13) == -10.000000000123) &&
			(MathFunctions.roundHalfUp(-10.000000000123, 12) == -10.000000000123) &&
			(MathFunctions.roundHalfUp(-10.000000000123, 11) == -10.00000000012) &&
			(MathFunctions.roundHalfUp(-10.000000000123, 10) == -10.0000000001) &&
			(MathFunctions.roundHalfUp(-10.000000000123, 9) == -10.0) &&
			(MathFunctions.roundHalfUp(-10.000000000123, 3) == -10.0) &&
			(MathFunctions.roundHalfUp(-10.000000000123, 0) == -10.0) &&
			(MathFunctions.roundHalfUp(100.444444444445, 200) == 100.444444444445) &&
			(MathFunctions.roundHalfUp(100.444444444445, 14) == 100.444444444445) &&
			(MathFunctions.roundHalfUp(100.444444444445, 13) == 100.444444444445) &&
			(MathFunctions.roundHalfUp(100.444444444445, 12) == 100.444444444445) &&
			(MathFunctions.roundHalfUp(100.444444444445, 11) == 100.44444444445) &&
			(MathFunctions.roundHalfUp(100.444444444445, 10) == 100.4444444444) &&
			(MathFunctions.roundHalfUp(100.444444444445, 9) == 100.444444444) &&
			(MathFunctions.roundHalfUp(100.444444444445, 8) == 100.44444444) &&
			(MathFunctions.roundHalfUp(100.444444444445, 7) == 100.4444444) &&
			(MathFunctions.roundHalfUp(100.444444444445, 6) == 100.444444) &&
			(MathFunctions.roundHalfUp(100.444444444445, 5) == 100.44444) &&
			(MathFunctions.roundHalfUp(100.444444444445, 4) == 100.4444) &&
			(MathFunctions.roundHalfUp(100.444444444445, 3) == 100.444) &&
			(MathFunctions.roundHalfUp(100.444444444445, 2) == 100.44) &&
			(MathFunctions.roundHalfUp(100.444444444445, 1) == 100.4) &&
			(MathFunctions.roundHalfUp(100.444444444445, 0) == 100.0) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 200) == -100.444444444445) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 14) == -100.444444444445) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 13) == -100.444444444445) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 12) == -100.444444444445) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 11) == -100.44444444445) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 10) == -100.4444444444) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 9) == -100.444444444) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 8) == -100.44444444) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 7) == -100.4444444) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 6) == -100.444444) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 5) == -100.44444) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 4) == -100.4444) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 3) == -100.444) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 2) == -100.44) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 1) == -100.4) &&
			(MathFunctions.roundHalfUp(-100.444444444445, 0) == -100.0) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 100) == 1.2345678907654321E9) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 8) == 1.2345678907654321E9) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 7) == 1.2345678907654321E9) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 6) == 1.234567890765432E9) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 5) == 1.23456789076543E9) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 4) == 1.2345678907654E9) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 3) == 1.234567890765E9) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 2) == 1.23456789077E9) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 1) == 1.2345678908E9) &&
			(MathFunctions.roundHalfUp(1.2345678907654321E9, 0) == 1.234567891E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 100) == -1.2345678907654321E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 8) == -1.2345678907654321E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 7) == -1.2345678907654321E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 6) == -1.234567890765432E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 5) == -1.23456789076543E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 4) == -1.2345678907654E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 3) == -1.234567890765E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 2) == -1.23456789077E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 1) == -1.2345678908E9) &&
			(MathFunctions.roundHalfUp(-1.2345678907654321E9, 0) == -1.234567891E9) &&
			(MathFunctions.roundHalfUp(5.9999999999, 11) == 5.9999999999) &&
			(MathFunctions.roundHalfUp(5.9999999999, 10) == 5.9999999999) &&
			(MathFunctions.roundHalfUp(5.9999999999, 9) == 6.0) &&
			(MathFunctions.roundHalfUp(5.9999999999, 3) == 6.0) &&
			(MathFunctions.roundHalfUp(5.9999999999, 0) == 6.0) &&
			(MathFunctions.roundHalfUp(-5.9999999999, 11) == -5.9999999999) &&
			(MathFunctions.roundHalfUp(-5.9999999999, 10) == -5.9999999999) &&
			(MathFunctions.roundHalfUp(-5.9999999999, 9) == -6.0) &&
			(MathFunctions.roundHalfUp(-5.9999999999, 3) == -6.0) &&
			(MathFunctions.roundHalfUp(-5.9999999999, 0) == -6.0) &&
			(MathFunctions.roundHalfUp(1.2300000000000001E305, 307) == 1.2300000000000001E305) &&
			(MathFunctions.roundHalfUp(1.2300000000000001E305, 10) == 1.2300000000000001E305) &&
			(MathFunctions.roundHalfUp(1.2300000000000001E305, 1) == 1.2300000000000001E305) &&
			(MathFunctions.roundHalfUp(1.2300000000000001E305, 0) == 1.2300000000000001E305) &&
			(MathFunctions.roundHalfUp(-1.2300000000000001E305, 307) == -1.2300000000000001E305) &&
			(MathFunctions.roundHalfUp(-1.2300000000000001E305, 10) == -1.2300000000000001E305) &&
			(MathFunctions.roundHalfUp(-1.2300000000000001E305, 1) == -1.2300000000000001E305) &&
			(MathFunctions.roundHalfUp(-1.2300000000000001E305, 0) == -1.2300000000000001E305) &&
			(Double.IsNaN(MathFunctions.roundHalfUp(Double.NaN, 0))) &&
			(MathFunctions.roundHalfUp(Double.PositiveInfinity, 100) == Double.PositiveInfinity) &&
			(MathFunctions.roundHalfUp(Double.NegativeInfinity, 100) == Double.NegativeInfinity)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0055() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "To Mixed fraction";
			TestCommonTools.consolePrintTestApiStart(55, testDescr);
			if (
			(NumberTheory.toMixedFractionString(0.0).Equals("0")) &&
			(NumberTheory.toMixedFractionString(1.0).Equals("1")) &&
			(NumberTheory.toMixedFractionString(2.0).Equals("2")) &&
			(NumberTheory.toMixedFractionString(1234567890.0).Equals("1234567890")) &&
			(NumberTheory.toMixedFractionString(-1.0).Equals("-1")) &&
			(NumberTheory.toMixedFractionString(-2.0).Equals("-2")) &&
			(NumberTheory.toMixedFractionString(-1234567890.0).Equals("-1234567890")) &&
			(NumberTheory.toMixedFractionString(1.0 / 2.0).Equals("1/2")) &&
			(NumberTheory.toMixedFractionString(-1.0 / 2.0).Equals("-1/2")) &&
			(NumberTheory.toMixedFractionString(2.0 / 3.0).Equals("2/3")) &&
			(NumberTheory.toMixedFractionString(-2.0 / 3.0).Equals("-2/3")) &&
			(NumberTheory.toMixedFractionString(263.0 / 326.0).Equals("263/326")) &&
			(NumberTheory.toMixedFractionString(-263.0 / 326.0).Equals("-263/326")) &&
			(NumberTheory.toMixedFractionString(2.0 + 5.0 / 6.0).Equals("2+5/6")) &&
			(NumberTheory.toMixedFractionString(-2.0 - 5.0 / 6.0).Equals("-2-5/6")) &&
			(NumberTheory.toMixedFractionString(2 + 263.0 / 326.0).Equals("2+263/326")) &&
			(NumberTheory.toMixedFractionString(-2 - 263.0 / 326.0).Equals("-2-263/326")) &&
			(NumberTheory.toMixedFractionString(20 + 263.0 / 326.0).Equals("20+263/326")) &&
			(NumberTheory.toMixedFractionString(-20 - 263.0 / 326.0).Equals("-20-263/326")) &&
			(NumberTheory.toMixedFractionString(200 + 263.0 / 326.0).Equals("200+263/326")) &&
			(NumberTheory.toMixedFractionString(-200 - 263.0 / 326.0).Equals("-200-263/326")) &&
			(NumberTheory.toMixedFractionString(2000 + 263.0 / 326.0).Equals("2000+263/326")) &&
			(NumberTheory.toMixedFractionString(-2000 - 263.0 / 326.0).Equals("-2000-263/326")) &&
			(NumberTheory.toMixedFractionString(20000 + 263.0 / 326.0).Equals("20000+263/326")) &&
			(NumberTheory.toMixedFractionString(-20000 - 263.0 / 326.0).Equals("-20000-263/326")) &&
			(NumberTheory.toMixedFractionString(200000 + 263.0 / 326.0).Equals("200000+263/326")) &&
			(NumberTheory.toMixedFractionString(-200000 - 263.0 / 326.0).Equals("-200000-263/326")) &&
			(NumberTheory.toMixedFractionString(2000000 + 263.0 / 326.0).Equals("2000000+263/326")) &&
			(NumberTheory.toMixedFractionString(-2000000 - 263.0 / 326.0).Equals("-2000000-263/326")) &&
			(NumberTheory.toMixedFractionString(20000000 + 263.0 / 326.0).Equals("20000000+263/326")) &&
			(NumberTheory.toMixedFractionString(-20000000 - 263.0 / 326.0).Equals("-20000000-263/326")) &&
			(NumberTheory.toMixedFractionString(200000000 + 263.0 / 326.0).Equals("200000000+263/326")) &&
			(NumberTheory.toMixedFractionString(-200000000 - 263.0 / 326.0).Equals("-200000000-263/326")) &&
			(NumberTheory.toMixedFractionString(2000000000 + 263.0 / 326.0).Equals("2000000000+263/326")) &&
			(NumberTheory.toMixedFractionString(-2000000000 - 263.0 / 326.0).Equals("-2000000000-263/326")) &&
			(NumberTheory.toMixedFractionString(20000000000.0 + 263.0 / 326.0).Equals("20000000000+263/326")) &&
			(NumberTheory.toMixedFractionString(-20000000000.0 - 263.0 / 326.0).Equals("-20000000000-263/326"))
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0056() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "To fraction";
			TestCommonTools.consolePrintTestApiStart(56, testDescr);
			if (
			(NumberTheory.toFractionString(0.0).Equals("0")) &&
			(NumberTheory.toFractionString(1.0).Equals("1")) &&
			(NumberTheory.toFractionString(2.0).Equals("2")) &&
			(NumberTheory.toFractionString(1234567890.0).Equals("1234567890")) &&
			(NumberTheory.toFractionString(-1.0).Equals("-1")) &&
			(NumberTheory.toFractionString(-2.0).Equals("-2")) &&
			(NumberTheory.toFractionString(-1234567890.0).Equals("-1234567890")) &&
			(NumberTheory.toFractionString(1.0 / 2.0).Equals("1/2")) &&
			(NumberTheory.toFractionString(-1.0 / 2.0).Equals("-1/2")) &&
			(NumberTheory.toFractionString(2.0 / 3.0).Equals("2/3")) &&
			(NumberTheory.toFractionString(-2.0 / 3.0).Equals("-2/3")) &&
			(NumberTheory.toFractionString(263.0 / 326.0).Equals("263/326")) &&
			(NumberTheory.toFractionString(-263.0 / 326.0).Equals("-263/326")) &&
			(NumberTheory.toFractionString(17.0 / 6.0).Equals("17/6")) &&
			(NumberTheory.toFractionString(-17.0 / 6.0).Equals("-17/6")) &&
			(NumberTheory.toFractionString(915.0 / 326.0).Equals("915/326")) &&
			(NumberTheory.toFractionString(-915.0 / 326.0).Equals("-915/326")) &&
			(NumberTheory.toFractionString(6783.0 / 326.0).Equals("6783/326")) &&
			(NumberTheory.toFractionString(-6783.0 / 326.0).Equals("-6783/326")) &&
			(NumberTheory.toFractionString(65463.0 / 326.0).Equals("65463/326")) &&
			(NumberTheory.toFractionString(-65463.0 / 326.0).Equals("-65463/326")) &&
			(NumberTheory.toFractionString(652263.0 / 326.0).Equals("652263/326")) &&
			(NumberTheory.toFractionString(-652263.0 / 326.0).Equals("-652263/326")) &&
			(NumberTheory.toFractionString(6520263.0 / 326.0).Equals("6520263/326")) &&
			(NumberTheory.toFractionString(-6520263.0 / 326.0).Equals("-6520263/326")) &&
			(NumberTheory.toFractionString(65200263.0 / 326.0).Equals("65200263/326")) &&
			(NumberTheory.toFractionString(-65200263.0 / 326.0).Equals("-65200263/326")) &&
			(NumberTheory.toFractionString(652000263.0 / 326.0).Equals("652000263/326")) &&
			(NumberTheory.toFractionString(-652000263.0 / 326.0).Equals("-652000263/326")) &&
			(NumberTheory.toFractionString(6520000263.0 / 326.0).Equals("6520000263/326")) &&
			(NumberTheory.toFractionString(-6520000263.0 / 326.0).Equals("-6520000263/326")) &&
			(NumberTheory.toFractionString(65200000263.0 / 326.0).Equals("65200000263/326")) &&
			(NumberTheory.toFractionString(-65200000263.0 / 326.0).Equals("-65200000263/326")) &&
			(NumberTheory.toFractionString(652000000263.0 / 326.0).Equals("652000000263/326")) &&
			(NumberTheory.toFractionString(-652000000263.0 / 326.0).Equals("-652000000263/326")) &&
			(NumberTheory.toFractionString(6520000000263.0 / 326.0).Equals("6520000000263/326")) &&
			(NumberTheory.toFractionString(-6520000000263.0 / 326.0).Equals("-6520000000263/326"))
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0057() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Variadic user function";
			TestCommonTools.consolePrintTestApiStart(57, testDescr);
			Function f = new Function("f(...) = sum( i, 1, [npar], par(i) )");
			if (
			(f.calculate(1) == 1) &&
			(f.calculate(1, 2) == 3) &&
			(f.calculate(1, 2, 3) == 6) &&
			(f.calculate(1, 2, 3, 4) == 10) &&
			(f.calculate(1, 2, 3, 4, 5) == 15)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0058() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Variadic user function with extension";
			TestCommonTools.consolePrintTestApiStart(58, testDescr);
			FunExtVar gx = new FunExtVar();
			Function g = new Function("g", gx);
			if (
			(g.calculate(1) == 1) &&
			(g.calculate(1, 2) == 3) &&
			(g.calculate(1, 2, 3) == 6) &&
			(g.calculate(1, 2, 3, 4) == 10) &&
			(g.calculate(1, 2, 3, 4, 5) == 15)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0059() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Almost int rounding disable / enable";
			TestCommonTools.consolePrintTestApiStart(59, testDescr);
			bool u1 = mXparser.checkIfAlmostIntRounding();
			mXparser.disableAlmostIntRounding();
			bool u2 = mXparser.checkIfAlmostIntRounding();
			mXparser.enableAlmostIntRounding();
			bool u3 = mXparser.checkIfAlmostIntRounding();
			if ((u1 == true) && (u2 == false) && (u3 == true))
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0060() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringIndexOutOfBoundsException asking for tokens of empty expression #135";
			TestCommonTools.consolePrintTestApiStart(60, testDescr);
			Expression e = new Expression("");
			List<Token> tokens = e.getCopyOfInitialTokens();
			if (tokens.Count == 0)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0061() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument check syntax #145";
			TestCommonTools.consolePrintTestApiStart(61, testDescr);
			Argument x = new Argument("AAAAA", 730000000);
			if (x.checkSyntax() == Argument.NO_SYNTAX_ERRORS)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0062() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument check syntax #145";
			TestCommonTools.consolePrintTestApiStart(62, testDescr);
			Argument x = new Argument("AAAAA = 730000000");
			if (x.checkSyntax() == Argument.NO_SYNTAX_ERRORS)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0063() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument check syntax #145";
			TestCommonTools.consolePrintTestApiStart(63, testDescr);
			Argument x = new Argument("AAAAA = y*730000000");
			if (x.checkSyntax() == Argument.SYNTAX_ERROR)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0064() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument check syntax #145";
			TestCommonTools.consolePrintTestApiStart(64, testDescr);
			Argument y = new Argument("y", 2);
			Argument x = new Argument("AAAAA = y*730000000", y);
			if (x.checkSyntax() == Argument.NO_SYNTAX_ERRORS)
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0065() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument check syntax #145";
			TestCommonTools.consolePrintTestApiStart(65, testDescr);
			Expression e = new Expression("f(2)-2 * [ww]+a+[qq1]");
			String[] units = e.getMissingUserDefinedUnits();
			String[] args = e.getMissingUserDefinedArguments();
			String[] fun = e.getMissingUserDefinedFunctions();
			if (units.Length == 2 && args.Length == 1 && fun.Length == 1)
			if (units[0].Equals("[ww]") && units[1].Equals("[qq1]"))
			if (args[0].Equals("a") && fun[0].Equals("f"))
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0066() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Trigonometric functions special values - compared to Math";
			TestCommonTools.consolePrintTestApiStart(66, testDescr);
			testResult = true;
			foreach (SpecialValueTrigonometric sv in SpecialValueTrigonometric.valuesListTrig) {
				if (Math.Abs(sv.sin - Math.Sin(sv.xrad)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
				if (Math.Abs(sv.cos - Math.Cos(sv.xrad)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
				if (!Double.IsNaN(sv.tan))
				if (Math.Abs(sv.tan - Math.Tan(sv.xrad)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
				if (!Double.IsNaN(sv.ctan))
				if (Math.Abs(sv.ctan - 1.0 / Math.Tan(sv.xrad)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
				if (!Double.IsNaN(sv.sec))
				if (Math.Abs(sv.sec - 1.0 / Math.Cos(sv.xrad)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
				if (!Double.IsNaN(sv.csc))
				if (Math.Abs(sv.csc - 1.0 / Math.Sin(sv.xrad)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0067() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Inverse trigonometric functions special values - compared to Math";
			TestCommonTools.consolePrintTestApiStart(67, testDescr);
			testResult = true;
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAsin) {
				if (!Double.IsNaN(sv.fv))
				if (Math.Abs(sv.fv - Math.Asin(sv.x)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAcos) {
				if (!Double.IsNaN(sv.fv))
				if (Math.Abs(sv.fv - Math.Acos(sv.x)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAtan) {
				if (!Double.IsNaN(sv.fv))
				if (Math.Abs(sv.fv - Math.Atan(sv.x)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListActan) {
				if (!Double.IsNaN(sv.fv)) {
					double actan = Double.NaN;
					if (sv.x > 0) actan = Math.Atan(1.0 / sv.x);
					else if (sv.x < 0) actan = Math.Atan(1.0 / sv.x) + MathConstants.PI;
					if (Math.Abs(sv.fv - actan) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
				}
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAsec) {
				if (!Double.IsNaN(sv.fv)) {
					double asec = Math.Acos(1.0 / sv.x);
					if (Math.Abs(sv.fv - asec) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
				}
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAcsc) {
				if (!Double.IsNaN(sv.fv)) {
					double acsc = Math.Asin(1.0 / sv.x);
					if (Math.Abs(sv.fv - acsc) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
				}
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0068() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Trigonometric functions special values - compared to MathFunctions";
			TestCommonTools.consolePrintTestApiStart(68, testDescr);
			testResult = true;
			foreach (SpecialValueTrigonometric sv in SpecialValueTrigonometric.valuesListTrig) {
				if (!(Math.Abs(sv.sin - MathFunctions.sin(sv.xrad)) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)) testResult = false;
				if (!(Math.Abs(sv.cos - MathFunctions.cos(sv.xrad)) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)) testResult = false;
				if (!Double.IsNaN(sv.tan))
					if (!(Math.Abs(sv.tan - MathFunctions.tan(sv.xrad)) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)) testResult = false;
				if (!Double.IsNaN(sv.ctan))
					if (!(Math.Abs(sv.ctan - MathFunctions.ctan(sv.xrad)) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)) testResult = false;
				if (!Double.IsNaN(sv.sec))
					if (!(Math.Abs(sv.sec - MathFunctions.sec(sv.xrad)) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)) testResult = false;
				if (!Double.IsNaN(sv.csc))
					if (!(Math.Abs(sv.csc - MathFunctions.cosec(sv.xrad)) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0069() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Inverse trigonometric functions special values - compared to MathFunctions";
			TestCommonTools.consolePrintTestApiStart(69, testDescr);
			testResult = true;
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAsin) {
				if (!Double.IsNaN(sv.fv))
					if (!matchesInverseTrigReference(sv, MathFunctions.asin(sv.x))) testResult = false;
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAcos) {
				if (!Double.IsNaN(sv.fv))
					if (!matchesInverseTrigReference(sv, MathFunctions.acos(sv.x))) testResult = false;
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAtan) {
				if (!Double.IsNaN(sv.fv))
					if (!matchesInverseTrigReference(sv, MathFunctions.atan(sv.x))) testResult = false;
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListActan) {
				if (!Double.IsNaN(sv.fv)) {
					double actan = Double.NaN;
					actan = MathFunctions.actan(sv.x);
					if (!matchesInverseTrigReference(sv, actan)) testResult = false;
				}
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAsec) {
				if (!Double.IsNaN(sv.fv)) {
					double asec = MathFunctions.asec(sv.x);
					if (!matchesInverseTrigReference(sv, asec)) testResult = false;
				}
			}
			foreach (SpecialValue sv in SpecialValueTrigonometric.valuesListAcsc) {
				if (!Double.IsNaN(sv.fv)) {
					double acsc = MathFunctions.acosec(sv.x);
					if (!matchesInverseTrigReference(sv, acsc)) testResult = false;
				}
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		private static bool matchesInverseTrigReference(SpecialValue reference, double actual) {
			// Undefined input in the value table represents a limit, not a finite API argument.
			if (Double.IsNaN(reference.x)) return Double.IsNaN(actual);
			return Math.Abs(reference.fv - actual) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON;
		}

		[TestMethod]
		public void testApi0070() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Sine test";
			TestCommonTools.consolePrintTestApiStart(70, testDescr);
			testResult = true;
			for (double a = -6; a <= 6; a += 0.1) {
			if (Math.Abs(Math.Sin(a) - MathFunctions.sin(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0071() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Cosine test";
			TestCommonTools.consolePrintTestApiStart(71, testDescr);
			testResult = true;
			for (double a = -6; a <= 6; a += 0.1) {
			if (Math.Abs(Math.Cos(a) - MathFunctions.cos(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0072() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Tangent test";
			TestCommonTools.consolePrintTestApiStart(72, testDescr);
			testResult = true;
			for (double a = -6; a <= 6; a += 0.1) {
			if (Math.Abs(Math.Tan(a) - MathFunctions.tan(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0073() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Cotangent test";
			TestCommonTools.consolePrintTestApiStart(73, testDescr);
			testResult = true;
			for (double a = -6; a <= 6; a += 0.1) {
			if (Math.Abs(1.0 / Math.Tan(a) - MathFunctions.ctan(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0074() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Secant test";
			TestCommonTools.consolePrintTestApiStart(74, testDescr);
			testResult = true;
			for (double a = -6; a <= 6; a += 0.1) {
			if (Math.Abs(1.0 / Math.Cos(a) - MathFunctions.sec(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0075() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Cosecant test";
			TestCommonTools.consolePrintTestApiStart(75, testDescr);
			testResult = true;
			for (double a = -6; a <= 6; a += 0.1) {
			if (Math.Abs(1.0 / Math.Sin(a) - MathFunctions.cosec(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0076() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Inverse sine test";
			TestCommonTools.consolePrintTestApiStart(76, testDescr);
			testResult = true;
			for (double a = -0.9; a <= 0.9; a += 0.1) {
			if (Math.Abs(Math.Asin(a) - MathFunctions.asin(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0077() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Inverse cosine test";
			TestCommonTools.consolePrintTestApiStart(77, testDescr);
			testResult = true;
			for (double a = -0.9; a <= 0.9; a += 0.1) {
			if (Math.Abs(Math.Acos(a) - MathFunctions.acos(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0078() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Inverse tangent test";
			TestCommonTools.consolePrintTestApiStart(78, testDescr);
			testResult = true;
			for (double a = -5; a <= 5; a += 0.1) {
			if (Math.Abs(Math.Atan(a) - MathFunctions.atan(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0079() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Inverse ctangent test";
			TestCommonTools.consolePrintTestApiStart(79, testDescr);
			testResult = true;
			for (double a = -5; a <= 5; a += 0.1) {
			double atan = Double.NaN;
			if (a > 0) atan = Math.Atan(1 / a);
			else if (a < 0) atan = Math.Atan(1 / a) + MathConstants.PI;
			if (Math.Abs(atan - MathFunctions.actan(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0080() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Inverse secant test";
			TestCommonTools.consolePrintTestApiStart(80, testDescr);
			testResult = true;
			for (double a = -5.05; a <= 5.05; a += 0.1) {
			if (Math.Abs(Math.Acos(1 / a) - MathFunctions.asec(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0081() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Inverse cosecant test";
			TestCommonTools.consolePrintTestApiStart(81, testDescr);
			testResult = true;
			for (double a = -5.05; a <= 5.05; a += 0.1) {
			if (Math.Abs(Math.Asin(1 / a) - MathFunctions.acosec(a)) > BinaryRelations.DEFAULT_COMPARISON_EPSILON) testResult = false;
			}
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0082() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument extension test";
			TestCommonTools.consolePrintTestApiStart(82, testDescr);
			testResult = true;
			Argument pim = new Argument("pim", new PiMultArgExt());
			if (pim.getArgumentBodyType() != Argument.BODY_EXTENDED) testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0083() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument extension test";
			TestCommonTools.consolePrintTestApiStart(83, testDescr);
			testResult = true;
			Argument pim = new Argument("pim", new PiMultArgExt());
			if (pim.getArgumentBodyType() != Argument.BODY_EXTENDED) testResult = false;
			pim.setArgumentValue(3.0);
			if (pim.getArgumentBodyType() != Argument.BODY_RUNTIME) testResult = false;
			if (pim.getArgumentValue() != 3.0) testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0084() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument extension test";
			TestCommonTools.consolePrintTestApiStart(84, testDescr);
			testResult = true;
			Argument pim = new Argument("pim", new PiMultArgExt());
			if (pim.getArgumentBodyType() != Argument.BODY_EXTENDED) testResult = false;
			pim.setArgumentExpressionString("2+3");
			if (pim.getArgumentBodyType() != Argument.BODY_RUNTIME) testResult = false;
			if (pim.getArgumentValue() != 5.0) testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0085() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(85, testDescr);
			testResult = true;
			Expression e = new Expression("2.1e2(.3+0.4).01(3-2)(3^2)2cos(2.1pi)2sin(1.9pi)0.1pi");
			if (!e.getCanonicalExpressionString().Equals("2.1e2*(.3+0.4)*.01*(3-2)*(3^2)*2*cos(2.1*pi)*2*sin(1.9*pi)*0.1*pi")) testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0086() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(86, testDescr);
			testResult = true;
			Expression e = new Expression("2.1a2.1e2(.3+0.4).01(3-2)(3^2)2cos(2.1pi)2sin(1.9pi)0.1pi\n");
			if (!e.getCanonicalExpressionString().Equals("2.1*a*2.1e2*(.3+0.4)*.01*(3-2)*(3^2)*2*cos(2.1*pi)*2*sin(1.9*pi)*0.1*pi")) testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0087() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(87, testDescr);
			testResult = testCanonicalString("2x", "2*x");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0088() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(88, testDescr);
			testResult = testCanonicalString("2xy", "2*xy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0089() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(89, testDescr);
			testResult = testCanonicalString("2xy", "2*x*y", "x");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0090() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(90, testDescr);
			testResult = testCanonicalString("2xyzsin(x)cos(x)2(3+4)6", "2*x*yz*sin(x)*cos(x)*2*(3+4)*6", "x");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0091() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(91, testDescr);
			testResult = testCanonicalString("2xyz2", "2*x*y*z2", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0092() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(92, testDescr);
			testResult = testCanonicalString("2xyz2", "2*x*y*z2", "x", "y", "z");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0093() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(93, testDescr);
			testResult = testCanonicalString("2xyz2.1", "2*x*y*z*2.1", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0094() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(94, testDescr);
			testResult = testCanonicalString("2xyz2.1e", "2*x*y*z*2.1*e", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0095() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(95, testDescr);
			testResult = testCanonicalString("2xyz2.1e3", "2*x*y*z*2.1e3", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0096() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(96, testDescr);
			testResult = testCanonicalString("2xyzh.1234", "2*x*y*z*h.1234", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0097() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(97, testDescr);
			testResult = testCanonicalString("2.1xyzh.1234", "2.1*x*y*z*h.1234", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0098() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(98, testDescr);
			testResult = testCanonicalString("-2.1xyzh.1234", "-2.1*x*y*z*h.1234", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0099() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(99, testDescr);
			testResult = testCanonicalString("1_2_3-2.1xyzh.1234", "1_2_3-2.1*x*y*z*h.1234", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0100() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(100, testDescr);
			testResult = testCanonicalString("1_2_3xyzh.1234", "1_2_3*x*y*z*h.1234", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0101() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(101, testDescr);
			testResult = testCanonicalString("2_3xyzh.1234", "2_3*x*y*z*h.1234", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0102() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(102, testDescr);
			testResult = testCanonicalString("b4.0123xyzh.1234", "b4.0123*x*y*z*h.1234", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0103() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(103, testDescr);
			testResult = testCanonicalString("2.1apipi[h-]2.1e2pi(.3+0.4)[h-]pi.01(3-2)(3^2)2cos(2.1pi)2sin(1.9pi)0.1pi", "2.1*a*pi*pi*[h-]*2.1e2*pi*(.3+0.4)*[h-]*pi*.01*(3-2)*(3^2)*2*cos(2.1*pi)*2*sin(1.9*pi)*0.1*pi");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0104() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(104, testDescr);
			testResult = testCanonicalString("xy1_2_3zh.1234", "x*y*1_2_3*z*h.1234", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0105() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(105, testDescr);
			testResult = testCanonicalString("xyh.1234z1_2_3", "x*y*h.1234*z*1_2_3", "x", "y");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0106() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(106, testDescr);
			testResult = testCanonicalString("xyh.1234z1_2_3", "xy*h.1234*z*1_2_3");
			
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0107() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(107, testDescr);
			testResult = testCanonicalString("2xx", "2*xx");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0108() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(108, testDescr);
			testResult = testCanonicalString("2xxyy", "2*xxyy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0109() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(109, testDescr);
			testResult = testCanonicalString("2xxyy", "2*xx*yy", "xx");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0110() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(110, testDescr);
			testResult = testCanonicalString("2xxyyzsin(xx)cos(xx)2(3+4)6", "2*xx*yyz*sin(xx)*cos(xx)*2*(3+4)*6", "xx");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0111() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(111, testDescr);
			testResult = testCanonicalString("2xxyyz2", "2*xx*yy*z2", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0112() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(112, testDescr);
			testResult = testCanonicalString("2xxyyz2", "2*xx*yy*z2", "xx", "yy", "z");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0113() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(113, testDescr);
			testResult = testCanonicalString("2xxyyz2.1", "2*xx*yy*z*2.1", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0114() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(114, testDescr);
			testResult = testCanonicalString("2xxyyz2.1e", "2*xx*yy*z*2.1*e", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0115() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(115, testDescr);
			testResult = testCanonicalString("2xxyyz2.1e3", "2*xx*yy*z*2.1e3", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0116() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(116, testDescr);
			testResult = testCanonicalString("2xxyyzh.1234", "2*xx*yy*z*h.1234", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0117() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(117, testDescr);
			testResult = testCanonicalString("2.1xxyyzh.1234", "2.1*xx*yy*z*h.1234", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0118() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(118, testDescr);
			testResult = testCanonicalString("-2.1xxyyzh.1234", "-2.1*xx*yy*z*h.1234", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0119() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(119, testDescr);
			testResult = testCanonicalString("1_2_3-2.1xxyyzh.1234", "1_2_3-2.1*xx*yy*z*h.1234", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0120() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(120, testDescr);
			testResult = testCanonicalString("1_2_3xxyyzh.1234", "1_2_3*xx*yy*z*h.1234", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0121() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(121, testDescr);
			testResult = testCanonicalString("2_3xxyyzh.1234", "2_3*xx*yy*z*h.1234", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0122() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(122, testDescr);
			testResult = testCanonicalString("b4.0123xxyyzh.1234", "b4.0123*xx*yy*z*h.1234", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0123() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(123, testDescr);
			testResult = testCanonicalString("2.1apipi[h-]2.1e2pi(.3+0.4)[h-]pi.01(3-2)(3^2)2cos(2.1pi)2sin(1.9pi)0.1pi", "2.1*a*pi*pi*[h-]*2.1e2*pi*(.3+0.4)*[h-]*pi*.01*(3-2)*(3^2)*2*cos(2.1*pi)*2*sin(1.9*pi)*0.1*pi");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0124() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(124, testDescr);
			testResult = testCanonicalString("xxyy1_2_3zh.1234", "xx*yy*1_2_3*z*h.1234", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0125() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(125, testDescr);
			testResult = testCanonicalString("xxyyh.1234z1_2_3", "xx*yy*h.1234*z*1_2_3", "xx", "yy");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0126() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(126, testDescr);
			testResult = testCanonicalString("xxyyh.1234z1_2_3", "xxyy*h.1234*z*1_2_3");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0127() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(127, testDescr);
			testResult = testCanonicalString("2pi2√√pi", "2*pi2*√√pi");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0128() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(128, testDescr);
			testResult = testCanonicalString("2pi2√√2pi", "2*pi2*√√2*pi");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0129() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication on/off API - global and local";
			TestCommonTools.consolePrintTestApiStart(129, testDescr);
			mXparser.enableImpliedMultiplicationMode();
			Expression e1 = new Expression("2pi");
			bool global1 = mXparser.checkIfImpliedMultiplicationMode();
			bool local1 = e1.checkIfImpliedMultiplicationMode();
			mXparser.disableImpliedMultiplicationMode();
			Expression e2 = new Expression("2pi");
			bool global2 = mXparser.checkIfImpliedMultiplicationMode();
			bool local2 = e2.checkIfImpliedMultiplicationMode();
			if (global1 && local1 && !global2 && !local2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0130() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Unicode Parser Keywords on/off API - global and local";
			TestCommonTools.consolePrintTestApiStart(130, testDescr);
			mXparser.enableUnicodeBuiltinKeyWordsMode();
			Expression e1 = new Expression("2pi");
			bool global1 = mXparser.checkIfUnicodeBuiltinKeyWordsMode();
			bool local1 = e1.checkIfUnicodeBuiltinKeyWordsMode();
			mXparser.disableUnicodeBuiltinKeyWordsMode();
			Expression e2 = new Expression("2pi");
			bool global2 = mXparser.checkIfUnicodeBuiltinKeyWordsMode();
			bool local2 = e2.checkIfUnicodeBuiltinKeyWordsMode();
			if (global1 && local1 && !global2 && !local2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0131() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication on/off API - global - check syntax impact";
			TestCommonTools.consolePrintTestApiStart(131, testDescr);
			mXparser.enableImpliedMultiplicationMode();
			Expression e1 = new Expression("2pi");
			bool syn1 = e1.checkSyntax();
			mXparser.disableImpliedMultiplicationMode();
			Expression e2 = new Expression("2pi");
			bool syn2 = e2.checkSyntax();
			if (syn1 && !syn2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0132() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication on/off API - local - check syntax impact";
			TestCommonTools.consolePrintTestApiStart(132, testDescr);
			Expression e = new Expression("2pi");
			e.enableImpliedMultiplicationMode();
			bool syn1 = e.checkSyntax();
			e.disableImpliedMultiplicationMode();
			bool syn2 = e.checkSyntax();
			if (syn1 && !syn2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0133() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Unicode Parser Keywords on/off API - global - check syntax impact";
			TestCommonTools.consolePrintTestApiStart(133, testDescr);
			mXparser.enableUnicodeBuiltinKeyWordsMode();
			Expression e1 = new Expression("√π");
			bool syn1 = e1.checkSyntax();
			mXparser.disableUnicodeBuiltinKeyWordsMode();
			Expression e2 = new Expression("√π");
			bool syn2 = e2.checkSyntax();
			if (syn1 && !syn2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0134() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Unicode Parser Keywords on/off API - local - check syntax impact";
			TestCommonTools.consolePrintTestApiStart(134, testDescr);
			Expression e = new Expression("√π");
			e.enableUnicodeBuiltinKeyWordsMode();
			bool syn1 = e.checkSyntax();
			e.disableUnicodeBuiltinKeyWordsMode();
			bool syn2 = e.checkSyntax();
			if (syn1 && !syn2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0135() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Unicode Parser Keywords on/off API - global - syntax help";
			TestCommonTools.consolePrintTestApiStart(135, testDescr);
			mXparser.enableUnicodeBuiltinKeyWordsMode();
			int n1 = mXparser.getKeyWords().Count;
			mXparser.disableUnicodeBuiltinKeyWordsMode();
			int n2 = mXparser.getKeyWords().Count;
			if (n1 == n2 + 49)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0136() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Unicode Parser Keywords on/off API - local - syntax help";
			TestCommonTools.consolePrintTestApiStart(136, testDescr);
			Expression e = new Expression("2pi");
			e.enableUnicodeBuiltinKeyWordsMode();
			int n1 = e.getKeyWords().Count;
			e.disableUnicodeBuiltinKeyWordsMode();
			int n2 = e.getKeyWords().Count;
			if (n1 == n2 + 49)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0137() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Attempt to fix expression string on/off API - global and local";
			TestCommonTools.consolePrintTestApiStart(137, testDescr);
			mXparser.enableAttemptToFixExpStrMode();
			Expression e1 = new Expression("-+2++3--3+-4-+5-->6<--7<->8++");
			bool global1 = mXparser.checkIfAttemptToFixExpStrMode();
			bool local1 = e1.checkIfAttemptToFixExpStrMode();
			mXparser.disableAttemptToFixExpStrMode();
			Expression e2 = new Expression("-+2++3--3+-4-+5-->6<--7<->8++");
			bool global2 = mXparser.checkIfAttemptToFixExpStrMode();
			bool local2 = e2.checkIfAttemptToFixExpStrMode();
			if (global1 && local1 && !global2 && !local2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0138() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Attempt to fix expression string on/off API - global - check syntax impact";
			TestCommonTools.consolePrintTestApiStart(138, testDescr);
			mXparser.enableAttemptToFixExpStrMode();
			Expression e1 = new Expression("-+2++3--3+-4-+5-->6<--7<->8++");
			bool syn1 = e1.checkSyntax();
			mXparser.disableAttemptToFixExpStrMode();
			Expression e2 = new Expression("-+2++3--3+-4-+5-->6<--7<->8++");
			bool syn2 = e2.checkSyntax();
			if (syn1 && !syn2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0139() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Attempt to fix expression string on/off API - local - check syntax impact";
			TestCommonTools.consolePrintTestApiStart(139, testDescr);
			Expression e = new Expression("-+2++3--3+-4-+5-->6<--7<->8++");
			e.enableAttemptToFixExpStrMode();
			bool syn1 = e.checkSyntax();
			e.disableAttemptToFixExpStrMode();
			bool syn2 = e.checkSyntax();
			if (syn1 && !syn2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0140() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(140, testDescr);
			testResult = testCanonicalString("2--3", "2+3");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0141() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(141, testDescr);
			testResult = testCanonicalString("2++3", "2+3");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0142() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(142, testDescr);
			testResult = testCanonicalString("2+-3", "2-3");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0143() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(143, testDescr);
			testResult = testCanonicalString("2-+3", "2-3");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0144() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(144, testDescr);
			testResult = testCanonicalString("2--3<--4", "2+3<--4");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0145() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(145, testDescr);
			testResult = testCanonicalString("2--3-->4", "2+3-->4");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0146() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(146, testDescr);
			testResult = testCanonicalString("+2--3-->4-", "2+3-->4");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0147() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(147, testDescr);
			testResult = testCanonicalString("-2--3-->4+", "-2+3-->4");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0148() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Calc Steps Register - Expression 2*(3+4)+5";
			TestCommonTools.consolePrintTestApiStart(148, testDescr);
			Expression e = new Expression("2*(3+4)+5");
			CalcStepsRegister calcStepsRegister = new CalcStepsRegister();
			double result = e.calculate(calcStepsRegister);
			if (result != calcStepsRegister.result) testResult = false;
			if (!e.getExpressionString().Equals(calcStepsRegister.expressionStringStart)) testResult = false;
			if (calcStepsRegister.argumentNameStart.Length > 0) testResult = false;
			if (calcStepsRegister.functionNameStart.Length > 0) testResult = false;
			if (calcStepsRegister.calcStepRecords.Count != 4)  testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0149() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Calc Steps Register - Argument x = 2*(3+4)+5";
			TestCommonTools.consolePrintTestApiStart(149, testDescr);
			Argument x = new Argument("x", "2*(3+4)+5");
			CalcStepsRegister calcStepsRegister = new CalcStepsRegister();
			double result = x.getArgumentValue(calcStepsRegister);
			if (result != calcStepsRegister.result) testResult = false;
			if (!x.getArgumentName().Equals(calcStepsRegister.argumentNameStart)) testResult = false;
			if (!x.getArgumentExpressionString().Equals(calcStepsRegister.expressionStringStart)) testResult = false;
			if (calcStepsRegister.functionNameStart.Length > 0) testResult = false;
			if (calcStepsRegister.calcStepRecords.Count != 4)  testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0150() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Calc Steps Register - Function f(x) = 2*(3+4)+5";
			TestCommonTools.consolePrintTestApiStart(150, testDescr);
			Function f = new Function("f(x) = 2*(3+4)+5");
			CalcStepsRegister calcStepsRegister = new CalcStepsRegister();
			double result = f.calculate(calcStepsRegister);
			if (!f.getFunctionName().Equals(calcStepsRegister.functionNameStart)) testResult = false;
			if (!f.getFunctionExpressionString().Trim().Equals(calcStepsRegister.expressionStringStart)) testResult = false;
			if (calcStepsRegister.argumentNameStart.Length > 0) testResult = false;
			if (calcStepsRegister.calcStepRecords.Count != 4)  testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0151() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Calc Steps Register - Expression f(x,y)+z+(x*y)/z";
			TestCommonTools.consolePrintTestApiStart(151, testDescr);
			CalcStepsRegister calcStepsRegister = new CalcStepsRegister();
			Argument x = new Argument("x", "2*rList(2,1,3,5,4)");
			Argument y = new Argument("y = 2*x", x);
			Argument z = new Argument("z = 3*y/x", x, y);
			Function f = new Function("f(a,b) = a*b");
			Expression e = new Expression("f(x,y)+z+(x*y)/z", x, y, z, f);
			double result = e.calculate(calcStepsRegister);
			if (result != calcStepsRegister.result) testResult = false;
			if (!e.getExpressionString().Equals(calcStepsRegister.expressionStringStart)) testResult = false;
			if (calcStepsRegister.argumentNameStart.Length > 0) testResult = false;
			if (calcStepsRegister.functionNameStart.Length > 0) testResult = false;
			if (calcStepsRegister.calcStepRecords.Count != 60)  testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0152() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(152, testDescr);
			testResult = testCanonicalString("sum(i, 1, 10, 2*xi)", "sum(i,1,10,2*x*i)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0153() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(153, testDescr);
			testResult = testCanonicalString("sum(i, 1, 10, xi*2)", "sum(i,1,10,x*i*2)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0154() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(154, testDescr);
			testResult = testCanonicalString("sum(i, 1, 10, 2*ix)", "sum(i,1,10,2*i*x)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0155() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(155, testDescr);
			testResult = testCanonicalString("sum(i, 1, 10, ix*2)", "sum(i,1,10,i*x*2)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0156() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(156, testDescr);
			testResult = testCanonicalString("sum(i, 1, 10, 2*xpi)", "sum(i,1,10,2*x*pi)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0157() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(157, testDescr);
			testResult = testCanonicalString("sum(i, 1, 10, xpi*2)", "sum(i,1,10,x*pi*2)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0158() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(158, testDescr);
			testResult = testCanonicalString("sum(i, 1, 10, 2*pix)", "sum(i,1,10,2*pi*x)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0159() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(159, testDescr);
			testResult = testCanonicalString("sum(i, 1, 10, pix*2)", "sum(i,1,10,pi*x*2)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0160() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(160, testDescr);
			testResult = testCanonicalString("300+Caster_Attack*3", "300+Cast*e*r_Attack*3");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0161() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(161, testDescr);
			testResult = testCanonicalString("300+Caster_Attack(2)*3", "300+Cast*e*r_Attack(2)*3");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0162() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(162, testDescr);
			testResult = testCanonicalString("300+Caster_AttackC(2)*3", "300+Cast*e*r_Attack*C(2)*3");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0163() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(163, testDescr);
			mXparser.disableImpliedMultiplicationMode();
			testResult = testCanonicalString("300+Caster_AttackC(2)*3", "300+Caster_AttackC(2)*3");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
        [TestMethod]
        public void testApi0164() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
            String testDescr = "Serialization / Deserialization: Argument x Bytes";
            TestCommonTools.consolePrintTestApiStart(164, testDescr);
			Argument x = new Argument("x = 3");
			Argument y = new Argument("y = 2*x", x);
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            byte[] data = SerializationUtils.serializeToBytes(y);
			mXparser.consolePrintln();
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			Argument ys = SerializationUtils.deserializeFromBytes<Argument>(data);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
            SerializationUtils.disableBinarySerialization();
            if (ys != null)
				if (y.getArgumentName().Equals(ys.getArgumentName()) && y.getArgumentValue() == ys.getArgumentValue())
					testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
        }
        [TestMethod]
		public void testApi0165() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Serialization / Deserialization: Function x String";
			TestCommonTools.consolePrintTestApiStart(165, testDescr);
			Constant c = new Constant("c = 3");
			Function g = new Function("g(x) = 2*x + c", c);
			Function f = new Function("f(x,y) = g(x)*g(y)", g);
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            String data = SerializationUtils.serializeToString(f);
			mXparser.consolePrintln();
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			Function fs = SerializationUtils.deserializeFromString<Function>(data);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
            SerializationUtils.disableBinarySerialization();
            if (fs != null)
				if (f.getFunctionName().Equals(fs.getFunctionName()) && f.calculate(2,3) == fs.calculate(2, 3))
					testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0166() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Serialization / Deserialization: RecursiveArgument x Bytes";
			TestCommonTools.consolePrintTestApiStart(166, testDescr);
			RecursiveArgument fib = new RecursiveArgument("fib(n)= fib(n-1)+fib(n-2)");
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            byte[] data = SerializationUtils.serializeToBytes(fib);
			mXparser.consolePrintln();
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			RecursiveArgument fibs = SerializationUtils.deserializeFromBytes<RecursiveArgument>(data);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
            SerializationUtils.disableBinarySerialization();
            fib.addBaseCase(0, 0);
			fib.addBaseCase(1, 1);
			if (fibs != null) {
				fibs.addBaseCase(0, 0);
				fibs.addBaseCase(1, 1);
				if (fib.getArgumentName().Equals(fibs.getArgumentName()) && fib.getArgumentValue(10) == fibs.getArgumentValue(10))
					testResult = true;
			}
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0167() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Serialization / Deserialization: Extended Argument x String";
			TestCommonTools.consolePrintTestApiStart(167, testDescr);
			Argument x = new Argument("x", new PiMultArgExt());
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            String s = SerializationUtils.serializeToString(x);
			mXparser.consolePrintln();
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			Argument xs = SerializationUtils.deserializeFromString<Argument>(s);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
            SerializationUtils.disableBinarySerialization();
            if (xs != null) {
				if (x.getArgumentName().Equals(xs.getArgumentName()) && x.getArgumentValue() == xs.getArgumentValue())
					testResult = true;
			}
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0168() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Serialization / Deserialization: Extended Function x Bytes";
			TestCommonTools.consolePrintTestApiStart(168, testDescr);
            Function f = new Function("f", new FunExt());
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            byte[] data = SerializationUtils.serializeToBytes(f);
			mXparser.consolePrintln();
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			Function fs = SerializationUtils.deserializeFromBytes<Function>(data);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
            SerializationUtils.disableBinarySerialization();
            if (fs != null) {
				if (f.getFunctionName().Equals(fs.getFunctionName()) && f.calculate(2, 3) == fs.calculate(2, 3))
					testResult = true;
			}
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0169() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Serialization / Deserialization: Extended Function Variadic x String";
			TestCommonTools.consolePrintTestApiStart(168, testDescr);
			Function f = new Function("f", new FunExtVar());
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            String data = SerializationUtils.serializeToString(f);
			mXparser.consolePrintln();
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			Function fs = SerializationUtils.deserializeFromString<Function>(data);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
            SerializationUtils.disableBinarySerialization();
            if (fs != null) {
				if (f.getFunctionName().Equals(fs.getFunctionName()) && f.calculate(2, 3, 4, 5) == fs.calculate(2, 3, 4, 5))
					testResult = true;
			}
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0170() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Serialization / Deserialization: Constant x Bytes";
			TestCommonTools.consolePrintTestApiStart(170, testDescr);
			Constant b = new Constant("b = 5");
			Constant a = new Constant("a = 2*b", b);
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            byte[] data = SerializationUtils.serializeToBytes(a);
			mXparser.consolePrintln();
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			Constant acs = SerializationUtils.deserializeFromBytes<Constant>(data);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
            SerializationUtils.disableBinarySerialization();
            if (acs != null) {
				if (a.getConstantName().Equals(acs.getConstantName()) && a.getConstantValue() == acs.getConstantValue())
					testResult = true;
			}
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0171() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Serialization / Deserialization: Expression x Bytes";
			TestCommonTools.consolePrintTestApiStart(171, testDescr);
			Constant a = new Constant("a = 0.0001");
			Function s = new Function("s(x) = if( abs(x) < a, x, 2*s(x/2)*c(x/2) )", a);
			Function c = new Function("c(x) = if( abs(x) < a, 1, c(x/2)^2-s(x/2)^2 )", a);
			a = null;
			s.addDefinitions(c);
			c.addDefinitions(s);
			Expression e1 = new Expression("sin(5)-s(5)", s);
			Expression e2 = new Expression("cos(5)-c(5)", c);
			double v1 = e1.calculate();
			double v2 = e2.calculate();
            bool syn1 = e1.getSyntaxStatus();
            bool syn2 = e2.getSyntaxStatus();
            c = null;
			s = null;
			mXparser.consolePrintln();
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            byte[] data1 = SerializationUtils.serializeToBytes(e1);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			byte[] data2 = SerializationUtils.serializeToBytes(e2);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			Expression es1 = SerializationUtils.deserializeFromBytes<Expression>(data1);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
			Expression es2 = SerializationUtils.deserializeFromBytes<Expression>(data2);
			mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
            SerializationUtils.disableBinarySerialization();
            if (es1 != null && es2 != null) {
                bool syns1 = es1.getSyntaxStatus();
                bool syns2 = es2.getSyntaxStatus();
                double vs1 = es1.calculate();
				double vs2 = es2.calculate();
                if (syn1 == syns1 && syn2 == syns2)
                    if (e1.getExpressionString().Equals(es1.getExpressionString()) && e2.getExpressionString().Equals(es2.getExpressionString()) && v1 == vs1 && v2 == vs2)
						testResult = true;
			}
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0172() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Serialization / Deserialization: Expression x File";
			TestCommonTools.consolePrintTestApiStart(171, testDescr);
			Argument x = new Argument("x = 5");
			Function f = new Function("f(x,y) = x + 2*y");
			Expression e = new Expression("f(2,3)*x", f, x);
			double v = e.calculate();
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            try {
				String filePath = Path.GetTempFileName();
				mXparser.consolePrintln();
				bool serializationDone = SerializationUtils.serializeToFile(e, filePath);
				mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
				Expression es = SerializationUtils.deserializeFromFile<Expression>(filePath);
				mXparser.consolePrintln(SerializationUtils.getLastOperationMessage());
				File.Delete(filePath);
				mXparser.consolePrintln("File: " + filePath + " is deleted.");
				if (es != null) {
					double vs = es.calculate();
					if (e.getExpressionString().Equals(es.getExpressionString()) && v == vs)
						testResult = true;
				}
			} catch (Exception ex) {
				mXparser.consolePrintln(ex.Message);
                mXparser.consolePrintln(ex.StackTrace);
            }
            SerializationUtils.disableBinarySerialization();
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0173() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Disabled serialization: serializeToBytes";
			TestCommonTools.consolePrintTestApiStart(173, testDescr);
			Argument x = new Argument("x = 5");
			SerializationUtils.disableBinarySerialization();
			byte[] data = SerializationUtils.serializeToBytes(x);
			if (data == null && !SerializationUtils.checkLastOperationWasSuccessful())
				testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0174() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Disabled serialization: serializeToString";
			TestCommonTools.consolePrintTestApiStart(174, testDescr);
			Argument x = new Argument("x = 5");
			SerializationUtils.disableBinarySerialization();
			String data = SerializationUtils.serializeToString(x);
			if (data == null && !SerializationUtils.checkLastOperationWasSuccessful())
				testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0175() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Disabled serialization: serializeToFile";
			TestCommonTools.consolePrintTestApiStart(175, testDescr);
			Argument x = new Argument("x = 5");
			SerializationUtils.disableBinarySerialization();
			try {
                String filePath = Path.GetTempFileName();
                mXparser.consolePrintln();
				bool serializationDone = SerializationUtils.serializeToFile(x, filePath);
				if (!serializationDone && !SerializationUtils.checkLastOperationWasSuccessful())
					testResult = true;
			} catch (Exception ex) {
				mXparser.consolePrintln(ex.Message);
                mXparser.consolePrintln(ex.StackTrace);
			}
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0176() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Disabled serialization: deserializeFromBytes";
			TestCommonTools.consolePrintTestApiStart(176, testDescr);
			SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
			Argument x = new Argument("x = 5");
			byte[] data = SerializationUtils.serializeToBytes(x);
			SerializationUtils.disableBinarySerialization();
			Argument xs = SerializationUtils.deserializeFromBytes<Argument>(data);
			if (data != null && xs == null && !SerializationUtils.checkLastOperationWasSuccessful())
				testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0177() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Disabled serialization: deserializeFromString";
			TestCommonTools.consolePrintTestApiStart(177, testDescr);
			SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
			Argument x = new Argument("x = 5");
			String data = SerializationUtils.serializeToString(x);
			SerializationUtils.disableBinarySerialization();
			Argument xs = SerializationUtils.deserializeFromString<Argument>(data);
			if (data != null && xs == null && !SerializationUtils.checkLastOperationWasSuccessful())
				testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0178() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Disabled serialization: deserializeFromFile";
			TestCommonTools.consolePrintTestApiStart(178, testDescr);
			Argument x = new Argument("x = 5");
			try {
                String filePath = Path.GetTempFileName();
                mXparser.consolePrintln();
				SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
				bool serializationDone = SerializationUtils.serializeToFile(x, filePath);
				SerializationUtils.disableBinarySerialization();
				Argument xs = SerializationUtils.deserializeFromFile<Argument>(filePath);
				if (serializationDone && xs == null && !SerializationUtils.checkLastOperationWasSuccessful())
					testResult = true;
			} catch (Exception ex) {
				mXparser.consolePrintln(ex.Message);
                mXparser.consolePrintln(ex.StackTrace);
            }
			SerializationUtils.disableBinarySerialization();
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0179() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Check all descriptions of keywords - lengths";
			TestCommonTools.consolePrintTestApiStart(179, testDescr);
			List<KeyWord> keywords = mXparser.getKeyWords();
			foreach (KeyWord kw in keywords)
				if (kw.description.Length <= 5) {
					testResult = false;
					break;
				}
			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0180() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Check all descriptions of keywords - type description";
			TestCommonTools.consolePrintTestApiStart(180, testDescr);
			List<KeyWord> keywords = mXparser.getKeyWords();
			foreach (KeyWord kw in keywords)
				if (!kw.description.ToLower().Contains(Token.getTokenTypeDescription(kw.wordTypeId).ToLower())) {
					mXparser.consolePrintln(Token.getTokenTypeDescription(kw.wordTypeId));
					mXparser.consolePrintHelp(kw.description);
					testResult = false;
					break;
				}
			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0181() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Check all parser token types - descriptions";
			TestCommonTools.consolePrintTestApiStart(181, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			if (BinaryRelation.TYPE_DESC.Equals(stringResources.BINARY_RELATION)
					&& BitwiseOperator.TYPE_DESC.Equals(stringResources.BITWISE_OPERATOR)
					&& BooleanOperator.TYPE_DESC.Equals(stringResources.BOOLEAN_OPERATOR)
					&& CalculusOperator.TYPE_DESC.Equals(stringResources.CALCULUS_OPERATOR)
					&& ConstantValue.TYPE_DESC.Equals(stringResources.CONSTANT_VALUE)
					&& Function1Arg.TYPE_DESC.Equals(stringResources.FUNCTION_1_ARG)
					&& Function2Arg.TYPE_DESC.Equals(stringResources.FUNCTION_2_ARG)
					&& Function3Arg.TYPE_DESC.Equals(stringResources.FUNCTION_3_ARG)
					&& FunctionVariadic.TYPE_DESC.Equals(stringResources.FUNCTION_VARIADIC)
					&& Operator.TYPE_DESC.Equals(stringResources.OPERATOR)
					&& ParserSymbol.TYPE_DESC.Equals(stringResources.PARSER_SYMBOL)
					&& RandomVariable.TYPE_DESC.Equals(stringResources.RANDOM_VARIABLE)
					&& Unit.TYPE_DESC.Equals(stringResources.UNIT)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0182() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Check all user defined token types - descriptions";
			TestCommonTools.consolePrintTestApiStart(182, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			if (Argument.TYPE_DESC.Equals(stringResources.USER_DEFINED_ARGUMENT)
					&& Constant.TYPE_DESC.Equals(stringResources.USER_DEFINED_CONSTANT)
					&& Expression.TYPE_DESC.Equals(stringResources.USER_DEFINED_EXPRESSION)
					&& Function.TYPE_DESC.Equals(stringResources.USER_DEFINED_FUNCTION)
					&& RecursiveArgument.TYPE_DESC_RECURSIVE.Equals(stringResources.USER_DEFINED_RECURSIVE_ARGUMENT)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0183() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Check all user defined token types - descriptions";
			TestCommonTools.consolePrintTestApiStart(183, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			if (Argument.TYPE_DESC.Equals(stringResources.USER_DEFINED_ARGUMENT)
					&& Constant.TYPE_DESC.Equals(stringResources.USER_DEFINED_CONSTANT)
					&& Expression.TYPE_DESC.Equals(stringResources.USER_DEFINED_EXPRESSION)
					&& Function.TYPE_DESC.Equals(stringResources.USER_DEFINED_FUNCTION)
					&& RecursiveArgument.TYPE_DESC_RECURSIVE.Equals(stringResources.USER_DEFINED_RECURSIVE_ARGUMENT)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0184() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentDefinitionString, PrimitiveElement...elements) - argumentDefinitionString == null, elements == null";
			TestCommonTools.consolePrintTestApiStart(184, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument(null);
			Argument[] x = null;
			Argument b = new Argument("b", x);
			if (
					!a.checkSyntax()
					&& a.getErrorMessage().Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !b.checkSyntax()
					&& b.getErrorMessage().Contains(stringResources.PROVIDED_ELEMENTS_ARE_NULL)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0185() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentDefinitionString, PrimitiveElement...elements) - nameOnlyTokenRegExp";
			TestCommonTools.consolePrintTestApiStart(185, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("a");
			Argument b = new Argument("   b   ");
			if (
					a.getArgumentName().Equals("a")
					&& a.checkSyntax()
					&& a.getArgumentType() == Argument.FREE_ARGUMENT
					&& a.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& b.getArgumentName().Equals("b")
					&& b.checkSyntax()
					&& b.getArgumentType() == Argument.FREE_ARGUMENT
					&& b.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0186() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentDefinitionString, PrimitiveElement...elements) - constArgDefStrRegExp";
			TestCommonTools.consolePrintTestApiStart(186, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("a = 2*4");
			Argument b = new Argument("   b    = 2*a   ");
			Argument c = new Argument("   c    = 2*a   ");
			c.addArguments(a);
			if (
					a.getArgumentName().Equals("a")
					&& a.checkSyntax()
					&& a.getArgumentType() == Argument.FREE_ARGUMENT
					&& a.getArgumentValue() == 8
					&& a.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& b.getArgumentName().Equals("b")
					&& b.getArgumentExpressionString().Equals("2*a")
					&& b.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& b.getArgumentType() == Argument.DEPENDENT_ARGUMENT
					&& !b.checkSyntax()
					&& b.getErrorMessage().Contains(stringResources.INVALID_TOKEN)
					&& !b.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& c.getArgumentName().Equals("c")
					&& c.checkSyntax()
					&& c.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED)
					) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0187() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentDefinitionString, PrimitiveElement...elements) - incorrect definition string";
			TestCommonTools.consolePrintTestApiStart(187, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("a+2");
			Argument b = new Argument("b( = 2   ");
			Argument c = new Argument("   c(x) = 2*x   ");
			if (
					!a.checkSyntax()
					&& a.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_DEFINITION)
					&& a.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& a.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !b.checkSyntax()
					&& b.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_DEFINITION)
					&& b.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& b.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !c.checkSyntax()
					&& c.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_DEFINITION)
					&& c.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& c.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0188() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentDefinitionString, bool forceDependent, PrimitiveElement...elements) - argumentDefinitionString == null, elements == null";
			TestCommonTools.consolePrintTestApiStart(188, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument(null, true);
			Argument[] x = null;
			Argument b = new Argument("b", true, x);
			if (
					!a.checkSyntax()
					&& a.getErrorMessage().Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !b.checkSyntax()
					&& b.getErrorMessage().Contains(stringResources.PROVIDED_ELEMENTS_ARE_NULL)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0189() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentDefinitionString, bool forceDependent, PrimitiveElement...elements) - nameOnlyTokenRegExp";
			TestCommonTools.consolePrintTestApiStart(189, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("a", true);
			Argument b = new Argument("   b   ", true);
			if (
					a.getArgumentName().Equals("a")
					&& a.checkSyntax()
					&& a.getArgumentType() == Argument.FREE_ARGUMENT
					&& a.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& b.getArgumentName().Equals("b")
					&& b.checkSyntax()
					&& b.getArgumentType() == Argument.FREE_ARGUMENT
					&& b.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0190() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentDefinitionString, bool forceDependent, PrimitiveElement...elements)";
			TestCommonTools.consolePrintTestApiStart(190, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("a = 2", false);
			Argument b = new Argument("b = 2", true);
			if (
					a.getArgumentName().Equals("a")
					&& a.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& a.checkSyntax()
					&& a.getArgumentType() == Argument.FREE_ARGUMENT
					&& b.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& b.getArgumentName().Equals("b")
					&& b.checkSyntax()
					&& b.getArgumentType() == Argument.DEPENDENT_ARGUMENT
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0191() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentName, double argumentValue) - argumentName = null";
			TestCommonTools.consolePrintTestApiStart(191, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument(null,2);
			if (a.getErrorMessage().Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !a.checkSyntax()
					&& a.getArgumentName().Length == 0
					&& Double.IsNaN(a.getArgumentValue())
					&& a.getArgumentType() == Argument.FREE_ARGUMENT
				) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0192() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentName, double argumentValue) - invalid argumentName";
			TestCommonTools.consolePrintTestApiStart(192, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("1",2);
			Argument b = new Argument("x()",2);
			Argument c = new Argument("x(1)",2);
			Argument d = new Argument("x = ",2);
			Argument e = new Argument("1+x",2);
			Argument f = new Argument("1x",2);
			if (a.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& a.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& a.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !a.checkSyntax()
					&& b.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& b.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& b.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !b.checkSyntax()
					&& c.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& c.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& c.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !c.checkSyntax()
					&& d.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& d.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& d.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !d.checkSyntax()
					&& e.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& e.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& e.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !e.checkSyntax()
					&& f.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& f.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& f.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !f.checkSyntax()
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0193() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentName, double argumentValue)";
			TestCommonTools.consolePrintTestApiStart(193, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("a",1);
			Argument a1 = new Argument("a1",2);
			Argument a1b = new Argument("a1b",3);
			Argument x = new Argument("   x ",4);
			if (
					a.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& a.checkSyntax()
					&& a.getArgumentType() == Argument.FREE_ARGUMENT
					&& a.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& a.getArgumentName().Equals("a")
					&& a.getArgumentValue() == 1
					&& a1.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& a1.checkSyntax()
					&& a1.getArgumentType() == Argument.FREE_ARGUMENT
					&& a1.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& a1.getArgumentName().Equals("a1")
					&& a1.getArgumentValue() == 2
					&& a1b.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& a1b.checkSyntax()
					&& a1b.getArgumentType() == Argument.FREE_ARGUMENT
					&& a1b.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& a1b.getArgumentName().Equals("a1b")
					&& a1b.getArgumentValue() == 3
					&& x.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& x.checkSyntax()
					&& x.getArgumentType() == Argument.FREE_ARGUMENT
					&& x.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& x.getArgumentName().Equals("x")
					&& x.getArgumentValue() == 4
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0194() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentName, ArgumentExtension argumentExtension) - argumentName = null, argumentExtension = null";
			TestCommonTools.consolePrintTestApiStart(194, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument(null,new PiMultArgExt());
			PiMultArgExt nullExtension = null;
			Argument b = new Argument("b", nullExtension);
			if (
					a.getErrorMessage().Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !a.checkSyntax()
					&& a.getArgumentName().Length == 0
					&& a.getArgumentType() == Argument.FREE_ARGUMENT
					&& a.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& Double.IsNaN(a.getArgumentValue())
					&& b.getErrorMessage().Contains(stringResources.PROVIDED_EXTENSION_IS_NULL)
					&& !b.checkSyntax()
					&& b.getArgumentName().Length == 0
					&& b.getArgumentType() == Argument.FREE_ARGUMENT
					&& b.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& Double.IsNaN(b.getArgumentValue())
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0195() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentName, ArgumentExtension argumentExtension) - invalid argumentName";
			TestCommonTools.consolePrintTestApiStart(195, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			PiMultArgExt piMultArgExt = new PiMultArgExt();
			Argument a = new Argument("1", piMultArgExt);
			Argument b = new Argument("x()", piMultArgExt);
			Argument c = new Argument("x(1)", piMultArgExt);
			Argument d = new Argument("x = ", piMultArgExt);
			Argument e = new Argument("1+x", piMultArgExt);
			Argument f = new Argument("1x", piMultArgExt);
			if (a.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& a.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& a.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !a.checkSyntax()
					&& b.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& b.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& b.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !b.checkSyntax()
					&& c.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& c.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& c.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !c.checkSyntax()
					&& d.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& d.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& d.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !d.checkSyntax()
					&& e.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& e.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& e.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !e.checkSyntax()
					&& f.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& f.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& f.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !f.checkSyntax()
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0196() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentName, ArgumentExtension argumentExtension)";
			TestCommonTools.consolePrintTestApiStart(196, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("a",new PiMultArgExt());
			Argument b = new Argument("  b ",new PiMultArgExt());
			if (
					a.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& a.checkSyntax()
					&& a.getArgumentName().Equals("a")
					&& a.getArgumentType() == Argument.FREE_ARGUMENT
					&& a.getArgumentBodyType() == Argument.BODY_EXTENDED
					&& b.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& b.checkSyntax()
					&& b.getArgumentName().Equals("b")
					&& b.getArgumentType() == Argument.FREE_ARGUMENT
					&& b.getArgumentBodyType() == Argument.BODY_EXTENDED
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0197() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentName, String argumentExpressionString, PrimitiveElement... elements) - argumentName = null, argumentExpressionString = null, elements = null";
			TestCommonTools.consolePrintTestApiStart(197, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			String nullString = null;
			Argument[] nullElements = null;
			Argument a = new Argument(nullString, "2+3");
			Argument b = new Argument("b", nullString);
			Argument c = new Argument("b", "2+3", nullElements);
			if (
					a.getErrorMessage().Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !a.checkSyntax()
					&& a.getArgumentName().Length == 0
					&& a.getArgumentType() == Argument.FREE_ARGUMENT
					&& a.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& Double.IsNaN(a.getArgumentValue())
					&& b.getErrorMessage().Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !b.checkSyntax()
					&& b.getArgumentName().Length == 0
					&& b.getArgumentType() == Argument.FREE_ARGUMENT
					&& b.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& Double.IsNaN(b.getArgumentValue())
					&& c.getErrorMessage().Contains(stringResources.PROVIDED_ELEMENTS_ARE_NULL)
					&& !c.checkSyntax()
					&& c.getArgumentName().Length == 0
					&& c.getArgumentType() == Argument.FREE_ARGUMENT
					&& c.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& Double.IsNaN(c.getArgumentValue())
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0198() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentName, String argumentExpressionString, PrimitiveElement... elements) - invalid argumentName";
			TestCommonTools.consolePrintTestApiStart(198, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("1", "2+3");
			Argument b = new Argument("x()", "2+3");
			Argument c = new Argument("x(1)", "2+3");
			Argument d = new Argument("x = ", "2+3");
			Argument e = new Argument("1+x", "2+3");
			Argument f = new Argument("1x", "2+3");
			if (a.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& a.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& a.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !a.checkSyntax()
					&& b.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& b.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& b.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !b.checkSyntax()
					&& c.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& c.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& c.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !c.checkSyntax()
					&& d.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& d.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& d.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !d.checkSyntax()
					&& e.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& e.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& e.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !e.checkSyntax()
					&& f.getErrorMessage().Contains(stringResources.INVALID_ARGUMENT_NAME)
					&& f.getErrorMessage().Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& f.getErrorMessage().Contains(stringResources.PATTERN_EXAMPLES)
					&& !f.checkSyntax()
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0199() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument(String argumentName, ArgumentExtension argumentExtension)";
			TestCommonTools.consolePrintTestApiStart(199, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			Argument a = new Argument("a","2+3");
			Argument b = new Argument("  b ","2*3");
			if (a.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& a.checkSyntax()
					&& a.getArgumentName().Equals("a")
					&& a.getArgumentType() == Argument.DEPENDENT_ARGUMENT
					&& a.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& a.getArgumentValue() == 5
					&& b.getErrorMessage().Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& b.checkSyntax()
					&& b.getArgumentName().Equals("b")
					&& b.getArgumentType() == Argument.DEPENDENT_ARGUMENT
					&& b.getArgumentBodyType() == Argument.BODY_RUNTIME
					&& b.getArgumentValue() == 6
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0200() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - setDescription, getDescription";
			TestCommonTools.consolePrintTestApiStart(200, testDescr);
			Argument a = new Argument("a = 2");
			a.setDescription("b");
			if (a.getDescription().Equals("b"))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0201() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - setVerboseMode, setSilentMode, getVerboseMode";
			TestCommonTools.consolePrintTestApiStart(201, testDescr);
			Argument a = new Argument("a", "2+3");
			a.setVerboseMode();
			bool v1 = a.getVerboseMode();
			a.setSilentMode();
			bool v2 = a.getVerboseMode();
			if (v1 & !v2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0202() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Expression API - error while calculate - behaviour test";
			TestCommonTools.consolePrintTestApiStart(202, testDescr);
			Argument x = new Argument("x = if(isNaN(x) || x> 3, 100, x/2)");
			x.addArguments(x);
			String e1 = x.getErrorMessage();
			bool syn = x.checkSyntax();
			String e2 = x.getErrorMessage();
			double v = x.getArgumentValue();
			String e3 = x.getErrorMessage();
			StringResources stringResources = StringModel.getStringResources();
			if (e1.Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION)
					&& syn
					&& e2.Contains(stringResources.NO_ERRORS_DETECTED)
					&& Double.IsNaN(v)
					&& e3.Contains(stringResources.RECURSION_CALLS_COUNTER_EXCEEDED)
					&& e3.Contains(stringResources.ERROR_WHILE_EXECUTING_THE_CALCULATE)
					&& e3.Contains(stringResources.EXCEPTION)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0203() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public getComputingTime()";
			TestCommonTools.consolePrintTestApiStart(203, testDescr);
			Argument a = new Argument("a", 2);
			Argument b = new Argument("b", "sum(i, 1, 200000, i)");
			a.getArgumentValue();
			b.getArgumentValue();
			if (a.getComputingTime() == 0 && b.getComputingTime() > 0)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0204() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public void setArgumentName(String argumentName)";
			TestCommonTools.consolePrintTestApiStart(204, testDescr);
			Argument a = new Argument("a", 2);
			a.setArgumentName(null);
			Argument b = new Argument("1a2", 2);
			b.setArgumentName(null);
			Argument c = new Argument("1a2", 2);
			c.setArgumentName("c");
			c.setArgumentValue(2);
			Argument d = new Argument("d", 2);
			d.setArgumentName("1a2");
			if (a.getArgumentName().Equals("a")
					&& a.checkSyntax()
					&& b.getArgumentName().Length == 0
					&& c.getArgumentName().Equals("c")
					&& c.getArgumentValue() == 2
					&& d.getArgumentName().Equals("d")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0205() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public void setArgumentExpressionString(String argumentExpressionString)";
			TestCommonTools.consolePrintTestApiStart(205, testDescr);
			Argument a = new Argument("a = 2");
			a.setArgumentExpressionString("2+3");
			Argument b = new Argument("b = 2");
			b.setArgumentExpressionString(null);
			if (a.getArgumentType() == Argument.DEPENDENT_ARGUMENT
					&& a.getArgumentValue() == 5
					&& a.getArgumentExpressionString().Equals("2+3")
					&& b.getArgumentType() == Argument.FREE_ARGUMENT
					&& b.getArgumentValue() == 2
					&& b.getArgumentExpressionString().Equals("")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0206() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public void addDefinitions(PrimitiveElement... elements), public void addArguments(Argument... arguments)";
			TestCommonTools.consolePrintTestApiStart(206, testDescr);
			Argument x = new Argument("x = a + b + f(4)");
			Argument a = new Argument("a = 2");
			Constant b = new Constant("b = 3");
			Function f = new Function("f(x) = x");
			Argument[] nullElements = null;
			double v1 = x.getArgumentValue();
			String msg1 = x.getErrorMessage() ;
			x.addDefinitions(nullElements);
			x.addDefinitions(a, b, f);
			double v2 = x.getArgumentValue();
			String msg2 = x.getErrorMessage();
			x.removeDefinitions(a, b, f);
			x.removeDefinitions(nullElements);
			double v3 = x.getArgumentValue();
			String msg3 = x.getErrorMessage();
			StringResources stringResources = StringModel.getStringResources();
			if (Double.IsNaN(v1)
					&& msg1.Contains(stringResources.INVALID_TOKEN)
					&& msg1.Contains(stringResources.ERRORS_HAVE_BEEN_FOUND)
					&& msg1.Contains("'a'") && msg1.Contains("'b'") && msg1.Contains("'f'") && !msg1.Contains("[f]")
					&& v2 == 9
					&& msg2.Contains(stringResources.NO_ERRORS_DETECTED)
					&& !msg2.Contains("'a'") && !msg2.Contains("'b'") && msg2.Contains("'f'") && msg2.Contains("[f]")
					&& Double.IsNaN(v3)
					&& msg3.Contains(stringResources.INVALID_TOKEN)
					&& msg3.Contains(stringResources.ERRORS_HAVE_BEEN_FOUND)
					&& msg3.Contains("'a'") && msg3.Contains("'b'") && msg3.Contains("'f'") && !msg3.Contains("[f]")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0207() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - add/remove Arguments, add/remove Constants, add/remove Functions - objects";
			TestCommonTools.consolePrintTestApiStart(207, testDescr);
			Argument x = new Argument("x = a + b + f(4)");
			Argument a = new Argument("a = 2");
			Constant b = new Constant("b = 3");
			Function f = new Function("f(x) = x");
			Argument[] nullArg = null;
			Constant[] nullConst = null;
			Function[] nullFun = null;
			double v1 = x.getArgumentValue();
			String msg1 = x.getErrorMessage() ;
			x.addArguments(a);
			x.addArguments(nullArg);
			x.addConstants(b);
			x.addConstants(nullConst);
			x.addFunctions(f);
			x.addFunctions(nullFun);
			double v2 = x.getArgumentValue();
			String msg2 = x.getErrorMessage();
			x.removeArguments(a);
			x.removeArguments(nullArg);
			x.removeConstants(b);
			x.removeConstants(nullConst);
			x.removeFunctions(f);
			x.removeFunctions(nullFun);
			double v3 = x.getArgumentValue();
			String msg3 = x.getErrorMessage();
			StringResources stringResources = StringModel.getStringResources();
			if (Double.IsNaN(v1)
					&& msg1.Contains(stringResources.INVALID_TOKEN)
					&& msg1.Contains(stringResources.ERRORS_HAVE_BEEN_FOUND)
					&& msg1.Contains("'a'") && msg1.Contains("'b'") && msg1.Contains("'f'") && !msg1.Contains("[f]")
					&& v2 == 9
					&& msg2.Contains(stringResources.NO_ERRORS_DETECTED)
					&& !msg2.Contains("'a'") && !msg2.Contains("'b'") && msg2.Contains("'f'") && msg2.Contains("[f]")
					&& Double.IsNaN(v3)
					&& msg3.Contains(stringResources.INVALID_TOKEN)
					&& msg3.Contains(stringResources.ERRORS_HAVE_BEEN_FOUND)
					&& msg3.Contains("'a'") && msg3.Contains("'b'") && msg3.Contains("'f'") && !msg3.Contains("[f]")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0208() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - addConstants(List<Constant> constantsList) / getConstantIndex / getConstant / getConstantsNumber / removeAllConstants";
			TestCommonTools.consolePrintTestApiStart(208, testDescr);
			Argument x = new Argument("x = a + b + c + d");
			Constant a = new Constant("a = 1");
			Constant b = new Constant("b = 2");
			Constant c = new Constant("c = 3");
			Constant d = new Constant("d = 4");
			List<Constant> constList = new List<Constant>();
			constList.Add(a);
			constList.Add(b);
			constList.Add(c);
			constList.Add(d);

			bool syn1 = x.checkSyntax();
			String msg1 = x.getErrorMessage();
			int nconst1 = x.getConstantsNumber();
			int apos0 = x.getConstantIndex(null);
			int apos1 = x.getConstantIndex("a");
			Constant afound1 = x.getConstant(apos1);
			Constant afound11 = x.getConstant(null);

			x.addConstants(constList);

			bool syn2 = x.checkSyntax();
			String msg2 = x.getErrorMessage();
			int nconst2 = x.getConstantsNumber();
			int apos2 = x.getConstantIndex("a");
			Constant afound2 = x.getConstant(apos2);
			Constant afound21 = x.getConstant("a");

			x.removeAllConstants();

			bool syn3 = x.checkSyntax();
			String msg3 = x.getErrorMessage();
			int nconst3 = x.getConstantsNumber();
			int apos3 = x.getConstantIndex("a");
			Constant afound3 = x.getConstant(apos3);
			Constant afound31 = x.getConstant("a");

			StringResources stringResources = StringModel.getStringResources();
			if (!syn1
					&& msg1.Contains(stringResources.INVALID_TOKEN)
					&& msg1.Contains("'a'") && msg1.Contains("'b'") && msg1.Contains("'c'") && msg1.Contains("'d'")
					&& nconst1 == 0 && apos0 == -1
					&& afound1 == null & afound11 == null
					&& syn2
					&& msg2.Contains(stringResources.NO_ERRORS_DETECTED)
					&& !msg2.Contains("'a'") && !msg2.Contains("'b'") && !msg2.Contains("'c'") && !msg2.Contains("'d'")
					&& nconst2 == 4 && apos2 == 0
					&& afound2 == afound21 && afound2.getConstantName().Equals("a")
					&& !syn3
					&& msg3.Contains(stringResources.INVALID_TOKEN)
					&& msg3.Contains("'a'") && msg3.Contains("'b'") && msg3.Contains("'c'") && msg3.Contains("'d'")
					&& nconst3 == 0 && apos3 == -1
					&& afound3 == null & afound31 == null
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0209() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - defineArguments(String... argumentsNames / getArgumentIndex(String argumentName) / getArgument(String argumentName) / getArgument(int argumentIndex) / getArgumentsNumber() / removeAllArguments()";
			TestCommonTools.consolePrintTestApiStart(209, testDescr);
			Argument x = new Argument("x = a+b+c+d+e+f");
			String[] nullStr = null;
			x.defineArguments(nullStr);
			bool syn1 = x.checkSyntax();
			String msg1 = x.getErrorMessage();
			int narg1 = x.getArgumentsNumber();
			int apos0 = x.getArgumentIndex(null);
			int apos1 = x.getArgumentIndex("a");
			Argument afound1 = x.getArgument(apos1);
			Argument afound11 = x.getArgument("a");
			x.defineArguments("c", "a", "b");
			bool syn2 = x.checkSyntax();
			String msg2 = x.getErrorMessage();
			int narg2 = x.getArgumentsNumber();
			int apos2 = x.getArgumentIndex("a");
			Argument afound2 = x.getArgument(apos2);
			Argument afound21 = x.getArgument("a");
			x.defineArguments(nullStr);
			x.defineArguments("d", "f");
			bool syn3 = x.checkSyntax();
			String msg3 = x.getErrorMessage();
			int narg3 = x.getArgumentsNumber();
			int apos3 = x.getArgumentIndex("a");
			Argument afound3 = x.getArgument(apos3);
			Argument afound31 = x.getArgument("a");
			x.removeAllArguments();
			x.defineArguments(nullStr);
			bool syn4 = x.checkSyntax();
			String msg4 = x.getErrorMessage();
			int narg4 = x.getArgumentsNumber();
			int apos4 = x.getArgumentIndex("a");
			Argument afound4 = x.getArgument(apos4);
			Argument afound41 = x.getArgument("a");
			StringResources stringResources = StringModel.getStringResources();
			if (!syn1
					&& msg1.Contains(stringResources.INVALID_TOKEN)
					&& msg1.Contains("'a'") && msg1.Contains("'b'") && msg1.Contains("'c'") && msg1.Contains("'d'") && msg1.Contains("'f'")
					&& narg1 == 0 && apos0 == -1 && apos1 == -1
					&& afound1 == null && afound11 == null
					&& !syn2
					&& msg2.Contains(stringResources.INVALID_TOKEN)
					&& msg2.Contains("'d'") && msg2.Contains("'f'")
					&& narg2 == 3 && apos2 == 1
					&& afound2 == afound21 && afound2.getArgumentName().Equals("a")
					&& syn3
					&& msg3.Contains(stringResources.NO_ERRORS_DETECTED)
					&& !msg3.Contains("'a'") && !msg3.Contains("'b'") && !msg3.Contains("'c'") && !msg3.Contains("'d'") && !msg3.Contains("'f'")
					&& narg3 == 5 && apos3 == 1
					&& afound3 == afound31 && afound3.getArgumentName().Equals("a")
					&& !syn4
					&& msg4.Contains(stringResources.INVALID_TOKEN)
					&& msg4.Contains("'a'") && msg4.Contains("'b'") && msg4.Contains("'c'") && msg4.Contains("'d'") && msg4.Contains("'f'")
					&& narg4 == 0 && apos4 == -1
					&& afound4 == null && afound41 == null
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}

		[TestMethod]
		public void testApi0210() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - defineArguments(String... getFunctionIndex / getFunction / getFunctionsNumber / removeAllFunctions";
			TestCommonTools.consolePrintTestApiStart(210, testDescr);
			Argument x = new Argument("x = a(1)+b(2)+c(3)+d(4)");
			Function a = new Function("a(x) = x");
			Function b = new Function("b(x) = x");
			Function c = new Function("c(x) = x");
			Function d = new Function("d(x) = x");
			int nfun0 = x.getFunctionsNumber();
			x.addFunctions(a, b, c, d);
			bool syn1 = x.checkSyntax();
			String msg1 = x.getErrorMessage();
			int nfun1 = x.getFunctionsNumber();
			Function n1 = x.getFunction(null);
			Function n2 = x.getFunction(-1);
			Function f = x.getFunction("f");
			int bpos = x.getFunctionIndex("b");
			Function b1 = x.getFunction(bpos);
			x.removeAllFunctions();
			int nfun2 = x.getFunctionsNumber();
			bool syn2 = x.checkSyntax();
			String msg2 = x.getErrorMessage();
			StringResources stringResources = StringModel.getStringResources();
			if (nfun0 == 0
					&& syn1
					&& msg1.Contains(stringResources.NO_ERRORS_DETECTED)
					&& nfun1 == 4
					&& n1 == null
					&& n2 == null
					&& f == null
					&& bpos == 1
					&& b1 == b
					&& nfun2 == 0
					&& !syn2
					&& msg2.Contains(stringResources.INVALID_TOKEN)
					&& msg2.Contains("'a'") && msg2.Contains("'b'") && msg2.Contains("'c'") && msg2.Contains("'d'")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0211() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - public Argument clone()";
			TestCommonTools.consolePrintTestApiStart(211, testDescr);
			Argument xx = new Argument("x = a(1)+b(2)+c(3)+d(4)");
			Function a = new Function("a(x) = x");
			Function b = new Function("b(x) = x");
			Function c = new Function("c(x) = x");
			Function d = new Function("d(x) = x");
			Argument xc = xx.clone();
			if (xx.getArgumentName().Equals(xc.getArgumentName())
					&& xx.getArgumentExpressionString().Equals(xc.getArgumentExpressionString())
					&& xx.getDescription().Equals(xc.getDescription())
					&& xx.getArgumentType() == xc.getArgumentType()
					&& xx.getArgumentBodyType() == xc.getArgumentBodyType()
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0212() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - public Function(String functionName, String functionExpressionString, PrimitiveElement... elements)";
			TestCommonTools.consolePrintTestApiStart(212, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			String nullStr = null;
			Argument[] nullElements = null;
			Constant c = new Constant("c = 1");
			Function f1 = new Function(nullStr, "2+3", nullElements);
			Function f2 = new Function("f", nullStr, nullElements);
			Function f3 = new Function("f", "2+3", nullElements);
			Function f4 = new Function("1f", "2+3", c);
			Function f5 = new Function("f1(", "2+3", c);
			Function f6 = new Function("  f   ", "  2+3 ", c);
			bool syn1 = f1.checkSyntax(); String msg1 = f1.getErrorMessage();
			bool syn2 = f2.checkSyntax(); String msg2 = f2.getErrorMessage();
			bool syn3 = f3.checkSyntax(); String msg3 = f3.getErrorMessage();
			String msg4 = f4.getErrorMessage(); bool syn4 = f4.checkSyntax();
			String msg5 = f5.getErrorMessage(); bool syn5 = f5.checkSyntax();
			String msg6 = f6.getErrorMessage(); bool syn6 = f6.checkSyntax();
			if (!syn1 && msg1.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn2 && msg2.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn3 && msg3.Contains(stringResources.PROVIDED_ELEMENTS_ARE_NULL)
					&& !syn4 && msg4.Contains(stringResources.INVALID_FUNCTION_NAME)
					&& msg4.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg4.Contains(stringResources.PATTERN_EXAMPLES)
					&& !syn5 && msg5.Contains(stringResources.INVALID_FUNCTION_NAME)
					&& msg5.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg5.Contains(stringResources.PATTERN_EXAMPLES)
					&& syn6 && msg6.Contains(stringResources.NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
					&& f6.getFunctionName().Equals("f")
					&& f6.getFunctionExpressionString().Equals("2+3")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0213() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - Function(String functionName, String  functionExpressionString, String... argumentsNames)";
			TestCommonTools.consolePrintTestApiStart(213, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			String nullStr = null;
			Argument[] nullElements = null;
			Function f1 = new Function(nullStr, "2+3", nullElements);
			Function f2 = new Function("f", nullStr, nullElements);
			Function f3 = new Function("f", "2+3", nullElements);
			Function f4 = new Function("1f", "2+3*x", "x");
			Function f5 = new Function("f1( ", "2+3*x", "x");
			Function f6 = new Function("  f   ", "  2+3*x  ", "x");
			bool syn1 = f1.checkSyntax(); String msg1 = f1.getErrorMessage();
			bool syn2 = f2.checkSyntax(); String msg2 = f2.getErrorMessage();
			bool syn3 = f3.checkSyntax(); String msg3 = f3.getErrorMessage();
			String msg4 = f4.getErrorMessage(); bool syn4 = f4.checkSyntax();
			String msg5 = f5.getErrorMessage(); bool syn5 = f5.checkSyntax();
			String msg6 = f6.getErrorMessage(); bool syn6 = f6.checkSyntax();
			if (!syn1 && msg1.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn2 && msg2.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn3 && msg3.Contains(stringResources.PROVIDED_ELEMENTS_ARE_NULL)
					&& !syn4 && msg4.Contains(stringResources.INVALID_FUNCTION_NAME)
					&& msg4.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg4.Contains(stringResources.PATTERN_EXAMPLES)
					&& !syn5 && msg5.Contains(stringResources.INVALID_FUNCTION_NAME)
					&& msg5.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg5.Contains(stringResources.PATTERN_EXAMPLES)
					&& syn6 && msg6.Contains(stringResources.NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
					&& f6.getFunctionName().Equals("f")
					&& f6.getFunctionExpressionString().Equals("2+3*x")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0214() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - public Function(String functionDefinitionString, PrimitiveElement... elements)";
			TestCommonTools.consolePrintTestApiStart(214, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			String nullStr = null;
			Argument[] nullElements = null;
			Constant c = new Constant("c = 1");
			Function f1 = new Function(nullStr, c);
			Function f2 = new Function("f(x) = 2", nullElements);
			Function f3 = new Function(nullStr, nullElements);
			Function f4 = new Function("f = 2+3*x", c);
			Function f5 = new Function(" 2+3*x", c);
			Function f6 = new Function("  f(x)   =   2+3*x   ", c);
			Function f7 = new Function("  f(...)   =   [npar]   ", c);
			bool syn1 = f1.checkSyntax(); String msg1 = f1.getErrorMessage();
			bool syn2 = f2.checkSyntax(); String msg2 = f2.getErrorMessage();
			bool syn3 = f3.checkSyntax(); String msg3 = f3.getErrorMessage();
			String msg4 = f4.getErrorMessage(); bool syn4 = f4.checkSyntax();
			String msg5 = f5.getErrorMessage(); bool syn5 = f5.checkSyntax();
			String msg6 = f6.getErrorMessage(); bool syn6 = f6.checkSyntax();
			String msg7 = f7.getErrorMessage(); bool syn7 = f7.checkSyntax();
			if (!syn1 && msg1.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn2 && msg2.Contains(stringResources.PROVIDED_ELEMENTS_ARE_NULL)
					&& !syn3 && msg3.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn4 && msg4.Contains(stringResources.INVALID_FUNCTION_DEFINITION)
					&& msg4.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg4.Contains(stringResources.PATTERN_EXAMPLES)
					&& !syn5 && msg5.Contains(stringResources.INVALID_FUNCTION_DEFINITION)
					&& msg5.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg5.Contains(stringResources.PATTERN_EXAMPLES)
					&& syn6 && msg6.Contains(stringResources.NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
					&& f6.getFunctionName().Equals("f")
					&& f6.getFunctionExpressionString().Equals("2+3*x")
					&& syn7 && msg7.Contains(stringResources.NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
					&& f7.getFunctionName().Equals("f")
					&& f7.getFunctionExpressionString().Equals("[npar]")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0215() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - public Function(String functionName, FunctionExtension functionExtension)";
			TestCommonTools.consolePrintTestApiStart(215, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			String nullStr = null;
			FunExt funExtNull = null;
			FunExt funExt = new FunExt();
			Function f1 = new Function(nullStr, funExt);
			Function f2 = new Function("f", funExtNull);
			Function f3 = new Function(nullStr, funExtNull);
			Function f4 = new Function("1f", funExt);
			Function f5 = new Function("f1(", funExt);
			Function f6 = new Function("f", funExt);
			bool syn1 = f1.checkSyntax(); String msg1 = f1.getErrorMessage();
			bool syn2 = f2.checkSyntax(); String msg2 = f2.getErrorMessage();
			bool syn3 = f3.checkSyntax(); String msg3 = f3.getErrorMessage();
			String msg4 = f4.getErrorMessage(); bool syn4 = f4.checkSyntax();
			String msg5 = f5.getErrorMessage(); bool syn5 = f5.checkSyntax();
			String msg6 = f6.getErrorMessage(); bool syn6 = f6.checkSyntax();
			if (!syn1 && msg1.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn2 && msg2.Contains(stringResources.PROVIDED_EXTENSION_IS_NULL)
					&& !syn3 && msg3.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn4 && msg4.Contains(stringResources.INVALID_FUNCTION_NAME)
					&& msg4.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg4.Contains(stringResources.PATTERN_EXAMPLES)
					&& !syn5 && msg5.Contains(stringResources.INVALID_FUNCTION_NAME)
					&& msg5.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg5.Contains(stringResources.PATTERN_EXAMPLES)
					&& syn6 && msg6.Contains(stringResources.NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
					&& f6.getFunctionName().Equals("f")
					&& f6.getFunctionBodyType() == Function.BODY_EXTENDED
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0216() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - public Function(String functionName, FunctionExtensionVariadic functionExtensionVariadic) + checkSyntax + getErrorMessage";
			TestCommonTools.consolePrintTestApiStart(216, testDescr);
			StringResources stringResources = StringModel.getStringResources();
			String nullStr = null;
			FunExtVar funExtNull = null;
			FunExtVar funExt = new FunExtVar();
			Function f1 = new Function(nullStr, funExt);
			Function f2 = new Function("f", funExtNull);
			Function f3 = new Function(nullStr, funExtNull);
			Function f4 = new Function("1f", funExt);
			Function f5 = new Function("f1(", funExt);
			Function f6 = new Function("f", funExt);
			bool syn1 = f1.checkSyntax(); String msg1 = f1.getErrorMessage();
			bool syn2 = f2.checkSyntax(); String msg2 = f2.getErrorMessage();
			bool syn3 = f3.checkSyntax(); String msg3 = f3.getErrorMessage();
			String msg4 = f4.getErrorMessage(); bool syn4 = f4.checkSyntax();
			String msg5 = f5.getErrorMessage(); bool syn5 = f5.checkSyntax();
			String msg6 = f6.getErrorMessage(); bool syn6 = f6.checkSyntax();
			if (!syn1 && msg1.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn2 && msg2.Contains(stringResources.PROVIDED_EXTENSION_IS_NULL)
					&& !syn3 && msg3.Contains(stringResources.PROVIDED_STRING_IS_NULL)
					&& !syn4 && msg4.Contains(stringResources.INVALID_FUNCTION_NAME)
					&& msg4.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg4.Contains(stringResources.PATTERN_EXAMPLES)
					&& !syn5 && msg5.Contains(stringResources.INVALID_FUNCTION_NAME)
					&& msg5.Contains(stringResources.PATTERN_DOES_NOT_MATCH)
					&& msg5.Contains(stringResources.PATTERN_EXAMPLES)
					&& syn6 && msg6.Contains(stringResources.NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION)
					&& f6.getFunctionName().Equals("f")
					&& f6.getFunctionBodyType() == Function.BODY_EXTENDED
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0217() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - setDescription /  setFunctionName / getDescription / getFunctionName / getFunctionExpressionString / getFunctionBodyType";
			TestCommonTools.consolePrintTestApiStart(217, testDescr);
			Function f = new Function("f(x,y) = 2*x+3*y");
			f.setDescription("This is a new description");
			f.setFunctionName("g");
			f.setFunctionName("1g");
			f.setFunctionName(null);
			f.setDescription(null);
			if (f.getDescription().Equals("This is a new description")
					&& f.getFunctionName().Equals("g")
					&& f.getFunctionExpressionString().Equals("2*x+3*y")
					&& f.getFunctionBodyType() == Function.BODY_RUNTIME
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0218() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - public double calculate(double... parameters) + getComputingTime";
			TestCommonTools.consolePrintTestApiStart(218, testDescr);
			Function fErr = new Function("f = 2+3");
			Function f = new Function("f(n) = sum(i, 1, n, i)");
			Function fVar = new Function("f(...) = sum(i, 1, par(1), i)");
			Function fExt = new Function("f", new LongComputingFunExt());
			Function fExtVar = new Function("f", new LongComputingFunExtVar());
			double range = 2000000;
			double result = 0;
			for (int i = 1; i <= range; i++)
				result += i;
			double[] nullParams = null;
			double[] zerLengthParams = new double[0];

			double dErr = fErr.calculate(range); double tErr = fErr.getComputingTime();
			double dNullParams = f.calculate(nullParams); double tNullParams = f.getComputingTime();
			double dZerLengthParams = f.calculate(zerLengthParams); double tZerLengthParams = f.getComputingTime();
			double df = f.calculate(range); double tf = f.getComputingTime();
			double dfVar = fVar.calculate(range); double tfVar = fVar.getComputingTime();
			double dfExt = fExt.calculate(range); double tfExt = fExt.getComputingTime();
			double dfExtVar = fExtVar.calculate(range); double tfExtVar = fExtVar.getComputingTime();

			if (Double.IsNaN(dErr) && tErr == 0
					&& Double.IsNaN(dNullParams) && tNullParams == 0
					&& Double.IsNaN(dZerLengthParams)  && tZerLengthParams == 0
					&& df == result && tf > 0
					&& dfVar == result && tfVar > 0
#if NETFRAMEWORK && NET481
					// A short compiled extension can finish within one clock tick.
					&& dfExt == result && tfExt >= 0
					&& dfExtVar == result && tfExtVar >= 0
#else
					&& dfExt == result && tfExt > 0
					&& dfExtVar == result && tfExtVar > 0
#endif
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0219() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - public calculate(Argument... arguments) + getComputingTime";
			TestCommonTools.consolePrintTestApiStart(219, testDescr);
			Function fErr = new Function("f = 2+3");
			Function f = new Function("f(n) = sum(i, 1, n, i)");
			Function fVar = new Function("f(...) = sum(i, 1, par(1), i)");
			Function fExt = new Function("f", new LongComputingFunExt());
			Function fExtVar = new Function("f", new LongComputingFunExtVar());
			Argument range = new Argument("range = 2000000");
			double result = 0;
			double drange = range.getArgumentValue();
			for (int i = 1; i <= drange; i++)
				result += i;
			Argument[] nullParams = null;
			Argument[] zerLengthParams = new Argument[0];

			double dErr = fErr.calculate(range); double tErr = fErr.getComputingTime();
			double dNullParams = f.calculate(nullParams); double tNullParams = f.getComputingTime();
			double dZerLengthParams = f.calculate(zerLengthParams); double tZerLengthParams = f.getComputingTime();
			double df = f.calculate(range); double tf = f.getComputingTime();
			double dfVar = fVar.calculate(range); double tfVar = fVar.getComputingTime();
			double dfExt = fExt.calculate(range); double tfExt = fExt.getComputingTime();
			double dfExtVar = fExtVar.calculate(range); double tfExtVar = fExtVar.getComputingTime();

			if (Double.IsNaN(dErr) && tErr == 0
					&& Double.IsNaN(dNullParams) && tNullParams == 0
					&& Double.IsNaN(dZerLengthParams)  && tZerLengthParams == 0
					&& df == result && tf > 0
					&& dfVar == result && tfVar > 0
#if NETFRAMEWORK && NET481
					// A short compiled extension can finish within one clock tick.
					&& dfExt == result && tfExt >= 0
					&& dfExtVar == result && tfExtVar >= 0
#else
					&& dfExt == result && tfExt > 0
					&& dfExtVar == result && tfExtVar > 0
#endif
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0220() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - calculate(CalcStepsRegister calcStepsRegister) + getComputingTime";
			TestCommonTools.consolePrintTestApiStart(220, testDescr);
			Argument range = new Argument("range = 2000000");
			Function fErr = new Function("f = 2+3");
			Function f = new Function("f(n) = sum(i, 1, n, i)");
			Expression e = new Expression("f(range)", range, f);
			Function fVar = new Function("f(...) = sum(i, 1, par(1), i)");
			Expression eVar = new Expression("f(range)", range, fVar);
			Function fExt = new Function("f", new LongComputingFunExt());
			Expression eExt = new Expression("f(range)", range, fExt);
			Function fExtVar = new Function("f", new LongComputingFunExtVar());
			Expression eExtVar = new Expression("f(range)", range, fExtVar);
			double result = 0;
			double drange =  range.getArgumentValue();
			for (int i = 1; i <= drange; i++)
				result += i;
			CalcStepsRegister calcStepsRegister = null;

			double dErr = fErr.calculate(calcStepsRegister); double tErr = fErr.getComputingTime();
			double df = e.calculate(calcStepsRegister); double tf = f.getComputingTime();
			double dfVar = eVar.calculate(calcStepsRegister); double tfVar = fVar.getComputingTime();
			double dfExt = eExt.calculate(calcStepsRegister); double tfExt = fExt.getComputingTime();
			double dfExtVar = eExtVar.calculate(calcStepsRegister); double tfExtVar = fExtVar.getComputingTime();

			if (Double.IsNaN(dErr) && tErr == 0
					&& df == result && tf > 0
					&& dfVar == result && tfVar > 0
#if NETFRAMEWORK && NET481
					// A short compiled extension can finish within one clock tick.
					&& dfExt == result && tfExt >= 0
					&& dfExtVar == result && tfExtVar >= 0
#else
					&& dfExt == result && tfExt > 0
					&& dfExtVar == result && tfExtVar > 0
#endif
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0221() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - setArgumentValue";
			TestCommonTools.consolePrintTestApiStart(221, testDescr);
			Function fErr = new Function("f = 2+3");
			Function f = new Function("f(n) = sum(i, 1, n, i)");
			Function fVar = new Function("f(...) = sum(i, 1, par(1), i)");
			Function fExt = new Function("f", new LongComputingFunExt());
			Function fExtVar = new Function("f", new LongComputingFunExtVar());
			double range = 2000000;
			double result = 0;
			for (int i = 1; i <= range; i++)
				result += i;

			fErr.setArgumentValue(0, 1);
			f.setArgumentValue(0, range);
			f.setArgumentValue(-1, -1);
			f.setArgumentValue(10, 10);
			fVar.setArgumentValue(0, range);
			fVar.setArgumentValue(-1, -1);
			fVar.setArgumentValue(10, 10);
			fExt.setArgumentValue(0, range);
			fExt.setArgumentValue(-1, -1);
			fExt.setArgumentValue(10, 10);
			fExtVar.setArgumentValue(0, range);
			fExtVar.setArgumentValue(-1, -1);
			fExtVar.setArgumentValue(10, 10);

			double df = f.calculate();
			double dfVar = fVar.calculate();
			double dfExt = fExt.calculate();
			double dfExtVar = fExtVar.calculate(range);

			if (df == result
					&& Double.IsNaN(dfVar)
					&& dfExt == result
					&& dfExtVar == result
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0222() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - setVerboseMode, setSilentMode, getVerboseMode";
			TestCommonTools.consolePrintTestApiStart(222, testDescr);
			Function a = new Function("a", "2+3", "x");
			a.setVerboseMode();
			bool v1 = a.getVerboseMode();
			a.setSilentMode();
			bool v2 = a.getVerboseMode();
			if (v1 & !v2)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0223() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - public void addDefinitions(PrimitiveElement... elements), public void addArguments(Argument... arguments)";
			TestCommonTools.consolePrintTestApiStart(206, testDescr);
			Function x = new Function("x(n) = a + b + f(n)");
			Argument a = new Argument("a = 2");
			Constant b = new Constant("b = 3");
			Function f = new Function("f(x) = x");
			Argument[] nullElements = null;
			double v1 = x.calculate(4);
			String msg1 = x.getErrorMessage() ;
			x.addDefinitions(nullElements);
			x.addDefinitions(a, b, f);
			double v2 = x.calculate(4);
			String msg2 = x.getErrorMessage();
			x.removeDefinitions(a, b, f);
			x.removeDefinitions(nullElements);
			double v3 = x.calculate(4);
			String msg3 = x.getErrorMessage();
			StringResources stringResources = StringModel.getStringResources();
			if (Double.IsNaN(v1)
					&& msg1.Contains(stringResources.INVALID_TOKEN)
					&& msg1.Contains(stringResources.ERRORS_HAVE_BEEN_FOUND)
					&& msg1.Contains("'a'") && msg1.Contains("'b'") && msg1.Contains("'f'") && !msg1.Contains("[f]")
					&& v2 == 9
					&& msg2.Contains(stringResources.NO_ERRORS_DETECTED)
					&& !msg2.Contains("'a'") && !msg2.Contains("'b'") && msg2.Contains("'f'") && msg2.Contains("[f]")
					&& Double.IsNaN(v3)
					&& msg3.Contains(stringResources.INVALID_TOKEN)
					&& msg3.Contains(stringResources.ERRORS_HAVE_BEEN_FOUND)
					&& msg3.Contains("'a'") && msg3.Contains("'b'") && msg3.Contains("'f'") && !msg3.Contains("[f]")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0224() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - add/remove Arguments, add/remove Constants, add/remove Functions - objects";
			TestCommonTools.consolePrintTestApiStart(224, testDescr);
			Function x = new Function("x(n) = a + b + f(n)");
			Argument a = new Argument("a = 2");
			Constant b = new Constant("b = 3");
			Function f = new Function("f(x) = x");
			Argument[] nullArg = null;
			Constant[] nullConst = null;
			Function[] nullFun = null;
			double v1 = x.calculate(4);
			String msg1 = x.getErrorMessage() ;
			x.addArguments(a);
			x.addArguments(nullArg);
			x.addConstants(b);
			x.addConstants(nullConst);
			x.addFunctions(f);
			x.addFunctions(nullFun);
			double v2 = x.calculate(4);
			String msg2 = x.getErrorMessage();
			x.removeArguments(a);
			x.removeArguments(nullArg);
			x.removeConstants(b);
			x.removeConstants(nullConst);
			x.removeFunctions(f);
			x.removeFunctions(nullFun);
			double v3 = x.calculate(4);
			String msg3 = x.getErrorMessage();
			StringResources stringResources = StringModel.getStringResources();
			if (Double.IsNaN(v1)
					&& msg1.Contains(stringResources.INVALID_TOKEN)
					&& msg1.Contains(stringResources.ERRORS_HAVE_BEEN_FOUND)
					&& msg1.Contains("'a'") && msg1.Contains("'b'") && msg1.Contains("'f'") && !msg1.Contains("[f]")
					&& v2 == 9
					&& msg2.Contains(stringResources.NO_ERRORS_DETECTED)
					&& !msg2.Contains("'a'") && !msg2.Contains("'b'") && msg2.Contains("'f'") && msg2.Contains("[f]")
					&& Double.IsNaN(v3)
					&& msg3.Contains(stringResources.INVALID_TOKEN)
					&& msg3.Contains(stringResources.ERRORS_HAVE_BEEN_FOUND)
					&& msg3.Contains("'a'") && msg3.Contains("'b'") && msg3.Contains("'f'") && !msg3.Contains("[f]")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0225() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - addConstants(List<Constant> constantsList) / getConstantIndex / getConstant / getConstantsNumber / removeAllConstants";
			TestCommonTools.consolePrintTestApiStart(225, testDescr);
			Function x = new Function("x(n) = a + b + c + d");
			Constant a = new Constant("a = 1");
			Constant b = new Constant("b = 2");
			Constant c = new Constant("c = 3");
			Constant d = new Constant("d = 4");
			List<Constant> constList = new List<Constant>();
			constList.Add(a);
			constList.Add(b);
			constList.Add(c);
			constList.Add(d);

			bool syn1 = x.checkSyntax();
			String msg1 = x.getErrorMessage();
			int nconst1 = x.getConstantsNumber();
			int apos0 = x.getConstantIndex(null);
			int apos1 = x.getConstantIndex("a");
			Constant afound1 = x.getConstant(apos1);
			Constant afound11 = x.getConstant(null);

			x.addConstants(constList);

			bool syn2 = x.checkSyntax();
			String msg2 = x.getErrorMessage();
			int nconst2 = x.getConstantsNumber();
			int apos2 = x.getConstantIndex("a");
			Constant afound2 = x.getConstant(apos2);
			Constant afound21 = x.getConstant("a");

			x.removeAllConstants();

			bool syn3 = x.checkSyntax();
			String msg3 = x.getErrorMessage();
			int nconst3 = x.getConstantsNumber();
			int apos3 = x.getConstantIndex("a");
			Constant afound3 = x.getConstant(apos3);
			Constant afound31 = x.getConstant("a");

			StringResources stringResources = StringModel.getStringResources();
			if (!syn1
					&& msg1.Contains(stringResources.INVALID_TOKEN)
					&& msg1.Contains("'a'") && msg1.Contains("'b'") && msg1.Contains("'c'") && msg1.Contains("'d'")
					&& nconst1 == 0 && apos0 == -1
					&& afound1 == null & afound11 == null
					&& syn2
					&& msg2.Contains(stringResources.NO_ERRORS_DETECTED)
					&& !msg2.Contains("'a'") && !msg2.Contains("'b'") && !msg2.Contains("'c'") && !msg2.Contains("'d'")
					&& nconst2 == 4 && apos2 == 0
					&& afound2 == afound21 && afound2.getConstantName().Equals("a")
					&& !syn3
					&& msg3.Contains(stringResources.INVALID_TOKEN)
					&& msg3.Contains("'a'") && msg3.Contains("'b'") && msg3.Contains("'c'") && msg3.Contains("'d'")
					&& nconst3 == 0 && apos3 == -1
					&& afound3 == null & afound31 == null
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0226() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - defineArguments(String... argumentsNames) / getArgumentIndex(String argumentName) / getArgument(String argumentName) / getArgument(int argumentIndex) / getArgumentsNumber() / removeAllArguments()";
			TestCommonTools.consolePrintTestApiStart(226, testDescr);
			Function x = new Function("x(n) = a+b+c+d+e+f");
			String[] nullStr = null;
			x.defineArguments(nullStr);
			bool syn1 = x.checkSyntax();
			String msg1 = x.getErrorMessage();
			int narg1 = x.getArgumentsNumber();
			int apos0 = x.getArgumentIndex(null);
			int apos1 = x.getArgumentIndex("a");
			Argument afound1 = x.getArgument(apos1);
			Argument afound11 = x.getArgument("a");
			x.defineArguments("c", "a", "b");
			bool syn2 = x.checkSyntax();
			String msg2 = x.getErrorMessage();
			int narg2 = x.getArgumentsNumber();
			int apos2 = x.getArgumentIndex("a");
			Argument afound2 = x.getArgument(apos2);
			Argument afound21 = x.getArgument("a");
			x.defineArguments(nullStr);
			x.defineArguments("d", "f");
			bool syn3 = x.checkSyntax();
			String msg3 = x.getErrorMessage();
			int narg3 = x.getArgumentsNumber();
			int apos3 = x.getArgumentIndex("a");
			Argument afound3 = x.getArgument(apos3);
			Argument afound31 = x.getArgument("a");
			x.removeAllArguments();
			x.defineArguments(nullStr);
			bool syn4 = x.checkSyntax();
			String msg4 = x.getErrorMessage();
			int narg4 = x.getArgumentsNumber();
			int apos4 = x.getArgumentIndex("a");
			Argument afound4 = x.getArgument(apos4);
			Argument afound41 = x.getArgument("a");
			StringResources stringResources = StringModel.getStringResources();
			if (!syn1
					&& msg1.Contains(stringResources.INVALID_TOKEN)
					&& msg1.Contains("'a'") && msg1.Contains("'b'") && msg1.Contains("'c'") && msg1.Contains("'d'") && msg1.Contains("'f'")
					&& narg1 == 1 && apos0 == -1 && apos1 == -1
					&& afound1 == null && afound11 == null
					&& !syn2
					&& msg2.Contains(stringResources.INVALID_TOKEN)
					&& msg2.Contains("'d'") && msg2.Contains("'f'")
					&& narg2 == 4 && apos2 == 2
					&& afound2 == afound21 && afound2.getArgumentName().Equals("a")
					&& syn3
					&& msg3.Contains(stringResources.NO_ERRORS_DETECTED)
					&& !msg3.Contains("'a'") && !msg3.Contains("'b'") && !msg3.Contains("'c'") && !msg3.Contains("'d'") && !msg3.Contains("'f'")
					&& narg3 == 6 && apos3 == 2
					&& afound3 == afound31 && afound3.getArgumentName().Equals("a")
					&& !syn4
					&& msg4.Contains(stringResources.INVALID_TOKEN)
					&& msg4.Contains("'a'") && msg4.Contains("'b'") && msg4.Contains("'c'") && msg4.Contains("'d'") && msg4.Contains("'f'")
					&& narg4 == 0 && apos4 == -1
					&& afound4 == null && afound41 == null
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0227() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - defineArguments(String... getFunctionIndex / getFunction / getFunctionsNumber / removeAllFunctions";
			TestCommonTools.consolePrintTestApiStart(227, testDescr);
			Function x = new Function("x(n) = a(1)+b(2)+c(3)+d(4)");
			Function a = new Function("a(x) = x");
			Function b = new Function("b(x) = x");
			Function c = new Function("c(x) = x");
			Function d = new Function("d(x) = x");
			int nfun0 = x.getFunctionsNumber();
			x.addFunctions(a, b, c, d);
			bool syn1 = x.checkSyntax();
			String msg1 = x.getErrorMessage();
			int nfun1 = x.getFunctionsNumber();
			Function n1 = x.getFunction(null);
			Function n2 = x.getFunction(-1);
			Function f = x.getFunction("f");
			int bpos = x.getFunctionIndex("b");
			Function b1 = x.getFunction(bpos);
			x.removeAllFunctions();
			int nfun2 = x.getFunctionsNumber();
			bool syn2 = x.checkSyntax();
			String msg2 = x.getErrorMessage();
			StringResources stringResources = StringModel.getStringResources();
			if (nfun0 == 0
					&& syn1
					&& msg1.Contains(stringResources.NO_ERRORS_DETECTED)
					&& nfun1 == 4
					&& n1 == null
					&& n2 == null
					&& f == null
					&& bpos == 2
					&& b1 == b
					&& nfun2 == 0
					&& !syn2
					&& msg2.Contains(stringResources.INVALID_TOKEN)
					&& msg2.Contains("'a'") && msg2.Contains("'b'") && msg2.Contains("'c'") && msg2.Contains("'d'")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0228() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - getRecursiveMode";
			TestCommonTools.consolePrintTestApiStart(228, testDescr);
			Function f1 = new Function("f1(n) = if(n > 1; n*f1(n-1); 1)");
			Function f2 = new Function("f2(n) = if(n > 1; n*sin(n-1); 1)");
			bool syn1 = f1.checkSyntax();
			bool syn2 = f2.checkSyntax();
			if (syn1 && syn2 && f1.getRecursiveMode() && !f2.getRecursiveMode())
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0229() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - getParametersNumber / setParametersNumber / getParameterName";
			TestCommonTools.consolePrintTestApiStart(229, testDescr);
			Function f1 = new Function("f1(x) = 2*x");
			Function f2 = new Function("f2(x,y) = x+y");
			Function f3 = new Function("f3(...) = [npar]");
			Function f4 = new Function("f4", new FunExt());
			Function f5 = new Function("f4", new FunExtVar());
			Function f6 = new Function("f6(x,y) = x+y");
			int n1 = f1.getParametersNumber();
			f1.calculate(1,2,3,4,5);
			int n11 = f1.getParametersNumber();
			int n2 = f2.getParametersNumber();
			f2.calculate(1,2,3,4,5);
			int n21 = f2.getParametersNumber();
			int n3 = f3.getParametersNumber();
			f3.calculate(1,2,3,4,5);
			int n31 = f3.getParametersNumber();
			int n4 = f4.getParametersNumber();
			f4.calculate(1,2,3,4,5);
			int n41 = f4.getParametersNumber();
			int n5 = f5.getParametersNumber();
			f5.calculate(1,2,3,4,5);
			int n51 = f5.getParametersNumber();

			int n6 = f6.getParametersNumber();
			f6.setParametersNumber(-1);
			int n61 = f6.getParametersNumber();
			f6.setParametersNumber(3);
			int n62 = f6.getParametersNumber();

			String x1 = f1.getParameterName(0);
			String x11 = f1.getParameterName(-1);
			String x12 = f1.getParameterName(10);

			String x2 = f2.getParameterName(0);
			String x21 = f2.getParameterName(1);
			String x22 = f2.getParameterName(10);

			String x3 = f3.getParameterName(0);
			String x31 = f3.getParameterName(-1);
			String x32 = f3.getParameterName(10);

			String x4 = f4.getParameterName(1);
			String x41 = f4.getParameterName(-1);
			String x42 = f4.getParameterName(10);

			String x5 = f5.getParameterName(1);
			String x51 = f5.getParameterName(-1);
			String x52 = f5.getParameterName(10);

			if (n1 == 1 && n11 == 1
					&& n2 == 2 && n21 == 2
					&& n3 == -1 && n31 == 5
					&& n4 == 2 && n41 == 2
					&& n5 == -1 && n51 == 5
					&& n6 == 2 && n61 == 2 && n62 == 3
					&& x1.Equals("x") && x11.Equals("") && x12.Equals("")
					&& x2.Equals("x") && x21.Equals("y") && x22.Equals("")
					&& x3.Equals("") && x31.Equals("") && x32.Equals("")
					&& x4.Equals("y") && x41.Equals("") && x42.Equals("")
					&& x5.Equals("") && x51.Equals("") && x52.Equals("")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0230() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "console print always true test - just for API use & test coverage";
			TestCommonTools.consolePrintTestApiStart(230, testDescr);
			mXparser.consolePrintln("test");
			mXparser.consolePrintln();
			mXparser.consolePrint("test");
			mXparser.consolePrintHelp();
			mXparser.consolePrintLicense();
			mXparser.consolePrintSettings();
			mXparser.consolePrintSettings("aaa");
			String[] strArray = new String[2]; strArray[0] = "a"; strArray[1] = "b";
			String[] nullStrArray = null;
			mXparser.consolePrintln(strArray);
			mXparser.consolePrintln(nullStrArray);
			mXparser.consolePrintHelp("sin");
			Argument x = new Argument("x = 2");
			Constant c = new Constant("c  = 3");
			Function f = new Function("f(x,y,z)=x*y*z");
			RecursiveArgument r = new RecursiveArgument("r(n) = n*r(n-1)");
			r.addBaseCase(1,1);
			Expression e = new Expression("2+2 + x + c + f(1,2,3) + r(5)", x, c, f, r);
			mXparser.consolePrintTokens(e.getCopyOfInitialTokens());
			mXparser.consolePrintln(e.getCopyOfInitialTokens());
			e.consolePrintCopyOfInitialTokens();
			StringModel.getStringResources().print();
			StringModel.getStringResources().printInitSrc();
			StringModel.print();
			StringModel.printDescriptions();
			License.consolePrintLicense();
			mXparser.resetConsoleOutput();
			mXparser.setConsolePrefix("aaa");
			mXparser.setDefaultConsolePrefix();
			mXparser.setConsoleOutputPrefix("aaa");
			mXparser.setDefaultConsoleOutputPrefix();
			CalcStepsRegister calcStepsRegister = new CalcStepsRegister();
			e.setVerboseMode();
			e.calculate(calcStepsRegister);
			e.setSilentMode();
			calcStepsRegister.consolePrint();
			testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0231() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - consolePrintln / consolePrintln / resetConsoleOutput / getConsoleOutput / setConsoleOutputPrefix";
			TestCommonTools.consolePrintTestApiStart(231, testDescr);
			mXparser.resetConsoleOutput();
			String cleanA = mXparser.getConsoleOutput();
			mXparser.setConsoleOutputPrefix("TEST A: ");
			mXparser.consolePrintln("A1");
			mXparser.consolePrintln("A2");
			String testA = mXparser.getConsoleOutput();
			mXparser.setConsoleOutputPrefix("TEST B: ");
			mXparser.consolePrint("B1");
			mXparser.consolePrintln("B2");
			String testB = mXparser.getConsoleOutput();
			mXparser.resetConsoleOutput();
			String cleanB = mXparser.getConsoleOutput();
			mXparser.setDefaultConsoleOutputPrefix();
			mXparser.consolePrintln("C1");
			mXparser.consolePrintln("C2");
			String testC = mXparser.getConsoleOutput();
			mXparser.resetConsoleOutput();
			String cleanC = mXparser.getConsoleOutput();

			String newLine = Environment.NewLine;

			String resultA =
					"TEST A: A1" + newLine +
					"TEST A: A2" + newLine +
					"TEST A: "
					;

			String resultB =
					"TEST A: A1" + newLine +
					"TEST A: A2" + newLine +
					"TEST A: B1B2" + newLine +
					"TEST B: "
					;

			String defaultPrefix = "[mXparser-v." + mXparser.VERSION + "] ";
			String resultC =
					defaultPrefix + "C1" + newLine +
					defaultPrefix + "C2" + newLine +
					defaultPrefix
					;

			if (testA.Equals(resultA) && cleanA.Length == 0
					&& testB.Equals(resultB) && cleanB.Length == 0
					&& testC.Equals(resultC) && cleanC.Length == 0
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
		   Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0232() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getLicense";
			TestCommonTools.consolePrintTestApiStart(232, testDescr);
			String license1 = License.geTermsOfAgreement();
			String license2 = License.MATHPARSERORG_MXPARSER_DUAL_LICENSE_AGREEMENT;
			String license3 = mXparser.LICENSE;
			String license4 = mXparser.getLicense();

            if (license1.Equals(license2) && license3.Contains(license1) && license4.Contains(license1))
                testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
		   Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0233() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - mXparser.cancelCurrentCalculation / wait / resetCancelCurrentCalculationFlag";
			TestCommonTools.consolePrintTestApiStart(233, testDescr);
			mXparser.resetCancelCurrentCalculationFlag();
			bool isCancelled0 = mXparser.isCurrentCalculationCancelled();

			LongTest runner = new LongTest();
			Thread thread = new Thread(runner.run);
			bool isAlive0 = thread.IsAlive;
			thread.Start();
			mXparser.wait(300);

			bool isCancelled1 = mXparser.isCurrentCalculationCancelled();
			bool isAlive1 = thread.IsAlive;
			double v1 = runner.v;
			mXparser.wait(1000);

			bool isCancelled2 = mXparser.isCurrentCalculationCancelled();
			bool isAlive2 = thread.IsAlive;
			double v2 = runner.v;
			mXparser.wait(1000);

			double v3 = runner.v;
			bool isCancelled3 = mXparser.isCurrentCalculationCancelled();
			bool isAlive3 = thread.IsAlive;
			mXparser.cancelCurrentCalculation();

			mXparser.wait(1000);
			bool isCancelled4 = mXparser.isCurrentCalculationCancelled();
			bool isAlive4 = thread.IsAlive;
			double v4 = runner.v;

			mXparser.resetCancelCurrentCalculationFlag();
			bool isCancelled5 = mXparser.isCurrentCalculationCancelled();
			bool isAlive5 = thread.IsAlive;

			if (!isCancelled0 && !isAlive0
					&& !isCancelled1 && v1 == 0 && isAlive1
					&& !isCancelled2 && v2 == 0 && isAlive2
					&& !isCancelled3 && v3 == 0 && isAlive3
					&& isCancelled4  && Double.IsNaN(v4) && !isAlive4
					&& !isCancelled5 && !isAlive5
			)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
		   Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0234() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Constant API - public Constant(String constantName, double constantValue)";
			TestCommonTools.consolePrintTestApiStart(234, testDescr);
			mXparser.resetCancelCurrentCalculationFlag();
			String nullStr = null;
			Constant c1 = new Constant(nullStr, 1);
			Constant c2 = new Constant("1a", 1);
			Constant c3 = new Constant("2+3", 1);
			Constant c4 = new Constant("f(1)", 1);
			Constant c5 = new Constant("a", 1);
			Constant c6 = new Constant("a1", 2);
			Constant c7 = new Constant(" [a1]   ", 3);

			String msg1 = c1.getErrorMessage();
			String msg2 = c2.getErrorMessage();
			String msg3 = c3.getErrorMessage();
			String msg4 = c4.getErrorMessage();
			String msg5 = c5.getErrorMessage();
			String msg6 = c6.getErrorMessage();
			String msg7 = c7.getErrorMessage();

			bool syn1 = c1.getSyntaxStatus();
			bool syn2 = c2.getSyntaxStatus();
			bool syn3 = c3.getSyntaxStatus();
			bool syn4 = c4.getSyntaxStatus();
			bool syn5 = c5.getSyntaxStatus();
			bool syn6 = c6.getSyntaxStatus();
			bool syn7 = c7.getSyntaxStatus();

			String n1 = c1.getConstantName();
			String n2 = c2.getConstantName();
			String n3 = c3.getConstantName();
			String n4 = c4.getConstantName();
			String n5 = c5.getConstantName();
			String n6 = c6.getConstantName();
			String n7 = c7.getConstantName();

			double v1 = c1.getConstantValue();
			double v2 = c2.getConstantValue();
			double v3 = c3.getConstantValue();
			double v4 = c4.getConstantValue();
			double v5 = c5.getConstantValue();
			double v6 = c6.getConstantValue();
			double v7 = c7.getConstantValue();

			StringResources stringResources = StringModel.getStringResources();

			if (!syn1 && msg1.Contains(stringResources.PROVIDED_STRING_IS_NULL) && Double.IsNaN(v1) && n1.Equals("")
					&& !syn2 && msg2.Contains(stringResources.INVALID_CONSTANT_NAME) && Double.IsNaN(v2) && n2.Equals("")
					&& !syn3 && msg3.Contains(stringResources.INVALID_CONSTANT_NAME) && Double.IsNaN(v3) && n3.Equals("")
					&& !syn4 && msg4.Contains(stringResources.INVALID_CONSTANT_NAME) && Double.IsNaN(v4) && n4.Equals("")
					&& syn5 && msg5.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v5 == 1 && n5.Equals("a")
					&& syn6 && msg6.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v6 == 2 && n6.Equals("a1")
					&& syn7 && msg7.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v7 == 3 && n7.Equals("[a1]")
			)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0235() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Constant API - public Constant(String constantName, double constantValue, String description)";
			TestCommonTools.consolePrintTestApiStart(235, testDescr);
			mXparser.resetCancelCurrentCalculationFlag();
			String nullStr = null;
			String description = "test description";
			Constant c1 = new Constant(nullStr, 1, description);
			Constant c2 = new Constant("a", 1, nullStr);
			Constant c3 = new Constant("2+3", 1, description);
			Constant c4 = new Constant("f(1)", 1, description);
			Constant c5 = new Constant("a", 1, description);
			Constant c6 = new Constant("a1", 2, description);
			Constant c7 = new Constant(" [a1]   ", 3, description);

			String msg1 = c1.getErrorMessage();
			String msg2 = c2.getErrorMessage();
			String msg3 = c3.getErrorMessage();
			String msg4 = c4.getErrorMessage();
			String msg5 = c5.getErrorMessage();
			String msg6 = c6.getErrorMessage();
			String msg7 = c7.getErrorMessage();

			bool syn1 = c1.getSyntaxStatus();
			bool syn2 = c2.getSyntaxStatus();
			bool syn3 = c3.getSyntaxStatus();
			bool syn4 = c4.getSyntaxStatus();
			bool syn5 = c5.getSyntaxStatus();
			bool syn6 = c6.getSyntaxStatus();
			bool syn7 = c7.getSyntaxStatus();

			String n1 = c1.getConstantName();
			String n2 = c2.getConstantName();
			String n3 = c3.getConstantName();
			String n4 = c4.getConstantName();
			String n5 = c5.getConstantName();
			String n6 = c6.getConstantName();
			String n7 = c7.getConstantName();

			String d1 = c1.getDescription();
			String d2 = c2.getDescription();
			String d3 = c3.getDescription();
			String d4 = c4.getDescription();
			String d5 = c5.getDescription();
			String d6 = c6.getDescription();
			String d7 = c7.getDescription();

			double v1 = c1.getConstantValue();
			double v2 = c2.getConstantValue();
			double v3 = c3.getConstantValue();
			double v4 = c4.getConstantValue();
			double v5 = c5.getConstantValue();
			double v6 = c6.getConstantValue();
			double v7 = c7.getConstantValue();

			StringResources stringResources = StringModel.getStringResources();

			if (!syn1 && msg1.Contains(stringResources.PROVIDED_STRING_IS_NULL) && Double.IsNaN(v1) && n1.Equals("") && d1.Equals("")
					&& !syn2 && msg2.Contains(stringResources.PROVIDED_STRING_IS_NULL) && Double.IsNaN(v2) && n2.Equals("") && d2.Equals("")
					&& !syn3 && msg3.Contains(stringResources.INVALID_CONSTANT_NAME) && Double.IsNaN(v3) && n3.Equals("") && d3.Equals("")
					&& !syn4 && msg4.Contains(stringResources.INVALID_CONSTANT_NAME) && Double.IsNaN(v4) && n4.Equals("") && d4.Equals("")
					&& syn5 && msg5.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v5 == 1 && n5.Equals("a") && d5.Equals(description)
					&& syn6 && msg6.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v6 == 2 && n6.Equals("a1") && d6.Equals(description)
					&& syn7 && msg7.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v7 == 3 && n7.Equals("[a1]") && d7.Equals(description)
			)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0236() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Constant API - public Constant(String constantDefinitionString, PrimitiveElement...elements)";
			TestCommonTools.consolePrintTestApiStart(236, testDescr);
			mXparser.resetCancelCurrentCalculationFlag();
			String nullStr = null;
			Argument[] nullParams = null;
			Constant x = new Constant("x", 4);
			Constant c1 = new Constant(nullStr, x);
			Constant c2 = new Constant("a", nullParams);
			Constant c3 = new Constant("2+3", x);
			Constant c4 = new Constant("f(1)", x);
			Constant c5 = new Constant("a = 2*x", x);
			Constant c6 = new Constant("a1 = 3*x", x);
			Constant c7 = new Constant(" [a1]   =   4*x  ", x);

			String msg1 = c1.getErrorMessage();
			String msg2 = c2.getErrorMessage();
			String msg3 = c3.getErrorMessage();
			String msg4 = c4.getErrorMessage();
			String msg5 = c5.getErrorMessage();
			String msg6 = c6.getErrorMessage();
			String msg7 = c7.getErrorMessage();

			bool syn1 = c1.getSyntaxStatus();
			bool syn2 = c2.getSyntaxStatus();
			bool syn3 = c3.getSyntaxStatus();
			bool syn4 = c4.getSyntaxStatus();
			bool syn5 = c5.getSyntaxStatus();
			bool syn6 = c6.getSyntaxStatus();
			bool syn7 = c7.getSyntaxStatus();

			String n1 = c1.getConstantName();
			String n2 = c2.getConstantName();
			String n3 = c3.getConstantName();
			String n4 = c4.getConstantName();
			String n5 = c5.getConstantName();
			String n6 = c6.getConstantName();
			String n7 = c7.getConstantName();

			double v1 = c1.getConstantValue();
			double v2 = c2.getConstantValue();
			double v3 = c3.getConstantValue();
			double v4 = c4.getConstantValue();
			double v5 = c5.getConstantValue();
			double v6 = c6.getConstantValue();
			double v7 = c7.getConstantValue();

			StringResources stringResources = StringModel.getStringResources();

			if (!syn1 && msg1.Contains(stringResources.PROVIDED_STRING_IS_NULL) && Double.IsNaN(v1) && n1.Equals("")
					&& !syn2 && msg2.Contains(stringResources.PROVIDED_ELEMENTS_ARE_NULL) && Double.IsNaN(v2) && n2.Equals("")
					&& !syn3 && msg3.Contains(stringResources.INVALID_CONSTANT_DEFINITION) && Double.IsNaN(v3) && n3.Equals("")
					&& !syn4 && msg4.Contains(stringResources.INVALID_CONSTANT_DEFINITION) && Double.IsNaN(v4) && n4.Equals("")
					&& syn5 && msg5.Contains(stringResources.NO_ERRORS_DETECTED) && v5 == 8 && n5.Equals("a")
					&& syn6 && msg6.Contains(stringResources.NO_ERRORS_DETECTED) && v6 == 12 && n6.Equals("a1")
					&& syn7 && msg7.Contains(stringResources.NO_ERRORS_DETECTED) && v7 == 16 && n7.Equals("[a1]")
			)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0237() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Constant API - setConstantName / setConstantValue / setDescription";
			TestCommonTools.consolePrintTestApiStart(237, testDescr);
			mXparser.resetCancelCurrentCalculationFlag();
			String nullStr = null;
			Constant x = new Constant("x", 4);
			Constant c1 = new Constant(nullStr, x);
			Constant c2 = new Constant("1a", 1);
			Constant c3 = new Constant("2+3", x);
			Constant c4 = new Constant("f(1)", x);
			Constant c5 = new Constant("a = 2*x", x);
			Constant c6 = new Constant("a1 = 3*x", x);
			Constant c7 = new Constant(" [a1]   =   4*x  ", x);

			c1.setConstantName("[c1]");
			c2.setConstantName("c2");
			c3.setConstantName("c3");
			c4.setConstantName("c4");
			c5.setConstantName(nullStr);
			c6.setConstantName("a1");
			c7.setConstantName("1a");

			c1.setConstantValue(1);
			c2.setConstantValue(2);
			c3.setConstantValue(3);
			c4.setConstantValue(4);
			c5.setConstantValue(5);
			c6.setConstantValue(6);
			c7.setConstantValue(7);

			String msg1 = c1.getErrorMessage();
			String msg2 = c2.getErrorMessage();
			String msg3 = c3.getErrorMessage();
			String msg4 = c4.getErrorMessage();
			String msg5 = c5.getErrorMessage();
			String msg6 = c6.getErrorMessage();
			String msg7 = c7.getErrorMessage();

			bool syn1 = c1.getSyntaxStatus();
			bool syn2 = c2.getSyntaxStatus();
			bool syn3 = c3.getSyntaxStatus();
			bool syn4 = c4.getSyntaxStatus();
			bool syn5 = c5.getSyntaxStatus();
			bool syn6 = c6.getSyntaxStatus();
			bool syn7 = c7.getSyntaxStatus();

			String n1 = c1.getConstantName();
			String n2 = c2.getConstantName();
			String n3 = c3.getConstantName();
			String n4 = c4.getConstantName();
			String n5 = c5.getConstantName();
			String n6 = c6.getConstantName();
			String n7 = c7.getConstantName();

			double v1 = c1.getConstantValue();
			double v2 = c2.getConstantValue();
			double v3 = c3.getConstantValue();
			double v4 = c4.getConstantValue();
			double v5 = c5.getConstantValue();
			double v6 = c6.getConstantValue();
			double v7 = c7.getConstantValue();

			StringResources stringResources = StringModel.getStringResources();

			if (syn1 && msg1.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v1 == 1 && n1.Equals("[c1]")
					&& syn2 && msg2.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v2 == 2 && n2.Equals("c2")
					&& syn3 && msg3.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v3 == 3 && n3.Equals("c3")
					&& syn4 && msg4.Contains(stringResources.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION) && v4 == 4 && n4.Equals("c4")
					&& syn5 && msg5.Contains(stringResources.NO_ERRORS_DETECTED) && v5 == 5 && n5.Equals("a")
					&& syn6 && msg6.Contains(stringResources.NO_ERRORS_DETECTED) && v6 == 6 && n6.Equals("a1")
					&& syn7 && msg7.Contains(stringResources.NO_ERRORS_DETECTED) && v7 == 7 && n7.Equals("[a1]")
			)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
        [TestMethod]
        public void testApi0238() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "License API";
			TestCommonTools.consolePrintTestApiStart(238, testDescr);

			License.iConfirmNonCommercialUse("INFIMA1");
            bool useType1 = License.checkIfUseTypeConfirmed();
			String msg1 = License.getUseTypeConfirmationMessage();
			String err1 = License.getErrorMessage();

			License.iConfirmCommercialUse("INFIMA2");
            bool useType2 = License.checkIfUseTypeConfirmed();
			String msg2 = License.getUseTypeConfirmationMessage();
			String err2 = License.getErrorMessage();

			License.iConfirmNonCommercialUse("INFIMA3");
            bool useType3 = License.checkIfUseTypeConfirmed();
			String msg3 = License.getUseTypeConfirmationMessage();
			String err3 = License.getErrorMessage();

			License.iConfirmCommercialUse("INFI");
            bool useType4 = License.checkIfUseTypeConfirmed();
			String msg4 = License.getUseTypeConfirmationMessage();
			String err4 = License.getErrorMessage();

			StringResources stringResources = StringModel.getStringResources();
			String warning = "WARNING";
			String nonCommercial = "confirmed the non-commercial";

			if (useType1 && useType2 && useType3 && useType4
					&& msg1.Contains("INFIMA1") && msg2.Contains("INFIMA1") && msg3.Contains("INFIMA1") && msg4.Contains("INFIMA1")
					&& err1.Length == 0 && err2.Contains(warning) && err3.Contains(warning) && err4.Contains(warning)
					&& msg1.Contains(nonCommercial) && msg2.Contains(nonCommercial) && msg3.Contains(nonCommercial) && msg4.Contains(nonCommercial)
			)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
        [TestMethod]
        public void testApi0239() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringModel / StringResources API";
			TestCommonTools.consolePrintTestApiStart(239, testDescr);
			TestStringResources testStringResources = new TestStringResources();
			TestStringResources nullStringResources = null;
			StringResources stringResources1 = StringModel.getStringResources();
			StringModel.setStringResources(nullStringResources);
			StringResources stringResources2 = StringModel.getStringResources();
			StringModel.setStringResources(testStringResources);
			StringResources stringResources3 = StringModel.getStringResources();
			mXparser.resetConsoleOutput();
			mXparser.consolePrintHelp();
			String help1 = mXparser.getConsoleOutput();
			StringModel.setDefaultStringResources();
			StringResources stringResources4 = StringModel.getStringResources();
			mXparser.resetConsoleOutput();
			mXparser.consolePrintHelp();
			String help2 = mXparser.getConsoleOutput();

			if (stringResources1 == stringResources2
					&& stringResources3 == testStringResources
					&& stringResources4 != testStringResources
					&& !help1.Equals(help2)

					&& help1.Contains(testStringResources.ALL_HELP_CONTENT)
					&& !help2.Contains(testStringResources.ALL_HELP_CONTENT)
					&& !help1.Contains(stringResources4.ALL_HELP_CONTENT)
					&& help2.Contains(stringResources4.ALL_HELP_CONTENT)

					&& help1.Contains(testStringResources.KEYWORD)
					&& !help2.Contains(testStringResources.KEYWORD)
					&& !help1.Contains(stringResources4.KEYWORD)
					&& help2.Contains(stringResources4.KEYWORD)

					&& help1.Contains(testStringResources.SYNTAX)
					&& !help2.Contains(testStringResources.SYNTAX)
					&& !help1.Contains(stringResources4.SYNTAX)
					&& help2.Contains(stringResources4.SYNTAX)

					&& help1.Contains(testStringResources.NUMBER_LITERAL)
					&& !help2.Contains(testStringResources.NUMBER_LITERAL)
					&& !help1.Contains(stringResources4.NUMBER_LITERAL)
					&& help2.Contains(stringResources4.NUMBER_LITERAL)

					&& help1.Contains(testStringResources.DESCRIPTION)
					&& !help2.Contains(testStringResources.DESCRIPTION)
					&& !help1.Contains(stringResources4.DESCRIPTION)
					&& help2.Contains(stringResources4.DESCRIPTION)

					&& !testStringResources.USER_LANGUAGE.Equals(stringResources4.USER_LANGUAGE)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
        [TestMethod]
        public void testApi0240() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "SerializationUtils API enable / disable / isEnabled / status / message";
			TestCommonTools.consolePrintTestApiStart(240, testDescr);
			SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
			bool statusEnabled = SerializationUtils.checkLastOperationWasSuccessful();
			bool isEnabled = SerializationUtils.isBinarySerializationEnabled();
			String msgEnabled = SerializationUtils.getLastOperationMessage();
			SerializationUtils.disableBinarySerialization();
			bool isDisabled = !SerializationUtils.isBinarySerializationEnabled();
			bool statusDisabled = SerializationUtils.checkLastOperationWasSuccessful();
			String msgDisabled = SerializationUtils.getLastOperationMessage();
			StringResources stringResources = StringModel.getStringResources();
			if (isEnabled && isDisabled
					&& statusEnabled && statusDisabled
					&& msgEnabled.Contains(stringResources.BINARY_SERIALIZATION_ENABLED)
					&& msgDisabled.Contains(stringResources.BINARY_SERIALIZATION_DISABLED)
			) testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0241() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "SerializationUtils API - serializeToFile / nullFilePath + zerLengthPath + nullObject + wrongFilePath";
			TestCommonTools.consolePrintTestApiStart(241, testDescr);
			SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();

			String nullFilePath = null;
			String zerLengthPath = "";
			Argument nullObject = null;
			Argument x = new Argument("x");
			String wrongFilePath = "X:/XYZ";
			String tmpPath = Path.GetTempPath();

			bool nullFilePathExecuted = SerializationUtils.serializeToFile(x, nullFilePath);
			String nullFilePathMsg = SerializationUtils.getLastOperationMessage();
			bool nullFilePathStatus = SerializationUtils.checkLastOperationWasSuccessful();

			bool zerLengthPathExecuted = SerializationUtils.serializeToFile(x, zerLengthPath);
			String zerLengthPathPathMsg = SerializationUtils.getLastOperationMessage();
			bool zerLengthPathStatus = SerializationUtils.checkLastOperationWasSuccessful();

			bool nullObjectExecuted = SerializationUtils.serializeToFile(nullObject, tmpPath);
			String nullObjectPathMsg = SerializationUtils.getLastOperationMessage();
			bool nullObjectStatus = SerializationUtils.checkLastOperationWasSuccessful();

			bool wrongFilePathExecuted = SerializationUtils.serializeToFile(x, wrongFilePath);
			String wrongFilePathPathMsg = SerializationUtils.getLastOperationMessage();
			bool wrongFilePathStatus = SerializationUtils.checkLastOperationWasSuccessful();

			SerializationUtils.disableBinarySerialization();

			StringResources stringResources = StringModel.getStringResources();

			if (!nullFilePathExecuted
					&& !nullFilePathStatus
					&& nullFilePathMsg.Contains(stringResources.NULL_FILE_PATH_PROVIDED)

					&& !zerLengthPathExecuted
					&& !zerLengthPathStatus
					&& zerLengthPathPathMsg.Contains(stringResources.FILE_PATH_ZERO_LENGTH_PROVIDED)

					&& !nullObjectExecuted
					&& !nullObjectStatus
					&& nullObjectPathMsg.Contains(stringResources.NULL_OBJECT_PROVIDED)

					&& !wrongFilePathExecuted
					&& !wrongFilePathStatus
					&& wrongFilePathPathMsg.Contains(stringResources.EXCEPTION)

			) testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0242() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "SerializationUtils API - serializeToBytes / nullObject";
			TestCommonTools.consolePrintTestApiStart(242, testDescr);
			SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();

			Argument nullObject = null;

			byte[] nullObjectExecuted = SerializationUtils.serializeToBytes(nullObject);
			String nullObjectPathMsg = SerializationUtils.getLastOperationMessage();
			bool nullObjectStatus = SerializationUtils.checkLastOperationWasSuccessful();

			SerializationUtils.disableBinarySerialization();

			StringResources stringResources = StringModel.getStringResources();

			if (nullObjectExecuted == null
					&& !nullObjectStatus
					&& nullObjectPathMsg.Contains(stringResources.NULL_OBJECT_PROVIDED)
			) testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0243() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "SerializationUtils API - deserializeFromBytes / deserializeFromString + nullData";
			TestCommonTools.consolePrintTestApiStart(243, testDescr);
			SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();

			byte[] nullData = null;
			String nullStr = null;

			Argument nullDataX = SerializationUtils.deserializeFromBytes<Argument>(nullData);
			String nullDataMsg = SerializationUtils.getLastOperationMessage();
			bool nullDataStatus = SerializationUtils.checkLastOperationWasSuccessful();

			Argument nullStrX = SerializationUtils.deserializeFromString<Argument>(nullStr);
			String nullStrMsg = SerializationUtils.getLastOperationMessage();
			bool nullStrStatus = SerializationUtils.checkLastOperationWasSuccessful();


			SerializationUtils.disableBinarySerialization();

			StringResources stringResources = StringModel.getStringResources();

			if (nullDataX == null
					&& !nullDataStatus
					&& nullDataMsg.Contains(stringResources.NULL_DATA_PROVIDED)

					&& nullStrX == null
					&& !nullStrStatus
					&& nullStrMsg.Contains(stringResources.NULL_DATA_PROVIDED)
			) testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0244() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "SerializationUtils API - deserializeFromFile / nullFilePath + zerLengthPath + nullObject + wrongFilePath";
			TestCommonTools.consolePrintTestApiStart(244, testDescr);
			SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();

			String nullFilePath = null;
			String zerLengthPath = "";
			String wrongFilePath = "X:\\XYZ";
			String tmpPath = Path.GetTempPath();

			Argument nullFilePathExecuted = SerializationUtils.deserializeFromFile<Argument>(nullFilePath);
			String nullFilePathMsg = SerializationUtils.getLastOperationMessage();
			bool nullFilePathStatus = SerializationUtils.checkLastOperationWasSuccessful();

			Argument zerLengthPathExecuted = SerializationUtils.deserializeFromFile<Argument>(zerLengthPath);
			String zerLengthPathPathMsg = SerializationUtils.getLastOperationMessage();
			bool zerLengthPathStatus = SerializationUtils.checkLastOperationWasSuccessful();

			Argument notAFileExecuted = SerializationUtils.deserializeFromFile<Argument>(tmpPath);
			String notAFilePathMsg = SerializationUtils.getLastOperationMessage();
			bool notAFileStatus = SerializationUtils.checkLastOperationWasSuccessful();

			Argument wrongFilePathExecuted = SerializationUtils.deserializeFromFile<Argument>(wrongFilePath);
			String wrongFilePathPathMsg = SerializationUtils.getLastOperationMessage();
			bool wrongFilePathStatus = SerializationUtils.checkLastOperationWasSuccessful();


			SerializationUtils.disableBinarySerialization();

			StringResources stringResources = StringModel.getStringResources();

			if (nullFilePathExecuted == null
					&& !nullFilePathStatus
					&& nullFilePathMsg.Contains(stringResources.NULL_FILE_PATH_PROVIDED)

					&& zerLengthPathExecuted == null
					&& !zerLengthPathStatus
					&& zerLengthPathPathMsg.Contains(stringResources.FILE_PATH_ZERO_LENGTH_PROVIDED)

					&& notAFileExecuted == null
					&& !notAFileStatus
					&& notAFilePathMsg.Contains(stringResources.FILE_PATH_IS_NOT_A_FILE)

					&& wrongFilePathExecuted == null
					&& !wrongFilePathStatus
					&& wrongFilePathPathMsg.Contains(stringResources.FILE_PATH_NOT_EXISTS)

			) testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0245() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(245, testDescr);
			testResult = testCanonicalString("2 x", "2*x");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0246() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(246, testDescr);
			testResult = testCanonicalString("x 2 ", "x*2");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0247() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(247, testDescr);
			testResult = testCanonicalString("2 x sin(x) ", "2*x*sin(x)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0248() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(248, testDescr);
			testResult = testCanonicalString("  (  2+3)  n x sin(  x )   ", "(2+3)*n*x*sin(x)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0249() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Implied Multiplication & canonical expression string test";
			TestCommonTools.consolePrintTestApiStart(249, testDescr);
			testResult = testCanonicalString("-  (-2+3)  -n -x sin(  -  x   )   ", "-(-2+3)-n-x*sin(-x)");
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0250() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsCsv()";
			TestCommonTools.consolePrintTestApiStart(250, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = mXparser.getHelpAsCsv();
			int linesNumber = StringUtils.countLines(help);
			String quote = "\"";
			String dlm = ";";
			String quoteDlm = quote + dlm + quote;
			int dlmOccurrences = StringUtils.countOccurrences(help, quoteDlm);
			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 1
					&& elementsNumber > 500
					&& dlmOccurrences == linesNumber * 4
					&& help.Contains(quote + stringResources.KEYWORD + quote)
					&& help.Contains(quote + stringResources.TYPE + quote)
					&& help.Contains(quote + stringResources.SYNTAX + quote)
					&& help.Contains(quote + stringResources.SINCE + quote)
					&& help.Contains(quote + stringResources.DESCRIPTION + quote)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0251() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsCsv(query)";
			TestCommonTools.consolePrintTestApiStart(251, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsCsv(query);
			int linesNumber = StringUtils.countLines(help);
			String quote = "\"";
			String dlm = ";";
			String quoteDlm = quote + dlm + quote;
			int dlmOccurrences = StringUtils.countOccurrences(help, quoteDlm);
			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber +1
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& dlmOccurrences == linesNumber * 4
					&& help.Contains(quote + stringResources.KEYWORD + quote)
					&& help.Contains(quote + stringResources.TYPE + quote)
					&& help.Contains(quote + stringResources.SYNTAX + quote)
					&& help.Contains(quote + stringResources.SINCE + quote)
					&& help.Contains(quote + stringResources.DESCRIPTION + quote)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0252() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsCsv(asjfdkasjfdhkjhkasfdlkh)";
			TestCommonTools.consolePrintTestApiStart(252, testDescr);
			String query = "asjfdkasjfdhkjhkasfdlkh";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsCsv(query);
			int linesNumber = StringUtils.countLines(help);
			String quote = "\"";
			String dlm = ";";
			String quoteDlm = quote + dlm + quote;
			int dlmOccurrences = StringUtils.countOccurrences(help, quoteDlm);
			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber +1
					&& elementsNumber == 0
					&& dlmOccurrences == linesNumber * 4
					&& help.Contains(quote + stringResources.KEYWORD + quote)
					&& help.Contains(quote + stringResources.TYPE + quote)
					&& help.Contains(quote + stringResources.SYNTAX + quote)
					&& help.Contains(quote + stringResources.SINCE + quote)
					&& help.Contains(quote + stringResources.DESCRIPTION + quote)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0253() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsCsv(null)";
			TestCommonTools.consolePrintTestApiStart(253, testDescr);
			String query = null;
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsCsv(query);
			int linesNumber = StringUtils.countLines(help);
			String quote = "\"";
			String dlm = ";";
			String quoteDlm = quote + dlm + quote;
			int dlmOccurrences = StringUtils.countOccurrences(help, quoteDlm);
			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber +1
					&& elementsNumber > 500
					&& dlmOccurrences == linesNumber * 4
					&& help.Contains(quote + stringResources.KEYWORD + quote)
					&& help.Contains(quote + stringResources.TYPE + quote)
					&& help.Contains(quote + stringResources.SYNTAX + quote)
					&& help.Contains(quote + stringResources.SINCE + quote)
					&& help.Contains(quote + stringResources.DESCRIPTION + quote)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0254() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsCsv(quote, delimiter, addHeader)";
			TestCommonTools.consolePrintTestApiStart(254, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String quote = "''";
			String dlm = ";;";
			String quoteDlm = quote + dlm + quote;
			String help = mXparser.getHelpAsCsv(quote, dlm, false);
			int linesNumber = StringUtils.countLines(help);
			int dlmOccurrences = StringUtils.countOccurrences(help, quoteDlm);
			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber
					&& elementsNumber > 500
					&& dlmOccurrences == linesNumber * 4
					&& !help.Contains(quote + stringResources.KEYWORD + quote)
					&& !help.Contains(quote + stringResources.TYPE + quote)
					&& !help.Contains(quote + stringResources.SYNTAX + quote)
					&& !help.Contains(quote + stringResources.SINCE + quote)
					&& !help.Contains(quote + stringResources.DESCRIPTION + quote)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0255() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsCsv(query, quote, delimiter, addHeader)";
			TestCommonTools.consolePrintTestApiStart(255, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String quote = "''";
			String dlm = ";;";
			String quoteDlm = quote + dlm + quote;
			String help = mXparser.getHelpAsCsv(query, quote, dlm, true);
			int linesNumber = StringUtils.countLines(help);
			int dlmOccurrences = StringUtils.countOccurrences(help, quoteDlm);
			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 1
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& dlmOccurrences == linesNumber * 4
					&& help.Contains(quote + stringResources.KEYWORD + quote)
					&& help.Contains(quote + stringResources.TYPE + quote)
					&& help.Contains(quote + stringResources.SYNTAX + quote)
					&& help.Contains(quote + stringResources.SINCE + quote)
					&& help.Contains(quote + stringResources.DESCRIPTION + quote)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0256() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable()";
			TestCommonTools.consolePrintTestApiStart(256, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = mXparser.getHelpAsHtmlTable();
			int linesNumber = StringUtils.countLines(help);

			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table>";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";
			String cssClass = "class=\"";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);

			StringResources stringResources = StringModel.getStringResources();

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
					&& help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& help.Contains(thLeft + stringResources.TYPE + thRight)
					&& help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& help.Contains(thLeft + stringResources.SINCE + thRight)
					&& help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(stringResources.ALL_HELP_CONTENT)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0257() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(sine)";
			TestCommonTools.consolePrintTestApiStart(257, testDescr);
			String query = "sine";
			int elementNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsHtmlTable(query);
			int linesNumber = StringUtils.countLines(help);

			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table>";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";
			String cssClass = "class=\"";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);

			StringResources stringResources = StringModel.getStringResources();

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
					&& help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& help.Contains(thLeft + stringResources.TYPE + thRight)
					&& help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& help.Contains(thLeft + stringResources.SINCE + thRight)
					&& help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0258() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(asjfdkasjfdhkjhkasfdlkh)";
			TestCommonTools.consolePrintTestApiStart(258, testDescr);
			String query = "asjfdkasjfdhkjhkasfdlkh";
			int elementNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsHtmlTable(query);
			int linesNumber = StringUtils.countLines(help);

			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table>";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";
			String cssClass = "class=\"";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);

			StringResources stringResources = StringModel.getStringResources();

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
					&& help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& help.Contains(thLeft + stringResources.TYPE + thRight)
					&& help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& help.Contains(thLeft + stringResources.SINCE + thRight)
					&& help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0259() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(addHeader = true, addCaption = true, addFigure = true, caption = '', cssClass = '')";
			TestCommonTools.consolePrintTestApiStart(259, testDescr);
			int elementNumber = mXparser.getKeyWords().Count;
			String help = mXparser.getHelpAsHtmlTable(true, true, true, "", "");
			int linesNumber = StringUtils.countLines(help);

			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table>";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";
			String cssClass = "class=\"";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);

			StringResources stringResources = StringModel.getStringResources();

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
					&& help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& help.Contains(thLeft + stringResources.TYPE + thRight)
					&& help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& help.Contains(thLeft + stringResources.SINCE + thRight)
					&& help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(stringResources.ALL_HELP_CONTENT)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0260() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(addHeader = true, addCaption = true, addFigure = true, caption = 'This is a caption', cssClass = 'wp-1')";
			TestCommonTools.consolePrintTestApiStart(260, testDescr);
			int elementNumber = mXparser.getKeyWords().Count;
			String captionText = "This is a caption";
			String cssClassText = "wp-1";
			String help = mXparser.getHelpAsHtmlTable(true, true, true, captionText, cssClassText);
			int linesNumber = StringUtils.countLines(help);

			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table>";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String cssClass = "class=\"" + cssClassText + "\"";
			String figureLeft = "<figure " + cssClass + ">";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& help.Contains(thLeft + stringResources.TYPE + thRight)
					&& help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& help.Contains(thLeft + stringResources.SINCE + thRight)
					&& help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0261() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(addHeader = true, addCaption = true, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
			TestCommonTools.consolePrintTestApiStart(261, testDescr);
			int elementNumber = mXparser.getKeyWords().Count;
			String captionText = "This is a caption";
			String cssClassText = "wp-1";
			String help = mXparser.getHelpAsHtmlTable(true, true, false, captionText, cssClassText);
			int linesNumber = StringUtils.countLines(help);

			String cssClass = "class=\"" + cssClassText + "\"";
			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table " + cssClass + ">";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& help.Contains(thLeft + stringResources.TYPE + thRight)
					&& help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& help.Contains(thLeft + stringResources.SINCE + thRight)
					&& help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0262() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(addHeader = false, addCaption = true, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
			TestCommonTools.consolePrintTestApiStart(262, testDescr);
			int elementNumber = mXparser.getKeyWords().Count;
			String captionText = "This is a caption";
			String cssClassText = "wp-1";
			String help = mXparser.getHelpAsHtmlTable(false, true, false, captionText, cssClassText);
			int linesNumber = StringUtils.countLines(help);

			String cssClass = "class=\"" + cssClassText + "\"";
			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table " + cssClass + ">";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& !help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& !help.Contains(thLeft + stringResources.TYPE + thRight)
					&& !help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& !help.Contains(thLeft + stringResources.SINCE + thRight)
					&& !help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0263() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(addHeader = false, addCaption = false, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
			TestCommonTools.consolePrintTestApiStart(263, testDescr);
			int elementNumber = mXparser.getKeyWords().Count;
			String captionText = "This is a caption";
			String cssClassText = "wp-1";
			String help = mXparser.getHelpAsHtmlTable(false, false, false, captionText, cssClassText);
			int linesNumber = StringUtils.countLines(help);

			String cssClass = "class=\"" + cssClassText + "\"";
			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table " + cssClass + ">";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& !help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& !help.Contains(thLeft + stringResources.TYPE + thRight)
					&& !help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& !help.Contains(thLeft + stringResources.SINCE + thRight)
					&& !help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0264() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(addHeader = false, addCaption = false, addFigure = true, caption = 'This is a caption', cssClass = '')";
			TestCommonTools.consolePrintTestApiStart(264, testDescr);
			int elementNumber = mXparser.getKeyWords().Count;
			String captionText = "This is a caption";
			String help = mXparser.getHelpAsHtmlTable(false, false, true, captionText, "");
			int linesNumber = StringUtils.countLines(help);

			String cssClass = "class=\"";
			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table>";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& !help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& !help.Contains(thLeft + stringResources.TYPE + thRight)
					&& !help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& !help.Contains(thLeft + stringResources.SINCE + thRight)
					&& !help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0265() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(query, addHeader = true, addCaption = true, addFigure = true, caption = '', cssClass = '')";
			TestCommonTools.consolePrintTestApiStart(265, testDescr);
			String query = "sine";
			int elementNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsHtmlTable(query, true, true, true, "", "");
			int linesNumber = StringUtils.countLines(help);

			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table>";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";
			String cssClass = "class=\"";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);

			StringResources stringResources = StringModel.getStringResources();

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
					&& help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& help.Contains(thLeft + stringResources.TYPE + thRight)
					&& help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& help.Contains(thLeft + stringResources.SINCE + thRight)
					&& help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0266() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(query, addHeader = true, addCaption = true, addFigure = true, caption = 'This is a caption', cssClass = 'wp-1')";
			TestCommonTools.consolePrintTestApiStart(266, testDescr);
			String query = "sine";
			int elementNumber = mXparser.getKeyWords(query).Count;
			String captionText = "This is a caption";
			String cssClassText = "wp-1";
			String help = mXparser.getHelpAsHtmlTable(query, true, true, true, captionText, cssClassText);
			int linesNumber = StringUtils.countLines(help);

			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table>";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String cssClass = "class=\"" + cssClassText + "\"";
			String figureLeft = "<figure " + cssClass + ">";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& help.Contains(thLeft + stringResources.TYPE + thRight)
					&& help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& help.Contains(thLeft + stringResources.SINCE + thRight)
					&& help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0267() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(query, addHeader = true, addCaption = true, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
			TestCommonTools.consolePrintTestApiStart(267, testDescr);
			String query = "sine";
			int elementNumber = mXparser.getKeyWords(query).Count;
			String captionText = "This is a caption";
			String cssClassText = "wp-1";
			String help = mXparser.getHelpAsHtmlTable(query, true, true, false, captionText, cssClassText);
			int linesNumber = StringUtils.countLines(help);

			String cssClass = "class=\"" + cssClassText + "\"";
			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table " + cssClass + ">";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& help.Contains(thLeft + stringResources.TYPE + thRight)
					&& help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& help.Contains(thLeft + stringResources.SINCE + thRight)
					&& help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0268() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(query, addHeader = false, addCaption = true, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
			TestCommonTools.consolePrintTestApiStart(268, testDescr);
			String query = "sine";
			int elementNumber = mXparser.getKeyWords(query).Count;
			String captionText = "This is a caption";
			String cssClassText = "wp-1";
			String help = mXparser.getHelpAsHtmlTable(query, false, true, false, captionText, cssClassText);
			int linesNumber = StringUtils.countLines(help);

			String cssClass = "class=\"" + cssClassText + "\"";
			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table " + cssClass + ">";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& !help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& !help.Contains(thLeft + stringResources.TYPE + thRight)
					&& !help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& !help.Contains(thLeft + stringResources.SINCE + thRight)
					&& !help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0269() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(query, addHeader = false, addCaption = false, addFigure = false, caption = 'This is a caption', cssClass = 'wp-1')";
			TestCommonTools.consolePrintTestApiStart(269, testDescr);
			String query = "sine";
			int elementNumber = mXparser.getKeyWords(query).Count;
			String captionText = "This is a caption";
			String cssClassText = "wp-1";
			String help = mXparser.getHelpAsHtmlTable(query, false, false, false, captionText, cssClassText);
			int linesNumber = StringUtils.countLines(help);

			String cssClass = "class=\"" + cssClassText + "\"";
			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table " + cssClass + ">";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& !help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& !help.Contains(thLeft + stringResources.TYPE + thRight)
					&& !help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& !help.Contains(thLeft + stringResources.SINCE + thRight)
					&& !help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0270() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable(query, addHeader = false, addCaption = false, addFigure = true, caption = 'This is a caption', cssClass = '')";
			TestCommonTools.consolePrintTestApiStart(270, testDescr);
			String query = "sine";
			int elementNumber = mXparser.getKeyWords(query).Count;
			String captionText = "This is a caption";
			String help = mXparser.getHelpAsHtmlTable(query, false, false, true, captionText, "");
			int linesNumber = StringUtils.countLines(help);

			String cssClass = "class=\"";
			String tdLeft = "<td>";
			String tdRight = "</td>";
			String thLeft = "<th>";
			String thRight = "</th>";
			String tableLeft = "<table>";
			String tableRight = "</table>";
			String tbodyLeft = "<tbody>";
			String tbodyRight = "</tbody>";
			String captionLeft = "<caption>";
			String captionRight = "</caption>";
			String figureLeft = "<figure>";
			String figureRight = "</figure>";
			String figcaptionLeft = "<figcaption>";
			String figcaptionRight = "</figcaption>";

			int tdLeftOccurrences = StringUtils.countOccurrences(help, tdLeft);
			int tdRightOccurrences = StringUtils.countOccurrences(help, tdRight);
			int thLeftOccurrences = StringUtils.countOccurrences(help, thLeft);
			int thRightOccurrences = StringUtils.countOccurrences(help, thRight);
			int tableLeftOccurrences = StringUtils.countOccurrences(help, tableLeft);
			int tableRightOccurrences = StringUtils.countOccurrences(help, tableRight);
			int tbodyLeftOccurrences = StringUtils.countOccurrences(help, tbodyLeft);
			int tbodyRightOccurrences = StringUtils.countOccurrences(help, tbodyRight);
			int captionLeftOccurrences = StringUtils.countOccurrences(help, captionLeft);
			int captionRightOccurrences = StringUtils.countOccurrences(help, captionRight);
			int figureLeftOccurrences = StringUtils.countOccurrences(help, figureLeft);
			int figureRightOccurrences = StringUtils.countOccurrences(help, figureRight);
			int figcaptionLeftOccurrences = StringUtils.countOccurrences(help, figcaptionLeft);
			int figcaptionRightOccurrences = StringUtils.countOccurrences(help, figcaptionRight);
			int cssClassOccurrences = StringUtils.countOccurrences(help, cssClass);
			int captionTextOccurrences = StringUtils.countOccurrences(help, captionText);

			StringResources stringResources = StringModel.getStringResources();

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
					&& !help.Contains(thLeft + stringResources.KEYWORD + thRight)
					&& !help.Contains(thLeft + stringResources.TYPE + thRight)
					&& !help.Contains(thLeft + stringResources.SYNTAX + thRight)
					&& !help.Contains(thLeft + stringResources.SINCE + thRight)
					&& !help.Contains(thLeft + stringResources.DESCRIPTION + thRight)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0271() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsHtmlTable() - check clean for HTML";
			TestCommonTools.consolePrintTestApiStart(271, testDescr);
			String help = mXparser.getHelpAsHtmlTable();

			String ampPure = "&";
			String ampHtml = "&amp;";
			String ltPure = "<";
			String ltHtml = "&lt;";
			String gtPure = ">";
			String gtHtml = "&gt;";

			int ampPureOccurrences = StringUtils.countOccurrences(help, ampPure);
			int ampHtmlOccurrences = StringUtils.countOccurrences(help, ampHtml);
			int ltPureOccurrences = StringUtils.countOccurrences(help, ltPure);
			int ltHtmlOccurrences = StringUtils.countOccurrences(help, ltHtml);
			int gtPureOccurrences = StringUtils.countOccurrences(help, gtPure);
			int gtHtmlRightOccurrences = StringUtils.countOccurrences(help, gtHtml);

			int deltaLtGtureOccurrences = Math.Abs(ltPureOccurrences - gtPureOccurrences);

			if (deltaLtGtureOccurrences == 0
					&& ampPureOccurrences == ampHtmlOccurrences + ltHtmlOccurrences + gtHtmlRightOccurrences
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0272() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable()";
			TestCommonTools.consolePrintTestApiStart(272, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable());
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 500
					&& captionStartOccurrences == 1
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& help.Contains(stringResources.ALL_HELP_CONTENT)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0273() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(sine)";
			TestCommonTools.consolePrintTestApiStart(273, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(query));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& captionStartOccurrences == 1
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0274() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(asjfdkasjfdhkjhkasfdlkh)";
			TestCommonTools.consolePrintTestApiStart(274, testDescr);
			String query = "asjfdkasjfdhkjhkasfdlkh";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(query));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 3
					&& elementsNumber == 0
					&& captionStartOccurrences == 1
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0275() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(addHeader = true, addCaption = true, caption = '')";
			TestCommonTools.consolePrintTestApiStart(275, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(true, true, ""));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 500
					&& captionStartOccurrences == 1
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& help.Contains(stringResources.ALL_HELP_CONTENT)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0276() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(addHeader = true, addCaption = true, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(276, testDescr);
			String captionText = "This is a caption";
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(true, true, captionText));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 500
					&& captionStartOccurrences == 1
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0277() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(addHeader = true, addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(277, testDescr);
			String captionText = "This is a caption";
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(true, false, captionText));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 2
					&& elementsNumber > 500
					&& captionStartOccurrences == 0
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0278() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(addHeader = false, addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(278, testDescr);
			String captionText = "This is a caption";
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(false, false, captionText));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 2
					&& elementsNumber > 500
					&& captionStartOccurrences == 0
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& !help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& !help.Contains(dlm + stringResources.TYPE + dlm)
					&& !help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& !help.Contains(dlm + stringResources.SINCE + dlm)
					&& !help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0279() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(query, addHeader = true, addCaption = true, caption = '')";
			TestCommonTools.consolePrintTestApiStart(279, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(query,true, true, ""));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& captionStartOccurrences == 1
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0280() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(query, addHeader = true, addCaption = true, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(280, testDescr);
			String captionText = "This is a caption";
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(query, true, true, captionText));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& captionStartOccurrences == 1
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0281() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(query, addHeader = true, addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(281, testDescr);
			String captionText = "This is a caption";
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(query, true, false, captionText));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 2
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& captionStartOccurrences == 0
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0282() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable(addHeader = false, addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(282, testDescr);
			String captionText = "This is a caption";
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = cleanMarkdownBackslash(mXparser.getHelpAsMarkdownTable(query, false, false, captionText));
			int linesNumber = StringUtils.countLines(help);

			String captionStart = "### ";
			String headLeft = "|---";
			String headRight = "---|";
			String dlm = "|";

			int captionStartOccurrences = StringUtils.countOccurrences(help, captionStart);
			int headLeftOccurrences = StringUtils.countOccurrences(help, headLeft);
			int headRightOccurrences = StringUtils.countOccurrences(help, headRight);
			int dlmOccurrences = StringUtils.countOccurrences(help, dlm);

			StringResources stringResources = StringModel.getStringResources();

			if (linesNumber == elementsNumber + 2
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& captionStartOccurrences == 0
					&& headLeftOccurrences == 5
					&& dlmOccurrences == (elementsNumber + 2) * 6
					&& headLeftOccurrences == headRightOccurrences
					&& !help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& !help.Contains(dlm + stringResources.TYPE + dlm)
					&& !help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& !help.Contains(dlm + stringResources.SINCE + dlm)
					&& !help.Contains(dlm + stringResources.DESCRIPTION + dlm)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0283() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsMarkdownTable() - check clean for MD";
			TestCommonTools.consolePrintTestApiStart(283, testDescr);
			String help = mXparser.getHelpAsMarkdownTable();
			int elementsNumber = mXparser.getKeyWords().Count;

			String pipePure = "|";
			String pipeMd = "\\|";
			String backslashMdPipe = "\\\\|";

			int pipePureOccurrences = StringUtils.countOccurrences(help, pipePure);
			int pipeMdOccurrences = StringUtils.countOccurrences(help, pipeMd);
			int backslashMdPipeOccurrences = StringUtils.countOccurrences(help, backslashMdPipe);

			if (pipePureOccurrences == (elementsNumber + 2) * 6 + (pipeMdOccurrences - backslashMdPipeOccurrences)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0284() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp()";
			TestCommonTools.consolePrintTestApiStart(284, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = mXparser.getHelp();
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 500
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION)
					&& help.Contains(stringResources.ALL_HELP_CONTENT)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0285() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp(addHeader = true, addCaption = true, caption = '')";
			TestCommonTools.consolePrintTestApiStart(285, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = mXparser.getHelp(true, true, "");
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 500
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION)
					&& help.Contains(stringResources.ALL_HELP_CONTENT)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0286() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp(addHeader = true, addCaption = true, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(286, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String captionText = "This is a caption";
			String help = mXparser.getHelp(true, true, captionText);
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 500
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0287() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp(addHeader = true, addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(287, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String captionText = "This is a caption";
			String help = mXparser.getHelp(true, false, captionText);
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber + 2
					&& elementsNumber > 500
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0288() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp(addHeader = false, addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(288, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String captionText = "This is a caption";
			String help = mXparser.getHelp(false, false, captionText);
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber
					&& elementsNumber > 500
					&& !help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& !help.Contains(dlm + stringResources.TYPE + dlm)
					&& !help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& !help.Contains(dlm + stringResources.SINCE + dlm)
					&& !help.Contains(dlm + stringResources.DESCRIPTION)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0289() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp(query)";
			TestCommonTools.consolePrintTestApiStart(289, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelp(query);
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION)
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0290() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp(query, addHeader = true, addCaption = true, caption = '')";
			TestCommonTools.consolePrintTestApiStart(290, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelp(query, true, true, "");
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION)
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0291() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp(query, addHeader = true, addCaption = true, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(291, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String captionText = "This is a caption";
			String help = mXparser.getHelp(query, true, true, captionText);
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber + 3
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION)
					&& help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0292() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp(query, addHeader = true, addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(292, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String captionText = "This is a caption";
			String help = mXparser.getHelp(query, true, false, captionText);
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber + 2
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& help.Contains(dlm + stringResources.TYPE + dlm)
					&& help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& help.Contains(dlm + stringResources.SINCE + dlm)
					&& help.Contains(dlm + stringResources.DESCRIPTION)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0293() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelp(query, addHeader = false, addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(293, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String captionText = "This is a caption";
			String help = mXparser.getHelp(query, false, false, captionText);
			int linesNumber = StringUtils.countLines(help);
			StringResources stringResources = StringModel.getStringResources();
			String dlm = " ";
			if (linesNumber == elementsNumber
					&& elementsNumber > 5
					&& elementsNumber < 100
					&& !help.Contains(dlm + stringResources.KEYWORD + dlm)
					&& !help.Contains(dlm + stringResources.TYPE + dlm)
					&& !help.Contains(dlm + stringResources.SYNTAX + dlm)
					&& !help.Contains(dlm + stringResources.SINCE + dlm)
					&& !help.Contains(dlm + stringResources.DESCRIPTION)
					&& !help.Contains(captionText)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0294() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getKeyWords(query) - advanced search tag: key=";
			TestCommonTools.consolePrintTestApiStart(294, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			int tagNumber0 = mXparser.getKeyWords("key=").Count;
			int tagNumber1 = mXparser.getKeyWords("key").Count;
			int tagNumber2 = mXparser.getKeyWords("key=s").Count;
			int tagNumber3 = mXparser.getKeyWords("key=sin").Count;
			int tagNumber2ref = mXparser.getKeyWords("s").Count;
			int tagNumber3ref = mXparser.getKeyWords("sin").Count;

			if (tagNumber0 == 0
					&& tagNumber1 < elementsNumber
					&& tagNumber2 > 0
					&& tagNumber3 > 0
					&& tagNumber2 > tagNumber3
					&& tagNumber2ref > tagNumber3ref
					&& tagNumber2ref > tagNumber2
					&& tagNumber3ref > tagNumber3
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0295() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getKeyWords(query) - advanced search tag: desc=";
			TestCommonTools.consolePrintTestApiStart(295, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			int tagNumber0 = mXparser.getKeyWords("desc=").Count;
			int tagNumber1 = mXparser.getKeyWords("desc").Count;
			int tagNumber2 = mXparser.getKeyWords("desc=s").Count;
			int tagNumber3 = mXparser.getKeyWords("desc=sin").Count;
			int tagNumber2ref = mXparser.getKeyWords("s").Count;
			int tagNumber3ref = mXparser.getKeyWords("sin").Count;

			if (tagNumber0 == 0
					&& tagNumber1 < elementsNumber
					&& tagNumber2 > 0
					&& tagNumber3 > 0
					&& tagNumber2 > tagNumber3
					&& tagNumber2ref > tagNumber3ref
					&& tagNumber2ref > tagNumber2
					&& tagNumber3ref > tagNumber3
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0296() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getKeyWords(query) - advanced search tag: syn=";
			TestCommonTools.consolePrintTestApiStart(296, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			int tagNumber0 = mXparser.getKeyWords("syn=").Count;
			int tagNumber1 = mXparser.getKeyWords("syn").Count;
			int tagNumber2 = mXparser.getKeyWords("syn=s").Count;
			int tagNumber3 = mXparser.getKeyWords("syn=sin").Count;
			int tagNumber2ref = mXparser.getKeyWords("s").Count;
			int tagNumber3ref = mXparser.getKeyWords("sin").Count;

			if (tagNumber0 == 0
					&& tagNumber1 < elementsNumber
					&& tagNumber2 > 0
					&& tagNumber3 > 0
					&& tagNumber2 > tagNumber3
					&& tagNumber2ref > tagNumber3ref
					&& tagNumber2ref > tagNumber2
					&& tagNumber3ref > tagNumber3
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0297() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getKeyWords(query) - advanced search tag: since=";
			TestCommonTools.consolePrintTestApiStart(297, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			int tagNumber0 = mXparser.getKeyWords("since=").Count;
			int tagNumber1 = mXparser.getKeyWords("since").Count;
			int tagNumber2 = mXparser.getKeyWords("since=4").Count;
			int tagNumber3 = mXparser.getKeyWords("since=4.1").Count;
			int tagNumber2ref = mXparser.getKeyWords("4").Count;
			int tagNumber3ref = mXparser.getKeyWords("4.1").Count;

			if (tagNumber0 == 0
					&& tagNumber1 < elementsNumber
					&& tagNumber2 > 0
					&& tagNumber3 > 0
					&& tagNumber2 > tagNumber3
					&& tagNumber2ref > tagNumber3ref
					&& tagNumber2ref > tagNumber2
					&& tagNumber3ref > tagNumber3
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0298() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getKeyWords(query) - advanced search tag: type=";
			TestCommonTools.consolePrintTestApiStart(298, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			int tagNumber0 = mXparser.getKeyWords("type=").Count;
			int tagNumber1 = mXparser.getKeyWords("type").Count;
			int tagNumber2 = mXparser.getKeyWords("type=b").Count;
			int tagNumber3 = mXparser.getKeyWords("type=binary").Count;
			int tagNumber2ref = mXparser.getKeyWords("b").Count;
			int tagNumber3ref = mXparser.getKeyWords("binary").Count;

			if (tagNumber0 == 0
					&& tagNumber1 < elementsNumber
					&& tagNumber2 > 0
					&& tagNumber3 > 0
					&& tagNumber2 > tagNumber3
					&& tagNumber2ref > tagNumber3ref
					&& tagNumber2ref > tagNumber2
					&& tagNumber3ref > tagNumber3
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0299() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getKeyWords(query) - advanced search tag: type=";
			TestCommonTools.consolePrintTestApiStart(299, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			int tagNumber0 = mXparser.getKeyWords("typeid=").Count;
			int tagNumber1 = mXparser.getKeyWords("typeid").Count;
			int tagNumber2 = mXparser.getKeyWords("type=binary relation").Count;
			int tagNumber3 = mXparser.getKeyWords("typeid=3").Count;
			int tagNumber2ref = mXparser.getKeyWords("b").Count;
			int tagNumber3ref = mXparser.getKeyWords("binary").Count;

			if (tagNumber0 == 0
					&& tagNumber1 < elementsNumber
					&& tagNumber2 > 0
					&& tagNumber3 > 0
					&& tagNumber2 == tagNumber3
					&& tagNumber2ref > tagNumber3ref
					&& tagNumber2ref > tagNumber2
					&& tagNumber3ref > tagNumber3
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0300() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getKeyWords(query) - advanced search tag: keyid=";
			TestCommonTools.consolePrintTestApiStart(300, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			int tagNumber0 = mXparser.getKeyWords("keyid=").Count;
			int tagNumber1 = mXparser.getKeyWords("keyid").Count;
			String keyStr = mXparser.getKeyWords("keyid=" + Unit.SECOND_ARC_ID)[0].wordString;

			if (tagNumber0 == 0
					&& tagNumber1 < elementsNumber
					&& keyStr.Equals(Unit.SECOND_ARC_STR)
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0301() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsJson()";
			TestCommonTools.consolePrintTestApiStart(301, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = mXparser.getHelpAsJson();
			int linesNumber = StringUtils.countLines(help);

			StringResources stringResources = StringModel.getStringResources();

			String q = "\"";
			String qs = q + ":";

			String caption = q + stringResources.CAPTION + qs;
			String keyword = q + stringResources.KEYWORD + qs;
			String type = q + stringResources.TYPE + qs;
			String syntax = q + stringResources.SYNTAX + qs;
			String since = q + stringResources.SINCE + qs;
			String description = q + stringResources.DESCRIPTION + qs;
			String recordStart = "  {";
			String recordEnd1 = q + " },";
			String recordEnd2 = "  }";
			String keyColon = qs + " ";
			String partEnd = q + ",";
			String partEndCorrection = q + ": " + q + "," + q;

			int captionOccurrences = StringUtils.countOccurrences(help, caption);
			int keywordOccurrences = StringUtils.countOccurrences(help, keyword);
			int typeRightOccurrences = StringUtils.countOccurrences(help, type);
			int syntaxOccurrences = StringUtils.countOccurrences(help, syntax);
			int sinceOccurrences = StringUtils.countOccurrences(help, since);
			int descriptionOccurrences = StringUtils.countOccurrences(help, description);
			int recordStartOccurrences = StringUtils.countOccurrences(help, recordStart);
			int recordEnd1Occurrences = StringUtils.countOccurrences(help, recordEnd1);
			int recordEnd2Occurrences = StringUtils.countOccurrences(help, recordEnd2);
			int keyColonOccurrences = StringUtils.countOccurrences(help, keyColon);
			int partEndOccurrences = StringUtils.countOccurrences(help, partEnd);
			int partEndCorrectionOccurrences = StringUtils.countOccurrences(help, partEndCorrection);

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
					&& help.Contains(stringResources.ALL_HELP_CONTENT)
					&& help.StartsWith("[")
					&& help.EndsWith("]")
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0302() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsJson(addCaption = true, caption = '')";
			TestCommonTools.consolePrintTestApiStart(302, testDescr);
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = mXparser.getHelpAsJson(true, "");
			int linesNumber = StringUtils.countLines(help);

			StringResources stringResources = StringModel.getStringResources();

			String q = "\"";
			String qs = q + ":";

			String caption = q + stringResources.CAPTION + qs;
			String keyword = q + stringResources.KEYWORD + qs;
			String type = q + stringResources.TYPE + qs;
			String syntax = q + stringResources.SYNTAX + qs;
			String since = q + stringResources.SINCE + qs;
			String description = q + stringResources.DESCRIPTION + qs;
			String recordStart = "  {";
			String recordEnd1 = q + " },";
			String recordEnd2 = "  }";
			String keyColon = qs + " ";
			String partEnd = q + ",";
			String partEndCorrection = q + ": " + q + "," + q;

			int captionOccurrences = StringUtils.countOccurrences(help, caption);
			int keywordOccurrences = StringUtils.countOccurrences(help, keyword);
			int typeRightOccurrences = StringUtils.countOccurrences(help, type);
			int syntaxOccurrences = StringUtils.countOccurrences(help, syntax);
			int sinceOccurrences = StringUtils.countOccurrences(help, since);
			int descriptionOccurrences = StringUtils.countOccurrences(help, description);
			int recordStartOccurrences = StringUtils.countOccurrences(help, recordStart);
			int recordEnd1Occurrences = StringUtils.countOccurrences(help, recordEnd1);
			int recordEnd2Occurrences = StringUtils.countOccurrences(help, recordEnd2);
			int keyColonOccurrences = StringUtils.countOccurrences(help, keyColon);
			int partEndOccurrences = StringUtils.countOccurrences(help, partEnd);
			int partEndCorrectionOccurrences = StringUtils.countOccurrences(help, partEndCorrection);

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
					&& help.Contains(stringResources.ALL_HELP_CONTENT)
					&& help.StartsWith("[")
					&& help.EndsWith("]")
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0303() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsJson(addCaption = true, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(303, testDescr);
			String captionText = "This is a caption";
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = mXparser.getHelpAsJson(true, captionText);
			int linesNumber = StringUtils.countLines(help);

			StringResources stringResources = StringModel.getStringResources();

			String q = "\"";
			String qs = q + ":";

			String caption = q + stringResources.CAPTION + qs;
			String keyword = q + stringResources.KEYWORD + qs;
			String type = q + stringResources.TYPE + qs;
			String syntax = q + stringResources.SYNTAX + qs;
			String since = q + stringResources.SINCE + qs;
			String description = q + stringResources.DESCRIPTION + qs;
			String recordStart = "  {";
			String recordEnd1 = q + " },";
			String recordEnd2 = "  }";
			String keyColon = qs + " ";
			String partEnd = q + ",";
			String partEndCorrection = q + ": " + q + "," + q;

			int captionOccurrences = StringUtils.countOccurrences(help, caption);
			int keywordOccurrences = StringUtils.countOccurrences(help, keyword);
			int typeRightOccurrences = StringUtils.countOccurrences(help, type);
			int syntaxOccurrences = StringUtils.countOccurrences(help, syntax);
			int sinceOccurrences = StringUtils.countOccurrences(help, since);
			int descriptionOccurrences = StringUtils.countOccurrences(help, description);
			int recordStartOccurrences = StringUtils.countOccurrences(help, recordStart);
			int recordEnd1Occurrences = StringUtils.countOccurrences(help, recordEnd1);
			int recordEnd2Occurrences = StringUtils.countOccurrences(help, recordEnd2);
			int keyColonOccurrences = StringUtils.countOccurrences(help, keyColon);
			int partEndOccurrences = StringUtils.countOccurrences(help, partEnd);
			int partEndCorrectionOccurrences = StringUtils.countOccurrences(help, partEndCorrection);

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
					&& help.Contains(captionText)
					&& help.StartsWith("[")
					&& help.EndsWith("]")
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0304() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsJson(addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(304, testDescr);
			String captionText = "This is a caption";
			int elementsNumber = mXparser.getKeyWords().Count;
			String help = mXparser.getHelpAsJson(false, captionText);
			int linesNumber = StringUtils.countLines(help);

			StringResources stringResources = StringModel.getStringResources();

			String q = "\"";
			String qs = q + ":";

			String caption = q + stringResources.CAPTION + qs;
			String keyword = q + stringResources.KEYWORD + qs;
			String type = q + stringResources.TYPE + qs;
			String syntax = q + stringResources.SYNTAX + qs;
			String since = q + stringResources.SINCE + qs;
			String description = q + stringResources.DESCRIPTION + qs;
			String recordStart = "  {";
			String recordEnd1 = q + " },";
			String recordEnd2 = "  }";
			String keyColon = qs + " ";
			String partEnd = q + ",";
			String partEndCorrection = q + ": " + q + "," + q;

			int captionOccurrences = StringUtils.countOccurrences(help, caption);
			int keywordOccurrences = StringUtils.countOccurrences(help, keyword);
			int typeRightOccurrences = StringUtils.countOccurrences(help, type);
			int syntaxOccurrences = StringUtils.countOccurrences(help, syntax);
			int sinceOccurrences = StringUtils.countOccurrences(help, since);
			int descriptionOccurrences = StringUtils.countOccurrences(help, description);
			int recordStartOccurrences = StringUtils.countOccurrences(help, recordStart);
			int recordEnd1Occurrences = StringUtils.countOccurrences(help, recordEnd1);
			int recordEnd2Occurrences = StringUtils.countOccurrences(help, recordEnd2);
			int keyColonOccurrences = StringUtils.countOccurrences(help, keyColon);
			int partEndOccurrences = StringUtils.countOccurrences(help, partEnd);
			int partEndCorrectionOccurrences = StringUtils.countOccurrences(help, partEndCorrection);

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
					&& !help.Contains(captionText)
					&& help.StartsWith("[")
					&& help.EndsWith("]")
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0305() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsJson(query)";
			TestCommonTools.consolePrintTestApiStart(305, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsJson(query);
			int linesNumber = StringUtils.countLines(help);

			StringResources stringResources = StringModel.getStringResources();

			String q = "\"";
			String qs = q + ":";

			String caption = q + stringResources.CAPTION + qs;
			String keyword = q + stringResources.KEYWORD + qs;
			String type = q + stringResources.TYPE + qs;
			String syntax = q + stringResources.SYNTAX + qs;
			String since = q + stringResources.SINCE + qs;
			String description = q + stringResources.DESCRIPTION + qs;
			String recordStart = "  {";
			String recordEnd1 = q + " },";
			String recordEnd2 = "  }";
			String keyColon = qs + " ";
			String partEnd = q + ",";
			String partEndCorrection = q + ": " + q + "," + q;

			int captionOccurrences = StringUtils.countOccurrences(help, caption);
			int keywordOccurrences = StringUtils.countOccurrences(help, keyword);
			int typeRightOccurrences = StringUtils.countOccurrences(help, type);
			int syntaxOccurrences = StringUtils.countOccurrences(help, syntax);
			int sinceOccurrences = StringUtils.countOccurrences(help, since);
			int descriptionOccurrences = StringUtils.countOccurrences(help, description);
			int recordStartOccurrences = StringUtils.countOccurrences(help, recordStart);
			int recordEnd1Occurrences = StringUtils.countOccurrences(help, recordEnd1);
			int recordEnd2Occurrences = StringUtils.countOccurrences(help, recordEnd2);
			int keyColonOccurrences = StringUtils.countOccurrences(help, keyColon);
			int partEndOccurrences = StringUtils.countOccurrences(help, partEnd);
			int partEndCorrectionOccurrences = StringUtils.countOccurrences(help, partEndCorrection);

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
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
					&& help.StartsWith("[")
					&& help.EndsWith("]")
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0306() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsJson(query, addCaption = true, caption = '')";
			TestCommonTools.consolePrintTestApiStart(306, testDescr);
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsJson(query, true, "");
			int linesNumber = StringUtils.countLines(help);

			StringResources stringResources = StringModel.getStringResources();

			String q = "\"";
			String qs = q + ":";

			String caption = q + stringResources.CAPTION + qs;
			String keyword = q + stringResources.KEYWORD + qs;
			String type = q + stringResources.TYPE + qs;
			String syntax = q + stringResources.SYNTAX + qs;
			String since = q + stringResources.SINCE + qs;
			String description = q + stringResources.DESCRIPTION + qs;
			String recordStart = "  {";
			String recordEnd1 = q + " },";
			String recordEnd2 = "  }";
			String keyColon = qs + " ";
			String partEnd = q + ",";
			String partEndCorrection = q + ": " + q + "," + q;

			int captionOccurrences = StringUtils.countOccurrences(help, caption);
			int keywordOccurrences = StringUtils.countOccurrences(help, keyword);
			int typeRightOccurrences = StringUtils.countOccurrences(help, type);
			int syntaxOccurrences = StringUtils.countOccurrences(help, syntax);
			int sinceOccurrences = StringUtils.countOccurrences(help, since);
			int descriptionOccurrences = StringUtils.countOccurrences(help, description);
			int recordStartOccurrences = StringUtils.countOccurrences(help, recordStart);
			int recordEnd1Occurrences = StringUtils.countOccurrences(help, recordEnd1);
			int recordEnd2Occurrences = StringUtils.countOccurrences(help, recordEnd2);
			int keyColonOccurrences = StringUtils.countOccurrences(help, keyColon);
			int partEndOccurrences = StringUtils.countOccurrences(help, partEnd);
			int partEndCorrectionOccurrences = StringUtils.countOccurrences(help, partEndCorrection);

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
					&& help.Contains(stringResources.HELP_CONTENT_LIMITED_TO_QUERY)
					&& help.StartsWith("[")
					&& help.EndsWith("]")
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0307() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsJson(query, addCaption = true, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(307, testDescr);
			String captionText = "This is a caption";
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsJson(query, true, captionText);
			int linesNumber = StringUtils.countLines(help);

			StringResources stringResources = StringModel.getStringResources();

			String q = "\"";
			String qs = q + ":";

			String caption = q + stringResources.CAPTION + qs;
			String keyword = q + stringResources.KEYWORD + qs;
			String type = q + stringResources.TYPE + qs;
			String syntax = q + stringResources.SYNTAX + qs;
			String since = q + stringResources.SINCE + qs;
			String description = q + stringResources.DESCRIPTION + qs;
			String recordStart = "  {";
			String recordEnd1 = q + " },";
			String recordEnd2 = "  }";
			String keyColon = qs + " ";
			String partEnd = q + ",";
			String partEndCorrection = q + ": " + q + "," + q;

			int captionOccurrences = StringUtils.countOccurrences(help, caption);
			int keywordOccurrences = StringUtils.countOccurrences(help, keyword);
			int typeRightOccurrences = StringUtils.countOccurrences(help, type);
			int syntaxOccurrences = StringUtils.countOccurrences(help, syntax);
			int sinceOccurrences = StringUtils.countOccurrences(help, since);
			int descriptionOccurrences = StringUtils.countOccurrences(help, description);
			int recordStartOccurrences = StringUtils.countOccurrences(help, recordStart);
			int recordEnd1Occurrences = StringUtils.countOccurrences(help, recordEnd1);
			int recordEnd2Occurrences = StringUtils.countOccurrences(help, recordEnd2);
			int keyColonOccurrences = StringUtils.countOccurrences(help, keyColon);
			int partEndOccurrences = StringUtils.countOccurrences(help, partEnd);
			int partEndCorrectionOccurrences = StringUtils.countOccurrences(help, partEndCorrection);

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
					&& help.Contains(captionText)
					&& help.StartsWith("[")
					&& help.EndsWith("]")
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0308() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser API - getHelpAsJson(query, addCaption = false, caption = 'This is a caption')";
			TestCommonTools.consolePrintTestApiStart(308, testDescr);
			String captionText = "This is a caption";
			String query = "sine";
			int elementsNumber = mXparser.getKeyWords(query).Count;
			String help = mXparser.getHelpAsJson(query, false, captionText);
			int linesNumber = StringUtils.countLines(help);

			StringResources stringResources = StringModel.getStringResources();

			String q = "\"";
			String qs = q + ":";

			String caption = q + stringResources.CAPTION + qs;
			String keyword = q + stringResources.KEYWORD + qs;
			String type = q + stringResources.TYPE + qs;
			String syntax = q + stringResources.SYNTAX + qs;
			String since = q + stringResources.SINCE + qs;
			String description = q + stringResources.DESCRIPTION + qs;
			String recordStart = "  {";
			String recordEnd1 = q + " },";
			String recordEnd2 = "  }";
			String keyColon = qs + " ";
			String partEnd = q + ",";
			String partEndCorrection = q + ": " + q + "," + q;

			int captionOccurrences = StringUtils.countOccurrences(help, caption);
			int keywordOccurrences = StringUtils.countOccurrences(help, keyword);
			int typeRightOccurrences = StringUtils.countOccurrences(help, type);
			int syntaxOccurrences = StringUtils.countOccurrences(help, syntax);
			int sinceOccurrences = StringUtils.countOccurrences(help, since);
			int descriptionOccurrences = StringUtils.countOccurrences(help, description);
			int recordStartOccurrences = StringUtils.countOccurrences(help, recordStart);
			int recordEnd1Occurrences = StringUtils.countOccurrences(help, recordEnd1);
			int recordEnd2Occurrences = StringUtils.countOccurrences(help, recordEnd2);
			int keyColonOccurrences = StringUtils.countOccurrences(help, keyColon);
			int partEndOccurrences = StringUtils.countOccurrences(help, partEnd);
			int partEndCorrectionOccurrences = StringUtils.countOccurrences(help, partEndCorrection);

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
					&& !help.Contains(captionText)
					&& help.StartsWith("[")
					&& help.EndsWith("]")
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0309() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Argument API - cloneThreadSafe()";
			TestCommonTools.consolePrintTestApiStart(309, testDescr);

			Function f = new Function("f(x) = x^2");
			Constant c = new Constant("c = 3");
			Argument a = new Argument("a = 2");
			a.setDescription("Clone");
			Argument b = new Argument("b = 2*a + f(c-c)", a, f, c);
			Argument bc = b.cloneForThreadSafe();
			Argument ac = bc.getArgument("a");

			String a_n1 = a.getArgumentName(); String b_n1 = b.getArgumentName();
			String ac_n1 = ac.getArgumentName(); String bc_n1 = bc.getArgumentName();

			double a_v1 = a.getArgumentValue(); double b_v1 = b.getArgumentValue();
			double ac_v1 = ac.getArgumentValue(); double bc_v1 = bc.getArgumentValue();

			a.setArgumentValue(3);
			double a_v2 = a.getArgumentValue(); double b_v2 = b.getArgumentValue();
			double ac_v2 = ac.getArgumentValue(); double bc_v2 = bc.getArgumentValue();

			ac.setArgumentValue(4);
			double a_v3 = a.getArgumentValue(); double b_v3 = b.getArgumentValue();
			double ac_v3 = ac.getArgumentValue(); double bc_v3 = bc.getArgumentValue();

			a.setArgumentName("b");
			String a_n2 = a.getArgumentName(); String b_n2 = b.getArgumentName();
			String ac_n2 = ac.getArgumentName(); String bc_n2 = bc.getArgumentName();

			bool a_s1 = a.checkSyntax(); bool b_s1 = b.checkSyntax();
			String a_m1 = a.getErrorMessage(); String b_m1 = b.getErrorMessage();
			bool ac_s1 = ac.checkSyntax(); bool bc_s1 = bc.checkSyntax();
			String ac_m1 = ac.getErrorMessage(); String bc_m1 = bc.getErrorMessage();

			ac.setArgumentName("c");
			String a_n3 = a.getArgumentName(); String b_n3 = b.getArgumentName();
			String ac_n3 = ac.getArgumentName(); String bc_n3 = bc.getArgumentName();

			bool a_s2 = a.checkSyntax(); bool b_s2 = b.checkSyntax();
			String a_m2 = a.getErrorMessage(); String b_m2 = b.getErrorMessage();
			bool ac_s2 = ac.checkSyntax(); bool bc_s2 = bc.checkSyntax();
			String ac_m2 = ac.getErrorMessage(); String bc_m2 = bc.getErrorMessage();


			StringResources stringResources = StringModel.getStringResources();

			if (a != ac && b != bc
					&& a.getDescription().Equals("Clone")
					&& ac.getDescription().Equals("Clone")
					&& a.getArgumentType() == ac.getArgumentType()
					&& b.getArgumentType() == bc.getArgumentType()
					&& a.getArgumentBodyType() == ac.getArgumentBodyType()
					&& b.getArgumentBodyType() == bc.getArgumentBodyType()
					&& a_n1.Equals(ac_n1)
					&& b_n1.Equals(bc_n1)

					&& a_v1 == 2 && b_v1 == 4
					&& ac_v1 == 2 && bc_v1 == 4

					&& a_v2 == 3 && b_v2 == 6
					&& ac_v2 == 2 && bc_v2 == 4

					&& a_v3 == 3 && b_v3 == 6
					&& ac_v3 == 4 && bc_v3 == 8

					&& a_s1 && !b_s1
					&& a_m1.Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION) && b_m1.Contains(stringResources.INVALID_TOKEN)
					&& ac_s1 && bc_s1
					&& ac_m1.Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION) && bc_m1.Contains(stringResources.ALREADY_CHECKED_NO_ERRORS)
					&& !a_n2.Equals(ac_n2)
					&& b_n2.Equals(bc_n2)

					&& a_s2 && !b_s2
					&& a_m2.Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION) && b_m2.Contains(stringResources.INVALID_TOKEN)
					&& ac_s2 && !bc_s2
					&& ac_m2.Contains(stringResources.NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION) && bc_m2.Contains(stringResources.INVALID_TOKEN)
					&& !a_n3.Equals(ac_n3)
					&& b_n3.Equals(bc_n3)
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0310() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Constant API - cloneThreadSafe()";
			TestCommonTools.consolePrintTestApiStart(310, testDescr);

			Constant a = new Constant("a = 3");
			a.setDescription("Clone");
			Expression e = new Expression("a*a", a);
			Constant ac = a.cloneForThreadSafe();

			String a_n1 = a.getConstantName(); String ac_n1 = ac.getConstantName();
			double a_v1 = a.getConstantValue(); double ac_v1 = ac.getConstantValue();
			a.setConstantName("b");
			a.setConstantValue(4);
			String a_n2 = a.getConstantName(); String ac_n2 = ac.getConstantName();
			double a_v2 = a.getConstantValue(); double ac_v2 = ac.getConstantValue();
			ac.setConstantName("c");
			ac.setConstantValue(5);
			String a_n3 = a.getConstantName(); String ac_n3 = ac.getConstantName();
			double a_v3 = a.getConstantValue(); double ac_v3 = ac.getConstantValue();

			if (a != ac
					&& a.getDescription().Equals("Clone")
					&& ac.getDescription().Equals("Clone")
					&& a_n1.Equals("a") && ac_n1.Equals("a")
					&& a_v1 == 3 && ac_v1 == 3
					&& a_n2.Equals("b") && ac_n2.Equals("a")
					&& a_v2 == 4 && ac_v2 == 3
					&& a_n3.Equals("b") && ac_n3.Equals("c")
					&& a_v3 == 4 && ac_v3 == 5
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0311() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "RecursiveArgument API - cloneThreadSafe()";
			TestCommonTools.consolePrintTestApiStart(311, testDescr);

			Constant c = new Constant("c = 2");
			Constant a = new Constant("a = 2");
			Function g = new Function("g(x,y) = x - y");

			RecursiveArgument f = new RecursiveArgument("fib(n) = fib(n-1)+fib(n-2) + g(c,a)", c, a, g);
			f.addBaseCase(0, 0);
			f.addBaseCase(1, 1);
			f.setDescription("Clone");

			String f_n1 = f.getArgumentName(); double f_v1 = f.getArgumentValue(6);
			RecursiveArgument fc = f.cloneForThreadSafe();
			String fc_n1 = fc.getArgumentName(); double fc_v1 = fc.getArgumentValue(6);
			double f_v2 = f.getArgumentValue(8); double fc_v2 = fc.getArgumentValue(8);
			double f_v3 = f.getArgumentValue(19); double fc_v3 = fc.getArgumentValue(19);

			if (f != fc
					&& f.getDescription().Equals("Clone")
					&& fc.getDescription().Equals("Clone")
					&& f_n1.Equals("fib") && fc_n1.Equals("fib")
					&& f_v1 == 8 && fc_v1 == 8
					&& f_v2 == 21 && fc_v2 == 21
					&& f_v3 == 4181 && fc_v3 == 4181
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0312() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Function API - cloneThreadSafe()";
			TestCommonTools.consolePrintTestApiStart(312, testDescr);

			Constant a = new Constant("a = 0.001");
			Function s = new Function("s(x) = if( abs(x) < a, x, 2*s(x/2)*c(x/2) )", a);
			Function c = new Function("c(x) = if( abs(x) < a, 1, c(x/2)^2-s(x/2)^2 )", a);
			s.addDefinitions(c);
			c.addDefinitions(s);
			s.setDescription("Clone");
			c.setDescription("Clone");
			a.setDescription("Clone");

			double s_v1 = s.calculate(MathConstants.PIBY2); double c_v1 = c.calculate(MathConstants.PIBY2);
			Function sc = s.cloneForThreadSafe();
			Function cc = c.cloneForThreadSafe();
			double sc_v1 = sc.calculate(MathConstants.PIBY2); double cc_v1 = cc.calculate(MathConstants.PIBY2);

			double s_v2 = s.calculate(MathConstants.PI); double c_v2 = c.calculate(MathConstants.PI);
			double sc_v2 = sc.calculate(MathConstants.PI); double cc_v2 = cc.calculate(MathConstants.PI);

			Function sc_c = sc.getFunction("c");
			Function sc_c_s = sc_c.getFunction("s");
			Constant sc_a = sc.getConstant("a");
			Constant sc_c_a = sc_c.getConstant("a");

			Function cc_s = cc.getFunction("s");
			Function cc_s_c = cc_s.getFunction("c");
			Constant cc_a = cc.getConstant("a");
			Constant cc_s_a = cc_s.getConstant("a");

			if (s != sc && c != cc
					&& s_v1 == sc_v1
					&& c_v1 == cc_v1
					&& s_v2 == sc_v2
					&& c_v2 == cc_v2
					&& sc == sc_c_s
					&& cc == cc_s_c
					&& sc_a == sc_c_a
					&& cc_a == cc_s_a
					&& s.getDescription().Equals("Clone")
					&& c.getDescription().Equals("Clone")
					&& a.getDescription().Equals("Clone")
					&& sc.getDescription().Equals("Clone")
					&& cc.getDescription().Equals("Clone")
					&& sc_a.getDescription().Equals("Clone")
					&& cc_a.getDescription().Equals("Clone")
					&& s.getFunctionName().Equals("s")
					&& c.getFunctionName().Equals("c")
					&& a.getConstantName().Equals("a")
					&& sc.getFunctionName().Equals("s")
					&& cc.getFunctionName().Equals("c")
					&& sc_a.getConstantName().Equals("a")
					&& cc_a.getConstantName().Equals("a")
			) testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0313() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "Expression API - cloneThreadSafe()";
			TestCommonTools.consolePrintTestApiStart(313, testDescr);

			Constant a = new Constant("a = 3");
			Argument x = new Argument("x = 2");
			Argument y = new Argument("y = x^a + a^2", x, a);
			Function f = new Function("f(x) = 2*x + a", a);
			Function g = new Function("g(x,y) = f(x) + f(y)", f);
			RecursiveArgument fib = new RecursiveArgument("fib(n) = fib(n-1)+fib(n-2) + a", a);
			fib.addBaseCase(0, 0);
			fib.addBaseCase(1, 1);
			Expression e = new Expression("y+g(2,3) + fib(10) + f(x) + f(a)", g, y, fib, f, x, a);

			double e_v1 = e.calculate();
			Expression ec = e.cloneForThreadSafe();
			double ec_v1 = ec.calculate();

			Argument y1 = ec.getArgument("y");
			Argument x1 = ec.getArgument("x");
			Argument fib1 = ec.getArgument("fib");
			Function g1 = ec.getFunction("g");
			Function f1 = ec.getFunction("f");
			Constant a1 = ec.getConstant("a");

			Function f2 = g1.getFunction("f");
			Constant a2 = fib1.getConstant("a");

			Constant a3 = f1.getConstant("a");
			Argument x2 = y1.getArgument("x");
			Constant a4 = y1.getConstant("a");

			bool s1 = ec.getSyntaxStatus();
			bool p1 = e.getSyntaxStatus();
			a1.setConstantName("b");
			bool s2 = ec.getSyntaxStatus();
			bool p2 = e.getSyntaxStatus();
			a1.setConstantName("c");
			bool s3 = ec.checkSyntax();
			bool p3 = e.checkSyntax();
			a1.setConstantName("a");
			bool s4 = ec.checkSyntax();
			bool p4 = e.checkSyntax();
			bool s5 = ec.getSyntaxStatus();
			bool p5 = e.getSyntaxStatus();

			x1.setArgumentName("z");
			bool s6 = ec.getSyntaxStatus();
			bool p6 = e.getSyntaxStatus();
			bool s7 = ec.checkSyntax();
			bool p7 = e.checkSyntax();
			x1.setArgumentName("x");
			bool s8 = ec.checkSyntax();
			bool p8 = e.checkSyntax();
			bool s9 = ec.getSyntaxStatus();
			bool p9 = e.getSyntaxStatus();
			String n1 = f1.getFunctionName();
			f1.setFunctionName("ff");
			bool s10 = ec.getSyntaxStatus();
			bool p10 = e.getSyntaxStatus();
			bool s11 = ec.checkSyntax();
			bool p11 = e.checkSyntax();
			f1.setFunctionName("f");
			String n2 = f1.getFunctionName();
			bool s12 = ec.checkSyntax();
			bool p12 = e.checkSyntax();
			double e_v2 = e.calculate();
			double ec_v2 = ec.calculate();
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
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0314() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String exprStr = "(2 + 6 - (13 * 24 + 5 / (123 - 364 + 23))) - (2 + 6 - (13 * 24 + 5 / (123 - 364 + 23))) + (2 + 6 - (13 * 24 + 5 / (123 - 364 + 23))) * 345 * ((897 - 323)/ 23)";
			String testDescr = "Expression + CalcStepsRegister + Full Compilation: " + exprStr;
			TestCommonTools.consolePrintTestApiStart(314, testDescr);
			CalcStepsRegister r1 = new CalcStepsRegister();
			CalcStepsRegister r2 = new CalcStepsRegister();
			CalcStepsRegister r3 = new CalcStepsRegister();
			Expression e = new Expression(exprStr);
			double v1 = e.calculate(r1);
			double v2 = e.calculate(r2);
			double v3 = e.calculate(r3);

			if ( v1 == v2
					&& v1 == v3
					&& r1.calcStepRecords.Count == r2.calcStepRecords.Count
					&& r1.calcStepRecords.Count == r3.calcStepRecords.Count
					&& r1.ToString().Equals(r2.ToString())
					&& r1.ToString().Equals(r3.ToString())
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0315() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String exprStr = "f(x,y)+z+(x*y)/z";
			String testDescr = "Expression + CalcStepsRegister + Full Compilation: " + exprStr;
			TestCommonTools.consolePrintTestApiStart(315, testDescr);
			CalcStepsRegister r1 = new CalcStepsRegister();
			CalcStepsRegister r2 = new CalcStepsRegister();
			CalcStepsRegister r3 = new CalcStepsRegister();

			Argument x = new Argument("x", "2*rList(2,2,2,2,2)");
			Argument y = new Argument("y = 2*x", x);
			Argument z = new Argument("z = 3*y/x", x, y);
			Function f = new Function("f(a,b) = a*b");

			Expression e = new Expression(exprStr, x, y, z, f);
			double v1 = e.calculate(r1);
			double v2 = e.calculate(r2);
			double v3 = e.calculate(r3);

			if ( v1 == v2
					&& v1 == v3
					&& r1.calcStepRecords.Count == r2.calcStepRecords.Count
					&& r1.calcStepRecords.Count == r3.calcStepRecords.Count
					&& r1.ToString().Equals(r2.ToString())
					&& r1.ToString().Equals(r3.ToString())
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0316() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String exprStr = "f(a,b) = g(a,b) * a*b";
			String testDescr = "Expression + CalcStepsRegister + Full Compilation: " + exprStr;
			TestCommonTools.consolePrintTestApiStart(316, testDescr);
			CalcStepsRegister r1 = new CalcStepsRegister();
			CalcStepsRegister r2 = new CalcStepsRegister();
			CalcStepsRegister r3 = new CalcStepsRegister();

			Function g = new Function("g(a,b) = a*b");
			Function f = new Function("f(a,b) = g(a,b) * a*b", g);

			f.setArgumentValue(0, 1);
			f.setArgumentValue(1, 1);
			double v1 = f.calculate(r1);
			double v2 = f.calculate(r2);
			double v3 = f.calculate(r3);

			if ( v1 == v2
					&& v1 == v3
					&& r1.calcStepRecords.Count == r2.calcStepRecords.Count
					&& r1.calcStepRecords.Count == r3.calcStepRecords.Count
					&& r1.ToString().Equals(r2.ToString())
					&& r1.ToString().Equals(r3.ToString())
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0317() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String exprStr = "z = 3*y/x";
			String testDescr = "Expression + CalcStepsRegister + Full Compilation: " + exprStr;
			TestCommonTools.consolePrintTestApiStart(317, testDescr);
			CalcStepsRegister r1 = new CalcStepsRegister();
			CalcStepsRegister r2 = new CalcStepsRegister();
			CalcStepsRegister r3 = new CalcStepsRegister();

			Argument x = new Argument("x", "2*rList(2,2,2,2,2)");
			Argument y = new Argument("y = 2*x", x);
			Argument z = new Argument("z = 3*y/x", x, y);

			double v1 = z.getArgumentValue(r1);
			double v2 = z.getArgumentValue(r2);
			double v3 = z.getArgumentValue(r3);

			if ( v1 == v2
					&& v1 == v3
					&& r1.calcStepRecords.Count == r2.calcStepRecords.Count
					&& r1.calcStepRecords.Count == r3.calcStepRecords.Count
					&& r1.ToString().Equals(r2.ToString())
					&& r1.ToString().Equals(r3.ToString())
			) testResult = true;

			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0318() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - French";
			TestCommonTools.consolePrintTestApiStart(318, testDescr);
			StringResources French = StringResources.languageFrench();
			StringModel.setStringResources(French);
			String userLanguage = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.consolePrintln("USER_LANGUAGE = " + userLanguage);
			if (userLanguage.Equals("Français"))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0319() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - German";
			TestCommonTools.consolePrintTestApiStart(319, testDescr);
			StringResources German = StringResources.languageGerman();
			StringModel.setStringResources(German);
			String userLanguage = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.consolePrintln("USER_LANGUAGE = " + userLanguage);
			if (userLanguage.Equals("Deutsch"))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0320() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - Italian";
			TestCommonTools.consolePrintTestApiStart(320, testDescr);
			StringResources Italian = StringResources.languageItalian();
			StringModel.setStringResources(Italian);
			String userLanguage = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.consolePrintln("USER_LANGUAGE = " + userLanguage);
			if (userLanguage.Equals("Italiano"))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0321() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - Polish";
			TestCommonTools.consolePrintTestApiStart(321, testDescr);
			StringResources Polish = StringResources.languagePolish();
			StringModel.setStringResources(Polish);
			String userLanguage = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.consolePrintln("USER_LANGUAGE = " + userLanguage);
			if (userLanguage.Equals("Polski"))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0322() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - Portuguese";
			TestCommonTools.consolePrintTestApiStart(322, testDescr);
			StringResources Portuguese = StringResources.languagePortuguese();
			StringModel.setStringResources(Portuguese);
			String userLanguage = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.consolePrintln("USER_LANGUAGE = " + userLanguage);
			if (userLanguage.Equals("Português"))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0323() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - Spanish";
			TestCommonTools.consolePrintTestApiStart(323, testDescr);
			StringResources Spanish = StringResources.languageSpanish();
			StringModel.setStringResources(Spanish);
			String userLanguage = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.consolePrintln("USER_LANGUAGE = " + userLanguage);
			if (userLanguage.Equals("Español"))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0324() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - English";
			TestCommonTools.consolePrintTestApiStart(324, testDescr);
			StringResources English = StringResources.languageEnglish();
			StringModel.setStringResources(English);
			String userLanguage = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.consolePrintln("USER_LANGUAGE = " + userLanguage);
			if (userLanguage.Equals("English"))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0325() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(String) - English";
			TestCommonTools.consolePrintTestApiStart(325, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage("en");
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageEnglish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0326() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(String) - French";
			TestCommonTools.consolePrintTestApiStart(326, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage("fr");
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageFrench().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0327() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(String) - German";
			TestCommonTools.consolePrintTestApiStart(327, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage("de");
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageGerman().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0328() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(String) - Italian";
			TestCommonTools.consolePrintTestApiStart(328, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage("it");
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageItalian().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0329() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(String) - Polish";
			TestCommonTools.consolePrintTestApiStart(329, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage("pl");
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languagePolish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0330() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(String) - Portuguese";
			TestCommonTools.consolePrintTestApiStart(330, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage("pt");
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languagePortuguese().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0331() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(String) - Spanish";
			TestCommonTools.consolePrintTestApiStart(331, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage("es");
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageSpanish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0332() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(String) - Not supported";
			TestCommonTools.consolePrintTestApiStart(332, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage("xyz");
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageEnglish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0333() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - UK";
			TestCommonTools.consolePrintTestApiStart(333, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("en-GB"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageEnglish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0334() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - US";
			TestCommonTools.consolePrintTestApiStart(334, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("en-US"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageEnglish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0335() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - ENGLISH";
			TestCommonTools.consolePrintTestApiStart(335, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("en"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageEnglish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0336() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - CANADA";
			TestCommonTools.consolePrintTestApiStart(336, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("en-CA"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageEnglish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0337() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - FRENCH";
			TestCommonTools.consolePrintTestApiStart(337, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("fr"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageFrench().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0338() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - FRANCE";
			TestCommonTools.consolePrintTestApiStart(338, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("fr-FR"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageFrench().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0339() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - CANADA_FRENCH";
			TestCommonTools.consolePrintTestApiStart(339, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("fr-CA"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageFrench().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0340() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - GERMAN";
			TestCommonTools.consolePrintTestApiStart(340, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("de"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageGerman().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0341() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - GERMANY";
			TestCommonTools.consolePrintTestApiStart(341, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("de-DE"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageGerman().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0342() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - ITALIAN";
			TestCommonTools.consolePrintTestApiStart(342, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("it"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageItalian().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0343() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - ITALY";
			TestCommonTools.consolePrintTestApiStart(343, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("it-IT"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageItalian().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0344() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - pl-PL";
			TestCommonTools.consolePrintTestApiStart(344, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("pl-PL"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languagePolish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0345() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - pt-PT";
			TestCommonTools.consolePrintTestApiStart(345, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("pt-PT"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languagePortuguese().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0346() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - pt-BR";
			TestCommonTools.consolePrintTestApiStart(346, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("pt-BR"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languagePortuguese().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0347() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - es-ES";
			TestCommonTools.consolePrintTestApiStart(347, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("es-ES"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageSpanish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0348() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - es-AR";
			TestCommonTools.consolePrintTestApiStart(348, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("es-AR"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageSpanish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0349() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - no-NO";
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("no-NO"));
			TestCommonTools.consolePrintTestApiStart(349, testDescr);
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageEnglish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0350() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser - enableSelectBestMatchingLanguage + checkIfSelectBestMatchingLanguage";
			TestCommonTools.consolePrintTestApiStart(350, testDescr);
			mXparser.enableSelectBestMatchingLanguage();
			if (mXparser.checkIfSelectBestMatchingLanguage())
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0351() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser - disableSelectBestMatchingLanguage + checkIfSelectBestMatchingLanguage";
			TestCommonTools.consolePrintTestApiStart(351, testDescr);
			mXparser.disableSelectBestMatchingLanguage();
			if (!mXparser.checkIfSelectBestMatchingLanguage())
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0352() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser - enableSelectBestMatchingLanguage + disableSelectBestMatchingLanguage + enableSelectBestMatchingLanguage";
			TestCommonTools.consolePrintTestApiStart(352, testDescr);
			mXparser.enableSelectBestMatchingLanguage();
			String lang1 = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.disableSelectBestMatchingLanguage();
			mXparser.enableSelectBestMatchingLanguage();
			String lang2 = StringModel.getStringResources().USER_LANGUAGE;
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("no-NO"));
			mXparser.consolePrintln("USER_LANGUAGE #1 = " + lang1 + ", USER_LANGUAGE #2 = " + lang2);
			if (lang1.Equals(lang2))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0353() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser - disableSelectBestMatchingLanguage + enableSelectBestMatchingLanguage + disableSelectBestMatchingLanguage";
			TestCommonTools.consolePrintTestApiStart(352, testDescr);
			mXparser.disableSelectBestMatchingLanguage();
			String lang1 = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.enableSelectBestMatchingLanguage();
			mXparser.disableSelectBestMatchingLanguage();
			String lang2 = StringModel.getStringResources().USER_LANGUAGE;
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("no-NO"));
			mXparser.consolePrintln("USER_LANGUAGE #1 = " + lang1 + ", USER_LANGUAGE #2 = " + lang2);
			mXparser.consolePrintln();
			if (lang1.Equals(lang2) && lang1.Equals(StringResources.languageEnglish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0354() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser - changeLanguageTo(String) - pl";
			TestCommonTools.consolePrintTestApiStart(354, testDescr);
			mXparser.changeLanguageTo("pl");
			StringResources lang = StringModel.getStringResources();
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languagePolish().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0355() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser - changeLanguageTo(Locale) - pt-PT";
			TestCommonTools.consolePrintTestApiStart(355, testDescr);
			mXparser.changeLanguageTo(new CultureInfo("pt-PT"));
			StringResources lang = StringModel.getStringResources();
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languagePortuguese().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0356() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser - disableSelectBestMatchingLanguage + changeLanguageToBestMatching";
			TestCommonTools.consolePrintTestApiStart(356, testDescr);
			String osLang = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
			bool isSupportedLanguage = osLang.Equals("fr") || osLang.Equals("de") || osLang.Equals("it") || osLang.Equals("pl")  || osLang.Equals("pt") || osLang.Equals("es");
			mXparser.disableSelectBestMatchingLanguage();
			mXparser.changeLanguageToBestMatching();
			String userLang = StringModel.getStringResources().USER_LANGUAGE;
			String englishLang = StringResources.languageEnglish().USER_LANGUAGE;
			mXparser.consolePrintln("OS_LANGUAGE = " + osLang);
			mXparser.consolePrintln("USER_LANGUAGE = " + userLang);
			if (isSupportedLanguage && !userLang.Equals(englishLang))
				testResult = true;
			if (!isSupportedLanguage && userLang.Equals(englishLang))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
        [TestMethod]
        public void testApi0357() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "mXparser - getHelpAsMarkdownTable + case of wrongly escaping pipe in some MD engines |/\\|";
			TestCommonTools.consolePrintTestApiStart(357, testDescr);
			String helpString1 = mXparser.getHelpAsMarkdownTable();
			String helpString2 = mXparser.getHelpAsMarkdownTable("");
			String helpString3 = mXparser.getHelpAsMarkdownTable(true, true, "caption");
			String helpString4 = mXparser.getHelpAsMarkdownTable("", true, true, "caption");
			if (!helpString1.Contains("\\\\ |") && helpString1.Contains("\\\\|"))
				testResult = false;
			if (!helpString2.Contains("\\\\ |") && helpString2.Contains("\\\\|"))
				testResult = false;
			if (!helpString3.Contains("\\\\ |") && helpString3.Contains("\\\\|"))
				testResult = false;
			if (!helpString4.Contains("\\\\ |") && helpString4.Contains("\\\\|"))
				testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0358() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Bitwise NAND translations";
			TestCommonTools.consolePrintTestApiStart(358, testDescr);
			String en = StringResources.languageEnglish().BITWISE_OPERATOR_NAND;
			String fr = StringResources.languageFrench().BITWISE_OPERATOR_NAND;
			String de = StringResources.languageGerman().BITWISE_OPERATOR_NAND;
			String it = StringResources.languageItalian().BITWISE_OPERATOR_NAND;
			String pl = StringResources.languagePolish().BITWISE_OPERATOR_NAND;
			String pt = StringResources.languagePortuguese().BITWISE_OPERATOR_NAND;
			String es = StringResources.languageSpanish().BITWISE_OPERATOR_NAND;
			String zh = StringResources.languageChinese().BITWISE_OPERATOR_NAND;
			if (en.Equals(fr)) testResult = false;
			if (en.Equals(de)) testResult = false;
			if (en.Equals(it)) testResult = false;
			if (en.Equals(pl)) testResult = false;
			if (en.Equals(pt)) testResult = false;
			if (en.Equals(es)) testResult = false;
			if (en.Equals(zh)) testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0359() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Bitwise NOR translations";
			TestCommonTools.consolePrintTestApiStart(359, testDescr);
			String en = StringResources.languageEnglish().BITWISE_OPERATOR_NOR;
			String fr = StringResources.languageFrench().BITWISE_OPERATOR_NOR;
			String de = StringResources.languageGerman().BITWISE_OPERATOR_NOR;
			String it = StringResources.languageItalian().BITWISE_OPERATOR_NOR;
			String pl = StringResources.languagePolish().BITWISE_OPERATOR_NOR;
			String pt = StringResources.languagePortuguese().BITWISE_OPERATOR_NOR;
			String es = StringResources.languageSpanish().BITWISE_OPERATOR_NOR;
			String zh = StringResources.languageChinese().BITWISE_OPERATOR_NOR;
			if (en.Equals(fr)) testResult = false;
			if (en.Equals(de)) testResult = false;
			if (en.Equals(it)) testResult = false;
			if (en.Equals(pl)) testResult = false;
			if (en.Equals(pt)) testResult = false;
			if (en.Equals(es)) testResult = false;
			if (en.Equals(zh)) testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0360() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Bitwise XNOR translations";
			TestCommonTools.consolePrintTestApiStart(360, testDescr);
			String en = StringResources.languageEnglish().BITWISE_OPERATOR_XNOR;
			String fr = StringResources.languageFrench().BITWISE_OPERATOR_XNOR;
			String de = StringResources.languageGerman().BITWISE_OPERATOR_XNOR;
			String it = StringResources.languageItalian().BITWISE_OPERATOR_XNOR;
			String pl = StringResources.languagePolish().BITWISE_OPERATOR_XNOR;
			String pt = StringResources.languagePortuguese().BITWISE_OPERATOR_XNOR;
			String es = StringResources.languageSpanish().BITWISE_OPERATOR_XNOR;
			String zh = StringResources.languageChinese().BITWISE_OPERATOR_XNOR;
			if (en.Equals(fr)) testResult = false;
			if (en.Equals(de)) testResult = false;
			if (en.Equals(it)) testResult = false;
			if (en.Equals(pl)) testResult = false;
			if (en.Equals(pt)) testResult = false;
			if (en.Equals(es)) testResult = false;
			if (en.Equals(zh)) testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0361() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "Integer division translations";
			TestCommonTools.consolePrintTestApiStart(361, testDescr);
			String en = StringResources.languageEnglish().OPERATOR_DIVIDE_QUOTIENT;
			String fr = StringResources.languageFrench().OPERATOR_DIVIDE_QUOTIENT;
			String de = StringResources.languageGerman().OPERATOR_DIVIDE_QUOTIENT;
			String it = StringResources.languageItalian().OPERATOR_DIVIDE_QUOTIENT;
			String pl = StringResources.languagePolish().OPERATOR_DIVIDE_QUOTIENT;
			String pt = StringResources.languagePortuguese().OPERATOR_DIVIDE_QUOTIENT;
			String es = StringResources.languageSpanish().OPERATOR_DIVIDE_QUOTIENT;
			String zh = StringResources.languageChinese().OPERATOR_DIVIDE_QUOTIENT;
			if (en.Equals(fr)) testResult = false;
			if (en.Equals(de)) testResult = false;
			if (en.Equals(it)) testResult = false;
			if (en.Equals(pl)) testResult = false;
			if (en.Equals(pt)) testResult = false;
			if (en.Equals(es)) testResult = false;
			if (en.Equals(zh)) testResult = false;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0362() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "String Resources & Help test: Bitwise NAND";
			TestCommonTools.consolePrintTestApiStart(362, testDescr);
			String helpStr = mXparser.getHelpAsCsv("@~&");

			if (!helpStr.Contains(BitwiseOperator.NAND_STR)) testResult = false;
			if (!helpStr.Contains(BitwiseOperator.NAND_SINCE)) testResult = false;
			if (!helpStr.Contains(BitwiseOperator.NAND_SYN)) testResult = false;

			StringResources sr = StringModel.getStringResources();
			if (!helpStr.Contains(sr.BITWISE_OPERATOR)) testResult = false;
			if (!helpStr.Contains(sr.BITWISE_OPERATOR_NAND)) testResult = false;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0363() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "String Resources & Help test: Bitwise NOR";
			TestCommonTools.consolePrintTestApiStart(363, testDescr);
			String helpStr = mXparser.getHelpAsCsv("@~|");

			if (!helpStr.Contains(BitwiseOperator.NOR_STR)) testResult = false;
			if (!helpStr.Contains(BitwiseOperator.NOR_SINCE)) testResult = false;
			if (!helpStr.Contains(BitwiseOperator.NOR_SYN)) testResult = false;

			StringResources sr = StringModel.getStringResources();
			if (!helpStr.Contains(sr.BITWISE_OPERATOR)) testResult = false;
			if (!helpStr.Contains(sr.BITWISE_OPERATOR_NOR)) testResult = false;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0364() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "String Resources & Help test: Bitwise XNOR";
			TestCommonTools.consolePrintTestApiStart(364, testDescr);
			String helpStr = mXparser.getHelpAsCsv("@~^");

			if (!helpStr.Contains(BitwiseOperator.XNOR_STR)) testResult = false;
			if (!helpStr.Contains(BitwiseOperator.XNOR_SINCE)) testResult = false;
			if (!helpStr.Contains(BitwiseOperator.XNOR_SYN)) testResult = false;

			StringResources sr = StringModel.getStringResources();
			if (!helpStr.Contains(sr.BITWISE_OPERATOR)) testResult = false;
			if (!helpStr.Contains(sr.BITWISE_OPERATOR_XNOR)) testResult = false;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0365() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "String Resources & Help test: Integer division";
			TestCommonTools.consolePrintTestApiStart(365, testDescr);
			String helpStr = mXparser.getHelpAsCsv("\\");

			if (!helpStr.Contains(Operator.DIVIDE_QUOTIENT_STR)) testResult = false;
			if (!helpStr.Contains(Operator.DIVIDE_QUOTIENT_SINCE)) testResult = false;
			if (!helpStr.Contains(Operator.DIVIDE_QUOTIENT_SYN)) testResult = false;

			StringResources sr = StringModel.getStringResources();
			if (!helpStr.Contains(sr.OPERATOR)) testResult = false;
			if (!helpStr.Contains(sr.OPERATOR_DIVIDE_QUOTIENT)) testResult = false;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0366() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = true;
			String testDescr = "String Resources & Help test: division central & east europe";
			TestCommonTools.consolePrintTestApiStart(366, testDescr);
			String helpStr = mXparser.getHelpAsCsv(":");

			if (!helpStr.Contains(Operator.DIVIDE_EUROPE_STR)) testResult = false;
			if (!helpStr.Contains(Operator.DIVIDE_SINCE_EUROPE)) testResult = false;
			if (!helpStr.Contains(Operator.DIVIDE_EUROPE_SYN)) testResult = false;

			StringResources sr = StringModel.getStringResources();
			if (!helpStr.Contains(sr.OPERATOR)) testResult = false;
			if (!helpStr.Contains(sr.OPERATOR_DIVIDE)) testResult = false;

			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0367() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "disable / enable / check if Special Cases";
			TestCommonTools.consolePrintTestApiStart(367, testDescr);
			bool specialCases0 = mXparser.checkIfSpecialCases();
			mXparser.disableSpecialCases();
			bool specialCases1 = mXparser.checkIfSpecialCases();
			mXparser.setSpecialCases(false);
			bool specialCases2 = mXparser.checkIfSpecialCases();
			mXparser.enableSpecialCases();
			bool specialCases3 = mXparser.checkIfSpecialCases();
			mXparser.setSpecialCases(true);
			bool specialCases4 = mXparser.checkIfSpecialCases();
			mXparser.setSpecialCases(false);
			bool specialCases5 = mXparser.checkIfSpecialCases();

			if (specialCases0 && !specialCases1 && !specialCases2 && specialCases3 && specialCases4 && !specialCases5)
				testResult = true;

			Assert.IsTrue(testResult);
		}
		[TestMethod]
		public void testApi0368() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - Chinese";
			TestCommonTools.consolePrintTestApiStart(368, testDescr);
			StringResources Chinese = StringResources.languageChinese();
			StringModel.setStringResources(Chinese);
			String userLanguage = StringModel.getStringResources().USER_LANGUAGE;
			mXparser.consolePrintln("USER_LANGUAGE = " + userLanguage);
			if (userLanguage.Equals("中文"))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}

		[TestMethod]
		public void testApi0369() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(String) - Chinese";
			TestCommonTools.consolePrintTestApiStart(369, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage("zh");
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageChinese().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0370() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "StringResources - BestMatchingLanguage(Locale) - zh-CN";
			TestCommonTools.consolePrintTestApiStart(370, testDescr);
			StringResources lang = StringResources.bestMatchingLanguage(new CultureInfo("zh-CN"));
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageChinese().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0371() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser - changeLanguageTo(String) - zh";
			TestCommonTools.consolePrintTestApiStart(371, testDescr);
			mXparser.changeLanguageTo("zh");
			StringResources lang = StringModel.getStringResources();
			mXparser.consolePrintln("USER_LANGUAGE = " + lang.USER_LANGUAGE);
			if (lang.USER_LANGUAGE.Equals(StringResources.languageChinese().USER_LANGUAGE))
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
		[TestMethod]
		public void testApi0372() {
			TestCommonTools.testApiSettingsInit();
			bool testResult = false;
			String testDescr = "mXparser - warmUpBeforeConcurrentUse()";
			TestCommonTools.consolePrintTestApiStart(372, testDescr);
			bool isWarmedUpFalse = mXparser.checkIfWarmedUpBeforeConcurrentUse();
			bool isWarmedUp = mXparser.warmUpBeforeConcurrentUse();
			bool isWarmedUpTrue = mXparser.checkIfWarmedUpBeforeConcurrentUse();
			if (!isWarmedUpFalse && isWarmedUp && isWarmedUpTrue)
				testResult = true;
			TestCommonTools.consolePrintTestApiEnd(testResult);
			Assert.IsTrue(testResult);
			StringModel.setDefaultStringResources();
		}
        private sealed class RecoveringArgumentSource : ArgumentExtension {
            internal double value = 2;
            internal int failureKind;
            public double getArgumentValue() {
                int failure = failureKind;
                failureKind = 0;
                if (failure == 1) throw new InvalidOperationException("planned callback failure");
                if (failure == 2) throw new ApplicationException("planned callback failure");
                return value;
            }
            public ArgumentExtension clone() {
                return new RecoveringArgumentSource { value = value, failureKind = failureKind };
            }
        }
        private sealed class NestedRecoverySource : ArgumentExtension {
            private readonly Expression expression;
            internal NestedRecoverySource(Expression expression) { this.expression = expression; }
            public double getArgumentValue() { return expression.calculate(); }
            public ArgumentExtension clone() { return new NestedRecoverySource(expression.cloneForThreadSafe()); }
        }
        [TestMethod]
        public void testApi0373() {
            TestCommonTools.testApiSettingsInit();
            TestCommonTools.consolePrintTestApiStart(373, "Repeated calculation after callback exceptions");
            foreach (bool compiled in new[] { false, true }) {
                foreach (int failureKind in new[] { 1, 2 }) {
                    foreach (bool registerSteps in new[] { false, true }) {
                        RecoveringArgumentSource source = new RecoveringArgumentSource();
                        Expression expression = new Expression("recoveringValue+1", new Argument("recoveringValue", source));
                        if (compiled) Assert.AreEqual(3.0, expression.calculate());
                        source.failureKind = failureKind;
                        Assert.IsTrue(Double.IsNaN(expression.calculate(registerSteps ? new CalcStepsRegister() : null)));
                        Assert.IsTrue(expression.getErrorMessage().Contains("planned callback failure"));
                        foreach (double nextValue in new[] { 5.0, 8.0, 11.0 }) {
                            source.value = nextValue;
                            Assert.AreEqual(nextValue + 1, expression.calculate(registerSteps ? new CalcStepsRegister() : null));
                        }
                        source.failureKind = failureKind;
                        Assert.IsTrue(Double.IsNaN(expression.calculate()));
                        foreach (double nextValue in new[] { 14.0, 17.0, 20.0 }) {
                            source.value = nextValue;
                            Assert.AreEqual(nextValue + 1, expression.calculate());
                        }
                    }
                }
            }
            RecoveringArgumentSource originalSource = new RecoveringArgumentSource();
            Argument baseValue = new Argument("baseValue", 1);
            Expression original = new Expression("recoveringValue+baseValue", new Argument("recoveringValue", originalSource), baseValue);
            Assert.AreEqual(3.0, original.calculate());
            Expression copy = original.cloneForThreadSafe();
            originalSource.failureKind = 1;
            Assert.IsTrue(Double.IsNaN(original.calculate()));
            copy.getArgument("baseValue").setArgumentValue(5);
            Assert.AreEqual(7.0, copy.calculate());
            baseValue.setArgumentValue(8);
            originalSource.value = 3;
            Assert.AreEqual(11.0, original.calculate());
            baseValue.setArgumentValue(9);
            originalSource.value = 4;
            Assert.AreEqual(13.0, original.calculate());
            copy.getArgument("baseValue").setArgumentValue(10);
            Assert.AreEqual(12.0, copy.calculate());
            RecoveringArgumentSource innerSource = new RecoveringArgumentSource();
            Expression inner = new Expression("recoveringValue+1", new Argument("recoveringValue", innerSource));
            Expression outer = new Expression("nestedValue*2", new Argument("nestedValue", new NestedRecoverySource(inner)));
            innerSource.failureKind = 1;
            Assert.IsTrue(Double.IsNaN(outer.calculate()));
            innerSource.value = 5;
            Assert.AreEqual(12.0, outer.calculate());
            innerSource.value = 8;
            Assert.AreEqual(18.0, outer.calculate());
            TestCommonTools.consolePrintTestApiEnd(true);
        }
        [TestMethod]
        public void testApi0374() {
            TestCommonTools.testApiSettingsInit();
            TestCommonTools.consolePrintTestApiStart(374, "Gamma recurrence without representable progress");
            Func<double, double, double>[] regularized = {
                SpecialFunctions.regularizedGammaLowerP, SpecialFunctions.regularizedGammaUpperQ
            };
            for (int kind = 0; kind < regularized.Length; kind++) {
                foreach (double shape in new[] { Double.NegativeInfinity, -Double.MaxValue, -18014398509481984.0 }) {
                    Assert.AreEqual(shape, shape + 1);
                    foreach (double value in new[] { 1.0, 2.0, -1.0, Double.NaN })
                        Assert.IsTrue(Double.IsNaN(regularized[kind](shape, value)));
                    foreach (double value in new[] { 0.0, -0.0, BinaryRelations.DEFAULT_COMPARISON_EPSILON / 2, -BinaryRelations.DEFAULT_COMPARISON_EPSILON / 2 })
                        Assert.AreEqual((double)kind, regularized[kind](shape, value));
                }
                Assert.IsTrue(Double.IsNaN(regularized[kind](Double.NaN, 0)));
            }
            Assert.IsTrue(Double.IsNaN(SpecialFunctions.incompleteGammaLower(Double.NegativeInfinity, 2)));
            Assert.IsTrue(Double.IsNaN(SpecialFunctions.incompleteGammaUpper(Double.NegativeInfinity, 2)));
            foreach (String name in new[] { "GammaL", "GammaU", "GammaRegL", "GammaRegU", "GammaP", "GammaQ" }) {
                double expected = name == "GammaU" || name == "GammaRegU" || name == "GammaQ"
                    ? 0.1353352832366127 : 0.8646647167633873;
                foreach (bool compiled in new[] { false, true }) {
                    Argument shape = new Argument("shape", 1);
                    Expression expression = new Expression(name + "(shape,2)", shape);
                    Assert.IsTrue(expression.checkSyntax());
                    if (compiled) Assert.AreEqual(expected, expression.calculate(), 1e-14);
                    for (int reuse = 0; reuse < 2; reuse++) {
                        shape.setArgumentValue(Double.NegativeInfinity);
                        Assert.IsTrue(Double.IsNaN(expression.calculate()));
                        shape.setArgumentValue(1);
                        Assert.AreEqual(expected, expression.calculate(), 1e-14);
                    }
                }
            }
            TestCommonTools.consolePrintTestApiEnd(true);
        }
		public static String cleanMarkdownBackslash(String str) {
			return str.Replace("\\\\", "").Replace("\\|", "");
		}
		public static bool testCanonicalString(String expStr, String expResStr, params String[] elements) {
            mXparser.consolePrintln();
            mXparser.consolePrintln("------ expStr = " + expStr);
            mXparser.consolePrintln("------ expResStr = " + expResStr);
            Expression e = new Expression(expStr);
			if (elements != null)
				if (elements.Length > 0)
					foreach (String str in elements)
						e.addArguments(new Argument(str, 0));
            String canExprStr = e.getCanonicalExpressionString();
            mXparser.consolePrintln("------ canExprStr = " + canExprStr);
            return expResStr.Equals(canExprStr);
		}
    
        [TestMethod]
        public void testApi0375() {
            TestCommonTools.testApiSettingsInit();
            TestCommonTools.consolePrintTestApiStart(375, "Function setFunction restores recursive self without duplicate registration");
            foreach (bool variadic in new[] { false, true })
                foreach (bool suppliedSelf in new[] { false, true }) {
                    Function function = new Function("old(t)=t+1");
                    foreach (String name in new[] { "f", "g" }) {
                        String definition = variadic
                            ? name + "(...)=if(par(1)>0,par(1)*" + name + "(par(1)-1),1)"
                            : name + "(t)=if(t>0,t*" + name + "(t-1),1)";
                        function.setFunction(definition, suppliedSelf
                            ? new PrimitiveElement[] { function } : new PrimitiveElement[0]);
                        Assert.IsTrue(function.getFunction(name) == function);
                        Assert.IsTrue(function.checkSyntax());
                        Assert.AreEqual(120.0, function.calculate(5.0));
                        Assert.AreEqual(6.0, function.calculate(3.0));
                    }
                    function.setFunction("h(t)=t+2");
                    Assert.IsTrue(function.getFunction("h") == function);
                    Assert.AreEqual(7.0, function.calculate(5.0));
                }
            TestCommonTools.consolePrintTestApiEnd(true);
        }

    [TestMethod]
    public void testApi0376() {
        TestCommonTools.testApiSettingsInit();
        TestCommonTools.consolePrintTestApiStart(376, "Other numeral base conversion from int and double digit parameters");
        foreach (int baseValue in new int[] {2, 3, 8, 10, 16, 36}) {
            double expected = baseValue * baseValue + 1;
            Assert.AreEqual(expected, mXparser.convOthBase2Decimal(baseValue, 1, 0, 1));
            Assert.AreEqual(expected, mXparser.convOthBase2Decimal((double)baseValue, 1.0, 0.0, 1.0));
            Assert.AreEqual(expected, mXparser.convOthBase2Decimal(baseValue, new int[] {1, 0, 1}));
            Assert.AreEqual(expected, mXparser.convOthBase2Decimal((double)baseValue, new double[] {1.0, 0.0, 1.0}));
        }
        Assert.AreEqual(250.0, mXparser.convOthBase2Decimal(16, 15, 10));
        Assert.AreEqual(250.0, mXparser.convOthBase2Decimal(16.0, 15.0, 10.0));
        Assert.AreEqual(123.0, mXparser.convOthBase2Decimal(10, 0, 1, 2, 3));
        Assert.AreEqual(123.0, mXparser.convOthBase2Decimal(10.0, 0.0, 1.0, 2.0, 3.0));
        Assert.AreEqual(3.0, mXparser.convOthBase2Decimal(1, 1, 1, 1));
        Assert.AreEqual(3.0, mXparser.convOthBase2Decimal(1.0, 1.0, 1.0, 1.0));
        Assert.AreEqual(0.0, mXparser.convOthBase2Decimal(1, new int[0]));
        Assert.AreEqual(0.0, mXparser.convOthBase2Decimal(1.0, new double[0]));
        Assert.AreEqual(5.0, mXparser.convOthBase2Decimal(2.9, 1.9, 0.2, 1.8));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(2, new int[0])));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(2.0, new double[0])));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(2, (int[])null)));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(2.0, (double[])null)));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(2, 1, 2)));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(2.0, 1.0, 2.0)));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(1, 1, 0)));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(1.0, 1.0, 0.0)));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(0, 1)));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(0.0, 1.0)));
        Assert.IsTrue(Double.IsNaN(mXparser.convOthBase2Decimal(2.0, Double.NaN)));
        TestCommonTools.consolePrintTestApiEnd(true);
    }
    // LaTeX API IDs 0388-0422 are reserved for matching Java/C#/C++ scenarios.

    private static List<KeyWord> latexKeywords() { return mXparser.getKeyWords(); }

    private static Expression latexExpression(String source) {
        Expression e = new Expression(source);
        if (source.Equals("a(b+c)")) e.addArguments(new Argument("a"));
        if (source.Equals("[my_unit]")) e.addConstants(new Constant("[my_unit]", 1));
        return e;
    }
    private static String latexExport(String source) {
        String text = LaTeX.exportExpression(latexExpression(source));
        return text;
    }
    private static long latexTokenKey(int type, int id) { return ((long)type << 32) | (id & 0xffffffffL); }
    [TestMethod]
    public void testApi0388() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: public token inventory and equivalent square root rules";
        TestCommonTools.consolePrintTestApiStart(388, testDescr);
        List<KeyWord> keywords = latexKeywords();
        HashSet<long> actual = new HashSet<long>();
        foreach (KeyWord kw in keywords) actual.Add(latexTokenKey(kw.wordTypeId, kw.wordId));
        // The two additional UDF-context keys are not in the public ordinary-expression vocabulary.
        Assert.AreEqual(530, keywords.Count);
        Assert.AreEqual(415, actual.Count);
        Assert.AreEqual(latexExport("sqrt(x+1)"), latexExport("√(x+1)"));
        Assert.AreEqual("\\sqrt[{3}]{x}", latexExport("root(3,x)"));
        Assert.AreEqual("\\sqrt[3]{x}", latexExport("∛x"));
        Assert.AreEqual("\\sqrt[{4}]{x}", latexExport("root(4,x)"));
        Assert.AreEqual("\\sqrt[4]{x}", latexExport("∜x"));
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    private static String latexCalculusArguments(int id, int count) {
        if (id == CalculusOperator.INT_ID || id == CalculusOperator.SOLVE_ID) return "f(x),x,a,b";
        if (id == CalculusOperator.DERN_ID) return count == 3 ? "f(x),n,x" : "f(x),n,x,eps,m";
        if (id == CalculusOperator.DER_ID || id == CalculusOperator.DER_LEFT_ID || id == CalculusOperator.DER_RIGHT_ID)
            return count == 2 ? "f(x),x" : count == 3 ? "f(x),x,p" : count == 4 ? "f(x),x,eps,m" : "f(x),x,p,eps,m";
        if (id == CalculusOperator.FORW_DIFF_ID || id == CalculusOperator.BACKW_DIFF_ID) return count == 2 ? "f(x),x" : "f(x),x,h";
        return count == 4 ? "i,a,b,f(i)" : "i,a,b,f(i),h";
    }
    private static int[] latexCalculusArities(int id) {
        if (id == CalculusOperator.INT_ID || id == CalculusOperator.SOLVE_ID) return new int[]{4};
        if (id == CalculusOperator.DERN_ID) return new int[]{3, 5};
        if (id == CalculusOperator.DER_ID || id == CalculusOperator.DER_LEFT_ID || id == CalculusOperator.DER_RIGHT_ID) return new int[]{2, 3, 4, 5};
        if (id == CalculusOperator.FORW_DIFF_ID || id == CalculusOperator.BACKW_DIFF_ID) return new int[]{2, 3};
        return new int[]{4, 5};
    }
    private static String latexAliasInput(KeyWord kw) {
        int t = kw.wordTypeId, id = kw.wordId;
        String w = kw.wordString;
        if (t == ParserSymbol.NUMBER_TYPE_ID) return "2.10";
        if (t == ParserSymbol.TYPE_ID) return id == ParserSymbol.BLANK_ID ? " " : id == ParserSymbol.COMMA_ID ? "f(a" + w + "b)" : "(a)";
        if (t == Function1Arg.TYPE_ID) return w + "(x)";
        if (t == Function2Arg.TYPE_ID) return w + "(a,b)";
        if (t == Function3Arg.TYPE_ID) return w + "(a,b,c)";
        if (t == FunctionVariadic.TYPE_ID) return w + (id == FunctionVariadic.IFF_ID ? "(a,b,c,x)" : "(a,b,c)");
        if (t == CalculusOperator.TYPE_ID) return w + "(" + latexCalculusArguments(id, latexCalculusArities(id)[0]) + ")";
        Token token = new Token(); token.tokenTypeId = t; token.tokenId = id;
        if (token.isUnaryLeftOperator()) return w + "a";
        if (token.isUnaryRightOperator()) return "a" + w;
        if (token.isBinaryOperator()) return "a" + w + "b";
        return w;
    }
    [TestMethod]
    public void testApi0389() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: builtin aliases and calculus arity variants";
        TestCommonTools.consolePrintTestApiStart(389, testDescr);
        Dictionary<long, String> canonical = new Dictionary<long, String>();
        foreach (KeyWord kw in latexKeywords()) {
            long key = latexTokenKey(kw.wordTypeId, kw.wordId);
            String input = latexAliasInput(kw);
            if (!canonical.ContainsKey(key)) canonical[key] = input;
            String reference = canonical[key];
            String scenario = "Alias " + kw.wordTypeId + ":" + kw.wordId + " " + kw.wordString;
            String actual = latexExport(input), expected = latexExport(reference);
            Assert.AreEqual(expected, actual, scenario);
            Assert.IsFalse(actual.Contains("@+"), scenario);
            Assert.IsFalse(actual.Contains("@-"), scenario);
            if (kw.wordTypeId == CalculusOperator.TYPE_ID) {
                foreach (int count in latexCalculusArities(kw.wordId)) {
                    String variant = kw.wordString + "(" + latexCalculusArguments(kw.wordId, count) + ")";
                    Assert.AreEqual(latexCalculusExpected(kw.wordId, count), latexExport(variant), "Calculus arity " + variant);
                }
            }
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    private static String latexCalculusExpected(int id, int count) {
        if (id == CalculusOperator.INT_ID) return "\\int_a^bf(x)\\,\\mathrm{d}x";
        if (id == CalculusOperator.SOLVE_ID) return "\\operatorname{root}_{x\\in[a,b]}(f(x)=0)";
        if (id == CalculusOperator.DERN_ID) return "\\frac{\\mathrm d^{n}}{\\mathrm d x^{n}}[f(x)]";
        if (id == CalculusOperator.DER_ID || id == CalculusOperator.DER_LEFT_ID || id == CalculusOperator.DER_RIGHT_ID) {
            String derivative = id == CalculusOperator.DER_ID ? "\\frac{\\mathrm d}{\\mathrm d x}[f(x)]"
                    : "D_x^" + (id == CalculusOperator.DER_LEFT_ID ? "-" : "+") + "[f(x)]";
            return count == 3 || count == 5 ? "\\left." + derivative + "\\right\\rvert_{x=p}" : derivative;
        }
        if (id == CalculusOperator.FORW_DIFF_ID || id == CalculusOperator.BACKW_DIFF_ID)
            return (id == CalculusOperator.FORW_DIFF_ID ? "\\Delta" : "\\nabla") + "_{x," + (count == 2 ? "1" : "h") + "}[f(x)]";
        String range = count == 4 ? "_{i=a}^{b}" : "_{\\substack{i=a+k\\cdot h\\\\k\\in\\mathbb Z,\\;0\\le k\\le\\frac{b-a}{h}}}";
        if (id == CalculusOperator.SUM_ID) return "\\sum" + range + "f(i)";
        if (id == CalculusOperator.PROD_ID) return "\\prod" + range + "f(i)";
        if (id == CalculusOperator.MIN_ID) return "\\min" + range + "f(i)";
        if (id == CalculusOperator.MAX_ID) return "\\max" + range + "f(i)";
        String statistic = id == CalculusOperator.AVG_ID ? "\\operatorname{mean}" : id == CalculusOperator.VAR_ID ? "s^2" : "s";
        return statistic + "\\left((f(i))" + range + "\\right)";
    }
    private static readonly String[][] LATEX_REFERENCE = {
        new String[]{"(a+b)/c", "\\frac{a+b}{c}"},
        new String[]{"a/(b+c)", "\\frac{a}{b+c}"},
        new String[]{"a*b/c", "\\frac{a\\cdot b}{c}"},
        new String[]{"a/b*c", "\\frac{a}{b}\\cdot c"},
        new String[]{"a/(b*c)", "\\frac{a}{b\\cdot c}"},
        new String[]{"a/b^c", "\\frac{a}{b^{c}}"},
        new String[]{"a/(b/c)", "\\frac{a}{\\frac{b}{c}}"},
        new String[]{"(a/b)/c", "\\frac{\\frac{a}{b}}{c}"},
        new String[]{"a^b^c", "a^{b^{c}}"},
        new String[]{"(a^b)^c", "(a^{b})^{c}"},
        new String[]{"-a^2", "-a^{2}"},
        new String[]{"(-a)^2", "(-a)^{2}"},
        new String[]{"2x^2", "2x^{2}"},
        new String[]{"a(b+c)", "a\\cdot(b+c)"},
        new String[]{"sin(x)", "\\sin x"},
        new String[]{"(sin(x))^2", "\\sin^{2}x"},
        new String[]{"(sin(x+2))^2", "\\sin^{2}(x+2)"},
        new String[]{"sin(x)^n", "\\sin^{n}x"},
        new String[]{"sin(x^2)", "\\sin(x^{2})"},
        new String[]{"sin(x^2)^3", "\\sin^{3}(x^{2})"},
        new String[]{"((sin((x))))^2", "\\sin^{2}x"},
        new String[]{"sin(cos(x)^2)^3", "\\sin^{3}(\\cos^{2}x)"},
        new String[]{"sin(2*x)", "\\sin 2x"},
        new String[]{"sin(2*x)+y", "\\sin 2x+y"},
        new String[]{"sin(2*x)*y", "\\sin(2x)\\cdot y"},
        new String[]{"sin(x)/cos(x)^2", "\\frac{\\sin x}{\\cos^{2}x}"},
        new String[]{"sin(x/y)", "\\sin\\left(\\frac{x}{y}\\right)"},
        new String[]{"sin(x)*cos(y)", "\\sin(x)\\cdot\\cos(y)"},
        new String[]{"-sin(x)^2", "-\\sin^{2}x"},
        new String[]{"(-sin(x))^2", "(-\\sin x)^{2}"},
        new String[]{"sin(x)^(-1)", "(\\sin x)^{-1}"},
        new String[]{"sin(x)^(-n)", "(\\sin x)^{-n}"},
        new String[]{"sin(x)^(n+1)", "(\\sin x)^{n+1}"},
        new String[]{"sin(x)^2^3", "(\\sin x)^{2^{3}}"},
        new String[]{"(sin(x)^2)^3", "(\\sin^{2}x)^{3}"},
        new String[]{"asin(x)", "\\arcsin x"},
        new String[]{"asin(x)^2", "(\\arcsin x)^{2}"},
        new String[]{"ctg(x)^2", "\\cot^{2}x"},
        new String[]{"tgh(x)^3", "\\tanh^{3}x"},
        new String[]{"cosech(x)^2", "\\operatorname{csch}^{2}x"},
        new String[]{"sin(x+2)", "\\sin(x+2)"},
        new String[]{"sin(x)^2+cos(x)^2", "\\sin^{2}x+\\cos^{2}x"},
        new String[]{"sin(x)*y", "\\sin(x)\\cdot y"},
        new String[]{"sqrt(x^2+y^2)", "\\sqrt{x^{2}+y^{2}}"},
        new String[]{"sqrt(x+1)", "\\sqrt{x+1}"},
        new String[]{"√(x+1)", "\\sqrt{x+1}"},
        new String[]{"root(3,x+y)", "\\sqrt[{3}]{x+y}"},
        new String[]{"abs(x-2)", "\\left\\lvert x-2\\right\\rvert"},
        new String[]{"log(2,x+y)", "\\log_{2}(x+y)"},
        new String[]{"mod(-5,3)", "\\operatorname{rem}(-5,3)"},
        new String[]{"C(n,k)", "\\binom{n}{k}"},
        new String[]{"Bern(2,n)", "B_2(n)"},
        new String[]{"Stirl1(n,k)", "\\left[\\genfrac{}{}{0pt}{}{n}{k}\\right]"},
        new String[]{"EulerPol(m,x)", "E_m(x)"},
        new String[]{"Gamma(0)", "\\Gamma(0)"},
        new String[]{"logGamma(x)", "\\ln\\left\\lvert\\Gamma(x)\\right\\rvert"},
        new String[]{"LambW1(z)", "W_{-1}(z)"},
        new String[]{"GammaRegU(s,x)", "Q(s,x)"},
        new String[]{"BetaInc(x,a,b)", "B_x(a,b)"},
        new String[]{"BetaI(x,a,b)", "I_x(a,b)"},
        new String[]{"sum(i,1,5,i^2)", "\\sum_{i=1}^{5}i^{2}"},
        new String[]{"prod(i,5,1,f(i),-2)", "\\prod_{\\substack{i=5-2k\\\\k\\in\\mathbb Z_{\\ge0},\\,i\\ge1}}f(i)"},
        new String[]{"int(sin(x),x,a,b)", "\\int_a^b\\sin(x)\\,\\mathrm{d}x"},
        new String[]{"der-(f(x),x,p)", "\\left.D_x^-[f(x)]\\right\\rvert_{x=p}"},
        new String[]{"der(f(x),x,p,eps,m)", "\\left.\\frac{\\mathrm d}{\\mathrm d x}[f(x)]\\right\\rvert_{x=p}"},
        new String[]{"diff(f(x),x,h)", "\\Delta_{x,h}[f(x)]"},
        new String[]{"solve(f(x),x,a,b)", "\\operatorname{root}_{x\\in[a,b]}(f(x)=0)"},
        new String[]{"if(x,1,-1)", "\\begin{cases}1&\\text{if }x\\ne0\\\\-1&\\text{otherwise}\\end{cases}"},
        new String[]{"iff(x<0,-1,x>0,1)", "\\begin{cases}-1&\\text{if }x<0\\\\1&\\text{else if }x>0\\\\\\text{undefined}&\\text{otherwise}\\end{cases}"},
        new String[]{"ConFrac(a,b,c)", "a+\\frac{1}{b+\\frac{1}{c}}"},
        new String[]{"ConPol(a,b,c)", "K_{3}(a,b,c)"},
        new String[]{"mean(a,b,c)", "\\frac{a+b+c}{3}"},
        new String[]{"var(a,b,c)", "s^2(a,b,c)"},
        new String[]{"pNor(x,mu,sigma)", "f_{\\mathcal N(\\mathit{mu},\\mathit{sigma}^{2})}(x)"},
        new String[]{"qStud(p,v)", "Q_{t_v}(p)"},
        new String[]{"rList(1,1,2)", "\\operatorname{draw}(\\mathcal U_{\\mathrm{list}}(1,1,2))"},
        new String[]{"[Int3]", "\\operatorname{draw}(\\mathcal U_{\\mathbb Z}[-10^{3},10^{3}])"},
        new String[]{"xor(a,b,c)", "\\operatorname{exactlyOne}(a,b,c)"},
        new String[]{"a @>> b", "\\operatorname{ashr}(a,b)"},
        new String[]{"CHi(x,a,b)", "\\mathbf{1}_{[a,b]}(x)"},
        new String[]{"[Mb]", "\\mathrm{Mibit}"},
        new String[]{"[MB]", "\\mathrm{MiB}"},
        new String[]{"2*[km/h]", "2\\,\\mathrm{km}/\\mathrm{h}"},
        new String[]{"my_Function(x; y)", "\\operatorname{my\\_Function}(x,y)"}
    };
    [TestMethod]
    public void testApi0390() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: mathematical reference expressions";
        TestCommonTools.consolePrintTestApiStart(390, testDescr);
        foreach (String[] c in LATEX_REFERENCE) Assert.AreEqual(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0391() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: observable binding of powers, signs and postfixes";
        TestCommonTools.consolePrintTestApiStart(391, testDescr);
        String[][] cases = {
            new String[]{"a^b!", "(a^{b})!"}, new String[]{"a*-b", "a\\cdot(-b)"},
            new String[]{"a#b*c", "\\operatorname{rem}(a,b)\\cdot c"},
            new String[]{"a^^b^c", "(\\mathord{{}^{b}\\!a})^{c}"},
            new String[]{"f(a,g(b,c);sin(a+b))", "f(a,g(b,c),\\sin(a+b))"}
        };
        foreach (String[] c in cases) Assert.AreEqual(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0392() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: argument separators and token levels";
        TestCommonTools.consolePrintTestApiStart(392, testDescr);
        Assert.AreEqual("f(a,g(b,c),a+b)", latexExport("f(a;g(b,c),a+b)"));
        Assert.AreEqual(latexExport("f(a,g(b,c),a+b)"), latexExport("f(a;g(b;c);a+b)"));
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0393() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: structure reconstruction preserves copied tokens";
        TestCommonTools.consolePrintTestApiStart(393, testDescr);
        Expression expression = new Expression("sin(x)^2+x/y");
        List<Token> tokens = expression.getCopyOfInitialTokens();
        StringBuilder before = new StringBuilder();
        foreach (Token t in tokens) before.Append(t.tokenStr).Append(':').Append(t.tokenTypeId).Append(':')
                .Append(t.tokenId).Append(':').Append(t.tokenLevel).Append(':').Append(t.tokenValue).Append(';');
        Assert.AreEqual("\\sin^{2}x+\\frac{x}{y}", expression.getExpressionAsLaTeX());
        StringBuilder after = new StringBuilder();
        foreach (Token t in tokens) after.Append(t.tokenStr).Append(':').Append(t.tokenTypeId).Append(':')
                .Append(t.tokenId).Append(':').Append(t.tokenLevel).Append(':').Append(t.tokenValue).Append(';');
        Assert.AreEqual(before.ToString(), after.ToString());
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0394() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: malformed expression structure diagnostics";
        TestCommonTools.consolePrintTestApiStart(394, testDescr);
        foreach (String s in new String[]{"a/(b", "sin(,a)", "a**b", "f(a,,b)", "a,b", "()"})
            Assert.ThrowsException<InvalidOperationException>( () => latexExport(s), s);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0395() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: mathematical typography and numeric notation";
        TestCommonTools.consolePrintTestApiStart(395, testDescr);
        String[][] cases = {
            new String[]{"", ""}, new String[]{"   ", ""}, new String[]{"002.10", "002.10"}, new String[]{".25", "0.25"},
            new String[]{"2.30e-4", "2.30\\times 10^{-4}"}, new String[]{"14_3", "\\frac{14}{3}"},
            new String[]{"2_1_3", "2\\,\\frac{1}{3}"}, new String[]{"b1.", "(\\varepsilon)_{1}"},
            new String[]{"h.af1", "(\\mathrm{af1})_{16}"}, new String[]{"B36.z", "(\\mathrm{z})_{36}"},
            new String[]{"sin(x)!", "(\\sin x)!"}, new String[]{"sin(x)%", "(\\sin x)\\%"},
            new String[]{"sin(x)^2*y", "\\sin^{2}(x)\\cdot y"}, new String[]{"-sin(x)*y", "-\\sin(x)\\cdot y"},
            new String[]{"sin(-x)", "\\sin(-x)"}, new String[]{"sin(x)^0", "(\\sin x)^{0}"},
            new String[]{"sin(x)^2.5", "(\\sin x)^{2.5}"}, new String[]{"ln(x)^2", "(\\ln x)^{2}"},
            new String[]{"not(a|b)", "\\neg (a\\lor b)"}, new String[]{"a<(b<c)", "a<(b<c)"},
            new String[]{"(a<b)<c", "(a<b)<c"}, new String[]{"a-(b-c)", "a-(b-c)"},
            new String[]{"2*3", "2\\cdot 3"}, new String[]{"ab*cd", "\\mathit{ab}\\cdot \\mathit{cd}"},
            new String[]{"30*[deg]", "30^{\\circ}"}, new String[]{"2*[km]", "2\\,\\mathrm{km}"},
            new String[]{"[km/h]^2", "(\\mathrm{km}/\\mathrm{h})^{2}"}, new String[]{"[k]^2", "(10^{3})^{2}"},
            new String[]{"sin([km/h])", "\\sin(\\mathrm{km}/\\mathrm{h})"}, new String[]{"sin([k])", "\\sin(10^{3})"},
            new String[]{"logGamma(x+y)", "\\ln\\left\\lvert\\Gamma(x+y)\\right\\rvert"},
            new String[]{"GammaL(s,x)", "\\gamma(s,x)"}, new String[]{"GammaU(s,x)", "\\Gamma(s,x)"},
            new String[]{"GammaP(s,x)", "P(s,x)"}, new String[]{"diGamma(x)", "\\psi(x)"},
            new String[]{"rNor(mu,sigma+1)", "\\operatorname{draw}(\\mathcal N(\\mathit{mu},(\\mathit{sigma}+1)^{2}))"},
            new String[]{"ConFrac(a)", "a"}, new String[]{"ConFrac(a,b,c,d)", "a+\\frac{1}{b+\\frac{1}{c+\\frac{1}{d}}}"},
            new String[]{"mean(a,b+c,d)", "\\frac{a+b+c+d}{3}"},
            new String[]{"sum(i,1,n,x+y)", "\\sum_{i=1}^{n}(x+y)"},
            new String[]{"sum(i,1,n,f(i))*x", "(\\sum_{i=1}^{n}f(i))\\cdot x"},
            new String[]{"dern(f(x),n,x)", "\\frac{\\mathrm d^{n}}{\\mathrm d x^{n}}[f(x)]"},
            new String[]{"der+(f(x),x,p)", "\\left.D_x^+[f(x)]\\right\\rvert_{x=p}"},
            new String[]{"der(f(x),x,eps,m)", "\\frac{\\mathrm d}{\\mathrm d x}[f(x)]"},
            new String[]{"difb(f(x),x)", "\\nabla_{x,1}[f(x)]"},
            new String[]{"x_1+y2", "\\mathit{x\\_1}+\\mathit{y2}"},
            new String[]{"α+ς+Γ", "\\alpha+\\varsigma+\\Gamma"},
            new String[]{"[my_unit]", "[\\mathrm{my\\_unit}]"},
            new String[]{"f(a,b,c,d,x,y,z)", "f(a,b,c,d,x,y,z)"}
        };
        foreach (String[] c in cases) {
            try { Assert.AreEqual(c[1], latexExport(c[0]), c[0]); } catch (InvalidOperationException ex) {
                StringBuilder detail = new StringBuilder(c[0]);
                foreach (Token t in latexExpression(c[0]).getCopyOfInitialTokens()) detail.Append(" [").Append(t.tokenStr).Append(":").Append(t.tokenTypeId).Append("]");
                throw new InvalidOperationException(detail.ToString(), ex);
            }
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0396() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: invalid builtin arities and calculus variables";
        TestCommonTools.consolePrintTestApiStart(396, testDescr);
        HashSet<long> seen = new HashSet<long>();
        foreach (KeyWord kw in latexKeywords()) {
            if (!seen.Add(latexTokenKey(kw.wordTypeId, kw.wordId))) continue;
            if (kw.wordTypeId == Function1Arg.TYPE_ID || kw.wordTypeId == Function2Arg.TYPE_ID
                    || kw.wordTypeId == Function3Arg.TYPE_ID || kw.wordTypeId == FunctionVariadic.TYPE_ID
                    || kw.wordTypeId == CalculusOperator.TYPE_ID) {
                if (kw.wordTypeId == Function1Arg.TYPE_ID && kw.wordId == Function1Arg.PARAM_ID) continue;
                String source = kw.wordString + "()";
                Assert.ThrowsException<InvalidOperationException>( () => latexExport(source), "Invalid arity " + source);
            }
        }
        foreach (String s in new String[]{"sin(a,b)", "log(a)", "if(a,b)", "iff(a,b,c)", "der(a)", "dern(a,b,c,d)", "int(a,b,c)", "sum(i,a,b)", "sum(2,a,b,f(i))", "diff(f(x),x+1)"})
            Assert.ThrowsException<InvalidOperationException>( () => latexExport(s), s);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0397() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: compiled expressions, dependencies and calculation history";
        TestCommonTools.consolePrintTestApiStart(397, testDescr);
        Argument x = new Argument("x=2");
        Argument y = new Argument("y=3*x", x);
        Function f = new Function("f(t)=t^2");
        Expression e = new Expression("f(y)+sin(x)", x, y, f);
        CalcStepsRegister steps = new CalcStepsRegister();
        double before = e.calculate(steps);
        String history = steps.ToString();
        String diagnostic = e.getErrorMessage();
        double time = e.getComputingTime();
        bool syntax = e.getSyntaxStatus();
        String text = e.getExpressionAsLaTeX();
        for (int i = 0; i < 10; i++) Assert.AreEqual(text, e.getExpressionAsLaTeX());
        Assert.AreEqual(diagnostic, e.getErrorMessage());
        Assert.AreEqual(time, e.getComputingTime());
        Assert.AreEqual(syntax, e.getSyntaxStatus());
        Assert.AreEqual(history, steps.ToString());
        Assert.AreEqual(before, e.calculate());
        x.setArgumentValue(3);
        Assert.AreEqual(text, e.getExpressionAsLaTeX());
        Assert.AreEqual(81 + Math.Sin(3), e.calculate(), 1e-12);
        e.setExpressionString("sqrt(x)");
        Assert.AreEqual("\\sqrt{x}", e.getExpressionAsLaTeX());
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    private sealed class LaTeXFunctionExtension : FunctionExtension {
        internal int calculations, assignments, metadata;
        internal bool failMetadata;
        public int getParametersNumber() { return 1; }
        public void setParameterValue(int index, double value) { assignments++; }
        public String getParameterName(int index) {
            metadata++;
            if (failMetadata) throw new InvalidOperationException("test metadata failure");
            return "x";
        }
        public double calculate() { calculations++; return 42; }
        public FunctionExtension clone() { return new LaTeXFunctionExtension(); }
    }
    [TestMethod]
    public void testApi0398() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: token metadata callbacks without evaluation";
        TestCommonTools.consolePrintTestApiStart(398, testDescr);
        LaTeXFunctionExtension extension = new LaTeXFunctionExtension();
        Function f = new Function("custom", extension);
        Expression e = new Expression("custom(x)", f);
        int metadataBefore = extension.metadata;
        Assert.AreEqual("\\operatorname{custom}(x)", e.getExpressionAsLaTeX());
        Assert.IsTrue(extension.metadata > metadataBefore);
        Assert.AreEqual(0, extension.calculations);
        Assert.AreEqual(0, extension.assignments);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0399() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: random stream and cancellation state";
        TestCommonTools.consolePrintTestApiStart(399, testDescr);
        Random expected = new Random(12345);
        mXparser.setRandomGenerator(new Random(12345));
        try {
            Expression e = new Expression("[Uni]+rNor(0,1)");
            String once = e.getExpressionAsLaTeX();
            Assert.AreEqual(once, e.getExpressionAsLaTeX());
            Assert.AreEqual(expected.NextDouble(), new Expression("[Uni]").calculate());
            mXparser.cancelCurrentCalculation();
            Assert.AreEqual("\\sin x", latexExport("sin(x)"));
            Assert.IsTrue(mXparser.isCurrentCalculationCancelled());
        } finally { mXparser.resetCancelCurrentCalculationFlag(); mXparser.setRandomGenerator(new Random()); }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0400() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: deterministic independent parallel exports";
        TestCommonTools.consolePrintTestApiStart(400, testDescr);
        List<System.Threading.Tasks.Task<String>> calls = new List<System.Threading.Tasks.Task<String>>();
        for (int i = 0; i < 32; i++) calls.Add(System.Threading.Tasks.Task.Run(() => latexExport("sin(x)^n+sqrt(y/z)")));
        foreach (System.Threading.Tasks.Task<String> value in calls) Assert.AreEqual("\\sin^{n}x+\\sqrt{\\frac{y}{z}}", value.Result);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0401() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: resource budgets and untrusted identifier safety";
        TestCommonTools.consolePrintTestApiStart(401, testDescr);
        StringBuilder deep = new StringBuilder();
        for (int i = 0; i < 300; i++) deep.Append('(');
        deep.Append('x'); for (int i = 0; i < 300; i++) deep.Append(')');
        Assert.ThrowsException<InvalidOperationException>( () => latexExport(deep.ToString()));
        StringBuilder flat = new StringBuilder("x");
        for (int i = 0; i < 5999; i++) flat.Append("+x");
        Assert.AreEqual(flat.ToString(), latexExport(flat.ToString()));
        // A valid flat scope close to the token limit must also remain usable.
        StringBuilder nearLimit = new StringBuilder("x");
        for (int i = 1; i < 50000; i++) nearLimit.Append("+x");
        Assert.AreEqual(nearLimit.ToString(), latexExport(nearLimit.ToString()));
        nearLimit.Append("+x");
        Assert.ThrowsException<InvalidOperationException>( () => latexExport(nearLimit.ToString()));
        StringBuilder continued = new StringBuilder("ConFrac(x");
        for (int i = 0; i < 300; i++) continued.Append(",x");
        continued.Append(')');
        Assert.ThrowsException<InvalidOperationException>( () => latexExport(continued.ToString()));
        foreach (String malicious in new String[]{"\\input{secret}", "a_b}", "a$", "a#"})
            Assert.ThrowsException<InvalidOperationException>( () => latexExport(malicious));
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    private static Expression latexImport(String source, params PrimitiveElement[] definitions) {
        LaTeX.Result<Expression> result = LaTeX.importExpression(source, definitions);
        Assert.IsTrue(result.isSuccess(), source + ": " + (result.getError() == null ? "" : result.getError().getCode()));
        Assert.IsNull(result.getError(), source);
        Assert.IsTrue(result.getValue().checkLexSyntax(), source);
        return result.getValue();
    }

    private static void latexImportError<T>(LaTeX.Result<T> result, String code, int start, int end) where T : PrimitiveElement {
        Assert.IsFalse(result.isSuccess());
        Assert.IsNull(result.getValue());
        LaTeX.Diagnostic error = result.getError();
        Assert.IsNotNull(error);
        Assert.AreEqual(code, error.getCode());
        Assert.AreEqual(start, error.getOffset());
        Assert.AreEqual(end, error.getEndOffset());
        Assert.AreEqual(-1, error.getTokenIndex());
        Assert.IsTrue(error.getMessage().Length != 0);
    }

    [TestMethod]
    public void testApi0402() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export and import: arithmetic binding compared with native evaluator";
        TestCommonTools.consolePrintTestApiStart(402, testDescr);
        Argument a = new Argument("a", 2), b = new Argument("b", 3), c = new Argument("c", 2);
        String[] operators = {Operator.PLUS_STR, Operator.MINUS_STR, Operator.MULTIPLY_STR,
                Operator.DIVIDE_STR, Operator.DIVIDE_QUOTIENT_STR, Operator.MOD_STR, Operator.POWER_STR};
        foreach (String first in operators) foreach (String second in operators) {
            foreach (String source in new String[]{"a" + first + "b" + second + "c",
                    "(a" + first + "b)" + second + "c", "a" + first + "(b" + second + "c)"}) {
                Expression e = new Expression(source, a, b, c);
                Assert.IsTrue(e.checkSyntax(), source);
                Assert.AreEqual(e.calculate(), latexImport(e.getExpressionAsLaTeX(), a, b, c).calculate(), 1e-10, source);
            }
        }
        foreach (String source in new String[]{"-a^2", "(-a)^2", "a*-b", "a^-b^c", "a^b!", "-2^2", "2^-3!", "a%*b"}) {
            Expression e = new Expression(source, a, b, c);
            Assert.IsTrue(e.checkSyntax(), source);
            Assert.AreEqual(e.calculate(), latexImport(e.getExpressionAsLaTeX(), a, b, c).calculate(), 1e-10, source);
        }
        String harmonicSource = "2(1+sin(pi/2)) + sum(i,1,100,1/i)";
        Expression original = new Expression(harmonicSource);
        Assert.IsTrue(original.checkSyntax(), harmonicSource);
        Expression imported = latexImport(LaTeX.exportExpression(original));
        Assert.IsTrue(imported.checkSyntax(), harmonicSource);
        double originalValue = original.calculate();
        Assert.AreEqual(9.18737751763962, originalValue, 1e-10, harmonicSource);
        Assert.AreEqual(originalValue, imported.calculate(), 1e-10, harmonicSource);
        Assert.AreEqual("a/(b/c)", latexImport("a/\\frac{b}{c}").getExpressionString());
        Assert.AreEqual("(a^b)^c", latexImport("(a^b)^c").getExpressionString());
        Assert.AreEqual("-(a^2)", latexImport("-a^2").getExpressionString());
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0403() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: renamed builtins and user function overrides";
        TestCommonTools.consolePrintTestApiStart(403, testDescr);
        mXparser.modifyBuiltinToken(Function1Arg.SIN_STR, "sine");
        Assert.AreEqual("\\sin^{2}x", latexExport("sine(x)^2"));
        mXparser.unmodifyBuiltinTokens();
        mXparser.setToOverrideBuiltinTokens();
        Function f = new Function("sin(x)=x+1");
        Assert.AreEqual("\\operatorname{sin}(x)", new Expression("sin(x)", f).getExpressionAsLaTeX());
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0404() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: minimum variadic arities and mathematical notation";
        TestCommonTools.consolePrintTestApiStart(404, testDescr);
        String[][] cases = {
            new String[]{"iff(x,y)", "\\begin{cases}y&\\text{if }x\\ne0\\\\\\text{undefined}&\\text{otherwise}\\end{cases}"},
            new String[]{"min(x)", "\\min(x)"}, new String[]{"max(x)", "\\max(x)"}, new String[]{"ConFrac(x)", "x"},
            new String[]{"ConPol(x)", "K_{1}(x)"}, new String[]{"gcd(x)", "\\gcd(x)"}, new String[]{"lcm(x)", "\\operatorname{lcm}(x)"},
            new String[]{"add(x)", "x"}, new String[]{"multi(x)", "x"}, new String[]{"mean(x)", "\\frac{x}{1}"},
            new String[]{"var(x)", "s^2(x)"}, new String[]{"std(x)", "s(x)"},
            new String[]{"rList(x)", "\\operatorname{draw}(\\mathcal U_{\\mathrm{list}}(x))"},
            new String[]{"coalesce(x)", "\\operatorname{first}_{\\ne\\mathrm{NaN}}(x)"},
            new String[]{"or(x)", "x\\ne0"}, new String[]{"and(x)", "x\\ne0"}, new String[]{"xor(x)", "\\operatorname{exactlyOne}(x)"},
            new String[]{"argmin(x)", "\\operatorname*{arg\\,min}_{\\mathrm{first},\\,1}(x)"},
            new String[]{"argmax(x)", "\\operatorname*{arg\\,max}_{\\mathrm{first},\\,1}(x)"},
            new String[]{"med(x)", "\\operatorname{median}(x)"}, new String[]{"mode(x)", "\\operatorname{mode}(x)"},
            new String[]{"base(x)", "\\operatorname{value}_x(\\varepsilon)"}, new String[]{"ndist(x)", "\\operatorname{nDistinct}(x)"}
        };
        Assert.AreEqual(23, cases.Length);
        foreach (String[] c in cases) Assert.AreEqual(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0405() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: all builtin rules in powers and function arguments";
        TestCommonTools.consolePrintTestApiStart(405, testDescr);
        String[] contexts = {"X", "(X)^2", "(X)*c", "c-(X)", "(X)!", "c/(X)", "sin(X)",
                "-(X)", "sin(X)^2", "2*(X)", "rNor(0,X)", "(X)+c", "c^(X)"};
        HashSet<long> seen = new HashSet<long>();
        int rows = 0;
        foreach (KeyWord kw in latexKeywords()) {
            seen.Add(latexTokenKey(kw.wordTypeId, kw.wordId));
            String source = kw.wordTypeId == ParserSymbol.TYPE_ID && kw.wordId == ParserSymbol.BLANK_ID ? " a " : latexAliasInput(kw);
            foreach (String context in contexts) {
                String input = context.Replace("X", source);
                String actual = latexExport(input);
                Assert.IsFalse(actual.Contains("@+"), input);
                Assert.IsFalse(actual.Contains("@-"), input);
                // Ordinary numbered test output, consumed separately by real-renderer QA.
                // No lifecycle hook, private access, process property or test artifact writer.
                mXparser.consolePrintln("LATEX-CONTEXT\t" + input + "\t=> " + actual);
                rows++;
            }
        }
        Assert.AreEqual(415, seen.Count);
        Assert.AreEqual(530 * contexts.Length, rows);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0406() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: review regressions: command boundaries, scopes and compound numbers";
        TestCommonTools.consolePrintTestApiStart(406, testDescr);
        String[][] cases = {
            new String[]{"2*x%", "2\\cdot x\\%"},
            new String[]{"a*b%", "a\\cdot b\\%"},
            new String[]{"100*r%", "100\\cdot r\\%"},
            new String[]{"sum(i,1,n,i,2)", "\\sum_{\\substack{i=1+2k\\\\k\\in\\mathbb Z_{\\ge0},\\,i\\le n}}i"},
            new String[]{"prod(i,10,a,i,-1)", "\\prod_{\\substack{i=10-k\\\\k\\in\\mathbb Z_{\\ge0},\\,i\\ge a}}i"},
            new String[]{"sum(i,0.5,n,i)", "\\sum_{\\substack{i=0.5+k\\\\k\\in\\mathbb Z_{\\ge0},\\,i\\le n}}i"},
            new String[]{"ConFrac(a+b)*c", "(a+b)\\cdot c"},
            new String[]{"c-ConFrac(a+b)", "c-(a+b)"},
            new String[]{"rNor(0,1e3)", "\\operatorname{draw}(\\mathcal N(0,(1\\times 10^{3})^{2}))"},
            new String[]{"rNor(0,2_1_3)", "\\operatorname{draw}(\\mathcal N(0,(2\\,\\frac{1}{3})^{2}))"},
            new String[]{"pNor(x,0,14_3)", "f_{\\mathcal N(0,(\\frac{14}{3})^{2})}(x)"},
            new String[]{"(a/b)^2", "(\\frac{a}{b})^{2}"},
            new String[]{"(a/b)!", "(\\frac{a}{b})!"},
            new String[]{"2e3!", "(2\\times 10^{3})!"},
            new String[]{"2*[k]", "2\\cdot 10^{3}"},
            new String[]{"3*[%]", "3\\cdot 10^{-2}"}
        };
        foreach (String[] c in cases) Assert.AreEqual(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0407() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: review regressions: glyph identity, signs and iterated operator scope";
        TestCommonTools.consolePrintTestApiStart(407, testDescr);
        String[][] cases = {
            new String[]{"c*[c]", "{c}_{\\mathrm{user}}\\cdot c"},
            new String[]{"γ*[gam]", "{\\gamma}_{\\mathrm{user}}\\cdot\\gamma"},
            new String[]{"φ+[phi]", "{\\varphi}_{\\mathrm{user}}+\\varphi"},
            new String[]{"Ω*[Om]", "{\\Omega}_{\\mathrm{user}}\\cdot\\Omega"},
            new String[]{"-(-a)", "-(-a)"},
            new String[]{"a+(+b)", "a+(+b)"},
            new String[]{"add(a,-b)", "a+(-b)"},
            new String[]{"mean(a,-b)", "\\frac{a+(-b)}{2}"},
            new String[]{"a*(-b)", "a\\cdot(-b)"},
            new String[]{"sum(i,1,n,i)+1", "(\\sum_{i=1}^{n}i)+1"},
            new String[]{"1+sum(i,1,n,i)", "1+(\\sum_{i=1}^{n}i)"}
        };
        foreach (String[] c in cases) Assert.AreEqual(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0408() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: review regressions: predicates and professional self-delimiting notation";
        TestCommonTools.consolePrintTestApiStart(408, testDescr);
        String[][] cases = {
            new String[]{"if(and(a,b),1,0)", "\\begin{cases}1&\\text{if }a\\ne0\\land b\\ne0\\\\0&\\text{otherwise}\\end{cases}"},
            new String[]{"if(or(a,b),1,0)", "\\begin{cases}1&\\text{if }a\\ne0\\lor b\\ne0\\\\0&\\text{otherwise}\\end{cases}"},
            new String[]{"if(xor(a,b),1,0)", "\\begin{cases}1&\\text{if }\\operatorname{exactlyOne}(a,b)\\\\0&\\text{otherwise}\\end{cases}"},
            new String[]{"if([true],1,0)", "\\begin{cases}1&\\text{if }\\mathrm{true}\\\\0&\\text{otherwise}\\end{cases}"},
            new String[]{"a*(b#c)", "a\\cdot\\operatorname{rem}(b,c)"},
            new String[]{"@~a+b", "\\operatorname{bitNot}(a)+b"},
            new String[]{"abs(x)^2", "\\left\\lvert x\\right\\rvert^{2}"},
            new String[]{"-sin(x)*y", "-\\sin(x)\\cdot y"},
            new String[]{"mean(a,b+c,d)", "\\frac{a+b+c+d}{3}"},
            new String[]{"base(x)", "\\operatorname{value}_x(\\varepsilon)"},
            new String[]{"logGamma(x)^2", "(\\ln\\left\\lvert\\Gamma(x)\\right\\rvert)^{2}"},
            new String[]{"logBeta(a,b)^2", "(\\ln B(a,b))^{2}"}
        };
        foreach (String[] c in cases) Assert.AreEqual(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0409() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: diagnostics refer to existing offending tokens";
        TestCommonTools.consolePrintTestApiStart(409, testDescr);
        InvalidOperationException missing = Assert.ThrowsException<InvalidOperationException>( () => latexExport("a*"));
        Assert.IsTrue(missing.Message.Contains("token 1"), missing.Message);
        InvalidOperationException middle = Assert.ThrowsException<InvalidOperationException>( () => latexExport("a+*b"));
        Assert.IsTrue(middle.Message.Contains("token 1") || middle.Message.Contains("token 2"), middle.Message);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0410() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: protected root degree with nested radicals and bracketed symbols";
        TestCommonTools.consolePrintTestApiStart(410, testDescr);
        String[][] cases = {
            new String[]{"root(root(3,n),x)", "\\sqrt[{\\sqrt[{3}]{n}}]{x}"},
            new String[]{"root([my_unit],x)", "\\sqrt[{[\\mathrm{my\\_unit}]}]{x}"},
            new String[]{"root([Int3],x)", "\\sqrt[{\\operatorname{draw}(\\mathcal U_{\\mathbb Z}[-10^{3},10^{3}])}]{x}"},
            new String[]{"root(3,root(n,x))", "\\sqrt[{3}]{\\sqrt[{n}]{x}}"},
            new String[]{"root(root(root(2,n),m),x)", "\\sqrt[{\\sqrt[{\\sqrt[{2}]{n}}]{m}}]{x}"},
            new String[]{"root(n+1,x+y)", "\\sqrt[{n+1}]{x+y}"},
            new String[]{"root(n/x,y)", "\\sqrt[{\\frac{n}{x}}]{y}"},
            new String[]{"root(∛n,x)", "\\sqrt[{\\sqrt[3]{n}}]{x}"}
        };
        foreach (String[] c in cases) Assert.AreEqual(c[1], new Expression(c[0], new Constant("[my_unit]", 1)).getExpressionAsLaTeX(), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0411() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX export: complete scope of iterated minima and maxima";
        TestCommonTools.consolePrintTestApiStart(411, testDescr);
        String[][] cases = {
            new String[]{"mini(i,1,n,i)*2", "(\\min_{i=1}^{n}i)\\cdot 2"},
            new String[]{"2*mini(i,1,n,i)", "2\\cdot(\\min_{i=1}^{n}i)"},
            new String[]{"mini(i,1,n,i)+1", "(\\min_{i=1}^{n}i)+1"},
            new String[]{"1+mini(i,1,n,i)", "1+(\\min_{i=1}^{n}i)"},
            new String[]{"mini(i,1,n,i)-1", "(\\min_{i=1}^{n}i)-1"},
            new String[]{"1-mini(i,1,n,i)", "1-(\\min_{i=1}^{n}i)"},
            new String[]{"(mini(i,1,n,i))^2", "(\\min_{i=1}^{n}i)^{2}"},
            new String[]{"(mini(i,1,n,i))!", "(\\min_{i=1}^{n}i)!"},
            new String[]{"add(mini(i,1,n,i),1)", "(\\min_{i=1}^{n}i)+1"},
            new String[]{"mean(mini(i,1,n,i),1)", "\\frac{(\\min_{i=1}^{n}i)+1}{2}"},
            new String[]{"ConFrac(mini(i,1,n,i))+1", "(\\min_{i=1}^{n}i)+1"},
            new String[]{"sin(mini(i,1,n,i))", "\\sin(\\min_{i=1}^{n}i)"},
            new String[]{"maxi(i,1,n,i)*2", "(\\max_{i=1}^{n}i)\\cdot 2"},
            new String[]{"2*maxi(i,1,n,i)", "2\\cdot(\\max_{i=1}^{n}i)"},
            new String[]{"maxi(i,1,n,i)+1", "(\\max_{i=1}^{n}i)+1"},
            new String[]{"1+maxi(i,1,n,i)", "1+(\\max_{i=1}^{n}i)"},
            new String[]{"maxi(i,1,n,i)-1", "(\\max_{i=1}^{n}i)-1"},
            new String[]{"1-maxi(i,1,n,i)", "1-(\\max_{i=1}^{n}i)"},
            new String[]{"(maxi(i,1,n,i))^2", "(\\max_{i=1}^{n}i)^{2}"},
            new String[]{"(maxi(i,1,n,i))!", "(\\max_{i=1}^{n}i)!"},
            new String[]{"add(maxi(i,1,n,i),1)", "(\\max_{i=1}^{n}i)+1"},
            new String[]{"mean(maxi(i,1,n,i),1)", "\\frac{(\\max_{i=1}^{n}i)+1}{2}"},
            new String[]{"ConFrac(maxi(i,1,n,i))+1", "(\\max_{i=1}^{n}i)+1"},
            new String[]{"sin(maxi(i,1,n,i))", "\\sin(\\max_{i=1}^{n}i)"}
        };
        foreach (String[] c in cases) Assert.AreEqual(c[1], latexExport(c[0]), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0412() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: arithmetic structure and grouping";
        TestCommonTools.consolePrintTestApiStart(412, testDescr);
        String[][] cases = {
            new String[] {"\\frac{x+1}{y-2}", "(x+1)/(y-2)"},
            new String[] {"\\frac{a}{b}\\cdot c", "a/b*c"},
            new String[] {"a/\\frac{b}{c}", "a/(b/c)"},
            new String[] {"2(x+1)", "2*(x+1)"},
            new String[] {"(a+b)c", "(a+b)*c"},
            new String[] {"\\left\\lfloor\\frac{-a}{b}\\right\\rfloor", "floor(-a/b)"},
            new String[] {"\\lfloor x+1\\rfloor", "floor(x+1)"},
            new String[] {"\\operatorname{rem}(a,b)", Function2Arg.MOD_STR + "(a,b)"},
            new String[] {"\\operatorname{rem}\\left(a,b\\right)", Function2Arg.MOD_STR + "(a,b)"},
            new String[] {"a\\,\\cdot\\!b", "a*b"},
            new String[] {"\\left(a+b\\right)/c", "(a+b)/c"}
        };
        foreach (String[] c in cases) Assert.AreEqual(c[1], latexImport(c[0]).getExpressionString(), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0413() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: TeX scripts, signs and juxtaposition";
        TestCommonTools.consolePrintTestApiStart(413, testDescr);
        String[][] cases = {
            new String[] {"x^12", "x^1*2"}, new String[] {"x^{12}", "x^12"},
            new String[] {"x^{y^{z}}", "x^(y^z)"}, new String[] {"(x^y)^z", "(x^y)^z"},
            new String[] {"-x^2", "-(x^2)"}, new String[] {"(-x)^2", "(-x)^2"},
            new String[] {"x!^2", "(x!)^2"}, new String[] {"x^2!", "(x^2)!"}, new String[] {"x^{2!}", "x^(2!)"},
            new String[] {"xy", "x*y"}, new String[] {"\\mathit{xy}", "xy"}, new String[] {"1e3", "1*e*3"},
            new String[] {"1\\times10^{-3}", "1*10^(-3)"}, new String[] {"+x\\%", "+x%"},
            new String[] {"-2^2", "-(2^2)"}, new String[] {"5!=120", "(5!)=120"}, new String[] {"(2!)\\%", "(2!)%"},
            new String[] {"(50\\%)!", "(50%)!"}, new String[] {"\\neg(\\neg p)", "~(~p)"}
        };
        foreach (String[] c in cases) Assert.AreEqual(c[1], latexImport(c[0]).getExpressionString(), c[0]);
        Assert.AreEqual(-4, latexImport("-2^2").calculate());
        Assert.AreEqual(1, latexImport("5!=120").calculate());
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0414() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: names, numbers and exact error ranges";
        TestCommonTools.consolePrintTestApiStart(414, testDescr);
        Assert.AreEqual("x_1+.250", latexImport("  ( \\mathit{x\\_1} + .250 )  ").getExpressionString());
        Assert.AreEqual("km", latexImport("\\mathrm{km}").getExpressionString());
        Assert.AreEqual("α", latexImport("α").getExpressionString());
        Assert.AreEqual("a_b", latexImport("a_b").getExpressionString());
        Assert.AreEqual("x_max", latexImport("x_{max}").getExpressionString());
        latexImportError(LaTeX.importExpression("\uD835\uDC65"), "INVALID_SYNTAX", 0, 2);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0415() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: supported grammar, unsupported macros and located failures";
        TestCommonTools.consolePrintTestApiStart(415, testDescr);
        String[] invalid = {"", "  ", "a+", "()", "\\frac{x}", "\\frac{}{y}",
            "x^{2}^{3}", "x^", "x^-1", "a%b", "\\mathit{}", "\\left(a)", "(a\\right)", "1 2", "x!!", "\uD800"};
        foreach (String source in invalid)
            Assert.AreEqual("INVALID_SYNTAX", LaTeX.importExpression(source).getError().getCode(), source);
        foreach (String source in new String[]{"\\input{secret}", "\\write18{cmd}", "\\def\\x{x}", "\\cdotx", "\\fracx{x}{y}"})
            Assert.AreEqual("UNSUPPORTED_NOTATION", LaTeX.importExpression(source).getError().getCode(), source);
        latexImportError(LaTeX.importExpression(null), "INVALID_ARGUMENT", -1, -1);
        latexImportError(LaTeX.importExpression("a+"), "INVALID_SYNTAX", 2, 2);
        latexImportError(LaTeX.importExpression("a+}"), "INVALID_SYNTAX", 2, 3);
        latexImportError(LaTeX.importExpression("\\frac{x}"), "INVALID_SYNTAX", 8, 8);
        Assert.AreEqual("AMBIGUOUS_NOTATION", LaTeX.importExpression("f^{2}(x)").getError().getCode());
        foreach (String source in new String[]{"f(x)", "2f(x)", "-f(x)", "\\sin x", "\\sqrt{x}", "$x$", "$$x$$", "\\(x\\)", "\\[x\\]"})
            latexImport(source);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0416() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: bounded recursive syntax and large flat expressions";
        TestCommonTools.consolePrintTestApiStart(416, testDescr);
        StringBuilder flat = new StringBuilder("x");
        for (int i = 1; i < 50000; i++) flat.Append("+x");
        Assert.AreEqual(flat.ToString(), latexImport(flat.ToString()).getExpressionString());
        flat.Append("+x");
        Assert.AreEqual("RESOURCE_LIMIT", LaTeX.importExpression(flat.ToString()).getError().getCode());
        StringBuilder deep = new StringBuilder("x");
        for (int i = 0; i < 300; i++) { deep.Insert(0, '('); deep.Append(')'); }
        Assert.AreEqual("RESOURCE_LIMIT", LaTeX.importExpression(deep.ToString()).getError().getCode());
        StringBuilder signs = new StringBuilder(); for (int i = 0; i < 300; i++) signs.Append('-'); signs.Append('x');
        Assert.AreEqual("RESOURCE_LIMIT", LaTeX.importExpression(signs.ToString()).getError().getCode());
        String huge = new String(' ', 1000001);
        latexImportError(LaTeX.importExpression(huge), "RESOURCE_LIMIT", 1000000, 1000001);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0417() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: literals, missing names and domain errors";
        TestCommonTools.consolePrintTestApiStart(417, testDescr);
        Expression unbound = latexImport("\\mathit{unboundName}^{99999999999999999999999999999}");
        Assert.AreEqual("unboundName^99999999999999999999999999999", unbound.getExpressionString());
        Assert.IsFalse(unbound.checkSyntax());
        CollectionAssert.AreEqual(new String[]{"unboundName"}, unbound.getMissingUserDefinedArguments());
        Assert.AreEqual("0002.300", latexImport("0002.300").getExpressionString());
        Assert.IsTrue(Double.IsNaN(latexImport("\\frac{1}{0}").calculate()));
        Assert.IsTrue(Double.IsNaN(latexImport("0/0").calculate()));
        Assert.AreEqual("x+1", latexImport("x+1").getExpressionString());
        Assert.AreEqual("y+2", latexImport("y+2").getExpressionString());
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0418() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: independent parallel conversions";
        TestCommonTools.consolePrintTestApiStart(418, testDescr);
        List<System.Threading.Tasks.Task<String>> calls = new List<System.Threading.Tasks.Task<String>>();
        for (int i = 0; i < 32; i++)
            calls.Add(System.Threading.Tasks.Task.Run(() => latexImport("\\frac{x+1}{y}^{2}").getExpressionString()));
        foreach (System.Threading.Tasks.Task<String> value in calls) Assert.AreEqual("((x+1)/y)^2", value.Result);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0419() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: mathematical names and font boundaries";
        TestCommonTools.consolePrintTestApiStart(419, testDescr);
        String[][] cases = {
            new String[] {"e", "e"}, new String[] {"\\mathrm{e}", "e"}, new String[] {"\\mathit{e}", "e"}, new String[] {"\\mathrm e", "e"}, new String[] {"\\mathit e", "e"},
            new String[] {"\\mathrm{km}", "km"}, new String[] {"\\mathit{km}", "km"}, new String[] {"(\\mathrm e)", "e"}, new String[] {"{\\mathit{e}}", "e"},
            new String[] {"\\left(\\mathrm{km}\\right)", "km"}, new String[] {"\\mathrm α", "α"}, new String[] {"\\mathit{\\_}", "_"},
            new String[] {"\\mathrm e^{2}", "e^2"}, new String[] {"ax^2+bx+c", "a*x^2+b*x+c"}, new String[] {"F_1", "F_1"}, new String[] {"B(a,b)", "B(a,b)"},
            new String[] {"\\gamma+\\varphi+\\Omega", "γ+φ+Ω"}, new String[] {"\\pi(x)", "pi*x"}, new String[] {"\\operatorname{Pi}(x)", "Pi(x)"}
        };
        foreach (String[] c in cases) Assert.AreEqual(c[1], latexImport(c[0]).getExpressionString(), c[0]);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0420() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: exhaustive BMP names match parser metadata";
        TestCommonTools.consolePrintTestApiStart(420, testDescr);
        System.Text.RegularExpressions.Regex reference = new System.Text.RegularExpressions.Regex("\\A(?:" + ParserSymbol.nameOnlyTokenRegExp + ")\\z");
        int symbols = 0, unicode = 0, numbers = 0;
        for (int code = 0; code <= 0xffff; code++) {
            String input = ((char)code).ToString();
            if (reference.IsMatch(input)) {
                Assert.AreEqual(input, latexImport(input).getExpressionString(), "Character " + code);
                symbols++; if (code > 127) unicode++;
            } else if (code >= '0' && code <= '9') {
                Assert.AreEqual(input, latexImport(input).getExpressionString()); numbers++;
            } else Assert.IsFalse(LaTeX.importExpression(input).isSuccess(), "Character " + code);
        }
        Assert.AreEqual(113, symbols);
        Assert.AreEqual(60, unicode);
        Assert.AreEqual(10, numbers);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0421() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: whole names, whitespace and registered units";
        TestCommonTools.consolePrintTestApiStart(421, testDescr);
        String[] names = {"x", "speed", "ABC123", "x_1", "_", "_123", "α", "∑", "ⅇ"};
        foreach (String name in names) {
            Assert.IsTrue(StringUtils.regexMatch(name, ParserSymbol.nameOnlyTokenRegExp), name);
            Assert.AreEqual(name, latexImport("\\mathit{" + name.Replace("_", "\\_") + "}").getExpressionString());
        }
        Assert.AreEqual("k*m", latexImport("\\mathrm km").getExpressionString());
        foreach (String source in new String[]{"2\\mathrm{km}", "2 \\mathrm{km}", "2\\,\\mathrm{km}"})
            Assert.AreEqual("2*km", latexImport(source).getExpressionString());
        Assert.AreEqual("2*" + Unit.KILOMETRE_STR, latexImport("2[\\mathrm{km}]").getExpressionString());
        Assert.AreEqual("1/" + Unit.KILOMETRE_PER_HOUR_STR, latexImport("1/\\mathrm{km}/\\mathrm{h}").getExpressionString());
        Assert.AreEqual(Unit.GALLON_STR, latexImport("\\mathrm{gal}_{\\mathrm{US}}").getExpressionString());
        String[] invalid = {"\\mathrm", "\\mathit", "\\mathrmex", "\\mathrm 3", "\\mathit{x٣}",
            "\\mathit{ł}", "\\mathrm{中}", "\\mathit{ℵ}", "\\mathit{αx}", "\\mathit{xα}", "\\mathit{αβ}",
            "\\mathrm{1x}", "\\mathit{\\input{x}}", "\\mathrm\\quad e", "\\mathrm\\,e", "\\mathit\\quad\\_"};
        foreach (String input in invalid) Assert.IsFalse(LaTeX.importExpression(input).isSuccess(), input);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0422() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: ASCII whitespace and UTF-16 error offsets";
        TestCommonTools.consolePrintTestApiStart(422, testDescr);
        foreach (char c in new char[]{' ', '\t', '\n', '\r', '\f', '\u000b'})
            Assert.AreEqual("x+1", latexImport(c + "x" + c + "+" + c + "1" + c).getExpressionString());
        foreach (String input in new String[]{"x\u00a0+1", "x\u2003+1", "x\u3000+1", "x+\uD835\uDC65", "x+\uDC65", "x+中"}) {
            int expectedOffset = input[1] == '+' ? 2 : 1;
            int width = input.Equals("x+\uD835\uDC65") ? 2 : 1;
            latexImportError(LaTeX.importExpression(input), "INVALID_SYNTAX", expectedOffset, expectedOffset + width);
        }
        latexImportError(LaTeX.importExpression("\\(x+\uD835\uDC65\\)"), "INVALID_SYNTAX", 4, 6);
        latexImportError(LaTeX.importExpression("$x+$"), "INVALID_SYNTAX", 3, 3);
        Assert.AreEqual("x+1", latexImport("x\\quad+\\qquad 1").getExpressionString());
        foreach (String input in new String[]{"x^\\quad2", "x^\\,2", "\\frac\\quad{x}{y}", "\\frac{x}\\quad{y}", "\\operatorname\\quad{rem}(x,y)"})
            Assert.IsFalse(LaTeX.importExpression(input).isSuccess(), input);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    // Cancellation resource/synchronization adapters remain inside the existing API suite.
    private sealed class CancelDomain : IDisposable {
        internal readonly int id = mXparser.acquireCancellationTokenId();
        public void Dispose() { mXparser.releaseCancellationTokenId(id); }
    }
    private sealed class CancelCounter {
        private int value;
        internal int get() { return Volatile.Read(ref value); }
        internal int incrementAndGet() { return Interlocked.Increment(ref value); }
    }
    private sealed class CancelFlag {
        private int value;
        internal bool get() { return Volatile.Read(ref value) != 0; }
        internal void set(bool next) { Volatile.Write(ref value, next ? 1 : 0); }
        internal bool compareAndSet(bool previous, bool next) {
            return Interlocked.CompareExchange(ref value, next ? 1 : 0, previous ? 1 : 0) == (previous ? 1 : 0);
        }
    }
    private sealed class CancelLatch {
        private int remaining;
        private readonly ManualResetEventSlim signal;
        internal CancelLatch(int count) { remaining = count; signal = new ManualResetEventSlim(count == 0); }
        internal void countDown() { if (Interlocked.Decrement(ref remaining) <= 0) signal.Set(); }
        internal bool Wait(int seconds) { return signal.Wait(TimeSpan.FromSeconds(seconds)); }
        internal long getCount() { return Math.Max(0, Volatile.Read(ref remaining)); }
    }
    private sealed class CancelGateState {
        internal readonly CancelLatch entered = new CancelLatch(1), proceed = new CancelLatch(1);
        internal readonly CancelFlag armed = new CancelFlag();
        internal readonly CancelCounter calls = new CancelCounter();
        internal Action action;
        internal int skipCalls;
        internal void visit() {
            calls.incrementAndGet();
            if (armed.get() && skipCalls > 0) { skipCalls--; return; }
            if (!armed.compareAndSet(true, false)) return;
            entered.countDown();
            if (action != null) { action(); return; }
            Assert.IsTrue(proceed.Wait(15), "Cancellation callback release timed out");
        }
    }
    private sealed class CancelGate : FunctionExtension {
        internal readonly CancelGateState state;
        private double value;
        internal CancelGate(CancelGateState state) { this.state = state; }
        public int getParametersNumber() { return 1; }
        public String getParameterName(int index) { return "x"; }
        public void setParameterValue(int index, double value) { this.value = value; }
        public double calculate() { state.visit(); return value; }
        public FunctionExtension clone() { return new CancelGate(state); }
    }
    private sealed class CancelExecutor {
        private readonly SemaphoreSlim slots;
        private readonly List<System.Threading.Tasks.Task> submitted = new List<System.Threading.Tasks.Task>();
        internal CancelExecutor(int workers) { slots = new SemaphoreSlim(workers); }
        internal System.Threading.Tasks.Task<T> submit<T>(Func<T> calculation) {
            var task = System.Threading.Tasks.Task.Factory.StartNew(() => {
                slots.Wait();
                try { return calculation(); }
                finally { slots.Release(); }
            }, System.Threading.CancellationToken.None, System.Threading.Tasks.TaskCreationOptions.LongRunning,
               System.Threading.Tasks.TaskScheduler.Default);
            submitted.Add(task);
            return task;
        }
        internal System.Threading.Tasks.Task submit(Action action) { return submit(() => { action(); return true; }); }
        internal void Finish() {
            Assert.IsTrue(System.Threading.Tasks.Task.WaitAll(submitted.ToArray(), 15000), "Worker did not finish");
            slots.Dispose();
        }
    }
    private static void cancelAwait(CancelLatch latch) { Assert.IsTrue(latch.Wait(15), "Worker never reached callback"); }
    private static void cancelShutdown(CancelExecutor pool) { pool.Finish(); }
    private static T cancelResult<T>(System.Threading.Tasks.Task<T> task) {
        Assert.IsTrue(task.Wait(15000), "Worker timed out");
        return task.GetAwaiter().GetResult();
    }
    private static void cancelResult(System.Threading.Tasks.Task task) { Assert.IsTrue(task.Wait(15000), "Worker timed out"); }
    private static double cancelDuring(Func<double> calculation, CancelGateState state, int id) {
        CancelExecutor pool = new CancelExecutor(1);state.armed.set(true);
        var result = pool.submit(calculation);
        try { cancelAwait(state.entered);mXparser.cancelCalculation(id);state.proceed.countDown();return cancelResult(result); }
        finally { state.proceed.countDown();cancelShutdown(pool); }
    }
    private static double[] cancelPair(int first, int second, bool global) {
        CancelGateState a = new CancelGateState(), b = new CancelGateState();
        Expression ea = new Expression("sum(i,1,100,gate(i))",new Function("gate",new CancelGate(a)));
        Expression eb = new Expression("sum(i,1,100,gate(i))",new Function("gate",new CancelGate(b)));
        CancelExecutor pool = new CancelExecutor(2);a.armed.set(true);b.armed.set(true);
        var fa = pool.submit(() => first < 0 ? ea.calculate() : ea.calculateWithCancel(first));
        var fb = pool.submit(() => second < 0 ? eb.calculate() : eb.calculateWithCancel(second));
        try {
            cancelAwait(a.entered);cancelAwait(b.entered);
            if (global) mXparser.cancelCurrentCalculation();else mXparser.cancelCalculation(first < 0 ? second : first);
            a.proceed.countDown();b.proceed.countDown();return new double[]{cancelResult(fa),cancelResult(fb)};
        } finally { a.proceed.countDown();b.proceed.countDown();cancelShutdown(pool);if(global)mXparser.resetCancelCurrentCalculationFlag(); }
    }
    private static int cancelFrame(Expression expression) {
        return (int)typeof(Expression).GetField("activeCancelId",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(expression);
    }
    private static void cancelNaN(double value) { Assert.IsTrue(Double.IsNaN(value)); }
    private sealed class CancelRandom : Random {
        private readonly int id;
        private readonly CancelCounter calls;
        internal CancelRandom(int id, CancelCounter calls) { this.id=id;this.calls=calls; }
        public override double NextDouble() { if(calls.incrementAndGet()==2)mXparser.cancelCalculation(id);return 0; }
    }

    [TestMethod]
    public void testApi0423() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: legacy signatures, null, varargs and ID0";
        TestCommonTools.consolePrintTestApiStart(423, testDescr);
        Expression e = new Expression("2+2");
        CalcStepsRegister csr = new CalcStepsRegister();
        Assert.AreEqual(4, e.calculate());
        Assert.AreEqual(4, e.calculate((CalcStepsRegister)null));
        Assert.AreEqual(4, e.calculate(csr));
        Assert.IsFalse(csr.calcStepRecords.Count == 0);
        Assert.AreEqual(4, e.calculateWithCancel(0));
        Assert.AreEqual(4, e.calculateWithCancel(csr, 0));
        Argument a = new Argument("a=2+2");
        Assert.AreEqual(a.getArgumentValue(), a.getArgumentValueWithCancel((CalcStepsRegister)null, 0));
        Function f = new Function("f(x)=x*x");
        Assert.AreEqual(4, f.calculate(2));
        Assert.AreEqual(4, f.calculateWithCancel(new double[]{2}, 0));
        Assert.AreEqual(4, f.calculateWithCancel(new Argument[]{new Argument("x",2)}, 0));
        cancelNaN(f.calculate((double[])null));
        cancelNaN(f.calculateWithCancel((double[])null, 0));
        Func<double> oldReference = e.calculate;
        Assert.AreEqual(4, oldReference());
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0424() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: all 143 public calculation entries validate ID before work";
        TestCommonTools.consolePrintTestApiStart(424, testDescr);
        Type[] classes = {typeof(Expression),typeof(Argument),typeof(Function),typeof(RecursiveArgument),
            typeof(BooleanAlgebra),typeof(Calculus),typeof(MathFunctions),typeof(NumberTheory),
            typeof(ProbabilityDistributions),typeof(SpecialFunctions),typeof(Statistics)};
        int count = 0;
        foreach(Type type in classes) foreach(var method in type.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.DeclaredOnly)) {
            if (!method.Name.EndsWith("WithCancel")) continue;
            count++;
            object receiver = type==typeof(Expression)?(object)new Expression("2+2"):type==typeof(Argument)?(object)new Argument("a",4):
                type==typeof(Function)?(object)new Function("f(x)=x*x"):type==typeof(RecursiveArgument)?(object)new RecursiveArgument("r(n)=n"):null;
            var parameters=method.GetParameters();object[] values=new object[parameters.Length];
            for(int i=0;i<values.Length;i++)values[i]=parameters[i].ParameterType==typeof(int)?(object)0:
                parameters[i].ParameterType==typeof(long)?(object)0L:parameters[i].ParameterType==typeof(double)?(object)0.0:
                parameters[i].ParameterType==typeof(bool)?(object)false:null;
            foreach(int invalid in new int[]{-1,32768,int.MinValue,int.MaxValue}) {
                values[values.Length-1]=invalid;
                var failure=Assert.ThrowsException<System.Reflection.TargetInvocationException>(()=>method.Invoke(receiver,values),method.ToString());
                Assert.IsTrue(failure.InnerException is ArgumentOutOfRangeException,method.ToString());
            }
        }
        Assert.AreEqual(143, count);
        // Invalid IDs must be rejected before evaluating user callbacks or dependent parameters.
        CancelGateState callback = new CancelGateState();
        Function gate = new Function("gate", new CancelGate(callback));
        Expression expression = new Expression("gate(1)", gate);
        Argument dependent = new Argument("a=gate(1)", gate);
        Function function = new Function("f(x)=gate(x)", gate);
        RecursiveArgument recursive = new RecursiveArgument("r(n)=gate(n)", gate);
        foreach (int invalid in  new int[]{-1, 32768, int.MinValue, int.MaxValue}) {
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => expression.calculateWithCancel(invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => expression.calculateWithCancel(new CalcStepsRegister(), invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => dependent.getArgumentValueWithCancel(invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => dependent.getArgumentValueWithCancel(new CalcStepsRegister(), invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => function.calculateWithCancel(invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => function.calculateWithCancel(new CalcStepsRegister(), invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => function.calculateWithCancel(new double[]{1}, invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => function.calculateWithCancel(new Argument[]{dependent}, invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => gate.calculateWithCancel(new double[]{1}, invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => recursive.getArgumentValueWithCancel(1.0, invalid));
            Assert.AreEqual(0, callback.calls.get(), "Invalid ID executed a user callback");
        }
        Assert.AreEqual(1, expression.calculateWithCancel(0));
        Assert.IsTrue(callback.calls.get() > 0, "Positive control must execute the same callback");

        foreach (int invalid in  new int[]{-1,32768,int.MinValue,int.MaxValue}) {
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => mXparser.cancelCalculation(invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => mXparser.resetCalculationCancellation(invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => mXparser.isCalculationCancelled(invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => mXparser.reserveCancellationTokenId(invalid));
            Assert.ThrowsException<ArgumentOutOfRangeException>( () => mXparser.releaseCancellationTokenId(invalid));
        }
        Assert.ThrowsException<ArgumentOutOfRangeException>( () => mXparser.reserveCancellationTokenId(0));
        Assert.ThrowsException<ArgumentOutOfRangeException>( () => mXparser.releaseCancellationTokenId(0));
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0425() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: global OR domain, sticky state and default options";
        TestCommonTools.consolePrintTestApiStart(425, testDescr);
        using (CancelDomain a = new CancelDomain()) using (CancelDomain b = new CancelDomain()) {
            Assert.IsFalse(mXparser.isCalculationCancelled(a.id));
            mXparser.cancelCalculation(a.id);
            Assert.IsTrue(mXparser.isCalculationCancelled(a.id));
            Assert.IsFalse(mXparser.isCalculationCancelled(b.id));
            Assert.IsFalse(mXparser.isCurrentCalculationCancelled());
            mXparser.cancelCurrentCalculation();
            Assert.IsTrue(mXparser.isCalculationCancelled(b.id));
            foreach (int invalid in  new int[]{-1, 32768, int.MinValue, int.MaxValue})
                Assert.ThrowsException<ArgumentOutOfRangeException>( () => mXparser.isCalculationCancelled(invalid));
            mXparser.setDefaultOptions();
            Assert.IsFalse(mXparser.isCalculationCancelled(b.id));
            Assert.IsTrue(mXparser.isCalculationCancelled(a.id));
            Assert.IsFalse(mXparser.reserveCancellationTokenId(a.id));
            cancelNaN(new Expression("sum(i,1,10,i)").calculateWithCancel(a.id));
            Assert.IsTrue(mXparser.isCalculationCancelled(a.id));
            mXparser.resetCalculationCancellation(a.id);
            Assert.IsFalse(mXparser.isCalculationCancelled(a.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0426() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: cross-thread publication and adjacent atomic bits";
        TestCommonTools.consolePrintTestApiStart(426, testDescr);
        int[] ids = {1,2,3,4,31,32,63,64,32767};
        CancelExecutor pool = new CancelExecutor(ids.Length);
        foreach (int id in ids) Assert.IsTrue(mXparser.reserveCancellationTokenId(id));
        try {
            List<System.Threading.Tasks.Task> work = new List<System.Threading.Tasks.Task>();
            CancelLatch start = new CancelLatch(1);
            foreach (int id in ids) work.Add(pool.submit(() => { cancelAwait(start); mXparser.cancelCalculation(id); return (object)null; }));
            start.countDown();
            foreach (System.Threading.Tasks.Task f in work) cancelResult(f);
            foreach (int id in ids) Assert.IsTrue(mXparser.isCalculationCancelled(id));
            work.Clear();
            foreach (int id in ids) work.Add(pool.submit(() => mXparser.resetCalculationCancellation(id)));
            foreach (System.Threading.Tasks.Task f in work) cancelResult(f);
            foreach (int id in ids) Assert.IsFalse(mXparser.isCalculationCancelled(id));
            CancelLatch listening = new CancelLatch(1);
            System.Threading.Tasks.Task<bool> consumer = pool.submit(() => {
                listening.countDown();
                long deadline = System.Diagnostics.Stopwatch.GetTimestamp() + 10 * System.Diagnostics.Stopwatch.Frequency;
                while (!mXparser.isCalculationCancelled(31)) if (System.Diagnostics.Stopwatch.GetTimestamp() > deadline) return false;
                return true;
            });
            cancelAwait(listening);
            mXparser.cancelCalculation(31); // No following barrier publishes this write to the consumer.
            Assert.IsTrue(cancelResult(consumer));
            // Global publication uses the original volatile flag, through either API.
            var signalField=typeof(mXparser).GetField("cancelCurrentCalculationFlag",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
            Assert.IsTrue(Array.IndexOf(signalField.GetRequiredCustomModifiers(),typeof(System.Runtime.CompilerServices.IsVolatile))>=0);
            foreach (bool legacy in  new bool[]{true, false}) {
                CancelLatch globalListening = new CancelLatch(1);
                System.Threading.Tasks.Task<bool> globalConsumer = pool.submit(() => {
                    globalListening.countDown();
                    long deadline = System.Diagnostics.Stopwatch.GetTimestamp() + 10 * System.Diagnostics.Stopwatch.Frequency;
                    while (!mXparser.isCurrentCalculationCancelled())
                        if (System.Diagnostics.Stopwatch.GetTimestamp() > deadline) return false;
                    return mXparser.isCalculationCancelled(0) && mXparser.isCalculationCancelled(32);
                });
                cancelAwait(globalListening);
                if (legacy) mXparser.cancelCurrentCalculation();
                else mXparser.cancelCalculation(0);
                Assert.IsTrue(cancelResult(globalConsumer));
                if (legacy) mXparser.resetCalculationCancellation(0);
                else mXparser.resetCancelCurrentCalculationFlag();
                Assert.IsFalse(mXparser.isCurrentCalculationCancelled());
                Assert.IsFalse(mXparser.isCalculationCancelled(0));
                Assert.IsFalse(mXparser.isCalculationCancelled(32));
                Assert.IsTrue(mXparser.isCalculationCancelled(31));
            }

        } finally {
            cancelShutdown(pool);
            foreach (int id in ids) mXparser.releaseCancellationTokenId(id);
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0427() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: reserve/acquire clear only successfully claimed signals";
        TestCommonTools.consolePrintTestApiStart(427, testDescr);
        int id = 31;
        mXparser.cancelCalculation(id);
        Assert.IsTrue(mXparser.reserveCancellationTokenId(id));
        try {
            Assert.IsFalse(mXparser.isCalculationCancelled(id));
            mXparser.cancelCalculation(id);
            Assert.IsFalse(mXparser.reserveCancellationTokenId(id));
            Assert.IsTrue(mXparser.isCalculationCancelled(id));
        } finally { mXparser.releaseCancellationTokenId(id); }
        for (int i=1;i<=32767;i++) mXparser.cancelCalculation(i);
        try { using (CancelDomain acquired = new CancelDomain()) {
            Assert.IsFalse(mXparser.isCalculationCancelled(acquired.id));
            Assert.IsTrue(mXparser.isCalculationCancelled(acquired.id == 1 ? 2 : 1));
        } } finally { for (int i=1;i<=32767;i++) mXparser.resetCalculationCancellation(i); }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0428() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: exhaustion, reuse and simultaneous unique acquire";
        TestCommonTools.consolePrintTestApiStart(428, testDescr);
        HashSet<int> reserved = new HashSet<int>();
        try {
            for (int i=1;i<=32767;i++) Assert.IsTrue(reserved.Add(mXparser.acquireCancellationTokenId()));
            Assert.ThrowsException<InvalidOperationException>( () => mXparser.acquireCancellationTokenId());
            mXparser.releaseCancellationTokenId(32); reserved.Remove(32);
            Assert.AreEqual(32,mXparser.acquireCancellationTokenId()); reserved.Add(32);
        } finally { foreach (int id in reserved) mXparser.releaseCancellationTokenId(id); }
        CancelExecutor pool=new CancelExecutor(8);
        CancelLatch start=new CancelLatch(1);
        List<System.Threading.Tasks.Task<int>> futures=new List<System.Threading.Tasks.Task<int>>(); reserved.Clear();
        try {
            for(int i=0;i<8;i++) futures.Add(pool.submit(() => { cancelAwait(start); return mXparser.acquireCancellationTokenId(); }));
            start.countDown();
            foreach (System.Threading.Tasks.Task<int> f in futures) Assert.IsTrue(reserved.Add(cancelResult(f)));
        } finally { start.countDown(); cancelShutdown(pool); foreach (int id in reserved)mXparser.releaseCancellationTokenId(id); }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0429() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: release order, neighbours and unreserved rejection";
        TestCommonTools.consolePrintTestApiStart(429, testDescr);
        Assert.IsTrue(mXparser.reserveCancellationTokenId(31));
        Assert.IsTrue(mXparser.reserveCancellationTokenId(30));
        try {
            mXparser.cancelCalculation(31); mXparser.cancelCalculation(30);
            mXparser.releaseCancellationTokenId(31);
            Assert.IsTrue(mXparser.reserveCancellationTokenId(31));
            Assert.IsFalse(mXparser.isCalculationCancelled(31));
            Assert.IsTrue(mXparser.isCalculationCancelled(30));
        } finally { mXparser.releaseCancellationTokenId(31); mXparser.releaseCancellationTokenId(30); }
        mXparser.cancelCalculation(31);
        Assert.ThrowsException<InvalidOperationException>( () => mXparser.releaseCancellationTokenId(31));
        Assert.IsTrue(mXparser.isCalculationCancelled(31));
        mXparser.resetCalculationCancellation(31);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0430() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: two workers with independent domains";
        TestCommonTools.consolePrintTestApiStart(430, testDescr);
        using (CancelDomain a=new CancelDomain()) using (CancelDomain b=new CancelDomain()) {
            double[] values=cancelPair(a.id,b.id,false);
            cancelNaN(values[0]);Assert.AreEqual(5050,values[1]);
            Assert.IsFalse(mXparser.isCurrentCalculationCancelled());
            Assert.IsFalse(mXparser.isCalculationCancelled(b.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0431() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: a separate controller globally cancels both workers";
        TestCommonTools.consolePrintTestApiStart(431, testDescr);
        using (CancelDomain a=new CancelDomain()) using (CancelDomain b=new CancelDomain()) {
            double[] values=cancelPair(a.id,b.id,true);cancelNaN(values[0]);cancelNaN(values[1]);
            Assert.IsFalse(mXparser.isCalculationCancelled(a.id));
            Assert.IsFalse(mXparser.isCalculationCancelled(b.id));
            Assert.AreEqual(55,new Expression("sum(i,1,10,i)").calculateWithCancel(a.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0432() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: legacy and token calculations side by side";
        TestCommonTools.consolePrintTestApiStart(432, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            double[] values=cancelPair(-1,a.id,false);Assert.AreEqual(5050,values[0]);cancelNaN(values[1]);
            mXparser.resetCalculationCancellation(a.id);
            values=cancelPair(-1,a.id,true);cancelNaN(values[0]);cancelNaN(values[1]);
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0433() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: deliberate shared ID group and explicit reset";
        TestCommonTools.consolePrintTestApiStart(433, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            double[] values=cancelPair(a.id,a.id,false);cancelNaN(values[0]);cancelNaN(values[1]);
            Assert.IsTrue(mXparser.isCalculationCancelled(a.id));mXparser.resetCalculationCancellation(a.id);
            Assert.AreEqual(5050,new Expression("sum(i,1,100,i)").calculateWithCancel(a.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0434() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: pre-cancel first reduction and reset";
        TestCommonTools.consolePrintTestApiStart(434, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            mXparser.cancelCalculation(a.id);cancelNaN(new Expression("sum(i,1,10,i)").calculateWithCancel(a.id));
            mXparser.resetCalculationCancellation(a.id);Assert.AreEqual(55,new Expression("sum(i,1,10,i)").calculateWithCancel(a.id));
            mXparser.cancelCurrentCalculation();cancelNaN(new Expression("sum(i,1,10,i)").calculate());
            mXparser.resetCancelCurrentCalculationFlag();
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0435() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: cached literal, free and recursive base fast returns";
        TestCommonTools.consolePrintTestApiStart(435, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            Expression e=new Expression("7");e.calculateWithCancel(a.id);e.calculateWithCancel(a.id);
            RecursiveArgument r=new RecursiveArgument("r(n)=n");r.addBaseCase(2,7);
            mXparser.cancelCalculation(a.id);
            Assert.AreEqual(7,e.calculateWithCancel(a.id));
            Assert.AreEqual(7,new Argument("a",7).getArgumentValueWithCancel(a.id));
            Assert.AreEqual(7,r.getArgumentValueWithCancel(2.0,a.id));
            Assert.IsTrue(mXparser.isCalculationCancelled(a.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0436() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: replay propagates existing negative evaluator result";
        TestCommonTools.consolePrintTestApiStart(436, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            foreach (int id in new int[]{a.id,0}) {
                CancelGateState s=new CancelGateState();s.action=() => mXparser.cancelCalculation(id);
                Expression e=new Expression("gate(1)+2",new Function("gate",new CancelGate(s)));
                Assert.AreEqual(3,e.calculateWithCancel(id));
                s.armed.set(true);cancelNaN(e.calculateWithCancel(id));
                mXparser.resetCalculationCancellation(id);Assert.AreEqual(3,e.calculateWithCancel(id));
            }
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0437() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: active frame restored after result, cancellation and exception";
        TestCommonTools.consolePrintTestApiStart(437, testDescr);
        using (CancelDomain a=new CancelDomain()) using (CancelDomain b=new CancelDomain()) {
            CancelGateState s=new CancelGateState();Expression e=new Expression("gate(1)+2",new Function("gate",new CancelGate(s)));
            Assert.AreEqual(3,e.calculateWithCancel(a.id));Assert.AreEqual(0,cancelFrame(e));
            s.action=() => mXparser.cancelCalculation(a.id);s.armed.set(true);cancelNaN(e.calculateWithCancel(a.id));
            Assert.AreEqual(0,cancelFrame(e));
            s.action=() => {throw new InvalidOperationException("test callback");};s.armed.set(true);
            cancelNaN(e.calculateWithCancel(b.id));Assert.AreEqual(0,cancelFrame(e));
            Assert.AreEqual(3,e.calculateWithCancel(b.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0438() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: nested independent expression retains its own ID on the same worker";
        TestCommonTools.consolePrintTestApiStart(438, testDescr);
        using (CancelDomain a=new CancelDomain()) using (CancelDomain b=new CancelDomain()) {
            CancelGateState s=new CancelGateState();Expression inner=new Expression("sum(i,1,10,i)");
            s.action=() => {mXparser.cancelCalculation(a.id);Assert.AreEqual(55,inner.calculateWithCancel(b.id));};
            s.armed.set(true);Expression outer=new Expression("gate(1)+2",new Function("gate",new CancelGate(s)));
            cancelNaN(outer.calculateWithCancel(a.id));Assert.AreEqual(0,cancelFrame(inner));Assert.AreEqual(0,cancelFrame(outer));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0439() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: active ID excluded from clones and trusted serialization";
        TestCommonTools.consolePrintTestApiStart(439, testDescr);
        using (CancelDomain a=new CancelDomain()) using (CancelDomain b=new CancelDomain()) {
            Expression e=new Expression("2+2");
            var field=typeof(Expression).GetField("activeCancelId",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
            field.SetValue(e,a.id);Assert.IsTrue(Attribute.IsDefined(field,typeof(NonSerializedAttribute)));
            var clone=typeof(Expression).GetMethod("clone",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
            Expression shallow=(Expression)clone.Invoke(e,null),independent=e.cloneForThreadSafe();
            Assert.AreEqual(0,cancelFrame(shallow));Assert.AreEqual(0,cancelFrame(independent));
            Assert.AreEqual(4,independent.calculateWithCancel(b.id));
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            try {
                Expression restored=SerializationUtils.deserializeFromBytes<Expression>(SerializationUtils.serializeToBytes(e));
                Assert.IsNotNull(restored);Assert.AreEqual(0,cancelFrame(restored));Assert.AreEqual(4,restored.calculateWithCancel(b.id));
            } finally {SerializationUtils.disableBinarySerialization();field.SetValue(e,0);}
            CancelGateState s=new CancelGateState();CancelGate original=new CancelGate(s);CancelGate copied=(CancelGate)original.clone();
            Assert.AreSame(original.state,copied.state);s.action=() => {};s.armed.set(true);original.calculate();copied.calculate();
            Assert.AreEqual(0,s.entered.getCount());Assert.IsFalse(s.armed.get());
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0440() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: dependent Argument and runtime Function propagation with trace";
        TestCommonTools.consolePrintTestApiStart(440, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            CancelGateState s=new CancelGateState();Function gate=new Function("gate",new CancelGate(s));
            Argument x=new Argument("x=sum(i,1,100,gate(i))",gate);Function f=new Function("f(t)=x+t");f.addDefinitions(x);
            Assert.AreEqual(5050,x.getArgumentValueWithCancel(a.id));Assert.AreEqual(5051,f.calculateWithCancel(new double[]{1},a.id));
            cancelNaN(cancelDuring(() => x.getArgumentValueWithCancel(new CalcStepsRegister(),a.id),s,a.id));
            mXparser.resetCalculationCancellation(a.id);
            CancelGateState t=new CancelGateState();Argument y=new Argument("y=sum(i,1,100,gate(i))",new Function("gate",new CancelGate(t)));
            Function g=new Function("g(t)=y+t");g.addDefinitions(y);g.setArgumentValue(0,1);
            cancelNaN(cancelDuring(() => g.calculateWithCancel(new CalcStepsRegister(),a.id),t,a.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0441() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: all typed Function entries and dependent argument arrays";
        TestCommonTools.consolePrintTestApiStart(441, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            for(int variant=0;variant<4;variant++) {
                CancelGateState s=new CancelGateState();Function f=new Function("f(x)=sum(i,1,x,gate(i))",new Function("gate",new CancelGate(s)));f.setArgumentValue(0,100);
                int v=variant;
                Func<double> call=() => v==0?f.calculateWithCancel(new double[]{100},a.id):v==1?f.calculateWithCancel(new Argument[]{new Argument("x",100)},a.id):v==2?f.calculateWithCancel(new CalcStepsRegister(),a.id):f.calculateWithCancel(a.id);
                Assert.AreEqual(5050,call());cancelNaN(cancelDuring(call,s,a.id));mXparser.resetCalculationCancellation(a.id);
            }
            CancelGateState parameterState=new CancelGateState();Argument dependent=new Argument("x=sum(i,1,100,gate(i))",new Function("gate",new CancelGate(parameterState)));
            Function parameterFunction=new Function("f(x)=x");cancelNaN(cancelDuring(() => parameterFunction.calculateWithCancel(new Argument[]{dependent},a.id),parameterState,a.id));
            cancelNaN(parameterFunction.calculateWithCancel((double[])null,a.id));cancelNaN(parameterFunction.calculateWithCancel(new double[0],a.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0442() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: recursive Argument and Function including cloned callback rendezvous";
        TestCommonTools.consolePrintTestApiStart(442, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            CancelGateState s=new CancelGateState();Function gate=new Function("gate",new CancelGate(s));
            RecursiveArgument r=new RecursiveArgument("r(n)=r(n-1)+gate(n)",gate);r.addBaseCase(0,0);
            Assert.AreEqual(55,r.getArgumentValueWithCancel(10.0,a.id));
            r=new RecursiveArgument("r(n)=r(n-1)+gate(n)",gate);r.addBaseCase(0,0);RecursiveArgument cold=r;
            cancelNaN(cancelDuring(() => cold.getArgumentValueWithCancel(10.0,a.id),s,a.id));mXparser.resetCalculationCancellation(a.id);
            CancelGateState t=new CancelGateState();Function recursive=new Function("f(n)=if(n<=0,0,f(n-1)+gate(n))",new Function("gate",new CancelGate(t)));
            Assert.AreEqual(55,recursive.calculateWithCancel(new double[]{10},a.id));
            cancelNaN(cancelDuring(() => recursive.calculateWithCancel(new double[]{10},a.id),t,a.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0443() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: IF/IFF preserve lazy inactive branches";
        TestCommonTools.consolePrintTestApiStart(443, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            foreach (String text in new String[]{"if(1,sum(i,1,10,gate(i)),other(99))","iff(1,sum(i,1,10,gate(i)),1,other(99))"}) {
                CancelGateState s=new CancelGateState(),other=new CancelGateState();
                Expression e=new Expression(text,new Function("gate",new CancelGate(s)),new Function("other",new CancelGate(other)));
                Assert.AreEqual(55,e.calculateWithCancel(a.id));Assert.AreEqual(0,other.calls.get());
                cancelNaN(cancelDuring(() => e.calculateWithCancel(a.id),s,a.id));Assert.AreEqual(0,other.calls.get());mXparser.resetCalculationCancellation(a.id);
            }
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0444() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: iteration, sample variance and range parameter expressions";
        TestCommonTools.consolePrintTestApiStart(444, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            String[] operators={"sum","prod","avg","vari","stdi"};double[] expected={15,120,3,2.5,Math.Sqrt(2.5)};
            for(int i=0;i<operators.Length;i++) {
                CancelGateState s=new CancelGateState();Expression e=new Expression(operators[i]+"(i,1,5,gate(i))",new Function("gate",new CancelGate(s)));
                Assert.AreEqual(expected[i],e.calculateWithCancel(a.id),1e-12);
                double cancelledValue=cancelDuring(() => e.calculateWithCancel(a.id),s,a.id);
                Assert.IsTrue(Double.IsNaN(cancelledValue),operators[i]+" returned "+cancelledValue);
                mXparser.resetCalculationCancellation(a.id);
            }
            foreach (String range in new String[]{"sum(i,gate(1),10,i)","sum(i,1,gate(10),i)","sum(i,1,10,i,gate(1))"}) {
                CancelGateState s=new CancelGateState();Expression e=new Expression(range,new Function("gate",new CancelGate(s)));
                cancelNaN(cancelDuring(() => e.calculateWithCancel(a.id),s,a.id));mXparser.resetCalculationCancellation(a.id);
            }
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0445() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: calculus helpers and all expression-valued calculus parameters";
        TestCommonTools.consolePrintTestApiStart(445, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            for(int variant=0;variant<4;variant++) {
                CancelGateState s=new CancelGateState();Argument x=new Argument("x",0.5);
                Expression f=new Expression(variant==2?"gate(x)-0.5":variant==3?"gate(x)^2":"gate(x)",x,new Function("gate",new CancelGate(s)));
                int v=variant;
                Func<double> call=() => v==0?Calculus.derivativeWithCancel(f,x,0.5,Calculus.GENERAL_DERIVATIVE,1e-8,20,a.id):v==1?Calculus.integralTrapezoidWithCancel(f,x,0,1,1e-8,20,a.id):v==2?Calculus.solveBrentWithCancel(f,x,0,1,1e-8,20,a.id):Calculus.derivativeNthWithCancel(f,2,x,0.5,Calculus.RIGHT_DERIVATIVE,1e-8,20,a.id);
                Assert.AreEqual(new double[]{1,0.5,0.5,2}[variant],call(),1e-5);
                if (variant == 2) s.skipCalls = 2; // Reach Brent's iteration, past its endpoint/early-return paths.
                cancelNaN(cancelDuring(call,s,a.id));mXparser.resetCalculationCancellation(a.id);
            }
            foreach (String text in new String[]{"der(x,x,gate(0.5))","der(x,x,0.5,gate(0.00000001),20)","der(x,x,0.5,0.00000001,gate(20))","dern(x^2,gate(2),x)","int(x,x,gate(0),1)","solve(x-0.5,x,0,gate(1))","diff(x,x,gate(1))"}) {
                CancelGateState s=new CancelGateState();Expression e=new Expression(text,new Argument("x",0.5),new Function("gate",new CancelGate(s)));
                Assert.IsTrue(e.checkSyntax(),e.getErrorMessage());
                double cancelledValue=cancelDuring(() => e.calculateWithCancel(a.id),s,a.id);
                if (text.StartsWith("solve(")) {
                    // A cancelled bound can leave Brent with NaN endpoint values, skip its
                    // controlled loop and return b. Preserve this existing global behaviour.
                    Assert.AreEqual(1,cancelledValue);
                    Assert.IsTrue(mXparser.isCalculationCancelled(a.id));
                    CancelGateState legacyState=new CancelGateState();
                    Expression legacy=new Expression(text,new Argument("x",0.5),new Function("gate",new CancelGate(legacyState)));
                    try { Assert.AreEqual(cancelledValue,cancelDuring(legacy.calculate,legacyState,0)); }
                    finally { mXparser.resetCancelCurrentCalculationFlag(); }
                } else Assert.IsTrue(Double.IsNaN(cancelledValue),text+" returned "+cancelledValue);
                mXparser.resetCalculationCancellation(a.id);
            }
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0446() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: foreign expression syntax frame and base conversion";
        TestCommonTools.consolePrintTestApiStart(446, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            var syntax=typeof(Expression).GetMethod("checkSyntaxWithCancel",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
            Expression foreign=new Expression("b2.101");Assert.IsTrue((bool)syntax.Invoke(foreign,new object[]{"",false,a.id}));Assert.AreEqual(0,cancelFrame(foreign));
            Argument arg=new Argument("a=b2.101");Function fun=new Function("f(x)=x+b2.101");RecursiveArgument recursive=new RecursiveArgument("r(n)=n+b2.101");
            Expression e=new Expression("a+f(1)+r(1)",arg,fun,recursive);Assert.AreEqual(17,e.calculateWithCancel(a.id));
            mXparser.cancelCalculation(a.id);Expression pending=new Expression("a+f(1)+r(1)",new Argument("a=b2.101"),new Function("f(x)=x+b2.101"),new RecursiveArgument("r(n)=n+b2.101"));
            cancelNaN(pending.calculateWithCancel(a.id));Assert.AreEqual(0,cancelFrame(pending));
            mXparser.resetCalculationCancellation(a.id);Assert.IsTrue(new Expression("b2.101").checkSyntax());
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0447() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: getFunctionValues forwards ID without adding count-loop polls";
        TestCommonTools.consolePrintTestApiStart(447, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            Argument x=new Argument("x");Expression f=new Expression("gate(x)+1",x,new Function("gate",new CancelGate(new CancelGateState())));
            CollectionAssert.AreEqual(new double[]{1,2,3},MathFunctions.getFunctionValuesWithCancel(f,x,0,2,1,a.id));
            CollectionAssert.AreEqual(new double[]{3,2,1},MathFunctions.getFunctionValuesWithCancel(f,x,2,0,-1,a.id));
            CollectionAssert.AreEqual(new double[]{2},MathFunctions.getFunctionValuesWithCancel(f,x,1,1,1,a.id));
            Assert.IsNull(MathFunctions.getFunctionValuesWithCancel(f,x,0,2,0,a.id));
            mXparser.cancelCalculation(a.id);double[] samples=MathFunctions.getFunctionValuesWithCancel(f,x,0,2,1,a.id);
            Assert.AreEqual(3,samples.Length);foreach (double sample in samples)cancelNaN(sample);
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0448() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: NumberTheory rounding modes, sorting, bases and typed factor sentinels";
        TestCommonTools.consolePrintTestApiStart(448, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            foreach (bool canonical in new bool[]{true,false}) {
                if(canonical)mXparser.enableCanonicalRounding();else mXparser.disableCanonicalRounding();
                Assert.AreEqual(6,NumberTheory.sumWithCancel(new double[]{1,2,3},a.id));
                mXparser.cancelCalculation(a.id);cancelNaN(NumberTheory.sumWithCancel(new double[]{1,2,3},a.id));mXparser.resetCalculationCancellation(a.id);
            }
            CollectionAssert.AreEqual(new long[]{2,2,3},NumberTheory.primeFactorsWithCancel(12L,a.id));
            CollectionAssert.AreEqual(new double[]{2,2,3},NumberTheory.primeFactorsWithCancel(12.0,a.id));
            double[] sorted={3,1,2};CollectionAssert.AreEqual(new int[]{1,2,0},NumberTheory.sortAscWithCancel(sorted,a.id));CollectionAssert.AreEqual(new double[]{1,2,3},sorted);
            Assert.AreEqual(5,NumberTheory.convOthBase2DecimalWithCancel(2.0,new double[]{1,0,1},a.id));
            mXparser.cancelCalculation(a.id);Assert.AreEqual(0,NumberTheory.primeFactorsWithCancel(12L,a.id).Length);Assert.AreEqual(0,NumberTheory.primeFactorsWithCancel(12.0,a.id).Length);
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0449() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: mathematical families, exact integral sentinels and lcm exception";
        TestCommonTools.consolePrintTestApiStart(449, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            Assert.AreEqual(3628800,MathFunctions.factorialWithCancel(10,a.id));
            Assert.AreEqual(MathFunctions.binomCoeff(30,15),MathFunctions.binomCoeffWithCancel(30,15L,a.id));
            Assert.AreEqual(MathFunctions.harmonicNumber(10),MathFunctions.ordinaryHarmonicNumberWithCancel(10,a.id));
            Assert.AreEqual(MathFunctions.harmonicNumber(2.0,10),MathFunctions.generalizedHarmonicNumberWithCancel(2.0,10,a.id));
            Assert.AreEqual(MathFunctions.eulerNumber(10,4),MathFunctions.eulerNumberWithCancel(10,4,a.id));
            Assert.AreEqual(MathFunctions.Stirling1Number(10,4),MathFunctions.Stirling1NumberWithCancel(10,4,a.id));
            Assert.AreEqual(MathFunctions.Stirling2Number(10,4),MathFunctions.Stirling2NumberWithCancel(10,4,a.id));
            Assert.AreEqual(6765,MathFunctions.fibonacciNumberWithCancel(20,a.id));Assert.AreEqual(15127,MathFunctions.lucasNumberWithCancel(20,a.id));
            Assert.AreEqual(1,BooleanAlgebra.andVariadicWithCancel(new double[]{1,1},a.id));Assert.AreEqual(2.5,Statistics.varWithCancel(new double[]{1,2,3,4,5},a.id));
            Assert.AreEqual(SpecialFunctions.exponentialIntegralEi(2),SpecialFunctions.exponentialIntegralEiWithCancel(2,a.id));
            Assert.AreEqual(6,NumberTheory.gcdWithCancel(12L,18L,a.id));Assert.AreEqual(6,NumberTheory.gcdWithCancel(new long[]{12,18,24},a.id));
            Assert.AreEqual(72,NumberTheory.lcmWithCancel(new long[]{12,18,24},a.id));Assert.AreEqual(4,NumberTheory.primeCountWithCancel(10L,a.id));
            Assert.AreEqual(7,NumberTheory.numberOfDigitsWithCancel(123L,2L,a.id));Assert.AreEqual(2,NumberTheory.digitAtPositionWithCancel(123L,2,10,a.id));
            foreach (int id in new int[]{a.id,0}) {
                mXparser.cancelCalculation(id);
                Assert.AreEqual(0L,NumberTheory.gcdWithCancel(12L,18L,id));Assert.AreEqual(0L,NumberTheory.gcdWithCancel(new long[]{12,18,24},id));
                Assert.AreEqual(0L,NumberTheory.lcmWithCancel(new long[]{12,18,24},id));Assert.AreEqual(0L,NumberTheory.primeCountWithCancel(10L,id));
                Assert.AreEqual(0L,NumberTheory.numberOfDigitsWithCancel(123L,2L,id));Assert.AreEqual(0,NumberTheory.digitAtPositionWithCancel(123L,2,10,id));
                Assert.ThrowsException<DivideByZeroException>(() => NumberTheory.lcmWithCancel(12L,18L,id));
                if(id==0)Assert.ThrowsException<DivideByZeroException>(() => NumberTheory.lcm(12L,18L));
                cancelNaN(MathFunctions.factorialWithCancel(10,id));cancelNaN(MathFunctions.eulerNumberWithCancel(10,4,id));cancelNaN(MathFunctions.Stirling1NumberWithCancel(10,4,id));cancelNaN(MathFunctions.Stirling2NumberWithCancel(10,4,id));
                cancelNaN(MathFunctions.fibonacciNumberWithCancel(20,id));cancelNaN(MathFunctions.lucasNumberWithCancel(20,id));cancelNaN(MathFunctions.ordinaryHarmonicNumberWithCancel(10,id));cancelNaN(MathFunctions.generalizedHarmonicNumberWithCancel(2.0,10,id));
                cancelNaN(BooleanAlgebra.andVariadicWithCancel(new double[]{1,1},id));cancelNaN(Statistics.varWithCancel(new double[]{1,2,3},id));cancelNaN(SpecialFunctions.exponentialIntegralEiWithCancel(2,id));
                cancelNaN(new Expression("lcm(12,18)").calculateWithCancel(id));mXparser.resetCalculationCancellation(id);
            }
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0450() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: rejection sampling retains RNG identity and draw order";
        TestCommonTools.consolePrintTestApiStart(450, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            CancelCounter calls=new CancelCounter();
            Random random=new CancelRandom(a.id,calls);
            cancelNaN(ProbabilityDistributions.rndNormalWithCancel(0,1,random,a.id));Assert.AreEqual(2,calls.get());
            Assert.AreEqual(3,ProbabilityDistributions.rndNormalWithCancel(3,0,random,a.id));Assert.AreEqual(2,calls.get());
            mXparser.resetCalculationCancellation(a.id);
            Assert.AreEqual(ProbabilityDistributions.rndNormal(0,1,new Random(123)),ProbabilityDistributions.rndNormalWithCancel(0,1,new Random(123),a.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0451() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: syntax errors, corrected definitions and frame restoration";
        TestCommonTools.consolePrintTestApiStart(451, testDescr);
        mXparser.disableAttemptToFixExpStrMode(); // Keep the intended malformed input malformed in both APIs.
        using (CancelDomain a=new CancelDomain()) {
            Expression legacy=new Expression("1+"),token=new Expression("1+");cancelNaN(legacy.calculate());cancelNaN(token.calculateWithCancel(a.id));
            Assert.AreEqual(legacy.getErrorMessage(),token.getErrorMessage());Assert.AreEqual(0,cancelFrame(token));
            Argument bad=new Argument("a=1+");Expression e=new Expression("a",bad);cancelNaN(e.calculateWithCancel(a.id));
            bad.setArgumentExpressionString("2+2");Assert.AreEqual(4,e.calculateWithCancel(a.id));
            token.setExpressionString("2+2");Assert.IsTrue(token.checkSyntax());Assert.AreEqual(4,token.calculateWithCancel(a.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0452() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: exact nine legacy dispatch boundaries and positive private cores";
        TestCommonTools.consolePrintTestApiStart(452, testDescr);
        Expression e=new Expression("2+2");Argument a=new Argument("a=2+2");
        Function f=new Function("f(x)=x*x");f.setArgumentValue(0,2);
        RecursiveArgument r=new RecursiveArgument("r(n)=n+100");
        double[] actual={e.calculateWithCancel(0),e.calculateWithCancel((CalcStepsRegister)null,0),a.getArgumentValueWithCancel(0),a.getArgumentValueWithCancel((CalcStepsRegister)null,0),f.calculateWithCancel(0),f.calculateWithCancel((CalcStepsRegister)null,0),f.calculateWithCancel(new double[]{2},0),f.calculateWithCancel(new Argument[]{new Argument("x",2)},0),r.getArgumentValueWithCancel(2.0,0)};
        CollectionAssert.AreEqual(new double[]{4,4,4,4,4,4,4,4,102},actual);
        Assert.IsFalse(typeof(Expression).GetMethod("calculate",new Type[0]).IsVirtual);
        Assert.IsFalse(typeof(Argument).GetMethod("getArgumentValue",new Type[0]).IsVirtual);
        Assert.IsFalse(typeof(Function).GetMethod("calculate",new Type[0]).IsVirtual);
        using (CancelDomain id=new CancelDomain()) {
            Assert.AreEqual(4,e.calculateWithCancel(id.id));Assert.AreEqual(4,e.calculateWithCancel((CalcStepsRegister)null,id.id));
            Assert.AreEqual(4,a.getArgumentValueWithCancel(id.id));Assert.AreEqual(4,a.getArgumentValueWithCancel((CalcStepsRegister)null,id.id));
            Assert.AreEqual(4,f.calculateWithCancel(id.id));Assert.AreEqual(4,f.calculateWithCancel((CalcStepsRegister)null,id.id));
            Assert.AreEqual(4,f.calculateWithCancel(new double[]{2},id.id));Assert.AreEqual(4,f.calculateWithCancel(new Argument[]{new Argument("x",2)},id.id));
            Assert.AreEqual(102,r.getArgumentValueWithCancel(2.0,id.id));
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0453() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: explicit mathematical names and inherited no-index RecursiveArgument getter";
        TestCommonTools.consolePrintTestApiStart(453, testDescr);
        using (CancelDomain a=new CancelDomain()) {
            Assert.AreEqual(MathFunctions.harmonicNumber(2.0,3),MathFunctions.generalizedHarmonicNumberWithCancel(2.0,3,a.id));
            Assert.AreEqual(MathFunctions.harmonicNumber(2),MathFunctions.ordinaryHarmonicNumberWithCancel(2,a.id));
            Assert.AreEqual(6,NumberTheory.sum(1,2,3));Assert.AreEqual(6,NumberTheory.sumWithCancel(new double[]{1,2,3},a.id));
            Assert.AreEqual(5,NumberTheory.convOthBase2DecimalWithCancel("101",2,a.id));
            Assert.AreEqual(NumberTheory.convDecimal2OthBase(5,2),NumberTheory.formatNumberInBaseWithCancel(5,2,a.id));
            Assert.AreEqual(NumberTheory.digitAtPosition(123.0,2),NumberTheory.decimalDigitAtPositionWithCancel(123.0,2,a.id));
            Argument n=new Argument("n",2);RecursiveArgument r=new RecursiveArgument("r","n+100",n);r.addBaseCase(2,999);
            Assert.AreEqual(102,r.getArgumentValueWithCancel(a.id));Assert.AreEqual(999,r.getArgumentValueWithCancel(2.0,a.id));
            n.setArgumentValue(5);Assert.AreEqual(105,r.getArgumentValueWithCancel(a.id));Assert.AreEqual(105,r.getArgumentValueWithCancel(5.0,a.id));
            n.setArgumentValue(8);Assert.AreEqual(108,r.getArgumentValueWithCancel(a.id));Assert.AreEqual(105,r.getArgumentValueWithCancel(5.0,a.id));
            Assert.AreEqual(108,r.getArgumentValueWithCancel((CalcStepsRegister)null,a.id));
            Assert.AreEqual(typeof(Argument),typeof(RecursiveArgument).GetMethod("getArgumentValueWithCancel",new Type[]{typeof(int)}).DeclaringType);
            Assert.AreEqual(typeof(Argument),typeof(RecursiveArgument).GetMethod("getArgumentValueWithCancel",new Type[]{typeof(CalcStepsRegister),typeof(int)}).DeclaringType);
            Assert.AreEqual(typeof(RecursiveArgument),typeof(RecursiveArgument).GetMethod("getArgumentValueWithCancel",new Type[]{typeof(double),typeof(int)}).DeclaringType);
        }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0454() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "cancellation: repeated pool ownership, cancellation, join and reuse";
        TestCommonTools.consolePrintTestApiStart(454, testDescr);
        for(int round=0;round<8;round++) {
            using (CancelDomain a=new CancelDomain()) using (CancelDomain b=new CancelDomain()) {
                double[] values=cancelPair(a.id,b.id,false);cancelNaN(values[0]);Assert.AreEqual(5050,values[1]);
                mXparser.resetCalculationCancellation(a.id);Assert.AreEqual(55,new Expression("sum(i,1,10,i)").calculateWithCancel(a.id));
            }
        }
        int reused=mXparser.acquireCancellationTokenId();mXparser.releaseCancellationTokenId(reused);
        Assert.IsTrue(mXparser.reserveCancellationTokenId(reused));mXparser.releaseCancellationTokenId(reused);
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    private sealed class SyntaxCheckerAdaptationReader : TextReader {
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        public override int Read(char[] buffer, int index, int count) {
            throw new IOException("syntax checker adaptation I/O");
        }
    }

    // Maintainer's functional adaptation check; intentionally unnumbered.
    [TestMethod]
    public void testSyntaxCheckerAdaptation() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        mXparser.consolePrintln("Syntax checker adaptation: C# diagnostics, Unicode masks and I/O");

        // CS-01: real parse errors use EOL, while the EOF token remains zero.
        Sc.SyntaxChecker malformed = new Sc.SyntaxChecker(new StringReader("1+"));
        Sc.ParseException parseError = Assert.ThrowsException<Sc.ParseException>(() => malformed.checkSyntax());
        StringAssert.Contains(parseError.Message, "<EOL>");
        Assert.IsFalse(parseError.Message.Contains("<EOF>"));
        Assert.AreEqual(0, new Sc.SyntaxChecker(new StringReader("")).getNextToken().kind);

        // CS-02: Unicode in the unexpected token must format, not throw Substring's range exception.
        Sc.Token unexpected = new Sc.Token(Sc.SyntaxCheckerConstants.UNICODE_NAME, "\u03c0");
        unexpected.beginLine = 7;
        unexpected.beginColumn = 9;
        unexpected.next = new Sc.Token(Sc.SyntaxCheckerConstants.EOF, "");
        Sc.Token previous = new Sc.Token();
        previous.next = unexpected;
        Sc.ParseException unicodeError = new Sc.ParseException(previous,
                new long[][] { new long[] { Sc.SyntaxCheckerConstants.DECIMAL } },
                new Sc.SyntaxCheckerConstants().tokenImage);
        StringAssert.Contains(unicodeError.Message, "\\u03c0");
        StringAssert.Contains(unicodeError.Message, "line 7, column 9");

        // CS-05: exercise Unicode DFA bit masks and buffer growth through the real lexer/parser.
        foreach (String expression in new String[] { "1+2", "\u03c0+\u221a2", "\u03b1+\u03c0", new String('x', 9000) }) {
            new Sc.SyntaxChecker(new StringReader(expression)).checkSyntax();
        }
        Sc.Token unicodeToken = new Sc.SyntaxChecker(new StringReader("\u03c0")).getNextToken();
        Assert.AreEqual(Sc.SyntaxCheckerConstants.UNICODE_NAME, unicodeToken.kind);
        Assert.AreEqual("\u03c0", unicodeToken.image);
        Assert.AreEqual(1, unicodeToken.beginLine);
        Assert.AreEqual(1, unicodeToken.beginColumn);
        Assert.AreEqual(1, unicodeToken.endColumn);

        // CS-03: rethrow must preserve the actual reader's throw frame.
        using (TextReader reader = new SyntaxCheckerAdaptationReader()) {
            Sc.SimpleCharStream stream = new Sc.SimpleCharStream(reader);
            IOException ioError = Assert.ThrowsException<IOException>(() => stream.BeginToken());
            Assert.AreEqual("syntax checker adaptation I/O", ioError.Message);
            StringAssert.Contains(ioError.StackTrace, "SyntaxCheckerAdaptationReader.Read");
        }

        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }


    [TestMethod]
    public void testApi0455() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "NaN-coalescing and atan2 metadata in all supported languages";
        TestCommonTools.consolePrintTestApiStart(455, testDescr);
        StringResources[] languages = {StringResources.languageEnglish(), StringResources.languageChinese(),
                StringResources.languageFrench(), StringResources.languageGerman(), StringResources.languageItalian(),
                StringResources.languagePolish(), StringResources.languagePortuguese(), StringResources.languageSpanish(),
                StringResources.languageJapanese(), StringResources.languageRussian(),
                StringResources.languageTurkish(), StringResources.languageKorean(), StringResources.languageCzech(), StringResources.languageUkrainian(), StringResources.languageArabic(), StringResources.languageDutch(), StringResources.languageIndonesian(), StringResources.languageVietnamese(), StringResources.languageChineseTraditional()};
        bool ok = true;
        foreach (StringResources language in languages) {
            StringModel.setStringResources(language);
            int found = 0;
            foreach (KeyWord kw in mXparser.getKeyWords()) {
                if (kw.wordString.Equals("??")) {
                    found++; ok &= kw.wordId == Operator.NAN_COALESCE_ID && kw.wordTypeId == Operator.TYPE_ID
                            && kw.syntax.Equals("a ?? b") && kw.since.Equals("6.2") && kw.description.Equals(language.OPERATOR_NAN_COALESCE + " - " + language.OPERATOR);
                }
                if (kw.wordString.Equals("atan2")) {
                    found++; ok &= kw.wordId == Function2Arg.ATAN2_ID && kw.wordTypeId == Function2Arg.TYPE_ID
                            && kw.syntax.Equals("atan2(y, x)") && kw.since.Equals("6.2") && kw.description.StartsWith(language.FUNCTION_2_ARG_ATAN2);
                }
            }
            ok &= found == 2 && language.OPERATOR_NAN_COALESCE.Length > 0 && language.FUNCTION_2_ARG_ATAN2.Length > 0;
            ok &= mXparser.getHelpAsCsv().Contains(language.OPERATOR_NAN_COALESCE)
                    && mXparser.getHelpAsHtmlTable().Contains(language.FUNCTION_2_ARG_ATAN2)
                    && mXparser.getHelpAsJson().Contains("atan2") && mXparser.getHelpAsMarkdownTable().Contains("??");
        }
        StringModel.setDefaultStringResources();
        testResult = ok;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0456() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "atan2 API IEEE special values, extreme magnitudes and angular modes";
        TestCommonTools.consolePrintTestApiStart(456, testDescr);
        double[] values = {0.0, -0.0, 1, -1, Double.PositiveInfinity, Double.NegativeInfinity, Double.NaN,
                Double.Epsilon, -Double.Epsilon, Double.MaxValue, -Double.MaxValue};
        bool ok = true;
        foreach (double y in values) foreach (double x in values) {
            // Java Math.atan2 defines finite quadrant angles for two infinities;
            // .NET Framework Math.Atan2 returns NaN for those same inputs.
            double expected = Double.IsInfinity(y) && Double.IsInfinity(x)
 ? Math.Atan2(y>0 ? 1 : -1, x>0 ? 1 : -1) : Math.Atan2(y, x);
            double actual = MathFunctions.atan2(y, x);
            ok &= Double.IsNaN(expected) ? Double.IsNaN(actual)
                    : BitConverter.DoubleToInt64Bits(expected) == BitConverter.DoubleToInt64Bits(actual);
        }
        mXparser.setDegreesMode();
        ok &= BitConverter.DoubleToInt64Bits(MathFunctions.atan2(-0.0, 1)) == BitConverter.DoubleToInt64Bits(-0.0)
                && MathFunctions.atan2(1, -1) == 135 && MathFunctions.atan2(-1, -1) == -135;
        mXparser.setRadiansMode();
        testResult = ok;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }
    [TestMethod]
    public void testApi0457() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "New keywords preserve LaTeX export and operand grouping";
        TestCommonTools.consolePrintTestApiStart(457, testDescr);
        testResult = new Expression("atan2(y,x)").getExpressionAsLaTeX().Equals("\\operatorname{atan2}(y,x)")
                && new Expression("a??b+c").getExpressionAsLaTeX().Equals("\\operatorname{first}_{\\ne\\mathrm{NaN}}(a,b+c)");
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }


    [TestMethod]
    public void testApi0458() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Token classification and returned copy independence";
        TestCommonTools.consolePrintTestApiStart(458, testDescr);
        Expression e = new Expression("missing339+[unit339]+fun339(missing339)");
        List<Token> first = e.getCopyOfInitialTokens();
        int count = first.Count;
        int arguments = 0;
        int units = 0;
        int functions = 0;
        foreach (Token token in first) {
            if (token.tokenStr.Equals("missing339") && token.looksLike.Equals("argument")) arguments++;
            if (token.tokenStr.Equals("[unit339]") && token.looksLike.Equals("unit/const")) units++;
            if (token.tokenStr.Equals("fun339") && token.looksLike.Equals("function")) functions++;
        }
        Token firstToken = first[0];
        firstToken.tokenStr = "changed339";
        firstToken.looksLike = "changed339";
        first.Clear();
        List<Token> second = e.getCopyOfInitialTokens();
        testResult = arguments == 2 && units == 1 && functions == 1 && first.Count == 0
                && second.Count == count && !Object.ReferenceEquals(second[0], firstToken)
                && second[0].tokenStr.Equals("missing339") && second[0].looksLike.Equals("argument");
        bool unicodeArgument = false;
        bool errorToken = false;
        foreach (Token token in new Expression("α+?").getCopyOfInitialTokens()) {
            if (token.tokenStr.Equals("α") && token.looksLike.Equals("argument")) unicodeArgument = true;
            if (token.tokenStr.Equals("?") && token.looksLike.Equals("error")) errorToken = true;
        }
        bool knownTokens = true;
        foreach (Token token in new Expression("2+3").getCopyOfInitialTokens())
            knownTokens &= token.tokenTypeId != Token.NOT_MATCHED && token.looksLike.Length == 0;
        testResult &= unicodeArgument && errorToken && knownTokens;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0459() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Bell row boundaries and cancellation";
        TestCommonTools.consolePrintTestApiStart(459, testDescr);
        testResult = MathFunctions.bellNumber(0) == 1 && MathFunctions.bellNumber(2) == 2
                && MathFunctions.bellNumber(25) == 4638590332229999353.0
                && MathFunctions.bellNumber(26) == 4.963124652361876e19
                && Double.IsNaN(MathFunctions.bellNumber(46341));
        int cancelId = mXparser.acquireCancellationTokenId();
        try {
            mXparser.cancelCalculation(cancelId);
            testResult &= Double.IsNaN(MathFunctions.bellNumberWithCancel(26, cancelId));
            testResult &= MathFunctions.bellNumberWithCancel(1, cancelId) == 1;
        } finally {
            mXparser.releaseCancellationTokenId(cancelId);
        }
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0460() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Median sorts values in place and public sort retains the permutation";
        TestCommonTools.consolePrintTestApiStart(460, testDescr);
        double[] values = {9, 2, 7, 2, -1};
        testResult = Statistics.median(values) == 2
                && values[0] == -1 && values[1] == 2 && values[2] == 2 && values[3] == 7 && values[4] == 9;
        double[] ordered = {9, 2, 7};
        int[] permutation = NumberTheory.sortAsc(ordered);
        testResult &= permutation[0] == 1 && permutation[1] == 2 && permutation[2] == 0;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0461() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Exact binary relations preserve special values and epsilon mode remains available";
        TestCommonTools.consolePrintTestApiStart(461, testDescr);
        mXparser.setExactComparison();
        double next = 1.0000000000000002;
        testResult = BinaryRelations.eq(1, next) == 0 && BinaryRelations.neq(1, next) == 1
                && BinaryRelations.lt(1, next) == 1 && BinaryRelations.gt(1, next) == 0
                && BinaryRelations.leq(1, next) == 1 && BinaryRelations.geq(1, next) == 0
                && BinaryRelations.eq(-0.0, 0.0) == 1
                && BinaryRelations.eq(Double.PositiveInfinity, Double.PositiveInfinity) == 1
                && Double.IsNaN(BinaryRelations.lt(Double.NaN, 1));
        mXparser.setEpsilonComparison();
        testResult &= BinaryRelations.eq(1, next) == 1 && BinaryRelations.lt(1, next) == 0;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0462() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Distinct count matches the public groups and their in-place ordering";
        TestCommonTools.consolePrintTestApiStart(462, testDescr);
        double epsilon = mXparser.getEpsilon();
        double[] values = {3, 1 + 1.5 * epsilon, 1, 1 + 0.75 * epsilon, 3, -0.0, 0.0};
        testResult = true;
        for (int mode = 0; mode < 2; mode++) {
            if (mode == 0) mXparser.setEpsilonComparison();
            else mXparser.setExactComparison();
            double[] grouped = (double[])values.Clone();
            double[] counted = (double[])values.Clone();
            int expected = NumberTheory.getDistValues(grouped, false).GetLength(0);
            testResult &= NumberTheory.numberOfDistValues(counted) == expected;
            for (int i = 0; i < grouped.Length; i++)
                testResult &= BitConverter.DoubleToInt64Bits(grouped[i]) == BitConverter.DoubleToInt64Bits(counted[i]);
        }
        mXparser.setEpsilonComparison();
        testResult &= Double.IsNaN(NumberTheory.numberOfDistValues(Double.NaN, 1));
        int cancelId = mXparser.acquireCancellationTokenId();
        try {
            mXparser.cancelCalculation(cancelId);
            testResult &= Double.IsNaN(NumberTheory.numberOfDistValuesWithCancel(values, cancelId));
        } finally {
            mXparser.releaseCancellationTokenId(cancelId);
        }
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0463() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Definition headers preserve names, parameter order and diagnostics";
        TestCommonTools.consolePrintTestApiStart(463, testDescr);
        String[] definitions = {"f(x,y)=x+2*y+offset", "f(x, y) = x+2*y+offset", " f ( x , y ) = x+2*y+offset ", "f(α,β)=α+2*β+offset", "f(x1,_y)=x1+2*_y+offset"};
        testResult = true;
        foreach (String definition in definitions) {
            Function f = new Function(definition, new Constant("offset", 4));
            testResult &= f.getFunctionName().Equals("f") && f.getParametersNumber() == 2
                    && f.checkSyntax() && f.calculate(3, 7) == 21;
        }
        Function renamed = new Function("f(x,y)=x+2*y");
        renamed.setFunction("g(a,b)=a+2*b");
        testResult &= renamed.getFunctionName().Equals("g") && renamed.checkSyntax() && renamed.calculate(3, 7) == 17;
        Function broken = new Function("f(x,,y)=x+y");
        testResult &= !broken.checkSyntax() && broken.getErrorMessage().Length != 0;
        Argument argument = new Argument("value_1=2+3");
        Constant constant = new Constant("bias_1=2+3");
        Constant unit = new Constant("[bias]=2+3");
        testResult &= argument.getArgumentName().Equals("value_1") && argument.getArgumentValue() == 5;
        testResult &= constant.getConstantName().Equals("bias_1") && constant.getConstantValue() == 5;
        testResult &= unit.getConstantName().Equals("[bias]") && unit.getConstantValue() == 5;
        RecursiveArgument recursive = new RecursiveArgument("rec(n)=rec(n-1)+n");
        recursive.addBaseCase(0, 0);
        testResult &= recursive.getArgumentName().Equals("rec") && recursive.checkSyntax() && recursive.getArgumentValue(4) == 10;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0464() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "A shared dependency invalidates both paths through a diamond";
        TestCommonTools.consolePrintTestApiStart(464, testDescr);
        Constant shared = new Constant("sharedValue", 2);
        Function left = new Function("left(x)=x+sharedValue", shared);
        Function right = new Function("right(x)=x*sharedValue", shared);
        Expression e = new Expression("left(3)+right(4)", left, right);
        bool testResult = e.calculate() == 13 && e.getSyntaxStatus();
        shared.setConstantValue(3);
        testResult &= e.getSyntaxStatus() && e.calculate() == 18;
        shared.setConstantName("renamedValue");
        testResult &= !e.getSyntaxStatus() && Double.IsNaN(e.calculate());
        shared.setConstantName("sharedValue");
        testResult &= e.calculate() == 18 && e.getSyntaxStatus();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0466() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Canonical integer powers and exact quotients preserve edge cases";
        TestCommonTools.consolePrintTestApiStart(466, testDescr);
        mXparser.enableCanonicalRounding();
        bool testResult = MathFunctions.power(-3, 2) == 9
                && MathFunctions.power(-3, 3) == -27 && MathFunctions.power(3, 4) == 81
                && MathFunctions.power(16777216, 2) == 281474976710656.0
                && MathFunctions.power(-65536, 3) == -281474976710656.0
                && MathFunctions.power(4096, 4) == 281474976710656.0
                && MathFunctions.power(0.5, 3) == 0.125 && MathFunctions.power(2, -3) == 0.125
                && BitConverter.DoubleToInt64Bits(MathFunctions.power(-0.0, 3)) == BitConverter.DoubleToInt64Bits(-0.0)
                && MathFunctions.div(-20, 4) == -5 && MathFunctions.div(67108864, 2) == 33554432
                && MathFunctions.div(21, 4) == 5.25 && Double.IsNaN(MathFunctions.div(1, 0));
        mXparser.disableCanonicalRounding();
        testResult &= BitConverter.DoubleToInt64Bits(MathFunctions.div(-0.0, 4)) == BitConverter.DoubleToInt64Bits(-0.0)
                && MathFunctions.power(-3, 3) == -27;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0467() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Syntax validation keeps the first ordinal duplicate after a keyword change";
        TestCommonTools.consolePrintTestApiStart(467, testDescr);
        bool testResult = new Expression("1+2").checkSyntax() && new Expression("sin(1)").checkSyntax();
        try {
            mXparser.modifyBuiltinToken("sin", "cos");
            mXparser.modifyBuiltinToken("tan", "abs");
            Expression expression = new Expression("1+2");
            testResult &= !expression.checkSyntax() && expression.getErrorMessage().Contains("'abs'");
        } finally {
            mXparser.unmodifyAllBuiltinTokens();
        }
        testResult &= new Expression("sin(1)").checkSyntax();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0468() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Trigonometry uses the first live special interval and its inclusive boundaries";
        TestCommonTools.consolePrintTestApiStart(468, testDescr);
        mXparser.enableSpecialCases();
        SpecialValueTrigonometric[] values = SpecialValueTrigonometric.valuesListTrig;
        SpecialValueTrigonometric previousFirst = values[0];
        SpecialValueTrigonometric previousSecond = values[1];
        // Keep the fixtures outside the domains that populate the inverse tables.
        SpecialValueTrigonometric first = new SpecialValueTrigonometric(32, 123, 0, 0, 0, 0, 0);
        SpecialValueTrigonometric second = new SpecialValueTrigonometric(32, 456, 0, 0, 0, 0, 0);
        bool testResult;
        try {
            first.xradFrom = second.xradFrom = 100;
            first.xradTo = second.xradTo = 101;
            values[0] = first;
            values[1] = second;
            testResult = SpecialValueTrigonometric.getSpecialValueTrigonometric(100) == first
                    && SpecialValueTrigonometric.getSpecialValueTrigonometric(101) == first
                    && MathFunctions.sin(100) == 123;
            first.xradFrom = 100.5;
            testResult &= MathFunctions.sin(100) == 456;
            mXparser.disableSpecialCases();
            testResult &= MathFunctions.sin(100) == Math.Sin(100);
        } finally {
            values[0] = previousFirst;
            values[1] = previousSecond;
            mXparser.enableSpecialCases();
        }
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0469() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "ULP rounding preserves exact nonzero integers and rounds fractions";
        TestCommonTools.consolePrintTestApiStart(469, testDescr);
        mXparser.enableUlpRounding();
        Argument x = new Argument("x", 17);
        Argument y = new Argument("y", 7);
        Expression expression = new Expression("x+3*y", x, y);
        bool testResult = expression.calculate() == 38
                && MathFunctions.roundWithCancel(-67108864, 8, 0) == -67108864
                && MathFunctions.roundWithCancel(67108865, 0, 0) == 67108865
                && MathFunctions.roundWithCancel(-1.125, 2, 0) == -1.13;
        x.setArgumentValue(-25);
        testResult &= expression.calculate() == -4;
        mXparser.disableUlpRounding();
        testResult &= expression.calculate() == -4;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0470() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Mode keeps frequency ties, input ordering and the custom epsilon path";
        TestCommonTools.consolePrintTestApiStart(470, testDescr);
        double[] ties = {5, 3, 3, 5};
        bool testResult = Statistics.mode(ties) == 5 && ties[0] == 3 && ties[1] == 3
                && ties[2] == 5 && ties[3] == 5 && Statistics.mode(2, 1, 3) == 2;
        mXparser.setEpsilonComparison();
        mXparser.setEpsilon(1.5);
        try {
            double[] values = {8, 4, 5.4, 1, 7.5};
            double[] reference = (double[])values.Clone();
            double expected = NumberTheory.getDistValues(reference, true)[0, 0];
            testResult &= Statistics.mode(values) == expected && System.Linq.Enumerable.SequenceEqual(values, reference);
        } finally {
            mXparser.setDefaultEpsilon();
        }
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0471() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Lazy conditions preserve nested branch order across repeated calculations";
        TestCommonTools.consolePrintTestApiStart(471, testDescr);
        Argument x = new Argument("x", 3);
        Expression expression = new Expression("if(x>0,iff(x>2,x+4,x>0,x-4),2*x)", x);
        bool testResult = expression.calculate() == 7;
        x.setArgumentValue(1);
        testResult &= expression.calculate() == -3;
        x.setArgumentValue(-2);
        testResult &= expression.calculate(new CalcStepsRegister()) == -4;
        expression.setExpressionString("iff(x>0,x^2,x<0,if(x<-1,5,9))");
        testResult &= expression.calculate() == 5;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0472() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Canonical rounding preserves short and high-precision fractions";
        TestCommonTools.consolePrintTestApiStart(472, testDescr);
        mXparser.enableCanonicalRounding();
        mXparser.disableUlpRounding();
        mXparser.disableAlmostIntRounding();
        Argument x = new Argument("x", 0.25);
        Argument y = new Argument("y", -0.125);
        Expression expression = new Expression("x+y", x, y);
        bool testResult = expression.calculate() == 0.125
                && MathFunctions.plus(0.25, 0.5) == 0.75
                && MathFunctions.minus(-2.75, -0.5) == -2.25
                && MathFunctions.multiply(-1.25, 0.75) == -0.9375
                && MathFunctions.lengthRound(0.0009765625) == 0.0009765625
                && MathFunctions.fractionalPartLength(0.0009765625) == 10
                && MathFunctions.fractionalPartLength(0.12345678912345) >= 11
                && MathFunctions.lengthRound(0.12345678912345) == 0.12345678912345
                && BitConverter.DoubleToInt64Bits(MathFunctions.lengthRound(-0.0)) == BitConverter.DoubleToInt64Bits(-0.0);
        x.setArgumentValue(-1024.125);
        y.setArgumentValue(0.25);
        testResult &= expression.calculate() == -1023.875;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

        [TestMethod]
        public void testApi0473() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "Decimal digit counts preserve strict powers-of-ten boundaries";
            TestCommonTools.consolePrintTestApiStart(473, testDescr);
            int[] fractionalPlaces = {1, 2, 10, 16, 20, 49, 50, 100, 200, 308, 322};
            double[] fractionalThresholds = {1e-1, 1e-2, 1e-10, 1e-16, 1e-20, 1e-49, 1e-50, 1e-100, 1e-200, 1e-308, 1e-322};
            bool testResult = MathFunctions.decimalDigitsBefore(-0.0) == 322
                    && MathFunctions.decimalDigitsBefore(Double.Epsilon) == 322
                    && MathFunctions.decimalDigitsBefore(Double.NaN) == -1
                    && MathFunctions.decimalDigitsBefore(Double.NegativeInfinity) == -1
                    && NumberTheory.numberOfDigits(-0.0) == 1
                    && Double.IsNaN(NumberTheory.numberOfDigits(Double.NaN))
                    && NumberTheory.numberOfDigits(Double.NegativeInfinity) == Double.PositiveInfinity;
            for (int i = 0; i < fractionalPlaces.Length; i++) {
                double threshold = fractionalThresholds[i];
                int places = fractionalPlaces[i];
                testResult &= MathFunctions.decimalDigitsBefore(BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(threshold) - 1)) == places
                        && MathFunctions.decimalDigitsBefore(-threshold) == places - 1
                        && MathFunctions.decimalDigitsBefore(BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(threshold) + 1)) == places - 1;
            }
            int[] integerPlaces = {1, 2, 10, 16, 20, 49, 50, 100, 200, 308};
            double[] integerThresholds = {1e1, 1e2, 1e10, 1e16, 1e20, 1e49, 1e50, 1e100, 1e200, 1e308};
            for (int i = 0; i < integerPlaces.Length; i++) {
                double threshold = integerThresholds[i];
                int places = integerPlaces[i];
                testResult &= NumberTheory.numberOfDigits(BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(threshold) - 1)) == places
                        && NumberTheory.numberOfDigits(-threshold) == places + 1
                        && NumberTheory.numberOfDigits(BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(threshold) + 1)) == places + 1;
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0474() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "Textual integer argument definitions preserve the trial calculation contract";
            TestCommonTools.consolePrintTestApiStart(474, testDescr);
            Argument literal = new Argument("x=000000005");
            Argument dependent = new Argument("y=2*x+1", literal);
            Argument forced = new Argument("z=5", true);
            bool testResult = literal.getArgumentType() == Argument.FREE_ARGUMENT && literal.getArgumentValue() == 5
                    && dependent.getArgumentType() == Argument.DEPENDENT_ARGUMENT && dependent.getArgumentValue() == 11
                    && forced.getArgumentType() == Argument.DEPENDENT_ARGUMENT && forced.getArgumentValue() == 5;

            mXparser.cancelCurrentCalculation();
            Argument cancelled;
            try {
                cancelled = new Argument("x=5");
            } finally {
                mXparser.resetCancelCurrentCalculationFlag();
            }
            testResult &= cancelled.getArgumentType() == Argument.DEPENDENT_ARGUMENT && cancelled.getArgumentValue() == 5;

            foreach (KeyWord keyword in mXparser.getKeyWords()) {
                if (!keyword.wordString.Equals("sin")) continue;
                String original = keyword.wordString;
                try {
                    keyword.wordString = "cos";
                    Argument duplicate = new Argument("x=5");
                    testResult &= duplicate.getArgumentType() == Argument.DEPENDENT_ARGUMENT
                            && Double.IsNaN(duplicate.getArgumentValue());
                } finally {
                    keyword.wordString = original;
                }
                break;
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0475() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON expression round trip and exact exported operator binding";
            TestCommonTools.consolePrintTestApiStart(475, testDescr);
            String[][] examples = {
                    new String[] {"x+2*3", "[\"Add\",\"x\",[\"Multiply\",2,3]]"},
                    new String[] {"2^3!", "[\"Factorial\",[\"Power\",2,3]]"},
                    new String[] {"2^(3!)", "[\"Power\",2,[\"Factorial\",3]]"},
                    new String[] {"2^3!+2^-x", "[\"Add\",[\"Power\",2,[\"Factorial\",3]],[\"Power\",2,[\"Negate\",\"x\"]]]"},
                    new String[] {"2^-x^2", "[\"Power\",2,[\"Negate\",[\"Power\",\"x\",2]]]"},
                    new String[] {"-2^2", "[\"Power\",-2,2]"},
                    new String[] {"-x^2", "[\"Negate\",[\"Power\",\"x\",2]]"},
                    new String[] {"(-x)^2", "[\"Power\",[\"Negate\",\"x\"],2]"},
                    new String[] {"-2_1_3^2", "[\"Negate\",[\"Power\",[\"Rational\",7,3],2]]"},
                    new String[] {"h.ff", "255"},
                    new String[] {"2x", "[\"Multiply\",2,\"x\"]"}
            };
            bool testResult = true;
            foreach (String[] example in examples) {
                Argument originalX = new Argument("x", 1);
                Expression original = new Expression(example[0], originalX);
                double expected = original.calculate();
                String exported = original.getExpressionAsMathJSON();
                Expression restored = MathJSON.importExpression(exported, new Argument("x", 1)).getValue();
                double received = restored.calculate();
                testResult &= example[1].Equals(exported) && !Double.IsNaN(expected) && !Double.IsInfinity(expected);
                if (example[0].Equals("-2_1_3^2")) {
                    // A fraction is one token before export and an evaluated division after import.
                    double mathematical = -49.0 / 9.0;
                    testResult &= Math.Abs(expected - mathematical) <= 2e-14
                            && Math.Abs(received - mathematical) <= 2e-14;
                    mXparser.disableUlpRounding();
                    mXparser.disableCanonicalRounding();
                    mXparser.disableAlmostIntRounding();
                    try {
                        testResult &= original.calculate() == restored.calculate();
                    } finally {
                        mXparser.enableUlpRounding();
                        mXparser.enableCanonicalRounding();
                        mXparser.enableAlmostIntRounding();
                    }
                } else testResult &= expected == received;
                mXparser.consolePrintln(example[0] + " -> " + exported + " -> " + received);
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0476() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON imports fixed reference results without external evaluation";
            TestCommonTools.consolePrintTestApiStart(476, testDescr);
            String[] inputs = {
                "[\"Add\",2,3,4]", "[\"Subtract\",7,2]", "[\"Multiply\",2,3,4]", "[\"Divide\",1,2]",
                "[\"Rational\",2,3]", "[\"Square\",4]", "[\"Negate\",2]", "[\"Abs\",-2]",
                "[\"Sqrt\",4]", "[\"Ln\",1]", "[\"Log\",8,2]", "[\"Root\",27,3]",
                "[\"Floor\",2.8]", "[\"Ceil\",2.2]", "{\"fn\":[\"Power\",2,[\"Factorial\",3]],\"comment\":\"ignored\"}",
                "[\"If\",[\"LessEqual\",2,2],4,9]", "[\"If\",\"False\",4,9]",
                "[\"Sum\",[\"Power\",\"i\",2],[\"Limits\",\"i\",1,3]]",
                "[\"Sum\",[\"Power\",\"i\",2],[\"Element\",\"i\",[\"Range\",1,3]]]",
                "[\"Product\",\"i\",[\"Limits\",\"i\",1,3]]", "\"Pi\"", "\"ExponentialE\""
            };
            double[] expected = {9, 5, 24, 0.5, 2.0 / 3, 16, -2, 2, 2, 0, 3, 3, 2, 3, 64,
                    4, 9, 14, 14, 6, Math.PI, Math.E};
            bool testResult = true;
            for (int i = 0; i < inputs.Length; i++) {
                double received = MathJSON.importExpression(inputs[i]).getValue().calculate();
                double tolerance = i == 4 ? 1e-14 : 0;
                testResult &= (!Double.IsNaN(received) && !Double.IsInfinity(received)) && Math.Abs(expected[i] - received) <= tolerance;
                mXparser.consolePrintln(inputs[i] + " -> " + received);
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0477() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON declarations and a Block with direct recursion";
            TestCommonTools.consolePrintTestApiStart(477, testDescr);
            String block = "[\"Block\",[\"Declare\",\"x\",{\"dict\":{\"value\":5}}],"
                    + "[\"Declare\",\"k\",[\"Dictionary\",[\"KeyValuePair\",\"value\",2],[\"KeyValuePair\",\"constant\",\"True\"]]],"
                    + "[\"DefineFunction\",\"fact\",[\"Function\",[\"If\",[\"LessEqual\",\"n\",1],1,"
                    + "[\"Multiply\",\"n\",[\"fact\",[\"Subtract\",\"n\",1]]]],\"n\"]],[\"Add\",\"k\",[\"fact\",\"x\"]]]";
            Expression imported = MathJSON.importExpression(block).getValue();
            double importedResult = imported.calculate();
            String exported = MathJSON.exportProgram(imported);
            Expression restored = MathJSON.importExpression(exported).getValue();
            Function recursion = imported.getFunction("fact");
            PrimitiveElement declared = MathJSON.importDefinition(MathJSON.exportDefinition(imported.getConstant("k"))).getValue();
            PrimitiveElement function = MathJSON.importDefinition(MathJSON.exportDefinition(recursion)).getValue();
            bool testResult = importedResult == 122 && restored.calculate() == importedResult
                    && declared is Constant && ((Constant) declared).getConstantValue() == 2
                    && function is Function && ((Function) function).calculate(5) == 120
                    && recursion.getFunction(0) == recursion;
            String ordered = "[\"Block\",[\"DefineFunction\",\"orderedF\",[\"Function\",[\"Subtract\",\"z\",\"a\"],\"z\",\"a\"]],[\"orderedF\",8,3]]";
            MathJSON.Result<Expression> orderedModel = MathJSON.importExpression(ordered);
            testResult &= orderedModel.isSuccess() && orderedModel.getValue().calculate() == 5
                    && ordered.Equals(MathJSON.exportProgram(orderedModel.getValue()));
            MathJSON.Result<PrimitiveElement> unorderedAttributes = MathJSON.importDefinition(
                    "[\"Declare\",\"valueX\",{\"dict\":{\"badZ\":0,\"badA\":0,\"value\":2}}]");
            testResult &= mathJsonError(unorderedAttributes, "INVALID_SHAPE")
                    && "/2/dict/badZ".Equals(unorderedAttributes.getError().getPath());
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0478() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON keeps caller bindings live and honours local and lazy evaluation";
            TestCommonTools.consolePrintTestApiStart(478, testDescr);
            Argument x = new Argument("x", 0);
            Expression guarded = MathJSON.importExpression(
                    "[\"If\",[\"Equal\",\"x\",0],7,[\"Divide\",1,\"x\"]]", x).getValue();
            bool testResult = guarded.getArgument("x") == x && guarded.calculate() == 7;
            x.setArgumentValue(4);
            testResult &= guarded.calculate() == 0.25;
            Expression open = MathJSON.importExpression("\"openName\"").getValue();
            testResult &= open.getArgumentsNumber() == 0;
            open.addArguments(new Argument("openName", 3));
            testResult &= open.calculate() == 3;
            Expression sum = new Expression("sum(i,1,2,sum(j,1,2,i+j))");
            Expression restored = MathJSON.importExpression(sum.getExpressionAsMathJSON()).getValue();
            testResult &= sum.calculate() == 12 && restored.calculate() == 12;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0479() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON native double conversion and optional projections";
            TestCommonTools.consolePrintTestApiStart(479, testDescr);
            bool testResult = MathJSON.importExpression("{\"num\":\"9007199254740992\"}").getValue().calculate() == 9007199254740992d;
            PrimitiveElement negativeZero = MathJSON.importDefinition(
                    "[\"Declare\",\"z\",{\"dict\":{\"value\":{\"num\":\"-0\"}}}]").getValue();
            testResult &= BitConverter.DoubleToInt64Bits(((Argument) negativeZero).getArgumentValue()) == Int64.MinValue;
            Expression subnormal = MathJSON.importExpression("{\"num\":\"5e-324\"}").getValue();
            testResult &= BitConverter.DoubleToInt64Bits(subnormal.getCopyOfInitialTokens()[0].tokenValue) == 1;
            String[] roundedInputs = {"9007199254740993", "{\"num\":\"9007199254740995\"}", "-9007199254740993"};
            double[] roundedValues = {9007199254740992d, 9007199254740996d, -9007199254740992d};
            for (int i = 0; i < roundedInputs.Length; i++) {
                MathJSON.Result<Expression> rounded = MathJSON.importExpression(roundedInputs[i]);
                testResult &= rounded.isSuccess() && rounded.getDiagnostics().Count == 0
                        && rounded.getValue().calculate() == roundedValues[i];
            }
            MathJSON.Result<PrimitiveElement> roundedDefinition = MathJSON.importDefinition(
                    "[\"Declare\",\"largeValue\",{\"dict\":{\"value\":9007199254740993}}]");
            testResult &= roundedDefinition.isSuccess()
                    && ((Argument) roundedDefinition.getValue()).getArgumentValue() == roundedValues[0];
            String[] roundedSources = {"9007199254740993", "9007199254740995", "h.20000000000001"};
            double[] expectedExports = {9007199254740992d, 9007199254740996d, 9007199254740992d};
            for (int i = 0; i < roundedSources.Length; i++) {
                Expression original = new Expression(roundedSources[i]);
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(original);
                testResult &= exported.isSuccess() && original.calculate() == expectedExports[i];
                if (exported.isSuccess()) {
                    MathJSON.Result<Expression> restored = MathJSON.importExpression(exported.getValue());
                    testResult &= restored.isSuccess() && restored.getValue().calculate() == expectedExports[i];
                }
            }
            String[] inputs = {"{\"num\":\"0.(3)\"}", "{\"num\":\"0.1(6)e1\"}", "\"-1.(6)\"", "{\"num\":\"0.(9)\"}"};
            double[] expected = {1.0 / 3, 5.0 / 3, -5.0 / 3, 1};
            for (int i = 0; i < inputs.Length; i++) {
                MathJSON.Result<Expression> result = MathJSON.importExpression(inputs[i]);
                testResult &= result.isSuccess() && Math.Abs(result.getValue().calculate() - expected[i]) <= 1e-14
                        && result.getDiagnostics().Count == 0;
            }
            MathJSON.Result<Expression> quantity = MathJSON.importExpressionWithOptions("[\"Quantity\",2,{\"str\":\"km\"}]",
                    MathJSON.ImportOptions.defaults().withKilometresAsScalar(true));
            testResult &= quantity.isSuccess() && quantity.getValue().calculate() == 2000
                    && quantity.getDiagnostics().Count == 1 && mathJsonWarning(quantity, 0, "UNIT_PROJECTED_TO_SCALAR", "");
            MathJSON.Result<PrimitiveElement> periodicDeclaration = MathJSON.importDefinition(
                    "[\"Declare\",\"x\",{\"dict\":{\"value\":{\"num\":\"0.(3)\"}}}]");
            testResult &= periodicDeclaration.isSuccess() && periodicDeclaration.getDiagnostics().Count == 0
                    && ((Argument) periodicDeclaration.getValue()).getArgumentValue() == 1.0 / 3;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0480() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON rejects unsupported forms and points to the original input";
            TestCommonTools.consolePrintTestApiStart(480, testDescr);
            String[][] cases = {
                    new String[] {"[\"Rational\",1,0]", "UNSUPPORTED_NUMBER", "/2"},
                    new String[] {"1e400", "UNSUPPORTED_NUMBER", ""},
                    new String[] {"[\"List\",0]", "UNSUPPORTED_NODE", ""},
                    new String[] {"[\"Add\",1,]", "INVALID_JSON", "/2"},
                    new String[] {"{\"num\":\"2\",\"num\":\"3\"}", "INVALID_JSON", "/num"},
                    new String[] {"{\"sym\":\"\\uD800\"}", "INVALID_JSON", "/sym"},
                    new String[] {"[\"Add\",[\"List\",1,0],2]", "UNSUPPORTED_NODE", "/1"}
            };
            bool testResult = true;
            foreach (String[] example in cases) {
                var rejected = MathJSON.importExpression(example[0]);
                MathJSON.Diagnostic error = rejected.getError();
                String status = error == null ? "success" : error.getCode() + " at " + error.getPath();
                mXparser.consolePrintln(example[0] + " -> " + status);
                testResult &= mathJsonError(rejected, example[1]) && example[2].Equals(error.getPath());
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0481() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON rejects stateful or non-exchangeable source without evaluating it";
            TestCommonTools.consolePrintTestApiStart(481, testDescr);
            String overflow = "1797693134862315808" + new String('0', 290) + ".5";
            String oversizedName = new String('z', 300);
            String[][] cases = {
                    new String[] {"1_0", "UNSUPPORTED_NUMBER"},
                    new String[] {"x??1", "UNSUPPORTED_NODE"},
                    new String[] {oversizedName, "RESOURCE_LIMIT"}, new String[] {"[" + oversizedName + "]", "RESOURCE_LIMIT"},
                    new String[] {"sum(i,1,3,sum(i,1,2,i)+i)", "UNSUPPORTED_BINDING"},
                    new String[] {"sum(i,1,3,i,2)", "UNSUPPORTED_DOMAIN"}
            };
            bool testResult = true;
            foreach (String[] example in cases) {
                Expression candidate = new Expression(example[0], new Argument("x", 1));
                testResult &= mathJsonError(MathJSON.exportExpressionWithDiagnostics(candidate), example[1]);
            }
            foreach (String literal in new String[]{"1e400", overflow, "-" + overflow}) {
                Expression original = new Expression(literal);
                double nativeValue;
                try {
                    nativeValue = original.getCopyOfInitialTokens()[0].tokenValue;
                } catch (OverflowException) {
                    nativeValue = Double.PositiveInfinity;
                }
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(original);
                if (Double.IsNaN(nativeValue) || Double.IsInfinity(nativeValue)) {
                    testResult &= mathJsonError(exported, "UNSUPPORTED_NUMBER");
                } else {
                    MathJSON.Result<Expression> restored = MathJSON.importExpression(exported.getValue());
                    testResult &= exported.isSuccess() && restored.isSuccess()
                            && restored.getValue().calculate() == nativeValue;
                }
            }
            Expression underflow = new Expression("1e-400");
            testResult &= underflow.calculate() == 0 && "0".Equals(MathJSON.exportExpression(underflow));
            String nearMaximum = "17976931348623157" + new String('0', 292) + ".5";
            MathJSON.Result<String> maximum = MathJSON.exportExpressionWithDiagnostics(new Expression(nearMaximum));
            MathJSON.Result<Expression> restoredMaximum = MathJSON.importExpression(maximum.getValue());
            testResult &= maximum.isSuccess() && restoredMaximum.isSuccess()
                    && restoredMaximum.getValue().calculate() == Double.MaxValue;
            String maximumName = oversizedName.Substring(0, 256);
            MathJSON.Result<Expression> withMaximumName =
                    MathJSON.importExpression("\"" + maximumName + "\"", new Argument(maximumName, 7));
            testResult &= withMaximumName.isSuccess() && withMaximumName.getValue().calculate() == 7;
            Argument shared = new Argument("shared", 3);
            Function f = new Function("modelF", "shared", new PrimitiveElement[] {shared});
            f.setParametersNumber(1);
            Expression expression = new Expression("modelF(4)+shared", f, shared);
            testResult &= mathJsonError(MathJSON.exportProgramWithDiagnostics(expression), "UNSUPPORTED_PROGRAM")
                    && shared.getArgumentValue() == 3;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0482() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON preserves negative atoms in conditionals, limits and function calls";
            TestCommonTools.consolePrintTestApiStart(482, testDescr);
            Expression conditional = MathJSON.importExpression(
                    "[\"If\",[\"Less\",\"x\",0],-1,1]", new Argument("x", -3)).getValue();
            Expression sum = MathJSON.importExpression("[\"Sum\",\"i\",[\"Limits\",\"i\",-2,2]]").getValue();
            Function function = new Function("f", "a+b", "a", "b");
            Expression call = MathJSON.importExpression("[\"f\",1,-2]", function).getValue();
            bool testResult = conditional.calculate() == -1 && sum.calculate() == 0 && call.calculate() == -1;
            testResult &= conditional.getExpressionAsMathJSON().Contains(",-1,");
            testResult &= sum.getExpressionAsMathJSON().Contains("\"i\",-2,2");
            testResult &= "[\"f\",1,-2]".Equals(call.getExpressionAsMathJSON());
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0483() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON names, lexical scope and changed mXparser vocabulary";
            TestCommonTools.consolePrintTestApiStart(483, testDescr);
            bool testResult = MathJSON.importExpression("[\"Add\",{\"sym\":\"λ\"},2]", new Argument("λ", 3)).getValue().calculate() == 5;
            MathJSON.Result<Expression> greek = MathJSON.importExpression("[\"Add\",\"`\\u2126`\",{\"sym\":\"\\u1FBE\"}]",
                    new Argument("\u03A9", 2), new Argument("\u03B9", 3));
            testResult &= greek.isSuccess() && greek.getValue().calculate() == 5
                    && "[\"Add\",\"\u03A9\",\"\u03B9\"]".Equals(MathJSON.exportExpression(greek.getValue()));
            MathJSON.Result<Expression> kelvin = MathJSON.importExpression("[\"Add\",{\"sym\":\"\\u212AA\"},{\"sym\":\"\\u039A\"}]",
                    new Argument("KA", 3), new Argument("\u039A", 7));
            testResult &= kelvin.isSuccess() && kelvin.getValue().calculate() == 10
                    && "[\"Add\",\"KA\",\"\u039A\"]".Equals(MathJSON.exportExpression(kelvin.getValue()));
            StringBuilder longName = new StringBuilder();
            for (int i = 0; i < 255; i++) longName.Append('a');
            testResult &= mathJsonError(
                    MathJSON.importExpression("{\"sym\":\"" + longName + "e\\u0301\"}"), "RESOURCE_LIMIT");
            String[][] cases = {
                    new String[] {"{\"fn\":1}", "INVALID_SHAPE"},
                    new String[] {"{\"fn\":[[\"Add\",1,2],3]}", "INVALID_SHAPE"},
                    new String[] {"{\"sym\":\"bad)name\"}", "INVALID_NAME"},
                    new String[] {"{\"sym\":\"cafe\\u0301\"}", "INVALID_NAME"},
                    new String[] {"[\"DefineFunction\",\"f\",[\"Function\",1,\"Ω\",\"\\u2126\"]]", "NAME_COLLISION"}
            };
            foreach (String[] example in cases) {
                bool rejected = example[0].StartsWith("[\"Declare\"")
                        || example[0].StartsWith("[\"DefineFunction\"")
                        ? mathJsonError(MathJSON.importDefinition(example[0]), example[1]) : mathJsonError(MathJSON.importExpression(example[0]), example[1]);
                testResult &= rejected;
            }
            MathJSON.Result<Expression> local = MathJSON.importExpression("[\"Sum\",\"i\",[\"Limits\",\"i\",1,3]]", new Argument("i", 5));
            testResult &= local.isSuccess() && local.getValue().calculate() == 6 && local.getValue().getArgument("i") == null;
            mXparser.modifyBuiltinToken(Function1Arg.SQRT_STR, "testSqrt");
            try {
                MathJSON.Result<Expression> renamed = MathJSON.importExpression("[\"Sqrt\",4]");
                testResult &= renamed.isSuccess() && renamed.getValue().calculate() == 2;
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(new Expression("testSqrt(4)"));
                testResult &= exported.isSuccess() && "[\"Sqrt\",4]".Equals(exported.getValue());
            } finally {
                mXparser.unmodifyBuiltinTokens(Function1Arg.SQRT_STR);
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0484() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON failed import is atomic and rejects disallowed recursion and shared parameters";
            TestCommonTools.consolePrintTestApiStart(484, testDescr);
            Argument x = new Argument("x", 5);
            const System.Reflection.BindingFlags fields = System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.NonPublic;
            System.Reflection.FieldInfo argumentBody = typeof(Argument).GetField("argumentExpression", fields);
            System.Reflection.FieldInfo related = typeof(Expression).GetField("relatedExpressionsList", fields);
            System.Collections.IList observers = (System.Collections.IList) related.GetValue(argumentBody.GetValue(x));
            int initialObservers = observers.Count;
            String invalid = "[\"Block\",[\"DefineFunction\",\"f\",[\"Function\",[\"Add\",\"x\",\"a\"],\"a\"]],[\"Rational\",1,0]]";
            bool testResult = mathJsonError(MathJSON.importExpression(invalid, x), "UNSUPPORTED_NUMBER")
                    && observers.Count == initialObservers && x.getArgumentValue() == 5;
            Function g = new Function("g", "x*2", "x");
            foreach (String source in new String[] {"x+g(3)", "g(3)+x"}) {
                MathJSON.Result<String> exported = MathJSON.exportProgramWithDiagnostics(new Expression(source, x, g));
                MathJSON.Result<Expression> restored = MathJSON.importExpression(exported.getValue());
                testResult &= exported.isSuccess() && restored.isSuccess() && restored.getValue().calculate() == 11;
            }
            Argument shared = new Argument("shared", 3);
            Function f = new Function("f", "shared", new PrimitiveElement[]{shared});
            f.setParametersNumber(1);
            foreach (String source in new String[] {"shared+f(4)", "f(4)+shared"}) {
                var rejected = MathJSON.exportProgramWithDiagnostics(new Expression(source, shared, f));
                MathJSON.Diagnostic error = rejected.getError();
                testResult &= mathJsonError(rejected, "UNSUPPORTED_PROGRAM") && error.getPath().Length == 0 && error.getOffset() == -1;
            }
            MathJSON.Result<Expression> referenced = MathJSON.importExpression("[\"Add\",[\"f\",4],\"shared\"]", f, shared);
            testResult &= referenced.isSuccess() && referenced.getValue().getFunction("f") == f
                    && referenced.getValue().getArgument("shared") == shared && shared.getArgumentValue() == 3;
            Function left = new Function("leftF", "rightF(a)", "a");
            Function right = new Function("rightF", "leftF(b)", "b");
            left.addFunctions(right);
            right.addFunctions(left);
            testResult &= mathJsonError(MathJSON.exportProgramWithDiagnostics(new Expression("leftF(2)", left)), "UNSUPPORTED_PROGRAM");
            int beforeSuccess = observers.Count;
            Expression success = MathJSON.importExpression("[\"Add\",\"x\",1]", x).getValue();
            testResult &= success.calculate() == 6 && observers.Count == beforeSuccess + 1;
            x.setArgumentName("renamedX");
            testResult &= !success.checkSyntax();
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0485() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON declaration round trips, native rounding and diagnostic locations";
            TestCommonTools.consolePrintTestApiStart(485, testDescr);
            long[] bits = {0L, Int64.MinValue, 1L, 0x0010000000000000L, 0x43f0000000000000L};
            bool testResult = true;
            foreach (long bitsIn in bits) {
                String exported = MathJSON.exportDefinition(new Argument("valuex", BitConverter.Int64BitsToDouble(bitsIn)));
                Argument restored = (Argument) MathJSON.importDefinition(exported).getValue();
                testResult &= BitConverter.DoubleToInt64Bits(restored.getArgumentValue()) == bitsIn;
                if (bitsIn == Int64.MinValue) testResult &= exported.Contains("{\"num\":\"-0\"}");
                if (bitsIn == 0x43f0000000000000L) testResult &= exported.Contains("{\"num\":");
            }
            String[] midpoints = {"1.00000000000000011102230246251565404236316680908203125",
                    "1.00000000000000033306690738754696212708950042724609375"};
            for (int i = 0; i < midpoints.Length; i++) {
                Argument result = (Argument) MathJSON.importDefinition("[\"Declare\",\"valuex\",[\"Dictionary\","
                        + "[\"Tuple\",{\"str\":\"value\"},{\"num\":\"" + midpoints[i] + "\"}]]]").getValue();
                double nativeValue = new Expression(midpoints[i]).getCopyOfInitialTokens()[0].tokenValue;
                testResult &= result.getArgumentValue() == nativeValue;
            }
            testResult &= "10".Equals(MathJSON.exportExpression(new Expression("b2.1010")));
            testResult &= "15".Equals(MathJSON.exportExpression(new Expression("o.17")));
            testResult &= "3".Equals(MathJSON.exportExpression(new Expression("b1.111")));
            MathJSON.ImportOptions options = MathJSON.ImportOptions.defaults().withKilometresAsScalar(true);
            MathJSON.Result<Expression> projected = MathJSON.importExpressionWithOptions(
                    "[\"Quantity\",9007199254740993,{\"str\":\"km\"}]", options);
            IList<MathJSON.Diagnostic> diagnostics = projected.getDiagnostics();
            testResult &= projected.isSuccess() && diagnostics.Count == 1 && diagnostics[0].getPath().Length == 0
                    && "UNIT_PROJECTED_TO_SCALAR".Equals(diagnostics[0].getCode());
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0486() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON resource bounds and structural rejection";
            TestCommonTools.consolePrintTestApiStart(486, testDescr);
            StringBuilder deep = new StringBuilder();
            for (int i = 0; i < 255; i++) deep.Append("[\"Negate\",");
            deep.Append('1');
            for (int i = 0; i < 255; i++) deep.Append(']');
            bool testResult = MathJSON.importExpression(deep.ToString()).getValue().calculate() == -1;
            StringBuilder many = new StringBuilder("{\"num\":\"0\",\"comment\":[0");
            for (int i = 0; i < 250000; i++) many.Append(",0");
            many.Append("]}");
            char[] digits = new char[1025];
            for (int i = 0; i < digits.Length; i++) digits[i] = '1';
            char[] name = new char[257];
            for (int i = 0; i < name.Length; i++) name[i] = 'x';
            String[][] cases = {
                    new String[] {"[\"Negate\"," + deep + "]", "RESOURCE_LIMIT"},
                    new String[] {many.ToString(), "RESOURCE_LIMIT"},
                    new String[] {"{\"num\":\"" + new String(digits) + "\"}", "RESOURCE_LIMIT"},
                    new String[] {"\"" + new String(name) + "\"", "RESOURCE_LIMIT"},
                    new String[] {"{\"num\":\"1e9999999999999999999999\"}", "UNSUPPORTED_NUMBER"},
                    new String[] {"\"PositiveInfinity\"", "UNSUPPORTED_NUMBER"},
                    new String[] {"\"NegativeInfinity\"", "UNSUPPORTED_NUMBER"},
                    new String[] {"[\"Rational\",[\"Add\",1,2],3]", "UNSUPPORTED_NUMBER"}
            };
            foreach (String[] example in cases) {
                testResult &= mathJsonError(MathJSON.importExpression(example[0]), example[1]);
            }
            testResult &= mathJsonError(MathJSON.importDefinition("[\"Add\",1e400,1]"), "INVALID_ROOT");
            testResult &= mathJsonError(MathJSON.importExpression("{\"num\":\"1(3)\"}"), "UNSUPPORTED_NUMBER");
            String[][] unsupported = {
                    new String[] {"iff(1=1,2)", "UNSUPPORTED_NODE"}
            };
            foreach (String[] example in unsupported) {
                testResult &= mathJsonError(MathJSON.exportExpressionWithDiagnostics(new Expression(example[0])), example[1]);
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0487() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON contextual powers in two log calls passed to a user function";
            TestCommonTools.consolePrintTestApiStart(487, testDescr);
            Argument originalX = new Argument("x", 1);
            Argument importedX = new Argument("x", 1);
            Function originalFold = new Function("foldV6", "a+2*b", "a", "b");
            Function importedFold = new Function("foldV6", "a+2*b", "a", "b");
            Expression original = new Expression("foldV6(log(2^3!,2^-x),log(2^-x,2^3!))", originalX, originalFold);
            String expectedTree = "[\"foldV6\",[\"Log\",[\"Power\",2,[\"Negate\",\"x\"]],[\"Power\",2,[\"Factorial\",3]]],"
                    + "[\"Log\",[\"Factorial\",[\"Power\",2,3]],[\"Power\",2,[\"Negate\",\"x\"]]]]";
            String exported = MathJSON.exportExpression(original);
            Expression imported = MathJSON.importExpression(exported, importedX, importedFold).getValue();
            bool testResult = expectedTree.Equals(exported);
            foreach (int x in new int[]{1, 3}) {
                originalX.setArgumentValue(x);
                importedX.setArgumentValue(x);
                // The first log has base 64 and the second has base 2^-x.
                double expected = -x / 6.0 - 2 * Math.Log(40320) / (x * Math.Log(2));
                double before = original.calculate();
                double after = imported.calculate();
                testResult &= Math.Abs(before - expected) <= 1e-12 && Math.Abs(after - before) <= 1e-12;
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0488() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON Block combines a constant root degree, recursion, sum and product";
            TestCommonTools.consolePrintTestApiStart(488, testDescr);
            String block = "[\"Block\","
                    + "[\"Declare\",\"grade\",[\"Dictionary\",[\"KeyValuePair\",\"value\",2],[\"KeyValuePair\",\"constant\",\"True\"]]],"
                    + "[\"DefineFunction\",\"rootWrap\",[\"Function\",[\"Root\",\"t\",\"grade\"],\"t\"]],"
                    + "[\"DefineFunction\",\"series\",[\"Function\",[\"If\",[\"LessEqual\",\"n\",0],0,"
                    + "[\"Add\",[\"rootWrap\",[\"Power\",\"n\",2]],[\"series\",[\"Subtract\",\"n\",1]]]],\"n\"]],"
                    + "[\"Add\",[\"Sum\",[\"series\",\"j\"],[\"Limits\",\"j\",1,3]],"
                    + "[\"Product\",[\"Power\",\"k\",2],[\"Limits\",\"k\",1,2]]]]";
            Expression original = MathJSON.importExpression(block).getValue();
            double before = original.calculate();
            String exported = MathJSON.exportProgram(original);
            Expression restored = MathJSON.importExpression(exported).getValue();
            // The triangular numbers 1, 3, 6 and the product 1 * 4 give 14.
            bool testResult = before == 14 && restored.calculate() == before && block.Equals(exported)
                    && restored.getFunction("series").calculate(3) == 6;
            // With first roots the partial sums become 1, 5, 14, while the product stays 4.
            restored.getConstant("grade").setConstantValue(1);
            testResult &= restored.calculate() == 24 && original.calculate() == 14;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0489() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON object-form If combines explicit projections, diagnostics and lazy evaluation";
            TestCommonTools.consolePrintTestApiStart(489, testDescr);
            String json = "{\"fn\":[\"If\",[\"Equal\",{\"sym\":\"probeX\"},0],"
                    + "[\"Add\",[\"Quantity\",{\"num\":\"0.(3)\"},{\"str\":\"km\"}],"
                    + "[\"Subtract\",{\"num\":\"9007199254740993\"},{\"num\":\"9007199254740992\"}],[\"Rational\",-2,3]],"
                    + "[\"Divide\",1,{\"sym\":\"probeX\"}]],\"comment\":\"offline MathJSON fixture\"}";
            Argument probeX = new Argument("probeX", 0);
            MathJSON.ImportOptions options = MathJSON.ImportOptions.defaults().withKilometresAsScalar(true);
            MathJSON.Result<Expression> imported = MathJSON.importExpressionWithOptions(json, options, probeX);
            Expression expression = imported.getValue();
            // The integer subtraction becomes zero, leaving 1000/3 - 2/3.
            bool testResult = Math.Abs(expression.calculate() - 998.0 / 3) <= 1e-12;
            String path = "/fn/2/1";
            testResult &= imported.getDiagnostics().Count == 1 && mathJsonWarning(imported, 0, "UNIT_PROJECTED_TO_SCALAR", path)
                    && imported.getDiagnostics()[0].getOffset() == json.IndexOf("[\"Quantity\"");
            String projected = MathJSON.exportExpression(expression);
            Argument restoredX = new Argument("probeX", 0);
            Expression restored = MathJSON.importExpression(projected, restoredX).getValue();
            testResult &= Math.Abs(restored.calculate() - 998.0 / 3) <= 1e-12;
            probeX.setArgumentValue(4);
            restoredX.setArgumentValue(4);
            testResult &= expression.calculate() == 0.25 && restored.calculate() == 0.25;
            var rejected = MathJSON.importExpression(json, probeX);
            MathJSON.Diagnostic error = rejected.getError();
            testResult &= mathJsonError(rejected, "UNSUPPORTED_NODE") && path.Equals(error.getPath());
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0490() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON renamed built-in inside a user function used with a conditional and powers";
            TestCommonTools.consolePrintTestApiStart(490, testDescr);
            String source = "if(1<2,kernel(3)+2^(3!),0)";
            String expectedFormula = "[\"If\",[\"Less\",1,2],[\"Add\",[\"kernel\",3],[\"Power\",2,[\"Factorial\",3]]],0]";
            bool testResult = true;
            mXparser.modifyBuiltinToken(Function1Arg.SQRT_STR, "shiftedSqrt");
            try {
                Function kernel = new Function("kernel", "shiftedSqrt(t^2)+1", "t");
                Expression original = new Expression(source, kernel);
                String formula = MathJSON.exportExpression(original);
                testResult &= original.calculate() == 68 && expectedFormula.Equals(formula)
                        && MathJSON.importExpression(formula, kernel).getValue().calculate() == 68;
                MathJSON.Result<String> renamedProgram = MathJSON.exportProgramWithDiagnostics(original);
                testResult &= renamedProgram.isSuccess() && MathJSON.importExpression(renamedProgram.getValue()).getValue().calculate() == 68;
                MathJSON.Result<Expression> renamedImport = MathJSON.importExpression("[\"If\",\"False\",[\"Sqrt\",9],4]");
                testResult &= renamedImport.isSuccess() && renamedImport.getValue().calculate() == 4;
            } finally {
                mXparser.unmodifyBuiltinTokens(Function1Arg.SQRT_STR);
            }
            Expression restoredVocabulary = new Expression(source, new Function("kernel", "sqrt(t^2)+1", "t"));
            String block = MathJSON.exportProgram(restoredVocabulary);
            String expectedBlock = "[\"Block\",[\"DefineFunction\",\"kernel\","
                    + "[\"Function\",[\"Add\",[\"Sqrt\",[\"Power\",\"t\",2]],1],\"t\"]]," + expectedFormula + "]";
            testResult &= expectedBlock.Equals(block) && MathJSON.importExpression(block).getValue().calculate() == 68;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0491() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON validates the inactive branch of a Block function with a constant sum limit";
            TestCommonTools.consolePrintTestApiStart(491, testDescr);
            String valid = "[\"Block\",[\"Declare\",\"steps\",[\"Dictionary\",[\"KeyValuePair\",\"value\",3],"
                    + "[\"KeyValuePair\",\"constant\",\"True\"]]],"
                    + "[\"DefineFunction\",\"selected\",[\"Function\",[\"If\",[\"GreaterEqual\",\"argT\",0],"
                    + "[\"Sum\",[\"Power\",\"i\",2],[\"Limits\",\"i\",1,\"steps\"]],[\"Divide\",1,[\"Rational\",5,5]]],\"argT\"]],"
                    + "[\"selected\",3]]";
            Expression imported = MathJSON.importExpression(valid).getValue();
            bool testResult = imported.calculate() == 14 && imported.getFunction("selected").calculate(-1) == 1;
            String zeroDivisor = valid.Replace("[\"Rational\",5,5]", "[\"Rational\",0,5]");
            MathJSON.Result<Expression> conditional = MathJSON.importExpression(zeroDivisor);
            testResult &= conditional.isSuccess() && conditional.getValue().calculate() == 14
                    && Double.IsNaN(conditional.getValue().getFunction("selected").calculate(-1));
            String invalid = valid.Replace("[\"Rational\",5,5]", "[\"Rational\",5,0]");
            var rejected = MathJSON.importExpression(invalid);
            MathJSON.Diagnostic error = rejected.getError();
            testResult &= mathJsonError(rejected, "UNSUPPORTED_NUMBER") && "/2/2/1/3/2/2".Equals(error.getPath())
                    && error.getOffset() == invalid.IndexOf("[\"Rational\",5,0]") + "[\"Rational\",5,".Length;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }
        [TestMethod]
        public void testApi0492() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON export returns a standard Error node or a typed diagnostic";
            TestCommonTools.consolePrintTestApiStart(492, testDescr);
            Expression unsupported = new Expression("x??1", new Argument("x", 2));
            String expected = "[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:UNSUPPORTED_NODE\"},"
                    + "{\"str\":\"Unsupported MathJSON construct\"},{\"str\":\"\"},-1]]";
            String formula = MathJSON.exportExpression(unsupported);
            MathJSON.Result<String> result = MathJSON.exportExpressionWithDiagnostics(unsupported);
            bool testResult = expected.Equals(formula) && expected.Equals(unsupported.getExpressionAsMathJSON())
                    && expected.Equals(MathJSON.exportProgram(unsupported))
                    && mathJsonError(result, "UNSUPPORTED_NODE")
                    && "Unsupported MathJSON construct".Equals(result.getError().getMessage());
            String invalidDefinition = "[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:INVALID_ARGUMENT\"},"
                    + "{\"str\":\"Invalid MathJSON conversion argument\"},{\"str\":\"\"},-1]]";
            testResult &= invalidDefinition.Equals(MathJSON.exportDefinition(null))
                    && mathJsonError(MathJSON.exportDefinitionWithDiagnostics(null), "INVALID_ARGUMENT")
                    && mathJsonError(MathJSON.importExpression(formula), "INPUT_ERROR");
            Expression supported = new Expression("2+3");
            MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(supported);
            MathJSON.Result<String> program = MathJSON.exportProgramWithDiagnostics(supported);
            Constant constant = new Constant("exampleValue", 5);
            MathJSON.Result<String> declaration = MathJSON.exportDefinitionWithDiagnostics(constant);
            testResult &= exported.isSuccess() && exported.getError() == null && (exported.getDiagnostics().Count == 0)
                    && "[\"Add\",2,3]".Equals(exported.getValue())
                    && program.isSuccess() && MathJSON.exportProgram(supported).Equals(program.getValue())
                    && declaration.isSuccess() && MathJSON.exportDefinition(constant).Equals(declaration.getValue());
            String lexicalError = MathJSON.exportExpression(new Expression("1+\""));
            testResult &= lexicalError.StartsWith("[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:INVALID_MXPARSER_SOURCE\"}")
                    && lexicalError.Contains("\\\"") && lexicalError.Contains("\\n")
                    && mathJsonError(MathJSON.importExpression(lexicalError), "INPUT_ERROR");
            char[] longName = new char[1200];
            for (int i = 0; i < longName.Length; i++) longName[i] = 'z';
            Expression unknown = new Expression(new String(longName) + "(1)");
            MathJSON.Result<String> unknownResult = MathJSON.exportExpressionWithDiagnostics(unknown);
            String shortened = MathJSON.exportExpression(unknown);
            testResult &= mathJsonError(unknownResult, "RESOURCE_LIMIT")
                    && mathJsonError(MathJSON.importExpression(shortened), "INPUT_ERROR");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0493() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON import returns failures, warnings and usable results without exceptions";
            TestCommonTools.consolePrintTestApiStart(493, testDescr);
            String invalid = "[\"Add\",[\"Quantity\",2,{\"str\":\"km\"}],[\"Rational\",1,0]]";
            MathJSON.ImportOptions options = MathJSON.ImportOptions.defaults().withKilometresAsScalar(true);
            MathJSON.Result<Expression> failed = MathJSON.importExpressionWithOptions(invalid, options);
            bool testResult = mathJsonError(failed, "UNSUPPORTED_NUMBER")
                    && "/2/2".Equals(failed.getError().getPath())
                    && failed.getError().getOffset() == invalid.LastIndexOf('0');
            String remote = " {\"fn\":[\"Error\",{\"str\":\"external-error\"}]}";
            MathJSON.Result<PrimitiveElement> remoteFailure = MathJSON.importDefinition(remote);
            testResult &= mathJsonError(remoteFailure, "INPUT_ERROR") && (remoteFailure.getError().getPath().Length == 0)
                    && remoteFailure.getError().getOffset() == 1;
            testResult &= mathJsonError(MathJSON.importExpression(null), "INVALID_ARGUMENT")
                    && mathJsonError(MathJSON.importExpressionWithOptions("1", null), "INVALID_ARGUMENT")
                    && mathJsonError(MathJSON.importDefinition("1", (PrimitiveElement[]) null), "INVALID_ARGUMENT");
            MathJSON.Result<Expression> clean = MathJSON.importExpression("[\"Add\",2,3]");
            MathJSON.Result<Expression> projected = MathJSON.importExpressionWithOptions(
                    "[\"Quantity\",2,{\"str\":\"km\"}]", options);
            MathJSON.Result<PrimitiveElement> definition = MathJSON.importDefinition(
                    "[\"Declare\",\"exampleValue\",{\"dict\":{\"value\":5}}]");
            testResult &= clean.isSuccess() && clean.getError() == null && clean.getValue().calculate() == 5
                    && projected.isSuccess() && projected.getError() == null && projected.getValue().calculate() == 2000
                    && projected.getDiagnostics().Count == 1
                    && "UNIT_PROJECTED_TO_SCALAR".Equals(projected.getDiagnostics()[0].getCode())
                    && definition.isSuccess() && definition.getError() == null
                    && definition.getValue() is Argument && ((Argument) definition.getValue()).getArgumentValue() == 5;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0494() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON errors and warnings use the active mXparser StringResources";
            TestCommonTools.consolePrintTestApiStart(494, testDescr);
            String[] languages = {"en", "pl", "de", "fr", "es", "it", "pt", "zh", "ja", "ru", "tr", "ko", "cs", "uk", "ar", "nl", "id", "vi", "zh-Hant"};
            String[] messages = {
                    "Unsupported MathJSON construct", "Nieobsługiwana konstrukcja MathJSON",
                    "Nicht unterstützte MathJSON-Konstruktion", "Construction MathJSON non prise en charge",
                    "Construcción MathJSON no admitida", "Costrutto MathJSON non supportato",
                    "Construção MathJSON não suportada", "不支持的 MathJSON 结构", "対応していない MathJSON の構造です。",
                    "Неподдерживаемая конструкция MathJSON",
                    "Desteklenmeyen MathJSON yapısı",
                    "지원되지 않는 MathJSON 구문 요소",
                    "Nepodporovaná konstrukce MathJSON",
                    "Непідтримувана конструкція MathJSON",
                    "بنية MathJSON غير مدعومة",
                    "Niet-ondersteunde MathJSON-constructie",
                    "Konstruksi MathJSON tidak didukung",
                    "Cấu trúc MathJSON không được hỗ trợ",
                    "不支援此 MathJSON 結構"
            };
            String[] warningMessages = {
                    "Quantity converted to metres", "Przeliczono wielkość na metry",
                    "Größe in Meter umgerechnet", "Quantité convertie en mètres",
                    "Magnitud convertida a metros", "Quantità convertita in metri",
                    "Grandeza convertida em metros", "量值已换算为米", "単位付きの量をメートルに換算しました。",
                    "Величина переведена в метры",
                    "Nicelik metreye dönüştürüldü",
                    "물리량을 미터로 환산했습니다",
                    "Veličina byla převedena na metry",
                    "Величину переведено в метри",
                    "حُوّلت الكمية إلى أمتار",
                    "De grootheid is omgerekend naar meters",
                    "Besaran dikonversi ke meter",
                    "Đại lượng đã được đổi sang mét",
                    "已將量值換算為公尺"
            };
            String foreign = "[\"Add\",1,[\"List\",0]]";
            String quantity = "[\"Quantity\",2,{\"str\":\"km\"}]";
            Expression unsupported = new Expression("x??1", new Argument("x", 2));
            Expression supported = new Expression("2+3");
            MathJSON.ImportOptions options = MathJSON.ImportOptions.defaults().withKilometresAsScalar(true);
            StringResources saved = StringModel.getStringResources();
            bool testResult = true;
            try {
                for (int i = 0; i < languages.Length; i++) {
                    mXparser.changeLanguageTo(languages[i]);
                    MathJSON.Result<Expression> imported = MathJSON.importExpression(foreign);
                    MathJSON.Diagnostic importError = imported.getError();
                    testResult &= mathJsonError(imported, "UNSUPPORTED_NODE") && messages[i].Equals(importError.getMessage())
                            && "/2".Equals(importError.getPath()) && importError.getOffset() == foreign.IndexOf("[\"List\"");
                    MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(unsupported);
                    MathJSON.Diagnostic exportError = exported.getError();
                    String errorJson = "[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:UNSUPPORTED_NODE\"},"
                            + "{\"str\":\"" + messages[i] + "\"},{\"str\":\"\"},-1]]";
                    testResult &= mathJsonError(exported, "UNSUPPORTED_NODE") && messages[i].Equals(exportError.getMessage())
                            && (exportError.getPath().Length == 0) && exportError.getOffset() == -1
                            && errorJson.Equals(MathJSON.exportExpression(unsupported))
                            && "[\"Add\",2,3]".Equals(MathJSON.exportExpression(supported));
                    MathJSON.Result<Expression> projected = MathJSON.importExpressionWithOptions(quantity, options);
                    testResult &= projected.isSuccess() && projected.getDiagnostics().Count == 1;
                    if (projected.getDiagnostics().Count == 1) {
                        MathJSON.Diagnostic warning = projected.getDiagnostics()[0];
                        testResult &= "UNIT_PROJECTED_TO_SCALAR".Equals(warning.getCode())
                                && warningMessages[i].Equals(warning.getMessage())
                                && (warning.getPath().Length == 0) && warning.getOffset() == 0;
                    }
                }
                StringResources custom = StringResources.languagePolish();
                custom.MATHJSON_UNRESOLVED_REFERENCE = "Brak funkcji „{0}” ({0}).";
                StringModel.setStringResources(custom);
                MathJSON.Result<Expression> missing = MathJSON.importExpression("[\"sampleFunction\",1]");
                testResult &= missing.isSuccess() && missing.getDiagnostics().Count == 1
                        && "UNRESOLVED_FUNCTION".Equals(missing.getDiagnostics()[0].getCode())
                        && "Brak funkcji „sampleFunction” (sampleFunction).".Equals(missing.getDiagnostics()[0].getMessage());
                MathJSON.Result<Expression> rational = MathJSON.importExpression("[\"Rational\",1,0]");
                testResult &= mathJsonError(rational, "UNSUPPORTED_NUMBER")
                        && "Nieobsługiwana liczba przy konwersji MathJSON".Equals(rational.getError().getMessage());
                custom.MATHJSON_UNSUPPORTED_NUMBER = null;
                custom.MATHJSON_UNSUPPORTED_CONSTRUCT = null;
                custom.MATHJSON_UNIT_PROJECTED_TO_SCALAR = null;
                MathJSON.Result<Expression> noErrorText = MathJSON.importExpression("[\"Rational\",1,0]");
                MathJSON.Result<Expression> noWarningText = MathJSON.importExpressionWithOptions(quantity, options);
                testResult &= mathJsonError(noErrorText, "UNSUPPORTED_NUMBER") && (noErrorText.getError().getMessage().Length == 0)
                        && "/2".Equals(noErrorText.getError().getPath()) && noErrorText.getError().getOffset() == 14
                        && "[\"Error\",[\"ErrorCode\",{\"str\":\"mxparser:UNSUPPORTED_NODE\"},{\"str\":\"\"},{\"str\":\"\"},-1]]"
                        .Equals(MathJSON.exportExpression(unsupported))
                        && noWarningText.isSuccess() && noWarningText.getDiagnostics().Count == 1
                        && "UNIT_PROJECTED_TO_SCALAR".Equals(noWarningText.getDiagnostics()[0].getCode())
                        && (noWarningText.getDiagnostics()[0].getMessage().Length == 0);
            } finally {
                StringModel.setStringResources(saved);
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0495() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON leaves ordinary operation domains to mXparser on import and export";
            TestCommonTools.consolePrintTestApiStart(495, testDescr);
            String[][] cases = {
                    new String[] {"19!", "[\"Factorial\",19]"},
                    new String[] {"root(3,-8)", "[\"Root\",[\"Negate\",8],3]"},
                    new String[] {"1/0", "[\"Divide\",1,0]"},
                    new String[] {"sqrt(-1)", "[\"Sqrt\",-1]"},
                    new String[] {"ln(0)", "[\"Ln\",0]"},
                    new String[] {"log(1,8)", "[\"Log\",8,1]"},
                    new String[] {"0^0", "[\"Power\",0,0]"},
                    new String[] {"if(1.25<1.5,7,8)", "[\"If\",[\"Less\",{\"num\":\"1.25\"},{\"num\":\"1.5\"}],7,8]"},
                    new String[] {"if(1=1,7,1/0)", "[\"If\",[\"Equal\",1,1],7,[\"Divide\",1,0]]"}
            };
            double[] expected = {121645100408832000.0, -2, Double.NaN, Double.NaN, Double.NegativeInfinity,
                    Double.NaN, 1, 7, 7};
            bool testResult = true;
            for (int i = 0; i < cases.Length; i++) {
                Expression original = new Expression(cases[i][0]);
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(original);
                MathJSON.Result<Expression> imported = MathJSON.importExpression(cases[i][1]);
                testResult &= exported.isSuccess() && cases[i][1].Equals(exported.getValue())
                        && imported.isSuccess();
                if (imported.isSuccess()) {
                    double originalValue = original.calculate();
                    double importedValue = imported.getValue().calculate();
                    testResult &= Double.IsNaN(expected[i])
                            ? Double.IsNaN(originalValue) && Double.IsNaN(importedValue)
                            : originalValue == expected[i] && importedValue == expected[i];
                }
            }
            String powerJson = "[\"Power\",\"x\",\"y\"]";
            Argument x = new Argument("x", 2);
            Argument y = new Argument("y", 3);
            Expression originalPower = new Expression("x^y", x, y);
            MathJSON.Result<Expression> power = MathJSON.importExpression(powerJson, x, y);
            testResult &= powerJson.Equals(MathJSON.exportExpression(originalPower)) && power.isSuccess();
            if (power.isSuccess()) {
                testResult &= originalPower.calculate() == 8 && power.getValue().calculate() == 8;
                y.setArgumentValue(-3);
                testResult &= originalPower.calculate() == 0.125 && power.getValue().calculate() == 0.125;
            }
            MathJSON.Result<Expression> negativeRoot = MathJSON.importExpression("[\"Root\",-8,3]");
            testResult &= negativeRoot.isSuccess() && negativeRoot.getValue().calculate() == -2;
            MathJSON.Result<Expression> rationalBase = MathJSON.importExpression("[\"Power\",[\"Rational\",0,1],0]");
            testResult &= rationalBase.isSuccess() && rationalBase.getValue().calculate() == 1;
            MathJSON.Result<Expression> longSum = MathJSON.importExpression("[\"Sum\",\"i\",[\"Limits\",\"i\",1,1001]]");
            testResult &= longSum.isSuccess() && longSum.getValue().calculate() == 501501;
            testResult &= MathJSON.exportExpressionWithDiagnostics(new Expression("sum(i,1,1001,i)")).isSuccess();
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0496() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON delegates Sum and Product bounds to mXparser";
            TestCommonTools.consolePrintTestApiStart(496, testDescr);
            Argument n = new Argument("n", 5);
            String[][] examples = {
                    new String[] {"sum(i,1,n,i)", "[\"Sum\",\"i\",[\"Limits\",\"i\",1,\"n\"]]"},
                    new String[] {"prod(i,1,n,i)", "[\"Product\",\"i\",[\"Limits\",\"i\",1,\"n\"]]"},
                    new String[] {"sum(i,3,1,i)", "[\"Sum\",\"i\",[\"Limits\",\"i\",3,1]]"},
                    new String[] {"sum(i,1,2.5,i)", "[\"Sum\",\"i\",[\"Limits\",\"i\",1,2.5]]"},
                    new String[] {"sum(i,1,2,sum(j,1,i,j))", "[\"Sum\",[\"Sum\",\"j\",[\"Limits\",\"j\",1,\"i\"]],[\"Limits\",\"i\",1,2]]"}
            };
            double[] expected = {15, 120, 6, 3, 4};
            bool testResult = true;
            for (int i = 0; i < examples.Length; i++) {
                Expression original = new Expression(examples[i][0], n);
                MathJSON.Result<Expression> imported = MathJSON.importExpression(examples[i][1], n);
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(original);
                testResult &= original.calculate() == expected[i] && imported.isSuccess()
                        && imported.getValue().calculate() == expected[i] && exported.isSuccess();
                if (exported.isSuccess()) {
                    MathJSON.Result<Expression> restored = MathJSON.importExpression(exported.getValue(), n);
                    testResult &= restored.isSuccess() && restored.getValue().calculate() == expected[i];
                }
            }
            MathJSON.Result<Expression> dynamic = MathJSON.importExpression(examples[0][1], n);
            n.setArgumentValue(6);
            testResult &= dynamic.isSuccess() && dynamic.getValue().calculate() == 21;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0497() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON validates supplied definitions on reference";
            TestCommonTools.consolePrintTestApiStart(497, testDescr);
            Argument x = new Argument("x", 10);
            Argument dependent = new Argument("valueY", "x+2", x);
            Argument duplicate1 = new Argument("valueZ", 1);
            Argument duplicate2 = new Argument("valueZ", 2);
            RecoveringArgumentSource host = new RecoveringArgumentSource();
            host.failureKind = 1;
            Argument extended = new Argument("hostValue", host);
            MathJSON.Result<Expression> ignored = MathJSON.importExpression("[\"Add\",\"x\",2]",
                    dependent, duplicate1, duplicate2, extended, x, null, new Expression("7"));
            bool testResult = ignored.isSuccess() && ignored.getValue().calculate() == 12;
            MathJSON.Result<Expression> linkedDependent = MathJSON.importExpression("\"valueY\"", dependent);
            testResult &= linkedDependent.isSuccess() && linkedDependent.getValue().getArgument("valueY") == dependent
                    && linkedDependent.getValue().calculate() == 12;
            MathJSON.Result<Expression> linkedHost = MathJSON.importExpression("\"hostValue\"", extended);
            testResult &= linkedHost.isSuccess() && linkedHost.getValue().getArgument("hostValue") == extended
                    && linkedHost.getDiagnostics().Count == 1 && host.failureKind == 1;
            MathJSON.Result<Expression> duplicate = MathJSON.importExpression("[\"Add\",1,\"valueZ\"]", duplicate1, duplicate2);
            testResult &= mathJsonError(duplicate, "NAME_COLLISION") && "/2".Equals(duplicate.getError().getPath());
            MathJSON.Result<Expression> repeated = MathJSON.importExpression("\"x\"", x, x);
            testResult &= repeated.isSuccess() && repeated.getValue().calculate() == 10;
            Argument subclass = new MathJsonHostArgument();
            MathJSON.Result<Expression> ignoredSubclass = MathJSON.importExpression("1", subclass);
            testResult &= ignoredSubclass.isSuccess() && ignoredSubclass.getValue().calculate() == 1
                    && "1".Equals(MathJSON.exportExpression(new Expression("1", subclass)));
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0498() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON unary associative operations and large integral Rational atoms";
            TestCommonTools.consolePrintTestApiStart(498, testDescr);
            Argument x = new Argument("x", 7);
            MathJSON.Result<Expression> unary = MathJSON.importExpression("[\"Multiply\",[\"Add\",\"x\"]]", x);
            bool testResult = unary.isSuccess() && unary.getValue().calculate() == 7
                    && "\"x\"".Equals(MathJSON.exportExpression(unary.getValue()));
            String[] rationals = {"[\"Rational\",9007199254740992,2]",
                    "[\"Rational\",{\"num\":\"1.8014398509481984e16\"},-2]"};
            double[] expected = {4503599627370496.0, -9007199254740992.0};
            for (int i = 0; i < rationals.Length; i++) {
                MathJSON.Result<Expression> rational = MathJSON.importExpression(rationals[i]);
                testResult &= rational.isSuccess() && rational.getValue().calculate() == expected[i];
            }
            testResult &= mathJsonError(MathJSON.importExpression("[\"Add\"]"), "INVALID_ARITY");
            testResult &= mathJsonError(MathJSON.importExpression("[\"Multiply\"]"), "INVALID_ARITY");
            testResult &= mathJsonError(MathJSON.importExpression("[\"Rational\",1.5,2]"), "UNSUPPORTED_NUMBER");
            testResult &= mathJsonError(MathJSON.importExpression("[\"Rational\",2,0]"), "UNSUPPORTED_NUMBER");
            Expression fraction = new Expression("9007199254740992_2");
            MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(fraction);
            testResult &= exported.isSuccess() && exported.getValue().StartsWith("[\"Rational\",");
            if (exported.isSuccess()) {
                MathJSON.Result<Expression> restored = MathJSON.importExpression(exported.getValue());
                testResult &= restored.isSuccess() && restored.getValue().calculate() == expected[0];
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0499() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON shares messages while retaining diagnostic codes and positions";
            TestCommonTools.consolePrintTestApiStart(499, testDescr);
            MathJSON.Result<Expression> first = MathJSON.importExpression("1 true");
            MathJSON.Result<Expression> second = MathJSON.importExpression("[1,]");
            bool testResult = mathJsonError(first, "INVALID_JSON") && mathJsonError(second, "INVALID_JSON")
                    && "Invalid JSON syntax".Equals(first.getError().getMessage())
                    && first.getError().getMessage().Equals(second.getError().getMessage())
                    && first.getError().getPath().Length == 0 && first.getError().getOffset() == 2
                    && "/1".Equals(second.getError().getPath()) && second.getError().getOffset() == 3;
            MathJSON.Result<Expression> shape = MathJSON.importExpression("[\"Add\",1,true]");
            MathJSON.Result<PrimitiveElement> root = MathJSON.importDefinition("1");
            testResult &= mathJsonError(shape, "INVALID_SHAPE") && mathJsonError(root, "INVALID_ROOT")
                    && "Invalid MathJSON structure".Equals(shape.getError().getMessage())
                    && shape.getError().getMessage().Equals(root.getError().getMessage())
                    && "/2".Equals(shape.getError().getPath()) && shape.getError().getOffset() == 9
                    && root.getError().getPath().Length == 0 && root.getError().getOffset() == 0;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0500() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON direct recursion follows the mXparser recursion limit";
            TestCommonTools.consolePrintTestApiStart(500, testDescr);
            String[] definitions = {"walk(n)=if(n<=0,1,n*walk(n-1))", "walk(n)=walk(n)",
                    "walk(n)=1+walk(n-1)", "walk(n)=if(n<=0,walk(n+1),walk(n-1))", "walk(n)=if(walk(n)>0,1,0)",
                    "walk(n)=sum(i,1,1,walk(n))", "walk(n)=sum(i,1,walk(n),i)", "walk(n)=prod(i,1,1,walk(n))",
                    "walk(n)=if(n<=0,0,sum(i,1,1,walk(n)))"};
            String[] bodies = {"[\"If\",[\"LessEqual\",\"n\",0],1,[\"Multiply\",\"n\",[\"walk\",[\"Subtract\",\"n\",1]]]]",
                    "[\"walk\",\"n\"]", "[\"Add\",1,[\"walk\",[\"Subtract\",\"n\",1]]]",
                    "[\"If\",[\"LessEqual\",\"n\",0],[\"walk\",[\"Add\",\"n\",1]],[\"walk\",[\"Subtract\",\"n\",1]]]",
                    "[\"If\",[\"Greater\",[\"walk\",\"n\"],0],1,0]",
                    "[\"Sum\",[\"walk\",\"n\"],[\"Limits\",\"i\",1,1]]", "[\"Sum\",\"i\",[\"Limits\",\"i\",1,[\"walk\",\"n\"]]]",
                    "[\"Product\",[\"walk\",\"n\"],[\"Limits\",\"i\",1,1]]",
                    "[\"If\",[\"LessEqual\",\"n\",0],0,[\"Sum\",[\"walk\",\"n\"],[\"Limits\",\"i\",1,1]]]"};
            bool testResult = true;
            int saved = mXparser.getMaxAllowedRecursionDepth();
            try {
                mXparser.setMaxAllowedRecursionDepth(48);
                for (int i = 0; i < definitions.Length; i++) {
                    Expression original = new Expression("walk(4)", new Function(definitions[i]));
                    String wire = "[\"Block\",[\"DefineFunction\",\"walk\",[\"Function\"," + bodies[i] + ",\"n\"]],[\"walk\",4]]";
                    MathJSON.Result<Expression> imported = MathJSON.importExpression(wire);
                    MathJSON.Result<String> exported = MathJSON.exportProgramWithDiagnostics(original);
                    if (i >= 4) {
                        testResult &= original.checkSyntax() && mathJsonError(imported, "UNSUPPORTED_PROGRAM")
                                && mathJsonError(exported, "UNSUPPORTED_PROGRAM");
                        if (i == 4 && imported.getError() != null)
                            testResult &= "/1/2/1/1/1".Equals(imported.getError().getPath());
                        continue;
                    }
                    testResult &= original.checkSyntax() && imported.isSuccess() && exported.isSuccess();
                    if (!imported.isSuccess() || !exported.isSuccess()) continue;
                    MathJSON.Result<Expression> restored = MathJSON.importExpression(exported.getValue());
                    testResult &= restored.isSuccess();
                    if (!restored.isSuccess()) continue;
                    foreach (Expression expression in new Expression[]{original, imported.getValue(), restored.getValue()}) {
                        Function function = expression.getFunction("walk");
                        testResult &= function != null && function.getFunction("walk") == function;
                        double first = expression.calculate(), second = expression.calculate();
                        testResult &= i == 0 ? first == 24 && second == 24 : Double.IsNaN(first) && Double.IsNaN(second);
                    }
                }
            } finally {
                mXparser.setMaxAllowedRecursionDepth(saved);
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0501() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON export ignores unused extensions without invoking callbacks";
            TestCommonTools.consolePrintTestApiStart(501, testDescr);
            RecoveringArgumentSource argumentSource = new RecoveringArgumentSource();
            Argument extra = new Argument("unusedArg", argumentSource);
            LaTeXFunctionExtension functionSource = new LaTeXFunctionExtension();
            Function extraFunction = new Function("unusedFn", functionSource);
            Argument x = new Argument("x", 2);
            Function inc = new Function("inc(t)=t+1");
            Expression plain = new Expression("inc(x)", x, inc);
            Expression augmented = new Expression("inc(x)", extra, extraFunction, x, inc);
            Function outer = new Function("outer(t)=t+1");
            outer.addDefinitions(extra, extraFunction);
            Expression usesArgument = new Expression("unusedArg+1", extra);
            Expression usesFunction = new Expression("unusedFn(1)", extraFunction);
            int metadataBefore = functionSource.metadata;
            argumentSource.failureKind = 1;
            MathJSON.Result<String> formula = MathJSON.exportExpressionWithDiagnostics(augmented);
            MathJSON.Result<String> program = MathJSON.exportProgramWithDiagnostics(augmented);
            bool testResult = formula.isSuccess() && "[\"inc\",\"x\"]".Equals(formula.getValue())
                    && program.isSuccess() && MathJSON.exportProgram(plain).Equals(program.getValue());
            MathJSON.Result<String> definition = MathJSON.exportDefinitionWithDiagnostics(outer);
            testResult &= definition.isSuccess()
                    && MathJSON.exportDefinition(new Function("outer(t)=t+1")).Equals(definition.getValue());
            MathJSON.Result<String> referencedArgument = MathJSON.exportExpressionWithDiagnostics(usesArgument);
            MathJSON.Result<String> referencedFunction = MathJSON.exportExpressionWithDiagnostics(usesFunction);
            testResult &= referencedArgument.isSuccess() && "[\"Add\",\"unusedArg\",1]".Equals(referencedArgument.getValue())
                    && referencedArgument.getDiagnostics().Count == 1;
            testResult &= referencedFunction.isSuccess() && "[\"unusedFn\",1]".Equals(referencedFunction.getValue())
                    && referencedFunction.getDiagnostics().Count == 1;
            testResult &= mathJsonError(MathJSON.exportProgramWithDiagnostics(usesArgument), "UNSUPPORTED_PROGRAM");
            testResult &= mathJsonError(MathJSON.exportProgramWithDiagnostics(usesFunction), "UNSUPPORTED_PROGRAM");
            testResult &= argumentSource.failureKind == 1 && functionSource.metadata == metadataBefore
                    && functionSource.calculations == 0 && functionSource.assignments == 0;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0502() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON rounds decimal underflow to zero";
            TestCommonTools.consolePrintTestApiStart(502, testDescr);
            String[] examples = {"1e-400", "-1e-400", "{\"num\":\"1E-400\"}", "{\"num\":\"-1E-400\"}",
                    "[\"Rational\",-1e-400,2]"};
            bool testResult = true;
            foreach (String example in examples) {
                MathJSON.Result<Expression> imported = MathJSON.importExpression(example);
                testResult &= imported.isSuccess() && imported.getDiagnostics().Count == 0
                        && BitConverter.DoubleToInt64Bits(imported.getValue().calculate()) == 0;
            }
            MathJSON.Result<PrimitiveElement> positive = MathJSON.importDefinition("[\"Declare\",\"valueX\",{\"dict\":{\"value\":1e-400}}]");
            MathJSON.Result<PrimitiveElement> negative = MathJSON.importDefinition("[\"Declare\",\"valueX\",{\"dict\":{\"value\":-1e-400}}]");
            testResult &= positive.isSuccess() && BitConverter.DoubleToInt64Bits(((Argument) positive.getValue()).getArgumentValue()) == 0;
            testResult &= negative.isSuccess() && BitConverter.DoubleToInt64Bits(((Argument) negative.getValue()).getArgumentValue()) == Int64.MinValue;
            testResult &= mathJsonError(MathJSON.importExpression("[\"Rational\",1,1e-400]"), "UNSUPPORTED_NUMBER")
                    && mathJsonError(MathJSON.importExpression("-1e400"), "UNSUPPORTED_NUMBER");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        private sealed class MathJsonHostArgument : Argument {
            internal MathJsonHostArgument() : base("hostSubclass", 1) {}
        }

        [TestMethod]
        public void testApi0503() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON exchanges shared functions, conditional bodies and angle units";
            TestCommonTools.consolePrintTestApiStart(503, testDescr);
            String[][] cases = {
                    new String[]{"sin(pi/2)", "[\"Sin\",[\"Divide\",\"Pi\",2]]"}, new String[]{"cos(0)", "[\"Cos\",0]"},
                    new String[]{"tg(pi/4)", "[\"Tan\",[\"Divide\",\"Pi\",4]]"}, new String[]{"exp(1)", "[\"Exp\",1]"},
                    new String[]{"Gamma(5)", "[\"Gamma\",5]"}, new String[]{"min(8,3,4)", "[\"Min\",8,3,4]"}, new String[]{"max(8,3,4)", "[\"Max\",8,3,4]"},
                    new String[]{"1+if(1<2,3,1/0)", "[\"Add\",1,[\"If\",[\"Less\",1,2],3,[\"Divide\",1,0]]]"},
                    new String[]{"min(cos(0),2)", "[\"Min\",[\"Cos\",0],2]"},
                    new String[]{"if(if(1<2,3,4)>2,1,0)", "[\"If\",[\"Greater\",[\"If\",[\"Less\",1,2],3,4],2],1,0]"},
                    new String[]{"sum(i,1,3,if(i<3,1,0))", "[\"Sum\",[\"If\",[\"Less\",\"i\",3],1,0],[\"Limits\",\"i\",1,3]]"}
            };
            double[] expected = {1, 1, 1, Math.E, 24, 3, 8, 4, 1, 1, 2};
            bool testResult = true;
            for (int i = 0; i < cases.Length; i++) {
                Expression original = new Expression(cases[i][0]);
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(original);
                MathJSON.Result<Expression> imported = MathJSON.importExpression(cases[i][1]);
                testResult &= Math.Abs(original.calculate() - expected[i]) <= 1e-14;
                testResult &= exported.isSuccess() && exported.getDiagnostics().Count == 0 && cases[i][1].Equals(exported.getValue());
                testResult &= imported.isSuccess() && imported.getDiagnostics().Count == 0
                        && Math.Abs(imported.getValue().calculate() - expected[i]) <= 1e-14;
            }
            mXparser.setDegreesMode();
            try {
                MathJSON.Result<String> degrees = MathJSON.exportExpressionWithDiagnostics(new Expression("sin(30)"));
                testResult &= degrees.isSuccess() && degrees.getDiagnostics().Count == 0
                        && "[\"Sin\",[\"Degrees\",30]]".Equals(degrees.getValue());
                MathJSON.Result<Expression> imported = MathJSON.importExpression("[\"Sin\",[\"Divide\",\"Pi\",2]]");
                testResult &= imported.isSuccess() && Math.Abs(imported.getValue().calculate() - 1) <= 1e-14;
                MathJSON.Result<Expression> restored = MathJSON.importExpression(degrees.getValue());
                testResult &= restored.isSuccess() && Math.Abs(restored.getValue().calculate() - 0.5) <= 1e-14;
                MathJSON.Result<Expression> cos = MathJSON.importExpression("[\"Cos\",[\"Degrees\",60]]");
                MathJSON.Result<Expression> tan = MathJSON.importExpression("[\"Tan\",[\"Degrees\",45]]");
                testResult &= cos.isSuccess() && Math.Abs(cos.getValue().calculate() - 0.5) <= 1e-14
                        && tan.isSuccess() && Math.Abs(tan.getValue().calculate() - 1) <= 1e-14;
                MathJSON.Result<String> nested = MathJSON.exportExpressionWithDiagnostics(new Expression("sin(rad(30))"));
                testResult &= nested.isSuccess() && "[\"Sin\",[\"Degrees\",[\"Degrees\",30]]]".Equals(nested.getValue());
            } finally {
                mXparser.setRadiansMode();
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0504() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON open formulas can be completed without reimport";
            TestCommonTools.consolePrintTestApiStart(504, testDescr);
            String json = "[\"Add\",[\"score\",2],\"offset\"]";
            MathJSON.Result<Expression> imported = MathJSON.importExpression(json);
            bool testResult = imported.isSuccess() && mathJsonWarning(imported, 0, "UNRESOLVED_FUNCTION", "/1")
                    && mathJsonWarning(imported, 1, "UNRESOLVED_SYMBOL", "/2") && imported.getDiagnostics().Count == 2;
            if (imported.isSuccess()) {
                Expression expression = imported.getValue();
                testResult &= !expression.checkSyntax()
                        && "score".Equals(String.Join(",", expression.getMissingUserDefinedFunctions()))
                        && "offset".Equals(String.Join(",", expression.getMissingUserDefinedArguments()));
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(expression);
                testResult &= exported.isSuccess() && json.Equals(exported.getValue()) && exported.getDiagnostics().Count == 2;
                expression.addDefinitions(new Function("score(t)=t^2"), new Constant("offset", 1));
                testResult &= expression.checkSyntax() && expression.calculate() == 5;
            }
            MathJSON.Result<Expression> variadic = MathJSON.importExpression("[\"Add\",[\"score\",2],[\"score\",2,3]]");
            testResult &= variadic.isSuccess() && variadic.getDiagnostics().Count == 1;
            if (variadic.isSuccess()) {
                variadic.getValue().addDefinitions(new Function("score(...)= [npar]"));
                testResult &= variadic.getValue().checkSyntax() && variadic.getValue().calculate() == 3;
            }
            String[] nested = {"[\"score\",[\"offset\",2]]", "[\"Sin\",[\"score\",2]]",
                    "[\"If\",\"True\",[\"score\",2],0]", "[\"Sum\",[\"score\",\"j\"],[\"Limits\",\"j\",1,2]]"};
            double[] expected = {81, Math.Sin(4), 4, 5};
            for (int i = 0; i < nested.Length; i++) {
                MathJSON.Result<Expression> result = MathJSON.importExpression(nested[i]);
                testResult &= result.isSuccess();
                if (result.isSuccess()) {
                    result.getValue().addDefinitions(new Function("score(t)=t^2"), new Function("offset(t)=t+7"));
                    testResult &= result.getValue().checkSyntax() && Math.Abs(result.getValue().calculate() - expected[i]) <= 1e-14;
                }
            }
            testResult &= mathJsonError(MathJSON.importExpression("[\"Block\",[\"score\",2]]"), "UNRESOLVED_FUNCTION");
            testResult &= mathJsonError(MathJSON.importExpression("[\"List\",1,2]"), "UNSUPPORTED_NODE");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0505() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON links host arguments and functions without calling them during conversion";
            TestCommonTools.consolePrintTestApiStart(505, testDescr);
            RecoveringArgumentSource argumentSource = new RecoveringArgumentSource();
            Argument extra = new Argument("hostValue", argumentSource);
            LaTeXFunctionExtension functionSource = new LaTeXFunctionExtension();
            Function function = new Function("hostFn", functionSource);
            int metadata = functionSource.metadata;
            argumentSource.failureKind = 1;
            String json = "[\"Add\",\"hostValue\",[\"hostFn\",1]]";
            MathJSON.Result<Expression> imported = MathJSON.importExpression(json, extra, function);
            bool testResult = imported.isSuccess() && mathJsonWarning(imported, 0, "EXTERNAL_DEFINITION", "/1")
                    && mathJsonWarning(imported, 1, "EXTERNAL_DEFINITION", "/2");
            if (imported.isSuccess()) {
                Expression expression = imported.getValue();
                testResult &= expression.getArgument("hostValue") == extra && expression.getFunction("hostFn") == function;
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(expression);
                testResult &= exported.isSuccess() && json.Equals(exported.getValue()) && exported.getDiagnostics().Count == 2;
                testResult &= argumentSource.failureKind == 1 && functionSource.metadata == metadata
                        && functionSource.calculations == 0 && functionSource.assignments == 0;
                argumentSource.failureKind = 0;
                testResult &= expression.calculate() == 44 && functionSource.calculations == 1;
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0506() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON preserves standard and overridden builtin bindings";
            TestCommonTools.consolePrintTestApiStart(506, testDescr);
            Argument tan = new Argument("Tan", 2);
            MathJSON.Result<Expression> scalar = MathJSON.importExpression("[\"Add\",\"Tan\",1]", tan);
            bool testResult = scalar.isSuccess() && scalar.getValue().calculate() == 3;
            Function custom = new Function("Tan(t)=t+1");
            String declaration = MathJSON.exportDefinition(custom);
            MathJSON.Result<PrimitiveElement> definition = MathJSON.importDefinition(declaration);
            testResult &= definition.isSuccess() && ((Function) definition.getValue()).calculate(2) == 3;
            testResult &= mathJsonError(MathJSON.importExpression("[\"Sum\",\"Pi\",[\"Limits\",\"Pi\",1,3]]"), "NAME_COLLISION");
            testResult &= mathJsonError(MathJSON.importDefinition("[\"DefineFunction\",\"turn\",[\"Function\",\"Pi\",\"Pi\"]]"), "NAME_COLLISION");
            Argument i = new Argument("i", 2);
            MathJSON.Result<String> symbol = MathJSON.exportExpressionWithDiagnostics(new Expression("i+1", i));
            testResult &= symbol.isSuccess() && "[\"Add\",[\"MxParserSymbol\",\"i\"],1]".Equals(symbol.getValue())
                    && mathJsonWarning(symbol, 1, "MXPARSER_EXTENSION", "");
            MathJSON.Result<Expression> restoredSymbol = MathJSON.importExpression(symbol.getValue(), i);
            testResult &= restoredSymbol.isSuccess() && restoredSymbol.getValue().calculate() == 3;
            String recursive = "[\"Block\",[\"DefineFunction\",\"Sum\",[\"Function\",\"t\",\"t\"]],"
                    + "[\"DefineFunction\",\"walk\",[\"Function\",[\"If\",[\"Less\",\"n\",1],0,"
                    + "[\"MxParserCall\",\"Sum\",[\"walk\",[\"Subtract\",\"n\",1]]]],\"n\"]],[\"walk\",3]]";
            MathJSON.Result<Expression> recursion = MathJSON.importExpression(recursive);
            testResult &= recursion.isSuccess() && recursion.getValue().calculate() == 0;
            mXparser.setToOverrideBuiltinTokens();
            try {
                Function sin = new Function("sin(t)=t+1");
                Expression overridden = new Expression("sin(0)", sin);
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(overridden);
                testResult &= overridden.calculate() == 1 && exported.isSuccess()
                        && "[\"MxParserCall\",\"sin\",0]".Equals(exported.getValue())
                        && mathJsonWarning(exported, 1, "MXPARSER_EXTENSION", "");
                MathJSON.Result<Expression> restored = MathJSON.importExpression(exported.getValue(), sin);
                testResult &= restored.isSuccess() && restored.getValue().calculate() == 1;
                String mixed = "[\"Add\",[\"Sin\",0],[\"MxParserCall\",\"sin\",0]]";
                testResult &= mathJsonError(MathJSON.importExpression(mixed, sin), "BUILTIN_UNAVAILABLE");
                mXparser.modifyBuiltinToken(Function1Arg.SIN_STR, "sine");
                MathJSON.Result<Expression> renamed = MathJSON.importExpression(mixed, sin);
                testResult &= renamed.isSuccess() && renamed.getValue().calculate() == 1;
                MathJSON.Result<String> standard = MathJSON.exportExpressionWithDiagnostics(new Expression("sine(0)"));
                testResult &= standard.isSuccess() && standard.getDiagnostics().Count == 0 && "[\"Sin\",0]".Equals(standard.getValue());
            } finally {
                mXparser.unmodifyBuiltinTokens(Function1Arg.SIN_STR);
                mXparser.setNotToOverrideBuiltinTokens();
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0507() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON carries explicit mXparser operators with a portability warning";
            TestCommonTools.consolePrintTestApiStart(507, testDescr);
            Expression original = new Expression("2^^3+1");
            MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(original);
            bool testResult = exported.isSuccess() && "[\"Add\",[\"MxParserTetration\",2,3],1]".Equals(exported.getValue())
                    && exported.getDiagnostics().Count == 1 && mathJsonWarning(exported, 0, "MXPARSER_EXTENSION", "");
            MathJSON.Result<Expression> imported = MathJSON.importExpression(exported.getValue());
            testResult &= original.calculate() == 17 && imported.isSuccess() && imported.getValue().calculate() == 17;
            testResult &= mathJsonError(MathJSON.importExpression("[\"MxParserTetration\",2]"), "INVALID_ARITY");
            String[] chains = {"2^^2^^2", "2^^3!", "2^-3^^2", "2^^-1*3"};
            double[] expected = {65536, 20922789888000.0, 0.9746546091224311, Double.NaN};
            for (int i = 0; i < chains.Length; i++) {
                Expression chain = new Expression(chains[i]);
                MathJSON.Result<String> encoded = MathJSON.exportExpressionWithDiagnostics(chain);
                MathJSON.Result<Expression> decoded = MathJSON.importExpression(encoded.getValue());
                if (encoded.isSuccess() && decoded.isSuccess()) {
                    double value = decoded.getValue().calculate();
                    testResult &= Double.IsNaN(expected[i]) ? Double.IsNaN(value) && Double.IsNaN(chain.calculate())
                            : Math.Abs(value - expected[i]) <= 1e-14 && Math.Abs(chain.calculate() - expected[i]) <= 1e-14;
                } else testResult = false;
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0508() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON exports a single function with external references";
            TestCommonTools.consolePrintTestApiStart(508, testDescr);
            Function g = new Function("g(t)=t??1");
            Function f = new Function("f(t)=g(t)+g(t)");
            f.addDefinitions(g, new Function("unused(t)=t??3"));
            String wire = "[\"DefineFunction\",\"f\",[\"Function\",[\"Add\",[\"g\",\"t\"],[\"g\",\"t\"]],\"t\"]]";
            MathJSON.Result<String> exported = MathJSON.exportDefinitionWithDiagnostics(f);
            bool testResult = f.calculate(2) == 4 && exported.isSuccess() && wire.Equals(exported.getValue())
                    && exported.getDiagnostics().Count == 1 && mathJsonWarning(exported, 0, "EXTERNAL_DEFINITION", "");
            MathJSON.Result<PrimitiveElement> imported = MathJSON.importDefinition(exported.getValue(), g);
            testResult &= imported.isSuccess() && ((Function) imported.getValue()).getFunction("g") == g
                    && ((Function) imported.getValue()).calculate(2) == 4;
            MathJSON.Result<PrimitiveElement> open = MathJSON.importDefinition(wire);
            testResult &= open.isSuccess() && open.getDiagnostics().Count == 1
                    && mathJsonWarning(open, 0, "UNRESOLVED_FUNCTION", "/2/1/1");
            testResult &= mathJsonError(MathJSON.exportDefinitionWithDiagnostics(new Function("missing(t)=g(t)")), "UNRESOLVED_FUNCTION");
            Function wrongArity = new Function("wrong(t)=g(t,t)");
            wrongArity.addDefinitions(g);
            testResult &= mathJsonError(MathJSON.exportDefinitionWithDiagnostics(wrongArity), "INVALID_ARITY");
            testResult &= mathJsonError(MathJSON.exportDefinitionWithDiagnostics(g), "UNSUPPORTED_NODE");
            testResult &= mathJsonError(MathJSON.exportProgramWithDiagnostics(new Expression("f(2)", f)), "UNSUPPORTED_NODE");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0509() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON normalizes formula zeros and preserves declaration signs";
            TestCommonTools.consolePrintTestApiStart(509, testDescr);
            String[] examples = {"-0", "-0.0", "{\"num\":\"-0e-400\"}", "[\"Multiply\",2,-0]", "[\"Rational\",-0,2]"};
            bool testResult = true;
            foreach (String example in examples) {
                MathJSON.Result<Expression> imported = MathJSON.importExpression(example);
                testResult &= imported.isSuccess() && imported.getDiagnostics().Count == 0
                        && BitConverter.DoubleToInt64Bits(imported.getValue().calculate()) == 0;
            }
            Expression original = new Expression("2*(-0.0)");
            MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(original);
            MathJSON.Result<Expression> restored = MathJSON.importExpression(exported.getValue());
            testResult &= exported.isSuccess() && "[\"Multiply\",2,0]".Equals(exported.getValue())
                    && restored.isSuccess() && original.calculate() == restored.getValue().calculate();
            Expression signedPower = new Expression("(-0.0)^(-1)");
            String normalizedPower = MathJSON.exportExpression(signedPower);
            MathJSON.Result<Expression> restoredPower = MathJSON.importExpression(normalizedPower);
            testResult &= Double.IsInfinity(signedPower.calculate())
                    && "[\"Power\",0,-1]".Equals(normalizedPower)
                    && restoredPower.isSuccess() && restoredPower.getValue().calculate() == Double.PositiveInfinity;
            testResult &= mathJsonError(MathJSON.importExpression("[\"Rational\",1,-0]"), "UNSUPPORTED_NUMBER");
            Argument signed = new Argument("z", -0.0);
            String declaration = "[\"Declare\",\"z\",[\"Dictionary\",[\"KeyValuePair\",\"value\",{\"num\":\"-0\"}]]]";
            testResult &= declaration.Equals(MathJSON.exportDefinition(signed));
            MathJSON.Result<PrimitiveElement> importedDeclaration = MathJSON.importDefinition(declaration);
            testResult &= importedDeclaration.isSuccess()
                    && BitConverter.DoubleToInt64Bits(((Argument) importedDeclaration.getValue()).getArgumentValue()) == Int64.MinValue;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0510() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON qualified user names stay distinct from numeric atoms";
            TestCommonTools.consolePrintTestApiStart(510, testDescr);
            Argument symbol = new Argument("NaN", 7);
            MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(new Expression("NaN+1", symbol));
            bool testResult = exported.isSuccess()
                    && "[\"Add\",[\"MxParserSymbol\",{\"sym\":\"NaN\"}],1]".Equals(exported.getValue())
                    && mathJsonWarning(exported, 1, "MXPARSER_EXTENSION", "");
            String[] references = {exported.getValue(), "[\"Add\",[\"MxParserSymbol\",\"NaN\"],1]"};
            foreach (String reference in references) {
                MathJSON.Result<Expression> imported = MathJSON.importExpression(reference, symbol);
                testResult &= imported.isSuccess() && imported.getValue().getArgument("NaN") == symbol
                        && imported.getValue().calculate() == 8;
            }
            MathJSON.Result<String> program = MathJSON.exportProgramWithDiagnostics(new Expression("NaN+1", symbol));
            MathJSON.Result<Expression> restoredProgram = MathJSON.importExpression(program.getValue());
            testResult &= program.isSuccess() && program.getValue().Contains("[\"Declare\",{\"sym\":\"NaN\"},")
                    && restoredProgram.isSuccess() && restoredProgram.getValue().calculate() == 8;
            Function function = new Function("Infinity(t)=t+1");
            String call = "[\"MxParserCall\",{\"sym\":\"Infinity\"},2]";
            MathJSON.Result<String> qualified = MathJSON.exportExpressionWithDiagnostics(new Expression("Infinity(2)", function));
            testResult &= qualified.isSuccess() && call.Equals(qualified.getValue())
                    && mathJsonWarning(qualified, 1, "MXPARSER_EXTENSION", "");
            foreach (String reference in new String[]{call, "[\"MxParserCall\",\"Infinity\",2]"}) {
                MathJSON.Result<Expression> imported = MathJSON.importExpression(reference, function);
                testResult &= imported.isSuccess() && imported.getValue().getFunction("Infinity") == function
                        && imported.getValue().calculate() == 3;
            }
            Function wrapper = new Function("MxParserSymbol(t)=t+1");
            testResult &= "[\"MxParserCall\",\"MxParserSymbol\",2]".Equals(
                    MathJSON.exportExpression(new Expression("MxParserSymbol(2)", wrapper)));
            testResult &= mathJsonError(MathJSON.importExpression("[\"MxParserSymbol\",{\"num\":\"NaN\"}]", symbol), "INVALID_SHAPE")
                    && mathJsonError(MathJSON.importExpression("{\"num\":\"NaN\"}"), "UNSUPPORTED_NUMBER");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0511() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON keeps function parameters local";
            TestCommonTools.consolePrintTestApiStart(511, testDescr);
            Argument x = new Argument("x", 99);
            Function f = new Function("f(x)=x+1");
            String declaration = "[\"DefineFunction\",\"f\",[\"Function\",[\"Add\",\"x\",1],\"x\"]]";
            String scalar = "[\"Declare\",\"x\",[\"Dictionary\",[\"KeyValuePair\",\"value\",99]]]";
            String body = "[\"Add\",\"x\",[\"f\",2]]";
            Expression original = new Expression("x+f(2)", x, f);
            String exported = MathJSON.exportProgram(original);
            bool testResult = original.calculate() == 102 && x.getArgumentValue() == 99
                    && ("[\"Block\"," + scalar + "," + declaration + "," + body + "]").Equals(exported);
            String[] blocks = {exported, "[\"Block\"," + declaration + "," + scalar + "," + body + "]"};
            foreach (String block in blocks) {
                MathJSON.Result<Expression> imported = MathJSON.importExpression(block);
                testResult &= imported.isSuccess() && imported.getValue().calculate() == 102
                        && imported.getValue().getArgument("x").getArgumentValue() == 99;
            }
            MathJSON.Result<PrimitiveElement> importedDeclaration = MathJSON.importDefinition(declaration, x);
            testResult &= importedDeclaration.isSuccess() && ((Function) importedDeclaration.getValue()).calculate(2) == 3
                    && x.getArgumentValue() == 99;
            testResult &= mathJsonError(MathJSON.importDefinition("[\"DefineFunction\",\"f\",[\"Function\",\"x\",\"x\",\"x\"]]"), "NAME_COLLISION");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0512() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON preserves comparisons in scalar and predicate positions";
            TestCommonTools.consolePrintTestApiStart(512, testDescr);
            String[] sources = {"1<2", "1+(1<2)", "3<2<1", "if(1<2,3,4)", "5>3=3", "if(3<2<1,5,6)"};
            String[] wires = {"[\"Boole\",[\"Less\",1,2]]", "[\"Add\",1,[\"Boole\",[\"Less\",1,2]]]",
                    "[\"Boole\",[\"Less\",[\"Boole\",[\"Less\",3,2]],1]]", "[\"If\",[\"Less\",1,2],3,4]",
                    "[\"Boole\",[\"Greater\",5,[\"Boole\",[\"Equal\",3,3]]]]", "[\"If\",[\"Less\",[\"Boole\",[\"Less\",3,2]],1],5,6]"};
            double[] expected = {1, 2, 1, 3, 1, 5};
            bool testResult = true;
            for (int i = 0; i < sources.Length; i++) {
                Expression original = new Expression(sources[i]);
                String exported = MathJSON.exportExpression(original);
                MathJSON.Result<Expression> imported = MathJSON.importExpression(exported);
                testResult &= original.calculate() == expected[i] && wires[i].Equals(exported)
                        && imported.isSuccess() && imported.getValue().calculate() == expected[i];
            }
            MathJSON.Result<Expression> bare = MathJSON.importExpression("[\"Less\",2,1]");
            String[] literals = {"True", "False"};
            for (int i = 0; i < literals.Length; i++) {
                String bareLiteral = "\"" + literals[i] + "\"";
                String scalarWire = "[\"Boole\"," + bareLiteral + "]";
                MathJSON.Result<Expression> scalar = MathJSON.importExpression(scalarWire);
                MathJSON.Result<Expression> literal = MathJSON.importExpression(bareLiteral);
                testResult &= scalar.isSuccess() && scalar.getValue().calculate() == 1 - i
                        && scalarWire.Equals(MathJSON.exportExpression(scalar.getValue()))
                        && literal.isSuccess() && literal.getValue().calculate() == 1 - i;
            }
            MathJSON.Result<Expression> embedded = MathJSON.importExpression("[\"Add\",1,[\"Less\",1,2]]");
            testResult &= bare.isSuccess() && bare.getValue().calculate() == 0
                    && embedded.isSuccess() && embedded.getValue().calculate() == 2
                    && mathJsonError(MathJSON.importExpression("[\"Less\",1,2,3]"), "INVALID_ARITY")
                    && mathJsonError(MathJSON.importExpression("[\"Boole\"]"), "INVALID_ARITY")
                    && mathJsonError(MathJSON.importExpression("[\"Boole\",\"True\",\"False\"]"), "INVALID_ARITY")
                    && mathJsonError(MathJSON.importExpression("[\"Boole\",2]"), "UNSUPPORTED_DOMAIN");
            Function host = new Function("Boole(t)=t+1");
            String qualified = MathJSON.exportExpression(new Expression("Boole(2)", host));
            MathJSON.Result<Expression> restoredHost = MathJSON.importExpression(qualified, host);
            MathJSON.Result<Expression> standard = MathJSON.importExpression("[\"Boole\",\"True\"]", host);
            testResult &= "[\"MxParserCall\",\"Boole\",2]".Equals(qualified)
                    && restoredHost.isSuccess() && restoredHost.getValue().calculate() == 3
                    && standard.isSuccess() && standard.getValue().calculate() == 1;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0513() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON exports a parenthesized unit step";
            TestCommonTools.consolePrintTestApiStart(513, testDescr);
            String[] sources = {"sum(i,1,3,i,(1))", "prod(i,1,3,i,((1)))"};
            String[] wires = {"[\"Sum\",\"i\",[\"Limits\",\"i\",1,3]]", "[\"Product\",\"i\",[\"Limits\",\"i\",1,3]]"};
            bool testResult = true;
            for (int i = 0; i < sources.Length; i++) {
                Expression original = new Expression(sources[i]);
                String exported = MathJSON.exportExpression(original);
                MathJSON.Result<Expression> imported = MathJSON.importExpression(exported);
                testResult &= original.calculate() == 6 && wires[i].Equals(exported)
                        && imported.isSuccess() && imported.getValue().calculate() == 6;
            }
            testResult &= mathJsonError(MathJSON.exportExpressionWithDiagnostics(new Expression("sum(i,1,3,i,(2-1))")), "UNSUPPORTED_DOMAIN");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0514() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON checks iterator names against installed definitions";
            TestCommonTools.consolePrintTestApiStart(514, testDescr);
            Argument i = new Argument("i", 7);
            String sum = "[\"Sum\",\"i\",[\"Limits\",\"i\",1,3]]";
            String tupleSum = "[\"Sum\",\"i\",[\"Tuple\",\"i\",1,3]]";
            String tupleProduct = "[\"Product\",\"i\",[\"Tuple\",\"i\",1,3]]";
            bool testResult = true;
            foreach (String wire in new String[] {sum, tupleSum, tupleProduct}) {
                MathJSON.Result<Expression> result = MathJSON.importExpression(wire, i);
                testResult &= result.isSuccess() && result.getValue().calculate() == 6
                        && result.getValue().getArgument("i") == null && i.getArgumentValue() == 7;
            }
            MathJSON.Result<Expression> collision = MathJSON.importExpression("[\"Add\",\"i\"," + tupleSum + "]", i);
            testResult &= mathJsonError(collision, "NAME_COLLISION") && "/2/2/1".Equals(collision.getError().getPath());
            testResult &= mathJsonError(MathJSON.importExpression("[\"Block\",[\"Declare\",\"i\",{\"dict\":{\"value\":7}}]," + sum + "]"), "NAME_COLLISION");
            String function = "[\"DefineFunction\",\"localSum\",[\"Function\",[\"Multiply\",\"n\"," + tupleSum + "],\"n\"]]";
            MathJSON.Result<PrimitiveElement> importedFunction = MathJSON.importDefinition(function, i);
            testResult &= importedFunction.isSuccess() && ((Function) importedFunction.getValue()).calculate(2) == 12;
            testResult &= mathJsonError(MathJSON.importDefinition("[\"DefineFunction\",\"i\",[\"Function\"," + sum + ",\"n\"]]"), "NAME_COLLISION")
                    && mathJsonError(MathJSON.importExpression("[\"Sum\",\"i\",[\"Tuple\",\"i\",1]]"), "INVALID_ARITY");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0515() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON reads explicit Boolean declaration attributes";
            TestCommonTools.consolePrintTestApiStart(515, testDescr);
            String prefix = "[\"Declare\",\"x\",";
            String[] arguments = {"{\"dict\":{\"value\":7,\"constant\":false}}", "{\"dict\":{\"value\":7,\"constant\":\"False\"}}",
                    "[\"Dictionary\",[\"Tuple\",\"constant\",\"False\"],[\"Tuple\",\"value\",7]]"};
            bool testResult = true;
            foreach (String attributes in arguments) {
                MathJSON.Result<PrimitiveElement> result = MathJSON.importDefinition(prefix + attributes + "]");
                testResult &= result.isSuccess() && result.getValue() is Argument
                        && ((Argument) result.getValue()).getArgumentValue() == 7 && result.getDiagnostics().Count == 0;
            }
            MathJSON.Result<PrimitiveElement> constant = MathJSON.importDefinition(prefix + "{\"dict\":{\"value\":7,\"constant\":true}}]");
            testResult &= constant.isSuccess() && constant.getValue() is Constant
                    && ((Constant) constant.getValue()).getConstantValue() == 7;
            testResult &= mathJsonError(MathJSON.importDefinition(prefix + "{\"dict\":{\"value\":7,\"constant\":0}}]"), "INVALID_SHAPE")
                    && mathJsonError(MathJSON.importDefinition(prefix + "[\"Dictionary\",[\"Tuple\",\"value\",7],[\"Tuple\",\"constant\",\"False\"],[\"Tuple\",\"constant\",\"True\"]]]"), "INVALID_SHAPE")
                    && mathJsonError(MathJSON.importExpression("[\"If\",true,3,4]"), "INVALID_SHAPE");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0516() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON exports numeric literal conditions with native rounding";
            TestCommonTools.consolePrintTestApiStart(516, testDescr);
            String[] sources = {"if(2,3,4)", "if(0,3,4)", "if(-(2),3,4)", "if(1e-15,3,4)"};
            String[] wires = {"[\"If\",\"True\",3,4]", "[\"If\",\"False\",3,4]", "[\"If\",\"True\",3,4]", "[\"If\",\"False\",3,4]"};
            double[] expected = {3, 4, 3, 4};
            bool testResult = true;
            for (int j = 0; j < sources.Length; j++) {
                Expression source = new Expression(sources[j]);
                String exported = MathJSON.exportExpression(source);
                MathJSON.Result<Expression> restored = MathJSON.importExpression(exported);
                testResult &= source.calculate() == expected[j] && wires[j].Equals(exported)
                        && restored.isSuccess() && restored.getValue().calculate() == expected[j];
            }
            mXparser.disableAlmostIntRounding();
            mXparser.disableCanonicalRounding();
            Expression small = new Expression("if(1e-15,3,4)");
            testResult &= small.calculate() == 3 && wires[0].Equals(MathJSON.exportExpression(small));
            mXparser.enableAlmostIntRounding();
            mXparser.enableCanonicalRounding();
            Function negate = new Function("Negate(t)=t+1");
            testResult &= mathJsonError(MathJSON.importExpression("[\"If\",2,3,4]"), "UNSUPPORTED_DOMAIN")
                    && mathJsonError(MathJSON.exportExpressionWithDiagnostics(new Expression("if(Negate(2),3,4)", negate)), "UNSUPPORTED_DOMAIN");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        private sealed class MathJsonUnusedArgument : Argument {
            internal MathJsonUnusedArgument() : base("x", 7) {}
        }

        [TestMethod]
        public void testApi0517() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON checks definition types only when used";
            TestCommonTools.consolePrintTestApiStart(517, testDescr);
            Argument custom = new MathJsonUnusedArgument();
            Expression source = new Expression("1+2", custom);
            MathJSON.Result<Expression> imported = MathJSON.importExpression("[\"Add\",1,2]", custom);
            bool testResult = source.calculate() == 3 && "[\"Add\",1,2]".Equals(MathJSON.exportExpression(source))
                    && imported.isSuccess() && imported.getValue().calculate() == 3
                    && imported.getValue().getArgument("x") == null && imported.getDiagnostics().Count == 0;
            testResult &= mathJsonError(MathJSON.exportDefinitionWithDiagnostics(custom), "UNSUPPORTED_PROGRAM");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0518() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON imports standalone functions with unresolved references";
            TestCommonTools.consolePrintTestApiStart(518, testDescr);
            Function source = new Function("f", "x+y+g(x)", "x");
            Argument y = new Argument("y", 4);
            Function g = new Function("g(t)=2*t");
            source.addArguments(y);
            source.addFunctions(g);
            String wire = MathJSON.exportDefinition(source);
            MathJSON.Result<PrimitiveElement> imported = MathJSON.importDefinition(wire);
            bool testResult = source.calculate(3) == 13 && imported.isSuccess()
                    && imported.getDiagnostics().Count == 2
                    && mathJsonWarning(imported, 0, "UNRESOLVED_SYMBOL", "/2/1/2")
                    && mathJsonWarning(imported, 1, "UNRESOLVED_FUNCTION", "/2/1/3");
            if (imported.isSuccess()) {
                Function restored = (Function) imported.getValue();
                testResult &= !restored.checkSyntax();
                restored.addArguments(y);
                restored.addFunctions(g);
                testResult &= restored.checkSyntax() && restored.calculate(3) == 13;
            }
            MathJSON.Result<PrimitiveElement> complete = MathJSON.importDefinition(wire, y, g);
            testResult &= complete.isSuccess() && complete.getDiagnostics().Count == 0
                    && ((Function) complete.getValue()).calculate(3) == 13
                    && mathJsonError(MathJSON.importExpression("[\"Block\"," + wire + ",[\"f\",3]]"), "UNRESOLVED_SYMBOL");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0519() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON wide flat arithmetic preserves native infix order";
            TestCommonTools.consolePrintTestApiStart(519, testDescr);
            mXparser.disableCanonicalRounding();
            mXparser.disableAlmostIntRounding();
            mXparser.disableUlpRounding();
            StringBuilder add = new StringBuilder("[\"Add\",1e16,1,-1e16");
            StringBuilder multiply = new StringBuilder("[\"Multiply\",1e-200,1e-200,1e200");
            StringBuilder nativeAdd = new StringBuilder("1e16+1+(-1e16)");
            StringBuilder nativeMultiply = new StringBuilder("1e-200*1e-200*1e200");
            String tooDeep = "1";
            for (int i = 0; i < 300; i++) {
                add.Append(",1");
                multiply.Append(",1");
                nativeAdd.Append("+1");
                nativeMultiply.Append("*1");
                tooDeep = "[\"Abs\"," + tooDeep + "]";
            }
            String[] wires = {"[\"Abs\"," + add.Append("]") + "]", multiply.Append("]").ToString()};
            String[] sources = {"abs(" + nativeAdd + ")", nativeMultiply.ToString()};
            double[] expected = {300, 0};
            bool testResult = true;
            for (int j = 0; j < wires.Length; j++) {
                MathJSON.Result<Expression> imported = MathJSON.importExpression(wires[j]);
                testResult &= new Expression(sources[j]).calculate() == expected[j]
                        && imported.isSuccess() && imported.getValue().calculate() == expected[j];
                if (imported.isSuccess()) {
                    MathJSON.Result<Expression> restored = MathJSON.importExpression(MathJSON.exportExpression(imported.getValue()));
                    testResult &= restored.isSuccess() && restored.getValue().calculate() == expected[j];
                }
            }
            MathJSON.Result<Expression> grouped = MathJSON.importExpression("[\"Add\",1e16,[\"Add\",-1e16,1]]");
            testResult &= grouped.isSuccess() && grouped.getValue().calculate() == 0
                    && mathJsonError(MathJSON.importExpression(tooDeep), "RESOURCE_LIMIT");
            mXparser.enableCanonicalRounding();
            mXparser.enableAlmostIntRounding();
            mXparser.enableUlpRounding();
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }


        [TestMethod]
        public void testApi0520() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON reads active builtin names from mXparser";
            TestCommonTools.consolePrintTestApiStart(520, testDescr);
            String cosineWire = "[\"Cos\",0]";
            String shiftedDeclaration = "[\"Declare\",\"shifted\",{\"dict\":{\"value\":2}}]";
            bool testResult = true;
            mXparser.modifyBuiltinToken(Function1Arg.COS_STR, "shifted");
            mXparser.modifyBuiltinToken("shifted", "fresh");
            try {
                int activeNames = 0;
                foreach (String name in new String[]{"shifted", "fresh"}) {
                    Expression nativeCall = new Expression(name + "(0)");
                    String declaration = "[\"Declare\",\"" + name + "\",{\"dict\":{\"value\":2}}]";
                    if (nativeCall.checkSyntax()) {
                        activeNames++;
                        testResult &= nativeCall.calculate() == 1 && mathJsonError(MathJSON.importDefinition(declaration), "NAME_COLLISION");
                    } else {
                        Argument argument = new Argument(name, 2);
                        Expression source = new Expression(name + "+1", argument);
                        String wire = "[\"Add\",\"" + name + "\",1]";
                        MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(source);
                        MathJSON.Result<Expression> imported = MathJSON.importExpression(wire, argument);
                        MathJSON.Result<PrimitiveElement> definition = MathJSON.importDefinition(declaration);
                        testResult &= source.calculate() == 3 && exported.isSuccess() && wire.Equals(exported.getValue())
                                && imported.isSuccess() && imported.getValue().calculate() == 3
                                && definition.isSuccess() && ((Argument) definition.getValue()).getArgumentValue() == 2;
                    }
                }
                MathJSON.Result<Expression> cosine = MathJSON.importExpression(cosineWire);
                testResult &= activeNames == 1 && cosine.isSuccess() && cosine.getValue().calculate() == 1;
            } finally {
                mXparser.unmodifyBuiltinTokens(Function1Arg.COS_STR, "shifted");
            }
            mXparser.removeBuiltinTokens(Function1Arg.COS_STR);
            mXparser.modifyBuiltinToken(Function1Arg.COS_STR, "shifted");
            try {
                MathJSON.Result<Expression> cosine = MathJSON.importExpression(cosineWire);
                testResult &= new Expression("shifted(0)").calculate() == 1 && cosine.isSuccess() && cosine.getValue().calculate() == 1
                        && mathJsonError(MathJSON.importDefinition(shiftedDeclaration), "NAME_COLLISION");
            } finally {
                mXparser.unmodifyBuiltinTokens(Function1Arg.COS_STR);
                mXparser.unremoveBuiltinTokens(Function1Arg.COS_STR);
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0521() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON imports renamed builtin constants in brackets";
            TestCommonTools.consolePrintTestApiStart(521, testDescr);
            bool testResult;
            mXparser.modifyBuiltinToken(ConstantValue.TRUE_STR, "[testTrue]");
            mXparser.modifyBuiltinToken(ConstantValue.FALSE_STR, "[testFalse]");
            try {
                String[] sources = {"if([testTrue],3,4)", "if([testFalse],3,4)"};
                String[] wires = {"[\"If\",\"True\",3,4]", "[\"If\",\"False\",3,4]"};
                double[] expected = {3, 4};
                testResult = true;
                for (int i = 0; i < sources.Length; i++) {
                    Expression source = new Expression(sources[i]);
                    MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(source);
                    MathJSON.Result<Expression> imported = MathJSON.importExpression(exported.getValue());
                    testResult &= source.calculate() == expected[i] && exported.isSuccess() && wires[i].Equals(exported.getValue())
                            && imported.isSuccess() && imported.getValue().calculate() == expected[i];
                }
            } finally {
                mXparser.unmodifyBuiltinTokens(ConstantValue.TRUE_STR, ConstantValue.FALSE_STR);
            }
            mXparser.removeBuiltinTokens(ConstantValue.TRUE_STR);
            try {
                testResult &= mathJsonError(MathJSON.importExpression("[\"If\",\"True\",3,4]"), "BUILTIN_UNAVAILABLE");
            } finally {
                mXparser.unremoveBuiltinTokens(ConstantValue.TRUE_STR);
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }


        [TestMethod]
        public void testApi0522() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON budgets long decimal atoms by processed text length";
            TestCommonTools.consolePrintTestApiStart(522, testDescr);
            StringBuilder digits = new StringBuilder("1.");
            for (int i = 0; i < 1022; i++) digits.Append('0');
            String @decimal = digits.ToString();
            String atom = "{\"num\":\"" + @decimal + "\"}";
            StringBuilder wire = new StringBuilder("[\"Add\"");
            for (int i = 0; i < 800; i++) wire.Append(',').Append(atom);
            MathJSON.Result<Expression> imported = MathJSON.importExpression(wire.Append(']').ToString());
            MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(new Expression(@decimal));
            bool testResult = imported.isSuccess() && imported.getValue().calculate() == 800
                    && exported.isSuccess() && "1".Equals(exported.getValue())
                    && mathJsonError(MathJSON.importExpression("{\"num\":\"" + @decimal + "0\"}"), "RESOURCE_LIMIT");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        private sealed class MathJsonReferenceArgument : Argument {
            internal MathJsonReferenceArgument(String name, double value) : base(name, value) {}
            public override bool Equals(Object other) { return other is MathJsonReferenceArgument; }
            public override int GetHashCode() { return 1; }
        }

        private sealed class MathJsonReferenceConstant : Constant {
            internal MathJsonReferenceConstant() : base("constK", 3) {}
        }

        private sealed class MathJsonReferenceFunction : Function {
            internal MathJsonReferenceFunction() : base("funF(t)=t+1") {}
        }

        [TestMethod]
        public void testApi0523() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON formula references preserve supplied subclass instances";
            TestCommonTools.consolePrintTestApiStart(523, testDescr);
            Argument x = new MathJsonReferenceArgument("argX", 2);
            Constant k = new MathJsonReferenceConstant();
            Function f = new MathJsonReferenceFunction();
            Expression source = new Expression("argX+constK*funF(2)", x, k, f);
            String wire = "[\"Add\",\"argX\",[\"Multiply\",\"constK\",[\"funF\",2]]]";
            MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(source);
            MathJSON.Result<Expression> imported = MathJSON.importExpression(wire, x, k, f);
            bool testResult = source.calculate() == 11 && exported.isSuccess() && wire.Equals(exported.getValue())
                    && exported.getDiagnostics().Count == 3 && imported.isSuccess() && imported.getDiagnostics().Count == 3;
            for (int i = 0; i < 3 && testResult; i++)
                testResult &= "EXTERNAL_DEFINITION".Equals(exported.getDiagnostics()[i].getCode())
                        && "EXTERNAL_DEFINITION".Equals(imported.getDiagnostics()[i].getCode());
            if (imported.isSuccess()) {
                Expression restored = imported.getValue();
                testResult &= restored.getArgument("argX") == x && restored.getConstant("constK") == k
                        && restored.getFunction("funF") == f && restored.calculate() == 11;
                x.setArgumentValue(7);
                k.setConstantValue(4);
                testResult &= restored.calculate() == 19 && source.calculate() == 19;
            }
            Argument other = new MathJsonReferenceArgument("otherX", 5);
            String pairWire = "[\"Add\",\"argX\",\"otherX\"]";
            MathJSON.Result<String> pairExport = MathJSON.exportExpressionWithDiagnostics(new Expression("argX+otherX", x, other));
            MathJSON.Result<Expression> pairImport = MathJSON.importExpression(pairWire, x, other);
            testResult &= x.Equals(other) && pairExport.isSuccess() && pairWire.Equals(pairExport.getValue())
                    && pairExport.getDiagnostics().Count == 2 && pairImport.isSuccess()
                    && pairImport.getValue().getArgument("argX") == x && pairImport.getValue().getArgument("otherX") == other
                    && pairImport.getDiagnostics().Count == 2 && pairImport.getValue().calculate() == 12;
            MathJSON.Result<Expression> unresolved = MathJSON.importExpression(wire);
            testResult &= unresolved.isSuccess() && unresolved.getDiagnostics().Count == 3
                    && !unresolved.getValue().checkSyntax();
            testResult &= mathJsonError(MathJSON.importExpression("[\"funF\",1,2]", f), "INVALID_ARITY");
            testResult &= mathJsonError(MathJSON.exportDefinitionWithDiagnostics(x), "UNSUPPORTED_PROGRAM")
                    && mathJsonError(MathJSON.exportDefinitionWithDiagnostics(k), "UNSUPPORTED_PROGRAM")
                    && mathJsonError(MathJSON.exportDefinitionWithDiagnostics(f), "UNSUPPORTED_PROGRAM")
                    && mathJsonError(MathJSON.exportProgramWithDiagnostics(source), "UNSUPPORTED_PROGRAM")
                    && mathJsonError(MathJSON.importExpression("[\"Block\"," + wire + "]", x, k, f), "UNSUPPORTED_PROGRAM");
            String definition = "[\"DefineFunction\",\"funG\",[\"Function\",[\"Add\",\"t\",\"argX\"],\"t\"]]";
            Function declarationSource = new Function("funG(t)=t+argX");
            declarationSource.addDefinitions(x);
            testResult &= declarationSource.calculate(2) == 9
                    && mathJsonError(MathJSON.importDefinition(definition, x), "UNSUPPORTED_PROGRAM")
                    && mathJsonError(MathJSON.exportDefinitionWithDiagnostics(declarationSource), "UNSUPPORTED_PROGRAM");
            RecursiveArgument recursive = new RecursiveArgument("recR(n)=n");
            testResult &= mathJsonError(MathJSON.importExpression("\"recR\"", recursive), "UNSUPPORTED_PROGRAM");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0524() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON reports input and function arity errors at their validation stage";
            TestCommonTools.consolePrintTestApiStart(524, testDescr);
            Function f = new Function("curveF(t)=2*t");
            String wire = "[\"curveF\",2]";
            Expression source = new Expression("curveF(2)", f);
            MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(source);
            MathJSON.Result<Expression> imported = MathJSON.importExpression(wire, f);
            bool testResult = source.calculate() == 4 && exported.isSuccess() && wire.Equals(exported.getValue())
                    && mathJsonWarning(exported, 0, "EXTERNAL_DEFINITION", "")
                    && imported.isSuccess() && imported.getValue().getFunction("curveF") == f
                    && imported.getValue().calculate() == 4;
            testResult &= mathJsonError(MathJSON.exportExpressionWithDiagnostics(new Expression("curveF(2,3)", f)), "INVALID_ARITY")
                    && mathJsonError(MathJSON.importExpression("[\"curveF\",2,3]", f), "INVALID_ARITY")
                    && mathJsonError(MathJSON.exportDefinitionWithDiagnostics(new Function("outerF(t)=curveF(t,3)", f)), "INVALID_ARITY")
                    && mathJsonError(MathJSON.exportExpressionWithDiagnostics(new Expression("sin(2,3)")), "INVALID_ARITY");
            testResult &= mathJsonError(MathJSON.importExpression("[", f), "INVALID_JSON")
                    && mathJsonError(MathJSON.importDefinition("[", f), "INVALID_JSON")
                    && mathJsonError(MathJSON.importExpression("[\"Error\"]", f), "INPUT_ERROR")
                    && mathJsonError(MathJSON.importDefinition("[\"Error\"]", f), "INPUT_ERROR");
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0525() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON rejects an invalid root before processing definitions";
            TestCommonTools.consolePrintTestApiStart(525, testDescr);
            Argument x = new Argument("x", 2);
            String declaration = "[\"Declare\",\"x\",{\"dict\":{\"value\":3}}]";
            bool testResult = mathJsonError(MathJSON.importExpression(declaration, x), "INVALID_ROOT")
                    && mathJsonError(MathJSON.importDefinition("[\"Add\",\"x\",1]", x), "INVALID_ROOT")
                    && mathJsonError(MathJSON.importDefinition("[\"Block\",1]", x), "INVALID_ROOT")
                    && mathJsonError(MathJSON.importExpression("[\"Block\"]", x), "INVALID_ROOT")
                    && mathJsonError(MathJSON.importExpression("[\"Block\",[\"Block\",1]]", x), "INVALID_ROOT")
                    && mathJsonError(MathJSON.importExpression("[\"Block\"," + declaration + "," + declaration + "]", x), "INVALID_ROOT")
                    && x.getArgumentValue() == 2;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0526() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON exchanges names that start with an underscore";
            TestCommonTools.consolePrintTestApiStart(526, testDescr);
            Argument offset = new Argument("_offset", 2);
            bool testResult = true;
            foreach (String name in new String[]{"_scale", "_mxp0"}) {
                Function scale = new Function(name + "(_v)=2*_v");
                String wire = "[\"Add\",\"_offset\",[\"" + name + "\",3]]";
                Expression source = new Expression("_offset+" + name + "(3)", offset, scale);
                MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(source);
                MathJSON.Result<Expression> imported = MathJSON.importExpression(wire, offset, scale);
                MathJSON.Result<Expression> block = MathJSON.importExpression("[\"Block\"," + wire + "]", offset, scale);
                MathJSON.Result<Expression> program = MathJSON.importExpression(MathJSON.exportProgram(source));
                String declaration = "[\"DefineFunction\",\"outerF\",[\"Function\",[\"" + name + "\",\"t\"],\"t\"]]";
                MathJSON.Result<PrimitiveElement> definition = MathJSON.importDefinition(declaration, scale);
                testResult &= source.calculate() == 8 && exported.isSuccess() && wire.Equals(exported.getValue())
                        && imported.isSuccess() && imported.getValue().getArgument("_offset") == offset
                        && imported.getValue().getFunction(name) == scale && imported.getValue().calculate() == 8
                        && block.isSuccess() && block.getValue().calculate() == 8
                        && program.isSuccess() && program.getValue().calculate() == 8
                        && definition.isSuccess() && ((Function) definition.getValue()).calculate(3) == 6;
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0527() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON retains flat arithmetic and explicit grouping";
            TestCommonTools.consolePrintTestApiStart(527, testDescr);
            String[] wires = {"[\"Add\",1,2,3]", "[\"Multiply\",2,3,4]",
                    "[\"Add\",[\"Add\",1,2],3]", "[\"Multiply\",2,[\"Multiply\",3,4]]"};
            double[] expected = {6, 24, 6, 24};
            bool testResult = true;
            for (int i = 0; i < wires.Length; i++) {
                MathJSON.Result<Expression> imported = MathJSON.importExpression(wires[i]);
                testResult &= imported.isSuccess() && imported.getValue().calculate() == expected[i]
                        && wires[i].Equals(MathJSON.exportExpression(imported.getValue()));
            }
            Argument x = new Argument("x", 3);
            Function f = new Function("f", "x", x);
            Function g = new Function("g", "x", x);
            f.setParametersNumber(1);
            g.setParametersNumber(1);
            Expression source = new Expression("(x)+(f(4))+((x)+(g(9)))", x, f, g);
            String wire = "[\"Add\",\"x\",[\"f\",4],[\"Add\",\"x\",[\"g\",9]]]";
            MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(source);
            testResult &= exported.isSuccess() && wire.Equals(exported.getValue())
                    && source.calculate() == 19 && x.getArgumentValue() == 4;
            x.setArgumentValue(3);
            MathJSON.Result<Expression> restored = MathJSON.importExpression(exported.getValue(), x, f, g);
            testResult &= restored.isSuccess() && restored.getValue().calculate() == 19 && x.getArgumentValue() == 4;
            x.setArgumentValue(3);
            String grouped = "[\"Add\",[\"Add\",\"x\",[\"f\",4]],[\"Add\",\"x\",[\"g\",9]]]";
            MathJSON.Result<Expression> importedGroup = MathJSON.importExpression(grouped, x, f, g);
            testResult &= importedGroup.isSuccess() && importedGroup.getValue().calculate() == 19
                    && x.getArgumentValue() == 9 && grouped.Equals(MathJSON.exportExpression(importedGroup.getValue()));
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0528() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON emits simple operands without changing operator grouping";
            TestCommonTools.consolePrintTestApiStart(528, testDescr);
            String[] wires = {"[\"Multiply\",2,[\"Add\",1,[\"Sin\",[\"Divide\",\"Pi\",2]]]]",
                    "[\"Subtract\",8,[\"Subtract\",4,1]]", "[\"Power\",-2,2]",
                    "[\"Add\",2,[\"Multiply\",3,4]]", "[\"Divide\",[\"Negate\",\"Pi\"],\"Pi\"]",
                    "[\"Power\",2,[\"Factorial\",3]]"};
            String[] sources = {"2*(1+sin(pi/2))", "8-(4-1)", "(-2)^2", "2+(3*4)", "(-(pi))/pi", "2^((3)!)"};
            double[] values = {4, 5, 4, 14, -1, 64};
            bool testResult = true;
            for (int i = 0; i < wires.Length; i++) {
                MathJSON.Result<Expression> imported = MathJSON.importExpression(wires[i]);
                testResult &= imported.isSuccess() && sources[i].Equals(imported.getValue().getExpressionString())
                        && imported.getValue().calculate() == values[i];
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0529() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "MathJSON preserves evaluation order for functions sharing a parameter";
            TestCommonTools.consolePrintTestApiStart(529, testDescr);
            Argument x = new Argument("x", 3);
            Argument y = new Argument("y", 0);
            Function g = new Function("g", "x", x);
            Function h = new Function("h", "x+0*y", y, x);
            g.setParametersNumber(1);
            h.setParametersNumber(1);
            String wire = "[\"Add\",[\"Abs\",[\"h\",0]],[\"Max\",[\"Add\",[\"g\",9],0]]]";
            MathJSON.Result<Expression> imported = MathJSON.importExpression(wire, x, g, h);
            bool testResult = imported.isSuccess()
                    && "(abs(h(0)))+(max((g(9))+(0)))".Equals(imported.getValue().getExpressionString())
                    && imported.getValue().calculate() == 18 && x.getArgumentValue() == 9;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0530() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "RecursiveArgument bounds automatic memoization";
            TestCommonTools.consolePrintTestApiStart(530, testDescr);
            Argument offset = new Argument("offset", 1);
            RecursiveArgument r = new RecursiveArgument("r(n)=n+offset", offset);
            int limit = 65536;
            double firstSmall = r.getArgumentValue(8);
            double firstLarge = r.getArgumentValue(limit);
            offset.setArgumentValue(2);
            double cachedSmall = r.getArgumentValue(8);
            double recalculatedLarge = r.getArgumentValue(limit);
            r.addBaseCase(limit + 1, 42);
            double explicitLarge = r.getArgumentValue(limit + 1);
            double firstInExistingSlot = r.getArgumentValue(limit);
            offset.setArgumentValue(3);
            double cachedInExistingSlot = r.getArgumentValue(limit);
            r.resetAllCases();
            double afterReset = r.getArgumentValue(limit + 1);
            bool testResult = firstSmall == 9 && firstLarge == limit + 1
                    && cachedSmall == 9 && recalculatedLarge == limit + 2
                    && explicitLarge == 42 && firstInExistingSlot == limit + 2
                    && cachedInExistingSlot == limit + 2 && afterReset == limit + 4;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0531() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "Iterated operators check progress and bound sample collection";
            TestCommonTools.consolePrintTestApiStart(531, testDescr);
            Argument index = new Argument("i", 0);
            Expression value = new Expression("i", index);
            Expression one = new Expression("1");
            double tinyStep = 2.7755575615628914e-17;
            bool testResult = true;
            foreach (int direction in new int[]{1, -1}) {
                double from = direction > 0 ? 1 : 2;
                double to = direction > 0 ? 2 : 1;
                double delta = direction * tinyStep;
                testResult &= Double.IsNaN(NumberTheory.sigmaSummation(value, index, from, to, delta));
                testResult &= Double.IsNaN(NumberTheory.piProduct(value, index, from, to, delta));
                testResult &= Double.IsNaN(NumberTheory.min(value, index, from, to, delta));
                testResult &= Double.IsNaN(NumberTheory.max(value, index, from, to, delta));
                testResult &= Double.IsNaN(Statistics.avg(value, index, from, to, delta));
                testResult &= Double.IsNaN(Statistics.var(value, index, from, to, delta));
                testResult &= Double.IsNaN(Statistics.std(value, index, from, to, delta));
                testResult &= MathFunctions.getFunctionValues(value, index, from, to, delta) == null;
            }
            mXparser.disableCanonicalRounding();
            testResult &= Double.IsNaN(NumberTheory.sigmaSummation(value, index, 1, 2, tinyStep));
            testResult &= Double.IsNaN(NumberTheory.sigmaSummation(value, index, 2, 1, -tinyStep));
            testResult &= Double.IsNaN(NumberTheory.piProduct(value, index, 1, 2, tinyStep));
            testResult &= Double.IsNaN(NumberTheory.piProduct(value, index, 2, 1, -tinyStep));
            testResult &= NumberTheory.sigmaSummation(value, index, 1, 4, 2) == 4;
            testResult &= NumberTheory.piProduct(value, index, 4, 1, -2) == 8;
            testResult &= Statistics.avg(value, index, 1, 4, 2) == 2;
            testResult &= NumberTheory.sigmaSummation(value, index, 1, 4, Double.PositiveInfinity) == 1;
            testResult &= NumberTheory.max(value, index, 1, 4, Double.PositiveInfinity) == 4;
            testResult &= Double.IsNaN(NumberTheory.min(one, index, Double.NegativeInfinity, 4, 1));
            double[] ascending = MathFunctions.getFunctionValues(value, index, 1, 4, 2);
            testResult &= ascending != null && ascending.Length == 3
                    && ascending[0] == 1 && ascending[1] == 3 && ascending[2] == 4;
            double[] descending = MathFunctions.getFunctionValues(value, index, 4, 1, -2);
            testResult &= descending != null && descending.Length == 3
                    && descending[0] == 4 && descending[1] == 2 && descending[2] == 1;
            testResult &= MathFunctions.getFunctionValues(one, index, 1, 1_000_001, 1) == null;
            testResult &= one.calculate() == 1;
            using (CancelDomain domain = new CancelDomain()) {
                index.setArgumentValue(7);
                mXparser.cancelCalculation(domain.id);
                testResult &= Double.IsNaN(Statistics.stdWithCancel(one, index, 1, 3, 1, domain.id));
                testResult &= index.getArgumentValue() == 7;
                testResult &= Statistics.varWithCancel(one, index, 2, 2, 1, domain.id) == 0;
                testResult &= index.getArgumentValue() == 2;
                mXparser.resetCalculationCancellation(domain.id);
                CancelGateState state = new CancelGateState();
                Expression gated = new Expression("gate(i)", index, new Function("gate", new CancelGate(state)));
                double stopped = cancelDuring(() => Statistics.varWithCancel(gated, index, 1, 3, 1, domain.id), state, domain.id);
                testResult &= Double.IsNaN(stopped) && index.getArgumentValue() == 1;
            }
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0532() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "Global syntax settings revalidate cached expressions and preserve buffer-independent syntax";
            TestCommonTools.consolePrintTestApiStart(532, testDescr);
            bool testResult = mXparser.getMaxAllowedSyntaxNestingDepth() == 256
                    && mXparser.getMaxAllowedSyntaxDependencyDepth() == 256
                    && mXparser.getShortSyntaxBufferSize() == 256;
            String reason = StringModel.getStringResources().RECURSION_CALLS_COUNTER_EXCEEDED;
            Expression nested = new Expression("((1+1))");
            testResult &= nested.checkLexSyntax() && nested.calculate() == 2 && nested.calculate() == 2;
            foreach (int bufferSize in new int[]{1, 2, 3, 4, 255, 256, 257, 4096}) {
                mXparser.setShortSyntaxBufferSize(bufferSize);
                testResult &= mXparser.getShortSyntaxBufferSize() == bufferSize && nested.checkLexSyntax();
                testResult &= new Expression("1").checkLexSyntax() && new Expression("1+1").checkLexSyntax();
            }
            String term = "sin([m])+(1(+)0)+12+";
            foreach (int bufferSize in new int[]{512, 4096}) {
                foreach (int length in new int[]{bufferSize - 1, bufferSize}) {
                    StringBuilder builder = new StringBuilder(length);
                    while (builder.Length + term.Length < length) builder.Append(term);
                    while (builder.Length < length) builder.Append('1');
                    String valid = builder.ToString();
                    String invalid = valid.Substring(0, length - 1) + ")";
                    foreach (String text in new String[]{valid, invalid}) {
                        bool expected = text.Equals(valid);
                        mXparser.setShortSyntaxBufferSize(1);
                        Expression longPath = new Expression(text);
                        bool lex = longPath.checkLexSyntax();
                        String lexMessage = longPath.getErrorMessage();
                        bool syntax = longPath.checkSyntax();
                        String syntaxMessage = longPath.getErrorMessage();

                        mXparser.setShortSyntaxBufferSize(bufferSize);
                        Expression configuredPath = new Expression(text);
                        testResult &= configuredPath.checkLexSyntax() == lex
                                && configuredPath.getErrorMessage().Equals(lexMessage);
                        testResult &= configuredPath.checkSyntax() == syntax
                                && configuredPath.getErrorMessage().Equals(syntaxMessage);
                        testResult &= lex == expected && syntax == expected;
                    }
                }
            }
            mXparser.setShortSyntaxBufferSize(512);
            testResult &= mXparser.getShortSyntaxBufferSize() == 512 && nested.checkLexSyntax();
            mXparser.setShortSyntaxBufferSize(4097);
            testResult &= mXparser.getShortSyntaxBufferSize() == 512;

            mXparser.setMaxAllowedSyntaxNestingDepth(1);
            mXparser.setMaxAllowedSyntaxNestingDepth(257);
            testResult &= mXparser.getMaxAllowedSyntaxNestingDepth() == 1 && new Expression("(1+1)").checkLexSyntax();
            testResult &= !nested.checkLexSyntax() && nested.getErrorMessage().Contains(reason);
            testResult &= !nested.checkSyntax() && nested.getErrorMessage().Contains(reason) && Double.IsNaN(nested.calculate());
            mXparser.setDefaultMaxAllowedSyntaxNestingDepth();
            mXparser.setDefaultShortSyntaxBufferSize();
            testResult &= nested.checkSyntax() && nested.calculate() == 2 && mXparser.getShortSyntaxBufferSize() == 256;

#if !NET7_0_OR_GREATER
            SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
            Expression restored = SerializationUtils.deserializeFromBytes<Expression>(SerializationUtils.serializeToBytes(nested));
            SerializationUtils.disableBinarySerialization();
#else
            // Binary serialization is not available through mXparser on this runtime.
            Expression restored = nested;
            var onDeserialized = typeof(Expression).GetMethod("onDeserialized",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            testResult &= onDeserialized != null && Attribute.IsDefined(onDeserialized, typeof(System.Runtime.Serialization.OnDeserializedAttribute));
            if (onDeserialized != null)
                onDeserialized.Invoke(restored, new object[]{default(System.Runtime.Serialization.StreamingContext)});
#endif
            testResult &= restored != null && restored.checkSyntax()
                    && !restored.getErrorMessage().Contains(StringModel.getStringResources().ALREADY_CHECKED_NO_ERRORS);

            Argument leaf = new Argument("cfg0", "1");
            Argument middle = new Argument("cfg1", "cfg0", leaf);
            Expression dependent = new Expression("cfg1", middle);
            testResult &= dependent.checkSyntax();
            mXparser.setMaxAllowedSyntaxDependencyDepth(1);
            mXparser.setMaxAllowedSyntaxDependencyDepth(0);
            testResult &= mXparser.getMaxAllowedSyntaxDependencyDepth() == 1;
            testResult &= !dependent.checkSyntax() && dependent.getErrorMessage().Contains(reason);
            mXparser.setDefaultMaxAllowedSyntaxDependencyDepth();
            testResult &= dependent.checkSyntax() && dependent.calculate() == 1;

            mXparser.setMaxAllowedSyntaxNestingDepth(1);
            mXparser.setMaxAllowedSyntaxDependencyDepth(1);
            mXparser.setShortSyntaxBufferSize(512);
            mXparser.setDefaultOptions();
            testResult &= mXparser.getMaxAllowedSyntaxNestingDepth() == 256
                    && mXparser.getMaxAllowedSyntaxDependencyDepth() == 256
                    && mXparser.getShortSyntaxBufferSize() == 256;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0533() {
            TestCommonTools.testApiSettingsInit();
            bool testResult;
            String testDescr = "Numerical derivative order limit and convergent integration";
            TestCommonTools.consolePrintTestApiStart(533, testDescr);

            Argument x = new Argument("x", 2);
            Argument order = new Argument("order", 10.4);
            Expression expression = new Expression("dern(1, order, x)", order, x);
            Expression constant = new Expression("1", x);
            StringResources saved = StringModel.getStringResources();
            StringModel.setStringResources(StringResources.languagePolish());
            testResult = expression.calculate() == 0;
            String previousDiagnostic = expression.getErrorMessage();
            order.setArgumentValue(10.6);
            testResult &= Double.IsNaN(expression.calculate()) && expression.getSyntaxStatus() && x.getArgumentValue() == 2;
            testResult &= expression.getErrorMessage().StartsWith(previousDiagnostic, StringComparison.Ordinal)
                    && expression.getErrorMessage().Contains("Rząd pochodnej przekracza dopuszczalne maksimum.");
            order.setArgumentValue(2.4);
            testResult &= expression.calculate() == 0;
            testResult &= Calculus.derivativeNth(constant, 2, x, 0, Calculus.RIGHT_DERIVATIVE, 1e-8, 2) == 0;
            testResult &= Calculus.derivativeNth(constant, 3, x, 0, Calculus.RIGHT_DERIVATIVE, 1e-8, 2) == 0;
            testResult &= Calculus.integralTrapezoid(constant, x, 0, 1, 1e-8, 31) == 1;
            StringModel.setStringResources(saved);

            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0534() {
            TestCommonTools.testApiSettingsInit();
            bool testResult;
            String testDescr = "Built-in token configuration stays coherent across parsing and cache updates";
            TestCommonTools.consolePrintTestApiStart(534, testDescr);

            mXparser.unremoveAllBuiltinTokens();
            Expression expression = new Expression("cos(0)+1");
            testResult = rechecksBuiltinTokenConfiguration(expression) && expression.calculate() == 2;
            mXparser.removeBuiltinTokens("cos");
            String[] removed = mXparser.getBuiltinTokensToRemove();
            testResult &= removed.Length == 1 && removed[0].Equals("cos");
            if (removed.Length == 1) removed[0] = "sin";
            testResult &= !expression.checkSyntax();
            mXparser.unremoveBuiltinTokens("cos");
            testResult &= rechecksBuiltinTokenConfiguration(expression);

            mXparser.setToOverrideBuiltinTokens();
            testResult &= mXparser.checkIfsetToOverrideBuiltinTokens() && rechecksBuiltinTokenConfiguration(expression);
            mXparser.setNotToOverrideBuiltinTokens();
            testResult &= !mXparser.checkIfsetToOverrideBuiltinTokens() && rechecksBuiltinTokenConfiguration(expression);
            mXparser.setMaxAllowedSyntaxNestingDepth(8);
            testResult &= rechecksBuiltinTokenConfiguration(expression);
            mXparser.setDefaultMaxAllowedSyntaxNestingDepth();
            testResult &= rechecksBuiltinTokenConfiguration(expression);

            mXparser.modifyBuiltinToken("cos", "snapshotcos", "snapshot description");
            String[,] modified = mXparser.getBuiltinTokensToModify();
            testResult &= modified.GetLength(0) == 1 && modified[0, 0].Equals("cos")
                    && modified[0, 1].Equals("snapshotcos") && modified[0, 2].Equals("snapshot description");
            if (modified.GetLength(0) == 1) modified[0, 1] = "unused";
            Expression renamed = new Expression("snapshotcos(0)+1");
            testResult &= rechecksBuiltinTokenConfiguration(renamed) && renamed.calculate() == 2;
            mXparser.setDefaultOptions();
            testResult &= !renamed.checkSyntax() && rechecksBuiltinTokenConfiguration(expression);

            mXparser.modifyBuiltinToken("cos", "snapshotcos");
            Function gate = new Function("snapshotgate", new TokenSnapshotChange());
            Expression nested = new Expression("sum(i,snapshotgate(1),1,snapshotcos(0))", gate);
            testResult &= nested.calculate() == 1;
            testResult &= !nested.checkSyntax();
            mXparser.unmodifyAllBuiltinTokens();

            using (ManualResetEvent start = new ManualResetEvent(false)) {
                bool writerFailed = false;
                Thread writer = new Thread(() => {
                    try {
                        start.WaitOne();
                        for (int i = 0; i < 64; i++) {
                            mXparser.removeBuiltinTokens("sin", "cos");
                            mXparser.unremoveBuiltinTokens("sin", "cos");
                        }
                    } catch (Exception) {
                        writerFailed = true;
                    }
                });
                writer.IsBackground = true;
                writer.Start();
                start.Set();
                for (int i = 0; i < 64; i++) {
                    String[] current = mXparser.getBuiltinTokensToRemove();
                    testResult &= current.Length == 0 || current.Length == 2 && current[0].Equals("sin") && current[1].Equals("cos");
                    testResult &= new Expression("2+abs(1)").calculate() == 3;
                }
                testResult &= writer.Join(10000) && !writerFailed;
            }
            testResult &= mXparser.getBuiltinTokensToRemove().Length == 0 && rechecksBuiltinTokenConfiguration(expression);

            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0535() {
            TestCommonTools.testApiSettingsInit();
            bool testResult;
            String testDescr = "Local recursion limit permits the last level and releases the object";
            TestCommonTools.consolePrintTestApiStart(535, testDescr);

            Function f = new Function("f(n) = if(n > 0, f(n-1) + 1, 0)");
            Function g = new Function("g(n) = if(n > 0, g(n-1) + 1, 0)");
            mXparser.setMaxAllowedRecursionDepth(3);
            Expression atLimit = new Expression("f(1) + g(0)", f, g);
            testResult = atLimit.calculate() == 1 && atLimit.calculate() == 1;

            Argument n = new Argument("n", 2);
            Expression fallback = new Expression("f(n) ?? 7", f, n);
            testResult &= fallback.calculate() == 7
                    && fallback.getErrorMessage().Contains(StringModel.getStringResources().RECURSION_CALLS_COUNTER_EXCEEDED);
            n.setArgumentValue(1);
            testResult &= fallback.calculate() == 1 && fallback.calculate() == 1
                    && !fallback.getErrorMessage().Contains(StringModel.getStringResources().RECURSION_CALLS_COUNTER_EXCEEDED);
            mXparser.setDefaultMaxAllowedRecursionDepth();

            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0536() {
            TestCommonTools.testApiSettingsInit();
            bool testResult;
            String testDescr = "Evaluation depth applies to the whole operation and every numerical sample";
            TestCommonTools.consolePrintTestApiStart(536, testDescr);

            int defaultDepth = mXparser.getMaxAllowedEvaluationDepth();
            String reason = StringModel.getStringResources().EVALUATION_DEPTH_LIMIT_EXCEEDED;
            Expression sums = new Expression("sum(i,1,2,sum(j,1,2,i+j)) ?? 7");
            mXparser.setMaxAllowedEvaluationDepth(3);
            mXparser.setMaxAllowedEvaluationDepth(0);
            testResult = mXparser.getMaxAllowedEvaluationDepth() == 3 && sums.calculate() == 12;
            mXparser.setMaxAllowedEvaluationDepth(2);
            testResult &= Double.IsNaN(sums.calculate()) && sums.getErrorMessage().Contains(reason);
            mXparser.setMaxAllowedEvaluationDepth(3);
            testResult &= sums.calculate() == 12 && !sums.getErrorMessage().Contains(reason);

            Argument x = new Argument("x", 0);
            EvaluationDepthProbe probe = new EvaluationDepthProbe();
            Function sample = new Function("depthprobe", probe);
            Expression integrand = new Expression("depthprobe(x)", sample, x);
            mXparser.setMaxAllowedEvaluationDepth(2);
            testResult &= Calculus.integralTrapezoid(integrand, x, 0, 1, 1e-8, 1) == 4;
            int samples = probe.samples;
            testResult &= samples > 1 && mXparser.getMaxAllowedEvaluationDepth() == 1;
            testResult &= Double.IsNaN(Calculus.integralTrapezoid(integrand, x, 0, 1, 1e-8, 1))
                    && probe.samples == samples + 1 && probe.receivedNaN && integrand.getErrorMessage().Contains(reason);
            mXparser.setMaxAllowedEvaluationDepth(2);
            testResult &= Calculus.integralTrapezoid(integrand, x, 0, 1, 1e-8, 1) == 4
                    && !integrand.getErrorMessage().Contains(reason);
            samples = probe.samples;
            mXparser.setMaxAllowedEvaluationDepth(1);
            testResult &= Double.IsNaN(NumberTheory.sigmaSummation(integrand, x, 1, 2, 1))
                    && probe.samples == samples + 1 && integrand.getErrorMessage().Contains(reason);
            samples = probe.samples;
            x.setArgumentValue(9);
            testResult &= Double.IsNaN(Calculus.forwardDifference(integrand, 1, x, 0))
                    && probe.samples == samples + 1 && x.getArgumentValue() == 9;

            mXparser.setDefaultMaxAllowedEvaluationDepth();
            testResult &= mXparser.getMaxAllowedEvaluationDepth() == defaultDepth;
            mXparser.setMaxAllowedEvaluationDepth(1);
            mXparser.setDefaultOptions();
            testResult &= mXparser.getMaxAllowedEvaluationDepth() == defaultDepth;

            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0537() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "Global resource limits can be changed, disabled and restored";
            TestCommonTools.consolePrintTestApiStart(537, testDescr);
            bool testResult = mXparser.getMaxAllowedFunctionValuesSamples() == 1000000
                    && mXparser.getMaxAllowedAutomaticBaseValues() == 65536
                    && mXparser.getMaxAllowedErrorMessageLength() == 10000;

            Argument index = new Argument("i", 0);
            Expression value = new Expression("i", index);
            mXparser.setMaxAllowedFunctionValuesSamples(2);
            mXparser.setMaxAllowedFunctionValuesSamples(-1);
            testResult &= mXparser.getMaxAllowedFunctionValuesSamples() == 2;
            double[] samples = MathFunctions.getFunctionValues(value, index, 1, 2, 1);
            testResult &= samples != null && samples.Length == 2 && samples[0] == 1 && samples[1] == 2;
            testResult &= MathFunctions.getFunctionValues(value, index, 1, 3, 1) == null;
            mXparser.setMaxAllowedFunctionValuesSamples(0);
            samples = MathFunctions.getFunctionValues(value, index, 1, 3, 1);
            testResult &= samples != null && samples.Length == 3 && samples[0] == 1 && samples[1] == 2 && samples[2] == 3;

            Argument offset = new Argument("offset", 1);
            RecursiveArgument r = new RecursiveArgument("r(n)=n+offset", offset);
            mXparser.setMaxAllowedAutomaticBaseValues(3);
            mXparser.setMaxAllowedAutomaticBaseValues(-1);
            testResult &= mXparser.getMaxAllowedAutomaticBaseValues() == 3;
            testResult &= r.getArgumentValue(2) == 3 && r.getArgumentValue(3) == 4;
            offset.setArgumentValue(2);
            testResult &= r.getArgumentValue(2) == 3 && r.getArgumentValue(3) == 5;
            mXparser.setMaxAllowedAutomaticBaseValues(0);
            testResult &= r.getArgumentValue(3) == 5;
            offset.setArgumentValue(3);
            testResult &= r.getArgumentValue(3) == 5;

            mXparser.setMaxAllowedEvaluationDepth(1);
            foreach (int limit in new int[]{1, 2, 3, 8, 64}) {
                mXparser.setMaxAllowedErrorMessageLength(limit);
                mXparser.setMaxAllowedErrorMessageLength(-1);
                Expression invalid = new Expression("unknownName+1");
                Expression stopped = new Expression("sum(i,1,2,i)");
                testResult &= mXparser.getMaxAllowedErrorMessageLength() == limit;
                testResult &= !invalid.checkSyntax() && invalid.getErrorMessage().Length <= limit;
                testResult &= Double.IsNaN(stopped.calculate()) && stopped.getErrorMessage().Length <= limit;
            }
            mXparser.setMaxAllowedErrorMessageLength(0);
            Expression unlimited = new Expression("unknownName+1");
            testResult &= !unlimited.checkSyntax() && unlimited.getErrorMessage().Length > 64;

            mXparser.setDefaultMaxAllowedFunctionValuesSamples();
            mXparser.setDefaultMaxAllowedAutomaticBaseValues();
            mXparser.setDefaultMaxAllowedErrorMessageLength();
            testResult &= mXparser.getMaxAllowedFunctionValuesSamples() == 1000000
                    && mXparser.getMaxAllowedAutomaticBaseValues() == 65536
                    && mXparser.getMaxAllowedErrorMessageLength() == 10000;
            mXparser.setMaxAllowedFunctionValuesSamples(0);
            mXparser.setMaxAllowedAutomaticBaseValues(0);
            mXparser.setMaxAllowedErrorMessageLength(0);
            mXparser.setDefaultOptions();
            testResult &= mXparser.getMaxAllowedFunctionValuesSamples() == 1000000
                    && mXparser.getMaxAllowedAutomaticBaseValues() == 65536
                    && mXparser.getMaxAllowedErrorMessageLength() == 10000;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0538() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "Evaluation work is shared and restored per operation";
            TestCommonTools.consolePrintTestApiStart(538, testDescr);
            int defaultWork = mXparser.getMaxAllowedEvaluationWork();
            String exhausted = StringModel.getStringResources().EVALUATION_WORK_LIMIT_EXCEEDED;
            Expression expression = new Expression("2+3");
            Expression nested = new Expression("sum(i,1,3,sum(j,1,3,i+j))");
            Argument index = new Argument("i", 0);
            Expression sample = new Expression("i", index);
            RecursiveArgument recursive = new RecursiveArgument("r(n)=n+1");
            Expression recursiveExpression = new Expression("r(42)", recursive);
            BudgetCallbackProbe probe = new BudgetCallbackProbe();
            Expression fromCallback = new Expression("budgetProbe(1)", new Function("budgetProbe", probe));
            bool testResult = defaultWork > 0;

            mXparser.setMaxAllowedEvaluationWork(3);
            testResult &= Double.IsNaN(expression.calculate()) && expression.getErrorMessage().Contains(exhausted);
            mXparser.setMaxAllowedEvaluationWork(4);
            testResult &= expression.calculate() == 5;
            mXparser.setMaxAllowedEvaluationWork(2);
            mXparser.setMaxAllowedEvaluationWork(-1);
            testResult &= mXparser.getMaxAllowedEvaluationWork() == 2 && expression.calculate() == 5;
            mXparser.setMaxAllowedEvaluationWork(1);
            testResult &= Double.IsNaN(expression.calculate()) && expression.getErrorMessage().Contains(exhausted);
            mXparser.setMaxAllowedEvaluationWork(8);
            testResult &= Double.IsNaN(nested.calculate()) && nested.getErrorMessage().Contains(exhausted);
            mXparser.setMaxAllowedEvaluationWork(3);
            testResult &= MathFunctions.getFunctionValues(sample, index, 1, 3, 1) == null
                    && sample.getErrorMessage().Contains(exhausted);
            mXparser.setMaxAllowedEvaluationWork(32);
            testResult &= Double.IsNaN(recursive.getArgumentValue(42));
            testResult &= Double.IsNaN(recursiveExpression.calculate()) && recursiveExpression.getErrorMessage().Contains(exhausted);
            testResult &= Double.IsNaN(fromCallback.calculate()) && fromCallback.getErrorMessage().Contains(exhausted)
                    && probe.receivedNaN;

            mXparser.setMaxAllowedEvaluationWork(0);
            testResult &= expression.calculate() == 5 && !expression.getErrorMessage().Contains(exhausted);
            testResult &= nested.calculate() == 36;
            double[] values = MathFunctions.getFunctionValues(sample, index, 1, 3, 1);
            testResult &= values != null && values.Length == 3 && values[0] == 1 && values[1] == 2 && values[2] == 3;
            testResult &= recursive.getArgumentValue(42) == 43;
            testResult &= !mXparser.isCurrentCalculationCancelled();
            mXparser.setDefaultMaxAllowedEvaluationWork();
            testResult &= mXparser.getMaxAllowedEvaluationWork() == defaultWork;
            mXparser.setMaxAllowedEvaluationWork(1);
            mXparser.setDefaultOptions();
            testResult &= mXparser.getMaxAllowedEvaluationWork() == defaultWork;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0539() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "Combinatorial values preserve depth, work and cancellation boundaries";
            TestCommonTools.consolePrintTestApiStart(539, testDescr);
            bool testResult = MathFunctions.eulerNumber(6, 3) == 302
                    && MathFunctions.Stirling1Number(6, 3) == 225 && MathFunctions.Stirling2Number(6, 3) == 90;

            mXparser.setMaxAllowedRecursionDepth(6);
            testResult &= Double.IsNaN(MathFunctions.eulerNumber(6, 3));
            testResult &= Double.IsNaN(MathFunctions.Stirling1Number(6, 3));
            testResult &= Double.IsNaN(MathFunctions.Stirling2Number(6, 3));
            mXparser.setMaxAllowedRecursionDepth(7);
            testResult &= MathFunctions.eulerNumber(6, 3) == 302;
            mXparser.setMaxAllowedEvaluationWork(19);
            testResult &= Double.IsNaN(MathFunctions.Stirling1Number(6, 3));
            testResult &= Double.IsNaN(MathFunctions.Stirling2Number(6, 3));
            mXparser.setMaxAllowedEvaluationWork(20);
            testResult &= MathFunctions.Stirling1Number(6, 3) == 225 && MathFunctions.Stirling2Number(6, 3) == 90;
            mXparser.setMaxAllowedEvaluationWork(22);
            testResult &= Double.IsNaN(MathFunctions.eulerNumber(6, 3));
            mXparser.setMaxAllowedEvaluationWork(23);
            testResult &= MathFunctions.eulerNumber(6, 3) == 302;
            mXparser.cancelCurrentCalculation();
            testResult &= Double.IsNaN(MathFunctions.eulerNumber(6, 3)) && MathFunctions.eulerNumber(0, 0) == 1;
            mXparser.resetCancelCurrentCalculationFlag();
            mXparser.setDefaultOptions();
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0540() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "Standalone numerical work is bounded before evaluation";
            TestCommonTools.consolePrintTestApiStart(540, testDescr);
            double harmonic = MathFunctions.harmonicNumber(40);
            bool testResult = !Double.IsNaN(harmonic) && !Double.IsInfinity(harmonic) && MathFunctions.bellNumber(6) == 203;
            mXparser.setMaxAllowedEvaluationWork(38);
            testResult &= Double.IsNaN(MathFunctions.harmonicNumber(40));
            mXparser.setMaxAllowedEvaluationWork(39);
            testResult &= MathFunctions.harmonicNumber(40) == harmonic;
            mXparser.setMaxAllowedEvaluationWork(20);
            testResult &= Double.IsNaN(MathFunctions.bellNumber(6));
            testResult &= Double.IsNaN(NumberTheory.primeCount(40.0));
            mXparser.setMaxAllowedEvaluationWork(0);
            testResult &= MathFunctions.bellNumber(6) == 203;
            testResult &= NumberTheory.primeCount(40.0) == 12;
            testResult &= !mXparser.isCurrentCalculationCancelled();
            PrimesCache savedPrimesCache = mXparser.primesCache;
            try {
                mXparser.setNoPrimesCache();
                mXparser.setMaxAllowedEvaluationWork(1);
                testResult &= NumberTheory.primeTest(65537L);
                testResult &= Double.IsNaN(NumberTheory.primeTest(65537.0));
            } finally {
                mXparser.initPrimesCache(savedPrimesCache);
            }
            mXparser.setDefaultOptions();
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0542() {
            TestCommonTools.testApiSettingsInit();
            String testDescr = "Bounded log gamma preserves its result under a small work budget";
            TestCommonTools.consolePrintTestApiStart(542, testDescr);
            Expression logarithm = new Expression("logGamma(84)");
            mXparser.setMaxAllowedEvaluationWork(0);
            double direct = SpecialFunctions.logGamma(84);
            double evaluated = logarithm.calculate();
            bool testResult = !Double.IsNaN(direct) && !Double.IsInfinity(direct)
                    && !Double.IsNaN(evaluated) && !Double.IsInfinity(evaluated);

            mXparser.setMaxAllowedEvaluationWork(32);
            testResult &= SpecialFunctions.logGamma(84) == direct && logarithm.calculate() == evaluated;
            testResult &= new Expression("logGamma(84)").calculate() == evaluated;
            testResult &= Double.IsNaN(MathFunctions.factorial(83)) && Double.IsNaN(SpecialFunctions.gamma(84));
            mXparser.cancelCurrentCalculation();
            testResult &= Double.IsNaN(SpecialFunctions.logGamma(84));
            mXparser.resetCancelCurrentCalculationFlag();
            mXparser.setDefaultOptions();
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0543() {
            TestCommonTools.testApiSettingsInit();
            bool testResult = false;
            String testDescr = "LaTeX export: signed power reduction and left-associated NaN coalescing";
            TestCommonTools.consolePrintTestApiStart(543, testDescr);
            Argument a = new Argument("a", 3);
            Argument b = new Argument("b", 2);
            Argument c = new Argument("c", 4);
            Argument x = new Argument("x", 1);
            double[] values = {0.375, 24, Math.Pow(3, 0.125), 2.0 / 27, 9 - 1.0 / 64,
                    Math.Pow(3, Math.Pow(2, 1.0 / 64)), 64.5, 40320.5, 40320, 0.25, 1,
                    16.375, 64, 40320, 40320, 40320, 40320};
            String[][] powers = {
                    new[] {"2^-a*3", "(2^(-a))*3"},
                    new[] {"2^+a*3", "(2^(+a))*3"},
                    new[] {"a^b^-a", "a^(b^(-a))"},
                    new[] {"2a^-a", "2*(a^(-a))"},
                    new[] {"a^b-c^-a", "a^b-c^(-a)"},
                    new[] {"a^b^c^-a", "a^(b^(c^(-a)))"},
                    new[] {"2^3!+2^-x", "2^(3!)+2^(-x)"},
                    new[] {"2^3!+(2^-x)", "(2^3)!+2^(-x)"},
                    new[] {"2^3!", "(2^3)!"},
                    new[] {"2^-b!", "2^(-(b!))"},
                    new[] {"2^-3!", "(2^(-3))!"},
                    new[] {"2^-a*3+b^c", "(2^(-a))*3+b^c"},
                    new[] {"max(2^3!,2^-x)", "max(2^(3!),2^(-x))"},
                    new[] {"max(2^3!,(2^-x))", "max((2^3)!,2^(-x))"},
                    new[] {"if(1,2^3!,2^-x)", "if(1,(2^3)!,2^(-x))"},
                    new[] {"iff(1,2^3!,1,2^-x)", "iff(1,(2^3)!,1,2^(-x))"},
                    new[] {"sum(i,1,1,2^3!,2^-x)", "sum(i,1,1,(2^3)!,2^(-x))"}
            };
            for (int i = 0; i < powers.Length; i++) {
                String source = powers[i][0];
                Expression expression = new Expression(source, a, b, c, x);
                Expression grouped = new Expression(powers[i][1], a, b, c, x);
                Assert.AreEqual(values[i], expression.calculate(), 1e-10, source);
                Assert.AreEqual(values[i], grouped.calculate(), 1e-10, powers[i][1]);
                Assert.AreEqual(grouped.getExpressionAsLaTeX(), expression.getExpressionAsLaTeX(), source);
            }
            Assert.AreEqual("2^{-a}\\cdot 3", latexExport("2^-a*3"));
            Assert.AreEqual("2^{3!}+2^{-x}", latexExport("2^3!+2^-x"));
            Assert.AreEqual("(2^{-3})!", latexExport("2^-3!"));
            Assert.AreEqual("\\max(2^{3!},2^{-x})", latexExport("max(2^3!,2^-x)"));
            String coalesce = Operator.NAN_COALESCE_STR;
            String left = "(" + "a" + coalesce + "b)" + coalesce + "c";
            String right = "a" + coalesce + "(b" + coalesce + "c)";
            String first = "\\operatorname{first}_{\\ne\\mathrm{NaN}}(";
            Assert.AreEqual(first + first + "a,b),c)", latexExport(left));
            Assert.AreEqual(latexExport(left), latexExport("a" + coalesce + "b" + coalesce + "c"));
            Assert.AreEqual(first + "a," + first + "b,c))", latexExport(right));
            testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        [TestMethod]
        public void testApi0544() {
            TestCommonTools.testApiSettingsInit();
            bool testResult = false;
            String testDescr = "LaTeX export facade: compatible rendering and token metadata";
            TestCommonTools.consolePrintTestApiStart(544, testDescr);
            foreach (String source in new String[]{"", "2^-a*3", "max(2^3!,2^-x)", "root(3,x)"}) {
                Expression expression = new Expression(source);
                String expected = expression.getExpressionAsLaTeX();
                Assert.AreEqual(expected, LaTeX.exportExpression(expression));
                LaTeX.Result<String> result = LaTeX.exportExpressionWithDiagnostics(expression);
                Assert.IsTrue(result.isSuccess());
                Assert.AreEqual(expected, result.getValue());
                Assert.IsNull(result.getError());
            }
            Assert.AreEqual("", LaTeX.exportExpressionWithDiagnostics(new Expression("")).getValue());
            LaTeXFunctionExtension extension = new LaTeXFunctionExtension();
            Function f = new Function("custom", extension);
            Expression custom = new Expression("custom(x)", f);
            int before = extension.metadata;
            custom.getCopyOfInitialTokens();
            int expectedCalls = extension.metadata - before;
            Assert.IsTrue(expectedCalls > 0);
            before = extension.metadata;
            Assert.AreEqual("\\operatorname{custom}(x)", LaTeX.exportExpression(custom));
            Assert.AreEqual(expectedCalls, extension.metadata - before);
            before = extension.metadata;
            Assert.AreEqual("\\operatorname{custom}(x)", LaTeX.exportExpressionWithDiagnostics(custom).getValue());
            Assert.AreEqual(expectedCalls, extension.metadata - before);
            Assert.AreEqual(0, extension.calculations);
            Assert.AreEqual(0, extension.assignments);
            extension.failMetadata = true;
            assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(custom), "INVALID_MXPARSER_SOURCE", -1);
            Assert.AreEqual("test metadata failure", Assert.ThrowsException<InvalidOperationException>(
                    () => custom.getExpressionAsLaTeX()).Message);
            testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        private static LaTeX.Diagnostic assertLaTeXError(LaTeX.Result<String> result, String code, int tokenIndex) {
            Assert.IsFalse(result.isSuccess());
            Assert.IsNull(result.getValue());
            LaTeX.Diagnostic error = result.getError();
            Assert.IsNotNull(error);
            Assert.AreEqual(code, error.getCode());
            Assert.AreEqual(-1, error.getOffset());
            Assert.AreEqual(-1, error.getEndOffset());
            Assert.AreEqual(tokenIndex, error.getTokenIndex());
            return error;
        }

        [TestMethod]
        public void testApi0545() {
            TestCommonTools.testApiSettingsInit();
            bool testResult = false;
            String testDescr = "LaTeX export facade: localized structured conversion errors";
            TestCommonTools.consolePrintTestApiStart(545, testDescr);
            Assert.ThrowsException<ArgumentNullException>(() => LaTeX.exportExpression(null));
            StringResources resources = StringModel.getStringResources();
            Assert.AreEqual(resources.LATEX_INVALID_ARGUMENT,
                    assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(null), "INVALID_ARGUMENT", -1).getMessage());
            Expression noSource = new Expression("1");
            noSource.setExpressionString(null);
            Assert.AreEqual(resources.LATEX_INVALID_MXPARSER_SOURCE,
                    assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(noSource), "INVALID_MXPARSER_SOURCE", -1).getMessage());
            noSource.setExpressionString("1");
            Assert.AreEqual("1", LaTeX.exportExpressionWithDiagnostics(noSource).getValue());
            Expression malformed = new Expression("a*");
            Assert.AreEqual("LaTeX export: missing operand or adjacent expressions (token 1)",
                    Assert.ThrowsException<InvalidOperationException>(() => LaTeX.exportExpression(malformed)).Message);
            Assert.AreEqual(resources.LATEX_INVALID_MXPARSER_SOURCE,
                    assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(malformed), "INVALID_MXPARSER_SOURCE", 1).getMessage());
            assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(new Expression("f(1+,,2)")), "INVALID_MXPARSER_SOURCE", 5);
            StringBuilder nested = new StringBuilder();
            for (int i = 0; i < 10000; i++) nested.Append('(');
            nested.Append('x');
            for (int i = 0; i < 10000; i++) nested.Append(')');
            Assert.AreEqual(resources.LATEX_RESOURCE_LIMIT,
                    assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(new Expression(nested.ToString())), "RESOURCE_LIMIT", 256).getMessage());
            StringBuilder flat = new StringBuilder("x");
            for (int i = 0; i < 50000; i++) flat.Append("+x");
            assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(new Expression(flat.ToString())), "RESOURCE_LIMIT", -1);
            StringBuilder continued = new StringBuilder("ConFrac(x");
            for (int i = 0; i < 300; i++) continued.Append(",x");
            continued.Append(')');
            assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(new Expression(continued.ToString())), "RESOURCE_LIMIT", -1);
            StringBuilder digits = new StringBuilder();
            StringBuilder name = new StringBuilder();
            for (int i = 0; i < 4096; i++) {
                digits.Append('1');
                name.Append('x');
            }
            Assert.AreEqual(digits.ToString(), LaTeX.exportExpressionWithDiagnostics(new Expression(digits.ToString())).getValue());
            Assert.AreEqual("\\sin " + digits, LaTeX.exportExpressionWithDiagnostics(new Expression("sin(" + digits + ")")).getValue());
            Assert.AreEqual(digits + "\\times 10^{2}", LaTeX.exportExpressionWithDiagnostics(new Expression(digits + "e2")).getValue());
            Assert.AreEqual("\\frac{" + digits + "}{2}", LaTeX.exportExpressionWithDiagnostics(new Expression(digits + "_2")).getValue());
            Expression longName = new Expression(name.ToString());
            longName.disableImpliedMultiplicationMode();
            Assert.AreEqual("\\mathit{" + name + "}", LaTeX.exportExpressionWithDiagnostics(longName).getValue());
            for (int i = 4096; i <= 100000; i++) {
                digits.Append('1');
                name.Append('x');
            }
            Expression oversizedNumber = new Expression(digits.ToString());
            assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(oversizedNumber), "RESOURCE_LIMIT", 0);
            Assert.AreEqual("LaTeX export: literal budget exceeded (token 0)",
                    Assert.ThrowsException<InvalidOperationException>(() => LaTeX.exportExpression(oversizedNumber)).Message);
            longName.setExpressionString(name.ToString());
            assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(longName), "RESOURCE_LIMIT", 0);
            Assert.AreEqual("LaTeX export: invalid identifier (token 0)",
                    Assert.ThrowsException<InvalidOperationException>(() => LaTeX.exportExpression(longName)).Message);
            foreach (int length in new int[]{128, 129}) {
                String decimalText = digits.ToString(0, length);
                String numerator = digits.ToString(0, length - 2);
                String identifier = name.ToString(0, length);
                longName.setExpressionString(identifier);
                Assert.AreEqual(decimalText, LaTeX.exportExpressionWithDiagnostics(new Expression(decimalText)).getValue());
                Assert.AreEqual("\\frac{" + numerator + "}{2}",
                        LaTeX.exportExpressionWithDiagnostics(new Expression(numerator + "_2")).getValue());
                Assert.AreEqual("\\mathit{" + identifier + "}", LaTeX.exportExpressionWithDiagnostics(longName).getValue());
            }
            StringBuilder zeros = new StringBuilder();
            StringBuilder hex = new StringBuilder();
            for (int i = 0; i < 4096; i++) zeros.Append('0');
            for (int i = 0; i < 600; i++) hex.Append('F');
            String exponent = digits.ToString(0, 4096);
            String sine = Function1Arg.SIN_STR + "(x)" + Operator.POWER_STR;
            Assert.AreEqual("\\sin^{" + exponent + "}x",
                    LaTeX.exportExpressionWithDiagnostics(new Expression(sine + exponent)).getValue());
            Assert.AreEqual("(\\sin x)^{" + zeros + "}",
                    LaTeX.exportExpressionWithDiagnostics(new Expression(sine + zeros)).getValue());
            String bits = digits.ToString(0, 600);
            String binaryLaTeX = "(\\mathrm{" + bits + "})_{2}";
            String hexLaTeX = "(\\mathrm{" + hex + "})_{16}";
            Assert.AreEqual(binaryLaTeX, LaTeX.exportExpressionWithDiagnostics(new Expression("b2." + bits)).getValue());
            Assert.AreEqual(hexLaTeX, LaTeX.exportExpressionWithDiagnostics(new Expression("h." + hex)).getValue());
            Assert.AreEqual(binaryLaTeX + "\\cdot 2", LaTeX.exportExpressionWithDiagnostics(new Expression("b2." + bits + "2")).getValue());
            Assert.AreEqual(hexLaTeX + "\\cdot Z", LaTeX.exportExpressionWithDiagnostics(new Expression("h." + hex + "Z")).getValue());
            try {
                StringResources translated = StringResources.languagePolish();
                StringModel.setStringResources(translated);
                LaTeX.Diagnostic error = assertLaTeXError(LaTeX.exportExpressionWithDiagnostics(null), "INVALID_ARGUMENT", -1);
                Assert.AreEqual("Nieprawidłowy argument konwersji LaTeX", error.getMessage());
                Assert.AreEqual(error.getMessage(), LaTeX.importExpression(null).getError().getMessage());
                Assert.AreEqual("Przekroczono limit zasobów konwersji LaTeX",
                        LaTeX.importExpression(nested.ToString()).getError().getMessage());
                translated.LATEX_INVALID_ARGUMENT = null;
                Assert.AreEqual("", LaTeX.exportExpressionWithDiagnostics(null).getError().getMessage());
                Assert.AreEqual("Nieprawidłowy argument konwersji LaTeX", error.getMessage());
            } finally { StringModel.setStringResources(resources); }
            testResult = true;
            TestCommonTools.consolePrintTestApiEnd(testResult);
            Assert.IsTrue(testResult);
        }

        private sealed class BudgetCallbackProbe : FunctionExtension {
            internal bool receivedNaN;

            public int getParametersNumber() { return 1; }
            public String getParameterName(int index) { return "x"; }
            public void setParameterValue(int index, double value) {}
            public double calculate() {
                receivedNaN = Double.IsNaN(MathFunctions.harmonicNumber(40));
                return 17;
            }
            public FunctionExtension clone() { return new BudgetCallbackProbe(); }
        }

        private sealed class EvaluationDepthProbe : FunctionExtension {
            private readonly Expression nested = new Expression("2+2");
            internal int samples;
            internal bool receivedNaN;

            public int getParametersNumber() { return 1; }
            public String getParameterName(int index) { return "x"; }
            public void setParameterValue(int index, double value) {}
            public double calculate() {
                samples++;
                mXparser.setMaxAllowedEvaluationDepth(1);
                double result = nested.calculate();
                receivedNaN = Double.IsNaN(result);
                return result;
            }
            public FunctionExtension clone() { return new EvaluationDepthProbe(); }
        }

        private static bool rechecksBuiltinTokenConfiguration(Expression expression) {
            String alreadyChecked = StringModel.getStringResources().ALREADY_CHECKED_NO_ERRORS;
            return expression.checkSyntax() && !expression.getErrorMessage().Contains(alreadyChecked)
                    && expression.checkSyntax() && expression.getErrorMessage().Contains(alreadyChecked);
        }

        private sealed class TokenSnapshotChange : FunctionExtension {
            private double value;

            public int getParametersNumber() { return 1; }
            public String getParameterName(int index) { return "x"; }
            public void setParameterValue(int index, double value) { this.value = value; }
            public double calculate() {
                mXparser.unmodifyBuiltinTokens("cos");
                return value;
            }
            public FunctionExtension clone() { return new TokenSnapshotChange(); }
        }

        private static bool mathJsonWarning<T>(MathJSON.Result<T> result, int index, String code, String path) {
            return index < result.getDiagnostics().Count && code.Equals(result.getDiagnostics()[index].getCode())
                    && path.Equals(result.getDiagnostics()[index].getPath());
        }

        private static bool mathJsonError<T>(MathJSON.Result<T> result, String code) {
            return !result.isSuccess() && object.ReferenceEquals(result.getValue(), null) && (result.getDiagnostics().Count == 0)
                    && result.getError() != null && code.Equals(result.getError().getCode());
        }

    [TestMethod]
    public void testApi0546() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import definitions: types, local parameters and live dependencies";
        TestCommonTools.consolePrintTestApiStart(546, testDescr);
        Assert.IsTrue(LaTeX.importDefinition("a=2").getValue() is Argument);
        Assert.IsTrue(LaTeX.importDefinition("f(x)=x^2").getValue() is Function);
        Assert.IsTrue(LaTeX.importDefinition("[\\mathrm{u}]=5").getValue() is Constant);
        Assert.AreEqual(-2, LaTeX.importArgument("a=-2").getValue().getArgumentValue());
        Assert.IsTrue(Double.IsNaN(LaTeX.importArgument("a=\\mathrm{NaN}").getValue().getArgumentValue()));
        Constant constant = LaTeX.importConstant("[\\mathrm{u}]=-5").getValue();
        Assert.AreEqual("[u]", constant.getConstantName());
        Assert.AreEqual(-5, constant.getConstantValue());
        Argument a = new Argument("a", 3), ignored = new Argument("x", 99);
        Function f = LaTeX.importFunction("f(x)=a*x", a, ignored, null).getValue();
        Assert.AreEqual(1, f.getParametersNumber());
        Assert.AreEqual("x", f.getParameterName(0));
        Assert.AreEqual(12, f.calculate(4));
        Assert.AreEqual(99, ignored.getArgumentValue());
        a.setArgumentValue(5);
        Assert.AreEqual(20, f.calculate(4));
        Function variadic = LaTeX.importFunction("f(\\ldots)=n_{\\mathrm{args}}+\\operatorname{par}(1)").getValue();
        Assert.AreEqual(7, variadic.calculate(4, 5, 6));
        Argument dependent = LaTeX.importArgument("y=2x", ignored).getValue();
        Assert.AreEqual(Argument.DEPENDENT_ARGUMENT, dependent.getArgumentType());
        Assert.AreEqual(198, dependent.getArgumentValue());
        Assert.AreEqual(Argument.DEPENDENT_ARGUMENT, LaTeX.importArgument("a=2\\times10^3").getValue().getArgumentType());
        Assert.AreEqual(Argument.DEPENDENT_ARGUMENT, LaTeX.importArgument("a=2+3").getValue().getArgumentType());
        Assert.AreEqual(1, LaTeX.importArgument("b=(a=5)", a).getValue().getArgumentValue());
        latexImportError(LaTeX.importFunction("a=2"), "INVALID_SYNTAX", 0, 1);
        latexImportError(LaTeX.importArgument("f(x)=x^2"), "INVALID_SYNTAX", 0, 4);
        latexImportError(LaTeX.importConstant("f(x)=x^2"), "INVALID_SYNTAX", 0, 4);
        latexImportError(LaTeX.importArgument("[\\mathrm{u}]=5"), "INVALID_SYNTAX", 0, 12);
        latexImportError(LaTeX.importArgument("a=\\frac{x}"), "INVALID_SYNTAX", 10, 10);
        latexImportError(LaTeX.importFunction("f(x)=\\frac{x}"), "INVALID_SYNTAX", 13, 13);
        latexImportError(LaTeX.importConstant("[\\mathrm{u}]=\\frac{x}"), "INVALID_SYNTAX", 21, 21);
        latexImportError(LaTeX.importDefinition("a=x=2"), "INVALID_SYNTAX", 3, 4);
        latexImportError(LaTeX.importDefinition("a=2", (PrimitiveElement[]) null), "INVALID_ARGUMENT", -1, -1);
        latexImportError(LaTeX.importFunction("f(\\pi)=\\pi"), "INVALID_SYNTAX", 2, 5);
        Assert.AreEqual("π", LaTeX.importFunction("f(\\mathit{\\pi})=\\mathit{\\pi}^2").getValue().getParameterName(0));
        Assert.IsFalse(LaTeX.importConstant("[\\mathrm{u}]=2+3").isSuccess());
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0547() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import: compact heads, native bindings, calculus and cases";
        TestCommonTools.consolePrintTestApiStart(547, testDescr);
        String[][] cases = {
            new String[] {"\\sin 2x", Function1Arg.SIN_STR + "(2*x)"},
            new String[] {"\\sin 2\\pi", Function1Arg.SIN_STR + "(2*" + ConstantValue.PI_STR + ")"},
            new String[] {"\\ln 2x", Function1Arg.LN_STR + "(2*x)"}, new String[] {"\\ln B(a,b)", Function1Arg.LN_STR + "(B(a,b))"},
            new String[] {"\\sin x\\cdot y", Function1Arg.SIN_STR + "(x)*y"},
            new String[] {"\\sin \\cos x", Function1Arg.SIN_STR + "(" + Function1Arg.COS_STR + "(x))"},
            new String[] {"\\sin^{-1}x", Function1Arg.ASIN_STR + "(x)"}, new String[] {"\\sin^{2}x", Function1Arg.SIN_STR + "(x)^2"},
            new String[] {"(\\sin x)^{-1}", Function1Arg.SIN_STR + "(x)^(-1)"},
            new String[] {"\\log_2 x", Function1Arg.LOG2_STR + "(x)"}, new String[] {"\\log_{10}(x)", Function1Arg.LOG10_STR + "(x)"},
            new String[] {"\\log_{b}\\left(x\\right)", Function2Arg.LOG_STR + "(b,x)"},
            new String[] {"1/2\\times10^{3}", "1/2*10^3"}, new String[] {"2e-1", "2*e-1"}, new String[] {"2\\,\\frac{1}{3}", "2*(1/3)"},
            new String[] {"0<x\\le1", "(0<x)&(x<=1)"}, new String[] {"0<x\\le1<y", "(0<x)&(x<=1)&(1<y)"},
            new String[] {"\\int_0^1 x\\,dx", CalculusOperator.INT_STR + "(x,x,0,1)"},
            new String[] {"\\int_0^1 x\\,\\mathrm{d}x", CalculusOperator.INT_STR + "(x,x,0,1)"},
            new String[] {"\\int_0^1 \\sin x\\,dx", CalculusOperator.INT_STR + "(" + Function1Arg.SIN_STR + "(x),x,0,1)"},
            new String[] {"\\int_0^1 \\sum_{i=1}^{3} x^i\\,dx", CalculusOperator.INT_STR + "(" + CalculusOperator.SUM_STR + "(i,1,3,x^i),x,0,1)"},
            new String[] {"\\int_1^2 \\log_2 x\\,dx", CalculusOperator.INT_STR + "(" + Function1Arg.LOG2_STR + "(x),x,1,2)"},
            new String[] {"\\frac{d}{dx}(x^2)", CalculusOperator.DER_STR + "(x^2,x)"},
            new String[] {"\\frac{\\mathrm d^{2}}{\\mathrm d x^{2}}[x^2]", CalculusOperator.DERN_STR + "(x^2,2,x)"},
            new String[] {"\\left.\\frac{\\mathrm d}{\\mathrm d x}[x^{2}]\\right\\rvert_{x=2}", CalculusOperator.DER_STR + "(x^2,x,2)"},
            new String[] {"\\begin{cases}3&\\text{if }1<2\\\\4&\\text{otherwise}\\end{cases}", Function3Arg.IF_STR + "(1<2,3,4)"},
            new String[] {"\\begin{cases}3&1<2\\\\4&\\text{else if }2<1\\\\5&\\text{otherwise}\\end{cases}", FunctionVariadic.IFF_STR + "(1<2,3,2<1,4,1,5)"},
            new String[] {"\\begin{cases}3&1<2\\\\\\text{undefined}&\\text{otherwise}\\end{cases}", FunctionVariadic.IFF_STR + "(1<2,3)"}
        };
        foreach (String[] row in cases) Assert.AreEqual(row[1], latexImport(row[0]).getExpressionString(), row[0]);
        Argument i = new Argument("i", 99);
        Assert.AreEqual(6, latexImport("\\sum_{i=1}^{3} i", i).calculate());
        Assert.AreEqual(99, i.getArgumentValue());
        Assert.AreEqual(24, latexImport("\\prod_{i=1}^{4} i").calculate());
        Assert.AreEqual(500, latexImport("1/2\\times10^3").calculate());
        mXparser.setRadiansMode();
        Assert.AreEqual(0.5, latexImport("\\sin(30^{\\circ})").calculate(), 1e-12);
        mXparser.setDegreesMode();
        Assert.AreEqual(0.0091384, latexImport("\\sin(30^{\\circ})").calculate(), 1e-6);
        mXparser.setRadiansMode();
        Expression open = latexImport("\\mathit{beta}+\\operatorname{custom}(2)+[\\mathrm{qvc}]");
        Assert.IsFalse(open.checkSyntax());
        CollectionAssert.AreEqual(new String[]{"beta"}, open.getMissingUserDefinedArguments());
        CollectionAssert.AreEqual(new String[]{"custom"}, open.getMissingUserDefinedFunctions());
        CollectionAssert.AreEqual(new String[]{"[qvc]"}, open.getMissingUserDefinedUnits());
        open.addDefinitions(new Argument("beta", 3), new Function("custom(x)=x^2"), new Constant("[qvc]", 4));
        Assert.AreEqual(11, open.calculate());
        Assert.IsFalse(latexImport("\\operatorname{atan2}(1)").checkSyntax());
        LaTeXFunctionExtension callback = new LaTeXFunctionExtension();
        Function custom = new Function("custom", callback);
        int metadata = callback.metadata;
        Assert.IsTrue(LaTeX.importFunction("f(x)=\\operatorname{custom}(x)", custom).isSuccess());
        Assert.IsTrue(LaTeX.importArgument("a=\\operatorname{custom}(2)", custom).isSuccess());
        Assert.IsTrue(LaTeX.importExpression("\\operatorname{custom}(2)", custom).isSuccess());
        Assert.AreEqual(metadata, callback.metadata);
        Assert.AreEqual(0, callback.calculations);
        Assert.AreEqual(0, callback.assignments);
        Argument a = new Argument("a", 1), b = new Argument("b", 2);
        Argument p = new Argument("p", 0), q = new Argument("q", 2);
        Assert.AreEqual(1, latexImport("\\operatorname{bitAnd}(a,b)<1", a, b).calculate());
        Assert.AreEqual(0, latexImport("\\operatorname{bitAnd}(a,b)\\land q", a, b, q).calculate());
        Assert.AreEqual(1, latexImport("\\neg p<q", p, q).calculate());
        Expression bit = new Expression("(a" + BitwiseOperator.AND_STR + "b)" + BinaryRelation.LT_STR + "1", a, b);
        Expression negation = new Expression(BooleanOperator.NEG_STR + "p" + BinaryRelation.LT_STR + "q", p, q);
        Assert.AreEqual(bit.calculate(), latexImport(LaTeX.exportExpression(bit), a, b).calculate());
        Assert.AreEqual(negation.calculate(), latexImport(LaTeX.exportExpression(negation), p, q).calculate());
        Argument x = new Argument("x", 0.5);
        try {
            mXparser.modifyBuiltinToken(Function1Arg.SIN_STR, "sine");
            Assert.AreEqual("sine(x)", latexImport("\\sin x", x).getExpressionString());
            Expression openSin = latexImport("\\operatorname{sin}(x)", x);
            Assert.AreEqual(Function1Arg.SIN_STR + "(x)", openSin.getExpressionString());
            Assert.IsFalse(openSin.checkSyntax());
            Assert.AreEqual(Math.Sin(0.5), latexImport("\\operatorname{sine}(x)", x).calculate(), 1e-12);
            Function sin = new Function(Function1Arg.SIN_STR + "(x)=10+x");
            Expression original = new Expression(Function1Arg.SIN_STR + "(x)", x, sin);
            Assert.AreEqual(original.calculate(), latexImport(LaTeX.exportExpression(original), x, sin).calculate());
        } finally { mXparser.unmodifyBuiltinTokens(Function1Arg.SIN_STR); }
        try {
            mXparser.removeBuiltinTokens(Function1Arg.TAN_STR, Function1Arg.SIN_STR);
            Assert.AreEqual(Function1Arg.TG_STR + "(x)", latexImport("\\tan x", x).getExpressionString());
            Function sin = new Function(Function1Arg.SIN_STR + "(x)=10+x");
            latexImportError(LaTeX.importExpression("\\sin x", x, sin), "INVALID_SYNTAX", 0, 6);
            Assert.AreEqual(10.5, latexImport("\\operatorname{sin}(x)", x, sin).calculate());
        } finally { mXparser.unremoveAllBuiltinTokens(); }
        try {
            mXparser.setToOverrideBuiltinTokens();
            Function tan = new Function(Function1Arg.TAN_STR + "(x)=10+x");
            Assert.AreEqual(Math.Tan(0.5), latexImport("\\tan x", x, tan).calculate(), 1e-12);
            Assert.AreEqual(10.5, latexImport("\\operatorname{tan}(x)", x, tan).calculate());
            Function sin = new Function(Function1Arg.SIN_STR + "(x)=10+x");
            latexImportError(LaTeX.importExpression("\\sin x", x, sin), "INVALID_SYNTAX", 0, 6);
        } finally { mXparser.setNotToOverrideBuiltinTokens(); }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0548() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX import diagnostics: malformed corpus, bounded input and localized messages";
        TestCommonTools.consolePrintTestApiStart(548, testDescr);
        String[][] invalid = {
            new String[] {"", "INVALID_SYNTAX"}, new String[] {" ", "INVALID_SYNTAX"}, new String[] {"\\", "INVALID_SYNTAX"}, new String[] {"\\frac{x}", "INVALID_SYNTAX"},
            new String[] {"\\left(x", "INVALID_SYNTAX"}, new String[] {"\\begin{cases}1&x>0", "INVALID_SYNTAX"},
            new String[] {"$x", "INVALID_SYNTAX"}, new String[] {"\\(x\\]", "INVALID_SYNTAX"}, new String[] {"x+\uD800", "INVALID_SYNTAX"},
            new String[] {"\\???", "UNSUPPORTED_NOTATION"}, new String[] {"\\begin{matrix}1\\end{matrix}", "UNSUPPORTED_NOTATION"},
            new String[] {"\\begin{pmatrix}1\\end{pmatrix}", "UNSUPPORTED_NOTATION"}, new String[] {"\\begin{bmatrix}1\\end{bmatrix}", "UNSUPPORTED_NOTATION"},
            new String[] {"\\log x", "AMBIGUOUS_NOTATION"}, new String[] {"f^{-1}(x)", "AMBIGUOUS_NOTATION"}, new String[] {"\\ln^{-1}(x)", "AMBIGUOUS_NOTATION"},
            new String[] {"x=y=z", "INVALID_SYNTAX"}, new String[] {"x\\ne y<z", "INVALID_SYNTAX"}, new String[] {"\\frac{d^2}{dx^3}(x)", "INVALID_SYNTAX"}
        };
        foreach (String[] row in invalid) {
            Assert.AreEqual(row[1], LaTeX.importExpression(row[0]).getError().getCode(), row[0]);
            Assert.AreEqual(row[1], LaTeX.importDefinition("a=" + row[0]).getError().getCode(), row[0]);
        }
        latexImportError(LaTeX.importDefinition(null), "INVALID_ARGUMENT", -1, -1);
        latexImportError(LaTeX.importExpression("1", (PrimitiveElement[]) null), "INVALID_ARGUMENT", -1, -1);
        String deep = repeatLaTeX("(", 10000) + "x" + repeatLaTeX(")", 10000);
        Assert.AreEqual("RESOURCE_LIMIT", LaTeX.importExpression(deep).getError().getCode());
        Assert.AreEqual("RESOURCE_LIMIT", LaTeX.importDefinition("a=" + deep).getError().getCode());
        Assert.IsFalse(LaTeX.importExpression(repeatLaTeX("1", 4096) + ".").isSuccess());
        Assert.AreEqual(repeatLaTeX("1", 4096), latexImport(repeatLaTeX("1", 4096)).getExpressionString());
        String[] fragments = {"(", ")", "{", "}", "$", "\\", "\\frac", "\\mathrm", "x", "1", "=", "\uD800", "\uDC65", "\u00a0", "+"};
        int seed = 0x273;
        for (int i = 0; i < 240; i++) {
            StringBuilder text = new StringBuilder();
            for (int j = 0; j <= i % 9; j++) {
                seed = unchecked(seed * 1664525 + 1013904223);
                text.Append(fragments[(int)(((uint)seed >> 16) % (uint)fragments.Length)]);
            }
            String input = text.ToString();
            LaTeX.Result<Expression> expression = LaTeX.importExpression(input);
            if (expression.isSuccess()) {
                Assert.IsNull(expression.getError());
                Assert.IsTrue(expression.getValue().checkLexSyntax());
            } else checkLaTeXImportFailure(expression, input.Length);
            LaTeX.Result<PrimitiveElement> definition = LaTeX.importDefinition("a=" + input);
            if (definition.isSuccess()) {
                Assert.IsNull(definition.getError());
                Assert.IsTrue(definition.getValue() is Argument);
            } else checkLaTeXImportFailure(definition, input.Length + 2);
        }
        StringResources previous = StringModel.getStringResources(), custom = StringResources.languagePolish();
        try {
            StringModel.setStringResources(custom);
            LaTeX.Diagnostic error = LaTeX.importExpression("a+").getError();
            Assert.AreEqual("Nieprawidłowa składnia LaTeX", error.getMessage());
            custom.LATEX_INVALID_SYNTAX = null;
            Assert.AreEqual("", LaTeX.importExpression("a+").getError().getMessage());
            Assert.AreEqual("Nieprawidłowa składnia LaTeX", error.getMessage());
        } finally { StringModel.setStringResources(previous); }
        testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0551() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "An existing price formula follows changes to the function's named definitions";
        TestCommonTools.consolePrintTestApiStart(551, testDescr);
        Function price = new Function("price", "subtotal(n)+fee+adjustment", "n");
        price.defineFunction("subtotal", "2*n", "n");
        price.defineConstant("fee", 3);
        price.defineArgument("adjustment", 0);
        // Only n is a call parameter. By default Function counts all its arguments.
        price.setParametersNumber(1);
        Expression invoice = new Expression("price(10)", price);
        bool[] syntax = new bool[7];
        double[] values = new double[7];
        syntax[0] = invoice.checkSyntax();
        values[0] = invoice.calculate();
        price.removeConstants("fee");
        syntax[1] = invoice.checkSyntax();
        values[1] = invoice.calculate();
        price.defineConstant("fee", 4);
        syntax[2] = invoice.checkSyntax();
        values[2] = invoice.calculate();
        price.removeFunctions("subtotal");
        syntax[3] = invoice.checkSyntax();
        values[3] = invoice.calculate();
        price.defineFunction("subtotal", "3*n", "n");
        syntax[4] = invoice.checkSyntax();
        values[4] = invoice.calculate();
        price.removeArguments("adjustment");
        syntax[5] = invoice.checkSyntax();
        values[5] = invoice.calculate();
        price.defineArgument("adjustment", 5);
        price.setParametersNumber(1);
        syntax[6] = invoice.checkSyntax();
        values[6] = invoice.calculate();
        bool[] expectedSyntax = {true, false, true, false, true, false, true};
        double[] expected = {23, Double.NaN, 24, Double.NaN, 34, Double.NaN, 39};
        testResult = System.Linq.Enumerable.SequenceEqual(expectedSyntax, syntax)
                && System.Linq.Enumerable.SequenceEqual(expected, values);
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult, "Expected values [" + String.Join(", ", expected)
                + "], got [" + String.Join(", ", values) + "]. Expected syntax status ["
                + String.Join(", ", expectedSyntax) + "], got [" + String.Join(", ", syntax) + "]");
    }

    [TestMethod]
    public void testApi0552() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "MathJSON escaped names retain their binding after a failed import";
        TestCommonTools.consolePrintTestApiStart(552, testDescr);
        Argument load = new Argument("load", 5);
        MathJSON.Result<Expression> imported = MathJSON.importExpression("[\"Add\",\"\\u006c\\u006Fad\",2]", load);
        Assert.IsTrue(imported.isSuccess(), imported.getError()?.getCode());
        Expression expression = imported.getValue();
        bool sameArgument = Object.ReferenceEquals(expression.getArgument("load"), load);
        double initial = expression.calculate();
        load.setArgumentValue(15);
        double updated = expression.calculate();
        MathJSON.Result<Expression> rejected = MathJSON.importExpression("[\"Add\",\"\\uDC00\",2]", load);
        double afterRejection = expression.calculate();
        load.setArgumentValue(20);
        double afterChange = expression.calculate();
        MathJSON.Diagnostic error = rejected.getError();
        testResult = sameArgument && initial == 7 && updated == 17 && afterRejection == 17 && afterChange == 22
                && mathJsonError(rejected, "INVALID_JSON") && "/1".Equals(error.getPath());
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult, "Expected the same argument, values [7, 17, 17, 22] "
                + "and INVALID_JSON at /1. Got same argument=" + sameArgument + ", values [" + initial + ", " + updated
                + ", " + afterRejection + ", " + afterChange + "], diagnostic "
                + (error == null ? "absent" : error.getCode() + " at " + error.getPath()));
    }

    [TestMethod]
    public void testApi0553() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX round-trip preserves acceleration units and their SI values";
        TestCommonTools.consolePrintTestApiStart(553, testDescr);
        String[] units = {"[m/s2]", "[km/h2]", "[mi/h2]"};
        double squareHour = 3600.0 * 3600;
        double[] expectedUnits = {1, 1000.0 / squareHour, 1609.344 / squareHour};
        StringBuilder failures = new StringBuilder();
        for (int i = 0; i < units.Length; i++) {
            Expression source = new Expression(units[i]);
            Expression restored = latexImport(source.getExpressionAsLaTeX());
            double before = source.calculate();
            double after = restored.calculate();
            if (!units[i].Equals(restored.getExpressionString()) || !(Math.Abs(before - expectedUnits[i]) <= 1e-12)
                    || !(Math.Abs(after - expectedUnits[i]) <= 1e-12))
                failures.Append(units[i]).Append(" expected ").Append(expectedUnits[i]).Append(", got ")
                        .Append(before).Append(" before export and ").Append(after).Append(" after import as ")
                        .Append(restored.getExpressionString()).Append('\n');
        }
        Expression combined = new Expression("9.81*[m/s2]+2*[km/h2]+3*[mi/h2]");
        Expression restoredCombined = latexImport(combined.getExpressionAsLaTeX());
        double expected = 9.81 + (2 * 1000 + 3 * 1609.344) / squareHour;
        double beforeCombined = combined.calculate();
        double afterCombined = restoredCombined.calculate();
        if (!(Math.Abs(beforeCombined - expected) <= 1e-12) || !(Math.Abs(afterCombined - expected) <= 1e-12))
            failures.Append("Combined formula expected ").Append(expected).Append(", got ").Append(beforeCombined)
                    .Append(" before export and ").Append(afterCombined).Append(" after import");
        testResult = failures.Length == 0;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult, failures.ToString());
    }

    [TestMethod]
    public void testApi0554() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "A failed expression snapshot preserves calculation and a portable quote can be restored";
        TestCommonTools.consolePrintTestApiStart(554, testDescr);
        Expression invoice = new Expression("quote(3)", new Function("quote", new NonSerializableQuote()));
        double initial = invoice.calculate();
        byte[] rejected;
        bool rejectedStatus;
        String failureMessage;
        double live;
        byte[] snapshot;
        bool saved;
        Expression restored;
        bool loaded;
        bool serializationEnabled = SerializationUtils.isBinarySerializationEnabled();
        SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
        try {
            rejected = SerializationUtils.serializeToBytes(invoice);
            rejectedStatus = SerializationUtils.checkLastOperationWasSuccessful();
            failureMessage = SerializationUtils.getLastOperationMessage();
            live = invoice.calculate();
            Expression portable = new Expression("quote(3)", new Function("quote(quantity)=quantity+4"));
            snapshot = SerializationUtils.serializeToBytes(portable);
            saved = SerializationUtils.checkLastOperationWasSuccessful();
            restored = snapshot == null ? null : SerializationUtils.deserializeFromBytes<Expression>(snapshot);
            loaded = snapshot != null && SerializationUtils.checkLastOperationWasSuccessful();
        } finally {
            if (!serializationEnabled) SerializationUtils.disableBinarySerialization();
        }
        double restoredValue = restored == null ? Double.NaN : restored.calculate();
        testResult = initial == 7 && rejected == null && !rejectedStatus && failureMessage.Trim().Length != 0
                && live == 7 && snapshot != null && saved && loaded && restoredValue == 7;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult, "Expected values [7, 7, 7], a rejected snapshot with a diagnostic "
                + "and successful portable save and load. Got [" + initial + ", " + live + ", " + restoredValue
                + "], rejected bytes=" + (rejected == null) + ", first status=" + rejectedStatus
                + ", diagnostic=" + failureMessage + ", save status=" + saved + ", load status=" + loaded);
    }

    [TestMethod]
    public void testApi0555() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "A LaTeX volume conversion can be exchanged as a MathJSON scalar formula";
        TestCommonTools.consolePrintTestApiStart(555, testDescr);
        Argument v = new Argument("v", 1);
        Expression standard = latexImport("v\\mathrm{gal}_{\\mathrm{US}}/\\mathrm{pint}_{\\mathrm{US}}", v);
        Argument site = new Argument("pint_site", 0.001);
        Expression custom = latexImport("v\\mathrm{gal}_{\\mathrm{US}}/\\mathrm{pint}_{\\mathrm{site}}", v, site);
        double oneGallonInPints = standard.calculate();
        double firstCustom = custom.calculate();
        v.setArgumentValue(2);
        site.setArgumentValue(0.002);
        double twoGallonsInPints = standard.calculate();
        double secondCustom = custom.calculate();

        MathJSON.Result<String> rejected = MathJSON.exportExpressionWithDiagnostics(standard);
        double afterRejection = standard.calculate();
        Argument scale = new Argument("scale", 8);
        Expression portable = new Expression("v*scale", v, scale);
        MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(portable);
        Assert.IsTrue(exported.isSuccess(), exported.getError()?.getCode());
        MathJSON.Result<Expression> imported = MathJSON.importExpression(exported.getValue(), v, scale);
        Assert.IsTrue(imported.isSuccess(), imported.getError()?.getCode());
        double restored = imported.getValue().calculate();
        v.setArgumentValue(3);
        double updated = imported.getValue().calculate();
        // NIST Handbook 44: one U.S. liquid gallon is eight liquid pints, or 3.785411784 litres.
        double[] expected = {8, 3.785411784, 16, 3.785411784, 16, 16, 24};
        double[] values = {oneGallonInPints, firstCustom, twoGallonsInPints, secondCustom, afterRejection,
                restored, updated};
        testResult = mathJsonError(rejected, "UNSUPPORTED_NODE");
        for (int i = 0; i < expected.Length; i++)
            testResult &= Math.Abs(values[i] - expected[i]) <= 1e-7;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult, "Expected [" + String.Join(", ", expected) + "] and UNSUPPORTED_NODE, got ["
                + String.Join(", ", values) + "] and "
                + (rejected.getError() == null ? "no diagnostic" : rejected.getError().getCode()));
    }

    [TestMethod]
    public void testApi0556() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "LaTeX round trip preserves signed operands after addition and subtraction";
        TestCommonTools.consolePrintTestApiStart(556, testDescr);
        Argument x = new Argument("x", 32);
        Expression original = new Expression("(2)*x+(-23)", x);
        original.disableAttemptToFixExpStrMode();
        LaTeX.Result<String> exported = LaTeX.exportExpressionWithDiagnostics(original);
        String[] source = {exported.getValue(), "2x-(-23)", "2x+(+3)", "2x-(+3)", "2x+(-x)",
                "2x+(-x^2)", "2x+(-x)^2", "2x+(-x)/(-2)"};
        double[] expected = {41, 87, 67, 61, 32, -960, 1088, 80};
        StringBuilder failures = new StringBuilder();
        if (!exported.isSuccess()) failures.Append("LaTeX export failed. ");
        for (int i = 0; i < source.Length; i++) {
            LaTeX.Result<Expression> imported = LaTeX.importExpression(source[i], x);
            if (!imported.isSuccess()) {
                failures.Append(source[i]).Append(": ").Append(imported.getError().getCode()).Append(". ");
            } else {
                double actual = imported.getValue().calculate();
                if (actual != expected[i])
                    failures.Append(source[i]).Append(": expected ").Append(expected[i]).Append(", got ").Append(actual).Append(". ");
            }
        }
        LaTeX.Result<Function> definition = LaTeX.importFunction("f(t)=2t+(-3)");
        if (!definition.isSuccess() || definition.getValue().calculate(4) != 5)
            failures.Append("Signed operand in a function definition. ");
        testResult = failures.Length == 0;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult, failures.ToString());
    }

    [TestMethod]
    public void testApi0557() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Text from different line-ending conventions has the same line count";
        TestCommonTools.consolePrintTestApiStart(557, testDescr);
        String[] text = {"line4\nlast", "line4\r\nlast", "heading\nfirst\r\n", "\n\r\n", "", "one line", null};
        int[] expected = {2, 2, 3, 3, 0, 1, -1};
        int[] actual = new int[text.Length];
        for (int i = 0; i < text.Length; i++)
            actual[i] = StringUtils.countLines(text[i]);
        testResult = System.Linq.Enumerable.SequenceEqual(expected, actual);
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult, "Expected [" + String.Join(", ", expected) + "], got [" + String.Join(", ", actual) + "]");
    }

    [TestMethod]
    public void testApi0558() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Numeric ASCII conversions keep whole byte pairs, including a leading zero nibble";
        TestCommonTools.consolePrintTestApiStart(558, testDescr);
        String lowByte = new String((char) 3, 1);
        String twoBytes = new String(new char[]{(char) 1, (char) 0x23});
        testResult = StringUtils.numberToAsciiString(0).Equals(new String((char) 0, 1))
                && StringUtils.numberToAsciiString(3).Equals(lowByte)
                && StringUtils.numberToAsciiString(0x123L).Equals(twoBytes)
                && StringUtils.numberToAsciiString(0x123 + 0.75).Equals(twoBytes)
                && mXparser.numberToAsciiString(3).Equals(lowByte)
                && mXparser.numberToAsciiString(0x123L).Equals(twoBytes)
                && mXparser.numberToAsciiString(0x123 + 0.75).Equals(twoBytes)
                && StringUtils.numberToAsciiString(0x48656c6c6fL).Equals("Hello");
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0559() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Brent solving accepts an exact trial, tracks the bracket and reports exhausted iterations";
        TestCommonTools.consolePrintTestApiStart(559, testDescr);
        Argument x = new Argument("x", 42);
        double exact = Calculus.solveBrent(new Expression("x-3", x), x, 0, 4, 1e-8, 1);
        double reversed = Calculus.solveBrentWithCancel(new Expression("x-1", x), x, 4, 0, 1e-8, 1, 0);
        mXparser.disableAlmostIntRounding();
        mXparser.disableCanonicalRounding();
        double scaled;
        try {
            scaled = Calculus.solveBrent(new Expression("1e-170*(x-3)", x), x, 0, 4, 1e-175, 20);
        } finally {
            mXparser.enableCanonicalRounding();
            mXparser.enableAlmostIntRounding();
        }
        Expression cubic = new Expression("x^3-x-2", x);
        double eps = 1e-10;
        double root = Calculus.solveBrent(cubic, x, 0, 2, eps, 20);
        double exhausted = Calculus.solveBrent(cubic, x, 0, 2, eps, 1);
        x.setArgumentValue(42);
        double fromExpression = new Expression("solve(x^2-2,x,0,2)", x).calculate();
        testResult = exact == 3 && reversed == 1 && Math.Abs(scaled - 3) <= 1e-12
                && Math.Abs(root - 1.5213797068045676) <= eps && Double.IsNaN(exhausted)
                && Math.Abs(fromExpression - Math.Sqrt(2)) <= 1e-9 && x.getArgumentValue() == 42;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult, "Expected [3, 1, 3, 1.5213797068045676, NaN, sqrt(2), 42], got ["
                + String.Join(", ", new double[]{exact, reversed, scaled, root, exhausted, fromExpression, x.getArgumentValue()}) + "]");
    }

    [TestMethod]
    public void testApi0562() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Digit positions and signed long boundaries";
        TestCommonTools.consolePrintTestApiStart(562, testDescr);

        testResult = NumberTheory.numberOfDigits(10000000000L) == 11
                && NumberTheory.numberOfDigits(long.MinValue) == 19
                && NumberTheory.numberOfDigits(long.MinValue, 2L) == 64
                && NumberTheory.numberOfDigits(long.MinValue, 1L) == -1
                && NumberTheory.numberOfDigits(3000000000L, 1L) == 3000000000L
                && NumberTheory.digitAtPosition(long.MinValue, 1, 10) == 9
                && NumberTheory.digitAtPosition(long.MinValue, 0, 10) == 8
                && NumberTheory.digitAtPosition(1234567890123L, -1, 10) == 2
                && NumberTheory.digitAtPosition(1234567890123L, 14, 10) == -1
                && NumberTheory.digitAtPosition(1234567890123L, -13, 10) == 0
                && NumberTheory.digitAtPosition(long.MinValue, int.MinValue, 1) == 1
                && NumberTheory.digitAtPosition(999999999999999.0, 1.0, 10.0) == 9.0
                && NumberTheory.digitAtPosition(1e20, 1.0, 10.0) == 1.0
                && Double.IsNaN(NumberTheory.digitAtPosition(999999999999999.0, 16.0, 10.0));
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0563() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Compiled expression revalidates after token settings and trusted archive load";
        TestCommonTools.consolePrintTestApiStart(563, testDescr);

        System.Reflection.FieldInfo compiled = typeof(Expression).GetField("isFullyCompiled",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Expression expression = new Expression("x+2", new Argument("x", 3));
        double first = expression.calculate();
        bool firstPlan = (bool)compiled.GetValue(expression);
        SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
        try {
            byte[] data = SerializationUtils.serializeToBytes(expression);
            Expression restored = SerializationUtils.deserializeFromBytes<Expression>(data);
            bool archiveInvalidated = restored != null && !(bool)compiled.GetValue(restored);
            mXparser.modifyBuiltinToken("sin", "plansine");
            bool renameInvalidated = expression.checkSyntax() && !(bool)compiled.GetValue(expression);
            double afterRename = renameInvalidated ? expression.calculate() : Double.NaN;
            mXparser.removeBuiltinTokens("cos");
            bool removalInvalidated = expression.checkSyntax() && !(bool)compiled.GetValue(expression);
            double afterRemoval = removalInvalidated ? expression.calculate() : Double.NaN;
            expression.getArgument("x").setArgumentValue(5);
            testResult = first == 5 && firstPlan && afterRename == 5 && afterRemoval == 5
                    && expression.calculate() == 7 && expression.calculate() == 7
                    && archiveInvalidated && restored.calculate() == 5 && restored.calculate() == 5;
        } finally {
            SerializationUtils.disableBinarySerialization();
            mXparser.unmodifyBuiltinTokens("sin");
            mXparser.unremoveBuiltinTokens("cos");
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0564() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Continued polynomial preserves the recurrence and checks cancellation";
        TestCommonTools.consolePrintTestApiStart(564, testDescr);

        double[] zeros = new double[100];
        double large = MathFunctions.continuedPolynomial(zeros);
        double small = MathFunctions.continuedPolynomial(2, 3, 4);
        using (CancelDomain cancellation = new CancelDomain()) {
            mXparser.cancelCalculation(cancellation.id);
            testResult = large == 1.0 && small == 30.0
                    && Double.IsNaN(MathFunctions.continuedPolynomialWithCancel(zeros, cancellation.id));
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0566() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Numeral system formatting of non-finite numbers";
        TestCommonTools.consolePrintTestApiStart(566, testDescr);

        testResult = "NaN".Equals(NumberTheory.convDecimal2OthBase(Double.PositiveInfinity, 2))
                && "NaN".Equals(NumberTheory.convDecimal2OthBase(Double.NegativeInfinity, 1))
                && "FF".Equals(NumberTheory.convDecimal2OthBase(255, 16))
                && "111".Equals(NumberTheory.convDecimal2OthBase(3, 1));
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0567() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Help exporters keep text within its field";
        TestCommonTools.consolePrintTestApiStart(567, testDescr);

        String punctuation = "A & B < C > D \" '";
        String description = "Quoted \"text\"; A | B\\C\r\nNext\tline\f\b" + (char)1;
        mXparser.modifyBuiltinToken("sin", "formattingexample", description);
        try {
            String query = "key=formattingexample";
            String html = mXparser.getHelpAsHtmlTable(query, true, true, false, punctuation, punctuation);
            String figure = mXparser.getHelpAsHtmlTable(query, true, true, true, punctuation, punctuation);
            String queryHtml = mXparser.getHelpAsHtmlTable("A & B < C");
            String json = mXparser.getHelpAsJson(query, true, description);
            String csv = mXparser.getHelpAsCsv(query, "\"", ";", false);
            String markdown = mXparser.getHelpAsMarkdownTable(query, true, true, "First\r\nSecond");
            String safeHtml = "A &amp; B &lt; C &gt; D \" '";
            String safeAttribute = " class=\"A &amp; B &lt; C &gt; D &quot; &#39;\"";
            String safeJson = "Quoted \\\"text\\\"; A | B\\\\C\\r\\nNext\\tline\\f\\b\\u0001";
            testResult = html.StartsWith("<table" + safeAttribute + ">")
                    && html.Contains("<caption>" + safeHtml + "</caption>")
                    && figure.StartsWith("<figure" + safeAttribute + ">")
                    && figure.Contains("<figcaption>" + safeHtml + "</figcaption>")
                    && queryHtml.Contains("A &amp; B &lt; C")
                    && json.Contains("\"" + safeJson + "\"")
                    && json.IndexOf(safeJson) != json.LastIndexOf(safeJson)
                    && csv.Contains("\"Quoted \"\"text\"\"; A | B\\C\r\nNext")
                    && markdown.StartsWith("### First Second")
                    && markdown.Contains("A \\| B\\\\C Next");
        } finally {
            mXparser.unmodifyBuiltinTokens("sin");
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0568() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Prime cache status after a complete or cancelled initialization";
        TestCommonTools.consolePrintTestApiStart(568, testDescr);

        PrimesCache complete = new PrimesCache();
        try {
            mXparser.cancelCurrentCalculation();
            PrimesCache cancelled = new PrimesCache();
            PrimesCache cancelledWithLimit = new PrimesCache(1000);
            testResult = complete.isInitSuccessful() && complete.getCacheStatus() == PrimesCache.CACHING_FINISHED
                    && complete.getNumberOfPrimes() == 664579
                    && !cancelled.isInitSuccessful() && cancelled.getCacheStatus() == PrimesCache.CACHE_EMPTY
                    && cancelled.getNumberOfPrimes() == 0 && cancelled.getMaxNumInCache() == 0
                    && !cancelledWithLimit.isInitSuccessful() && cancelledWithLimit.getCacheStatus() == PrimesCache.CACHE_EMPTY
                    && cancelledWithLimit.getNumberOfPrimes() == 0 && cancelledWithLimit.getMaxNumInCache() == 0;
        } finally {
            mXparser.resetCancelCurrentCalculationFlag();
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0569() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Invalid recursive definitions and negative base case positions";
        TestCommonTools.consolePrintTestApiStart(569, testDescr);

        RecursiveArgument invalid = new RecursiveArgument("invalid definition");
        invalid.addBaseCase(0, 7);
        invalid.resetAllCases();
        RecursiveArgument normal = new RecursiveArgument("fib(n)=fib(n-1)+fib(n-2)");
        normal.addBaseCase(-1, 100);
        normal.addBaseCase(0, 0);
        normal.addBaseCase(1, 1);
        testResult = normal.getArgumentValue(6) == 8;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0570() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Core API handles invalid bounds and nullable input";
        TestCommonTools.consolePrintTestApiStart(570, testDescr);

        Expression absent = new Expression((String)null);
        Expression expression = new Expression("x", new Argument("x", 2));
        expression.setDescription(null);
        Function function = new Function("f(x)=x+1");
        function.setFunction(null);
        int recursionDepth = mXparser.getMaxAllowedRecursionDepth();
        mXparser.setMaxAllowedRecursionDepth(0);
        mXparser.setMaxAllowedRecursionDepth(int.MaxValue);
        testResult = absent.getCopyOfInitialTokens().Count == 0
                && expression.calculate() == 2.0 && function.calculate(2) == 3.0
                && mXparser.getHelp((String)null).Equals(mXparser.getHelp())
                && mXparser.getMaxAllowedRecursionDepth() == recursionDepth
                && "Az".Equals(StringUtils.hexString2AsciiString("417a"))
                && StringUtils.hexString2AsciiString("4").Length == 0
                && StringUtils.hexString2AsciiString("Aq").Length == 0
                && Evaluate.p1evl(2, new double[]{1, 3}, 2) == 9
                && Double.IsNaN(Evaluate.p1evl(2, new double[]{1, 3}, 3))
                && Double.IsNaN(Evaluate.polevl(2, new double[]{1, 3}, 2))
                && Double.IsNaN(MathFunctions.factorial(4294967301.0))
                && Double.IsNaN(MathFunctions.fibonacciNumber(Double.PositiveInfinity));
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0571() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Malformed Base64 reports a failed deserialization";
        TestCommonTools.consolePrintTestApiStart(571, testDescr);

        SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
        try {
            testResult = SerializationUtils.deserializeFromString<Expression>("?") == null
                    && !SerializationUtils.checkLastOperationWasSuccessful();
        } finally {
            SerializationUtils.disableBinarySerialization();
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0572() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Decimal rounding preserves the pre-existing result beyond the scale range";
        TestCommonTools.consolePrintTestApiStart(572, testDescr);

        testResult = MathFunctions.round(1.5, 100000000) == 1.5
                && MathFunctions.round(-1.5, int.MaxValue) == -1.5
                && BitConverter.DoubleToInt64Bits(MathFunctions.round(-0.0, 29)) == long.MinValue
                && MathFunctions.round(-1.25, 1) == -1.3;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0577() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Trapezoid integration validates inputs and stops on a nonfinite sum";
        TestCommonTools.consolePrintTestApiStart(577, testDescr);

        Argument x = new Argument("x", -1);
        Expression finite = new Expression("2", x);
        testResult = Double.IsNaN(Calculus.integralTrapezoid(finite, x, Double.NegativeInfinity, 1, 0, 2))
                && Double.IsNaN(Calculus.integralTrapezoid(finite, x, 0, Double.NaN, 0, 2))
                && Double.IsNaN(Calculus.integralTrapezoid(finite, x, 0, 1, Double.PositiveInfinity, 2))
                && Double.IsNaN(Calculus.integralTrapezoid(finite, x, 0, 1, Double.NaN, 2))
                && Double.IsNaN(Calculus.integralTrapezoid(finite, x, 0, 1, -1, 2))
                && x.getArgumentValue() == -1;
        testResult &= Calculus.integralTrapezoid(finite, x, 0, 1, 0, 2) == 2
                && Calculus.integralTrapezoid(finite, x, 1, 0, 0, 2) == -2
                && Calculus.integralTrapezoid(finite, x, 1, 1, 0, 2) == 0;
        Expression undefined = new Expression("sqrt(-1)", x);
        testResult &= Double.IsNaN(Calculus.integralTrapezoid(undefined, x, 0, 1, 0, 2))
                && x.getArgumentValue() == 0.5;
        Expression overflowing = new Expression("exp(1000)", x);
        testResult &= Calculus.integralTrapezoid(overflowing, x, 0, 1, 0, 2) == Double.PositiveInfinity
                && x.getArgumentValue() == 0.5;
        Expression refined = new Expression("sqrt((x-0.2)*(x-0.3))", x);
        testResult &= Double.IsNaN(Calculus.integralTrapezoid(refined, x, 0, 1, 0, 2))
                && x.getArgumentValue() == 0.25;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0578() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Comparison epsilon accepts only positive finite values";
        TestCommonTools.consolePrintTestApiStart(578, testDescr);

        mXparser.setEpsilon(0.125);
        testResult = mXparser.getEpsilon() == 0.125;
        foreach (double invalid in new double[]{Double.PositiveInfinity, Double.NegativeInfinity, Double.NaN, 0, -1}) {
            mXparser.setEpsilon(invalid);
            testResult &= mXparser.getEpsilon() == 0.125;
        }
        mXparser.setDefaultEpsilon();

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0579() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "An expression can be checked and evaluated after correcting a syntax error";
        TestCommonTools.consolePrintTestApiStart(579, testDescr);

        Expression expression = new Expression("sin(");
        testResult = !expression.checkSyntax();
        expression.setExpressionString("sin(0)+3");
        testResult &= expression.checkSyntax() && expression.calculate() == 3;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0580() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "C# canonical division and invariant help search";
        TestCommonTools.consolePrintTestApiStart(580, testDescr);

        mXparser.enableCanonicalRounding();
        testResult = MathFunctions.div(1e-30, 1e-30) == 1
                && MathFunctions.div(1e-30, -1e-30) == -1
                && Double.IsNaN(MathFunctions.div(1, 0));
        CultureInfo previous = Thread.CurrentThread.CurrentCulture;
        try {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            int expected = mXparser.getKeyWords("key=SIN").Count;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");
            testResult &= expected > 0 && mXparser.getKeyWords("key=SIN").Count == expected;
        } finally {
            Thread.CurrentThread.CurrentCulture = previous;
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0583() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Integer gcd and lcm retain the edge result for the smallest signed long";
        TestCommonTools.consolePrintTestApiStart(583, testDescr);

        long minimum = long.MinValue;
        testResult = NumberTheory.gcd(minimum, 1L) == 1
                && NumberTheory.gcd(1L, minimum) == 1
                && NumberTheory.gcd(minimum, -12L) == 4
                && NumberTheory.gcd(minimum, 0L) == minimum
                && NumberTheory.gcd(minimum, minimum) == minimum
                && NumberTheory.gcd(minimum, minimum, 12L) == 4
                && NumberTheory.lcm(minimum, 0L) == 0
                && NumberTheory.lcm(0L, minimum) == 0
                && NumberTheory.lcm(minimum, minimum) == minimum
                && NumberTheory.lcm(3L, minimum) == minimum
                && NumberTheory.lcm(minimum, 3L, 0L) == 0;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0584() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = true;
        String testDescr = "Iterative sorting retains original positions and statistics results";
        TestCommonTools.consolePrintTestApiStart(584, testDescr);

        int size = 4096;
        double[] input = new double[size];
        for (int i = 0; i < size; i++) input[i] = (i * 257) % size - size / 2;
        double[] sorted = (double[])input.Clone();
        int[] order = NumberTheory.sortAsc(sorted);
        for (int i = 0; i < size; i++)
            testResult &= sorted[i] == i - size / 2 && sorted[i] == input[order[i]];
        testResult &= Statistics.median(input) == -0.5
                && Statistics.mode(new double[]{9, 2, 7, 2, -1}) == 2
                && NumberTheory.numberOfDistValues(new double[]{9, 2, 7, 2, -1}) == 4;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0585() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Numeral formatting bounds unary output and retains digit order";
        TestCommonTools.consolePrintTestApiStart(585, testDescr);

        testResult = NumberTheory.convDecimal2OthBase(-3, 1).Equals("-111")
                && NumberTheory.convDecimal2OthBase(1000001, 1).Equals("NaN")
                && NumberTheory.convDecimal2OthBase(-1000001, 1, 1).Equals("NaN")
                && NumberTheory.convDecimal2OthBase(-6719, 16, 2).Equals("-h.1A3F")
                && NumberTheory.convDecimal2OthBase(85, 2).Equals("1010101");

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0586() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Prime cache rejects oversized ranges and still caches ordinary requests";
        TestCommonTools.consolePrintTestApiStart(586, testDescr);

        PrimesCache excessive = new PrimesCache(100000001);
        PrimesCache ordinary = new PrimesCache(1000);
        testResult = excessive.getCacheStatus() == PrimesCache.CACHE_EMPTY
                && excessive.getMaxNumInCache() == 0 && excessive.getNumberOfPrimes() == 0
                && ordinary.getCacheStatus() == PrimesCache.CACHING_FINISHED
                && ordinary.getMaxNumInCache() == 1000 && ordinary.getNumberOfPrimes() == 168;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0587() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Explicit recursive base cases retain valid sparse indices within the allocation bound";
        TestCommonTools.consolePrintTestApiStart(587, testDescr);

        RecursiveArgument recursive = new RecursiveArgument("r(n)=n+1");
        recursive.addBaseCase(1, 42);
        recursive.addBaseCase(65537, 43);
        recursive.addBaseCase(1000001, 44);
        testResult = recursive.getArgumentValue(1) == 42
                && recursive.getArgumentValue(65537) == 43
                && recursive.getArgumentValue(1000001) == 1000002;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0588() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Numerical loops observe cancellation before taking their next sample";
        TestCommonTools.consolePrintTestApiStart(588, testDescr);

        using (CancelDomain domain = new CancelDomain()) {
            Argument x = new Argument("x", -1);
            Expression f = new Expression("x^2", x);
            mXparser.cancelCalculation(domain.id);
            testResult = NumberTheory.primeFactorsWithCancel(9973L, domain.id).Length == 0
                    && NumberTheory.primeFactorsWithCancel(9973.0, domain.id).Length == 0
                    && Double.IsNaN(SpecialFunctions.incompleteBetaWithCancel(4, 1e-16, 0.5, domain.id))
                    && Double.IsNaN(Calculus.derivativeNthWithCancel(f, 2, x, 0, Calculus.RIGHT_DERIVATIVE, 1e-8, 2, domain.id))
                    && x.getArgumentValue() == -1;
            mXparser.resetCalculationCancellation(domain.id);
            double beta = SpecialFunctions.incompleteBetaWithCancel(4, 1e-16, 0.5, domain.id);
            testResult &= NumberTheory.primeFactorsWithCancel(9973L, domain.id)[0] == 9973
                    && !Double.IsNaN(beta) && !Double.IsInfinity(beta);
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0589() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "A reserved cancellation domain has exactly one successful release";
        TestCommonTools.consolePrintTestApiStart(589, testDescr);

        int id = 15;
        int neighbor = 14;
        Assert.IsTrue(mXparser.reserveCancellationTokenId(id));
        Assert.IsTrue(mXparser.reserveCancellationTokenId(neighbor));
        CancelExecutor pool = new CancelExecutor(2);
        CancelLatch start = new CancelLatch(1);
        try {
            mXparser.cancelCalculation(id);
            mXparser.cancelCalculation(neighbor);
            Func<bool> release = () => {
                cancelAwait(start);
                try {
                    mXparser.releaseCancellationTokenId(id);
                    return true;
                } catch (InvalidOperationException) {
                    return false;
                }
            };
            var first = pool.submit(release);
            var second = pool.submit(release);
            start.countDown();
            testResult = cancelResult(first)
                    != cancelResult(second);
            testResult &= !mXparser.isCalculationCancelled(id) && mXparser.isCalculationCancelled(neighbor)
                    && mXparser.reserveCancellationTokenId(id);
        } finally {
            start.countDown();
            cancelShutdown(pool);
            mXparser.reserveCancellationTokenId(id);
            mXparser.releaseCancellationTokenId(id);
            mXparser.releaseCancellationTokenId(neighbor);
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0590() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Thread-safe expression clones isolate argument values and retain compiled results";
        TestCommonTools.consolePrintTestApiStart(590, testDescr);

        Expression original = new Expression("2*x + 1", new Argument("x", 2));
        testResult = original.calculate() == 5 && original.calculate() == 5;
        Expression copy = original.cloneForThreadSafe();
        CancelExecutor workers = new CancelExecutor(2);
        try {
            var first = workers.submit(() => {
                original.getArgument("x").setArgumentValue(3);
                return original.calculate();
            });
            var second = workers.submit(() => {
                copy.getArgument("x").setArgumentValue(4);
                return copy.calculate();
            });
            testResult &= cancelResult(first) == 7
                    && cancelResult(second) == 9;
        } finally {
            cancelShutdown(workers);
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0592() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Linear definition and numeral validation keep the accepted spellings";
        TestCommonTools.consolePrintTestApiStart(592, testDescr);

        String name = repeatLaTeX("item_", 120);
        testResult = StringUtils.regexMatch(name, ParserSymbol.nameOnlyTokenRegExp)
                && StringUtils.regexMatch("f (x, \u03b2) = 2", ParserSymbol.functionDefStrRegExp)
                && !StringUtils.regexMatch("f (x, \u03b2) = 2", ParserSymbol.function1ArgDefStrRegExp)
                && !StringUtils.regexMatch("f(x,) = 2", ParserSymbol.functionDefStrRegExp)
                && StringUtils.regexMatch("[unit] = 2", ParserSymbol.constUnitgDefStrRegExp)
                && NumberTheory.getNumeralSystemBase("+B36.Zy") == 36
                && NumberTheory.getNumeralSystemBase("-b1.") == 1
                && NumberTheory.getNumeralSystemBase("b02.10") == -1
                && NumberTheory.getNumeralSystemBase("h.") == -1;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0593() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "MathJSON bounds diagnostic paths and LaTeX keeps derivative order text";
        TestCommonTools.consolePrintTestApiStart(593, testDescr);

        MathJSON.Result<Expression> oversized = MathJSON.importExpression("{\"" + repeatLaTeX("k", 4096) + "\":1}");
        String derivative = new Expression("dern(x^3,2,x)").getExpressionAsLaTeX();
        LaTeX.Result<Expression> imported = LaTeX.importExpression(derivative);
        testResult = !oversized.isSuccess() && oversized.getError().getCode().Equals("RESOURCE_LIMIT")
                && oversized.getError().getPath().Length == 0
                && derivative.Contains("d^{2}}{\\mathrm d x^{2}}") && imported.isSuccess();

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0594() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "C# lexer escapes Unicode and uses the existing stderr writer";
        TestCommonTools.consolePrintTestApiStart(594, testDescr);

        using (var input = new System.IO.StringReader("2+2")) {
            var stream = new org.mariuszgromada.math.mxparser.syntaxchecker.SimpleCharStream(input);
            var lexer = new org.mariuszgromada.math.mxparser.syntaxchecker.SyntaxCheckerTokenManager(stream);
            testResult = org.mariuszgromada.math.mxparser.syntaxchecker.TokenMgrError.addEscapes("\u2603") == "\\u2603"
                    && Object.ReferenceEquals(lexer.debugStream, Console.Error) && lexer.getNextToken().image == "2";
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0595() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "C# decimal literals and arithmetic preserve signed overflow and tiny results";
        TestCommonTools.consolePrintTestApiStart(595, testDescr);

        double positive = new Expression("1e400").calculate();
        double negative = new Expression("-1e400").calculate();
        double underflow = new Expression("1e-400").calculate();
        double small = MathFunctions.multiply(1e-30, 2.0);
        double gamma = SpecialFunctions.gamma(1e20);
        testResult = positive == Double.PositiveInfinity && negative == Double.NegativeInfinity
                && underflow == 0.0 && small == 2e-30 && gamma == Double.PositiveInfinity;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult, "positive={0}, negative={1}, underflow={2}, small={3}, gamma={4}",
                positive, negative, underflow, small, gamma);
    }

    [TestMethod]
    public void testApi0596() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = true;
        String testDescr = "Concurrent probability calculations retain valid results";
        TestCommonTools.consolePrintTestApiStart(596, testDescr);

        CancelExecutor workers = new CancelExecutor(4);
        List<System.Threading.Tasks.Task<bool>> results = new List<System.Threading.Tasks.Task<bool>>();
        try {
            for (int i = 0; i < 4; i++) {
                double probability = 0.6 + i * 0.05;
                int degrees = 10 + i;
                results.Add(workers.submit(() => {
                    for (int sample = 0; sample < 1000; sample++) {
                        double normal = ProbabilityDistributions.rndNormal(1, 5);
                        double integer = ProbabilityDistributions.rndInteger(-7, 7);
                        double uniform = ProbabilityDistributions.randomUniformContinuous();
                        if (Double.IsNaN(normal) || Double.IsInfinity(normal) || !(integer >= -7 && integer <= 7)
                                || !(uniform >= 0 && uniform < 1)) return false;
                    }
                    double quantile = ProbabilityDistributions.qntStudentT(probability, degrees);
                    return Math.Abs(ProbabilityDistributions.cdfStudentT(quantile, degrees) - probability) <= 1e-8;
                }));
            }
            foreach (var result in results)
                testResult &= cancelResult(result);
        } finally {
            cancelShutdown(workers);
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0597() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Console reads and prime lookups survive concurrent configuration updates";
        TestCommonTools.consolePrintTestApiStart(597, testDescr);

        PrimesCache previousCache = mXparser.primesCache;
        PrimesCache smallCache = new PrimesCache(1000);
        CancelExecutor workers = new CancelExecutor(2);
        try {
            mXparser.setConsolePrefix(null);
            var publisher = workers.submit(() => {
                for (int i = 0; i < 32; i++) {
                    mXparser.initPrimesCache(smallCache);
                    mXparser.consolePrintln("cache " + i);
                    mXparser.setNoPrimesCache();
                }
                return true;
            });
            var reader = workers.submit(() => {
                for (int i = 0; i < 32; i++) {
                    if (mXparser.getConsoleOutput() == null || !NumberTheory.primeTest(997L)
                            || NumberTheory.primeTest(999L)) return false;
                }
                return true;
            });
            testResult = cancelResult(publisher)
                    && cancelResult(reader)
                    && mXparser.getConsoleOutput().Contains("cache 31");
        } finally {
            cancelShutdown(workers);
            mXparser.initPrimesCache(previousCache);
            mXparser.setDefaultConsolePrefix();
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0604() {
        TestCommonTools.testApiSettingsInit();
        bool testResult;
        String testDescr = "Definition invalidation resumes across deep chains and branches";
        TestCommonTools.consolePrintTestApiStart(604, testDescr);

        Constant source = new Constant("source", 2);
        Argument[] chain = new Argument[5000];
        chain[0] = new Argument("layer0", "source", source);
        for (int i = 1; i < chain.Length; i++)
            chain[i] = new Argument("layer" + i, "1", chain[i - 1]);
        Expression terminal = new Expression("layer4999", chain[4999]);
        Expression branch = new Expression("layer0", chain[0]);
        Expression shared = new Expression("1", chain[4999], chain[0]);
        try {
            testResult = terminal.calculate() == 1 && branch.calculate() == 2 && shared.calculate() == 1;
            mXparser.setMaxAllowedDefinitionRecursionDepth(1);
            source.setConstantName("renamed");
            testResult &= !terminal.getSyntaxStatus() && !branch.getSyntaxStatus() && !shared.getSyntaxStatus()
                    && terminal.calculate() == 1 && double.IsNaN(branch.calculate()) && shared.calculate() == 1;

            mXparser.setDefaultMaxAllowedDefinitionRecursionDepth();
            source.setConstantName("source");
            testResult &= !terminal.getSyntaxStatus() && !shared.getSyntaxStatus()
                    && terminal.calculate() == 1 && branch.calculate() == 2 && shared.calculate() == 1;
            try {
                terminal.cloneForThreadSafe();
                testResult = false;
            } catch (InvalidOperationException ex) {
                testResult &= ex.Message == "Maximum definition recursion depth exceeded while cloning.";
            }
        } finally {
            for (int i = chain.Length - 1; i > 0; i--)
                chain[i].removeArguments(chain[i - 1]);
            mXparser.setDefaultMaxAllowedDefinitionRecursionDepth();
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0605() {
        TestCommonTools.testApiSettingsInit();
        bool testResult;
        String testDescr = "Definition recursion setting bounds cloning and preserves shared clone identity";
        TestCommonTools.consolePrintTestApiStart(605, testDescr);

        Constant source = new Constant("source", 2);
        Argument left = new Argument("left", "source", source);
        Argument right = new Argument("right", "source", source);
        Expression original = new Expression("left+right", left, right);
        try {
            testResult = mXparser.getMaxAllowedDefinitionRecursionDepth() == 128;
            mXparser.setMaxAllowedDefinitionRecursionDepth(3);
            mXparser.setMaxAllowedDefinitionRecursionDepth(0);
            mXparser.setMaxAllowedDefinitionRecursionDepth(129);
            testResult &= mXparser.getMaxAllowedDefinitionRecursionDepth() == 3;
            try {
                original.cloneForThreadSafe();
                testResult = false;
            } catch (InvalidOperationException ex) {
                testResult &= ex.Message == "Maximum definition recursion depth exceeded while cloning.";
            }
            mXparser.setMaxAllowedDefinitionRecursionDepth(4);
            Expression clone = original.cloneForThreadSafe();
            Constant clonedSource = clone.getArgument("left").getConstant("source");
            testResult &= clone.calculate() == 4 && clonedSource != source
                    && clonedSource == clone.getArgument("right").getConstant("source");
            clonedSource.setConstantValue(3);
            testResult &= clone.calculate() == 6 && original.calculate() == 4;
            mXparser.setDefaultOptions();
            testResult &= mXparser.getMaxAllowedDefinitionRecursionDepth() == 128;
        } finally {
            mXparser.setDefaultMaxAllowedDefinitionRecursionDepth();
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0606() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Japanese";
        TestCommonTools.consolePrintTestApiStart(606, testDescr);
        StringResources japanese = StringResources.languageJapanese();
        StringModel.setStringResources(japanese);
        StringResources active = StringModel.getStringResources();
        if (active == japanese && active.USER_LANGUAGE.Equals("日本語")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("定数の定義にエラーは見つかりませんでした。"))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0607() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Japanese";
        TestCommonTools.consolePrintTestApiStart(607, testDescr);
        StringResources japanese = StringResources.bestMatchingLanguage("ja");
        if (japanese.USER_LANGUAGE.Equals("日本語"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0608() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - ja-JP";
        TestCommonTools.consolePrintTestApiStart(608, testDescr);
        StringResources japanese = StringResources.bestMatchingLanguage(new CultureInfo("ja-JP"));
        if (japanese.USER_LANGUAGE.Equals("日本語"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0609() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Japanese help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(609, testDescr);
        mXparser.changeLanguageTo("ja");
        StringResources japanese = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        String densityHelp = mXparser.getHelpAsMarkdownTable("key=pNor");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (japanese.USER_LANGUAGE.Equals("日本語") && help.Contains("キーワード")
                && help.Contains("二引数の逆正接") && constant.getErrorMessage().Contains("定数の定義")
                && densityHelp.Contains("確率密度関数")
                && japanese.FUNCTION_VARIADIC_CONT_POL.Equals("コンティニュアント多項式")
                && japanese.FUNCTION_VARIADIC_ARGMIN.Equals("最初に最小値をとる引数の位置（1 始まり）")
                && japanese.FUNCTION_VARIADIC_ARGMAX.Equals("最初に最大値をとる引数の位置（1 始まり）")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("無効なトークン")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0610() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "Localized help uses the expected mathematical terms and constant diagnostics";
        TestCommonTools.consolePrintTestApiStart(610, testDescr);
        Constant constant = new Constant("c", 2);
        String englishMessage = constant.getErrorMessage();
        String englishSquareRoot = StringModel.getStringResources().FUNCTION_1_ARG_SQRT;
        mXparser.changeLanguageTo("pl");
        StringResources polish = StringModel.getStringResources();
        if (englishMessage.Contains("constant definition") && englishSquareRoot.Equals("Square root")
                && polish.FUNCTION_VARIADIC_CONT_FRAC.Equals("Ułamek łańcuchowy")
                && polish.FUNCTION_VARIADIC_VAR.Equals("Skorygowana wariancja z próby")
                && new Constant("c", 2).getErrorMessage().Contains("definicji stałej"))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [Serializable]
    private sealed class NonSerializableQuote : FunctionExtension {
        // The application service has no supported serialization contract.
        private readonly Object service = new QuoteService();
        private double quantity;

        public int getParametersNumber() { return 1; }
        public void setParameterValue(int parameterIndex, double parameterValue) { quantity = parameterValue; }
        public String getParameterName(int parameterIndex) { return "quantity"; }
        public double calculate() { return quantity + 4; }
        public FunctionExtension clone() { return new NonSerializableQuote(); }
    }

    private sealed class QuoteService { }

    private static String repeatLaTeX(String text, int count) {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < count; i++) result.Append(text);
        return result.ToString();
    }

    private static void checkLaTeXImportFailure<T>(LaTeX.Result<T> result, int length) where T : PrimitiveElement {
        Assert.IsNull(result.getValue());
        LaTeX.Diagnostic error = result.getError();
        Assert.IsNotNull(error);
        Assert.IsTrue(error.getMessage().Length != 0);
        Assert.AreEqual(-1, error.getTokenIndex());
        Assert.IsTrue(error.getOffset() >= 0 && error.getEndOffset() >= error.getOffset() && error.getEndOffset() <= length);
    }


    [TestMethod]
    public void testApi0611() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Russian";
        TestCommonTools.consolePrintTestApiStart(611, testDescr);
        StringResources russian = StringResources.languageRussian();
        StringModel.setStringResources(russian);
        StringResources active = StringModel.getStringResources();
        if (active == russian && active.USER_LANGUAGE.Equals("Русский")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("В определении константы ошибок не обнаружено."))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0612() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Russian";
        TestCommonTools.consolePrintTestApiStart(612, testDescr);
        StringResources russian = StringResources.bestMatchingLanguage("ru");
        if (russian.USER_LANGUAGE.Equals("Русский"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0613() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(CultureInfo) - ru-RU";
        TestCommonTools.consolePrintTestApiStart(613, testDescr);
        StringResources russian = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("ru-RU"));
        if (russian.USER_LANGUAGE.Equals("Русский"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0614() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Russian help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(614, testDescr);
        mXparser.changeLanguageTo("ru");
        StringResources russian = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (russian.USER_LANGUAGE.Equals("Русский") && help.Contains("Ключевое слово")
                && help.Contains("Двухаргументный арктангенс") && constant.getErrorMessage().Contains("определении константы")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("Многочлен-континуант")
                && russian.FUNCTION_VARIADIC_ARGMIN.Equals("Позиция первого минимума (нумерация с 1)")
                && russian.FUNCTION_VARIADIC_ARGMAX.Equals("Позиция первого максимума (нумерация с 1)")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("Недопустимый токен")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }


    [TestMethod]
    public void testApi0615() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Turkish";
        TestCommonTools.consolePrintTestApiStart(615, testDescr);
        StringResources turkish = StringResources.languageTurkish();
        StringModel.setStringResources(turkish);
        StringResources active = StringModel.getStringResources();
        if (active == turkish && active.USER_LANGUAGE.Equals("Türkçe")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("Sabit tanımında hata bulunmadı."))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0616() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Turkish";
        TestCommonTools.consolePrintTestApiStart(616, testDescr);
        StringResources turkish = StringResources.bestMatchingLanguage("tr");
        if (turkish.USER_LANGUAGE.Equals("Türkçe"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0617() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - tr-TR";
        TestCommonTools.consolePrintTestApiStart(617, testDescr);
        StringResources turkish = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("tr-TR"));
        if (turkish.USER_LANGUAGE.Equals("Türkçe"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0618() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Turkish help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(618, testDescr);
        mXparser.changeLanguageTo("tr");
        StringResources turkish = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (turkish.USER_LANGUAGE.Equals("Türkçe") && help.Contains("Anahtar sözcük")
                && help.Contains("İki argümanlı arktanjant") && constant.getErrorMessage().Contains("Sabit tanımında")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("Sürekli kesrin pay polinomu (continuant)")
                && turkish.FUNCTION_VARIADIC_ARGMIN.Equals("En küçük değerin ilk konumu (1'den başlayarak)")
                && turkish.FUNCTION_VARIADIC_ARGMAX.Equals("En büyük değerin ilk konumu (1'den başlayarak)")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("Geçersiz belirteç")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0619() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Korean";
        TestCommonTools.consolePrintTestApiStart(619, testDescr);
        StringResources korean = StringResources.languageKorean();
        StringModel.setStringResources(korean);
        StringResources active = StringModel.getStringResources();
        if (active == korean && active.USER_LANGUAGE.Equals("한국어")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("상수 정의에서 오류가 발견되지 않았습니다."))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0620() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Korean";
        TestCommonTools.consolePrintTestApiStart(620, testDescr);
        StringResources korean = StringResources.bestMatchingLanguage("ko");
        if (korean.USER_LANGUAGE.Equals("한국어"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0621() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - ko-KR";
        TestCommonTools.consolePrintTestApiStart(621, testDescr);
        StringResources korean = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("ko-KR"));
        if (korean.USER_LANGUAGE.Equals("한국어"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0622() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Korean help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(622, testDescr);
        mXparser.changeLanguageTo("ko");
        StringResources korean = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (korean.USER_LANGUAGE.Equals("한국어") && help.Contains("키워드")
                && help.Contains("두 인수의 아크탄젠트") && constant.getErrorMessage().Contains("상수 정의")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("연분수의 분자 다항식(continuant)")
                && korean.FUNCTION_VARIADIC_ARGMIN.Equals("최솟값이 처음 나타나는 인수의 위치(1부터 시작)")
                && korean.FUNCTION_VARIADIC_ARGMAX.Equals("최댓값이 처음 나타나는 인수의 위치(1부터 시작)")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("잘못된 토큰입니다")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0623() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Czech";
        TestCommonTools.consolePrintTestApiStart(623, testDescr);
        StringResources czech = StringResources.languageCzech();
        StringModel.setStringResources(czech);
        StringResources active = StringModel.getStringResources();
        if (active == czech && active.USER_LANGUAGE.Equals("Čeština")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("V definici konstanty nebyly zjištěny žádné chyby."))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0624() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Czech";
        TestCommonTools.consolePrintTestApiStart(624, testDescr);
        StringResources czech = StringResources.bestMatchingLanguage("cs");
        if (czech.USER_LANGUAGE.Equals("Čeština"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0625() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - cs-CZ";
        TestCommonTools.consolePrintTestApiStart(625, testDescr);
        StringResources czech = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("cs-CZ"));
        if (czech.USER_LANGUAGE.Equals("Čeština"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0626() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Czech help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(626, testDescr);
        mXparser.changeLanguageTo("cs");
        StringResources czech = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (czech.USER_LANGUAGE.Equals("Čeština") && help.Contains("Klíčové slovo")
                && help.Contains("Dvouargumentový arkus tangens") && constant.getErrorMessage().Contains("definici konstanty")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("Polynom v čitateli řetězového zlomku (kontinuant)")
                && czech.FUNCTION_VARIADIC_ARGMIN.Equals("Pozice prvního výskytu minima (číslováno od 1)")
                && czech.FUNCTION_VARIADIC_ARGMAX.Equals("Pozice prvního výskytu maxima (číslováno od 1)")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("Neplatný token")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0627() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Ukrainian";
        TestCommonTools.consolePrintTestApiStart(627, testDescr);
        StringResources ukrainian = StringResources.languageUkrainian();
        StringModel.setStringResources(ukrainian);
        StringResources active = StringModel.getStringResources();
        if (active == ukrainian && active.USER_LANGUAGE.Equals("Українська")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("У визначенні сталої помилок не виявлено."))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0628() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Ukrainian";
        TestCommonTools.consolePrintTestApiStart(628, testDescr);
        StringResources ukrainian = StringResources.bestMatchingLanguage("uk");
        if (ukrainian.USER_LANGUAGE.Equals("Українська"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0629() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - uk-UA";
        TestCommonTools.consolePrintTestApiStart(629, testDescr);
        StringResources ukrainian = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("uk-UA"));
        if (ukrainian.USER_LANGUAGE.Equals("Українська"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0630() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Ukrainian help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(630, testDescr);
        mXparser.changeLanguageTo("uk");
        StringResources ukrainian = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (ukrainian.USER_LANGUAGE.Equals("Українська") && help.Contains("Ключове слово")
                && help.Contains("Арктангенс двох аргументів") && constant.getErrorMessage().Contains("визначенні сталої")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("Многочлен у чисельнику ланцюгового дробу (континуант)")
                && ukrainian.FUNCTION_VARIADIC_ARGMIN.Equals("Позиція першого входження мінімуму (нумерація від 1)")
                && ukrainian.FUNCTION_VARIADIC_ARGMAX.Equals("Позиція першого входження максимуму (нумерація від 1)")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("Неприпустимий токен")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0631() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Arabic";
        TestCommonTools.consolePrintTestApiStart(631, testDescr);
        StringResources arabic = StringResources.languageArabic();
        StringModel.setStringResources(arabic);
        StringResources active = StringModel.getStringResources();
        if (active == arabic && active.USER_LANGUAGE.Equals("العربية")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("لم تُكتشف أخطاء في تعريف الثابت."))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0632() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Arabic";
        TestCommonTools.consolePrintTestApiStart(632, testDescr);
        StringResources arabic = StringResources.bestMatchingLanguage("ar");
        if (arabic.USER_LANGUAGE.Equals("العربية"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0633() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - ar-SA";
        TestCommonTools.consolePrintTestApiStart(633, testDescr);
        StringResources arabic = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("ar-SA"));
        if (arabic.USER_LANGUAGE.Equals("العربية"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0634() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Arabic help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(634, testDescr);
        mXparser.changeLanguageTo("ar");
        StringResources arabic = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (arabic.USER_LANGUAGE.Equals("العربية") && help.Contains("الكلمة المفتاحية")
                && help.Contains("قوس الظل بوسيطين") && constant.getErrorMessage().Contains("تعريف الثابت")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("كثير الحدود في بسط الكسر المستمر (continuant)")
                && arabic.FUNCTION_VARIADIC_ARGMIN.Equals("موضع أول ظهور لأصغر قيمة (يبدأ الترقيم من 1)")
                && arabic.FUNCTION_VARIADIC_ARGMAX.Equals("موضع أول ظهور لأكبر قيمة (يبدأ الترقيم من 1)")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("وحدة معجمية غير صالحة")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0635() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Dutch";
        TestCommonTools.consolePrintTestApiStart(635, testDescr);
        StringResources dutch = StringResources.languageDutch();
        StringModel.setStringResources(dutch);
        StringResources active = StringModel.getStringResources();
        if (active == dutch && active.USER_LANGUAGE.Equals("Nederlands")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("Geen fouten gevonden in de definitie van de constante."))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0636() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Dutch";
        TestCommonTools.consolePrintTestApiStart(636, testDescr);
        StringResources dutch = StringResources.bestMatchingLanguage("nl");
        if (dutch.USER_LANGUAGE.Equals("Nederlands"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0637() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - nl-NL and nl-BE";
        TestCommonTools.consolePrintTestApiStart(637, testDescr);
        StringResources netherlandsDutch = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("nl-NL"));
        StringResources belgianDutch = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("nl-BE"));
        if (netherlandsDutch.USER_LANGUAGE.Equals("Nederlands")
                && belgianDutch.USER_LANGUAGE.Equals("Nederlands"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0638() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Dutch help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(638, testDescr);
        mXparser.changeLanguageTo("nl");
        StringResources dutch = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (dutch.USER_LANGUAGE.Equals("Nederlands") && help.Contains("Trefwoord")
                && help.Contains("Arctangens met twee argumenten") && constant.getErrorMessage().Contains("definitie van de constante")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("Polynoom in de teller van een kettingbreuk (continuant)")
                && dutch.FUNCTION_VARIADIC_ARGMIN.Equals("Positie van het eerste voorkomen van het minimum (geteld vanaf 1)")
                && dutch.FUNCTION_VARIADIC_ARGMAX.Equals("Positie van het eerste voorkomen van het maximum (geteld vanaf 1)")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("Ongeldig token")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0639() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Indonesian";
        TestCommonTools.consolePrintTestApiStart(639, testDescr);
        StringResources indonesian = StringResources.languageIndonesian();
        StringModel.setStringResources(indonesian);
        StringResources active = StringModel.getStringResources();
        if (active == indonesian && active.USER_LANGUAGE.Equals("Bahasa Indonesia")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("Tidak ditemukan kesalahan pada definisi konstanta."))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0640() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - id and legacy in";
        TestCommonTools.consolePrintTestApiStart(640, testDescr);
        StringResources indonesian = StringResources.bestMatchingLanguage("id");
        StringResources legacy = StringResources.bestMatchingLanguage("in");
        if (indonesian.USER_LANGUAGE.Equals("Bahasa Indonesia")
                && legacy.USER_LANGUAGE.Equals("Bahasa Indonesia"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0641() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - id-ID";
        TestCommonTools.consolePrintTestApiStart(641, testDescr);
        StringResources indonesian = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("id-ID"));
        if (indonesian.USER_LANGUAGE.Equals("Bahasa Indonesia"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0642() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Indonesian help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(642, testDescr);
        mXparser.changeLanguageTo("id");
        StringResources indonesian = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (indonesian.USER_LANGUAGE.Equals("Bahasa Indonesia") && help.Contains("Kata kunci")
                && help.Contains("Arkus tangen dua argumen") && constant.getErrorMessage().Contains("definisi konstanta")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("Polinomial pembilang pecahan berlanjut (continuant)")
                && indonesian.FUNCTION_VARIADIC_ARGMIN.Equals("Posisi kemunculan pertama nilai minimum (dihitung dari 1)")
                && indonesian.FUNCTION_VARIADIC_ARGMAX.Equals("Posisi kemunculan pertama nilai maksimum (dihitung dari 1)")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("Token tidak valid")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0643() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Vietnamese";
        TestCommonTools.consolePrintTestApiStart(643, testDescr);
        StringResources vietnamese = StringResources.languageVietnamese();
        StringModel.setStringResources(vietnamese);
        StringResources active = StringModel.getStringResources();
        if (active == vietnamese && active.USER_LANGUAGE.Equals("Tiếng Việt")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("Không phát hiện lỗi trong định nghĩa hằng số."))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0644() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Vietnamese";
        TestCommonTools.consolePrintTestApiStart(644, testDescr);
        StringResources vietnamese = StringResources.bestMatchingLanguage("vi");
        if (vietnamese.USER_LANGUAGE.Equals("Tiếng Việt"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0645() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - vi-VN";
        TestCommonTools.consolePrintTestApiStart(645, testDescr);
        StringResources vietnamese = StringResources.bestMatchingLanguage(CultureInfo.GetCultureInfo("vi-VN"));
        if (vietnamese.USER_LANGUAGE.Equals("Tiếng Việt"))
            testResult = true;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0646() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Vietnamese help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(646, testDescr);
        mXparser.changeLanguageTo("vi");
        StringResources vietnamese = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (vietnamese.USER_LANGUAGE.Equals("Tiếng Việt") && help.Contains("Từ khóa")
                && help.Contains("Hàm arctan hai đối số") && constant.getErrorMessage().Contains("định nghĩa hằng số")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("Đa thức tử số của liên phân số (continuant)")
                && vietnamese.FUNCTION_VARIADIC_ARGMIN.Equals("Vị trí xuất hiện đầu tiên của giá trị nhỏ nhất (đếm từ 1)")
                && vietnamese.FUNCTION_VARIADIC_ARGMAX.Equals("Vị trí xuất hiện đầu tiên của giá trị lớn nhất (đếm từ 1)")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("Token không hợp lệ")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0647() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - Traditional Chinese";
        TestCommonTools.consolePrintTestApiStart(647, testDescr);
        StringResources traditional = StringResources.languageChineseTraditional();
        StringModel.setStringResources(traditional);
        StringResources active = StringModel.getStringResources();
        if (active == traditional && active.USER_LANGUAGE.Equals("繁體中文")
                && active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION.Equals("常數定義未發現錯誤。"))
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0648() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(String) - Chinese scripts and regions";
        TestCommonTools.consolePrintTestApiStart(648, testDescr);
        String[] languageCodes = {"zh", "zh-Hans", "zh-Hant", "zh-hant", "zh-TW", "zh-HK", "zh-MO",
                "zh-CN", "zh-SG", "zh-Hans-HK", "zh-Hant-CN", "zh-Unknown"};
        String simplified = StringResources.languageChinese().USER_LANGUAGE;
        String traditional = "繁體中文";
        String[] expected = {simplified, simplified, traditional, traditional, traditional, traditional, traditional,
                simplified, simplified, simplified, traditional, "English"};
        testResult = true;
        for (int i = 0; i < languageCodes.Length; i++) {
            if (!StringResources.bestMatchingLanguage(languageCodes[i]).USER_LANGUAGE.Equals(expected[i])) {
                testResult = false;
                break;
            }
        }
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0649() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "StringResources - BestMatchingLanguage(Locale) - Chinese scripts and regions";
        TestCommonTools.consolePrintTestApiStart(649, testDescr);
        String[] languageTags = {"zh", "zh-TW", "zh-HK", "zh-MO", "zh-CN", "zh-SG", "zh-Hans-HK", "zh-Hant-CN", "zh-US"};
        String simplified = StringResources.languageChinese().USER_LANGUAGE;
        String traditional = "繁體中文";
        String[] expected = {simplified, traditional, traditional, traditional, simplified, simplified, simplified,
                traditional, simplified};
        testResult = true;
        for (int i = 0; i < languageTags.Length; i++) {
            CultureInfo locale = CultureInfo.GetCultureInfo(languageTags[i]);
            if (!StringResources.bestMatchingLanguage(locale).USER_LANGUAGE.Equals(expected[i])) {
                testResult = false;
                break;
            }
        }
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0650() {
        TestCommonTools.testApiSettingsInit();
        bool testResult = false;
        String testDescr = "mXparser - changeLanguageTo(String) - Traditional Chinese help and diagnostics";
        TestCommonTools.consolePrintTestApiStart(650, testDescr);
        mXparser.changeLanguageTo("zh-Hant");
        StringResources traditional = StringModel.getStringResources();
        String help = mXparser.getHelpAsHtmlTable("atan2");
        Constant constant = new Constant("c", 2);
        Expression malformed = new Expression("unknownName+1");
        if (traditional.USER_LANGUAGE.Equals("繁體中文") && help.Contains("關鍵字")
                && help.Contains("雙引數反正切函數") && constant.getErrorMessage().Contains("常數定義未發現錯誤")
                && mXparser.getHelpAsMarkdownTable("ConPol").Contains("連分數的分子多項式（continuant）")
                && traditional.FUNCTION_VARIADIC_ARGMIN.Equals("最小值首次出現的位置（從 1 起算）")
                && traditional.FUNCTION_VARIADIC_ARGMAX.Equals("最大值首次出現的位置（從 1 起算）")
                && !malformed.checkSyntax() && malformed.getErrorMessage().Contains("詞元無效。")
                && new Expression("2+3").calculate() == 5.0)
            testResult = true;
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0651() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "mXparser - original translations preserve mathematical meaning in composed help";
        TestCommonTools.consolePrintTestApiStart(651, testDescr);
        mXparser.changeLanguageTo("fr");
        String booleanHelp = mXparser.getHelpAsMarkdownTable("key=[false]");
        mXparser.changeLanguageTo("pl");
        String prefixHelp = mXparser.getHelpAsMarkdownTable("key=[T]");
        String zettaHelp = mXparser.getHelpAsMarkdownTable("key=[Z]");
        CalcStepsRegister steps = new CalcStepsRegister();
        new Expression("2+3").calculate(steps);
        String stepReport = steps.ToString();
        mXparser.changeLanguageTo("en");
        String densityHelp = mXparser.getHelpAsMarkdownTable("key=pNor");
        bool testResult = booleanHelp.Contains("Booléen Faux représenté par 0")
                && prefixHelp.Contains("Bilion / Tera") && prefixHelp.Contains("10¹²")
                && zettaHelp.Contains("Tryliard / Zetta") && zettaHelp.Contains("10²¹")
                && stepReport.StartsWith("Rejestr kroków obliczeń: Wyrażenie 2+3", StringComparison.Ordinal)
                && densityHelp.Contains("Probability density function");
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0652() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "StringResources and mXparser select translations for language tags";
        TestCommonTools.consolePrintTestApiStart(652, testDescr);
        String spanish = StringResources.languageSpanish().USER_LANGUAGE;
        String polish = StringResources.languagePolish().USER_LANGUAGE;
        String german = StringResources.languageGerman().USER_LANGUAGE;
        String simplified = StringResources.languageChinese().USER_LANGUAGE;
        String traditional = StringResources.languageChineseTraditional().USER_LANGUAGE;
        String ukrainian = StringResources.languageUkrainian().USER_LANGUAGE;
        String[] tags = {"es-419", "ES_419", "pl-Latn-PL", "de-DE-u-co-phonebk", "zh_Hant_CN", "zh-Hans-HK",
                "zh-US", "zh-Unknown", "UK-UA", "UK", "xx-DE", "es--419", "es-419,fr"};
        String[] expected = {spanish, spanish, polish, german, traditional, simplified,
                simplified, "English", ukrainian, "English", "English", "English", "English"};
        bool testResult = true;
        for (int i = 0; i < tags.Length; i++) {
            if (!StringResources.bestMatchingLanguage(tags[i]).USER_LANGUAGE.Equals(expected[i])) {
                testResult = false;
                break;
            }
        }
        mXparser.changeLanguageTo("es-419");
        testResult = testResult && StringModel.getStringResources().USER_LANGUAGE.Equals(spanish);
        StringModel.setDefaultStringResources();
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0653() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "mXparser - explicit language selection reads the current locale";
        TestCommonTools.consolePrintTestApiStart(653, testDescr);
        CultureInfo previous = Thread.CurrentThread.CurrentCulture;
        mXparser.disableSelectBestMatchingLanguage();
        bool testResult;
        try {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("es-419");
            mXparser.changeLanguageToBestMatching();
            String spanish = StringModel.getStringResources().USER_LANGUAGE;
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("zh-Hant-HK");
            mXparser.changeLanguageToBestMatching();
            String traditional = StringModel.getStringResources().USER_LANGUAGE;
            testResult = spanish.Equals(StringResources.languageSpanish().USER_LANGUAGE)
                    && traditional.Equals(StringResources.languageChineseTraditional().USER_LANGUAGE)
                    && !mXparser.checkIfSelectBestMatchingLanguage();
        } finally {
            Thread.CurrentThread.CurrentCulture = previous;
            StringModel.setDefaultStringResources();
        }
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0654() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Expression keywords exclude unnamed definitions without shifting valid definitions";
        TestCommonTools.consolePrintTestApiStart(654, testDescr);

        Expression expression = new Expression("freeValue+baseValue+doubleIt(4)",
                new Argument("", 0), new Argument("freeValue", 2),
                new Constant("", 0), new Constant("baseValue", 3),
                new Function("", "t", "t"), new Function("doubleIt", "2*t", "t"));
        bool testResult = true;
        foreach (KeyWord keyword in expression.getKeyWords())
            testResult &= keyword.wordString.Length != 0;
        testResult = testResult && expression.checkSyntax() && expression.calculate() == 13;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0655() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Long canonical powers observe the evaluation work limit and cancellation";
        TestCommonTools.consolePrintTestApiStart(655, testDescr);

        int previousWork = mXparser.getMaxAllowedEvaluationWork();
        bool testResult;
        try {
            mXparser.enableCanonicalRounding();
            Expression prepared = new Expression("1.01^600");
            double expected = prepared.calculate();
            String exhausted = StringModel.getStringResources().EVALUATION_WORK_LIMIT_EXCEEDED;

            mXparser.setMaxAllowedEvaluationWork(256);
            Expression fresh = new Expression("1.01^600");
            testResult = !Double.IsNaN(expected)
                    && Double.IsNaN(fresh.calculate()) && fresh.getErrorMessage().Contains(exhausted)
                    && Double.IsNaN(prepared.calculate()) && prepared.getErrorMessage().Contains(exhausted)
                    && Double.IsNaN(MathFunctions.power(1.01, 600));

            mXparser.setMaxAllowedEvaluationWork(previousWork);
            testResult = testResult && prepared.calculate() == expected;
            mXparser.cancelCurrentCalculation();
            testResult = testResult && Double.IsNaN(MathFunctions.power(1.01, 600));
        } finally {
            mXparser.resetCancelCurrentCalculationFlag();
            mXparser.setMaxAllowedEvaluationWork(previousWork);
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0656() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "LaTeX import preserves equality after a factorial";
        TestCommonTools.consolePrintTestApiStart(656, testDescr);

        Expression nestedFactorial = latexImport("2+3! = 10");
        Expression directFactorial = latexImport("3! = 6");
        Expression plainEquality = latexImport("2+3 = 5");
        bool testResult = nestedFactorial.calculate() == 0
                && directFactorial.calculate() == 1 && plainEquality.calculate() == 1;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0657() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Localized number help leaves identifier parsing independent of language";
        TestCommonTools.consolePrintTestApiStart(657, testDescr);

        bool testResult;
        mXparser.changeLanguageTo("de");
        try {
            Argument argument = new Argument("basisZahlenliteral = 3");
            testResult = "basisZahlenliteral".Equals(argument.getArgumentName())
                    && argument.getArgumentValue() == 3
                    && new Expression("basisZahlenliteral+2.5", argument).calculate() == 5.5
                    && mXparser.getHelpAsMarkdownTable("key=Zahlenliteral").Contains("Zahlenliteral");
        } finally {
            StringModel.setDefaultStringResources();
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0659() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Variadic parameter indices are checked before indexing";
        TestCommonTools.consolePrintTestApiStart(659, testDescr);

        Function last = new Function("pickLast(...) = par(-1)");
        Function outside = new Function("outside(...) = par(-2147483648)");
        bool testResult = last.calculate(4, 8) == 8
                && Double.IsNaN(outside.calculate(4, 8))
                && !outside.getErrorMessage().Contains(StringModel.getStringResources().EXCEPTION);

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0660() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "MathJSON escapes object keys in nested diagnostic paths";
        TestCommonTools.consolePrintTestApiStart(660, testDescr);

        MathJSON.Result<Expression> rejected = MathJSON.importExpression("{\"part/~\":[2,]}");
        MathJSON.Diagnostic error = rejected.getError();
        bool testResult = mathJsonError(rejected, "INVALID_JSON")
                && "/part~1~0/1".Equals(error.getPath()) && error.getOffset() == 13;

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0661() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "A long flat MathJSON sum round-trips";
        TestCommonTools.consolePrintTestApiStart(661, testDescr);

        StringBuilder text = new StringBuilder("1");
        for (int i = 1; i < 2800; i++) text.Append("+1");
        MathJSON.Result<String> exported = MathJSON.exportExpressionWithDiagnostics(new Expression(text.ToString()));
        MathJSON.Result<Expression> imported = exported.isSuccess() ? MathJSON.importExpression(exported.getValue()) : null;
        bool testResult = imported != null && imported.isSuccess()
                && imported.getValue().calculate() == 2800
                && exported.getValue().Equals(MathJSON.exportExpressionWithDiagnostics(imported.getValue()).getValue());

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0662() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Long expressions use the work limit before grammar checking";
        TestCommonTools.consolePrintTestApiStart(662, testDescr);

        StringBuilder text = new StringBuilder("1");
        for (int i = 0; i < 160; i++) text.Append("+1");
        int previousWork = mXparser.getMaxAllowedEvaluationWork();
        bool testResult;
        try {
            mXparser.setMaxAllowedEvaluationWork(256);
            Expression incomplete = new Expression(text + "+(");
            testResult = !incomplete.checkSyntax() && incomplete.getErrorMessage().Contains(
                    StringModel.getStringResources().EVALUATION_WORK_LIMIT_EXCEEDED);
        } finally {
            mXparser.setMaxAllowedEvaluationWork(previousWork);
        }
        testResult = testResult && new Expression(text.ToString()).calculate() == 161;
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0664() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Hypergeometric series converges for positive arguments inside the unit disk";
        TestCommonTools.consolePrintTestApiStart(664, testDescr);
        bool testResult = true;
        foreach (double z in new double[]{-0.75, 0.25, 0.5, 0.75}) {
            // 2F1(1,1;2;z) = -ln(1-z)/z.
            double expected = -Math.Log(1 - z) / z;
            foreach (int iterations in new int[]{60, 160}) {
                double tolerance = iterations == 60 ? 1e-8 : 1e-12;
                double actual = SpecialFunctions.hypergeometricF(1, 1, 2, z, iterations, 1e-14);
                if (!(Math.Abs(actual - expected) <= tolerance)) {
                    mXparser.consolePrintln("z=" + z + ", iterations=" + iterations
                            + ", expected=" + expected + ", actual=" + actual);
                    testResult = false;
                }
            }
        }
        // For b=30.5, 2F1(1,b;2;z) = ((1-z)^(1-b)-1)/((b-1)*z).
        foreach (double z in new double[]{0.5, 0.6, 0.7}) {
            double expected = (Math.Pow(1 - z, -29.5) - 1) / (29.5 * z);
            double actual = SpecialFunctions.hypergeometricF(1, 30.5, 2, z, 60, 1e-14);
            if (!(Math.Abs(actual - expected) <= 1e-10 * Math.Abs(expected))) {
                mXparser.consolePrintln("b=30.5, z=" + z + ", expected=" + expected + ", actual=" + actual);
                testResult = false;
            }
        }
        // At z=3/4, 2F1(1,3/2;2;z) = 2*((1-z)^(-1/2)-1)/z = 8/3.
        foreach (int iterations in new int[]{60, 160}) {
            double expected = 8.0 / 3;
            double tolerance = iterations == 60 ? 1e-8 : 1e-12;
            double actual = SpecialFunctions.hypergeometricF(1, 1.5, 2, 0.75, iterations, 1e-14);
            if (!(Math.Abs(actual - expected) <= tolerance)) {
                mXparser.consolePrintln("b=1.5, z=0.75, iterations=" + iterations
                        + ", expected=" + expected + ", actual=" + actual);
                testResult = false;
            }
        }
        // Large b outside the new branch must keep the accuracy of the positive Pfaff terms.
        double largeBReference = (Math.Pow(2, 59.5) - 1) / (59.5 / 2);
        double largeBValue = SpecialFunctions.hypergeometricF(1, 60.5, 2, 0.5, 60, 1e-14);
        if (!(Math.Abs(largeBValue - largeBReference) <= 1e-12 * Math.Abs(largeBReference))) {
            mXparser.consolePrintln("b=60.5, z=0.5, expected=" + largeBReference + ", actual=" + largeBValue);
            testResult = false;
        }
        // A short terminating Pfaff series stays accurate near 1 with the same iteration limit.
        double nearOne = 0.99;
        double distance = 1 - nearOne;
        double[] expectedTerminating = {1 / distance, (1 - nearOne / 2) / (distance * distance), 1 - 3 * nearOne + 2 * nearOne * nearOne};
        double[][] parameters = {new double[]{1, 2}, new double[]{1, 3}, new double[]{-2, 3}};
        for (int i = 0; i < parameters.Length; i++) {
            double a = parameters[i][0];
            double b = parameters[i][1];
            double actual = SpecialFunctions.hypergeometricF(a, b, 2, nearOne, 60, 1e-14);
            if (!(Math.Abs(actual - expectedTerminating[i]) <= 1e-12 * Math.Max(1, Math.Abs(expectedTerminating[i])))) {
                mXparser.consolePrintln("a=" + a + ", b=" + b + ", z=" + nearOne
                        + ", expected=" + expectedTerminating[i] + ", actual=" + actual);
                testResult = false;
            }
        }
        mXparser.cancelCurrentCalculation();
        double cancelled = SpecialFunctions.hypergeometricF(1, 1, 2, 0.75, 60, 1e-14);
        mXparser.resetCancelCurrentCalculationFlag();
        testResult &= Double.IsNaN(cancelled);
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0665() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Hypergeometric Euler exponent retains the small difference in either argument order";
        TestCommonTools.consolePrintTestApiStart(665, testDescr);
        double c = 1e16;
        // The exact value lies in [64 - 1152/c, 64]. Allow finite-series and rounding error.
        double first = SpecialFunctions.hypergeometricF(3, c - 2, c, 0.75, 220, 1e-14);
        double second = SpecialFunctions.hypergeometricF(c - 2, 3, c, 0.75, 220, 1e-14);
        bool testResult = Math.Abs(first - 64) <= 1e-12 && Math.Abs(second - 64) <= 1e-12;
        mXparser.consolePrintln("Expected approximately 64 in both orders, got " + first + " and " + second);
        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

    [TestMethod]
    public void testApi0666() {
        TestCommonTools.testApiSettingsInit();
        String testDescr = "Prime cache flags across byte and sieve block boundaries";
        TestCommonTools.consolePrintTestApiStart(666, testDescr);

        bool testResult = true;
        PrimesCache previousCache = mXparser.primesCache;
        try {
            foreach (int limit in new int[]{7, 8, 63, 64, 65553}) {
                PrimesCache cache = new PrimesCache(limit);
                testResult &= cache.isInitSuccessful() && cache.getCacheStatus() == PrimesCache.CACHING_FINISHED
                        && cache.getMaxNumInCache() == limit
                        && cache.primeTest(-1) == PrimesCache.IS_NOT_PRIME
                        && cache.primeTest(limit + 1) == PrimesCache.NOT_IN_CACHE;
                int expectedCount = 0;
                for (int n = 0; n <= limit; n++) {
                    bool prime = n >= 2;
                    for (int divisor = 2; prime && divisor * divisor <= n; divisor++)
                        prime = n % divisor != 0;
                    if (prime) expectedCount++;
                    testResult &= cache.primeTest(n) == (prime ? PrimesCache.IS_PRIME : PrimesCache.IS_NOT_PRIME);
                }
                testResult &= cache.getNumberOfPrimes() == expectedCount;
                if (limit == 65553) {
                    mXparser.initPrimesCache(cache);
                    testResult &= NumberTheory.primeTest(65537L) && !NumberTheory.primeTest(4295098369L);
                }
            }
        } finally {
            mXparser.initPrimesCache(previousCache);
        }

        TestCommonTools.consolePrintTestApiEnd(testResult);
        Assert.IsTrue(testResult);
    }

}
}
