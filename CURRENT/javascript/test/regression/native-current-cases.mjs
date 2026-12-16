/*
 * @(#)native-current-cases.mjs        6.2.1    2026-12-05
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

import {runPublicBehavior} from '../behavior.mjs';
import {runCancellationBehavior} from '../cancellation-behavior.mjs';
import {runCancellationPool} from '../cancellation-pool.mjs';
import {runLaTeXBehavior} from '../latex-behavior.mjs';
import {runMathJSONBehavior} from '../mathjson-behavior.mjs';
import {runNaNAtan2Behavior} from '../nancoal-atan2-behavior.mjs';
import {consolePrintTestExprStart, consolePrintTestExprEnd,
    consolePrintTestSynStart, consolePrintTestSynEnd} from './test-common-tools.mjs';

function equal(actual, expected) {
    if (actual !== expected && !(Number.isNaN(actual) && Number.isNaN(expected))) {
        throw new Error(`Expected ${expected}, received ${actual}`);
    }
}

function near(actual, expected, tolerance) {
    if (Number.isFinite(expected) && tolerance > 0) {
        if (!(Math.abs(actual - expected) <= tolerance)) {
            throw new Error(`Expected ${expected} within ${tolerance}, received ${actual}`);
        }
    } else {
        equal(actual, expected);
    }
}

function expectRejection(action, predicate) {
    try { action(); } catch (error) {
        if (predicate(error)) return;
        throw error;
    }
    throw new Error('Expected the public JS call to reject the input');
}

function records(register, keep) {
    return keep(register.calcStepRecords);
}

function importLaTeX(mx, keep, text, ...definitions) {
    const result = keep(mx.LaTeX.importExpression(text, ...definitions));
    equal(result.isSuccess(), true);
    return keep(result.getValue());
}

function latexError(mx, keep, text, code, offset, endOffset) {
    const result = keep(mx.LaTeX.importExpression(text));
    equal(result.isSuccess(), false);
    equal(result.getValue(), null);
    const error = keep(result.getError());
    equal(error.getCode(), code);
    if (offset !== undefined) {
        equal(error.getOffset(), offset);
        equal(error.getEndOffset(), endOffset);
    }
}

export const nativeCurrentCases = {
    testSyn0420(mx, keep, check) {
        consolePrintTestSynStart(mx, 420, "NANCOAL lexical syntax through Expression (no evaluator)");
        mx.mXparser.disableAttemptToFixExpStrMode();
        const expression = keep(new mx.Expression('1??2'));
        for (const text of ['1??2', 'a??b??c', '(1??2)+3', 'π??2']) {
            equal(keep(new mx.Expression(text)).checkLexSyntax(), true);
        }
        for (const text of ['1??', '??2', '1???2']) {
            equal(keep(new mx.Expression(text)).checkLexSyntax(), false);
        }
        consolePrintTestSynEnd(mx, true, true, true, expression);
        check(true);
    },

    testSyn0423(mx, keep, check) {
        consolePrintTestSynStart(mx, 423, "Multiple duplicate keywords use ordinal order B+a");
        const a = keep(new mx.Argument('a', 1));
        const firstB = keep(new mx.Argument('B', 2));
        const secondA = keep(new mx.Argument('a', 3));
        const secondB = keep(new mx.Argument('B', 4));
        const expression = keep(new mx.Expression('B+a', a, firstB, secondA, secondB));
        const resources = keep(mx.StringModel.getStringResources());
        const syntax = expression.checkSyntax();
        equal(syntax, false);
        const diagnostic = expression.getErrorMessage();
        equal(diagnostic.includes(resources.DUPLICATED_KEYWORD), true);
        equal(diagnostic.includes("'B'"), true);
        const testResult = !diagnostic.includes("'a'");
        consolePrintTestSynEnd(mx, syntax, false, testResult, expression);
        check(testResult);
    },

    testSyn0424(mx, keep, check) {
        consolePrintTestSynStart(mx, 424, "Keyword candidates preserve prefix boundaries and Unicode");
        const x = keep(new mx.Argument('x', 2));
        const xx = keep(new mx.Argument('xx', 5));
        const expression = keep(new mx.Expression('xx+x+sin(pi/2)+sinh(0)+sqrt(4)+√(9)+xx+x', x, xx));
        const syntax = expression.checkSyntax();
        equal(syntax, true);
        equal(expression.calculate(), 20);
        x.setArgumentName('z');
        expression.setExpressionString('xx+z+sin(pi/2)+sinh(0)+sqrt(4)+√(9)+xx+z');
        equal(expression.checkSyntax(), true);
        const testResult = expression.calculate() === 20;
        consolePrintTestSynEnd(mx, syntax, true, testResult, expression);
        check(testResult);
    },

    testSyn0425(mx, keep, check) {
        consolePrintTestSynStart(mx, 425, "Nested arity counts only separators at the current level");
        let nested = '2';
        for (let i = 0; i < 20; i++) nested = 'max(' + nested + ',1)';
        const expression = keep(new mx.Expression(nested));
        equal(expression.checkSyntax(), true);
        equal(expression.calculate(), 2);
        expression.setExpressionString('sin(' + nested + ',1)');
        const syntax = expression.checkSyntax();
        equal(syntax, false);
        const resources = keep(mx.StringModel.getStringResources());
        const testResult = expression.getErrorMessage().includes(resources.UNARY_FUNCTION_EXPECTS_1_PARAMETER);
        consolePrintTestSynEnd(mx, syntax, false, testResult, expression);
        check(testResult);
    },

    testSyn0426(mx, keep, check) {
        consolePrintTestSynStart(mx, 426, "Deferred syntax diagnostics retain token indices and error order");
        const expression = keep(new mx.Expression('sin(1,2)+cos(3,4)'));
        const resources = keep(mx.StringModel.getStringResources());
        const syntax = expression.checkSyntax();
        equal(syntax, false);
        const diagnostic = expression.getErrorMessage();
        const first = diagnostic.indexOf(resources.TOKEN + " 'sin', " + resources.INDEX + ' 1: ' +
            resources.UNARY_FUNCTION_EXPECTS_1_PARAMETER);
        const second = diagnostic.indexOf(resources.TOKEN + " 'cos', " + resources.INDEX + ' 8: ' +
            resources.UNARY_FUNCTION_EXPECTS_1_PARAMETER);
        const testResult = first >= 0 && second > first;
        consolePrintTestSynEnd(mx, syntax, false, testResult, expression);
        check(testResult);
    },

    testSyn0427(mx, keep, check) {
        consolePrintTestSynStart(mx, 427, "Implied keyword lookup retains longest matches and function boundaries");
        const x = keep(new mx.Argument('x', 2));
        const x3 = keep(new mx.Argument('x3', 3));
        const alpha = keep(new mx.Argument('α', 4));
        const suffix = '+0'.repeat(9);
        const expression = keep(new mx.Expression('xpi+xsin(pi/2)+x3pi' + suffix, x, x3, alpha));
        const syntax = expression.checkSyntax();
        equal(syntax, true);
        equal(expression.getCanonicalExpressionString(), 'x*pi+x*sin(pi/2)+x3*pi' + suffix);
        expression.addArguments(keep(new mx.Argument('xpi', 7)));
        equal(expression.checkSyntax(), true);
        equal(expression.getCanonicalExpressionString(), 'xpi+x*sin(pi/2)+x3*pi' + suffix);
        expression.setExpressionString('xh.FF+αpi' + suffix);
        const testResult = expression.getCanonicalExpressionString() === 'x*h.FF+α*pi' + suffix;
        consolePrintTestSynEnd(mx, syntax, true, testResult, expression);
        check(testResult);
    },

    testSyn0428(mx, keep, check) {
        consolePrintTestSynStart(mx, 428, "Short grammar validation preserves diagnostics and local definitions");
        const resources = keep(mx.StringModel.getStringResources());
        const expression = keep(new mx.Expression('2*(a+1)'));
        const syntax = expression.checkLexSyntax();
        equal(syntax, true);
        equal(keep(new mx.Expression('2*(a+1)')).checkSyntax(), false);
        const a = keep(new mx.Argument('a', 4));
        const defined = keep(new mx.Expression('2*(a+1)', a));
        equal(defined.checkSyntax(), true);
        equal(defined.calculate(), 10);
        expression.setExpressionString('2+3)');
        equal(expression.checkLexSyntax(), false);
        const diagnostic = expression.getErrorMessage();
        equal(diagnostic.includes(resources.LEXICAL_ERROR_HAS_BEEN_FOUND), true);
        expression.setExpressionString('2+3)');
        equal(expression.checkLexSyntax(), false);
        equal(expression.getErrorMessage(), diagnostic);
        for (const [text, expected] of [['2*(a+1)', true], ['2+@', false], ['3*4%', true], ['2*(a+1)', true]]) {
            expression.setExpressionString(text);
            equal(expression.checkLexSyntax(), expected);
        }
        const cleaning = keep(new mx.Expression('2+'));
        cleaning.enableAttemptToFixExpStrMode();
        equal(cleaning.checkLexSyntax(), true);
        cleaning.disableAttemptToFixExpStrMode();
        equal(cleaning.checkLexSyntax(), false);
        const f = keep(new mx.Function('g(x)=x+3)'));
        const nested = keep(new mx.Expression('g(2)+g(3)', f));
        equal(nested.checkSyntax(), false);
        equal(nested.checkSyntax(), false);
        const longLiteral = '1' + '0'.repeat(255);
        expression.setExpressionString(longLiteral.slice(1));
        equal(expression.checkLexSyntax(), true);
        expression.setExpressionString(longLiteral);
        const testResult = expression.checkLexSyntax();
        consolePrintTestSynEnd(mx, syntax, true, testResult, expression);
        check(testResult);
    },

    testSyn0629(mx, keep, check) {
        consolePrintTestSynStart(mx, 629, "Syntax nesting limit handles grouping, function calls, units and XOR");
        const depth = 8;
        mx.mXparser.setMaxAllowedSyntaxNestingDepth(depth);
        const groups = '('.repeat(depth);
        const calls = 'sin('.repeat(depth);
        const closing = ')'.repeat(depth);
        const resources = keep(mx.StringModel.getStringResources());
        const reason = resources.RECURSION_CALLS_COUNTER_EXCEEDED;
        const parsed = keep(new mx.Expression('(' + groups + '1' + closing + ')'));
        const syntax = parsed.checkSyntax();
        equal(syntax, false);
        equal(parsed.getErrorMessage().includes(reason), true);
        equal(parsed.calculate(), NaN);
        equal(keep(new mx.Expression(groups + '1' + closing)).calculate(), 1);
        equal(keep(new mx.Expression(calls + '1' + closing)).checkSyntax(), true);
        equal(keep(new mx.Expression(groups + '1(+)0' + closing)).checkLexSyntax(), true);
        equal(keep(new mx.Expression(groups.slice(1) + '[u(]' + closing.slice(1))).checkLexSyntax(), true);
        for (const text of ['sin(' + calls + '1' + closing + ')', groups + '[u(]' + closing,
            groups + '[u)](1)' + closing, '[u(' + groups]) {
            const invalid = keep(new mx.Expression(text));
            equal(invalid.checkLexSyntax(), false);
            equal(invalid.getErrorMessage().includes(reason), true);
        }
        const unmatched = keep(new mx.Expression('[u(' + groups.slice(2)));
        equal(unmatched.checkLexSyntax(), false);
        const testResult = !unmatched.getErrorMessage().includes(reason);
        consolePrintTestSynEnd(mx, syntax, false, testResult, parsed);
        check(testResult);
    },

    testSyn0630(mx, keep, check) {
        consolePrintTestSynStart(mx, 630, "Syntax dependency limit preserves reusable definitions");
        const depth = 8;
        mx.mXparser.setMaxAllowedSyntaxDependencyDepth(depth);
        let argument = keep(new mx.Argument('dep0', '1'));
        for (let i = 1; i < depth; i++) {
            argument = keep(new mx.Argument('dep' + i, argument.getArgumentName(), argument));
        }
        const wrapping = keep(new mx.Function('wrapping(x)=x+' + argument.getArgumentName(), argument));
        wrapping.setParametersNumber(1);
        const expression = keep(new mx.Expression('wrapping(1)', wrapping));
        const resources = keep(mx.StringModel.getStringResources());
        const syntax = expression.checkSyntax();
        equal(syntax, false);
        equal(expression.getErrorMessage().includes(resources.RECURSION_CALLS_COUNTER_EXCEEDED), true);
        const atLimit = keep(new mx.Expression(argument.getArgumentName(), argument));
        equal(atLimit.checkSyntax(), true);
        const testResult = expression.checkSyntax();
        consolePrintTestSynEnd(mx, syntax, false, testResult, expression);
        check(testResult);
    },

    testSyn0631(mx, keep, check) {
        consolePrintTestSynStart(mx, 631, "Sign cleanup preserves implication operators and adjacent minus signs");
        const cases = [
            ['1-->2--3', '1-->2+3', true], ['1<--2--3', '1<--2+3', true],
            ['----1-->2', '--1-->2', false], ['1-->2--', '1-->2', true],
            ['1-->2---3', '1-->2+-3', false], ['1-->2----3', '1-->2++3', false],
            ['1<---2', '1<-+2', false], ['1--->2', '1+->2', false],
            ['2<-->3', '2<-->3', false],
        ];
        const [first, firstCanonical, firstExpected] = cases[0];
        const firstExpression = keep(new mx.Expression(first));
        const syntax = firstExpression.checkLexSyntax();
        equal(syntax, firstExpected);
        equal(firstExpression.getCanonicalExpressionString(), firstCanonical);
        for (const [text, canonical, valid] of cases.slice(1)) {
            const expression = keep(new mx.Expression(text));
            equal(expression.checkLexSyntax(), valid);
            equal(expression.getCanonicalExpressionString(), canonical);
        }
        consolePrintTestSynEnd(mx, syntax, firstExpected, true, firstExpression);
        check(true);
    },

    testSyn0632(mx, keep, check) {
        consolePrintTestSynStart(mx, 632, "Syntax diagnostics retain the beginning and completion within the length limit");
        const limit = 512;
        mx.mXparser.setMaxAllowedErrorMessageLength(limit);
        const expression = keep(new mx.Expression('2+sqrt(9)'));
        const syntax = expression.checkLexSyntax();
        equal(syntax, true);
        const firstMessage = expression.getErrorMessage();
        for (let i = 0; i < 32; i++) equal(expression.checkLexSyntax(), true);
        const message = expression.getErrorMessage();
        const resources = keep(mx.StringModel.getStringResources());
        const marker = resources.MAXIMUM_ERROR_MESSAGE_LENGTH_EXCEEDED;
        equal(message.length <= limit, true);
        equal(message.startsWith(firstMessage), true);
        equal(message.includes(marker), true);
        equal(message.indexOf(marker), message.lastIndexOf(marker));
        equal(message.trim().endsWith(resources.NO_ERRORS_DETECTED), true);
        const invalid = keep(new mx.Expression('unknown+1'));
        const description = 'd'.repeat(2 * limit);
        invalid.setDescription(description);
        equal(invalid.checkSyntax(), false);
        equal(invalid.getErrorMessage().length < description.length, true);
        const testResult = invalid.getErrorMessage().includes(resources.INVALID_TOKEN);
        consolePrintTestSynEnd(mx, syntax, true, testResult, expression);
        check(testResult);
    },

    testExpr0248(mx, keep, check) {
        const description = 'Built-in and user-defined Fibonacci sequences agree at each index';
        consolePrintTestExprStart(mx, 248, description);
        const fib = keep(new mx.Function('fib', 'if(n>1, fib(n-1)+fib(n-2), if(n>0,1,0))', 'n'));
        const index = keep(new mx.Argument('i', 0));
        const builtin = keep(new mx.Expression('Fib(i)', index));
        const recursive = keep(new mx.Expression('fib(i)', index, fib));
        const expected = [0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55];
        let received = NaN;
        let testResult = true;
        for (let i = 0; i < expected.length; i++) {
            index.setArgumentValue(i);
            const builtinValue = builtin.calculate();
            received = recursive.calculate();
            testResult = testResult && builtinValue === expected[i] && received === expected[i];
        }
        consolePrintTestExprEnd(mx, received, expected.at(-1), testResult, recursive);
        check(testResult);
    },

    testExpr1453(mx, keep, check) {
        consolePrintTestExprStart(mx, 1453, "Variadic operands and user function reductions with a remaining suffix");
        const f = keep(new mx.Function('f(a,b,c,d)=a+2*b+3*c+4*d'));
        const expression = keep(new mx.Expression('f(1,2,3,4)+med(3,2,1)+gcd(12,18,30)+add(1,2,3,4)', f));
        equal(expression.calculate(), 48);
        const result = expression.calculate();
        const testResult = result === 48;
        consolePrintTestExprEnd(mx, result, 48, testResult, expression);
        check(testResult);
    },

    testExpr1454(mx, keep, check) {
        consolePrintTestExprStart(mx, 1454, "IFF keeps the selected branch and the outer suffix");
        const x = keep(new mx.Argument('x', 1));
        const y = keep(new mx.Argument('y', 1));
        const z = keep(new mx.Argument('z', 1));
        const expression = keep(new mx.Expression('10+iff(x,1+2,y,3+4,z,5+6)+20', x, y, z));
        equal(expression.calculate(), 33);
        x.setArgumentValue(0);
        equal(expression.calculate(), 37);
        y.setArgumentValue(0);
        const result = expression.calculate();
        equal(result, 41);
        z.setArgumentValue(0);
        const testResult = Number.isNaN(expression.calculate());
        consolePrintTestExprEnd(mx, result, 41, testResult, expression);
        check(testResult);
    },

    testExpr1455(mx, keep, check) {
        consolePrintTestExprStart(mx, 1455, "Conditional evaluation preserves recorded steps after argument changes");
        const x = keep(new mx.Argument('x', 1));
        const expression = keep(new mx.Expression('if(x,1+2,3+4)+5', x));
        const first = keep(new mx.CalcStepsRegister());
        equal(expression.calculate(first), 8);
        const firstRecords = records(first, keep);
        equal(firstRecords.size(), 5);
        x.setArgumentValue(0);
        const second = keep(new mx.CalcStepsRegister());
        equal(expression.calculate(second), 12);
        equal(records(second, keep).size(), 5);
        x.setArgumentValue(1);
        const third = keep(new mx.CalcStepsRegister());
        const result = expression.calculate(third);
        equal(result, 8);
        const thirdRecords = records(third, keep);
        equal(thirdRecords.size(), firstRecords.size());
        for (let i = 0; i < firstRecords.size(); i++) {
            equal(keep(firstRecords.get(i)).content, keep(thirdRecords.get(i)).content);
        }
        consolePrintTestExprEnd(mx, result, 8, true, expression);
        check(true);
    },

    testExpr1456(mx, keep, check) {
        consolePrintTestExprStart(mx, 1456, "Compiled flat addition preserves order, traces and cancellation");
        const x = keep(new mx.Argument('x', 2));
        const expression = keep(new mx.Expression('x+9007199254740992-9007199254740992' + '+2-2'.repeat(40), x));
        equal(expression.calculate(), 2);
        x.setArgumentValue(1);
        equal(expression.calculate(), 0);
        x.setArgumentValue(NaN);
        equal(expression.calculate(), NaN);
        x.setArgumentValue(2);
        const trace = keep(new mx.CalcStepsRegister());
        equal(expression.calculate(trace), 2);
        equal(records(trace, keep).size() > 80, true);
        const m = mx.mXparser;
        const id = m.acquireCancellationTokenId();
        try {
            m.cancelCalculation(id);
            equal(expression.calculateWithCancel(null, id), NaN);
            m.resetCalculationCancellation(id);
            const result = expression.calculateWithCancel(null, id);
            const testResult = result === 2;
            consolePrintTestExprEnd(mx, result, 2, testResult, expression);
            check(testResult);
        } finally {
            m.releaseCancellationTokenId(id);
        }
    },

    testExpr1457(mx, keep, check) {
        consolePrintTestExprStart(mx, 1457, "First nested reduction preserves precedence after formula mutation");
        const text = 'x' + '+((2*3+4)*(5-3)+(1+2-4))'.repeat(32);
        const x = keep(new mx.Argument('x', 70));
        const expression = keep(new mx.Expression(text, x));
        equal(expression.calculate(), 678);
        equal(expression.calculate(), 678);
        expression.setExpressionString(text + '-(-2)^3');
        equal(expression.calculate(), 686);
        const trace = keep(new mx.CalcStepsRegister());
        const result = expression.calculate(trace);
        equal(result, 686);
        const testResult = records(trace, keep).size() > 100;
        consolePrintTestExprEnd(mx, result, 686, testResult, expression);
        check(testResult);
    },

    testExpr1458(mx, keep, check) {
        consolePrintTestExprStart(mx, 1458, "Sampled sum and integral preserve values and outer calculation trace");
        const x = keep(new mx.Argument('x', 2));
        const i = keep(new mx.Argument('i', 99));
        const expression = keep(new mx.Expression('sum(i,1,16,i*x)+int(t,t,0,1)+i', x, i));
        equal(expression.calculate(), 371.5);
        equal(i.getArgumentValue(), 99);
        x.setArgumentValue(3);
        const trace = keep(new mx.CalcStepsRegister());
        const result = expression.calculate(trace);
        equal(result, 507.5);
        equal(i.getArgumentValue(), 99);
        equal(records(trace, keep).isEmpty(), false);
        equal(trace.result, result);
        equal(trace.computingTime, expression.getComputingTime());
        const m = mx.mXparser;
        const id = m.acquireCancellationTokenId();
        try {
            m.cancelCalculation(id);
            equal(expression.calculateWithCancel(null, id), NaN);
            m.resetCalculationCancellation(id);
            equal(expression.calculateWithCancel(null, id), result);
            const testResult = i.getArgumentValue() === 99;
            consolePrintTestExprEnd(mx, result, 507.5, testResult, expression);
            check(testResult);
        } finally {
            m.releaseCancellationTokenId(id);
        }
    },

    testExpr1459(mx, keep, check) {
        consolePrintTestExprStart(mx, 1459, "Canonical ranged sum and product preserve exact and fractional results");
        const m = mx.mXparser;
        m.setUlpRounding(false);
        const expression = keep(new mx.Expression());
        for (const [text, expected] of [
            ['sum(i,1,10000,i)', 50005000], ['sum(i,1,3,0.1)', 0.3],
            ['sum(i,4,1,if(i>1,i,0.125),-1)', 9.125], ['sum(i,1,137,67108864)', 9193914368],
            ['prod(i,1,6,i)', 720], ['prod(i,1,3,if(i<3,-2,0.125))', 0.5],
            ['prod(i,1,3,if(i<3,67108864,2))', 9007199254740992], ['prod(i,1,3,if(i<3,-2,0))', 0],
            ['prod(i,1,3,if(i<3,-2,[NaN]))', NaN],
        ]) {
            expression.setExpressionString(text);
            equal(expression.calculate(), expected);
        }
        const index = keep(new mx.Argument('i', 0));
        const fractional = keep(new mx.Expression('0.1', index));
        const mixed = keep(new mx.Expression('if(i<4,i,0.1)', index));
        const n = mx.NumberTheory;
        equal(n.sigmaSummation(fractional, index, 1, 3, 1), 0.3);
        equal(n.sigmaSummation(mixed, index, 1, 5, 1), 6.2);
        equal(n.piProduct(mixed, index, 1, 5, 1), 0.06);
        m.setCanonicalRounding(false);
        equal(n.sigmaSummation(fractional, index, 1, 3, 1) === 0.3, false);
        equal(n.sigmaSummation(mixed, index, 1, 5, 1) === 6.2, false);
        equal(n.piProduct(mixed, index, 1, 5, 1) === 0.06, false);
        expression.setExpressionString('sum(i,1,3,0.1)');
        const result = expression.calculate();
        m.setCanonicalRounding(true);
        m.setUlpRounding(true);
        const testResult = result === 0.30000000000000004;
        consolePrintTestExprEnd(mx, result, 0.30000000000000004, testResult, expression);
        check(testResult);
    },

    testExpr1460(mx, keep, check) {
        consolePrintTestExprStart(mx, 1460, "speed*[km/h]>=limit*[m/s]");
        const speed = keep(new mx.Argument('speed', 18));
        const limit = keep(new mx.Argument('limit', 10));
        const text = 'speed*[km/h]>=limit*[m/s]';
        const expression = keep(new mx.Expression(text, speed, limit));
        let result;
        for (const [value, expected] of [[18, 0], [36, 1], [72, 1], [35, 0]]) {
            speed.setArgumentValue(value);
            result = expression.calculate();
            equal(result, expected);
            equal(keep(new mx.Expression(text, speed, limit)).calculate(), expected);
        }
        consolePrintTestExprEnd(mx, result, 0, true, expression);
        check(true);
    },

    testExpr1461(mx, keep, check) {
        consolePrintTestExprStart(mx, 1461, "solve(2*x-4,x,lo,hi)");
        const x = keep(new mx.Argument('x', 42));
        const lo = keep(new mx.Argument('lo', 0));
        const hi = keep(new mx.Argument('hi', 5));
        const expression = keep(new mx.Expression('solve(2*x-4,x,lo,hi)', x, lo, hi));
        let result;
        for (const [lower, upper, expected] of [[0, 5, 2], [5, 0, 2], [2, 2, 2], [3, 3, NaN], [0, 5, 2]]) {
            lo.setArgumentValue(lower);
            hi.setArgumentValue(upper);
            result = expression.calculate();
            near(result, expected, 1e-8);
            equal(x.getArgumentValue(), 42);
        }
        consolePrintTestExprEnd(mx, result, 2, true, expression);
        check(true);
    },

    testExpr1462(mx, keep, check) {
        consolePrintTestExprStart(mx, 1462, "GammaU(-1,x)");
        const x = keep(new mx.Argument('x', 0.5));
        const expression = keep(new mx.Expression('GammaU(-1,x)', x));
        let result;
        for (const [value, expected] of [[0.5, 0.653287724649], [2, 0.018767130910], [4, 0.000799557312]]) {
            x.setArgumentValue(value);
            result = expression.calculate();
            near(result, expected, 1e-10);
        }
        consolePrintTestExprEnd(mx, result, 0.000799557312, true, expression);
        check(true);
    },

    testExpr1463(mx, keep, check) {
        consolePrintTestExprStart(mx, 1463, "BetaInc(0.5,a,b)");
        const a = keep(new mx.Argument('a', 1));
        const b = keep(new mx.Argument('b', 1));
        const expression = keep(new mx.Expression('BetaInc(0.5,a,b)', a, b));
        const shapes = [1, 1e-15, 0, 1];
        const log2 = Math.log(2);
        const expected = [[0.5, log2, NaN, 0.5], [0.125, log2 - 0.5, NaN, 0.125],
            [1 / 24, log2 - 0.625, NaN, 1 / 24]];
        const m = mx.mXparser;
        let result;
        const almostInt = m.checkIfAlmostIntRounding();
        const ulp = m.checkIfUlpRounding();
        m.disableAlmostIntRounding();
        m.disableUlpRounding();
        for (let i = 0; i < expected.length; i++) {
            a.setArgumentValue(i + 1);
            for (let j = 0; j < shapes.length; j++) {
                b.setArgumentValue(shapes[j]);
                result = expression.calculate();
                near(result, expected[i][j], 1e-12);
            }
        }
        m.setAlmostIntRounding(almostInt);
        m.setUlpRounding(ulp);
        consolePrintTestExprEnd(mx, result, 1 / 24, true, expression);
        check(true);
    },

    testExpr1464(mx, keep, check) {
        consolePrintTestExprStart(mx, 1464, "Descending sum and product recover after a zero step");
        const end = keep(new mx.Argument('end', 1));
        const step = keep(new mx.Argument('step', -2));
        const sum = keep(new mx.Expression('sum(i,5,end,i,step)', end, step));
        const product = keep(new mx.Expression('prod(i,5,end,i,step)', end, step));
        const m = mx.mXparser;
        const canonicalRounding = m.checkIfCanonicalRounding();
        let productValue;
        for (const canonical of [true, false]) {
            m.setCanonicalRounding(canonical);
            for (const [endValue, expectedSum] of [[1, 9], [2, 8]]) {
                end.setArgumentValue(endValue);
                for (const stepValue of [-2, 0, -2]) {
                    step.setArgumentValue(stepValue);
                    equal(sum.calculate(), stepValue === 0 ? NaN : expectedSum);
                    productValue = product.calculate();
                    equal(productValue, stepValue === 0 ? NaN : 15);
                }
            }
        }
        m.setCanonicalRounding(canonicalRounding);
        consolePrintTestExprEnd(mx, productValue, 15, true, product);
        check(true);
    },

    testExpr1465(mx, keep, check) {
        consolePrintTestExprStart(mx, 1465, "Student t quantiles, cumulative probabilities and domain endpoints");
        const p = keep(new mx.Argument('p', 0.025));
        const quantile = keep(new mx.Expression('qStud(p,10)', p));
        const cumulative = keep(new mx.Expression('cStud(qStud(p,10),10)', p));
        let value;
        for (const [probability, q, c] of [[0.025, -2.228, 0.025], [0.975, 2.228, 0.975],
            [0, -Infinity, 0], [1, Infinity, 1], [-0.1, NaN, NaN], [1.1, NaN, NaN]]) {
            p.setArgumentValue(probability);
            value = quantile.calculate();
            near(value, q, 0.0005);
            near(cumulative.calculate(), c, 1e-8);
        }
        consolePrintTestExprEnd(mx, value, NaN, true, quantile);
        check(true);
    },

    testExpr1466(mx, keep, check) {
        consolePrintTestExprStart(mx, 1466, "((qty#5)=0) & (qty>=10) & (qty<25)");
        const qty = keep(new mx.Argument('qty', 10));
        const expression = keep(new mx.Expression('((qty#5)=0) & (qty>=10) & (qty<25)', qty));
        let result;
        for (const [value, expected] of [[10, 1], [11, 0], [20, 1], [25, 0], [5, 0], [10, 1]]) {
            qty.setArgumentValue(value);
            result = expression.calculate();
            equal(result, expected);
        }
        consolePrintTestExprEnd(mx, result, 1, true, expression);
        check(true);
    },

    testExpr1467(mx, keep, check) {
        consolePrintTestExprStart(mx, 1467, "Chi-square and F quantiles recover after invalid inputs");
        const p = keep(new mx.Argument('p', 0.25));
        const k = keep(new mx.Argument('k', 2));
        const d1 = keep(new mx.Argument('d1', 2));
        const d2 = keep(new mx.Argument('d2', 2));
        const chiSquare = keep(new mx.Expression('qChi2(p,k)', p, k));
        const fisher = keep(new mx.Expression('qFSned(p,d1,d2)', p, d1, d2));
        const chiAtThreeQuarters = 2 * Math.log(4);
        for (const [probability, chi, f] of [[0.25, 2 * Math.log(4 / 3), 1 / 3], [0, 0, 0],
            [1, Infinity, Infinity], [-0.01, NaN, NaN], [1.01, NaN, NaN], [0.75, chiAtThreeQuarters, 3]]) {
            p.setArgumentValue(probability);
            near(chiSquare.calculate(), chi, 1e-8);
            near(fisher.calculate(), f, 1e-8);
        }
        k.setArgumentValue(0);
        equal(chiSquare.calculate(), NaN);
        k.setArgumentValue(2);
        near(chiSquare.calculate(), chiAtThreeQuarters, 1e-8);
        let value;
        for (const degree of [d1, d2]) {
            degree.setArgumentValue(0);
            equal(fisher.calculate(), NaN);
            degree.setArgumentValue(2);
            value = fisher.calculate();
            near(value, 3, 1e-8);
        }
        consolePrintTestExprEnd(mx, value, 3, true, fisher);
        check(true);
    },
    testExpr1468(mx, keep, check) {
        const description = 'Binomial coefficients remain finite when intermediate products overflow';
        consolePrintTestExprStart(mx, 1468, description);
        const cases = ['C(171,170)', 'C(200,199)', 'C(200,200)', 'C(200,198)',
            'C(200,1)', 'C(-5,2)', 'C(2.5,2)', 'C(5,6)', 'C(170,171)', 'C(171,172)', 'C(200,250)'];
        const expected = [171, 200, 1, 19900, 200, 15, 1.875, 0, 0, 0, 0];
        const failures = [];
        for (let i = 0; i < cases.length; i++) {
            const expression = keep(new mx.Expression(cases[i]));
            const result = expression.calculate();
            if (result !== expected[i]) failures.push(`${cases[i]}: expected ${expected[i]}, got ${result}`);
        }
        const central = keep(new mx.Expression('C(400,200)'));
        const value = central.calculate();
        const reference = 1.0295250013541444e119;
        if (!(Math.abs(value - reference) <= reference * 1e-14)) {
            failures.push(`C(400,200): expected ${reference}, got ${value}`);
        }
        consolePrintTestExprEnd(mx, value, reference, failures.length === 0, central);
        if (failures.length) mx.mXparser.consolePrintln(failures.join('\n'));
        check(failures.length === 0);
    },

    testExpr1469(mx, keep, check) {
        const formula = '(c(1)^2+s(1)^2)^128';
        consolePrintTestExprStart(mx, 1469, formula);
        const a = keep(new mx.Constant('a', 0.01));
        const s = keep(new mx.Function('s', 'if(abs(x)<a,x,2*s(x/2)*c(x/2))', 'x'));
        const c = keep(new mx.Function('c', 'if(abs(x)<a,1,c(x/2)^2-s(x/2)^2)', 'x'));
        s.addDefinitions(a, c);
        c.addDefinitions(a, s);
        const magnitude = keep(new mx.Expression(formula, s, c));
        const phase = keep(new mx.Expression('atan2(s(1),c(1))', s, c));
        const expectedMagnitude = Math.exp(16384 * Math.log1p(1 / 16384));
        const expectedPhase = 128 * Math.atan(1 / 128);
        const value = magnitude.calculate();
        const angle = phase.calculate();
        const testResult = Math.abs(value - expectedMagnitude) <= 1e-10 && Math.abs(angle - expectedPhase) <= 1e-12;
        consolePrintTestExprEnd(mx, value, expectedMagnitude, testResult, magnitude);
        if (!testResult) mx.mXparser.consolePrintln(`phase: expected ${expectedPhase}, got ${angle}`);
        check(testResult);
    },

    testExpr1470(mx, keep, check) {
        const description = 'Each argument occurrence is evaluated, while a function parameter is bound once';
        consolePrintTestExprStart(mx, 1470, description);
        class CountingArgExt extends mx.ArgumentExtension {
            reads = 0;
            getArgumentValue() { return ++this.reads + 1; }
            clone() {
                const copy = new CountingArgExt();
                copy.reads = this.reads;
                return copy;
            }
        }
        const powerCounter = new CountingArgExt();
        const productCounter = new CountingArgExt();
        const callCounter = new CountingArgExt();
        const power = keep(new mx.Expression('X^2', keep(new mx.Argument('X', powerCounter))));
        const product = keep(new mx.Expression('X*X', keep(new mx.Argument('X', productCounter))));
        const call = keep(new mx.Expression('g(X)', keep(new mx.Argument('X', callCounter)), keep(new mx.Function('g(t)=t*t'))));
        const observations = [power.calculate(), powerCounter.reads, product.calculate(), productCounter.reads,
            call.calculate(), callCounter.reads, product.calculate(), productCounter.reads];
        const expected = [4, 1, 6, 2, 4, 1, 20, 4];
        const testResult = observations.every((result, index) => result === expected[index]);
        consolePrintTestExprEnd(mx, observations[6], 20, testResult, product);
        if (!testResult) mx.mXparser.consolePrintln(`expected ${expected.join(', ')}, got ${observations.join(', ')}`);
        check(testResult);
    },

    testApi0664(mx, keep, check) {
        let testResult = true;
        for (const z of [-0.75, 0.25, 0.5, 0.75]) {
            const expected = -Math.log1p(-z) / z;
            for (const iterations of [60, 160]) {
                const tolerance = iterations === 60 ? 1e-8 : 1e-12;
                const actual = mx.SpecialFunctions.hypergeometricF(1, 1, 2, z, iterations, 1e-14);
                if (!(Math.abs(actual - expected) <= tolerance)) {
                    mx.mXparser.consolePrintln(`z=${z}, iterations=${iterations}, expected=${expected}, actual=${actual}`);
                    testResult = false;
                }
            }
        }
        for (const z of [0.5, 0.6, 0.7]) {
            const expected = (Math.pow(1 - z, -29.5) - 1) / (29.5 * z);
            const actual = mx.SpecialFunctions.hypergeometricF(1, 30.5, 2, z, 60, 1e-14);
            if (!(Math.abs(actual - expected) <= 1e-10 * Math.abs(expected))) {
                mx.mXparser.consolePrintln(`b=30.5, z=${z}, expected=${expected}, actual=${actual}`);
                testResult = false;
            }
        }
        for (const iterations of [60, 160]) {
            const expected = 8 / 3;
            const tolerance = iterations === 60 ? 1e-8 : 1e-12;
            const actual = mx.SpecialFunctions.hypergeometricF(1, 1.5, 2, 0.75, iterations, 1e-14);
            if (!(Math.abs(actual - expected) <= tolerance)) {
                mx.mXparser.consolePrintln(`b=1.5, z=0.75, iterations=${iterations}, expected=${expected}, actual=${actual}`);
                testResult = false;
            }
        }
        const largeBReference = (Math.pow(2, 59.5) - 1) / (59.5 / 2);
        const largeBValue = mx.SpecialFunctions.hypergeometricF(1, 60.5, 2, 0.5, 60, 1e-14);
        if (!(Math.abs(largeBValue - largeBReference) <= 1e-12 * Math.abs(largeBReference))) {
            mx.mXparser.consolePrintln(`b=60.5, z=0.5, expected=${largeBReference}, actual=${largeBValue}`);
            testResult = false;
        }
        const z = 0.99;
        const distance = 1 - z;
        const expected = [1 / distance, (1 - z / 2) / (distance * distance), 1 - 3 * z + 2 * z * z];
        const parameters = [[1, 2], [1, 3], [-2, 3]];
        for (let i = 0; i < parameters.length; i++) {
            const [a, b] = parameters[i];
            const actual = mx.SpecialFunctions.hypergeometricF(a, b, 2, z, 60, 1e-14);
            if (!(Math.abs(actual - expected[i]) <= 1e-12 * Math.max(1, Math.abs(expected[i])))) {
                mx.mXparser.consolePrintln(`a=${a}, b=${b}, z=${z}, expected=${expected[i]}, actual=${actual}`);
                testResult = false;
            }
        }
        mx.mXparser.cancelCurrentCalculation();
        const cancelled = mx.SpecialFunctions.hypergeometricF(1, 1, 2, 0.75, 60, 1e-14);
        mx.mXparser.resetCancelCurrentCalculationFlag();
        check(Number.isNaN(cancelled) && testResult);
    },

    testExpr1471(mx, keep, check) {
        const formula = 'Catalan(n)';
        consolePrintTestExprStart(mx, 1471, formula);
        const n = keep(new mx.Argument('n', 0));
        const expression = keep(new mx.Expression(formula, n));
        const indices = [0, 5, 514, 515, 516, 517, 518, 519, 520, -1];
        // Rounded once from the corresponding exact Catalan integers.
        const expected = [1, 42, 1.3895244766753199e305, 5.5419406453445896e305,
                2.2103446055513624e306, 8.8157759750369e306, 3.516118741488706e307,
                1.4023904365091493e308, NaN, NaN];
        const failures = [];
        let result = NaN;
        for (let i = 0; i < indices.length; i++) {
            n.setArgumentValue(indices[i]);
            result = expression.calculate();
            // Catalan(5) uses the existing rounded division followed by multiplication.
            const tolerance = i === 1 ? 2e-14 : (i >= 2 && i <= 7 ? expected[i] * 1e-12 : 0);
            if (!(Object.is(result, expected[i]) || Math.abs(result - expected[i]) <= tolerance)) {
                failures.push(`Catalan(${indices[i]}): expected ${expected[i]}, got ${result}`);
            }
        }
        const testResult = failures.length === 0 && keep(new mx.Expression('Catalan(5)')).getExpressionAsLaTeX() === 'C_5';
        consolePrintTestExprEnd(mx, result, NaN, testResult, expression);
        if (failures.length) mx.mXparser.consolePrintln(failures.join('\n'));
        check(testResult);
    },

    testExpr1472(mx, keep, check) {
        const formula = 'C(1029,514)';
        consolePrintTestExprStart(mx, 1472, formula);
        const reference = 1.429820686498904e308;
        const expression = keep(new mx.Expression(formula));
        const result = expression.calculate();
        const mirror = keep(new mx.Expression('C(1029,515)')).calculate();
        const edge = keep(new mx.Expression('C(1030,1029)')).calculate();
        const testResult = Math.abs(result - reference) <= reference * 1e-12
            && Math.abs(mirror - reference) <= reference * 1e-12 && edge === 1030;
        consolePrintTestExprEnd(mx, result, reference, testResult, expression);
        check(testResult);
    },

    testSyn0633(mx, keep, check) {
        const formula = 'Catalan(5,6)';
        consolePrintTestSynStart(mx, 633, formula);
        const expression = keep(new mx.Expression(formula));
        const syntax = expression.checkSyntax();
        let keywordFound = false;
        for (const word of mx.mXparser.getKeyWords('key=Catalan').map(keep)) {
            if (word.wordString === 'Catalan') keywordFound = word.syntax === 'Catalan(n)' && word.since === '6.2';
        }
        const testResult = !syntax && keywordFound;
        consolePrintTestSynEnd(mx, syntax, false, testResult, expression);
        check(testResult);
    },

    testApi0665(mx, keep, check) {
        const c = 1e16;
        // The exact value lies in [64 - 1152/c, 64]. Allow finite-series and rounding error.
        const first = mx.SpecialFunctions.hypergeometricF(3, c - 2, c, 0.75, 220, 1e-14);
        const second = mx.SpecialFunctions.hypergeometricF(c - 2, 3, c, 0.75, 220, 1e-14);
        mx.mXparser.consolePrintln(`Expected approximately 64 in both orders, got ${first} and ${second}`);
        check(Math.abs(first - 64) <= 1e-12 && Math.abs(second - 64) <= 1e-12);
    },

    testApi0666(mx, keep, check) {
        const m = mx.mXparser;
        const previous = m.primesCache;
        if (previous !== null) keep(previous);
        let testResult = true;
        try {
            for (const limit of [7, 8, 63, 64, 65553]) {
                const cache = keep(new mx.PrimesCache(limit));
                testResult = (cache.isInitSuccessful() && cache.getCacheStatus() === mx.PrimesCache.CACHING_FINISHED
                    && cache.getMaxNumInCache() === limit
                    && cache.primeTest(-1) === mx.PrimesCache.IS_NOT_PRIME
                    && cache.primeTest(limit + 1) === mx.PrimesCache.NOT_IN_CACHE) && testResult;
                let expectedCount = 0;
                for (let n = 0; n <= limit; n++) {
                    let prime = n >= 2;
                    for (let divisor = 2; prime && divisor * divisor <= n; divisor++)
                        prime = n % divisor !== 0;
                    if (prime) expectedCount++;
                    testResult = cache.primeTest(n) === (prime ? mx.PrimesCache.IS_PRIME : mx.PrimesCache.IS_NOT_PRIME) && testResult;
                }
                testResult = cache.getNumberOfPrimes() === expectedCount && testResult;
                if (limit === 65553) {
                    m.initPrimesCache(cache);
                    testResult = (mx.NumberTheory.primeTest(65537n) && !mx.NumberTheory.primeTest(4295098369n)) && testResult;
                }
            }
        } finally {
            m.initPrimesCache(previous);
        }
        check(testResult);
    },

};

for (const testId of ['testSyn0421', 'testSyn0422', 'testExpr1447', 'testExpr1448', 'testExpr1449',
    'testExpr1450', 'testExpr1451', 'testExpr1452', 'testApi0455', 'testApi0456', 'testApi0457', 'testApi0652']) {
    nativeCurrentCases[testId] = (mx, keep, check) => {
        const report = runNaNAtan2Behavior(mx, testId);
        check(report.scenarios.length === 1 && report.scenarios[0].nativeId === testId && report.checks > 0);
    };
}

const mathJsonIds = [
    'testApi0475', 'testApi0476', 'testApi0477', 'testApi0478', 'testApi0479', 'testApi0480',
    'testApi0481', 'testApi0482', 'testApi0483', 'testApi0484', 'testApi0485', 'testApi0486',
    'testApi0487', 'testApi0488', 'testApi0489', 'testApi0490', 'testApi0491',
    'testApi0492', 'testApi0493', 'testApi0494', 'testApi0495',
    'testApi0496', 'testApi0497', 'testApi0498', 'testApi0499', 'testApi0500', 'testApi0501',
    'testApi0502', 'testApi0503', 'testApi0504', 'testApi0505', 'testApi0506', 'testApi0507',
    'testApi0508', 'testApi0509', 'testApi0510', 'testApi0511', 'testApi0512', 'testApi0513',
    'testApi0514', 'testApi0515', 'testApi0516', 'testApi0517', 'testApi0518', 'testApi0519', 'testApi0520',
    'testApi0521', 'testApi0522', 'testApi0523', 'testApi0524', 'testApi0525', 'testApi0526', 'testApi0527',
    'testApi0528', 'testApi0529', 'testApi0550', 'testApi0552', 'testApi0660', 'testApi0661',
];
for (const testId of mathJsonIds) {
    nativeCurrentCases[testId] = (mx, keep, check, require, {assert}) => {
        const report = runMathJSONBehavior(mx, {assert, testId});
        check(report.executed === 1 && report.passed === 1);
    };
}

const latexReferenceIds = [
    'testApi0389', 'testApi0390', 'testApi0391', 'testApi0395', 'testApi0398', 'testApi0401',
    'testApi0404', 'testApi0405', 'testApi0406', 'testApi0407',
    'testApi0408', 'testApi0410', 'testApi0411', 'testApi0412', 'testApi0413', 'testApi0419',
    'testApi0543', 'testApi0544', 'testApi0545', 'testApi0546', 'testApi0547', 'testApi0548',
    'testApi0549', 'testApi0556',
];
for (const testId of latexReferenceIds) {
    nativeCurrentCases[testId] = (mx, keep, check) => {
        const report = runLaTeXBehavior(mx, testId);
        check(report.selectedChecks > 0);
    };
}

const cancellationIds = [
    'testApi0424', 'testApi0425', 'testApi0427', 'testApi0429', 'testApi0430', 'testApi0433',
    'testApi0435', 'testApi0436', 'testApi0437', 'testApi0438', 'testApi0439', 'testApi0440',
    'testApi0441', 'testApi0442', 'testApi0443', 'testApi0444', 'testApi0445', 'testApi0447',
    'testApi0448', 'testApi0449', 'testApi0450', 'testApi0451', 'testApi0453', 'testApi0454',
];
for (const testId of cancellationIds) {
    nativeCurrentCases[testId] = (mx, keep, check) => {
        const report = runCancellationBehavior(mx, testId);
        check(report.checks > 0 && report.scenarios.length > 0 &&
            report.scenarios.every(scenario => scenario.nativeId === testId));
    };
}

nativeCurrentCases.testApi0428 = (mx, keep, check) => {
    const report = runCancellationPool(mx);
    check(report.status === 'PASS' && report.acquired === mx.mXparser.MAX_CANCELLATION_TOKEN_ID);
};

for (const [testId, onlyScenario] of [
    ['testApi0557', 'portable line counts and numeric byte conversions'],
    ['testApi0558', 'portable line counts and numeric byte conversions'],
    ['testApi0559', 'Brent root accuracy and exhausted iterations'],
    ['testApi0560', 'null expression recovery and long definitions'],
    ['testApi0561', 'null expression recovery and long definitions'],
]) {
    nativeCurrentCases[testId] = (mx, keep, check) => {
        const report = runPublicBehavior(mx, {onlyScenario});
        check(report.scenarios.length === 1 && report.scenarios[0].assertions > 0);
    };
}

const languageCases = [
    {
        ids: ["testApi0606", "testApi0607", "testApi0608", "testApi0609"],
        factory: "languageJapanese",
        code: "ja",
        user: "日本語",
        constantMessage: "定数の定義にエラーは見つかりませんでした。",
        tags: [["ja", "日本語"]],
        regions: [["ja-JP", "日本語"]],
        html: ["キーワード", "二引数の逆正接"],
        markdown: ["key=pNor", "確率密度関数"],
        constant: "定数の定義",
        malformed: "無効なトークン",
        argmin: "最初に最小値をとる引数の位置（1 始まり）",
        argmax: "最初に最大値をとる引数の位置（1 始まり）",
        continuant: "コンティニュアント多項式",
    },
    {
        ids: ["testApi0611", "testApi0612", "testApi0613", "testApi0614"],
        factory: "languageRussian",
        code: "ru",
        user: "Русский",
        constantMessage: "В определении константы ошибок не обнаружено.",
        tags: [["ru", "Русский"]],
        regions: [["ru-RU", "Русский"]],
        html: ["Ключевое слово", "Двухаргументный арктангенс"],
        markdown: ["ConPol", "Многочлен-континуант"],
        constant: "определении константы",
        malformed: "Недопустимый токен",
        argmin: "Позиция первого минимума (нумерация с 1)",
        argmax: "Позиция первого максимума (нумерация с 1)",
        continuant: null,
    },
    {
        ids: ["testApi0615", "testApi0616", "testApi0617", "testApi0618"],
        factory: "languageTurkish",
        code: "tr",
        user: "Türkçe",
        constantMessage: "Sabit tanımında hata bulunmadı.",
        tags: [["tr", "Türkçe"]],
        regions: [["tr-TR", "Türkçe"]],
        html: ["Anahtar sözcük", "İki argümanlı arktanjant"],
        markdown: ["ConPol", "Sürekli kesrin pay polinomu (continuant)"],
        constant: "Sabit tanımında",
        malformed: "Geçersiz belirteç",
        argmin: "En küçük değerin ilk konumu (1'den başlayarak)",
        argmax: "En büyük değerin ilk konumu (1'den başlayarak)",
        continuant: null,
    },
    {
        ids: ["testApi0619", "testApi0620", "testApi0621", "testApi0622"],
        factory: "languageKorean",
        code: "ko",
        user: "한국어",
        constantMessage: "상수 정의에서 오류가 발견되지 않았습니다.",
        tags: [["ko", "한국어"]],
        regions: [["ko-KR", "한국어"]],
        html: ["키워드", "두 인수의 아크탄젠트"],
        markdown: ["ConPol", "연분수의 분자 다항식(continuant)"],
        constant: "상수 정의",
        malformed: "잘못된 토큰입니다",
        argmin: "최솟값이 처음 나타나는 인수의 위치(1부터 시작)",
        argmax: "최댓값이 처음 나타나는 인수의 위치(1부터 시작)",
        continuant: null,
    },
    {
        ids: ["testApi0623", "testApi0624", "testApi0625", "testApi0626"],
        factory: "languageCzech",
        code: "cs",
        user: "Čeština",
        constantMessage: "V definici konstanty nebyly zjištěny žádné chyby.",
        tags: [["cs", "Čeština"]],
        regions: [["cs-CZ", "Čeština"]],
        html: ["Klíčové slovo", "Dvouargumentový arkus tangens"],
        markdown: ["ConPol", "Polynom v čitateli řetězového zlomku (kontinuant)"],
        constant: "definici konstanty",
        malformed: "Neplatný token",
        argmin: "Pozice prvního výskytu minima (číslováno od 1)",
        argmax: "Pozice prvního výskytu maxima (číslováno od 1)",
        continuant: null,
    },
    {
        ids: ["testApi0627", "testApi0628", "testApi0629", "testApi0630"],
        factory: "languageUkrainian",
        code: "uk",
        user: "Українська",
        constantMessage: "У визначенні сталої помилок не виявлено.",
        tags: [["uk", "Українська"]],
        regions: [["uk-UA", "Українська"]],
        html: ["Ключове слово", "Арктангенс двох аргументів"],
        markdown: ["ConPol", "Многочлен у чисельнику ланцюгового дробу (континуант)"],
        constant: "визначенні сталої",
        malformed: "Неприпустимий токен",
        argmin: "Позиція першого входження мінімуму (нумерація від 1)",
        argmax: "Позиція першого входження максимуму (нумерація від 1)",
        continuant: null,
    },
    {
        ids: ["testApi0631", "testApi0632", "testApi0633", "testApi0634"],
        factory: "languageArabic",
        code: "ar",
        user: "العربية",
        constantMessage: "لم تُكتشف أخطاء في تعريف الثابت.",
        tags: [["ar", "العربية"]],
        regions: [["ar-SA", "العربية"]],
        html: ["الكلمة المفتاحية", "قوس الظل بوسيطين"],
        markdown: ["ConPol", "كثير الحدود في بسط الكسر المستمر (continuant)"],
        constant: "تعريف الثابت",
        malformed: "وحدة معجمية غير صالحة",
        argmin: "موضع أول ظهور لأصغر قيمة (يبدأ الترقيم من 1)",
        argmax: "موضع أول ظهور لأكبر قيمة (يبدأ الترقيم من 1)",
        continuant: null,
    },
    {
        ids: ["testApi0635", "testApi0636", "testApi0637", "testApi0638"],
        factory: "languageDutch",
        code: "nl",
        user: "Nederlands",
        constantMessage: "Geen fouten gevonden in de definitie van de constante.",
        tags: [["nl", "Nederlands"]],
        regions: [["nl-NL", "Nederlands"], ["nl-BE", "Nederlands"]],
        html: ["Trefwoord", "Arctangens met twee argumenten"],
        markdown: ["ConPol", "Polynoom in de teller van een kettingbreuk (continuant)"],
        constant: "definitie van de constante",
        malformed: "Ongeldig token",
        argmin: "Positie van het eerste voorkomen van het minimum (geteld vanaf 1)",
        argmax: "Positie van het eerste voorkomen van het maximum (geteld vanaf 1)",
        continuant: null,
    },
    {
        ids: ["testApi0639", "testApi0640", "testApi0641", "testApi0642"],
        factory: "languageIndonesian",
        code: "id",
        user: "Bahasa Indonesia",
        constantMessage: "Tidak ditemukan kesalahan pada definisi konstanta.",
        tags: [["id", "Bahasa Indonesia"], ["in", "Bahasa Indonesia"]],
        regions: [["id-ID", "Bahasa Indonesia"]],
        html: ["Kata kunci", "Arkus tangen dua argumen"],
        markdown: ["ConPol", "Polinomial pembilang pecahan berlanjut (continuant)"],
        constant: "definisi konstanta",
        malformed: "Token tidak valid",
        argmin: "Posisi kemunculan pertama nilai minimum (dihitung dari 1)",
        argmax: "Posisi kemunculan pertama nilai maksimum (dihitung dari 1)",
        continuant: null,
    },
    {
        ids: ["testApi0643", "testApi0644", "testApi0645", "testApi0646"],
        factory: "languageVietnamese",
        code: "vi",
        user: "Tiếng Việt",
        constantMessage: "Không phát hiện lỗi trong định nghĩa hằng số.",
        tags: [["vi", "Tiếng Việt"]],
        regions: [["vi-VN", "Tiếng Việt"]],
        html: ["Từ khóa", "Hàm arctan hai đối số"],
        markdown: ["ConPol", "Đa thức tử số của liên phân số (continuant)"],
        constant: "định nghĩa hằng số",
        malformed: "Token không hợp lệ",
        argmin: "Vị trí xuất hiện đầu tiên của giá trị nhỏ nhất (đếm từ 1)",
        argmax: "Vị trí xuất hiện đầu tiên của giá trị lớn nhất (đếm từ 1)",
        continuant: null,
    },
    {
        ids: ["testApi0647", "testApi0648", "testApi0649", "testApi0650"],
        factory: "languageChineseTraditional",
        code: "zh-Hant",
        user: "繁體中文",
        constantMessage: "常數定義未發現錯誤。",
        tags: [["zh", "中文"], ["zh-Hans", "中文"], ["zh-Hant", "繁體中文"], ["zh-hant", "繁體中文"], ["zh-TW", "繁體中文"], ["zh-HK", "繁體中文"], ["zh-MO", "繁體中文"], ["zh-CN", "中文"], ["zh-SG", "中文"], ["zh-Hans-HK", "中文"], ["zh-Hant-CN", "繁體中文"], ["zh-Unknown", "English"]],
        regions: [["zh", "中文"], ["zh-TW", "繁體中文"], ["zh-HK", "繁體中文"], ["zh-MO", "繁體中文"], ["zh-CN", "中文"], ["zh-SG", "中文"], ["zh-Hans-HK", "中文"], ["zh-Hant-CN", "繁體中文"], ["zh-US", "中文"]],
        html: ["關鍵字", "雙引數反正切函數"],
        markdown: ["ConPol", "連分數的分子多項式（continuant）"],
        constant: "常數定義未發現錯誤",
        malformed: "詞元無效。",
        argmin: "最小值首次出現的位置（從 1 起算）",
        argmax: "最大值首次出現的位置（從 1 起算）",
        continuant: null,
    },
];

for (const language of languageCases) {
    const [factoryId, tagsId, regionsId, helpId] = language.ids;
    nativeCurrentCases[factoryId] = (mx, keep, check) => {
        const resources = keep(mx.StringResources[language.factory]());
        mx.StringModel.setStringResources(resources);
        try {
            const active = keep(mx.StringModel.getStringResources());
            equal(active.isAliasOf(resources), true);
            equal(active.USER_LANGUAGE, language.user);
            check(active.NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION === language.constantMessage);
        } finally {
            mx.StringModel.setDefaultStringResources();
        }
    };
    for (const [testId, tags] of [[tagsId, language.tags], [regionsId, language.regions]]) {
        nativeCurrentCases[testId] = (mx, keep, check) => {
            for (const [tag, expected] of tags) {
                equal(keep(mx.StringResources.bestMatchingLanguage(tag)).USER_LANGUAGE, expected);
            }
            check(tags.length > 0);
        };
    }
    nativeCurrentCases[helpId] = (mx, keep, check) => {
        const m = mx.mXparser;
        m.changeLanguageTo(language.code);
        try {
            const resources = keep(mx.StringModel.getStringResources());
            equal(resources.USER_LANGUAGE, language.user);
            const html = m.getHelpAsHtmlTable('atan2');
            for (const text of language.html) equal(html.includes(text), true);
            const constant = keep(new mx.Constant('c', 2));
            equal(constant.getErrorMessage().includes(language.constant), true);
            const [query, markdown] = language.markdown;
            equal(m.getHelpAsMarkdownTable(query).includes(markdown), true);
            equal(resources.FUNCTION_VARIADIC_ARGMIN, language.argmin);
            equal(resources.FUNCTION_VARIADIC_ARGMAX, language.argmax);
            if (language.continuant !== null) equal(resources.FUNCTION_VARIADIC_CONT_POL, language.continuant);
            const malformed = keep(new mx.Expression('unknownName+1'));
            equal(malformed.checkSyntax(), false);
            equal(malformed.getErrorMessage().includes(language.malformed), true);
            check(keep(new mx.Expression('2+3')).calculate() === 5);
        } finally {
            mx.StringModel.setDefaultStringResources();
        }
    };
}

nativeCurrentCases.testApi0610 = (mx, keep, check) => {
    const m = mx.mXparser;
    const english = keep(mx.StringModel.getStringResources());
    const constant = keep(new mx.Constant('c', 2));
    const englishMessage = constant.getErrorMessage();
    const englishSquareRoot = english.FUNCTION_1_ARG_SQRT;
    m.changeLanguageTo('pl');
    try {
        const polish = keep(mx.StringModel.getStringResources());
        equal(englishMessage.includes('constant definition'), true);
        equal(englishSquareRoot, 'Square root');
        equal(polish.FUNCTION_VARIADIC_CONT_FRAC, 'Ułamek łańcuchowy');
        equal(polish.FUNCTION_VARIADIC_VAR, 'Skorygowana wariancja z próby');
        check(keep(new mx.Constant('c', 2)).getErrorMessage().includes('definicji stałej'));
    } finally {
        mx.StringModel.setDefaultStringResources();
    }
};

nativeCurrentCases.testApi0651 = (mx, keep, check) => {
    const m = mx.mXparser;
    try {
        m.changeLanguageTo('fr');
        const booleanHelp = m.getHelpAsMarkdownTable('key=[false]');
        m.changeLanguageTo('pl');
        const prefixHelp = m.getHelpAsMarkdownTable('key=[T]');
        const zettaHelp = m.getHelpAsMarkdownTable('key=[Z]');
        const steps = keep(new mx.CalcStepsRegister());
        keep(new mx.Expression('2+3')).calculate(steps);
        const stepReport = steps.toString();
        m.changeLanguageTo('en');
        equal(booleanHelp.includes('Booléen Faux représenté par 0'), true);
        equal(prefixHelp.includes('Bilion / Tera') && prefixHelp.includes('10¹²'), true);
        equal(zettaHelp.includes('Tryliard / Zetta') && zettaHelp.includes('10²¹'), true);
        equal(stepReport.startsWith('Rejestr kroków obliczeń: Wyrażenie 2+3'), true);
        check(m.getHelpAsMarkdownTable('key=pNor').includes('Probability density function'));
    } finally {
        mx.StringModel.setDefaultStringResources();
    }
};

Object.assign(nativeCurrentCases, {
    testApi0388(mx, keep, check) {
        const words = mx.mXparser.getKeyWords().map(keep);
        equal(words.length, 530);
        equal(new Set(words.map(word => word.wordTypeId + ':' + word.wordId)).size, 415);
        const render = text => keep(new mx.Expression(text)).getExpressionAsLaTeX();
        equal(render('sqrt(x+1)'), render('√(x+1)'));
        for (const [source, expected] of [['root(3,x)', '\\sqrt[{3}]{x}'], ['∛x', '\\sqrt[3]{x}'],
            ['root(4,x)', '\\sqrt[{4}]{x}'], ['∜x', '\\sqrt[4]{x}']]) equal(render(source), expected);
        check(true);
    },

    testApi0392(mx, keep, check) {
        for (const text of ['f(a,g(b,c),a+b)', 'f(a;g(b,c),a+b)', 'f(a;g(b;c);a+b)']) {
            equal(keep(new mx.Expression(text)).getExpressionAsLaTeX(), 'f(a,g(b,c),a+b)');
        }
        check(true);
    },

    testApi0393(mx, keep, check, require, {assert}) {
        const expression = keep(new mx.Expression('sin(x)^2+x/y'));
        const tokens = expression.getCopyOfInitialTokens().map(keep);
        const snapshot = () => tokens.map(t => [t.tokenStr, t.tokenTypeId, t.tokenId, t.tokenLevel, t.tokenValue]);
        const before = snapshot();
        equal(expression.getExpressionAsLaTeX(), '\\sin^{2}x+\\frac{x}{y}');
        assert.deepEqual(snapshot(), before);
        check(true);
    },

    testApi0394(mx, keep, check) {
        for (const text of ['a/(b', 'sin(,a)', 'a**b', 'f(a,,b)', 'a,b', '()']) {
            const expression = keep(new mx.Expression(text));
            const exported = keep(mx.LaTeX.exportExpressionWithDiagnostics(expression));
            equal(exported.isSuccess(), false);
            equal(keep(exported.getError()).getCode(), 'INVALID_MXPARSER_SOURCE');
        }
        check(true);
    },

    testApi0396(mx, keep, check) {
        const types = [mx.Function1Arg.TYPE_ID, mx.Function2Arg.TYPE_ID, mx.Function3Arg.TYPE_ID,
            mx.FunctionVariadic.TYPE_ID, mx.CalculusOperator.TYPE_ID];
        const seen = new Set();
        const invalid = [
            'sin(a,b)', 'log(a)', 'if(a,b)', 'iff(a,b,c)', 'der(a)', 'dern(a,b,c,d)',
            'int(a,b,c)', 'sum(i,a,b)', 'sum(2,a,b,f(i))', 'diff(f(x),x+1)',
        ];
        for (const word of mx.mXparser.getKeyWords().map(keep)) {
            const id = word.wordTypeId + ':' + word.wordId;
            if (!types.includes(word.wordTypeId) || seen.has(id)) continue;
            if (word.wordTypeId === mx.Function1Arg.TYPE_ID && word.wordId === mx.Function1Arg.PARAM_ID) continue;
            seen.add(id);
            invalid.push(word.wordString + '()');
        }
        for (const text of invalid) {
            const exported = keep(mx.LaTeX.exportExpressionWithDiagnostics(keep(new mx.Expression(text))));
            equal(exported.isSuccess(), false);
            equal(keep(exported.getError()).getCode(), 'INVALID_MXPARSER_SOURCE');
        }
        check(seen.size > 0);
    },

    testApi0397(mx, keep, check) {
        const x = keep(new mx.Argument('x=2'));
        const y = keep(new mx.Argument('y=3*x', x));
        const f = keep(new mx.Function('f(t)=t^2'));
        const e = keep(new mx.Expression('f(y)+sin(x)', x, y, f));
        const steps = keep(new mx.CalcStepsRegister());
        const before = e.calculate(steps);
        const state = [e.getErrorMessage(), e.getComputingTime(), e.getSyntaxStatus(), steps.toString()];
        const latex = e.getExpressionAsLaTeX();
        for (let i = 0; i < 10; i++) equal(e.getExpressionAsLaTeX(), latex);
        equal(e.getErrorMessage(), state[0]);
        equal(e.getComputingTime(), state[1]);
        equal(e.getSyntaxStatus(), state[2]);
        equal(steps.toString(), state[3]);
        equal(e.calculate(), before);
        x.setArgumentValue(3);
        equal(e.getExpressionAsLaTeX(), latex);
        near(e.calculate(), 81 + Math.sin(3), 1e-12);
        e.setExpressionString('sqrt(x)');
        check(e.getExpressionAsLaTeX() === '\\sqrt{x}');
    },

    testApi0399(mx, keep, check) {
        const m = mx.mXparser;
        const expected = keep(new mx.Random(12345));
        const generated = keep(new mx.Random(12345));
        m.setRandomGenerator(generated);
        try {
            const expression = keep(new mx.Expression('[Uni]+rNor(0,1)'));
            equal(expression.getExpressionAsLaTeX(), expression.getExpressionAsLaTeX());
            equal(keep(new mx.Expression('[Uni]')).calculate(), expected.nextDouble());
            m.cancelCurrentCalculation();
            equal(keep(new mx.Expression('sin(x)')).getExpressionAsLaTeX(), '\\sin x');
            check(m.isCurrentCalculationCancelled());
        } finally {
            m.resetCancelCurrentCalculationFlag();
            m.setDefaultOptions();
        }
    },

    testApi0402(mx, keep, check) {
        const a = keep(new mx.Argument('a', 2));
        const b = keep(new mx.Argument('b', 3));
        const c = keep(new mx.Argument('c', 2));
        const operators = ['PLUS', 'MINUS', 'MULTIPLY', 'DIVIDE', 'DIVIDE_QUOTIENT', 'MOD', 'POWER']
            .map(name => mx.Operator[name + '_STR']);
        const compare = text => {
            const source = keep(new mx.Expression(text, a, b, c));
            equal(source.checkSyntax(), true);
            near(importLaTeX(mx, keep, source.getExpressionAsLaTeX(), a, b, c).calculate(), source.calculate(), 1e-10);
        };
        for (const first of operators) {
            for (const second of operators) {
                for (const text of ['a' + first + 'b' + second + 'c',
                    '(a' + first + 'b)' + second + 'c', 'a' + first + '(b' + second + 'c)']) compare(text);
            }
        }
        for (const text of ['-a^2', '(-a)^2', 'a*-b', 'a^-b^c', 'a^b!', '-2^2', '2^-3!', 'a%*b']) compare(text);
        const harmonic = keep(new mx.Expression('2(1+sin(pi/2)) + sum(i,1,100,1/i)'));
        const restored = importLaTeX(mx, keep, mx.LaTeX.exportExpression(harmonic));
        equal(harmonic.checkSyntax(), true);
        equal(restored.checkSyntax(), true);
        near(harmonic.calculate(), 9.18737751763962, 1e-10);
        near(restored.calculate(), harmonic.calculate(), 1e-10);
        for (const [source, expected] of [['a/\\frac{b}{c}', 'a/(b/c)'], ['(a^b)^c', '(a^b)^c'], ['-a^2', '-(a^2)']]) {
            equal(importLaTeX(mx, keep, source).getExpressionString(), expected);
        }
        check(true);
    },

    testApi0403(mx, keep, check) {
        const m = mx.mXparser;
        try {
            m.modifyBuiltinToken('sin', 'sine');
            equal(keep(new mx.Expression('sine(x)^2')).getExpressionAsLaTeX(), '\\sin^{2}x');
            m.unmodifyBuiltinTokens('sin');
            m.setToOverrideBuiltinTokens();
            const f = keep(new mx.Function('sin(x)=x+1'));
            check(keep(new mx.Expression('sin(x)', f)).getExpressionAsLaTeX() === '\\operatorname{sin}(x)');
        } finally {
            m.unmodifyAllBuiltinTokens();
            m.setNotToOverrideBuiltinTokens();
        }
    },

    testApi0409(mx, keep, check) {
        for (const [source, allowed] of [['a*', [1]], ['a+*b', [1, 2]]]) {
            const result = keep(mx.LaTeX.exportExpressionWithDiagnostics(keep(new mx.Expression(source))));
            equal(result.isSuccess(), false);
            const diagnostic = keep(result.getError());
            equal(diagnostic.getCode(), 'INVALID_MXPARSER_SOURCE');
            equal(allowed.includes(diagnostic.getTokenIndex()), true);
        }
        check(true);
    },

    testApi0414(mx, keep, check) {
        for (const [text, expected] of [
            ['  ( \\mathit{x\\_1} + .250 )  ', 'x_1+.250'], ['\\mathrm{km}', 'km'],
            ['α', 'α'], ['a_b', 'a_b'], ['x_{max}', 'x_max'],
        ]) equal(importLaTeX(mx, keep, text).getExpressionString(), expected);
        latexError(mx, keep, '𝑥', 'INVALID_SYNTAX', 0, 2);
        check(true);
    },

    testApi0415(mx, keep, check) {
        for (const text of ['', '  ', 'a+', '()', '\\frac{x}', '\\frac{}{y}', 'x^{2}^{3}', 'x^', 'x^-1',
            'a%b', '\\mathit{}', '\\left(a)', '(a\\right)', '1 2', 'x!!', '\ud800']) {
            latexError(mx, keep, text, 'INVALID_SYNTAX');
        }
        for (const text of ['\\unknown{x}', '\\cdotx', '\\fracx{x}{y}']) {
            latexError(mx, keep, text, 'UNSUPPORTED_NOTATION');
        }
        latexError(mx, keep, null, 'INVALID_ARGUMENT', -1, -1);
        latexError(mx, keep, 'a+', 'INVALID_SYNTAX', 2, 2);
        latexError(mx, keep, 'a+}', 'INVALID_SYNTAX', 2, 3);
        latexError(mx, keep, '\\frac{x}', 'INVALID_SYNTAX', 8, 8);
        latexError(mx, keep, 'f^{2}(x)', 'AMBIGUOUS_NOTATION');
        for (const text of ['f(x)', '2f(x)', '-f(x)', '\\sin x', '\\sqrt{x}', '$x$', '$$x$$', '\\(x\\)', '\\[x\\]']) {
            importLaTeX(mx, keep, text);
        }
        check(true);
    },

    testApi0416(mx, keep, check) {
        const flat = Array(50000).fill('x').join('+');
        equal(importLaTeX(mx, keep, flat).getExpressionString(), flat);
        latexError(mx, keep, flat + '+x', 'RESOURCE_LIMIT');
        latexError(mx, keep, '('.repeat(129) + 'x' + ')'.repeat(129), 'RESOURCE_LIMIT');
        latexError(mx, keep, '-'.repeat(129) + 'x', 'RESOURCE_LIMIT');
        latexError(mx, keep, ' '.repeat(1000001), 'RESOURCE_LIMIT', 1000000, 1000001);
        check(true);
    },

    testApi0417(mx, keep, check, require, {assert}) {
        const unbound = importLaTeX(mx, keep, '\\mathit{unboundName}^{99999999999999999999999999999}');
        equal(unbound.getExpressionString(), 'unboundName^99999999999999999999999999999');
        equal(unbound.checkSyntax(), false);
        assert.deepEqual(unbound.getMissingUserDefinedArguments(), ['unboundName']);
        equal(importLaTeX(mx, keep, '0002.300').getExpressionString(), '0002.300');
        equal(importLaTeX(mx, keep, '\\frac{1}{0}').calculate(), NaN);
        equal(importLaTeX(mx, keep, '0/0').calculate(), NaN);
        for (const text of ['x+1', 'y+2']) equal(importLaTeX(mx, keep, text).getExpressionString(), text);
        check(true);
    },

    testApi0420(mx, keep, check) {
        const pattern = new RegExp('^(?:' + mx.ParserSymbol.nameOnlyTokenRegExp + ')$', 'u');
        let symbols = 0, unicode = 0, numbers = 0;
        for (let code = 0; code <= 0xffff; code++) {
            const text = String.fromCharCode(code);
            const symbol = pattern.test(text);
            const digit = code >= 48 && code <= 57;
            const result = mx.LaTeX.importExpression(text);
            try {
                equal(result.isSuccess(), symbol || digit);
                if (symbol || digit) {
                    const expression = result.getValue();
                    try { equal(expression.getExpressionString(), text); } finally { expression.delete(); }
                }
            } finally {
                result.delete();
            }
            if (symbol) {
                symbols++;
                if (code > 127) unicode++;
            } else if (digit) numbers++;
        }
        equal(symbols, 113);
        equal(unicode, 60);
        check(numbers === 10);
    },

    testApi0421(mx, keep, check) {
        for (const name of ['x', 'speed', 'ABC123', 'x_1', '_', '_123', 'α', '∑', 'ⅇ']) {
            equal(mx.StringUtils.regexMatch(name, mx.ParserSymbol.nameOnlyTokenRegExp), true);
            equal(importLaTeX(mx, keep, '\\mathit{' + name.replaceAll('_', '\\_') + '}').getExpressionString(), name);
        }
        const values = [['\\mathrm km', 'k*m'], ['2\\mathrm{km}', '2*km'], ['2 \\mathrm{km}', '2*km'],
            ['2\\,\\mathrm{km}', '2*km'], ['2[\\mathrm{km}]', '2*' + mx.Unit.KILOMETRE_STR],
            ['1/\\mathrm{km}/\\mathrm{h}', '1/' + mx.Unit.KILOMETRE_PER_HOUR_STR],
            ['\\mathrm{gal}_{\\mathrm{US}}', mx.Unit.GALLON_STR]];
        for (const [text, expected] of values) equal(importLaTeX(mx, keep, text).getExpressionString(), expected);
        for (const text of ['\\mathrm', '\\mathit', '\\mathrmex', '\\mathrm 3', '\\mathit{x٣}', '\\mathit{ł}',
            '\\mathrm{中}', '\\mathit{ℵ}', '\\mathit{αx}', '\\mathit{xα}', '\\mathit{αβ}', '\\mathrm{1x}',
            '\\mathrm\\quad e', '\\mathrm\\,e', '\\mathit\\quad\\_']) {
            equal(keep(mx.LaTeX.importExpression(text)).isSuccess(), false);
        }
        check(true);
    },

    testApi0422(mx, keep, check) {
        for (const whitespace of [' ', '\t', '\n', '\r', '\f', '\v']) {
            const text = whitespace + ['x', '+', '1'].join(whitespace) + whitespace;
            equal(importLaTeX(mx, keep, text).getExpressionString(), 'x+1');
        }
        for (const [text, start, end] of [['x\u00a0+1', 1, 2], ['x\u2003+1', 1, 2], ['x\u3000+1', 1, 2],
            ['x+𝑥', 2, 4], ['x+\udc65', 2, 3], ['x+中', 2, 3], ['\\(x+𝑥\\)', 4, 6], ['$x+$', 3, 3]]) {
            latexError(mx, keep, text, 'INVALID_SYNTAX', start, end);
        }
        equal(importLaTeX(mx, keep, 'x\\quad+\\qquad 1').getExpressionString(), 'x+1');
        for (const text of ['x^\\quad2', 'x^\\,2', '\\frac\\quad{x}{y}', '\\frac{x}\\quad{y}', '\\operatorname\\quad{rem}(x,y)']) {
            equal(keep(mx.LaTeX.importExpression(text)).isSuccess(), false);
        }
        check(true);
    },

    testApi0423(mx, keep, check) {
        const expression = keep(new mx.Expression('2+2'));
        const trace = keep(new mx.CalcStepsRegister());
        equal(expression.calculate(), 4);
        equal(expression.calculate(null), 4);
        equal(expression.calculate(trace), 4);
        equal(records(trace, keep).isEmpty(), false);
        equal(expression.calculateWithCancel(0), 4);
        equal(expression.calculateWithCancel(trace, 0), 4);
        const argument = keep(new mx.Argument('a=2+2'));
        equal(argument.getArgumentValueWithCancel(null, 0), argument.getArgumentValue());
        const fn = keep(new mx.Function('f(x)=x*x'));
        equal(fn.calculate(2), 4);
        equal(fn.calculateWithCancel([2], 0), 4);
        equal(fn.calculateWithCancel([keep(new mx.Argument('x', 2))], 0), 4);
        equal(fn.calculate([]), NaN);
        equal(fn.calculateWithCancel([], 0), NaN);
        const legacy = () => expression.calculate();
        check(legacy() === 4);
    },

    testApi0434(mx, keep, check) {
        const m = mx.mXparser;
        const id = m.acquireCancellationTokenId();
        const fresh = () => keep(new mx.Expression('sum(i,1,10,i)'));
        try {
            m.cancelCalculation(id);
            equal(fresh().calculateWithCancel(id), NaN);
            m.resetCalculationCancellation(id);
            equal(fresh().calculateWithCancel(id), 55);
            m.cancelCurrentCalculation();
            check(Number.isNaN(fresh().calculate()));
        } finally {
            m.resetCancelCurrentCalculationFlag();
            m.releaseCancellationTokenId(id);
        }
    },

    testApi0446(mx, keep, check) {
        const m = mx.mXparser;
        const id = m.acquireCancellationTokenId();
        const fresh = () => keep(new mx.Expression('a+f(1)+r(1)', keep(new mx.Argument('a=b2.101')),
            keep(new mx.Function('f(x)=x+b2.101')), keep(new mx.RecursiveArgument('r(n)=n+b2.101'))));
        try {
            equal(keep(new mx.Expression('b2.101')).checkSyntax(), true);
            equal(fresh().calculateWithCancel(id), 17);
            m.cancelCalculation(id);
            equal(fresh().calculateWithCancel(id), NaN);
            m.resetCalculationCancellation(id);
            check(keep(new mx.Expression('b2.101')).checkSyntax());
        } finally {
            m.releaseCancellationTokenId(id);
        }
    },

    testApi0452(mx, keep, check) {
        const e = keep(new mx.Expression('2+2'));
        const a = keep(new mx.Argument('a=2+2'));
        const f = keep(new mx.Function('f(x)=x*x'));
        const x = keep(new mx.Argument('x', 2));
        f.setArgumentValue(0, 2);
        const r = keep(new mx.RecursiveArgument('r(n)=n+100'));
        const m = mx.mXparser;
        const id = m.acquireCancellationTokenId();
        try {
            for (const token of [0, id]) {
                for (const value of [e.calculateWithCancel(token), e.calculateWithCancel(null, token),
                    a.getArgumentValueWithCancel(token), a.getArgumentValueWithCancel(null, token),
                    f.calculateWithCancel(token), f.calculateWithCancel(null, token),
                    f.calculateWithCancel([2], token), f.calculateWithCancel([x], token)]) equal(value, 4);
                equal(r.getArgumentValueWithCancel(2, token), 102);
            }
            check(true);
        } finally {
            m.releaseCancellationTokenId(id);
        }
    },

    testApi0458(mx, keep, check) {
        const expr = keep(new mx.Expression('missing339+[unit339]+fun339(missing339)'));
        const first = expr.getCopyOfInitialTokens().map(keep);
        const count = first.length;
        equal(first.filter(token => token.tokenStr === 'missing339' && token.looksLike === 'argument').length, 2);
        equal(first.filter(token => token.tokenStr === '[unit339]' && token.looksLike === 'unit/const').length, 1);
        equal(first.filter(token => token.tokenStr === 'fun339' && token.looksLike === 'function').length, 1);
        const firstToken = first[0];
        firstToken.tokenStr = 'changed339';
        firstToken.looksLike = 'changed339';
        first.length = 0;
        const second = expr.getCopyOfInitialTokens().map(keep);
        equal(second.length, count);
        equal(second[0].isAliasOf(firstToken), false);
        equal(second[0].tokenStr, 'missing339');
        equal(second[0].looksLike, 'argument');
        const unicode = keep(new mx.Expression('α+?')).getCopyOfInitialTokens().map(keep);
        equal(unicode.some(token => token.tokenStr === 'α' && token.looksLike === 'argument'), true);
        equal(unicode.some(token => token.tokenStr === '?' && token.looksLike === 'error'), true);
        const known = keep(new mx.Expression('2+3')).getCopyOfInitialTokens().map(keep);
        check(known.every(token => token.tokenTypeId !== mx.Token.NOT_MATCHED && token.looksLike === ''));
    },

    testApi0459(mx, keep, check) {
        const math = mx.MathFunctions;
        for (const [row, expected] of [[0, 1], [2, 2], [25, 4638590332229999353], [26, 4.963124652361876e19], [46341, NaN]]) {
            equal(math.bellNumber(mx.int32(row)), expected);
        }
        const id = mx.mXparser.acquireCancellationTokenId();
        try {
            mx.mXparser.cancelCalculation(id);
            equal(math.bellNumberWithCancel(mx.int32(26), id), NaN);
            check(math.bellNumberWithCancel(mx.int32(1), id) === 1);
        } finally {
            mx.mXparser.releaseCancellationTokenId(id);
        }
    },

    testApi0460(mx, keep, check, require, {assert}) {
        const values = new Float64Array([9, 2, 7, 2, -1]);
        equal(mx.Statistics.median(values), 2);
        assert.deepEqual([...values], [-1, 2, 2, 7, 9]);
        assert.deepEqual(mx.NumberTheory.sortAsc(new Float64Array([9, 2, 7])), [1, 2, 0]);
        check(true);
    },

    testApi0461(mx, keep, check) {
        const m = mx.mXparser;
        const r = mx.BinaryRelations;
        const next = 1.0000000000000002;
        m.setExactComparison();
        for (const [name, expected] of [['eq', 0], ['neq', 1], ['lt', 1], ['gt', 0], ['leq', 1], ['geq', 0]]) {
            equal(r[name](1, next), expected);
        }
        equal(r.eq(-0, 0), 1);
        equal(r.eq(Infinity, Infinity), 1);
        equal(r.lt(NaN, 1), NaN);
        m.setEpsilonComparison();
        equal(r.eq(1, next), 1);
        check(r.lt(1, next) === 0);
    },

    testApi0462(mx, keep, check, require, {assert}) {
        const m = mx.mXparser;
        const n = mx.NumberTheory;
        const eps = m.getEpsilon();
        const values = [3, 1 + 1.5 * eps, 1, 1 + 0.75 * eps, 3, -0, 0];
        for (const exact of [false, true]) {
            if (exact) m.setExactComparison();
            else m.setEpsilonComparison();
            const grouped = new Float64Array(values);
            const counted = new Float64Array(values);
            equal(n.numberOfDistValues(counted), n.getDistValues(grouped, false).length);
            assert.deepEqual(counted, grouped);
        }
        m.setEpsilonComparison();
        equal(n.numberOfDistValues(new Float64Array([NaN, 1])), NaN);
        const id = m.acquireCancellationTokenId();
        try {
            m.cancelCalculation(id);
            check(Number.isNaN(n.numberOfDistValuesWithCancel(new Float64Array(values), id)));
        } finally {
            m.releaseCancellationTokenId(id);
        }
    },

    testApi0463(mx, keep, check) {
        for (const definition of ['f(x,y)=x+2*y+offset', 'f(x, y) = x+2*y+offset',
            ' f ( x , y ) = x+2*y+offset ', 'f(α,β)=α+2*β+offset', 'f(x1,_y)=x1+2*_y+offset']) {
            const f = keep(new mx.Function(definition, keep(new mx.Constant('offset', 4))));
            equal(f.getFunctionName(), 'f');
            equal(f.getParametersNumber(), 2);
            equal(f.checkSyntax(), true);
            equal(f.calculate(3, 7), 21);
        }
        const renamed = keep(new mx.Function('f(x,y)=x+2*y'));
        renamed.setFunction('g(a,b)=a+2*b');
        equal(renamed.getFunctionName(), 'g');
        equal(renamed.checkSyntax(), true);
        equal(renamed.calculate(3, 7), 17);
        const broken = keep(new mx.Function('f(x,,y)=x+y'));
        equal(broken.checkSyntax(), false);
        equal(broken.getErrorMessage().length > 0, true);
        const a = keep(new mx.Argument('value_1=2+3'));
        equal(a.getArgumentName(), 'value_1');
        equal(a.getArgumentValue(), 5);
        for (const name of ['bias_1', '[bias]']) {
            const c = keep(new mx.Constant(name + '=2+3'));
            equal(c.getConstantName(), name);
            equal(c.getConstantValue(), 5);
        }
        const recursive = keep(new mx.RecursiveArgument('rec(n)=rec(n-1)+n'));
        recursive.addBaseCase(0, 0);
        equal(recursive.getArgumentName(), 'rec');
        equal(recursive.checkSyntax(), true);
        check(recursive.getArgumentValue(4) === 10);
    },

    testApi0464(mx, keep, check) {
        const shared = keep(new mx.Constant('sharedValue', 2));
        const left = keep(new mx.Function('left(x)=x+sharedValue', shared));
        const right = keep(new mx.Function('right(x)=x*sharedValue', shared));
        const e = keep(new mx.Expression('left(3)+right(4)', left, right));
        equal(e.calculate(), 13);
        equal(e.getSyntaxStatus(), true);
        shared.setConstantValue(3);
        equal(e.getSyntaxStatus(), true);
        equal(e.calculate(), 18);
        shared.setConstantName('renamedValue');
        equal(e.getSyntaxStatus(), false);
        equal(e.calculate(), NaN);
        shared.setConstantName('sharedValue');
        equal(e.calculate(), 18);
        check(e.getSyntaxStatus());
    },

    testApi0465(mx, keep, check) {
        const x = keep(new mx.Argument('x', 2));
        for (const text of ['0', '-0', '(+00)', '-999999999999999', '1000000000000000',
            '9007199254740993', '000000000000001', '0.1', '-2.5e-10', '1e308', '2x+003', 'x*-0']) {
            const tokens = keep(new mx.Expression(text, x)).getCopyOfInitialTokens().map(keep);
            const numbers = tokens.filter(token => token.tokenTypeId === mx.ParserSymbol.NUMBER_TYPE_ID);
            equal(numbers.length > 0, true);
            for (const token of numbers) equal(Object.is(token.tokenValue, Number(token.tokenStr)), true);
        }
        check(true);
    },

    testApi0466(mx, keep, check) {
        const m = mx.mXparser;
        const math = mx.MathFunctions;
        m.enableCanonicalRounding();
        for (const [base, exponent, expected] of [[-3, 2, 9], [-3, 3, -27], [3, 4, 81],
            [16777216, 2, 281474976710656], [-65536, 3, -281474976710656], [4096, 4, 281474976710656],
            [0.5, 3, 0.125], [2, -3, 0.125], [-0, 3, -0]]) {
            equal(Object.is(math.power(base, exponent), expected), true);
        }
        for (const [a, b, expected] of [[-20, 4, -5], [67108864, 2, 33554432], [21, 4, 5.25], [1, 0, NaN]]) {
            equal(math.div(a, b), expected);
        }
        m.disableCanonicalRounding();
        equal(Object.is(math.div(-0, 4), -0), true);
        check(math.power(-3, 3) === -27);
    },

    testApi0467(mx, keep, check) {
        equal(keep(new mx.Expression('1+2')).checkSyntax(), true);
        equal(keep(new mx.Expression('sin(1)')).checkSyntax(), true);
        const m = mx.mXparser;
        try {
            m.modifyBuiltinToken('sin', 'cos');
            m.modifyBuiltinToken('tan', 'abs');
            const expression = keep(new mx.Expression('1+2'));
            equal(expression.checkSyntax(), false);
            equal(expression.getErrorMessage().includes("'abs'"), true);
        } finally {
            m.unmodifyAllBuiltinTokens();
        }
        check(keep(new mx.Expression('sin(1)')).checkSyntax());
    },

    testApi0468(mx, keep, check) {
        const m = mx.mXparser;
        const Trig = mx.SpecialValueTrigonometric;
        m.enableSpecialCases();
        const values = keep(Trig.valuesListTrig);
        const oldFirst = keep(values.get(0));
        const oldSecond = keep(values.get(1));
        const first = keep(new Trig(32, 123, 0, 0, 0, 0, 0));
        const second = keep(new Trig(32, 456, 0, 0, 0, 0, 0));
        try {
            first.xradFrom = second.xradFrom = 100;
            first.xradTo = second.xradTo = 101;
            values.set(0, first);
            values.set(1, second);
            equal(keep(Trig.getSpecialValueTrigonometric(100)).isAliasOf(first), true);
            equal(keep(Trig.getSpecialValueTrigonometric(101)).isAliasOf(first), true);
            equal(mx.MathFunctions.sin(100), 123);
            first.xradFrom = 100.5;
            equal(mx.MathFunctions.sin(100), 456);
            m.disableSpecialCases();
            near(mx.MathFunctions.sin(100), Math.sin(100), 1e-15);
            check(true);
        } finally {
            values.set(0, oldFirst);
            values.set(1, oldSecond);
            m.enableSpecialCases();
        }
    },

    testApi0469(mx, keep, check) {
        const m = mx.mXparser;
        m.enableUlpRounding();
        const x = keep(new mx.Argument('x', 17));
        const y = keep(new mx.Argument('y', 7));
        const expression = keep(new mx.Expression('x+3*y', x, y));
        equal(expression.calculate(), 38);
        for (const [value, digits, expected] of [[-67108864, 8, -67108864], [67108865, 0, 67108865], [-1.125, 2, -1.13]]) {
            equal(mx.MathFunctions.roundWithCancel(value, digits, 0), expected);
        }
        x.setArgumentValue(-25);
        equal(expression.calculate(), -4);
        m.disableUlpRounding();
        check(expression.calculate() === -4);
    },

    testApi0470(mx, keep, check, require, {assert}) {
        const ties = new Float64Array([5, 3, 3, 5]);
        equal(mx.Statistics.mode(ties), 5);
        assert.deepEqual([...ties], [3, 3, 5, 5]);
        equal(mx.Statistics.mode(new Float64Array([2, 1, 3])), 2);
        const m = mx.mXparser;
        m.setEpsilonComparison();
        m.setEpsilon(1.5);
        try {
            const values = new Float64Array([8, 4, 5.4, 1, 7.5]);
            const ref = values.slice();
            const expected = mx.NumberTheory.getDistValues(ref, true)[0][0];
            equal(mx.Statistics.mode(values), expected);
            assert.deepEqual(values, ref);
            check(true);
        } finally {
            m.setDefaultEpsilon();
        }
    },

    testApi0471(mx, keep, check) {
        const x = keep(new mx.Argument('x', 3));
        const expression = keep(new mx.Expression('if(x>0,iff(x>2,x+4,x>0,x-4),2*x)', x));
        equal(expression.calculate(), 7);
        x.setArgumentValue(1);
        equal(expression.calculate(), -3);
        x.setArgumentValue(-2);
        equal(expression.calculate(keep(new mx.CalcStepsRegister())), -4);
        expression.setExpressionString('iff(x>0,x^2,x<0,if(x<-1,5,9))');
        check(expression.calculate() === 5);
    },

    testApi0472(mx, keep, check) {
        const m = mx.mXparser;
        m.enableCanonicalRounding();
        m.disableUlpRounding();
        m.disableAlmostIntRounding();
        const x = keep(new mx.Argument('x', 0.25));
        const y = keep(new mx.Argument('y', -0.125));
        const expression = keep(new mx.Expression('x+y', x, y));
        const f = mx.MathFunctions;
        equal(expression.calculate(), 0.125);
        equal(f.plus(0.25, 0.5), 0.75);
        equal(f.minus(-2.75, -0.5), -2.25);
        equal(f.multiply(-1.25, 0.75), -0.9375);
        equal(f.lengthRound(0.0009765625), 0.0009765625);
        equal(f.fractionalPartLength(0.0009765625), 10);
        equal(f.fractionalPartLength(0.12345678912345) >= 11, true);
        equal(f.lengthRound(0.12345678912345), 0.12345678912345);
        equal(Object.is(f.lengthRound(-0), -0), true);
        x.setArgumentValue(-1024.125);
        y.setArgumentValue(0.25);
        check(expression.calculate() === -1023.875);
    },

    testApi0473(mx, keep, check) {
        const f = mx.MathFunctions;
        const n = mx.NumberTheory;
        const view = new DataView(new ArrayBuffer(8));
        const adjacent = (positive, step) => {
            view.setFloat64(0, positive);
            view.setBigUint64(0, view.getBigUint64(0) + step);
            return view.getFloat64(0);
        };
        for (const [value, expected] of [[-0, 322], [Number.MIN_VALUE, 322], [NaN, -1], [-Infinity, -1]]) {
            equal(f.decimalDigitsBefore(value), expected);
        }
        for (const [value, expected] of [[-0, 1], [NaN, NaN], [-Infinity, Infinity]]) {
            equal(n.numberOfDigits(value), expected);
        }
        for (const places of [1, 2, 10, 16, 20, 49, 50, 100, 200, 308, 322]) {
            const threshold = Number('1e-' + places);
            equal(f.decimalDigitsBefore(adjacent(threshold, -1n)), places);
            equal(f.decimalDigitsBefore(-threshold), places - 1);
            equal(f.decimalDigitsBefore(adjacent(threshold, 1n)), places - 1);
        }
        for (const places of [1, 2, 10, 16, 20, 49, 50, 100]) {
            const threshold = Number('1e' + places);
            equal(n.numberOfDigits(adjacent(threshold, -1n)), places);
            equal(n.numberOfDigits(-threshold), places + 1);
            equal(n.numberOfDigits(adjacent(threshold, 1n)), places + 1);
        }
        for (const [value, expected] of [[adjacent(1e200, -1n), 200], [-1e200, 309],
            [adjacent(1e200, 1n), 309], [adjacent(1e308, -1n), 309], [-1e308, 309], [adjacent(1e308, 1n), 309]]) {
            equal(n.numberOfDigits(value), expected);
        }
        check(true);
    },

    testApi0474(mx, keep, check) {
        const literal = keep(new mx.Argument('x=000000005'));
        const dependent = keep(new mx.Argument('y=2*x+1', literal));
        const forced = keep(new mx.Argument('z=5', true));
        equal(literal.getArgumentType(), mx.Argument.FREE_ARGUMENT);
        equal(literal.getArgumentValue(), 5);
        equal(dependent.getArgumentType(), mx.Argument.DEPENDENT_ARGUMENT);
        equal(dependent.getArgumentValue(), 11);
        equal(forced.getArgumentType(), mx.Argument.DEPENDENT_ARGUMENT);
        equal(forced.getArgumentValue(), 5);
        const m = mx.mXparser;
        m.cancelCurrentCalculation();
        let cancelled;
        try {
            cancelled = keep(new mx.Argument('x=5'));
        } finally {
            m.resetCancelCurrentCalculationFlag();
        }
        equal(cancelled.getArgumentType(), mx.Argument.DEPENDENT_ARGUMENT);
        equal(cancelled.getArgumentValue(), 5);
        const sin = m.getKeyWords().map(keep).find(keyword => keyword.wordString === 'sin');
        equal(Boolean(sin), true);
        const original = sin.wordString;
        try {
            sin.wordString = 'cos';
            const duplicate = keep(new mx.Argument('x=5'));
            equal(duplicate.getArgumentType(), mx.Argument.DEPENDENT_ARGUMENT);
            check(Number.isNaN(duplicate.getArgumentValue()));
        } finally {
            sin.wordString = original;
        }
    },

    testApi0551(mx, keep, check) {
        const price = keep(new mx.Function('price', 'subtotal(n)+fee+adjustment', 'n'));
        price.defineFunction('subtotal', '2*n', 'n');
        price.defineConstant('fee', 3);
        price.defineArgument('adjustment', 0);
        price.setParametersNumber(1);
        const invoice = keep(new mx.Expression('price(10)', price));
        const phases = [
            [() => {}, true, 23], [() => price.removeConstants('fee'), false, NaN],
            [() => price.defineConstant('fee', 4), true, 24],
            [() => price.removeFunctions('subtotal'), false, NaN],
            [() => price.defineFunction('subtotal', '3*n', 'n'), true, 34],
            [() => price.removeArguments('adjustment'), false, NaN],
            [() => { price.defineArgument('adjustment', 5); price.setParametersNumber(1); }, true, 39],
        ];
        for (const [change, syntax, value] of phases) {
            change();
            equal(invoice.checkSyntax(), syntax);
            equal(invoice.calculate(), value);
        }
        check(true);
    },

    testApi0530(mx, keep, check) {
        const offset = keep(new mx.Argument('offset', 1));
        const r = keep(new mx.RecursiveArgument('r(n)=n+offset', offset));
        const limit = 65536;
        equal(r.getArgumentValue(8), 9);
        equal(r.getArgumentValue(limit), limit + 1);
        offset.setArgumentValue(2);
        equal(r.getArgumentValue(8), 9);
        equal(r.getArgumentValue(limit), limit + 2);
        r.addBaseCase(limit + 1, 42);
        equal(r.getArgumentValue(limit + 1), 42);
        equal(r.getArgumentValue(limit), limit + 2);
        offset.setArgumentValue(3);
        equal(r.getArgumentValue(limit), limit + 2);
        r.resetAllCases();
        check(r.getArgumentValue(limit + 1) === limit + 4);
    },

    testApi0531(mx, keep, check, require, {assert}) {
        const index = keep(new mx.Argument('i', 0));
        const value = keep(new mx.Expression('i', index));
        const one = keep(new mx.Expression('1'));
        const m = mx.mXparser, n = mx.NumberTheory, s = mx.Statistics, f = mx.MathFunctions;
        const epsilon = 2 ** -55;
        for (const [from, to, delta] of [[1, 2, epsilon], [2, 1, -epsilon]]) {
            for (const [owner, names] of [[n, ['sigmaSummation', 'piProduct', 'min', 'max']], [s, ['avg', 'var', 'std']]]) {
                for (const name of names) equal(owner[name](value, index, from, to, delta), NaN);
            }
            equal(f.getFunctionValues(value, index, from, to, delta), null);
        }
        m.disableCanonicalRounding();
        for (const [from, to, delta] of [[1, 2, epsilon], [2, 1, -epsilon]]) {
            equal(n.sigmaSummation(value, index, from, to, delta), NaN);
            equal(n.piProduct(value, index, from, to, delta), NaN);
        }
        equal(n.sigmaSummation(value, index, 1, 4, 2), 4);
        equal(n.piProduct(value, index, 4, 1, -2), 8);
        equal(s.avg(value, index, 1, 4, 2), 2);
        equal(n.sigmaSummation(value, index, 1, 4, Infinity), 1);
        equal(n.max(value, index, 1, 4, Infinity), 4);
        equal(n.min(one, index, -Infinity, 4, 1), NaN);
        assert.deepEqual(f.getFunctionValues(value, index, 1, 4, 2), [1, 3, 4]);
        assert.deepEqual(f.getFunctionValues(value, index, 4, 1, -2), [4, 2, 1]);
        m.setMaxAllowedFunctionValuesSamples(3);
        equal(f.getFunctionValues(one, index, 1, 4, 1), null);
        equal(one.calculate(), 1);
        const id = m.acquireCancellationTokenId();
        try {
            index.setArgumentValue(7);
            m.cancelCalculation(id);
            equal(s.stdWithCancel(one, index, 1, 3, 1, id), NaN);
            equal(index.getArgumentValue(), 7);
            equal(s.varWithCancel(one, index, 2, 2, 1, id), 0);
            equal(index.getArgumentValue(), 2);
            m.resetCalculationCancellation(id);
            const callback = {
                getParametersNumber: () => 1,
                getParameterName: () => 'x',
                setParameterValue() {},
                calculate() { m.cancelCalculation(id); return 1; },
                clone() { return this; },
            };
            const gate = keep(new mx.Function('gate', callback));
            const gated = keep(new mx.Expression('gate(i)', index, gate));
            equal(s.varWithCancel(gated, index, 1, 3, 1, id), NaN);
            check(index.getArgumentValue() === 1);
        } finally {
            m.releaseCancellationTokenId(id);
        }
    },

    testApi0532(mx, keep, check) {
        const m = mx.mXparser;
        for (const get of ['getMaxAllowedSyntaxNestingDepth', 'getMaxAllowedSyntaxDependencyDepth', 'getShortSyntaxBufferSize']) {
            equal(m[get](), 256);
        }
        const resources = keep(mx.StringModel.getStringResources());
        const reason = resources.RECURSION_CALLS_COUNTER_EXCEEDED;
        const nested = keep(new mx.Expression('((1+1))'));
        equal(nested.checkLexSyntax(), true);
        equal(nested.calculate(), 2);
        equal(nested.calculate(), 2);
        for (const size of [1, 2, 3, 4, 255, 256, 257, 4096]) {
            m.setShortSyntaxBufferSize(size);
            equal(m.getShortSyntaxBufferSize(), size);
            equal(nested.checkLexSyntax(), true);
            equal(keep(new mx.Expression('1')).checkLexSyntax(), true);
            equal(keep(new mx.Expression('1+1')).checkLexSyntax(), true);
        }
        const term = 'sin([m])+(1(+)0)+12+';
        for (const buffer of [512, 4096]) {
            for (const length of [buffer - 1, buffer]) {
                let valid = '';
                while (valid.length + term.length < length) valid += term;
                valid = valid.padEnd(length, '1');
                for (const text of [valid, valid.slice(0, -1) + ')']) {
                    m.setShortSyntaxBufferSize(1);
                    const first = keep(new mx.Expression(text));
                    const lex = first.checkLexSyntax();
                    const lexMessage = first.getErrorMessage();
                    const syntax = first.checkSyntax();
                    const syntaxMessage = first.getErrorMessage();
                    m.setShortSyntaxBufferSize(buffer);
                    const other = keep(new mx.Expression(text));
                    equal(other.checkLexSyntax(), lex);
                    equal(other.getErrorMessage(), lexMessage);
                    equal(other.checkSyntax(), syntax);
                    equal(other.getErrorMessage(), syntaxMessage);
                    equal(lex, text === valid);
                    equal(syntax, text === valid);
                }
            }
        }
        m.setShortSyntaxBufferSize(512);
        equal(nested.checkLexSyntax(), true);
        m.setShortSyntaxBufferSize(4097);
        equal(m.getShortSyntaxBufferSize(), 512);
        m.setMaxAllowedSyntaxNestingDepth(1);
        m.setMaxAllowedSyntaxNestingDepth(257);
        equal(m.getMaxAllowedSyntaxNestingDepth(), 1);
        equal(keep(new mx.Expression('(1+1)')).checkLexSyntax(), true);
        equal(nested.checkLexSyntax(), false);
        equal(nested.getErrorMessage().includes(reason), true);
        equal(nested.checkSyntax(), false);
        equal(nested.getErrorMessage().includes(reason), true);
        equal(nested.calculate(), NaN);
        m.setDefaultMaxAllowedSyntaxNestingDepth();
        m.setDefaultShortSyntaxBufferSize();
        equal(nested.checkSyntax(), true);
        equal(nested.calculate(), 2);
        equal(m.getShortSyntaxBufferSize(), 256);
        const s = mx.SerializationUtils;
        s.enableBinarySerializationIamAwareOfSecurityRisks();
        try {
            const restored = keep(s.deserializeFromBytes(s.serializeToBytes(nested), mx.Expression));
            equal(restored.checkSyntax(), true);
            equal(restored.getErrorMessage().includes(resources.ALREADY_CHECKED_NO_ERRORS), false);
        } finally {
            s.disableBinarySerialization();
        }
        const leaf = keep(new mx.Argument('cfg0', '1'));
        const middle = keep(new mx.Argument('cfg1', 'cfg0', leaf));
        const dependent = keep(new mx.Expression('cfg1', middle));
        equal(dependent.checkSyntax(), true);
        m.setMaxAllowedSyntaxDependencyDepth(1);
        m.setMaxAllowedSyntaxDependencyDepth(0);
        equal(m.getMaxAllowedSyntaxDependencyDepth(), 1);
        equal(dependent.checkSyntax(), false);
        equal(dependent.getErrorMessage().includes(reason), true);
        m.setDefaultMaxAllowedSyntaxDependencyDepth();
        equal(dependent.checkSyntax(), true);
        equal(dependent.calculate(), 1);
        m.setMaxAllowedSyntaxNestingDepth(1);
        m.setMaxAllowedSyntaxDependencyDepth(1);
        m.setShortSyntaxBufferSize(512);
        m.setDefaultOptions();
        check(m.getMaxAllowedSyntaxNestingDepth() === 256 &&
            m.getMaxAllowedSyntaxDependencyDepth() === 256 && m.getShortSyntaxBufferSize() === 256);
    },

    testApi0533(mx, keep, check) {
        const x = keep(new mx.Argument('x', 2));
        const order = keep(new mx.Argument('order', 10.4));
        const expression = keep(new mx.Expression('dern(1, order, x)', order, x));
        const constant = keep(new mx.Expression('1', x));
        const saved = keep(mx.StringModel.getStringResources());
        mx.StringModel.setStringResources(keep(mx.StringResources.languagePolish()));
        try {
            equal(expression.calculate(), 0);
            const previous = expression.getErrorMessage();
            order.setArgumentValue(10.6);
            equal(expression.calculate(), NaN);
            equal(expression.getSyntaxStatus(), true);
            equal(x.getArgumentValue(), 2);
            equal(expression.getErrorMessage().startsWith(previous), true);
            equal(expression.getErrorMessage().includes('Rząd pochodnej przekracza dopuszczalne maksimum.'), true);
            order.setArgumentValue(2.4);
            equal(expression.calculate(), 0);
            const calc = mx.Calculus;
            equal(calc.derivativeNth(constant, 2, x, 0, calc.RIGHT_DERIVATIVE, 1e-8, 2), 0);
            equal(calc.derivativeNth(constant, 3, x, 0, calc.RIGHT_DERIVATIVE, 1e-8, 2), 0);
            check(calc.integralTrapezoid(constant, x, 0, 1, 1e-8, 31) === 1);
        } finally {
            mx.StringModel.setStringResources(saved);
        }
    },

    testApi0534(mx, keep, check, require, {assert}) {
        const m = mx.mXparser;
        const recheck = expression => {
            const resources = keep(mx.StringModel.getStringResources());
            equal(expression.checkSyntax(), true);
            equal(expression.getErrorMessage().includes(resources.ALREADY_CHECKED_NO_ERRORS), false);
            equal(expression.checkSyntax(), true);
            equal(expression.getErrorMessage().includes(resources.ALREADY_CHECKED_NO_ERRORS), true);
        };
        const e = keep(new mx.Expression('cos(0)+1'));
        m.unremoveAllBuiltinTokens();
        recheck(e);
        equal(e.calculate(), 2);
        m.removeBuiltinTokens('cos');
        const removed = m.getBuiltinTokensToRemove();
        assert.deepEqual(removed, ['cos']);
        removed[0] = 'sin';
        equal(e.checkSyntax(), false);
        m.unremoveBuiltinTokens('cos');
        recheck(e);
        m.setToOverrideBuiltinTokens();
        equal(m.checkIfsetToOverrideBuiltinTokens(), true);
        recheck(e);
        m.setNotToOverrideBuiltinTokens();
        equal(m.checkIfsetToOverrideBuiltinTokens(), false);
        recheck(e);
        m.setMaxAllowedSyntaxNestingDepth(8);
        recheck(e);
        m.setDefaultMaxAllowedSyntaxNestingDepth();
        recheck(e);
        m.modifyBuiltinToken('cos', 'snapshotcos', 'snapshot description');
        const modified = m.getBuiltinTokensToModify();
        assert.deepEqual(modified, [['cos', 'snapshotcos', 'snapshot description']]);
        modified[0][1] = 'unused';
        const renamed = keep(new mx.Expression('snapshotcos(0)+1'));
        recheck(renamed);
        equal(renamed.calculate(), 2);
        m.setDefaultOptions();
        equal(renamed.checkSyntax(), false);
        recheck(e);
        m.modifyBuiltinToken('cos', 'snapshotcos');
        let value = 0;
        const gate = keep(new mx.Function('snapshotgate', {
            getParametersNumber: () => 1,
            getParameterName: () => 'x',
            setParameterValue(index, parameter) { value = parameter; },
            calculate() { m.unmodifyBuiltinTokens('cos'); return value; },
            clone() { return this; },
        }));
        const nested = keep(new mx.Expression('sum(i,snapshotgate(1),1,snapshotcos(0))', gate));
        equal(nested.calculate(), 1);
        equal(nested.checkSyntax(), false);
        m.unmodifyAllBuiltinTokens();
        check(m.getBuiltinTokensToRemove().length === 0);
    },

    testApi0535(mx, keep, check) {
        const m = mx.mXparser;
        const f = keep(new mx.Function('f(n) = if(n > 0, f(n-1) + 1, 0)'));
        const g = keep(new mx.Function('g(n) = if(n > 0, g(n-1) + 1, 0)'));
        const resources = keep(mx.StringModel.getStringResources());
        m.setMaxAllowedRecursionDepth(3);
        const atLimit = keep(new mx.Expression('f(1) + g(0)', f, g));
        equal(atLimit.calculate(), 1);
        equal(atLimit.calculate(), 1);
        const n = keep(new mx.Argument('n', 2));
        const fallback = keep(new mx.Expression('f(n) ?? 7', f, n));
        equal(fallback.calculate(), 7);
        equal(fallback.getErrorMessage().includes(resources.RECURSION_CALLS_COUNTER_EXCEEDED), true);
        n.setArgumentValue(1);
        equal(fallback.calculate(), 1);
        equal(fallback.calculate(), 1);
        check(!fallback.getErrorMessage().includes(resources.RECURSION_CALLS_COUNTER_EXCEEDED));
        m.setDefaultMaxAllowedRecursionDepth();
    },

    testApi0536(mx, keep, check) {
        const m = mx.mXparser;
        const defaultDepth = m.getMaxAllowedEvaluationDepth();
        const resources = keep(mx.StringModel.getStringResources());
        const reason = resources.EVALUATION_DEPTH_LIMIT_EXCEEDED;
        const sums = keep(new mx.Expression('sum(i,1,2,sum(j,1,2,i+j)) ?? 7'));
        m.setMaxAllowedEvaluationDepth(3);
        m.setMaxAllowedEvaluationDepth(0);
        equal(m.getMaxAllowedEvaluationDepth(), 3);
        equal(sums.calculate(), 12);
        m.setMaxAllowedEvaluationDepth(2);
        equal(sums.calculate(), NaN);
        equal(sums.getErrorMessage().includes(reason), true);
        m.setMaxAllowedEvaluationDepth(3);
        equal(sums.calculate(), 12);
        equal(sums.getErrorMessage().includes(reason), false);
        const inner = keep(new mx.Expression('2+2'));
        let samples = 0, receivedNaN = false;
        const probe = {
            getParametersNumber: () => 1,
            getParameterName: () => 'x',
            setParameterValue() {},
            calculate() {
                samples++;
                m.setMaxAllowedEvaluationDepth(1);
                const result = inner.calculate();
                receivedNaN = Number.isNaN(result);
                return result;
            },
            clone() { return this; },
        };
        const x = keep(new mx.Argument('x', 0));
        const integrand = keep(new mx.Expression('depthprobe(x)', keep(new mx.Function('depthprobe', probe)), x));
        const integrate = () => mx.Calculus.integralTrapezoid(integrand, x, 0, 1, 1e-8, 1);
        m.setMaxAllowedEvaluationDepth(2);
        equal(integrate(), 4);
        equal(samples > 1, true);
        equal(m.getMaxAllowedEvaluationDepth(), 1);
        let before = samples;
        equal(integrate(), NaN);
        equal(samples, before + 1);
        equal(receivedNaN && integrand.getErrorMessage().includes(reason), true);
        m.setMaxAllowedEvaluationDepth(2);
        equal(integrate(), 4);
        equal(integrand.getErrorMessage().includes(reason), false);
        before = samples;
        m.setMaxAllowedEvaluationDepth(1);
        equal(mx.NumberTheory.sigmaSummation(integrand, x, 1, 2, 1), NaN);
        equal(samples, before + 1);
        equal(integrand.getErrorMessage().includes(reason), true);
        before = samples;
        x.setArgumentValue(9);
        equal(mx.Calculus.forwardDifference(integrand, 1, x, 0), NaN);
        equal(samples, before + 1);
        equal(x.getArgumentValue(), 9);
        m.setDefaultMaxAllowedEvaluationDepth();
        equal(m.getMaxAllowedEvaluationDepth(), defaultDepth);
        m.setMaxAllowedEvaluationDepth(1);
        m.setDefaultOptions();
        check(m.getMaxAllowedEvaluationDepth() === defaultDepth);
    },

    testApi0537(mx, keep, check, require, {assert}) {
        const m = mx.mXparser;
        const defaults = () => {
            equal(m.getMaxAllowedFunctionValuesSamples(), 1000000);
            equal(m.getMaxAllowedAutomaticBaseValues(), 65536);
            equal(m.getMaxAllowedErrorMessageLength(), 10000);
        };
        defaults();
        const index = keep(new mx.Argument('i', 0));
        const value = keep(new mx.Expression('i', index));
        const samples = end => mx.MathFunctions.getFunctionValues(value, index, 1, end, 1);
        m.setMaxAllowedFunctionValuesSamples(2);
        m.setMaxAllowedFunctionValuesSamples(-1);
        equal(m.getMaxAllowedFunctionValuesSamples(), 2);
        assert.deepEqual(samples(2), [1, 2]);
        equal(samples(3), null);
        m.setMaxAllowedFunctionValuesSamples(0);
        assert.deepEqual(samples(3), [1, 2, 3]);
        const offset = keep(new mx.Argument('offset', 1));
        const r = keep(new mx.RecursiveArgument('r(n)=n+offset', offset));
        m.setMaxAllowedAutomaticBaseValues(3);
        m.setMaxAllowedAutomaticBaseValues(-1);
        equal(m.getMaxAllowedAutomaticBaseValues(), 3);
        equal(r.getArgumentValue(2), 3);
        equal(r.getArgumentValue(3), 4);
        offset.setArgumentValue(2);
        equal(r.getArgumentValue(2), 3);
        equal(r.getArgumentValue(3), 5);
        m.setMaxAllowedAutomaticBaseValues(0);
        equal(r.getArgumentValue(3), 5);
        offset.setArgumentValue(3);
        equal(r.getArgumentValue(3), 5);
        m.setMaxAllowedEvaluationDepth(1);
        for (const limit of [1, 2, 3, 8, 64]) {
            m.setMaxAllowedErrorMessageLength(limit);
            m.setMaxAllowedErrorMessageLength(-1);
            const invalid = keep(new mx.Expression('unknownName+1'));
            const stopped = keep(new mx.Expression('sum(i,1,2,i)'));
            equal(m.getMaxAllowedErrorMessageLength(), limit);
            equal(invalid.checkSyntax(), false);
            equal(invalid.getErrorMessage().length <= limit, true);
            equal(stopped.calculate(), NaN);
            equal(stopped.getErrorMessage().length <= limit, true);
        }
        m.setMaxAllowedErrorMessageLength(0);
        const invalid = keep(new mx.Expression('unknownName+1'));
        equal(invalid.checkSyntax(), false);
        equal(invalid.getErrorMessage().length > 64, true);
        m.setDefaultMaxAllowedFunctionValuesSamples();
        m.setDefaultMaxAllowedAutomaticBaseValues();
        m.setDefaultMaxAllowedErrorMessageLength();
        defaults();
        m.setMaxAllowedFunctionValuesSamples(0);
        m.setMaxAllowedAutomaticBaseValues(0);
        m.setMaxAllowedErrorMessageLength(0);
        m.setDefaultOptions();
        defaults();
        check(true);
    },

    testApi0538(mx, keep, check, require, {assert}) {
        const m = mx.mXparser;
        const resources = keep(mx.StringModel.getStringResources());
        const reason = resources.EVALUATION_WORK_LIMIT_EXCEEDED;
        const e = keep(new mx.Expression('2+3'));
        const nested = keep(new mx.Expression('sum(i,1,3,sum(j,1,3,i+j))'));
        const index = keep(new mx.Argument('i', 0));
        const sample = keep(new mx.Expression('i', index));
        const recursive = keep(new mx.RecursiveArgument('r(n)=n+1'));
        const fromRecursive = keep(new mx.Expression('r(42)', recursive));
        let receivedNaN = false;
        const probe = keep(new mx.Function('budgetProbe', {
            getParametersNumber: () => 1,
            getParameterName: () => 'x',
            setParameterValue() {},
            calculate() { receivedNaN = Number.isNaN(mx.MathFunctions.harmonicNumber(40)); return 17; },
            clone() { return this; },
        }));
        const fromCallback = keep(new mx.Expression('budgetProbe(1)', probe));
        const defaultWork = m.getMaxAllowedEvaluationWork();
        equal(defaultWork > 0, true);
        const exhausted = expr => {
            equal(expr.calculate(), NaN);
            equal(expr.getErrorMessage().includes(reason), true);
        };
        m.setMaxAllowedEvaluationWork(3);
        exhausted(e);
        m.setMaxAllowedEvaluationWork(4);
        equal(e.calculate(), 5);
        m.setMaxAllowedEvaluationWork(2);
        m.setMaxAllowedEvaluationWork(-1);
        equal(m.getMaxAllowedEvaluationWork(), 2);
        equal(e.calculate(), 5);
        m.setMaxAllowedEvaluationWork(1);
        exhausted(e);
        m.setMaxAllowedEvaluationWork(8);
        exhausted(nested);
        m.setMaxAllowedEvaluationWork(3);
        equal(mx.MathFunctions.getFunctionValues(sample, index, 1, 3, 1), null);
        equal(sample.getErrorMessage().includes(reason), true);
        m.setMaxAllowedEvaluationWork(32);
        equal(recursive.getArgumentValue(42), NaN);
        exhausted(fromRecursive);
        exhausted(fromCallback);
        equal(receivedNaN, true);
        m.setMaxAllowedEvaluationWork(0);
        equal(e.calculate(), 5);
        equal(e.getErrorMessage().includes(reason), false);
        equal(nested.calculate(), 36);
        assert.deepEqual(mx.MathFunctions.getFunctionValues(sample, index, 1, 3, 1), [1, 2, 3]);
        equal(recursive.getArgumentValue(42), 43);
        equal(m.isCurrentCalculationCancelled(), false);
        m.setDefaultMaxAllowedEvaluationWork();
        equal(m.getMaxAllowedEvaluationWork(), defaultWork);
        m.setMaxAllowedEvaluationWork(1);
        m.setDefaultOptions();
        check(m.getMaxAllowedEvaluationWork() === defaultWork);
    },

    testApi0539(mx, keep, check) {
        const m = mx.mXparser, f = mx.MathFunctions;
        const args = [mx.int32(6), mx.int32(3)];
        for (const [name, expected] of [['eulerNumber', 302], ['Stirling1Number', 225], ['Stirling2Number', 90]]) {
            equal(f[name](...args), expected);
        }
        m.setMaxAllowedRecursionDepth(6);
        for (const name of ['eulerNumber', 'Stirling1Number', 'Stirling2Number']) equal(f[name](...args), NaN);
        m.setMaxAllowedRecursionDepth(7);
        equal(f.eulerNumber(...args), 302);
        m.setMaxAllowedEvaluationWork(19);
        equal(f.Stirling1Number(...args), NaN);
        equal(f.Stirling2Number(...args), NaN);
        m.setMaxAllowedEvaluationWork(20);
        equal(f.Stirling1Number(...args), 225);
        equal(f.Stirling2Number(...args), 90);
        m.setMaxAllowedEvaluationWork(22);
        equal(f.eulerNumber(...args), NaN);
        m.setMaxAllowedEvaluationWork(23);
        equal(f.eulerNumber(...args), 302);
        m.cancelCurrentCalculation();
        try {
            equal(f.eulerNumber(...args), NaN);
            check(f.eulerNumber(mx.int32(0), mx.int32(0)) === 1);
        } finally {
            m.resetCancelCurrentCalculationFlag();
            m.setDefaultOptions();
        }
    },

    testApi0540(mx, keep, check) {
        const m = mx.mXparser, f = mx.MathFunctions, n = mx.NumberTheory;
        const harmonic = f.harmonicNumber(mx.int32(40));
        equal(Number.isFinite(harmonic), true);
        equal(f.bellNumber(mx.int32(6)), 203);
        m.setMaxAllowedEvaluationWork(38);
        equal(f.harmonicNumber(mx.int32(40)), NaN);
        m.setMaxAllowedEvaluationWork(39);
        equal(f.harmonicNumber(mx.int32(40)), harmonic);
        m.setMaxAllowedEvaluationWork(20);
        equal(f.bellNumber(mx.int32(6)), NaN);
        equal(n.primeCount(40), NaN);
        m.setMaxAllowedEvaluationWork(0);
        equal(f.bellNumber(mx.int32(6)), 203);
        equal(n.primeCount(40), 12);
        equal(m.isCurrentCalculationCancelled(), false);
        const previous = m.primesCache;
        if (previous !== null) keep(previous);
        try {
            m.setNoPrimesCache();
            m.setMaxAllowedEvaluationWork(1);
            equal(n.primeTest(65537n), true);
            check(Number.isNaN(n.primeTest(65537)));
        } finally {
            m.initPrimesCache(previous);
            m.setDefaultOptions();
        }
    },

    testApi0541(mx, keep, check) {
        const expected = new RangeError('numerical callback failure');
        const failure = {getArgumentValue() { throw expected; }, clone() { return this; }};
        const callback = {
            getParametersNumber: () => 1,
            getParameterName: () => 'x',
            setParameterValue() {},
            calculate() {
                const argument = new mx.Argument('x', failure);
                const expression = new mx.Expression('x+1', argument);
                try {
                    return mx.Calculus.forwardDifference(expression, argument);
                } catch (error) {
                    return error.name === 'std::runtime_error' && error.message === String(expected) ? 7 : -1;
                } finally {
                    expression.delete();
                    argument.delete();
                }
            },
            clone() { return this; },
        };
        const expression = keep(new mx.Expression('recovercalc(1)+1', keep(new mx.Function('recovercalc', callback))));
        equal(expression.calculate(), 8);
        check(expression.calculate() === 8);
    },

    testApi0542(mx, keep, check) {
        const m = mx.mXparser;
        const f = mx.SpecialFunctions;
        const expression = keep(new mx.Expression('logGamma(84)'));
        m.setMaxAllowedEvaluationWork(0);
        const direct = f.logGamma(84);
        const evaluated = expression.calculate();
        equal(Number.isFinite(direct), true);
        equal(Number.isFinite(evaluated), true);
        m.setMaxAllowedEvaluationWork(32);
        equal(f.logGamma(84), direct);
        equal(expression.calculate(), evaluated);
        equal(keep(new mx.Expression('logGamma(84)')).calculate(), evaluated);
        equal(mx.MathFunctions.factorial(mx.int32(83)), NaN);
        equal(f.gamma(84), NaN);
        m.cancelCurrentCalculation();
        try {
            check(Number.isNaN(f.logGamma(84)));
        } finally {
            m.resetCancelCurrentCalculationFlag();
            m.setDefaultOptions();
        }
    },

    testApi0553(mx, keep, check) {
        const squareHour = 3600 * 3600;
        const cases = [['[m/s2]', 1], ['[km/h2]', 1000 / squareHour], ['[mi/h2]', 1609.344 / squareHour],
            ['9.81*[m/s2]+2*[km/h2]+3*[mi/h2]', 9.81 + (2 * 1000 + 3 * 1609.344) / squareHour]];
        for (const [text, expected] of cases) {
            const source = keep(new mx.Expression(text));
            const imported = keep(mx.LaTeX.importExpression(source.getExpressionAsLaTeX()));
            equal(imported.isSuccess(), true);
            const restored = keep(imported.getValue());
            if (text.startsWith('[')) equal(restored.getExpressionString(), text);
            near(source.calculate(), expected, 1e-12);
            near(restored.calculate(), expected, 1e-12);
        }
        check(true);
    },

    testApi0554(mx, keep, check) {
        class Quote extends mx.FunctionExtension {
            quantity = 0;
            getParametersNumber() { return 1; }
            setParameterValue(index, quantity) { this.quantity = quantity; }
            getParameterName() { return 'quantity'; }
            calculate() { return this.quantity + 4; }
            clone() { return new Quote(); }
        }
        const invoice = keep(new mx.Expression('quote(3)', keep(new mx.Function('quote', new Quote()))));
        equal(invoice.calculate(), 7);
        const s = mx.SerializationUtils;
        const enabled = s.isBinarySerializationEnabled();
        s.enableBinarySerializationIamAwareOfSecurityRisks();
        try {
            equal(s.serializeToBytes(invoice), null);
            equal(s.checkLastOperationWasSuccessful(), false);
            equal(s.getLastOperationMessage().trim().length > 0, true);
            equal(invoice.calculate(), 7);
            const portable = keep(new mx.Expression('quote(3)', keep(new mx.Function('quote(quantity)=quantity+4'))));
            const archive = s.serializeToBytes(portable);
            equal(s.checkLastOperationWasSuccessful(), true);
            const restored = keep(s.deserializeFromBytes(archive, mx.Expression));
            equal(s.checkLastOperationWasSuccessful(), true);
            check(restored.calculate() === 7);
        } finally {
            if (!enabled) s.disableBinarySerialization();
        }
    },

    testApi0555(mx, keep, check) {
        const volume = keep(new mx.Argument('v', 1));
        const site = keep(new mx.Argument('pint_site', 0.001));
        const importLaTeX = (text, ...definitions) => {
            const result = keep(mx.LaTeX.importExpression(text, ...definitions));
            equal(result.isSuccess(), true);
            return keep(result.getValue());
        };
        const standard = importLaTeX('v\\mathrm{gal}_{\\mathrm{US}}/\\mathrm{pint}_{\\mathrm{US}}', volume);
        const custom = importLaTeX('v\\mathrm{gal}_{\\mathrm{US}}/\\mathrm{pint}_{\\mathrm{site}}', volume, site);
        near(standard.calculate(), 8, 1e-7);
        near(custom.calculate(), 3.785411784, 1e-7);
        volume.setArgumentValue(2);
        site.setArgumentValue(0.002);
        near(standard.calculate(), 16, 1e-7);
        near(custom.calculate(), 3.785411784, 1e-7);
        const rejected = keep(mx.MathJSON.exportExpressionWithDiagnostics(standard));
        equal(rejected.isSuccess(), false);
        equal(keep(rejected.getError()).getCode(), 'UNSUPPORTED_NODE');
        near(standard.calculate(), 16, 1e-7);
        const scale = keep(new mx.Argument('scale', 8));
        const portable = keep(new mx.Expression('v*scale', volume, scale));
        const exported = keep(mx.MathJSON.exportExpressionWithDiagnostics(portable));
        equal(exported.isSuccess(), true);
        const restored = keep(mx.MathJSON.importExpression(exported.getValue(), volume, scale));
        equal(restored.isSuccess(), true);
        const restoredFormula = keep(restored.getValue());
        near(restoredFormula.calculate(), 16, 1e-7);
        volume.setArgumentValue(3);
        near(restoredFormula.calculate(), 24, 1e-7);
        check(true);
    },

    testApi0563(mx, keep, check) {
        const m = mx.mXparser;
        const s = mx.SerializationUtils;
        const expression = keep(new mx.Expression('x+2', keep(new mx.Argument('x', 3))));
        equal(expression.calculate(), 5);
        s.enableBinarySerializationIamAwareOfSecurityRisks();
        try {
            const archive = s.serializeToBytes(expression);
            const restored = keep(s.deserializeFromBytes(archive, mx.Expression));
            m.modifyBuiltinToken('sin', 'plansine');
            equal(expression.checkSyntax(), true);
            equal(expression.calculate(), 5);
            m.removeBuiltinTokens('cos');
            equal(expression.checkSyntax(), true);
            equal(expression.calculate(), 5);
            keep(expression.getArgument('x')).setArgumentValue(5);
            equal(expression.calculate(), 7);
            equal(expression.calculate(), 7);
            equal(restored.calculate(), 5);
            check(restored.calculate() === 5);
        } finally {
            s.disableBinarySerialization();
            m.unmodifyBuiltinTokens('sin');
            m.unremoveBuiltinTokens('cos');
        }
    },

    testApi0564(mx, keep, check) {
        const zeros = new Float64Array(100);
        const f = mx.MathFunctions;
        equal(f.continuedPolynomial(zeros), 1);
        equal(f.continuedPolynomial(new Float64Array([2, 3, 4])), 30);
        const m = mx.mXparser;
        const id = m.acquireCancellationTokenId();
        try {
            m.cancelCalculation(id);
            check(Number.isNaN(f.continuedPolynomialWithCancel(zeros, id)));
        } finally {
            m.releaseCancellationTokenId(id);
        }
    },

    testApi0567(mx, keep, check) {
        const m = mx.mXparser;
        const punctuation = 'A & B < C > D " \'';
        const description = 'Quoted "text"; A | B\\C\r\nNext\tline\f\b\u0001';
        m.modifyBuiltinToken('sin', 'formattingexample', description);
        try {
            const query = 'key=formattingexample';
            const html = m.getHelpAsHtmlTable(query, true, true, false, punctuation, punctuation);
            const figure = m.getHelpAsHtmlTable(query, true, true, true, punctuation, punctuation);
            const queryHtml = m.getHelpAsHtmlTable('A & B < C');
            const json = m.getHelpAsJson(query, true, description);
            const csv = m.getHelpAsCsv(query, '"', ';', false);
            const markdown = m.getHelpAsMarkdownTable(query, true, true, 'First\r\nSecond');
            const safeHtml = 'A &amp; B &lt; C &gt; D " \'';
            const attr = ' class="A &amp; B &lt; C &gt; D &quot; &#39;"';
            const safeJson = JSON.stringify(description);
            equal(html.startsWith('<table' + attr + '>'), true);
            equal(html.includes('<caption>' + safeHtml + '</caption>'), true);
            equal(figure.startsWith('<figure' + attr + '>'), true);
            equal(figure.includes('<figcaption>' + safeHtml + '</figcaption>'), true);
            equal(queryHtml.includes('A &amp; B &lt; C'), true);
            equal(json.includes(safeJson) && json.indexOf(safeJson) !== json.lastIndexOf(safeJson), true);
            equal(csv.includes('"Quoted ""text""; A | B\\C\r\nNext'), true);
            equal(markdown.startsWith('### First Second'), true);
            check(markdown.includes('A \\| B\\\\C Next'));
        } finally {
            m.unmodifyBuiltinTokens('sin');
        }
    },

    testApi0568(mx, keep, check) {
        const complete = keep(new mx.PrimesCache());
        equal(complete.isInitSuccessful(), true);
        equal(complete.getCacheStatus(), mx.PrimesCache.CACHING_FINISHED);
        equal(complete.getNumberOfPrimes(), 664579);
        mx.mXparser.cancelCurrentCalculation();
        try {
            for (const cache of [keep(new mx.PrimesCache()), keep(new mx.PrimesCache(1000))]) {
                equal(cache.isInitSuccessful(), false);
                equal(cache.getCacheStatus(), mx.PrimesCache.CACHE_EMPTY);
                equal(cache.getNumberOfPrimes(), 0);
                equal(cache.getMaxNumInCache(), 0);
            }
            check(true);
        } finally {
            mx.mXparser.resetCancelCurrentCalculationFlag();
        }
    },

    testApi0569(mx, keep, check) {
        const invalid = keep(new mx.RecursiveArgument('invalid definition'));
        invalid.addBaseCase(0, 7);
        invalid.resetAllCases();
        const normal = keep(new mx.RecursiveArgument('fib(n)=fib(n-1)+fib(n-2)'));
        normal.addBaseCase(-1, 100);
        normal.addBaseCase(0, 0);
        normal.addBaseCase(1, 1);
        check(normal.getArgumentValue(6) === 8);
    },

    testApi0574(mx, keep, check) {
        const n = mx.NumberTheory;
        equal(n.numberOfDigits(9999999999n), 10);
        equal(n.numberOfDigits(10000000000n), 11);
        equal(n.numberOfDigits(10000000000n, 10n), 11n);
        equal(n.numberOfDigits(9223372036854775807n), 19);
        equal(n.digitAtPosition(1234567890n, 1, 10), 1);
        equal(n.digitAtPosition(1234567890n, 11, 10), -1);
        equal(n.digitAtPosition(999999999999999, 1, 10), 9);
        equal(n.digitAtPosition(1e20, 1, 10), 1);
        check(Number.isNaN(n.digitAtPosition(999999999999999, 16, 10)));
    },

    testApi0575(mx, keep, check) {
        const absent = keep(new mx.Expression(null, []));
        expectRejection(() => absent.getCopyOfInitialTokens(), error =>
            error.name === 'std::invalid_argument' && error.message.includes('non-null stored expression text'));
        const expression = keep(new mx.Expression('x', [keep(new mx.Argument('x', 2))]));
        equal(expression.calculate(), 2);
        expression.setDescription(null);
        equal(expression.getDescription(), null);
        const m = mx.mXparser;
        const depth = m.getMaxAllowedRecursionDepth();
        m.setMaxAllowedRecursionDepth(0);
        m.setMaxAllowedRecursionDepth(2147483647);
        equal(m.getMaxAllowedRecursionDepth(), depth);
        equal(mx.StringUtils.hexString2AsciiString('417a'), 'Az');
        equal(mx.StringUtils.hexString2AsciiString('4'), '');
        equal(mx.StringUtils.hexString2AsciiString('Aq'), '');
        const coefficients = new Float64Array([1, 3]);
        equal(mx.Evaluate.p1evl(2, coefficients, 2), 9);
        expectRejection(() => mx.Evaluate.p1evl(2, coefficients, 3), error => error instanceof RangeError);
        expectRejection(() => mx.Evaluate.polevl(2, coefficients, 2), error => error instanceof RangeError);
        check(true);
    },

    testApi0577(mx, keep, check) {
        const x = keep(new mx.Argument('x', -1));
        const finite = keep(new mx.Expression('2', x));
        const calc = mx.Calculus;
        for (const [a, b, eps] of [[-Infinity, 1, 0], [0, NaN, 0], [0, 1, Infinity], [0, 1, NaN], [0, 1, -1]]) {
            equal(calc.integralTrapezoid(finite, x, a, b, eps, 2), NaN);
        }
        equal(x.getArgumentValue(), -1);
        equal(calc.integralTrapezoid(finite, x, 0, 1, 0, 2), 2);
        equal(calc.integralTrapezoid(finite, x, 1, 0, 0, 2), -2);
        equal(calc.integralTrapezoid(finite, x, 1, 1, 0, 2), 0);
        for (const [text, result, sample] of [['sqrt(-1)', NaN, 0.5], ['exp(1000)', Infinity, 0.5],
            ['sqrt((x-0.2)*(x-0.3))', NaN, 0.25]]) {
            const expression = keep(new mx.Expression(text, x));
            equal(calc.integralTrapezoid(expression, x, 0, 1, 0, 2), result);
            equal(x.getArgumentValue(), sample);
        }
        check(true);
    },

    testApi0578(mx, keep, check) {
        const m = mx.mXparser;
        try {
            m.setEpsilon(0.125);
            equal(m.getEpsilon(), 0.125);
            for (const value of [Infinity, -Infinity, NaN, 0, -1]) {
                m.setEpsilon(value);
                equal(m.getEpsilon(), 0.125);
            }
            check(true);
        } finally {
            m.setDefaultEpsilon();
        }
    },

    testApi0579(mx, keep, check) {
        const e = keep(new mx.Expression('sin('));
        equal(e.checkSyntax(), false);
        e.setExpressionString('sin(0)+3');
        equal(e.checkSyntax(), true);
        check(e.calculate() === 3);
    },

    testApi0581(mx, keep, check) {
        const n = mx.NumberTheory;
        for (const name of ['min', 'argmin', 'max', 'argmax']) equal(n[name](null), NaN);
        for (const [owner, names] of [[mx.BooleanAlgebra, ['andVariadic', 'orVariadic', 'xorVariadic']],
            [n, ['numberOfDistValues', 'gcd', 'lcm', 'sum', 'prod']]]) {
            for (const name of names) {
                expectRejection(() => owner[name](null), error => error instanceof TypeError);
            }
        }
        expectRejection(() => n.getNumeralSystemBase(null), error => error.name === 'std::invalid_argument');
        expectRejection(() => mx.StringUtils.regexMatch(null, 'a'), error => error instanceof TypeError);
        expectRejection(() => mx.StringUtils.regexMatch('a', null), error => error instanceof TypeError);
        expectRejection(() => new mx.Token(null), error => error instanceof TypeError);
        const constant = keep(new mx.Constant(null));
        equal(constant.getSyntaxStatus(), false);
        expectRejection(() => new mx.Function(null, false, null), error => error instanceof TypeError);
        check(true);
    },

    testApi0584(mx, keep, check) {
        const size = 4096;
        const input = Float64Array.from({length: size}, (_, i) => (i * 257) % size - size / 2);
        const sorted = input.slice();
        const permutation = mx.NumberTheory.sortAsc(sorted);
        for (let i = 0; i < size; i++) {
            equal(sorted[i], i - size / 2);
            equal(sorted[i], input[permutation[i]]);
        }
        const frequent = new Float64Array([9, 2, 7, 2, -1]);
        equal(mx.Statistics.median(input), -0.5);
        equal(mx.Statistics.mode(frequent), 2);
        check(mx.NumberTheory.numberOfDistValues(frequent) === 4);
    },

    testApi0585(mx, keep, check) {
        const n = mx.NumberTheory;
        equal(n.convDecimal2OthBase(-3, 1), '-111');
        equal(n.convDecimal2OthBase(1000001, 1), 'NaN');
        equal(n.convDecimal2OthBase(-1000001, 1, 1), 'NaN');
        equal(n.convDecimal2OthBase(-6719, 16, 2), '-h.1A3F');
        check(n.convDecimal2OthBase(85, 2) === '1010101');
    },

    testApi0586(mx, keep, check) {
        const oversized = keep(new mx.PrimesCache(100000001));
        const ordinary = keep(new mx.PrimesCache(1000));
        equal(oversized.getCacheStatus(), mx.PrimesCache.CACHE_EMPTY);
        equal(oversized.getMaxNumInCache(), 0);
        equal(oversized.getNumberOfPrimes(), 0);
        equal(ordinary.getCacheStatus(), mx.PrimesCache.CACHING_FINISHED);
        equal(ordinary.getMaxNumInCache(), 1000);
        check(ordinary.getNumberOfPrimes() === 168);
    },

    testApi0587(mx, keep, check) {
        const recursive = keep(new mx.RecursiveArgument('r(n)=n+1'));
        recursive.addBaseCase(1, 42);
        recursive.addBaseCase(65537, 43);
        recursive.addBaseCase(1000001, 44);
        equal(recursive.getArgumentValue(1), 42);
        equal(recursive.getArgumentValue(65537), 43);
        check(recursive.getArgumentValue(1000001) === 1000002);
    },

    testApi0588(mx, keep, check) {
        const m = mx.mXparser;
        const previous = m.primesCache;
        if (previous !== null) keep(previous);
        m.setNoPrimesCache();
        const id = m.acquireCancellationTokenId();
        const x = keep(new mx.Argument('x', -1));
        const f = keep(new mx.Expression('x^2', x));
        try {
            m.cancelCalculation(id);
            equal(mx.NumberTheory.primeFactorsWithCancel(9973n, id).length, 0);
            equal(mx.NumberTheory.primeFactorsWithCancel(9973, id).length, 0);
            equal(mx.SpecialFunctions.incompleteBetaWithCancel(4, 1e-16, 0.5, id), NaN);
            equal(mx.Calculus.derivativeNthWithCancel(f, 2, x, 0, mx.Calculus.RIGHT_DERIVATIVE, 1e-8, 2, id), NaN);
            equal(x.getArgumentValue(), -1);
            m.resetCalculationCancellation(id);
            equal(mx.NumberTheory.primeFactorsWithCancel(9973n, id)[0], 9973n);
            check(Number.isFinite(mx.SpecialFunctions.incompleteBetaWithCancel(4, 1e-16, 0.5, id)));
        } finally {
            m.releaseCancellationTokenId(id);
            m.initPrimesCache(previous);
        }
    },

    testApi0590(mx, keep, check) {
        const original = keep(new mx.Expression('2*x + 1', keep(new mx.Argument('x', 2))));
        equal(original.calculate(), 5);
        equal(original.calculate(), 5);
        const copy = keep(original.cloneForThreadSafe());
        keep(original.getArgument('x')).setArgumentValue(3);
        keep(copy.getArgument('x')).setArgumentValue(4);
        equal(original.calculate(), 7);
        check(copy.calculate() === 9);
    },

    testApi0592(mx, keep, check) {
        const s = mx.StringUtils;
        const p = mx.ParserSymbol;
        const n = mx.NumberTheory;
        equal(s.regexMatch('item_'.repeat(120), p.nameOnlyTokenRegExp), true);
        equal(s.regexMatch('f (x, β) = 2', p.functionDefStrRegExp), true);
        equal(s.regexMatch('f (x, β) = 2', p.function1ArgDefStrRegExp), false);
        equal(s.regexMatch('f(x,) = 2', p.functionDefStrRegExp), false);
        equal(s.regexMatch('[unit] = 2', p.constUnitgDefStrRegExp), true);
        for (const [text, expected] of [['+B36.Zy', 36], ['-b1.', 1], ['b02.10', -1], ['h.', -1]]) {
            equal(n.getNumeralSystemBase(text), expected);
        }
        check(true);
    },

    testApi0593(mx, keep, check) {
        const oversized = keep(mx.MathJSON.importExpression('{"' + 'k'.repeat(4096) + '":1}'));
        equal(oversized.isSuccess(), false);
        const error = keep(oversized.getError());
        equal(error.getCode(), 'RESOURCE_LIMIT');
        equal(error.getPath(), '');
        const derivative = keep(new mx.Expression('dern(x^3,2,x)')).getExpressionAsLaTeX();
        equal(derivative.includes('d^{2}}{\\mathrm d x^{2}}'), true);
        check(keep(mx.LaTeX.importExpression(derivative)).isSuccess());
    },

    testApi0602(mx, keep, check) {
        const s = mx.SerializationUtils;
        s.enableBinarySerializationIamAwareOfSecurityRisks();
        try {
            const empty = keep(new mx.Expression(null));
            const restored = keep(s.deserializeFromBytes(s.serializeToBytes(empty), mx.Expression));
            equal(s.checkLastOperationWasSuccessful(), true);
            equal(restored.checkSyntax(), false);
            equal(restored.calculate(), NaN);
            restored.setExpressionString('2+3');
            equal(restored.calculate(), 5);
            const recursive = keep(new mx.RecursiveArgument('r(n)=r(n-1)+1'));
            recursive.addBaseCase(0, 3);
            const copy = keep(s.deserializeFromBytes(s.serializeToBytes(recursive), mx.RecursiveArgument));
            equal(s.checkLastOperationWasSuccessful(), true);
            check(copy.getArgumentValue(2) === 5);
        } finally {
            s.disableBinarySerialization();
        }
    },

    testApi0604(mx, keep, check, require, {assert}) {
        const m = mx.mXparser;
        const source = keep(new mx.Constant('source', 2));
        const chain = [keep(new mx.Argument('layer0', 'source', source))];
        for (let i = 1; i < 24; i++) chain.push(keep(new mx.Argument('layer' + i, '1', chain[i - 1])));
        const last = chain.at(-1);
        const terminal = keep(new mx.Expression(last.getArgumentName(), last));
        const branch = keep(new mx.Expression('layer0', chain[0]));
        const shared = keep(new mx.Expression('1', last, chain[0]));
        try {
            equal(terminal.calculate(), 1);
            equal(branch.calculate(), 2);
            equal(shared.calculate(), 1);
            m.setMaxAllowedDefinitionRecursionDepth(1);
            source.setConstantName('renamed');
            for (const expression of [terminal, branch, shared]) equal(expression.getSyntaxStatus(), false);
            equal(terminal.calculate(), 1);
            equal(branch.calculate(), NaN);
            equal(shared.calculate(), 1);
            m.setMaxAllowedDefinitionRecursionDepth(8);
            source.setConstantName('source');
            equal(terminal.getSyntaxStatus(), false);
            equal(shared.getSyntaxStatus(), false);
            equal(terminal.calculate(), 1);
            equal(branch.calculate(), 2);
            equal(shared.calculate(), 1);
            let diagnostic;
            try { keep(terminal.cloneForThreadSafe()); } catch (error) { diagnostic = error.message; }
            assert.equal(diagnostic, 'Maximum definition recursion depth exceeded while cloning.');
            check(true);
        } finally {
            for (let i = chain.length - 1; i > 0; i--) chain[i].removeArguments(chain[i - 1]);
            m.setDefaultMaxAllowedDefinitionRecursionDepth();
        }
    },

    testApi0605(mx, keep, check) {
        const m = mx.mXparser;
        const source = keep(new mx.Constant('source', 2));
        const left = keep(new mx.Argument('left', 'source', source));
        const right = keep(new mx.Argument('right', 'source', source));
        const original = keep(new mx.Expression('left+right', left, right));
        try {
            equal(m.getMaxAllowedDefinitionRecursionDepth(), 128);
            m.setMaxAllowedDefinitionRecursionDepth(3);
            m.setMaxAllowedDefinitionRecursionDepth(0);
            m.setMaxAllowedDefinitionRecursionDepth(129);
            equal(m.getMaxAllowedDefinitionRecursionDepth(), 3);
            let diagnostic;
            try { keep(original.cloneForThreadSafe()); } catch (error) { diagnostic = error.message; }
            equal(diagnostic, 'Maximum definition recursion depth exceeded while cloning.');
            m.setMaxAllowedDefinitionRecursionDepth(4);
            const clone = keep(original.cloneForThreadSafe());
            const clonedSource = keep(keep(clone.getArgument('left')).getConstant('source'));
            const clonedRight = keep(keep(clone.getArgument('right')).getConstant('source'));
            equal(clone.calculate(), 4);
            equal(clonedSource.isAliasOf(source), false);
            equal(clonedSource.isAliasOf(clonedRight), true);
            clonedSource.setConstantValue(3);
            equal(clone.calculate(), 6);
            equal(original.calculate(), 4);
            m.setDefaultOptions();
            check(m.getMaxAllowedDefinitionRecursionDepth() === 128);
        } finally {
            m.setDefaultMaxAllowedDefinitionRecursionDepth();
        }
    },

    testApi0654(mx, keep, check) {
        const definitions = [
            keep(new mx.Argument('', 0)), keep(new mx.Argument('freeValue', 2)),
            keep(new mx.Constant('', 0)), keep(new mx.Constant('baseValue', 3)),
            keep(new mx.Function('', 't', 't')), keep(new mx.Function('doubleIt', '2*t', 't')),
        ];
        const expression = keep(new mx.Expression('freeValue+baseValue+doubleIt(4)', ...definitions));
        equal(expression.getKeyWords().map(keep).every(keyword => keyword.wordString.length > 0), true);
        equal(expression.checkSyntax(), true);
        check(expression.calculate() === 13);
    },

    testApi0656(mx, keep, check) {
        for (const [text, expected] of [['2+3! = 10', 0], ['3! = 6', 1], ['2+3 = 5', 1]]) {
            const imported = keep(mx.LaTeX.importExpression(text));
            equal(imported.isSuccess(), true);
            equal(keep(imported.getValue()).calculate(), expected);
        }
        check(true);
    },

    testApi0657(mx, keep, check) {
        const m = mx.mXparser;
        m.changeLanguageTo('de');
        try {
            const argument = keep(new mx.Argument('basisZahlenliteral = 3'));
            equal(argument.getArgumentName(), 'basisZahlenliteral');
            equal(argument.getArgumentValue(), 3);
            equal(keep(new mx.Expression('basisZahlenliteral+2.5', argument)).calculate(), 5.5);
            check(m.getHelpAsMarkdownTable('key=Zahlenliteral').includes('Zahlenliteral'));
        } finally {
            mx.StringModel.setDefaultStringResources();
        }
    },

    testApi0659(mx, keep, check) {
        const last = keep(new mx.Function('pickLast(...) = par(-1)'));
        const outside = keep(new mx.Function('outside(...) = par(-3)'));
        equal(last.calculate(4, 8), 8);
        equal(outside.calculate(4, 8), NaN);
        const resources = keep(mx.StringModel.getStringResources());
        check(!outside.getErrorMessage().includes(resources.EXCEPTION));
    },

    testApi0662(mx, keep, check) {
        const m = mx.mXparser;
        const text = '1' + '+1'.repeat(160);
        const work = m.getMaxAllowedEvaluationWork();
        m.setMaxAllowedEvaluationWork(256);
        try {
            const incomplete = keep(new mx.Expression(text + '+('));
            const resources = keep(mx.StringModel.getStringResources());
            equal(incomplete.checkSyntax(), false);
            equal(incomplete.getErrorMessage().includes(resources.EVALUATION_WORK_LIMIT_EXCEEDED), true);
        } finally {
            m.setMaxAllowedEvaluationWork(work);
        }
        check(keep(new mx.Expression(text)).calculate() === 161);
    },
});
