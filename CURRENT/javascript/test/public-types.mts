/*
 * @(#)public-types.mts        6.2.0    2026-11-04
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

import {initMxParser, type JavaCCToken, type Token, type Expression} from '@mathparser.org/mxparser';

const mx = await initMxParser();
mx.mXparser.setMaxAllowedEvaluationDepth(32);
const evaluationDepth: number = mx.mXparser.getMaxAllowedEvaluationDepth();
mx.mXparser.setDefaultMaxAllowedEvaluationDepth();
// @ts-expect-error the native evaluation depth option takes an integer value
mx.mXparser.setMaxAllowedEvaluationDepth('32');
mx.mXparser.setMaxAllowedFunctionValuesSamples(2);
const functionValuesSamplesLimit: number = mx.mXparser.getMaxAllowedFunctionValuesSamples();
mx.mXparser.setDefaultMaxAllowedFunctionValuesSamples();
mx.mXparser.setMaxAllowedAutomaticBaseValues(3);
const automaticBaseValuesLimit: number = mx.mXparser.getMaxAllowedAutomaticBaseValues();
mx.mXparser.setDefaultMaxAllowedAutomaticBaseValues();
mx.mXparser.setMaxAllowedErrorMessageLength(64);
const errorMessageLengthLimit: number = mx.mXparser.getMaxAllowedErrorMessageLength();
mx.mXparser.setDefaultMaxAllowedErrorMessageLength();
void [functionValuesSamplesLimit, automaticBaseValuesLimit, errorMessageLengthLimit];
// @ts-expect-error the native diagnostic limit takes an integer value
mx.mXparser.setMaxAllowedErrorMessageLength('64');
mx.mXparser.setMaxAllowedEvaluationWork(32);
const evaluationWork: number = mx.mXparser.getMaxAllowedEvaluationWork();
mx.mXparser.setDefaultMaxAllowedEvaluationWork();
const japaneseResources = mx.StringResources.languageJapanese();
if (japaneseResources === null) throw new Error('Expected the Japanese string resources');
const japaneseName: string | null = japaneseResources.USER_LANGUAGE;
japaneseResources.delete();
void japaneseName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesJapanese;

const russianResources = mx.StringResources.languageRussian();
if (russianResources === null) throw new Error('Expected the Russian string resources');
const russianName: string | null = russianResources.USER_LANGUAGE;
russianResources.delete();
void russianName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesRussian;

const turkishResources = mx.StringResources.languageTurkish();
if (turkishResources === null) throw new Error('Expected the Turkish string resources');
const turkishName: string | null = turkishResources.USER_LANGUAGE;
turkishResources.delete();
void turkishName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesTurkish;

const koreanResources = mx.StringResources.languageKorean();
if (koreanResources === null) throw new Error('Expected the Korean string resources');
const koreanName: string | null = koreanResources.USER_LANGUAGE;
koreanResources.delete();
void koreanName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesKorean;

const czechResources = mx.StringResources.languageCzech();
if (czechResources === null) throw new Error('Expected the Czech string resources');
const czechName: string | null = czechResources.USER_LANGUAGE;
czechResources.delete();
void czechName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesCzech;

const ukrainianResources = mx.StringResources.languageUkrainian();
if (ukrainianResources === null) throw new Error('Expected the Ukrainian string resources');
const ukrainianName: string | null = ukrainianResources.USER_LANGUAGE;
ukrainianResources.delete();
void ukrainianName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesUkrainian;

const arabicResources = mx.StringResources.languageArabic();
if (arabicResources === null) throw new Error('Expected the Arabic string resources');
const arabicName: string | null = arabicResources.USER_LANGUAGE;
arabicResources.delete();
void arabicName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesArabic;

const dutchResources = mx.StringResources.languageDutch();
if (dutchResources === null) throw new Error('Expected the Dutch string resources');
const dutchName: string | null = dutchResources.USER_LANGUAGE;
dutchResources.delete();
void dutchName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesDutch;

const indonesianResources = mx.StringResources.languageIndonesian();
if (indonesianResources === null) throw new Error('Expected the Indonesian string resources');
const indonesianName: string | null = indonesianResources.USER_LANGUAGE;
indonesianResources.delete();
void indonesianName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesIndonesian;

const vietnameseResources = mx.StringResources.languageVietnamese();
if (vietnameseResources === null) throw new Error('Expected the Vietnamese string resources');
const vietnameseName: string | null = vietnameseResources.USER_LANGUAGE;
vietnameseResources.delete();
void vietnameseName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesVietnamese;

const chineseTraditionalResources = mx.StringResources.languageChineseTraditional();
if (chineseTraditionalResources === null) throw new Error('Expected the Traditional Chinese string resources');
const chineseTraditionalName: string | null = chineseTraditionalResources.USER_LANGUAGE;
chineseTraditionalResources.delete();
void chineseTraditionalName;
// @ts-expect-error locale implementation types are internal in the managed ports
mx.StringResourcesChineseTraditional;
const evaluationWorkResources = mx.StringModel.getStringResources();
if (evaluationWorkResources === null) throw new Error('Expected the active string resources');
const evaluationWorkMessage: string | null = evaluationWorkResources.EVALUATION_WORK_LIMIT_EXCEEDED;
evaluationWorkResources.delete();
void [evaluationWork, evaluationWorkMessage];
// @ts-expect-error the native evaluation work option takes an integer value
mx.mXparser.setMaxAllowedEvaluationWork('32');
mx.mXparser.setMaxAllowedSyntaxNestingDepth(32);
const syntaxNestingDepth: number = mx.mXparser.getMaxAllowedSyntaxNestingDepth();
mx.mXparser.setDefaultMaxAllowedSyntaxNestingDepth();
mx.mXparser.setMaxAllowedSyntaxDependencyDepth(16);
const syntaxDependencyDepth: number = mx.mXparser.getMaxAllowedSyntaxDependencyDepth();
mx.mXparser.setDefaultMaxAllowedSyntaxDependencyDepth();
mx.mXparser.setMaxAllowedDefinitionRecursionDepth(16);
const definitionRecursionDepth: number = mx.mXparser.getMaxAllowedDefinitionRecursionDepth();
mx.mXparser.setDefaultMaxAllowedDefinitionRecursionDepth();
void definitionRecursionDepth;
// @ts-expect-error the native definition recursion option takes an integer value
mx.mXparser.setMaxAllowedDefinitionRecursionDepth('16');
mx.mXparser.setShortSyntaxBufferSize(512);
const shortSyntaxBufferSize: number = mx.mXparser.getShortSyntaxBufferSize();
mx.mXparser.setDefaultShortSyntaxBufferSize();
void [evaluationDepth, syntaxNestingDepth, syntaxDependencyDepth, shortSyntaxBufferSize];
// @ts-expect-error the native buffer option takes an integer value
mx.mXparser.setShortSyntaxBufferSize('512');
type DerivativeOrderOption = 'DEFAULT_MAX_DERIVATIVE_ORDER' | 'setMaxAllowedDerivativeOrder'
    | 'setDefaultMaxAllowedDerivativeOrder' | 'getMaxAllowedDerivativeOrder';
const derivativeOrderOptionsArePublic: Extract<keyof typeof mx.mXparser, DerivativeOrderOption> extends never ? false : true = false;
void derivativeOrderOptionsArePublic;
const x = new mx.Argument('x', 2), e: Expression = new mx.Expression('x+1', x);
e.calculate();
const f = new mx.Function('f(x)=x+1');
f.calculate(3);
f.calculate([3, 4]);
f.calculate(x);
f.calculate([x]);
const token: Token = new mx.Token();
const isNumber: boolean = token.isNumber(), copy: Token | null = token.clone();
void isNumber;
copy?.delete();
const lexical: JavaCCToken = new mx.JavaCCToken(1, 'x');
const value: null = lexical.getValue();
void value;
const stream = new mx.CharStream('ab', 1, 1);
const tab: number = stream.getTabSize();
stream.Done();
stream.ReInit('xy', 1, 1);
void tab;
mx.BooleanAlgebra.and(1, 0);
mx.BooleanAlgebra.or(1, 0);
mx.BooleanAlgebra.not(1);
const eof: number = mx.syntaxchecker.EOF;
void eof;
const manager = new mx.SyntaxCheckerTokenManager(stream), parser = new mx.SyntaxChecker(manager);
const cache: JavaCCToken | null = parser.jj_nt;
void cache;
const exception = new mx.ParseException(lexical, [[1, 2], []], ['a', 'b']);
exception.expectedTokenSequences = [[2]];
exception.tokenImage = ['c'];
// @ts-expect-error C++-only engine implementation class
mx.CloneCache;
// @ts-expect-error C++ processor implementation class
mx.VariadicProcessor;
// @ts-expect-error C++ error-handler implementation class
mx.ErrorHandler;
// @ts-expect-error C++ saved-call implementation class
mx.JJCalls;
// @ts-expect-error nonpublic managed locale implementation class
mx.StringResourcesGerman;
// @ts-expect-error unused C++ math runtime wrapper
mx.BigDecimal;
// @ts-expect-error nonpublic managed clone constructor
new mx.Argument(x, false, null);
// @ts-expect-error nonpublic managed clone constructor
new mx.Function(f, false, null);
// @ts-expect-error nonpublic managed copy constructor
new mx.Constant(new mx.Constant('c', 1));
// @ts-expect-error nonpublic managed parser-only constructor
new mx.Expression('x', true);
// @ts-expect-error extra C++ calculation input type
f.calculate(new mx.Constant('c', 1));
// @ts-expect-error extra C++ mixed calculation input types
f.calculate(1, x);
// @ts-expect-error instance token operation naturalized from native explicit-self helper
mx.Token.isNumber(token);
// @ts-expect-error instance token attribute accessor
mx.JavaCCToken.getValue();
// @ts-expect-error managed cleanup name in restricted profile
stream.DeleteBuffers();
// @ts-expect-error native unused dummy parameter is absent
stream.getTabSize(1);
// @ts-expect-error C++ implementation helper is not public in managed source
e.showKeyWords();
// @ts-expect-error C++ implementation constant
mx.Expression.NOT_FOUND;
// @ts-expect-error private native lexer array
manager.jjrounds;
// @ts-expect-error private managed parser input field
parser.jj_input_stream;
// @ts-expect-error raw cache pointer assignment is not a safe native ownership operation
parser.jj_nt = null;
// @ts-expect-error private C++ serializable helper selector
mx.SerializationUtils.deserializeFromBytes(new Uint8Array(), 'List<CompiledElementPtr>');
// @ts-expect-error private C++ collection element kind
mx.new_List('CompiledElementPtr');
parser.delete();
manager.delete();
stream.delete();
lexical.delete();
token.delete();
exception.delete();
f.delete();
e.delete();
x.delete();

// Public managed numeric varargs are runtime-tested by varargs.mjs.
mx.mXparser.convOthBase2Decimal(2, 1, 0, 1);
mx.NumberTheory.convOthBase2Decimal(2, 1, 0, 1);
mx.MathFunctions.continuedFraction(1, 2, 3);
mx.MathFunctions.continuedPolynomial(1, 2, 3);
// @ts-expect-error digit strings are not numeric varargs
mx.mXparser.convOthBase2Decimal(2, 1, '0');
// @ts-expect-error sequences contain numbers
mx.MathFunctions.continuedFraction(1, {});

mx.mXparser.convOthBase2Decimal(2, mx.nullList('int'));
mx.mXparser.convOthBase2Decimal(2, mx.nullList('double'));
mx.NumberTheory.convOthBase2Decimal(2, new Float64Array([1, 0, 1]));
// @ts-expect-error a string list cannot hold numeric digits
mx.mXparser.convOthBase2Decimal(2, mx.nullList('StringPtr'));
