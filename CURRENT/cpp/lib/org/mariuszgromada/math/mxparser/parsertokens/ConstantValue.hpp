/*
 * @(#)ConstantValue.hpp        6.1.0    2024-10-06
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

#ifndef ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_CONSTANTVALUE_H
#define ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_CONSTANTVALUE_H

#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesStd.hpp"

namespace org::mariuszgromada::math::mxparser::parsertokens {

	class API_VISIBLE ConstantValue {
	public:
		ConstantValue() = delete;

		/** The identifier of this token family. */
		static constexpr int TYPE_ID = 9;
		/** The localized name of this token family. */
		static StringPtr TYPE_DESC ;

		/* Math Constants */
		/** The token identifier for the "pi" keyword. */
		static constexpr int PI_ID = 1;
		/** The token identifier for the "e" keyword. */
		static constexpr int EULER_ID = 2;
		/** The token identifier for the "[gam]" keyword. */
		static constexpr int EULER_MASCHERONI_ID = 3;
		/** The token identifier for the "[phi]" keyword. */
		static constexpr int GOLDEN_RATIO_ID = 4;
		/** The token identifier for the "[PN]" keyword. */
		static constexpr int PLASTIC_ID = 5;
		/** The token identifier for the "[B*]" keyword. */
		static constexpr int EMBREE_TREFETHEN_ID = 6;
		/** The token identifier for the "[F'd]" keyword. */
		static constexpr int FEIGENBAUM_DELTA_ID = 7;
		/** The token identifier for the "[F'a]" keyword. */
		static constexpr int FEIGENBAUM_ALPHA_ID = 8;
		/** The token identifier for the "[C2]" keyword. */
		static constexpr int TWIN_PRIME_ID = 9;
		/** The token identifier for the "[M1]" keyword. */
		static constexpr int MEISSEL_MERTEENS_ID = 10;
		/** The token identifier for the "[B2]" keyword. */
		static constexpr int BRAUN_TWIN_PRIME_ID = 11;
		/** The token identifier for the "[B4]" keyword. */
		static constexpr int BRAUN_PRIME_QUADR_ID = 12;
		/** The token identifier for the "[BN'L]" keyword. */
		static constexpr int BRUIJN_NEWMAN_ID = 13;
		/** The token identifier for the "[Kat]" keyword. */
		static constexpr int CATALAN_ID = 14;
		/** The token identifier for the "[K*]" keyword. */
		static constexpr int LANDAU_RAMANUJAN_ID = 15;
		/** The token identifier for the "[K.]" keyword. */
		static constexpr int VISWANATH_ID = 16;
		/** The token identifier for the "[B'L]" keyword. */
		static constexpr int LEGENDRE_ID = 17;
		/** The token identifier for the "[RS'm]" keyword. */
		static constexpr int RAMANUJAN_SOLDNER_ID = 18;
		/** The token identifier for the "[EB'e]" keyword. */
		static constexpr int ERDOS_BORWEIN_ID = 19;
		/** The token identifier for the "[Bern]" keyword. */
		static constexpr int BERNSTEIN_ID = 20;
		/** The token identifier for the "[GKW'l]" keyword. */
		static constexpr int GAUSS_KUZMIN_WIRSING_ID = 21;
		/** The token identifier for the "[HSM's]" keyword. */
		static constexpr int HAFNER_SARNAK_MCCURLEY_ID = 22;
		/** The token identifier for the "[lm]" keyword. */
		static constexpr int GOLOMB_DICKMAN_ID = 23;
		/** The token identifier for the "[Cah]" keyword. */
		static constexpr int CAHEN_ID = 24;
		/** The token identifier for the "[Ll]" keyword. */
		static constexpr int LAPLACE_LIMIT_ID = 25;
		/** The token identifier for the "[AG]" keyword. */
		static constexpr int ALLADI_GRINSTEAD_ID = 26;
		/** The token identifier for the "[L*]" keyword. */
		static constexpr int LENGYEL_ID = 27;
		/** The token identifier for the "[L.]" keyword. */
		static constexpr int LEVY_ID = 28;
		/** The token identifier for the "[Dz3]" keyword. */
		static constexpr int APERY_ID = 29;
		/** The token identifier for the "[A3n]" keyword. */
		static constexpr int MILLS_ID = 30;
		/** The token identifier for the "[Bh]" keyword. */
		static constexpr int BACKHOUSE_ID = 31;
		/** The token identifier for the "[Pt]" keyword. */
		static constexpr int PORTER_ID = 32;
		/** The token identifier for the "[L2]" keyword. */
		static constexpr int LIEB_QUARE_ICE_ID = 33;
		/** The token identifier for the "[Nv]" keyword. */
		static constexpr int NIVEN_ID = 34;
		/** The token identifier for the "[Ks]" keyword. */
		static constexpr int SIERPINSKI_ID = 35;
		/** The token identifier for the "[Kh]" keyword. */
		static constexpr int KHINCHIN_ID = 36;
		/** The token identifier for the "[FR]" keyword. */
		static constexpr int FRANSEN_ROBINSON_ID = 37;
		/** The token identifier for the "[La]" keyword. */
		static constexpr int LANDAU_ID = 38;
		/** The token identifier for the "[P2]" keyword. */
		static constexpr int PARABOLIC_ID = 39;
		/** The token identifier for the "[Om]" keyword. */
		static constexpr int OMEGA_ID = 40;
		/** The token identifier for the "[MRB]" keyword. */
		static constexpr int MRB_ID = 41;
		/** The token identifier for the "[li2]" keyword. */
		static constexpr int LI2_ID = 42;
		/** The token identifier for the "[EG]" keyword. */
		static constexpr int GOMPERTZ_ID = 43;
		/* Physical Constants */
		/** The token identifier for the "[c]" keyword. */
		static constexpr int LIGHT_SPEED_ID = 101;
		/** The token identifier for the "[G.]" keyword. */
		static constexpr int GRAVITATIONAL_CONSTANT_ID = 102;
		/** The token identifier for the "[g]" keyword. */
		static constexpr int GRAVIT_ACC_EARTH_ID = 103;
		/** The token identifier for the "[hP]" keyword. */
		static constexpr int PLANCK_CONSTANT_ID = 104;
		/** The token identifier for the "[h-]" keyword. */
		static constexpr int PLANCK_CONSTANT_REDUCED_ID = 105;
		/** The token identifier for the "[lP]" keyword. */
		static constexpr int PLANCK_LENGTH_ID = 106;
		/** The token identifier for the "[mP]" keyword. */
		static constexpr int PLANCK_MASS_ID = 107;
		/** The token identifier for the "[tP]" keyword. */
		static constexpr int PLANCK_TIME_ID = 108;
		/* Astronomical Constants */
		/** The token identifier for the "[ly]" keyword. */
		static constexpr int LIGHT_YEAR_ID = 201;
		/** The token identifier for the "[au]" keyword. */
		static constexpr int ASTRONOMICAL_UNIT_ID = 202;
		/** The token identifier for the "[pc]" keyword. */
		static constexpr int PARSEC_ID = 203;
		/** The token identifier for the "[kpc]" keyword. */
		static constexpr int KILOPARSEC_ID = 204;
		/** The token identifier for the "[Earth-R-eq]" keyword. */
		static constexpr int EARTH_RADIUS_EQUATORIAL_ID = 205;
		/** The token identifier for the "[Earth-R-po]" keyword. */
		static constexpr int EARTH_RADIUS_POLAR_ID = 206;
		/** The token identifier for the "[Earth-R]" keyword. */
		static constexpr int EARTH_RADIUS_MEAN_ID = 207;
		/** The token identifier for the "[Earth-M]" keyword. */
		static constexpr int EARTH_MASS_ID = 208;
		/** The token identifier for the "[Earth-D]" keyword. */
		static constexpr int EARTH_SEMI_MAJOR_AXIS_ID = 209;
		/** The token identifier for the "[Moon-R]" keyword. */
		static constexpr int MOON_RADIUS_MEAN_ID = 210;
		/** The token identifier for the "[Moon-M]" keyword. */
		static constexpr int MOON_MASS_ID = 211;
		/** The token identifier for the "[Moon-D]" keyword. */
		static constexpr int MONN_SEMI_MAJOR_AXIS_ID = 212;
		/** The token identifier for the "[Solar-R]" keyword. */
		static constexpr int SOLAR_RADIUS_ID = 213;
		/** The token identifier for the "[Solar-M]" keyword. */
		static constexpr int SOLAR_MASS_ID = 214;
		/** The token identifier for the "[Mercury-R]" keyword. */
		static constexpr int MERCURY_RADIUS_MEAN_ID = 215;
		/** The token identifier for the "[Mercury-M]" keyword. */
		static constexpr int MERCURY_MASS_ID = 216;
		/** The token identifier for the "[Mercury-D]" keyword. */
		static constexpr int MERCURY_SEMI_MAJOR_AXIS_ID = 217;
		/** The token identifier for the "[Venus-R]" keyword. */
		static constexpr int VENUS_RADIUS_MEAN_ID = 218;
		/** The token identifier for the "[Venus-M]" keyword. */
		static constexpr int VENUS_MASS_ID = 219;
		/** The token identifier for the "[Venus-D]" keyword. */
		static constexpr int VENUS_SEMI_MAJOR_AXIS_ID = 220;
		/** The token identifier for the "[Mars-R]" keyword. */
		static constexpr int MARS_RADIUS_MEAN_ID = 221;
		/** The token identifier for the "[Mars-M]" keyword. */
		static constexpr int MARS_MASS_ID = 222;
		/** The token identifier for the "[Mars-D]" keyword. */
		static constexpr int MARS_SEMI_MAJOR_AXIS_ID = 223;
		/** The token identifier for the "[Jupiter-R]" keyword. */
		static constexpr int JUPITER_RADIUS_MEAN_ID = 224;
		/** The token identifier for the "[Jupiter-M]" keyword. */
		static constexpr int JUPITER_MASS_ID = 225;
		/** The token identifier for the "[Jupiter-D]" keyword. */
		static constexpr int JUPITER_SEMI_MAJOR_AXIS_ID = 226;
		/** The token identifier for the "[Saturn-R]" keyword. */
		static constexpr int SATURN_RADIUS_MEAN_ID = 227;
		/** The token identifier for the "[Saturn-M]" keyword. */
		static constexpr int SATURN_MASS_ID = 228;
		/** The token identifier for the "[Saturn-D]" keyword. */
		static constexpr int SATURN_SEMI_MAJOR_AXIS_ID = 229;
		/** The token identifier for the "[Uranus-R]" keyword. */
		static constexpr int URANUS_RADIUS_MEAN_ID = 230;
		/** The token identifier for the "[Uranus-M]" keyword. */
		static constexpr int URANUS_MASS_ID = 231;
		/** The token identifier for the "[Uranus-D]" keyword. */
		static constexpr int URANUS_SEMI_MAJOR_AXIS_ID = 232;
		/** The token identifier for the "[Neptune-R]" keyword. */
		static constexpr int NEPTUNE_RADIUS_MEAN_ID = 233;
		/** The token identifier for the "[Neptune-M]" keyword. */
		static constexpr int NEPTUNE_MASS_ID = 234;
		/** The token identifier for the "[Neptune-D]" keyword. */
		static constexpr int NEPTUNE_SEMI_MAJOR_AXIS_ID = 235;
		/* boolean values */
		/** The token identifier for the "[true]" keyword. */
		static constexpr int TRUE_ID = 301;
		/** The token identifier for the "[false]" keyword. */
		static constexpr int FALSE_ID = 302;
		/* automatic values */
		/** The token identifier for the "[npar]" keyword. */
		static constexpr int NPAR_ID = 303;
		/* other values */
		/** The token identifier for the "[NaN]" keyword. */
		static constexpr int NAN_ID = 999;
		/** The token identifier for the not-a-number constant. */
		static constexpr int NaN = -1;

		/*
		 * ConstantValue - tokens key words.
		 */
		/** The parser spelling for the "pi" keyword. */
		static StringPtr PI_STR ;
		/** The parser spelling for the "π" keyword. */
		static StringPtr PI_STR_UNI_1 ;
		/** The parser spelling for the "ℼ" keyword. */
		static StringPtr PI_STR_UNI_2 ;
		/** The parser spelling for the "e" keyword. */
		static StringPtr EULER_STR ;
		/** The parser spelling for the "ℯ" keyword. */
		static StringPtr EULER_STR_UNI_1 ;
		/** The parser spelling for the "ⅇ" keyword. */
		static StringPtr EULER_STR_UNI_2 ;
		/** The parser spelling for the "[gam]" keyword. */
		static StringPtr EULER_MASCHERONI_STR ;
		/** The parser spelling for the "[phi]" keyword. */
		static StringPtr GOLDEN_RATIO_STR ;
		/** The parser spelling for the "[PN]" keyword. */
		static StringPtr PLASTIC_STR ;
		/** The parser spelling for the "[B*]" keyword. */
		static StringPtr EMBREE_TREFETHEN_STR ;
		/** The parser spelling for the "[F'd]" keyword. */
		static StringPtr FEIGENBAUM_DELTA_STR ;
		/** The parser spelling for the "[F'a]" keyword. */
		static StringPtr FEIGENBAUM_ALPHA_STR ;
		/** The parser spelling for the "[C2]" keyword. */
		static StringPtr TWIN_PRIME_STR ;
		/** The parser spelling for the "[M1]" keyword. */
		static StringPtr MEISSEL_MERTEENS_STR ;
		/** The parser spelling for the "[B2]" keyword. */
		static StringPtr BRAUN_TWIN_PRIME_STR ;
		/** The parser spelling for the "[B4]" keyword. */
		static StringPtr BRAUN_PRIME_QUADR_STR ;
		/** The parser spelling for the "[BN'L]" keyword. */
		static StringPtr BRUIJN_NEWMAN_STR ;
		/** The parser spelling for the "[Kat]" keyword. */
		static StringPtr CATALAN_STR ;
		/** The parser spelling for the "[K*]" keyword. */
		static StringPtr LANDAU_RAMANUJAN_STR ;
		/** The parser spelling for the "[K.]" keyword. */
		static StringPtr VISWANATH_STR ;
		/** The parser spelling for the "[B'L]" keyword. */
		static StringPtr LEGENDRE_STR ;
		/** The parser spelling for the "[RS'm]" keyword. */
		static StringPtr RAMANUJAN_SOLDNER_STR ;
		/** The parser spelling for the "[EB'e]" keyword. */
		static StringPtr ERDOS_BORWEIN_STR ;
		/** The parser spelling for the "[Bern]" keyword. */
		static StringPtr BERNSTEIN_STR ;
		/** The parser spelling for the "[GKW'l]" keyword. */
		static StringPtr GAUSS_KUZMIN_WIRSING_STR ;
		/** The parser spelling for the "[HSM's]" keyword. */
		static StringPtr HAFNER_SARNAK_MCCURLEY_STR ;
		/** The parser spelling for the "[lm]" keyword. */
		static StringPtr GOLOMB_DICKMAN_STR ;
		/** The parser spelling for the "[Cah]" keyword. */
		static StringPtr CAHEN_STR ;
		/** The parser spelling for the "[Ll]" keyword. */
		static StringPtr LAPLACE_LIMIT_STR ;
		/** The parser spelling for the "[AG]" keyword. */
		static StringPtr ALLADI_GRINSTEAD_STR ;
		/** The parser spelling for the "[L*]" keyword. */
		static StringPtr LENGYEL_STR ;
		/** The parser spelling for the "[L.]" keyword. */
		static StringPtr LEVY_STR ;
		/** The parser spelling for the "[Dz3]" keyword. */
		static StringPtr APERY_STR ;
		/** The parser spelling for the "[A3n]" keyword. */
		static StringPtr MILLS_STR ;
		/** The parser spelling for the "[Bh]" keyword. */
		static StringPtr BACKHOUSE_STR ;
		/** The parser spelling for the "[Pt]" keyword. */
		static StringPtr PORTER_STR ;
		/** The parser spelling for the "[L2]" keyword. */
		static StringPtr LIEB_QUARE_ICE_STR ;
		/** The parser spelling for the "[Nv]" keyword. */
		static StringPtr NIVEN_STR ;
		/** The parser spelling for the "[Ks]" keyword. */
		static StringPtr SIERPINSKI_STR ;
		/** The parser spelling for the "[Kh]" keyword. */
		static StringPtr KHINCHIN_STR ;
		/** The parser spelling for the "[FR]" keyword. */
		static StringPtr FRANSEN_ROBINSON_STR ;
		/** The parser spelling for the "[La]" keyword. */
		static StringPtr LANDAU_STR ;
		/** The parser spelling for the "[P2]" keyword. */
		static StringPtr PARABOLIC_STR ;
		/** The parser spelling for the "[Om]" keyword. */
		static StringPtr OMEGA_STR ;
		/** The parser spelling for the "[MRB]" keyword. */
		static StringPtr MRB_STR ;
		/** The parser spelling for the "[li2]" keyword. */
		static StringPtr LI2_STR ;
		/** The parser spelling for the "[EG]" keyword. */
		static StringPtr GOMPERTZ_STR ;
		/* Physical Constants */
		/** The parser spelling for the "[c]" keyword. */
		static StringPtr LIGHT_SPEED_STR ;
		/** The parser spelling for the "[G.]" keyword. */
		static StringPtr GRAVITATIONAL_CONSTANT_STR ;
		/** The parser spelling for the "[g]" keyword. */
		static StringPtr GRAVIT_ACC_EARTH_STR ;
		/** The parser spelling for the "[hP]" keyword. */
		static StringPtr PLANCK_CONSTANT_STR ;
		/** The parser spelling for the "[h-]" keyword. */
		static StringPtr PLANCK_CONSTANT_REDUCED_STR ;
		/** The parser spelling for the "[lP]" keyword. */
		static StringPtr PLANCK_LENGTH_STR ;
		/** The parser spelling for the "[mP]" keyword. */
		static StringPtr PLANCK_MASS_STR ;
		/** The parser spelling for the "[tP]" keyword. */
		static StringPtr PLANCK_TIME_STR ;
		/* AstronomicalConstants */
		/** The parser spelling for the "[ly]" keyword. */
		static StringPtr LIGHT_YEAR_STR ;
		/** The parser spelling for the "[au]" keyword. */
		static StringPtr ASTRONOMICAL_UNIT_STR ;
		/** The parser spelling for the "[pc]" keyword. */
		static StringPtr PARSEC_STR ;
		/** The parser spelling for the "[kpc]" keyword. */
		static StringPtr KILOPARSEC_STR ;
		/** The parser spelling for the "[Earth-R-eq]" keyword. */
		static StringPtr EARTH_RADIUS_EQUATORIAL_STR ;
		/** The parser spelling for the "[Earth-R-po]" keyword. */
		static StringPtr EARTH_RADIUS_POLAR_STR ;
		/** The parser spelling for the "[Earth-R]" keyword. */
		static StringPtr EARTH_RADIUS_MEAN_STR ;
		/** The parser spelling for the "[Earth-M]" keyword. */
		static StringPtr EARTH_MASS_STR ;
		/** The parser spelling for the "[Earth-D]" keyword. */
		static StringPtr EARTH_SEMI_MAJOR_AXIS_STR ;
		/** The parser spelling for the "[Moon-R]" keyword. */
		static StringPtr MOON_RADIUS_MEAN_STR ;
		/** The parser spelling for the "[Moon-M]" keyword. */
		static StringPtr MOON_MASS_STR ;
		/** The parser spelling for the "[Moon-D]" keyword. */
		static StringPtr MONN_SEMI_MAJOR_AXIS_STR ;
		/** The parser spelling for the "[Solar-R]" keyword. */
		static StringPtr SOLAR_RADIUS_STR ;
		/** The parser spelling for the "[Solar-M]" keyword. */
		static StringPtr SOLAR_MASS_STR ;
		/** The parser spelling for the "[Mercury-R]" keyword. */
		static StringPtr MERCURY_RADIUS_MEAN_STR ;
		/** The parser spelling for the "[Mercury-M]" keyword. */
		static StringPtr MERCURY_MASS_STR ;
		/** The parser spelling for the "[Mercury-D]" keyword. */
		static StringPtr MERCURY_SEMI_MAJOR_AXIS_STR ;
		/** The parser spelling for the "[Venus-R]" keyword. */
		static StringPtr VENUS_RADIUS_MEAN_STR ;
		/** The parser spelling for the "[Venus-M]" keyword. */
		static StringPtr VENUS_MASS_STR ;
		/** The parser spelling for the "[Venus-D]" keyword. */
		static StringPtr VENUS_SEMI_MAJOR_AXIS_STR ;
		/** The parser spelling for the "[Mars-R]" keyword. */
		static StringPtr MARS_RADIUS_MEAN_STR ;
		/** The parser spelling for the "[Mars-M]" keyword. */
		static StringPtr MARS_MASS_STR ;
		/** The parser spelling for the "[Mars-D]" keyword. */
		static StringPtr MARS_SEMI_MAJOR_AXIS_STR ;
		/** The parser spelling for the "[Jupiter-R]" keyword. */
		static StringPtr JUPITER_RADIUS_MEAN_STR ;
		/** The parser spelling for the "[Jupiter-M]" keyword. */
		static StringPtr JUPITER_MASS_STR ;
		/** The parser spelling for the "[Jupiter-D]" keyword. */
		static StringPtr JUPITER_SEMI_MAJOR_AXIS_STR ;
		/** The parser spelling for the "[Saturn-R]" keyword. */
		static StringPtr SATURN_RADIUS_MEAN_STR ;
		/** The parser spelling for the "[Saturn-M]" keyword. */
		static StringPtr SATURN_MASS_STR ;
		/** The parser spelling for the "[Saturn-D]" keyword. */
		static StringPtr SATURN_SEMI_MAJOR_AXIS_STR ;
		/** The parser spelling for the "[Uranus-R]" keyword. */
		static StringPtr URANUS_RADIUS_MEAN_STR ;
		/** The parser spelling for the "[Uranus-M]" keyword. */
		static StringPtr URANUS_MASS_STR ;
		/** The parser spelling for the "[Uranus-D]" keyword. */
		static StringPtr URANUS_SEMI_MAJOR_AXIS_STR ;
		/** The parser spelling for the "[Neptune-R]" keyword. */
		static StringPtr NEPTUNE_RADIUS_MEAN_STR ;
		/** The parser spelling for the "[Neptune-M]" keyword. */
		static StringPtr NEPTUNE_MASS_STR ;
		/** The parser spelling for the "[Neptune-D]" keyword. */
		static StringPtr NEPTUNE_SEMI_MAJOR_AXIS_STR ;
		/* boolean values */
		/** The parser spelling for the "[true]" keyword. */
		static StringPtr TRUE_STR ;
		/** The parser spelling for the "[false]" keyword. */
		static StringPtr FALSE_STR ;
		/* automatic values */
		/** The parser spelling for the "[npar]" keyword. */
		static StringPtr NPAR_STR ;
		/* other values */
		/** The parser spelling for the "[NaN]" keyword. */
		static StringPtr NAN_STR ;
		/*
		 * ConstantValue - syntax.
		 */
		/** The usage syntax displayed in help for the "pi" keyword. */
		static StringPtr PI_SYN ;
		/** The usage syntax displayed in help for the "π" keyword. */
		static StringPtr PI_SYN_UNI_1 ;
		/** The usage syntax displayed in help for the "ℼ" keyword. */
		static StringPtr PI_SYN_UNI_2 ;
		/** The usage syntax displayed in help for the "e" keyword. */
		static StringPtr EULER_SYN ;
		/** The usage syntax displayed in help for the "ℯ" keyword. */
		static StringPtr EULER_SYN_UNI_1 ;
		/** The usage syntax displayed in help for the "ⅇ" keyword. */
		static StringPtr EULER_SYN_UNI_2 ;
		/** The usage syntax displayed in help for the "[gam]" keyword. */
		static StringPtr EULER_MASCHERONI_SYN ;
		/** The usage syntax displayed in help for the "[phi]" keyword. */
		static StringPtr GOLDEN_RATIO_SYN ;
		/** The usage syntax displayed in help for the "[PN]" keyword. */
		static StringPtr PLASTIC_SYN ;
		/** The usage syntax displayed in help for the "[B*]" keyword. */
		static StringPtr EMBREE_TREFETHEN_SYN ;
		/** The usage syntax displayed in help for the "[F'd]" keyword. */
		static StringPtr FEIGENBAUM_DELTA_SYN ;
		/** The usage syntax displayed in help for the "[F'a]" keyword. */
		static StringPtr FEIGENBAUM_ALPHA_SYN ;
		/** The usage syntax displayed in help for the "[C2]" keyword. */
		static StringPtr TWIN_PRIME_SYN ;
		/** The usage syntax displayed in help for the "[M1]" keyword. */
		static StringPtr MEISSEL_MERTEENS_SYN ;
		/** The usage syntax displayed in help for the "[B2]" keyword. */
		static StringPtr BRAUN_TWIN_PRIME_SYN ;
		/** The usage syntax displayed in help for the "[B4]" keyword. */
		static StringPtr BRAUN_PRIME_QUADR_SYN ;
		/** The usage syntax displayed in help for the "[BN'L]" keyword. */
		static StringPtr BRUIJN_NEWMAN_SYN ;
		/** The usage syntax displayed in help for the "[Kat]" keyword. */
		static StringPtr CATALAN_SYN ;
		/** The usage syntax displayed in help for the "[K*]" keyword. */
		static StringPtr LANDAU_RAMANUJAN_SYN ;
		/** The usage syntax displayed in help for the "[K.]" keyword. */
		static StringPtr VISWANATH_SYN ;
		/** The usage syntax displayed in help for the "[B'L]" keyword. */
		static StringPtr LEGENDRE_SYN ;
		/** The usage syntax displayed in help for the "[RS'm]" keyword. */
		static StringPtr RAMANUJAN_SOLDNER_SYN ;
		/** The usage syntax displayed in help for the "[EB'e]" keyword. */
		static StringPtr ERDOS_BORWEIN_SYN ;
		/** The usage syntax displayed in help for the "[Bern]" keyword. */
		static StringPtr BERNSTEIN_SYN ;
		/** The usage syntax displayed in help for the "[GKW'l]" keyword. */
		static StringPtr GAUSS_KUZMIN_WIRSING_SYN ;
		/** The usage syntax displayed in help for the "[HSM's]" keyword. */
		static StringPtr HAFNER_SARNAK_MCCURLEY_SYN ;
		/** The usage syntax displayed in help for the "[lm]" keyword. */
		static StringPtr GOLOMB_DICKMAN_SYN ;
		/** The usage syntax displayed in help for the "[Cah]" keyword. */
		static StringPtr CAHEN_SYN ;
		/** The usage syntax displayed in help for the "[Ll]" keyword. */
		static StringPtr LAPLACE_LIMIT_SYN ;
		/** The usage syntax displayed in help for the "[AG]" keyword. */
		static StringPtr ALLADI_GRINSTEAD_SYN ;
		/** The usage syntax displayed in help for the "[L*]" keyword. */
		static StringPtr LENGYEL_SYN ;
		/** The usage syntax displayed in help for the "[L.]" keyword. */
		static StringPtr LEVY_SYN ;
		/** The usage syntax displayed in help for the "[Dz3]" keyword. */
		static StringPtr APERY_SYN ;
		/** The usage syntax displayed in help for the "[A3n]" keyword. */
		static StringPtr MILLS_SYN ;
		/** The usage syntax displayed in help for the "[Bh]" keyword. */
		static StringPtr BACKHOUSE_SYN ;
		/** The usage syntax displayed in help for the "[Pt]" keyword. */
		static StringPtr PORTER_SYN ;
		/** The usage syntax displayed in help for the "[L2]" keyword. */
		static StringPtr LIEB_QUARE_ICE_SYN ;
		/** The usage syntax displayed in help for the "[Nv]" keyword. */
		static StringPtr NIVEN_SYN ;
		/** The usage syntax displayed in help for the "[Ks]" keyword. */
		static StringPtr SIERPINSKI_SYN ;
		/** The usage syntax displayed in help for the "[Kh]" keyword. */
		static StringPtr KHINCHIN_SYN ;
		/** The usage syntax displayed in help for the "[FR]" keyword. */
		static StringPtr FRANSEN_ROBINSON_SYN ;
		/** The usage syntax displayed in help for the "[La]" keyword. */
		static StringPtr LANDAU_SYN ;
		/** The usage syntax displayed in help for the "[P2]" keyword. */
		static StringPtr PARABOLIC_SYN ;
		/** The usage syntax displayed in help for the "[Om]" keyword. */
		static StringPtr OMEGA_SYN ;
		/** The usage syntax displayed in help for the "[MRB]" keyword. */
		static StringPtr MRB_SYN ;
		/** The usage syntax displayed in help for the "[li2]" keyword. */
		static StringPtr LI2_SYN ;
		/** The usage syntax displayed in help for the "[EG]" keyword. */
		static StringPtr GOMPERTZ_SYN ;
		/* Physical Constants */
		/** The usage syntax displayed in help for the "[c]" keyword. */
		static StringPtr LIGHT_SPEED_SYN ;
		/** The usage syntax displayed in help for the "[G.]" keyword. */
		static StringPtr GRAVITATIONAL_CONSTANT_SYN ;
		/** The usage syntax displayed in help for the "[g]" keyword. */
		static StringPtr GRAVIT_ACC_EARTH_SYN ;
		/** The usage syntax displayed in help for the "[hP]" keyword. */
		static StringPtr PLANCK_CONSTANT_SYN ;
		/** The usage syntax displayed in help for the "[h-]" keyword. */
		static StringPtr PLANCK_CONSTANT_REDUCED_SYN ;
		/** The usage syntax displayed in help for the "[lP]" keyword. */
		static StringPtr PLANCK_LENGTH_SYN ;
		/** The usage syntax displayed in help for the "[mP]" keyword. */
		static StringPtr PLANCK_MASS_SYN ;
		/** The usage syntax displayed in help for the "[tP]" keyword. */
		static StringPtr PLANCK_TIME_SYN ;
		/* AstronomicalConstants */
		/** The usage syntax displayed in help for the "[ly]" keyword. */
		static StringPtr LIGHT_YEAR_SYN ;
		/** The usage syntax displayed in help for the "[au]" keyword. */
		static StringPtr ASTRONOMICAL_UNIT_SYN ;
		/** The usage syntax displayed in help for the "[pc]" keyword. */
		static StringPtr PARSEC_SYN ;
		/** The usage syntax displayed in help for the "[kpc]" keyword. */
		static StringPtr KILOPARSEC_SYN ;
		/** The usage syntax displayed in help for the "[Earth-R-eq]" keyword. */
		static StringPtr EARTH_RADIUS_EQUATORIAL_SYN ;
		/** The usage syntax displayed in help for the "[Earth-R-po]" keyword. */
		static StringPtr EARTH_RADIUS_POLAR_SYN ;
		/** The usage syntax displayed in help for the "[Earth-R]" keyword. */
		static StringPtr EARTH_RADIUS_MEAN_SYN ;
		/** The usage syntax displayed in help for the "[Earth-M]" keyword. */
		static StringPtr EARTH_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Earth-D]" keyword. */
		static StringPtr EARTH_SEMI_MAJOR_AXIS_SYN ;
		/** The usage syntax displayed in help for the "[Moon-R]" keyword. */
		static StringPtr MOON_RADIUS_MEAN_SYN ;
		/** The usage syntax displayed in help for the "[Moon-M]" keyword. */
		static StringPtr MOON_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Moon-D]" keyword. */
		static StringPtr MONN_SEMI_MAJOR_AXIS_SYN ;
		/** The usage syntax displayed in help for the "[Solar-R]" keyword. */
		static StringPtr SOLAR_RADIUS_SYN ;
		/** The usage syntax displayed in help for the "[Solar-M]" keyword. */
		static StringPtr SOLAR_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Mercury-R]" keyword. */
		static StringPtr MERCURY_RADIUS_MEAN_SYN ;
		/** The usage syntax displayed in help for the "[Mercury-M]" keyword. */
		static StringPtr MERCURY_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Mercury-D]" keyword. */
		static StringPtr MERCURY_SEMI_MAJOR_AXIS_SYN ;
		/** The usage syntax displayed in help for the "[Venus-R]" keyword. */
		static StringPtr VENUS_RADIUS_MEAN_SYN ;
		/** The usage syntax displayed in help for the "[Venus-M]" keyword. */
		static StringPtr VENUS_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Venus-D]" keyword. */
		static StringPtr VENUS_SEMI_MAJOR_AXIS_SYN ;
		/** The usage syntax displayed in help for the "[Mars-R]" keyword. */
		static StringPtr MARS_RADIUS_MEAN_SYN ;
		/** The usage syntax displayed in help for the "[Mars-M]" keyword. */
		static StringPtr MARS_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Mars-D]" keyword. */
		static StringPtr MARS_SEMI_MAJOR_AXIS_SYN ;
		/** The usage syntax displayed in help for the "[Jupiter-R]" keyword. */
		static StringPtr JUPITER_RADIUS_MEAN_SYN ;
		/** The usage syntax displayed in help for the "[Jupiter-M]" keyword. */
		static StringPtr JUPITER_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Jupiter-D]" keyword. */
		static StringPtr JUPITER_SEMI_MAJOR_AXIS_SYN ;
		/** The usage syntax displayed in help for the "[Saturn-R]" keyword. */
		static StringPtr SATURN_RADIUS_MEAN_SYN ;
		/** The usage syntax displayed in help for the "[Saturn-M]" keyword. */
		static StringPtr SATURN_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Saturn-D]" keyword. */
		static StringPtr SATURN_SEMI_MAJOR_AXIS_SYN ;
		/** The usage syntax displayed in help for the "[Uranus-R]" keyword. */
		static StringPtr URANUS_RADIUS_MEAN_SYN ;
		/** The usage syntax displayed in help for the "[Uranus-M]" keyword. */
		static StringPtr URANUS_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Uranus-D]" keyword. */
		static StringPtr URANUS_SEMI_MAJOR_AXIS_SYN ;
		/** The usage syntax displayed in help for the "[Neptune-R]" keyword. */
		static StringPtr NEPTUNE_RADIUS_MEAN_SYN ;
		/** The usage syntax displayed in help for the "[Neptune-M]" keyword. */
		static StringPtr NEPTUNE_MASS_SYN ;
		/** The usage syntax displayed in help for the "[Neptune-D]" keyword. */
		static StringPtr NEPTUNE_SEMI_MAJOR_AXIS_SYN ;
		/* boolean values */
		/** The usage syntax displayed in help for the "[true]" keyword. */
		static StringPtr TRUE_SYN ;
		/** The usage syntax displayed in help for the "[false]" keyword. */
		static StringPtr FALSE_SYN ;
		/* automatic values */
		/** The usage syntax displayed in help for the "[npar]" keyword. */
		static StringPtr NPAR_SYN ;
		/* other values */
		/** The usage syntax displayed in help for the "[NaN]" keyword. */
		static StringPtr NAN_SYN ;
		/*
		 * ConstantValue - tokens description.
		 */
		/** The localized description displayed in help for the "pi" keyword. */
		static StringPtr PI_DESC ;
		/** The localized description displayed in help for the "e" keyword. */
		static StringPtr EULER_DESC ;
		/** The localized description displayed in help for the "[gam]" keyword. */
		static StringPtr EULER_MASCHERONI_DESC ;
		/** The localized description displayed in help for the "[phi]" keyword. */
		static StringPtr GOLDEN_RATIO_DESC ;
		/** The localized description displayed in help for the "[PN]" keyword. */
		static StringPtr PLASTIC_DESC ;
		/** The localized description displayed in help for the "[B*]" keyword. */
		static StringPtr EMBREE_TREFETHEN_DESC ;
		/** The localized description displayed in help for the "[F'd]" keyword. */
		static StringPtr FEIGENBAUM_DELTA_DESC ;
		/** The localized description displayed in help for the "[F'a]" keyword. */
		static StringPtr FEIGENBAUM_ALPHA_DESC ;
		/** The localized description displayed in help for the "[C2]" keyword. */
		static StringPtr TWIN_PRIME_DESC ;
		/** The localized description displayed in help for the "[M1]" keyword. */
		static StringPtr MEISSEL_MERTEENS_DESC ;
		/** The localized description displayed in help for the "[B2]" keyword. */
		static StringPtr BRAUN_TWIN_PRIME_DESC ;
		/** The localized description displayed in help for the "[B4]" keyword. */
		static StringPtr BRAUN_PRIME_QUADR_DESC ;
		/** The localized description displayed in help for the "[BN'L]" keyword. */
		static StringPtr BRUIJN_NEWMAN_DESC ;
		/** The localized description displayed in help for the "[Kat]" keyword. */
		static StringPtr CATALAN_DESC ;
		/** The localized description displayed in help for the "[K*]" keyword. */
		static StringPtr LANDAU_RAMANUJAN_DESC ;
		/** The localized description displayed in help for the "[K.]" keyword. */
		static StringPtr VISWANATH_DESC ;
		/** The localized description displayed in help for the "[B'L]" keyword. */
		static StringPtr LEGENDRE_DESC ;
		/** The localized description displayed in help for the "[RS'm]" keyword. */
		static StringPtr RAMANUJAN_SOLDNER_DESC ;
		/** The localized description displayed in help for the "[EB'e]" keyword. */
		static StringPtr ERDOS_BORWEIN_DESC ;
		/** The localized description displayed in help for the "[Bern]" keyword. */
		static StringPtr BERNSTEIN_DESC ;
		/** The localized description displayed in help for the "[GKW'l]" keyword. */
		static StringPtr GAUSS_KUZMIN_WIRSING_DESC ;
		/** The localized description displayed in help for the "[HSM's]" keyword. */
		static StringPtr HAFNER_SARNAK_MCCURLEY_DESC ;
		/** The localized description displayed in help for the "[lm]" keyword. */
		static StringPtr GOLOMB_DICKMAN_DESC ;
		/** The localized description displayed in help for the "[Cah]" keyword. */
		static StringPtr CAHEN_DESC ;
		/** The localized description displayed in help for the "[Ll]" keyword. */
		static StringPtr LAPLACE_LIMIT_DESC ;
		/** The localized description displayed in help for the "[AG]" keyword. */
		static StringPtr ALLADI_GRINSTEAD_DESC ;
		/** The localized description displayed in help for the "[L*]" keyword. */
		static StringPtr LENGYEL_DESC ;
		/** The localized description displayed in help for the "[L.]" keyword. */
		static StringPtr LEVY_DESC ;
		/** The localized description displayed in help for the "[Dz3]" keyword. */
		static StringPtr APERY_DESC ;
		/** The localized description displayed in help for the "[A3n]" keyword. */
		static StringPtr MILLS_DESC ;
		/** The localized description displayed in help for the "[Bh]" keyword. */
		static StringPtr BACKHOUSE_DESC ;
		/** The localized description displayed in help for the "[Pt]" keyword. */
		static StringPtr PORTER_DESC ;
		/** The localized description displayed in help for the "[L2]" keyword. */
		static StringPtr LIEB_QUARE_ICE_DESC ;
		/** The localized description displayed in help for the "[Nv]" keyword. */
		static StringPtr NIVEN_DESC ;
		/** The localized description displayed in help for the "[Ks]" keyword. */
		static StringPtr SIERPINSKI_DESC ;
		/** The localized description displayed in help for the "[Kh]" keyword. */
		static StringPtr KHINCHIN_DESC ;
		/** The localized description displayed in help for the "[FR]" keyword. */
		static StringPtr FRANSEN_ROBINSON_DESC ;
		/** The localized description displayed in help for the "[La]" keyword. */
		static StringPtr LANDAU_DESC ;
		/** The localized description displayed in help for the "[P2]" keyword. */
		static StringPtr PARABOLIC_DESC ;
		/** The localized description displayed in help for the "[Om]" keyword. */
		static StringPtr OMEGA_DESC ;
		/** The localized description displayed in help for the "[MRB]" keyword. */
		static StringPtr MRB_DESC ;
		/** The localized description displayed in help for the "[li2]" keyword. */
		static StringPtr LI2_DESC ;
		/** The localized description displayed in help for the "[EG]" keyword. */
		static StringPtr GOMPERTZ_DESC ;
		/** The localized description displayed in help for the "[c]" keyword. */
		static StringPtr LIGHT_SPEED_DESC ;
		/** The localized description displayed in help for the "[G.]" keyword. */
		static StringPtr GRAVITATIONAL_CONSTANT_DESC ;
		/** The localized description displayed in help for the "[g]" keyword. */
		static StringPtr GRAVIT_ACC_EARTH_DESC ;
		/** The localized description displayed in help for the "[hP]" keyword. */
		static StringPtr PLANCK_CONSTANT_DESC ;
		/** The localized description displayed in help for the "[h-]" keyword. */
		static StringPtr PLANCK_CONSTANT_REDUCED_DESC ;
		/** The localized description displayed in help for the "[lP]" keyword. */
		static StringPtr PLANCK_LENGTH_DESC ;
		/** The localized description displayed in help for the "[mP]" keyword. */
		static StringPtr PLANCK_MASS_DESC ;
		/** The localized description displayed in help for the "[tP]" keyword. */
		static StringPtr PLANCK_TIME_DESC ;
		/** The localized description displayed in help for the "[ly]" keyword. */
		static StringPtr LIGHT_YEAR_DESC ;
		/** The localized description displayed in help for the "[au]" keyword. */
		static StringPtr ASTRONOMICAL_UNIT_DESC ;
		/** The localized description displayed in help for the "[pc]" keyword. */
		static StringPtr PARSEC_DESC ;
		/** The localized description displayed in help for the "[kpc]" keyword. */
		static StringPtr KILOPARSEC_DESC ;
		/** The localized description displayed in help for the "[Earth-R-eq]" keyword. */
		static StringPtr EARTH_RADIUS_EQUATORIAL_DESC ;
		/** The localized description displayed in help for the "[Earth-R-po]" keyword. */
		static StringPtr EARTH_RADIUS_POLAR_DESC ;
		/** The localized description displayed in help for the "[Earth-R]" keyword. */
		static StringPtr EARTH_RADIUS_MEAN_DESC ;
		/** The localized description displayed in help for the "[Earth-M]" keyword. */
		static StringPtr EARTH_MASS_DESC ;
		/** The localized description displayed in help for the "[Earth-D]" keyword. */
		static StringPtr EARTH_SEMI_MAJOR_AXIS_DESC ;
		/** The localized description displayed in help for the "[Moon-R]" keyword. */
		static StringPtr MOON_RADIUS_MEAN_DESC ;
		/** The localized description displayed in help for the "[Moon-M]" keyword. */
		static StringPtr MOON_MASS_DESC ;
		/** The localized description displayed in help for the moon semi major axis keyword. */
		static StringPtr MOON_SEMI_MAJOR_AXIS_DESC ;
		/** The localized description displayed in help for the "[Solar-R]" keyword. */
		static StringPtr SOLAR_RADIUS_DESC ;
		/** The localized description displayed in help for the "[Solar-M]" keyword. */
		static StringPtr SOLAR_MASS_DESC ;
		/** The localized description displayed in help for the "[Mercury-R]" keyword. */
		static StringPtr MERCURY_RADIUS_MEAN_DESC ;
		/** The localized description displayed in help for the "[Mercury-M]" keyword. */
		static StringPtr MERCURY_MASS_DESC ;
		/** The localized description displayed in help for the "[Mercury-D]" keyword. */
		static StringPtr MERCURY_SEMI_MAJOR_AXIS_DESC ;
		/** The localized description displayed in help for the "[Venus-R]" keyword. */
		static StringPtr VENUS_RADIUS_MEAN_DESC ;
		/** The localized description displayed in help for the "[Venus-M]" keyword. */
		static StringPtr VENUS_MASS_DESC ;
		/** The localized description displayed in help for the "[Venus-D]" keyword. */
		static StringPtr VENUS_SEMI_MAJOR_AXIS_DESC ;
		/** The localized description displayed in help for the "[Mars-R]" keyword. */
		static StringPtr MARS_RADIUS_MEAN_DESC ;
		/** The localized description displayed in help for the "[Mars-M]" keyword. */
		static StringPtr MARS_MASS_DESC ;
		/** The localized description displayed in help for the "[Mars-D]" keyword. */
		static StringPtr MARS_SEMI_MAJOR_AXIS_DESC ;
		/** The localized description displayed in help for the "[Jupiter-R]" keyword. */
		static StringPtr JUPITER_RADIUS_MEAN_DESC ;
		/** The localized description displayed in help for the "[Jupiter-M]" keyword. */
		static StringPtr JUPITER_MASS_DESC ;
		/** The localized description displayed in help for the "[Jupiter-D]" keyword. */
		static StringPtr JUPITER_SEMI_MAJOR_AXIS_DESC ;
		/** The localized description displayed in help for the "[Saturn-R]" keyword. */
		static StringPtr SATURN_RADIUS_MEAN_DESC ;
		/** The localized description displayed in help for the "[Saturn-M]" keyword. */
		static StringPtr SATURN_MASS_DESC ;
		/** The localized description displayed in help for the "[Saturn-D]" keyword. */
		static StringPtr SATURN_SEMI_MAJOR_AXIS_DESC ;
		/** The localized description displayed in help for the "[Uranus-R]" keyword. */
		static StringPtr URANUS_RADIUS_MEAN_DESC ;
		/** The localized description displayed in help for the "[Uranus-M]" keyword. */
		static StringPtr URANUS_MASS_DESC ;
		/** The localized description displayed in help for the "[Uranus-D]" keyword. */
		static StringPtr URANUS_SEMI_MAJOR_AXIS_DESC ;
		/** The localized description displayed in help for the "[Neptune-R]" keyword. */
		static StringPtr NEPTUNE_RADIUS_MEAN_DESC ;
		/** The localized description displayed in help for the "[Neptune-M]" keyword. */
		static StringPtr NEPTUNE_MASS_DESC ;
		/** The localized description displayed in help for the "[Neptune-D]" keyword. */
		static StringPtr NEPTUNE_SEMI_MAJOR_AXIS_DESC ;
		/** The localized description displayed in help for the "[true]" keyword. */
		static StringPtr TRUE_DESC ;
		/** The localized description displayed in help for the "[false]" keyword. */
		static StringPtr FALSE_DESC ;
		/** The localized description displayed in help for the "[npar]" keyword. */
		static StringPtr NPAR_DESC ;
		/** The localized description displayed in help for the "[NaN]" keyword. */
		static StringPtr NAN_DESC ;
		/*
		 * ConstantValue - since.
		 */
		/** The version in which the "pi" keyword was introduced. */
		static StringPtr PI_SINCE ;
		/** The version in which the "π" keyword was introduced. */
		static StringPtr PI_SINCE_UNI_1 ;
		/** The version in which the "ℼ" keyword was introduced. */
		static StringPtr PI_SINCE_UNI_2 ;
		/** The version in which the "e" keyword was introduced. */
		static StringPtr EULER_SINCE ;
		/** The version in which the "ℯ" keyword was introduced. */
		static StringPtr EULER_SINCE_UNI_1 ;
		/** The version in which the "ⅇ" keyword was introduced. */
		static StringPtr EULER_SINCE_UNI_2 ;
		/** The version in which the "[gam]" keyword was introduced. */
		static StringPtr EULER_MASCHERONI_SINCE ;
		/** The version in which the "[phi]" keyword was introduced. */
		static StringPtr GOLDEN_RATIO_SINCE ;
		/** The version in which the "[PN]" keyword was introduced. */
		static StringPtr PLASTIC_SINCE ;
		/** The version in which the "[B*]" keyword was introduced. */
		static StringPtr EMBREE_TREFETHEN_SINCE ;
		/** The version in which the "[F'd]" keyword was introduced. */
		static StringPtr FEIGENBAUM_DELTA_SINCE ;
		/** The version in which the "[F'a]" keyword was introduced. */
		static StringPtr FEIGENBAUM_ALPHA_SINCE ;
		/** The version in which the "[C2]" keyword was introduced. */
		static StringPtr TWIN_PRIME_SINCE ;
		/** The version in which the "[M1]" keyword was introduced. */
		static StringPtr MEISSEL_MERTEENS_SINCE ;
		/** The version in which the "[B2]" keyword was introduced. */
		static StringPtr BRAUN_TWIN_PRIME_SINCE ;
		/** The version in which the "[B4]" keyword was introduced. */
		static StringPtr BRAUN_PRIME_QUADR_SINCE ;
		/** The version in which the "[BN'L]" keyword was introduced. */
		static StringPtr BRUIJN_NEWMAN_SINCE ;
		/** The version in which the "[Kat]" keyword was introduced. */
		static StringPtr CATALAN_SINCE ;
		/** The version in which the "[K*]" keyword was introduced. */
		static StringPtr LANDAU_RAMANUJAN_SINCE ;
		/** The version in which the "[K.]" keyword was introduced. */
		static StringPtr VISWANATH_SINCE ;
		/** The version in which the "[B'L]" keyword was introduced. */
		static StringPtr LEGENDRE_SINCE ;
		/** The version in which the "[RS'm]" keyword was introduced. */
		static StringPtr RAMANUJAN_SOLDNER_SINCE ;
		/** The version in which the "[EB'e]" keyword was introduced. */
		static StringPtr ERDOS_BORWEIN_SINCE ;
		/** The version in which the "[Bern]" keyword was introduced. */
		static StringPtr BERNSTEIN_SINCE ;
		/** The version in which the "[GKW'l]" keyword was introduced. */
		static StringPtr GAUSS_KUZMIN_WIRSING_SINCE ;
		/** The version in which the "[HSM's]" keyword was introduced. */
		static StringPtr HAFNER_SARNAK_MCCURLEY_SINCE ;
		/** The version in which the "[lm]" keyword was introduced. */
		static StringPtr GOLOMB_DICKMAN_SINCE ;
		/** The version in which the "[Cah]" keyword was introduced. */
		static StringPtr CAHEN_SINCE ;
		/** The version in which the "[Ll]" keyword was introduced. */
		static StringPtr LAPLACE_LIMIT_SINCE ;
		/** The version in which the "[AG]" keyword was introduced. */
		static StringPtr ALLADI_GRINSTEAD_SINCE ;
		/** The version in which the "[L*]" keyword was introduced. */
		static StringPtr LENGYEL_SINCE ;
		/** The version in which the "[L.]" keyword was introduced. */
		static StringPtr LEVY_SINCE ;
		/** The version in which the "[Dz3]" keyword was introduced. */
		static StringPtr APERY_SINCE ;
		/** The version in which the "[A3n]" keyword was introduced. */
		static StringPtr MILLS_SINCE ;
		/** The version in which the "[Bh]" keyword was introduced. */
		static StringPtr BACKHOUSE_SINCE ;
		/** The version in which the "[Pt]" keyword was introduced. */
		static StringPtr PORTER_SINCE ;
		/** The version in which the "[L2]" keyword was introduced. */
		static StringPtr LIEB_QUARE_ICE_SINCE ;
		/** The version in which the "[Nv]" keyword was introduced. */
		static StringPtr NIVEN_SINCE ;
		/** The version in which the "[Ks]" keyword was introduced. */
		static StringPtr SIERPINSKI_SINCE ;
		/** The version in which the "[Kh]" keyword was introduced. */
		static StringPtr KHINCHIN_SINCE ;
		/** The version in which the "[FR]" keyword was introduced. */
		static StringPtr FRANSEN_ROBINSON_SINCE ;
		/** The version in which the "[La]" keyword was introduced. */
		static StringPtr LANDAU_SINCE ;
		/** The version in which the "[P2]" keyword was introduced. */
		static StringPtr PARABOLIC_SINCE ;
		/** The version in which the "[Om]" keyword was introduced. */
		static StringPtr OMEGA_SINCE ;
		/** The version in which the "[MRB]" keyword was introduced. */
		static StringPtr MRB_SINCE ;
		/** The version in which the "[li2]" keyword was introduced. */
		static StringPtr LI2_SINCE ;
		/** The version in which the "[EG]" keyword was introduced. */
		static StringPtr GOMPERTZ_SINCE ;
		/* Physical Constants */
		/** The version in which the "[c]" keyword was introduced. */
		static StringPtr LIGHT_SPEED_SINCE ;
		/** The version in which the "[G.]" keyword was introduced. */
		static StringPtr GRAVITATIONAL_CONSTANT_SINCE ;
		/** The version in which the "[g]" keyword was introduced. */
		static StringPtr GRAVIT_ACC_EARTH_SINCE ;
		/** The version in which the "[hP]" keyword was introduced. */
		static StringPtr PLANCK_CONSTANT_SINCE ;
		/** The version in which the "[h-]" keyword was introduced. */
		static StringPtr PLANCK_CONSTANT_REDUCED_SINCE ;
		/** The version in which the "[lP]" keyword was introduced. */
		static StringPtr PLANCK_LENGTH_SINCE ;
		/** The version in which the "[mP]" keyword was introduced. */
		static StringPtr PLANCK_MASS_SINCE ;
		/** The version in which the "[tP]" keyword was introduced. */
		static StringPtr PLANCK_TIME_SINCE ;
		/* AstronomicalConstants */
		/** The version in which the "[ly]" keyword was introduced. */
		static StringPtr LIGHT_YEAR_SINCE ;
		/** The version in which the "[au]" keyword was introduced. */
		static StringPtr ASTRONOMICAL_UNIT_SINCE ;
		/** The version in which the "[pc]" keyword was introduced. */
		static StringPtr PARSEC_SINCE ;
		/** The version in which the "[kpc]" keyword was introduced. */
		static StringPtr KILOPARSEC_SINCE ;
		/** The version in which the "[Earth-R-eq]" keyword was introduced. */
		static StringPtr EARTH_RADIUS_EQUATORIAL_SINCE ;
		/** The version in which the "[Earth-R-po]" keyword was introduced. */
		static StringPtr EARTH_RADIUS_POLAR_SINCE ;
		/** The version in which the "[Earth-R]" keyword was introduced. */
		static StringPtr EARTH_RADIUS_MEAN_SINCE ;
		/** The version in which the "[Earth-M]" keyword was introduced. */
		static StringPtr EARTH_MASS_SINCE ;
		/** The version in which the "[Earth-D]" keyword was introduced. */
		static StringPtr EARTH_SEMI_MAJOR_AXIS_SINCE ;
		/** The version in which the "[Moon-R]" keyword was introduced. */
		static StringPtr MOON_RADIUS_MEAN_SINCE ;
		/** The version in which the "[Moon-M]" keyword was introduced. */
		static StringPtr MOON_MASS_SINCE ;
		/** The version in which the "[Moon-D]" keyword was introduced. */
		static StringPtr MONN_SEMI_MAJOR_AXIS_SINCE ;
		/** The version in which the "[Solar-R]" keyword was introduced. */
		static StringPtr SOLAR_RADIUS_SINCE ;
		/** The version in which the "[Solar-M]" keyword was introduced. */
		static StringPtr SOLAR_MASS_SINCE ;
		/** The version in which the "[Mercury-R]" keyword was introduced. */
		static StringPtr MERCURY_RADIUS_MEAN_SINCE ;
		/** The version in which the "[Mercury-M]" keyword was introduced. */
		static StringPtr MERCURY_MASS_SINCE ;
		/** The version in which the "[Mercury-D]" keyword was introduced. */
		static StringPtr MERCURY_SEMI_MAJOR_AXIS_SINCE ;
		/** The version in which the "[Venus-R]" keyword was introduced. */
		static StringPtr VENUS_RADIUS_MEAN_SINCE ;
		/** The version in which the "[Venus-M]" keyword was introduced. */
		static StringPtr VENUS_MASS_SINCE ;
		/** The version in which the "[Venus-D]" keyword was introduced. */
		static StringPtr VENUS_SEMI_MAJOR_AXIS_SINCE ;
		/** The version in which the "[Mars-R]" keyword was introduced. */
		static StringPtr MARS_RADIUS_MEAN_SINCE ;
		/** The version in which the "[Mars-M]" keyword was introduced. */
		static StringPtr MARS_MASS_SINCE ;
		/** The version in which the "[Mars-D]" keyword was introduced. */
		static StringPtr MARS_SEMI_MAJOR_AXIS_SINCE ;
		/** The version in which the "[Jupiter-R]" keyword was introduced. */
		static StringPtr JUPITER_RADIUS_MEAN_SINCE ;
		/** The version in which the "[Jupiter-M]" keyword was introduced. */
		static StringPtr JUPITER_MASS_SINCE ;
		/** The version in which the "[Jupiter-D]" keyword was introduced. */
		static StringPtr JUPITER_SEMI_MAJOR_AXIS_SINCE ;
		/** The version in which the "[Saturn-R]" keyword was introduced. */
		static StringPtr SATURN_RADIUS_MEAN_SINCE ;
		/** The version in which the "[Saturn-M]" keyword was introduced. */
		static StringPtr SATURN_MASS_SINCE ;
		/** The version in which the "[Saturn-D]" keyword was introduced. */
		static StringPtr SATURN_SEMI_MAJOR_AXIS_SINCE ;
		/** The version in which the "[Uranus-R]" keyword was introduced. */
		static StringPtr URANUS_RADIUS_MEAN_SINCE ;
		/** The version in which the "[Uranus-M]" keyword was introduced. */
		static StringPtr URANUS_MASS_SINCE ;
		/** The version in which the "[Uranus-D]" keyword was introduced. */
		static StringPtr URANUS_SEMI_MAJOR_AXIS_SINCE ;
		/** The version in which the "[Neptune-R]" keyword was introduced. */
		static StringPtr NEPTUNE_RADIUS_MEAN_SINCE ;
		/** The version in which the "[Neptune-M]" keyword was introduced. */
		static StringPtr NEPTUNE_MASS_SINCE ;
		/** The version in which the "[Neptune-D]" keyword was introduced. */
		static StringPtr NEPTUNE_SEMI_MAJOR_AXIS_SINCE ;
		/* boolean values */
		/** The version in which the "[true]" keyword was introduced. */
		static StringPtr TRUE_SINCE ;
		/** The version in which the "[false]" keyword was introduced. */
		static StringPtr FALSE_SINCE ;
		/* automatic values */
		/** The version in which the "[npar]" keyword was introduced. */
		static StringPtr NPAR_SINCE ;
		/* other values */
		/** The version in which the "[NaN]" keyword was introduced. */
		static StringPtr NAN_SINCE ;

		STATIC_VARS_INITI_H;
		
	};
} // namespace org::mariuszgromada::math::mxparser::parsertokens

#endif // ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_CONSTANTVALUE_H