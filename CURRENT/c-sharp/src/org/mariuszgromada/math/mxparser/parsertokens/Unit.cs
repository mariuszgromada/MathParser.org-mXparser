/*
 * @(#)Unit.cs        6.2.0    2026-11-13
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
	/// <summary>Units - mXparser tokens definition.</summary>
	/// <remarks><para>Author: <b>Mariusz Gromada</b><br/>
	///                 <a href="https://mathparser.org">MathParser.org - mXparser project page</a><br/>
	///                 <a href="https://github.com/mariuszgromada/MathParser.org-mXparser">mXparser on GitHub</a><br/>
	///                 <a href="https://payhip.com/INFIMA">INFIMA place to purchase a commercial MathParser.org-mXparser software license</a><br/>
	///                 <a href="mailto:info@mathparser.org">info@mathparser.org</a><br/>
	///                 <a href="https://scalarmath.org/">ScalarMath.org - a powerful math engine and math scripting language</a><br/>
	///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.lite">Scalar Lite</a><br/>
	///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.pro">Scalar Pro</a><br/>
	///                 <a href="https://mathspace.pl">MathSpace.pl</a><br/></para><para>Version: 6.2.0</para></remarks>
	public sealed class Unit {
		/*
		 * Unit - token type id.
		 */
		/// <summary>The identifier of this token family.</summary>
		public const int TYPE_ID = 12;
        /// <summary>The localized name of this token family.</summary>
        public static String TYPE_DESC = ParserSymbol.NA;
        /*
		 * Unit - tokens id.
		 */
        /* Ratio, Fraction */
        /// <summary>The token identifier for the "[%]" keyword.</summary>
        public const int PERC_ID				= 1;
		/// <summary>The token identifier for the "[%%]" keyword.</summary>
		public const int PERM_ID				= 2;
		/* Metric prefixes */
		/// <summary>The token identifier for the "[Y]" keyword.</summary>
		public const int YOTTA_ID				= 101;
		/// <summary>The token identifier for the "[Z]" keyword.</summary>
		public const int ZETTA_ID				= 102;
		/// <summary>The token identifier for the "[E]" keyword.</summary>
		public const int EXA_ID					= 103;
		/// <summary>The token identifier for the "[P]" keyword.</summary>
		public const int PETA_ID				= 104;
		/// <summary>The token identifier for the "[T]" keyword.</summary>
		public const int TERA_ID				= 105;
		/// <summary>The token identifier for the "[G]" keyword.</summary>
		public const int GIGA_ID				= 106;
		/// <summary>The token identifier for the "[M]" keyword.</summary>
		public const int MEGA_ID				= 107;
		/// <summary>The token identifier for the "[k]" keyword.</summary>
		public const int KILO_ID				= 108;
		/// <summary>The token identifier for the "[hecto]" keyword.</summary>
		public const int HECTO_ID				= 109;
		/// <summary>The token identifier for the "[deca]" keyword.</summary>
		public const int DECA_ID				= 110;
		/// <summary>The token identifier for the "[deci]" keyword.</summary>
		public const int DECI_ID				= 111;
		/// <summary>The token identifier for the "[centi]" keyword.</summary>
		public const int CENTI_ID				= 112;
		/// <summary>The token identifier for the "[milli]" keyword.</summary>
		public const int MILLI_ID				= 113;
		/// <summary>The token identifier for the "[mic]" keyword.</summary>
		public const int MICRO_ID				= 114;
		/// <summary>The token identifier for the "[n]" keyword.</summary>
		public const int NANO_ID				= 115;
		/// <summary>The token identifier for the "[p]" keyword.</summary>
		public const int PICO_ID				= 116;
		/// <summary>The token identifier for the "[f]" keyword.</summary>
		public const int FEMTO_ID				= 117;
		/// <summary>The token identifier for the "[a]" keyword.</summary>
		public const int ATTO_ID				= 118;
		/// <summary>The token identifier for the "[z]" keyword.</summary>
		public const int ZEPTO_ID				= 119;
		/// <summary>The token identifier for the "[y]" keyword.</summary>
		public const int YOCTO_ID				= 120;
		/* Units of length / distance */
		/// <summary>The token identifier for the "[m]" keyword.</summary>
		public const int METRE_ID				= 201;
		/// <summary>The token identifier for the "[km]" keyword.</summary>
		public const int KILOMETRE_ID			= 202;
		/// <summary>The token identifier for the "[cm]" keyword.</summary>
		public const int CENTIMETRE_ID			= 203;
		/// <summary>The token identifier for the "[mm]" keyword.</summary>
		public const int MILLIMETRE_ID			= 204;
		/// <summary>The token identifier for the "[inch]" keyword.</summary>
		public const int INCH_ID				= 205;
		/// <summary>The token identifier for the "[yd]" keyword.</summary>
		public const int YARD_ID				= 206;
		/// <summary>The token identifier for the "[ft]" keyword.</summary>
		public const int FEET_ID				= 207;
		/// <summary>The token identifier for the "[mile]" keyword.</summary>
		public const int MILE_ID				= 208;
		/// <summary>The token identifier for the "[nmi]" keyword.</summary>
		public const int NAUTICAL_MILE_ID		= 209;
		/* Units of area */
		/// <summary>The token identifier for the "[m2]" keyword.</summary>
		public const int METRE2_ID				= 301;
		/// <summary>The token identifier for the "[cm2]" keyword.</summary>
		public const int CENTIMETRE2_ID			= 302;
		/// <summary>The token identifier for the "[mm2]" keyword.</summary>
		public const int MILLIMETRE2_ID			= 303;
		/// <summary>The token identifier for the "[are]" keyword.</summary>
		public const int ARE_ID					= 304;
		/// <summary>The token identifier for the "[ha]" keyword.</summary>
		public const int HECTARE_ID				= 305;
		/// <summary>The token identifier for the "[acre]" keyword.</summary>
		public const int ACRE_ID				= 306;
		/// <summary>The token identifier for the "[km2]" keyword.</summary>
		public const int KILOMETRE2_ID			= 307;
		/* Units of volume */
		/// <summary>The token identifier for the "[mm3]" keyword.</summary>
		public const int MILLIMETRE3_ID			= 401;
		/// <summary>The token identifier for the "[cm3]" keyword.</summary>
		public const int CENTIMETRE3_ID			= 402;
		/// <summary>The token identifier for the "[m3]" keyword.</summary>
		public const int METRE3_ID				= 403;
		/// <summary>The token identifier for the "[km3]" keyword.</summary>
		public const int KILOMETRE3_ID			= 404;
		/// <summary>The token identifier for the "[ml]" keyword.</summary>
		public const int MILLILITRE_ID			= 405;
		/// <summary>The token identifier for the "[l]" keyword.</summary>
		public const int LITRE_ID				= 406;
		/// <summary>The token identifier for the "[gall]" keyword.</summary>
		public const int GALLON_ID				= 407;
		/// <summary>The token identifier for the "[pint]" keyword.</summary>
		public const int PINT_ID				= 408;
		/* Units of time */
		/// <summary>The token identifier for the "[s]" keyword.</summary>
		public const int SECOND_ID				= 501;
		/// <summary>The token identifier for the "[ms]" keyword.</summary>
		public const int MILLISECOND_ID			= 502;
		/// <summary>The token identifier for the "[min]" keyword.</summary>
		public const int MINUTE_ID				= 503;
		/// <summary>The token identifier for the "[h]" keyword.</summary>
		public const int HOUR_ID				= 504;
		/// <summary>The token identifier for the "[day]" keyword.</summary>
		public const int DAY_ID					= 505;
		/// <summary>The token identifier for the "[week]" keyword.</summary>
		public const int WEEK_ID				= 506;
		/// <summary>The token identifier for the "[yearj]" keyword.</summary>
		public const int JULIAN_YEAR_ID			= 507;
		/* Units of mass */
		/// <summary>The token identifier for the "[kg]" keyword.</summary>
		public const int KILOGRAM_ID			= 508;
		/// <summary>The token identifier for the "[gr]" keyword.</summary>
		public const int GRAM_ID				= 509;
		/// <summary>The token identifier for the "[mg]" keyword.</summary>
		public const int MILLIGRAM_ID			= 510;
		/// <summary>The token identifier for the "[dag]" keyword.</summary>
		public const int DECAGRAM_ID			= 511;
		/// <summary>The token identifier for the "[t]" keyword.</summary>
		public const int TONNE_ID				= 512;
		/// <summary>The token identifier for the "[oz]" keyword.</summary>
		public const int OUNCE_ID				= 513;
		/// <summary>The token identifier for the "[lb]" keyword.</summary>
		public const int POUND_ID				= 514;
		/* Units of information */
		/// <summary>The token identifier for the "[b]" keyword.</summary>
		public const int BIT_ID					= 601;
		/// <summary>The token identifier for the "[kb]" keyword.</summary>
		public const int KILOBIT_ID				= 602;
		/// <summary>The token identifier for the "[Mb]" keyword.</summary>
		public const int MEGABIT_ID				= 603;
		/// <summary>The token identifier for the "[Gb]" keyword.</summary>
		public const int GIGABIT_ID				= 604;
		/// <summary>The token identifier for the "[Tb]" keyword.</summary>
		public const int TERABIT_ID				= 605;
		/// <summary>The token identifier for the "[Pb]" keyword.</summary>
		public const int PETABIT_ID				= 606;
		/// <summary>The token identifier for the "[Eb]" keyword.</summary>
		public const int EXABIT_ID				= 607;
		/// <summary>The token identifier for the "[Zb]" keyword.</summary>
		public const int ZETTABIT_ID			= 608;
		/// <summary>The token identifier for the "[Yb]" keyword.</summary>
		public const int YOTTABIT_ID			= 609;
		/// <summary>The token identifier for the "[B]" keyword.</summary>
		public const int BYTE_ID				= 610;
		/// <summary>The token identifier for the "[kB]" keyword.</summary>
		public const int KILOBYTE_ID			= 611;
		/// <summary>The token identifier for the "[MB]" keyword.</summary>
		public const int MEGABYTE_ID			= 612;
		/// <summary>The token identifier for the "[GB]" keyword.</summary>
		public const int GIGABYTE_ID			= 613;
		/// <summary>The token identifier for the "[TB]" keyword.</summary>
		public const int TERABYTE_ID			= 614;
		/// <summary>The token identifier for the "[PB]" keyword.</summary>
		public const int PETABYTE_ID			= 615;
		/// <summary>The token identifier for the "[EB]" keyword.</summary>
		public const int EXABYTE_ID				= 616;
		/// <summary>The token identifier for the "[ZB]" keyword.</summary>
		public const int ZETTABYTE_ID			= 617;
		/// <summary>The token identifier for the "[YB]" keyword.</summary>
		public const int YOTTABYTE_ID			= 618;
		/* Units of energy */
		/// <summary>The token identifier for the "[J]" keyword.</summary>
		public const int JOULE_ID				= 701;
		/// <summary>The token identifier for the "[eV]" keyword.</summary>
		public const int ELECTRONO_VOLT_ID		= 702;
		/// <summary>The token identifier for the "[keV]" keyword.</summary>
		public const int KILO_ELECTRONO_VOLT_ID	= 703;
		/// <summary>The token identifier for the "[MeV]" keyword.</summary>
		public const int MEGA_ELECTRONO_VOLT_ID	= 704;
		/// <summary>The token identifier for the "[GeV]" keyword.</summary>
		public const int GIGA_ELECTRONO_VOLT_ID	= 705;
		/// <summary>The token identifier for the "[TeV]" keyword.</summary>
		public const int TERA_ELECTRONO_VOLT_ID	= 706;
		/* Units of speed */
		/// <summary>The token identifier for the "[m/s]" keyword.</summary>
		public const int METRE_PER_SECOND_ID	= 801;
		/// <summary>The token identifier for the "[km/h]" keyword.</summary>
		public const int KILOMETRE_PER_HOUR_ID	= 802;
		/// <summary>The token identifier for the "[mi/h]" keyword.</summary>
		public const int MILE_PER_HOUR_ID		= 803;
		/// <summary>The token identifier for the "[knot]" keyword.</summary>
		public const int KNOT_ID				= 804;
		/* Units of acceleration */
		/// <summary>The token identifier for the "[m/s2]" keyword.</summary>
		public const int METRE_PER_SECOND2_ID	= 901;
		/// <summary>The token identifier for the "[km/h2]" keyword.</summary>
		public const int KILOMETRE_PER_HOUR2_ID	= 902;
		/// <summary>The token identifier for the "[mi/h2]" keyword.</summary>
		public const int MILE_PER_HOUR2_ID		= 903;
		/* Units of angle */
		/// <summary>The token identifier for the "[rad]" keyword.</summary>
		public const int RADIAN_ARC_ID			= 1001;
		/// <summary>The token identifier for the "[deg]" keyword.</summary>
		public const int DEGREE_ARC_ID			= 1002;
		/// <summary>The token identifier for the "[']" keyword.</summary>
		public const int MINUTE_ARC_ID			= 1003;
		/// <summary>The token identifier for the "['']" keyword.</summary>
		public const int SECOND_ARC_ID			= 1004;
		/*
		 * Unit - tokens key words.
		 */
		/* Ratio, Fraction */
		/// <summary>The parser spelling for the "[%]" keyword.</summary>
		public const String PERC_STR				= "[%]";
		/// <summary>The parser spelling for the "[%%]" keyword.</summary>
		public const String PERM_STR				= "[%%]";
		/* Metric prefixes */
		/// <summary>The parser spelling for the "[Y]" keyword.</summary>
		public const String YOTTA_STR				= "[Y]";
		/// <summary>The parser spelling for the "[sept]" keyword.</summary>
		public const String YOTTA_SEPT_STR			= "[sept]";
		/// <summary>The parser spelling for the "[Z]" keyword.</summary>
		public const String ZETTA_STR				= "[Z]";
		/// <summary>The parser spelling for the "[sext]" keyword.</summary>
		public const String ZETTA_SEXT_STR			= "[sext]";
		/// <summary>The parser spelling for the "[E]" keyword.</summary>
		public const String EXA_STR					= "[E]";
		/// <summary>The parser spelling for the "[quint]" keyword.</summary>
		public const String EXA_QUINT_STR			= "[quint]";
		/// <summary>The parser spelling for the "[P]" keyword.</summary>
		public const String PETA_STR				= "[P]";
		/// <summary>The parser spelling for the "[quad]" keyword.</summary>
		public const String PETA_QUAD_STR			= "[quad]";
		/// <summary>The parser spelling for the "[T]" keyword.</summary>
		public const String TERA_STR				= "[T]";
		/// <summary>The parser spelling for the "[tril]" keyword.</summary>
		public const String TERA_TRIL_STR			= "[tril]";
		/// <summary>The parser spelling for the "[G]" keyword.</summary>
		public const String GIGA_STR				= "[G]";
		/// <summary>The parser spelling for the "[bil]" keyword.</summary>
		public const String GIGA_BIL_STR			= "[bil]";
		/// <summary>The parser spelling for the "[M]" keyword.</summary>
		public const String MEGA_STR				= "[M]";
		/// <summary>The parser spelling for the "[mil]" keyword.</summary>
		public const String MEGA_MIL_STR			= "[mil]";
		/// <summary>The parser spelling for the "[k]" keyword.</summary>
		public const String KILO_STR				= "[k]";
		/// <summary>The parser spelling for the "[th]" keyword.</summary>
		public const String KILO_TH_STR				= "[th]";
		/// <summary>The parser spelling for the "[hecto]" keyword.</summary>
		public const String HECTO_STR				= "[hecto]";
		/// <summary>The parser spelling for the "[hund]" keyword.</summary>
		public const String HECTO_HUND_STR			= "[hund]";
		/// <summary>The parser spelling for the "[deca]" keyword.</summary>
		public const String DECA_STR				= "[deca]";
		/// <summary>The parser spelling for the "[ten]" keyword.</summary>
		public const String DECA_TEN_STR			= "[ten]";
		/// <summary>The parser spelling for the "[deci]" keyword.</summary>
		public const String DECI_STR				= "[deci]";
		/// <summary>The parser spelling for the "[centi]" keyword.</summary>
		public const String CENTI_STR				= "[centi]";
		/// <summary>The parser spelling for the "[milli]" keyword.</summary>
		public const String MILLI_STR				= "[milli]";
		/// <summary>The parser spelling for the "[mic]" keyword.</summary>
		public const String MICRO_STR				= "[mic]";
		/// <summary>The parser spelling for the "[n]" keyword.</summary>
		public const String NANO_STR				= "[n]";
		/// <summary>The parser spelling for the "[p]" keyword.</summary>
		public const String PICO_STR				= "[p]";
		/// <summary>The parser spelling for the "[f]" keyword.</summary>
		public const String FEMTO_STR				= "[f]";
		/// <summary>The parser spelling for the "[a]" keyword.</summary>
		public const String ATTO_STR				= "[a]";
		/// <summary>The parser spelling for the "[z]" keyword.</summary>
		public const String ZEPTO_STR				= "[z]";
		/// <summary>The parser spelling for the "[y]" keyword.</summary>
		public const String YOCTO_STR				= "[y]";
		/* Units of length / distance */
		/// <summary>The parser spelling for the "[m]" keyword.</summary>
		public const String METRE_STR				= "[m]";
		/// <summary>The parser spelling for the "[km]" keyword.</summary>
		public const String KILOMETRE_STR			= "[km]";
		/// <summary>The parser spelling for the "[cm]" keyword.</summary>
		public const String CENTIMETRE_STR			= "[cm]";
		/// <summary>The parser spelling for the "[mm]" keyword.</summary>
		public const String MILLIMETRE_STR			= "[mm]";
		/// <summary>The parser spelling for the "[inch]" keyword.</summary>
		public const String INCH_STR				= "[inch]";
		/// <summary>The parser spelling for the "[yd]" keyword.</summary>
		public const String YARD_STR				= "[yd]";
		/// <summary>The parser spelling for the "[ft]" keyword.</summary>
		public const String FEET_STR				= "[ft]";
		/// <summary>The parser spelling for the "[mile]" keyword.</summary>
		public const String MILE_STR				= "[mile]";
		/// <summary>The parser spelling for the "[nmi]" keyword.</summary>
		public const String NAUTICAL_MILE_STR		= "[nmi]";
		/* Units of area */
		/// <summary>The parser spelling for the "[m2]" keyword.</summary>
		public const String METRE2_STR				= "[m2]";
		/// <summary>The parser spelling for the "[cm2]" keyword.</summary>
		public const String CENTIMETRE2_STR			= "[cm2]";
		/// <summary>The parser spelling for the "[mm2]" keyword.</summary>
		public const String MILLIMETRE2_STR			= "[mm2]";
		/// <summary>The parser spelling for the "[are]" keyword.</summary>
		public const String ARE_STR					= "[are]";
		/// <summary>The parser spelling for the "[ha]" keyword.</summary>
		public const String HECTARE_STR				= "[ha]";
		/// <summary>The parser spelling for the "[acre]" keyword.</summary>
		public const String ACRE_STR				= "[acre]";
		/// <summary>The parser spelling for the "[km2]" keyword.</summary>
		public const String KILOMETRE2_STR			= "[km2]";
		/* Units of volume */
		/// <summary>The parser spelling for the "[mm3]" keyword.</summary>
		public const String MILLIMETRE3_STR			= "[mm3]";
		/// <summary>The parser spelling for the "[cm3]" keyword.</summary>
		public const String CENTIMETRE3_STR			= "[cm3]";
		/// <summary>The parser spelling for the "[m3]" keyword.</summary>
		public const String METRE3_STR				= "[m3]";
		/// <summary>The parser spelling for the "[km3]" keyword.</summary>
		public const String KILOMETRE3_STR			= "[km3]";
		/// <summary>The parser spelling for the "[ml]" keyword.</summary>
		public const String MILLILITRE_STR			= "[ml]";
		/// <summary>The parser spelling for the "[l]" keyword.</summary>
		public const String LITRE_STR				= "[l]";
		/// <summary>The parser spelling for the "[gall]" keyword.</summary>
		public const String GALLON_STR				= "[gall]";
		/// <summary>The parser spelling for the "[pint]" keyword.</summary>
		public const String PINT_STR				= "[pint]";
		/* Units of time */
		/// <summary>The parser spelling for the "[s]" keyword.</summary>
		public const String SECOND_STR				= "[s]";
		/// <summary>The parser spelling for the "[ms]" keyword.</summary>
		public const String MILLISECOND_STR			= "[ms]";
		/// <summary>The parser spelling for the "[min]" keyword.</summary>
		public const String MINUTE_STR				= "[min]";
		/// <summary>The parser spelling for the "[h]" keyword.</summary>
		public const String HOUR_STR				= "[h]";
		/// <summary>The parser spelling for the "[day]" keyword.</summary>
		public const String DAY_STR					= "[day]";
		/// <summary>The parser spelling for the "[week]" keyword.</summary>
		public const String WEEK_STR				= "[week]";
		/// <summary>The parser spelling for the "[yearj]" keyword.</summary>
		public const String JULIAN_YEAR_STR			= "[yearj]";
		/* Units of mass */
		/// <summary>The parser spelling for the "[kg]" keyword.</summary>
		public const String KILOGRAM_STR			= "[kg]";
		/// <summary>The parser spelling for the "[gr]" keyword.</summary>
		public const String GRAM_STR				= "[gr]";
		/// <summary>The parser spelling for the "[mg]" keyword.</summary>
		public const String MILLIGRAM_STR			= "[mg]";
		/// <summary>The parser spelling for the "[dag]" keyword.</summary>
		public const String DECAGRAM_STR			= "[dag]";
		/// <summary>The parser spelling for the "[t]" keyword.</summary>
		public const String TONNE_STR				= "[t]";
		/// <summary>The parser spelling for the "[oz]" keyword.</summary>
		public const String OUNCE_STR				= "[oz]";
		/// <summary>The parser spelling for the "[lb]" keyword.</summary>
		public const String POUND_STR				= "[lb]";
		/* Units of information */
		/// <summary>The parser spelling for the "[b]" keyword.</summary>
		public const String BIT_STR					= "[b]";
		/// <summary>The parser spelling for the "[kb]" keyword.</summary>
		public const String KILOBIT_STR				= "[kb]";
		/// <summary>The parser spelling for the "[Mb]" keyword.</summary>
		public const String MEGABIT_STR				= "[Mb]";
		/// <summary>The parser spelling for the "[Gb]" keyword.</summary>
		public const String GIGABIT_STR				= "[Gb]";
		/// <summary>The parser spelling for the "[Tb]" keyword.</summary>
		public const String TERABIT_STR				= "[Tb]";
		/// <summary>The parser spelling for the "[Pb]" keyword.</summary>
		public const String PETABIT_STR				= "[Pb]";
		/// <summary>The parser spelling for the "[Eb]" keyword.</summary>
		public const String EXABIT_STR				= "[Eb]";
		/// <summary>The parser spelling for the "[Zb]" keyword.</summary>
		public const String ZETTABIT_STR			= "[Zb]";
		/// <summary>The parser spelling for the "[Yb]" keyword.</summary>
		public const String YOTTABIT_STR			= "[Yb]";
		/// <summary>The parser spelling for the "[B]" keyword.</summary>
		public const String BYTE_STR				= "[B]";
		/// <summary>The parser spelling for the "[kB]" keyword.</summary>
		public const String KILOBYTE_STR			= "[kB]";
		/// <summary>The parser spelling for the "[MB]" keyword.</summary>
		public const String MEGABYTE_STR			= "[MB]";
		/// <summary>The parser spelling for the "[GB]" keyword.</summary>
		public const String GIGABYTE_STR			= "[GB]";
		/// <summary>The parser spelling for the "[TB]" keyword.</summary>
		public const String TERABYTE_STR			= "[TB]";
		/// <summary>The parser spelling for the "[PB]" keyword.</summary>
		public const String PETABYTE_STR			= "[PB]";
		/// <summary>The parser spelling for the "[EB]" keyword.</summary>
		public const String EXABYTE_STR				= "[EB]";
		/// <summary>The parser spelling for the "[ZB]" keyword.</summary>
		public const String ZETTABYTE_STR			= "[ZB]";
		/// <summary>The parser spelling for the "[YB]" keyword.</summary>
		public const String YOTTABYTE_STR			= "[YB]";
		/* Units of energy */
		/// <summary>The parser spelling for the "[J]" keyword.</summary>
		public const String JOULE_STR				= "[J]";
		/// <summary>The parser spelling for the "[eV]" keyword.</summary>
		public const String ELECTRONO_VOLT_STR		= "[eV]";
		/// <summary>The parser spelling for the "[keV]" keyword.</summary>
		public const String KILO_ELECTRONO_VOLT_STR	= "[keV]";
		/// <summary>The parser spelling for the "[MeV]" keyword.</summary>
		public const String MEGA_ELECTRONO_VOLT_STR	= "[MeV]";
		/// <summary>The parser spelling for the "[GeV]" keyword.</summary>
		public const String GIGA_ELECTRONO_VOLT_STR	= "[GeV]";
		/// <summary>The parser spelling for the "[TeV]" keyword.</summary>
		public const String TERA_ELECTRONO_VOLT_STR	= "[TeV]";
		/* Units of speed */
		/// <summary>The parser spelling for the "[m/s]" keyword.</summary>
		public const String METRE_PER_SECOND_STR	= "[m/s]";
		/// <summary>The parser spelling for the "[km/h]" keyword.</summary>
		public const String KILOMETRE_PER_HOUR_STR	= "[km/h]";
		/// <summary>The parser spelling for the "[mi/h]" keyword.</summary>
		public const String MILE_PER_HOUR_STR		= "[mi/h]";
		/// <summary>The parser spelling for the "[knot]" keyword.</summary>
		public const String KNOT_STR				= "[knot]";
		/* Units of acceleration */
		/// <summary>The parser spelling for the "[m/s2]" keyword.</summary>
		public const String METRE_PER_SECOND2_STR	= "[m/s2]";
		/// <summary>The parser spelling for the "[km/h2]" keyword.</summary>
		public const String KILOMETRE_PER_HOUR2_STR	= "[km/h2]";
		/// <summary>The parser spelling for the "[mi/h2]" keyword.</summary>
		public const String MILE_PER_HOUR2_STR		= "[mi/h2]";
		/* Units of angle */
		/// <summary>The parser spelling for the "[rad]" keyword.</summary>
		public const String RADIAN_ARC_STR			= "[rad]";
		/// <summary>The parser spelling for the "[deg]" keyword.</summary>
		public const String DEGREE_ARC_STR			= "[deg]";
		/// <summary>The parser spelling for the "[']" keyword.</summary>
		public const String MINUTE_ARC_STR			= "[']";
		/// <summary>The parser spelling for the "['']" keyword.</summary>
		public const String SECOND_ARC_STR			= "['']";
		/*
		 * Unit - syntax.
		 */
		/* Ratio, Fraction */
		/// <summary>The usage syntax displayed in help for the "[%]" keyword.</summary>
		public const String PERC_SYN				= PERC_STR;
		/// <summary>The usage syntax displayed in help for the "[%%]" keyword.</summary>
		public const String PERM_SYN				= PERM_STR;
		/* Metric prefixes */
		/// <summary>The usage syntax displayed in help for the "[Y]" keyword.</summary>
		public const String YOTTA_SYN				= YOTTA_STR;
		/// <summary>The usage syntax displayed in help for the "[sept]" keyword.</summary>
		public const String YOTTA_SEPT_SYN			= YOTTA_SEPT_STR;
		/// <summary>The usage syntax displayed in help for the "[Z]" keyword.</summary>
		public const String ZETTA_SYN				= ZETTA_STR;
		/// <summary>The usage syntax displayed in help for the "[sext]" keyword.</summary>
		public const String ZETTA_SEXT_SYN			= ZETTA_SEXT_STR;
		/// <summary>The usage syntax displayed in help for the "[E]" keyword.</summary>
		public const String EXA_SYN					= EXA_STR;
		/// <summary>The usage syntax displayed in help for the "[quint]" keyword.</summary>
		public const String EXA_QUINT_SYN			= EXA_QUINT_STR;
		/// <summary>The usage syntax displayed in help for the "[P]" keyword.</summary>
		public const String PETA_SYN				= PETA_STR;
		/// <summary>The usage syntax displayed in help for the "[quad]" keyword.</summary>
		public const String PETA_QUAD_SYN			= PETA_QUAD_STR;
		/// <summary>The usage syntax displayed in help for the "[T]" keyword.</summary>
		public const String TERA_SYN				= TERA_STR;
		/// <summary>The usage syntax displayed in help for the "[tril]" keyword.</summary>
		public const String TERA_TRIL_SYN			= TERA_TRIL_STR;
		/// <summary>The usage syntax displayed in help for the "[G]" keyword.</summary>
		public const String GIGA_SYN				= GIGA_STR;
		/// <summary>The usage syntax displayed in help for the "[bil]" keyword.</summary>
		public const String GIGA_BIL_SYN			= GIGA_BIL_STR;
		/// <summary>The usage syntax displayed in help for the "[M]" keyword.</summary>
		public const String MEGA_SYN				= MEGA_STR;
		/// <summary>The usage syntax displayed in help for the "[mil]" keyword.</summary>
		public const String MEGA_MIL_SYN			= MEGA_MIL_STR;
		/// <summary>The usage syntax displayed in help for the "[k]" keyword.</summary>
		public const String KILO_SYN				= KILO_STR;
		/// <summary>The usage syntax displayed in help for the "[th]" keyword.</summary>
		public const String KILO_TH_SYN				= KILO_TH_STR;
		/// <summary>The usage syntax displayed in help for the "[hecto]" keyword.</summary>
		public const String HECTO_SYN				= HECTO_STR;
		/// <summary>The usage syntax displayed in help for the "[hund]" keyword.</summary>
		public const String HECTO_HUND_SYN			= HECTO_HUND_STR;
		/// <summary>The usage syntax displayed in help for the "[deca]" keyword.</summary>
		public const String DECA_SYN				= DECA_STR;
		/// <summary>The usage syntax displayed in help for the "[ten]" keyword.</summary>
		public const String DECA_TEN_SYN			= DECA_TEN_STR;
		/// <summary>The usage syntax displayed in help for the "[deci]" keyword.</summary>
		public const String DECI_SYN				= DECI_STR;
		/// <summary>The usage syntax displayed in help for the "[centi]" keyword.</summary>
		public const String CENTI_SYN				= CENTI_STR;
		/// <summary>The usage syntax displayed in help for the "[milli]" keyword.</summary>
		public const String MILLI_SYN				= MILLI_STR;
		/// <summary>The usage syntax displayed in help for the "[mic]" keyword.</summary>
		public const String MICRO_SYN				= MICRO_STR;
		/// <summary>The usage syntax displayed in help for the "[n]" keyword.</summary>
		public const String NANO_SYN				= NANO_STR;
		/// <summary>The usage syntax displayed in help for the "[p]" keyword.</summary>
		public const String PICO_SYN				= PICO_STR;
		/// <summary>The usage syntax displayed in help for the "[f]" keyword.</summary>
		public const String FEMTO_SYN				= FEMTO_STR;
		/// <summary>The usage syntax displayed in help for the "[a]" keyword.</summary>
		public const String ATTO_SYN				= ATTO_STR;
		/// <summary>The usage syntax displayed in help for the "[z]" keyword.</summary>
		public const String ZEPTO_SYN				= ZEPTO_STR;
		/// <summary>The usage syntax displayed in help for the "[y]" keyword.</summary>
		public const String YOCTO_SYN				= YOCTO_STR;
		/* Units of length / distance */
		/// <summary>The usage syntax displayed in help for the "[m]" keyword.</summary>
		public const String METRE_SYN				= METRE_STR;
		/// <summary>The usage syntax displayed in help for the "[km]" keyword.</summary>
		public const String KILOMETRE_SYN			= KILOMETRE_STR;
		/// <summary>The usage syntax displayed in help for the "[cm]" keyword.</summary>
		public const String CENTIMETRE_SYN			= CENTIMETRE_STR;
		/// <summary>The usage syntax displayed in help for the "[mm]" keyword.</summary>
		public const String MILLIMETRE_SYN			= MILLIMETRE_STR;
		/// <summary>The usage syntax displayed in help for the "[inch]" keyword.</summary>
		public const String INCH_SYN				= INCH_STR;
		/// <summary>The usage syntax displayed in help for the "[yd]" keyword.</summary>
		public const String YARD_SYN				= YARD_STR;
		/// <summary>The usage syntax displayed in help for the "[ft]" keyword.</summary>
		public const String FEET_SYN				= FEET_STR;
		/// <summary>The usage syntax displayed in help for the "[mile]" keyword.</summary>
		public const String MILE_SYN				= MILE_STR;
		/// <summary>The usage syntax displayed in help for the "[nmi]" keyword.</summary>
		public const String NAUTICAL_MILE_SYN		= NAUTICAL_MILE_STR;
		/* Units of area */
		/// <summary>The usage syntax displayed in help for the "[m2]" keyword.</summary>
		public const String METRE2_SYN				= METRE2_STR;
		/// <summary>The usage syntax displayed in help for the "[cm2]" keyword.</summary>
		public const String CENTIMETRE2_SYN			= CENTIMETRE2_STR;
		/// <summary>The usage syntax displayed in help for the "[mm2]" keyword.</summary>
		public const String MILLIMETRE2_SYN			= MILLIMETRE2_STR;
		/// <summary>The usage syntax displayed in help for the "[are]" keyword.</summary>
		public const String ARE_SYN					= ARE_STR;
		/// <summary>The usage syntax displayed in help for the "[ha]" keyword.</summary>
		public const String HECTARE_SYN				= HECTARE_STR;
		/// <summary>The usage syntax displayed in help for the "[acre]" keyword.</summary>
		public const String ACRE_SYN				= ACRE_STR;
		/// <summary>The usage syntax displayed in help for the "[km2]" keyword.</summary>
		public const String KILOMETRE2_SYN			= KILOMETRE2_STR;
		/* Units of volume */
		/// <summary>The usage syntax displayed in help for the "[mm3]" keyword.</summary>
		public const String MILLIMETRE3_SYN			= MILLIMETRE3_STR;
		/// <summary>The usage syntax displayed in help for the "[cm3]" keyword.</summary>
		public const String CENTIMETRE3_SYN			= CENTIMETRE3_STR;
		/// <summary>The usage syntax displayed in help for the "[m3]" keyword.</summary>
		public const String METRE3_SYN				= METRE3_STR;
		/// <summary>The usage syntax displayed in help for the "[km3]" keyword.</summary>
		public const String KILOMETRE3_SYN			= KILOMETRE3_STR;
		/// <summary>The usage syntax displayed in help for the "[ml]" keyword.</summary>
		public const String MILLILITRE_SYN			= MILLILITRE_STR;
		/// <summary>The usage syntax displayed in help for the "[l]" keyword.</summary>
		public const String LITRE_SYN				= LITRE_STR;
		/// <summary>The usage syntax displayed in help for the "[gall]" keyword.</summary>
		public const String GALLON_SYN				= GALLON_STR;
		/// <summary>The usage syntax displayed in help for the "[pint]" keyword.</summary>
		public const String PINT_SYN				= PINT_STR;
		/* Units of time */
		/// <summary>The usage syntax displayed in help for the "[s]" keyword.</summary>
		public const String SECOND_SYN				= SECOND_STR;
		/// <summary>The usage syntax displayed in help for the "[ms]" keyword.</summary>
		public const String MILLISECOND_SYN			= MILLISECOND_STR;
		/// <summary>The usage syntax displayed in help for the "[min]" keyword.</summary>
		public const String MINUTE_SYN				= MINUTE_STR;
		/// <summary>The usage syntax displayed in help for the "[h]" keyword.</summary>
		public const String HOUR_SYN				= HOUR_STR;
		/// <summary>The usage syntax displayed in help for the "[day]" keyword.</summary>
		public const String DAY_SYN					= DAY_STR;
		/// <summary>The usage syntax displayed in help for the "[week]" keyword.</summary>
		public const String WEEK_SYN				= WEEK_STR;
		/// <summary>The usage syntax displayed in help for the "[yearj]" keyword.</summary>
		public const String JULIAN_YEAR_SYN			= JULIAN_YEAR_STR;
		/* Units of mass */
		/// <summary>The usage syntax displayed in help for the "[kg]" keyword.</summary>
		public const String KILOGRAM_SYN			= KILOGRAM_STR;
		/// <summary>The usage syntax displayed in help for the "[gr]" keyword.</summary>
		public const String GRAM_SYN				= GRAM_STR;
		/// <summary>The usage syntax displayed in help for the "[mg]" keyword.</summary>
		public const String MILLIGRAM_SYN			= MILLIGRAM_STR;
		/// <summary>The usage syntax displayed in help for the "[dag]" keyword.</summary>
		public const String DECAGRAM_SYN			= DECAGRAM_STR;
		/// <summary>The usage syntax displayed in help for the "[t]" keyword.</summary>
		public const String TONNE_SYN				= TONNE_STR;
		/// <summary>The usage syntax displayed in help for the "[oz]" keyword.</summary>
		public const String OUNCE_SYN				= OUNCE_STR;
		/// <summary>The usage syntax displayed in help for the "[lb]" keyword.</summary>
		public const String POUND_SYN				= POUND_STR;
		/* Units of information */
		/// <summary>The usage syntax displayed in help for the "[b]" keyword.</summary>
		public const String BIT_SYN					= BIT_STR;
		/// <summary>The usage syntax displayed in help for the "[kb]" keyword.</summary>
		public const String KILOBIT_SYN				= KILOBIT_STR;
		/// <summary>The usage syntax displayed in help for the "[Mb]" keyword.</summary>
		public const String MEGABIT_SYN				= MEGABIT_STR;
		/// <summary>The usage syntax displayed in help for the "[Gb]" keyword.</summary>
		public const String GIGABIT_SYN				= GIGABIT_STR;
		/// <summary>The usage syntax displayed in help for the "[Tb]" keyword.</summary>
		public const String TERABIT_SYN				= TERABIT_STR;
		/// <summary>The usage syntax displayed in help for the "[Pb]" keyword.</summary>
		public const String PETABIT_SYN				= PETABIT_STR;
		/// <summary>The usage syntax displayed in help for the "[Eb]" keyword.</summary>
		public const String EXABIT_SYN				= EXABIT_STR;
		/// <summary>The usage syntax displayed in help for the "[Zb]" keyword.</summary>
		public const String ZETTABIT_SYN			= ZETTABIT_STR;
		/// <summary>The usage syntax displayed in help for the "[Yb]" keyword.</summary>
		public const String YOTTABIT_SYN			= YOTTABIT_STR;
		/// <summary>The usage syntax displayed in help for the "[B]" keyword.</summary>
		public const String BYTE_SYN				= BYTE_STR;
		/// <summary>The usage syntax displayed in help for the "[kB]" keyword.</summary>
		public const String KILOBYTE_SYN			= KILOBYTE_STR;
		/// <summary>The usage syntax displayed in help for the "[MB]" keyword.</summary>
		public const String MEGABYTE_SYN			= MEGABYTE_STR;
		/// <summary>The usage syntax displayed in help for the "[GB]" keyword.</summary>
		public const String GIGABYTE_SYN			= GIGABYTE_STR;
		/// <summary>The usage syntax displayed in help for the "[TB]" keyword.</summary>
		public const String TERABYTE_SYN			= TERABYTE_STR;
		/// <summary>The usage syntax displayed in help for the "[PB]" keyword.</summary>
		public const String PETABYTE_SYN			= PETABYTE_STR;
		/// <summary>The usage syntax displayed in help for the "[EB]" keyword.</summary>
		public const String EXABYTE_SYN				= EXABYTE_STR;
		/// <summary>The usage syntax displayed in help for the "[ZB]" keyword.</summary>
		public const String ZETTABYTE_SYN			= ZETTABYTE_STR;
		/// <summary>The usage syntax displayed in help for the "[YB]" keyword.</summary>
		public const String YOTTABYTE_SYN			= YOTTABYTE_STR;
		/* Units of energy */
		/// <summary>The usage syntax displayed in help for the "[J]" keyword.</summary>
		public const String JOULE_SYN				= JOULE_STR;
		/// <summary>The usage syntax displayed in help for the "[eV]" keyword.</summary>
		public const String ELECTRONO_VOLT_SYN		= ELECTRONO_VOLT_STR;
		/// <summary>The usage syntax displayed in help for the "[keV]" keyword.</summary>
		public const String KILO_ELECTRONO_VOLT_SYN	= KILO_ELECTRONO_VOLT_STR;
		/// <summary>The usage syntax displayed in help for the "[MeV]" keyword.</summary>
		public const String MEGA_ELECTRONO_VOLT_SYN	= MEGA_ELECTRONO_VOLT_STR;
		/// <summary>The usage syntax displayed in help for the "[GeV]" keyword.</summary>
		public const String GIGA_ELECTRONO_VOLT_SYN	= GIGA_ELECTRONO_VOLT_STR;
		/// <summary>The usage syntax displayed in help for the "[TeV]" keyword.</summary>
		public const String TERA_ELECTRONO_VOLT_SYN	= TERA_ELECTRONO_VOLT_STR;
		/* Units of speed */
		/// <summary>The usage syntax displayed in help for the "[m/s]" keyword.</summary>
		public const String METRE_PER_SECOND_SYN	= METRE_PER_SECOND_STR;
		/// <summary>The usage syntax displayed in help for the "[km/h]" keyword.</summary>
		public const String KILOMETRE_PER_HOUR_SYN	= KILOMETRE_PER_HOUR_STR;
		/// <summary>The usage syntax displayed in help for the "[mi/h]" keyword.</summary>
		public const String MILE_PER_HOUR_SYN		= MILE_PER_HOUR_STR;
		/// <summary>The usage syntax displayed in help for the "[knot]" keyword.</summary>
		public const String KNOT_SYN					= KNOT_STR;
		/* Units of acceleration */
		/// <summary>The usage syntax displayed in help for the "[m/s2]" keyword.</summary>
		public const String METRE_PER_SECOND2_SYN	= METRE_PER_SECOND2_STR;
		/// <summary>The usage syntax displayed in help for the "[km/h2]" keyword.</summary>
		public const String KILOMETRE_PER_HOUR2_SYN	= KILOMETRE_PER_HOUR2_STR;
		/// <summary>The usage syntax displayed in help for the "[mi/h2]" keyword.</summary>
		public const String MILE_PER_HOUR2_SYN		= MILE_PER_HOUR2_STR;
		/* Units of angle */
		/// <summary>The usage syntax displayed in help for the "[rad]" keyword.</summary>
		public const String RADIAN_ARC_SYN			= RADIAN_ARC_STR;
		/// <summary>The usage syntax displayed in help for the "[deg]" keyword.</summary>
		public const String DEGREE_ARC_SYN			= DEGREE_ARC_STR;
		/// <summary>The usage syntax displayed in help for the "[']" keyword.</summary>
		public const String MINUTE_ARC_SYN			= MINUTE_ARC_STR;
		/// <summary>The usage syntax displayed in help for the "['']" keyword.</summary>
		public const String SECOND_ARC_SYN			= SECOND_ARC_STR;

        /*
		 * Unit - tokens description.
		 */
        /* Ratio, Fraction */
        /// <summary>The localized description displayed in help for the "[%]" keyword.</summary>
        public static String PERC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[%%]" keyword.</summary>
        public static String PERM_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Y]" keyword.</summary>
        public static String YOTTA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Z]" keyword.</summary>
        public static String ZETTA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[E]" keyword.</summary>
        public static String EXA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[P]" keyword.</summary>
        public static String PETA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[T]" keyword.</summary>
        public static String TERA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[G]" keyword.</summary>
        public static String GIGA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[M]" keyword.</summary>
        public static String MEGA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[k]" keyword.</summary>
        public static String KILO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[hecto]" keyword.</summary>
        public static String HECTO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[deca]" keyword.</summary>
        public static String DECA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[deci]" keyword.</summary>
        public static String DECI_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[centi]" keyword.</summary>
        public static String CENTI_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[milli]" keyword.</summary>
        public static String MILLI_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[mic]" keyword.</summary>
        public static String MICRO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[n]" keyword.</summary>
        public static String NANO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[p]" keyword.</summary>
        public static String PICO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[f]" keyword.</summary>
        public static String FEMTO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[a]" keyword.</summary>
        public static String ATTO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[z]" keyword.</summary>
        public static String ZEPTO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[y]" keyword.</summary>
        public static String YOCTO_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[m]" keyword.</summary>
        public static String METRE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[km]" keyword.</summary>
        public static String KILOMETRE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[cm]" keyword.</summary>
        public static String CENTIMETRE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[mm]" keyword.</summary>
        public static String MILLIMETRE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[inch]" keyword.</summary>
        public static String INCH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[yd]" keyword.</summary>
        public static String YARD_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[ft]" keyword.</summary>
        public static String FEET_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[mile]" keyword.</summary>
        public static String MILE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[nmi]" keyword.</summary>
        public static String NAUTICAL_MILE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[m2]" keyword.</summary>
        public static String METRE2_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[cm2]" keyword.</summary>
        public static String CENTIMETRE2_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[mm2]" keyword.</summary>
        public static String MILLIMETRE2_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[are]" keyword.</summary>
        public static String ARE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[ha]" keyword.</summary>
        public static String HECTARE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[acre]" keyword.</summary>
        public static String ACRE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[km2]" keyword.</summary>
        public static String KILOMETRE2_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[mm3]" keyword.</summary>
        public static String MILLIMETRE3_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[cm3]" keyword.</summary>
        public static String CENTIMETRE3_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[m3]" keyword.</summary>
        public static String METRE3_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[km3]" keyword.</summary>
        public static String KILOMETRE3_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[ml]" keyword.</summary>
        public static String MILLILITRE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[l]" keyword.</summary>
        public static String LITRE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[gall]" keyword.</summary>
        public static String GALLON_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[pint]" keyword.</summary>
        public static String PINT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[s]" keyword.</summary>
        public static String SECOND_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[ms]" keyword.</summary>
        public static String MILLISECOND_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[min]" keyword.</summary>
        public static String MINUTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[h]" keyword.</summary>
        public static String HOUR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[day]" keyword.</summary>
        public static String DAY_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[week]" keyword.</summary>
        public static String WEEK_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[yearj]" keyword.</summary>
        public static String JULIAN_YEAR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[kg]" keyword.</summary>
        public static String KILOGRAM_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[gr]" keyword.</summary>
        public static String GRAM_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[mg]" keyword.</summary>
        public static String MILLIGRAM_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[dag]" keyword.</summary>
        public static String DECAGRAM_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[t]" keyword.</summary>
        public static String TONNE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[oz]" keyword.</summary>
        public static String OUNCE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[lb]" keyword.</summary>
        public static String POUND_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[b]" keyword.</summary>
        public static String BIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[kb]" keyword.</summary>
        public static String KILOBIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Mb]" keyword.</summary>
        public static String MEGABIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Gb]" keyword.</summary>
        public static String GIGABIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Tb]" keyword.</summary>
        public static String TERABIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Pb]" keyword.</summary>
        public static String PETABIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Eb]" keyword.</summary>
        public static String EXABIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Zb]" keyword.</summary>
        public static String ZETTABIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[Yb]" keyword.</summary>
        public static String YOTTABIT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[B]" keyword.</summary>
        public static String BYTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[kB]" keyword.</summary>
        public static String KILOBYTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[MB]" keyword.</summary>
        public static String MEGABYTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[GB]" keyword.</summary>
        public static String GIGABYTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[TB]" keyword.</summary>
        public static String TERABYTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[PB]" keyword.</summary>
        public static String PETABYTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[EB]" keyword.</summary>
        public static String EXABYTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[ZB]" keyword.</summary>
        public static String ZETTABYTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[YB]" keyword.</summary>
        public static String YOTTABYTE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[J]" keyword.</summary>
        public static String JOULE_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[eV]" keyword.</summary>
        public static String ELECTRONO_VOLT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[keV]" keyword.</summary>
        public static String KILO_ELECTRONO_VOLT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[MeV]" keyword.</summary>
        public static String MEGA_ELECTRONO_VOLT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[GeV]" keyword.</summary>
        public static String GIGA_ELECTRONO_VOLT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[TeV]" keyword.</summary>
        public static String TERA_ELECTRONO_VOLT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[m/s]" keyword.</summary>
        public static String METRE_PER_SECOND_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[km/h]" keyword.</summary>
        public static String KILOMETRE_PER_HOUR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[mi/h]" keyword.</summary>
        public static String MILE_PER_HOUR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[knot]" keyword.</summary>
        public static String KNOT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[m/s2]" keyword.</summary>
        public static String METRE_PER_SECOND2_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[km/h2]" keyword.</summary>
        public static String KILOMETRE_PER_HOUR2_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[mi/h2]" keyword.</summary>
        public static String MILE_PER_HOUR2_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[rad]" keyword.</summary>
        public static String RADIAN_ARC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[deg]" keyword.</summary>
        public static String DEGREE_ARC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "[']" keyword.</summary>
        public static String MINUTE_ARC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "['']" keyword.</summary>
        public static String SECOND_ARC_DESC = ParserSymbol.NA;
        /*
		 * Unit - since.
		 */
        /* Ratio, Fraction */
        /// <summary>The version in which the "[%]" keyword was introduced.</summary>
        public const String PERC_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[%%]" keyword was introduced.</summary>
		public const String PERM_SINCE					= mXparser.NAMEv40;
		/* Metric prefixes */
		/// <summary>The version in which the "[Y]" keyword was introduced.</summary>
		public const String YOTTA_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[sept]" keyword was introduced.</summary>
		public const String YOTTA_SEPT_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[Z]" keyword was introduced.</summary>
		public const String ZETTA_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[sext]" keyword was introduced.</summary>
		public const String ZETTA_SEXT_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[E]" keyword was introduced.</summary>
		public const String EXA_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[quint]" keyword was introduced.</summary>
		public const String EXA_QUINT_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[P]" keyword was introduced.</summary>
		public const String PETA_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[quad]" keyword was introduced.</summary>
		public const String PETA_QUAD_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[T]" keyword was introduced.</summary>
		public const String TERA_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[tril]" keyword was introduced.</summary>
		public const String TERA_TRIL_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[G]" keyword was introduced.</summary>
		public const String GIGA_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[bil]" keyword was introduced.</summary>
		public const String GIGA_BIL_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[M]" keyword was introduced.</summary>
		public const String MEGA_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[mil]" keyword was introduced.</summary>
		public const String MEGA_MIL_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[k]" keyword was introduced.</summary>
		public const String KILO_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[th]" keyword was introduced.</summary>
		public const String KILO_TH_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[hecto]" keyword was introduced.</summary>
		public const String HECTO_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[hund]" keyword was introduced.</summary>
		public const String HECTO_HUND_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[deca]" keyword was introduced.</summary>
		public const String DECA_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[ten]" keyword was introduced.</summary>
		public const String DECA_TEN_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[deci]" keyword was introduced.</summary>
		public const String DECI_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[centi]" keyword was introduced.</summary>
		public const String CENTI_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[milli]" keyword was introduced.</summary>
		public const String MILLI_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[mic]" keyword was introduced.</summary>
		public const String MICRO_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[n]" keyword was introduced.</summary>
		public const String NANO_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[p]" keyword was introduced.</summary>
		public const String PICO_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[f]" keyword was introduced.</summary>
		public const String FEMTO_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[a]" keyword was introduced.</summary>
		public const String ATTO_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[z]" keyword was introduced.</summary>
		public const String ZEPTO_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[y]" keyword was introduced.</summary>
		public const String YOCTO_SINCE					= mXparser.NAMEv40;
		/* Units of length / distance */
		/// <summary>The version in which the "[m]" keyword was introduced.</summary>
		public const String METRE_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[km]" keyword was introduced.</summary>
		public const String KILOMETRE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[cm]" keyword was introduced.</summary>
		public const String CENTIMETRE_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[mm]" keyword was introduced.</summary>
		public const String MILLIMETRE_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[inch]" keyword was introduced.</summary>
		public const String INCH_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[yd]" keyword was introduced.</summary>
		public const String YARD_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[ft]" keyword was introduced.</summary>
		public const String FEET_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[mile]" keyword was introduced.</summary>
		public const String MILE_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[nmi]" keyword was introduced.</summary>
		public const String NAUTICAL_MILE_SINCE			= mXparser.NAMEv40;
		/* Units of area */
		/// <summary>The version in which the "[m2]" keyword was introduced.</summary>
		public const String METRE2_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[cm2]" keyword was introduced.</summary>
		public const String CENTIMETRE2_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[mm2]" keyword was introduced.</summary>
		public const String MILLIMETRE2_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[are]" keyword was introduced.</summary>
		public const String ARE_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[ha]" keyword was introduced.</summary>
		public const String HECTARE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[acre]" keyword was introduced.</summary>
		public const String ACRE_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[km2]" keyword was introduced.</summary>
		public const String KILOMETRE2_SINCE			= mXparser.NAMEv40;
		/* Units of volume */
		/// <summary>The version in which the "[mm3]" keyword was introduced.</summary>
		public const String MILLIMETRE3_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[cm3]" keyword was introduced.</summary>
		public const String CENTIMETRE3_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[m3]" keyword was introduced.</summary>
		public const String METRE3_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[km3]" keyword was introduced.</summary>
		public const String KILOMETRE3_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[ml]" keyword was introduced.</summary>
		public const String MILLILITRE_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[l]" keyword was introduced.</summary>
		public const String LITRE_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[gall]" keyword was introduced.</summary>
		public const String GALLON_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[pint]" keyword was introduced.</summary>
		public const String PINT_SINCE					= mXparser.NAMEv40;
		/* Units of time */
		/// <summary>The version in which the "[s]" keyword was introduced.</summary>
		public const String SECOND_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[ms]" keyword was introduced.</summary>
		public const String MILLISECOND_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[min]" keyword was introduced.</summary>
		public const String MINUTE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[h]" keyword was introduced.</summary>
		public const String HOUR_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[day]" keyword was introduced.</summary>
		public const String DAY_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[week]" keyword was introduced.</summary>
		public const String WEEK_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[yearj]" keyword was introduced.</summary>
		public const String JULIAN_YEAR_SINCE			= mXparser.NAMEv40;
		/* Units of mass */
		/// <summary>The version in which the "[kg]" keyword was introduced.</summary>
		public const String KILOGRAM_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[gr]" keyword was introduced.</summary>
		public const String GRAM_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[mg]" keyword was introduced.</summary>
		public const String MILLIGRAM_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[dag]" keyword was introduced.</summary>
		public const String DECAGRAM_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[t]" keyword was introduced.</summary>
		public const String TONNE_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[oz]" keyword was introduced.</summary>
		public const String OUNCE_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[lb]" keyword was introduced.</summary>
		public const String POUND_SINCE					= mXparser.NAMEv40;
		/* Units of information */
		/// <summary>The version in which the "[b]" keyword was introduced.</summary>
		public const String BIT_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[kb]" keyword was introduced.</summary>
		public const String KILOBIT_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Mb]" keyword was introduced.</summary>
		public const String MEGABIT_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Gb]" keyword was introduced.</summary>
		public const String GIGABIT_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Tb]" keyword was introduced.</summary>
		public const String TERABIT_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Pb]" keyword was introduced.</summary>
		public const String PETABIT_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Eb]" keyword was introduced.</summary>
		public const String EXABIT_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Zb]" keyword was introduced.</summary>
		public const String ZETTABIT_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[Yb]" keyword was introduced.</summary>
		public const String YOTTABIT_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[B]" keyword was introduced.</summary>
		public const String BYTE_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[kB]" keyword was introduced.</summary>
		public const String KILOBYTE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[MB]" keyword was introduced.</summary>
		public const String MEGABYTE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[GB]" keyword was introduced.</summary>
		public const String GIGABYTE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[TB]" keyword was introduced.</summary>
		public const String TERABYTE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[PB]" keyword was introduced.</summary>
		public const String PETABYTE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[EB]" keyword was introduced.</summary>
		public const String EXABYTE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[ZB]" keyword was introduced.</summary>
		public const String ZETTABYTE_SINCE				= mXparser.NAMEv40;
		/// <summary>The version in which the "[YB]" keyword was introduced.</summary>
		public const String YOTTABYTE_SINCE				= mXparser.NAMEv40;
		/* Units of energy */
		/// <summary>The version in which the "[J]" keyword was introduced.</summary>
		public const String JOULE_SINCE					= mXparser.NAMEv40;
		/// <summary>The version in which the "[eV]" keyword was introduced.</summary>
		public const String ELECTRONO_VOLT_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[keV]" keyword was introduced.</summary>
		public const String KILO_ELECTRONO_VOLT_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[MeV]" keyword was introduced.</summary>
		public const String MEGA_ELECTRONO_VOLT_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[GeV]" keyword was introduced.</summary>
		public const String GIGA_ELECTRONO_VOLT_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[TeV]" keyword was introduced.</summary>
		public const String TERA_ELECTRONO_VOLT_SINCE	= mXparser.NAMEv40;
		/* Units of speed */
		/// <summary>The version in which the "[m/s]" keyword was introduced.</summary>
		public const String METRE_PER_SECOND_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[km/h]" keyword was introduced.</summary>
		public const String KILOMETRE_PER_HOUR_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[mi/h]" keyword was introduced.</summary>
		public const String MILE_PER_HOUR_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[knot]" keyword was introduced.</summary>
		public const String KNOT_SINCE					= mXparser.NAMEv40;
		/* Units of acceleration */
		/// <summary>The version in which the "[m/s2]" keyword was introduced.</summary>
		public const String METRE_PER_SECOND2_SINCE		= mXparser.NAMEv40;
		/// <summary>The version in which the "[km/h2]" keyword was introduced.</summary>
		public const String KILOMETRE_PER_HOUR2_SINCE	= mXparser.NAMEv40;
		/// <summary>The version in which the "[mi/h2]" keyword was introduced.</summary>
		public const String MILE_PER_HOUR2_SINCE		= mXparser.NAMEv40;
		/* Units of angle */
		/// <summary>The version in which the "[rad]" keyword was introduced.</summary>
		public const String RADIAN_ARC_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[deg]" keyword was introduced.</summary>
		public const String DEGREE_ARC_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "[']" keyword was introduced.</summary>
		public const String MINUTE_ARC_SINCE			= mXparser.NAMEv40;
		/// <summary>The version in which the "['']" keyword was introduced.</summary>
		public const String SECOND_ARC_SINCE			= mXparser.NAMEv40;
	}
}