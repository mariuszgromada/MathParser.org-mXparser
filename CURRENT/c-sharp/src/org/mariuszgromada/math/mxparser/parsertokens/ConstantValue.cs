/*
 * @(#)ConstantValue.cs        6.2.0    2026-11-13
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
using System;

namespace org.mariuszgromada.math.mxparser.parsertokens {
	/// <summary>Constant Values - mXparser tokens definition.</summary>
	/// <remarks><para>Author: <b>Mariusz Gromada</b><br/>
	///                 <a href="https://mathparser.org">MathParser.org - mXparser project page</a><br/>
	///                 <a href="https://github.com/mariuszgromada/MathParser.org-mXparser">mXparser on GitHub</a><br/>
	///                 <a href="https://payhip.com/INFIMA">INFIMA place to purchase a commercial MathParser.org-mXparser software license</a><br/>
	///                 <a href="mailto:info@mathparser.org">info@mathparser.org</a><br/>
	///                 <a href="https://scalarmath.org/">ScalarMath.org - a powerful math engine and math scripting language</a><br/>
	///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.lite">Scalar Lite</a><br/>
	///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.pro">Scalar Pro</a><br/>
	///                 <a href="https://mathspace.pl">MathSpace.pl</a><br/></para><para>Version: 6.2.0</para></remarks>
	[CLSCompliant(true)]
	public sealed class ConstantValue {
		/*
		 * ConstantValue - token type id.
		 */
		/// <summary>The identifier of this token family.</summary>
		public const int TYPE_ID							= 9;
        /// <summary>The localized name of this token family.</summary>
        public static String TYPE_DESC = ParserSymbol.NA;
        /*
		 * ConstantValue - tokens id.
		 */
        /* Math Constants */
        /// <summary>The token identifier for the "pi" keyword.</summary>
        public const int PI_ID								= 1;
		/// <summary>The token identifier for the "e" keyword.</summary>
		public const int EULER_ID							= 2;
		/// <summary>The token identifier for the "[gam]" keyword.</summary>
		public const int EULER_MASCHERONI_ID				= 3;
		/// <summary>The token identifier for the "[phi]" keyword.</summary>
		public const int GOLDEN_RATIO_ID					= 4;
		/// <summary>The token identifier for the "[PN]" keyword.</summary>
		public const int PLASTIC_ID							= 5;
		/// <summary>The token identifier for the "[B*]" keyword.</summary>
		public const int EMBREE_TREFETHEN_ID				= 6;
		/// <summary>The token identifier for the "[F'd]" keyword.</summary>
		public const int FEIGENBAUM_DELTA_ID				= 7;
		/// <summary>The token identifier for the "[F'a]" keyword.</summary>
		public const int FEIGENBAUM_ALPHA_ID				= 8;
		/// <summary>The token identifier for the "[C2]" keyword.</summary>
		public const int TWIN_PRIME_ID						= 9;
		/// <summary>The token identifier for the "[M1]" keyword.</summary>
		public const int MEISSEL_MERTEENS_ID				= 10;
		/// <summary>The token identifier for the "[B2]" keyword.</summary>
		public const int BRAUN_TWIN_PRIME_ID				= 11;
		/// <summary>The token identifier for the "[B4]" keyword.</summary>
		public const int BRAUN_PRIME_QUADR_ID				= 12;
		/// <summary>The token identifier for the "[BN'L]" keyword.</summary>
		public const int BRUIJN_NEWMAN_ID					= 13;
		/// <summary>The token identifier for the "[Kat]" keyword.</summary>
		public const int CATALAN_ID							= 14;
		/// <summary>The token identifier for the "[K*]" keyword.</summary>
		public const int LANDAU_RAMANUJAN_ID				= 15;
		/// <summary>The token identifier for the "[K.]" keyword.</summary>
		public const int VISWANATH_ID						= 16;
		/// <summary>The token identifier for the "[B'L]" keyword.</summary>
		public const int LEGENDRE_ID						= 17;
		/// <summary>The token identifier for the "[RS'm]" keyword.</summary>
		public const int RAMANUJAN_SOLDNER_ID				= 18;
		/// <summary>The token identifier for the "[EB'e]" keyword.</summary>
		public const int ERDOS_BORWEIN_ID					= 19;
		/// <summary>The token identifier for the "[Bern]" keyword.</summary>
		public const int BERNSTEIN_ID						= 20;
		/// <summary>The token identifier for the "[GKW'l]" keyword.</summary>
		public const int GAUSS_KUZMIN_WIRSING_ID			= 21;
		/// <summary>The token identifier for the "[HSM's]" keyword.</summary>
		public const int HAFNER_SARNAK_MCCURLEY_ID			= 22;
		/// <summary>The token identifier for the "[lm]" keyword.</summary>
		public const int GOLOMB_DICKMAN_ID					= 23;
		/// <summary>The token identifier for the "[Cah]" keyword.</summary>
		public const int CAHEN_ID							= 24;
		/// <summary>The token identifier for the "[Ll]" keyword.</summary>
		public const int LAPLACE_LIMIT_ID					= 25;
		/// <summary>The token identifier for the "[AG]" keyword.</summary>
		public const int ALLADI_GRINSTEAD_ID				= 26;
		/// <summary>The token identifier for the "[L*]" keyword.</summary>
		public const int LENGYEL_ID							= 27;
		/// <summary>The token identifier for the "[L.]" keyword.</summary>
		public const int LEVY_ID							= 28;
		/// <summary>The token identifier for the "[Dz3]" keyword.</summary>
		public const int APERY_ID							= 29;
		/// <summary>The token identifier for the "[A3n]" keyword.</summary>
		public const int MILLS_ID							= 30;
		/// <summary>The token identifier for the "[Bh]" keyword.</summary>
		public const int BACKHOUSE_ID						= 31;
		/// <summary>The token identifier for the "[Pt]" keyword.</summary>
		public const int PORTER_ID							= 32;
		/// <summary>The token identifier for the "[L2]" keyword.</summary>
		public const int LIEB_QUARE_ICE_ID					= 33;
		/// <summary>The token identifier for the "[Nv]" keyword.</summary>
		public const int NIVEN_ID							= 34;
		/// <summary>The token identifier for the "[Ks]" keyword.</summary>
		public const int SIERPINSKI_ID						= 35;
		/// <summary>The token identifier for the "[Kh]" keyword.</summary>
		public const int KHINCHIN_ID						= 36;
		/// <summary>The token identifier for the "[FR]" keyword.</summary>
		public const int FRANSEN_ROBINSON_ID				= 37;
		/// <summary>The token identifier for the "[La]" keyword.</summary>
		public const int LANDAU_ID							= 38;
		/// <summary>The token identifier for the "[P2]" keyword.</summary>
		public const int PARABOLIC_ID						= 39;
		/// <summary>The token identifier for the "[Om]" keyword.</summary>
		public const int OMEGA_ID							= 40;
		/// <summary>The token identifier for the "[MRB]" keyword.</summary>
		public const int MRB_ID								= 41;
		/// <summary>The token identifier for the "[li2]" keyword.</summary>
		public const int LI2_ID								= 42;
		/// <summary>The token identifier for the "[EG]" keyword.</summary>
		public const int GOMPERTZ_ID						= 43;
		/* Physical Constants */
		/// <summary>The token identifier for the "[c]" keyword.</summary>
		public const int LIGHT_SPEED_ID						= 101;
		/// <summary>The token identifier for the "[G.]" keyword.</summary>
		public const int GRAVITATIONAL_CONSTANT_ID			= 102;
		/// <summary>The token identifier for the "[g]" keyword.</summary>
		public const int GRAVIT_ACC_EARTH_ID				= 103;
		/// <summary>The token identifier for the "[hP]" keyword.</summary>
		public const int PLANCK_CONSTANT_ID					= 104;
		/// <summary>The token identifier for the "[h-]" keyword.</summary>
		public const int PLANCK_CONSTANT_REDUCED_ID			= 105;
		/// <summary>The token identifier for the "[lP]" keyword.</summary>
		public const int PLANCK_LENGTH_ID					= 106;
		/// <summary>The token identifier for the "[mP]" keyword.</summary>
		public const int PLANCK_MASS_ID						= 107;
		/// <summary>The token identifier for the "[tP]" keyword.</summary>
		public const int PLANCK_TIME_ID						= 108;
		/* Astronomical Constants */
		/// <summary>The token identifier for the "[ly]" keyword.</summary>
		public const int LIGHT_YEAR_ID						= 201;
		/// <summary>The token identifier for the "[au]" keyword.</summary>
		public const int ASTRONOMICAL_UNIT_ID				= 202;
		/// <summary>The token identifier for the "[pc]" keyword.</summary>
		public const int PARSEC_ID							= 203;
		/// <summary>The token identifier for the "[kpc]" keyword.</summary>
		public const int KILOPARSEC_ID						= 204;
		/// <summary>The token identifier for the "[Earth-R-eq]" keyword.</summary>
		public const int EARTH_RADIUS_EQUATORIAL_ID			= 205;
		/// <summary>The token identifier for the "[Earth-R-po]" keyword.</summary>
		public const int EARTH_RADIUS_POLAR_ID				= 206;
		/// <summary>The token identifier for the "[Earth-R]" keyword.</summary>
		public const int EARTH_RADIUS_MEAN_ID				= 207;
		/// <summary>The token identifier for the "[Earth-M]" keyword.</summary>
		public const int EARTH_MASS_ID						= 208;
		/// <summary>The token identifier for the "[Earth-D]" keyword.</summary>
		public const int EARTH_SEMI_MAJOR_AXIS_ID			= 209;
		/// <summary>The token identifier for the "[Moon-R]" keyword.</summary>
		public const int MOON_RADIUS_MEAN_ID				= 210;
		/// <summary>The token identifier for the "[Moon-M]" keyword.</summary>
		public const int MOON_MASS_ID						= 211;
		/// <summary>The token identifier for the moo semi major axis keyword.</summary>
		public const int MOO_SEMI_MAJOR_AXIS_ID				= 212;
		/// <summary>The token identifier for the "[Solar-R]" keyword.</summary>
		public const int SOLAR_RADIUS_ID					= 213;
		/// <summary>The token identifier for the "[Solar-M]" keyword.</summary>
		public const int SOLAR_MASS_ID						= 214;
		/// <summary>The token identifier for the "[Mercury-R]" keyword.</summary>
		public const int MERCURY_RADIUS_MEAN_ID				= 215;
		/// <summary>The token identifier for the "[Mercury-M]" keyword.</summary>
		public const int MERCURY_MASS_ID					= 216;
		/// <summary>The token identifier for the "[Mercury-D]" keyword.</summary>
		public const int MERCURY_SEMI_MAJOR_AXIS_ID			= 217;
		/// <summary>The token identifier for the "[Venus-R]" keyword.</summary>
		public const int VENUS_RADIUS_MEAN_ID				= 218;
		/// <summary>The token identifier for the "[Venus-M]" keyword.</summary>
		public const int VENUS_MASS_ID						= 219;
		/// <summary>The token identifier for the "[Venus-D]" keyword.</summary>
		public const int VENUS_SEMI_MAJOR_AXIS_ID			= 220;
		/// <summary>The token identifier for the "[Mars-R]" keyword.</summary>
		public const int MARS_RADIUS_MEAN_ID				= 221;
		/// <summary>The token identifier for the "[Mars-M]" keyword.</summary>
		public const int MARS_MASS_ID						= 222;
		/// <summary>The token identifier for the "[Mars-D]" keyword.</summary>
		public const int MARS_SEMI_MAJOR_AXIS_ID			= 223;
		/// <summary>The token identifier for the "[Jupiter-R]" keyword.</summary>
		public const int JUPITER_RADIUS_MEAN_ID				= 224;
		/// <summary>The token identifier for the "[Jupiter-M]" keyword.</summary>
		public const int JUPITER_MASS_ID					= 225;
		/// <summary>The token identifier for the "[Jupiter-D]" keyword.</summary>
		public const int JUPITER_SEMI_MAJOR_AXIS_ID			= 226;
		/// <summary>The token identifier for the "[Saturn-R]" keyword.</summary>
		public const int SATURN_RADIUS_MEAN_ID				= 227;
		/// <summary>The token identifier for the "[Saturn-M]" keyword.</summary>
		public const int SATURN_MASS_ID						= 228;
		/// <summary>The token identifier for the "[Saturn-D]" keyword.</summary>
		public const int SATURN_SEMI_MAJOR_AXIS_ID			= 229;
		/// <summary>The token identifier for the "[Uranus-R]" keyword.</summary>
		public const int URANUS_RADIUS_MEAN_ID				= 230;
		/// <summary>The token identifier for the "[Uranus-M]" keyword.</summary>
		public const int URANUS_MASS_ID						= 231;
		/// <summary>The token identifier for the "[Uranus-D]" keyword.</summary>
		public const int URANUS_SEMI_MAJOR_AXIS_ID			= 232;
		/// <summary>The token identifier for the "[Neptune-R]" keyword.</summary>
		public const int NEPTUNE_RADIUS_MEAN_ID				= 233;
		/// <summary>The token identifier for the "[Neptune-M]" keyword.</summary>
		public const int NEPTUNE_MASS_ID					= 234;
		/// <summary>The token identifier for the "[Neptune-D]" keyword.</summary>
		public const int NEPTUNE_SEMI_MAJOR_AXIS_ID			= 235;
		/* boolean values */
		/// <summary>The token identifier for the "[true]" keyword.</summary>
		public const int TRUE_ID							= 301;
		/// <summary>The token identifier for the "[false]" keyword.</summary>
		public const int FALSE_ID							= 302;
		/* automatic values */
		/// <summary>The token identifier for the "[npar]" keyword.</summary>
		public const int NPAR_ID							= 303;
		/* other values */
		/// <summary>The token identifier for the "[NaN]" keyword.</summary>
		public const int NAN_ID								= 999;
		/// <summary>The token identifier for the not-a-number constant.</summary>
		public const int NaN								= -1;
		/*
		 * ConstantValue - tokens key words.
		 */
		/// <summary>The parser spelling for the "pi" keyword.</summary>
		public const String PI_STR 							= "pi";
		/// <summary>The parser spelling for the "π" keyword.</summary>
		public const String PI_STR_UNI_1					= "π";
		/// <summary>The parser spelling for the "ℼ" keyword.</summary>
		public const String PI_STR_UNI_2					= "ℼ";
		/// <summary>The parser spelling for the "e" keyword.</summary>
		public const String EULER_STR 						= "e";
		/// <summary>The parser spelling for the "ℯ" keyword.</summary>
		public const String EULER_STR_UNI_1					= "ℯ";
		/// <summary>The parser spelling for the "ⅇ" keyword.</summary>
		public const String EULER_STR_UNI_2					= "ⅇ";
		/// <summary>The parser spelling for the "[gam]" keyword.</summary>
		public const String EULER_MASCHERONI_STR			= "[gam]";
		/// <summary>The parser spelling for the "[phi]" keyword.</summary>
		public const String GOLDEN_RATIO_STR				= "[phi]";
		/// <summary>The parser spelling for the "[PN]" keyword.</summary>
		public const String PLASTIC_STR						= "[PN]";
		/// <summary>The parser spelling for the "[B*]" keyword.</summary>
		public const String EMBREE_TREFETHEN_STR			= "[B*]";
		/// <summary>The parser spelling for the "[F'd]" keyword.</summary>
		public const String FEIGENBAUM_DELTA_STR			= "[F'd]";
		/// <summary>The parser spelling for the "[F'a]" keyword.</summary>
		public const String FEIGENBAUM_ALPHA_STR			= "[F'a]";
		/// <summary>The parser spelling for the "[C2]" keyword.</summary>
		public const String TWIN_PRIME_STR					= "[C2]";
		/// <summary>The parser spelling for the "[M1]" keyword.</summary>
		public const String MEISSEL_MERTEENS_STR			= "[M1]";
		/// <summary>The parser spelling for the "[B2]" keyword.</summary>
		public const String BRAUN_TWIN_PRIME_STR			= "[B2]";
		/// <summary>The parser spelling for the "[B4]" keyword.</summary>
		public const String BRAUN_PRIME_QUADR_STR			= "[B4]";
		/// <summary>The parser spelling for the "[BN'L]" keyword.</summary>
		public const String BRUIJN_NEWMAN_STR				= "[BN'L]";
		/// <summary>The parser spelling for the "[Kat]" keyword.</summary>
		public const String CATALAN_STR						= "[Kat]";
		/// <summary>The parser spelling for the "[K*]" keyword.</summary>
		public const String LANDAU_RAMANUJAN_STR			= "[K*]";
		/// <summary>The parser spelling for the "[K.]" keyword.</summary>
		public const String VISWANATH_STR					= "[K.]";
		/// <summary>The parser spelling for the "[B'L]" keyword.</summary>
		public const String LEGENDRE_STR					= "[B'L]";
		/// <summary>The parser spelling for the "[RS'm]" keyword.</summary>
		public const String RAMANUJAN_SOLDNER_STR			= "[RS'm]";
		/// <summary>The parser spelling for the "[EB'e]" keyword.</summary>
		public const String ERDOS_BORWEIN_STR				= "[EB'e]";
		/// <summary>The parser spelling for the "[Bern]" keyword.</summary>
		public const String BERNSTEIN_STR					= "[Bern]";
		/// <summary>The parser spelling for the "[GKW'l]" keyword.</summary>
		public const String GAUSS_KUZMIN_WIRSING_STR		= "[GKW'l]";
		/// <summary>The parser spelling for the "[HSM's]" keyword.</summary>
		public const String HAFNER_SARNAK_MCCURLEY_STR		= "[HSM's]";
		/// <summary>The parser spelling for the "[lm]" keyword.</summary>
		public const String GOLOMB_DICKMAN_STR				= "[lm]";
		/// <summary>The parser spelling for the "[Cah]" keyword.</summary>
		public const String CAHEN_STR						= "[Cah]";
		/// <summary>The parser spelling for the "[Ll]" keyword.</summary>
		public const String LAPLACE_LIMIT_STR				= "[Ll]";
		/// <summary>The parser spelling for the "[AG]" keyword.</summary>
		public const String ALLADI_GRINSTEAD_STR			= "[AG]";
		/// <summary>The parser spelling for the "[L*]" keyword.</summary>
		public const String LENGYEL_STR						= "[L*]";
		/// <summary>The parser spelling for the "[L.]" keyword.</summary>
		public const String LEVY_STR						= "[L.]";
		/// <summary>The parser spelling for the "[Dz3]" keyword.</summary>
		public const String APERY_STR						= "[Dz3]";
		/// <summary>The parser spelling for the "[A3n]" keyword.</summary>
		public const String MILLS_STR						= "[A3n]";
		/// <summary>The parser spelling for the "[Bh]" keyword.</summary>
		public const String BACKHOUSE_STR					= "[Bh]";
		/// <summary>The parser spelling for the "[Pt]" keyword.</summary>
		public const String PORTER_STR						= "[Pt]";
		/// <summary>The parser spelling for the "[L2]" keyword.</summary>
		public const String LIEB_QUARE_ICE_STR				= "[L2]";
		/// <summary>The parser spelling for the "[Nv]" keyword.</summary>
		public const String NIVEN_STR						= "[Nv]";
		/// <summary>The parser spelling for the "[Ks]" keyword.</summary>
		public const String SIERPINSKI_STR					= "[Ks]";
		/// <summary>The parser spelling for the "[Kh]" keyword.</summary>
		public const String KHINCHIN_STR					= "[Kh]";
		/// <summary>The parser spelling for the "[FR]" keyword.</summary>
		public const String FRANSEN_ROBINSON_STR			= "[FR]";
		/// <summary>The parser spelling for the "[La]" keyword.</summary>
		public const String LANDAU_STR						= "[La]";
		/// <summary>The parser spelling for the "[P2]" keyword.</summary>
		public const String PARABOLIC_STR					= "[P2]";
		/// <summary>The parser spelling for the "[Om]" keyword.</summary>
		public const String OMEGA_STR						= "[Om]";
		/// <summary>The parser spelling for the "[MRB]" keyword.</summary>
		public const String MRB_STR							= "[MRB]";
		/// <summary>The parser spelling for the "[li2]" keyword.</summary>
		public const String LI2_STR							= "[li2]";
		/// <summary>The parser spelling for the "[EG]" keyword.</summary>
		public const String GOMPERTZ_STR					= "[EG]";
		/* Physical Constants */
		/// <summary>The parser spelling for the "[c]" keyword.</summary>
		public const String LIGHT_SPEED_STR					= "[c]";
		/// <summary>The parser spelling for the "[G.]" keyword.</summary>
		public const String GRAVITATIONAL_CONSTANT_STR		= "[G.]";
		/// <summary>The parser spelling for the "[g]" keyword.</summary>
		public const String GRAVIT_ACC_EARTH_STR			= "[g]";
		/// <summary>The parser spelling for the "[hP]" keyword.</summary>
		public const String PLANCK_CONSTANT_STR				= "[hP]";
		/// <summary>The parser spelling for the "[h-]" keyword.</summary>
		public const String PLANCK_CONSTANT_REDUCED_STR		= "[h-]";
		/// <summary>The parser spelling for the "[lP]" keyword.</summary>
		public const String PLANCK_LENGTH_STR				= "[lP]";
		/// <summary>The parser spelling for the "[mP]" keyword.</summary>
		public const String PLANCK_MASS_STR					= "[mP]";
		/// <summary>The parser spelling for the "[tP]" keyword.</summary>
		public const String PLANCK_TIME_STR					= "[tP]";
		/* AstronomicalConstants */
		/// <summary>The parser spelling for the "[ly]" keyword.</summary>
		public const String LIGHT_YEAR_STR					= "[ly]";
		/// <summary>The parser spelling for the "[au]" keyword.</summary>
		public const String ASTRONOMICAL_UNIT_STR			= "[au]";
		/// <summary>The parser spelling for the "[pc]" keyword.</summary>
		public const String PARSEC_STR						= "[pc]";
		/// <summary>The parser spelling for the "[kpc]" keyword.</summary>
		public const String KILOPARSEC_STR					= "[kpc]";
		/// <summary>The parser spelling for the "[Earth-R-eq]" keyword.</summary>
		public const String EARTH_RADIUS_EQUATORIAL_STR		= "[Earth-R-eq]";
		/// <summary>The parser spelling for the "[Earth-R-po]" keyword.</summary>
		public const String EARTH_RADIUS_POLAR_STR			= "[Earth-R-po]";
		/// <summary>The parser spelling for the "[Earth-R]" keyword.</summary>
		public const String EARTH_RADIUS_MEAN_STR			= "[Earth-R]";
		/// <summary>The parser spelling for the "[Earth-M]" keyword.</summary>
		public const String EARTH_MASS_STR					= "[Earth-M]";
		/// <summary>The parser spelling for the "[Earth-D]" keyword.</summary>
		public const String EARTH_SEMI_MAJOR_AXIS_STR		= "[Earth-D]";
		/// <summary>The parser spelling for the "[Moon-R]" keyword.</summary>
		public const String MOON_RADIUS_MEAN_STR			= "[Moon-R]";
		/// <summary>The parser spelling for the "[Moon-M]" keyword.</summary>
		public const String MOON_MASS_STR					= "[Moon-M]";
		/// <summary>The parser spelling for the "[Moon-D]" keyword.</summary>
		public const String MONN_SEMI_MAJOR_AXIS_STR		= "[Moon-D]";
		/// <summary>The parser spelling for the "[Solar-R]" keyword.</summary>
		public const String SOLAR_RADIUS_STR				= "[Solar-R]";
		/// <summary>The parser spelling for the "[Solar-M]" keyword.</summary>
		public const String SOLAR_MASS_STR					= "[Solar-M]";
		/// <summary>The parser spelling for the "[Mercury-R]" keyword.</summary>
		public const String MERCURY_RADIUS_MEAN_STR			= "[Mercury-R]";
		/// <summary>The parser spelling for the "[Mercury-M]" keyword.</summary>
		public const String MERCURY_MASS_STR				= "[Mercury-M]";
		/// <summary>The parser spelling for the "[Mercury-D]" keyword.</summary>
		public const String MERCURY_SEMI_MAJOR_AXIS_STR		= "[Mercury-D]";
		/// <summary>The parser spelling for the "[Venus-R]" keyword.</summary>
		public const String VENUS_RADIUS_MEAN_STR			= "[Venus-R]";
		/// <summary>The parser spelling for the "[Venus-M]" keyword.</summary>
		public const String VENUS_MASS_STR					= "[Venus-M]";
		/// <summary>The parser spelling for the "[Venus-D]" keyword.</summary>
		public const String VENUS_SEMI_MAJOR_AXIS_STR		= "[Venus-D]";
		/// <summary>The parser spelling for the "[Mars-R]" keyword.</summary>
		public const String MARS_RADIUS_MEAN_STR			= "[Mars-R]";
		/// <summary>The parser spelling for the "[Mars-M]" keyword.</summary>
		public const String MARS_MASS_STR					= "[Mars-M]";
		/// <summary>The parser spelling for the "[Mars-D]" keyword.</summary>
		public const String MARS_SEMI_MAJOR_AXIS_STR		= "[Mars-D]";
		/// <summary>The parser spelling for the "[Jupiter-R]" keyword.</summary>
		public const String JUPITER_RADIUS_MEAN_STR			= "[Jupiter-R]";
		/// <summary>The parser spelling for the "[Jupiter-M]" keyword.</summary>
		public const String JUPITER_MASS_STR				= "[Jupiter-M]";
		/// <summary>The parser spelling for the "[Jupiter-D]" keyword.</summary>
		public const String JUPITER_SEMI_MAJOR_AXIS_STR		= "[Jupiter-D]";
		/// <summary>The parser spelling for the "[Saturn-R]" keyword.</summary>
		public const String SATURN_RADIUS_MEAN_STR			= "[Saturn-R]";
		/// <summary>The parser spelling for the "[Saturn-M]" keyword.</summary>
		public const String SATURN_MASS_STR					= "[Saturn-M]";
		/// <summary>The parser spelling for the "[Saturn-D]" keyword.</summary>
		public const String SATURN_SEMI_MAJOR_AXIS_STR		= "[Saturn-D]";
		/// <summary>The parser spelling for the "[Uranus-R]" keyword.</summary>
		public const String URANUS_RADIUS_MEAN_STR			= "[Uranus-R]";
		/// <summary>The parser spelling for the "[Uranus-M]" keyword.</summary>
		public const String URANUS_MASS_STR					= "[Uranus-M]";
		/// <summary>The parser spelling for the "[Uranus-D]" keyword.</summary>
		public const String URANUS_SEMI_MAJOR_AXIS_STR		= "[Uranus-D]";
		/// <summary>The parser spelling for the "[Neptune-R]" keyword.</summary>
		public const String NEPTUNE_RADIUS_MEAN_STR			= "[Neptune-R]";
		/// <summary>The parser spelling for the "[Neptune-M]" keyword.</summary>
		public const String NEPTUNE_MASS_STR				= "[Neptune-M]";
		/// <summary>The parser spelling for the "[Neptune-D]" keyword.</summary>
		public const String NEPTUNE_SEMI_MAJOR_AXIS_STR		= "[Neptune-D]";
		/* boolean values */
		/// <summary>The parser spelling for the "[true]" keyword.</summary>
		public const String TRUE_STR						= "[true]";
		/// <summary>The parser spelling for the "[false]" keyword.</summary>
		public const String FALSE_STR						= "[false]";
		/* automatic values */
		/// <summary>The parser spelling for the "[npar]" keyword.</summary>
		public const String NPAR_STR						= "[npar]";
		/* other values */
		/// <summary>The parser spelling for the "[NaN]" keyword.</summary>
		public const String NAN_STR							= "[NaN]";
		/*
		 * ConstantValue - syntax.
		 */
		/// <summary>The usage syntax displayed in help for the "pi" keyword.</summary>
		public const String PI_SYN							= PI_STR;
		/// <summary>The usage syntax displayed in help for the "π" keyword.</summary>
		public const String PI_SYN_UNI_1					= PI_STR_UNI_1;
		/// <summary>The usage syntax displayed in help for the "ℼ" keyword.</summary>
		public const String PI_SYN_UNI_2					= PI_STR_UNI_2;
		/// <summary>The usage syntax displayed in help for the "e" keyword.</summary>
		public const String EULER_SYN						= EULER_STR;
		/// <summary>The usage syntax displayed in help for the "ℯ" keyword.</summary>
		public const String EULER_SYN_UNI_1					= EULER_STR_UNI_1;
		/// <summary>The usage syntax displayed in help for the "ⅇ" keyword.</summary>
		public const String EULER_SYN_UNI_2					= EULER_STR_UNI_2;
		/// <summary>The usage syntax displayed in help for the "[gam]" keyword.</summary>
		public const String EULER_MASCHERONI_SYN			= EULER_MASCHERONI_STR;
		/// <summary>The usage syntax displayed in help for the "[phi]" keyword.</summary>
		public const String GOLDEN_RATIO_SYN				= GOLDEN_RATIO_STR;
		/// <summary>The usage syntax displayed in help for the "[PN]" keyword.</summary>
		public const String PLASTIC_SYN						= PLASTIC_STR;
		/// <summary>The usage syntax displayed in help for the "[B*]" keyword.</summary>
		public const String EMBREE_TREFETHEN_SYN			= EMBREE_TREFETHEN_STR;
		/// <summary>The usage syntax displayed in help for the "[F'd]" keyword.</summary>
		public const String FEIGENBAUM_DELTA_SYN			= FEIGENBAUM_DELTA_STR;
		/// <summary>The usage syntax displayed in help for the "[F'a]" keyword.</summary>
		public const String FEIGENBAUM_ALPHA_SYN			= FEIGENBAUM_ALPHA_STR;
		/// <summary>The usage syntax displayed in help for the "[C2]" keyword.</summary>
		public const String TWIN_PRIME_SYN					= TWIN_PRIME_STR;
		/// <summary>The usage syntax displayed in help for the "[M1]" keyword.</summary>
		public const String MEISSEL_MERTEENS_SYN			= MEISSEL_MERTEENS_STR;
		/// <summary>The usage syntax displayed in help for the "[B2]" keyword.</summary>
		public const String BRAUN_TWIN_PRIME_SYN			= BRAUN_TWIN_PRIME_STR;
		/// <summary>The usage syntax displayed in help for the "[B4]" keyword.</summary>
		public const String BRAUN_PRIME_QUADR_SYN			= BRAUN_PRIME_QUADR_STR;
		/// <summary>The usage syntax displayed in help for the "[BN'L]" keyword.</summary>
		public const String BRUIJN_NEWMAN_SYN				= BRUIJN_NEWMAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Kat]" keyword.</summary>
		public const String CATALAN_SYN						= CATALAN_STR;
		/// <summary>The usage syntax displayed in help for the "[K*]" keyword.</summary>
		public const String LANDAU_RAMANUJAN_SYN			= LANDAU_RAMANUJAN_STR;
		/// <summary>The usage syntax displayed in help for the "[K.]" keyword.</summary>
		public const String VISWANATH_SYN					= VISWANATH_STR;
		/// <summary>The usage syntax displayed in help for the "[B'L]" keyword.</summary>
		public const String LEGENDRE_SYN					= LEGENDRE_STR;
		/// <summary>The usage syntax displayed in help for the "[RS'm]" keyword.</summary>
		public const String RAMANUJAN_SOLDNER_SYN			= RAMANUJAN_SOLDNER_STR;
		/// <summary>The usage syntax displayed in help for the "[EB'e]" keyword.</summary>
		public const String ERDOS_BORWEIN_SYN				= ERDOS_BORWEIN_STR;
		/// <summary>The usage syntax displayed in help for the "[Bern]" keyword.</summary>
		public const String BERNSTEIN_SYN					= BERNSTEIN_STR;
		/// <summary>The usage syntax displayed in help for the "[GKW'l]" keyword.</summary>
		public const String GAUSS_KUZMIN_WIRSING_SYN		= GAUSS_KUZMIN_WIRSING_STR;
		/// <summary>The usage syntax displayed in help for the "[HSM's]" keyword.</summary>
		public const String HAFNER_SARNAK_MCCURLEY_SYN		= HAFNER_SARNAK_MCCURLEY_STR;
		/// <summary>The usage syntax displayed in help for the "[lm]" keyword.</summary>
		public const String GOLOMB_DICKMAN_SYN				= GOLOMB_DICKMAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Cah]" keyword.</summary>
		public const String CAHEN_SYN						= CAHEN_STR;
		/// <summary>The usage syntax displayed in help for the "[Ll]" keyword.</summary>
		public const String LAPLACE_LIMIT_SYN				= LAPLACE_LIMIT_STR;
		/// <summary>The usage syntax displayed in help for the "[AG]" keyword.</summary>
		public const String ALLADI_GRINSTEAD_SYN			= ALLADI_GRINSTEAD_STR;
		/// <summary>The usage syntax displayed in help for the "[L*]" keyword.</summary>
		public const String LENGYEL_SYN						= LENGYEL_STR;
		/// <summary>The usage syntax displayed in help for the "[L.]" keyword.</summary>
		public const String LEVY_SYN						= LEVY_STR;
		/// <summary>The usage syntax displayed in help for the "[Dz3]" keyword.</summary>
		public const String APERY_SYN						= APERY_STR;
		/// <summary>The usage syntax displayed in help for the "[A3n]" keyword.</summary>
		public const String MILLS_SYN						= MILLS_STR;
		/// <summary>The usage syntax displayed in help for the "[Bh]" keyword.</summary>
		public const String BACKHOUSE_SYN					= BACKHOUSE_STR;
		/// <summary>The usage syntax displayed in help for the "[Pt]" keyword.</summary>
		public const String PORTER_SYN						= PORTER_STR;
		/// <summary>The usage syntax displayed in help for the "[L2]" keyword.</summary>
		public const String LIEB_QUARE_ICE_SYN				= LIEB_QUARE_ICE_STR;
		/// <summary>The usage syntax displayed in help for the "[Nv]" keyword.</summary>
		public const String NIVEN_SYN						= NIVEN_STR;
		/// <summary>The usage syntax displayed in help for the "[Ks]" keyword.</summary>
		public const String SIERPINSKI_SYN					= SIERPINSKI_STR;
		/// <summary>The usage syntax displayed in help for the "[Kh]" keyword.</summary>
		public const String KHINCHIN_SYN					= KHINCHIN_STR;
		/// <summary>The usage syntax displayed in help for the "[FR]" keyword.</summary>
		public const String FRANSEN_ROBINSON_SYN			= FRANSEN_ROBINSON_STR;
		/// <summary>The usage syntax displayed in help for the "[La]" keyword.</summary>
		public const String LANDAU_SYN						= LANDAU_STR;
		/// <summary>The usage syntax displayed in help for the "[P2]" keyword.</summary>
		public const String PARABOLIC_SYN					= PARABOLIC_STR;
		/// <summary>The usage syntax displayed in help for the "[Om]" keyword.</summary>
		public const String OMEGA_SYN						= OMEGA_STR;
		/// <summary>The usage syntax displayed in help for the "[MRB]" keyword.</summary>
		public const String MRB_SYN							= MRB_STR;
		/// <summary>The usage syntax displayed in help for the "[li2]" keyword.</summary>
		public const String LI2_SYN							= LI2_STR;
		/// <summary>The usage syntax displayed in help for the "[EG]" keyword.</summary>
		public const String GOMPERTZ_SYN					= GOMPERTZ_STR;
		/* Physical Constants */
		/// <summary>The usage syntax displayed in help for the "[c]" keyword.</summary>
		public const String LIGHT_SPEED_SYN					= LIGHT_SPEED_STR;
		/// <summary>The usage syntax displayed in help for the "[G.]" keyword.</summary>
		public const String GRAVITATIONAL_CONSTANT_SYN		= GRAVITATIONAL_CONSTANT_STR;
		/// <summary>The usage syntax displayed in help for the "[g]" keyword.</summary>
		public const String GRAVIT_ACC_EARTH_SYN			= GRAVIT_ACC_EARTH_STR;
		/// <summary>The usage syntax displayed in help for the "[hP]" keyword.</summary>
		public const String PLANCK_CONSTANT_SYN				= PLANCK_CONSTANT_STR;
		/// <summary>The usage syntax displayed in help for the "[h-]" keyword.</summary>
		public const String PLANCK_CONSTANT_REDUCED_SYN		= PLANCK_CONSTANT_REDUCED_STR;
		/// <summary>The usage syntax displayed in help for the "[lP]" keyword.</summary>
		public const String PLANCK_LENGTH_SYN				= PLANCK_LENGTH_STR;
		/// <summary>The usage syntax displayed in help for the "[mP]" keyword.</summary>
		public const String PLANCK_MASS_SYN					= PLANCK_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[tP]" keyword.</summary>
		public const String PLANCK_TIME_SYN					= PLANCK_TIME_STR;
		/* AstronomicalConstants */
		/// <summary>The usage syntax displayed in help for the "[ly]" keyword.</summary>
		public const String LIGHT_YEAR_SYN					= LIGHT_YEAR_STR;
		/// <summary>The usage syntax displayed in help for the "[au]" keyword.</summary>
		public const String ASTRONOMICAL_UNIT_SYN			= ASTRONOMICAL_UNIT_STR;
		/// <summary>The usage syntax displayed in help for the "[pc]" keyword.</summary>
		public const String PARSEC_SYN						= PARSEC_STR;
		/// <summary>The usage syntax displayed in help for the "[kpc]" keyword.</summary>
		public const String KILOPARSEC_SYN					= KILOPARSEC_STR;
		/// <summary>The usage syntax displayed in help for the "[Earth-R-eq]" keyword.</summary>
		public const String EARTH_RADIUS_EQUATORIAL_SYN		= EARTH_RADIUS_EQUATORIAL_STR;
		/// <summary>The usage syntax displayed in help for the "[Earth-R-po]" keyword.</summary>
		public const String EARTH_RADIUS_POLAR_SYN			= EARTH_RADIUS_POLAR_STR;
		/// <summary>The usage syntax displayed in help for the "[Earth-R]" keyword.</summary>
		public const String EARTH_RADIUS_MEAN_SYN			= EARTH_RADIUS_MEAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Earth-M]" keyword.</summary>
		public const String EARTH_MASS_SYN					= EARTH_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Earth-D]" keyword.</summary>
		public const String EARTH_SEMI_MAJOR_AXIS_SYN		= EARTH_SEMI_MAJOR_AXIS_STR;
		/// <summary>The usage syntax displayed in help for the "[Moon-R]" keyword.</summary>
		public const String MOON_RADIUS_MEAN_SYN			= MOON_RADIUS_MEAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Moon-M]" keyword.</summary>
		public const String MOON_MASS_SYN					= MOON_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Moon-D]" keyword.</summary>
		public const String MONN_SEMI_MAJOR_AXIS_SYN		= MONN_SEMI_MAJOR_AXIS_STR;
		/// <summary>The usage syntax displayed in help for the "[Solar-R]" keyword.</summary>
		public const String SOLAR_RADIUS_SYN				= SOLAR_RADIUS_STR;
		/// <summary>The usage syntax displayed in help for the "[Solar-M]" keyword.</summary>
		public const String SOLAR_MASS_SYN					= SOLAR_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Mercury-R]" keyword.</summary>
		public const String MERCURY_RADIUS_MEAN_SYN			= MERCURY_RADIUS_MEAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Mercury-M]" keyword.</summary>
		public const String MERCURY_MASS_SYN				= MERCURY_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Mercury-D]" keyword.</summary>
		public const String MERCURY_SEMI_MAJOR_AXIS_SYN		= MERCURY_SEMI_MAJOR_AXIS_STR;
		/// <summary>The usage syntax displayed in help for the "[Venus-R]" keyword.</summary>
		public const String VENUS_RADIUS_MEAN_SYN			= VENUS_RADIUS_MEAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Venus-M]" keyword.</summary>
		public const String VENUS_MASS_SYN					= VENUS_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Venus-D]" keyword.</summary>
		public const String VENUS_SEMI_MAJOR_AXIS_SYN		= VENUS_SEMI_MAJOR_AXIS_STR;
		/// <summary>The usage syntax displayed in help for the "[Mars-R]" keyword.</summary>
		public const String MARS_RADIUS_MEAN_SYN			= MARS_RADIUS_MEAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Mars-M]" keyword.</summary>
		public const String MARS_MASS_SYN					= MARS_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Mars-D]" keyword.</summary>
		public const String MARS_SEMI_MAJOR_AXIS_SYN		= MARS_SEMI_MAJOR_AXIS_STR;
		/// <summary>The usage syntax displayed in help for the "[Jupiter-R]" keyword.</summary>
		public const String JUPITER_RADIUS_MEAN_SYN			= JUPITER_RADIUS_MEAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Jupiter-M]" keyword.</summary>
		public const String JUPITER_MASS_SYN				= JUPITER_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Jupiter-D]" keyword.</summary>
		public const String JUPITER_SEMI_MAJOR_AXIS_SYN		= JUPITER_SEMI_MAJOR_AXIS_STR;
		/// <summary>The usage syntax displayed in help for the "[Saturn-R]" keyword.</summary>
		public const String SATURN_RADIUS_MEAN_SYN			= SATURN_RADIUS_MEAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Saturn-M]" keyword.</summary>
		public const String SATURN_MASS_SYN					= SATURN_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Saturn-D]" keyword.</summary>
		public const String SATURN_SEMI_MAJOR_AXIS_SYN		= SATURN_SEMI_MAJOR_AXIS_STR;
		/// <summary>The usage syntax displayed in help for the "[Uranus-R]" keyword.</summary>
		public const String URANUS_RADIUS_MEAN_SYN			= URANUS_RADIUS_MEAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Uranus-M]" keyword.</summary>
		public const String URANUS_MASS_SYN					= URANUS_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Uranus-D]" keyword.</summary>
		public const String URANUS_SEMI_MAJOR_AXIS_SYN		= URANUS_SEMI_MAJOR_AXIS_STR;
		/// <summary>The usage syntax displayed in help for the "[Neptune-R]" keyword.</summary>
		public const String NEPTUNE_RADIUS_MEAN_SYN			= NEPTUNE_RADIUS_MEAN_STR;
		/// <summary>The usage syntax displayed in help for the "[Neptune-M]" keyword.</summary>
		public const String NEPTUNE_MASS_SYN				= NEPTUNE_MASS_STR;
		/// <summary>The usage syntax displayed in help for the "[Neptune-D]" keyword.</summary>
		public const String NEPTUNE_SEMI_MAJOR_AXIS_SYN		= NEPTUNE_SEMI_MAJOR_AXIS_STR;
		/* boolean values */
		/// <summary>The usage syntax displayed in help for the "[true]" keyword.</summary>
		public const String TRUE_SYN						= TRUE_STR;
		/// <summary>The usage syntax displayed in help for the "[false]" keyword.</summary>
		public const String FALSE_SYN						= FALSE_STR;
		/* automatic values */
		/// <summary>The usage syntax displayed in help for the "[npar]" keyword.</summary>
		public const String NPAR_SYN						= NPAR_STR;
		/* other values */
		/// <summary>The usage syntax displayed in help for the "[NaN]" keyword.</summary>
		public const String NAN_SYN							= NAN_STR;
        /*
		 * ConstantValue - tokens description.
		 */
        /// <summary>The localized description displayed in help for the "pi" keyword.</summary>
        public static String PI_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "e" keyword.</summary>
        public static String EULER_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[gam]" keyword.</summary>
        public static String EULER_MASCHERONI_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[phi]" keyword.</summary>
        public static String GOLDEN_RATIO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[PN]" keyword.</summary>
        public static String PLASTIC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[B*]" keyword.</summary>
        public static String EMBREE_TREFETHEN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[F'd]" keyword.</summary>
        public static String FEIGENBAUM_DELTA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[F'a]" keyword.</summary>
        public static String FEIGENBAUM_ALPHA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[C2]" keyword.</summary>
        public static String TWIN_PRIME_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[M1]" keyword.</summary>
        public static String MEISSEL_MERTEENS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[B2]" keyword.</summary>
        public static String BRAUN_TWIN_PRIME_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[B4]" keyword.</summary>
        public static String BRAUN_PRIME_QUADR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[BN'L]" keyword.</summary>
        public static String BRUIJN_NEWMAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Kat]" keyword.</summary>
        public static String CATALAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[K*]" keyword.</summary>
        public static String LANDAU_RAMANUJAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[K.]" keyword.</summary>
        public static String VISWANATH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[B'L]" keyword.</summary>
        public static String LEGENDRE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[RS'm]" keyword.</summary>
        public static String RAMANUJAN_SOLDNER_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[EB'e]" keyword.</summary>
        public static String ERDOS_BORWEIN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Bern]" keyword.</summary>
        public static String BERNSTEIN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[GKW'l]" keyword.</summary>
        public static String GAUSS_KUZMIN_WIRSING_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[HSM's]" keyword.</summary>
        public static String HAFNER_SARNAK_MCCURLEY_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[lm]" keyword.</summary>
        public static String GOLOMB_DICKMAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Cah]" keyword.</summary>
        public static String CAHEN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Ll]" keyword.</summary>
        public static String LAPLACE_LIMIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[AG]" keyword.</summary>
        public static String ALLADI_GRINSTEAD_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[L*]" keyword.</summary>
        public static String LENGYEL_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[L.]" keyword.</summary>
        public static String LEVY_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Dz3]" keyword.</summary>
        public static String APERY_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[A3n]" keyword.</summary>
        public static String MILLS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Bh]" keyword.</summary>
        public static String BACKHOUSE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Pt]" keyword.</summary>
        public static String PORTER_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[L2]" keyword.</summary>
        public static String LIEB_QUARE_ICE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Nv]" keyword.</summary>
        public static String NIVEN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Ks]" keyword.</summary>
        public static String SIERPINSKI_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Kh]" keyword.</summary>
        public static String KHINCHIN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[FR]" keyword.</summary>
        public static String FRANSEN_ROBINSON_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[La]" keyword.</summary>
        public static String LANDAU_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[P2]" keyword.</summary>
        public static String PARABOLIC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Om]" keyword.</summary>
        public static String OMEGA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[MRB]" keyword.</summary>
        public static String MRB_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[li2]" keyword.</summary>
        public static String LI2_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[EG]" keyword.</summary>
        public static String GOMPERTZ_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[c]" keyword.</summary>
        public static String LIGHT_SPEED_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[G.]" keyword.</summary>
        public static String GRAVITATIONAL_CONSTANT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[g]" keyword.</summary>
        public static String GRAVIT_ACC_EARTH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[hP]" keyword.</summary>
        public static String PLANCK_CONSTANT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[h-]" keyword.</summary>
        public static String PLANCK_CONSTANT_REDUCED_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[lP]" keyword.</summary>
        public static String PLANCK_LENGTH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[mP]" keyword.</summary>
        public static String PLANCK_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[tP]" keyword.</summary>
        public static String PLANCK_TIME_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[ly]" keyword.</summary>
        public static String LIGHT_YEAR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[au]" keyword.</summary>
        public static String ASTRONOMICAL_UNIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[pc]" keyword.</summary>
        public static String PARSEC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[kpc]" keyword.</summary>
        public static String KILOPARSEC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Earth-R-eq]" keyword.</summary>
        public static String EARTH_RADIUS_EQUATORIAL_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Earth-R-po]" keyword.</summary>
        public static String EARTH_RADIUS_POLAR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Earth-R]" keyword.</summary>
        public static String EARTH_RADIUS_MEAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Earth-M]" keyword.</summary>
        public static String EARTH_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Earth-D]" keyword.</summary>
        public static String EARTH_SEMI_MAJOR_AXIS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Moon-R]" keyword.</summary>
        public static String MOON_RADIUS_MEAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Moon-M]" keyword.</summary>
        public static String MOON_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the moon semi major axis keyword.</summary>
        public static String MOON_SEMI_MAJOR_AXIS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Solar-R]" keyword.</summary>
        public static String SOLAR_RADIUS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Solar-M]" keyword.</summary>
        public static String SOLAR_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Mercury-R]" keyword.</summary>
        public static String MERCURY_RADIUS_MEAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Mercury-M]" keyword.</summary>
        public static String MERCURY_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Mercury-D]" keyword.</summary>
        public static String MERCURY_SEMI_MAJOR_AXIS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Venus-R]" keyword.</summary>
        public static String VENUS_RADIUS_MEAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Venus-M]" keyword.</summary>
        public static String VENUS_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Venus-D]" keyword.</summary>
        public static String VENUS_SEMI_MAJOR_AXIS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Mars-R]" keyword.</summary>
        public static String MARS_RADIUS_MEAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Mars-M]" keyword.</summary>
        public static String MARS_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Mars-D]" keyword.</summary>
        public static String MARS_SEMI_MAJOR_AXIS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Jupiter-R]" keyword.</summary>
        public static String JUPITER_RADIUS_MEAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Jupiter-M]" keyword.</summary>
        public static String JUPITER_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Jupiter-D]" keyword.</summary>
        public static String JUPITER_SEMI_MAJOR_AXIS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Saturn-R]" keyword.</summary>
        public static String SATURN_RADIUS_MEAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Saturn-M]" keyword.</summary>
        public static String SATURN_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Saturn-D]" keyword.</summary>
        public static String SATURN_SEMI_MAJOR_AXIS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Uranus-R]" keyword.</summary>
        public static String URANUS_RADIUS_MEAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Uranus-M]" keyword.</summary>
        public static String URANUS_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Uranus-D]" keyword.</summary>
        public static String URANUS_SEMI_MAJOR_AXIS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Neptune-R]" keyword.</summary>
        public static String NEPTUNE_RADIUS_MEAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Neptune-M]" keyword.</summary>
        public static String NEPTUNE_MASS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Neptune-D]" keyword.</summary>
        public static String NEPTUNE_SEMI_MAJOR_AXIS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[true]" keyword.</summary>
        public static String TRUE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[false]" keyword.</summary>
        public static String FALSE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[npar]" keyword.</summary>
        public static String NPAR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[NaN]" keyword.</summary>
        public static String NAN_DESC = ParserSymbol.NA;

        /*
		 * ConstantValue - since.
		 */
        /// <summary>The version in which the "pi" keyword was introduced.</summary>
        public const String PI_SINCE						= mXparser.NAMEv10;
		/// <summary>The version in which the "π" keyword was introduced.</summary>
		public const String PI_SINCE_UNI_1					= mXparser.NAMEv50;
		/// <summary>The version in which the "ℼ" keyword was introduced.</summary>
		public const String PI_SINCE_UNI_2					= mXparser.NAMEv50;
		/// <summary>The version in which the "e" keyword was introduced.</summary>
		public const String EULER_SINCE						= mXparser.NAMEv10;
		/// <summary>The version in which the "ℯ" keyword was introduced.</summary>
		public const String EULER_SINCE_UNI_1				= mXparser.NAMEv50;
		/// <summary>The version in which the "ⅇ" keyword was introduced.</summary>
		public const String EULER_SINCE_UNI_2				= mXparser.NAMEv50;
		/// <summary>The version in which the "[gam]" keyword was introduced.</summary>
		public const String EULER_MASCHERONI_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[phi]" keyword was introduced.</summary>
		public const String GOLDEN_RATIO_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "[PN]" keyword was introduced.</summary>
		public const String PLASTIC_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[B*]" keyword was introduced.</summary>
		public const String EMBREE_TREFETHEN_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[F'd]" keyword was introduced.</summary>
		public const String FEIGENBAUM_DELTA_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[F'a]" keyword was introduced.</summary>
		public const String FEIGENBAUM_ALPHA_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[C2]" keyword was introduced.</summary>
		public const String TWIN_PRIME_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "[M1]" keyword was introduced.</summary>
		public const String MEISSEL_MERTEENS_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[B2]" keyword was introduced.</summary>
		public const String BRAUN_TWIN_PRIME_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[B4]" keyword was introduced.</summary>
		public const String BRAUN_PRIME_QUADR_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[BN'L]" keyword was introduced.</summary>
		public const String BRUIJN_NEWMAN_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "[Kat]" keyword was introduced.</summary>
		public const String CATALAN_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[K*]" keyword was introduced.</summary>
		public const String LANDAU_RAMANUJAN_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[K.]" keyword was introduced.</summary>
		public const String VISWANATH_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[B'L]" keyword was introduced.</summary>
		public const String LEGENDRE_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[RS'm]" keyword was introduced.</summary>
		public const String RAMANUJAN_SOLDNER_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[EB'e]" keyword was introduced.</summary>
		public const String ERDOS_BORWEIN_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "[Bern]" keyword was introduced.</summary>
		public const String BERNSTEIN_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[GKW'l]" keyword was introduced.</summary>
		public const String GAUSS_KUZMIN_WIRSING_SINCE		= mXparser.NAMEv10;
		/// <summary>The version in which the "[HSM's]" keyword was introduced.</summary>
		public const String HAFNER_SARNAK_MCCURLEY_SINCE	= mXparser.NAMEv10;
		/// <summary>The version in which the "[lm]" keyword was introduced.</summary>
		public const String GOLOMB_DICKMAN_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[Cah]" keyword was introduced.</summary>
		public const String CAHEN_SINCE						= mXparser.NAMEv10;
		/// <summary>The version in which the "[Ll]" keyword was introduced.</summary>
		public const String LAPLACE_LIMIT_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "[AG]" keyword was introduced.</summary>
		public const String ALLADI_GRINSTEAD_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[L*]" keyword was introduced.</summary>
		public const String LENGYEL_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[L.]" keyword was introduced.</summary>
		public const String LEVY_SINCE						= mXparser.NAMEv10;
		/// <summary>The version in which the "[Dz3]" keyword was introduced.</summary>
		public const String APERY_SINCE						= mXparser.NAMEv10;
		/// <summary>The version in which the "[A3n]" keyword was introduced.</summary>
		public const String MILLS_SINCE						= mXparser.NAMEv10;
		/// <summary>The version in which the "[Bh]" keyword was introduced.</summary>
		public const String BACKHOUSE_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[Pt]" keyword was introduced.</summary>
		public const String PORTER_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[L2]" keyword was introduced.</summary>
		public const String LIEB_QUARE_ICE_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[Nv]" keyword was introduced.</summary>
		public const String NIVEN_SINCE						= mXparser.NAMEv10;
		/// <summary>The version in which the "[Ks]" keyword was introduced.</summary>
		public const String SIERPINSKI_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "[Kh]" keyword was introduced.</summary>
		public const String KHINCHIN_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[FR]" keyword was introduced.</summary>
		public const String FRANSEN_ROBINSON_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "[La]" keyword was introduced.</summary>
		public const String LANDAU_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[P2]" keyword was introduced.</summary>
		public const String PARABOLIC_SINCE					= mXparser.NAMEv10;
		/// <summary>The version in which the "[Om]" keyword was introduced.</summary>
		public const String OMEGA_SINCE						= mXparser.NAMEv10;
		/// <summary>The version in which the "[MRB]" keyword was introduced.</summary>
		public const String MRB_SINCE						= mXparser.NAMEv10;
		/// <summary>The version in which the "[li2]" keyword was introduced.</summary>
		public const String LI2_SINCE						= mXparser.NAMEv23;
		/// <summary>The version in which the "[EG]" keyword was introduced.</summary>
		public const String GOMPERTZ_SINCE					= mXparser.NAMEv23;
		/* Physical Constants */
		/// <summary>The version in which the "[c]" keyword was introduced.</summary>
		public const String LIGHT_SPEED_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[G.]" keyword was introduced.</summary>
		public const String GRAVITATIONAL_CONSTANT_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[g]" keyword was introduced.</summary>
		public const String GRAVIT_ACC_EARTH_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[hP]" keyword was introduced.</summary>
		public const String PLANCK_CONSTANT_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[h-]" keyword was introduced.</summary>
		public const String PLANCK_CONSTANT_REDUCED_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[lP]" keyword was introduced.</summary>
		public const String PLANCK_LENGTH_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[mP]" keyword was introduced.</summary>
		public const String PLANCK_MASS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[tP]" keyword was introduced.</summary>
		public const String PLANCK_TIME_SINCE				= mXparser.NAMEv40;
		/* AstronomicalConstants */
		/// <summary>The version in which the "[ly]" keyword was introduced.</summary>
		public const String LIGHT_YEAR_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[au]" keyword was introduced.</summary>
		public const String ASTRONOMICAL_UNIT_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[pc]" keyword was introduced.</summary>
		public const String PARSEC_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[kpc]" keyword was introduced.</summary>
		public const String KILOPARSEC_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Earth-R-eq]" keyword was introduced.</summary>
		public const String EARTH_RADIUS_EQUATORIAL_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[Earth-R-po]" keyword was introduced.</summary>
		public const String EARTH_RADIUS_POLAR_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Earth-R]" keyword was introduced.</summary>
		public const String EARTH_RADIUS_MEAN_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[Earth-M]" keyword was introduced.</summary>
		public const String EARTH_MASS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Earth-D]" keyword was introduced.</summary>
		public const String EARTH_SEMI_MAJOR_AXIS_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Moon-R]" keyword was introduced.</summary>
		public const String MOON_RADIUS_MEAN_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[Moon-M]" keyword was introduced.</summary>
		public const String MOON_MASS_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[Moon-D]" keyword was introduced.</summary>
		public const String MONN_SEMI_MAJOR_AXIS_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Solar-R]" keyword was introduced.</summary>
		public const String SOLAR_RADIUS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Solar-M]" keyword was introduced.</summary>
		public const String SOLAR_MASS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Mercury-R]" keyword was introduced.</summary>
		public const String MERCURY_RADIUS_MEAN_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Mercury-M]" keyword was introduced.</summary>
		public const String MERCURY_MASS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Mercury-D]" keyword was introduced.</summary>
		public const String MERCURY_SEMI_MAJOR_AXIS_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[Venus-R]" keyword was introduced.</summary>
		public const String VENUS_RADIUS_MEAN_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[Venus-M]" keyword was introduced.</summary>
		public const String VENUS_MASS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Venus-D]" keyword was introduced.</summary>
		public const String VENUS_SEMI_MAJOR_AXIS_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Mars-R]" keyword was introduced.</summary>
		public const String MARS_RADIUS_MEAN_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[Mars-M]" keyword was introduced.</summary>
		public const String MARS_MASS_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[Mars-D]" keyword was introduced.</summary>
		public const String MARS_SEMI_MAJOR_AXIS_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Jupiter-R]" keyword was introduced.</summary>
		public const String JUPITER_RADIUS_MEAN_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Jupiter-M]" keyword was introduced.</summary>
		public const String JUPITER_MASS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Jupiter-D]" keyword was introduced.</summary>
		public const String JUPITER_SEMI_MAJOR_AXIS_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[Saturn-R]" keyword was introduced.</summary>
		public const String SATURN_RADIUS_MEAN_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Saturn-M]" keyword was introduced.</summary>
		public const String SATURN_MASS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Saturn-D]" keyword was introduced.</summary>
		public const String SATURN_SEMI_MAJOR_AXIS_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[Uranus-R]" keyword was introduced.</summary>
		public const String URANUS_RADIUS_MEAN_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Uranus-M]" keyword was introduced.</summary>
		public const String URANUS_MASS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Uranus-D]" keyword was introduced.</summary>
		public const String URANUS_SEMI_MAJOR_AXIS_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[Neptune-R]" keyword was introduced.</summary>
		public const String NEPTUNE_RADIUS_MEAN_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[Neptune-M]" keyword was introduced.</summary>
		public const String NEPTUNE_MASS_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Neptune-D]" keyword was introduced.</summary>
		public const String NEPTUNE_SEMI_MAJOR_AXIS_SINCE	= mXparser.NAMEv40;
		/* boolean values */
		/// <summary>The version in which the "[true]" keyword was introduced.</summary>
		public const String TRUE_SINCE						= mXparser.NAMEv41;
		/// <summary>The version in which the "[false]" keyword was introduced.</summary>
		public const String FALSE_SINCE						= mXparser.NAMEv41;
		/* automatic values */
		/// <summary>The version in which the "[npar]" keyword was introduced.</summary>
		public const String NPAR_SINCE						= mXparser.NAMEv42;
		/* other values */
		/// <summary>The version in which the "[NaN]" keyword was introduced.</summary>
		public const String NAN_SINCE						= mXparser.NAMEv41;
	}
}