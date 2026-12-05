/*
 * @(#)latex-behavior.mjs        6.2.0    2026-11-30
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

// Shared Node/browser conformance. Expected strings originate in canonical Java
// ApiTest 0390–0422; the fixture records the native API source hashes.
import reference from './latex-reference.json' with {type: 'json'};

export function runLaTeXBehavior(mx, testId) {
    let checks = 0, exports = 0, aliases = 0, imports = 0;
    const keys = new Set();
    const facade = mx.LaTeX;
    const owned = [], keep = value => { if (value) owned.push(value); return value; };
    const equal = (a, b, context = '') => {
        checks++;
        if (!Object.is(a, b)) throw new Error(`${context}: expected ${JSON.stringify(b)}, received ${JSON.stringify(a)}`);
    };
    const throws = (operation, pattern) => {
        checks++;
        try { operation(); } catch (error) {
            if (!pattern.test(String(error))) throw error;
            return error;
        }
        throw new Error('Expected failure: ' + pattern);
    };
    const release = () => { for (const value of owned.splice(0).reverse()) if (!value.isDeleted()) value.delete(); };
    function failure(result, code, tokenIndex = -1, offset = -1, endOffset = -1) {
        keep(result);
        equal(result.isSuccess(), false);
        equal(result.getValue(), null);
        const diagnostic = keep(result.getError());
        equal(diagnostic.getCode(), code);
        if (offset !== null) {
            equal(diagnostic.getOffset(), offset);
            equal(diagnostic.getEndOffset(), endOffset);
        }
        equal(diagnostic.getTokenIndex(), tokenIndex);
        return diagnostic;
    }
    function imported(result) {
        keep(result);
        equal(result.isSuccess(), true);
        equal(result.getError(), null);
        return keep(result.getValue());
    }
    function exportText(source) {
        const e = keep(new mx.Expression(source));
        if (source === 'a(b+c)') e.addArguments(keep(new mx.Argument('a')));
        if (source.includes('[my_unit]')) e.addConstants(keep(new mx.Constant('[my_unit]', 1)));
        try { return e.getExpressionAsLaTeX(); }
        catch (error) { throw new Error('Export ' + source + ': ' + error.message, {cause: error}); }
    }
    function calculusVariants(c, id) {
        if (id === c.INT_ID) return [['f(x),x,a,b', '\\int_a^bf(x)\\,\\mathrm{d}x']];
        if (id === c.SOLVE_ID) return [['f(x),x,a,b', '\\operatorname{root}_{x\\in[a,b]}(f(x)=0)']];
        if (id === c.DERN_ID) {
            const expected = '\\frac{\\mathrm d^{n}}{\\mathrm d x^{n}}[f(x)]';
            return [['f(x),n,x', expected], ['f(x),n,x,eps,m', expected]];
        }
        if ([c.DER_ID, c.DER_LEFT_ID, c.DER_RIGHT_ID].includes(id)) {
            const derivative = id === c.DER_ID ? '\\frac{\\mathrm d}{\\mathrm d x}[f(x)]'
                : 'D_x^' + (id === c.DER_LEFT_ID ? '-' : '+') + '[f(x)]';
            const atPoint = '\\left.' + derivative + '\\right\\rvert_{x=p}';
            return [['f(x),x', derivative], ['f(x),x,p', atPoint],
                ['f(x),x,eps,m', derivative], ['f(x),x,p,eps,m', atPoint]];
        }
        if (id === c.FORW_DIFF_ID || id === c.BACKW_DIFF_ID) {
            const sign = id === c.FORW_DIFF_ID ? '\\Delta' : '\\nabla';
            return [['f(x),x', sign + '_{x,1}[f(x)]'], ['f(x),x,h', sign + '_{x,h}[f(x)]']];
        }
        const formats = new Map([[c.SUM_ID, '\\sum'], [c.PROD_ID, '\\prod'], [c.MIN_ID, '\\min'], [c.MAX_ID, '\\max']]);
        const renders = range => formats.has(id) ? formats.get(id) + range + 'f(i)'
            : (id === c.AVG_ID ? '\\operatorname{mean}' : id === c.VAR_ID ? 's^2' : 's') + '\\left((f(i))' + range + '\\right)';
        const stepped = '_{\\substack{i=a+k\\cdot h\\\\k\\in\\mathbb Z,\\;0\\le k\\le\\frac{b-a}{h}}}';
        return [['i,a,b,f(i)', renders('_{i=a}^{b}')], ['i,a,b,f(i),h', renders(stepped)]];
    }
    mx.mXparser.setDefaultOptions();
    try {
        equal('LaTeXExporter' in mx, false);
        equal('ReadOnlyList' in mx, false);
        equal('LaTeXNode' in mx, false);
        equal('Node' in mx, false);
        equal('Kind' in mx, false);
        equal('LaTeXParser' in mx, false);
        equal('parse' in facade, false);
        const surfaceChecks = checks;
        for (const row of reference.exports) {
            if (testId !== undefined && testId !== 'testApi' + row.test) continue;
            equal(exportText(row.input), row.expected, 'Java API ' + row.test + ' ' + row.input);
            exports++;
            release();
        }
        for (const row of reference.imports) {
            if (testId !== undefined && testId !== 'testApi' + row.test) continue;
            const result = facade.importExpression(row.input);
            if (row.error) failure(result, row.error, -1, row.offset, row.endOffset);
            else {
                const expression = imported(result);
                equal(expression instanceof mx.Expression, true);
                equal(expression.getExpressionString(), row.expected, 'Java API ' + row.test + ' ' + row.input);
                equal(expression.checkLexSyntax(), true);
                equal(expression.checkSyntax(), row.syntax, row.input);
            }
            imports++;
            release();
        }
        if (testId === undefined || ['testApi0556'].includes(testId)) {
            // Native Api0556, including a signed factor inside the right operand.
            const signedArgument = keep(new mx.Argument('x', 32));
            const signedSum = keep(new mx.Expression('(2)*x+(-23)', signedArgument));
            signedSum.disableAttemptToFixExpStrMode();
            const signedExport = keep(facade.exportExpressionWithDiagnostics(signedSum));
            equal(signedExport.isSuccess(), true);
            const signed = [[signedExport.getValue(), 41], ['2x-(-23)', 87], ['2x+(+3)', 67],
                ['2x-(+3)', 61], ['2x+(-x)', 32], ['2x+(-x^2)', -960], ['2x+(-x)^2', 1088], ['2x+(-x)/(-2)', 80]];
            for (const [input, expected] of signed) {
                equal(imported(facade.importExpression(input, signedArgument)).calculate(), expected, input);
            }
            equal(imported(facade.importFunction('f(t)=2t+(-3)')).calculate(4), 5, 'signed function definition');
            release();
        }
        if (testId === undefined || ['testApi0389', 'testApi0405'].includes(testId)) {
            // Every declared alias shares its native type/ID rule. Token predicates
            // supply fixity; no operator/name interpretation is recreated in JS.
            const canonical = new Map();
            const words = mx.mXparser.getKeyWords();
            const contexts = ['X', '(X)^2', '(X)*c', 'c-(X)', '(X)!', 'c/(X)', 'sin(X)',
                '-(X)', 'sin(X)^2', '2*(X)', 'rNor(0,X)', '(X)+c', 'c^(X)'];
            let contextCount = 0;
            for (const kw of words) {
                keep(kw);
                const t = kw.wordTypeId, id = kw.wordId, w = kw.wordString;
                keys.add(t + ':' + id);
                let source;
                if (t === mx.ParserSymbol.NUMBER_TYPE_ID) source = '2.10';
                else if (t === mx.ParserSymbol.TYPE_ID) source = id === mx.ParserSymbol.BLANK_ID ? ' ' : id === mx.ParserSymbol.COMMA_ID ? 'f(a' + w + 'b)' : '(a)';
                else if (t === mx.Function1Arg.TYPE_ID) source = w + '(x)';
                else if (t === mx.Function2Arg.TYPE_ID) source = w + '(a,b)';
                else if (t === mx.Function3Arg.TYPE_ID) source = w + '(a,b,c)';
                else if (t === mx.FunctionVariadic.TYPE_ID) source = w + (id === mx.FunctionVariadic.IFF_ID ? '(a,b,c,x)' : '(a,b,c)');
                else if (t === mx.CalculusOperator.TYPE_ID) {
                    const c = mx.CalculusOperator;
                    source = w + '(' + ([c.INT_ID, c.SOLVE_ID].includes(id) ? 'f(x),x,a,b'
                        : id === c.DERN_ID ? 'f(x),n,x'
                        : [c.DER_ID, c.DER_LEFT_ID, c.DER_RIGHT_ID, c.FORW_DIFF_ID, c.BACKW_DIFF_ID].includes(id) ? 'f(x),x' : 'i,a,b,f(i)') + ')';
                } else {
                    const token = keep(new mx.Token()); token.tokenTypeId = t; token.tokenId = id;
                    source = token.isUnaryLeftOperator() ? w + 'a' : token.isUnaryRightOperator() ? 'a' + w : token.isBinaryOperator() ? 'a' + w + 'b' : w;
                }
                const text = exportText(source), key = t + ':' + id;
                if (!canonical.has(key)) canonical.set(key, text);
                equal(text, canonical.get(key), 'alias ' + source);
                equal(text.includes('@+') || text.includes('@-'), false, source);
                if (testId === 'testApi0389' && t === mx.CalculusOperator.TYPE_ID) {
                    for (const [argumentsText, expected] of calculusVariants(mx.CalculusOperator, id)) {
                        const input = w + '(' + argumentsText + ')';
                        equal(exportText(input), expected, input);
                    }
                }
                if (testId === 'testApi0405') {
                    if (t === mx.ParserSymbol.TYPE_ID && id === mx.ParserSymbol.BLANK_ID) source = ' a ';
                    for (const context of contexts) {
                        const input = context.replace('X', source);
                        const output = exportText(input);
                        equal(output.includes('@+') || output.includes('@-'), false, input);
                        mx.mXparser.consolePrintln('LATEX-CONTEXT\t' + input + '\t=> ' + output);
                        contextCount++;
                    }
                }
                aliases++;
                release();
            }
            equal(aliases, 529); equal(keys.size, 414);
            if (testId === 'testApi0405') equal(contextCount, 529 * contexts.length);
            const udf = keep(new mx.Function('f(...) = par(1)+[npar]'));
            // Ordinary expressions intentionally lack the two UDF-only keywords;
            // exporting user functions preserves calls instead of expanding bodies.
            equal(exportText('f(x)'), 'f(x)');
            equal(udf.calculate(2, 3), 4);
            release();
        }
        if (testId === undefined || ['testApi0546', 'testApi0547', 'testApi0548', 'testApi0549'].includes(testId)) {
            // ApiTest 0414–0417 and 0546–0548: import results, typed declarations and native dependencies.
            for (const [source, start, end] of [['a+', 2, 2], ['a+}', 2, 3], ['\\frac{x}', 8, 8],
                ['\ud800', 0, 1], ['\udfff', 0, 1], ['\ud835\udc65', 0, 2], ['α+🧮+x', 2, 4]]) {
                failure(facade.importExpression(source), 'INVALID_SYNTAX', -1, start, end);
            }
            for (const source of ['', ' ', '\\', 'x^-1', 'x^{2}^{3}', '\\left(x', 'a=b=c'])
                failure(facade.importExpression(source), 'INVALID_SYNTAX', -1, null);
            for (const source of ['\\input{secret}', '\\write18{cmd}', '\\begin{matrix}1\\end{matrix}'])
                failure(facade.importExpression(source), 'UNSUPPORTED_NOTATION', -1, null);
            failure(facade.importExpression('f^{2}(x)'), 'AMBIGUOUS_NOTATION', -1, null);
            failure(facade.importExpression(' '.repeat(1000001)), 'RESOURCE_LIMIT', -1, 1000000, 1000001);

            const a = imported(facade.importArgument('a=3')), x = keep(new mx.Argument('x', 99));
            equal(a instanceof mx.Argument, true);
            equal(imported(facade.importDefinition('a=2')) instanceof mx.Argument, true);
            equal(imported(facade.importDefinition('h(x)=x^2')) instanceof mx.Function, true);
            equal(imported(facade.importDefinition('[\\mathrm{u}]=5')) instanceof mx.Constant, true);
            const constant = imported(facade.importConstant('[\\mathrm{u}]=-5'));
            equal(constant instanceof mx.Constant, true);
            equal(constant.getConstantName(), '[u]');
            equal(constant.getConstantValue(), -5);
            const dependent = imported(facade.importArgument('y=2x', [x]));
            equal(dependent.getArgumentValue(), 198);
            const functionResult = keep(facade.importFunction('f(x)=a*x', a, x, null));
            const f = imported(functionResult), fAgain = keep(functionResult.getValue());
            equal(f instanceof mx.Function, true);
            equal(f === fAgain, false);
            equal(f.isAliasOf(fAgain), true);
            const functionResultCopy = keep(functionResult.cloneHandle());
            equal(functionResult === functionResultCopy, false);
            equal(functionResult.isAliasOf(functionResultCopy), true);
            functionResult.delete();
            functionResultCopy.delete();
            equal(f.getParametersNumber(), 1);
            equal(f.getParameterName(0), 'x');
            equal(f.calculate(4), 12);
            equal(x.getArgumentValue(), 99);
            a.setArgumentValue(5);
            equal(fAgain.calculate(4), 20);
            const variadic = imported(facade.importFunction('g(\\ldots)=n_{\\mathrm{args}}+\\operatorname{par}(1)'));
            equal(variadic.calculate(4, 5, 6), 7);
            const open = imported(facade.importExpression('\\mathit{beta}+\\operatorname{custom}(2)+[\\mathrm{qvc}]'));
            equal(open.checkLexSyntax(), true);
            equal(open.checkSyntax(), false);
            equal(open.getMissingUserDefinedArguments().join(','), 'beta');
            equal(open.getMissingUserDefinedFunctions().join(','), 'custom');
            equal(open.getMissingUserDefinedUnits().join(','), '[qvc]');
            open.addDefinitions(keep(new mx.Argument('beta', 3)), keep(new mx.Function('custom(x)=x^2')),
                keep(new mx.Constant('[qvc]', 4)));
            equal(open.calculate(), 11);
            equal(imported(facade.importExpression('$\\frac{a+1}{2}$', [a, null])).calculate(), 3);
            equal(imported(facade.importExpression('1/2\\times10^3')).calculate(), 500);
            equal(imported(facade.importExpression('\\sum_{i=1}^{3} i')).calculate(), 6);
            equal(imported(facade.importExpression('\\begin{cases}3&1<2\\\\4&\\text{otherwise}\\end{cases}')).calculate(), 3);
            failure(facade.importFunction('a=2'), 'INVALID_SYNTAX', -1, 0, 1);
            failure(facade.importArgument('f(x)=x^2'), 'INVALID_SYNTAX', -1, 0, 4);
            failure(facade.importConstant('f(x)=x^2'), 'INVALID_SYNTAX', -1, 0, 4);
            failure(facade.importDefinition('a=x=2'), 'INVALID_SYNTAX', -1, 3, 4);
            const deletedArgument = keep(new mx.Argument('a', 1));
            deletedArgument.delete();
            for (const method of ['importExpression', 'importDefinition', 'importArgument', 'importFunction', 'importConstant']) {
                for (const args of [[], [null], [undefined], [2], [new String('a=2')], ['a=2', null], ['a=2', [undefined]],
                    ['a=2', deletedArgument], ['a=2', {}], ['a=2', a, [x]], ['a=2', Object.create(mx.Argument.prototype)]])
                    failure(facade[method](...args), 'INVALID_ARGUMENT');
            }
            equal(imported(facade.importExpression('1+2')).calculate(), 3);
            release();

        }
        if (testId === undefined || ['testApi0544', 'testApi0545'].includes(testId)) {
            // ApiTest 0544/0545 through the public facade and the existing instance method.
            equal('LaTeXUtils' in mx, false);
            equal('Result' in mx, false);
            equal('Diagnostic' in mx, false);
            throws(() => new facade.Result(), /no public constructor/);
            throws(() => new facade.Diagnostic(), /no public constructor/);
            for (const source of ['', '2^-a*3', 'max(2^3!,2^-x)', 'root(3,x)']) {
                const expression = keep(new mx.Expression(source));
                const expected = expression.getExpressionAsLaTeX();
                equal(facade.exportExpression(expression), expected);
                const result = keep(facade.exportExpressionWithDiagnostics(expression));
                equal(result.isSuccess(), true);
                equal(result.getValue(), expected);
                equal(result.getError(), null);
            }
            const deleted = keep(new mx.Expression('1'));
            deleted.delete();
            equal(throws(() => facade.exportExpression(null), /Expression must not be null/).name, 'std::invalid_argument');
            for (const value of [null, undefined, 1, {}, Object.create(mx.Expression.prototype), deleted])
                failure(facade.exportExpressionWithDiagnostics(value), 'INVALID_ARGUMENT', -1);
            failure(facade.exportExpressionWithDiagnostics(), 'INVALID_ARGUMENT', -1);

            const noSource = keep(new mx.Expression('1'));
            failure(facade.exportExpressionWithDiagnostics(noSource, noSource), 'INVALID_ARGUMENT', -1);
            noSource.setExpressionString(null);
            failure(facade.exportExpressionWithDiagnostics(noSource), 'INVALID_MXPARSER_SOURCE', -1);
            equal(throws(() => noSource.getExpressionAsLaTeX(), /non-null stored expression text/).name, 'std::invalid_argument');
            equal(throws(() => facade.exportExpression(noSource), /expression text is null/).name, 'std::logic_error');
            noSource.setExpressionString('1');
            equal(keep(facade.exportExpressionWithDiagnostics(noSource)).getValue(), '1');

            const malformed = keep(new mx.Expression('a*'));
            equal(throws(() => facade.exportExpression(malformed), /missing operand or adjacent expressions \(token 1\)/).name,
                'std::logic_error');
            const failed = facade.exportExpressionWithDiagnostics(malformed);
            const error = failure(failed, 'INVALID_MXPARSER_SOURCE', 1), copy = keep(failed.cloneHandle());
            const errorCopy = keep(error.cloneHandle());
            equal(copy === failed, false); equal(copy.isAliasOf(failed), true);
            equal(errorCopy === error, false); equal(errorCopy.isAliasOf(error), true);
            failed.delete(); copy.delete();
            equal(error.getCode(), 'INVALID_MXPARSER_SOURCE');
            error.delete();
            equal(errorCopy.getTokenIndex(), 1);
            failure(facade.exportExpressionWithDiagnostics(keep(new mx.Expression('f(1+,,2)'))), 'INVALID_MXPARSER_SOURCE', 5);
            failure(facade.exportExpressionWithDiagnostics(keep(new mx.Expression('('.repeat(10000) + 'x' + ')'.repeat(10000)))),
                'RESOURCE_LIMIT', 256);

            const saved = keep(mx.StringModel.getStringResources()), custom = keep(mx.StringResources.languagePolish());
            try {
                const message = custom.LATEX_INVALID_MXPARSER_SOURCE;
                equal(typeof custom.LATEX_INVALID_ARGUMENT, 'string');
                equal(typeof custom.LATEX_RESOURCE_LIMIT, 'string');
                equal(typeof custom.LATEX_UNSUPPORTED_NOTATION, 'string');
                equal(typeof custom.LATEX_AMBIGUOUS_NOTATION, 'string');
                mx.StringModel.setStringResources(custom);
                const importMessage = custom.LATEX_INVALID_SYNTAX;
                const importDiagnostic = failure(facade.importExpression('a+'), 'INVALID_SYNTAX', -1, 2, 2);
                equal(importDiagnostic.getMessage(), importMessage);
                custom.LATEX_INVALID_SYNTAX = null;
                equal(failure(facade.importExpression('a+'), 'INVALID_SYNTAX', -1, 2, 2).getMessage(), '');
                equal(importDiagnostic.getMessage(), importMessage);
                const diagnostic = failure(facade.exportExpressionWithDiagnostics(malformed), 'INVALID_MXPARSER_SOURCE', 1);
                equal(diagnostic.getMessage(), message);
                custom.LATEX_INVALID_MXPARSER_SOURCE = null;
                equal(failure(facade.exportExpressionWithDiagnostics(malformed), 'INVALID_MXPARSER_SOURCE', 1).getMessage(), '');
                custom.LATEX_INVALID_MXPARSER_SOURCE = 'Błąd eksportu.';
                equal(failure(facade.exportExpressionWithDiagnostics(malformed), 'INVALID_MXPARSER_SOURCE', 1).getMessage(), 'Błąd eksportu.');
                equal(diagnostic.getMessage(), message);
            } finally { mx.StringModel.setStringResources(saved); }

        }
        if (testId === undefined || ['testApi0401'].includes(testId)) {
            for (const length of [128, 129, 4096]) {
                const digits = '1'.repeat(length), name = 'x'.repeat(length);
                equal(facade.exportExpression(keep(new mx.Expression(digits))), digits);
                const expression = keep(new mx.Expression(name));
                expression.disableImpliedMultiplicationMode();
                equal(facade.exportExpression(expression), '\\mathit{' + name + '}');
                const numerator = digits.slice(2);
                equal(facade.exportExpression(keep(new mx.Expression(numerator + '_2'))), '\\frac{' + numerator + '}{2}');
            }
            const digits = '1'.repeat(4096), zero = '0'.repeat(4096);
            equal(facade.exportExpression(keep(new mx.Expression('sin(x)^' + digits))), '\\sin^{' + digits + '}x');
            equal(facade.exportExpression(keep(new mx.Expression('sin(x)^' + zero))), '(\\sin x)^{' + zero + '}');
            for (const [prefix, digit, base, suffix, suffixLaTeX] of [['b2.', '1', 2, '2', '2'], ['h.', 'F', 16, 'Z', 'Z']]) {
                const number = digit.repeat(600), rendered = '(\\mathrm{' + number + '})_{' + base + '}';
                equal(facade.exportExpression(keep(new mx.Expression(prefix + number))), rendered);
                equal(facade.exportExpression(keep(new mx.Expression(prefix + number + suffix))), rendered + '\\cdot ' + suffixLaTeX);
            }
            const oversizedNumber = keep(new mx.Expression('1'.repeat(100001)));
            const oversizedName = keep(new mx.Expression('x'.repeat(100001)));
            oversizedName.disableImpliedMultiplicationMode();
            failure(facade.exportExpressionWithDiagnostics(oversizedNumber), 'RESOURCE_LIMIT', 0);
            failure(facade.exportExpressionWithDiagnostics(oversizedName), 'RESOURCE_LIMIT', 0);

        }
        if (testId === undefined || ['testApi0398'].includes(testId)) {
            class Extension extends mx.FunctionExtension {
                metadata = 0;
                calculations = 0;
                assignments = 0;
                failMetadata = false;
                getParametersNumber() { return 1; }
                getParameterName() {
                    this.metadata++;
                    if (this.failMetadata) throw new Error('test metadata failure');
                    return 'x';
                }
                setParameterValue() { this.assignments++; }
                calculate() { this.calculations++; return 2; }
                clone() { return new Extension(); }
            }
            const extension = new Extension(), callback = keep(new mx.Function('custom', extension));
            const withExtension = keep(new mx.Expression('custom(x)', callback));
            let before = extension.metadata;
            withExtension.getCopyOfInitialTokens().forEach(keep);
            const snapshotCalls = extension.metadata - before;
            equal(snapshotCalls > 0, true);
            before = extension.metadata;
            equal(keep(facade.exportExpressionWithDiagnostics(withExtension)).getValue(), '\\operatorname{custom}(x)');
            equal(extension.metadata - before, snapshotCalls);
            equal(extension.calculations, 0); equal(extension.assignments, 0);
            extension.failMetadata = true;
            failure(facade.exportExpressionWithDiagnostics(withExtension), 'INVALID_MXPARSER_SOURCE', -1);
            throws(() => facade.exportExpression(withExtension), /test metadata failure/);
        }
        return {status: 'PASS', checks, exports, imports, aliases, keys: keys.size, selectedChecks: checks - surfaceChecks};
    } finally { release(); mx.mXparser.setDefaultOptions(); }
}
