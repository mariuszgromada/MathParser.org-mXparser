/*
 * @(#)Function2Arg.hpp        6.2.0    2026-11-15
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

#ifndef ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_FUNCTION2ARG_H
#define ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_FUNCTION2ARG_H

#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesStd.hpp"

namespace org::mariuszgromada::math::mxparser::parsertokens {

	class API_VISIBLE Function2Arg {
	public:
		Function2Arg() = delete;

		/** The identifier of this token family. */
		static constexpr int TYPE_ID = 5;
		/** The localized name of this token family. */
		static StringPtr TYPE_DESC;

		/** The token identifier for the "log" keyword. */
		static constexpr int LOG_ID = 1;
		/** The token identifier for the "mod" keyword. */
		static constexpr int MOD_ID = 2;
		/** The token identifier for the "C" keyword. */
		static constexpr int BINOM_COEFF_ID = 3;
		/** The token identifier for the "Bern" keyword. */
		static constexpr int BERNOULLI_NUMBER_ID = 4;
		/** The token identifier for the "Stirl1" keyword. */
		static constexpr int STIRLING1_NUMBER_ID = 5;
		/** The token identifier for the "Stirl2" keyword. */
		static constexpr int STIRLING2_NUMBER_ID = 6;
		/** The token identifier for the "Worp" keyword. */
		static constexpr int WORPITZKY_NUMBER_ID = 7;
		/** The token identifier for the "Euler" keyword. */
		static constexpr int EULER_NUMBER_ID = 8;
		/** The token identifier for the "KDelta" keyword. */
		static constexpr int KRONECKER_DELTA_ID = 9;
		/** The token identifier for the "EulerPol" keyword. */
		static constexpr int EULER_POLYNOMIAL_ID = 10;
		/** The token identifier for the "Harm" keyword. */
		static constexpr int HARMONIC_NUMBER_ID = 11;
		/** The token identifier for the "rUni" keyword. */
		static constexpr int RND_UNIFORM_CONT_ID = 12;
		/** The token identifier for the "rUnid" keyword. */
		static constexpr int RND_UNIFORM_DISCR_ID = 13;
		/** The token identifier for the "round" keyword. */
		static constexpr int ROUND_ID = 14;
		/** The token identifier for the "rNor" keyword. */
		static constexpr int RND_NORMAL_ID = 15;
		/** The token identifier for the "ndig" keyword. */
		static constexpr int NDIG_ID = 16;
		/** The token identifier for the "dig10" keyword. */
		static constexpr int DIGIT10_ID = 17;
		/** The token identifier for the "factval" keyword. */
		static constexpr int FACTVAL_ID = 18;
		/** The token identifier for the "factexp" keyword. */
		static constexpr int FACTEXP_ID = 19;
		/** The token identifier for the "root" keyword. */
		static constexpr int ROOT_ID = 20;
		/** The token identifier for the "GammaL" keyword. */
		static constexpr int INC_GAMMA_LOWER_ID = 21;
		/** The token identifier for the "GammaU" keyword. */
		static constexpr int INC_GAMMA_UPPER_ID = 22;
		/** The token identifier for the "GammaRegL" keyword. */
		static constexpr int REG_GAMMA_LOWER_ID = 23;
		/** The token identifier for the "GammaRegU" keyword. */
		static constexpr int REG_GAMMA_UPPER_ID = 24;
		/** The token identifier for the "nPk" keyword. */
		static constexpr int PERMUTATIONS_ID = 25;
		/** The token identifier for the "Beta" keyword. */
		static constexpr int BETA_ID = 26;
		/** The token identifier for the "logBeta" keyword. */
		static constexpr int LOG_BETA_ID = 27;
		/** The token identifier for the "pStud" keyword. */
		static constexpr int PDF_STUDENT_T_ID = 28;
		/** The token identifier for the "cStud" keyword. */
		static constexpr int CDF_STUDENT_T_ID = 29;
		/** The token identifier for the "qStud" keyword. */
		static constexpr int QNT_STUDENT_T_ID = 30;
		/** The token identifier for the "pChi2" keyword. */
		static constexpr int PDF_CHI2_ID = 31;
		/** The token identifier for the "cChi2" keyword. */
		static constexpr int CDF_CHI2_ID = 32;
		/** The token identifier for the "qChi2" keyword. */
		static constexpr int QNT_CHI2_ID = 33;
		/** The token identifier for the "rFSned" keyword. */
		static constexpr int RND_F_SNEDECOR_ID = 34;
		/** \since 6.2.0 */
		static constexpr int ATAN2_ID = 35;

		/*
		 * BinaryFunction - tokens key words.
		 */
		/** The parser spelling for the "log" keyword. */
		static StringPtr LOG_STR;
		/** The parser spelling for the "mod" keyword. */
		static StringPtr MOD_STR;
		/** The parser spelling for the "C" keyword. */
		static StringPtr BINOM_COEFF_STR;
		/** The parser spelling for the "nCk" keyword. */
		static StringPtr BINOM_COEFF_NCK_STR;
		/** The parser spelling for the "Bern" keyword. */
		static StringPtr BERNOULLI_NUMBER_STR;
		/** The parser spelling for the "Stirl1" keyword. */
		static StringPtr STIRLING1_NUMBER_STR;
		/** The parser spelling for the "Stirl2" keyword. */
		static StringPtr STIRLING2_NUMBER_STR;
		/** The parser spelling for the "Worp" keyword. */
		static StringPtr WORPITZKY_NUMBER_STR;
		/** The parser spelling for the "Euler" keyword. */
		static StringPtr EULER_NUMBER_STR;
		/** The parser spelling for the "KDelta" keyword. */
		static StringPtr KRONECKER_DELTA_STR;
		/** The parser spelling for the "EulerPol" keyword. */
		static StringPtr EULER_POLYNOMIAL_STR;
		/** The parser spelling for the "Harm" keyword. */
		static StringPtr HARMONIC_NUMBER_STR;
		/** The parser spelling for the "rUni" keyword. */
		static StringPtr RND_UNIFORM_CONT_STR;
		/** The parser spelling for the "rUnid" keyword. */
		static StringPtr RND_UNIFORM_DISCR_STR;
		/** The parser spelling for the "round" keyword. */
		static StringPtr ROUND_STR;
		/** The parser spelling for the "rNor" keyword. */
		static StringPtr RND_NORMAL_STR;
		/** The parser spelling for the "ndig" keyword. */
		static StringPtr NDIG_STR;
		/** The parser spelling for the "dig10" keyword. */
		static StringPtr DIGIT10_STR;
		/** The parser spelling for the "factval" keyword. */
		static StringPtr FACTVAL_STR;
		/** The parser spelling for the "factexp" keyword. */
		static StringPtr FACTEXP_STR;
		/** The parser spelling for the "root" keyword. */
		static StringPtr ROOT_STR;
		/** The parser spelling for the "GammaL" keyword. */
		static StringPtr INC_GAMMA_LOWER_STR;
		/** The parser spelling for the "GammaU" keyword. */
		static StringPtr INC_GAMMA_UPPER_STR;
		/** The parser spelling for the "GammaRegL" keyword. */
		static StringPtr REG_GAMMA_LOWER_STR;
		/** The parser spelling for the "GammaRegU" keyword. */
		static StringPtr REG_GAMMA_UPPER_STR;
		/** The parser spelling for the "GammaP" keyword. */
		static StringPtr REG_GAMMA_LOWER_P_STR;
		/** The parser spelling for the "GammaQ" keyword. */
		static StringPtr REG_GAMMA_UPPER_Q_STR;
		/** The parser spelling for the "nPk" keyword. */
		static StringPtr PERMUTATIONS_STR;
		/** The parser spelling for the "Beta" keyword. */
		static StringPtr BETA_STR;
		/** The parser spelling for the "logBeta" keyword. */
		static StringPtr LOG_BETA_STR;
		/** The parser spelling for the "pStud" keyword. */
		static StringPtr PDF_STUDENT_T_STR;
		/** The parser spelling for the "cStud" keyword. */
		static StringPtr CDF_STUDENT_T_STR;
		/** The parser spelling for the "qStud" keyword. */
		static StringPtr QNT_STUDENT_T_STR;
		/** The parser spelling for the "pChi2" keyword. */
		static StringPtr PDF_CHI2_STR;
		/** The parser spelling for the "cChi2" keyword. */
		static StringPtr CDF_CHI2_STR;
		/** The parser spelling for the "qChi2" keyword. */
		static StringPtr QNT_CHI2_STR;
		/** The parser spelling for the "rFSned" keyword. */
		static StringPtr RND_F_SNEDECOR_STR;
		/** \since 6.2.0 */
		static StringPtr ATAN2_STR;
		/*
		 * BinaryFunction - syntax.
		 */
		/** The usage syntax displayed in help for the "log" keyword. */
		static StringPtr LOG_SYN;
		/** The usage syntax displayed in help for the "mod" keyword. */
		static StringPtr MOD_SYN;
		/** The usage syntax displayed in help for the "C" keyword. */
		static StringPtr BINOM_COEFF_SYN;
		/** The usage syntax displayed in help for the "Bern" keyword. */
		static StringPtr BERNOULLI_NUMBER_SYN;
		/** The usage syntax displayed in help for the "Stirl1" keyword. */
		static StringPtr STIRLING1_NUMBER_SYN;
		/** The usage syntax displayed in help for the "Stirl2" keyword. */
		static StringPtr STIRLING2_NUMBER_SYN;
		/** The usage syntax displayed in help for the "Worp" keyword. */
		static StringPtr WORPITZKY_NUMBER_SYN;
		/** The usage syntax displayed in help for the "Euler" keyword. */
		static StringPtr EULER_NUMBER_SYN;
		/** The usage syntax displayed in help for the "KDelta" keyword. */
		static StringPtr KRONECKER_DELTA_SYN;
		/** The usage syntax displayed in help for the "EulerPol" keyword. */
		static StringPtr EULER_POLYNOMIAL_SYN;
		/** The usage syntax displayed in help for the "Harm" keyword. */
		static StringPtr HARMONIC_NUMBER_SYN;
		/** The usage syntax displayed in help for the "rUni" keyword. */
		static StringPtr RND_UNIFORM_CONT_SYN;
		/** The usage syntax displayed in help for the "rUnid" keyword. */
		static StringPtr RND_UNIFORM_DISCR_SYN;
		/** The usage syntax displayed in help for the "round" keyword. */
		static StringPtr ROUND_SYN;
		/** The usage syntax displayed in help for the "rNor" keyword. */
		static StringPtr RND_NORMAL_SYN;
		/** The usage syntax displayed in help for the "ndig" keyword. */
		static StringPtr NDIG_SYN;
		/** The usage syntax displayed in help for the "dig10" keyword. */
		static StringPtr DIGIT10_SYN;
		/** The usage syntax displayed in help for the "factval" keyword. */
		static StringPtr FACTVAL_SYN;
		/** The usage syntax displayed in help for the "factexp" keyword. */
		static StringPtr FACTEXP_SYN;
		/** The usage syntax displayed in help for the "root" keyword. */
		static StringPtr ROOT_SYN;
		/** The usage syntax displayed in help for the "GammaL" keyword. */
		static StringPtr INC_GAMMA_LOWER_SYN;
		/** The usage syntax displayed in help for the "GammaU" keyword. */
		static StringPtr INC_GAMMA_UPPER_SYN;
		/** The usage syntax displayed in help for the "GammaRegL" keyword. */
		static StringPtr REG_GAMMA_LOWER_SYN;
		/** The usage syntax displayed in help for the "GammaRegU" keyword. */
		static StringPtr REG_GAMMA_UPPER_SYN;
		/** The usage syntax displayed in help for the "GammaP" keyword. */
		static StringPtr REG_GAMMA_LOWER_P_SYN;
		/** The usage syntax displayed in help for the "GammaQ" keyword. */
		static StringPtr REG_GAMMA_UPPER_Q_SYN;
		/** The usage syntax displayed in help for the "nCk" keyword. */
		static StringPtr BINOM_COEFF_NCK_SYN;
		/** The usage syntax displayed in help for the "nPk" keyword. */
		static StringPtr PERMUTATIONS_SYN;
		/** The usage syntax displayed in help for the "Beta" keyword. */
		static StringPtr BETA_SYN;
		/** The usage syntax displayed in help for the "logBeta" keyword. */
		static StringPtr LOG_BETA_SYN;
		/** The usage syntax displayed in help for the "pStud" keyword. */
		static StringPtr PDF_STUDENT_T_SYN;
		/** The usage syntax displayed in help for the "cStud" keyword. */
		static StringPtr CDF_STUDENT_T_SYN;
		/** The usage syntax displayed in help for the "qStud" keyword. */
		static StringPtr QNT_STUDENT_T_SYN;
		/** The usage syntax displayed in help for the "pChi2" keyword. */
		static StringPtr PDF_CHI2_SYN;
		/** The usage syntax displayed in help for the "cChi2" keyword. */
		static StringPtr CDF_CHI2_SYN;
		/** The usage syntax displayed in help for the "qChi2" keyword. */
		static StringPtr QNT_CHI2_SYN;
		/** The usage syntax displayed in help for the "rFSned" keyword. */
		static StringPtr RND_F_SNEDECOR_SYN;
		/** \since 6.2.0 */
		static StringPtr ATAN2_SYN;
		/*
		 * BinaryFunction - tokens description.
		 */
		/** The localized description displayed in help for the "log" keyword. */
		static StringPtr LOG_DESC;
		/** The localized description displayed in help for the "mod" keyword. */
		static StringPtr MOD_DESC;
		/** The localized description displayed in help for the "C" keyword. */
		static StringPtr BINOM_COEFF_DESC;
		/** The localized description displayed in help for the "Bern" keyword. */
		static StringPtr BERNOULLI_NUMBER_DESC;
		/** The localized description displayed in help for the "Stirl1" keyword. */
		static StringPtr STIRLING1_NUMBER_DESC;
		/** The localized description displayed in help for the "Stirl2" keyword. */
		static StringPtr STIRLING2_NUMBER_DESC;
		/** The localized description displayed in help for the "Worp" keyword. */
		static StringPtr WORPITZKY_NUMBER_DESC;
		/** The localized description displayed in help for the "Euler" keyword. */
		static StringPtr EULER_NUMBER_DESC;
		/** The localized description displayed in help for the "KDelta" keyword. */
		static StringPtr KRONECKER_DELTA_DESC;
		/** The localized description displayed in help for the "EulerPol" keyword. */
		static StringPtr EULER_POLYNOMIAL_DESC;
		/** The localized description displayed in help for the "Harm" keyword. */
		static StringPtr HARMONIC_NUMBER_DESC;
		/** The localized description displayed in help for the "rUni" keyword. */
		static StringPtr RND_UNIFORM_CONT_DESC;
		/** The localized description displayed in help for the "rUnid" keyword. */
		static StringPtr RND_UNIFORM_DISCR_DESC;
		/** The localized description displayed in help for the "round" keyword. */
		static StringPtr ROUND_DESC;
		/** The localized description displayed in help for the "rNor" keyword. */
		static StringPtr RND_NORMAL_DESC;
		/** The localized description displayed in help for the "ndig" keyword. */
		static StringPtr NDIG_DESC;
		/** The localized description displayed in help for the "dig10" keyword. */
		static StringPtr DIGIT10_DESC;
		/** The localized description displayed in help for the "factval" keyword. */
		static StringPtr FACTVAL_DESC;
		/** The localized description displayed in help for the "factexp" keyword. */
		static StringPtr FACTEXP_DESC;
		/** The localized description displayed in help for the "root" keyword. */
		static StringPtr ROOT_DESC;
		/** The localized description displayed in help for the "GammaL" keyword. */
		static StringPtr INC_GAMMA_LOWER_DESC;
		/** The localized description displayed in help for the "GammaU" keyword. */
		static StringPtr INC_GAMMA_UPPER_DESC;
		/** The localized description displayed in help for the "GammaRegL" keyword. */
		static StringPtr REG_GAMMA_LOWER_DESC;
		/** The localized description displayed in help for the "GammaRegU" keyword. */
		static StringPtr REG_GAMMA_UPPER_DESC;
		/** The localized description displayed in help for the "nPk" keyword. */
		static StringPtr PERMUTATIONS_DESC;
		/** The localized description displayed in help for the "Beta" keyword. */
		static StringPtr BETA_DESC;
		/** The localized description displayed in help for the "logBeta" keyword. */
		static StringPtr LOG_BETA_DESC;
		/** The localized description displayed in help for the "pStud" keyword. */
		static StringPtr PDF_STUDENT_T_DESC;
		/** The localized description displayed in help for the "cStud" keyword. */
		static StringPtr CDF_STUDENT_T_DESC;
		/** The localized description displayed in help for the "qStud" keyword. */
		static StringPtr QNT_STUDENT_T_DESC;
		/** The localized description displayed in help for the "pChi2" keyword. */
		static StringPtr PDF_CHI2_DESC;
		/** The localized description displayed in help for the "cChi2" keyword. */
		static StringPtr CDF_CHI2_DESC;
		/** The localized description displayed in help for the "qChi2" keyword. */
		static StringPtr QNT_CHI2_DESC;
		/** The localized description displayed in help for the "rFSned" keyword. */
		static StringPtr RND_F_SNEDECOR_DESC;
		/** \since 6.2.0 */
		static StringPtr ATAN2_DESC;
		/*
		 * BinaryFunction - since.
		 */
		/** The version in which the "log" keyword was introduced. */
		static StringPtr LOG_SINCE;
		/** The version in which the "mod" keyword was introduced. */
		static StringPtr MOD_SINCE;
		/** The version in which the "C" keyword was introduced. */
		static StringPtr BINOM_COEFF_SINCE;
		/** The version in which the "nCk" keyword was introduced. */
		static StringPtr BINOM_COEFF_NCK_SINCE;
		/** The version in which the "Bern" keyword was introduced. */
		static StringPtr BERNOULLI_NUMBER_SINCE;
		/** The version in which the "Stirl1" keyword was introduced. */
		static StringPtr STIRLING1_NUMBER_SINCE;
		/** The version in which the "Stirl2" keyword was introduced. */
		static StringPtr STIRLING2_NUMBER_SINCE;
		/** The version in which the "Worp" keyword was introduced. */
		static StringPtr WORPITZKY_NUMBER_SINCE;
		/** The version in which the "Euler" keyword was introduced. */
		static StringPtr EULER_NUMBER_SINCE;
		/** The version in which the "KDelta" keyword was introduced. */
		static StringPtr KRONECKER_DELTA_SINCE;
		/** The version in which the "EulerPol" keyword was introduced. */
		static StringPtr EULER_POLYNOMIAL_SINCE;
		/** The version in which the "Harm" keyword was introduced. */
		static StringPtr HARMONIC_NUMBER_SINCE;
		/** The version in which the "rUni" keyword was introduced. */
		static StringPtr RND_UNIFORM_CONT_SINCE;
		/** The version in which the "rUnid" keyword was introduced. */
		static StringPtr RND_UNIFORM_DISCR_SINCE;
		/** The version in which the "round" keyword was introduced. */
		static StringPtr ROUND_SINCE;
		/** The version in which the "rNor" keyword was introduced. */
		static StringPtr RND_NORMAL_SINCE;
		/** The version in which the "ndig" keyword was introduced. */
		static StringPtr NDIG_SINCE;
		/** The version in which the "dig10" keyword was introduced. */
		static StringPtr DIGIT10_SINCE;
		/** The version in which the "factval" keyword was introduced. */
		static StringPtr FACTVAL_SINCE;
		/** The version in which the "factexp" keyword was introduced. */
		static StringPtr FACTEXP_SINCE;
		/** The version in which the "root" keyword was introduced. */
		static StringPtr ROOT_SINCE;
		/** The version in which the "GammaL" keyword was introduced. */
		static StringPtr INC_GAMMA_LOWER_SINCE;
		/** The version in which the "GammaU" keyword was introduced. */
		static StringPtr INC_GAMMA_UPPER_SINCE;
		/** The version in which the "GammaRegL" keyword was introduced. */
		static StringPtr REG_GAMMA_LOWER_SINCE;
		/** The version in which the "GammaRegU" keyword was introduced. */
		static StringPtr REG_GAMMA_UPPER_SINCE;
		/** The version in which the "nPk" keyword was introduced. */
		static StringPtr PERMUTATIONS_SINCE;
		/** The version in which the "Beta" keyword was introduced. */
		static StringPtr BETA_SINCE;
		/** The version in which the "logBeta" keyword was introduced. */
		static StringPtr LOG_BETA_SINCE;
		/** The version in which the "pStud" keyword was introduced. */
		static StringPtr PDF_STUDENT_T_SINCE;
		/** The version in which the "cStud" keyword was introduced. */
		static StringPtr CDF_STUDENT_T_SINCE;
		/** The version in which the "qStud" keyword was introduced. */
		static StringPtr QNT_STUDENT_T_SINCE;
		/** The version in which the "pChi2" keyword was introduced. */
		static StringPtr PDF_CHI2_SINCE;
		/** The version in which the "cChi2" keyword was introduced. */
		static StringPtr CDF_CHI2_SINCE;
		/** The version in which the "qChi2" keyword was introduced. */
		static StringPtr QNT_CHI2_SINCE;
		/** The version in which the "rFSned" keyword was introduced. */
		static StringPtr RND_F_SNEDECOR_SINCE;
		/** \since 6.2.0 */
		static StringPtr ATAN2_SINCE;

		STATIC_VARS_INITI_H;
				
	};
} // namespace org::mariuszgromada::math::mxparser::parsertokens

#endif // ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_FUNCTION2ARG_H