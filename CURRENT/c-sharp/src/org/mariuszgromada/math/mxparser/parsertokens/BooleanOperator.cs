/*
 * @(#)BooleanOperator.cs        6.2.0    2026-11-13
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
	/// <summary>Boolean Operators - mXparser tokens definition.</summary>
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
	public sealed class BooleanOperator {
		/*
		 * BooleanOperator - token type id.
		 */
		/// <summary>The identifier of this token family.</summary>
		public const int TYPE_ID				= 2;
        /// <summary>The localized name of this token family.</summary>
        public static String TYPE_DESC = ParserSymbol.NA;
        /*
		 * BooleanOperator - tokens id.
		 */
        /// <summary>The token identifier for the "&amp;" keyword.</summary>
        public const int AND_ID					= 1;
		/// <summary>The token identifier for the nand keyword.</summary>
		public const int NAND_ID				= 2;
		/// <summary>The token identifier for the "|" keyword.</summary>
		public const int OR_ID					= 3;
		/// <summary>The token identifier for the nor keyword.</summary>
		public const int NOR_ID					= 4;
		/// <summary>The token identifier for the "(+)" keyword.</summary>
		public const int XOR_ID					= 5;
		/// <summary>The token identifier for the "--&gt;" keyword.</summary>
		public const int IMP_ID					= 6;
		/// <summary>The token identifier for the "&lt;--" keyword.</summary>
		public const int CIMP_ID				= 7;
		/// <summary>The token identifier for the "-/&gt;" keyword.</summary>
		public const int NIMP_ID				= 8;
		/// <summary>The token identifier for the "&lt;/-" keyword.</summary>
		public const int CNIMP_ID				= 9;
		/// <summary>The token identifier for the "&lt;-&gt;" keyword.</summary>
		public const int EQV_ID					= 10;
		/// <summary>The token identifier for the "~" keyword.</summary>
		public const int NEG_ID					= 11;
		/*
		 * BooleanOperator - tokens key words.
		 */
		/// <summary>The parser spelling for the "~" keyword.</summary>
		public const String NEG_STR				= "~";
		/// <summary>The parser spelling for the "¬" keyword.</summary>
		public const String NEG_STR_UNI_1		= "¬";
		/// <summary>The parser spelling for the "&amp;" keyword.</summary>
		public const String AND_STR				= "&";
		/// <summary>The parser spelling for the "∧" keyword.</summary>
		public const String AND_STR_UNI_1		= "∧";
		/// <summary>The parser spelling for the "&amp;&amp;" keyword.</summary>
		public const String AND1_STR			= "&&";
		/// <summary>The parser spelling for the "/\" keyword.</summary>
		public const String AND2_STR			= "/\\";
		/// <summary>The parser spelling for the nand keyword.</summary>
		public const String NAND_STR			= NEG_STR + AND_STR;
		/// <summary>The parser spelling for the nand1 keyword.</summary>
		public const String NAND1_STR			= NEG_STR + AND1_STR;
		/// <summary>The parser spelling for the nand2 keyword.</summary>
		public const String NAND2_STR			= NEG_STR + AND2_STR;
		/// <summary>The parser spelling for the nand keyword alias uni 1.</summary>
		public const String NAND_STR_UNI_1		= NEG_STR + AND_STR_UNI_1;
		/// <summary>The parser spelling for the nand keyword alias uni 2.</summary>
		public const String NAND_STR_UNI_2		= NEG_STR_UNI_1 + AND_STR;
		/// <summary>The parser spelling for the nand keyword alias uni 3.</summary>
		public const String NAND_STR_UNI_3		= NEG_STR_UNI_1 + AND1_STR;
		/// <summary>The parser spelling for the nand keyword alias uni 4.</summary>
		public const String NAND_STR_UNI_4		= NEG_STR_UNI_1 + AND2_STR;
		/// <summary>The parser spelling for the nand keyword alias uni 5.</summary>
		public const String NAND_STR_UNI_5		= NEG_STR_UNI_1 + AND_STR_UNI_1;
		/// <summary>The parser spelling for the "⊼" keyword.</summary>
		public const String NAND_STR_UNI_6		= "⊼";
		/// <summary>The parser spelling for the "|" keyword.</summary>
		public const String OR_STR				= "|";
		/// <summary>The parser spelling for the "∨" keyword.</summary>
		public const String OR_STR_UNI_1		= "∨";
		/// <summary>The parser spelling for the "||" keyword.</summary>
		public const String OR1_STR				= "||";
		/// <summary>The parser spelling for the "\/" keyword.</summary>
		public const String OR2_STR				= "\\/";
		/// <summary>The parser spelling for the nor keyword.</summary>
		public const String NOR_STR				= NEG_STR + OR_STR;
		/// <summary>The parser spelling for the nor1 keyword.</summary>
		public const String NOR1_STR			= NEG_STR + OR1_STR;
		/// <summary>The parser spelling for the nor2 keyword.</summary>
		public const String NOR2_STR			= NEG_STR + OR2_STR;
		/// <summary>The parser spelling for the nor keyword alias uni 1.</summary>
		public const String NOR_STR_UNI_1		= NEG_STR + OR_STR_UNI_1;
		/// <summary>The parser spelling for the nor keyword alias uni 2.</summary>
		public const String NOR_STR_UNI_2		= NEG_STR_UNI_1 + OR_STR;
		/// <summary>The parser spelling for the nor keyword alias uni 3.</summary>
		public const String NOR_STR_UNI_3		= NEG_STR_UNI_1 + OR1_STR;
		/// <summary>The parser spelling for the nor keyword alias uni 4.</summary>
		public const String NOR_STR_UNI_4		= NEG_STR_UNI_1 + OR2_STR;
		/// <summary>The parser spelling for the nor keyword alias uni 5.</summary>
		public const String NOR_STR_UNI_5		= NEG_STR_UNI_1 + OR_STR_UNI_1;
		/// <summary>The parser spelling for the "⊽" keyword.</summary>
		public const String NOR_STR_UNI_6		= "⊽";
		/// <summary>The parser spelling for the "(+)" keyword.</summary>
		public const String XOR_STR				= "(+)";
		/// <summary>The parser spelling for the "⊻" keyword.</summary>
		public const String XOR_STR_UNI_1		= "⊻";
		/// <summary>The parser spelling for the "--&gt;" keyword.</summary>
		public const String IMP_STR				= "-->";
		/// <summary>The parser spelling for the "⇒" keyword.</summary>
		public const String IMP_STR_UNI_1		= "⇒";
		/// <summary>The parser spelling for the "&lt;--" keyword.</summary>
		public const String CIMP_STR			= "<--";
		/// <summary>The parser spelling for the "⇐" keyword.</summary>
		public const String CIMP_STR_UNI_1		= "⇐";
		/// <summary>The parser spelling for the "-/&gt;" keyword.</summary>
		public const String NIMP_STR			= "-/>";
		/// <summary>The parser spelling for the "⇏" keyword.</summary>
		public const String NIMP_STR_UNI_1		= "⇏";
		/// <summary>The parser spelling for the "&lt;/-" keyword.</summary>
		public const String CNIMP_STR			= "</-";
		/// <summary>The parser spelling for the "⇍" keyword.</summary>
		public const String CNIMP_STR_UNI_1		= "⇍";
		/// <summary>The parser spelling for the "&lt;-&gt;" keyword.</summary>
		public const String EQV_STR				= "<->";
		/// <summary>The parser spelling for the "⇔" keyword.</summary>
		public const String EQV_STR_UNI_1		= "⇔";
		/*
		 * BooleanOperator - syntax.
		 */
		/// <summary>The usage syntax displayed in help for the "~" keyword.</summary>
		public static readonly String NEG_SYN			= SyntaxStringBuilder.unaryLeftBooleanOperator(NEG_STR);
		/// <summary>The usage syntax displayed in help for the "¬" keyword.</summary>
		public static readonly String NEG_SYN_UNI_1		= SyntaxStringBuilder.unaryLeftBooleanOperator(NEG_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "&amp;" keyword.</summary>
		public static readonly String AND_SYN			= SyntaxStringBuilder.binaryBooleanOperator(AND_STR);
		/// <summary>The usage syntax displayed in help for the "&amp;&amp;" keyword.</summary>
		public static readonly String AND1_SYN			= SyntaxStringBuilder.binaryBooleanOperator(AND1_STR);
		/// <summary>The usage syntax displayed in help for the "/\" keyword.</summary>
		public static readonly String AND2_SYN			= SyntaxStringBuilder.binaryBooleanOperator(AND2_STR);
		/// <summary>The usage syntax displayed in help for the "∧" keyword.</summary>
		public static readonly String AND_SYN_UNI_1		= SyntaxStringBuilder.binaryBooleanOperator(AND_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the nand keyword.</summary>
		public static readonly String NAND_SYN			= SyntaxStringBuilder.binaryBooleanOperator(NAND_STR);
		/// <summary>The usage syntax displayed in help for the nand1 keyword.</summary>
		public static readonly String NAND1_SYN			= SyntaxStringBuilder.binaryBooleanOperator(NAND1_STR);
		/// <summary>The usage syntax displayed in help for the nand2 keyword.</summary>
		public static readonly String NAND2_SYN			= SyntaxStringBuilder.binaryBooleanOperator(NAND2_STR);
		/// <summary>The usage syntax displayed in help for the nand keyword alias uni 1.</summary>
		public static readonly String NAND_SYN_UNI_1	= SyntaxStringBuilder.binaryBooleanOperator(NAND_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the nand keyword alias uni 2.</summary>
		public static readonly String NAND_SYN_UNI_2	= SyntaxStringBuilder.binaryBooleanOperator(NAND_STR_UNI_2);
		/// <summary>The usage syntax displayed in help for the nand keyword alias uni 3.</summary>
		public static readonly String NAND_SYN_UNI_3	= SyntaxStringBuilder.binaryBooleanOperator(NAND_STR_UNI_3);
		/// <summary>The usage syntax displayed in help for the nand keyword alias uni 4.</summary>
		public static readonly String NAND_SYN_UNI_4	= SyntaxStringBuilder.binaryBooleanOperator(NAND_STR_UNI_4);
		/// <summary>The usage syntax displayed in help for the nand keyword alias uni 5.</summary>
		public static readonly String NAND_SYN_UNI_5	= SyntaxStringBuilder.binaryBooleanOperator(NAND_STR_UNI_5);
		/// <summary>The usage syntax displayed in help for the "⊼" keyword.</summary>
		public static readonly String NAND_SYN_UNI_6	= SyntaxStringBuilder.binaryBooleanOperator(NAND_STR_UNI_6);
		/// <summary>The usage syntax displayed in help for the "|" keyword.</summary>
		public static readonly String OR_SYN			= SyntaxStringBuilder.binaryBooleanOperator(OR_STR);
		/// <summary>The usage syntax displayed in help for the "||" keyword.</summary>
		public static readonly String OR1_SYN			= SyntaxStringBuilder.binaryBooleanOperator(OR1_STR);
		/// <summary>The usage syntax displayed in help for the "\/" keyword.</summary>
		public static readonly String OR2_SYN			= SyntaxStringBuilder.binaryBooleanOperator(OR2_STR);
		/// <summary>The usage syntax displayed in help for the "∨" keyword.</summary>
		public static readonly String OR_SYN_UNI_1		= SyntaxStringBuilder.binaryBooleanOperator(OR_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the nor keyword.</summary>
		public static readonly String NOR_SYN			= SyntaxStringBuilder.binaryBooleanOperator(NOR_STR);
		/// <summary>The usage syntax displayed in help for the nor1 keyword.</summary>
		public static readonly String NOR1_SYN			= SyntaxStringBuilder.binaryBooleanOperator(NOR1_STR);
		/// <summary>The usage syntax displayed in help for the nor2 keyword.</summary>
		public static readonly String NOR2_SYN			= SyntaxStringBuilder.binaryBooleanOperator(NOR2_STR);
		/// <summary>The usage syntax displayed in help for the nor keyword alias uni 1.</summary>
		public static readonly String NOR_SYN_UNI_1		= SyntaxStringBuilder.binaryBooleanOperator(NOR_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the nor keyword alias uni 2.</summary>
		public static readonly String NOR_SYN_UNI_2		= SyntaxStringBuilder.binaryBooleanOperator(NOR_STR_UNI_2);
		/// <summary>The usage syntax displayed in help for the nor keyword alias uni 3.</summary>
		public static readonly String NOR_SYN_UNI_3		= SyntaxStringBuilder.binaryBooleanOperator(NOR_STR_UNI_3);
		/// <summary>The usage syntax displayed in help for the nor keyword alias uni 4.</summary>
		public static readonly String NOR_SYN_UNI_4		= SyntaxStringBuilder.binaryBooleanOperator(NOR_STR_UNI_4);
		/// <summary>The usage syntax displayed in help for the nor keyword alias uni 5.</summary>
		public static readonly String NOR_SYN_UNI_5		= SyntaxStringBuilder.binaryBooleanOperator(NOR_STR_UNI_5);
		/// <summary>The usage syntax displayed in help for the "⊽" keyword.</summary>
		public static readonly String NOR_SYN_UNI_6		= SyntaxStringBuilder.binaryBooleanOperator(NOR_STR_UNI_6);
		/// <summary>The usage syntax displayed in help for the "(+)" keyword.</summary>
		public static readonly String XOR_SYN			= SyntaxStringBuilder.binaryBooleanOperator(XOR_STR);
		/// <summary>The usage syntax displayed in help for the "⊻" keyword.</summary>
		public static readonly String XOR_SYN_UNI_1		= SyntaxStringBuilder.binaryBooleanOperator(XOR_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "--&gt;" keyword.</summary>
		public static readonly String IMP_SYN			= SyntaxStringBuilder.binaryBooleanOperator(IMP_STR);
		/// <summary>The usage syntax displayed in help for the "⇒" keyword.</summary>
		public static readonly String IMP_SYN_UNI_1		= SyntaxStringBuilder.binaryBooleanOperator(IMP_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "&lt;--" keyword.</summary>
		public static readonly String CIMP_SYN			= SyntaxStringBuilder.binaryBooleanOperator(CIMP_STR);
		/// <summary>The usage syntax displayed in help for the "⇐" keyword.</summary>
		public static readonly String CIMP_SYN_UNI_1	= SyntaxStringBuilder.binaryBooleanOperator(CIMP_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "-/&gt;" keyword.</summary>
		public static readonly String NIMP_SYN			= SyntaxStringBuilder.binaryBooleanOperator(NIMP_STR);
		/// <summary>The usage syntax displayed in help for the "⇏" keyword.</summary>
		public static readonly String NIMP_SYN_UNI_1	= SyntaxStringBuilder.binaryBooleanOperator(NIMP_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "&lt;/-" keyword.</summary>
		public static readonly String CNIMP_SYN			= SyntaxStringBuilder.binaryBooleanOperator(CNIMP_STR);
		/// <summary>The usage syntax displayed in help for the "⇍" keyword.</summary>
		public static readonly String CNIMP_SYN_UNI_1	= SyntaxStringBuilder.binaryBooleanOperator(CNIMP_STR_UNI_1);
		/// <summary>The usage syntax displayed in help for the "&lt;-&gt;" keyword.</summary>
		public static readonly String EQV_SYN			= SyntaxStringBuilder.binaryBooleanOperator(EQV_STR);
		/// <summary>The usage syntax displayed in help for the "⇔" keyword.</summary>
		public static readonly String EQV_SYN_UNI_1		= SyntaxStringBuilder.binaryBooleanOperator(EQV_STR_UNI_1);
        /*
		 * BooleanOperator - tokens description.
		 */
        /// <summary>The localized description displayed in help for the "&amp;" keyword.</summary>
        public static String AND_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "|" keyword.</summary>
        public static String OR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "~" keyword.</summary>
        public static String NEG_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the nand keyword.</summary>
        public static String NAND_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the nor keyword.</summary>
        public static String NOR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "(+)" keyword.</summary>
        public static String XOR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "--&gt;" keyword.</summary>
        public static String IMP_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "&lt;--" keyword.</summary>
        public static String CIMP_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "-/&gt;" keyword.</summary>
        public static String NIMP_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "&lt;/-" keyword.</summary>
        public static String CNIMP_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "&lt;-&gt;" keyword.</summary>
        public static String EQV_DESC = ParserSymbol.NA;
        /*
		 * BooleanOperator - since.
		 */
        /// <summary>The version in which the "&amp;" keyword was introduced.</summary>
        public const String AND_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "∧" keyword was introduced.</summary>
		public const String AND_SINCE_UNI_1		= mXparser.NAMEv50;
		/// <summary>The version in which the "|" keyword was introduced.</summary>
		public const String OR_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "∨" keyword was introduced.</summary>
		public const String OR_SINCE_UNI_1		= mXparser.NAMEv50;
		/// <summary>The version in which the "~" keyword was introduced.</summary>
		public const String NEG_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "¬" keyword was introduced.</summary>
		public const String NEG_SINCE_UNI_1		= mXparser.NAMEv50;
		/// <summary>The version in which the nand keyword was introduced.</summary>
		public const String NAND_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the nand keyword alias uni 1 was introduced.</summary>
		public const String NAND_SINCE_UNI_1	= mXparser.NAMEv50;
		/// <summary>The version in which the nand keyword alias uni 2 was introduced.</summary>
		public const String NAND_SINCE_UNI_2	= mXparser.NAMEv50;
		/// <summary>The version in which the nand keyword alias uni 3 was introduced.</summary>
		public const String NAND_SINCE_UNI_3	= mXparser.NAMEv50;
		/// <summary>The version in which the nand keyword alias uni 4 was introduced.</summary>
		public const String NAND_SINCE_UNI_4	= mXparser.NAMEv50;
		/// <summary>The version in which the nand keyword alias uni 5 was introduced.</summary>
		public const String NAND_SINCE_UNI_5	= mXparser.NAMEv50;
		/// <summary>The version in which the "⊼" keyword was introduced.</summary>
		public const String NAND_SINCE_UNI_6	= mXparser.NAMEv50;
		/// <summary>The version in which the nor keyword was introduced.</summary>
		public const String NOR_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the nor keyword alias uni 1 was introduced.</summary>
		public const String NOR_SINCE_UNI_1		= mXparser.NAMEv50;
		/// <summary>The version in which the nor keyword alias uni 2 was introduced.</summary>
		public const String NOR_SINCE_UNI_2		= mXparser.NAMEv50;
		/// <summary>The version in which the nor keyword alias uni 3 was introduced.</summary>
		public const String NOR_SINCE_UNI_3		= mXparser.NAMEv50;
		/// <summary>The version in which the nor keyword alias uni 4 was introduced.</summary>
		public const String NOR_SINCE_UNI_4		= mXparser.NAMEv50;
		/// <summary>The version in which the nor keyword alias uni 5 was introduced.</summary>
		public const String NOR_SINCE_UNI_5		= mXparser.NAMEv50;
		/// <summary>The version in which the "⊽" keyword was introduced.</summary>
		public const String NOR_SINCE_UNI_6		= mXparser.NAMEv50;
		/// <summary>The version in which the "(+)" keyword was introduced.</summary>
		public const String XOR_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "⊻" keyword was introduced.</summary>
		public const String XOR_SINCE_UNI_1		= mXparser.NAMEv50;
		/// <summary>The version in which the "--&gt;" keyword was introduced.</summary>
		public const String IMP_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "⇒" keyword was introduced.</summary>
		public const String IMP_SINCE_UNI_1		= mXparser.NAMEv50;
		/// <summary>The version in which the "&lt;--" keyword was introduced.</summary>
		public const String CIMP_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "⇐" keyword was introduced.</summary>
		public const String CIMP_SINCE_UNI_1	= mXparser.NAMEv50;
		/// <summary>The version in which the "-/&gt;" keyword was introduced.</summary>
		public const String NIMP_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "⇏" keyword was introduced.</summary>
		public const String NIMP_SINCE_UNI_1	= mXparser.NAMEv50;
		/// <summary>The version in which the "&lt;/-" keyword was introduced.</summary>
		public const String CNIMP_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "⇍" keyword was introduced.</summary>
		public const String CNIMP_SINCE_UNI_1	= mXparser.NAMEv50;
		/// <summary>The version in which the "&lt;-&gt;" keyword was introduced.</summary>
		public const String EQV_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "⇔" keyword was introduced.</summary>
		public const String EQV_SINCE_UNI_1		= mXparser.NAMEv50;
	}
}