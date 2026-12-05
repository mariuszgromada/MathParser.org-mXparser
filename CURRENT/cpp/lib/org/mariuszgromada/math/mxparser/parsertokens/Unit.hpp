/*
 * @(#)Unit.hpp        6.1.0    2024-10-06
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

#ifndef ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_UNIT_H
#define ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_UNIT_H

#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesStd.hpp"

namespace org::mariuszgromada::math::mxparser::parsertokens {

	class API_VISIBLE Unit {
	public:
		Unit() = delete;

		/** The identifier of this token family. */
		static constexpr int TYPE_ID = 12;
		/** The localized name of this token family. */
		static StringPtr TYPE_DESC;

		/* Ratio, Fraction */
		/** The token identifier for the "[%]" keyword. */
		static constexpr int PERC_ID = 1;
		/** The token identifier for the "[%%]" keyword. */
		static constexpr int PERM_ID = 2;
		/* Metric prefixes */
		/** The token identifier for the "[Y]" keyword. */
		static constexpr int YOTTA_ID = 101;
		/** The token identifier for the "[Z]" keyword. */
		static constexpr int ZETTA_ID = 102;
		/** The token identifier for the "[E]" keyword. */
		static constexpr int EXA_ID = 103;
		/** The token identifier for the "[P]" keyword. */
		static constexpr int PETA_ID = 104;
		/** The token identifier for the "[T]" keyword. */
		static constexpr int TERA_ID = 105;
		/** The token identifier for the "[G]" keyword. */
		static constexpr int GIGA_ID = 106;
		/** The token identifier for the "[M]" keyword. */
		static constexpr int MEGA_ID = 107;
		/** The token identifier for the "[k]" keyword. */
		static constexpr int KILO_ID = 108;
		/** The token identifier for the "[hecto]" keyword. */
		static constexpr int HECTO_ID = 109;
		/** The token identifier for the "[deca]" keyword. */
		static constexpr int DECA_ID = 110;
		/** The token identifier for the "[deci]" keyword. */
		static constexpr int DECI_ID = 111;
		/** The token identifier for the "[centi]" keyword. */
		static constexpr int CENTI_ID = 112;
		/** The token identifier for the "[milli]" keyword. */
		static constexpr int MILLI_ID = 113;
		/** The token identifier for the "[mic]" keyword. */
		static constexpr int MICRO_ID = 114;
		/** The token identifier for the "[n]" keyword. */
		static constexpr int NANO_ID = 115;
		/** The token identifier for the "[p]" keyword. */
		static constexpr int PICO_ID = 116;
		/** The token identifier for the "[f]" keyword. */
		static constexpr int FEMTO_ID = 117;
		/** The token identifier for the "[a]" keyword. */
		static constexpr int ATTO_ID = 118;
		/** The token identifier for the "[z]" keyword. */
		static constexpr int ZEPTO_ID = 119;
		/** The token identifier for the "[y]" keyword. */
		static constexpr int YOCTO_ID = 120;
		/* Units of length / distance */
		/** The token identifier for the "[m]" keyword. */
		static constexpr int METRE_ID = 201;
		/** The token identifier for the "[km]" keyword. */
		static constexpr int KILOMETRE_ID = 202;
		/** The token identifier for the "[cm]" keyword. */
		static constexpr int CENTIMETRE_ID = 203;
		/** The token identifier for the "[mm]" keyword. */
		static constexpr int MILLIMETRE_ID = 204;
		/** The token identifier for the "[inch]" keyword. */
		static constexpr int INCH_ID = 205;
		/** The token identifier for the "[yd]" keyword. */
		static constexpr int YARD_ID = 206;
		/** The token identifier for the "[ft]" keyword. */
		static constexpr int FEET_ID = 207;
		/** The token identifier for the "[mile]" keyword. */
		static constexpr int MILE_ID = 208;
		/** The token identifier for the "[nmi]" keyword. */
		static constexpr int NAUTICAL_MILE_ID = 209;
		/* Units of area */
		/** The token identifier for the "[m2]" keyword. */
		static constexpr int METRE2_ID = 301;
		/** The token identifier for the "[cm2]" keyword. */
		static constexpr int CENTIMETRE2_ID = 302;
		/** The token identifier for the "[mm2]" keyword. */
		static constexpr int MILLIMETRE2_ID = 303;
		/** The token identifier for the "[are]" keyword. */
		static constexpr int ARE_ID = 304;
		/** The token identifier for the "[ha]" keyword. */
		static constexpr int HECTARE_ID = 305;
		/** The token identifier for the "[acre]" keyword. */
		static constexpr int ACRE_ID = 306;
		/** The token identifier for the "[km2]" keyword. */
		static constexpr int KILOMETRE2_ID = 307;
		/* Units of volume */
		/** The token identifier for the "[mm3]" keyword. */
		static constexpr int MILLIMETRE3_ID = 401;
		/** The token identifier for the "[cm3]" keyword. */
		static constexpr int CENTIMETRE3_ID = 402;
		/** The token identifier for the "[m3]" keyword. */
		static constexpr int METRE3_ID = 403;
		/** The token identifier for the "[km3]" keyword. */
		static constexpr int KILOMETRE3_ID = 404;
		/** The token identifier for the "[ml]" keyword. */
		static constexpr int MILLILITRE_ID = 405;
		/** The token identifier for the "[l]" keyword. */
		static constexpr int LITRE_ID = 406;
		/** The token identifier for the "[gall]" keyword. */
		static constexpr int GALLON_ID = 407;
		/** The token identifier for the "[pint]" keyword. */
		static constexpr int PINT_ID = 408;
		/* Units of time */
		/** The token identifier for the "[s]" keyword. */
		static constexpr int SECOND_ID = 501;
		/** The token identifier for the "[ms]" keyword. */
		static constexpr int MILLISECOND_ID = 502;
		/** The token identifier for the "[min]" keyword. */
		static constexpr int MINUTE_ID = 503;
		/** The token identifier for the "[h]" keyword. */
		static constexpr int HOUR_ID = 504;
		/** The token identifier for the "[day]" keyword. */
		static constexpr int DAY_ID = 505;
		/** The token identifier for the "[week]" keyword. */
		static constexpr int WEEK_ID = 506;
		/** The token identifier for the "[yearj]" keyword. */
		static constexpr int JULIAN_YEAR_ID = 507;
		/* Units of mass */
		/** The token identifier for the "[kg]" keyword. */
		static constexpr int KILOGRAM_ID = 508;
		/** The token identifier for the "[gr]" keyword. */
		static constexpr int GRAM_ID = 509;
		/** The token identifier for the "[mg]" keyword. */
		static constexpr int MILLIGRAM_ID = 510;
		/** The token identifier for the "[dag]" keyword. */
		static constexpr int DECAGRAM_ID = 511;
		/** The token identifier for the "[t]" keyword. */
		static constexpr int TONNE_ID = 512;
		/** The token identifier for the "[oz]" keyword. */
		static constexpr int OUNCE_ID = 513;
		/** The token identifier for the "[lb]" keyword. */
		static constexpr int POUND_ID = 514;
		/* Units of information */
		/** The token identifier for the "[b]" keyword. */
		static constexpr int BIT_ID = 601;
		/** The token identifier for the "[kb]" keyword. */
		static constexpr int KILOBIT_ID = 602;
		/** The token identifier for the "[Mb]" keyword. */
		static constexpr int MEGABIT_ID = 603;
		/** The token identifier for the "[Gb]" keyword. */
		static constexpr int GIGABIT_ID = 604;
		/** The token identifier for the "[Tb]" keyword. */
		static constexpr int TERABIT_ID = 605;
		/** The token identifier for the "[Pb]" keyword. */
		static constexpr int PETABIT_ID = 606;
		/** The token identifier for the "[Eb]" keyword. */
		static constexpr int EXABIT_ID = 607;
		/** The token identifier for the "[Zb]" keyword. */
		static constexpr int ZETTABIT_ID = 608;
		/** The token identifier for the "[Yb]" keyword. */
		static constexpr int YOTTABIT_ID = 609;
		/** The token identifier for the "[B]" keyword. */
		static constexpr int BYTE_ID = 610;
		/** The token identifier for the "[kB]" keyword. */
		static constexpr int KILOBYTE_ID = 611;
		/** The token identifier for the "[MB]" keyword. */
		static constexpr int MEGABYTE_ID = 612;
		/** The token identifier for the "[GB]" keyword. */
		static constexpr int GIGABYTE_ID = 613;
		/** The token identifier for the "[TB]" keyword. */
		static constexpr int TERABYTE_ID = 614;
		/** The token identifier for the "[PB]" keyword. */
		static constexpr int PETABYTE_ID = 615;
		/** The token identifier for the "[EB]" keyword. */
		static constexpr int EXABYTE_ID = 616;
		/** The token identifier for the "[ZB]" keyword. */
		static constexpr int ZETTABYTE_ID = 617;
		/** The token identifier for the "[YB]" keyword. */
		static constexpr int YOTTABYTE_ID = 618;
		/* Units of energy */
		/** The token identifier for the "[J]" keyword. */
		static constexpr int JOULE_ID = 701;
		/** The token identifier for the "[eV]" keyword. */
		static constexpr int ELECTRONO_VOLT_ID = 702;
		/** The token identifier for the "[keV]" keyword. */
		static constexpr int KILO_ELECTRONO_VOLT_ID = 703;
		/** The token identifier for the "[MeV]" keyword. */
		static constexpr int MEGA_ELECTRONO_VOLT_ID = 704;
		/** The token identifier for the "[GeV]" keyword. */
		static constexpr int GIGA_ELECTRONO_VOLT_ID = 705;
		/** The token identifier for the "[TeV]" keyword. */
		static constexpr int TERA_ELECTRONO_VOLT_ID = 706;
		/* Units of speed */
		/** The token identifier for the "[m/s]" keyword. */
		static constexpr int METRE_PER_SECOND_ID = 801;
		/** The token identifier for the "[km/h]" keyword. */
		static constexpr int KILOMETRE_PER_HOUR_ID = 802;
		/** The token identifier for the "[mi/h]" keyword. */
		static constexpr int MILE_PER_HOUR_ID = 803;
		/** The token identifier for the "[knot]" keyword. */
		static constexpr int KNOT_ID = 804;
		/* Units of acceleration */
		/** The token identifier for the "[m/s2]" keyword. */
		static constexpr int METRE_PER_SECOND2_ID = 901;
		/** The token identifier for the "[km/h2]" keyword. */
		static constexpr int KILOMETRE_PER_HOUR2_ID = 902;
		/** The token identifier for the "[mi/h2]" keyword. */
		static constexpr int MILE_PER_HOUR2_ID = 903;
		/* Units of angle */
		/** The token identifier for the "[rad]" keyword. */
		static constexpr int RADIAN_ARC_ID = 1001;
		/** The token identifier for the "[deg]" keyword. */
		static constexpr int DEGREE_ARC_ID = 1002;
		/** The token identifier for the "[']" keyword. */
		static constexpr int MINUTE_ARC_ID = 1003;
		/** The token identifier for the "['']" keyword. */
		static constexpr int SECOND_ARC_ID = 1004;

		/*
		 * Unit - tokens key words.
		 */
		/* Ratio, Fraction */
		/** The parser spelling for the "[%]" keyword. */
		static StringPtr PERC_STR;
		/** The parser spelling for the "[%%]" keyword. */
		static StringPtr PERM_STR;
		/* Metric prefixes */
		/** The parser spelling for the "[Y]" keyword. */
		static StringPtr YOTTA_STR;
		/** The parser spelling for the "[sept]" keyword. */
		static StringPtr YOTTA_SEPT_STR;
		/** The parser spelling for the "[Z]" keyword. */
		static StringPtr ZETTA_STR;
		/** The parser spelling for the "[sext]" keyword. */
		static StringPtr ZETTA_SEXT_STR;
		/** The parser spelling for the "[E]" keyword. */
		static StringPtr EXA_STR;
		/** The parser spelling for the "[quint]" keyword. */
		static StringPtr EXA_QUINT_STR;
		/** The parser spelling for the "[P]" keyword. */
		static StringPtr PETA_STR;
		/** The parser spelling for the "[quad]" keyword. */
		static StringPtr PETA_QUAD_STR;
		/** The parser spelling for the "[T]" keyword. */
		static StringPtr TERA_STR;
		/** The parser spelling for the "[tril]" keyword. */
		static StringPtr TERA_TRIL_STR;
		/** The parser spelling for the "[G]" keyword. */
		static StringPtr GIGA_STR;
		/** The parser spelling for the "[bil]" keyword. */
		static StringPtr GIGA_BIL_STR;
		/** The parser spelling for the "[M]" keyword. */
		static StringPtr MEGA_STR;
		/** The parser spelling for the "[mil]" keyword. */
		static StringPtr MEGA_MIL_STR;
		/** The parser spelling for the "[k]" keyword. */
		static StringPtr KILO_STR;
		/** The parser spelling for the "[th]" keyword. */
		static StringPtr KILO_TH_STR;
		/** The parser spelling for the "[hecto]" keyword. */
		static StringPtr HECTO_STR;
		/** The parser spelling for the "[hund]" keyword. */
		static StringPtr HECTO_HUND_STR;
		/** The parser spelling for the "[deca]" keyword. */
		static StringPtr DECA_STR;
		/** The parser spelling for the "[ten]" keyword. */
		static StringPtr DECA_TEN_STR;
		/** The parser spelling for the "[deci]" keyword. */
		static StringPtr DECI_STR;
		/** The parser spelling for the "[centi]" keyword. */
		static StringPtr CENTI_STR;
		/** The parser spelling for the "[milli]" keyword. */
		static StringPtr MILLI_STR;
		/** The parser spelling for the "[mic]" keyword. */
		static StringPtr MICRO_STR;
		/** The parser spelling for the "[n]" keyword. */
		static StringPtr NANO_STR;
		/** The parser spelling for the "[p]" keyword. */
		static StringPtr PICO_STR;
		/** The parser spelling for the "[f]" keyword. */
		static StringPtr FEMTO_STR;
		/** The parser spelling for the "[a]" keyword. */
		static StringPtr ATTO_STR;
		/** The parser spelling for the "[z]" keyword. */
		static StringPtr ZEPTO_STR;
		/** The parser spelling for the "[y]" keyword. */
		static StringPtr YOCTO_STR;
		/* Units of length / distance */
		/** The parser spelling for the "[m]" keyword. */
		static StringPtr METRE_STR;
		/** The parser spelling for the "[km]" keyword. */
		static StringPtr KILOMETRE_STR;
		/** The parser spelling for the "[cm]" keyword. */
		static StringPtr CENTIMETRE_STR;
		/** The parser spelling for the "[mm]" keyword. */
		static StringPtr MILLIMETRE_STR;
		/** The parser spelling for the "[inch]" keyword. */
		static StringPtr INCH_STR;
		/** The parser spelling for the "[yd]" keyword. */
		static StringPtr YARD_STR;
		/** The parser spelling for the "[ft]" keyword. */
		static StringPtr FEET_STR;
		/** The parser spelling for the "[mile]" keyword. */
		static StringPtr MILE_STR;
		/** The parser spelling for the "[nmi]" keyword. */
		static StringPtr NAUTICAL_MILE_STR;
		/* Units of area */
		/** The parser spelling for the "[m2]" keyword. */
		static StringPtr METRE2_STR;
		/** The parser spelling for the "[cm2]" keyword. */
		static StringPtr CENTIMETRE2_STR;
		/** The parser spelling for the "[mm2]" keyword. */
		static StringPtr MILLIMETRE2_STR;
		/** The parser spelling for the "[are]" keyword. */
		static StringPtr ARE_STR;
		/** The parser spelling for the "[ha]" keyword. */
		static StringPtr HECTARE_STR;
		/** The parser spelling for the "[acre]" keyword. */
		static StringPtr ACRE_STR;
		/** The parser spelling for the "[km2]" keyword. */
		static StringPtr KILOMETRE2_STR;
		/* Units of volume */
		/** The parser spelling for the "[mm3]" keyword. */
		static StringPtr MILLIMETRE3_STR;
		/** The parser spelling for the "[cm3]" keyword. */
		static StringPtr CENTIMETRE3_STR;
		/** The parser spelling for the "[m3]" keyword. */
		static StringPtr METRE3_STR;
		/** The parser spelling for the "[km3]" keyword. */
		static StringPtr KILOMETRE3_STR;
		/** The parser spelling for the "[ml]" keyword. */
		static StringPtr MILLILITRE_STR;
		/** The parser spelling for the "[l]" keyword. */
		static StringPtr LITRE_STR;
		/** The parser spelling for the "[gall]" keyword. */
		static StringPtr GALLON_STR;
		/** The parser spelling for the "[pint]" keyword. */
		static StringPtr PINT_STR;
		/* Units of time */
		/** The parser spelling for the "[s]" keyword. */
		static StringPtr SECOND_STR;
		/** The parser spelling for the "[ms]" keyword. */
		static StringPtr MILLISECOND_STR;
		/** The parser spelling for the "[min]" keyword. */
		static StringPtr MINUTE_STR;
		/** The parser spelling for the "[h]" keyword. */
		static StringPtr HOUR_STR;
		/** The parser spelling for the "[day]" keyword. */
		static StringPtr DAY_STR;
		/** The parser spelling for the "[week]" keyword. */
		static StringPtr WEEK_STR;
		/** The parser spelling for the "[yearj]" keyword. */
		static StringPtr JULIAN_YEAR_STR;
		/* Units of mass */
		/** The parser spelling for the "[kg]" keyword. */
		static StringPtr KILOGRAM_STR;
		/** The parser spelling for the "[gr]" keyword. */
		static StringPtr GRAM_STR;
		/** The parser spelling for the "[mg]" keyword. */
		static StringPtr MILLIGRAM_STR;
		/** The parser spelling for the "[dag]" keyword. */
		static StringPtr DECAGRAM_STR;
		/** The parser spelling for the "[t]" keyword. */
		static StringPtr TONNE_STR;
		/** The parser spelling for the "[oz]" keyword. */
		static StringPtr OUNCE_STR;
		/** The parser spelling for the "[lb]" keyword. */
		static StringPtr POUND_STR;
		/* Units of information */
		/** The parser spelling for the "[b]" keyword. */
		static StringPtr BIT_STR;
		/** The parser spelling for the "[kb]" keyword. */
		static StringPtr KILOBIT_STR;
		/** The parser spelling for the "[Mb]" keyword. */
		static StringPtr MEGABIT_STR;
		/** The parser spelling for the "[Gb]" keyword. */
		static StringPtr GIGABIT_STR;
		/** The parser spelling for the "[Tb]" keyword. */
		static StringPtr TERABIT_STR;
		/** The parser spelling for the "[Pb]" keyword. */
		static StringPtr PETABIT_STR;
		/** The parser spelling for the "[Eb]" keyword. */
		static StringPtr EXABIT_STR;
		/** The parser spelling for the "[Zb]" keyword. */
		static StringPtr ZETTABIT_STR;
		/** The parser spelling for the "[Yb]" keyword. */
		static StringPtr YOTTABIT_STR;
		/** The parser spelling for the "[B]" keyword. */
		static StringPtr BYTE_STR;
		/** The parser spelling for the "[kB]" keyword. */
		static StringPtr KILOBYTE_STR;
		/** The parser spelling for the "[MB]" keyword. */
		static StringPtr MEGABYTE_STR;
		/** The parser spelling for the "[GB]" keyword. */
		static StringPtr GIGABYTE_STR;
		/** The parser spelling for the "[TB]" keyword. */
		static StringPtr TERABYTE_STR;
		/** The parser spelling for the "[PB]" keyword. */
		static StringPtr PETABYTE_STR;
		/** The parser spelling for the "[EB]" keyword. */
		static StringPtr EXABYTE_STR;
		/** The parser spelling for the "[ZB]" keyword. */
		static StringPtr ZETTABYTE_STR;
		/** The parser spelling for the "[YB]" keyword. */
		static StringPtr YOTTABYTE_STR;
		/* Units of energy */
		/** The parser spelling for the "[J]" keyword. */
		static StringPtr JOULE_STR;
		/** The parser spelling for the "[eV]" keyword. */
		static StringPtr ELECTRONO_VOLT_STR;
		/** The parser spelling for the "[keV]" keyword. */
		static StringPtr KILO_ELECTRONO_VOLT_STR;
		/** The parser spelling for the "[MeV]" keyword. */
		static StringPtr MEGA_ELECTRONO_VOLT_STR;
		/** The parser spelling for the "[GeV]" keyword. */
		static StringPtr GIGA_ELECTRONO_VOLT_STR;
		/** The parser spelling for the "[TeV]" keyword. */
		static StringPtr TERA_ELECTRONO_VOLT_STR;
		/* Units of speed */
		/** The parser spelling for the "[m/s]" keyword. */
		static StringPtr METRE_PER_SECOND_STR;
		/** The parser spelling for the "[km/h]" keyword. */
		static StringPtr KILOMETRE_PER_HOUR_STR;
		/** The parser spelling for the "[mi/h]" keyword. */
		static StringPtr MILE_PER_HOUR_STR;
		/** The parser spelling for the "[knot]" keyword. */
		static StringPtr KNOT_STR;
		/* Units of acceleration */
		/** The parser spelling for the "[m/s2]" keyword. */
		static StringPtr METRE_PER_SECOND2_STR;
		/** The parser spelling for the "[km/h2]" keyword. */
		static StringPtr KILOMETRE_PER_HOUR2_STR;
		/** The parser spelling for the "[mi/h2]" keyword. */
		static StringPtr MILE_PER_HOUR2_STR;
		/* Units of angle */
		/** The parser spelling for the "[rad]" keyword. */
		static StringPtr RADIAN_ARC_STR;
		/** The parser spelling for the "[deg]" keyword. */
		static StringPtr DEGREE_ARC_STR;
		/** The parser spelling for the "[']" keyword. */
		static StringPtr MINUTE_ARC_STR;
		/** The parser spelling for the "['']" keyword. */
		static StringPtr SECOND_ARC_STR;
		/*
		 * Unit - syntax.
		 */
		/* Ratio, Fraction */
		/** The usage syntax displayed in help for the "[%]" keyword. */
		static StringPtr PERC_SYN;
		/** The usage syntax displayed in help for the "[%%]" keyword. */
		static StringPtr PERM_SYN;
		/* Metric prefixes */
		/** The usage syntax displayed in help for the "[Y]" keyword. */
		static StringPtr YOTTA_SYN;
		/** The usage syntax displayed in help for the "[sept]" keyword. */
		static StringPtr YOTTA_SEPT_SYN;
		/** The usage syntax displayed in help for the "[Z]" keyword. */
		static StringPtr ZETTA_SYN;
		/** The usage syntax displayed in help for the "[sext]" keyword. */
		static StringPtr ZETTA_SEXT_SYN;
		/** The usage syntax displayed in help for the "[E]" keyword. */
		static StringPtr EXA_SYN;
		/** The usage syntax displayed in help for the "[quint]" keyword. */
		static StringPtr EXA_QUINT_SYN;
		/** The usage syntax displayed in help for the "[P]" keyword. */
		static StringPtr PETA_SYN;
		/** The usage syntax displayed in help for the "[quad]" keyword. */
		static StringPtr PETA_QUAD_SYN;
		/** The usage syntax displayed in help for the "[T]" keyword. */
		static StringPtr TERA_SYN;
		/** The usage syntax displayed in help for the "[tril]" keyword. */
		static StringPtr TERA_TRIL_SYN;
		/** The usage syntax displayed in help for the "[G]" keyword. */
		static StringPtr GIGA_SYN;
		/** The usage syntax displayed in help for the "[bil]" keyword. */
		static StringPtr GIGA_BIL_SYN;
		/** The usage syntax displayed in help for the "[M]" keyword. */
		static StringPtr MEGA_SYN;
		/** The usage syntax displayed in help for the "[mil]" keyword. */
		static StringPtr MEGA_MIL_SYN;
		/** The usage syntax displayed in help for the "[k]" keyword. */
		static StringPtr KILO_SYN;
		/** The usage syntax displayed in help for the "[th]" keyword. */
		static StringPtr KILO_TH_SYN;
		/** The usage syntax displayed in help for the "[hecto]" keyword. */
		static StringPtr HECTO_SYN;
		/** The usage syntax displayed in help for the "[hund]" keyword. */
		static StringPtr HECTO_HUND_SYN;
		/** The usage syntax displayed in help for the "[deca]" keyword. */
		static StringPtr DECA_SYN;
		/** The usage syntax displayed in help for the "[ten]" keyword. */
		static StringPtr DECA_TEN_SYN;
		/** The usage syntax displayed in help for the "[deci]" keyword. */
		static StringPtr DECI_SYN;
		/** The usage syntax displayed in help for the "[centi]" keyword. */
		static StringPtr CENTI_SYN;
		/** The usage syntax displayed in help for the "[milli]" keyword. */
		static StringPtr MILLI_SYN;
		/** The usage syntax displayed in help for the "[mic]" keyword. */
		static StringPtr MICRO_SYN;
		/** The usage syntax displayed in help for the "[n]" keyword. */
		static StringPtr NANO_SYN;
		/** The usage syntax displayed in help for the "[p]" keyword. */
		static StringPtr PICO_SYN;
		/** The usage syntax displayed in help for the "[f]" keyword. */
		static StringPtr FEMTO_SYN;
		/** The usage syntax displayed in help for the "[a]" keyword. */
		static StringPtr ATTO_SYN;
		/** The usage syntax displayed in help for the "[z]" keyword. */
		static StringPtr ZEPTO_SYN;
		/** The usage syntax displayed in help for the "[y]" keyword. */
		static StringPtr YOCTO_SYN;
		/* Units of length / distance */
		/** The usage syntax displayed in help for the "[m]" keyword. */
		static StringPtr METRE_SYN;
		/** The usage syntax displayed in help for the "[km]" keyword. */
		static StringPtr KILOMETRE_SYN;
		/** The usage syntax displayed in help for the "[cm]" keyword. */
		static StringPtr CENTIMETRE_SYN;
		/** The usage syntax displayed in help for the "[mm]" keyword. */
		static StringPtr MILLIMETRE_SYN;
		/** The usage syntax displayed in help for the "[inch]" keyword. */
		static StringPtr INCH_SYN;
		/** The usage syntax displayed in help for the "[yd]" keyword. */
		static StringPtr YARD_SYN;
		/** The usage syntax displayed in help for the "[ft]" keyword. */
		static StringPtr FEET_SYN;
		/** The usage syntax displayed in help for the "[mile]" keyword. */
		static StringPtr MILE_SYN;
		/** The usage syntax displayed in help for the "[nmi]" keyword. */
		static StringPtr NAUTICAL_MILE_SYN;
		/* Units of area */
		/** The usage syntax displayed in help for the "[m2]" keyword. */
		static StringPtr METRE2_SYN;
		/** The usage syntax displayed in help for the "[cm2]" keyword. */
		static StringPtr CENTIMETRE2_SYN;
		/** The usage syntax displayed in help for the "[mm2]" keyword. */
		static StringPtr MILLIMETRE2_SYN;
		/** The usage syntax displayed in help for the "[are]" keyword. */
		static StringPtr ARE_SYN;
		/** The usage syntax displayed in help for the "[ha]" keyword. */
		static StringPtr HECTARE_SYN;
		/** The usage syntax displayed in help for the "[acre]" keyword. */
		static StringPtr ACRE_SYN;
		/** The usage syntax displayed in help for the "[km2]" keyword. */
		static StringPtr KILOMETRE2_SYN;
		/* Units of volume */
		/** The usage syntax displayed in help for the "[mm3]" keyword. */
		static StringPtr MILLIMETRE3_SYN;
		/** The usage syntax displayed in help for the "[cm3]" keyword. */
		static StringPtr CENTIMETRE3_SYN;
		/** The usage syntax displayed in help for the "[m3]" keyword. */
		static StringPtr METRE3_SYN;
		/** The usage syntax displayed in help for the "[km3]" keyword. */
		static StringPtr KILOMETRE3_SYN;
		/** The usage syntax displayed in help for the "[ml]" keyword. */
		static StringPtr MILLILITRE_SYN;
		/** The usage syntax displayed in help for the "[l]" keyword. */
		static StringPtr LITRE_SYN;
		/** The usage syntax displayed in help for the "[gall]" keyword. */
		static StringPtr GALLON_SYN;
		/** The usage syntax displayed in help for the "[pint]" keyword. */
		static StringPtr PINT_SYN;
		/* Units of time */
		/** The usage syntax displayed in help for the "[s]" keyword. */
		static StringPtr SECOND_SYN;
		/** The usage syntax displayed in help for the "[ms]" keyword. */
		static StringPtr MILLISECOND_SYN;
		/** The usage syntax displayed in help for the "[min]" keyword. */
		static StringPtr MINUTE_SYN;
		/** The usage syntax displayed in help for the "[h]" keyword. */
		static StringPtr HOUR_SYN;
		/** The usage syntax displayed in help for the "[day]" keyword. */
		static StringPtr DAY_SYN;
		/** The usage syntax displayed in help for the "[week]" keyword. */
		static StringPtr WEEK_SYN;
		/** The usage syntax displayed in help for the "[yearj]" keyword. */
		static StringPtr JULIAN_YEAR_SYN;
		/* Units of mass */
		/** The usage syntax displayed in help for the "[kg]" keyword. */
		static StringPtr KILOGRAM_SYN;
		/** The usage syntax displayed in help for the "[gr]" keyword. */
		static StringPtr GRAM_SYN;
		/** The usage syntax displayed in help for the "[mg]" keyword. */
		static StringPtr MILLIGRAM_SYN;
		/** The usage syntax displayed in help for the "[dag]" keyword. */
		static StringPtr DECAGRAM_SYN;
		/** The usage syntax displayed in help for the "[t]" keyword. */
		static StringPtr TONNE_SYN;
		/** The usage syntax displayed in help for the "[oz]" keyword. */
		static StringPtr OUNCE_SYN;
		/** The usage syntax displayed in help for the "[lb]" keyword. */
		static StringPtr POUND_SYN;
		/* Units of information */
		/** The usage syntax displayed in help for the "[b]" keyword. */
		static StringPtr BIT_SYN;
		/** The usage syntax displayed in help for the "[kb]" keyword. */
		static StringPtr KILOBIT_SYN;
		/** The usage syntax displayed in help for the "[Mb]" keyword. */
		static StringPtr MEGABIT_SYN;
		/** The usage syntax displayed in help for the "[Gb]" keyword. */
		static StringPtr GIGABIT_SYN;
		/** The usage syntax displayed in help for the "[Tb]" keyword. */
		static StringPtr TERABIT_SYN;
		/** The usage syntax displayed in help for the "[Pb]" keyword. */
		static StringPtr PETABIT_SYN;
		/** The usage syntax displayed in help for the "[Eb]" keyword. */
		static StringPtr EXABIT_SYN;
		/** The usage syntax displayed in help for the "[Zb]" keyword. */
		static StringPtr ZETTABIT_SYN;
		/** The usage syntax displayed in help for the "[Yb]" keyword. */
		static StringPtr YOTTABIT_SYN;
		/** The usage syntax displayed in help for the "[B]" keyword. */
		static StringPtr BYTE_SYN;
		/** The usage syntax displayed in help for the "[kB]" keyword. */
		static StringPtr KILOBYTE_SYN;
		/** The usage syntax displayed in help for the "[MB]" keyword. */
		static StringPtr MEGABYTE_SYN;
		/** The usage syntax displayed in help for the "[GB]" keyword. */
		static StringPtr GIGABYTE_SYN;
		/** The usage syntax displayed in help for the "[TB]" keyword. */
		static StringPtr TERABYTE_SYN;
		/** The usage syntax displayed in help for the "[PB]" keyword. */
		static StringPtr PETABYTE_SYN;
		/** The usage syntax displayed in help for the "[EB]" keyword. */
		static StringPtr EXABYTE_SYN;
		/** The usage syntax displayed in help for the "[ZB]" keyword. */
		static StringPtr ZETTABYTE_SYN;
		/** The usage syntax displayed in help for the "[YB]" keyword. */
		static StringPtr YOTTABYTE_SYN;
		/* Units of energy */
		/** The usage syntax displayed in help for the "[J]" keyword. */
		static StringPtr JOULE_SYN;
		/** The usage syntax displayed in help for the "[eV]" keyword. */
		static StringPtr ELECTRONO_VOLT_SYN;
		/** The usage syntax displayed in help for the "[keV]" keyword. */
		static StringPtr KILO_ELECTRONO_VOLT_SYN;
		/** The usage syntax displayed in help for the "[MeV]" keyword. */
		static StringPtr MEGA_ELECTRONO_VOLT_SYN;
		/** The usage syntax displayed in help for the "[GeV]" keyword. */
		static StringPtr GIGA_ELECTRONO_VOLT_SYN;
		/** The usage syntax displayed in help for the "[TeV]" keyword. */
		static StringPtr TERA_ELECTRONO_VOLT_SYN;
		/* Units of speed */
		/** The usage syntax displayed in help for the "[m/s]" keyword. */
		static StringPtr METRE_PER_SECOND_SYN;
		/** The usage syntax displayed in help for the "[km/h]" keyword. */
		static StringPtr KILOMETRE_PER_HOUR_SYN;
		/** The usage syntax displayed in help for the "[mi/h]" keyword. */
		static StringPtr MILE_PER_HOUR_SYN;
		/** The usage syntax displayed in help for the "[knot]" keyword. */
		static StringPtr KNOT_SYN;
		/* Units of acceleration */
		/** The usage syntax displayed in help for the "[m/s2]" keyword. */
		static StringPtr METRE_PER_SECOND2_SYN;
		/** The usage syntax displayed in help for the "[km/h2]" keyword. */
		static StringPtr KILOMETRE_PER_HOUR2_SYN;
		/** The usage syntax displayed in help for the "[mi/h2]" keyword. */
		static StringPtr MILE_PER_HOUR2_SYN;
		/* Units of angle */
		/** The usage syntax displayed in help for the "[rad]" keyword. */
		static StringPtr RADIAN_ARC_SYN;
		/** The usage syntax displayed in help for the "[deg]" keyword. */
		static StringPtr DEGREE_ARC_SYN;
		/** The usage syntax displayed in help for the "[']" keyword. */
		static StringPtr MINUTE_ARC_SYN;
		/** The usage syntax displayed in help for the "['']" keyword. */
		static StringPtr SECOND_ARC_SYN;

		/*
		 * Unit - tokens description.
		 */
		/** The localized description displayed in help for the "[%]" keyword. */
		static StringPtr PERC_DESC;
		/** The localized description displayed in help for the "[%%]" keyword. */
		static StringPtr PERM_DESC;
		/** The localized description displayed in help for the "[Y]" keyword. */
		static StringPtr YOTTA_DESC;
		/** The localized description displayed in help for the "[Z]" keyword. */
		static StringPtr ZETTA_DESC;
		/** The localized description displayed in help for the "[E]" keyword. */
		static StringPtr EXA_DESC;
		/** The localized description displayed in help for the "[P]" keyword. */
		static StringPtr PETA_DESC;
		/** The localized description displayed in help for the "[T]" keyword. */
		static StringPtr TERA_DESC;
		/** The localized description displayed in help for the "[G]" keyword. */
		static StringPtr GIGA_DESC;
		/** The localized description displayed in help for the "[M]" keyword. */
		static StringPtr MEGA_DESC;
		/** The localized description displayed in help for the "[k]" keyword. */
		static StringPtr KILO_DESC;
		/** The localized description displayed in help for the "[hecto]" keyword. */
		static StringPtr HECTO_DESC;
		/** The localized description displayed in help for the "[deca]" keyword. */
		static StringPtr DECA_DESC;
		/** The localized description displayed in help for the "[deci]" keyword. */
		static StringPtr DECI_DESC;
		/** The localized description displayed in help for the "[centi]" keyword. */
		static StringPtr CENTI_DESC;
		/** The localized description displayed in help for the "[milli]" keyword. */
		static StringPtr MILLI_DESC;
		/** The localized description displayed in help for the "[mic]" keyword. */
		static StringPtr MICRO_DESC;
		/** The localized description displayed in help for the "[n]" keyword. */
		static StringPtr NANO_DESC;
		/** The localized description displayed in help for the "[p]" keyword. */
		static StringPtr PICO_DESC;
		/** The localized description displayed in help for the "[f]" keyword. */
		static StringPtr FEMTO_DESC;
		/** The localized description displayed in help for the "[a]" keyword. */
		static StringPtr ATTO_DESC;
		/** The localized description displayed in help for the "[z]" keyword. */
		static StringPtr ZEPTO_DESC;
		/** The localized description displayed in help for the "[y]" keyword. */
		static StringPtr YOCTO_DESC;
		/** The localized description displayed in help for the "[m]" keyword. */
		static StringPtr METRE_DESC;
		/** The localized description displayed in help for the "[km]" keyword. */
		static StringPtr KILOMETRE_DESC;
		/** The localized description displayed in help for the "[cm]" keyword. */
		static StringPtr CENTIMETRE_DESC;
		/** The localized description displayed in help for the "[mm]" keyword. */
		static StringPtr MILLIMETRE_DESC;
		/** The localized description displayed in help for the "[inch]" keyword. */
		static StringPtr INCH_DESC;
		/** The localized description displayed in help for the "[yd]" keyword. */
		static StringPtr YARD_DESC;
		/** The localized description displayed in help for the "[ft]" keyword. */
		static StringPtr FEET_DESC;
		/** The localized description displayed in help for the "[mile]" keyword. */
		static StringPtr MILE_DESC;
		/** The localized description displayed in help for the "[nmi]" keyword. */
		static StringPtr NAUTICAL_MILE_DESC;
		/** The localized description displayed in help for the "[m2]" keyword. */
		static StringPtr METRE2_DESC;
		/** The localized description displayed in help for the "[cm2]" keyword. */
		static StringPtr CENTIMETRE2_DESC;
		/** The localized description displayed in help for the "[mm2]" keyword. */
		static StringPtr MILLIMETRE2_DESC;
		/** The localized description displayed in help for the "[are]" keyword. */
		static StringPtr ARE_DESC;
		/** The localized description displayed in help for the "[ha]" keyword. */
		static StringPtr HECTARE_DESC;
		/** The localized description displayed in help for the "[acre]" keyword. */
		static StringPtr ACRE_DESC;
		/** The localized description displayed in help for the "[km2]" keyword. */
		static StringPtr KILOMETRE2_DESC;
		/** The localized description displayed in help for the "[mm3]" keyword. */
		static StringPtr MILLIMETRE3_DESC;
		/** The localized description displayed in help for the "[cm3]" keyword. */
		static StringPtr CENTIMETRE3_DESC;
		/** The localized description displayed in help for the "[m3]" keyword. */
		static StringPtr METRE3_DESC;
		/** The localized description displayed in help for the "[km3]" keyword. */
		static StringPtr KILOMETRE3_DESC;
		/** The localized description displayed in help for the "[ml]" keyword. */
		static StringPtr MILLILITRE_DESC;
		/** The localized description displayed in help for the "[l]" keyword. */
		static StringPtr LITRE_DESC;
		/** The localized description displayed in help for the "[gall]" keyword. */
		static StringPtr GALLON_DESC;
		/** The localized description displayed in help for the "[pint]" keyword. */
		static StringPtr PINT_DESC;
		/** The localized description displayed in help for the "[s]" keyword. */
		static StringPtr SECOND_DESC;
		/** The localized description displayed in help for the "[ms]" keyword. */
		static StringPtr MILLISECOND_DESC;
		/** The localized description displayed in help for the "[min]" keyword. */
		static StringPtr MINUTE_DESC;
		/** The localized description displayed in help for the "[h]" keyword. */
		static StringPtr HOUR_DESC;
		/** The localized description displayed in help for the "[day]" keyword. */
		static StringPtr DAY_DESC;
		/** The localized description displayed in help for the "[week]" keyword. */
		static StringPtr WEEK_DESC;
		/** The localized description displayed in help for the "[yearj]" keyword. */
		static StringPtr JULIAN_YEAR_DESC;
		/** The localized description displayed in help for the "[kg]" keyword. */
		static StringPtr KILOGRAM_DESC;
		/** The localized description displayed in help for the "[gr]" keyword. */
		static StringPtr GRAM_DESC;
		/** The localized description displayed in help for the "[mg]" keyword. */
		static StringPtr MILLIGRAM_DESC;
		/** The localized description displayed in help for the "[dag]" keyword. */
		static StringPtr DECAGRAM_DESC;
		/** The localized description displayed in help for the "[t]" keyword. */
		static StringPtr TONNE_DESC;
		/** The localized description displayed in help for the "[oz]" keyword. */
		static StringPtr OUNCE_DESC;
		/** The localized description displayed in help for the "[lb]" keyword. */
		static StringPtr POUND_DESC;
		/** The localized description displayed in help for the "[b]" keyword. */
		static StringPtr BIT_DESC;
		/** The localized description displayed in help for the "[kb]" keyword. */
		static StringPtr KILOBIT_DESC;
		/** The localized description displayed in help for the "[Mb]" keyword. */
		static StringPtr MEGABIT_DESC;
		/** The localized description displayed in help for the "[Gb]" keyword. */
		static StringPtr GIGABIT_DESC;
		/** The localized description displayed in help for the "[Tb]" keyword. */
		static StringPtr TERABIT_DESC;
		/** The localized description displayed in help for the "[Pb]" keyword. */
		static StringPtr PETABIT_DESC;
		/** The localized description displayed in help for the "[Eb]" keyword. */
		static StringPtr EXABIT_DESC;
		/** The localized description displayed in help for the "[Zb]" keyword. */
		static StringPtr ZETTABIT_DESC;
		/** The localized description displayed in help for the "[Yb]" keyword. */
		static StringPtr YOTTABIT_DESC;
		/** The localized description displayed in help for the "[B]" keyword. */
		static StringPtr BYTE_DESC;
		/** The localized description displayed in help for the "[kB]" keyword. */
		static StringPtr KILOBYTE_DESC;
		/** The localized description displayed in help for the "[MB]" keyword. */
		static StringPtr MEGABYTE_DESC;
		/** The localized description displayed in help for the "[GB]" keyword. */
		static StringPtr GIGABYTE_DESC;
		/** The localized description displayed in help for the "[TB]" keyword. */
		static StringPtr TERABYTE_DESC;
		/** The localized description displayed in help for the "[PB]" keyword. */
		static StringPtr PETABYTE_DESC;
		/** The localized description displayed in help for the "[EB]" keyword. */
		static StringPtr EXABYTE_DESC;
		/** The localized description displayed in help for the "[ZB]" keyword. */
		static StringPtr ZETTABYTE_DESC;
		/** The localized description displayed in help for the "[YB]" keyword. */
		static StringPtr YOTTABYTE_DESC;
		/** The localized description displayed in help for the "[J]" keyword. */
		static StringPtr JOULE_DESC;
		/** The localized description displayed in help for the "[eV]" keyword. */
		static StringPtr ELECTRONO_VOLT_DESC;
		/** The localized description displayed in help for the "[keV]" keyword. */
		static StringPtr KILO_ELECTRONO_VOLT_DESC;
		/** The localized description displayed in help for the "[MeV]" keyword. */
		static StringPtr MEGA_ELECTRONO_VOLT_DESC;
		/** The localized description displayed in help for the "[GeV]" keyword. */
		static StringPtr GIGA_ELECTRONO_VOLT_DESC;
		/** The localized description displayed in help for the "[TeV]" keyword. */
		static StringPtr TERA_ELECTRONO_VOLT_DESC;
		/** The localized description displayed in help for the "[m/s]" keyword. */
		static StringPtr METRE_PER_SECOND_DESC;
		/** The localized description displayed in help for the "[km/h]" keyword. */
		static StringPtr KILOMETRE_PER_HOUR_DESC;
		/** The localized description displayed in help for the "[mi/h]" keyword. */
		static StringPtr MILE_PER_HOUR_DESC;
		/** The localized description displayed in help for the "[knot]" keyword. */
		static StringPtr KNOT_DESC;
		/** The localized description displayed in help for the "[m/s2]" keyword. */
		static StringPtr METRE_PER_SECOND2_DESC;
		/** The localized description displayed in help for the "[km/h2]" keyword. */
		static StringPtr KILOMETRE_PER_HOUR2_DESC;
		/** The localized description displayed in help for the "[mi/h2]" keyword. */
		static StringPtr MILE_PER_HOUR2_DESC;
		/** The localized description displayed in help for the "[rad]" keyword. */
		static StringPtr RADIAN_ARC_DESC;
		/** The localized description displayed in help for the "[deg]" keyword. */
		static StringPtr DEGREE_ARC_DESC;
		/** The localized description displayed in help for the "[']" keyword. */
		static StringPtr MINUTE_ARC_DESC;
		/** The localized description displayed in help for the "['']" keyword. */
		static StringPtr SECOND_ARC_DESC;
		/*
		 * Unit - since.
		 */
		/* Ratio, Fraction */
		/** The version in which the "[%]" keyword was introduced. */
		static StringPtr PERC_SINCE;
		/** The version in which the "[%%]" keyword was introduced. */
		static StringPtr PERM_SINCE;
		/* Metric prefixes */
		/** The version in which the "[Y]" keyword was introduced. */
		static StringPtr YOTTA_SINCE;
		/** The version in which the "[Z]" keyword was introduced. */
		static StringPtr ZETTA_SINCE;
		/** The version in which the "[E]" keyword was introduced. */
		static StringPtr EXA_SINCE;
		/** The version in which the "[P]" keyword was introduced. */
		static StringPtr PETA_SINCE;
		/** The version in which the "[T]" keyword was introduced. */
		static StringPtr TERA_SINCE;
		/** The version in which the "[G]" keyword was introduced. */
		static StringPtr GIGA_SINCE;
		/** The version in which the "[M]" keyword was introduced. */
		static StringPtr MEGA_SINCE;
		/** The version in which the "[k]" keyword was introduced. */
		static StringPtr KILO_SINCE;
		/** The version in which the "[hecto]" keyword was introduced. */
		static StringPtr HECTO_SINCE;
		/** The version in which the "[deca]" keyword was introduced. */
		static StringPtr DECA_SINCE;
		/** The version in which the "[deci]" keyword was introduced. */
		static StringPtr DECI_SINCE;
		/** The version in which the "[centi]" keyword was introduced. */
		static StringPtr CENTI_SINCE;
		/** The version in which the "[milli]" keyword was introduced. */
		static StringPtr MILLI_SINCE;
		/** The version in which the "[mic]" keyword was introduced. */
		static StringPtr MICRO_SINCE;
		/** The version in which the "[n]" keyword was introduced. */
		static StringPtr NANO_SINCE;
		/** The version in which the "[p]" keyword was introduced. */
		static StringPtr PICO_SINCE;
		/** The version in which the "[f]" keyword was introduced. */
		static StringPtr FEMTO_SINCE;
		/** The version in which the "[a]" keyword was introduced. */
		static StringPtr ATTO_SINCE;
		/** The version in which the "[z]" keyword was introduced. */
		static StringPtr ZEPTO_SINCE;
		/** The version in which the "[y]" keyword was introduced. */
		static StringPtr YOCTO_SINCE;
		/* Units of length / distance */
		/** The version in which the "[m]" keyword was introduced. */
		static StringPtr METRE_SINCE;
		/** The version in which the "[km]" keyword was introduced. */
		static StringPtr KILOMETRE_SINCE;
		/** The version in which the "[cm]" keyword was introduced. */
		static StringPtr CENTIMETRE_SINCE;
		/** The version in which the "[mm]" keyword was introduced. */
		static StringPtr MILLIMETRE_SINCE;
		/** The version in which the "[inch]" keyword was introduced. */
		static StringPtr INCH_SINCE;
		/** The version in which the "[yd]" keyword was introduced. */
		static StringPtr YARD_SINCE;
		/** The version in which the "[ft]" keyword was introduced. */
		static StringPtr FEET_SINCE;
		/** The version in which the "[mile]" keyword was introduced. */
		static StringPtr MILE_SINCE;
		/** The version in which the "[nmi]" keyword was introduced. */
		static StringPtr NAUTICAL_MILE_SINCE;
		/* Units of area */
		/** The version in which the "[m2]" keyword was introduced. */
		static StringPtr METRE2_SINCE;
		/** The version in which the "[cm2]" keyword was introduced. */
		static StringPtr CENTIMETRE2_SINCE;
		/** The version in which the "[mm2]" keyword was introduced. */
		static StringPtr MILLIMETRE2_SINCE;
		/** The version in which the "[are]" keyword was introduced. */
		static StringPtr ARE_SINCE;
		/** The version in which the "[ha]" keyword was introduced. */
		static StringPtr HECTARE_SINCE;
		/** The version in which the "[acre]" keyword was introduced. */
		static StringPtr ACRE_SINCE;
		/** The version in which the "[km2]" keyword was introduced. */
		static StringPtr KILOMETRE2_SINCE;
		/* Units of volume */
		/** The version in which the "[mm3]" keyword was introduced. */
		static StringPtr MILLIMETRE3_SINCE;
		/** The version in which the "[cm3]" keyword was introduced. */
		static StringPtr CENTIMETRE3_SINCE;
		/** The version in which the "[m3]" keyword was introduced. */
		static StringPtr METRE3_SINCE;
		/** The version in which the "[km3]" keyword was introduced. */
		static StringPtr KILOMETRE3_SINCE;
		/** The version in which the "[ml]" keyword was introduced. */
		static StringPtr MILLILITRE_SINCE;
		/** The version in which the "[l]" keyword was introduced. */
		static StringPtr LITRE_SINCE;
		/** The version in which the "[gall]" keyword was introduced. */
		static StringPtr GALLON_SINCE;
		/** The version in which the "[pint]" keyword was introduced. */
		static StringPtr PINT_SINCE;
		/* Units of time */
		/** The version in which the "[s]" keyword was introduced. */
		static StringPtr SECOND_SINCE;
		/** The version in which the "[ms]" keyword was introduced. */
		static StringPtr MILLISECOND_SINCE;
		/** The version in which the "[min]" keyword was introduced. */
		static StringPtr MINUTE_SINCE;
		/** The version in which the "[h]" keyword was introduced. */
		static StringPtr HOUR_SINCE;
		/** The version in which the "[day]" keyword was introduced. */
		static StringPtr DAY_SINCE;
		/** The version in which the "[week]" keyword was introduced. */
		static StringPtr WEEK_SINCE;
		/** The version in which the "[yearj]" keyword was introduced. */
		static StringPtr JULIAN_YEAR_SINCE;
		/* Units of mass */
		/** The version in which the "[kg]" keyword was introduced. */
		static StringPtr KILOGRAM_SINCE;
		/** The version in which the "[gr]" keyword was introduced. */
		static StringPtr GRAM_SINCE;
		/** The version in which the "[mg]" keyword was introduced. */
		static StringPtr MILLIGRAM_SINCE;
		/** The version in which the "[dag]" keyword was introduced. */
		static StringPtr DECAGRAM_SINCE;
		/** The version in which the "[t]" keyword was introduced. */
		static StringPtr TONNE_SINCE;
		/** The version in which the "[oz]" keyword was introduced. */
		static StringPtr OUNCE_SINCE;
		/** The version in which the "[lb]" keyword was introduced. */
		static StringPtr POUND_SINCE;
		/* Units of information */
		/** The version in which the "[b]" keyword was introduced. */
		static StringPtr BIT_SINCE;
		/** The version in which the "[kb]" keyword was introduced. */
		static StringPtr KILOBIT_SINCE;
		/** The version in which the "[Mb]" keyword was introduced. */
		static StringPtr MEGABIT_SINCE;
		/** The version in which the "[Gb]" keyword was introduced. */
		static StringPtr GIGABIT_SINCE;
		/** The version in which the "[Tb]" keyword was introduced. */
		static StringPtr TERABIT_SINCE;
		/** The version in which the "[Pb]" keyword was introduced. */
		static StringPtr PETABIT_SINCE;
		/** The version in which the "[Eb]" keyword was introduced. */
		static StringPtr EXABIT_SINCE;
		/** The version in which the "[Zb]" keyword was introduced. */
		static StringPtr ZETTABIT_SINCE;
		/** The version in which the "[Yb]" keyword was introduced. */
		static StringPtr YOTTABIT_SINCE;
		/** The version in which the "[B]" keyword was introduced. */
		static StringPtr BYTE_SINCE;
		/** The version in which the "[kB]" keyword was introduced. */
		static StringPtr KILOBYTE_SINCE;
		/** The version in which the "[MB]" keyword was introduced. */
		static StringPtr MEGABYTE_SINCE;
		/** The version in which the "[GB]" keyword was introduced. */
		static StringPtr GIGABYTE_SINCE;
		/** The version in which the "[TB]" keyword was introduced. */
		static StringPtr TERABYTE_SINCE;
		/** The version in which the "[PB]" keyword was introduced. */
		static StringPtr PETABYTE_SINCE;
		/** The version in which the "[EB]" keyword was introduced. */
		static StringPtr EXABYTE_SINCE;
		/** The version in which the "[ZB]" keyword was introduced. */
		static StringPtr ZETTABYTE_SINCE;
		/** The version in which the "[YB]" keyword was introduced. */
		static StringPtr YOTTABYTE_SINCE;
		/* Units of energy */
		/** The version in which the "[J]" keyword was introduced. */
		static StringPtr JOULE_SINCE;
		/** The version in which the "[eV]" keyword was introduced. */
		static StringPtr ELECTRONO_VOLT_SINCE;
		/** The version in which the "[keV]" keyword was introduced. */
		static StringPtr KILO_ELECTRONO_VOLT_SINCE;
		/** The version in which the "[MeV]" keyword was introduced. */
		static StringPtr MEGA_ELECTRONO_VOLT_SINCE;
		/** The version in which the "[GeV]" keyword was introduced. */
		static StringPtr GIGA_ELECTRONO_VOLT_SINCE;
		/** The version in which the "[TeV]" keyword was introduced. */
		static StringPtr TERA_ELECTRONO_VOLT_SINCE;
		/* Units of speed */
		/** The version in which the "[m/s]" keyword was introduced. */
		static StringPtr METRE_PER_SECOND_SINCE;
		/** The version in which the "[km/h]" keyword was introduced. */
		static StringPtr KILOMETRE_PER_HOUR_SINCE;
		/** The version in which the "[mi/h]" keyword was introduced. */
		static StringPtr MILE_PER_HOUR_SINCE;
		/** The version in which the "[knot]" keyword was introduced. */
		static StringPtr KNOT_SINCE;
		/* Units of acceleration */
		/** The version in which the "[m/s2]" keyword was introduced. */
		static StringPtr METRE_PER_SECOND2_SINCE;
		/** The version in which the "[km/h2]" keyword was introduced. */
		static StringPtr KILOMETRE_PER_HOUR2_SINCE;
		/** The version in which the "[mi/h2]" keyword was introduced. */
		static StringPtr MILE_PER_HOUR2_SINCE;
		/* Units of angle */
		/** The version in which the "[rad]" keyword was introduced. */
		static StringPtr RADIAN_ARC_SINCE;
		/** The version in which the "[deg]" keyword was introduced. */
		static StringPtr DEGREE_ARC_SINCE;
		/** The version in which the "[']" keyword was introduced. */
		static StringPtr MINUTE_ARC_SINCE;
		/** The version in which the "['']" keyword was introduced. */
		static StringPtr SECOND_ARC_SINCE;

		STATIC_VARS_INITI_H;
	};
} // namespace org::mariuszgromada::math::mxparser::parsertokens

#endif // ORG_MARIUSZGROMADA_MATH_MXPARSER_PARSERTOKENS_UNIT_H