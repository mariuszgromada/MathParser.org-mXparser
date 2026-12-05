/*
 * @(#)CalculusOperator.cs        6.2.0    2026-11-13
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
	/// <summary>Calculus Operators - mXparser tokens definition.</summary>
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
	public sealed class CalculusOperator {
		/*
		 * CalculusOperator - token type id.
		 */
		/// <summary>The identifier of this token family.</summary>
		public const int TYPE_ID					= 8;
        /// <summary>The localized name of this token family.</summary>
        public static String TYPE_DESC = ParserSymbol.NA;
        /*
		 * CalculusOperator - tokens id.
		 */
        /// <summary>The token identifier for the "sum" keyword.</summary>
        public const int SUM_ID						= 1;
		/// <summary>The token identifier for the "prod" keyword.</summary>
		public const int PROD_ID					= 3;
		/// <summary>The token identifier for the "int" keyword.</summary>
		public const int INT_ID						= 5;
		/// <summary>The token identifier for the "der" keyword.</summary>
		public const int DER_ID						= 6;
		/// <summary>The token identifier for the "der-" keyword.</summary>
		public const int DER_LEFT_ID				= 7;
		/// <summary>The token identifier for the "der+" keyword.</summary>
		public const int DER_RIGHT_ID				= 8;
		/// <summary>The token identifier for the "dern" keyword.</summary>
		public const int DERN_ID					= 9;
		/// <summary>The token identifier for the "diff" keyword.</summary>
		public const int FORW_DIFF_ID				= 10;
		/// <summary>The token identifier for the "difb" keyword.</summary>
		public const int BACKW_DIFF_ID				= 11;
		/// <summary>The token identifier for the "avg" keyword.</summary>
		public const int AVG_ID						= 12;
		/// <summary>The token identifier for the "vari" keyword.</summary>
		public const int VAR_ID						= 13;
		/// <summary>The token identifier for the "stdi" keyword.</summary>
		public const int STD_ID						= 14;
		/// <summary>The token identifier for the "mini" keyword.</summary>
		public const int MIN_ID						= 15;
		/// <summary>The token identifier for the "maxi" keyword.</summary>
		public const int MAX_ID						= 16;
		/// <summary>The token identifier for the "solve" keyword.</summary>
		public const int SOLVE_ID					= 17;
		/*
		 * CalculusOperator - tokens key words.
		 */
		/// <summary>The parser spelling for the "sum" keyword.</summary>
		public const String SUM_STR					= "sum";
		/// <summary>The parser spelling for the "∑" keyword.</summary>
		public const String SUM_STR_UNI_1			= "∑";
		/// <summary>The parser spelling for the "Σ" keyword.</summary>
		public const String SUM_STR_UNI_2			= "Σ";
		/// <summary>The parser spelling for the "prod" keyword.</summary>
		public const String PROD_STR				= "prod";
		/// <summary>The parser spelling for the "∏" keyword.</summary>
		public const String PROD_STR_UNI_1			= "∏";
		/// <summary>The parser spelling for the "ℿ" keyword.</summary>
		public const String PROD_STR_UNI_2			= "ℿ";
		/// <summary>The parser spelling for the "Π" keyword.</summary>
		public const String PROD_STR_UNI_3			= "Π";
		/// <summary>The parser spelling for the "int" keyword.</summary>
		public const String INT_STR					= "int";
		/// <summary>The parser spelling for the "∫" keyword.</summary>
		public const String INT_STR_UNI_1			= "∫";
		/// <summary>The parser spelling for the "der" keyword.</summary>
		public const String DER_STR					= "der";
		/// <summary>The parser spelling for the "∂" keyword.</summary>
		public const String DER_STR_UNI_1			= "∂";
		/// <summary>The parser spelling for the "der-" keyword.</summary>
		public const String DER_LEFT_STR			= "der-";
		/// <summary>The parser spelling for the "∂-" keyword.</summary>
		public const String DER_LEFT_STR_UNI_1		= "∂-";
		/// <summary>The parser spelling for the "der+" keyword.</summary>
		public const String DER_RIGHT_STR			= "der+";
		/// <summary>The parser spelling for the "∂+" keyword.</summary>
		public const String DER_RIGHT_STR_UNI_1		= "∂+";
		/// <summary>The parser spelling for the "dern" keyword.</summary>
		public const String DERN_STR				= "dern";
		/// <summary>The parser spelling for the "diff" keyword.</summary>
		public const String FORW_DIFF_STR			= "diff";
		/// <summary>The parser spelling for the "∆" keyword.</summary>
		public const String FORW_DIFF_STR_UNI_1		= "∆";
		/// <summary>The parser spelling for the "Δ" keyword.</summary>
		public const String FORW_DIFF_STR_UNI_2		= "Δ";
		/// <summary>The parser spelling for the "difb" keyword.</summary>
		public const String BACKW_DIFF_STR			= "difb";
		/// <summary>The parser spelling for the "∇" keyword.</summary>
		public const String BACKW_DIFF_STR_UNI_1	= "∇";
		/// <summary>The parser spelling for the "avg" keyword.</summary>
		public const String AVG_STR					= "avg";
		/// <summary>The parser spelling for the "vari" keyword.</summary>
		public const String VAR_STR					= "vari";
		/// <summary>The parser spelling for the "stdi" keyword.</summary>
		public const String STD_STR					= "stdi";
		/// <summary>The parser spelling for the "mini" keyword.</summary>
		public const String MIN_STR					= "mini";
		/// <summary>The parser spelling for the "maxi" keyword.</summary>
		public const String MAX_STR					= "maxi";
		/// <summary>The parser spelling for the "solve" keyword.</summary>
		public const String SOLVE_STR				= "solve";
		/*
		 * CalculusOperator - syntax.
		 */
		/// <summary>The usage syntax displayed in help for the "sum" keyword.</summary>
		public static readonly String SUM_SYN				= SyntaxStringBuilder.calculusIFromToExprOptBy(SUM_STR);
		/// <summary>The usage syntax displayed in help for the "∑" keyword.</summary>
		public static readonly String SUM_SYN_UNI_1			= SyntaxStringBuilder.calculusIFromToExprOptBy(SUM_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "Σ" keyword.</summary>
		public static readonly String SUM_SYN_UNI_2			= SyntaxStringBuilder.calculusIFromToExprOptBy(SUM_STR_UNI_2);
		/// <summary>The usage syntax displayed in help for the "prod" keyword.</summary>
		public static readonly String PROD_SYN				= SyntaxStringBuilder.calculusIFromToExprOptBy(PROD_STR);
		/// <summary>The usage syntax displayed in help for the "∏" keyword.</summary>
		public static readonly String PROD_SYN_UNI_1		= SyntaxStringBuilder.calculusIFromToExprOptBy(PROD_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "ℿ" keyword.</summary>
		public static readonly String PROD_SYN_UNI_2		= SyntaxStringBuilder.calculusIFromToExprOptBy(PROD_STR_UNI_2);
		/// <summary>The usage syntax displayed in help for the "Π" keyword.</summary>
		public static readonly String PROD_SYN_UNI_3		= SyntaxStringBuilder.calculusIFromToExprOptBy(PROD_STR_UNI_3);
		/// <summary>The usage syntax displayed in help for the "int" keyword.</summary>
		public static readonly String INT_SYN				= SyntaxStringBuilder.calculusExprArgFromTo(INT_STR);
		/// <summary>The usage syntax displayed in help for the "∫" keyword.</summary>
		public static readonly String INT_SYN_UNI_1			= SyntaxStringBuilder.calculusExprArgFromTo(INT_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "der" keyword.</summary>
		public static readonly String DER_SYN				= SyntaxStringBuilder.calculusExprArgOptPoint(DER_STR);
		/// <summary>The usage syntax displayed in help for the "∂" keyword.</summary>
		public static readonly String DER_SYN_UNI_1			= SyntaxStringBuilder.calculusExprArgOptPoint(DER_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "der-" keyword.</summary>
		public static readonly String DER_LEFT_SYN			= SyntaxStringBuilder.calculusExprArgOptPoint(DER_LEFT_STR);
		/// <summary>The usage syntax displayed in help for the "∂-" keyword.</summary>
		public static readonly String DER_LEFT_SYN_UNI_1	= SyntaxStringBuilder.calculusExprArgOptPoint(DER_LEFT_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "der+" keyword.</summary>
		public static readonly String DER_RIGHT_SYN			= SyntaxStringBuilder.calculusExprArgOptPoint(DER_RIGHT_STR);
		/// <summary>The usage syntax displayed in help for the "∂+" keyword.</summary>
		public static readonly String DER_RIGHT_SYN_UNI_1	= SyntaxStringBuilder.calculusExprArgOptPoint(DER_RIGHT_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "dern" keyword.</summary>
		public static readonly String DERN_SYN				= SyntaxStringBuilder.exprNArg(DERN_STR);
		/// <summary>The usage syntax displayed in help for the "diff" keyword.</summary>
		public static readonly String FORW_DIFF_SYN			= SyntaxStringBuilder.calculusExprArgOptDelta(FORW_DIFF_STR);
		/// <summary>The usage syntax displayed in help for the "∆" keyword.</summary>
		public static readonly String FORW_DIFF_SYN_UNI_1	= SyntaxStringBuilder.calculusExprArgOptDelta(FORW_DIFF_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "Δ" keyword.</summary>
		public static readonly String FORW_DIFF_SYN_UNI_2	= SyntaxStringBuilder.calculusExprArgOptDelta(FORW_DIFF_STR_UNI_2);
		/// <summary>The usage syntax displayed in help for the "difb" keyword.</summary>
		public static readonly String BACKW_DIFF_SYN		= SyntaxStringBuilder.calculusExprArgOptDelta(BACKW_DIFF_STR);
		/// <summary>The usage syntax displayed in help for the "∇" keyword.</summary>
		public static readonly String BACKW_DIFF_SYN_UNI_1	= SyntaxStringBuilder.calculusExprArgOptDelta(BACKW_DIFF_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "avg" keyword.</summary>
		public static readonly String AVG_SYN				= SyntaxStringBuilder.calculusIFromToExprOptBy(AVG_STR);
		/// <summary>The usage syntax displayed in help for the "vari" keyword.</summary>
		public static readonly String VAR_SYN				= SyntaxStringBuilder.calculusIFromToExprOptBy(VAR_STR);
		/// <summary>The usage syntax displayed in help for the "stdi" keyword.</summary>
		public static readonly String STD_SYN				= SyntaxStringBuilder.calculusIFromToExprOptBy(STD_STR);
		/// <summary>The usage syntax displayed in help for the "mini" keyword.</summary>
		public static readonly String MIN_SYN				= SyntaxStringBuilder.calculusIFromToExprOptBy(MIN_STR);
		/// <summary>The usage syntax displayed in help for the "maxi" keyword.</summary>
		public static readonly String MAX_SYN				= SyntaxStringBuilder.calculusIFromToExprOptBy(MAX_STR);
		/// <summary>The usage syntax displayed in help for the "solve" keyword.</summary>
		public static readonly String SOLVE_SYN				= SyntaxStringBuilder.calculusExprArgFromTo(SOLVE_STR);
        /*
		 * CalculusOperator - tokens description.
		 */
        /// <summary>The localized description displayed in help for the "sum" keyword.</summary>
        public static String SUM_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "prod" keyword.</summary>
        public static String PROD_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "int" keyword.</summary>
        public static String INT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "der" keyword.</summary>
        public static String DER_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "der-" keyword.</summary>
        public static String DER_LEFT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "der+" keyword.</summary>
        public static String DER_RIGHT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "dern" keyword.</summary>
        public static String DERN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "diff" keyword.</summary>
        public static String FORW_DIFF_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "difb" keyword.</summary>
        public static String BACKW_DIFF_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "avg" keyword.</summary>
        public static String AVG_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "vari" keyword.</summary>
        public static String VAR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "stdi" keyword.</summary>
        public static String STD_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "mini" keyword.</summary>
        public static String MIN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "maxi" keyword.</summary>
        public static String MAX_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "solve" keyword.</summary>
        public static String SOLVE_DESC = ParserSymbol.NA;
        /*
		 * CalculusOperator - since.
		 */
        /// <summary>The version in which the "sum" keyword was introduced.</summary>
        public const String SUM_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "∑" keyword was introduced.</summary>
		public const String SUM_SINCE_UNI_1			= mXparser.NAMEv50;
		/// <summary>The version in which the "Σ" keyword was introduced.</summary>
		public const String SUM_SINCE_UNI_2			= mXparser.NAMEv50;
		/// <summary>The version in which the "prod" keyword was introduced.</summary>
		public const String PROD_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "∏" keyword was introduced.</summary>
		public const String PROD_SINCE_UNI_1		= mXparser.NAMEv50;
		/// <summary>The version in which the "ℿ" keyword was introduced.</summary>
		public const String PROD_SINCE_UNI_2		= mXparser.NAMEv50;
		/// <summary>The version in which the "Π" keyword was introduced.</summary>
		public const String PROD_SINCE_UNI_3		= mXparser.NAMEv50;
		/// <summary>The version in which the "int" keyword was introduced.</summary>
		public const String INT_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "∫" keyword was introduced.</summary>
		public const String INT_SINCE_UNI_1			= mXparser.NAMEv50;
		/// <summary>The version in which the "der" keyword was introduced.</summary>
		public const String DER_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "∂" keyword was introduced.</summary>
		public const String DER_SINCE_UNI_1			= mXparser.NAMEv50;
		/// <summary>The version in which the "der-" keyword was introduced.</summary>
		public const String DER_LEFT_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "∂-" keyword was introduced.</summary>
		public const String DER_LEFT_SINCE_UNI_1	= mXparser.NAMEv50;
		/// <summary>The version in which the "der+" keyword was introduced.</summary>
		public const String DER_RIGHT_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "∂+" keyword was introduced.</summary>
		public const String DER_RIGHT_SINCE_UNI_1	= mXparser.NAMEv50;
		/// <summary>The version in which the "dern" keyword was introduced.</summary>
		public const String DERN_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "diff" keyword was introduced.</summary>
		public const String FORW_DIFF_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "∆" keyword was introduced.</summary>
		public const String FORW_DIFF_SINCE_UNI_1	= mXparser.NAMEv50;
		/// <summary>The version in which the "Δ" keyword was introduced.</summary>
		public const String FORW_DIFF_SINCE_UNI_2	= mXparser.NAMEv50;
		/// <summary>The version in which the "difb" keyword was introduced.</summary>
		public const String BACKW_DIFF_SINCE		= mXparser.NAMEv10;
		/// <summary>The version in which the "∇" keyword was introduced.</summary>
		public const String BACKW_DIFF_SINCE_UNI_1	= mXparser.NAMEv50;
		/// <summary>The version in which the "avg" keyword was introduced.</summary>
		public const String AVG_SINCE				= mXparser.NAMEv24;
		/// <summary>The version in which the "vari" keyword was introduced.</summary>
		public const String VAR_SINCE				= mXparser.NAMEv24;
		/// <summary>The version in which the "stdi" keyword was introduced.</summary>
		public const String STD_SINCE				= mXparser.NAMEv24;
		/// <summary>The version in which the "mini" keyword was introduced.</summary>
		public const String MIN_SINCE				= mXparser.NAMEv24;
		/// <summary>The version in which the "maxi" keyword was introduced.</summary>
		public const String MAX_SINCE				= mXparser.NAMEv24;
		/// <summary>The version in which the "solve" keyword was introduced.</summary>
		public const String SOLVE_SINCE				= mXparser.NAMEv40;
	}
}