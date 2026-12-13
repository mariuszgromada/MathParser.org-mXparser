/*
 * @(#)Function1Arg.hpp        6.1.0    2024-10-06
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

#ifndef ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_FUNCTION1ARG_H
#define ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_FUNCTION1ARG_H

#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesStd.hpp"

namespace org::mariuszgromada::math::mxparser::parsertokens {

	class API_VISIBLE Function1Arg {
	public:
		Function1Arg() = delete;

		/** The identifier of this token family. */
		static constexpr int TYPE_ID = 4;
		/** The localized name of this token family. */
		static StringPtr TYPE_DESC;

		/** The token identifier for the "sin" keyword. */
		static constexpr int SIN_ID = 1;
		/** The token identifier for the "cos" keyword. */
		static constexpr int COS_ID = 2;
		/** The token identifier for the "tan" keyword. */
		static constexpr int TAN_ID = 3;
		/** The token identifier for the "ctan" keyword. */
		static constexpr int CTAN_ID = 4;
		/** The token identifier for the "sec" keyword. */
		static constexpr int SEC_ID = 5;
		/** The token identifier for the "cosec" keyword. */
		static constexpr int COSEC_ID = 6;
		/** The token identifier for the "asin" keyword. */
		static constexpr int ASIN_ID = 7;
		/** The token identifier for the "acos" keyword. */
		static constexpr int ACOS_ID = 8;
		/** The token identifier for the "atan" keyword. */
		static constexpr int ATAN_ID = 9;
		/** The token identifier for the "actan" keyword. */
		static constexpr int ACTAN_ID = 10;
		/** The token identifier for the "ln" keyword. */
		static constexpr int LN_ID = 11;
		/** The token identifier for the "log2" keyword. */
		static constexpr int LOG2_ID = 12;
		/** The token identifier for the "log10" keyword. */
		static constexpr int LOG10_ID = 13;
		/** The token identifier for the "rad" keyword. */
		static constexpr int RAD_ID = 14;
		/** The token identifier for the "exp" keyword. */
		static constexpr int EXP_ID = 15;
		/** The token identifier for the "sqrt" keyword. */
		static constexpr int SQRT_ID = 16;
		/** The token identifier for the "sinh" keyword. */
		static constexpr int SINH_ID = 17;
		/** The token identifier for the "cosh" keyword. */
		static constexpr int COSH_ID = 18;
		/** The token identifier for the "tanh" keyword. */
		static constexpr int TANH_ID = 19;
		/** The token identifier for the "coth" keyword. */
		static constexpr int COTH_ID = 20;
		/** The token identifier for the "sech" keyword. */
		static constexpr int SECH_ID = 21;
		/** The token identifier for the "csch" keyword. */
		static constexpr int CSCH_ID = 22;
		/** The token identifier for the "deg" keyword. */
		static constexpr int DEG_ID = 23;
		/** The token identifier for the "abs" keyword. */
		static constexpr int ABS_ID = 24;
		/** The token identifier for the "sgn" keyword. */
		static constexpr int SGN_ID = 25;
		/** The token identifier for the "floor" keyword. */
		static constexpr int FLOOR_ID = 26;
		/** The token identifier for the "ceil" keyword. */
		static constexpr int CEIL_ID = 27;
		/** The token identifier for the "not" keyword. */
		static constexpr int NOT_ID = 29;
		/** The token identifier for the "arsinh" keyword. */
		static constexpr int ARSINH_ID = 30;
		/** The token identifier for the "arcosh" keyword. */
		static constexpr int ARCOSH_ID = 31;
		/** The token identifier for the artanh keyword. */
		static constexpr int ARTANH_ID = 32;
		/** The token identifier for the "arcoth" keyword. */
		static constexpr int ARCOTH_ID = 33;
		/** The token identifier for the "arsech" keyword. */
		static constexpr int ARSECH_ID = 34;
		/** The token identifier for the "arcsch" keyword. */
		static constexpr int ARCSCH_ID = 35;
		/** The token identifier for the "sinc" keyword. */
		static constexpr int SA_ID = 36;
		/** The token identifier for the "Sinc" keyword. */
		static constexpr int SINC_ID = 37;
		/** The token identifier for the "Bell" keyword. */
		static constexpr int BELL_NUMBER_ID = 38;
		/** The token identifier for the "Luc" keyword. */
		static constexpr int LUCAS_NUMBER_ID = 39;
		/** The token identifier for the "Fib" keyword. */
		static constexpr int FIBONACCI_NUMBER_ID = 40;
		/** The token identifier for the "harm" keyword. */
		static constexpr int HARMONIC_NUMBER_ID = 41;
		/** The token identifier for the "ispr" keyword. */
		static constexpr int IS_PRIME_ID = 42;
		/** The token identifier for the "Pi" keyword. */
		static constexpr int PRIME_COUNT_ID = 43;
		/** The token identifier for the "Ei" keyword. */
		static constexpr int EXP_INT_ID = 44;
		/** The token identifier for the "li" keyword. */
		static constexpr int LOG_INT_ID = 45;
		/** The token identifier for the "Li" keyword. */
		static constexpr int OFF_LOG_INT_ID = 46;
		/** The token identifier for the "erf" keyword. */
		static constexpr int GAUSS_ERF_ID = 47;
		/** The token identifier for the "erfc" keyword. */
		static constexpr int GAUSS_ERFC_ID = 48;
		/** The token identifier for the "erfInv" keyword. */
		static constexpr int GAUSS_ERF_INV_ID = 49;
		/** The token identifier for the "erfcInv" keyword. */
		static constexpr int GAUSS_ERFC_INV_ID = 50;
		/** The token identifier for the "ulp" keyword. */
		static constexpr int ULP_ID = 51;
		/** The token identifier for the "isNaN" keyword. */
		static constexpr int ISNAN_ID = 52;
		/** The token identifier for the "ndig10" keyword. */
		static constexpr int NDIG10_ID = 53;
		/** The token identifier for the "nfact" keyword. */
		static constexpr int NFACT_ID = 54;
		/** The token identifier for the "arcsec" keyword. */
		static constexpr int ARCSEC_ID = 55;
		/** The token identifier for the "arccsc" keyword. */
		static constexpr int ARCCSC_ID = 56;
		/** The token identifier for the "Gamma" keyword. */
		static constexpr int GAMMA_ID = 57;
		/** The token identifier for the "LambW0" keyword. */
		static constexpr int LAMBERT_W0_ID = 58;
		/** The token identifier for the "LambW1" keyword. */
		static constexpr int LAMBERT_W1_ID = 59;
		/** The token identifier for the "sgnGamma" keyword. */
		static constexpr int SGN_GAMMA_ID = 60;
		/** The token identifier for the "logGamma" keyword. */
		static constexpr int LOG_GAMMA_ID = 61;
		/** The token identifier for the "diGamma" keyword. */
		static constexpr int DI_GAMMA_ID = 62;
		/** The token identifier for the "par" keyword. */
		static constexpr int PARAM_ID = 63;
		/** The token identifier for the "rStud" keyword. */
		static constexpr int RND_STUDENT_T_ID = 64;
		/** The token identifier for the "rChi2" keyword. */
		static constexpr int RND_CHI2_ID = 65;
		/** The identifier for the "Catalan" keyword. */
		static constexpr int CATALAN_NUMBER_ID = 66;

		/*
		 * UnaryFunction - tokens key words.
		 */
		/** The parser spelling for the "sin" keyword. */
		static StringPtr SIN_STR;
		/** The parser spelling for the "cos" keyword. */
		static StringPtr COS_STR;
		/** The parser spelling for the "tan" keyword. */
		static StringPtr TAN_STR;
		/** The parser spelling for the "tg" keyword. */
		static StringPtr TG_STR;
		/** The parser spelling for the "ctan" keyword. */
		static StringPtr CTAN_STR;
		/** The parser spelling for the "ctg" keyword. */
		static StringPtr CTG_STR;
		/** The parser spelling for the "cot" keyword. */
		static StringPtr COT_STR;
		/** The parser spelling for the "sec" keyword. */
		static StringPtr SEC_STR;
		/** The parser spelling for the "cosec" keyword. */
		static StringPtr COSEC_STR;
		/** The parser spelling for the "csc" keyword. */
		static StringPtr CSC_STR;
		/** The parser spelling for the "asin" keyword. */
		static StringPtr ASIN_STR;
		/** The parser spelling for the "arsin" keyword. */
		static StringPtr ARSIN_STR;
		/** The parser spelling for the "arcsin" keyword. */
		static StringPtr ARCSIN_STR;
		/** The parser spelling for the "acos" keyword. */
		static StringPtr ACOS_STR;
		/** The parser spelling for the "arcos" keyword. */
		static StringPtr ARCOS_STR;
		/** The parser spelling for the "arccos" keyword. */
		static StringPtr ARCCOS_STR;
		/** The parser spelling for the "atan" keyword. */
		static StringPtr ATAN_STR;
		/** The parser spelling for the "arctan" keyword. */
		static StringPtr ARCTAN_STR;
		/** The parser spelling for the "atg" keyword. */
		static StringPtr ATG_STR;
		/** The parser spelling for the "arctg" keyword. */
		static StringPtr ARCTG_STR;
		/** The parser spelling for the "actan" keyword. */
		static StringPtr ACTAN_STR;
		/** The parser spelling for the "arcctan" keyword. */
		static StringPtr ARCCTAN_STR;
		/** The parser spelling for the "actg" keyword. */
		static StringPtr ACTG_STR;
		/** The parser spelling for the "arcctg" keyword. */
		static StringPtr ARCCTG_STR;
		/** The parser spelling for the "acot" keyword. */
		static StringPtr ACOT_STR;
		/** The parser spelling for the "arccot" keyword. */
		static StringPtr ARCCOT_STR;
		/** The parser spelling for the "ln" keyword. */
		static StringPtr LN_STR;
		/** The parser spelling for the "log2" keyword. */
		static StringPtr LOG2_STR;
		/** The parser spelling for the "log10" keyword. */
		static StringPtr LOG10_STR;
		/** The parser spelling for the "lg" keyword. */
		static StringPtr LOG10_STR_LG;
		/** The parser spelling for the "rad" keyword. */
		static StringPtr RAD_STR;
		/** The parser spelling for the "exp" keyword. */
		static StringPtr EXP_STR;
		/** The parser spelling for the "sqrt" keyword. */
		static StringPtr SQRT_STR;
		/** The parser spelling for the "sinh" keyword. */
		static StringPtr SINH_STR;
		/** The parser spelling for the "cosh" keyword. */
		static StringPtr COSH_STR;
		/** The parser spelling for the "tanh" keyword. */
		static StringPtr TANH_STR;
		/** The parser spelling for the "tgh" keyword. */
		static StringPtr TGH_STR;
		/** The parser spelling for the "ctanh" keyword. */
		static StringPtr CTANH_STR;
		/** The parser spelling for the "coth" keyword. */
		static StringPtr COTH_STR;
		/** The parser spelling for the "ctgh" keyword. */
		static StringPtr CTGH_STR;
		/** The parser spelling for the "sech" keyword. */
		static StringPtr SECH_STR;
		/** The parser spelling for the "csch" keyword. */
		static StringPtr CSCH_STR;
		/** The parser spelling for the "cosech" keyword. */
		static StringPtr COSECH_STR;
		/** The parser spelling for the "deg" keyword. */
		static StringPtr DEG_STR;
		/** The parser spelling for the "abs" keyword. */
		static StringPtr ABS_STR;
		/** The parser spelling for the "sgn" keyword. */
		static StringPtr SGN_STR;
		/** The parser spelling for the "floor" keyword. */
		static StringPtr FLOOR_STR;
		/** The parser spelling for the "ceil" keyword. */
		static StringPtr CEIL_STR;
		/** The parser spelling for the "not" keyword. */
		static StringPtr NOT_STR;
		/** The parser spelling for the "asinh" keyword. */
		static StringPtr ASINH_STR;
		/** The parser spelling for the "arsinh" keyword. */
		static StringPtr ARSINH_STR;
		/** The parser spelling for the "arcsinh" keyword. */
		static StringPtr ARCSINH_STR;
		/** The parser spelling for the "acosh" keyword. */
		static StringPtr ACOSH_STR;
		/** The parser spelling for the "arcosh" keyword. */
		static StringPtr ARCOSH_STR;
		/** The parser spelling for the "arccosh" keyword. */
		static StringPtr ARCCOSH_STR;
		/** The parser spelling for the "atanh" keyword. */
		static StringPtr ATANH_STR;
		/** The parser spelling for the "arctanh" keyword. */
		static StringPtr ARCTANH_STR;
		/** The parser spelling for the "atgh" keyword. */
		static StringPtr ATGH_STR;
		/** The parser spelling for the "arctgh" keyword. */
		static StringPtr ARCTGH_STR;
		/** The parser spelling for the "actanh" keyword. */
		static StringPtr ACTANH_STR;
		/** The parser spelling for the "arcctanh" keyword. */
		static StringPtr ARCCTANH_STR;
		/** The parser spelling for the "acoth" keyword. */
		static StringPtr ACOTH_STR;
		/** The parser spelling for the "arcoth" keyword. */
		static StringPtr ARCOTH_STR;
		/** The parser spelling for the "arccoth" keyword. */
		static StringPtr ARCCOTH_STR;
		/** The parser spelling for the "actgh" keyword. */
		static StringPtr ACTGH_STR;
		/** The parser spelling for the "arcctgh" keyword. */
		static StringPtr ARCCTGH_STR;
		/** The parser spelling for the "asech" keyword. */
		static StringPtr ASECH_STR;
		/** The parser spelling for the "arsech" keyword. */
		static StringPtr ARSECH_STR;
		/** The parser spelling for the "arcsech" keyword. */
		static StringPtr ARCSECH_STR;
		/** The parser spelling for the "acsch" keyword. */
		static StringPtr ACSCH_STR;
		/** The parser spelling for the "arcsch" keyword. */
		static StringPtr ARCSCH_STR;
		/** The parser spelling for the "arccsch" keyword. */
		static StringPtr ARCCSCH_STR;
		/** The parser spelling for the "acosech" keyword. */
		static StringPtr ACOSECH_STR;
		/** The parser spelling for the "arcosech" keyword. */
		static StringPtr ARCOSECH_STR;
		/** The parser spelling for the "arccosech" keyword. */
		static StringPtr ARCCOSECH_STR;
		/** The parser spelling for the "sinc" keyword. */
		static StringPtr SA_STR;
		/** The parser spelling for the "Sa" keyword. */
		static StringPtr SA1_STR;
		/** The parser spelling for the "Sinc" keyword. */
		static StringPtr SINC_STR;
		/** The parser spelling for the "Bell" keyword. */
		static StringPtr BELL_NUMBER_STR;
		/** The parser spelling for the "Luc" keyword. */
		static StringPtr LUCAS_NUMBER_STR;
		/** The parser spelling for the "Fib" keyword. */
		static StringPtr FIBONACCI_NUMBER_STR;
		/** The parser spelling for the "harm" keyword. */
		static StringPtr HARMONIC_NUMBER_STR;
		/** The parser spelling for the "ispr" keyword. */
		static StringPtr IS_PRIME_STR;
		/** The parser spelling for the "Pi" keyword. */
		static StringPtr PRIME_COUNT_STR;
		/** The parser spelling for the "Ei" keyword. */
		static StringPtr EXP_INT_STR;
		/** The parser spelling for the "li" keyword. */
		static StringPtr LOG_INT_STR;
		/** The parser spelling for the "Li" keyword. */
		static StringPtr OFF_LOG_INT_STR;
		/** The parser spelling for the "erf" keyword. */
		static StringPtr GAUSS_ERF_STR;
		/** The parser spelling for the "erfc" keyword. */
		static StringPtr GAUSS_ERFC_STR;
		/** The parser spelling for the "erfInv" keyword. */
		static StringPtr GAUSS_ERF_INV_STR;
		/** The parser spelling for the "erfcInv" keyword. */
		static StringPtr GAUSS_ERFC_INV_STR;
		/** The parser spelling for the "ulp" keyword. */
		static StringPtr ULP_STR;
		/** The parser spelling for the "isNaN" keyword. */
		static StringPtr ISNAN_STR;
		/** The parser spelling for the "ndig10" keyword. */
		static StringPtr NDIG10_STR;
		/** The parser spelling for the "nfact" keyword. */
		static StringPtr NFACT_STR;
		/** The parser spelling for the "arcsec" keyword. */
		static StringPtr ARCSEC_STR;
		/** The parser spelling for the "arccsc" keyword. */
		static StringPtr ARCCSC_STR;
		/** The parser spelling for the "Gamma" keyword. */
		static StringPtr GAMMA_STR;
		/** The parser spelling for the "LambW0" keyword. */
		static StringPtr LAMBERT_W0_STR;
		/** The parser spelling for the "LambW1" keyword. */
		static StringPtr LAMBERT_W1_STR;
		/** The parser spelling for the "sgnGamma" keyword. */
		static StringPtr SGN_GAMMA_STR;
		/** The parser spelling for the "logGamma" keyword. */
		static StringPtr LOG_GAMMA_STR;
		/** The parser spelling for the "diGamma" keyword. */
		static StringPtr DI_GAMMA_STR;
		/** The parser spelling for the "par" keyword. */
		static StringPtr PARAM_STR;
		/** The parser spelling for the "rStud" keyword. */
		static StringPtr RND_STUDENT_T_STR;
		/** The parser spelling for the "rChi2" keyword. */
		static StringPtr RND_CHI2_STR;
		/** The spelling for the "Catalan" keyword. */
		static StringPtr CATALAN_NUMBER_STR;
		/*
		 * UnaryFunction - syntax.
		 */
		/** The usage syntax displayed in help for the "sin" keyword. */
		static StringPtr SIN_SYN;
		/** The usage syntax displayed in help for the "cos" keyword. */
		static StringPtr COS_SYN;
		/** The usage syntax displayed in help for the "tan" keyword. */
		static StringPtr TAN_SYN;
		/** The usage syntax displayed in help for the "tg" keyword. */
		static StringPtr TG_SYN;
		/** The usage syntax displayed in help for the "ctan" keyword. */
		static StringPtr CTAN_SYN;
		/** The usage syntax displayed in help for the "ctg" keyword. */
		static StringPtr CTG_SYN;
		/** The usage syntax displayed in help for the "cot" keyword. */
		static StringPtr COT_SYN;
		/** The usage syntax displayed in help for the "sec" keyword. */
		static StringPtr SEC_SYN;
		/** The usage syntax displayed in help for the "cosec" keyword. */
		static StringPtr COSEC_SYN;
		/** The usage syntax displayed in help for the "csc" keyword. */
		static StringPtr CSC_SYN;
		/** The usage syntax displayed in help for the "asin" keyword. */
		static StringPtr ASIN_SYN;
		/** The usage syntax displayed in help for the "arsin" keyword. */
		static StringPtr ARSIN_SYN;
		/** The usage syntax displayed in help for the "arcsin" keyword. */
		static StringPtr ARCSIN_SYN;
		/** The usage syntax displayed in help for the "acos" keyword. */
		static StringPtr ACOS_SYN;
		/** The usage syntax displayed in help for the "arcos" keyword. */
		static StringPtr ARCOS_SYN;
		/** The usage syntax displayed in help for the "arccos" keyword. */
		static StringPtr ARCCOS_SYN;
		/** The usage syntax displayed in help for the "atan" keyword. */
		static StringPtr ATAN_SYN;
		/** The usage syntax displayed in help for the "arctan" keyword. */
		static StringPtr ARCTAN_SYN;
		/** The usage syntax displayed in help for the "atg" keyword. */
		static StringPtr ATG_SYN;
		/** The usage syntax displayed in help for the "arctg" keyword. */
		static StringPtr ARCTG_SYN;
		/** The usage syntax displayed in help for the "actan" keyword. */
		static StringPtr ACTAN_SYN;
		/** The usage syntax displayed in help for the "arcctan" keyword. */
		static StringPtr ARCCTAN_SYN;
		/** The usage syntax displayed in help for the "actg" keyword. */
		static StringPtr ACTG_SYN;
		/** The usage syntax displayed in help for the "arcctg" keyword. */
		static StringPtr ARCCTG_SYN;
		/** The usage syntax displayed in help for the "acot" keyword. */
		static StringPtr ACOT_SYN;
		/** The usage syntax displayed in help for the "arccot" keyword. */
		static StringPtr ARCCOT_SYN;
		/** The usage syntax displayed in help for the "ln" keyword. */
		static StringPtr LN_SYN;
		/** The usage syntax displayed in help for the "log2" keyword. */
		static StringPtr LOG2_SYN;
		/** The usage syntax displayed in help for the "log10" keyword. */
		static StringPtr LOG10_SYN;
		/** The usage syntax displayed in help for the "lg" keyword. */
		static StringPtr LOG10_SYN_LG;
		/** The usage syntax displayed in help for the "rad" keyword. */
		static StringPtr RAD_SYN;
		/** The usage syntax displayed in help for the "exp" keyword. */
		static StringPtr EXP_SYN;
		/** The usage syntax displayed in help for the "sqrt" keyword. */
		static StringPtr SQRT_SYN;
		/** The usage syntax displayed in help for the "sinh" keyword. */
		static StringPtr SINH_SYN;
		/** The usage syntax displayed in help for the "cosh" keyword. */
		static StringPtr COSH_SYN;
		/** The usage syntax displayed in help for the "tanh" keyword. */
		static StringPtr TANH_SYN;
		/** The usage syntax displayed in help for the "tgh" keyword. */
		static StringPtr TGH_SYN;
		/** The usage syntax displayed in help for the "ctanh" keyword. */
		static StringPtr CTANH_SYN;
		/** The usage syntax displayed in help for the "coth" keyword. */
		static StringPtr COTH_SYN;
		/** The usage syntax displayed in help for the "ctgh" keyword. */
		static StringPtr CTGH_SYN;
		/** The usage syntax displayed in help for the "sech" keyword. */
		static StringPtr SECH_SYN;
		/** The usage syntax displayed in help for the "csch" keyword. */
		static StringPtr CSCH_SYN;
		/** The usage syntax displayed in help for the "cosech" keyword. */
		static StringPtr COSECH_SYN;
		/** The usage syntax displayed in help for the "deg" keyword. */
		static StringPtr DEG_SYN;
		/** The usage syntax displayed in help for the "abs" keyword. */
		static StringPtr ABS_SYN;
		/** The usage syntax displayed in help for the "sgn" keyword. */
		static StringPtr SGN_SYN;
		/** The usage syntax displayed in help for the "floor" keyword. */
		static StringPtr FLOOR_SYN;
		/** The usage syntax displayed in help for the "ceil" keyword. */
		static StringPtr CEIL_SYN;
		/** The usage syntax displayed in help for the "not" keyword. */
		static StringPtr NOT_SYN;
		/** The usage syntax displayed in help for the "asinh" keyword. */
		static StringPtr ASINH_SYN;
		/** The usage syntax displayed in help for the "arsinh" keyword. */
		static StringPtr ARSINH_SYN;
		/** The usage syntax displayed in help for the "arcsinh" keyword. */
		static StringPtr ARCSINH_SYN;
		/** The usage syntax displayed in help for the "acosh" keyword. */
		static StringPtr ACOSH_SYN;
		/** The usage syntax displayed in help for the "arcosh" keyword. */
		static StringPtr ARCOSH_SYN;
		/** The usage syntax displayed in help for the "arccosh" keyword. */
		static StringPtr ARCCOSH_SYN;
		/** The usage syntax displayed in help for the "atanh" keyword. */
		static StringPtr ATANH_SYN;
		/** The usage syntax displayed in help for the "arctanh" keyword. */
		static StringPtr ARCTANH_SYN;
		/** The usage syntax displayed in help for the "atgh" keyword. */
		static StringPtr ATGH_SYN;
		/** The usage syntax displayed in help for the "arctgh" keyword. */
		static StringPtr ARCTGH_SYN;
		/** The usage syntax displayed in help for the "actanh" keyword. */
		static StringPtr ACTANH_SYN;
		/** The usage syntax displayed in help for the "arcctanh" keyword. */
		static StringPtr ARCCTANH_SYN;
		/** The usage syntax displayed in help for the "acoth" keyword. */
		static StringPtr ACOTH_SYN;
		/** The usage syntax displayed in help for the "arcoth" keyword. */
		static StringPtr ARCOTH_SYN;
		/** The usage syntax displayed in help for the "arccoth" keyword. */
		static StringPtr ARCCOTH_SYN;
		/** The usage syntax displayed in help for the "actgh" keyword. */
		static StringPtr ACTGH_SYN;
		/** The usage syntax displayed in help for the "arcctgh" keyword. */
		static StringPtr ARCCTGH_SYN;
		/** The usage syntax displayed in help for the "asech" keyword. */
		static StringPtr ASECH_SYN;
		/** The usage syntax displayed in help for the "arsech" keyword. */
		static StringPtr ARSECH_SYN;
		/** The usage syntax displayed in help for the "arcsech" keyword. */
		static StringPtr ARCSECH_SYN;
		/** The usage syntax displayed in help for the "acsch" keyword. */
		static StringPtr ACSCH_SYN;
		/** The usage syntax displayed in help for the "arcsch" keyword. */
		static StringPtr ARCSCH_SYN;
		/** The usage syntax displayed in help for the "arccsch" keyword. */
		static StringPtr ARCCSCH_SYN;
		/** The usage syntax displayed in help for the "acosech" keyword. */
		static StringPtr ACOSECH_SYN;
		/** The usage syntax displayed in help for the "arcosech" keyword. */
		static StringPtr ARCOSECH_SYN;
		/** The usage syntax displayed in help for the "arccosech" keyword. */
		static StringPtr ARCCOSECH_SYN;
		/** The usage syntax displayed in help for the "sinc" keyword. */
		static StringPtr SA_SYN;
		/** The usage syntax displayed in help for the "Sa" keyword. */
		static StringPtr SA1_SYN;
		/** The usage syntax displayed in help for the "Sinc" keyword. */
		static StringPtr SINC_SYN;
		/** The usage syntax displayed in help for the "Bell" keyword. */
		static StringPtr BELL_NUMBER_SYN;
		/** The usage syntax displayed in help for the "Luc" keyword. */
		static StringPtr LUCAS_NUMBER_SYN;
		/** The usage syntax displayed in help for the "Fib" keyword. */
		static StringPtr FIBONACCI_NUMBER_SYN;
		/** The usage syntax displayed in help for the "harm" keyword. */
		static StringPtr HARMONIC_NUMBER_SYN;
		/** The usage syntax displayed in help for the "ispr" keyword. */
		static StringPtr IS_PRIME_SYN;
		/** The usage syntax displayed in help for the "Pi" keyword. */
		static StringPtr PRIME_COUNT_SYN;
		/** The usage syntax displayed in help for the "Ei" keyword. */
		static StringPtr EXP_INT_SYN;
		/** The usage syntax displayed in help for the "li" keyword. */
		static StringPtr LOG_INT_SYN;
		/** The usage syntax displayed in help for the "Li" keyword. */
		static StringPtr OFF_LOG_INT_SYN;
		/** The usage syntax displayed in help for the "erf" keyword. */
		static StringPtr GAUSS_ERF_SYN;
		/** The usage syntax displayed in help for the "erfc" keyword. */
		static StringPtr GAUSS_ERFC_SYN;
		/** The usage syntax displayed in help for the "erfInv" keyword. */
		static StringPtr GAUSS_ERF_INV_SYN;
		/** The usage syntax displayed in help for the "erfcInv" keyword. */
		static StringPtr GAUSS_ERFC_INV_SYN;
		/** The usage syntax displayed in help for the "ulp" keyword. */
		static StringPtr ULP_SYN;
		/** The usage syntax displayed in help for the "isNaN" keyword. */
		static StringPtr ISNAN_SYN;
		/** The usage syntax displayed in help for the "ndig10" keyword. */
		static StringPtr NDIG10_SYN;
		/** The usage syntax displayed in help for the "nfact" keyword. */
		static StringPtr NFACT_SYN;
		/** The usage syntax displayed in help for the "arcsec" keyword. */
		static StringPtr ARCSEC_SYN;
		/** The usage syntax displayed in help for the "arccsc" keyword. */
		static StringPtr ARCCSC_SYN;
		/** The usage syntax displayed in help for the "Gamma" keyword. */
		static StringPtr GAMMA_SYN;
		/** The usage syntax displayed in help for the "LambW0" keyword. */
		static StringPtr LAMBERT_W0_SYN;
		/** The usage syntax displayed in help for the "LambW1" keyword. */
		static StringPtr LAMBERT_W1_SYN;
		/** The usage syntax displayed in help for the "sgnGamma" keyword. */
		static StringPtr SGN_GAMMA_SYN;
		/** The usage syntax displayed in help for the "logGamma" keyword. */
		static StringPtr LOG_GAMMA_SYN;
		/** The usage syntax displayed in help for the "diGamma" keyword. */
		static StringPtr DI_GAMMA_SYN;
		/** The usage syntax displayed in help for the "par" keyword. */
		static StringPtr PARAM_SYN;
		/** The usage syntax displayed in help for the "rStud" keyword. */
		static StringPtr RND_STUDENT_T_SYN;
		/** The usage syntax displayed in help for the "rChi2" keyword. */
		static StringPtr RND_CHI2_SYN;
		/** The help syntax for the "Catalan" keyword. */
		static StringPtr CATALAN_NUMBER_SYN;
		/*
		 * UnaryFunction - tokens description.
		 */
		/** The localized description displayed in help for the "sin" keyword. */
		static StringPtr SIN_DESC;
		/** The localized description displayed in help for the "cos" keyword. */
		static StringPtr COS_DESC;
		/** The localized description displayed in help for the "tan" keyword. */
		static StringPtr TAN_DESC;
		/** The localized description displayed in help for the "ctan" keyword. */
		static StringPtr CTAN_DESC;
		/** The localized description displayed in help for the "sec" keyword. */
		static StringPtr SEC_DESC;
		/** The localized description displayed in help for the "cosec" keyword. */
		static StringPtr COSEC_DESC;
		/** The localized description displayed in help for the "asin" keyword. */
		static StringPtr ASIN_DESC;
		/** The localized description displayed in help for the "acos" keyword. */
		static StringPtr ACOS_DESC;
		/** The localized description displayed in help for the "atan" keyword. */
		static StringPtr ATAN_DESC;
		/** The localized description displayed in help for the "actan" keyword. */
		static StringPtr ACTAN_DESC;
		/** The localized description displayed in help for the "ln" keyword. */
		static StringPtr LN_DESC;
		/** The localized description displayed in help for the "log2" keyword. */
		static StringPtr LOG2_DESC;
		/** The localized description displayed in help for the "log10" keyword. */
		static StringPtr LOG10_DESC;
		/** The localized description displayed in help for the "rad" keyword. */
		static StringPtr RAD_DESC;
		/** The localized description displayed in help for the "exp" keyword. */
		static StringPtr EXP_DESC;
		/** The localized description displayed in help for the "sqrt" keyword. */
		static StringPtr SQRT_DESC;
		/** The localized description displayed in help for the "sinh" keyword. */
		static StringPtr SINH_DESC;
		/** The localized description displayed in help for the "cosh" keyword. */
		static StringPtr COSH_DESC;
		/** The localized description displayed in help for the "tanh" keyword. */
		static StringPtr TANH_DESC;
		/** The localized description displayed in help for the "coth" keyword. */
		static StringPtr COTH_DESC;
		/** The localized description displayed in help for the "sech" keyword. */
		static StringPtr SECH_DESC;
		/** The localized description displayed in help for the "csch" keyword. */
		static StringPtr CSCH_DESC;
		/** The localized description displayed in help for the "deg" keyword. */
		static StringPtr DEG_DESC;
		/** The localized description displayed in help for the "abs" keyword. */
		static StringPtr ABS_DESC;
		/** The localized description displayed in help for the "sgn" keyword. */
		static StringPtr SGN_DESC;
		/** The localized description displayed in help for the "floor" keyword. */
		static StringPtr FLOOR_DESC;
		/** The localized description displayed in help for the "ceil" keyword. */
		static StringPtr CEIL_DESC;
		/** The localized description displayed in help for the "not" keyword. */
		static StringPtr NOT_DESC;
		/** The localized description displayed in help for the "arsinh" keyword. */
		static StringPtr ARSINH_DESC;
		/** The localized description displayed in help for the "arcosh" keyword. */
		static StringPtr ARCOSH_DESC;
		/** The localized description displayed in help for the artanh keyword. */
		static StringPtr ARTANH_DESC;
		/** The localized description displayed in help for the "arcoth" keyword. */
		static StringPtr ARCOTH_DESC;
		/** The localized description displayed in help for the "arsech" keyword. */
		static StringPtr ARSECH_DESC;
		/** The localized description displayed in help for the "arcsch" keyword. */
		static StringPtr ARCSCH_DESC;
		/** The localized description displayed in help for the "sinc" keyword. */
		static StringPtr SA_DESC;
		/** The localized description displayed in help for the "Sinc" keyword. */
		static StringPtr SINC_DESC;
		/** The localized description displayed in help for the "Bell" keyword. */
		static StringPtr BELL_NUMBER_DESC;
		/** The localized description displayed in help for the "Luc" keyword. */
		static StringPtr LUCAS_NUMBER_DESC;
		/** The localized description displayed in help for the "Fib" keyword. */
		static StringPtr FIBONACCI_NUMBER_DESC;
		/** The localized description displayed in help for the "harm" keyword. */
		static StringPtr HARMONIC_NUMBER_DESC;
		/** The localized description displayed in help for the "ispr" keyword. */
		static StringPtr IS_PRIME_DESC;
		/** The localized description displayed in help for the "Pi" keyword. */
		static StringPtr PRIME_COUNT_DESC;
		/** The localized description displayed in help for the "Ei" keyword. */
		static StringPtr EXP_INT_DESC;
		/** The localized description displayed in help for the "li" keyword. */
		static StringPtr LOG_INT_DESC;
		/** The localized description displayed in help for the "Li" keyword. */
		static StringPtr OFF_LOG_INT_DESC;
		/** The localized description displayed in help for the "erf" keyword. */
		static StringPtr GAUSS_ERF_DESC;
		/** The localized description displayed in help for the "erfc" keyword. */
		static StringPtr GAUSS_ERFC_DESC;
		/** The localized description displayed in help for the "erfInv" keyword. */
		static StringPtr GAUSS_ERF_INV_DESC;
		/** The localized description displayed in help for the "erfcInv" keyword. */
		static StringPtr GAUSS_ERFC_INV_DESC;
		/** The localized description displayed in help for the "ulp" keyword. */
		static StringPtr ULP_DESC;
		/** The localized description displayed in help for the "isNaN" keyword. */
		static StringPtr ISNAN_DESC;
		/** The localized description displayed in help for the "ndig10" keyword. */
		static StringPtr NDIG10_DESC;
		/** The localized description displayed in help for the "nfact" keyword. */
		static StringPtr NFACT_DESC;
		/** The localized description displayed in help for the "arcsec" keyword. */
		static StringPtr ARCSEC_DESC;
		/** The localized description displayed in help for the "arccsc" keyword. */
		static StringPtr ARCCSC_DESC;
		/** The localized description displayed in help for the "Gamma" keyword. */
		static StringPtr GAMMA_DESC;
		/** The localized description displayed in help for the "LambW0" keyword. */
		static StringPtr LAMBERT_W0_DESC;
		/** The localized description displayed in help for the "LambW1" keyword. */
		static StringPtr LAMBERT_W1_DESC;
		/** The localized description displayed in help for the "sgnGamma" keyword. */
		static StringPtr SGN_GAMMA_DESC;
		/** The localized description displayed in help for the "logGamma" keyword. */
		static StringPtr LOG_GAMMA_DESC;
		/** The localized description displayed in help for the "diGamma" keyword. */
		static StringPtr DI_GAMMA_DESC;
		/** The localized description displayed in help for the "par" keyword. */
		static StringPtr PARAM_DESC;
		/** The localized description displayed in help for the "rStud" keyword. */
		static StringPtr RND_STUDENT_T_DESC;
		/** The localized description displayed in help for the "rChi2" keyword. */
		static StringPtr RND_CHI2_DESC;
		/** The localized description for the "Catalan" keyword. */
		static StringPtr CATALAN_NUMBER_DESC;
		/*
		 * UnaryFunction - tokens description.
		 */
		/** The version in which the "sin" keyword was introduced. */
		static StringPtr SIN_SINCE;
		/** The version in which the "cos" keyword was introduced. */
		static StringPtr COS_SINCE;
		/** The version in which the "tan" keyword was introduced. */
		static StringPtr TAN_SINCE;
		/** The version in which the "ctan" keyword was introduced. */
		static StringPtr CTAN_SINCE;
		/** The version in which the "sec" keyword was introduced. */
		static StringPtr SEC_SINCE;
		/** The version in which the "cosec" keyword was introduced. */
		static StringPtr COSEC_SINCE;
		/** The version in which the "asin" keyword was introduced. */
		static StringPtr ASIN_SINCE;
		/** The version in which the "acos" keyword was introduced. */
		static StringPtr ACOS_SINCE;
		/** The version in which the "atan" keyword was introduced. */
		static StringPtr ATAN_SINCE;
		/** The version in which the "actan" keyword was introduced. */
		static StringPtr ACTAN_SINCE;
		/** The version in which the "ln" keyword was introduced. */
		static StringPtr LN_SINCE;
		/** The version in which the "log2" keyword was introduced. */
		static StringPtr LOG2_SINCE;
		/** The version in which the "log10" keyword was introduced. */
		static StringPtr LOG10_SINCE;
		/** The version in which the "lg" keyword was introduced. */
		static StringPtr LOG10_SINCE_LG;
		/** The version in which the "rad" keyword was introduced. */
		static StringPtr RAD_SINCE;
		/** The version in which the "exp" keyword was introduced. */
		static StringPtr EXP_SINCE;
		/** The version in which the "sqrt" keyword was introduced. */
		static StringPtr SQRT_SINCE;
		/** The version in which the "sinh" keyword was introduced. */
		static StringPtr SINH_SINCE;
		/** The version in which the "cosh" keyword was introduced. */
		static StringPtr COSH_SINCE;
		/** The version in which the "tanh" keyword was introduced. */
		static StringPtr TANH_SINCE;
		/** The version in which the "coth" keyword was introduced. */
		static StringPtr COTH_SINCE;
		/** The version in which the "sech" keyword was introduced. */
		static StringPtr SECH_SINCE;
		/** The version in which the "csch" keyword was introduced. */
		static StringPtr CSCH_SINCE;
		/** The version in which the "deg" keyword was introduced. */
		static StringPtr DEG_SINCE;
		/** The version in which the "abs" keyword was introduced. */
		static StringPtr ABS_SINCE;
		/** The version in which the "sgn" keyword was introduced. */
		static StringPtr SGN_SINCE;
		/** The version in which the "floor" keyword was introduced. */
		static StringPtr FLOOR_SINCE;
		/** The version in which the "ceil" keyword was introduced. */
		static StringPtr CEIL_SINCE;
		/** The version in which the "not" keyword was introduced. */
		static StringPtr NOT_SINCE;
		/** The version in which the "arsinh" keyword was introduced. */
		static StringPtr ARSINH_SINCE;
		/** The version in which the "arcosh" keyword was introduced. */
		static StringPtr ARCOSH_SINCE;
		/** The version in which the artanh keyword was introduced. */
		static StringPtr ARTANH_SINCE;
		/** The version in which the "arcoth" keyword was introduced. */
		static StringPtr ARCOTH_SINCE;
		/** The version in which the "arsech" keyword was introduced. */
		static StringPtr ARSECH_SINCE;
		/** The version in which the "arcsch" keyword was introduced. */
		static StringPtr ARCSCH_SINCE;
		/** The version in which the "sinc" keyword was introduced. */
		static StringPtr SA_SINCE;
		/** The version in which the "Sinc" keyword was introduced. */
		static StringPtr SINC_SINCE;
		/** The version in which the "Bell" keyword was introduced. */
		static StringPtr BELL_NUMBER_SINCE;
		/** The version in which the "Luc" keyword was introduced. */
		static StringPtr LUCAS_NUMBER_SINCE;
		/** The version in which the "Fib" keyword was introduced. */
		static StringPtr FIBONACCI_NUMBER_SINCE;
		/** The version in which the "harm" keyword was introduced. */
		static StringPtr HARMONIC_NUMBER_SINCE;
		/** The version in which the "ispr" keyword was introduced. */
		static StringPtr IS_PRIME_SINCE;
		/** The version in which the "Pi" keyword was introduced. */
		static StringPtr PRIME_COUNT_SINCE;
		/** The version in which the "Ei" keyword was introduced. */
		static StringPtr EXP_INT_SINCE;
		/** The version in which the "li" keyword was introduced. */
		static StringPtr LOG_INT_SINCE;
		/** The version in which the "Li" keyword was introduced. */
		static StringPtr OFF_LOG_INT_SINCE;
		/** The version in which the "erf" keyword was introduced. */
		static StringPtr GAUSS_ERF_SINCE;
		/** The version in which the "erfc" keyword was introduced. */
		static StringPtr GAUSS_ERFC_SINCE;
		/** The version in which the "erfInv" keyword was introduced. */
		static StringPtr GAUSS_ERF_INV_SINCE;
		/** The version in which the "erfcInv" keyword was introduced. */
		static StringPtr GAUSS_ERFC_INV_SINCE;
		/** The version in which the "ulp" keyword was introduced. */
		static StringPtr ULP_SINCE;
		/** The version in which the "isNaN" keyword was introduced. */
		static StringPtr ISNAN_SINCE;
		/** The version in which the "ndig10" keyword was introduced. */
		static StringPtr NDIG10_SINCE;
		/** The version in which the "nfact" keyword was introduced. */
		static StringPtr NFACT_SINCE;
		/** The version in which the "arcsec" keyword was introduced. */
		static StringPtr ARCSEC_SINCE;
		/** The version in which the "arccsc" keyword was introduced. */
		static StringPtr ARCCSC_SINCE;
		/** The version in which the "Gamma" keyword was introduced. */
		static StringPtr GAMMA_SINCE;
		/** The version in which the "LambW0" keyword was introduced. */
		static StringPtr LAMBERT_W0_SINCE;
		/** The version in which the "LambW1" keyword was introduced. */
		static StringPtr LAMBERT_W1_SINCE;
		/** The version in which the "sgnGamma" keyword was introduced. */
		static StringPtr SGN_GAMMA_SINCE;
		/** The version in which the "logGamma" keyword was introduced. */
		static StringPtr LOG_GAMMA_SINCE;
		/** The version in which the "diGamma" keyword was introduced. */
		static StringPtr DI_GAMMA_SINCE;
		/** The version in which the "par" keyword was introduced. */
		static StringPtr PARAM_SINCE;
		/** The version in which the "rStud" keyword was introduced. */
		static StringPtr RND_STUDENT_T_SINCE;
		/** The version in which the "rChi2" keyword was introduced. */
		static StringPtr RND_CHI2_SINCE;
		/** The first version for the "Catalan" keyword. */
		static StringPtr CATALAN_NUMBER_SINCE;

		STATIC_VARS_INITI_H;

	};
} // namespace org::mariuszgromada::math::mxparser::parsertokens

#endif // ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_FUNCTION1ARG_H