/*
 * @(#)Function1Arg.java        6.1.0    2024-10-06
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
package org.mariuszgromada.math.mxparser.parsertokens;

import org.mariuszgromada.math.mxparser.mXparser;
/**
 * Unary functions (1 argument) - mXparser tokens definition.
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
 * @version        5.2.0
 */
public final class Function1Arg {
	/*
	 * UnaryFunction - token type id.
	 */
	/** The identifier of this token family. */
	public static final int TYPE_ID 					= 4;
	/** The localized name of this token family. */
	public static String TYPE_DESC = ParserSymbol.NA;
	/*
	 * UnaryFunction - tokens id.
	 */
	/** The token identifier for the "sin" keyword. */
	public static final int SIN_ID 						= 1;
	/** The token identifier for the "cos" keyword. */
	public static final int COS_ID 						= 2;
	/** The token identifier for the "tan" keyword. */
	public static final int TAN_ID						= 3;
	/** The token identifier for the "ctan" keyword. */
	public static final int CTAN_ID 					= 4;
	/** The token identifier for the "sec" keyword. */
	public static final int SEC_ID 						= 5;
	/** The token identifier for the "cosec" keyword. */
	public static final int COSEC_ID 					= 6;
	/** The token identifier for the "asin" keyword. */
	public static final int ASIN_ID 					= 7;
	/** The token identifier for the "acos" keyword. */
	public static final int ACOS_ID 					= 8;
	/** The token identifier for the "atan" keyword. */
	public static final int ATAN_ID 					= 9;
	/** The token identifier for the "actan" keyword. */
	public static final int ACTAN_ID 					= 10;
	/** The token identifier for the "ln" keyword. */
	public static final int LN_ID 						= 11;
	/** The token identifier for the "log2" keyword. */
	public static final int LOG2_ID 					= 12;
	/** The token identifier for the "log10" keyword. */
	public static final int LOG10_ID 					= 13;
	/** The token identifier for the "rad" keyword. */
	public static final int RAD_ID 						= 14;
	/** The token identifier for the "exp" keyword. */
	public static final int EXP_ID 						= 15;
	/** The token identifier for the "sqrt" keyword. */
	public static final int SQRT_ID 					= 16;
	/** The token identifier for the "sinh" keyword. */
	public static final int SINH_ID 					= 17;
	/** The token identifier for the "cosh" keyword. */
	public static final int COSH_ID 					= 18;
	/** The token identifier for the "tanh" keyword. */
	public static final int TANH_ID 					= 19;
	/** The token identifier for the "coth" keyword. */
	public static final int COTH_ID 					= 20;
	/** The token identifier for the "sech" keyword. */
	public static final int SECH_ID 					= 21;
	/** The token identifier for the "csch" keyword. */
	public static final int CSCH_ID 					= 22;
	/** The token identifier for the "deg" keyword. */
	public static final int DEG_ID 						= 23;
	/** The token identifier for the "abs" keyword. */
	public static final int ABS_ID 						= 24;
	/** The token identifier for the "sgn" keyword. */
	public static final int SGN_ID						= 25;
	/** The token identifier for the "floor" keyword. */
	public static final int FLOOR_ID					= 26;
	/** The token identifier for the "ceil" keyword. */
	public static final int CEIL_ID						= 27;
	/** The token identifier for the "not" keyword. */
	public static final int NOT_ID						= 29;
	/** The token identifier for the "arsinh" keyword. */
	public static final int ARSINH_ID					= 30;
	/** The token identifier for the "arcosh" keyword. */
	public static final int ARCOSH_ID					= 31;
	/** The token identifier for the artanh keyword. */
	public static final int ARTANH_ID					= 32;
	/** The token identifier for the "arcoth" keyword. */
	public static final int ARCOTH_ID					= 33;
	/** The token identifier for the "arsech" keyword. */
	public static final int ARSECH_ID					= 34;
	/** The token identifier for the "arcsch" keyword. */
	public static final int ARCSCH_ID					= 35;
	/** The token identifier for the "sinc" keyword. */
	public static final int SA_ID						= 36;
	/** The token identifier for the "Sinc" keyword. */
	public static final int SINC_ID						= 37;
	/** The token identifier for the "Bell" keyword. */
	public static final int BELL_NUMBER_ID				= 38;
	/** The token identifier for the "Luc" keyword. */
	public static final int LUCAS_NUMBER_ID				= 39;
	/** The token identifier for the "Fib" keyword. */
	public static final int FIBONACCI_NUMBER_ID			= 40;
	/** The token identifier for the "harm" keyword. */
	public static final int HARMONIC_NUMBER_ID			= 41;
	/** The token identifier for the "ispr" keyword. */
	public static final int IS_PRIME_ID					= 42;
	/** The token identifier for the "Pi" keyword. */
	public static final int PRIME_COUNT_ID				= 43;
	/** The token identifier for the "Ei" keyword. */
	public static final int EXP_INT_ID					= 44;
	/** The token identifier for the "li" keyword. */
	public static final int LOG_INT_ID					= 45;
	/** The token identifier for the "Li" keyword. */
	public static final int OFF_LOG_INT_ID				= 46;
	/** The token identifier for the "erf" keyword. */
	public static final int GAUSS_ERF_ID				= 47;
	/** The token identifier for the "erfc" keyword. */
	public static final int GAUSS_ERFC_ID				= 48;
	/** The token identifier for the "erfInv" keyword. */
	public static final int GAUSS_ERF_INV_ID			= 49;
	/** The token identifier for the "erfcInv" keyword. */
	public static final int GAUSS_ERFC_INV_ID			= 50;
	/** The token identifier for the "ulp" keyword. */
	public static final int ULP_ID						= 51;
	/** The token identifier for the "isNaN" keyword. */
	public static final int ISNAN_ID					= 52;
	/** The token identifier for the "ndig10" keyword. */
	public static final int NDIG10_ID					= 53;
	/** The token identifier for the "nfact" keyword. */
	public static final int NFACT_ID					= 54;
	/** The token identifier for the "arcsec" keyword. */
	public static final int ARCSEC_ID					= 55;
	/** The token identifier for the "arccsc" keyword. */
	public static final int ARCCSC_ID					= 56;
	/** The token identifier for the "Gamma" keyword. */
	public static final int GAMMA_ID					= 57;
	/** The token identifier for the "LambW0" keyword. */
	public static final int LAMBERT_W0_ID				= 58;
	/** The token identifier for the "LambW1" keyword. */
	public static final int LAMBERT_W1_ID				= 59;
	/** The token identifier for the "sgnGamma" keyword. */
	public static final int SGN_GAMMA_ID				= 60;
	/** The token identifier for the "logGamma" keyword. */
	public static final int LOG_GAMMA_ID				= 61;
	/** The token identifier for the "diGamma" keyword. */
	public static final int DI_GAMMA_ID					= 62;
	/** The token identifier for the "par" keyword. */
	public static final int PARAM_ID					= 63;
	/** The token identifier for the "rStud" keyword. */
	public static final int RND_STUDENT_T_ID			= 64;
	/** The token identifier for the "rChi2" keyword. */
	public static final int RND_CHI2_ID					= 65;
	/** The identifier for the "Catalan" keyword. */
	public static final int CATALAN_NUMBER_ID			= 66;
	/*
	 * UnaryFunction - tokens key words.
	 */
	/** The parser spelling for the "sin" keyword. */
	public static final String SIN_STR 					= "sin";
	/** The parser spelling for the "cos" keyword. */
	public static final String COS_STR 					= "cos";
	/** The parser spelling for the "tan" keyword. */
	public static final String TAN_STR					= "tan";
	/** The parser spelling for the "tg" keyword. */
	public static final String TG_STR					= "tg";
	/** The parser spelling for the "ctan" keyword. */
	public static final String CTAN_STR 				= "ctan";
	/** The parser spelling for the "ctg" keyword. */
	public static final String CTG_STR 					= "ctg";
	/** The parser spelling for the "cot" keyword. */
	public static final String COT_STR 					= "cot";
	/** The parser spelling for the "sec" keyword. */
	public static final String SEC_STR 					= "sec";
	/** The parser spelling for the "cosec" keyword. */
	public static final String COSEC_STR 				= "cosec";
	/** The parser spelling for the "csc" keyword. */
	public static final String CSC_STR 					= "csc";
	/** The parser spelling for the "asin" keyword. */
	public static final String ASIN_STR 				= "asin";
	/** The parser spelling for the "arsin" keyword. */
	public static final String ARSIN_STR 				= "arsin";
	/** The parser spelling for the "arcsin" keyword. */
	public static final String ARCSIN_STR 				= "arcsin";
	/** The parser spelling for the "acos" keyword. */
	public static final String ACOS_STR 				= "acos";
	/** The parser spelling for the "arcos" keyword. */
	public static final String ARCOS_STR 				= "arcos";
	/** The parser spelling for the "arccos" keyword. */
	public static final String ARCCOS_STR 				= "arccos";
	/** The parser spelling for the "atan" keyword. */
	public static final String ATAN_STR 				= "atan";
	/** The parser spelling for the "arctan" keyword. */
	public static final String ARCTAN_STR 				= "arctan";
	/** The parser spelling for the "atg" keyword. */
	public static final String ATG_STR 					= "atg";
	/** The parser spelling for the "arctg" keyword. */
	public static final String ARCTG_STR 				= "arctg";
	/** The parser spelling for the "actan" keyword. */
	public static final String ACTAN_STR 				= "actan";
	/** The parser spelling for the "arcctan" keyword. */
	public static final String ARCCTAN_STR 				= "arcctan";
	/** The parser spelling for the "actg" keyword. */
	public static final String ACTG_STR 				= "actg";
	/** The parser spelling for the "arcctg" keyword. */
	public static final String ARCCTG_STR 				= "arcctg";
	/** The parser spelling for the "acot" keyword. */
	public static final String ACOT_STR 				= "acot";
	/** The parser spelling for the "arccot" keyword. */
	public static final String ARCCOT_STR 				= "arccot";
	/** The parser spelling for the "ln" keyword. */
	public static final String LN_STR 					= "ln";
	/** The parser spelling for the "log2" keyword. */
	public static final String LOG2_STR 				= "log2";
	/** The parser spelling for the "log10" keyword. */
	public static final String LOG10_STR 				= "log10";
	/** The parser spelling for the "lg" keyword. */
	public static final String LOG10_STR_LG				= "lg";
	/** The parser spelling for the "rad" keyword. */
	public static final String RAD_STR 					= "rad";
	/** The parser spelling for the "exp" keyword. */
	public static final String EXP_STR 					= "exp";
	/** The parser spelling for the "sqrt" keyword. */
	public static final String SQRT_STR 				= "sqrt";
	/** The parser spelling for the "sinh" keyword. */
	public static final String SINH_STR 				= "sinh";
	/** The parser spelling for the "cosh" keyword. */
	public static final String COSH_STR 				= "cosh";
	/** The parser spelling for the "tanh" keyword. */
	public static final String TANH_STR 				= "tanh";
	/** The parser spelling for the "tgh" keyword. */
	public static final String TGH_STR 					= "tgh";
	/** The parser spelling for the "ctanh" keyword. */
	public static final String CTANH_STR 				= "ctanh";
	/** The parser spelling for the "coth" keyword. */
	public static final String COTH_STR 				= "coth";
	/** The parser spelling for the "ctgh" keyword. */
	public static final String CTGH_STR 				= "ctgh";
	/** The parser spelling for the "sech" keyword. */
	public static final String SECH_STR 				= "sech";
	/** The parser spelling for the "csch" keyword. */
	public static final String CSCH_STR 				= "csch";
	/** The parser spelling for the "cosech" keyword. */
	public static final String COSECH_STR 				= "cosech";
	/** The parser spelling for the "deg" keyword. */
	public static final String DEG_STR 					= "deg";
	/** The parser spelling for the "abs" keyword. */
	public static final String ABS_STR 					= "abs";
	/** The parser spelling for the "sgn" keyword. */
	public static final String SGN_STR					= "sgn";
	/** The parser spelling for the "floor" keyword. */
	public static final String FLOOR_STR				= "floor";
	/** The parser spelling for the "ceil" keyword. */
	public static final String CEIL_STR					= "ceil";
	/** The parser spelling for the "not" keyword. */
	public static final String NOT_STR					= "not";
	/** The parser spelling for the "asinh" keyword. */
	public static final String ASINH_STR 				= "asinh";
	/** The parser spelling for the "arsinh" keyword. */
	public static final String ARSINH_STR 				= "arsinh";
	/** The parser spelling for the "arcsinh" keyword. */
	public static final String ARCSINH_STR 				= "arcsinh";
	/** The parser spelling for the "acosh" keyword. */
	public static final String ACOSH_STR 				= "acosh";
	/** The parser spelling for the "arcosh" keyword. */
	public static final String ARCOSH_STR 				= "arcosh";
	/** The parser spelling for the "arccosh" keyword. */
	public static final String ARCCOSH_STR 				= "arccosh";
	/** The parser spelling for the "atanh" keyword. */
	public static final String ATANH_STR 				= "atanh";
	/** The parser spelling for the "arctanh" keyword. */
	public static final String ARCTANH_STR 				= "arctanh";
	/** The parser spelling for the "atgh" keyword. */
	public static final String ATGH_STR 				= "atgh";
	/** The parser spelling for the "arctgh" keyword. */
	public static final String ARCTGH_STR 				= "arctgh";
	/** The parser spelling for the "actanh" keyword. */
	public static final String ACTANH_STR 				= "actanh";
	/** The parser spelling for the "arcctanh" keyword. */
	public static final String ARCCTANH_STR 			= "arcctanh";
	/** The parser spelling for the "acoth" keyword. */
	public static final String ACOTH_STR 				= "acoth";
	/** The parser spelling for the "arcoth" keyword. */
	public static final String ARCOTH_STR 				= "arcoth";
	/** The parser spelling for the "arccoth" keyword. */
	public static final String ARCCOTH_STR 				= "arccoth";
	/** The parser spelling for the "actgh" keyword. */
	public static final String ACTGH_STR 				= "actgh";
	/** The parser spelling for the "arcctgh" keyword. */
	public static final String ARCCTGH_STR 				= "arcctgh";
	/** The parser spelling for the "asech" keyword. */
	public static final String ASECH_STR 				= "asech";
	/** The parser spelling for the "arsech" keyword. */
	public static final String ARSECH_STR 				= "arsech";
	/** The parser spelling for the "arcsech" keyword. */
	public static final String ARCSECH_STR 				= "arcsech";
	/** The parser spelling for the "acsch" keyword. */
	public static final String ACSCH_STR 				= "acsch";
	/** The parser spelling for the "arcsch" keyword. */
	public static final String ARCSCH_STR 				= "arcsch";
	/** The parser spelling for the "arccsch" keyword. */
	public static final String ARCCSCH_STR 				= "arccsch";
	/** The parser spelling for the "acosech" keyword. */
	public static final String ACOSECH_STR 				= "acosech";
	/** The parser spelling for the "arcosech" keyword. */
	public static final String ARCOSECH_STR 			= "arcosech";
	/** The parser spelling for the "arccosech" keyword. */
	public static final String ARCCOSECH_STR 			= "arccosech";
	/** The parser spelling for the "sinc" keyword. */
	public static final String SA_STR					= "sinc";
	/** The parser spelling for the "Sa" keyword. */
	public static final String SA1_STR					= "Sa";
	/** The parser spelling for the "Sinc" keyword. */
	public static final String SINC_STR					= "Sinc";
	/** The parser spelling for the "Bell" keyword. */
	public static final String BELL_NUMBER_STR			= "Bell";
	/** The parser spelling for the "Luc" keyword. */
	public static final String LUCAS_NUMBER_STR			= "Luc";
	/** The parser spelling for the "Fib" keyword. */
	public static final String FIBONACCI_NUMBER_STR		= "Fib";
	/** The parser spelling for the "harm" keyword. */
	public static final String HARMONIC_NUMBER_STR		= "harm";
	/** The parser spelling for the "ispr" keyword. */
	public static final String IS_PRIME_STR				= "ispr";
	/** The parser spelling for the "Pi" keyword. */
	public static final String PRIME_COUNT_STR			= "Pi";
	/** The parser spelling for the "Ei" keyword. */
	public static final String EXP_INT_STR				= "Ei";
	/** The parser spelling for the "li" keyword. */
	public static final String LOG_INT_STR				= "li";
	/** The parser spelling for the "Li" keyword. */
	public static final String OFF_LOG_INT_STR			= "Li";
	/** The parser spelling for the "erf" keyword. */
	public static final String GAUSS_ERF_STR			= "erf";
	/** The parser spelling for the "erfc" keyword. */
	public static final String GAUSS_ERFC_STR			= "erfc";
	/** The parser spelling for the "erfInv" keyword. */
	public static final String GAUSS_ERF_INV_STR		= "erfInv";
	/** The parser spelling for the "erfcInv" keyword. */
	public static final String GAUSS_ERFC_INV_STR		= "erfcInv";
	/** The parser spelling for the "ulp" keyword. */
	public static final String ULP_STR					= "ulp";
	/** The parser spelling for the "isNaN" keyword. */
	public static final String ISNAN_STR				= "isNaN";
	/** The parser spelling for the "ndig10" keyword. */
	public static final String NDIG10_STR				= "ndig10";
	/** The parser spelling for the "nfact" keyword. */
	public static final String NFACT_STR				= "nfact";
	/** The parser spelling for the "arcsec" keyword. */
	public static final String ARCSEC_STR				= "arcsec";
	/** The parser spelling for the "arccsc" keyword. */
	public static final String ARCCSC_STR				= "arccsc";
	/** The parser spelling for the "Gamma" keyword. */
	public static final String GAMMA_STR				= "Gamma";
	/** The parser spelling for the "LambW0" keyword. */
	public static final String LAMBERT_W0_STR			= "LambW0";
	/** The parser spelling for the "LambW1" keyword. */
	public static final String LAMBERT_W1_STR			= "LambW1";
	/** The parser spelling for the "sgnGamma" keyword. */
	public static final String SGN_GAMMA_STR			= "sgnGamma";
	/** The parser spelling for the "logGamma" keyword. */
	public static final String LOG_GAMMA_STR			= "logGamma";
	/** The parser spelling for the "diGamma" keyword. */
	public static final String DI_GAMMA_STR				= "diGamma";
	/** The parser spelling for the "par" keyword. */
	public static final String PARAM_STR				= "par";
	/** The parser spelling for the "rStud" keyword. */
	public static final String RND_STUDENT_T_STR		= "rStud";
	/** The parser spelling for the "rChi2" keyword. */
	public static final String RND_CHI2_STR				= "rChi2";
	/** The spelling for the "Catalan" keyword. */
	public static final String CATALAN_NUMBER_STR			= "Catalan";
	/*
	 * UnaryFunction - syntax.
	 */
	/** The usage syntax displayed in help for the "sin" keyword. */
	public static final String SIN_SYN 					= SyntaxStringBuilder.unaryFunctionX(SIN_STR);
	/** The usage syntax displayed in help for the "cos" keyword. */
	public static final String COS_SYN 					= SyntaxStringBuilder.unaryFunctionX(COS_STR);
	/** The usage syntax displayed in help for the "tan" keyword. */
	public static final String TAN_SYN					= SyntaxStringBuilder.unaryFunctionX(TAN_STR);
	/** The usage syntax displayed in help for the "tg" keyword. */
	public static final String TG_SYN					= SyntaxStringBuilder.unaryFunctionX(TG_STR);
	/** The usage syntax displayed in help for the "ctan" keyword. */
	public static final String CTAN_SYN 				= SyntaxStringBuilder.unaryFunctionX(CTAN_STR);
	/** The usage syntax displayed in help for the "ctg" keyword. */
	public static final String CTG_SYN 					= SyntaxStringBuilder.unaryFunctionX(CTG_STR);
	/** The usage syntax displayed in help for the "cot" keyword. */
	public static final String COT_SYN 					= SyntaxStringBuilder.unaryFunctionX(COT_STR);
	/** The usage syntax displayed in help for the "sec" keyword. */
	public static final String SEC_SYN 					= SyntaxStringBuilder.unaryFunctionX(SEC_STR);
	/** The usage syntax displayed in help for the "cosec" keyword. */
	public static final String COSEC_SYN 				= SyntaxStringBuilder.unaryFunctionX(COSEC_STR);
	/** The usage syntax displayed in help for the "csc" keyword. */
	public static final String CSC_SYN 					= SyntaxStringBuilder.unaryFunctionX(CSC_STR);
	/** The usage syntax displayed in help for the "asin" keyword. */
	public static final String ASIN_SYN 				= SyntaxStringBuilder.unaryFunctionX(ASIN_STR);
	/** The usage syntax displayed in help for the "arsin" keyword. */
	public static final String ARSIN_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARSIN_STR);
	/** The usage syntax displayed in help for the "arcsin" keyword. */
	public static final String ARCSIN_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCSIN_STR);
	/** The usage syntax displayed in help for the "acos" keyword. */
	public static final String ACOS_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACOS_STR);
	/** The usage syntax displayed in help for the "arcos" keyword. */
	public static final String ARCOS_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCOS_STR);
	/** The usage syntax displayed in help for the "arccos" keyword. */
	public static final String ARCCOS_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCCOS_STR);
	/** The usage syntax displayed in help for the "atan" keyword. */
	public static final String ATAN_SYN 				= SyntaxStringBuilder.unaryFunctionX(ATAN_STR);
	/** The usage syntax displayed in help for the "arctan" keyword. */
	public static final String ARCTAN_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCTAN_STR);
	/** The usage syntax displayed in help for the "atg" keyword. */
	public static final String ATG_SYN 					= SyntaxStringBuilder.unaryFunctionX(ATG_STR);
	/** The usage syntax displayed in help for the "arctg" keyword. */
	public static final String ARCTG_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCTG_STR);
	/** The usage syntax displayed in help for the "actan" keyword. */
	public static final String ACTAN_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACTAN_STR);
	/** The usage syntax displayed in help for the "arcctan" keyword. */
	public static final String ARCCTAN_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCCTAN_STR);
	/** The usage syntax displayed in help for the "actg" keyword. */
	public static final String ACTG_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACTG_STR);
	/** The usage syntax displayed in help for the "arcctg" keyword. */
	public static final String ARCCTG_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCCTG_STR);
	/** The usage syntax displayed in help for the "acot" keyword. */
	public static final String ACOT_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACOT_STR);
	/** The usage syntax displayed in help for the "arccot" keyword. */
	public static final String ARCCOT_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCCOT_STR);
	/** The usage syntax displayed in help for the "ln" keyword. */
	public static final String LN_SYN 					= SyntaxStringBuilder.unaryFunctionX(LN_STR);
	/** The usage syntax displayed in help for the "log2" keyword. */
	public static final String LOG2_SYN 				= SyntaxStringBuilder.unaryFunctionX(LOG2_STR);
	/** The usage syntax displayed in help for the "log10" keyword. */
	public static final String LOG10_SYN 				= SyntaxStringBuilder.unaryFunctionX(LOG10_STR);
	/** The usage syntax displayed in help for the "lg" keyword. */
	public static final String LOG10_SYN_LG				= SyntaxStringBuilder.unaryFunctionX(LOG10_STR_LG);
	/** The usage syntax displayed in help for the "rad" keyword. */
	public static final String RAD_SYN 					= SyntaxStringBuilder.unaryFunctionX(RAD_STR);
	/** The usage syntax displayed in help for the "exp" keyword. */
	public static final String EXP_SYN 					= SyntaxStringBuilder.unaryFunctionX(EXP_STR);
	/** The usage syntax displayed in help for the "sqrt" keyword. */
	public static final String SQRT_SYN 				= SyntaxStringBuilder.unaryFunctionX(SQRT_STR);
	/** The usage syntax displayed in help for the "sinh" keyword. */
	public static final String SINH_SYN 				= SyntaxStringBuilder.unaryFunctionX(SINH_STR);
	/** The usage syntax displayed in help for the "cosh" keyword. */
	public static final String COSH_SYN 				= SyntaxStringBuilder.unaryFunctionX(COSH_STR);
	/** The usage syntax displayed in help for the "tanh" keyword. */
	public static final String TANH_SYN 				= SyntaxStringBuilder.unaryFunctionX(TANH_STR);
	/** The usage syntax displayed in help for the "tgh" keyword. */
	public static final String TGH_SYN 					= SyntaxStringBuilder.unaryFunctionX(TGH_STR);
	/** The usage syntax displayed in help for the "ctanh" keyword. */
	public static final String CTANH_SYN 				= SyntaxStringBuilder.unaryFunctionX(CTANH_STR);
	/** The usage syntax displayed in help for the "coth" keyword. */
	public static final String COTH_SYN 				= SyntaxStringBuilder.unaryFunctionX(COTH_STR);
	/** The usage syntax displayed in help for the "ctgh" keyword. */
	public static final String CTGH_SYN 				= SyntaxStringBuilder.unaryFunctionX(CTGH_STR);
	/** The usage syntax displayed in help for the "sech" keyword. */
	public static final String SECH_SYN 				= SyntaxStringBuilder.unaryFunctionX(SECH_STR);
	/** The usage syntax displayed in help for the "csch" keyword. */
	public static final String CSCH_SYN 				= SyntaxStringBuilder.unaryFunctionX(CSCH_STR);
	/** The usage syntax displayed in help for the "cosech" keyword. */
	public static final String COSECH_SYN 				= SyntaxStringBuilder.unaryFunctionX(COSECH_STR);
	/** The usage syntax displayed in help for the "deg" keyword. */
	public static final String DEG_SYN 					= SyntaxStringBuilder.unaryFunctionX(DEG_STR);
	/** The usage syntax displayed in help for the "abs" keyword. */
	public static final String ABS_SYN 					= SyntaxStringBuilder.unaryFunctionX(ABS_STR);
	/** The usage syntax displayed in help for the "sgn" keyword. */
	public static final String SGN_SYN					= SyntaxStringBuilder.unaryFunctionX(SGN_STR);
	/** The usage syntax displayed in help for the "floor" keyword. */
	public static final String FLOOR_SYN				= SyntaxStringBuilder.unaryFunctionX(FLOOR_STR);
	/** The usage syntax displayed in help for the "ceil" keyword. */
	public static final String CEIL_SYN					= SyntaxStringBuilder.unaryFunctionX(CEIL_STR);
	/** The usage syntax displayed in help for the "not" keyword. */
	public static final String NOT_SYN					= SyntaxStringBuilder.unaryFunctionX(NOT_STR);
	/** The usage syntax displayed in help for the "asinh" keyword. */
	public static final String ASINH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ASINH_STR);
	/** The usage syntax displayed in help for the "arsinh" keyword. */
	public static final String ARSINH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARSINH_STR);
	/** The usage syntax displayed in help for the "arcsinh" keyword. */
	public static final String ARCSINH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCSINH_STR);
	/** The usage syntax displayed in help for the "acosh" keyword. */
	public static final String ACOSH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACOSH_STR);
	/** The usage syntax displayed in help for the "arcosh" keyword. */
	public static final String ARCOSH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCOSH_STR);
	/** The usage syntax displayed in help for the "arccosh" keyword. */
	public static final String ARCCOSH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCCOSH_STR);
	/** The usage syntax displayed in help for the "atanh" keyword. */
	public static final String ATANH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ATANH_STR);
	/** The usage syntax displayed in help for the "arctanh" keyword. */
	public static final String ARCTANH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCTANH_STR);
	/** The usage syntax displayed in help for the "atgh" keyword. */
	public static final String ATGH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ATGH_STR);
	/** The usage syntax displayed in help for the "arctgh" keyword. */
	public static final String ARCTGH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCTGH_STR);
	/** The usage syntax displayed in help for the "actanh" keyword. */
	public static final String ACTANH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACTANH_STR);
	/** The usage syntax displayed in help for the "arcctanh" keyword. */
	public static final String ARCCTANH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCTANH_STR);
	/** The usage syntax displayed in help for the "acoth" keyword. */
	public static final String ACOTH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACOTH_STR);
	/** The usage syntax displayed in help for the "arcoth" keyword. */
	public static final String ARCOTH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCOTH_STR);
	/** The usage syntax displayed in help for the "arccoth" keyword. */
	public static final String ARCCOTH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCCOTH_STR);
	/** The usage syntax displayed in help for the "actgh" keyword. */
	public static final String ACTGH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACTGH_STR);
	/** The usage syntax displayed in help for the "arcctgh" keyword. */
	public static final String ARCCTGH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCCTGH_STR);
	/** The usage syntax displayed in help for the "asech" keyword. */
	public static final String ASECH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ASECH_STR);
	/** The usage syntax displayed in help for the "arsech" keyword. */
	public static final String ARSECH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARSECH_STR);
	/** The usage syntax displayed in help for the "arcsech" keyword. */
	public static final String ARCSECH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCSECH_STR);
	/** The usage syntax displayed in help for the "acsch" keyword. */
	public static final String ACSCH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACSCH_STR);
	/** The usage syntax displayed in help for the "arcsch" keyword. */
	public static final String ARCSCH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCSCH_STR);
	/** The usage syntax displayed in help for the "arccsch" keyword. */
	public static final String ARCCSCH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ARCCSCH_STR);
	/** The usage syntax displayed in help for the "acosech" keyword. */
	public static final String ACOSECH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACOSECH_STR);
	/** The usage syntax displayed in help for the "arcosech" keyword. */
	public static final String ARCOSECH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCOSECH_STR);
	/** The usage syntax displayed in help for the "arccosech" keyword. */
	public static final String ARCCOSECH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCOSECH_STR);
	/** The usage syntax displayed in help for the "sinc" keyword. */
	public static final String SA_SYN					= SyntaxStringBuilder.unaryFunctionX(SA_STR);
	/** The usage syntax displayed in help for the "Sa" keyword. */
	public static final String SA1_SYN					= SyntaxStringBuilder.unaryFunctionX(SA1_STR);
	/** The usage syntax displayed in help for the "Sinc" keyword. */
	public static final String SINC_SYN					= SyntaxStringBuilder.unaryFunctionX(SINC_STR);
	/** The usage syntax displayed in help for the "Bell" keyword. */
	public static final String BELL_NUMBER_SYN			= SyntaxStringBuilder.unaryFunctionN(BELL_NUMBER_STR);
	/** The usage syntax displayed in help for the "Luc" keyword. */
	public static final String LUCAS_NUMBER_SYN			= SyntaxStringBuilder.unaryFunctionN(LUCAS_NUMBER_STR);
	/** The usage syntax displayed in help for the "Fib" keyword. */
	public static final String FIBONACCI_NUMBER_SYN		= SyntaxStringBuilder.unaryFunctionN(FIBONACCI_NUMBER_STR);
	/** The usage syntax displayed in help for the "harm" keyword. */
	public static final String HARMONIC_NUMBER_SYN		= SyntaxStringBuilder.unaryFunctionN(HARMONIC_NUMBER_STR);
	/** The usage syntax displayed in help for the "ispr" keyword. */
	public static final String IS_PRIME_SYN				= SyntaxStringBuilder.unaryFunctionN(IS_PRIME_STR);
	/** The usage syntax displayed in help for the "Pi" keyword. */
	public static final String PRIME_COUNT_SYN			= SyntaxStringBuilder.unaryFunctionN(PRIME_COUNT_STR);
	/** The usage syntax displayed in help for the "Ei" keyword. */
	public static final String EXP_INT_SYN				= SyntaxStringBuilder.unaryFunctionX(EXP_INT_STR);
	/** The usage syntax displayed in help for the "li" keyword. */
	public static final String LOG_INT_SYN				= SyntaxStringBuilder.unaryFunctionX(LOG_INT_STR);
	/** The usage syntax displayed in help for the "Li" keyword. */
	public static final String OFF_LOG_INT_SYN			= SyntaxStringBuilder.unaryFunctionX(OFF_LOG_INT_STR);
	/** The usage syntax displayed in help for the "erf" keyword. */
	public static final String GAUSS_ERF_SYN			= SyntaxStringBuilder.unaryFunctionX(GAUSS_ERF_STR);
	/** The usage syntax displayed in help for the "erfc" keyword. */
	public static final String GAUSS_ERFC_SYN			= SyntaxStringBuilder.unaryFunctionX(GAUSS_ERFC_STR);
	/** The usage syntax displayed in help for the "erfInv" keyword. */
	public static final String GAUSS_ERF_INV_SYN		= SyntaxStringBuilder.unaryFunctionX(GAUSS_ERF_INV_STR);
	/** The usage syntax displayed in help for the "erfcInv" keyword. */
	public static final String GAUSS_ERFC_INV_SYN		= SyntaxStringBuilder.unaryFunctionX(GAUSS_ERFC_INV_STR);
	/** The usage syntax displayed in help for the "ulp" keyword. */
	public static final String ULP_SYN					= SyntaxStringBuilder.unaryFunctionX(ULP_STR);
	/** The usage syntax displayed in help for the "isNaN" keyword. */
	public static final String ISNAN_SYN				= SyntaxStringBuilder.unaryFunctionX(ISNAN_STR);
	/** The usage syntax displayed in help for the "ndig10" keyword. */
	public static final String NDIG10_SYN				= SyntaxStringBuilder.unaryFunctionX(NDIG10_STR);
	/** The usage syntax displayed in help for the "nfact" keyword. */
	public static final String NFACT_SYN				= SyntaxStringBuilder.unaryFunctionX(NFACT_STR);
	/** The usage syntax displayed in help for the "arcsec" keyword. */
	public static final String ARCSEC_SYN				= SyntaxStringBuilder.unaryFunctionX(ARCSEC_STR);
	/** The usage syntax displayed in help for the "arccsc" keyword. */
	public static final String ARCCSC_SYN				= SyntaxStringBuilder.unaryFunctionX(ARCCSC_STR);
	/** The usage syntax displayed in help for the "Gamma" keyword. */
	public static final String GAMMA_SYN				= SyntaxStringBuilder.unaryFunctionX(GAMMA_STR);
	/** The usage syntax displayed in help for the "LambW0" keyword. */
	public static final String LAMBERT_W0_SYN			= SyntaxStringBuilder.unaryFunctionX(LAMBERT_W0_STR);
	/** The usage syntax displayed in help for the "LambW1" keyword. */
	public static final String LAMBERT_W1_SYN			= SyntaxStringBuilder.unaryFunctionX(LAMBERT_W1_STR);
	/** The usage syntax displayed in help for the "sgnGamma" keyword. */
	public static final String SGN_GAMMA_SYN			= SyntaxStringBuilder.unaryFunctionX(SGN_GAMMA_STR);
	/** The usage syntax displayed in help for the "logGamma" keyword. */
	public static final String LOG_GAMMA_SYN			= SyntaxStringBuilder.unaryFunctionX(LOG_GAMMA_STR);
	/** The usage syntax displayed in help for the "diGamma" keyword. */
	public static final String DI_GAMMA_SYN				= SyntaxStringBuilder.unaryFunctionX(DI_GAMMA_STR);
	/** The usage syntax displayed in help for the "par" keyword. */
	public static final String PARAM_SYN				= SyntaxStringBuilder.unaryFunctionI(PARAM_STR);
	/** The usage syntax displayed in help for the "rStud" keyword. */
	public static final String RND_STUDENT_T_SYN		= SyntaxStringBuilder.unaryFunctionV(RND_STUDENT_T_STR);
	/** The usage syntax displayed in help for the "rChi2" keyword. */
	public static final String RND_CHI2_SYN				= SyntaxStringBuilder.unaryFunctionK(RND_CHI2_STR);
	/** The help syntax for the "Catalan" keyword. */
	public static final String CATALAN_NUMBER_SYN			= SyntaxStringBuilder.unaryFunctionN(CATALAN_NUMBER_STR);
	/*
	 * UnaryFunction - tokens description.
	 */
	/** The localized description displayed in help for the "sin" keyword. */
	public static String SIN_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "cos" keyword. */
	public static String COS_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "tan" keyword. */
	public static String TAN_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "ctan" keyword. */
	public static String CTAN_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "sec" keyword. */
	public static String SEC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "cosec" keyword. */
	public static String COSEC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "asin" keyword. */
	public static String ASIN_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "acos" keyword. */
	public static String ACOS_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "atan" keyword. */
	public static String ATAN_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "actan" keyword. */
	public static String ACTAN_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "ln" keyword. */
	public static String LN_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "log2" keyword. */
	public static String LOG2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "log10" keyword. */
	public static String LOG10_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "rad" keyword. */
	public static String RAD_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "exp" keyword. */
	public static String EXP_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "sqrt" keyword. */
	public static String SQRT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "sinh" keyword. */
	public static String SINH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "cosh" keyword. */
	public static String COSH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "tanh" keyword. */
	public static String TANH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "coth" keyword. */
	public static String COTH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "sech" keyword. */
	public static String SECH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "csch" keyword. */
	public static String CSCH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "deg" keyword. */
	public static String DEG_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "abs" keyword. */
	public static String ABS_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "sgn" keyword. */
	public static String SGN_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "floor" keyword. */
	public static String FLOOR_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "ceil" keyword. */
	public static String CEIL_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "not" keyword. */
	public static String NOT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "arsinh" keyword. */
	public static String ARSINH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "arcosh" keyword. */
	public static String ARCOSH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the artanh keyword. */
	public static String ARTANH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "arcoth" keyword. */
	public static String ARCOTH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "arsech" keyword. */
	public static String ARSECH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "arcsch" keyword. */
	public static String ARCSCH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "sinc" keyword. */
	public static String SA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Sinc" keyword. */
	public static String SINC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Bell" keyword. */
	public static String BELL_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Luc" keyword. */
	public static String LUCAS_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Fib" keyword. */
	public static String FIBONACCI_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "harm" keyword. */
	public static String HARMONIC_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "ispr" keyword. */
	public static String IS_PRIME_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Pi" keyword. */
	public static String PRIME_COUNT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Ei" keyword. */
	public static String EXP_INT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "li" keyword. */
	public static String LOG_INT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Li" keyword. */
	public static String OFF_LOG_INT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "erf" keyword. */
	public static String GAUSS_ERF_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "erfc" keyword. */
	public static String GAUSS_ERFC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "erfInv" keyword. */
	public static String GAUSS_ERF_INV_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "erfcInv" keyword. */
	public static String GAUSS_ERFC_INV_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "ulp" keyword. */
	public static String ULP_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "isNaN" keyword. */
	public static String ISNAN_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "ndig10" keyword. */
	public static String NDIG10_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "nfact" keyword. */
	public static String NFACT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "arcsec" keyword. */
	public static String ARCSEC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "arccsc" keyword. */
	public static String ARCCSC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Gamma" keyword. */
	public static String GAMMA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "LambW0" keyword. */
	public static String LAMBERT_W0_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "LambW1" keyword. */
	public static String LAMBERT_W1_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "sgnGamma" keyword. */
	public static String SGN_GAMMA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "logGamma" keyword. */
	public static String LOG_GAMMA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "diGamma" keyword. */
	public static String DI_GAMMA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "par" keyword. */
	public static String PARAM_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "rStud" keyword. */
	public static String RND_STUDENT_T_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "rChi2" keyword. */
	public static String RND_CHI2_DESC = ParserSymbol.NA;
	/** The localized description for the "Catalan" keyword. */
	public static String CATALAN_NUMBER_DESC = ParserSymbol.NA;
	/*
	 * UnaryFunction - tokens description.
	 */
	/** The version in which the "sin" keyword was introduced. */
	public static final String SIN_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "cos" keyword was introduced. */
	public static final String COS_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "tan" keyword was introduced. */
	public static final String TAN_SINCE				= mXparser.NAMEv10;
	/** The version in which the "ctan" keyword was introduced. */
	public static final String CTAN_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "sec" keyword was introduced. */
	public static final String SEC_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "cosec" keyword was introduced. */
	public static final String COSEC_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "asin" keyword was introduced. */
	public static final String ASIN_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "acos" keyword was introduced. */
	public static final String ACOS_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "atan" keyword was introduced. */
	public static final String ATAN_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "actan" keyword was introduced. */
	public static final String ACTAN_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "ln" keyword was introduced. */
	public static final String LN_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "log2" keyword was introduced. */
	public static final String LOG2_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "log10" keyword was introduced. */
	public static final String LOG10_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "lg" keyword was introduced. */
	public static final String LOG10_SINCE_LG			= mXparser.NAMEv50;
	/** The version in which the "rad" keyword was introduced. */
	public static final String RAD_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "exp" keyword was introduced. */
	public static final String EXP_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "sqrt" keyword was introduced. */
	public static final String SQRT_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "sinh" keyword was introduced. */
	public static final String SINH_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "cosh" keyword was introduced. */
	public static final String COSH_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "tanh" keyword was introduced. */
	public static final String TANH_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "coth" keyword was introduced. */
	public static final String COTH_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "sech" keyword was introduced. */
	public static final String SECH_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "csch" keyword was introduced. */
	public static final String CSCH_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "deg" keyword was introduced. */
	public static final String DEG_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "abs" keyword was introduced. */
	public static final String ABS_SINCE 				= mXparser.NAMEv10;
	/** The version in which the "sgn" keyword was introduced. */
	public static final String SGN_SINCE				= mXparser.NAMEv10;
	/** The version in which the "floor" keyword was introduced. */
	public static final String FLOOR_SINCE				= mXparser.NAMEv10;
	/** The version in which the "ceil" keyword was introduced. */
	public static final String CEIL_SINCE				= mXparser.NAMEv10;
	/** The version in which the "not" keyword was introduced. */
	public static final String NOT_SINCE				= mXparser.NAMEv10;
	/** The version in which the "arsinh" keyword was introduced. */
	public static final String ARSINH_SINCE				= mXparser.NAMEv10;
	/** The version in which the "arcosh" keyword was introduced. */
	public static final String ARCOSH_SINCE				= mXparser.NAMEv10;
	/** The version in which the artanh keyword was introduced. */
	public static final String ARTANH_SINCE				= mXparser.NAMEv10;
	/** The version in which the "arcoth" keyword was introduced. */
	public static final String ARCOTH_SINCE				= mXparser.NAMEv10;
	/** The version in which the "arsech" keyword was introduced. */
	public static final String ARSECH_SINCE				= mXparser.NAMEv10;
	/** The version in which the "arcsch" keyword was introduced. */
	public static final String ARCSCH_SINCE				= mXparser.NAMEv10;
	/** The version in which the "sinc" keyword was introduced. */
	public static final String SA_SINCE					= mXparser.NAMEv10;
	/** The version in which the "Sinc" keyword was introduced. */
	public static final String SINC_SINCE				= mXparser.NAMEv10;
	/** The version in which the "Bell" keyword was introduced. */
	public static final String BELL_NUMBER_SINCE		= mXparser.NAMEv10;
	/** The version in which the "Luc" keyword was introduced. */
	public static final String LUCAS_NUMBER_SINCE		= mXparser.NAMEv10;
	/** The version in which the "Fib" keyword was introduced. */
	public static final String FIBONACCI_NUMBER_SINCE	= mXparser.NAMEv10;
	/** The version in which the "harm" keyword was introduced. */
	public static final String HARMONIC_NUMBER_SINCE	= mXparser.NAMEv10;
	/** The version in which the "ispr" keyword was introduced. */
	public static final String IS_PRIME_SINCE			= mXparser.NAMEv23;
	/** The version in which the "Pi" keyword was introduced. */
	public static final String PRIME_COUNT_SINCE		= mXparser.NAMEv23;
	/** The version in which the "Ei" keyword was introduced. */
	public static final String EXP_INT_SINCE			= mXparser.NAMEv23;
	/** The version in which the "li" keyword was introduced. */
	public static final String LOG_INT_SINCE			= mXparser.NAMEv23;
	/** The version in which the "Li" keyword was introduced. */
	public static final String OFF_LOG_INT_SINCE		= mXparser.NAMEv23;
	/** The version in which the "erf" keyword was introduced. */
	public static final String GAUSS_ERF_SINCE			= mXparser.NAMEv30;
	/** The version in which the "erfc" keyword was introduced. */
	public static final String GAUSS_ERFC_SINCE			= mXparser.NAMEv30;
	/** The version in which the "erfInv" keyword was introduced. */
	public static final String GAUSS_ERF_INV_SINCE		= mXparser.NAMEv30;
	/** The version in which the "erfcInv" keyword was introduced. */
	public static final String GAUSS_ERFC_INV_SINCE		= mXparser.NAMEv30;
	/** The version in which the "ulp" keyword was introduced. */
	public static final String ULP_SINCE				= mXparser.NAMEv30;
	/** The version in which the "isNaN" keyword was introduced. */
	public static final String ISNAN_SINCE				= mXparser.NAMEv41;
	/** The version in which the "ndig10" keyword was introduced. */
	public static final String NDIG10_SINCE				= mXparser.NAMEv41;
	/** The version in which the "nfact" keyword was introduced. */
	public static final String NFACT_SINCE				= mXparser.NAMEv41;
	/** The version in which the "arcsec" keyword was introduced. */
	public static final String ARCSEC_SINCE				= mXparser.NAMEv41;
	/** The version in which the "arccsc" keyword was introduced. */
	public static final String ARCCSC_SINCE				= mXparser.NAMEv41;
	/** The version in which the "Gamma" keyword was introduced. */
	public static final String GAMMA_SINCE				= mXparser.NAMEv42;
	/** The version in which the "LambW0" keyword was introduced. */
	public static final String LAMBERT_W0_SINCE			= mXparser.NAMEv42;
	/** The version in which the "LambW1" keyword was introduced. */
	public static final String LAMBERT_W1_SINCE			= mXparser.NAMEv42;
	/** The version in which the "sgnGamma" keyword was introduced. */
	public static final String SGN_GAMMA_SINCE			= mXparser.NAMEv42;
	/** The version in which the "logGamma" keyword was introduced. */
	public static final String LOG_GAMMA_SINCE			= mXparser.NAMEv42;
	/** The version in which the "diGamma" keyword was introduced. */
	public static final String DI_GAMMA_SINCE			= mXparser.NAMEv42;
	/** The version in which the "par" keyword was introduced. */
	public static final String PARAM_SINCE				= mXparser.NAMEv42;
	/** The version in which the "rStud" keyword was introduced. */
	public static final String RND_STUDENT_T_SINCE		= mXparser.NAMEv50;
	/** The version in which the "rChi2" keyword was introduced. */
	public static final String RND_CHI2_SINCE			= mXparser.NAMEv50;
	/** The first version for the "Catalan" keyword. */
	public static final String CATALAN_NUMBER_SINCE		= mXparser.NAMEv62;
}