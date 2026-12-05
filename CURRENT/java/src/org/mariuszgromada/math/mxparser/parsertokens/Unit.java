/*
 * @(#)Unit.java        6.1.0    2024-10-06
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
 * Units - mXparser tokens definition.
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
 * @version        6.0.0
 */
public final class Unit {
	/*
	 * Unit - token type id.
	 */
	/** The identifier of this token family. */
	public static final int TYPE_ID = 12;
	/** The localized name of this token family. */
	public static String TYPE_DESC = ParserSymbol.NA;
	/*
	 * Unit - tokens id.
	 */
	/* Ratio, Fraction */
	/** The token identifier for the "[%]" keyword. */
	public static final int PERC_ID					= 1;
	/** The token identifier for the "[%%]" keyword. */
	public static final int PERM_ID					= 2;
	/* Metric prefixes */
	/** The token identifier for the "[Y]" keyword. */
	public static final int YOTTA_ID				= 101;
	/** The token identifier for the "[Z]" keyword. */
	public static final int ZETTA_ID				= 102;
	/** The token identifier for the "[E]" keyword. */
	public static final int EXA_ID					= 103;
	/** The token identifier for the "[P]" keyword. */
	public static final int PETA_ID					= 104;
	/** The token identifier for the "[T]" keyword. */
	public static final int TERA_ID					= 105;
	/** The token identifier for the "[G]" keyword. */
	public static final int GIGA_ID					= 106;
	/** The token identifier for the "[M]" keyword. */
	public static final int MEGA_ID					= 107;
	/** The token identifier for the "[k]" keyword. */
	public static final int KILO_ID					= 108;
	/** The token identifier for the "[hecto]" keyword. */
	public static final int HECTO_ID				= 109;
	/** The token identifier for the "[deca]" keyword. */
	public static final int DECA_ID					= 110;
	/** The token identifier for the "[deci]" keyword. */
	public static final int DECI_ID					= 111;
	/** The token identifier for the "[centi]" keyword. */
	public static final int CENTI_ID				= 112;
	/** The token identifier for the "[milli]" keyword. */
	public static final int MILLI_ID				= 113;
	/** The token identifier for the "[mic]" keyword. */
	public static final int MICRO_ID				= 114;
	/** The token identifier for the "[n]" keyword. */
	public static final int NANO_ID					= 115;
	/** The token identifier for the "[p]" keyword. */
	public static final int PICO_ID					= 116;
	/** The token identifier for the "[f]" keyword. */
	public static final int FEMTO_ID				= 117;
	/** The token identifier for the "[a]" keyword. */
	public static final int ATTO_ID					= 118;
	/** The token identifier for the "[z]" keyword. */
	public static final int ZEPTO_ID				= 119;
	/** The token identifier for the "[y]" keyword. */
	public static final int YOCTO_ID				= 120;
	/* Units of length / distance */
	/** The token identifier for the "[m]" keyword. */
	public static final int METRE_ID				= 201;
	/** The token identifier for the "[km]" keyword. */
	public static final int KILOMETRE_ID			= 202;
	/** The token identifier for the "[cm]" keyword. */
	public static final int CENTIMETRE_ID			= 203;
	/** The token identifier for the "[mm]" keyword. */
	public static final int MILLIMETRE_ID			= 204;
	/** The token identifier for the "[inch]" keyword. */
	public static final int INCH_ID					= 205;
	/** The token identifier for the "[yd]" keyword. */
	public static final int YARD_ID					= 206;
	/** The token identifier for the "[ft]" keyword. */
	public static final int FEET_ID					= 207;
	/** The token identifier for the "[mile]" keyword. */
	public static final int MILE_ID					= 208;
	/** The token identifier for the "[nmi]" keyword. */
	public static final int NAUTICAL_MILE_ID		= 209;
	/* Units of area */
	/** The token identifier for the "[m2]" keyword. */
	public static final int METRE2_ID				= 301;
	/** The token identifier for the "[cm2]" keyword. */
	public static final int CENTIMETRE2_ID			= 302;
	/** The token identifier for the "[mm2]" keyword. */
	public static final int MILLIMETRE2_ID			= 303;
	/** The token identifier for the "[are]" keyword. */
	public static final int ARE_ID					= 304;
	/** The token identifier for the "[ha]" keyword. */
	public static final int HECTARE_ID				= 305;
	/** The token identifier for the "[acre]" keyword. */
	public static final int ACRE_ID					= 306;
	/** The token identifier for the "[km2]" keyword. */
	public static final int KILOMETRE2_ID			= 307;
	/* Units of volume */
	/** The token identifier for the "[mm3]" keyword. */
	public static final int MILLIMETRE3_ID			= 401;
	/** The token identifier for the "[cm3]" keyword. */
	public static final int CENTIMETRE3_ID			= 402;
	/** The token identifier for the "[m3]" keyword. */
	public static final int METRE3_ID				= 403;
	/** The token identifier for the "[km3]" keyword. */
	public static final int KILOMETRE3_ID			= 404;
	/** The token identifier for the "[ml]" keyword. */
	public static final int MILLILITRE_ID			= 405;
	/** The token identifier for the "[l]" keyword. */
	public static final int LITRE_ID				= 406;
	/** The token identifier for the "[gall]" keyword. */
	public static final int GALLON_ID				= 407;
	/** The token identifier for the "[pint]" keyword. */
	public static final int PINT_ID					= 408;
	/* Units of time */
	/** The token identifier for the "[s]" keyword. */
	public static final int SECOND_ID				= 501;
	/** The token identifier for the "[ms]" keyword. */
	public static final int MILLISECOND_ID			= 502;
	/** The token identifier for the "[min]" keyword. */
	public static final int MINUTE_ID				= 503;
	/** The token identifier for the "[h]" keyword. */
	public static final int HOUR_ID					= 504;
	/** The token identifier for the "[day]" keyword. */
	public static final int DAY_ID					= 505;
	/** The token identifier for the "[week]" keyword. */
	public static final int WEEK_ID					= 506;
	/** The token identifier for the "[yearj]" keyword. */
	public static final int JULIAN_YEAR_ID			= 507;
	/* Units of mass */
	/** The token identifier for the "[kg]" keyword. */
	public static final int KILOGRAM_ID				= 508;
	/** The token identifier for the "[gr]" keyword. */
	public static final int GRAM_ID					= 509;
	/** The token identifier for the "[mg]" keyword. */
	public static final int MILLIGRAM_ID			= 510;
	/** The token identifier for the "[dag]" keyword. */
	public static final int DECAGRAM_ID				= 511;
	/** The token identifier for the "[t]" keyword. */
	public static final int TONNE_ID				= 512;
	/** The token identifier for the "[oz]" keyword. */
	public static final int OUNCE_ID				= 513;
	/** The token identifier for the "[lb]" keyword. */
	public static final int POUND_ID				= 514;
	/* Units of information */
	/** The token identifier for the "[b]" keyword. */
	public static final int BIT_ID					= 601;
	/** The token identifier for the "[kb]" keyword. */
	public static final int KILOBIT_ID				= 602;
	/** The token identifier for the "[Mb]" keyword. */
	public static final int MEGABIT_ID				= 603;
	/** The token identifier for the "[Gb]" keyword. */
	public static final int GIGABIT_ID				= 604;
	/** The token identifier for the "[Tb]" keyword. */
	public static final int TERABIT_ID				= 605;
	/** The token identifier for the "[Pb]" keyword. */
	public static final int PETABIT_ID				= 606;
	/** The token identifier for the "[Eb]" keyword. */
	public static final int EXABIT_ID				= 607;
	/** The token identifier for the "[Zb]" keyword. */
	public static final int ZETTABIT_ID				= 608;
	/** The token identifier for the "[Yb]" keyword. */
	public static final int YOTTABIT_ID				= 609;
	/** The token identifier for the "[B]" keyword. */
	public static final int BYTE_ID					= 610;
	/** The token identifier for the "[kB]" keyword. */
	public static final int KILOBYTE_ID				= 611;
	/** The token identifier for the "[MB]" keyword. */
	public static final int MEGABYTE_ID				= 612;
	/** The token identifier for the "[GB]" keyword. */
	public static final int GIGABYTE_ID				= 613;
	/** The token identifier for the "[TB]" keyword. */
	public static final int TERABYTE_ID				= 614;
	/** The token identifier for the "[PB]" keyword. */
	public static final int PETABYTE_ID				= 615;
	/** The token identifier for the "[EB]" keyword. */
	public static final int EXABYTE_ID				= 616;
	/** The token identifier for the "[ZB]" keyword. */
	public static final int ZETTABYTE_ID			= 617;
	/** The token identifier for the "[YB]" keyword. */
	public static final int YOTTABYTE_ID			= 618;
	/* Units of energy */
	/** The token identifier for the "[J]" keyword. */
	public static final int JOULE_ID				= 701;
	/** The token identifier for the "[eV]" keyword. */
	public static final int ELECTRONO_VOLT_ID		= 702;
	/** The token identifier for the "[keV]" keyword. */
	public static final int KILO_ELECTRONO_VOLT_ID	= 703;
	/** The token identifier for the "[MeV]" keyword. */
	public static final int MEGA_ELECTRONO_VOLT_ID	= 704;
	/** The token identifier for the "[GeV]" keyword. */
	public static final int GIGA_ELECTRONO_VOLT_ID	= 705;
	/** The token identifier for the "[TeV]" keyword. */
	public static final int TERA_ELECTRONO_VOLT_ID	= 706;
	/* Units of speed */
	/** The token identifier for the "[m/s]" keyword. */
	public static final int METRE_PER_SECOND_ID		= 801;
	/** The token identifier for the "[km/h]" keyword. */
	public static final int KILOMETRE_PER_HOUR_ID	= 802;
	/** The token identifier for the "[mi/h]" keyword. */
	public static final int MILE_PER_HOUR_ID		= 803;
	/** The token identifier for the "[knot]" keyword. */
	public static final int KNOT_ID					= 804;
	/* Units of acceleration */
	/** The token identifier for the "[m/s2]" keyword. */
	public static final int METRE_PER_SECOND2_ID	= 901;
	/** The token identifier for the "[km/h2]" keyword. */
	public static final int KILOMETRE_PER_HOUR2_ID	= 902;
	/** The token identifier for the "[mi/h2]" keyword. */
	public static final int MILE_PER_HOUR2_ID		= 903;
	/* Units of angle */
	/** The token identifier for the "[rad]" keyword. */
	public static final int RADIAN_ARC_ID			= 1001;
	/** The token identifier for the "[deg]" keyword. */
	public static final int DEGREE_ARC_ID			= 1002;
	/** The token identifier for the "[']" keyword. */
	public static final int MINUTE_ARC_ID			= 1003;
	/** The token identifier for the "['']" keyword. */
	public static final int SECOND_ARC_ID			= 1004;

	/*
	 * Unit - tokens key words.
	 */
	/* Ratio, Fraction */
	/** The parser spelling for the "[%]" keyword. */
	public static final String PERC_STR					= "[%]";
	/** The parser spelling for the "[%%]" keyword. */
	public static final String PERM_STR					= "[%%]";
	/* Metric prefixes */
	/** The parser spelling for the "[Y]" keyword. */
	public static final String YOTTA_STR				= "[Y]";
	/** The parser spelling for the "[sept]" keyword. */
	public static final String YOTTA_SEPT_STR			= "[sept]";
	/** The parser spelling for the "[Z]" keyword. */
	public static final String ZETTA_STR				= "[Z]";
	/** The parser spelling for the "[sext]" keyword. */
	public static final String ZETTA_SEXT_STR			= "[sext]";
	/** The parser spelling for the "[E]" keyword. */
	public static final String EXA_STR					= "[E]";
	/** The parser spelling for the "[quint]" keyword. */
	public static final String EXA_QUINT_STR			= "[quint]";
	/** The parser spelling for the "[P]" keyword. */
	public static final String PETA_STR					= "[P]";
	/** The parser spelling for the "[quad]" keyword. */
	public static final String PETA_QUAD_STR			= "[quad]";
	/** The parser spelling for the "[T]" keyword. */
	public static final String TERA_STR					= "[T]";
	/** The parser spelling for the "[tril]" keyword. */
	public static final String TERA_TRIL_STR			= "[tril]";
	/** The parser spelling for the "[G]" keyword. */
	public static final String GIGA_STR					= "[G]";
	/** The parser spelling for the "[bil]" keyword. */
	public static final String GIGA_BIL_STR				= "[bil]";
	/** The parser spelling for the "[M]" keyword. */
	public static final String MEGA_STR					= "[M]";
	/** The parser spelling for the "[mil]" keyword. */
	public static final String MEGA_MIL_STR				= "[mil]";
	/** The parser spelling for the "[k]" keyword. */
	public static final String KILO_STR					= "[k]";
	/** The parser spelling for the "[th]" keyword. */
	public static final String KILO_TH_STR				= "[th]";
	/** The parser spelling for the "[hecto]" keyword. */
	public static final String HECTO_STR				= "[hecto]";
	/** The parser spelling for the "[hund]" keyword. */
	public static final String HECTO_HUND_STR			= "[hund]";
	/** The parser spelling for the "[deca]" keyword. */
	public static final String DECA_STR					= "[deca]";
	/** The parser spelling for the "[ten]" keyword. */
	public static final String DECA_TEN_STR				= "[ten]";
	/** The parser spelling for the "[deci]" keyword. */
	public static final String DECI_STR					= "[deci]";
	/** The parser spelling for the "[centi]" keyword. */
	public static final String CENTI_STR				= "[centi]";
	/** The parser spelling for the "[milli]" keyword. */
	public static final String MILLI_STR				= "[milli]";
	/** The parser spelling for the "[mic]" keyword. */
	public static final String MICRO_STR				= "[mic]";
	/** The parser spelling for the "[n]" keyword. */
	public static final String NANO_STR					= "[n]";
	/** The parser spelling for the "[p]" keyword. */
	public static final String PICO_STR					= "[p]";
	/** The parser spelling for the "[f]" keyword. */
	public static final String FEMTO_STR				= "[f]";
	/** The parser spelling for the "[a]" keyword. */
	public static final String ATTO_STR					= "[a]";
	/** The parser spelling for the "[z]" keyword. */
	public static final String ZEPTO_STR				= "[z]";
	/** The parser spelling for the "[y]" keyword. */
	public static final String YOCTO_STR				= "[y]";
	/* Units of length / distance */
	/** The parser spelling for the "[m]" keyword. */
	public static final String METRE_STR				= "[m]";
	/** The parser spelling for the "[km]" keyword. */
	public static final String KILOMETRE_STR			= "[km]";
	/** The parser spelling for the "[cm]" keyword. */
	public static final String CENTIMETRE_STR			= "[cm]";
	/** The parser spelling for the "[mm]" keyword. */
	public static final String MILLIMETRE_STR			= "[mm]";
	/** The parser spelling for the "[inch]" keyword. */
	public static final String INCH_STR					= "[inch]";
	/** The parser spelling for the "[yd]" keyword. */
	public static final String YARD_STR					= "[yd]";
	/** The parser spelling for the "[ft]" keyword. */
	public static final String FEET_STR					= "[ft]";
	/** The parser spelling for the "[mile]" keyword. */
	public static final String MILE_STR					= "[mile]";
	/** The parser spelling for the "[nmi]" keyword. */
	public static final String NAUTICAL_MILE_STR		= "[nmi]";
	/* Units of area */
	/** The parser spelling for the "[m2]" keyword. */
	public static final String METRE2_STR				= "[m2]";
	/** The parser spelling for the "[cm2]" keyword. */
	public static final String CENTIMETRE2_STR			= "[cm2]";
	/** The parser spelling for the "[mm2]" keyword. */
	public static final String MILLIMETRE2_STR			= "[mm2]";
	/** The parser spelling for the "[are]" keyword. */
	public static final String ARE_STR					= "[are]";
	/** The parser spelling for the "[ha]" keyword. */
	public static final String HECTARE_STR				= "[ha]";
	/** The parser spelling for the "[acre]" keyword. */
	public static final String ACRE_STR					= "[acre]";
	/** The parser spelling for the "[km2]" keyword. */
	public static final String KILOMETRE2_STR			= "[km2]";
	/* Units of volume */
	/** The parser spelling for the "[mm3]" keyword. */
	public static final String MILLIMETRE3_STR			= "[mm3]";
	/** The parser spelling for the "[cm3]" keyword. */
	public static final String CENTIMETRE3_STR			= "[cm3]";
	/** The parser spelling for the "[m3]" keyword. */
	public static final String METRE3_STR				= "[m3]";
	/** The parser spelling for the "[km3]" keyword. */
	public static final String KILOMETRE3_STR			= "[km3]";
	/** The parser spelling for the "[ml]" keyword. */
	public static final String MILLILITRE_STR			= "[ml]";
	/** The parser spelling for the "[l]" keyword. */
	public static final String LITRE_STR				= "[l]";
	/** The parser spelling for the "[gall]" keyword. */
	public static final String GALLON_STR				= "[gall]";
	/** The parser spelling for the "[pint]" keyword. */
	public static final String PINT_STR					= "[pint]";
	/* Units of time */
	/** The parser spelling for the "[s]" keyword. */
	public static final String SECOND_STR				= "[s]";
	/** The parser spelling for the "[ms]" keyword. */
	public static final String MILLISECOND_STR			= "[ms]";
	/** The parser spelling for the "[min]" keyword. */
	public static final String MINUTE_STR				= "[min]";
	/** The parser spelling for the "[h]" keyword. */
	public static final String HOUR_STR					= "[h]";
	/** The parser spelling for the "[day]" keyword. */
	public static final String DAY_STR					= "[day]";
	/** The parser spelling for the "[week]" keyword. */
	public static final String WEEK_STR					= "[week]";
	/** The parser spelling for the "[yearj]" keyword. */
	public static final String JULIAN_YEAR_STR			= "[yearj]";
	/* Units of mass */
	/** The parser spelling for the "[kg]" keyword. */
	public static final String KILOGRAM_STR				= "[kg]";
	/** The parser spelling for the "[gr]" keyword. */
	public static final String GRAM_STR					= "[gr]";
	/** The parser spelling for the "[mg]" keyword. */
	public static final String MILLIGRAM_STR			= "[mg]";
	/** The parser spelling for the "[dag]" keyword. */
	public static final String DECAGRAM_STR				= "[dag]";
	/** The parser spelling for the "[t]" keyword. */
	public static final String TONNE_STR				= "[t]";
	/** The parser spelling for the "[oz]" keyword. */
	public static final String OUNCE_STR				= "[oz]";
	/** The parser spelling for the "[lb]" keyword. */
	public static final String POUND_STR				= "[lb]";
	/* Units of information */
	/** The parser spelling for the "[b]" keyword. */
	public static final String BIT_STR					= "[b]";
	/** The parser spelling for the "[kb]" keyword. */
	public static final String KILOBIT_STR				= "[kb]";
	/** The parser spelling for the "[Mb]" keyword. */
	public static final String MEGABIT_STR				= "[Mb]";
	/** The parser spelling for the "[Gb]" keyword. */
	public static final String GIGABIT_STR				= "[Gb]";
	/** The parser spelling for the "[Tb]" keyword. */
	public static final String TERABIT_STR				= "[Tb]";
	/** The parser spelling for the "[Pb]" keyword. */
	public static final String PETABIT_STR				= "[Pb]";
	/** The parser spelling for the "[Eb]" keyword. */
	public static final String EXABIT_STR				= "[Eb]";
	/** The parser spelling for the "[Zb]" keyword. */
	public static final String ZETTABIT_STR				= "[Zb]";
	/** The parser spelling for the "[Yb]" keyword. */
	public static final String YOTTABIT_STR				= "[Yb]";
	/** The parser spelling for the "[B]" keyword. */
	public static final String BYTE_STR					= "[B]";
	/** The parser spelling for the "[kB]" keyword. */
	public static final String KILOBYTE_STR				= "[kB]";
	/** The parser spelling for the "[MB]" keyword. */
	public static final String MEGABYTE_STR				= "[MB]";
	/** The parser spelling for the "[GB]" keyword. */
	public static final String GIGABYTE_STR				= "[GB]";
	/** The parser spelling for the "[TB]" keyword. */
	public static final String TERABYTE_STR				= "[TB]";
	/** The parser spelling for the "[PB]" keyword. */
	public static final String PETABYTE_STR				= "[PB]";
	/** The parser spelling for the "[EB]" keyword. */
	public static final String EXABYTE_STR				= "[EB]";
	/** The parser spelling for the "[ZB]" keyword. */
	public static final String ZETTABYTE_STR			= "[ZB]";
	/** The parser spelling for the "[YB]" keyword. */
	public static final String YOTTABYTE_STR			= "[YB]";
	/* Units of energy */
	/** The parser spelling for the "[J]" keyword. */
	public static final String JOULE_STR				= "[J]";
	/** The parser spelling for the "[eV]" keyword. */
	public static final String ELECTRONO_VOLT_STR		= "[eV]";
	/** The parser spelling for the "[keV]" keyword. */
	public static final String KILO_ELECTRONO_VOLT_STR	= "[keV]";
	/** The parser spelling for the "[MeV]" keyword. */
	public static final String MEGA_ELECTRONO_VOLT_STR	= "[MeV]";
	/** The parser spelling for the "[GeV]" keyword. */
	public static final String GIGA_ELECTRONO_VOLT_STR	= "[GeV]";
	/** The parser spelling for the "[TeV]" keyword. */
	public static final String TERA_ELECTRONO_VOLT_STR	= "[TeV]";
	/* Units of speed */
	/** The parser spelling for the "[m/s]" keyword. */
	public static final String METRE_PER_SECOND_STR		= "[m/s]";
	/** The parser spelling for the "[km/h]" keyword. */
	public static final String KILOMETRE_PER_HOUR_STR	= "[km/h]";
	/** The parser spelling for the "[mi/h]" keyword. */
	public static final String MILE_PER_HOUR_STR		= "[mi/h]";
	/** The parser spelling for the "[knot]" keyword. */
	public static final String KNOT_STR					= "[knot]";
	/* Units of acceleration */
	/** The parser spelling for the "[m/s2]" keyword. */
	public static final String METRE_PER_SECOND2_STR	= "[m/s2]";
	/** The parser spelling for the "[km/h2]" keyword. */
	public static final String KILOMETRE_PER_HOUR2_STR	= "[km/h2]";
	/** The parser spelling for the "[mi/h2]" keyword. */
	public static final String MILE_PER_HOUR2_STR		= "[mi/h2]";
	/* Units of angle */
	/** The parser spelling for the "[rad]" keyword. */
	public static final String RADIAN_ARC_STR			= "[rad]";
	/** The parser spelling for the "[deg]" keyword. */
	public static final String DEGREE_ARC_STR			= "[deg]";
	/** The parser spelling for the "[']" keyword. */
	public static final String MINUTE_ARC_STR			= "[']";
	/** The parser spelling for the "['']" keyword. */
	public static final String SECOND_ARC_STR			= "['']";
	/*
	 * Unit - syntax.
	 */
	/* Ratio, Fraction */
	/** The usage syntax displayed in help for the "[%]" keyword. */
	public static final String PERC_SYN					= PERC_STR;
	/** The usage syntax displayed in help for the "[%%]" keyword. */
	public static final String PERM_SYN					= PERM_STR;
	/* Metric prefixes */
	/** The usage syntax displayed in help for the "[Y]" keyword. */
	public static final String YOTTA_SYN				= YOTTA_STR;
	/** The usage syntax displayed in help for the "[sept]" keyword. */
	public static final String YOTTA_SEPT_SYN			= YOTTA_SEPT_STR;
	/** The usage syntax displayed in help for the "[Z]" keyword. */
	public static final String ZETTA_SYN				= ZETTA_STR;
	/** The usage syntax displayed in help for the "[sext]" keyword. */
	public static final String ZETTA_SEXT_SYN			= ZETTA_SEXT_STR;
	/** The usage syntax displayed in help for the "[E]" keyword. */
	public static final String EXA_SYN					= EXA_STR;
	/** The usage syntax displayed in help for the "[quint]" keyword. */
	public static final String EXA_QUINT_SYN			= EXA_QUINT_STR;
	/** The usage syntax displayed in help for the "[P]" keyword. */
	public static final String PETA_SYN					= PETA_STR;
	/** The usage syntax displayed in help for the "[quad]" keyword. */
	public static final String PETA_QUAD_SYN			= PETA_QUAD_STR;
	/** The usage syntax displayed in help for the "[T]" keyword. */
	public static final String TERA_SYN					= TERA_STR;
	/** The usage syntax displayed in help for the "[tril]" keyword. */
	public static final String TERA_TRIL_SYN			= TERA_TRIL_STR;
	/** The usage syntax displayed in help for the "[G]" keyword. */
	public static final String GIGA_SYN					= GIGA_STR;
	/** The usage syntax displayed in help for the "[bil]" keyword. */
	public static final String GIGA_BIL_SYN				= GIGA_BIL_STR;
	/** The usage syntax displayed in help for the "[M]" keyword. */
	public static final String MEGA_SYN					= MEGA_STR;
	/** The usage syntax displayed in help for the "[mil]" keyword. */
	public static final String MEGA_MIL_SYN				= MEGA_MIL_STR;
	/** The usage syntax displayed in help for the "[k]" keyword. */
	public static final String KILO_SYN					= KILO_STR;
	/** The usage syntax displayed in help for the "[th]" keyword. */
	public static final String KILO_TH_SYN				= KILO_TH_STR;
	/** The usage syntax displayed in help for the "[hecto]" keyword. */
	public static final String HECTO_SYN				= HECTO_STR;
	/** The usage syntax displayed in help for the "[hund]" keyword. */
	public static final String HECTO_HUND_SYN			= HECTO_HUND_STR;
	/** The usage syntax displayed in help for the "[deca]" keyword. */
	public static final String DECA_SYN					= DECA_STR;
	/** The usage syntax displayed in help for the "[ten]" keyword. */
	public static final String DECA_TEN_SYN				= DECA_TEN_STR;
	/** The usage syntax displayed in help for the "[deci]" keyword. */
	public static final String DECI_SYN					= DECI_STR;
	/** The usage syntax displayed in help for the "[centi]" keyword. */
	public static final String CENTI_SYN				= CENTI_STR;
	/** The usage syntax displayed in help for the "[milli]" keyword. */
	public static final String MILLI_SYN				= MILLI_STR;
	/** The usage syntax displayed in help for the "[mic]" keyword. */
	public static final String MICRO_SYN				= MICRO_STR;
	/** The usage syntax displayed in help for the "[n]" keyword. */
	public static final String NANO_SYN					= NANO_STR;
	/** The usage syntax displayed in help for the "[p]" keyword. */
	public static final String PICO_SYN					= PICO_STR;
	/** The usage syntax displayed in help for the "[f]" keyword. */
	public static final String FEMTO_SYN				= FEMTO_STR;
	/** The usage syntax displayed in help for the "[a]" keyword. */
	public static final String ATTO_SYN					= ATTO_STR;
	/** The usage syntax displayed in help for the "[z]" keyword. */
	public static final String ZEPTO_SYN				= ZEPTO_STR;
	/** The usage syntax displayed in help for the "[y]" keyword. */
	public static final String YOCTO_SYN				= YOCTO_STR;
	/* Units of length / distance */
	/** The usage syntax displayed in help for the "[m]" keyword. */
	public static final String METRE_SYN				= METRE_STR;
	/** The usage syntax displayed in help for the "[km]" keyword. */
	public static final String KILOMETRE_SYN			= KILOMETRE_STR;
	/** The usage syntax displayed in help for the "[cm]" keyword. */
	public static final String CENTIMETRE_SYN			= CENTIMETRE_STR;
	/** The usage syntax displayed in help for the "[mm]" keyword. */
	public static final String MILLIMETRE_SYN			= MILLIMETRE_STR;
	/** The usage syntax displayed in help for the "[inch]" keyword. */
	public static final String INCH_SYN					= INCH_STR;
	/** The usage syntax displayed in help for the "[yd]" keyword. */
	public static final String YARD_SYN					= YARD_STR;
	/** The usage syntax displayed in help for the "[ft]" keyword. */
	public static final String FEET_SYN					= FEET_STR;
	/** The usage syntax displayed in help for the "[mile]" keyword. */
	public static final String MILE_SYN					= MILE_STR;
	/** The usage syntax displayed in help for the "[nmi]" keyword. */
	public static final String NAUTICAL_MILE_SYN		= NAUTICAL_MILE_STR;
	/* Units of area */
	/** The usage syntax displayed in help for the "[m2]" keyword. */
	public static final String METRE2_SYN				= METRE2_STR;
	/** The usage syntax displayed in help for the "[cm2]" keyword. */
	public static final String CENTIMETRE2_SYN			= CENTIMETRE2_STR;
	/** The usage syntax displayed in help for the "[mm2]" keyword. */
	public static final String MILLIMETRE2_SYN			= MILLIMETRE2_STR;
	/** The usage syntax displayed in help for the "[are]" keyword. */
	public static final String ARE_SYN					= ARE_STR;
	/** The usage syntax displayed in help for the "[ha]" keyword. */
	public static final String HECTARE_SYN				= HECTARE_STR;
	/** The usage syntax displayed in help for the "[acre]" keyword. */
	public static final String ACRE_SYN					= ACRE_STR;
	/** The usage syntax displayed in help for the "[km2]" keyword. */
	public static final String KILOMETRE2_SYN			= KILOMETRE2_STR;
	/* Units of volume */
	/** The usage syntax displayed in help for the "[mm3]" keyword. */
	public static final String MILLIMETRE3_SYN			= MILLIMETRE3_STR;
	/** The usage syntax displayed in help for the "[cm3]" keyword. */
	public static final String CENTIMETRE3_SYN			= CENTIMETRE3_STR;
	/** The usage syntax displayed in help for the "[m3]" keyword. */
	public static final String METRE3_SYN				= METRE3_STR;
	/** The usage syntax displayed in help for the "[km3]" keyword. */
	public static final String KILOMETRE3_SYN			= KILOMETRE3_STR;
	/** The usage syntax displayed in help for the "[ml]" keyword. */
	public static final String MILLILITRE_SYN			= MILLILITRE_STR;
	/** The usage syntax displayed in help for the "[l]" keyword. */
	public static final String LITRE_SYN				= LITRE_STR;
	/** The usage syntax displayed in help for the "[gall]" keyword. */
	public static final String GALLON_SYN				= GALLON_STR;
	/** The usage syntax displayed in help for the "[pint]" keyword. */
	public static final String PINT_SYN					= PINT_STR;
	/* Units of time */
	/** The usage syntax displayed in help for the "[s]" keyword. */
	public static final String SECOND_SYN				= SECOND_STR;
	/** The usage syntax displayed in help for the "[ms]" keyword. */
	public static final String MILLISECOND_SYN			= MILLISECOND_STR;
	/** The usage syntax displayed in help for the "[min]" keyword. */
	public static final String MINUTE_SYN				= MINUTE_STR;
	/** The usage syntax displayed in help for the "[h]" keyword. */
	public static final String HOUR_SYN					= HOUR_STR;
	/** The usage syntax displayed in help for the "[day]" keyword. */
	public static final String DAY_SYN					= DAY_STR;
	/** The usage syntax displayed in help for the "[week]" keyword. */
	public static final String WEEK_SYN					= WEEK_STR;
	/** The usage syntax displayed in help for the "[yearj]" keyword. */
	public static final String JULIAN_YEAR_SYN			= JULIAN_YEAR_STR;
	/* Units of mass */
	/** The usage syntax displayed in help for the "[kg]" keyword. */
	public static final String KILOGRAM_SYN				= KILOGRAM_STR;
	/** The usage syntax displayed in help for the "[gr]" keyword. */
	public static final String GRAM_SYN					= GRAM_STR;
	/** The usage syntax displayed in help for the "[mg]" keyword. */
	public static final String MILLIGRAM_SYN			= MILLIGRAM_STR;
	/** The usage syntax displayed in help for the "[dag]" keyword. */
	public static final String DECAGRAM_SYN				= DECAGRAM_STR;
	/** The usage syntax displayed in help for the "[t]" keyword. */
	public static final String TONNE_SYN				= TONNE_STR;
	/** The usage syntax displayed in help for the "[oz]" keyword. */
	public static final String OUNCE_SYN				= OUNCE_STR;
	/** The usage syntax displayed in help for the "[lb]" keyword. */
	public static final String POUND_SYN				= POUND_STR;
	/* Units of information */
	/** The usage syntax displayed in help for the "[b]" keyword. */
	public static final String BIT_SYN					= BIT_STR;
	/** The usage syntax displayed in help for the "[kb]" keyword. */
	public static final String KILOBIT_SYN				= KILOBIT_STR;
	/** The usage syntax displayed in help for the "[Mb]" keyword. */
	public static final String MEGABIT_SYN				= MEGABIT_STR;
	/** The usage syntax displayed in help for the "[Gb]" keyword. */
	public static final String GIGABIT_SYN				= GIGABIT_STR;
	/** The usage syntax displayed in help for the "[Tb]" keyword. */
	public static final String TERABIT_SYN				= TERABIT_STR;
	/** The usage syntax displayed in help for the "[Pb]" keyword. */
	public static final String PETABIT_SYN				= PETABIT_STR;
	/** The usage syntax displayed in help for the "[Eb]" keyword. */
	public static final String EXABIT_SYN				= EXABIT_STR;
	/** The usage syntax displayed in help for the "[Zb]" keyword. */
	public static final String ZETTABIT_SYN				= ZETTABIT_STR;
	/** The usage syntax displayed in help for the "[Yb]" keyword. */
	public static final String YOTTABIT_SYN				= YOTTABIT_STR;
	/** The usage syntax displayed in help for the "[B]" keyword. */
	public static final String BYTE_SYN					= BYTE_STR;
	/** The usage syntax displayed in help for the "[kB]" keyword. */
	public static final String KILOBYTE_SYN				= KILOBYTE_STR;
	/** The usage syntax displayed in help for the "[MB]" keyword. */
	public static final String MEGABYTE_SYN				= MEGABYTE_STR;
	/** The usage syntax displayed in help for the "[GB]" keyword. */
	public static final String GIGABYTE_SYN				= GIGABYTE_STR;
	/** The usage syntax displayed in help for the "[TB]" keyword. */
	public static final String TERABYTE_SYN				= TERABYTE_STR;
	/** The usage syntax displayed in help for the "[PB]" keyword. */
	public static final String PETABYTE_SYN				= PETABYTE_STR;
	/** The usage syntax displayed in help for the "[EB]" keyword. */
	public static final String EXABYTE_SYN				= EXABYTE_STR;
	/** The usage syntax displayed in help for the "[ZB]" keyword. */
	public static final String ZETTABYTE_SYN			= ZETTABYTE_STR;
	/** The usage syntax displayed in help for the "[YB]" keyword. */
	public static final String YOTTABYTE_SYN			= YOTTABYTE_STR;
	/* Units of energy */
	/** The usage syntax displayed in help for the "[J]" keyword. */
	public static final String JOULE_SYN				= JOULE_STR;
	/** The usage syntax displayed in help for the "[eV]" keyword. */
	public static final String ELECTRONO_VOLT_SYN		= ELECTRONO_VOLT_STR;
	/** The usage syntax displayed in help for the "[keV]" keyword. */
	public static final String KILO_ELECTRONO_VOLT_SYN	= KILO_ELECTRONO_VOLT_STR;
	/** The usage syntax displayed in help for the "[MeV]" keyword. */
	public static final String MEGA_ELECTRONO_VOLT_SYN	= MEGA_ELECTRONO_VOLT_STR;
	/** The usage syntax displayed in help for the "[GeV]" keyword. */
	public static final String GIGA_ELECTRONO_VOLT_SYN	= GIGA_ELECTRONO_VOLT_STR;
	/** The usage syntax displayed in help for the "[TeV]" keyword. */
	public static final String TERA_ELECTRONO_VOLT_SYN	= TERA_ELECTRONO_VOLT_STR;
	/* Units of speed */
	/** The usage syntax displayed in help for the "[m/s]" keyword. */
	public static final String METRE_PER_SECOND_SYN		= METRE_PER_SECOND_STR;
	/** The usage syntax displayed in help for the "[km/h]" keyword. */
	public static final String KILOMETRE_PER_HOUR_SYN	= KILOMETRE_PER_HOUR_STR;
	/** The usage syntax displayed in help for the "[mi/h]" keyword. */
	public static final String MILE_PER_HOUR_SYN		= MILE_PER_HOUR_STR;
	/** The usage syntax displayed in help for the "[knot]" keyword. */
	public static final String KNOT_SYN					= KNOT_STR;
	/* Units of acceleration */
	/** The usage syntax displayed in help for the "[m/s2]" keyword. */
	public static final String METRE_PER_SECOND2_SYN	= METRE_PER_SECOND2_STR;
	/** The usage syntax displayed in help for the "[km/h2]" keyword. */
	public static final String KILOMETRE_PER_HOUR2_SYN	= KILOMETRE_PER_HOUR2_STR;
	/** The usage syntax displayed in help for the "[mi/h2]" keyword. */
	public static final String MILE_PER_HOUR2_SYN		= MILE_PER_HOUR2_STR;
	/* Units of angle */
	/** The usage syntax displayed in help for the "[rad]" keyword. */
	public static final String RADIAN_ARC_SYN			= RADIAN_ARC_STR;
	/** The usage syntax displayed in help for the "[deg]" keyword. */
	public static final String DEGREE_ARC_SYN			= DEGREE_ARC_STR;
	/** The usage syntax displayed in help for the "[']" keyword. */
	public static final String MINUTE_ARC_SYN			= MINUTE_ARC_STR;
	/** The usage syntax displayed in help for the "['']" keyword. */
	public static final String SECOND_ARC_SYN			= SECOND_ARC_STR;

	/*
	 * Unit - tokens description.
	 */
	/** The localized description displayed in help for the "[%]" keyword. */
	public static String PERC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[%%]" keyword. */
	public static String PERM_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[Y]" keyword. */
	public static String YOTTA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[Z]" keyword. */
	public static String ZETTA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[E]" keyword. */
	public static String EXA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[P]" keyword. */
	public static String PETA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[T]" keyword. */
	public static String TERA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[G]" keyword. */
	public static String GIGA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[M]" keyword. */
	public static String MEGA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[k]" keyword. */
	public static String KILO_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[hecto]" keyword. */
	public static String HECTO_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[deca]" keyword. */
	public static String DECA_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[deci]" keyword. */
	public static String DECI_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[centi]" keyword. */
	public static String CENTI_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[milli]" keyword. */
	public static String MILLI_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[mic]" keyword. */
	public static String MICRO_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[n]" keyword. */
	public static String NANO_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[p]" keyword. */
	public static String PICO_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[f]" keyword. */
	public static String FEMTO_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[a]" keyword. */
	public static String ATTO_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[z]" keyword. */
	public static String ZEPTO_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[y]" keyword. */
	public static String YOCTO_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[m]" keyword. */
	public static String METRE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[km]" keyword. */
	public static String KILOMETRE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[cm]" keyword. */
	public static String CENTIMETRE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[mm]" keyword. */
	public static String MILLIMETRE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[inch]" keyword. */
	public static String INCH_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[yd]" keyword. */
	public static String YARD_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[ft]" keyword. */
	public static String FEET_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[mile]" keyword. */
	public static String MILE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[nmi]" keyword. */
	public static String NAUTICAL_MILE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[m2]" keyword. */
	public static String METRE2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[cm2]" keyword. */
	public static String CENTIMETRE2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[mm2]" keyword. */
	public static String MILLIMETRE2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[are]" keyword. */
	public static String ARE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[ha]" keyword. */
	public static String HECTARE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[acre]" keyword. */
	public static String ACRE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[km2]" keyword. */
	public static String KILOMETRE2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[mm3]" keyword. */
	public static String MILLIMETRE3_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[cm3]" keyword. */
	public static String CENTIMETRE3_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[m3]" keyword. */
	public static String METRE3_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[km3]" keyword. */
	public static String KILOMETRE3_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[ml]" keyword. */
	public static String MILLILITRE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[l]" keyword. */
	public static String LITRE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[gall]" keyword. */
	public static String GALLON_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[pint]" keyword. */
	public static String PINT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[s]" keyword. */
	public static String SECOND_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[ms]" keyword. */
	public static String MILLISECOND_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[min]" keyword. */
	public static String MINUTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[h]" keyword. */
	public static String HOUR_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[day]" keyword. */
	public static String DAY_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[week]" keyword. */
	public static String WEEK_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[yearj]" keyword. */
	public static String JULIAN_YEAR_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[kg]" keyword. */
	public static String KILOGRAM_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[gr]" keyword. */
	public static String GRAM_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[mg]" keyword. */
	public static String MILLIGRAM_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[dag]" keyword. */
	public static String DECAGRAM_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[t]" keyword. */
	public static String TONNE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[oz]" keyword. */
	public static String OUNCE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[lb]" keyword. */
	public static String POUND_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[b]" keyword. */
	public static String BIT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[kb]" keyword. */
	public static String KILOBIT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[Mb]" keyword. */
	public static String MEGABIT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[Gb]" keyword. */
	public static String GIGABIT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[Tb]" keyword. */
	public static String TERABIT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[Pb]" keyword. */
	public static String PETABIT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[Eb]" keyword. */
	public static String EXABIT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[Zb]" keyword. */
	public static String ZETTABIT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[Yb]" keyword. */
	public static String YOTTABIT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[B]" keyword. */
	public static String BYTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[kB]" keyword. */
	public static String KILOBYTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[MB]" keyword. */
	public static String MEGABYTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[GB]" keyword. */
	public static String GIGABYTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[TB]" keyword. */
	public static String TERABYTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[PB]" keyword. */
	public static String PETABYTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[EB]" keyword. */
	public static String EXABYTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[ZB]" keyword. */
	public static String ZETTABYTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[YB]" keyword. */
	public static String YOTTABYTE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[J]" keyword. */
	public static String JOULE_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[eV]" keyword. */
	public static String ELECTRONO_VOLT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[keV]" keyword. */
	public static String KILO_ELECTRONO_VOLT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[MeV]" keyword. */
	public static String MEGA_ELECTRONO_VOLT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[GeV]" keyword. */
	public static String GIGA_ELECTRONO_VOLT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[TeV]" keyword. */
	public static String TERA_ELECTRONO_VOLT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[m/s]" keyword. */
	public static String METRE_PER_SECOND_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[km/h]" keyword. */
	public static String KILOMETRE_PER_HOUR_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[mi/h]" keyword. */
	public static String MILE_PER_HOUR_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[knot]" keyword. */
	public static String KNOT_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[m/s2]" keyword. */
	public static String METRE_PER_SECOND2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[km/h2]" keyword. */
	public static String KILOMETRE_PER_HOUR2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[mi/h2]" keyword. */
	public static String MILE_PER_HOUR2_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[rad]" keyword. */
	public static String RADIAN_ARC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[deg]" keyword. */
	public static String DEGREE_ARC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "[']" keyword. */
	public static String MINUTE_ARC_DESC = ParserSymbol.NA;
	/** The localized description displayed in help for the "['']" keyword. */
	public static String SECOND_ARC_DESC = ParserSymbol.NA;
	/*
	 * Unit - since.
	 */
	/* Ratio, Fraction */
	/** The version in which the "[%]" keyword was introduced. */
	public static final String PERC_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[%%]" keyword was introduced. */
	public static final String PERM_SINCE					= mXparser.NAMEv40;
	/* Metric prefixes */
	/** The version in which the "[Y]" keyword was introduced. */
	public static final String YOTTA_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[Z]" keyword was introduced. */
	public static final String ZETTA_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[E]" keyword was introduced. */
	public static final String EXA_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[P]" keyword was introduced. */
	public static final String PETA_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[T]" keyword was introduced. */
	public static final String TERA_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[G]" keyword was introduced. */
	public static final String GIGA_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[M]" keyword was introduced. */
	public static final String MEGA_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[k]" keyword was introduced. */
	public static final String KILO_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[hecto]" keyword was introduced. */
	public static final String HECTO_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[deca]" keyword was introduced. */
	public static final String DECA_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[deci]" keyword was introduced. */
	public static final String DECI_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[centi]" keyword was introduced. */
	public static final String CENTI_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[milli]" keyword was introduced. */
	public static final String MILLI_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[mic]" keyword was introduced. */
	public static final String MICRO_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[n]" keyword was introduced. */
	public static final String NANO_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[p]" keyword was introduced. */
	public static final String PICO_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[f]" keyword was introduced. */
	public static final String FEMTO_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[a]" keyword was introduced. */
	public static final String ATTO_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[z]" keyword was introduced. */
	public static final String ZEPTO_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[y]" keyword was introduced. */
	public static final String YOCTO_SINCE					= mXparser.NAMEv40;
	/* Units of length / distance */
	/** The version in which the "[m]" keyword was introduced. */
	public static final String METRE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[km]" keyword was introduced. */
	public static final String KILOMETRE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[cm]" keyword was introduced. */
	public static final String CENTIMETRE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[mm]" keyword was introduced. */
	public static final String MILLIMETRE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[inch]" keyword was introduced. */
	public static final String INCH_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[yd]" keyword was introduced. */
	public static final String YARD_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[ft]" keyword was introduced. */
	public static final String FEET_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[mile]" keyword was introduced. */
	public static final String MILE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[nmi]" keyword was introduced. */
	public static final String NAUTICAL_MILE_SINCE			= mXparser.NAMEv40;
	/* Units of area */
	/** The version in which the "[m2]" keyword was introduced. */
	public static final String METRE2_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[cm2]" keyword was introduced. */
	public static final String CENTIMETRE2_SINCE			= mXparser.NAMEv40;
	/** The version in which the "[mm2]" keyword was introduced. */
	public static final String MILLIMETRE2_SINCE			= mXparser.NAMEv40;
	/** The version in which the "[are]" keyword was introduced. */
	public static final String ARE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[ha]" keyword was introduced. */
	public static final String HECTARE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[acre]" keyword was introduced. */
	public static final String ACRE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[km2]" keyword was introduced. */
	public static final String KILOMETRE2_SINCE				= mXparser.NAMEv40;
	/* Units of volume */
	/** The version in which the "[mm3]" keyword was introduced. */
	public static final String MILLIMETRE3_SINCE			= mXparser.NAMEv40;
	/** The version in which the "[cm3]" keyword was introduced. */
	public static final String CENTIMETRE3_SINCE			= mXparser.NAMEv40;
	/** The version in which the "[m3]" keyword was introduced. */
	public static final String METRE3_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[km3]" keyword was introduced. */
	public static final String KILOMETRE3_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[ml]" keyword was introduced. */
	public static final String MILLILITRE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[l]" keyword was introduced. */
	public static final String LITRE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[gall]" keyword was introduced. */
	public static final String GALLON_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[pint]" keyword was introduced. */
	public static final String PINT_SINCE					= mXparser.NAMEv40;
	/* Units of time */
	/** The version in which the "[s]" keyword was introduced. */
	public static final String SECOND_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[ms]" keyword was introduced. */
	public static final String MILLISECOND_SINCE			= mXparser.NAMEv40;
	/** The version in which the "[min]" keyword was introduced. */
	public static final String MINUTE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[h]" keyword was introduced. */
	public static final String HOUR_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[day]" keyword was introduced. */
	public static final String DAY_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[week]" keyword was introduced. */
	public static final String WEEK_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[yearj]" keyword was introduced. */
	public static final String JULIAN_YEAR_SINCE			= mXparser.NAMEv40;
	/* Units of mass */
	/** The version in which the "[kg]" keyword was introduced. */
	public static final String KILOGRAM_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[gr]" keyword was introduced. */
	public static final String GRAM_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[mg]" keyword was introduced. */
	public static final String MILLIGRAM_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[dag]" keyword was introduced. */
	public static final String DECAGRAM_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[t]" keyword was introduced. */
	public static final String TONNE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[oz]" keyword was introduced. */
	public static final String OUNCE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[lb]" keyword was introduced. */
	public static final String POUND_SINCE					= mXparser.NAMEv40;
	/* Units of information */
	/** The version in which the "[b]" keyword was introduced. */
	public static final String BIT_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[kb]" keyword was introduced. */
	public static final String KILOBIT_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[Mb]" keyword was introduced. */
	public static final String MEGABIT_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[Gb]" keyword was introduced. */
	public static final String GIGABIT_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[Tb]" keyword was introduced. */
	public static final String TERABIT_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[Pb]" keyword was introduced. */
	public static final String PETABIT_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[Eb]" keyword was introduced. */
	public static final String EXABIT_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[Zb]" keyword was introduced. */
	public static final String ZETTABIT_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[Yb]" keyword was introduced. */
	public static final String YOTTABIT_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[B]" keyword was introduced. */
	public static final String BYTE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[kB]" keyword was introduced. */
	public static final String KILOBYTE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[MB]" keyword was introduced. */
	public static final String MEGABYTE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[GB]" keyword was introduced. */
	public static final String GIGABYTE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[TB]" keyword was introduced. */
	public static final String TERABYTE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[PB]" keyword was introduced. */
	public static final String PETABYTE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[EB]" keyword was introduced. */
	public static final String EXABYTE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[ZB]" keyword was introduced. */
	public static final String ZETTABYTE_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[YB]" keyword was introduced. */
	public static final String YOTTABYTE_SINCE				= mXparser.NAMEv40;
	/* Units of energy */
	/** The version in which the "[J]" keyword was introduced. */
	public static final String JOULE_SINCE					= mXparser.NAMEv40;
	/** The version in which the "[eV]" keyword was introduced. */
	public static final String ELECTRONO_VOLT_SINCE			= mXparser.NAMEv40;
	/** The version in which the "[keV]" keyword was introduced. */
	public static final String KILO_ELECTRONO_VOLT_SINCE	= mXparser.NAMEv40;
	/** The version in which the "[MeV]" keyword was introduced. */
	public static final String MEGA_ELECTRONO_VOLT_SINCE	= mXparser.NAMEv40;
	/** The version in which the "[GeV]" keyword was introduced. */
	public static final String GIGA_ELECTRONO_VOLT_SINCE	= mXparser.NAMEv40;
	/** The version in which the "[TeV]" keyword was introduced. */
	public static final String TERA_ELECTRONO_VOLT_SINCE	= mXparser.NAMEv40;
	/* Units of speed */
	/** The version in which the "[m/s]" keyword was introduced. */
	public static final String METRE_PER_SECOND_SINCE		= mXparser.NAMEv40;
	/** The version in which the "[km/h]" keyword was introduced. */
	public static final String KILOMETRE_PER_HOUR_SINCE		= mXparser.NAMEv40;
	/** The version in which the "[mi/h]" keyword was introduced. */
	public static final String MILE_PER_HOUR_SINCE			= mXparser.NAMEv40;
	/** The version in which the "[knot]" keyword was introduced. */
	public static final String KNOT_SINCE					= mXparser.NAMEv40;
	/* Units of acceleration */
	/** The version in which the "[m/s2]" keyword was introduced. */
	public static final String METRE_PER_SECOND2_SINCE		= mXparser.NAMEv40;
	/** The version in which the "[km/h2]" keyword was introduced. */
	public static final String KILOMETRE_PER_HOUR2_SINCE	= mXparser.NAMEv40;
	/** The version in which the "[mi/h2]" keyword was introduced. */
	public static final String MILE_PER_HOUR2_SINCE			= mXparser.NAMEv40;
	/* Units of angle */
	/** The version in which the "[rad]" keyword was introduced. */
	public static final String RADIAN_ARC_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[deg]" keyword was introduced. */
	public static final String DEGREE_ARC_SINCE				= mXparser.NAMEv40;
	/** The version in which the "[']" keyword was introduced. */
	public static final String MINUTE_ARC_SINCE				= mXparser.NAMEv40;
	/** The version in which the "['']" keyword was introduced. */
	public static final String SECOND_ARC_SINCE				= mXparser.NAMEv40;
}