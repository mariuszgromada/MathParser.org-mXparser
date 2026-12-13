/*
 * @(#)SyntaxTest.java        6.2.0    2026-11-29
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
package org.mariuszgromada.math.mxparser.test;

import org.junit.jupiter.api.Assertions;
import org.junit.jupiter.api.Test;
import org.mariuszgromada.math.mxparser.*;
/**
 * Unit tests covering syntax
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
public final class SyntaxTest {
    @Test
    public void testSyn0000() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "";
        TestCommonTools.consolePrintTestSynStart(0, expStr);
        Argument x = new Argument("x");
        Expression e = new Expression(expStr, x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0001() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1++";
        TestCommonTools.consolePrintTestSynStart(1, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0002() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1+1-";
        TestCommonTools.consolePrintTestSynStart(2, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0003() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "+-1";
        TestCommonTools.consolePrintTestSynStart(3, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0004() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1-(2))";
        TestCommonTools.consolePrintTestSynStart(4, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0005() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1id";
        TestCommonTools.consolePrintTestSynStart(5, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0006() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(6, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0007() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(7, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0008() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin";
        TestCommonTools.consolePrintTestSynStart(8, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0009() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin()";
        TestCommonTools.consolePrintTestSynStart(9, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0010() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "cos(1,2)";
        TestCommonTools.consolePrintTestSynStart(10, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0011() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "log";
        TestCommonTools.consolePrintTestSynStart(11, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0012() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "log()";
        TestCommonTools.consolePrintTestSynStart(12, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0013() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "log(1)";
        TestCommonTools.consolePrintTestSynStart(13, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0014() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "log(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(14, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0015() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "if";
        TestCommonTools.consolePrintTestSynStart(15, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0016() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "if()";
        TestCommonTools.consolePrintTestSynStart(16, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0017() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "if(1)";
        TestCommonTools.consolePrintTestSynStart(17, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0018() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "if(1,2)";
        TestCommonTools.consolePrintTestSynStart(18, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0019() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "if(1,2,3,4)";
        TestCommonTools.consolePrintTestSynStart(19, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0020() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "pi()";
        TestCommonTools.consolePrintTestSynStart(20, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0021() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "pi(1)";
        TestCommonTools.consolePrintTestSynStart(21, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0022() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[K*]()";
        TestCommonTools.consolePrintTestSynStart(22, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0023() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[K*](12)";
        TestCommonTools.consolePrintTestSynStart(23, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0024() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "min";
        TestCommonTools.consolePrintTestSynStart(24, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0025() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "min()";
        TestCommonTools.consolePrintTestSynStart(25, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0026() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "max";
        TestCommonTools.consolePrintTestSynStart(26, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0027() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "max()";
        TestCommonTools.consolePrintTestSynStart(27, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0028() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "iff";
        TestCommonTools.consolePrintTestSynStart(28, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0029() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "iff()";
        TestCommonTools.consolePrintTestSynStart(29, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0030() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "iff(1)";
        TestCommonTools.consolePrintTestSynStart(30, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0031() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "iff(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(31, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0032() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "iff(1,2,3,4,5)";
        TestCommonTools.consolePrintTestSynStart(32, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0033() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum";
        TestCommonTools.consolePrintTestSynStart(33, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0034() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum()";
        TestCommonTools.consolePrintTestSynStart(34, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0035() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(1)";
        TestCommonTools.consolePrintTestSynStart(35, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0036() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(1,2)";
        TestCommonTools.consolePrintTestSynStart(36, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0037() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(37, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0038() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(1,2,3,4,5,6)";
        TestCommonTools.consolePrintTestSynStart(38, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0039() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod()";
        TestCommonTools.consolePrintTestSynStart(39, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0040() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod(1)";
        TestCommonTools.consolePrintTestSynStart(40, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0041() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod(1,2)";
        TestCommonTools.consolePrintTestSynStart(41, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0042() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(42, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0043() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod(1,2,3,4,5,6)";
        TestCommonTools.consolePrintTestSynStart(43, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0044() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(1,2,3,4)";
        TestCommonTools.consolePrintTestSynStart(44, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0045() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(a*b,2,3,4)";
        TestCommonTools.consolePrintTestSynStart(45, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0046() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i,1,a,4)";
        TestCommonTools.consolePrintTestSynStart(46, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0047() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod(1,2,3,4)";
        TestCommonTools.consolePrintTestSynStart(47, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0048() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod(a*b,2,3,4)";
        TestCommonTools.consolePrintTestSynStart(48, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0049() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod(i,1,a,4)";
        TestCommonTools.consolePrintTestSynStart(49, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0050() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "int";
        TestCommonTools.consolePrintTestSynStart(50, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0051() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "int()";
        TestCommonTools.consolePrintTestSynStart(51, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0052() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "int(1)";
        TestCommonTools.consolePrintTestSynStart(52, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0053() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "int(1,2)";
        TestCommonTools.consolePrintTestSynStart(53, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0054() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "int(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(54, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0055() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "int(1,2,3,4,5)";
        TestCommonTools.consolePrintTestSynStart(55, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0056() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        Argument x = new Argument("x", 5);
        String expStr = "int(,2,3,4)";
        TestCommonTools.consolePrintTestSynStart(56, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0057() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "int(1,2,0,1)";
        TestCommonTools.consolePrintTestSynStart(57, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0058() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der";
        TestCommonTools.consolePrintTestSynStart(58, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0059() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der()";
        TestCommonTools.consolePrintTestSynStart(59, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0060() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der(1)";
        TestCommonTools.consolePrintTestSynStart(60, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0061() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(61, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0062() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der(1,2,3,4,5)";
        TestCommonTools.consolePrintTestSynStart(62, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0063() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der(1,2)";
        TestCommonTools.consolePrintTestSynStart(63, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0064() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der+";
        TestCommonTools.consolePrintTestSynStart(64, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0065() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der+()";
        TestCommonTools.consolePrintTestSynStart(65, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0066() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der+(1)";
        TestCommonTools.consolePrintTestSynStart(66, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0067() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der+(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(67, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0068() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der+(1,2,3,4,5)";
        TestCommonTools.consolePrintTestSynStart(68, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0069() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der+(1,2)";
        TestCommonTools.consolePrintTestSynStart(69, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0070() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der-";
        TestCommonTools.consolePrintTestSynStart(70, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0071() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der-()";
        TestCommonTools.consolePrintTestSynStart(71, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0072() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der-(1)";
        TestCommonTools.consolePrintTestSynStart(72, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0073() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der-(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(73, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0074() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der-(1,2,3,4,5)";
        TestCommonTools.consolePrintTestSynStart(74, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0075() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der-(1,2)";
        TestCommonTools.consolePrintTestSynStart(75, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0076() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "diff";
        TestCommonTools.consolePrintTestSynStart(76, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0077() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "diff()";
        TestCommonTools.consolePrintTestSynStart(77, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0078() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "diff(1)";
        TestCommonTools.consolePrintTestSynStart(78, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0079() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "diff(1,2,3,4)";
        TestCommonTools.consolePrintTestSynStart(79, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0080() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "diff(1,2)";
        TestCommonTools.consolePrintTestSynStart(80, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0081() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "difb";
        TestCommonTools.consolePrintTestSynStart(81, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0082() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "difb()";
        TestCommonTools.consolePrintTestSynStart(82, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0083() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "difb(1)";
        TestCommonTools.consolePrintTestSynStart(83, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0084() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "difb(1,2,3,4)";
        TestCommonTools.consolePrintTestSynStart(84, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0085() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "difb(1,2)";
        TestCommonTools.consolePrintTestSynStart(85, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0086() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f()=x+y";
        TestCommonTools.consolePrintTestSynStart(86, expStr);
        Function f = new Function(expStr);
        String msg = f.getErrorMessage();
        Expression e = new Expression("f", f);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0087() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(1,x,y)=x+y";
        TestCommonTools.consolePrintTestSynStart(87, expStr);
        Function f = new Function(expStr);
        String msg = f.getErrorMessage();
        Expression e = new Expression("f", f);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0088() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(1)=x+y";
        TestCommonTools.consolePrintTestSynStart(88, expStr);
        Function f = new Function(expStr);
        String msg = f.getErrorMessage();
        Expression e = new Expression("f", f);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0089() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(x,)=x+y";
        TestCommonTools.consolePrintTestSynStart(89, expStr);
        Function f = new Function(expStr);
        String msg = f.getErrorMessage();
        Expression e = new Expression("f", f);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0090() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(x,  a, x, )=x+y";
        TestCommonTools.consolePrintTestSynStart(90, expStr);
        Function f = new Function(expStr);
        String msg = f.getErrorMessage();
        Expression e = new Expression("f", f);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0091() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "  f   (x ,   y,    z   )  = x +  y  +z  ";
        TestCommonTools.consolePrintTestSynStart(91, expStr);
        Function f = new Function(expStr);
        String msg = f.getErrorMessage();
        Expression e = new Expression("f(1,2,3)", f);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (
                (!msg.contains(stringResources.PATTERN_DOES_NOT_MATCH)) &&
                        (reg == syn)
        )
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0092() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x()=y+z";
        TestCommonTools.consolePrintTestSynStart(92, expStr);
        Argument x = new Argument(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.INVALID_ARGUMENT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0093() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(1,a,b)=a+b";
        TestCommonTools.consolePrintTestSynStart(93, expStr);
        Argument x = new Argument(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.INVALID_ARGUMENT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0094() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(1)=a+b";
        TestCommonTools.consolePrintTestSynStart(94, expStr);
        Argument x = new Argument(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.INVALID_ARGUMENT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0095() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(a,)=a+b";
        TestCommonTools.consolePrintTestSynStart(95, expStr);
        Argument x = new Argument(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.INVALID_ARGUMENT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0096() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(a, b, c,)=a+c";
        TestCommonTools.consolePrintTestSynStart(96, expStr);
        Argument x = new Argument(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.INVALID_ARGUMENT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0097() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "  x (  a, b   , c  ) = a+b+c";
        TestCommonTools.consolePrintTestSynStart(97, expStr);
        Argument x = new Argument(expStr, new Argument("a = 1"), new Argument("b = 2"), new Argument("   c = 3"));
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if ((reg == syn) && (msg.contains(stringResources.INVALID_ARGUMENT_DEFINITION)))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0098() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x 5";
        TestCommonTools.consolePrintTestSynStart(98, expStr);
        Argument x = new Argument(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.INVALID_ARGUMENT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0099() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "  x = 5 + 1 + 2";
        TestCommonTools.consolePrintTestSynStart(99, expStr);
        Argument x = new Argument(expStr, new Argument("a = 1"), new Argument("b = 2"), new Argument("   c = 3"));
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (
                (!msg.contains(stringResources.INVALID_ARGUMENT_DEFINITION)) &&
                        (reg == syn) &&
                        (e.calculate() == 8)
        )
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0100() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(n,m)=n*f(n-1)";
        TestCommonTools.consolePrintTestSynStart(100, expStr);
        Argument x = new RecursiveArgument(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.INVALID_ARGUMENT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0101() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "RecursiveArgument name    1fa";
        TestCommonTools.consolePrintTestSynStart(101, expStr);
        Argument x = new RecursiveArgument("1fa","f(n-1)", "n");
        String msg = x.getErrorMessage();
        Expression e = new Expression("x(1)", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.INVALID_ARGUMENT_NAME) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0102() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x()=y+z";
        TestCommonTools.consolePrintTestSynStart(102, expStr);
        Constant c1 = new Constant(expStr);
        String msg = c1.getErrorMessage();
        Expression e = new Expression("x", c1);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0103() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(1,a,b)=a+b";
        TestCommonTools.consolePrintTestSynStart(103, expStr);
        Constant c1 = new Constant(expStr);
        String msg = c1.getErrorMessage();
        Expression e = new Expression("x", c1);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0104() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(1)=a+b";
        TestCommonTools.consolePrintTestSynStart(104, expStr);
        Constant c1 = new Constant(expStr);
        String msg = c1.getErrorMessage();
        Expression e = new Expression("x", c1);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0105() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(a,)=a+b";
        TestCommonTools.consolePrintTestSynStart(105, expStr);
        Constant c1 = new Constant(expStr);
        String msg = c1.getErrorMessage();
        Expression e = new Expression("x", c1);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0106() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(a, b, c,)=a+c";
        TestCommonTools.consolePrintTestSynStart(106, expStr);
        Constant c1 = new Constant(expStr);
        String msg = c1.getErrorMessage();
        Expression e = new Expression("x", c1);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0107() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "  x = a+b+c";
        TestCommonTools.consolePrintTestSynStart(107, expStr);
        Constant c1 = new Constant(expStr, new Argument("a = 1"), new Argument("b = 2"), new Argument("   c = 3"));
        String msg = c1.getErrorMessage();
        Expression e = new Expression("x", c1);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (
                (!msg.contains(stringResources.PATTERN_DOES_NOT_MATCH)) &&
                        (reg == syn) &&
                        (e.calculate() == 6)
        )
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0108() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x 5";
        TestCommonTools.consolePrintTestSynStart(108, expStr);
        Constant c1 = new Constant(expStr);
        String msg = c1.getErrorMessage();
        Expression e = new Expression("x", c1);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0109() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "  x = 5 + 1 + 2";
        TestCommonTools.consolePrintTestSynStart(109, expStr);
        Constant c1 = new Constant(expStr);
        String msg = c1.getErrorMessage();
        Expression e = new Expression("x", c1);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (
                (!msg.contains(stringResources.PATTERN_DOES_NOT_MATCH)) &&
                        (reg == syn) &&
                        (e.calculate() == 8)
        )
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0110() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "Constant name    1fa";
        TestCommonTools.consolePrintTestSynStart(110, expStr);
        Constant c1 = new Constant("1fa",1);
        String msg = c1.getErrorMessage();
        Expression e = new Expression("1fa", c1);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (msg.contains(stringResources.INVALID_CONSTANT_NAME) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        testResult &= syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0111() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        Function ff = new Function("ff", new FunExt());
        String expStr = "ff(4,5)";
        TestCommonTools.consolePrintTestSynStart(111, expStr);
        Expression e = new Expression(expStr, ff);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == Expression.NO_SYNTAX_ERRORS)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0112() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        Function ff = new Function("ff", new FunExt());
        String expStr = "ff(4,5,6)";
        TestCommonTools.consolePrintTestSynStart(112, expStr);
        Expression e = new Expression(expStr, ff);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == Expression.SYNTAX_ERROR)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0113() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "solve(2*x - 4, x+y, -10, 10)";
        TestCommonTools.consolePrintTestSynStart(113, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == Expression.SYNTAX_ERROR)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0114() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        mXparser.unremoveAllBuiltinTokens();
        mXparser.removeBuiltinTokens("sin");
        String expStr = "sin(2)";
        TestCommonTools.consolePrintTestSynStart(114, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        mXparser.unremoveAllBuiltinTokens();
        if (syn == Expression.SYNTAX_ERROR)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0115() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        mXparser.unmodifyAllBuiltinTokens();
        mXparser.modifyBuiltinToken("sin", "sinos");
        String expStr = "sin(2)";
        TestCommonTools.consolePrintTestSynStart(115, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        mXparser.unmodifyAllBuiltinTokens();
        if (syn == Expression.SYNTAX_ERROR)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0116() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        mXparser.unmodifyAllBuiltinTokens();
        mXparser.modifyBuiltinToken("sin", "sinos");
        String expStr = "sinos(2)";
        TestCommonTools.consolePrintTestSynStart(116, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        mXparser.unmodifyAllBuiltinTokens();
        if (syn == Expression.NO_SYNTAX_ERRORS)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0117() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        mXparser.setNotToOverrideBuiltinTokens();
        Function sin = new Function("sin(x,y) = 2*x + y");
        Argument ee = new Argument("e = 5");
        Constant pi = new Constant("pi = 2");
        String expStr = "sin(e,pi)";
        TestCommonTools.consolePrintTestSynStart(117, expStr);
        Expression e = new Expression(expStr, sin, ee, pi);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0118() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        mXparser.setToOverrideBuiltinTokens();
        Function sin = new Function("sin(x,y) = 2*x + y");
        Argument ee = new Argument("e = 5");
        Constant pi = new Constant("pi = 2");
        String expStr = "sin(e,pi)";
        TestCommonTools.consolePrintTestSynStart(118, expStr);
        Expression e = new Expression(expStr, sin, ee, pi);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0119() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "h.1234567890aBcDeF + H.001234567890aBcDeF";
        TestCommonTools.consolePrintTestSynStart(119, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0120() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "o.12345670 + O.0012345670";
        TestCommonTools.consolePrintTestSynStart(120, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0121() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b.101010 + B.000101010";
        TestCommonTools.consolePrintTestSynStart(121, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0122() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "h.1234567890aBcDeFu + y.001234567890aBcDeF";
        TestCommonTools.consolePrintTestSynStart(122, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0123() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "o.123456708 + O.00123456709";
        TestCommonTools.consolePrintTestSynStart(123, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0124() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b.2101010 + B.0001010103";
        TestCommonTools.consolePrintTestSynStart(124, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0125() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b1. + B1.111";
        TestCommonTools.consolePrintTestSynStart(125, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0126() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b1.111 + B1.1101";
        TestCommonTools.consolePrintTestSynStart(126, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0127() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b2.01 + B2.0101";
        TestCommonTools.consolePrintTestSynStart(127, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0128() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b2.012 + B2.0101";
        TestCommonTools.consolePrintTestSynStart(128, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0129() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b3.012 + B3.0012";
        TestCommonTools.consolePrintTestSynStart(129, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0130() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b3.012 + B3.00123";
        TestCommonTools.consolePrintTestSynStart(130, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0131() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b4.0123 + B4.00123";
        TestCommonTools.consolePrintTestSynStart(131, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0132() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b4.01234 + B4.00123";
        TestCommonTools.consolePrintTestSynStart(132, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0133() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b5.01234 + B5.001234";
        TestCommonTools.consolePrintTestSynStart(133, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0134() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b5.012345 + B5.001234";
        TestCommonTools.consolePrintTestSynStart(134, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0135() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b6.012345 + B6.0012345";
        TestCommonTools.consolePrintTestSynStart(135, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0136() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b6.012345 + B6.00123456";
        TestCommonTools.consolePrintTestSynStart(136, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0137() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b7.0123456 + B7.00123456";
        TestCommonTools.consolePrintTestSynStart(137, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0138() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b7.0123456 + B7.001234568";
        TestCommonTools.consolePrintTestSynStart(138, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0139() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b8.01234567 + B8.001234567";
        TestCommonTools.consolePrintTestSynStart(139, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0140() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b8.01234567 + B8.0012345679";
        TestCommonTools.consolePrintTestSynStart(140, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0141() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b9.012345678 + B9.0012345678";
        TestCommonTools.consolePrintTestSynStart(141, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0142() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b9.0123456789 + B9.0012345678";
        TestCommonTools.consolePrintTestSynStart(142, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0143() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b10.0123456789 + B10.00123456789";
        TestCommonTools.consolePrintTestSynStart(143, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0144() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b10.0123456789 + B10.00123456789a";
        TestCommonTools.consolePrintTestSynStart(144, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0145() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b11.0123456789a + B11.00123456789A";
        TestCommonTools.consolePrintTestSynStart(145, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0146() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b11.0123456789a + B11.00123456789Ab";
        TestCommonTools.consolePrintTestSynStart(146, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0147() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b12.0123456789ab + B12.00123456789AB";
        TestCommonTools.consolePrintTestSynStart(147, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0148() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b12.0123456789abC + B12.00123456789AB";
        TestCommonTools.consolePrintTestSynStart(148, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0149() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b13.0123456789abc + B13.00123456789ABC";
        TestCommonTools.consolePrintTestSynStart(149, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0150() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b13.0123456789abc + B13.00123456789ABCd";
        TestCommonTools.consolePrintTestSynStart(150, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0151() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b14.0123456789abcd + B14.00123456789ABCD";
        TestCommonTools.consolePrintTestSynStart(151, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0152() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b14.0123456789abcdE + B14.00123456789ABCD";
        TestCommonTools.consolePrintTestSynStart(152, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0153() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b15.0123456789abcde + B15.00123456789ABCDE";
        TestCommonTools.consolePrintTestSynStart(153, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0154() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b15.0123456789abcde + B15.00123456789ABCDEf";
        TestCommonTools.consolePrintTestSynStart(154, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0155() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b16.0123456789abcdef + B16.00123456789ABCDEF";
        TestCommonTools.consolePrintTestSynStart(155, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0156() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b16.0123456789abcdefg + B16.00123456789ABCDEF";
        TestCommonTools.consolePrintTestSynStart(156, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0157() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b16.0123456789abcdef + B16.00123456789ABCDEF";
        TestCommonTools.consolePrintTestSynStart(157, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0158() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b16.0123456789abcdefg + B16.00123456789ABCDEF";
        TestCommonTools.consolePrintTestSynStart(158, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0159() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b17.0123456789abcdefg + B17.00123456789ABCDEFG";
        TestCommonTools.consolePrintTestSynStart(159, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0160() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b17.0123456789abcdefg + B17.00123456789ABCDEFGh";
        TestCommonTools.consolePrintTestSynStart(160, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0161() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b18.0123456789abcdefgh + B18.00123456789ABCDEFGH";
        TestCommonTools.consolePrintTestSynStart(161, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0162() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b18.0123456789abcdefghI + B18.00123456789ABCDEFGH";
        TestCommonTools.consolePrintTestSynStart(162, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0163() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b19.0123456789abcdefghi + B19.00123456789ABCDEFGI";
        TestCommonTools.consolePrintTestSynStart(163, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0164() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b19.0123456789abcdefghi + B19.00123456789ABCDEFGIj";
        TestCommonTools.consolePrintTestSynStart(164, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0165() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b20.0123456789abcdefghij + B20.00123456789ABCDEFGIJ";
        TestCommonTools.consolePrintTestSynStart(165, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0166() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b20.0123456789abcdefghijK + B20.00123456789ABCDEFGIJ";
        TestCommonTools.consolePrintTestSynStart(166, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0167() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b21.0123456789abcdefghijk + B21.00123456789ABCDEFGIJK";
        TestCommonTools.consolePrintTestSynStart(167, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0168() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b21.0123456789abcdefghijk + B21.00123456789ABCDEFGIJKl";
        TestCommonTools.consolePrintTestSynStart(168, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0169() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b22.0123456789abcdefghijkl + B22.00123456789ABCDEFGIJKL";
        TestCommonTools.consolePrintTestSynStart(169, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0170() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b22.0123456789abcdefghijklM + B22.00123456789ABCDEFGIJKL";
        TestCommonTools.consolePrintTestSynStart(170, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0171() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b23.0123456789abcdefghijklm + B23.00123456789ABCDEFGIJKLM";
        TestCommonTools.consolePrintTestSynStart(171, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0172() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b23.0123456789abcdefghijklm + B23.00123456789ABCDEFGIJKLMn";
        TestCommonTools.consolePrintTestSynStart(172, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0173() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b24.0123456789abcdefghijklmn + B24.00123456789ABCDEFGIJKLMN";
        TestCommonTools.consolePrintTestSynStart(173, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0174() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b24.0123456789abcdefghijklmnO + B24.00123456789ABCDEFGIJKLMN";
        TestCommonTools.consolePrintTestSynStart(174, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0175() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b25.0123456789abcdefghijklmno + B25.00123456789ABCDEFGIJKLMNO";
        TestCommonTools.consolePrintTestSynStart(175, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0176() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b25.0123456789abcdefghijklmno + B25.00123456789ABCDEFGIJKLMNOp";
        TestCommonTools.consolePrintTestSynStart(176, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0177() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b26.0123456789abcdefghijklmnop + B26.00123456789ABCDEFGIJKLMNOP";
        TestCommonTools.consolePrintTestSynStart(177, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0178() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b26.0123456789abcdefghijklmnop + B26.00123456789ABCDEFGIJKLMNOPq";
        TestCommonTools.consolePrintTestSynStart(178, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0179() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b27.0123456789abcdefghijklmnopq + B27.00123456789ABCDEFGIJKLMNOPQ";
        TestCommonTools.consolePrintTestSynStart(179, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0180() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b27.0123456789abcdefghijklmnopqR + B27.00123456789ABCDEFGIJKLMNOPQ";
        TestCommonTools.consolePrintTestSynStart(180, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0181() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b28.0123456789abcdefghijklmnopqr + B28.00123456789ABCDEFGIJKLMNOPQR";
        TestCommonTools.consolePrintTestSynStart(181, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0182() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b28.0123456789abcdefghijklmnopqr + B28.00123456789ABCDEFGIJKLMNOPQRs";
        TestCommonTools.consolePrintTestSynStart(182, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0183() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b29.0123456789abcdefghijklmnopqrs + B29.00123456789ABCDEFGIJKLMNOPQRS";
        TestCommonTools.consolePrintTestSynStart(183, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0184() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b29.0123456789abcdefghijklmnopqrsT + B29.00123456789ABCDEFGIJKLMNOPQRS";
        TestCommonTools.consolePrintTestSynStart(184, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0185() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b30.0123456789abcdefghijklmnopqrst + B30.00123456789ABCDEFGIJKLMNOPQRST";
        TestCommonTools.consolePrintTestSynStart(185, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0186() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b30.0123456789abcdefghijklmnopqrst + B30.00123456789ABCDEFGIJKLMNOPQRSTu";
        TestCommonTools.consolePrintTestSynStart(186, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0187() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b31.0123456789abcdefghijklmnopqrstu + B31.00123456789ABCDEFGIJKLMNOPQRSTU";
        TestCommonTools.consolePrintTestSynStart(187, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0188() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b31.0123456789abcdefghijklmnopqrstuV + B31.00123456789ABCDEFGIJKLMNOPQRSTU";
        TestCommonTools.consolePrintTestSynStart(188, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0189() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b32.0123456789abcdefghijklmnopqrstuv + B32.00123456789ABCDEFGIJKLMNOPQRSTUV";
        TestCommonTools.consolePrintTestSynStart(189, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0190() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b32.0123456789abcdefghijklmnopqrstuv + B32.00123456789ABCDEFGIJKLMNOPQRSTUVw";
        TestCommonTools.consolePrintTestSynStart(190, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0191() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b33.0123456789abcdefghijklmnopqrstuvw + B33.00123456789ABCDEFGIJKLMNOPQRSTUVW";
        TestCommonTools.consolePrintTestSynStart(191, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0192() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b33.0123456789abcdefghijklmnopqrstuvwX + B33.00123456789ABCDEFGIJKLMNOPQRSTUVW";
        TestCommonTools.consolePrintTestSynStart(192, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0193() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b34.0123456789abcdefghijklmnopqrstuvwx + B34.00123456789ABCDEFGIJKLMNOPQRSTUVWX";
        TestCommonTools.consolePrintTestSynStart(193, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0194() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b34.0123456789abcdefghijklmnopqrstuvwx + B34.00123456789ABCDEFGIJKLMNOPQRSTUVWXy";
        TestCommonTools.consolePrintTestSynStart(194, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0195() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b35.0123456789abcdefghijklmnopqrstuvwxy + B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY";
        TestCommonTools.consolePrintTestSynStart(195, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0196() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b35.0123456789abcdefghijklmnopqrstuvwxyZ + B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY";
        TestCommonTools.consolePrintTestSynStart(196, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0197() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b36.0123456789abcdefghijklmnopqrstuvwxyz + B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ";
        TestCommonTools.consolePrintTestSynStart(197, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0198() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b36.0123456789abcdefghijklmnopqrstuvwxyzą + B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ";
        TestCommonTools.consolePrintTestSynStart(198, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0199() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        Argument x = new Argument("x = pi");
        String expStr = "der( sin(x), x )";
        TestCommonTools.consolePrintTestSynStart(199, expStr);
        Expression e = new Expression(expStr, x);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0200() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        Argument x = new Argument("x = pi");
        String expStr = "der( sin(x), x, 0.01, 100 )";
        TestCommonTools.consolePrintTestSynStart(200, expStr);
        Expression e = new Expression(expStr, x);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0201() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der( sin(x), x , pi )";
        TestCommonTools.consolePrintTestSynStart(201, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0202() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der( sin(x), x , pi )";
        TestCommonTools.consolePrintTestSynStart(202, expStr);
        Argument x = new Argument("x");
        Expression e = new Expression(expStr, x);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0203() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der( sin(x), x , pi, 0.01, 100 )";
        TestCommonTools.consolePrintTestSynStart(203, expStr);
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0204() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der( sin(x), x , pi, 0.01, 100 )";
        TestCommonTools.consolePrintTestSynStart(204, expStr);
        Argument x = new Argument("x");
        Expression e = new Expression(expStr, x);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0205() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der( sin(x), x )";
        TestCommonTools.consolePrintTestSynStart(205, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0206() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der( sin(x), x, 0.1, 100 )";
        TestCommonTools.consolePrintTestSynStart(206, expStr);
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0207() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(pi)+cos(pi)";
        TestCommonTools.consolePrintTestSynStart(207, expStr);
        Expression e = new Expression(expStr);
        mXparser.unremoveAllBuiltinTokens();
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0208() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(pi)+cos(pi)";
        TestCommonTools.consolePrintTestSynStart(208, expStr);
        Expression e = new Expression(expStr);
        mXparser.unremoveAllBuiltinTokens();
        boolean syn = e.checkSyntax();
        mXparser.removeBuiltinTokens("sin", "cos");
        syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        mXparser.unremoveAllBuiltinTokens();
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0209() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(pi)+cos(pi)";
        TestCommonTools.consolePrintTestSynStart(209, expStr);
        Expression e = new Expression(expStr);
        mXparser.unremoveAllBuiltinTokens();
        boolean syn = e.checkSyntax();
        mXparser.removeBuiltinTokens("sin", "cos");
        syn = e.checkSyntax();
        mXparser.unremoveBuiltinTokens("cos");
        syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        mXparser.unremoveAllBuiltinTokens();
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0210() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(pi)+cos(pi)";
        TestCommonTools.consolePrintTestSynStart(210, expStr);
        Expression e = new Expression(expStr);
        mXparser.unremoveAllBuiltinTokens();
        boolean syn = e.checkSyntax();
        mXparser.removeBuiltinTokens("sin", "cos");
        syn = e.checkSyntax();
        mXparser.unremoveBuiltinTokens("cos");
        syn = e.checkSyntax();
        mXparser.unremoveAllBuiltinTokens();
        syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0211() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sine(pi)+cosine(pi)";
        TestCommonTools.consolePrintTestSynStart(211, expStr);
        Expression e = new Expression(expStr);
        mXparser.unmodifyAllBuiltinTokens();
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0212() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sine(pi)+cosine(pi)";
        TestCommonTools.consolePrintTestSynStart(212, expStr);
        Expression e = new Expression(expStr);
        mXparser.unmodifyAllBuiltinTokens();
        boolean syn = e.checkSyntax();
        mXparser.modifyBuiltinToken("sin", "sine");
        syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        mXparser.unmodifyAllBuiltinTokens();
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0213() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sine(pi)+cosine(pi)";
        TestCommonTools.consolePrintTestSynStart(213, expStr);
        Expression e = new Expression(expStr);
        mXparser.unmodifyAllBuiltinTokens();
        boolean syn = e.checkSyntax();
        mXparser.modifyBuiltinToken("sin", "sine");
        syn = e.checkSyntax();
        mXparser.modifyBuiltinToken("cos", "cosine", "My new cosine token");
        syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        mXparser.unmodifyAllBuiltinTokens();
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0214() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sine(pi)+cosine(pi)";
        TestCommonTools.consolePrintTestSynStart(214, expStr);
        Expression e = new Expression(expStr);
        mXparser.unmodifyAllBuiltinTokens();
        boolean syn = e.checkSyntax();
        mXparser.modifyBuiltinToken("sin", "sine");
        syn = e.checkSyntax();
        mXparser.modifyBuiltinToken("cos", "cosine", "My new cosine token");
        syn = e.checkSyntax();
        mXparser.unmodifyBuiltinTokens("sin");
        syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        mXparser.unmodifyAllBuiltinTokens();
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0215() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sine(pi)+cosine(pi)";
        TestCommonTools.consolePrintTestSynStart(215, expStr);
        Expression e = new Expression(expStr);
        mXparser.unmodifyAllBuiltinTokens();
        boolean syn = e.checkSyntax();
        mXparser.modifyBuiltinToken("sin", "sine");
        syn = e.checkSyntax();
        mXparser.modifyBuiltinToken("cos", "cosine", "My new cosine token");
        syn = e.checkSyntax();
        mXparser.unmodifyAllBuiltinTokens();
        syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0216() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(pi)";
        TestCommonTools.consolePrintTestSynStart(216, expStr);
        Function sin = new Function("sin(x) = 2*x");
        Constant pi = new Constant("pi = 1");
        Expression e = new Expression(expStr, sin, pi);
        mXparser.setNotToOverrideBuiltinTokens();
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0217() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(pi)";
        TestCommonTools.consolePrintTestSynStart(217, expStr);
        Function sin = new Function("sin(x) = 2*x");
        Constant pi = new Constant("pi = 1");
        Expression e = new Expression(expStr, sin, pi);
        mXparser.setNotToOverrideBuiltinTokens();
        boolean syn = e.checkSyntax();
        mXparser.setToOverrideBuiltinTokens();
        syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        mXparser.setNotToOverrideBuiltinTokens();
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0218() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(pi)";
        TestCommonTools.consolePrintTestSynStart(218, expStr);
        Function sin = new Function("sin(x) = 2*x");
        Constant pi = new Constant("pi = 1");
        Expression e = new Expression(expStr, sin, pi);
        mXparser.setNotToOverrideBuiltinTokens();
        boolean syn = e.checkSyntax();
        mXparser.setToOverrideBuiltinTokens();
        syn = e.checkSyntax();
        mXparser.setNotToOverrideBuiltinTokens();
        syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0219() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "10*(350.0/5) + 60.0 + + (180/3)*5";
        TestCommonTools.consolePrintTestSynStart(219, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0220() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "10*(350.0/5) + 60.0 + - (180/3)*5";
        TestCommonTools.consolePrintTestSynStart(220, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0221() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "10*(350.0/5) + 60.0 -  + (180/3)*5";
        TestCommonTools.consolePrintTestSynStart(221, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0222() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "10*(350.0/5) + 60.0 -   - (180/3)*5";
        TestCommonTools.consolePrintTestSynStart(222, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0223() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "10*2_3_5";
        TestCommonTools.consolePrintTestSynStart(223, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0224() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "10*(-2_3_5)";
        TestCommonTools.consolePrintTestSynStart(224, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0225() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "-2_3_5+5_2";
        TestCommonTools.consolePrintTestSynStart(225, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0226() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(-2_3_5+5_2*b5.12)";
        TestCommonTools.consolePrintTestSynStart(226, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0227() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(101_102_103+2653_123*b5.12)";
        TestCommonTools.consolePrintTestSynStart(227, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0228() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2^^3+2^3+2^2^^2";
        TestCommonTools.consolePrintTestSynStart(228, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0229() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "pi^^sin(pi)";
        TestCommonTools.consolePrintTestSynStart(229, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0230() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(x) = (3 + 5*x";
        TestCommonTools.consolePrintTestSynStart(230, expStr);
        Function f = new Function(expStr);
        Expression e = new Expression("");
        boolean syn = f.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0231() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(x) = (3 + 5*x)";
        TestCommonTools.consolePrintTestSynStart(231, expStr);
        Function f = new Function(expStr);
        Expression e = new Expression("");
        boolean syn = f.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0232() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[npar]";
        TestCommonTools.consolePrintTestSynStart(232, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0233() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "par(1)";
        TestCommonTools.consolePrintTestSynStart(233, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0234() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(x) = [npar] + par(1)";
        TestCommonTools.consolePrintTestSynStart(234, expStr);
        Function f = new Function(expStr);
        Expression e = new Expression("");
        boolean syn = f.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0235() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(...) = [npar] + par(1)";
        TestCommonTools.consolePrintTestSynStart(235, expStr);
        Function f = new Function(expStr);
        Expression e = new Expression("");
        boolean syn = f.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0236() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(... = [npar] + par(1)";
        TestCommonTools.consolePrintTestSynStart(236, expStr);
        Function f = new Function(expStr);
        Expression e = new Expression("");
        boolean syn = f.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0237() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "{fun-ext-var}";
        TestCommonTools.consolePrintTestSynStart(237, expStr);
        FunExtVar fx = new FunExtVar();
        Function f = new Function("f", fx);
        Expression e = new Expression("");
        boolean syn = f.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0238() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        FunExtVar gx = new FunExtVar();
        Function f = new Function("f(...) = sum(i, 1, [npar], par(i) )");
        Function g = new Function("g", gx);
        String expStr = "f(1) + f(1,2) + f(1,2,3) + g(1) + g(1,2) + g(1,2,3)";
        TestCommonTools.consolePrintTestSynStart(238, expStr);
        Expression e = new Expression(expStr, f, g);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0239() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = ".2";
        TestCommonTools.consolePrintTestSynStart(239, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0240() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "+.2";
        TestCommonTools.consolePrintTestSynStart(240, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0241() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "-.2";
        TestCommonTools.consolePrintTestSynStart(241, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0242() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "-.2^.3";
        TestCommonTools.consolePrintTestSynStart(242, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0243() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = ".2 ^ .3";
        TestCommonTools.consolePrintTestSynStart(243, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0244() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "-2 + 3 - .2 + 1.5 - .2^.3 + (2/.3)";
        TestCommonTools.consolePrintTestSynStart(244, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0245() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        Argument fun = new Argument("fun");
        Argument x = new Argument("x");
        String expStr = "fun(x)";
        TestCommonTools.consolePrintTestSynStart(245, expStr);
        Expression e = new Expression(expStr, fun, x);
        boolean lex = e.checkLexSyntax();
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg && lex == true)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0246() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2(3)";
        TestCommonTools.consolePrintTestSynStart(246, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0247() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(3)2";
        TestCommonTools.consolePrintTestSynStart(247, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0248() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2(3)2";
        TestCommonTools.consolePrintTestSynStart(248, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0249() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2(3+4)2";
        TestCommonTools.consolePrintTestSynStart(249, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0250() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2(3+4)2(3)(3)2cos(pi)2sin(pi)2pi";
        TestCommonTools.consolePrintTestSynStart(250, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0251() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "-2(3+4)2(3)(3)-2cos(pi)+2sin(pi)2-pi";
        TestCommonTools.consolePrintTestSynStart(251, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0252() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2(3+4)2 - 2*(3+4)*2";
        TestCommonTools.consolePrintTestSynStart(252, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0253() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2e-2*e";
        TestCommonTools.consolePrintTestSynStart(253, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0254() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = ".01e-0.01*e";
        TestCommonTools.consolePrintTestSynStart(254, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0255() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "e[h-]sin(.1pi)";
        TestCommonTools.consolePrintTestSynStart(255, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0256() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2[h-]2[h-]2[h-]";
        TestCommonTools.consolePrintTestSynStart(256, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0257() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[h-](1)";
        TestCommonTools.consolePrintTestSynStart(257, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0258() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[h-](1,2)";
        TestCommonTools.consolePrintTestSynStart(258, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0259() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2.1e2(.3+0.4).01(3-2)(3^2)2cos(2.1pi)2sin(1.9pi)0.1pi";
        TestCommonTools.consolePrintTestSynStart(259, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0260() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2.1a2.1e2(.3+0.4).01(3-2)(3^2)2cos(2.1pi)2sin(1.9pi)0.1pi";
        TestCommonTools.consolePrintTestSynStart(260, expStr);
        Expression e = new Expression(expStr);
        e.addArguments(new Argument("a = 2"));
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0261() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2.1a2.1e2(.3+0.4)[h-].01(3-2)(3^2)2cos(2.1pi)2sin(1.9pi)0.1pi";
        TestCommonTools.consolePrintTestSynStart(261, expStr);
        Expression e = new Expression(expStr);
        e.addArguments(new Argument("a = 2"));
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0262() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2.1a[h-]2.1e2(.3+0.4)[h-].01(3-2)(3^2)2cos(2.1pi)2sin(1.9pi)0.1pi";
        TestCommonTools.consolePrintTestSynStart(262, expStr);
        Expression e = new Expression(expStr);
        e.addArguments(new Argument("a = 2"));
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0263() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2×4";
        TestCommonTools.consolePrintTestSynStart(263, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0264() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2⨉4";
        TestCommonTools.consolePrintTestSynStart(264, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0265() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2∙4";
        TestCommonTools.consolePrintTestSynStart(265, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0266() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2÷4";
        TestCommonTools.consolePrintTestSynStart(266, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0267() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "¬1+1∧0+0∨1";
        TestCommonTools.consolePrintTestSynStart(267, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0268() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1⇒1) + (0⇐1) + (1⇏0) + (0⇍0) + (1⇔1)";
        TestCommonTools.consolePrintTestSynStart(268, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0269() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1~∧1) + (1¬&1) + (1¬&&1) + (1¬/\\1) + (1¬∧1)";
        TestCommonTools.consolePrintTestSynStart(269, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0270() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1~∨1) + (1¬|1) + (1¬||1) + (1¬\\/1) + (1¬∨1)";
        TestCommonTools.consolePrintTestSynStart(270, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0271() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1 ≠ 2";
        TestCommonTools.consolePrintTestSynStart(271, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0272() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1 ≤ 2) & (1 ⋜ 2)";
        TestCommonTools.consolePrintTestSynStart(272, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0273() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(2 ≥ 1) & (2 ⋝ 1)";
        TestCommonTools.consolePrintTestSynStart(273, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0274() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "√4+2*√8+√(3+3)+√e";
        TestCommonTools.consolePrintTestSynStart(274, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0275() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∛4+2*∛8+∛(3+3)+∛e";
        TestCommonTools.consolePrintTestSynStart(275, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0276() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∜4+2*∜8+∜(3+3)+∜e";
        TestCommonTools.consolePrintTestSynStart(276, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0277() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "pi+π+ℼ";
        TestCommonTools.consolePrintTestSynStart(277, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0278() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "e+ℯ+ⅇ";
        TestCommonTools.consolePrintTestSynStart(278, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0279() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∑(i, 1, 10, i^2) + Σ(i, 1, 10, i^2)";
        TestCommonTools.consolePrintTestSynStart(279, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0280() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∏(i, 1, 10, i^2) + ℿ(i, 1, 10, i^2) + Π(i, 1, 10, i^2)";
        TestCommonTools.consolePrintTestSynStart(280, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0281() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∫(x^2, x, 0, 1)";
        TestCommonTools.consolePrintTestSynStart(281, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0282() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∂(x^2, x, 1)";
        TestCommonTools.consolePrintTestSynStart(282, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0283() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∂+(x^2, x, 0)";
        TestCommonTools.consolePrintTestSynStart(283, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0284() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∂-(x^2, x, 0)";
        TestCommonTools.consolePrintTestSynStart(284, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0285() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        Argument x = new Argument("x = 2");
        String expStr = "∆(x^2, x) + Δ(x^2, x)";
        TestCommonTools.consolePrintTestSynStart(285, expStr);
        Expression e = new Expression(expStr, x);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0286() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        Argument x = new Argument("x = 2");
        String expStr = "∇(x^2, x)";
        TestCommonTools.consolePrintTestSynStart(286, expStr);
        Expression e = new Expression(expStr, x);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0287() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "√√√4+√√4+2√4";
        TestCommonTools.consolePrintTestSynStart(287, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0288() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∛∛∛4+∛∛4+2∛4";
        TestCommonTools.consolePrintTestSynStart(288, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0289() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∜∜∜4+∜∜4+2∜4";
        TestCommonTools.consolePrintTestSynStart(289, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0290() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∜∛√4+∜∛√4+2√4";
        TestCommonTools.consolePrintTestSynStart(290, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0291() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∜2∛3√4+∜2∛√4+2√4";
        TestCommonTools.consolePrintTestSynStart(291, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0292() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(pi)∜2∛3√4+∜2∛√4+pi√4";
        TestCommonTools.consolePrintTestSynStart(292, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0293() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∜∛+4";
        TestCommonTools.consolePrintTestSynStart(293, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0294() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∜∛-4";
        TestCommonTools.consolePrintTestSynStart(294, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0295() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "5+∜";
        TestCommonTools.consolePrintTestSynStart(295, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0296() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∜∜*4";
        TestCommonTools.consolePrintTestSynStart(296, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0297() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "∜∜pi";
        TestCommonTools.consolePrintTestSynStart(297, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0298() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2∜∛*4+√pi*sin(√4)∛4";
        TestCommonTools.consolePrintTestSynStart(298, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0299() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "pi√pi";
        TestCommonTools.consolePrintTestSynStart(299, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0300() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2pi√pi";
        TestCommonTools.consolePrintTestSynStart(300, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0301() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2pi√√pi";
        TestCommonTools.consolePrintTestSynStart(301, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0302() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2pi2√√pi";
        TestCommonTools.consolePrintTestSynStart(302, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkLexSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0303() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2pi2√√pi";
        TestCommonTools.consolePrintTestSynStart(303, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0304() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2pi√√2pi";
        TestCommonTools.consolePrintTestSynStart(304, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0305() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2pi+3e";
        TestCommonTools.consolePrintTestSynStart(305, expStr);
        Expression e = new Expression(expStr);
        e.enableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0306() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2pi+3e";
        TestCommonTools.consolePrintTestSynStart(306, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0307() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2(3+4)5";
        TestCommonTools.consolePrintTestSynStart(307, expStr);
        Expression e = new Expression(expStr);
        e.enableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = true;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0308() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2(3+4)5";
        TestCommonTools.consolePrintTestSynStart(308, expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0309() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i, 1, 10, 2*xi)";
        TestCommonTools.consolePrintTestSynStart(309, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0310() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i, 1, 10, xi*2)";
        TestCommonTools.consolePrintTestSynStart(310, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0311() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i, 1, 10, 2*ix)";
        TestCommonTools.consolePrintTestSynStart(311, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0312() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i, 1, 10, ix*2)";
        TestCommonTools.consolePrintTestSynStart(312, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0313() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i, 1, 10, 2*xpi)";
        TestCommonTools.consolePrintTestSynStart(313, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0314() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i, 1, 10, xpi*2)";
        TestCommonTools.consolePrintTestSynStart(314, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0315() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i, 1, 10, 2*pix)";
        TestCommonTools.consolePrintTestSynStart(315, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0316() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i, 1, 10, pix*2)";
        TestCommonTools.consolePrintTestSynStart(316, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0317() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ALREADY_CHECKED_NO_ERRORS";
        String expStr = "2+2";
        TestCommonTools.consolePrintTestSynStart(317, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        e.checkSyntax();
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ALREADY_CHECKED_NO_ERRORS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0318() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "FUNCTION_WITH_EXTENDED_BODY_NO_ERRORS";
        String expStr = "f(2,2)";
        TestCommonTools.consolePrintTestSynStart(318, testDescr + " " + expStr);
        Function f = new Function("f", new FunExt());
        Expression e = new Expression(expStr, f);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.FUNCTION_WITH_EXTENDED_BODY_NO_ERRORS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0319() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "FUNCTION_WITH_EXTENDED_BODY_NO_ERRORS";
        String expStr = "g(2,2,2) + f(2,2)";
        TestCommonTools.consolePrintTestSynStart(319, testDescr + " " + expStr);
        Function f = new Function("f", new FunExt());
        Function g = new Function("g(x,y,z)=z*f(x,y)", f);
        Expression e = new Expression(expStr, g, f);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.FUNCTION_WITH_EXTENDED_BODY_NO_ERRORS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0320() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "EXPRESSION_STRING_IS_EMPTY";
        String expStr = "";
        TestCommonTools.consolePrintTestSynStart(320, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.EXPRESSION_STRING_IS_EMPTY))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0321() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE";
        String expStr = "sin(pi)2";
        TestCommonTools.consolePrintTestSynStart(321, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0322() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "INVALID_TOKEN";
        String expStr = "2.5sisn(pi)";
        TestCommonTools.consolePrintTestSynStart(322, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0323() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "INVALID_TOKEN_POSSIBLY_MISSING_MULTIPLICATION_OPERATOR";
        String expStr = "2.5sisn(pi)";
        TestCommonTools.consolePrintTestSynStart(323, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.INVALID_TOKEN_POSSIBLY_MISSING_MULTIPLICATION_OPERATOR))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0324() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORD";
        String expStr = "sin(pi)";
        TestCommonTools.consolePrintTestSynStart(324, testDescr + " " + expStr);
        Argument pi = new Argument("pi=3");
        Expression e = new Expression(expStr, pi);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORD))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0325() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE + ARGUMENT_WAS_EXPECTED";
        String expStr = "2+x(3)";
        TestCommonTools.consolePrintTestSynStart(325, testDescr + " " + expStr);
        Argument x = new Argument("x=3");
        Expression e = new Expression(expStr, x);
        e.disableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE) && errorMessage.contains(stringResources.ARGUMENT_WAS_EXPECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0326() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "STARTING_SYNTAX_CHECK_DEPENDENT_ARGUMENT";
        String expStr = "2*y";
        TestCommonTools.consolePrintTestSynStart(326, testDescr + " " + expStr);
        Argument x = new Argument("x=3");
        Argument y = new Argument("y = 2*x", x);
        Expression e = new Expression(expStr, y);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.STARTING_SYNTAX_CHECK_DEPENDENT_ARGUMENT))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0327() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ARGUMENT_WITH_EXTENDED_BODY_NO_ERRORS";
        String expStr = "2*x";
        TestCommonTools.consolePrintTestSynStart(327, testDescr + " " + expStr);
        Argument x = new Argument("x", new PiMultArgExt());
        Expression e = new Expression(expStr, x);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ARGUMENT_WITH_EXTENDED_BODY_NO_ERRORS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0328() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "RECURSIVE_ARGUMENT_EXPECTING_1_PARAMETER";
        String expStr = "2*a";
        TestCommonTools.consolePrintTestSynStart(328, testDescr + " " + expStr);
        RecursiveArgument a = new RecursiveArgument("a(n) = n*a(n-1)");
        a.addBaseCase(1, 1);
        Expression e = new Expression(expStr, a);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.RECURSIVE_ARGUMENT_EXPECTING_1_PARAMETER))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0329() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "STARTING_SYNTAX_CHECK_RECURSIVE_ARGUMENT";
        String expStr = "2+a(2)";
        TestCommonTools.consolePrintTestSynStart(329, testDescr + " " + expStr);
        RecursiveArgument a = new RecursiveArgument("a(n) = n*a(n-1)");
        a.addBaseCase(1, 1);
        Expression e = new Expression(expStr, a);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.STARTING_SYNTAX_CHECK_RECURSIVE_ARGUMENT))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0330() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "USER_DEFINED_FUNCTION_EXPECTING_AT_LEAST_ONE_ARGUMENT";
        String expStr = "2*f";
        TestCommonTools.consolePrintTestSynStart(330, testDescr + " " + expStr);
        Function f = new Function("f(x,y) = 2*x+3*y");
        Expression e = new Expression(expStr, f);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.USER_DEFINED_FUNCTION_EXPECTING_AT_LEAST_ONE_ARGUMENT))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0331() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "INCORRECT_NUMBER_OF_PARAMETERS_IN_USER_DEFINED_FUNCTION";
        String expStr = "2*f(1,2,3,4)";
        TestCommonTools.consolePrintTestSynStart(331, testDescr + " " + expStr);
        Function f = new Function("f(x,y) = 2*x+3*y");
        Expression e = new Expression(expStr, f);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.INCORRECT_NUMBER_OF_PARAMETERS_IN_USER_DEFINED_FUNCTION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0332() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "STARTING_SYNTAX_CHECK_VARIADIC_USER_DEFINED_FUNCTION";
        String expStr = "2*f(1,2)";
        TestCommonTools.consolePrintTestSynStart(332, testDescr + " " + expStr);
        Function f = new Function("f(...) = [npar]");
        Expression e = new Expression(expStr, f);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.STARTING_SYNTAX_CHECK_VARIADIC_USER_DEFINED_FUNCTION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0333() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE + USER_CONSTANT_WAS_EXPECTED";
        String expStr = "2+a(3)";
        TestCommonTools.consolePrintTestSynStart(333, testDescr + " " + expStr);
        Constant a = new Constant("a = 2");
        Expression e = new Expression(expStr, a);
        e.disableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE) && errorMessage.contains(stringResources.USER_CONSTANT_WAS_EXPECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0334() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "UNARY_FUNCTION_EXPECTS_1_PARAMETER";
        String expStr = "sin(1,2)";
        TestCommonTools.consolePrintTestSynStart(334, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.UNARY_FUNCTION_EXPECTS_1_PARAMETER))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0335() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "BINARY_FUNCTION_EXPECTS_2_PARAMETERS";
        String expStr = "C(1)";
        TestCommonTools.consolePrintTestSynStart(335, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.BINARY_FUNCTION_EXPECTS_2_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0336() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "TERNARY_FUNCTION_EXPECTS_3_PARAMETERS";
        String expStr = "if(1,2)";
        TestCommonTools.consolePrintTestSynStart(336, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.TERNARY_FUNCTION_EXPECTS_3_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0337() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "AT_LEAST_ONE_ARGUMENT_WAS_EXPECTED";
        String expStr = "2*min";
        TestCommonTools.consolePrintTestSynStart(337, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.AT_LEAST_ONE_ARGUMENT_WAS_EXPECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0338() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DERIVATIVE_OPERATOR_EXPECTS_2_OR_3_OR_4_OR_5_CALCULUS_PARAMETERS";
        String expStr = "2*der(1)";
        TestCommonTools.consolePrintTestSynStart(338, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DERIVATIVE_OPERATOR_EXPECTS_2_OR_3_OR_4_OR_5_CALCULUS_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0339() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DERIVATIVE_OPERATOR_EXPECTS_2_OR_3_OR_4_OR_5_CALCULUS_PARAMETERS";
        String expStr = "2*der(1,2,3,4,5,6)";
        TestCommonTools.consolePrintTestSynStart(339, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DERIVATIVE_OPERATOR_EXPECTS_2_OR_3_OR_4_OR_5_CALCULUS_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0340() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "der(sin(x), x)";
        TestCommonTools.consolePrintTestSynStart(340, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0341() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION";
        String expStr = "sum(pi, 1, 10, pi*2)";
        TestCommonTools.consolePrintTestSynStart(341, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0342() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION";
        String expStr = "2*int(sin(pi), pi, 1, 10)";
        TestCommonTools.consolePrintTestSynStart(342, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0343() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION";
        String expStr = "2*solve(sin(pi), pi, 1, 10)";
        TestCommonTools.consolePrintTestSynStart(343, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0344() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION";
        String expStr = "prod(pi, 1, 10, pi)";
        TestCommonTools.consolePrintTestSynStart(344, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0345() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION";
        String expStr = "mini(pi, 1, 10, pi)";
        TestCommonTools.consolePrintTestSynStart(345, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0346() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION";
        String expStr = "maxi(pi, 1, 10, pi)";
        TestCommonTools.consolePrintTestSynStart(346, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0347() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION";
        String expStr = "vari(pi, 1, 10, pi)";
        TestCommonTools.consolePrintTestSynStart(347, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0348() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION";
        String expStr = "avg(pi, 1, 10, pi)";
        TestCommonTools.consolePrintTestSynStart(348, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0349() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION";
        String expStr = "stdi(pi, 1, 10, pi)";
        TestCommonTools.consolePrintTestSynStart(349, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0350() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "sum(2+x, 1, 10, pi*2)";
        TestCommonTools.consolePrintTestSynStart(350, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0351() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "int(2, 2+x, 1, 10)";
        TestCommonTools.consolePrintTestSynStart(351, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0352() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "solve(2, 2+x, 1, 10)";
        TestCommonTools.consolePrintTestSynStart(352, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0353() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "prod(2+x, 1, 10, pi*2)";
        TestCommonTools.consolePrintTestSynStart(353, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0354() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "mini(2+x, 1, 10, pi*2)";
        TestCommonTools.consolePrintTestSynStart(354, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0355() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "maxi(2+x, 1, 10, pi*2)";
        TestCommonTools.consolePrintTestSynStart(355, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0356() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "vari(2+x, 1, 10, pi*2)";
        TestCommonTools.consolePrintTestSynStart(356, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0357() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "avg(2+x, 1, 10, pi*2)";
        TestCommonTools.consolePrintTestSynStart(357, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0358() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION + INVALID_TOKEN";
        String expStr = "stdi(2+x, 1, 10, pi*2)";
        TestCommonTools.consolePrintTestSynStart(358, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION) && errorMessage.contains(stringResources.INVALID_TOKEN))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0359() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS";
        String expStr = "dern(1, 2)*2";
        TestCommonTools.consolePrintTestSynStart(359, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0360() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS";
        String expStr = "dern(1, 2, 3, 4)*2";
        TestCommonTools.consolePrintTestSynStart(360, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0361() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS";
        String expStr = "dern(1, 2, 3, 4, 5, 6)*2";
        TestCommonTools.consolePrintTestSynStart(361, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0362() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION";
        String expStr = "dern(sin(pi), 2, pi)*2";
        TestCommonTools.consolePrintTestSynStart(362, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0363() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "INTEGRAL_SOLVE_OPERATOR_EXPECTS_4_CALCULUS_PARAMETERS";
        String expStr = "2*int(1,2)";
        TestCommonTools.consolePrintTestSynStart(363, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.INTEGRAL_SOLVE_OPERATOR_EXPECTS_4_CALCULUS_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0364() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "INTEGRAL_SOLVE_OPERATOR_EXPECTS_4_CALCULUS_PARAMETERS";
        String expStr = "2*solve(1,2)";
        TestCommonTools.consolePrintTestSynStart(364, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.INTEGRAL_SOLVE_OPERATOR_EXPECTS_4_CALCULUS_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0365() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS";
        String expStr = "diff(sin(x))";
        TestCommonTools.consolePrintTestSynStart(365, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0366() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS";
        String expStr = "difb(sin(x))";
        TestCommonTools.consolePrintTestSynStart(366, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0367() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS";
        String expStr = "diff(sin(x),2,3,4)";
        TestCommonTools.consolePrintTestSynStart(367, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0368() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS";
        String expStr = "difb(sin(x),2,3,4)";
        TestCommonTools.consolePrintTestSynStart(368, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0369() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "FORWARD_BACKWARD_DIFFERENCE_ARGUMENT_WAS_EXPECTED";
        String expStr = "diff(sin(2), pi, 2)";
        TestCommonTools.consolePrintTestSynStart(369, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.FORWARD_BACKWARD_DIFFERENCE_ARGUMENT_WAS_EXPECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0370() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "FORWARD_BACKWARD_DIFFERENCE_ARGUMENT_WAS_EXPECTED";
        String expStr = "difb(sin(2), pi, 2)";
        TestCommonTools.consolePrintTestSynStart(370, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.FORWARD_BACKWARD_DIFFERENCE_ARGUMENT_WAS_EXPECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0371() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "LEXICAL_ERROR_HAS_BEEN_FOUND + ERRORS_HAVE_BEEN_FOUND + WAS_EXPECTING";
        String expStr = "sin(";
        TestCommonTools.consolePrintTestSynStart(371, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND) && errorMessage.contains(stringResources.ERRORS_HAVE_BEEN_FOUND) && errorMessage.contains(stringResources.WAS_EXPECTING))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0372() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "NO_ERRORS_DETECTED";
        String expStr = "sin(pi)";
        TestCommonTools.consolePrintTestSynStart(372, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0373() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "ERRORS_HAVE_BEEN_FOUND";
        String expStr = "sin(2,3)";
        TestCommonTools.consolePrintTestSynStart(373, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.ERRORS_HAVE_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0374() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "Function name    1fa";
        TestCommonTools.consolePrintTestSynStart(374, expStr);
        Function f = new Function("1fa","2*x", "x");
        String msg = f.getErrorMessage();
        Expression e = new Expression("f(1)", f);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (syn == reg && msg.contains(stringResources.INVALID_FUNCTION_NAME) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0375() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x()=y+z";
        TestCommonTools.consolePrintTestSynStart(375, expStr);
        Constant x = new Constant(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (syn == reg && msg.contains(stringResources.INVALID_CONSTANT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0376() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(1,2,3)=y+z";
        TestCommonTools.consolePrintTestSynStart(376, expStr);
        Constant x = new Constant(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (syn == reg && msg.contains(stringResources.INVALID_CONSTANT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0377() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "x(=y+z";
        TestCommonTools.consolePrintTestSynStart(377, expStr);
        Constant x = new Constant(expStr);
        String msg = x.getErrorMessage();
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (syn == reg && msg.contains(stringResources.INVALID_CONSTANT_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0378() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f=y+z";
        TestCommonTools.consolePrintTestSynStart(378, expStr);
        Function f = new Function(expStr);
        String msg = f.getErrorMessage();
        Expression e = new Expression("f", f);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (syn == reg && msg.contains(stringResources.INVALID_FUNCTION_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0379() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f()=y+z";
        TestCommonTools.consolePrintTestSynStart(379, expStr);
        Function f = new Function(expStr);
        String msg = f.getErrorMessage();
        Expression e = new Expression("f", f);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (syn == reg && msg.contains(stringResources.INVALID_FUNCTION_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0380() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "f(1,2,3)=y+z";
        TestCommonTools.consolePrintTestSynStart(380, expStr);
        Function f = new Function(expStr);
        String msg = f.getErrorMessage();
        Expression e = new Expression("f", f);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        StringResources stringResources = StringModel.getStringResources();
        if (syn == reg && msg.contains(stringResources.INVALID_FUNCTION_DEFINITION) && msg.contains(stringResources.PATTERN_DOES_NOT_MATCH) && msg.contains(stringResources.PATTERN_EXAMPLES))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0381() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Argument forceDependent = true - #1";
        String expStr = "x";
        TestCommonTools.consolePrintTestSynStart(380, testDescr + " " + expStr);
        Argument x = new Argument(expStr, true);
        Expression e = new Expression("x", x);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg && x.getArgumentName().equals("x") && x.getArgumentType() == Argument.FREE_ARGUMENT)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0382() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Argument forceDependent = true - #2";
        String expStr = "x = 2";
        TestCommonTools.consolePrintTestSynStart(381, testDescr + " " + expStr);
        Argument x = new Argument(expStr, true);
        Expression e = new Expression("x", x);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg && x.getArgumentName().equals("x") && x.getArgumentType() == Argument.DEPENDENT_ARGUMENT && x.getArgumentValue() == 2)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0383() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Argument forceDependent = false - #1";
        String expStr = "x = 2";
        TestCommonTools.consolePrintTestSynStart(382, testDescr + " " + expStr);
        Argument x = new Argument(expStr, false);
        Expression e = new Expression("x", x);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg && x.getArgumentName().equals("x") && x.getArgumentType() == Argument.FREE_ARGUMENT && x.getArgumentValue() == 2)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0384() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Argument forceDependent = false - #2";
        String expStr = "x = 2*y";
        TestCommonTools.consolePrintTestSynStart(383, testDescr + " " + expStr);
        Argument y = new Argument("y = 1");
        Argument x = new Argument(expStr, false, y);
        Expression e = new Expression("x", x);
        boolean reg = true;
        boolean syn = e.checkSyntax();
        if (syn == reg && x.getArgumentName().equals("x") && x.getArgumentType() == Argument.DEPENDENT_ARGUMENT && x.getArgumentValue() == 2)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0385() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Argument forceDependent = true - #3";
        String expStr = "x( = 2)";
        TestCommonTools.consolePrintTestSynStart(384, testDescr + " " + expStr);
        Argument x = new Argument(expStr);
        Expression e = new Expression("x", x);
        boolean reg = false;
        boolean syn = x.checkSyntax();
        mXparser.consolePrintln(x.getErrorMessage() + " = " + syn);
        if (syn == reg)
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0386() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE";
        String expStr = "2 pi*sin(pi)";
        TestCommonTools.consolePrintTestSynStart(386, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        e.disableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0387() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Implied Multiplication with blank spaces";
        String expStr = "2 pi*sin(pi)";
        TestCommonTools.consolePrintTestSynStart(387, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        e.enableImpliedMultiplicationMode();
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0388() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Division symbol, Central and Eastern Europe";
        String expStr = "4:2";
        TestCommonTools.consolePrintTestSynStart(388, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0389() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Division symbol, Central and Eastern Europe";
        String expStr = "4.0:-2";
        TestCommonTools.consolePrintTestSynStart(389, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0390() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Division symbol, Central and Eastern Europe";
        String expStr = "pi:e";
        TestCommonTools.consolePrintTestSynStart(390, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0391() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Division symbol, Central and Eastern Europe";
        String expStr = "sin(pi:e)";
        TestCommonTools.consolePrintTestSynStart(391, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0392() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Division symbol, Central and Eastern Europe";
        String expStr = "sin(pi:)";
        TestCommonTools.consolePrintTestSynStart(392, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0393() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Division symbol, Central and Eastern Europe";
        String expStr = "sin(:e)";
        TestCommonTools.consolePrintTestSynStart(392, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0394() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NAND";
        String expStr = "4@~&2";
        TestCommonTools.consolePrintTestSynStart(394, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0395() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NAND";
        String expStr = "4.0@~&-2";
        TestCommonTools.consolePrintTestSynStart(395, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0396() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NAND";
        String expStr = "pi@~&e";
        TestCommonTools.consolePrintTestSynStart(396, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0397() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NAND";
        String expStr = "sin(pi@~&e)";
        TestCommonTools.consolePrintTestSynStart(397, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0398() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NAND";
        String expStr = "sin(pi@~&)";
        TestCommonTools.consolePrintTestSynStart(398, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0399() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NAND";
        String expStr = "sin(@~&e)";
        TestCommonTools.consolePrintTestSynStart(399, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0400() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NOR";
        String expStr = "4@~|2";
        TestCommonTools.consolePrintTestSynStart(400, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0401() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NOR";
        String expStr = "4.0@~|-2";
        TestCommonTools.consolePrintTestSynStart(401, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0402() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NOR";
        String expStr = "pi@~|e";
        TestCommonTools.consolePrintTestSynStart(402, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0403() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NOR";
        String expStr = "sin(pi@~|e)";
        TestCommonTools.consolePrintTestSynStart(403, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn404() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NOR";
        String expStr = "sin(pi@~|)";
        TestCommonTools.consolePrintTestSynStart(404, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0405() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise NOR";
        String expStr = "sin(@~|e)";
        TestCommonTools.consolePrintTestSynStart(405, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0406() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise XNOR";
        String expStr = "4@~^2";
        TestCommonTools.consolePrintTestSynStart(406, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0407() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise XNOR";
        String expStr = "4.0@~^-2";
        TestCommonTools.consolePrintTestSynStart(407, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0408() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise XNOR";
        String expStr = "pi@~^e";
        TestCommonTools.consolePrintTestSynStart(408, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0409() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise XNOR";
        String expStr = "sin(pi@~^e)";
        TestCommonTools.consolePrintTestSynStart(409, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn410() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise XNOR";
        String expStr = "sin(pi@~^)";
        TestCommonTools.consolePrintTestSynStart(410, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0411() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Bitwise XNOR";
        String expStr = "sin(@~^e)";
        TestCommonTools.consolePrintTestSynStart(411, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0412() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Integer division";
        String expStr = "4\\2";
        TestCommonTools.consolePrintTestSynStart(412, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0413() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Integer division";
        String expStr = "4.0\\-2";
        TestCommonTools.consolePrintTestSynStart(413, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0414() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Integer division";
        String expStr = "pi\\e";
        TestCommonTools.consolePrintTestSynStart(414, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0415() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Integer division";
        String expStr = "sin(pi\\e)";
        TestCommonTools.consolePrintTestSynStart(415, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = true;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.NO_ERRORS_DETECTED))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn416() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Integer division";
        String expStr = "sin(pi\\)";
        TestCommonTools.consolePrintTestSynStart(416, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0417() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Integer division";
        String expStr = "sin(\\e)";
        TestCommonTools.consolePrintTestSynStart(417, testDescr + " " + expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean reg = false;
        StringResources stringResources = StringModel.getStringResources();
        String errorMessage = e.getErrorMessage();
        if (syn == reg && errorMessage.contains(stringResources.LEXICAL_ERROR_HAS_BEEN_FOUND))
            testResult = true;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }
    @Test
    @org.junit.jupiter.api.Timeout(20)
    public void testSyn0418() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Long numeric literals and implied multiplication - GHSA-7fcj-crmh-pvhp";
        TestCommonTools.consolePrintTestSynStart(418, testDescr);
        Expression testExp = null;
        boolean syn = false;
        boolean reg = false;
        try {
            char[] digits = new char[40000];
            java.util.Arrays.fill(digits, '0');
            String zeros = new String(digits);
            String[] literals = {zeros + "1", "0." + zeros + "1", "1e-" + zeros + "2",
                    zeros + "1pi", zeros + "1e"};
            double[] values = {1, 0, 0.01, Math.PI, Math.E};
            for (int i = 0; i < literals.length; i++) {
                Expression expression = new Expression(literals[i]);
                testExp = expression;
                Assertions.assertTrue(expression.checkSyntax());
                Assertions.assertEquals(values[i], expression.calculate(), 1e-14);
                Assertions.assertEquals(i < 3 ? 1 : 3, expression.getCopyOfInitialTokens().size());
            }
            mXparser.disableAttemptToFixExpStrMode();
            Expression invalid = new Expression(zeros + "1e+");
            testExp = invalid;
            syn = invalid.checkSyntax();
            Assertions.assertFalse(syn);
            Assertions.assertTrue(Double.isNaN(invalid.calculate()));
            Assertions.assertEquals(4, invalid.getCopyOfInitialTokens().size());
            testResult = true;
        } finally {
            if (testExp != null) TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, testExp);
            TestCommonTools.testSynSettingsInit();
        }
    }
    @Test
    public void testSyn0419() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Numeric literal boundaries and compatibility - GHSA-7fcj-crmh-pvhp";
        TestCommonTools.consolePrintTestSynStart(419, testDescr);
        Expression testExp = null;
        boolean syn = false;
        boolean reg = false;
        try {
            String[] expressions = {"00012", ".5", "1-2", "-1+2", "(-2)+3", "1e-2+3",
                    "1e", "1e+", "1e-", "1e++2", "1.2.3", "1_2", "2_1_2", "1_2pi", "b.101"};
            double[] values = {12, .5, -1, 1, 1, 3.01, Math.E, Math.E, Math.E, 100, .36,
                    .5, 2.5, Math.PI / 2, 5};
            for (int i = 0; i < expressions.length; i++) {
                Expression expression = new Expression(expressions[i]);
                testExp = expression;
                Assertions.assertTrue(expression.checkSyntax(), expressions[i]);
                Assertions.assertEquals(values[i], expression.calculate(), 1e-13, expressions[i]);
            }
            for (String str : new String[]{"1.", "1.e2", "1..2", "pi12", "1e2e3"}) {
                Expression expression = new Expression(str);
                testExp = expression;
                Assertions.assertFalse(expression.checkSyntax(), str);
                Assertions.assertTrue(Double.isNaN(expression.calculate()), str);
            }
            Expression adjacent = new Expression("12pi");
            testExp = adjacent;
            adjacent.disableImpliedMultiplicationMode();
            syn = adjacent.checkSyntax();
            Assertions.assertFalse(syn);
            Assertions.assertEquals(1, adjacent.getCopyOfInitialTokens().size());
            testResult = true;
        } finally {
            if (testExp != null) TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, testExp);
            TestCommonTools.testSynSettingsInit();
        }
    }
    @Test
    public void testSyn0420() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "NANCOAL lexical syntax through Expression (no evaluator)";
        TestCommonTools.consolePrintTestSynStart(420, testDescr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression testExp = new Expression("1??2");
        boolean allPassed = true;
        for (String text : new String[] {"1??2", "a??b??c", "(1??2)+3", "\u03c0??2"})
            allPassed &= new Expression(text).checkLexSyntax();
        for (String text : new String[] {"1??", "??2", "1???2"})
            allPassed &= !new Expression(text).checkLexSyntax();
        testResult = allPassed;
        TestCommonTools.consolePrintTestSynEnd(allPassed, true, testResult, testExp);
        Assertions.assertTrue(testResult);
    }


    @Test
    public void testSyn0421() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "NaN-coalescing contextual syntax";
        TestCommonTools.consolePrintTestSynStart(421, testDescr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression testExp = new Expression("1");
        boolean ok = true;
        for (String input : new String[] {"1??2", "[NaN]??2", "(1??2)+3", "min(1??2,3)", "1??2??3", "π??2"}) ok &= new Expression(input).checkSyntax();
        for (String input : new String[] {"1??", "??2", "1???2", "1??unknown", "1??sin(1,2)"}) ok &= !new Expression(input).checkSyntax();
        testResult = ok;
        TestCommonTools.consolePrintTestSynEnd(ok, true, testResult, testExp);
        Assertions.assertTrue(testResult);
    }
    @Test
    public void testSyn0422() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "atan2 contextual syntax and arity";
        TestCommonTools.consolePrintTestSynStart(422, testDescr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression testExp = new Expression("1");
        boolean ok = true;
        for (String input : new String[] {"atan2(1,2)", "atan2(1;2)", "atan2(sin(1),2)", "atan2(1??2,3)"}) ok &= new Expression(input).checkSyntax();
        for (String input : new String[] {"atan2()", "atan2(1)", "atan2(1,2,3)", "atan2(1,unknown)", "atan2(,2)"}) ok &= !new Expression(input).checkSyntax();
        testResult = ok;
        TestCommonTools.consolePrintTestSynEnd(ok, true, testResult, testExp);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0423() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Multiple duplicate keywords use ordinal order";
        String expStr = "B+a";
        TestCommonTools.consolePrintTestSynStart(423, testDescr + " " + expStr);
        Expression e = new Expression(expStr, new Argument("a", 1), new Argument("B", 2),
                new Argument("a", 3), new Argument("B", 4));
        boolean syn = e.checkSyntax();
        boolean reg = false;
        String errorMessage = e.getErrorMessage();
        StringResources stringResources = StringModel.getStringResources();
        testResult = syn == reg && errorMessage.contains(stringResources.DUPLICATED_KEYWORD)
                && errorMessage.contains("'B'") && !errorMessage.contains("'a'");
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }


    @Test
    public void testSyn0424() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Keyword candidates preserve prefix boundaries and Unicode";
        TestCommonTools.consolePrintTestSynStart(424, testDescr);
        Argument x = new Argument("x", 2);
        Argument xx = new Argument("xx", 5);
        Expression expression = new Expression("xx+x+sin(pi/2)+sinh(0)+sqrt(4)+√(9)+xx+x", x, xx);
        boolean syntax = expression.checkSyntax();
        testResult = syntax && expression.calculate() == 20;
        x.setArgumentName("z");
        expression.setExpressionString("xx+z+sin(pi/2)+sinh(0)+sqrt(4)+√(9)+xx+z");
        syntax = expression.checkSyntax();
        testResult &= syntax && expression.calculate() == 20;
        TestCommonTools.consolePrintTestSynEnd(syntax, true, testResult, expression);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0425() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Nested arity counts only separators at the current level";
        TestCommonTools.consolePrintTestSynStart(425, testDescr);
        String nested = "2";
        for (int i = 0; i < 20; i++)
            nested = "max(" + nested + ",1)";
        Expression expression = new Expression(nested);
        testResult = expression.checkSyntax() && expression.calculate() == 2;
        expression.setExpressionString("sin(" + nested + ",1)");
        boolean syntax = expression.checkSyntax();
        testResult &= !syntax && expression.getErrorMessage().contains(
                StringModel.getStringResources().UNARY_FUNCTION_EXPECTS_1_PARAMETER);
        TestCommonTools.consolePrintTestSynEnd(syntax, false, testResult, expression);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0426() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Deferred syntax diagnostics retain token indices and error order";
        TestCommonTools.consolePrintTestSynStart(426, testDescr);
        Expression expression = new Expression("sin(1,2)+cos(3,4)");
        boolean syntax = expression.checkSyntax();
        StringResources resources = StringModel.getStringResources();
        String error = expression.getErrorMessage();
        int first = error.indexOf(resources.TOKEN + " 'sin', " + resources.INDEX + " 1: "
                + resources.UNARY_FUNCTION_EXPECTS_1_PARAMETER);
        int second = error.indexOf(resources.TOKEN + " 'cos', " + resources.INDEX + " 8: "
                + resources.UNARY_FUNCTION_EXPECTS_1_PARAMETER);
        testResult = !syntax && first >= 0 && second > first;
        TestCommonTools.consolePrintTestSynEnd(syntax, false, testResult, expression);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0427() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Implied keyword lookup retains longest matches and function boundaries";
        TestCommonTools.consolePrintTestSynStart(427, testDescr);
        Argument x = new Argument("x", 2);
        Argument x3 = new Argument("x3", 3);
        Argument alpha = new Argument("α", 4);
        String suffix = "+0+0+0+0+0+0+0+0+0";
        Expression expression = new Expression("xpi+xsin(pi/2)+x3pi" + suffix, x, x3, alpha);
        boolean syntax = expression.checkSyntax();
        testResult = syntax && expression.getCanonicalExpressionString().equals("x*pi+x*sin(pi/2)+x3*pi" + suffix);
        expression.addArguments(new Argument("xpi", 7));
        syntax = expression.checkSyntax();
        testResult &= syntax && expression.getCanonicalExpressionString().equals("xpi+x*sin(pi/2)+x3*pi" + suffix);
        expression.setExpressionString("xh.FF+αpi" + suffix);
        testResult &= expression.getCanonicalExpressionString().equals("x*h.FF+α*pi" + suffix);
        TestCommonTools.consolePrintTestSynEnd(syntax, true, testResult, expression);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0428() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String testDescr = "Short grammar validation preserves diagnostics and local definitions";
        TestCommonTools.consolePrintTestSynStart(428, testDescr);
        Expression expression = new Expression("2*(a+1)");
        testResult = expression.checkLexSyntax();
        testResult &= !new Expression("2*(a+1)").checkSyntax();
        Expression defined = new Expression("2*(a+1)", new Argument("a", 4));
        testResult &= defined.checkSyntax() && defined.calculate() == 10;
        expression.setExpressionString("2+3)");
        testResult &= !expression.checkLexSyntax() && expression.getErrorMessage().contains("<EOL>");
        String errorMessage = expression.getErrorMessage();
        expression.setExpressionString("2+3)");
        testResult &= !expression.checkLexSyntax() && errorMessage.equals(expression.getErrorMessage());
        expression.setExpressionString("2*(a+1)");
        testResult &= expression.checkLexSyntax();
        expression.setExpressionString("2+@");
        testResult &= !expression.checkLexSyntax();
        expression.setExpressionString("3*4%");
        testResult &= expression.checkLexSyntax();
        expression.setExpressionString("2*(a+1)");
        testResult &= expression.checkLexSyntax();

        Expression cleaning = new Expression("2+");
        cleaning.enableAttemptToFixExpStrMode();
        testResult &= cleaning.checkLexSyntax();
        cleaning.disableAttemptToFixExpStrMode();
        testResult &= !cleaning.checkLexSyntax();
        Function function = new Function("g(x)=x+3)");
        Expression nested = new Expression("g(2)+g(3)", function);
        testResult &= !nested.checkSyntax() && !nested.checkSyntax();

        String longLiteral = "1";
        for (int i = 1; i < 256; i++) longLiteral += "0";
        expression.setExpressionString(longLiteral.substring(1));
        testResult &= expression.checkLexSyntax();
        expression.setExpressionString(longLiteral);
        boolean syntax = expression.checkLexSyntax();
        testResult &= syntax;
        TestCommonTools.consolePrintTestSynEnd(syntax, true, testResult, expression);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0429() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(2+3";
        TestCommonTools.consolePrintTestSynStart(429, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0430() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2*(3+4))";
        TestCommonTools.consolePrintTestSynStart(430, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0431() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin((pi/2)";
        TestCommonTools.consolePrintTestSynStart(431, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0432() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1+())";
        TestCommonTools.consolePrintTestSynStart(432, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0433() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "((2+3)*4]";
        TestCommonTools.consolePrintTestSynStart(433, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0434() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2(3+4";
        TestCommonTools.consolePrintTestSynStart(434, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0435() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(2+3)(4+5";
        TestCommonTools.consolePrintTestSynStart(435, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0436() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(2+3))sin(pi)";
        TestCommonTools.consolePrintTestSynStart(436, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0437() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "((2),(3))";
        TestCommonTools.consolePrintTestSynStart(437, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0438() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(2;3)+4";
        TestCommonTools.consolePrintTestSynStart(438, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0439() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin()";
        TestCommonTools.consolePrintTestSynStart(439, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0440() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "log(,2)";
        TestCommonTools.consolePrintTestSynStart(440, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0441() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "min(1,,2)";
        TestCommonTools.consolePrintTestSynStart(441, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0442() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "max(1;2;)";
        TestCommonTools.consolePrintTestSynStart(442, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0443() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "if(1,;2,3)";
        TestCommonTools.consolePrintTestSynStart(443, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0444() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "log(2;8, )";
        TestCommonTools.consolePrintTestSynStart(444, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0445() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "min(\t1,\n;2)";
        TestCommonTools.consolePrintTestSynStart(445, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0446() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i,1,3;i+;2)";
        TestCommonTools.consolePrintTestSynStart(446, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0447() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "min(max(1,2);;3)";
        TestCommonTools.consolePrintTestSynStart(447, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0448() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod(i;1;3;)";
        TestCommonTools.consolePrintTestSynStart(448, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0449() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(.+2)";
        TestCommonTools.consolePrintTestSynStart(449, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0450() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1.+2";
        TestCommonTools.consolePrintTestSynStart(450, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0451() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1.e-3+2";
        TestCommonTools.consolePrintTestSynStart(451, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0452() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = ".e3+1";
        TestCommonTools.consolePrintTestSynStart(452, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0453() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1e+*2";
        TestCommonTools.consolePrintTestSynStart(453, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0454() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = ".5E- /2";
        TestCommonTools.consolePrintTestSynStart(454, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0455() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2e.+3";
        TestCommonTools.consolePrintTestSynStart(455, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0456() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1.2..3";
        TestCommonTools.consolePrintTestSynStart(456, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0457() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1e2. + 3";
        TestCommonTools.consolePrintTestSynStart(457, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0458() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2.5e+;3";
        TestCommonTools.consolePrintTestSynStart(458, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0459() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b2..101";
        TestCommonTools.consolePrintTestSynStart(459, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0460() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "o.8.";
        TestCommonTools.consolePrintTestSynStart(460, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0461() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "h.G1+1";
        TestCommonTools.consolePrintTestSynStart(461, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0462() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b16.G+1";
        TestCommonTools.consolePrintTestSynStart(462, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0463() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b36._Z";
        TestCommonTools.consolePrintTestSynStart(463, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0464() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b.101+o..7";
        TestCommonTools.consolePrintTestSynStart(464, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0465() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1_2.";
        TestCommonTools.consolePrintTestSynStart(465, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0466() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2_1_3._4";
        TestCommonTools.consolePrintTestSynStart(466, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0467() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1_2.3..4";
        TestCommonTools.consolePrintTestSynStart(467, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0468() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1_2_3_4.5.";
        TestCommonTools.consolePrintTestSynStart(468, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0469() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3+*2";
        TestCommonTools.consolePrintTestSynStart(469, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0470() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3/*2";
        TestCommonTools.consolePrintTestSynStart(470, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0471() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3^/2";
        TestCommonTools.consolePrintTestSynStart(471, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0472() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3^^^2";
        TestCommonTools.consolePrintTestSynStart(472, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0473() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3**2";
        TestCommonTools.consolePrintTestSynStart(473, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0474() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3#%2";
        TestCommonTools.consolePrintTestSynStart(474, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0475() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1===1";
        TestCommonTools.consolePrintTestSynStart(475, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0476() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2<>==3";
        TestCommonTools.consolePrintTestSynStart(476, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0477() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2><3";
        TestCommonTools.consolePrintTestSynStart(477, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0478() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1??/2";
        TestCommonTools.consolePrintTestSynStart(478, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0479() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "~";
        TestCommonTools.consolePrintTestSynStart(479, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0480() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "~@~1";
        TestCommonTools.consolePrintTestSynStart(480, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0481() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u00ac\u00ac1";
        TestCommonTools.consolePrintTestSynStart(481, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0482() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "@~\u221a4";
        TestCommonTools.consolePrintTestSynStart(482, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0483() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2!%";
        TestCommonTools.consolePrintTestSynStart(483, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0484() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2%!!";
        TestCommonTools.consolePrintTestSynStart(484, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0485() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "!4";
        TestCommonTools.consolePrintTestSynStart(485, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0486() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "%4";
        TestCommonTools.consolePrintTestSynStart(486, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0487() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "-~1";
        TestCommonTools.consolePrintTestSynStart(487, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0488() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "4!\u221a9";
        TestCommonTools.consolePrintTestSynStart(488, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0489() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2\u03bb\u2081";
        TestCommonTools.consolePrintTestSynStart(489, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0490() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin\uff08\u03c0\uff09";
        TestCommonTools.consolePrintTestSynStart(490, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0491() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u03c0\uff0b1";
        TestCommonTools.consolePrintTestSynStart(491, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0492() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "4\u22122";
        TestCommonTools.consolePrintTestSynStart(492, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0493() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "r\u00e9sultat+1";
        TestCommonTools.consolePrintTestSynStart(493, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0494() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u03c0\u2264\u22653";
        TestCommonTools.consolePrintTestSynStart(494, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0495() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(\u03d5)";
        TestCommonTools.consolePrintTestSynStart(495, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0496() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2\u00b7\u03c0";
        TestCommonTools.consolePrintTestSynStart(496, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0497() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "rate\u2082+1";
        TestCommonTools.consolePrintTestSynStart(497, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0498() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u221a(16)\u221b()";
        TestCommonTools.consolePrintTestSynStart(498, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0499() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[]";
        TestCommonTools.consolePrintTestSynStart(499, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0500() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[%%%]";
        TestCommonTools.consolePrintTestSynStart(500, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0501() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[2m]";
        TestCommonTools.consolePrintTestSynStart(501, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0502() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[!m]";
        TestCommonTools.consolePrintTestSynStart(502, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0503() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[[m]]";
        TestCommonTools.consolePrintTestSynStart(503, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0504() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[m=2]";
        TestCommonTools.consolePrintTestSynStart(504, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0505() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[m??2]";
        TestCommonTools.consolePrintTestSynStart(505, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0506() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[m/s2";
        TestCommonTools.consolePrintTestSynStart(506, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0507() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[m/s2]]";
        TestCommonTools.consolePrintTestSynStart(507, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0508() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[m;2]";
        TestCommonTools.consolePrintTestSynStart(508, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0509() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1&&&0";
        TestCommonTools.consolePrintTestSynStart(509, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0510() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1|||0";
        TestCommonTools.consolePrintTestSynStart(510, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0511() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1<-->0";
        TestCommonTools.consolePrintTestSynStart(511, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0512() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1-//>0";
        TestCommonTools.consolePrintTestSynStart(512, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0513() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1<//-0";
        TestCommonTools.consolePrintTestSynStart(513, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0514() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1@<2";
        TestCommonTools.consolePrintTestSynStart(514, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0515() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1@>>=2";
        TestCommonTools.consolePrintTestSynStart(515, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0516() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1@~&|2";
        TestCommonTools.consolePrintTestSynStart(516, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0517() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1(+)(+)0";
        TestCommonTools.consolePrintTestSynStart(517, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0518() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1???0";
        TestCommonTools.consolePrintTestSynStart(518, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0519() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der+(,2)";
        TestCommonTools.consolePrintTestSynStart(519, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0520() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u2202-(x;)";
        TestCommonTools.consolePrintTestSynStart(520, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0521() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "read.value(2)";
        TestCommonTools.consolePrintTestSynStart(521, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0522() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "gain$2+1";
        TestCommonTools.consolePrintTestSynStart(522, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0523() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "_x'=2";
        TestCommonTools.consolePrintTestSynStart(523, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0524() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "mean?(1,2)";
        TestCommonTools.consolePrintTestSynStart(524, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0525() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1++2";
        TestCommonTools.consolePrintTestSynStart(525, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0526() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "max(3,- -2)";
        TestCommonTools.consolePrintTestSynStart(526, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0527() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3+ -4";
        TestCommonTools.consolePrintTestSynStart(527, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0528() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "min(2,3)-+4";
        TestCommonTools.consolePrintTestSynStart(528, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0529() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "((2+3)*(4-1))";
        TestCommonTools.consolePrintTestSynStart(529, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0530() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2*(-3+4)";
        TestCommonTools.consolePrintTestSynStart(530, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0531() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "-(2+(3-4))";
        TestCommonTools.consolePrintTestSynStart(531, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0532() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "+(2*(3+4))";
        TestCommonTools.consolePrintTestSynStart(532, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0533() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2^-3";
        TestCommonTools.consolePrintTestSynStart(533, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0534() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(-2)^(-3)";
        TestCommonTools.consolePrintTestSynStart(534, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0535() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2/-(-3)";
        TestCommonTools.consolePrintTestSynStart(535, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0536() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(3-(-2))^2";
        TestCommonTools.consolePrintTestSynStart(536, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0537() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1+(2*(3+(4/5))))";
        TestCommonTools.consolePrintTestSynStart(537, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0538() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(\t2 +\n3\r)";
        TestCommonTools.consolePrintTestSynStart(538, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0539() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = ".5";
        TestCommonTools.consolePrintTestSynStart(539, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0540() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(-.125E+2)";
        TestCommonTools.consolePrintTestSynStart(540, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0541() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "+2.5e-3";
        TestCommonTools.consolePrintTestSynStart(541, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0542() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1e-2+3E+2";
        TestCommonTools.consolePrintTestSynStart(542, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0543() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "00012.003";
        TestCommonTools.consolePrintTestSynStart(543, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0544() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "0E+00";
        TestCommonTools.consolePrintTestSynStart(544, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0545() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3.141592653589793238462643383279";
        TestCommonTools.consolePrintTestSynStart(545, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0546() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2e-05^2";
        TestCommonTools.consolePrintTestSynStart(546, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0547() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1.25.5";
        TestCommonTools.consolePrintTestSynStart(547, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0548() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2E-3pi";
        TestCommonTools.consolePrintTestSynStart(548, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = false;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        // Implicit multiplication leaves E as an undefined argument.
        testResult = lex && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0549() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b1.+b1.111";
        TestCommonTools.consolePrintTestSynStart(549, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0550() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "B2.101001+b.11";
        TestCommonTools.consolePrintTestSynStart(550, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0551() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b3.1202+b4.3021";
        TestCommonTools.consolePrintTestSynStart(551, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0552() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "B8.70+O.17";
        TestCommonTools.consolePrintTestSynStart(552, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0553() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b10.00019+b11.A09";
        TestCommonTools.consolePrintTestSynStart(553, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0554() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b16.Ff+H.aF";
        TestCommonTools.consolePrintTestSynStart(554, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0555() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "B27.qP+b36.Za9";
        TestCommonTools.consolePrintTestSynStart(555, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0556() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "b20.Ja9+b35.Y";
        TestCommonTools.consolePrintTestSynStart(556, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0557() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "7_16+2_3_4";
        TestCommonTools.consolePrintTestSynStart(557, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0558() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2_1_3pi";
        TestCommonTools.consolePrintTestSynStart(558, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0559() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2(3+4)";
        TestCommonTools.consolePrintTestSynStart(559, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0560() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1+2)(3+4)(5+6)";
        TestCommonTools.consolePrintTestSynStart(560, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0561() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(2+3)4";
        TestCommonTools.consolePrintTestSynStart(561, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0562() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2sin(pi/6)";
        TestCommonTools.consolePrintTestSynStart(562, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0563() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(pi/4)cos(pi/4)";
        TestCommonTools.consolePrintTestSynStart(563, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0564() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3[m]";
        TestCommonTools.consolePrintTestSynStart(564, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0565() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2\u03c0";
        TestCommonTools.consolePrintTestSynStart(565, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0566() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1+2)_x";
        TestCommonTools.consolePrintTestSynStart(566, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0567() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "0.5alpha_2";
        TestCommonTools.consolePrintTestSynStart(567, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0568() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2\u221a(9)";
        TestCommonTools.consolePrintTestSynStart(568, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0569() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(cos(0))";
        TestCommonTools.consolePrintTestSynStart(569, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0570() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "log(2;.125)";
        TestCommonTools.consolePrintTestSynStart(570, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0571() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "max(1;min(2,3);-4)";
        TestCommonTools.consolePrintTestSynStart(571, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0572() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "iff(1<0,10;2>1,20)";
        TestCommonTools.consolePrintTestSynStart(572, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0573() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "if(rate2>=alpha_2;_shift(_x),Poly2(Offset2))";
        TestCommonTools.consolePrintTestSynStart(573, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0574() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "mix_2(alpha_2;rate2)";
        TestCommonTools.consolePrintTestSynStart(574, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0575() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "_shift(mix_2(_x,Offset2))";
        TestCommonTools.consolePrintTestSynStart(575, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0576() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "Poly2(+rate2)-_shift(-_x)";
        TestCommonTools.consolePrintTestSynStart(576, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0577() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "_x+rate2*alpha_2+Offset2";
        TestCommonTools.consolePrintTestSynStart(577, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0578() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2mix_2(1,3)";
        TestCommonTools.consolePrintTestSynStart(578, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0579() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2^^3^2";
        TestCommonTools.consolePrintTestSynStart(579, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0580() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "-2^(-3)";
        TestCommonTools.consolePrintTestSynStart(580, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0581() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "7#4*3";
        TestCommonTools.consolePrintTestSynStart(581, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0582() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2\u00d73\u2a094\u22195\u00f76";
        TestCommonTools.consolePrintTestSynStart(582, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0583() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "9:3+8\\3";
        TestCommonTools.consolePrintTestSynStart(583, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0584() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1==1";
        TestCommonTools.consolePrintTestSynStart(584, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0585() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(2<>3)+(3!=4)";
        TestCommonTools.consolePrintTestSynStart(585, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0586() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "3~=4";
        TestCommonTools.consolePrintTestSynStart(586, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0587() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "2\u22dc3\u22274\u22dd4";
        TestCommonTools.consolePrintTestSynStart(587, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0588() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u03c0\u2260e";
        TestCommonTools.consolePrintTestSynStart(588, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0589() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1/\\0\\/1";
        TestCommonTools.consolePrintTestSynStart(589, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0590() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1~&&0";
        TestCommonTools.consolePrintTestSynStart(590, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0591() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "0\u00ac||1";
        TestCommonTools.consolePrintTestSynStart(591, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0592() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1-->0<--1";
        TestCommonTools.consolePrintTestSynStart(592, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0593() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1-/>0</-1";
        TestCommonTools.consolePrintTestSynStart(593, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0594() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1<->0(+)1";
        TestCommonTools.consolePrintTestSynStart(594, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0595() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1\u22bc0\u22bd1";
        TestCommonTools.consolePrintTestSynStart(595, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0596() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1\u21d20\u21d01";
        TestCommonTools.consolePrintTestSynStart(596, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0597() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(1\u21cf0)\u21d4(0\u21cd1)";
        TestCommonTools.consolePrintTestSynStart(597, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0598() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[NaN]??[NaN]??42";
        TestCommonTools.consolePrintTestSynStart(598, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0599() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(@~b.101)@&h.F";
        TestCommonTools.consolePrintTestSynStart(599, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0600() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "1@<<3@>>1";
        TestCommonTools.consolePrintTestSynStart(600, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0601() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "6@~&3";
        TestCommonTools.consolePrintTestSynStart(601, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0602() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "5@~|2";
        TestCommonTools.consolePrintTestSynStart(602, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0603() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "12@~^10@^3@|1";
        TestCommonTools.consolePrintTestSynStart(603, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0604() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(5!)%";
        TestCommonTools.consolePrintTestSynStart(604, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0605() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(50%)!";
        TestCommonTools.consolePrintTestSynStart(605, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0606() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u221a\u221b64";
        TestCommonTools.consolePrintTestSynStart(606, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0607() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u221c(16)+\u221b27";
        TestCommonTools.consolePrintTestSynStart(607, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0608() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u00ac(1\u22bb0)";
        TestCommonTools.consolePrintTestSynStart(608, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0609() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(36*[km/h])/[m/s]";
        TestCommonTools.consolePrintTestSynStart(609, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0610() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "9.81*[m/s2]*(2*[s])^2";
        TestCommonTools.consolePrintTestSynStart(610, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0611() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "([m2]/[m])/[m]";
        TestCommonTools.consolePrintTestSynStart(611, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0612() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sin(90*[deg])";
        TestCommonTools.consolePrintTestSynStart(612, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0613() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "5*[%]+25*[%%]";
        TestCommonTools.consolePrintTestSynStart(613, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0614() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[NaN]??(2*[m])";
        TestCommonTools.consolePrintTestSynStart(614, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0615() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "[true]&&~[false]";
        TestCommonTools.consolePrintTestSynStart(615, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0616() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "([Int3]@&7)|[false]";
        TestCommonTools.consolePrintTestSynStart(616, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0617() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "max([Uni],[Nor])";
        TestCommonTools.consolePrintTestSynStart(617, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0618() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "(50%+[%])*100";
        TestCommonTools.consolePrintTestSynStart(618, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0619() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(idx2;1;4;idx2^2)";
        TestCommonTools.consolePrintTestSynStart(619, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0620() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "prod(k,1,4,1+k/2)";
        TestCommonTools.consolePrintTestSynStart(620, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0621() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "sum(i,1,3,sum(j,1,i,i*j))";
        TestCommonTools.consolePrintTestSynStart(621, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0622() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "int(rate2*t^2,t,0,1)";
        TestCommonTools.consolePrintTestSynStart(622, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0623() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u222b(t^3,t,0,1)";
        TestCommonTools.consolePrintTestSynStart(623, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0624() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "der+(x^2,x,2)";
        TestCommonTools.consolePrintTestSynStart(624, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0625() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u2202-(x^3,x,2)";
        TestCommonTools.consolePrintTestSynStart(625, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0626() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u2211(k,1,4,k^2)";
        TestCommonTools.consolePrintTestSynStart(626, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0627() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "\u220f(k,1,3,k+1)";
        TestCommonTools.consolePrintTestSynStart(627, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0628() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "solve(t^2-2,t,1,2)";
        TestCommonTools.consolePrintTestSynStart(628, expStr);
        mXparser.disableAttemptToFixExpStrMode();
        Expression e = new Expression(expStr);
        boolean reg = true;
        boolean lex = e.checkLexSyntax();
        addSyntaxCorpusDefinitions(e);
        boolean syn = e.checkSyntax();
        testResult = lex == reg && syn == reg;
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult, "checkLexSyntax() = " + lex);
    }

    @Test
    public void testSyn0629() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "Syntax nesting limit handles grouping, function calls, units and XOR";
        TestCommonTools.consolePrintTestSynStart(629, expStr);
        StringBuilder groups = new StringBuilder();
        StringBuilder calls = new StringBuilder();
        StringBuilder closing = new StringBuilder();
        for (int i = 0; i < 256; i++) {
            groups.append('(');
            calls.append("sin(");
            closing.append(')');
        }
        String reason = StringModel.getStringResources().RECURSION_CALLS_COUNTER_EXCEEDED;
        Expression e = new Expression("(" + groups + "1" + closing + ")");
        boolean reg = false;
        boolean syn = e.checkSyntax();
        testResult = syn == reg && e.getErrorMessage().contains(reason) && Double.isNaN(e.calculate());
        testResult &= new Expression(groups + "1" + closing).calculate() == 1;
        testResult &= new Expression(calls + "1" + closing).checkSyntax();
        testResult &= new Expression(groups + "1(+)0" + closing).checkLexSyntax();
        testResult &= new Expression(groups.substring(1) + "[u(]" + closing.substring(1)).checkLexSyntax();
        String[] rejected = {"sin(" + calls + "1" + closing + ")", groups + "[u(]" + closing,
                groups + "[u)](1)" + closing, "[u(" + groups};
        for (String text : rejected) {
            Expression invalid = new Expression(text);
            testResult &= !invalid.checkLexSyntax() && invalid.getErrorMessage().contains(reason);
        }
        Expression unmatched = new Expression("[u(" + groups.substring(2));
        testResult &= !unmatched.checkLexSyntax() && !unmatched.getErrorMessage().contains(reason);
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0630() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "Syntax dependency limit preserves reusable definitions";
        TestCommonTools.consolePrintTestSynStart(630, expStr);
        Argument argument = new Argument("dep0", "1");
        for (int i = 1; i < 256; i++)
            argument = new Argument("dep" + i, argument.getArgumentName(), argument);
        Function wrapping = new Function("wrapping(x)=x+" + argument.getArgumentName(), argument);
        wrapping.setParametersNumber(1);
        Expression e = new Expression("wrapping(1)", wrapping);
        boolean reg = false;
        boolean syn = e.checkSyntax();
        testResult = syn == reg && e.getErrorMessage().contains(StringModel.getStringResources().RECURSION_CALLS_COUNTER_EXCEEDED);
        Expression atLimit = new Expression(argument.getArgumentName(), argument);
        testResult &= atLimit.checkSyntax() && e.checkSyntax();
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0631() {
        TestCommonTools.testSynSettingsInit();
        boolean testResult = false;
        String expStr = "Sign cleanup preserves implication operators and adjacent minus signs";
        TestCommonTools.consolePrintTestSynStart(631, expStr);
        String[][] cases = {
                {"1-->2--3", "1-->2+3"}, {"1<--2--3", "1<--2+3"}, {"----1-->2", "--1-->2"},
                {"1-->2--", "1-->2"}, {"1-->2---3", "1-->2+-3"}, {"1-->2----3", "1-->2++3"},
                {"1<---2", "1<-+2"}, {"1--->2", "1+->2"}, {"2<-->3", "2<-->3"}
        };
        boolean[] syntax = {true, true, false, true, false, false, false, false, false};
        Expression e = new Expression(cases[0][0]);
        boolean reg = syntax[0];
        boolean syn = e.checkLexSyntax();
        testResult = syn == reg && e.getCanonicalExpressionString().equals(cases[0][1]);
        for (int index = 1; index < cases.length; index++) {
            Expression expression = new Expression(cases[index][0]);
            testResult &= expression.checkLexSyntax() == syntax[index] &&
                    expression.getCanonicalExpressionString().equals(cases[index][1]);
        }
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0632() {
        TestCommonTools.testSynSettingsInit();
        String expStr = "Syntax diagnostics retain the beginning and completion within the length limit";
        TestCommonTools.consolePrintTestSynStart(632, expStr);
        Expression e = new Expression("2+sqrt(9)");
        boolean reg = true;
        boolean syn = e.checkLexSyntax();
        String firstMessage = e.getErrorMessage();
        for (int i = 0; i < 600; i++)
            syn &= e.checkLexSyntax();
        String message = e.getErrorMessage();
        StringResources resources = StringModel.getStringResources();
        String marker = resources.MAXIMUM_ERROR_MESSAGE_LENGTH_EXCEEDED;
        boolean testResult = syn == reg && message.length() <= 10000 && message.startsWith(firstMessage)
                && message.indexOf(marker) >= 0 && message.indexOf(marker) == message.lastIndexOf(marker)
                && message.trim().endsWith(resources.NO_ERRORS_DETECTED);
        StringBuilder description = new StringBuilder(2000);
        for (int i = 0; i < 2000; i++)
            description.append('d');
        Expression invalid = new Expression("unknown+1");
        invalid.setDescription(description.toString());
        testResult &= !invalid.checkSyntax() && invalid.getErrorMessage().length() < 2000
                && invalid.getErrorMessage().contains(resources.INVALID_TOKEN);
        TestCommonTools.consolePrintTestSynEnd(syn, reg, testResult, e);
        Assertions.assertTrue(testResult);
    }

    @Test
    public void testSyn0633() {
        TestCommonTools.testSynSettingsInit();
        String expStr = "Catalan(5,6)";
        TestCommonTools.consolePrintTestSynStart(633, expStr);
        Expression e = new Expression(expStr);
        boolean syn = e.checkSyntax();
        boolean keywordFound = false;
        for (org.mariuszgromada.math.mxparser.parsertokens.KeyWord keyword : mXparser.getKeyWords("key=Catalan")) {
            if ("Catalan".equals(keyword.wordString))
                keywordFound = "Catalan(n)".equals(keyword.syntax) && "6.2".equals(keyword.since);
        }
        boolean testResult = !syn && keywordFound;
        TestCommonTools.consolePrintTestSynEnd(syn, false, testResult, e);
        Assertions.assertTrue(testResult);
    }

    private static void addSyntaxCorpusDefinitions(Expression e) {
        e.addDefinitions(new Argument("_x", 2), new Argument("alpha_2", 3), new Argument("rate2", 4),
                new Constant("Offset2", 5), new Function("mix_2(a,b)=a+2*b"),
                new Function("_shift(x)=x+1"), new Function("Poly2(t)=t^2-1"));
    }
}
