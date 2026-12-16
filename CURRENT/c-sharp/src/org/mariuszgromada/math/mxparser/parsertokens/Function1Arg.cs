/*
 * @(#)Function1Arg.cs        6.2.1    2026-11-13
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
	/// <summary>Unary functions (1 argument) - mXparser tokens definition.</summary>
	/// <remarks><para>Author: <b>Mariusz Gromada</b><br/>
	///                 <a href="https://mathparser.org">MathParser.org - mXparser project page</a><br/>
	///                 <a href="https://github.com/mariuszgromada/MathParser.org-mXparser">mXparser on GitHub</a><br/>
	///                 <a href="https://payhip.com/INFIMA">INFIMA place to purchase a commercial MathParser.org-mXparser software license</a><br/>
	///                 <a href="mailto:info@mathparser.org">info@mathparser.org</a><br/>
	///                 <a href="https://scalarmath.org/">ScalarMath.org - a powerful math engine and math scripting language</a><br/>
	///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.lite">Scalar Lite</a><br/>
	///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.pro">Scalar Pro</a><br/>
	///                 <a href="https://mathspace.pl">MathSpace.pl</a><br/></para><para>Version: 6.2.1</para></remarks>
	[CLSCompliant(true)]
	public sealed class Function1Arg {
		/*
		 * UnaryFunction - token type id.
		 */
		/// <summary>The identifier of this token family.</summary>
		public const int TYPE_ID					= 4;
        /// <summary>The localized name of this token family.</summary>
        public static String TYPE_DESC = ParserSymbol.NA;
        /*
		 * UnaryFunction - tokens id.
		 */
        /// <summary>The token identifier for the "sin" keyword.</summary>
        public const int SIN_ID						= 1;
		/// <summary>The token identifier for the "cos" keyword.</summary>
		public const int COS_ID						= 2;
		/// <summary>The token identifier for the "tan" keyword.</summary>
		public const int TAN_ID						= 3;
		/// <summary>The token identifier for the "ctan" keyword.</summary>
		public const int CTAN_ID					= 4;
		/// <summary>The token identifier for the "sec" keyword.</summary>
		public const int SEC_ID						= 5;
		/// <summary>The token identifier for the "cosec" keyword.</summary>
		public const int COSEC_ID					= 6;
		/// <summary>The token identifier for the "asin" keyword.</summary>
		public const int ASIN_ID					= 7;
		/// <summary>The token identifier for the "acos" keyword.</summary>
		public const int ACOS_ID					= 8;
		/// <summary>The token identifier for the "atan" keyword.</summary>
		public const int ATAN_ID					= 9;
		/// <summary>The token identifier for the "actan" keyword.</summary>
		public const int ACTAN_ID					= 10;
		/// <summary>The token identifier for the "ln" keyword.</summary>
		public const int LN_ID						= 11;
		/// <summary>The token identifier for the "log2" keyword.</summary>
		public const int LOG2_ID					= 12;
		/// <summary>The token identifier for the "log10" keyword.</summary>
		public const int LOG10_ID					= 13;
		/// <summary>The token identifier for the "rad" keyword.</summary>
		public const int RAD_ID						= 14;
		/// <summary>The token identifier for the "exp" keyword.</summary>
		public const int EXP_ID						= 15;
		/// <summary>The token identifier for the "sqrt" keyword.</summary>
		public const int SQRT_ID					= 16;
		/// <summary>The token identifier for the "sinh" keyword.</summary>
		public const int SINH_ID					= 17;
		/// <summary>The token identifier for the "cosh" keyword.</summary>
		public const int COSH_ID					= 18;
		/// <summary>The token identifier for the "tanh" keyword.</summary>
		public const int TANH_ID					= 19;
		/// <summary>The token identifier for the "coth" keyword.</summary>
		public const int COTH_ID					= 20;
		/// <summary>The token identifier for the "sech" keyword.</summary>
		public const int SECH_ID					= 21;
		/// <summary>The token identifier for the "csch" keyword.</summary>
		public const int CSCH_ID					= 22;
		/// <summary>The token identifier for the "deg" keyword.</summary>
		public const int DEG_ID						= 23;
		/// <summary>The token identifier for the "abs" keyword.</summary>
		public const int ABS_ID						= 24;
		/// <summary>The token identifier for the "sgn" keyword.</summary>
		public const int SGN_ID						= 25;
		/// <summary>The token identifier for the "floor" keyword.</summary>
		public const int FLOOR_ID					= 26;
		/// <summary>The token identifier for the "ceil" keyword.</summary>
		public const int CEIL_ID					= 27;
		/// <summary>The token identifier for the "not" keyword.</summary>
		public const int NOT_ID						= 29;
		/// <summary>The token identifier for the "arsinh" keyword.</summary>
		public const int ARSINH_ID					= 30;
		/// <summary>The token identifier for the "arcosh" keyword.</summary>
		public const int ARCOSH_ID					= 31;
		/// <summary>The token identifier for the artanh keyword.</summary>
		public const int ARTANH_ID					= 32;
		/// <summary>The token identifier for the "arcoth" keyword.</summary>
		public const int ARCOTH_ID					= 33;
		/// <summary>The token identifier for the "arsech" keyword.</summary>
		public const int ARSECH_ID					= 34;
		/// <summary>The token identifier for the "arcsch" keyword.</summary>
		public const int ARCSCH_ID					= 35;
		/// <summary>The token identifier for the "sinc" keyword.</summary>
		public const int SA_ID						= 36;
		/// <summary>The token identifier for the "Sinc" keyword.</summary>
		public const int SINC_ID					= 37;
		/// <summary>The token identifier for the "Bell" keyword.</summary>
		public const int BELL_NUMBER_ID				= 38;
		/// <summary>The token identifier for the "Luc" keyword.</summary>
		public const int LUCAS_NUMBER_ID			= 39;
		/// <summary>The token identifier for the "Fib" keyword.</summary>
		public const int FIBONACCI_NUMBER_ID		= 40;
		/// <summary>The token identifier for the "harm" keyword.</summary>
		public const int HARMONIC_NUMBER_ID			= 41;
		/// <summary>The token identifier for the "ispr" keyword.</summary>
		public const int IS_PRIME_ID				= 42;
		/// <summary>The token identifier for the "Pi" keyword.</summary>
		public const int PRIME_COUNT_ID				= 43;
		/// <summary>The token identifier for the "Ei" keyword.</summary>
		public const int EXP_INT_ID					= 44;
		/// <summary>The token identifier for the "li" keyword.</summary>
		public const int LOG_INT_ID					= 45;
		/// <summary>The token identifier for the "Li" keyword.</summary>
		public const int OFF_LOG_INT_ID				= 46;
		/// <summary>The token identifier for the "erf" keyword.</summary>
		public const int GAUSS_ERF_ID				= 47;
		/// <summary>The token identifier for the "erfc" keyword.</summary>
		public const int GAUSS_ERFC_ID				= 48;
		/// <summary>The token identifier for the "erfInv" keyword.</summary>
		public const int GAUSS_ERF_INV_ID			= 49;
		/// <summary>The token identifier for the "erfcInv" keyword.</summary>
		public const int GAUSS_ERFC_INV_ID			= 50;
		/// <summary>The token identifier for the "ulp" keyword.</summary>
		public const int ULP_ID						= 51;
		/// <summary>The token identifier for the "isNaN" keyword.</summary>
		public const int ISNAN_ID					= 52;
		/// <summary>The token identifier for the "ndig10" keyword.</summary>
		public const int NDIG10_ID					= 53;
		/// <summary>The token identifier for the "nfact" keyword.</summary>
		public const int NFACT_ID					= 54;
		/// <summary>The token identifier for the "arcsec" keyword.</summary>
		public const int ARCSEC_ID					= 55;
		/// <summary>The token identifier for the "arccsc" keyword.</summary>
		public const int ARCCSC_ID					= 56;
		/// <summary>The token identifier for the "Gamma" keyword.</summary>
		public const int GAMMA_ID					= 57;
		/// <summary>The token identifier for the "LambW0" keyword.</summary>
		public const int LAMBERT_W0_ID				= 58;
		/// <summary>The token identifier for the "LambW1" keyword.</summary>
		public const int LAMBERT_W1_ID				= 59;
		/// <summary>The token identifier for the "sgnGamma" keyword.</summary>
		public const int SGN_GAMMA_ID				= 60;
		/// <summary>The token identifier for the "logGamma" keyword.</summary>
		public const int LOG_GAMMA_ID				= 61;
		/// <summary>The token identifier for the "diGamma" keyword.</summary>
		public const int DI_GAMMA_ID				= 62;
		/// <summary>The token identifier for the "par" keyword.</summary>
		public const int PARAM_ID					= 63;
		/// <summary>The token identifier for the "rStud" keyword.</summary>
		public const int RND_STUDENT_T_ID			= 64;
		/// <summary>The token identifier for the "rChi2" keyword.</summary>
		public const int RND_CHI2_ID				= 65;
		/// <summary>The identifier for the "Catalan" keyword.</summary>
		public const int CATALAN_NUMBER_ID			= 66;
		/*
		 * UnaryFunction - tokens key words.
		 */
		/// <summary>The parser spelling for the "sin" keyword.</summary>
		public const String SIN_STR 				= "sin";
		/// <summary>The parser spelling for the "cos" keyword.</summary>
		public const String COS_STR 				= "cos";
		/// <summary>The parser spelling for the "tan" keyword.</summary>
		public const String TAN_STR					= "tan";
		/// <summary>The parser spelling for the "tg" keyword.</summary>
		public const String TG_STR					= "tg";
		/// <summary>The parser spelling for the "ctan" keyword.</summary>
		public const String CTAN_STR 				= "ctan";
		/// <summary>The parser spelling for the "ctg" keyword.</summary>
		public const String CTG_STR 				= "ctg";
		/// <summary>The parser spelling for the "cot" keyword.</summary>
		public const String COT_STR 				= "cot";
		/// <summary>The parser spelling for the "sec" keyword.</summary>
		public const String SEC_STR 				= "sec";
		/// <summary>The parser spelling for the "cosec" keyword.</summary>
		public const String COSEC_STR 				= "cosec";
		/// <summary>The parser spelling for the "csc" keyword.</summary>
		public const String CSC_STR 				= "csc";
		/// <summary>The parser spelling for the "asin" keyword.</summary>
		public const String ASIN_STR 				= "asin";
		/// <summary>The parser spelling for the "arsin" keyword.</summary>
		public const String ARSIN_STR 				= "arsin";
		/// <summary>The parser spelling for the "arcsin" keyword.</summary>
		public const String ARCSIN_STR 				= "arcsin";
		/// <summary>The parser spelling for the "acos" keyword.</summary>
		public const String ACOS_STR 				= "acos";
		/// <summary>The parser spelling for the "arcos" keyword.</summary>
		public const String ARCOS_STR 				= "arcos";
		/// <summary>The parser spelling for the "arccos" keyword.</summary>
		public const String ARCCOS_STR 				= "arccos";
		/// <summary>The parser spelling for the "atan" keyword.</summary>
		public const String ATAN_STR 				= "atan";
		/// <summary>The parser spelling for the "arctan" keyword.</summary>
		public const String ARCTAN_STR 				= "arctan";
		/// <summary>The parser spelling for the "atg" keyword.</summary>
		public const String ATG_STR 				= "atg";
		/// <summary>The parser spelling for the "arctg" keyword.</summary>
		public const String ARCTG_STR 				= "arctg";
		/// <summary>The parser spelling for the "actan" keyword.</summary>
		public const String ACTAN_STR 				= "actan";
		/// <summary>The parser spelling for the "arcctan" keyword.</summary>
		public const String ARCCTAN_STR 			= "arcctan";
		/// <summary>The parser spelling for the "actg" keyword.</summary>
		public const String ACTG_STR 				= "actg";
		/// <summary>The parser spelling for the "arcctg" keyword.</summary>
		public const String ARCCTG_STR 				= "arcctg";
		/// <summary>The parser spelling for the "acot" keyword.</summary>
		public const String ACOT_STR 				= "acot";
		/// <summary>The parser spelling for the "arccot" keyword.</summary>
		public const String ARCCOT_STR 				= "arccot";
		/// <summary>The parser spelling for the "ln" keyword.</summary>
		public const String LN_STR 					= "ln";
		/// <summary>The parser spelling for the "log2" keyword.</summary>
		public const String LOG2_STR 				= "log2";
		/// <summary>The parser spelling for the "log10" keyword.</summary>
		public const String LOG10_STR 				= "log10";
		/// <summary>The parser spelling for the "lg" keyword.</summary>
		public const String LOG10_STR_LG			= "lg";
		/// <summary>The parser spelling for the "rad" keyword.</summary>
		public const String RAD_STR 				= "rad";
		/// <summary>The parser spelling for the "exp" keyword.</summary>
		public const String EXP_STR 				= "exp";
		/// <summary>The parser spelling for the "sqrt" keyword.</summary>
		public const String SQRT_STR 				= "sqrt";
		/// <summary>The parser spelling for the "sinh" keyword.</summary>
		public const String SINH_STR 				= "sinh";
		/// <summary>The parser spelling for the "cosh" keyword.</summary>
		public const String COSH_STR 				= "cosh";
		/// <summary>The parser spelling for the "tanh" keyword.</summary>
		public const String TANH_STR 				= "tanh";
		/// <summary>The parser spelling for the "tgh" keyword.</summary>
		public const String TGH_STR 				= "tgh";
		/// <summary>The parser spelling for the "ctanh" keyword.</summary>
		public const String CTANH_STR 				= "ctanh";
		/// <summary>The parser spelling for the "coth" keyword.</summary>
		public const String COTH_STR 				= "coth";
		/// <summary>The parser spelling for the "ctgh" keyword.</summary>
		public const String CTGH_STR 				= "ctgh";
		/// <summary>The parser spelling for the "sech" keyword.</summary>
		public const String SECH_STR 				= "sech";
		/// <summary>The parser spelling for the "csch" keyword.</summary>
		public const String CSCH_STR 				= "csch";
		/// <summary>The parser spelling for the "cosech" keyword.</summary>
		public const String COSECH_STR 				= "cosech";
		/// <summary>The parser spelling for the "deg" keyword.</summary>
		public const String DEG_STR 				= "deg";
		/// <summary>The parser spelling for the "abs" keyword.</summary>
		public const String ABS_STR 				= "abs";
		/// <summary>The parser spelling for the "sgn" keyword.</summary>
		public const String SGN_STR					= "sgn";
		/// <summary>The parser spelling for the "floor" keyword.</summary>
		public const String FLOOR_STR				= "floor";
		/// <summary>The parser spelling for the "ceil" keyword.</summary>
		public const String CEIL_STR				= "ceil";
		/// <summary>The parser spelling for the "not" keyword.</summary>
		public const String NOT_STR					= "not";
		/// <summary>The parser spelling for the "asinh" keyword.</summary>
		public const String ASINH_STR 				= "asinh";
		/// <summary>The parser spelling for the "arsinh" keyword.</summary>
		public const String ARSINH_STR 				= "arsinh";
		/// <summary>The parser spelling for the "arcsinh" keyword.</summary>
		public const String ARCSINH_STR 			= "arcsinh";
		/// <summary>The parser spelling for the "acosh" keyword.</summary>
		public const String ACOSH_STR 				= "acosh";
		/// <summary>The parser spelling for the "arcosh" keyword.</summary>
		public const String ARCOSH_STR 				= "arcosh";
		/// <summary>The parser spelling for the "arccosh" keyword.</summary>
		public const String ARCCOSH_STR 			= "arccosh";
		/// <summary>The parser spelling for the "atanh" keyword.</summary>
		public const String ATANH_STR 				= "atanh";
		/// <summary>The parser spelling for the "arctanh" keyword.</summary>
		public const String ARCTANH_STR 			= "arctanh";
		/// <summary>The parser spelling for the "atgh" keyword.</summary>
		public const String ATGH_STR 				= "atgh";
		/// <summary>The parser spelling for the "arctgh" keyword.</summary>
		public const String ARCTGH_STR 				= "arctgh";
		/// <summary>The parser spelling for the "actanh" keyword.</summary>
		public const String ACTANH_STR 				= "actanh";
		/// <summary>The parser spelling for the "arcctanh" keyword.</summary>
		public const String ARCCTANH_STR 			= "arcctanh";
		/// <summary>The parser spelling for the "acoth" keyword.</summary>
		public const String ACOTH_STR 				= "acoth";
		/// <summary>The parser spelling for the "arcoth" keyword.</summary>
		public const String ARCOTH_STR 				= "arcoth";
		/// <summary>The parser spelling for the "arccoth" keyword.</summary>
		public const String ARCCOTH_STR 			= "arccoth";
		/// <summary>The parser spelling for the "actgh" keyword.</summary>
		public const String ACTGH_STR 				= "actgh";
		/// <summary>The parser spelling for the "arcctgh" keyword.</summary>
		public const String ARCCTGH_STR 			= "arcctgh";
		/// <summary>The parser spelling for the "asech" keyword.</summary>
		public const String ASECH_STR 				= "asech";
		/// <summary>The parser spelling for the "arsech" keyword.</summary>
		public const String ARSECH_STR 				= "arsech";
		/// <summary>The parser spelling for the "arcsech" keyword.</summary>
		public const String ARCSECH_STR 			= "arcsech";
		/// <summary>The parser spelling for the "acsch" keyword.</summary>
		public const String ACSCH_STR 				= "acsch";
		/// <summary>The parser spelling for the "arcsch" keyword.</summary>
		public const String ARCSCH_STR 				= "arcsch";
		/// <summary>The parser spelling for the "arccsch" keyword.</summary>
		public const String ARCCSCH_STR 			= "arccsch";
		/// <summary>The parser spelling for the "acosech" keyword.</summary>
		public const String ACOSECH_STR 			= "acosech";
		/// <summary>The parser spelling for the "arcosech" keyword.</summary>
		public const String ARCOSECH_STR 			= "arcosech";
		/// <summary>The parser spelling for the "arccosech" keyword.</summary>
		public const String ARCCOSECH_STR 			= "arccosech";
		/// <summary>The parser spelling for the "sinc" keyword.</summary>
		public const String SA_STR					= "sinc";
		/// <summary>The parser spelling for the "Sa" keyword.</summary>
		public const String SA1_STR					= "Sa";
		/// <summary>The parser spelling for the "Sinc" keyword.</summary>
		public const String SINC_STR				= "Sinc";
		/// <summary>The parser spelling for the "Bell" keyword.</summary>
		public const String BELL_NUMBER_STR			= "Bell";
		/// <summary>The parser spelling for the "Luc" keyword.</summary>
		public const String LUCAS_NUMBER_STR		= "Luc";
		/// <summary>The parser spelling for the "Fib" keyword.</summary>
		public const String FIBONACCI_NUMBER_STR	= "Fib";
		/// <summary>The parser spelling for the "harm" keyword.</summary>
		public const String HARMONIC_NUMBER_STR		= "harm";
		/// <summary>The parser spelling for the "ispr" keyword.</summary>
		public const String IS_PRIME_STR			= "ispr";
		/// <summary>The parser spelling for the "Pi" keyword.</summary>
		public const String PRIME_COUNT_STR			= "Pi";
		/// <summary>The parser spelling for the "Ei" keyword.</summary>
		public const String EXP_INT_STR				= "Ei";
		/// <summary>The parser spelling for the "li" keyword.</summary>
		public const String LOG_INT_STR				= "li";
		/// <summary>The parser spelling for the "Li" keyword.</summary>
		public const String OFF_LOG_INT_STR			= "Li";
		/// <summary>The parser spelling for the "erf" keyword.</summary>
		public const String GAUSS_ERF_STR			= "erf";
		/// <summary>The parser spelling for the "erfc" keyword.</summary>
		public const String GAUSS_ERFC_STR			= "erfc";
		/// <summary>The parser spelling for the "erfInv" keyword.</summary>
		public const String GAUSS_ERF_INV_STR		= "erfInv";
		/// <summary>The parser spelling for the "erfcInv" keyword.</summary>
		public const String GAUSS_ERFC_INV_STR		= "erfcInv";
		/// <summary>The parser spelling for the "ulp" keyword.</summary>
		public const String ULP_STR					= "ulp";
		/// <summary>The parser spelling for the "isNaN" keyword.</summary>
		public const String ISNAN_STR				= "isNaN";
		/// <summary>The parser spelling for the "ndig10" keyword.</summary>
		public const String NDIG10_STR				= "ndig10";
		/// <summary>The parser spelling for the "nfact" keyword.</summary>
		public const String NFACT_STR				= "nfact";
		/// <summary>The parser spelling for the "arcsec" keyword.</summary>
		public const String ARCSEC_STR				= "arcsec";
		/// <summary>The parser spelling for the "arccsc" keyword.</summary>
		public const String ARCCSC_STR				= "arccsc";
		/// <summary>The parser spelling for the "Gamma" keyword.</summary>
		public const String GAMMA_STR				= "Gamma";
		/// <summary>The parser spelling for the "LambW0" keyword.</summary>
		public const String LAMBERT_W0_STR			= "LambW0";
		/// <summary>The parser spelling for the "LambW1" keyword.</summary>
		public const String LAMBERT_W1_STR			= "LambW1";
		/// <summary>The parser spelling for the "sgnGamma" keyword.</summary>
		public const String SGN_GAMMA_STR			= "sgnGamma";
		/// <summary>The parser spelling for the "logGamma" keyword.</summary>
		public const String LOG_GAMMA_STR			= "logGamma";
		/// <summary>The parser spelling for the "diGamma" keyword.</summary>
		public const String DI_GAMMA_STR			= "diGamma";
		/// <summary>The parser spelling for the "par" keyword.</summary>
		public const String PARAM_STR				= "par";
		/// <summary>The parser spelling for the "rStud" keyword.</summary>
		public const String RND_STUDENT_T_STR		= "rStud";
		/// <summary>The parser spelling for the "rChi2" keyword.</summary>
		public const String RND_CHI2_STR			= "rChi2";
		/// <summary>The spelling for the "Catalan" keyword.</summary>
		public const String CATALAN_NUMBER_STR		= "Catalan";
		/*
		 * UnaryFunction - syntax.
		 */
		/// <summary>The usage syntax displayed in help for the "sin" keyword.</summary>
		public static readonly String SIN_SYN 				= SyntaxStringBuilder.unaryFunctionX(SIN_STR);
		/// <summary>The usage syntax displayed in help for the "cos" keyword.</summary>
		public static readonly String COS_SYN 				= SyntaxStringBuilder.unaryFunctionX(COS_STR);
		/// <summary>The usage syntax displayed in help for the "tan" keyword.</summary>
		public static readonly String TAN_SYN				= SyntaxStringBuilder.unaryFunctionX(TAN_STR);
		/// <summary>The usage syntax displayed in help for the "tg" keyword.</summary>
		public static readonly String TG_SYN				= SyntaxStringBuilder.unaryFunctionX(TG_STR);
		/// <summary>The usage syntax displayed in help for the "ctan" keyword.</summary>
		public static readonly String CTAN_SYN 				= SyntaxStringBuilder.unaryFunctionX(CTAN_STR);
		/// <summary>The usage syntax displayed in help for the "ctg" keyword.</summary>
		public static readonly String CTG_SYN 				= SyntaxStringBuilder.unaryFunctionX(CTG_STR);
		/// <summary>The usage syntax displayed in help for the "cot" keyword.</summary>
		public static readonly String COT_SYN 				= SyntaxStringBuilder.unaryFunctionX(COT_STR);
		/// <summary>The usage syntax displayed in help for the "sec" keyword.</summary>
		public static readonly String SEC_SYN 				= SyntaxStringBuilder.unaryFunctionX(SEC_STR);
		/// <summary>The usage syntax displayed in help for the "cosec" keyword.</summary>
		public static readonly String COSEC_SYN 			= SyntaxStringBuilder.unaryFunctionX(COSEC_STR);
		/// <summary>The usage syntax displayed in help for the "csc" keyword.</summary>
		public static readonly String CSC_SYN 				= SyntaxStringBuilder.unaryFunctionX(CSC_STR);
		/// <summary>The usage syntax displayed in help for the "asin" keyword.</summary>
		public static readonly String ASIN_SYN 				= SyntaxStringBuilder.unaryFunctionX(ASIN_STR);
		/// <summary>The usage syntax displayed in help for the "arsin" keyword.</summary>
		public static readonly String ARSIN_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARSIN_STR);
		/// <summary>The usage syntax displayed in help for the "arcsin" keyword.</summary>
		public static readonly String ARCSIN_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCSIN_STR);
		/// <summary>The usage syntax displayed in help for the "acos" keyword.</summary>
		public static readonly String ACOS_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACOS_STR);
		/// <summary>The usage syntax displayed in help for the "arcos" keyword.</summary>
		public static readonly String ARCOS_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCOS_STR);
		/// <summary>The usage syntax displayed in help for the "arccos" keyword.</summary>
		public static readonly String ARCCOS_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCOS_STR);
		/// <summary>The usage syntax displayed in help for the "atan" keyword.</summary>
		public static readonly String ATAN_SYN 				= SyntaxStringBuilder.unaryFunctionX(ATAN_STR);
		/// <summary>The usage syntax displayed in help for the "arctan" keyword.</summary>
		public static readonly String ARCTAN_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCTAN_STR);
		/// <summary>The usage syntax displayed in help for the "atg" keyword.</summary>
		public static readonly String ATG_SYN 				= SyntaxStringBuilder.unaryFunctionX(ATG_STR);
		/// <summary>The usage syntax displayed in help for the "arctg" keyword.</summary>
		public static readonly String ARCTG_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCTG_STR);
		/// <summary>The usage syntax displayed in help for the "actan" keyword.</summary>
		public static readonly String ACTAN_SYN 			= SyntaxStringBuilder.unaryFunctionX(ACTAN_STR);
		/// <summary>The usage syntax displayed in help for the "arcctan" keyword.</summary>
		public static readonly String ARCCTAN_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCTAN_STR);
		/// <summary>The usage syntax displayed in help for the "actg" keyword.</summary>
		public static readonly String ACTG_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACTG_STR);
		/// <summary>The usage syntax displayed in help for the "arcctg" keyword.</summary>
		public static readonly String ARCCTG_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCTG_STR);
		/// <summary>The usage syntax displayed in help for the "acot" keyword.</summary>
		public static readonly String ACOT_SYN 				= SyntaxStringBuilder.unaryFunctionX(ACOT_STR);
		/// <summary>The usage syntax displayed in help for the "arccot" keyword.</summary>
		public static readonly String ARCCOT_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCOT_STR);
		/// <summary>The usage syntax displayed in help for the "ln" keyword.</summary>
		public static readonly String LN_SYN 				= SyntaxStringBuilder.unaryFunctionX(LN_STR);
		/// <summary>The usage syntax displayed in help for the "log2" keyword.</summary>
		public static readonly String LOG2_SYN 				= SyntaxStringBuilder.unaryFunctionX(LOG2_STR);
		/// <summary>The usage syntax displayed in help for the "log10" keyword.</summary>
		public static readonly String LOG10_SYN 			= SyntaxStringBuilder.unaryFunctionX(LOG10_STR);
		/// <summary>The usage syntax displayed in help for the "lg" keyword.</summary>
		public static readonly String LOG10_SYN_LG			= SyntaxStringBuilder.unaryFunctionX(LOG10_STR_LG);
		/// <summary>The usage syntax displayed in help for the "rad" keyword.</summary>
		public static readonly String RAD_SYN 				= SyntaxStringBuilder.unaryFunctionX(RAD_STR);
		/// <summary>The usage syntax displayed in help for the "exp" keyword.</summary>
		public static readonly String EXP_SYN 				= SyntaxStringBuilder.unaryFunctionX(EXP_STR);
		/// <summary>The usage syntax displayed in help for the "sqrt" keyword.</summary>
		public static readonly String SQRT_SYN 				= SyntaxStringBuilder.unaryFunctionX(SQRT_STR);
		/// <summary>The usage syntax displayed in help for the "sinh" keyword.</summary>
		public static readonly String SINH_SYN 				= SyntaxStringBuilder.unaryFunctionX(SINH_STR);
		/// <summary>The usage syntax displayed in help for the "cosh" keyword.</summary>
		public static readonly String COSH_SYN 				= SyntaxStringBuilder.unaryFunctionX(COSH_STR);
		/// <summary>The usage syntax displayed in help for the "tanh" keyword.</summary>
		public static readonly String TANH_SYN 				= SyntaxStringBuilder.unaryFunctionX(TANH_STR);
		/// <summary>The usage syntax displayed in help for the "tgh" keyword.</summary>
		public static readonly String TGH_SYN 				= SyntaxStringBuilder.unaryFunctionX(TGH_STR);
		/// <summary>The usage syntax displayed in help for the "ctanh" keyword.</summary>
		public static readonly String CTANH_SYN 			= SyntaxStringBuilder.unaryFunctionX(CTANH_STR);
		/// <summary>The usage syntax displayed in help for the "coth" keyword.</summary>
		public static readonly String COTH_SYN 				= SyntaxStringBuilder.unaryFunctionX(COTH_STR);
		/// <summary>The usage syntax displayed in help for the "ctgh" keyword.</summary>
		public static readonly String CTGH_SYN 				= SyntaxStringBuilder.unaryFunctionX(CTGH_STR);
		/// <summary>The usage syntax displayed in help for the "sech" keyword.</summary>
		public static readonly String SECH_SYN 				= SyntaxStringBuilder.unaryFunctionX(SECH_STR);
		/// <summary>The usage syntax displayed in help for the "csch" keyword.</summary>
		public static readonly String CSCH_SYN 				= SyntaxStringBuilder.unaryFunctionX(CSCH_STR);
		/// <summary>The usage syntax displayed in help for the "cosech" keyword.</summary>
		public static readonly String COSECH_SYN 			= SyntaxStringBuilder.unaryFunctionX(COSECH_STR);
		/// <summary>The usage syntax displayed in help for the "deg" keyword.</summary>
		public static readonly String DEG_SYN 				= SyntaxStringBuilder.unaryFunctionX(DEG_STR);
		/// <summary>The usage syntax displayed in help for the "abs" keyword.</summary>
		public static readonly String ABS_SYN 				= SyntaxStringBuilder.unaryFunctionX(ABS_STR);
		/// <summary>The usage syntax displayed in help for the "sgn" keyword.</summary>
		public static readonly String SGN_SYN				= SyntaxStringBuilder.unaryFunctionX(SGN_STR);
		/// <summary>The usage syntax displayed in help for the "floor" keyword.</summary>
		public static readonly String FLOOR_SYN				= SyntaxStringBuilder.unaryFunctionX(FLOOR_STR);
		/// <summary>The usage syntax displayed in help for the "ceil" keyword.</summary>
		public static readonly String CEIL_SYN				= SyntaxStringBuilder.unaryFunctionX(CEIL_STR);
		/// <summary>The usage syntax displayed in help for the "not" keyword.</summary>
		public static readonly String NOT_SYN				= SyntaxStringBuilder.unaryFunctionX(NOT_STR);
		/// <summary>The usage syntax displayed in help for the "asinh" keyword.</summary>
		public static readonly String ASINH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ASINH_STR);
		/// <summary>The usage syntax displayed in help for the "arsinh" keyword.</summary>
		public static readonly String ARSINH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARSINH_STR);
		/// <summary>The usage syntax displayed in help for the "arcsinh" keyword.</summary>
		public static readonly String ARCSINH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCSINH_STR);
		/// <summary>The usage syntax displayed in help for the "acosh" keyword.</summary>
		public static readonly String ACOSH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ACOSH_STR);
		/// <summary>The usage syntax displayed in help for the "arcosh" keyword.</summary>
		public static readonly String ARCOSH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCOSH_STR);
		/// <summary>The usage syntax displayed in help for the "arccosh" keyword.</summary>
		public static readonly String ARCCOSH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCOSH_STR);
		/// <summary>The usage syntax displayed in help for the "atanh" keyword.</summary>
		public static readonly String ATANH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ATANH_STR);
		/// <summary>The usage syntax displayed in help for the "arctanh" keyword.</summary>
		public static readonly String ARCTANH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCTANH_STR);
		/// <summary>The usage syntax displayed in help for the "atgh" keyword.</summary>
		public static readonly String ATGH_SYN 				= SyntaxStringBuilder.unaryFunctionX(ATGH_STR);
		/// <summary>The usage syntax displayed in help for the "arctgh" keyword.</summary>
		public static readonly String ARCTGH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCTGH_STR);
		/// <summary>The usage syntax displayed in help for the "actanh" keyword.</summary>
		public static readonly String ACTANH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ACTANH_STR);
		/// <summary>The usage syntax displayed in help for the "arcctanh" keyword.</summary>
		public static readonly String ARCCTANH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCTANH_STR);
		/// <summary>The usage syntax displayed in help for the "acoth" keyword.</summary>
		public static readonly String ACOTH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ACOTH_STR);
		/// <summary>The usage syntax displayed in help for the "arcoth" keyword.</summary>
		public static readonly String ARCOTH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCOTH_STR);
		/// <summary>The usage syntax displayed in help for the "arccoth" keyword.</summary>
		public static readonly String ARCCOTH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCOTH_STR);
		/// <summary>The usage syntax displayed in help for the "actgh" keyword.</summary>
		public static readonly String ACTGH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ACTGH_STR);
		/// <summary>The usage syntax displayed in help for the "arcctgh" keyword.</summary>
		public static readonly String ARCCTGH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCTGH_STR);
		/// <summary>The usage syntax displayed in help for the "asech" keyword.</summary>
		public static readonly String ASECH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ASECH_STR);
		/// <summary>The usage syntax displayed in help for the "arsech" keyword.</summary>
		public static readonly String ARSECH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARSECH_STR);
		/// <summary>The usage syntax displayed in help for the "arcsech" keyword.</summary>
		public static readonly String ARCSECH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCSECH_STR);
		/// <summary>The usage syntax displayed in help for the "acsch" keyword.</summary>
		public static readonly String ACSCH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ACSCH_STR);
		/// <summary>The usage syntax displayed in help for the "arcsch" keyword.</summary>
		public static readonly String ARCSCH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCSCH_STR);
		/// <summary>The usage syntax displayed in help for the "arccsch" keyword.</summary>
		public static readonly String ARCCSCH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCCSCH_STR);
		/// <summary>The usage syntax displayed in help for the "acosech" keyword.</summary>
		public static readonly String ACOSECH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ACOSECH_STR);
		/// <summary>The usage syntax displayed in help for the "arcosech" keyword.</summary>
		public static readonly String ARCOSECH_SYN 			= SyntaxStringBuilder.unaryFunctionX(ARCOSECH_STR);
		/// <summary>The usage syntax displayed in help for the "arccosech" keyword.</summary>
		public static readonly String ARCCOSECH_SYN 		= SyntaxStringBuilder.unaryFunctionX(ARCCOSECH_STR);
		/// <summary>The usage syntax displayed in help for the "sinc" keyword.</summary>
		public static readonly String SA_SYN				= SyntaxStringBuilder.unaryFunctionX(SA_STR);
		/// <summary>The usage syntax displayed in help for the "Sa" keyword.</summary>
		public static readonly String SA1_SYN				= SyntaxStringBuilder.unaryFunctionX(SA1_STR);
		/// <summary>The usage syntax displayed in help for the "Sinc" keyword.</summary>
		public static readonly String SINC_SYN				= SyntaxStringBuilder.unaryFunctionX(SINC_STR);
		/// <summary>The usage syntax displayed in help for the "Bell" keyword.</summary>
		public static readonly String BELL_NUMBER_SYN		= SyntaxStringBuilder.unaryFunctionN(BELL_NUMBER_STR);
		/// <summary>The usage syntax displayed in help for the "Luc" keyword.</summary>
		public static readonly String LUCAS_NUMBER_SYN		= SyntaxStringBuilder.unaryFunctionN(LUCAS_NUMBER_STR);
		/// <summary>The usage syntax displayed in help for the "Fib" keyword.</summary>
		public static readonly String FIBONACCI_NUMBER_SYN	= SyntaxStringBuilder.unaryFunctionN(FIBONACCI_NUMBER_STR);
		/// <summary>The usage syntax displayed in help for the "harm" keyword.</summary>
		public static readonly String HARMONIC_NUMBER_SYN	= SyntaxStringBuilder.unaryFunctionN(HARMONIC_NUMBER_STR);
		/// <summary>The usage syntax displayed in help for the "ispr" keyword.</summary>
		public static readonly String IS_PRIME_SYN			= SyntaxStringBuilder.unaryFunctionN(IS_PRIME_STR);
		/// <summary>The usage syntax displayed in help for the "Pi" keyword.</summary>
		public static readonly String PRIME_COUNT_SYN		= SyntaxStringBuilder.unaryFunctionN(PRIME_COUNT_STR);
		/// <summary>The usage syntax displayed in help for the "Ei" keyword.</summary>
		public static readonly String EXP_INT_SYN			= SyntaxStringBuilder.unaryFunctionX(EXP_INT_STR);
		/// <summary>The usage syntax displayed in help for the "li" keyword.</summary>
		public static readonly String LOG_INT_SYN			= SyntaxStringBuilder.unaryFunctionX(LOG_INT_STR);
		/// <summary>The usage syntax displayed in help for the "Li" keyword.</summary>
		public static readonly String OFF_LOG_INT_SYN		= SyntaxStringBuilder.unaryFunctionX(OFF_LOG_INT_STR);
		/// <summary>The usage syntax displayed in help for the "erf" keyword.</summary>
		public static readonly String GAUSS_ERF_SYN			= SyntaxStringBuilder.unaryFunctionX(GAUSS_ERF_STR);
		/// <summary>The usage syntax displayed in help for the "erfc" keyword.</summary>
		public static readonly String GAUSS_ERFC_SYN		= SyntaxStringBuilder.unaryFunctionX(GAUSS_ERFC_STR);
		/// <summary>The usage syntax displayed in help for the "erfInv" keyword.</summary>
		public static readonly String GAUSS_ERF_INV_SYN		= SyntaxStringBuilder.unaryFunctionX(GAUSS_ERF_INV_STR);
		/// <summary>The usage syntax displayed in help for the "erfcInv" keyword.</summary>
		public static readonly String GAUSS_ERFC_INV_SYN	= SyntaxStringBuilder.unaryFunctionX(GAUSS_ERFC_INV_STR);
		/// <summary>The usage syntax displayed in help for the "ulp" keyword.</summary>
		public static readonly String ULP_SYN				= SyntaxStringBuilder.unaryFunctionX(ULP_STR);
		/// <summary>The usage syntax displayed in help for the "isNaN" keyword.</summary>
		public static readonly String ISNAN_SYN				= SyntaxStringBuilder.unaryFunctionX(ISNAN_STR);
		/// <summary>The usage syntax displayed in help for the "ndig10" keyword.</summary>
		public static readonly String NDIG10_SYN			= SyntaxStringBuilder.unaryFunctionX(NDIG10_STR);
		/// <summary>The usage syntax displayed in help for the "nfact" keyword.</summary>
		public static readonly String NFACT_SYN				= SyntaxStringBuilder.unaryFunctionX(NFACT_STR);
		/// <summary>The usage syntax displayed in help for the "arcsec" keyword.</summary>
		public static readonly String ARCSEC_SYN			= SyntaxStringBuilder.unaryFunctionX(ARCSEC_STR);
		/// <summary>The usage syntax displayed in help for the "arccsc" keyword.</summary>
		public static readonly String ARCCSC_SYN			= SyntaxStringBuilder.unaryFunctionX(ARCCSC_STR);
		/// <summary>The usage syntax displayed in help for the "Gamma" keyword.</summary>
		public static readonly String GAMMA_SYN				= SyntaxStringBuilder.unaryFunctionX(GAMMA_STR);
		/// <summary>The usage syntax displayed in help for the "LambW0" keyword.</summary>
		public static readonly String LAMBERT_W0_SYN		= SyntaxStringBuilder.unaryFunctionX(LAMBERT_W0_STR);
		/// <summary>The usage syntax displayed in help for the "LambW1" keyword.</summary>
		public static readonly String LAMBERT_W1_SYN		= SyntaxStringBuilder.unaryFunctionX(LAMBERT_W1_STR);
		/// <summary>The usage syntax displayed in help for the "sgnGamma" keyword.</summary>
		public static readonly String SGN_GAMMA_SYN			= SyntaxStringBuilder.unaryFunctionX(SGN_GAMMA_STR);
		/// <summary>The usage syntax displayed in help for the "logGamma" keyword.</summary>
		public static readonly String LOG_GAMMA_SYN			= SyntaxStringBuilder.unaryFunctionX(LOG_GAMMA_STR);
		/// <summary>The usage syntax displayed in help for the "diGamma" keyword.</summary>
		public static readonly String DI_GAMMA_SYN			= SyntaxStringBuilder.unaryFunctionX(DI_GAMMA_STR);
		/// <summary>The usage syntax displayed in help for the "par" keyword.</summary>
		public static readonly String PARAM_SYN				= SyntaxStringBuilder.unaryFunctionI(PARAM_STR);
		/// <summary>The usage syntax displayed in help for the "rStud" keyword.</summary>
		public static readonly String RND_STUDENT_T_SYN		= SyntaxStringBuilder.unaryFunctionV(RND_STUDENT_T_STR);
		/// <summary>The usage syntax displayed in help for the "rChi2" keyword.</summary>
		public static readonly String RND_CHI2_SYN			= SyntaxStringBuilder.unaryFunctionK(RND_CHI2_STR);
		/// <summary>The help syntax for the "Catalan" keyword.</summary>
		public static readonly String CATALAN_NUMBER_SYN = SyntaxStringBuilder.unaryFunctionN(CATALAN_NUMBER_STR);
        /*
		 * UnaryFunction - tokens description.
		 */
        /// <summary>The localized description displayed in help for the "sin" keyword.</summary>
        public static String SIN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "cos" keyword.</summary>
        public static String COS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "tan" keyword.</summary>
        public static String TAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "ctan" keyword.</summary>
        public static String CTAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "sec" keyword.</summary>
        public static String SEC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "cosec" keyword.</summary>
        public static String COSEC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "asin" keyword.</summary>
        public static String ASIN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "acos" keyword.</summary>
        public static String ACOS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "atan" keyword.</summary>
        public static String ATAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "actan" keyword.</summary>
        public static String ACTAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "ln" keyword.</summary>
        public static String LN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "log2" keyword.</summary>
        public static String LOG2_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "log10" keyword.</summary>
        public static String LOG10_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "rad" keyword.</summary>
        public static String RAD_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "exp" keyword.</summary>
        public static String EXP_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "sqrt" keyword.</summary>
        public static String SQRT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "sinh" keyword.</summary>
        public static String SINH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "cosh" keyword.</summary>
        public static String COSH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "tanh" keyword.</summary>
        public static String TANH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "coth" keyword.</summary>
        public static String COTH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "sech" keyword.</summary>
        public static String SECH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "csch" keyword.</summary>
        public static String CSCH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "deg" keyword.</summary>
        public static String DEG_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "abs" keyword.</summary>
        public static String ABS_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "sgn" keyword.</summary>
        public static String SGN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "floor" keyword.</summary>
        public static String FLOOR_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "ceil" keyword.</summary>
        public static String CEIL_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "not" keyword.</summary>
        public static String NOT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "arsinh" keyword.</summary>
        public static String ARSINH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "arcosh" keyword.</summary>
        public static String ARCOSH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the artanh keyword.</summary>
        public static String ARTANH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "arcoth" keyword.</summary>
        public static String ARCOTH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "arsech" keyword.</summary>
        public static String ARSECH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "arcsch" keyword.</summary>
        public static String ARCSCH_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "sinc" keyword.</summary>
        public static String SA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "Sinc" keyword.</summary>
        public static String SINC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "Bell" keyword.</summary>
        public static String BELL_NUMBER_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "Luc" keyword.</summary>
        public static String LUCAS_NUMBER_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "Fib" keyword.</summary>
        public static String FIBONACCI_NUMBER_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "harm" keyword.</summary>
        public static String HARMONIC_NUMBER_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "ispr" keyword.</summary>
        public static String IS_PRIME_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "Pi" keyword.</summary>
        public static String PRIME_COUNT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "Ei" keyword.</summary>
        public static String EXP_INT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "li" keyword.</summary>
        public static String LOG_INT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "Li" keyword.</summary>
        public static String OFF_LOG_INT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "erf" keyword.</summary>
        public static String GAUSS_ERF_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "erfc" keyword.</summary>
        public static String GAUSS_ERFC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "erfInv" keyword.</summary>
        public static String GAUSS_ERF_INV_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "erfcInv" keyword.</summary>
        public static String GAUSS_ERFC_INV_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "ulp" keyword.</summary>
        public static String ULP_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "isNaN" keyword.</summary>
        public static String ISNAN_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "ndig10" keyword.</summary>
        public static String NDIG10_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "nfact" keyword.</summary>
        public static String NFACT_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "arcsec" keyword.</summary>
        public static String ARCSEC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "arccsc" keyword.</summary>
        public static String ARCCSC_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "Gamma" keyword.</summary>
        public static String GAMMA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "LambW0" keyword.</summary>
        public static String LAMBERT_W0_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "LambW1" keyword.</summary>
        public static String LAMBERT_W1_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "sgnGamma" keyword.</summary>
        public static String SGN_GAMMA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "logGamma" keyword.</summary>
        public static String LOG_GAMMA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "diGamma" keyword.</summary>
        public static String DI_GAMMA_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "par" keyword.</summary>
        public static String PARAM_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "rStud" keyword.</summary>
        public static String RND_STUDENT_T_DESC = ParserSymbol.NA;
        /// <summary>The localized description displayed in help for the "rChi2" keyword.</summary>
        public static String RND_CHI2_DESC = ParserSymbol.NA;
		/// <summary>The localized description for the "Catalan" keyword.</summary>
        public static String CATALAN_NUMBER_DESC = ParserSymbol.NA;
        /*
		 * UnaryFunction - tokens description.
		 */
        /// <summary>The version in which the "sin" keyword was introduced.</summary>
        public const String SIN_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "cos" keyword was introduced.</summary>
		public const String COS_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "tan" keyword was introduced.</summary>
		public const String TAN_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "ctan" keyword was introduced.</summary>
		public const String CTAN_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "sec" keyword was introduced.</summary>
		public const String SEC_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "cosec" keyword was introduced.</summary>
		public const String COSEC_SINCE 			= mXparser.NAMEv10;
		/// <summary>The version in which the "asin" keyword was introduced.</summary>
		public const String ASIN_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "acos" keyword was introduced.</summary>
		public const String ACOS_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "atan" keyword was introduced.</summary>
		public const String ATAN_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "actan" keyword was introduced.</summary>
		public const String ACTAN_SINCE 			= mXparser.NAMEv10;
		/// <summary>The version in which the "ln" keyword was introduced.</summary>
		public const String LN_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "log2" keyword was introduced.</summary>
		public const String LOG2_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "log10" keyword was introduced.</summary>
		public const String LOG10_SINCE 			= mXparser.NAMEv10;
		/// <summary>The version in which the "lg" keyword was introduced.</summary>
		public const String LOG10_SINCE_LG			= mXparser.NAMEv50;
		/// <summary>The version in which the "rad" keyword was introduced.</summary>
		public const String RAD_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "exp" keyword was introduced.</summary>
		public const String EXP_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "sqrt" keyword was introduced.</summary>
		public const String SQRT_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "sinh" keyword was introduced.</summary>
		public const String SINH_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "cosh" keyword was introduced.</summary>
		public const String COSH_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "tanh" keyword was introduced.</summary>
		public const String TANH_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "coth" keyword was introduced.</summary>
		public const String COTH_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "sech" keyword was introduced.</summary>
		public const String SECH_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "csch" keyword was introduced.</summary>
		public const String CSCH_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "deg" keyword was introduced.</summary>
		public const String DEG_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "abs" keyword was introduced.</summary>
		public const String ABS_SINCE 				= mXparser.NAMEv10;
		/// <summary>The version in which the "sgn" keyword was introduced.</summary>
		public const String SGN_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "floor" keyword was introduced.</summary>
		public const String FLOOR_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "ceil" keyword was introduced.</summary>
		public const String CEIL_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "not" keyword was introduced.</summary>
		public const String NOT_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "arsinh" keyword was introduced.</summary>
		public const String ARSINH_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "arcosh" keyword was introduced.</summary>
		public const String ARCOSH_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the artanh keyword was introduced.</summary>
		public const String ARTANH_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "arcoth" keyword was introduced.</summary>
		public const String ARCOTH_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "arsech" keyword was introduced.</summary>
		public const String ARSECH_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "arcsch" keyword was introduced.</summary>
		public const String ARCSCH_SINCE			= mXparser.NAMEv10;
		/// <summary>The version in which the "sinc" keyword was introduced.</summary>
		public const String SA_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "Sinc" keyword was introduced.</summary>
		public const String SINC_SINCE				= mXparser.NAMEv10;
		/// <summary>The version in which the "Bell" keyword was introduced.</summary>
		public const String BELL_NUMBER_SINCE		= mXparser.NAMEv10;
		/// <summary>The version in which the "Luc" keyword was introduced.</summary>
		public const String LUCAS_NUMBER_SINCE		= mXparser.NAMEv10;
		/// <summary>The version in which the "Fib" keyword was introduced.</summary>
		public const String FIBONACCI_NUMBER_SINCE	= mXparser.NAMEv10;
		/// <summary>The version in which the "harm" keyword was introduced.</summary>
		public const String HARMONIC_NUMBER_SINCE	= mXparser.NAMEv10;
		/// <summary>The version in which the "ispr" keyword was introduced.</summary>
		public const String IS_PRIME_SINCE			= mXparser.NAMEv23;
		/// <summary>The version in which the "Pi" keyword was introduced.</summary>
		public const String PRIME_COUNT_SINCE		= mXparser.NAMEv23;
		/// <summary>The version in which the "Ei" keyword was introduced.</summary>
		public const String EXP_INT_SINCE			= mXparser.NAMEv23;
		/// <summary>The version in which the "li" keyword was introduced.</summary>
		public const String LOG_INT_SINCE			= mXparser.NAMEv23;
		/// <summary>The version in which the "Li" keyword was introduced.</summary>
		public const String OFF_LOG_INT_SINCE		= mXparser.NAMEv23;
		/// <summary>The version in which the "erf" keyword was introduced.</summary>
		public const String GAUSS_ERF_SINCE			= mXparser.NAMEv30;
		/// <summary>The version in which the "erfc" keyword was introduced.</summary>
		public const String GAUSS_ERFC_SINCE		= mXparser.NAMEv30;
		/// <summary>The version in which the "erfInv" keyword was introduced.</summary>
		public const String GAUSS_ERF_INV_SINCE		= mXparser.NAMEv30;
		/// <summary>The version in which the "erfcInv" keyword was introduced.</summary>
		public const String GAUSS_ERFC_INV_SINCE	= mXparser.NAMEv30;
		/// <summary>The version in which the "ulp" keyword was introduced.</summary>
		public const String ULP_SINCE				= mXparser.NAMEv30;
		/// <summary>The version in which the "isNaN" keyword was introduced.</summary>
		public const String ISNAN_SINCE				= mXparser.NAMEv41;
		/// <summary>The version in which the "ndig10" keyword was introduced.</summary>
		public const String NDIG10_SINCE			= mXparser.NAMEv41;
		/// <summary>The version in which the "nfact" keyword was introduced.</summary>
		public const String NFACT_SINCE				= mXparser.NAMEv41;
		/// <summary>The version in which the "arcsec" keyword was introduced.</summary>
		public const String ARCSEC_SINCE			= mXparser.NAMEv41;
		/// <summary>The version in which the "arccsc" keyword was introduced.</summary>
		public const String ARCCSC_SINCE			= mXparser.NAMEv41;
		/// <summary>The version in which the "Gamma" keyword was introduced.</summary>
		public const String GAMMA_SINCE				= mXparser.NAMEv42;
		/// <summary>The version in which the "LambW0" keyword was introduced.</summary>
		public const String LAMBERT_W0_SINCE		= mXparser.NAMEv42;
		/// <summary>The version in which the "LambW1" keyword was introduced.</summary>
		public const String LAMBERT_W1_SINCE		= mXparser.NAMEv42;
		/// <summary>The version in which the "sgnGamma" keyword was introduced.</summary>
		public const String SGN_GAMMA_SINCE			= mXparser.NAMEv42;
		/// <summary>The version in which the "logGamma" keyword was introduced.</summary>
		public const String LOG_GAMMA_SINCE			= mXparser.NAMEv42;
		/// <summary>The version in which the "diGamma" keyword was introduced.</summary>
		public const String DI_GAMMA_SINCE			= mXparser.NAMEv42;
		/// <summary>The version in which the "par" keyword was introduced.</summary>
		public const String PARAM_SINCE				= mXparser.NAMEv42;
		/// <summary>The version in which the "rStud" keyword was introduced.</summary>
		public const String RND_STUDENT_T_SINCE		= mXparser.NAMEv50;
		/// <summary>The version in which the "rChi2" keyword was introduced.</summary>
		public const String RND_CHI2_SINCE			= mXparser.NAMEv50;
		/// <summary>The first version for the "Catalan" keyword.</summary>
		public const String CATALAN_NUMBER_SINCE	= mXparser.NAMEv62;
	}
}