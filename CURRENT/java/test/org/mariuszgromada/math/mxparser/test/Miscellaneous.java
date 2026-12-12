/*
 * @(#)Miscellaneous.java        6.2.0    2026-11-04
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

import org.mariuszgromada.math.mxparser.*;
import org.mariuszgromada.math.mxparser.mathcollection.MathFunctions;

import static org.mariuszgromada.math.mxparser.mathcollection.MathConstants.PI;

/**
 * Common tools for unit tests
 */
class TestCommonTools {
    static void consolePrintOptionsMxparser(String prefix) {
        mXparser.consolePrintSettings(prefix);
    }

    static void consolePrintOptionsExpression(Expression testExp) {
        mXparser.consolePrintln("------------ OPTIONS AFTER ------------");
        mXparser.consolePrintln("getImpliedMultiplicationMode = " + testExp.checkIfImpliedMultiplicationMode());
        mXparser.consolePrintln("getCanonicalExpressionString = " + testExp.getCanonicalExpressionString());
        mXparser.consolePrintSettings();
        mXparser.consolePrintln("getErrorMessage = " + testExp.getErrorMessage());
        mXparser.consolePrintln("checkLexSyntax = " + testExp.checkLexSyntax());
        mXparser.consolePrintln("checkSyntax = " + testExp.checkSyntax());
        mXparser.consolePrintln("getCopyOfInitialTokens = ");
        mXparser.consolePrintTokens(testExp.getCopyOfInitialTokens());
    }

    static void consolePrintTestStart(int testId, String testStr, String testType) {
        mXparser.consolePrintln();
        mXparser.consolePrintln("[" + testType +"/" + testId + "] ------------ TEST INIT: " + testStr);
        mXparser.consolePrintln("-- Options before");
        consolePrintOptionsMxparser("---- ");
        mXparser.consolePrint("[" + testType +"/" + testId + "] Starting test: " + testStr + " ...... ");
    }

    static void consolePrintTestExprStart(int testId, String testStr) {
        consolePrintTestStart(testId, testStr, "Expr");
    }

    static void consolePrintTestExprEnd(double calculatedValue, double expectedValue, boolean testResult, Expression testExp) {
        mXparser.consolePrint("Test finished, calculated = " + calculatedValue + " expected = " + expectedValue + " diff = " + MathFunctions.abs(calculatedValue - expectedValue) + " --> result ");
        if (testResult) {
            mXparser.consolePrintln("OK, time = " + testExp.getComputingTime());
        } else {
            mXparser.consolePrintln("ERROR, time = " + testExp.getComputingTime());
            consolePrintOptionsExpression(testExp);
        }
    }

    static void consolePrintTestSynEnd(boolean receivedSyntax, boolean expectedSyntax, boolean testResult, Expression testExp) {
        mXparser.consolePrint("Test finished, received = " + receivedSyntax + " expected = " + expectedSyntax + " --> result ");
        if (testResult) {
            mXparser.consolePrintln("OK, time = " + testExp.getComputingTime());
        } else {
            mXparser.consolePrintln("ERROR, time = " + testExp.getComputingTime());
            consolePrintOptionsExpression(testExp);
        }
    }


    static void consolePrintTestApiEnd(boolean testResult) {
        mXparser.consolePrint("Test finished, result = " + testResult  + " --> result ");
        if (testResult) {
            mXparser.consolePrintln("OK");
        } else {
            mXparser.consolePrintln("ERROR");
        }
    }


    static void consolePrintTestSynStart(int testId, String testStr) {
        consolePrintTestStart(testId, testStr, "Syn");
    }

    static void consolePrintTestApiStart(int testId, String testDescr) {
        consolePrintTestStart(testId, testDescr, "API");
    }

    static void testExprSettingsInit() {
        mXparser.setDefaultOptions();
        mXparser.setEpsilonComparison();
        mXparser.setDefaultEpsilon();
        mXparser.enableUlpRounding();
        mXparser.enableCanonicalRounding();
        mXparser.enableImpliedMultiplicationMode();
        mXparser.enableUnicodeBuiltinKeyWordsMode();
        mXparser.setRadiansMode();
        mXparser.enableSpecialCases();
    }
    static void testSynSettingsInit() {
        mXparser.setDefaultOptions();
    }
    static void testApiSettingsInit() {
        mXparser.setDefaultOptions();
        mXparser.disableSelectBestMatchingLanguage();
    }
}



/**
 * Example of implementation
 * ArgumentExtension interface
 * @see ArgumentExtension
 */
class PiMultArgExt implements ArgumentExtension {
    private int multiple = 0;
    public double getArgumentValue() {
        multiple++;
        return  PI * multiple;
    }
    public PiMultArgExt clone() {
        return new PiMultArgExt();
    }
}

class CountingArgExt implements ArgumentExtension {
    private int reads = 0;

    public double getArgumentValue() {
        return ++reads + 1;
    }

    public int getReadCount() {
        return reads;
    }

    public CountingArgExt clone() {
        CountingArgExt copy = new CountingArgExt();
        copy.reads = reads;
        return copy;
    }
}

class LongComputingArgExt implements ArgumentExtension {
    public double getArgumentValue() {
        int j = 0;
        for (int i = 0; i < 1000000; i++)
            j += 1;
        return j;
    }
    public LongComputingArgExt clone() {
        return new LongComputingArgExt();
    }
}

/**
 * Example of implementation
 * FunctionExtension interface
 * @see FunctionExtension
 */
class FunExt implements FunctionExtension {
    double x;
    double y;
    FunExt() {
        x = Double.NaN;
        y = Double.NaN;
    }
    FunExt(double x, double y) {
        this.x = x;
        this.y = y;
    }
    public int getParametersNumber() {
        return 2;
    }
    public void setParameterValue(int parameterIndex, double parameterValue) {
        if (parameterIndex == 0) x = parameterValue;
        if (parameterIndex == 1) y = parameterValue;
    }
    public String getParameterName(int parameterIndex) {
        if (parameterIndex == 0) return "x";
        if (parameterIndex == 1) return "y";
        return "";
    }
    public double calculate() {
        return x*y;
    }
    public FunExt clone() {
        return new FunExt(x, y);
    }
}

class LongComputingFunExt implements FunctionExtension {
    double n;
    LongComputingFunExt() {
        n = Double.NaN;
    }
    LongComputingFunExt(double n) {
        this.n = n;
    }
    public int getParametersNumber() {
        return 1;
    }
    public void setParameterValue(int parameterIndex, double parameterValue) {
        if (parameterIndex == 0) n = parameterValue;
    }
    public String getParameterName(int parameterIndex) {
        if (parameterIndex == 0) return "n";
        return "";
    }
    public double calculate() {
        // Timing tests need work spanning a tick of Function's millisecond clock.
        long startTime = System.currentTimeMillis();
        double sum;
        do {
            sum = 0;
            for (int i = 1; i <= n; i++)
                sum += i;
        } while (System.currentTimeMillis() == startTime);
        return sum;
    }
    public LongComputingFunExt clone() {
        return new LongComputingFunExt(n);
    }
}

/**
 * Example of implementation
 * FunctionExtensionVariadic interface
 * @see FunctionExtensionVariadic
 */
class FunExtVar implements FunctionExtensionVariadic {
    public double calculate(double... parameters) {
        if (parameters == null) return Double.NaN;
        if (parameters.length == 0) return Double.NaN;
        double result = 0;
        for (double x : parameters)
            result+=x;
        return result;
    }
    public FunExtVar clone() {
        return new FunExtVar();
    }
}


class LongComputingFunExtVar implements FunctionExtensionVariadic {
    public double calculate(double... parameters) {
        if (parameters == null) return Double.NaN;
        if (parameters.length == 0) return Double.NaN;
        // Timing tests need work spanning a tick of Function's millisecond clock.
        long startTime = System.currentTimeMillis();
        double result;
        do {
            result = 0;
            for (int i = 1; i <= parameters[0]; i++)
                result += i;
        } while (System.currentTimeMillis() == startTime);
        return result;
    }
    public LongComputingFunExtVar clone() {
        return new LongComputingFunExtVar();
    }
}

class LongTest implements Runnable {
    public Expression e = new Expression("sum(i, 1, 1000000000000, 0)");
    public double v = 0;
    @Override
    public void run() {
        v = e.calculate();
    }
}

class TestStringResources extends StringResources {
    TestStringResources() {
        USER_LANGUAGE = "Polish";
        NUMBER_LITERAL = "Literał liczbowy";
        NUMBER = "Liczba";
        ALL_HELP_CONTENT = "Pomoc";
        KEYWORD = "Słowo kluczowe";
        TYPE = "Typ";
        SYNTAX = "Składnia";
        SINCE = "Od";
        DESCRIPTION = "Opis";
        OPERATOR_MULTIPLY = "Mnożenie";
    }
}