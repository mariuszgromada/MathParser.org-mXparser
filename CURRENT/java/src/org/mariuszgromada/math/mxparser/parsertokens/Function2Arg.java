/*
 * @(#)Function2Arg.java        6.2.0    2026-11-15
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
 * Binary functions (2 arguments) - mXparser tokens definition.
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
 */
public final class Function2Arg {
	/*
	 * BinaryFunction - token type id.
	 */
	/** The identifier of this token family. */
	public static final int TYPE_ID = 5;
	/** The localized name of this token family. */
	public static String TYPE_DESC = ParserSymbol.NA;
	/*
	 * BinaryFunction - tokens id.
	 */
	/** The token identifier for the "log" keyword. */
	public static final int LOG_ID 								= 1;
	/** The token identifier for the "mod" keyword. */
	public static final int MOD_ID								= 2;
	/** The token identifier for the "C" keyword. */
	public static final int BINOM_COEFF_ID						= 3;
	/** The token identifier for the "Bern" keyword. */
	public static final int BERNOULLI_NUMBER_ID					= 4;
	/** The token identifier for the "Stirl1" keyword. */
	public static final int STIRLING1_NUMBER_ID					= 5;
	/** The token identifier for the "Stirl2" keyword. */
	public static final int STIRLING2_NUMBER_ID					= 6;
	/** The token identifier for the "Worp" keyword. */
	public static final int WORPITZKY_NUMBER_ID					= 7;
	/** The token identifier for the "Euler" keyword. */
	public static final int EULER_NUMBER_ID						= 8;
	/** The token identifier for the "KDelta" keyword. */
	public static final int KRONECKER_DELTA_ID					= 9;
	/** The token identifier for the "EulerPol" keyword. */
	public static final int EULER_POLYNOMIAL_ID					= 10;
	/** The token identifier for the "Harm" keyword. */
	public static final int HARMONIC_NUMBER_ID					= 11;
	/** The token identifier for the "rUni" keyword. */
	public static final int RND_UNIFORM_CONT_ID					= 12;
	/** The token identifier for the "rUnid" keyword. */
	public static final int RND_UNIFORM_DISCR_ID				= 13;
	/** The token identifier for the "round" keyword. */
	public static final int ROUND_ID							= 14;
	/** The token identifier for the "rNor" keyword. */
	public static final int RND_NORMAL_ID						= 15;
	/** The token identifier for the "ndig" keyword. */
	public static final int NDIG_ID								= 16;
	/** The token identifier for the "dig10" keyword. */
	public static final int DIGIT10_ID							= 17;
	/** The token identifier for the "factval" keyword. */
	public static final int FACTVAL_ID							= 18;
	/** The token identifier for the "factexp" keyword. */
	public static final int FACTEXP_ID							= 19;
	/** The token identifier for the "root" keyword. */
	public static final int ROOT_ID								= 20;
	/** The token identifier for the "GammaL" keyword. */
	public static final int INC_GAMMA_LOWER_ID					= 21;
	/** The token identifier for the "GammaU" keyword. */
	public static final int INC_GAMMA_UPPER_ID					= 22;
	/** The token identifier for the "GammaRegL" keyword. */
	public static final int REG_GAMMA_LOWER_ID					= 23;
	/** The token identifier for the "GammaRegU" keyword. */
	public static final int REG_GAMMA_UPPER_ID					= 24;
	/** The token identifier for the "nPk" keyword. */
	public static final int PERMUTATIONS_ID						= 25;
	/** The token identifier for the "Beta" keyword. */
	public static final int BETA_ID								= 26;
	/** The token identifier for the "logBeta" keyword. */
	public static final int LOG_BETA_ID							= 27;
	/** The token identifier for the "pStud" keyword. */
	public static final int PDF_STUDENT_T_ID					= 28;
	/** The token identifier for the "cStud" keyword. */
	public static final int CDF_STUDENT_T_ID					= 29;
	/** The token identifier for the "qStud" keyword. */
	public static final int QNT_STUDENT_T_ID					= 30;
	/** The token identifier for the "pChi2" keyword. */
	public static final int PDF_CHI2_ID							= 31;
	/** The token identifier for the "cChi2" keyword. */
	public static final int CDF_CHI2_ID							= 32;
	/** The token identifier for the "qChi2" keyword. */
	public static final int QNT_CHI2_ID							= 33;
	/** The token identifier for the "rFSned" keyword. */
	public static final int RND_F_SNEDECOR_ID					= 34;
	/** @since 6.2.0 */
	public static final int ATAN2_ID							= 35;
	/*
	 * BinaryFunction - tokens key words.
	 */
	/** The parser spelling for the "log" keyword. */
	public static final String LOG_STR 							= "log";
	/** The parser spelling for the "mod" keyword. */
	public static final String MOD_STR 							= "mod";
	/** The parser spelling for the "C" keyword. */
	public static final String BINOM_COEFF_STR					= "C";
	/** The parser spelling for the "nCk" keyword. */
	public static final String BINOM_COEFF_NCK_STR				= "nCk";
	/** The parser spelling for the "Bern" keyword. */
	public static final String BERNOULLI_NUMBER_STR				= "Bern";
	/** The parser spelling for the "Stirl1" keyword. */
	public static final String STIRLING1_NUMBER_STR				= "Stirl1";
	/** The parser spelling for the "Stirl2" keyword. */
	public static final String STIRLING2_NUMBER_STR				= "Stirl2";
	/** The parser spelling for the "Worp" keyword. */
	public static final String WORPITZKY_NUMBER_STR				= "Worp";
	/** The parser spelling for the "Euler" keyword. */
	public static final String EULER_NUMBER_STR					= "Euler";
	/** The parser spelling for the "KDelta" keyword. */
	public static final String KRONECKER_DELTA_STR				= "KDelta";
	/** The parser spelling for the "EulerPol" keyword. */
	public static final String EULER_POLYNOMIAL_STR				= "EulerPol";
	/** The parser spelling for the "Harm" keyword. */
	public static final String HARMONIC_NUMBER_STR				= "Harm";
	/** The parser spelling for the "rUni" keyword. */
	public static final String RND_UNIFORM_CONT_STR 			= "rUni";
	/** The parser spelling for the "rUnid" keyword. */
	public static final String RND_UNIFORM_DISCR_STR  			= "rUnid";
	/** The parser spelling for the "round" keyword. */
	public static final String ROUND_STR						= "round";
	/** The parser spelling for the "rNor" keyword. */
	public static final String RND_NORMAL_STR					= "rNor";
	/** The parser spelling for the "ndig" keyword. */
	public static final String NDIG_STR							= "ndig";
	/** The parser spelling for the "dig10" keyword. */
	public static final String DIGIT10_STR						= "dig10";
	/** The parser spelling for the "factval" keyword. */
	public static final String FACTVAL_STR						= "factval";
	/** The parser spelling for the "factexp" keyword. */
	public static final String FACTEXP_STR						= "factexp";
	/** The parser spelling for the "root" keyword. */
	public static final String ROOT_STR							= "root";
	/** The parser spelling for the "GammaL" keyword. */
	public static final String INC_GAMMA_LOWER_STR				= "GammaL";
	/** The parser spelling for the "GammaU" keyword. */
	public static final String INC_GAMMA_UPPER_STR				= "GammaU";
	/** The parser spelling for the "GammaRegL" keyword. */
	public static final String REG_GAMMA_LOWER_STR				= "GammaRegL";
	/** The parser spelling for the "GammaRegU" keyword. */
	public static final String REG_GAMMA_UPPER_STR				= "GammaRegU";
	/** The parser spelling for the "GammaP" keyword. */
	public static final String REG_GAMMA_LOWER_P_STR			= "GammaP";
	/** The parser spelling for the "GammaQ" keyword. */
	public static final String REG_GAMMA_UPPER_Q_STR			= "GammaQ";
	/** The parser spelling for the "nPk" keyword. */
	public static final String PERMUTATIONS_STR					= "nPk";
	/** The parser spelling for the "Beta" keyword. */
	public static final String BETA_STR							= "Beta";
	/** The parser spelling for the "logBeta" keyword. */
	public static final String LOG_BETA_STR						= "logBeta";
	/** The parser spelling for the "pStud" keyword. */
	public static final String PDF_STUDENT_T_STR				= "pStud";
	/** The parser spelling for the "cStud" keyword. */
	public static final String CDF_STUDENT_T_STR				= "cStud";
	/** The parser spelling for the "qStud" keyword. */
	public static final String QNT_STUDENT_T_STR				= "qStud";
	/** The parser spelling for the "pChi2" keyword. */
	public static final String PDF_CHI2_STR						= "pChi2";
	/** The parser spelling for the "cChi2" keyword. */
	public static final String CDF_CHI2_STR						= "cChi2";
	/** The parser spelling for the "qChi2" keyword. */
	public static final String QNT_CHI2_STR						= "qChi2";
	/** The parser spelling for the "rFSned" keyword. */
	public static final String RND_F_SNEDECOR_STR				= "rFSned";
	/** @since 6.2.0 */
	public static final String ATAN2_STR						= "atan2";
	/*
	 * BinaryFunction - syntax.
	 */
	/** The usage syntax displayed in help for the "log" keyword. */
	public static final String LOG_SYN 							= SyntaxStringBuilder.binaryFunction(LOG_STR, SyntaxStringBuilder.a, SyntaxStringBuilder.b);
	/** The usage syntax displayed in help for the "mod" keyword. */
	public static final String MOD_SYN 							= SyntaxStringBuilder.binaryFunction(MOD_STR, SyntaxStringBuilder.a, SyntaxStringBuilder.b);
	/** The usage syntax displayed in help for the "C" keyword. */
	public static final String BINOM_COEFF_SYN					= SyntaxStringBuilder.binaryFunction(BINOM_COEFF_STR, SyntaxStringBuilder.n, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "Bern" keyword. */
	public static final String BERNOULLI_NUMBER_SYN				= SyntaxStringBuilder.binaryFunction(BERNOULLI_NUMBER_STR, SyntaxStringBuilder.m, SyntaxStringBuilder.n);
	/** The usage syntax displayed in help for the "Stirl1" keyword. */
	public static final String STIRLING1_NUMBER_SYN				= SyntaxStringBuilder.binaryFunction(STIRLING1_NUMBER_STR, SyntaxStringBuilder.n, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "Stirl2" keyword. */
	public static final String STIRLING2_NUMBER_SYN				= SyntaxStringBuilder.binaryFunction(STIRLING2_NUMBER_STR, SyntaxStringBuilder.n, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "Worp" keyword. */
	public static final String WORPITZKY_NUMBER_SYN				= SyntaxStringBuilder.binaryFunction(WORPITZKY_NUMBER_STR, SyntaxStringBuilder.n, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "Euler" keyword. */
	public static final String EULER_NUMBER_SYN					= SyntaxStringBuilder.binaryFunction(EULER_NUMBER_STR, SyntaxStringBuilder.n, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "KDelta" keyword. */
	public static final String KRONECKER_DELTA_SYN				= SyntaxStringBuilder.binaryFunction(KRONECKER_DELTA_STR, SyntaxStringBuilder.i, SyntaxStringBuilder.j);
	/** The usage syntax displayed in help for the "EulerPol" keyword. */
	public static final String EULER_POLYNOMIAL_SYN				= SyntaxStringBuilder.binaryFunction(EULER_POLYNOMIAL_STR, SyntaxStringBuilder.m, SyntaxStringBuilder.x);
	/** The usage syntax displayed in help for the "Harm" keyword. */
	public static final String HARMONIC_NUMBER_SYN				= SyntaxStringBuilder.binaryFunction(HARMONIC_NUMBER_STR, SyntaxStringBuilder.x, SyntaxStringBuilder.n);
	/** The usage syntax displayed in help for the "rUni" keyword. */
	public static final String RND_UNIFORM_CONT_SYN 			= SyntaxStringBuilder.binaryFunction(RND_UNIFORM_CONT_STR, SyntaxStringBuilder.a, SyntaxStringBuilder.b);
	/** The usage syntax displayed in help for the "rUnid" keyword. */
	public static final String RND_UNIFORM_DISCR_SYN  			= SyntaxStringBuilder.binaryFunction(RND_UNIFORM_DISCR_STR, SyntaxStringBuilder.a, SyntaxStringBuilder.b);
	/** The usage syntax displayed in help for the "round" keyword. */
	public static final String ROUND_SYN						= SyntaxStringBuilder.binaryFunction(ROUND_STR, SyntaxStringBuilder.x, SyntaxStringBuilder.n);
	/** The usage syntax displayed in help for the "rNor" keyword. */
	public static final String RND_NORMAL_SYN					= SyntaxStringBuilder.binaryFunction(RND_NORMAL_STR, SyntaxStringBuilder.mean, SyntaxStringBuilder.stdv);
	/** The usage syntax displayed in help for the "ndig" keyword. */
	public static final String NDIG_SYN							= SyntaxStringBuilder.binaryFunction(NDIG_STR, SyntaxStringBuilder.number, SyntaxStringBuilder.basestr);
	/** The usage syntax displayed in help for the "dig10" keyword. */
	public static final String DIGIT10_SYN						= SyntaxStringBuilder.binaryFunction(DIGIT10_STR, SyntaxStringBuilder.num, SyntaxStringBuilder.pos);
	/** The usage syntax displayed in help for the "factval" keyword. */
	public static final String FACTVAL_SYN						= SyntaxStringBuilder.binaryFunction(FACTVAL_STR, SyntaxStringBuilder.number, SyntaxStringBuilder.factorid);
	/** The usage syntax displayed in help for the "factexp" keyword. */
	public static final String FACTEXP_SYN						= SyntaxStringBuilder.binaryFunction(FACTEXP_STR, SyntaxStringBuilder.number, SyntaxStringBuilder.factorid);
	/** The usage syntax displayed in help for the "root" keyword. */
	public static final String ROOT_SYN							= SyntaxStringBuilder.binaryFunction(ROOT_STR, SyntaxStringBuilder.rootorder, SyntaxStringBuilder.number);
	/** The usage syntax displayed in help for the "GammaL" keyword. */
	public static final String INC_GAMMA_LOWER_SYN				= SyntaxStringBuilder.binaryFunction(INC_GAMMA_LOWER_STR, SyntaxStringBuilder.s, SyntaxStringBuilder.x);
	/** The usage syntax displayed in help for the "GammaU" keyword. */
	public static final String INC_GAMMA_UPPER_SYN				= SyntaxStringBuilder.binaryFunction(INC_GAMMA_UPPER_STR, SyntaxStringBuilder.s, SyntaxStringBuilder.x);
	/** The usage syntax displayed in help for the "GammaRegL" keyword. */
	public static final String REG_GAMMA_LOWER_SYN				= SyntaxStringBuilder.binaryFunction(REG_GAMMA_LOWER_STR, SyntaxStringBuilder.s, SyntaxStringBuilder.x);
	/** The usage syntax displayed in help for the "GammaRegU" keyword. */
	public static final String REG_GAMMA_UPPER_SYN				= SyntaxStringBuilder.binaryFunction(REG_GAMMA_UPPER_STR, SyntaxStringBuilder.s, SyntaxStringBuilder.x);
	/** The usage syntax displayed in help for the "GammaP" keyword. */
	public static final String REG_GAMMA_LOWER_P_SYN			= SyntaxStringBuilder.binaryFunction(REG_GAMMA_LOWER_P_STR, SyntaxStringBuilder.s, SyntaxStringBuilder.x);
	/** The usage syntax displayed in help for the "GammaQ" keyword. */
	public static final String REG_GAMMA_UPPER_Q_SYN			= SyntaxStringBuilder.binaryFunction(REG_GAMMA_UPPER_Q_STR, SyntaxStringBuilder.s, SyntaxStringBuilder.x);
	/** The usage syntax displayed in help for the "nCk" keyword. */
	public static final String BINOM_COEFF_NCK_SYN				= SyntaxStringBuilder.binaryFunction(BINOM_COEFF_NCK_STR, SyntaxStringBuilder.n, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "nPk" keyword. */
	public static final String PERMUTATIONS_SYN					= SyntaxStringBuilder.binaryFunction(PERMUTATIONS_STR, SyntaxStringBuilder.n, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "Beta" keyword. */
	public static final String BETA_SYN							= SyntaxStringBuilder.binaryFunction(BETA_STR, SyntaxStringBuilder.x, SyntaxStringBuilder.y);
	/** The usage syntax displayed in help for the "logBeta" keyword. */
	public static final String LOG_BETA_SYN						= SyntaxStringBuilder.binaryFunction(LOG_BETA_STR, SyntaxStringBuilder.x, SyntaxStringBuilder.y);
	/** The usage syntax displayed in help for the "pStud" keyword. */
	public static final String PDF_STUDENT_T_SYN				= SyntaxStringBuilder.binaryFunction(PDF_STUDENT_T_STR, SyntaxStringBuilder.x, SyntaxStringBuilder.v);
	/** The usage syntax displayed in help for the "cStud" keyword. */
	public static final String CDF_STUDENT_T_SYN				= SyntaxStringBuilder.binaryFunction(CDF_STUDENT_T_STR, SyntaxStringBuilder.x, SyntaxStringBuilder.v);
	/** The usage syntax displayed in help for the "qStud" keyword. */
	public static final String QNT_STUDENT_T_SYN				= SyntaxStringBuilder.binaryFunction(QNT_STUDENT_T_STR, SyntaxStringBuilder.p, SyntaxStringBuilder.v);
	/** The usage syntax displayed in help for the "pChi2" keyword. */
	public static final String PDF_CHI2_SYN						= SyntaxStringBuilder.binaryFunction(PDF_CHI2_STR, SyntaxStringBuilder.x, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "cChi2" keyword. */
	public static final String CDF_CHI2_SYN						= SyntaxStringBuilder.binaryFunction(CDF_CHI2_STR, SyntaxStringBuilder.x, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "qChi2" keyword. */
	public static final String QNT_CHI2_SYN						= SyntaxStringBuilder.binaryFunction(QNT_CHI2_STR, SyntaxStringBuilder.p, SyntaxStringBuilder.k);
	/** The usage syntax displayed in help for the "rFSned" keyword. */
	public static final String RND_F_SNEDECOR_SYN				= SyntaxStringBuilder.binaryFunction(RND_F_SNEDECOR_STR, SyntaxStringBuilder.d1, SyntaxStringBuilder.d2);
	/** @since 6.2.0 */
	public static final String ATAN2_SYN						= SyntaxStringBuilder.binaryFunction(ATAN2_STR, "y", "x");
	/*
	 * BinaryFunction - tokens description.
	 */
	/** The localized description displayed in help for the "log" keyword. */
	public static String LOG_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "mod" keyword. */
	public static String MOD_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "C" keyword. */
	public static String BINOM_COEFF_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Bern" keyword. */
	public static String BERNOULLI_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Stirl1" keyword. */
	public static String STIRLING1_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Stirl2" keyword. */
	public static String STIRLING2_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Worp" keyword. */
	public static String WORPITZKY_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Euler" keyword. */
	public static String EULER_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "KDelta" keyword. */
	public static String KRONECKER_DELTA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "EulerPol" keyword. */
	public static String EULER_POLYNOMIAL_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Harm" keyword. */
	public static String HARMONIC_NUMBER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "rUni" keyword. */
	public static String RND_UNIFORM_CONT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "rUnid" keyword. */
	public static String RND_UNIFORM_DISCR_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "round" keyword. */
	public static String ROUND_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "rNor" keyword. */
	public static String RND_NORMAL_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "ndig" keyword. */
	public static String NDIG_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "dig10" keyword. */
	public static String DIGIT10_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "factval" keyword. */
	public static String FACTVAL_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "factexp" keyword. */
	public static String FACTEXP_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "root" keyword. */
	public static String ROOT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "GammaL" keyword. */
	public static String INC_GAMMA_LOWER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "GammaU" keyword. */
	public static String INC_GAMMA_UPPER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "GammaRegL" keyword. */
	public static String REG_GAMMA_LOWER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "GammaRegU" keyword. */
	public static String REG_GAMMA_UPPER_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "nPk" keyword. */
	public static String PERMUTATIONS_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "Beta" keyword. */
	public static String BETA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "logBeta" keyword. */
	public static String LOG_BETA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "pStud" keyword. */
	public static String PDF_STUDENT_T_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "cStud" keyword. */
	public static String CDF_STUDENT_T_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "qStud" keyword. */
	public static String QNT_STUDENT_T_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "pChi2" keyword. */
	public static String PDF_CHI2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "cChi2" keyword. */
	public static String CDF_CHI2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "qChi2" keyword. */
	public static String QNT_CHI2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "rFSned" keyword. */
	public static String RND_F_SNEDECOR_DESC = ParserSymbol.NA;
	/** @since 6.2.0 */
	public static String ATAN2_DESC			= ParserSymbol.NA;
	/*
	 * BinaryFunction - since.
	 */
	/** The version in which the "log" keyword was introduced. */
	public static final String LOG_SINCE 						= mXparser.NAMEv10;
	/** The version in which the "mod" keyword was introduced. */
	public static final String MOD_SINCE						= mXparser.NAMEv10;
	/** The version in which the "C" keyword was introduced. */
	public static final String BINOM_COEFF_SINCE				= mXparser.NAMEv10;
	/** The version in which the "nCk" keyword was introduced. */
	public static final String BINOM_COEFF_NCK_SINCE			= mXparser.NAMEv42;
	/** The version in which the "Bern" keyword was introduced. */
	public static final String BERNOULLI_NUMBER_SINCE			= mXparser.NAMEv10;
	/** The version in which the "Stirl1" keyword was introduced. */
	public static final String STIRLING1_NUMBER_SINCE			= mXparser.NAMEv10;
	/** The version in which the "Stirl2" keyword was introduced. */
	public static final String STIRLING2_NUMBER_SINCE			= mXparser.NAMEv10;
	/** The version in which the "Worp" keyword was introduced. */
	public static final String WORPITZKY_NUMBER_SINCE			= mXparser.NAMEv10;
	/** The version in which the "Euler" keyword was introduced. */
	public static final String EULER_NUMBER_SINCE				= mXparser.NAMEv10;
	/** The version in which the "KDelta" keyword was introduced. */
	public static final String KRONECKER_DELTA_SINCE			= mXparser.NAMEv10;
	/** The version in which the "EulerPol" keyword was introduced. */
	public static final String EULER_POLYNOMIAL_SINCE			= mXparser.NAMEv10;
	/** The version in which the "Harm" keyword was introduced. */
	public static final String HARMONIC_NUMBER_SINCE			= mXparser.NAMEv10;
	/** The version in which the "rUni" keyword was introduced. */
	public static final String RND_UNIFORM_CONT_SINCE 			= mXparser.NAMEv30;
	/** The version in which the "rUnid" keyword was introduced. */
	public static final String RND_UNIFORM_DISCR_SINCE  		= mXparser.NAMEv30;
	/** The version in which the "round" keyword was introduced. */
	public static final String ROUND_SINCE						= mXparser.NAMEv30;
	/** The version in which the "rNor" keyword was introduced. */
	public static final String RND_NORMAL_SINCE					= mXparser.NAMEv30;
	/** The version in which the "ndig" keyword was introduced. */
	public static final String NDIG_SINCE						= mXparser.NAMEv41;
	/** The version in which the "dig10" keyword was introduced. */
	public static final String DIGIT10_SINCE					= mXparser.NAMEv41;
	/** The version in which the "factval" keyword was introduced. */
	public static final String FACTVAL_SINCE					= mXparser.NAMEv41;
	/** The version in which the "factexp" keyword was introduced. */
	public static final String FACTEXP_SINCE					= mXparser.NAMEv41;
	/** The version in which the "root" keyword was introduced. */
	public static final String ROOT_SINCE						= mXparser.NAMEv41;
	/** The version in which the "GammaL" keyword was introduced. */
	public static final String INC_GAMMA_LOWER_SINCE			= mXparser.NAMEv42;
	/** The version in which the "GammaU" keyword was introduced. */
	public static final String INC_GAMMA_UPPER_SINCE			= mXparser.NAMEv42;
	/** The version in which the "GammaRegL" keyword was introduced. */
	public static final String REG_GAMMA_LOWER_SINCE			= mXparser.NAMEv42;
	/** The version in which the "GammaRegU" keyword was introduced. */
	public static final String REG_GAMMA_UPPER_SINCE			= mXparser.NAMEv42;
	/** The version in which the "nPk" keyword was introduced. */
	public static final String PERMUTATIONS_SINCE				= mXparser.NAMEv42;
	/** The version in which the "Beta" keyword was introduced. */
	public static final String BETA_SINCE						= mXparser.NAMEv42;
	/** The version in which the "logBeta" keyword was introduced. */
	public static final String LOG_BETA_SINCE					= mXparser.NAMEv42;
	/** The version in which the "pStud" keyword was introduced. */
	public static final String PDF_STUDENT_T_SINCE				= mXparser.NAMEv50;
	/** The version in which the "cStud" keyword was introduced. */
	public static final String CDF_STUDENT_T_SINCE				= mXparser.NAMEv50;
	/** The version in which the "qStud" keyword was introduced. */
	public static final String QNT_STUDENT_T_SINCE				= mXparser.NAMEv50;
	/** The version in which the "pChi2" keyword was introduced. */
	public static final String PDF_CHI2_SINCE					= mXparser.NAMEv50;
	/** The version in which the "cChi2" keyword was introduced. */
	public static final String CDF_CHI2_SINCE					= mXparser.NAMEv50;
	/** The version in which the "qChi2" keyword was introduced. */
	public static final String QNT_CHI2_SINCE					= mXparser.NAMEv50;
	/** The version in which the "rFSned" keyword was introduced. */
	public static final String RND_F_SNEDECOR_SINCE				= mXparser.NAMEv51;
	/** @since 6.2.0 */
	public static final String ATAN2_SINCE						= mXparser.NAMEv62;
}