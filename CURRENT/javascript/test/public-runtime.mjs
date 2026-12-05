/*
 * @(#)public-runtime.mjs        6.2.0    2026-11-04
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

import assert from 'node:assert/strict';

const moduleURL = process.env.MXPARSER_MODULE ?? import.meta.resolve('@mathparser.org/mxparser');
const {initMxParser} = await import(moduleURL);
const {default: catalog} = await import(new URL('./api.json', moduleURL),{with: {type: 'json'}});
let native, randomReads = 0;
const mx = await initMxParser({
    print() {
    }, printErr() {
    }, onRuntimeInitialized() {
        native = this;
        const getRandom = native.api_C1_03345_get;
        native.api_C1_03345_get = (...args) => {
            randomReads++;
            return getRandom(...args);
        };
    }
}), baseline = native.count_emval_handles?.();
let checks = 0, negative = 0, registrationChecks = 0, current = '';
const values = [], keep = p => {
    if (p) values.push(p);
    return p;
}, eq = (a, b) => {
    assert.deepEqual(a, b);
    checks++;
}, reject = (fn, error = TypeError) => {
    assert.throws(fn, error);
    negative++;
};
try {
    current = 'initialization copies only own options';
    let inheritedOptionReads = 0, ownOptionReads = 0;
    const ownOptions = Object.create({
        get locateFile() {
            inheritedOptionReads++;
            return undefined;
        }
    });
    Object.defineProperty(ownOptions, 'print', {
        enumerable: true,
        get() {
            ownOptionReads++;
            return () => {};
        }
    });
    const independent = await initMxParser(ownOptions);
    eq(inheritedOptionReads, 0);
    eq(ownOptionReads, 1);
    eq(keep(new independent.Expression('2+2')).calculate(), 4);

    current = 'compiled public API boundary';
    eq(randomReads, 0);
    const expected = new Set(catalog.emitted.flatMap(item => item.kind === 'field' ? [item.export + '_get', ...(!item.readonly ? [item.export + '_set'] : [])] : [item.export]));
    for (const name of expected) {
        eq(typeof native[name], 'function');
        registrationChecks++;
    }
    const actual = Object.keys(native).filter(name => /^api_C1_/.test(name));
    eq(actual.sort(), [...expected].sort());
    eq(Object.keys(native).some(name => name.startsWith('__Test')), false);
    current = 'WebAssembly build target';
    const settings = mx.mXparser;
    eq(settings.BUIT_FOR, 'WASM');
    settings.consolePrintSettings();
    eq(settings.getConsoleOutput().includes('mXparser::BUIT_FOR = WASM'), true);
    settings.resetConsoleOutput();

    current = 'global syntax options';
    const syntaxOptionsExpression = keep(new mx.Expression('((1+1))'));
    const leaf = keep(new mx.Argument('cfg0', '1'));
    const middle = keep(new mx.Argument('cfg1', 'cfg0', leaf));
    const dependent = keep(new mx.Expression('cfg1', middle));
    try {
        eq(settings.getMaxAllowedSyntaxNestingDepth(), 256);
        eq(settings.getMaxAllowedSyntaxDependencyDepth(), 256);
        eq(settings.getShortSyntaxBufferSize(), 256);
        eq(syntaxOptionsExpression.checkLexSyntax(), true);
        eq(syntaxOptionsExpression.calculate(), 2);
        eq(dependent.checkSyntax(), true);
        const term = 'sin([m])+(1(+)0)+12+';
        for (const bufferSize of [512, 4096]) {
            for (const length of [bufferSize - 1, bufferSize]) {
                let valid = '';
                while (valid.length + term.length < length) valid += term;
                while (valid.length < length) valid += '1';
                for (const text of [valid, valid.slice(0, -1) + ')']) {
                    const expected = text === valid;
                    settings.setShortSyntaxBufferSize(1);
                    const longPath = keep(new mx.Expression(text));
                    const lex = longPath.checkLexSyntax();
                    const lexMessage = longPath.getErrorMessage();
                    const syntax = longPath.checkSyntax();
                    const syntaxMessage = longPath.getErrorMessage();

                    settings.setShortSyntaxBufferSize(bufferSize);
                    const configuredPath = keep(new mx.Expression(text));
                    eq(configuredPath.checkLexSyntax(), lex);
                    eq(configuredPath.getErrorMessage(), lexMessage);
                    eq(configuredPath.checkSyntax(), syntax);
                    eq(configuredPath.getErrorMessage(), syntaxMessage);
                    eq(lex, expected);
                    eq(syntax, expected);
                }
            }
        }
        settings.setShortSyntaxBufferSize(1);
        eq(syntaxOptionsExpression.checkLexSyntax(), true);
        settings.setShortSyntaxBufferSize(512);
        eq(syntaxOptionsExpression.checkLexSyntax(), true);
        settings.setShortSyntaxBufferSize(4097);
        eq(settings.getShortSyntaxBufferSize(), 512);
        settings.setMaxAllowedSyntaxNestingDepth(1);
        settings.setMaxAllowedSyntaxNestingDepth(257);
        eq(settings.getMaxAllowedSyntaxNestingDepth(), 1);
        eq(syntaxOptionsExpression.checkLexSyntax(), false);
        eq(syntaxOptionsExpression.calculate(), NaN);
        settings.setMaxAllowedSyntaxDependencyDepth(1);
        settings.setMaxAllowedSyntaxDependencyDepth(0);
        eq(settings.getMaxAllowedSyntaxDependencyDepth(), 1);
        eq(dependent.checkSyntax(), false);
        settings.setDefaultMaxAllowedSyntaxNestingDepth();
        eq(syntaxOptionsExpression.calculate(), 2);
        settings.setDefaultMaxAllowedSyntaxDependencyDepth();
        eq(dependent.calculate(), 1);
        settings.setDefaultShortSyntaxBufferSize();
        eq(settings.getShortSyntaxBufferSize(), 256);
        reject(() => settings.setShortSyntaxBufferSize('256'));
    } finally {
        settings.setDefaultOptions();
    }
    eq(settings.getMaxAllowedSyntaxNestingDepth(), 256);
    eq(settings.getMaxAllowedSyntaxDependencyDepth(), 256);
    eq(settings.getShortSyntaxBufferSize(), 256);
    current = 'global definition recursion option';
    const depthSource = keep(new mx.Constant('source', 2));
    const depthLeaf = keep(new mx.Argument('layer0', 'source', depthSource));
    const depthMiddle = keep(new mx.Argument('layer1', '1', depthLeaf));
    const depthTerminal = keep(new mx.Expression('layer1', depthMiddle));
    const depthBranch = keep(new mx.Expression('layer0', depthLeaf));
    try {
        eq(settings.getMaxAllowedDefinitionRecursionDepth(), 128);
        eq(depthTerminal.calculate(), 1);
        eq(depthBranch.calculate(), 2);
        settings.setMaxAllowedDefinitionRecursionDepth(1);
        settings.setMaxAllowedDefinitionRecursionDepth(0);
        settings.setMaxAllowedDefinitionRecursionDepth(129);
        eq(settings.getMaxAllowedDefinitionRecursionDepth(), 1);
        reject(() => settings.setMaxAllowedDefinitionRecursionDepth('1'));

        depthSource.setConstantName('renamed');
        eq(depthTerminal.getSyntaxStatus(), false);
        eq(depthBranch.getSyntaxStatus(), false);
        eq(depthTerminal.calculate(), 1);
        eq(depthBranch.calculate(), NaN);
        reject(() => depthTerminal.cloneForThreadSafe(),
            {message: 'Maximum definition recursion depth exceeded while cloning.'});
        depthSource.setConstantName('source');
        eq(depthBranch.calculate(), 2);

        settings.setDefaultMaxAllowedDefinitionRecursionDepth();
        eq(settings.getMaxAllowedDefinitionRecursionDepth(), 128);
        eq(keep(depthTerminal.cloneForThreadSafe()).calculate(), 1);
        settings.setMaxAllowedDefinitionRecursionDepth(2);
        settings.setDefaultOptions();
        eq(settings.getMaxAllowedDefinitionRecursionDepth(), 128);
    } finally {
        settings.setDefaultMaxAllowedDefinitionRecursionDepth();
    }
    current = 'global evaluation depth option';
    const nested = keep(new mx.Expression('sum(i,1,2,sum(j,1,2,i+j)) ?? 7'));
    const depthResources = keep(mx.StringModel.getStringResources());
    try {
        eq(settings.getMaxAllowedEvaluationDepth(), 256);
        eq(nested.calculate(), 12);
        settings.setMaxAllowedEvaluationDepth(2);
        settings.setMaxAllowedEvaluationDepth(0);
        eq(settings.getMaxAllowedEvaluationDepth(), 2);
        eq(nested.calculate(), NaN);
        eq(nested.getErrorMessage().includes(depthResources.EVALUATION_DEPTH_LIMIT_EXCEEDED), true);
        settings.setDefaultMaxAllowedEvaluationDepth();
        eq(nested.calculate(), 12);
        eq(nested.getErrorMessage().includes(depthResources.EVALUATION_DEPTH_LIMIT_EXCEEDED), false);
        settings.setMaxAllowedEvaluationDepth(2);
        reject(() => settings.setMaxAllowedEvaluationDepth('256'));
    } finally {
        settings.setDefaultOptions();
    }
    eq(settings.getMaxAllowedEvaluationDepth(), 256);
    current = 'global numerical resource limits';
    const variance = keep(new mx.Expression('vari(i,1,3,i)'));
    const resourceOffset = keep(new mx.Argument('offset', 1));
    const resourceRecursive = keep(new mx.RecursiveArgument('r(n)=n+offset', resourceOffset));
    try {
        eq(settings.getMaxAllowedFunctionValuesSamples(), 1000000);
        eq(settings.getMaxAllowedAutomaticBaseValues(), 65536);
        eq(settings.getMaxAllowedErrorMessageLength(), 10000);
        settings.setMaxAllowedFunctionValuesSamples(2);
        settings.setMaxAllowedFunctionValuesSamples(-1);
        eq(settings.getMaxAllowedFunctionValuesSamples(), 2);
        eq(variance.calculate(), NaN);
        settings.setMaxAllowedFunctionValuesSamples(0);
        eq(variance.calculate(), 1);

        settings.setMaxAllowedAutomaticBaseValues(3);
        eq(resourceRecursive.getArgumentValue(2), 3);
        eq(resourceRecursive.getArgumentValue(3), 4);
        resourceOffset.setArgumentValue(2);
        eq(resourceRecursive.getArgumentValue(2), 3);
        eq(resourceRecursive.getArgumentValue(3), 5);
        settings.setMaxAllowedAutomaticBaseValues(0);
        eq(resourceRecursive.getArgumentValue(3), 5);
        resourceOffset.setArgumentValue(3);
        eq(resourceRecursive.getArgumentValue(3), 5);

        settings.setMaxAllowedErrorMessageLength(3);
        const smallDiagnostic = keep(new mx.Expression('unknownName+1'));
        eq(smallDiagnostic.checkSyntax(), false);
        eq(smallDiagnostic.getErrorMessage().length <= 3, true);
        settings.setMaxAllowedErrorMessageLength(0);
        const unboundedDiagnostic = keep(new mx.Expression('unknownName+1'));
        eq(unboundedDiagnostic.checkSyntax(), false);
        eq(unboundedDiagnostic.getErrorMessage().length > 64, true);

        settings.setDefaultMaxAllowedFunctionValuesSamples();
        settings.setDefaultMaxAllowedAutomaticBaseValues();
        settings.setDefaultMaxAllowedErrorMessageLength();
        eq(settings.getMaxAllowedFunctionValuesSamples(), 1000000);
        eq(settings.getMaxAllowedAutomaticBaseValues(), 65536);
        eq(settings.getMaxAllowedErrorMessageLength(), 10000);
        reject(() => settings.setMaxAllowedErrorMessageLength('64'));
        settings.setMaxAllowedErrorMessageLength(1);
    } finally {
        settings.setDefaultOptions();
    }
    eq(settings.getMaxAllowedErrorMessageLength(), 10000);
    current = 'global evaluation work option';
    const workExpression = keep(new mx.Expression('2+3'));
    const workNested = keep(new mx.Expression('sum(i,1,3,sum(j,1,3,i+j))'));
    const workResources = keep(mx.StringModel.getStringResources());
    try {
        eq(settings.getMaxAllowedEvaluationWork(), 600000000);
        settings.setMaxAllowedEvaluationWork(3);
        settings.setMaxAllowedEvaluationWork(-1);
        eq(settings.getMaxAllowedEvaluationWork(), 3);
        eq(workExpression.calculate(), NaN);
        eq(workExpression.getErrorMessage().includes(workResources.EVALUATION_WORK_LIMIT_EXCEEDED), true);
        settings.setMaxAllowedEvaluationWork(4);
        eq(workExpression.calculate(), 5);
        settings.setMaxAllowedEvaluationWork(1);
        eq(workExpression.calculate(), NaN);
        settings.setMaxAllowedEvaluationWork(8);
        eq(workNested.calculate(), NaN);
        eq(workNested.getErrorMessage().includes(workResources.EVALUATION_WORK_LIMIT_EXCEEDED), true);
        settings.setMaxAllowedEvaluationWork(0);
        eq(workNested.calculate(), 36);
        eq(workNested.getErrorMessage().includes(workResources.EVALUATION_WORK_LIMIT_EXCEEDED), false);
        settings.setDefaultMaxAllowedEvaluationWork();
        eq(settings.getMaxAllowedEvaluationWork(), 600000000);
        reject(() => settings.setMaxAllowedEvaluationWork('32'));
        settings.setMaxAllowedEvaluationWork(1);
    } finally {
        settings.setDefaultOptions();
    }
    eq(settings.getMaxAllowedEvaluationWork(), 600000000);
    current = 'internal numerical derivative order limit';
    for (const name of ['DEFAULT_MAX_DERIVATIVE_ORDER', 'setMaxAllowedDerivativeOrder',
        'setDefaultMaxAllowedDerivativeOrder', 'getMaxAllowedDerivativeOrder']) eq(name in settings, false);
    const argument = keep(new mx.Argument('x', 2));
    const order = keep(new mx.Argument('order', 10.4));
    const derivative = keep(new mx.Expression('dern(1, order, x)', order, argument));
    const constant = keep(new mx.Expression('1', argument));
    const savedResources = keep(mx.StringModel.getStringResources());
    const polish = keep(mx.StringResources.languagePolish());
    try {
        mx.StringModel.setStringResources(polish);
        eq(derivative.calculate(), 0);
        const previousDiagnostic = derivative.getErrorMessage();
        order.setArgumentValue(10.6);
        eq(derivative.calculate(), NaN);
        eq(derivative.getSyntaxStatus(), true);
        eq(argument.getArgumentValue(), 2);
        eq(derivative.getErrorMessage().startsWith(previousDiagnostic), true);
        eq(derivative.getErrorMessage().includes('Rząd pochodnej przekracza dopuszczalne maksimum.'), true);
        order.setArgumentValue(2.4);
        eq(derivative.calculate(), 0);
        eq(mx.Calculus.derivativeNth(constant, 2, argument, 0, mx.Calculus.RIGHT_DERIVATIVE, 1e-8, 2), 0);
        eq(mx.Calculus.derivativeNth(constant, 3, argument, 0, mx.Calculus.RIGHT_DERIVATIVE, 1e-8, 2), 0);
        eq(mx.Calculus.integralTrapezoid(constant, argument, 0, 1, 1e-8, 31), 1);
    } finally {
        mx.StringModel.setStringResources(savedResources);
    }
    current = 'public core and managed overloads';
    const randomA = keep(mx.ProbabilityDistributions.randomGenerator),
        randomB = keep(mx.ProbabilityDistributions.randomGenerator);
    eq(randomA.isAliasOf(randomB), true);
    eq(randomReads, 2);
    const x = keep(new mx.Argument('x', 2)), e = keep(new mx.Expression('x+1', x));
    eq(e.calculate(), 3);
    eq(keep(e.getArgument('x')).isAliasOf(x), true);
    const f = keep(new mx.Function('f(x)=x+1'));
    eq(f.calculate(3), 4);
    eq(f.calculate(keep(new mx.Argument('a', 4))), 5);
    current = 'zero-argument calculation and overload boundaries';
    const steps = keep(new mx.CalcStepsRegister());
    eq(e.calculate(steps), 3);
    eq(steps.result, 3);
    eq(e.calculate(null), 3);
    x.setArgumentValue(8);
    eq(e.calculate(), 9);
    eq(x.getArgumentValue(), 8);
    eq(x.getArgumentValue(steps), 8);
    eq(x.getArgumentValue(null), 8);
    eq(f.calculate(), 5);
    eq(f.calculate(steps), 5);
    eq(steps.result, 5);
    eq(f.calculate(null), NaN);
    eq(f.calculate(), 5);
    for (const [value, method] of [[e, 'calculate'], [x, 'getArgumentValue'], [f, 'calculate']]) {
        reject(() => value[method](undefined));
        reject(() => Reflect.apply(value[method], undefined, []));
        reject(() => value[method].call(steps), {name: 'BindingError'});
        const released = value.cloneHandle();
        released.delete();
        reject(() => value[method].call(released), {name: 'BindingError', message: /deleted object/});
    }
    x.setArgumentValue(2);
    current = 'public core and managed overloads';
    eq(keep(new mx.Expression()).getArgumentsNumber(), 0);
    const c = keep(new mx.Constant('c', 3));
    reject(() => f.calculate(c));
    reject(() => f.calculate(1, x));
    reject(() => new mx.Argument(x, false, null));
    reject(() => new mx.Function(f, false, null));
    reject(() => new mx.Constant(c));
    reject(() => new mx.Expression('x', true));
    current = 'excluded implementation API';
    for (const name of ['CloneCache', 'VariadicProcessor', 'ErrorHandler', 'ErrorMessage', 'JJCalls', 'StringResourcesGerman', 'BigDecimal', 'StringBuilder', 'StdLocale', 'StdStringStream', 'TokenManager']) eq(Object.hasOwn(mx, name), false);
    eq(e.showKeyWords, undefined);
    eq(mx.Expression.NOT_FOUND, undefined);
    current = 'real native instance adapters and public names';
    const token = keep(new mx.Token());
    token.tokenTypeId = mx.ParserSymbol.NUMBER_TYPE_ID;
    token.tokenId = mx.ParserSymbol.NUMBER_ID;
    eq(token.isNumber(), true);
    eq(mx.Token.isNumber, undefined);
    const copy = keep(token.clone());
    eq(copy !== null, true);
    eq(copy.isAliasOf(token), false);
    eq(copy.tokenTypeId, token.tokenTypeId);
    const lexical = keep(new mx.JavaCCToken(1, 'x'));
    eq(lexical.getValue(), null);
    eq(mx.JavaCCToken.getValue, undefined);
    eq(mx.BooleanAlgebra.and(1, 1), 1);
    eq(mx.BooleanAlgebra.or(0, 1), 1);
    eq(mx.BooleanAlgebra.not(1), 0);
    eq(mx.BooleanAlgebra.NULL, 2);
    eq(mx.syntaxchecker.EOF, 0);
    eq(mx.syntaxchecker.DECIMAL, 48);
    current = 'native vector and archive path domains';
    const resized = keep(new mx.Vector('int', -3));
    eq(resized.size(), 0);
    resized.push_back(7);
    resized.resize(-1);
    eq([resized.size(), resized.at(0)], [1, 7]);
    resized.resize(0);
    eq(resized.size(), 0);

    const archiveExpression = keep(new mx.Expression('2+2'));
    const archive = mx.SerializationUtils;
    const invalidPath = '/tmp/mxparser-validation\0.bin';
    const invalidPaths = catalog.std_string_factories ? [invalidPath, new TextEncoder().encode(invalidPath)] : [invalidPath];
    archive.enableBinarySerializationIamAwareOfSecurityRisks();
    try {
        for (const path of invalidPaths) {
            eq(archive.serializeToFile(archiveExpression, path), false);
            eq(archive.checkLastOperationWasSuccessful(), false);
            eq(archive.deserializeFromFile(path, mx.Expression), null);
            eq(archive.checkLastOperationWasSuccessful(), false);
        }
    } finally {
        archive.disableBinarySerialization();
    }

    current = 'native cleanup and borrowed cache getters';
    const stream = keep(new mx.CharStream('ab', 1, 1));
    eq(stream.getTabSize(), 1);
    stream.setTabSize(0);
    eq(stream.getTabSize(), 1);
    stream.setTabSize(-3);
    eq(stream.getTabSize(), 1);
    stream.setTabSize(8);
    eq(stream.getTabSize(), 8);
    reject(() => stream.getTabSize(1));
    eq(stream.DeleteBuffers, undefined);
    stream.Done();
    stream.ReInit('1+2', 1, 1);
    const manager = keep(new mx.SyntaxCheckerTokenManager(stream)), parser = keep(new mx.SyntaxChecker(manager));
    eq(parser.jj_nt, null);
    eq(parser.jj_input_stream, undefined);
    eq(manager.jjrounds, undefined);
    eq(parser.checkSyntax(), true);
    keep(parser.jj_nt);
    eq(typeof keep(parser.token_source).getNextToken, 'function');
    current = 'original native array alias views';
    const p = keep(new mx.ParseException(lexical, [[1, 2], []], ['a', 'b'])), table = keep(p.expectedTokenSequences),
        images = keep(p.tokenImage), q = keep(new mx.ParseException(lexical, table, images)),
        other = keep(q.expectedTokenSequences), row = keep(table.get(0)), otherRow = keep(other.get(0));
    row.set(0, 7);
    eq(otherRow.get(0), 7);
    eq(images.get(1), 'b');
    current = 'allowed native random/collection/serialization transport';
    const random = keep(new mx.Random());
    random.setSeed(7);
    eq(typeof random.nextDouble(), 'number');
    reject(() => mx.new_List('CompiledElementPtr'));
    reject(() => mx.SerializationUtils.deserializeFromBytes(new Uint8Array(), 'List<CompiledElementPtr>'));
    const list = keep(mx.new_List('double'));
    list.add(1);
    eq(list.get(0), 1);
    mx.SerializationUtils.enableBinarySerializationIamAwareOfSecurityRisks();
    try {
        const bytes = mx.SerializationUtils.serializeToBytes(e),
            restored = keep(mx.SerializationUtils.deserializeFromBytes(bytes, mx.Expression));
        eq(restored.calculate(), 3);
    } finally {
        mx.SerializationUtils.disableBinarySerialization();
    }
    for (const p of values.reverse()) if (!p.isDeleted()) p.delete();
    if (baseline !== undefined) eq(native.count_emval_handles(), baseline);
    const report = {
        status: 'MANAGED_PUBLIC_ACTUAL_PRUNED_WASM_PUBLIC_OPERATIONS_AND_PHYSICAL_API_BOUNDARY_PASS',
        checks,
        registrationChecks,
        behaviorChecks: checks - registrationChecks,
        negative,
        node: process.version,
        sdkVal: baseline === undefined ? null : {baseline, final: native.count_emval_handles()}
    };
    console.log(JSON.stringify(report));
} catch (error) {
    for (const p of values.reverse()) if (!p.isDeleted()) p.delete();
    console.error({current, checks, negative, error: error.stack});
    throw error;
}
