/*
 * @(#)mXparser.cs        6.2.0    2026-12-03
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
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

using org.mariuszgromada.math.mxparser.mathcollection;
using org.mariuszgromada.math.mxparser.parsertokens;
using System.Text;
using System.Threading;

[assembly: CLSCompliant(true)]
namespace org.mariuszgromada.math.mxparser {
	/// <summary>mXparser class provides usefull methods when parsing, calculating or
	/// parameters transforming.</summary>
	/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
	/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
	/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
	/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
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
	public sealed class mXparser {
		/// <summary>mXparser version</summary>
		public const int VERSION_MAJOR = 6;
		/// <summary>The minor version number of this build.</summary>
		public const int VERSION_MINOR = 2;
		/// <summary>The patch version number of this build.</summary>
		public const int VERSION_PATCH = 0;
		/// <summary>The version of this build, in major.minor.patch form.</summary>
		public static readonly String VERSION = VERSION_MAJOR + "." + VERSION_MINOR + "." + VERSION_PATCH;
		/// <summary>The code name of this release.</summary>
		public const String VERSION_CODE_NAME = "Sagitara";
		/// <summary>The version of this build followed by its release code name.</summary>
		public static readonly String VERSION_NAME = VERSION + " " + VERSION_CODE_NAME;
#if NET48
		public const String BUIT_FOR = "NET48";
#elif NET472
		public const String BUIT_FOR = "NET472";
#elif NET471
		public const String BUIT_FOR = "NET471";
#elif NET47
		public const String BUIT_FOR = "NET47";
#elif NET462
		public const String BUIT_FOR = "NET462";
#elif NET461
		public const String BUIT_FOR = "NET461";
#elif NET46
		public const String BUIT_FOR = "NET46";
#elif NET452
		public const String BUIT_FOR = "NET452";
#elif NET451
		public const String BUIT_FOR = "NET451";
#elif NET45
		public const String BUIT_FOR = "NET45";
#elif NET40
		public const String BUIT_FOR = "NET40";
#elif NET35
		public const String BUIT_FOR = "NET35";
#elif NET20
		public const String BUIT_FOR = "NET20";
#elif NETSTANDARD2_1
		public const String BUIT_FOR = "NETSTANDARD2_1";
#elif NETSTANDARD2_0
		public const String BUIT_FOR = "NETSTANDARD2_0";
#elif NETSTANDARD1_6
		public const String BUIT_FOR = "NETSTANDARD1_6";
#elif NETSTANDARD1_5
		public const String BUIT_FOR = "NETSTANDARD1_5";
#elif NETSTANDARD1_4
		public const String BUIT_FOR = "NETSTANDARD1_4";
#elif NETSTANDARD1_3
		public const String BUIT_FOR = "NETSTANDARD1_3";
#elif NETSTANDARD1_2
		public const String BUIT_FOR = "NETSTANDARD1_2";
#elif NETSTANDARD1_1
		public const String BUIT_FOR = "NETSTANDARD1_1";
#elif NETSTANDARD1_0
		public const String BUIT_FOR = "NETSTANDARD1_0";
#elif NET11_0
		public const String BUIT_FOR = "NET11_0";
#elif NET10_0
		public const String BUIT_FOR = "NET10_0";
#elif NET9_0
		public const String BUIT_FOR = "NET9_0";
#elif NET8_0
		/// <summary>The platform or runtime target used to build this library.</summary>
		public const String BUIT_FOR = "NET8_0";
#elif NET7_0
		public const String BUIT_FOR = "NET7_0";
#elif NET6_0
		public const String BUIT_FOR = "NET6_0";
#elif NET6_0_ANDROID
		public const String BUIT_FOR = "NET6_0_ANDROID";
#elif NET6_0_IOS
		public const String BUIT_FOR = "NET6_0_IOS";
#elif NET6_0_MACOS
		public const String BUIT_FOR = "NET6_0_MACOS";
#elif NET6_0_MACCATALYST
		public const String BUIT_FOR = "NET6_0_MACCATALYST";
#elif NET6_0_TVOS
		public const String BUIT_FOR = "NET6_0_TVOS";
#elif NET6_0_WINDOWS
		public const String BUIT_FOR = "NET6_0_WINDOWS";
#elif NET5_0
		public const String BUIT_FOR = "NET5_0";
#elif NETCOREAPP3_1
		public const String BUIT_FOR = "NETCOREAPP3_1";
#elif NETCOREAPP3_0
		public const String BUIT_FOR = "NETCOREAPP3_0";
#elif NETCOREAPP2_2
		public const String BUIT_FOR = "NETCOREAPP2_2";
#elif NETCOREAPP2_1
		public const String BUIT_FOR = "NETCOREAPP2_1";
#elif NETCOREAPP2_0
		public const String BUIT_FOR = "NETCOREAPP2_0";
#elif NETCOREAPP1_1
		public const String BUIT_FOR = "NETCOREAPP1_1";
#elif NETCOREAPP1_0
		public const String BUIT_FOR = "NETCOREAPP1_0";
#elif IOS
		public const String BUIT_FOR = "Xamarin.iOS";
#elif ANDROID
		public const String BUIT_FOR = "Xamarin.Android";
#elif NETFRAMEWORK
		public const String BUIT_FOR = "NETFRAMEWORK";
#elif NETSTANDARD
		public const String BUIT_FOR = "NETSTANDARD";
#elif NETCOREAPP
		public const String BUIT_FOR = "NETCOREAPP";
#elif NET
		public const String BUIT_FOR = "NET";
#elif PCL
		public const String BUIT_FOR = "PCL";
#else
		public const String BUIT_FOR = "NET?";
#endif
		/// <summary>Flag indicating whether the library has already been warmed up before concurrent use</summary>
		private static volatile bool isWarmedUpBeforeConcurrentUse = false;
		/// <summary>Checks whether the library has already been warmed up before concurrent use</summary>
		/// <returns>True if the warm-up was completed successfully, false otherwise.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.warmUpBeforeConcurrentUse()"/>
		public static bool checkIfWarmedUpBeforeConcurrentUse() {
			return isWarmedUpBeforeConcurrentUse;
		}
		/// <summary>FOUND / NOT_FOUND
		/// used for matching purposes</summary>
		internal const int NOT_FOUND = -1;
		internal const int FOUND = 0;
		/// <summary>Console output string  for below methods</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.consolePrintln(object)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.consolePrint(object)"/>
		private static readonly Object CONSOLE_LOCK = new Object();
		private static readonly StringBuilder CONSOLE_OUTPUT = new StringBuilder();
		private static volatile String CONSOLE_PREFIX = "[mXparser-v." + VERSION + "] ";
		private static volatile String CONSOLE_OUTPUT_PREFIX = CONSOLE_PREFIX;
		private static volatile int CONSOLE_ROW_NUMBER = 1;
		/// <summary>Prime numbers cache</summary>
		public static PrimesCache primesCache;
		internal static PrimesCache readPrimesCache() {
#if NET35
			return Interlocked.CompareExchange(ref primesCache, null, null);
#else
			return Volatile.Read(ref primesCache);
#endif
		}
		/// <summary>Status value for a prime cache that has not been initialized.</summary>
		public const int PRIMES_CACHE_NOT_INITIALIZED = -1;
		/// <summary>Threads number settings</summary>
		private static int THREADS_NUMBER = Environment.ProcessorCount;
		/// <summary>Double floating-point precision arithmetic causes
		///
		/// mXparser provides intelligent ULP rounding to avoid some
		/// type of this errors.</summary>
		internal volatile static bool ulpRounding = false;
		/// <summary>Double floating-point precision arithmetic causes
		/// rounding problems, i.e. 0.1 + 0.1 + 0.1 is different from 0.3
		///
		/// mXparser provides intelligent canonical rounding to avoid majority
		/// of this errors.</summary>
		internal volatile static bool canonicalRounding = true;
		/// <summary>Indicator marking whether to round final result
		/// to precise integer when result is very close
		/// to integer, solves problems like
		/// sin(pi) = 0</summary>
		internal volatile static bool almostIntRounding = true;
		internal const int DEFAULT_MAX_RECURSION_CALLS = 200;
		/// <summary>Internal limit for counter to avoid infinite loops while calculating
		/// expression defined in the way shown by below examples
		///
		/// Argument x = new Argument("x = 2*y");
		/// Argument y = new Argument("y = 2*x");
		/// x.addDefinitions(y);
		/// y.addDefinitions(x);
		///
		/// Function f = new Function("f(x) = 2*g(x)");
		/// Function g = new Function("g(x) = 2*f(x)");
		/// f.addDefinitions(g);
		/// g.addDefinitions(f);</summary>
		internal volatile static int MAX_RECURSION_CALLS = DEFAULT_MAX_RECURSION_CALLS;
		internal const int DEFAULT_MAX_EVALUATION_DEPTH = 256;
		internal volatile static int MAX_EVALUATION_DEPTH = DEFAULT_MAX_EVALUATION_DEPTH;
		internal const int DEFAULT_MAX_EVALUATION_WORK = 600000000;
		internal volatile static int MAX_EVALUATION_WORK = DEFAULT_MAX_EVALUATION_WORK;
		internal const int DEFAULT_MAX_SYNTAX_NESTING_DEPTH = 256;
		internal const int DEFAULT_MAX_SYNTAX_DEPENDENCY_DEPTH = 256;
		internal const int DEFAULT_MAX_DEFINITION_RECURSION_DEPTH = 128;
		internal const int DEFAULT_SHORT_SYNTAX_BUFFER_SIZE = 256;
		private const int MAX_SHORT_SYNTAX_BUFFER_SIZE = 4096;
		internal volatile static int MAX_SYNTAX_NESTING_DEPTH = DEFAULT_MAX_SYNTAX_NESTING_DEPTH;
		internal volatile static int MAX_SYNTAX_DEPENDENCY_DEPTH = DEFAULT_MAX_SYNTAX_DEPENDENCY_DEPTH;
		internal volatile static int MAX_DEFINITION_RECURSION_DEPTH = DEFAULT_MAX_DEFINITION_RECURSION_DEPTH;
		internal volatile static int SHORT_SYNTAX_BUFFER_SIZE = DEFAULT_SHORT_SYNTAX_BUFFER_SIZE;
		internal const int DEFAULT_MAX_DERIVATIVE_ORDER = 10;
		internal const int DEFAULT_MAX_FUNCTION_VALUES_SAMPLES = 1000000;
		internal const int DEFAULT_MAX_AUTOMATIC_BASE_VALUES = 65536;
		internal const int DEFAULT_ERROR_MESSAGE_MAXIMUM_LENGTH = 10000;
		internal volatile static int MAX_FUNCTION_VALUES_SAMPLES = DEFAULT_MAX_FUNCTION_VALUES_SAMPLES;
		internal volatile static int MAX_AUTOMATIC_BASE_VALUES = DEFAULT_MAX_AUTOMATIC_BASE_VALUES;
		internal volatile static int ERROR_MESSAGE_MAXIMUM_LENGTH = DEFAULT_ERROR_MESSAGE_MAXIMUM_LENGTH;
		private static readonly object syntaxOptionsLock = new object();
		/// <summary>The maximum number of expected tokens presented
		/// in error message when lexical error was encountered</summary>
		internal const int ERROR_MESSAGE_MAXIMUM_NUMBER_OF_EXPECTED_TOKENS = 5;
		internal sealed class BuiltinTokensConfig {
			internal readonly ReadOnlyCollection<String> tokensToRemove;
			internal readonly ReadOnlyCollection<TokenModification> tokensToModify;
			internal readonly bool overrideBuiltinTokens;
			internal readonly int optionsChangesetNumber;

			internal BuiltinTokensConfig(ReadOnlyCollection<String> tokensToRemove, ReadOnlyCollection<TokenModification> tokensToModify,
					bool overrideBuiltinTokens, int optionsChangesetNumber) {
				this.tokensToRemove = tokensToRemove;
				this.tokensToModify = tokensToModify;
				this.overrideBuiltinTokens = overrideBuiltinTokens;
				this.optionsChangesetNumber = optionsChangesetNumber;
			}

			internal bool hasTokenChanges() {
				return tokensToRemove.Count != 0 || tokensToModify.Count != 0;
			}
		}

		private static readonly object builtinTokensLock = new object();
		private static volatile BuiltinTokensConfig builtinTokensConfig =
			new BuiltinTokensConfig(new List<String>().AsReadOnly(), new List<TokenModification>().AsReadOnly(), false, 0);

		internal static BuiltinTokensConfig getBuiltinTokensConfig() {
			return builtinTokensConfig;
		}
		/// <summary>Indicator whether mXparser operates in radians / degrees mode
		/// true - degrees mode
		/// false - radians mode
		///
		/// Default false (radians mode)</summary>
		internal volatile static bool degreesMode = false;
		/// <summary>Implied multiplication mode</summary>
		internal volatile static bool impliedMultiplicationMode = true;
		/// <summary>Internal indicator informing hte parser
		/// that unicode know keywords are enabled
		/// and will be recognized by the parser
		/// as built-in functions or operators</summary>
		internal volatile static bool unicodeKeyWordsEnabled = true;
		/// <summary>Internal indicator informing the parser
		/// whether to try to fix the expression String.
		/// For example, situations such as:
		/// "++" change to "+",
		/// "+-" changed to "-"
		/// "-+" changed to "-"
		/// "--" changed to "+"</summary>
		internal volatile static bool attemptToFixExpStrEnabled = true;
		/// <summary>Options changeset</summary>
		internal volatile static int optionsChangesetNumber = 0;
		private static void incrementOptionsChangesetNumber() {
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				publishBuiltinTokensConfig(current.tokensToRemove, current.tokensToModify, current.overrideBuiltinTokens);
			}
		}

		/// <summary>Called under builtinTokensLock with immutable lists.</summary>
		private static void publishBuiltinTokensConfig(ReadOnlyCollection<String> tokensToRemove,
				ReadOnlyCollection<TokenModification> tokensToModify, bool overrideBuiltinTokens) {
			int nextOptionsChangesetNumber = unchecked(builtinTokensConfig.optionsChangesetNumber + 1);
			builtinTokensConfig = new BuiltinTokensConfig(tokensToRemove, tokensToModify, overrideBuiltinTokens, nextOptionsChangesetNumber);
			// A cached evaluation may use the old version until the complete configuration is published.
			optionsChangesetNumber = nextOptionsChangesetNumber;
		}
		/// <summary>Maximum cancellation domain ID; 0 selects global cancellation.</summary>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public const int MAX_CANCELLATION_TOKEN_ID = 32767;
		/// <summary>Indicator whether to call cancel current calculation</summary>
		internal static volatile bool cancelCurrentCalculationFlag = false;
		/// <summary>Indicator whether to select best matching language to OS locale</summary>
		internal static volatile bool selectBestMatchingLanguage = true;
		/// <summary>Empty expression for general help purposes.</summary>
		internal static readonly Object HELP_LOCK = new Object();
		private static Expression HELP_EXPRESSION = new Expression();
		internal static void refreshHelp() {
			lock (HELP_LOCK) {
				HELP_EXPRESSION = new Expression();
			}
		}
		/// <summary>Performs a deterministic, single-threaded warm-up of the core mXparser classes
		/// before concurrent use. Configure global options before starting concurrent calculations.
		/// Each parse uses a complete snapshot of built-in token customizations, even when they change concurrently.</summary>
		/// <returns>True if the warm-up was completed successfully, false otherwise.</returns>
		public static bool warmUpBeforeConcurrentUse() {
			if (isWarmedUpBeforeConcurrentUse) return true;
			lock (typeof(mXparser)) {
				if (isWarmedUpBeforeConcurrentUse) return true;
				String a = null;
				String c = null;
				String e = null;
				String f = null;
				String r = null;
				StringResources sr = null;
				bool isWarmedUpBeforeConcurrentUseLocal = false;
				try {
					sr = StringModel.getStringResources();
					c = Constant.TYPE_DESC;
					a = Argument.TYPE_DESC;
					f = Function.TYPE_DESC;
					e = Expression.TYPE_DESC;
					r = RecursiveArgument.TYPE_DESC_RECURSIVE;
					isWarmedUpBeforeConcurrentUseLocal = true;
				} catch (Exception err) {
					StringUtils.errorPrintln(StringInvariant.WARM_UP_BEFORE_CONCURRENT_USE_COLON_SPACE + err + StringInvariant.NEW_LINE);
					isWarmedUpBeforeConcurrentUse = false;
					return false;
				}
				if (a == null) {
					StringUtils.errorPrintln(StringInvariant.WARM_UP_BEFORE_CONCURRENT_USE_CLASS_MESSAGE + "Argument");
					isWarmedUpBeforeConcurrentUseLocal = false;
				}
				if (c == null) {
					StringUtils.errorPrintln(StringInvariant.WARM_UP_BEFORE_CONCURRENT_USE_CLASS_MESSAGE + "Constant");
					isWarmedUpBeforeConcurrentUseLocal = false;
				}
				if (e == null) {
					StringUtils.errorPrintln(StringInvariant.WARM_UP_BEFORE_CONCURRENT_USE_CLASS_MESSAGE + "Expression");
					isWarmedUpBeforeConcurrentUseLocal = false;
				}
				if (f == null) {
					StringUtils.errorPrintln(StringInvariant.WARM_UP_BEFORE_CONCURRENT_USE_CLASS_MESSAGE + "Function");
					isWarmedUpBeforeConcurrentUseLocal = false;
				}
				if (r == null) {
					StringUtils.errorPrintln(StringInvariant.WARM_UP_BEFORE_CONCURRENT_USE_CLASS_MESSAGE + "RecursiveArgument");
					isWarmedUpBeforeConcurrentUseLocal = false;
				}
				if (sr == null) {
					StringUtils.errorPrintln(StringInvariant.WARM_UP_BEFORE_CONCURRENT_USE_CLASS_MESSAGE + "StringModel");
					isWarmedUpBeforeConcurrentUseLocal = false;
				}
				isWarmedUpBeforeConcurrentUse = isWarmedUpBeforeConcurrentUseLocal;
			}
			return isWarmedUpBeforeConcurrentUse;
		}
		/// <summary>Initialization of prime numbers cache.
		/// Cache size according to <see cref="org.mariuszgromada.math.mxparser.mathcollection.PrimesCache.DEFAULT_MAX_NUM_IN_CACHE"/></summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.PrimesCache"/>
		public static void initPrimesCache() {
			Interlocked.Exchange(ref primesCache, new PrimesCache());
		}
		/// <summary>Returns true in case when primes cache initialization was successful,
		/// otherwise returns false.</summary>
		/// <returns>Returns true in case when primes cache initialization was successful,
		/// otherwise returns false.</returns>
		public static bool isInitPrimesCacheSuccessful() {
			PrimesCache cache = readPrimesCache();
			return cache != null && cache.isInitSuccessful();
		}
		/// <summary>Initialization of prime numbers cache.</summary>
		/// <param name="mximumNumberInCache">The maximum integer number that
		///                            will be stored in cache.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.PrimesCache"/>
		public static void initPrimesCache(int mximumNumberInCache) {
			Interlocked.Exchange(ref primesCache, new PrimesCache(mximumNumberInCache));
		}
		/// <summary>Initialization of prime numbers cache.</summary>
		/// <param name="primesCache">The primes cache object</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.PrimesCache"/>
		public static void initPrimesCache(PrimesCache primesCache) {
			Interlocked.Exchange(ref mXparser.primesCache, primesCache);
		}
		/// <summary>Sets <see cref="org.mariuszgromada.math.mxparser.mXparser.primesCache"/> to null</summary>
		public static void setNoPrimesCache() {
			Interlocked.Exchange(ref primesCache, null);
		}
		/// <summary>Returns maximum integer number in primes cache</summary>
		/// <returns>If primes cache was initialized then maximum number in
		/// primes cache, otherwise <see cref="org.mariuszgromada.math.mxparser.mXparser.PRIMES_CACHE_NOT_INITIALIZED"/></returns>
		public static int getMaxNumInPrimesCache() {
			PrimesCache cache = readPrimesCache();
			return cache != null ? cache.getMaxNumInCache() : PRIMES_CACHE_NOT_INITIALIZED;
		}
		/// <summary>Gets maximum threads number</summary>
		/// <returns>Threads number.</returns>
		public static int getThreadsNumber() {
			return THREADS_NUMBER;
		}
		/// <summary>Sets default threads number</summary>
		public static void setDefaultThreadsNumber() {
			THREADS_NUMBER = Environment.ProcessorCount;
		}
		/// <summary>Sets threads number</summary>
		/// <param name="threadsNumber">Thread number.</param>
		public static void setThreadsNumber(int threadsNumber) {
			if (threadsNumber > 0) THREADS_NUMBER = threadsNumber;
		}

		private static readonly DateTime Jan1st1970 = new DateTime
			(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		/// <summary>Returns the current UTC time as milliseconds since the Unix epoch.</summary>
		/// <returns>Milliseconds since 1970-01-01T00:00:00Z.</returns>
		public static long currentTimeMillis() {
			return (long)(DateTime.UtcNow - Jan1st1970).TotalMilliseconds;
		}
		/// <summary>Calculates function f(x0) (given as expression) assigning Argument x = x0;</summary>
		/// <param name="f">the expression</param>
		/// <param name="x">the argument</param>
		/// <param name="x0">the argument value</param>
		/// <returns>f.calculate()</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.mathcollection.MathFunctions.getFunctionValue(Expression,Argument,double)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use MathFunctions.getFunctionValue(Expression, Argument, double)")]
		public static double dgetFunctionValue(Expression f, Argument x, double x0) {
			return MathFunctions.getFunctionValue(f, x, x0);
		}
		/// <summary>Converts List of double to double[]</summary>
		/// <param name="numbers">the numbers list</param>
		/// <returns>numbers array</returns>
		public static double[] arrayList2double(List<Double> numbers) {
			if (numbers == null)
				return null;
			int size = numbers.Count;
			double[] newNumbers = new double[size];
			for (int i = 0; i < size; i++)
				newNumbers[i] = numbers[i];
			return newNumbers;
		}
		/// <summary>Returns array of double values of the function f(i)
		/// calculated on the range: i = from to i = to by step = delta</summary>
		/// <param name="f">Function expression</param>
		/// <param name="index">Index argument</param>
		/// <param name="from">'from' value</param>
		/// <param name="to">'to' value</param>
		/// <param name="delta">'delta' step definition</param>
		/// <returns>Array of function values</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.mathcollection.MathFunctions.getFunctionValues(Expression,Argument,double,double,double)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use MathFunctions.getFunctionValues(Expression, Argument, double, double, double) instead")]
		public static double[] dgetFunctionValues(Expression f, Argument index, double from, double to, double delta) {
			return MathFunctions.getFunctionValues(f, index, from, to, delta);
		}
		/// <summary>Modifies random generator used by the ProbabilityDistributions class.</summary>
		/// <param name="randomGenerator">Random generator.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.randomGenerator"/>
		public static void setRandomGenerator(Random randomGenerator) {
			if (randomGenerator != null) Interlocked.Exchange(ref ProbabilityDistributions.randomGenerator, randomGenerator);
		}
		/// <summary>Sets comparison mode to EXACT.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.BinaryRelations"/>
		public static void setExactComparison() {
			BinaryRelations.setExactComparison();
		}
		/// <summary>Sets comparison mode to EPSILON.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.BinaryRelations"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setEpsilon(double)"/>
		public static void setEpsilonComparison() {
			BinaryRelations.setEpsilonComparison();
		}
		/// <summary>Sets epsilon value used in the EPSILON comparison mode and
		/// the almost integer rounding mode.</summary>
		/// <param name="epsilon">Epsilon value (grater than 0).</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setEpsilonComparison()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.enableAlmostIntRounding()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.BinaryRelations"/>
		public static void setEpsilon(double epsilon) {
			BinaryRelations.setEpsilon(epsilon);
		}
		/// <summary>Sets default epsilon value.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setEpsilonComparison()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.enableAlmostIntRounding()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.BinaryRelations.DEFAULT_COMPARISON_EPSILON"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.BinaryRelations"/>
		public static void setDefaultEpsilon() {
			BinaryRelations.setDefaultEpsilon();
		}
		/// <summary>Returns current epsilon value.</summary>
		/// <returns>Returns current epsilon value.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setEpsilonComparison()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.enableAlmostIntRounding()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.BinaryRelations"/>
		public static double getEpsilon() {
			return BinaryRelations.getEpsilon();
		}
		/// <summary>Checks if epsilon comparison mode is active;</summary>
		/// <returns>True if epsilon mode is active, otherwise returns false.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setEpsilonComparison()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setExactComparison()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.enableAlmostIntRounding()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.BinaryRelations"/>
		public static bool checkIfEpsilonMode() {
			return BinaryRelations.checkIfEpsilonMode();
		}
		/// <summary>Checks if exact comparison mode is active;</summary>
		/// <returns>True if exact mode is active, otherwise returns false.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setEpsilonComparison()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setExactComparison()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.BinaryRelations"/>
		public static bool checkIfExactMode() {
			return BinaryRelations.checkIfExactMode();
		}
		/// <summary>Enables ULP rounding.
		/// Double floating-point precision arithmetic causes
		/// rounding problems, i.e. 0.1 + 0.1 + 0.1 is slightly different from 0.3,
		/// additionally doubles are having a lot of advantages
		/// providing flexible number representation regardless of
		/// number size. mXparser is fully based on double numbers
		/// and that is why is providing intelligent ULP rounding
		/// to minimize misleading results. By default, this option is
		/// enabled resulting in automatic rounding only in some cases.
		/// Using this mode 0.1 + 0.1 + 0.1 = 0.3</summary>
		public static void enableUlpRounding() {
			ulpRounding = true;
		}
		/// <summary>Disables ULP rounding.
		/// Double floating-point precision arithmetic causes
		/// rounding problems, i.e. 0.1 + 0.1 + 0.1 is slightly different from 0.3,
		/// additionally doubles are having a lot of advantages
		/// providing flexible number representation regardless of
		/// number size. mXparser is fully based on double numbers
		/// and that is why is providing intelligent ULP rounding
		/// to minimize misleading results. By default this option is
		/// enabled resulting in automatic rounding only in some cases.
		/// Disabling this mode 0.1 + 0.1 + 0.1 will be slightly different from 0.3.</summary>
		public static void disableUlpRounding() {
			ulpRounding = false;
		}
		/// <summary>Enables / disables ULP rounding.
		/// Double floating-point precision arithmetic causes
		/// rounding problems, i.e. 0.1 + 0.1 + 0.1 is slightly different from 0.3,
		/// additionally doubles are having a lot of advantages
		/// providing flexible number representation regardless of
		/// number size. mXparser is fully based on double numbers
		/// and that is why is providing intelligent ULP rounding
		/// to minimize misleading results. By default this option is
		/// enabled resulting in automatic rounding only in some cases.
		/// Disabling this mode 0.1 + 0.1 + 0.1 will be slightly different from 0.3.</summary>
		/// <param name="ulpRoundingState">True to enable, false to disable</param>
		public static void setUlpRounding(bool ulpRoundingState) {
			ulpRounding = ulpRoundingState;
		}
		/// <summary>Double floating-point precision arithmetic causes
		/// rounding problems, i.e. 0.1 + 0.1 + 0.1 is slightly different from 0.3,
		/// additionally doubles are having a lot of advantages
		/// providing flexible number representation regardless of
		/// number size. mXparser is fully based on double numbers
		/// and that is why is providing intelligent ULP rounding
		/// to minimize misleading results. By default this option is
		/// enabled resulting in automatic rounding only in some cases.
		/// Using this mode 0.1 + 0.1 + 0.1 = 0.3</summary>
		/// <returns>True if ULP rounding is enabled, otherwise false.</returns>
		public static bool checkIfUlpRounding() {
			return ulpRounding;
		}
		/// <summary>Enables canonical rounding.
		/// Double floating-point precision arithmetic causes
		/// rounding problems, i.e. 0.1 + 0.1 + 0.1 is slightly different from 0.3,
		/// additionally doubles are having a lot of advantages
		/// providing flexible number representation regardless of
		/// number size. mXparser is fully based on double numbers
		/// and that is why is providing intelligent canonical rounding
		/// to minimize misleading results. By default, this option is
		/// enabled resulting in automatic rounding only in some cases.
		/// Using this mode 2.5 - 2.2 = 0.3</summary>
		public static void enableCanonicalRounding() {
			canonicalRounding = true;
		}
		/// <summary>Disables canonical rounding.
		/// Double floating-point precision arithmetic causes
		/// rounding problems, i.e. 0.1 + 0.1 + 0.1 is slightly different from 0.3,
		/// additionally doubles are having a lot of advantages
		/// providing flexible number representation regardless of
		/// number size. mXparser is fully based on double numbers
		/// and that is why is providing intelligent canonical rounding
		/// to minimize misleading results. By default, this option is
		/// enabled resulting in automatic rounding only in some cases.
		/// Using this mode 2.5 - 2.2 = 0.3</summary>
		public static void disableCanonicalRounding() {
			canonicalRounding = false;
		}
		/// <summary>Enables / disables canonical rounding.
		/// Double floating-point precision arithmetic causes
		/// rounding problems, i.e. 0.1 + 0.1 + 0.1 is slightly different from 0.3,
		/// additionally doubles are having a lot of advantages
		/// providing flexible number representation regardless of
		/// number size. mXparser is fully based on double numbers
		/// and that is why is providing intelligent ULP rounding
		/// to minimize misleading results. By default, this option is
		/// enabled resulting in automatic rounding only in some cases.
		/// Disabling this mode 0.1 + 0.1 + 0.1 will be slightly different from 0.3.</summary>
		/// <param name="canonicalRoundingState">True to enable, false to disable</param>
		public static void setCanonicalRounding(bool canonicalRoundingState) {
			canonicalRounding = canonicalRoundingState;
		}
		/// <summary>Double floating-point precision arithmetic causes
		/// rounding problems, i.e. 0.1 + 0.1 + 0.1 is slightly different from 0.3,
		/// additionally doubles are having a lot of advantages
		/// providing flexible number representation regardless of
		/// number size. mXparser is fully based on double numbers
		/// and that is why is providing intelligent canonical rounding
		/// to minimize misleading results. By default, this option is
		/// enabled resulting in automatic rounding only in some cases.
		/// Using this mode 2.5 - 2.2 = 0.3</summary>
		/// <returns>True if Canonical rounding is enabled, otherwise false.</returns>
		public static bool checkIfCanonicalRounding() {
			return canonicalRounding;
		}
		/// <summary>Enables almost integer rounding option causing
		/// rounding final calculation result to precise integer
		/// if and only if result is very close to integer.
		/// Very close condition depends on epsilon.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setEpsilon(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.getEpsilon()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.calculate()"/>
		public static void enableAlmostIntRounding() {
			almostIntRounding = true;
		}
		/// <summary>Disables almost integer rounding option causing
		/// rounding final calculation result to precise integer
		/// if and only if result is very close to integer.
		/// Very close condition depends on epsilon.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setEpsilon(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.getEpsilon()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.calculate()"/>
		public static void disableAlmostIntRounding() {
			almostIntRounding = false;
		}
		/// <summary>Enables / disables almost integer rounding option causing
		/// rounding final calculation result to precise integer
		/// if and only if result is very close to integer.
		/// Very close condition depends on epsilon.</summary>
		/// <param name="almostIntRoundingState">True to enable, false to disable</param>
		public static void setAlmostIntRounding(bool almostIntRoundingState) {
			almostIntRounding = almostIntRoundingState;
		}
		/// <summary>Returns state of almost integer rounding option causing
		/// rounding final calculation result to precise integer
		/// if and only if result is very close to integer.
		/// Very close condition depends on epsilon.</summary>
		/// <returns>true if option enabled, false otherwise</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.setEpsilon(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.getEpsilon()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.calculate()"/>
		public static bool checkIfAlmostIntRounding() {
			return almostIntRounding;
		}
		/// <summary>Enables special case recognition options, e.g. tan(pi/2) = NaN.
		/// Default behaviour is 'enableSpecialCases'.</summary>
		public static void enableSpecialCases() {
			SpecialValue.specialCasesDisabled = false;
		}
		/// <summary>Disables special case recognition options, e.g. tan(pi/2) will return value
		/// according to the standard math library implementation.
		/// Default behaviour is 'enableSpecialCases'.</summary>
		public static void disableSpecialCases() {
			SpecialValue.specialCasesDisabled = true;
		}
		/// <summary>Enables special case recognition options, e.g. tan(pi/2) = NaN or
		/// disables special case recognition options, e.g. tan(pi/2) will return value
		/// according to the standard math library implementation.
		/// Default behaviour is 'enableSpecialCases'.</summary>
		/// <param name="specialCasesState">true to enable, false to disable.</param>
		public static void setSpecialCases(bool specialCasesState) {
			SpecialValue.specialCasesDisabled = !specialCasesState;
		}
		/// <summary>Checks if special case recognition is enabled.</summary>
		/// <returns>true in case if special case recognition is enabled, otherwise false.</returns>
		public static bool checkIfSpecialCases() {
			return !SpecialValue.specialCasesDisabled;
		}
		/// <summary>Internal limit to avoid infinite loops while calculating
		/// expression defined in the way shown by below examples.
		///
		/// Argument x = new Argument("x = 2*y");
		/// Argument y = new Argument("y = 2*x");
		/// x.addDefinitions(y);
		/// y.addDefinitions(x);
		///
		/// Function f = new Function("f(x) = 2*g(x)");
		/// Function g = new Function("g(x) = 2*f(x)");
		/// f.addDefinitions(g);
		/// g.addDefinitions(f);</summary>
		/// <param name="maxAllowedRecursionDepth">Maximum number of allowed recursion calls</param>
		public static void setMaxAllowedRecursionDepth(int maxAllowedRecursionDepth) {
			if (maxAllowedRecursionDepth < 1 || maxAllowedRecursionDepth > int.MaxValue - 2) return;
			MAX_RECURSION_CALLS = maxAllowedRecursionDepth;
			Argument.refreshMaxAllowedRecursionDepth();
		}
		/// <summary>Internal default limit to avoid infinite loops while calculating
		/// expression defined in the way shown by below examples.
		///
		/// Argument x = new Argument("x = 2*y");
		/// Argument y = new Argument("y = 2*x");
		/// x.addDefinitions(y);
		/// y.addDefinitions(x);
		///
		/// Function f = new Function("f(x) = 2*g(x)");
		/// Function g = new Function("g(x) = 2*f(x)");
		/// f.addDefinitions(g);
		/// g.addDefinitions(f);</summary>
		public static void setDefaultMaxAllowedRecursionDepth() {
			MAX_RECURSION_CALLS = DEFAULT_MAX_RECURSION_CALLS;
			Argument.refreshMaxAllowedRecursionDepth();
		}
		/// <summary>Internal limit to avoid infinite loops while calculating
		/// expression defined in the way shown by below examples.
		///
		/// Argument x = new Argument("x = 2*y");
		/// Argument y = new Argument("y = 2*x");
		/// x.addDefinitions(y);
		/// y.addDefinitions(x);
		///
		/// Function f = new Function("f(x) = 2*g(x)");
		/// Function g = new Function("g(x) = 2*f(x)");
		/// f.addDefinitions(g);
		/// g.addDefinitions(f);
		///
		/// Currently, does not affect properly defined recursive mode.</summary>
		/// <returns>Max allowed recursion calls</returns>
		public static int getMaxAllowedRecursionDepth() {
			return MAX_RECURSION_CALLS;
		}
		/// <summary>Sets the maximum number of simultaneously active expression evaluations in one operation.
		/// A calculation captures the setting at entry. Choose a limit suitable for the stacks of the threads that perform calculations.</summary>
		/// <param name="maxAllowedEvaluationDepth">Positive maximum depth. Other values have no effect.</param>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static void setMaxAllowedEvaluationDepth(int maxAllowedEvaluationDepth) {
			if (maxAllowedEvaluationDepth < 1) return;
			MAX_EVALUATION_DEPTH = maxAllowedEvaluationDepth;
		}
		/// <summary>Restores the default maximum evaluation depth (256).</summary>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static void setDefaultMaxAllowedEvaluationDepth() {
			MAX_EVALUATION_DEPTH = DEFAULT_MAX_EVALUATION_DEPTH;
		}
		/// <summary>Returns the maximum number of simultaneously active expression evaluations.</summary>
		/// <returns>Maximum evaluation depth.</returns>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static int getMaxAllowedEvaluationDepth() {
			return MAX_EVALUATION_DEPTH;
		}
		/// <summary>Sets the work units available to an evaluation operation and its nested calculations.
		/// Work units account for evaluation steps and numerical work. The setting is captured when the operation begins.</summary>
		/// <param name="maxAllowedEvaluationWork">Maximum work units, or zero to disable the work limit. Negative values have no effect.</param>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static void setMaxAllowedEvaluationWork(int maxAllowedEvaluationWork) {
			if (maxAllowedEvaluationWork < 0) return;
			MAX_EVALUATION_WORK = maxAllowedEvaluationWork;
		}
		/// <summary>Restores the default evaluation allowance (600,000,000 work units).</summary>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static void setDefaultMaxAllowedEvaluationWork() {
			MAX_EVALUATION_WORK = DEFAULT_MAX_EVALUATION_WORK;
		}
		/// <summary>Returns the maximum amount of evaluation work allowed in one operation.</summary>
		/// <returns>Maximum work units, or zero if the work limit is disabled.</returns>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static int getMaxAllowedEvaluationWork() {
			return MAX_EVALUATION_WORK;
		}
		/// <summary>Sets the maximum nesting depth checked before validating expression syntax.
		/// Opening parentheses inside bracketed unit names also count toward this limit.</summary>
		/// <param name="maxAllowedSyntaxNestingDepth">Depth from 1 to 256, inclusive.
		/// Values outside this range have no effect.</param>
		public static void setMaxAllowedSyntaxNestingDepth(int maxAllowedSyntaxNestingDepth) {
			lock (syntaxOptionsLock) {
				if (maxAllowedSyntaxNestingDepth < 1 || maxAllowedSyntaxNestingDepth > DEFAULT_MAX_SYNTAX_NESTING_DEPTH
						|| MAX_SYNTAX_NESTING_DEPTH == maxAllowedSyntaxNestingDepth) return;
				MAX_SYNTAX_NESTING_DEPTH = maxAllowedSyntaxNestingDepth;
				incrementOptionsChangesetNumber();
			}
		}
		/// <summary>Restores the default expression syntax nesting depth limit (256).</summary>
		public static void setDefaultMaxAllowedSyntaxNestingDepth() {
			setMaxAllowedSyntaxNestingDepth(DEFAULT_MAX_SYNTAX_NESTING_DEPTH);
		}
		/// <summary>Returns the maximum nesting depth used for expression syntax validation.</summary>
		/// <returns>Maximum syntax nesting depth</returns>
		public static int getMaxAllowedSyntaxNestingDepth() {
			return MAX_SYNTAX_NESTING_DEPTH;
		}
		/// <summary>Sets the maximum depth of recursive syntax validation of user definitions.
		/// Already validated definitions can be reused without descending into them.</summary>
		/// <param name="maxAllowedSyntaxDependencyDepth">Depth from 1 to 256, inclusive.
		/// Values outside this range have no effect.</param>
		public static void setMaxAllowedSyntaxDependencyDepth(int maxAllowedSyntaxDependencyDepth) {
			lock (syntaxOptionsLock) {
				if (maxAllowedSyntaxDependencyDepth < 1 || maxAllowedSyntaxDependencyDepth > DEFAULT_MAX_SYNTAX_DEPENDENCY_DEPTH
						|| MAX_SYNTAX_DEPENDENCY_DEPTH == maxAllowedSyntaxDependencyDepth) return;
				MAX_SYNTAX_DEPENDENCY_DEPTH = maxAllowedSyntaxDependencyDepth;
				incrementOptionsChangesetNumber();
			}
		}
		/// <summary>Restores the default syntax dependency depth limit (256).</summary>
		public static void setDefaultMaxAllowedSyntaxDependencyDepth() {
			setMaxAllowedSyntaxDependencyDepth(DEFAULT_MAX_SYNTAX_DEPENDENCY_DEPTH);
		}
		/// <summary>Returns the maximum depth of recursive syntax validation of user definitions.</summary>
		/// <returns>Maximum syntax dependency depth</returns>
		public static int getMaxAllowedSyntaxDependencyDepth() {
			return MAX_SYNTAX_DEPENDENCY_DEPTH;
		}
		/// <summary>Bounds consecutive recursive calls when invalidating related expressions or cloning
		/// definition graphs. Invalidation resumes after releasing the call stack. Thread-safe
		/// cloning throws if more fresh clone nodes would be active at once.</summary>
		/// <param name="maxAllowedDefinitionRecursionDepth">Depth from 1 to 128, inclusive.
		/// Values outside this range have no effect.</param>
		public static void setMaxAllowedDefinitionRecursionDepth(int maxAllowedDefinitionRecursionDepth) {
			if (maxAllowedDefinitionRecursionDepth < 1 || maxAllowedDefinitionRecursionDepth > DEFAULT_MAX_DEFINITION_RECURSION_DEPTH)
				return;
			MAX_DEFINITION_RECURSION_DEPTH = maxAllowedDefinitionRecursionDepth;
		}
		/// <summary>Restores the default definition recursion depth limit (128).</summary>
		public static void setDefaultMaxAllowedDefinitionRecursionDepth() {
			setMaxAllowedDefinitionRecursionDepth(DEFAULT_MAX_DEFINITION_RECURSION_DEPTH);
		}
		/// <summary>Returns the maximum recursive definition traversal depth.</summary>
		/// <returns>Maximum definition recursion depth</returns>
		public static int getMaxAllowedDefinitionRecursionDepth() {
			return MAX_DEFINITION_RECURSION_DEPTH;
		}
		/// <summary>Sets the size of the reusable buffer for short expressions during syntax validation.
		/// This option only affects buffer selection.</summary>
		/// <param name="shortSyntaxBufferSize">Size from 1 to 4096, inclusive, including one slot for EOF.
		/// Values outside this range have no effect.</param>
		public static void setShortSyntaxBufferSize(int shortSyntaxBufferSize) {
			if (shortSyntaxBufferSize < 1 || shortSyntaxBufferSize > MAX_SHORT_SYNTAX_BUFFER_SIZE) return;
			SHORT_SYNTAX_BUFFER_SIZE = shortSyntaxBufferSize;
		}
		/// <summary>Restores the default short syntax buffer size (256).</summary>
		public static void setDefaultShortSyntaxBufferSize() {
			setShortSyntaxBufferSize(DEFAULT_SHORT_SYNTAX_BUFFER_SIZE);
		}
		/// <summary>Returns the size of the reusable short expression syntax buffer.</summary>
		/// <returns>Buffer size including one slot for EOF</returns>
		public static int getShortSyntaxBufferSize() {
			return SHORT_SYNTAX_BUFFER_SIZE;
		}
		/// <summary>Sets the maximum number of values in one collected sample array.</summary>
		/// <param name="maxAllowedFunctionValuesSamples">Maximum sample count, or zero to disable this limit.
		/// Negative values have no effect.</param>
		public static void setMaxAllowedFunctionValuesSamples(int maxAllowedFunctionValuesSamples) {
			if (maxAllowedFunctionValuesSamples < 0) return;
			MAX_FUNCTION_VALUES_SAMPLES = maxAllowedFunctionValuesSamples;
		}
		/// <summary>Restores the default maximum sample count (1000000).</summary>
		public static void setDefaultMaxAllowedFunctionValuesSamples() {
			MAX_FUNCTION_VALUES_SAMPLES = DEFAULT_MAX_FUNCTION_VALUES_SAMPLES;
		}
		/// <summary>Returns the current sample count limit, or zero if disabled.</summary>
		public static int getMaxAllowedFunctionValuesSamples() {
			return MAX_FUNCTION_VALUES_SAMPLES;
		}
		/// <summary>Sets the maximum list size for automatic memoization in <see cref="RecursiveArgument"/>.
		/// Existing positions can be reused, and explicit base cases can still grow the list.</summary>
		/// <param name="maxAllowedAutomaticBaseValues">Maximum automatic list size, or zero to disable this limit.
		/// Negative values have no effect.</param>
		public static void setMaxAllowedAutomaticBaseValues(int maxAllowedAutomaticBaseValues) {
			if (maxAllowedAutomaticBaseValues < 0) return;
			MAX_AUTOMATIC_BASE_VALUES = maxAllowedAutomaticBaseValues;
		}
		/// <summary>Restores the default automatic memoization limit (65536).</summary>
		public static void setDefaultMaxAllowedAutomaticBaseValues() {
			MAX_AUTOMATIC_BASE_VALUES = DEFAULT_MAX_AUTOMATIC_BASE_VALUES;
		}
		/// <summary>Returns the current automatic memoization limit, or zero if disabled.</summary>
		public static int getMaxAllowedAutomaticBaseValues() {
			return MAX_AUTOMATIC_BASE_VALUES;
		}
		/// <summary>Sets the maximum length of newly built expression diagnostic messages.</summary>
		/// <param name="maxAllowedErrorMessageLength">Maximum length, or zero to disable this limit.
		/// Negative values have no effect.</param>
		public static void setMaxAllowedErrorMessageLength(int maxAllowedErrorMessageLength) {
			if (maxAllowedErrorMessageLength < 0) return;
			ERROR_MESSAGE_MAXIMUM_LENGTH = maxAllowedErrorMessageLength;
		}
		/// <summary>Restores the default diagnostic message length limit (10000).</summary>
		public static void setDefaultMaxAllowedErrorMessageLength() {
			ERROR_MESSAGE_MAXIMUM_LENGTH = DEFAULT_ERROR_MESSAGE_MAXIMUM_LENGTH;
		}
		/// <summary>Returns the current diagnostic message length limit, or zero if disabled.</summary>
		public static int getMaxAllowedErrorMessageLength() {
			return ERROR_MESSAGE_MAXIMUM_LENGTH;
		}
		/// <summary>Set mXparser to operate in radians mode for
		/// trigonometric functions</summary>
		public static void setRadiansMode() {
			degreesMode = false;
		}
		/// <summary>Set mXparser to operate in degrees mode for
		/// trigonometric functions</summary>
		public static void setDegreesMode() {
			degreesMode = true;
		}
		/// <summary>Checks whether mXparser operates in radians mode for
		/// trigonometric functions.</summary>
		/// <returns>true - if radians mode, false - otherwise</returns>
		public static bool checkIfRadiansMode() {
			return !degreesMode;
		}
		/// <summary>Checks whether mXparser operates in degrees mode for
		/// trigonometric functions.</summary>
		/// <returns>true - if degrees mode, false - otherwise</returns>
		public static bool checkIfDegreesMode() {
			return degreesMode;
		}
		/// <summary>Sets implied multiplication</summary>
		public static void enableImpliedMultiplicationMode() {
			lock (HELP_LOCK) {
				impliedMultiplicationMode = true;
				HELP_EXPRESSION.enableImpliedMultiplicationMode();
			}
		}
		/// <summary>Disables implied multiplication</summary>
		public static void disableImpliedMultiplicationMode() {
			lock (HELP_LOCK) {
				impliedMultiplicationMode = false;
				HELP_EXPRESSION.disableImpliedMultiplicationMode();
			}
		}
		/// <summary>Gets implied multiplication status</summary>
		/// <returns>true if implied multiplication is enabled,
		///             otherwise returns false.</returns>
		public static bool checkIfImpliedMultiplicationMode() {
			return impliedMultiplicationMode;
		}
		/// <summary>Enables unicode built-in parser keywords, this flag
		/// informs the parser that built-in unicode keywords
		/// are supported and will be recognized as functions or
		/// operators.</summary>
		public static void enableUnicodeBuiltinKeyWordsMode() {
			lock (HELP_LOCK) {
				unicodeKeyWordsEnabled = true;
				HELP_EXPRESSION.enableUnicodeBuiltinKeyWordsMode();
			}
		}
		/// <summary>Disables unicode built-in parser keywords, this flag
		/// informs the parser that built-in unicode keywords
		/// are not supported and will not be recognized as functions or
		/// operators.</summary>
		public static void disableUnicodeBuiltinKeyWordsMode() {
			lock (HELP_LOCK) {
				unicodeKeyWordsEnabled = false;
				HELP_EXPRESSION.disableUnicodeBuiltinKeyWordsMode();
			}
		}
		/// <summary>Gets unicode built-in parser keywords mode</summary>
		/// <returns>true if unicode built-in parser keywords is enabled,
		///             otherwise returns false.</returns>
		public static bool checkIfUnicodeBuiltinKeyWordsMode() {
			return unicodeKeyWordsEnabled;
		}
		/// <summary>Enables attempt to fix the expression String.
		/// For example, situations such as:
		/// "++" change to "+",
		/// "+-" changed to "-"
		/// "-+" changed to "-"
		/// "--" changed to "+"</summary>
		public static void enableAttemptToFixExpStrMode() {
			attemptToFixExpStrEnabled = true;
		}
		/// <summary>Disables attempt to fix the expression String.
		/// For example, situations such as:
		/// "++" change to "+",
		/// "+-" changed to "-"
		/// "-+" changed to "-"
		/// "--" changed to "+"</summary>
		public static void disableAttemptToFixExpStrMode() {
			attemptToFixExpStrEnabled = false;
		}
		/// <summary>Gets attempt to fix expression string mode</summary>
		/// <returns>true attempt to fix expression string mode is enabled,
		///             otherwise returns false.</returns>
		public static bool checkIfAttemptToFixExpStrMode() {
			return attemptToFixExpStrEnabled;
		}
		/// <summary>Option that enables selection of best matching language based on the current OS locale.
		/// Supported languages: English, Arabic, Czech, Dutch, French, German, Indonesian, Italian, Japanese, Korean, Polish, Portuguese, Russian, Spanish, Turkish, Ukrainian, Vietnamese, Simplified Chinese, Traditional Chinese.
		/// If OS language is not supported, then English is selected.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringModel"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources.bestMatchingLanguage()"/>
		public static void enableSelectBestMatchingLanguage() {
			selectBestMatchingLanguage = true;
			StringModel.setDefaultStringResources();
		}
		/// <summary>Disables mode of selection of best matching language based on the current OS locale.
		/// Returns to the English language.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringModel"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources.bestMatchingLanguage()"/>
		public static void disableSelectBestMatchingLanguage() {
			selectBestMatchingLanguage = false;
			StringModel.setDefaultEnglishStringResources();
		}
		/// <summary>Checks if mode of selection of best matching language based on the current OS locale is enabled.</summary>
		/// <returns>True if mode of selection of best matching language is enabled, otherwise false.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringModel"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources.bestMatchingLanguage()"/>
		public static bool checkIfSelectBestMatchingLanguage() {
			return selectBestMatchingLanguage;
		}
		/// <summary>Changes language to the one that best matches the provided language tag.
		/// Supported languages: English, Arabic, Czech, Dutch, French, German, Indonesian, Italian, Japanese, Korean, Polish, Portuguese, Russian, Spanish, Turkish, Ukrainian, Vietnamese, Simplified Chinese, Traditional Chinese.
		/// If language code does not belong to the supported language codes
		/// English language is selected.</summary>
		/// <param name="language">Supported language codes: en, ar, cs, nl, fr, de, id, in, it, ja, ko, pl, pt, ru, es, tr, uk, vi, zh, zh-Hans, zh-Hant.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringModel"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringModel.setStringResources(StringResources)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources.bestMatchingLanguage(string)"/>
		public static void changeLanguageTo(String language) {
			StringModel.setStringResources(StringResources.bestMatchingLanguage(language));
		}
		/// <summary>Changes language to the one that best matches provided language code in locale.
		/// Supported languages: English, Arabic, Czech, Dutch, French, German, Indonesian, Italian, Japanese, Korean, Polish, Portuguese, Russian, Spanish, Turkish, Ukrainian, Vietnamese, Simplified Chinese, Traditional Chinese.
		/// If language code does not belong to the supported language codes
		/// English language is selected.</summary>
		/// <param name="locale">Supported locale language codes: en, ar, cs, nl, fr, de, id, in, it, ja, ko, pl, pt, ru, es, tr, uk, vi, zh, zh-Hans, zh-Hant.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringModel"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringModel.setStringResources(StringResources)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources.bestMatchingLanguage(CultureInfo)"/>
		public static void changeLanguageTo(CultureInfo locale) {
			StringModel.setStringResources(StringResources.bestMatchingLanguage(locale));
		}
		/// <summary>Changes language to the one that best matches the current locale at the time of this call.
		/// The automatic language selection mode is unaffected.
		/// Supported languages: English, Arabic, Czech, Dutch, French, German, Indonesian, Italian, Japanese, Korean, Polish, Portuguese, Russian, Spanish, Turkish, Ukrainian, Vietnamese, Simplified Chinese, Traditional Chinese.
		/// If OS language is not supported, then English is selected.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringModel"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringModel.setStringResources(StringResources)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.StringResources.bestMatchingLanguage()"/>
		public static void changeLanguageToBestMatching() {
			StringModel.forceDefaultStringResources();
		}
		/// <summary>Sets initial search size for the toFraction method</summary>
		/// <param name="n">initial search size, has to be non-zero positive.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		public static void setToFractionInitSearchSize(long n) {
			NumberTheory.setToFractionInitSearchSize(n);
		}
		/// <summary>Gets initial search size used by the toFraction method</summary>
		/// <returns>initial search size used by the toFraction method</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		public static long getToFractionInitSearchSize() {
			return NumberTheory.getToFractionInitSearchSize();
		}
		/// <summary>Removes built-in tokens form the list of tokens recognized by the parsers.
		/// Procedure affects only tokens classified to built-in functions, built-in
		/// constants, built-in units, built-in random variables.</summary>
		/// <remarks>Each parse sees this update as part of a complete built-in token configuration.</remarks>
		/// <param name="tokens">List of tokens to remove.</param>
		public static void removeBuiltinTokens(params String[] tokens) {
			if (tokens == null) return;
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				List<String> tokensToRemove = new List<String>(current.tokensToRemove);
				foreach (String token in tokens)
					if (token != null)
						if (token.Length > 0)
							if (!tokensToRemove.Contains(token))
								tokensToRemove.Add(token);
				publishBuiltinTokensConfig(tokensToRemove.AsReadOnly(), current.tokensToModify, current.overrideBuiltinTokens);
			}
		}
		/// <summary>Un-marks tokens previously marked to be removed.</summary>
		/// <param name="tokens">List of tokens to un-mark.</param>
		public static void unremoveBuiltinTokens(params String[] tokens) {
			if (tokens == null) return;
			if (tokens.Length == 0) return;
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				if (current.tokensToRemove.Count == 0) return;
				List<String> tokensToRemove = new List<String>(current.tokensToRemove);
				foreach (String token in tokens)
					if (token != null)
						tokensToRemove.Remove(token);
				publishBuiltinTokensConfig(tokensToRemove.AsReadOnly(), current.tokensToModify, current.overrideBuiltinTokens);
			}
		}
		/// <summary>Un-marks all tokens previously marked to be removed.</summary>
		public static void unremoveAllBuiltinTokens() {
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				publishBuiltinTokensConfig(new List<String>().AsReadOnly(), current.tokensToModify, current.overrideBuiltinTokens);
			}
		}
		/// <summary>Returns current list of tokens marked to be removed.</summary>
		/// <returns>Current list of tokens marked to be removed</returns>
		public static String[] getBuiltinTokensToRemove() {
			ReadOnlyCollection<String> tokensToRemove = builtinTokensConfig.tokensToRemove;
			String[] tokensToRemoveArray = new String[tokensToRemove.Count];
			tokensToRemove.CopyTo(tokensToRemoveArray, 0);
			return tokensToRemoveArray;
		}
		/// <summary>Method to change definition of built-in token - more precisely
		/// using this method allows to modify token string recognized by the parser
		/// (i.e. sin(x) to sinus(x)).
		/// Procedure affects only tokens classified to built-in functions, built-in
		/// constants, built-in units, built-in random variables.</summary>
		/// <remarks>Each parse sees this update as part of a complete built-in token configuration.</remarks>
		/// <param name="currentToken">Current token name</param>
		/// <param name="newToken">New token name</param>
		public static void modifyBuiltinToken(String currentToken, String newToken) {
			modifyBuiltinToken(currentToken, newToken, null);
		}
		/// <summary>Method to change definition of built-in token - more precisely
		/// using this method allows to modify token string recognized by the parser
		/// (i.e. sin(x) to sinus(x)).
		/// Procedure affects only tokens classified to built-in functions, built-in
		/// constants, built-in units, built-in random variables.</summary>
		/// <param name="currentToken">Current token name</param>
		/// <param name="newToken">New token name</param>
		/// <param name="newTokenDescription">New token description (if null the previous one will be used)</param>
		public static void modifyBuiltinToken(String currentToken, String newToken, String newTokenDescription) {
			if (currentToken == null) return;
			if (currentToken.Length == 0) return;
			if (newToken == null) return;
			if (newToken.Length == 0) return;
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				foreach (TokenModification tm in current.tokensToModify)
					if (tm.currentToken.Equals(currentToken)) return;
				List<TokenModification> tokensToModify = new List<TokenModification>(current.tokensToModify);
				TokenModification tma = new TokenModification(currentToken, newToken, newTokenDescription);
				tokensToModify.Add(tma);
				publishBuiltinTokensConfig(current.tokensToRemove, tokensToModify.AsReadOnly(), current.overrideBuiltinTokens);
			}
		}
		/// <summary>Un-marks tokens previously marked to be modified.</summary>
		/// <param name="currentOrNewTokens">List of tokens to be un-marked (current or modified).</param>
		public static void unmodifyBuiltinTokens(params String[] currentOrNewTokens) {
			if (currentOrNewTokens == null) return;
			if (currentOrNewTokens.Length == 0) return;
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				if (current.tokensToModify.Count == 0) return;
				List<TokenModification> toRemove = new List<TokenModification>();
				foreach (String token in currentOrNewTokens)
					if (token != null)
						if (token.Length > 0) {
							foreach (TokenModification tm in current.tokensToModify)
								if ((token.Equals(tm.currentToken)) || (token.Equals(tm.newToken))) toRemove.Add(tm);
						}
				List<TokenModification> tokensToModify = new List<TokenModification>(current.tokensToModify);
				foreach (TokenModification tm in toRemove)
					tokensToModify.Remove(tm);
				publishBuiltinTokensConfig(current.tokensToRemove, tokensToModify.AsReadOnly(), current.overrideBuiltinTokens);
			}
		}
		/// <summary>Un-marks all tokens previously marked to be modified.</summary>
		public static void unmodifyAllBuiltinTokens() {
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				publishBuiltinTokensConfig(current.tokensToRemove, new List<TokenModification>().AsReadOnly(), current.overrideBuiltinTokens);
			}
		}
		/// <summary>Return details on tokens marked to be modified.</summary>
		/// <returns>String[i][0] - current token, String[i][1] - new token,
		///                        String[i][2] - new token description.</returns>
		public static String[,] getBuiltinTokensToModify() {
			ReadOnlyCollection<TokenModification> tokensToModify = builtinTokensConfig.tokensToModify;
			int tokensNum = tokensToModify.Count;
			String[,] tokensToModifyArray = new String[tokensNum, 3];
			for (int i = 0; i < tokensNum; i++) {
				TokenModification tm = tokensToModify[i];
				tokensToModifyArray[i, 0] = tm.currentToken;
				tokensToModifyArray[i, 1] = tm.newToken;
				tokensToModifyArray[i, 2] = tm.newTokenDescription;
			}
			return tokensToModifyArray;
		}
		/// <summary>Sets mXparser to override built-in tokens
		/// by user defined tokens.</summary>
		public static void setToOverrideBuiltinTokens() {
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				publishBuiltinTokensConfig(current.tokensToRemove, current.tokensToModify, true);
			}
		}
		/// <summary>Sets mXparser not to override built-in tokens
		/// by user defined tokens.</summary>
		public static void setNotToOverrideBuiltinTokens() {
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				publishBuiltinTokensConfig(current.tokensToRemove, current.tokensToModify, false);
			}
		}
		/// <summary>Checks whether mXparser is set to override built-in tokens.</summary>
		/// <returns>True if mXparser is set to override built-in tokens by
		///         user defined tokens, otherwise false.</returns>
		public static bool checkIfsetToOverrideBuiltinTokens() {
			return builtinTokensConfig.overrideBuiltinTokens;
		}
		/// <summary>Sets default mXparser options</summary>
		public static void setDefaultOptions() {
			enableUlpRounding();
			enableCanonicalRounding();
			enableAlmostIntRounding();
			setDefaultMaxAllowedRecursionDepth();
			setDefaultMaxAllowedEvaluationDepth();
			setDefaultMaxAllowedEvaluationWork();
			setDefaultMaxAllowedFunctionValuesSamples();
			setDefaultMaxAllowedAutomaticBaseValues();
			setDefaultMaxAllowedErrorMessageLength();
			lock (syntaxOptionsLock) {
				MAX_SYNTAX_NESTING_DEPTH = DEFAULT_MAX_SYNTAX_NESTING_DEPTH;
				MAX_SYNTAX_DEPENDENCY_DEPTH = DEFAULT_MAX_SYNTAX_DEPENDENCY_DEPTH;
				MAX_DEFINITION_RECURSION_DEPTH = DEFAULT_MAX_DEFINITION_RECURSION_DEPTH;
				SHORT_SYNTAX_BUFFER_SIZE = DEFAULT_SHORT_SYNTAX_BUFFER_SIZE;
			}
			lock (builtinTokensLock) {
				BuiltinTokensConfig current = builtinTokensConfig;
				publishBuiltinTokensConfig(current.tokensToRemove, new List<TokenModification>().AsReadOnly(), false);
			}
			setRadiansMode();
			resetCancelCurrentCalculationFlag();
			setDefaultEpsilon();
			setEpsilonComparison();
			setToFractionInitSearchSize(NumberTheory.DEFAULT_TO_FRACTION_INIT_SEARCH_SIZE);
			enableImpliedMultiplicationMode();
			enableUnicodeBuiltinKeyWordsMode();
			enableAttemptToFixExpStrMode();
			enableSelectBestMatchingLanguage();
			enableSpecialCases();
			incrementOptionsChangesetNumber();
		}
		/// <summary>Returns token type description.</summary>
		/// <param name="tokenTypeId">Token type id</param>
		/// <returns>String representing token type description.</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.parsertokens.Token.getTokenTypeDescription(int)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use Token.getTokenTypeDescription(int) instead")]
		public static String getTokenTypeDescription(int tokenTypeId) {
			return Token.getTokenTypeDescription(tokenTypeId);
		}
		/// <summary>Converts integer number to hex string (plain text)</summary>
		/// <param name="number">Integer number</param>
		/// <returns>Hex string (i.e. FF23)</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.StringUtils.numberToHexString(int)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use StringUtils.numberToHexString(int) instead")]
		public static String numberToHexString(int number) {
			return StringUtils.numberToHexString(number);
		}
		/// <summary>Converts long number to hex string (plain text)</summary>
		/// <param name="number">Long number</param>
		/// <returns>Hex string (i.e. FF23)</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.StringUtils.numberToHexString(long)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use StringUtils.numberToHexString(long) instead")]
		public static String numberToHexString(long number) {
			return StringUtils.numberToHexString(number);
		}
		/// <summary>Converts (long)double number to hex string (plain text)</summary>
		/// <param name="number">Double number</param>
		/// <returns>Hex string (i.e. FF23)</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.StringUtils.numberToHexString(double)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use StringUtils.numberToHexString(double) instead")]
		public static String numberToHexString(double number) {
			return StringUtils.numberToHexString(number);
		}
		/// <summary>Converts hex string into ASCII string, where each letter is
		/// represented by two hex digits (byte) from the hex string.</summary>
		/// <param name="hexString">Hex string (i.e. 48656C6C6F)</param>
		/// <returns>ASCII string (i.e. '48656C6C6F' = 'Hello')</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.StringUtils.hexString2AsciiString(string)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use StringUtils.hexString2AsciiString(String)")]
		public static String hexString2AsciiString(String hexString) {
			return StringUtils.hexString2AsciiString(hexString);
		}
		/// <summary>Converts number into ASCII string, where each letter is
		/// represented by two hex digits (byte) from the hex representation
		/// of the original number</summary>
		/// <param name="number">Integer number (i.e. 310939249775 = '48656C6C6F')</param>
		/// <returns>ASCII string (i.e. '48656C6C6F' = 'Hello')</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.StringUtils.numberToAsciiString(int)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use StringUtils.numberToAsciiString(int) instead")]
		public static String numberToAsciiString(int number) {
			return StringUtils.numberToAsciiString(number);
		}
		/// <summary>Converts number into ASCII string, where each letter is
		/// represented by two hex digits (byte) from the hex representation
		/// of the original number</summary>
		/// <param name="number">Long number (i.e. 310939249775 = '48656C6C6F')</param>
		/// <returns>ASCII string (i.e. '48656C6C6F' = 'Hello')</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.StringUtils.numberToAsciiString(long)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use StringUtils.numberToAsciiString(long) instead")]
		public static String numberToAsciiString(long number) {
			return StringUtils.numberToAsciiString(number);
		}
		/// <summary>Converts (long)double number into ASCII string, where each letter is
		/// represented by two hex digits (byte) from the hex representation
		/// of the original number cast to long type.</summary>
		/// <param name="number">Double number (i.e. 310939249775 = '48656C6C6F')</param>
		/// <returns>ASCII string (i.e. '48656C6C6F' = 'Hello')</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.StringUtils.numberToAsciiString(double)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use StringUtils.numberToAsciiString(double) instead")]
		public static String numberToAsciiString(double number) {
			return StringUtils.numberToAsciiString(number);
		}
		/// <summary>Other base (base between 1 and 36) number literal conversion to decimal number.</summary>
		/// <param name="numberLiteral">Number literal in given numeral system with base between
		///                         1 and 36. Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7,
		///                         8:8, 9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F, 16:G, 17:H,
		///                         18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O, 25:P, 26:Q, 27:R,
		///                         28:S, 29:T, 30:U, 31:V, 32:W, 33:X, 34:Y, 35:Z</param>
		/// <param name="numeralSystemBase">Numeral system base, between 1 and 36</param>
		/// <returns>Decimal number after conversion. If conversion was not
		///                         possible the Double.NaN is returned.</returns>
		public static double convOthBase2Decimal(String numberLiteral, int numeralSystemBase) {
			return NumberTheory.convOthBase2Decimal(numberLiteral, numeralSystemBase);
		}
		/// <summary>Other base (base between 1 and 36) number literal conversion to decimal number.
		/// Base specification included in number literal.
		///
		/// Examples: 2 for b2.1001 or b.1001, 1 for b1.111, 23 for b23.123afg
		/// 16 for b16.123acdf or h.123acdf.</summary>
		/// <param name="numberLiteral">Number literal string.
		///
		/// Base format: b1. b2. b. b3. b4. b5. b6. b7. b8. o. b9. b10. b11. b12.
		/// b13. b14. b15. b16. h. b17. b18. b19. b20. b21. b22. b23. b24. b25. b26.
		/// b27. b28. b29. b30. b31. b32. b33. b34. b35. b36.
		///
		/// Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8, 9:9, 10:A, 11:B, 12:C,
		/// 13:D, 14:E, 15:F, 16:G, 17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O, 25:P,
		/// 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W, 33:X, 34:Y, 35:Z</param>
		/// <returns>Decimal number after conversion. If conversion was not
		///             possible the Double.NaN is returned.</returns>
		public static double convOthBase2Decimal(String numberLiteral) {
			return NumberTheory.convOthBase2Decimal(numberLiteral);
		}
		/// <summary>Other base to decimal conversion.</summary>
		/// <param name="numeralSystemBase">Numeral system base has to be above 0.</param>
		/// <param name="digits">List of digits</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                            Double.NaN is returned.</returns>
		public static double convOthBase2Decimal(int numeralSystemBase, params int[] digits) {
			return NumberTheory.convOthBase2Decimal(numeralSystemBase, digits);
		}
		/// <summary>Other base to decimal conversion.</summary>
		/// <param name="numeralSystemBase">Numeral system base has to be above 0.</param>
		/// <param name="digits">List of digits</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                            Double.NaN is returned.</returns>
		public static double convOthBase2Decimal(double numeralSystemBase, params double[] digits) {
			return NumberTheory.convOthBase2Decimal(numeralSystemBase, digits);
		}
		/// <summary>Decimal number to other numeral system conversion with base
		/// between 1 and 36.</summary>
		/// <param name="decimalNumber">Decimal number</param>
		/// <param name="numeralSystemBase">Numeral system base between 1 and 36</param>
		/// <returns>Number literal representing decimal number in
		///                   given numeral system. Digits
		///                   0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8,
		///                   9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F, 16:G,
		///                   17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O,
		///                   25:P, 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W,
		///                   33:X, 34:Y, 35:Z. If conversion was not possible
		///                   the "NaN" string is returned.</returns>
		public static String convDecimal2OthBase(double decimalNumber, int numeralSystemBase) {
			return NumberTheory.convDecimal2OthBase(decimalNumber, numeralSystemBase);
		}
		/// <summary>Decimal number to other numeral system conversion with base
		/// between 1 and 36.</summary>
		/// <param name="decimalNumber">Decimal number</param>
		/// <param name="numeralSystemBase">Numeral system base between 1 and 36</param>
		/// <param name="format">If 1 then always bxx. is used, i.e. b1. or b16.
		///                   If 2 then for binary b. is used, for octal o. is used,
		///                   for hexadecimal h. is used, otherwise bxx. is used
		///                   where xx is the numeral system base specification.</param>
		/// <returns>Number literal representing decimal number in
		///                   given numeral system.
		///
		/// Base format: b1. b2. b. b3. b4. b5. b6. b7. b8. o. b9. b10. b11. b12.
		/// b13. b14. b15. b16. h. b17. b18. b19. b20. b21. b22. b23. b24. b25. b26.
		/// b27. b28. b29. b30. b31. b32. b33. b34. b35. b36.
		///
		/// Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8, 9:9, 10:A, 11:B, 12:C,
		/// 13:D, 14:E, 15:F, 16:G, 17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O, 25:P,
		/// 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W, 33:X, 34:Y, 35:Z
		///
		/// If conversion was not possible the "NaN" string is returned.</returns>
		public static String convDecimal2OthBase(double decimalNumber, int numeralSystemBase, int format) {
			return NumberTheory.convDecimal2OthBase(decimalNumber, numeralSystemBase, format);
		}
		/// <summary>Converts double value to its fraction representation.</summary>
		/// <param name="value">Value to be converted</param>
		/// <returns>Array representing fraction. Sign at index 0,
		/// numerator at index 1, denominator at index 2.
		/// If conversion is not possible then Double.NaN is
		/// assigned to all the fields.</returns>
		public static double[] toFraction(double value) {
			return NumberTheory.toFraction(value);
		}
		/// <summary>Converts double value to its mixed fraction representation.</summary>
		/// <param name="value">Value to be converted</param>
		/// <returns>Array representing fraction.
		/// Sign at index 0, whole number at index 1,
		/// numerator at index 2, denominator at index 3.
		/// If conversion is not possible then Double.NaN is
		/// assigned to both numerator and denominator.</returns>
		public static double[] toMixedFraction(double value) {
			return NumberTheory.toMixedFraction(value);
		}
		/// <summary>Converts array representing fraction to fraction string representation.</summary>
		/// <param name="fraction">Array representing fraction (including mix fractions)</param>
		/// <returns>String representation of fraction.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toMixedFraction(double)"/>
		public static String fractionToString(double[] fraction) {
			return NumberTheory.fractionToString(fraction);
		}
		/// <summary>Converts number to its fraction string representation.</summary>
		/// <param name="value">Given number</param>
		/// <returns>String representation of fraction.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.fractionToString(double[])"/>
		public static String toFractionString(double value) {
			return NumberTheory.toFractionString(value);
		}
		/// <summary>Converts number to its mixed fraction string representation.</summary>
		/// <param name="value">Given number</param>
		/// <returns>String representation of fraction.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toMixedFraction(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.fractionToString(double[])"/>
		public static String toMixedFractionString(double value) {
			return NumberTheory.toMixedFractionString(value);
		}
		internal static void clearConsoleOutput() {
#if NET35
			CONSOLE_OUTPUT.Remove(0, CONSOLE_OUTPUT.Length);
#else
			CONSOLE_OUTPUT.Clear();
#endif
		}
		private static void initConsoleOutput() {
			if (CONSOLE_ROW_NUMBER == 1 && CONSOLE_OUTPUT.Length == 0) {
				Console.Write(CONSOLE_PREFIX);
				clearConsoleOutput();
				CONSOLE_OUTPUT.Append(CONSOLE_OUTPUT_PREFIX);
			}
		}
		/// <summary>Prints object.toString to the Console + new line</summary>
		/// <param name="o">Object to print</param>
		public static void consolePrintln(Object o) {
			lock (CONSOLE_LOCK) {
				initConsoleOutput();
				Console.WriteLine(o);
				CONSOLE_ROW_NUMBER++;
				Console.Write(CONSOLE_PREFIX);
				CONSOLE_OUTPUT.Append(o);
				CONSOLE_OUTPUT.Append(StringInvariant.NEW_LINE);
				CONSOLE_OUTPUT.Append(CONSOLE_OUTPUT_PREFIX);
			}
		}
		/// <summary>Prints array of strings</summary>
		/// <param name="stringArray">array of strinfs</param>
		public static void consolePrintln(String[] stringArray) {
			if (stringArray == null) {
				consolePrintln("null");
				return;
			}
			foreach (String s in stringArray)
				consolePrintln(s);
		}
		/// <summary>Prints new line to the Console, no new line</summary>
		public static void consolePrintln() {
			lock (CONSOLE_LOCK) {
				initConsoleOutput();
				Console.WriteLine();
				CONSOLE_ROW_NUMBER++;
				Console.Write(CONSOLE_PREFIX);
				CONSOLE_OUTPUT.Append(StringInvariant.NEW_LINE);
				CONSOLE_OUTPUT.Append(CONSOLE_OUTPUT_PREFIX);
			}
		}
		/// <summary>Prints object.toString to the Console</summary>
		/// <param name="o">Object to print</param>
		public static void consolePrint(Object o) {
			lock (CONSOLE_LOCK) {
				initConsoleOutput();
				Console.Write(o);
				CONSOLE_OUTPUT.Append(o);
			}
		}
		/// <summary>Prints the current parser settings and .NET runtime version to the mXparser console.</summary>
		/// <param name="prefix">Text prepended to each settings line.</param>
		public static void consolePrintSettings(String prefix) {
			mXparser.consolePrintln(prefix + "mXparser.VERSION = " + mXparser.VERSION);
			mXparser.consolePrintln(prefix + "mXparser.BUIT_FOR = " + mXparser.BUIT_FOR);
			mXparser.consolePrintln(prefix + "Environment.Version = " + Environment.Version);
			mXparser.consolePrintln(prefix + "checkIfCanonicalRounding = " + mXparser.checkIfCanonicalRounding());
			mXparser.consolePrintln(prefix + "checkIfAlmostIntRounding = " + mXparser.checkIfAlmostIntRounding());
			mXparser.consolePrintln(prefix + "checkIfUlpRounding = " + mXparser.checkIfUlpRounding());
			mXparser.consolePrintln(prefix + "checkIfRadiansMode = " + mXparser.checkIfRadiansMode());
			mXparser.consolePrintln(prefix + "checkIfDegreesMode = " + mXparser.checkIfDegreesMode());
			mXparser.consolePrintln(prefix + "checkIfExactMode = " + mXparser.checkIfExactMode());
			mXparser.consolePrintln(prefix + "checkIfEpsilonMode = " + mXparser.checkIfEpsilonMode());
			mXparser.consolePrintln(prefix + "getEpsilon = " + mXparser.getEpsilon());
			mXparser.consolePrintln(prefix + "getMaxAllowedRecursionDepth = " + mXparser.getMaxAllowedRecursionDepth());
			mXparser.consolePrintln(prefix + "getMaxNumInPrimesCache = " + mXparser.getMaxNumInPrimesCache());
			mXparser.consolePrintln(prefix + "getToFractionInitSearchSize = " + mXparser.getToFractionInitSearchSize());
			mXparser.consolePrintln(prefix + "checkIfsetToOverrideBuiltinTokens = " + mXparser.checkIfsetToOverrideBuiltinTokens());
			mXparser.consolePrintln(prefix + "checkIfSelectBestMatchingLanguage = " + mXparser.checkIfSelectBestMatchingLanguage());
			mXparser.consolePrintln(prefix + "checkIfSpecialValues = " + mXparser.checkIfSpecialCases());
		}
		/// <summary>Prints the current parser settings and .NET runtime version without an additional prefix.</summary>
		public static void consolePrintSettings() {
			consolePrintSettings(StringInvariant.EMPTY);
		}
		/// <summary>Resets console output string, console output
		/// string is being built by consolePrintln(), consolePrint().</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.consolePrint(object)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.consolePrintln(object)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.consolePrintln()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetConsoleOutput()"/>
		public static void resetConsoleOutput() {
			lock (CONSOLE_LOCK) {
				clearConsoleOutput();
				CONSOLE_ROW_NUMBER = 1;
			}
		}
		/// <summary>Sets default console prefix.</summary>
		public static void setDefaultConsolePrefix() {
			lock (CONSOLE_LOCK) {
				CONSOLE_PREFIX = "[mXparser-v." + VERSION + "] ";
			}
		}
		/// <summary>Sets default console output string prefix.</summary>
		public static void setDefaultConsoleOutputPrefix() {
			lock (CONSOLE_LOCK) {
				CONSOLE_OUTPUT_PREFIX = "[mXparser-v." + VERSION + "] ";
			}
		}
		/// <summary>Sets console prefix.</summary>
		/// <param name="consolePrefix">String containing console prefix definition.</param>
		public static void setConsolePrefix(String consolePrefix) {
			lock (CONSOLE_LOCK) {
				CONSOLE_PREFIX = consolePrefix;
			}
		}
		/// <summary>Sets console output string prefix.</summary>
		/// <param name="consoleOutputPrefix">String containing console output prefix definition.</param>
		public static void setConsoleOutputPrefix(String consoleOutputPrefix) {
			lock (CONSOLE_LOCK) {
				CONSOLE_OUTPUT_PREFIX = consoleOutputPrefix;
			}
		}
		/// <summary>Returns console output string, console output string
		/// is being built by consolePrintln(), consolePrint().</summary>
		/// <returns>Console output string</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.consolePrint(object)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.consolePrintln(object)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.consolePrintln()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetConsoleOutput()"/>
		public static String getConsoleOutput() {
			lock (CONSOLE_LOCK) {
				return CONSOLE_OUTPUT.ToString();
			}
		}
		/// <summary>Returns detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value containing all the help.</returns>
		public static String getHelp() {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelp();
			}
		}
		/// <summary>Returns detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <returns>One string value containing all the help.</returns>
		public static String getHelp(String query) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelp(query);
			}
		}
		/// <summary>Returns detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="caption">If a non-standard caption is to be added, any string other than ""
		/// will replace the standard caption with the one specified by the user.</param>
		/// <returns>One string value containing all the help.</returns>
		public static String getHelp(bool addHeader, bool addCaption, String caption) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelp(addHeader, addCaption, caption);
			}
		}
		/// <summary>Returns detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="caption">If a non-standard caption is to be added, any string other than ""</param>
		/// <returns>One string value containing all the help.</returns>
		public static String getHelp(String query, bool addHeader, bool addCaption, String caption) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelp(query, addHeader, addCaption, caption);
			}
		}
		/// <summary>Returns (as CSV) detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value in CSV format containing all the help.</returns>
		public static String getHelpAsCsv() {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsCsv();
			}
		}
		/// <summary>Returns (as CSV) detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <returns>One string value in CSV format containing all the help.</returns>
		public static String getHelpAsCsv(String query) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsCsv(query);
			}
		}
		/// <summary>Returns (as CSV) detailed user help on the syntax of mathematical expressions.</summary>
		/// <param name="quote">Text qualifier.</param>
		/// <param name="delimiter">Delimiter.</param>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <returns>One string value in CSV format containing all the help.</returns>
		public static String getHelpAsCsv(String quote, String delimiter, bool addHeader) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsCsv(quote, delimiter, addHeader);
			}
		}
		/// <summary>Returns (as CSV) detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <param name="quote">Text qualifier.</param>
		/// <param name="delimiter">Delimiter.</param>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <returns>One string value in CSV format containing all the help.</returns>
		public static String getHelpAsCsv(String query, String quote, String delimiter, bool addHeader) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsCsv(query, quote, delimiter, addHeader);
			}
		}
		/// <summary>Returns (as HTML table) detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value containing all the help. String in HTML table format.</returns>
		public static String getHelpAsHtmlTable() {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsHtmlTable();
			}
		}
		/// <summary>Returns (as HTML table) detailed user help on the syntax of mathematical expressions.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <returns>One string value containing all the help. String in HTML table format.</returns>
		public static String getHelpAsHtmlTable(String query) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsHtmlTable(query);
			}
		}
		/// <summary>Returns (as HTML table) detailed user help on the syntax of mathematical expressions.</summary>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="addFigure">Indicator whether to add a FIGURE tag.</param>
		/// <param name="caption">If a non-standard caption is to be added, use any string other than "".</param>
		/// <param name="cssClass">If CSS class is to be added, use any string other than "".</param>
		/// <returns>One string value containing all the help. String in HTML table format.</returns>
		public static String getHelpAsHtmlTable(bool addHeader, bool addCaption, bool addFigure, String caption, String cssClass) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsHtmlTable(addHeader, addCaption, addFigure, caption, cssClass);
			}
		}
		/// <summary>Returns (as HTML table) detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="addFigure">Indicator whether to add a FIGURE tag.</param>
		/// <param name="caption">If a non-standard caption is to be added, use any string other than "".</param>
		/// <param name="cssClass">If CSS class is to be added, use any string other than "".</param>
		/// <returns>One string value containing all the help. String in HTML table format.</returns>
		public static String getHelpAsHtmlTable(String query, bool addHeader, bool addCaption, bool addFigure, String caption, String cssClass) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsHtmlTable(query, addHeader, addCaption, addFigure, caption, cssClass);
			}
		}
		/// <summary>Returns (as Markdown table) detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value containing all the help. String in Markdown table format.</returns>
		public static String getHelpAsMarkdownTable() {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsMarkdownTable();
			}
		}
		/// <summary>Returns (as Markdown table) detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <returns>One string value containing all the help. String in Markdown table format.</returns>
		public static String getHelpAsMarkdownTable(String query) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsMarkdownTable(query);
			}
		}
		/// <summary>Returns (as Markdown table) detailed user help on the syntax of mathematical expressions.</summary>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="caption">If a non-standard caption is to be added, use any string other than "".</param>
		/// <returns>One string value containing all the help. String in Markdown table format.</returns>
		public static String getHelpAsMarkdownTable(bool addHeader, bool addCaption, String caption) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsMarkdownTable(addHeader, addCaption, caption);
			}
		}
		/// <summary>Returns (as Markdown table) detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="caption">If a non-standard caption is to be added, use any string other than "".</param>
		/// <returns>One string value containing all the help. String in Markdown table format.</returns>
		public static String getHelpAsMarkdownTable(String query, bool addHeader, bool addCaption, String caption) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsMarkdownTable(query, addHeader, addCaption, caption);
			}
		}
		/// <summary>Returns (as Json) detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value containing all the help. String in Json format.</returns>
		public static String getHelpAsJson() {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsJson();
			}
		}
		/// <summary>Returns (as Json) detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <returns>One string value containing all the help. String in Json format.</returns>
		public static String getHelpAsJson(String query) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsJson(query);
			}
		}
		/// <summary>Returns (as Json) detailed user help on the syntax of mathematical expressions.</summary>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="caption">If a non-standard caption is to be added, use any string other than "".</param>
		/// <returns>One string value containing all the help. String in Json format.</returns>
		public static String getHelpAsJson(bool addCaption, String caption) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsJson(addCaption, caption);
			}
		}
		/// <summary>Returns (as Json) detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="caption">If a non-standard caption is to be added, use any string other than "".</param>
		/// <returns>One string value containing all the help. String in Json format.</returns>
		public static String getHelpAsJson(String query, bool addCaption, String caption) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getHelpAsJson(query, addCaption, caption);
			}
		}
		/// <summary>Prints all help content.</summary>
		public static void consolePrintHelp() {
			consolePrintln(getHelp());
		}
		/// <summary>Prints filtered help content. Allows simple and advanced searches.</summary>
		/// <param name="word">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		public static void consolePrintHelp(String word) {
			consolePrintln(getHelp(word));
		}
		/// <summary>Returns list of keywords known to the parser</summary>
		/// <returns>List of keywords known to the parser.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.KeyWord"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.KeyWord.wordTypeId"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.getHelp()"/>
		public static List<KeyWord> getKeyWords() {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getKeyWords();
			}
		}
		/// <summary>Returns list of keywords known to the parser. Allows simple and advanced searches.</summary>
		/// <param name="query">For a simple search, simply enter a word (e.g.: "sine").
		/// Advanced search is also possible, please use one of the tags below:
		/// "key=" - keyword (e.g.: "key=sin"), "desc=" - description (e.g.: "desc=trigonometric"),
		///  "syn=" - syntax (e.g.: "syn=sin"), "type=" - type (e.g.: "type=unit"),
		/// "since=" - since (e.g.: "since=4.1"), "typeid=" - please refer to parser tokens
		/// (e.g.: "typeid=3"), "keyid=" - please refer to parser tokens (e.g.: "keyid=1004").
		/// Only one tag can be used per search.</param>
		/// <returns>List of keywords known to the parser filter against query string.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.KeyWord"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.KeyWord.wordTypeId"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.getHelp(string)"/>
		public static List<KeyWord> getKeyWords(String query) {
			lock (HELP_LOCK) {
				return HELP_EXPRESSION.getKeyWords(query);
			}
		}
		/// <summary>Function used to introduce some compatibility
		/// between JAVA and C# while regexp matching.</summary>
		/// <param name="str">String</param>
		/// <param name="pattern">Pattern (regexp)</param>
		/// <returns>True if pattern matches entirely, False otherwise</returns>
		/// <remarks><para>Deprecated: Planned to be removed, use <see cref="org.mariuszgromada.math.mxparser.StringUtils.regexMatch(string,string)"/> instead</para></remarks>
		[Obsolete("Planned to be removed, use StringUtils.regexMatch(String, String) instead")]
		public static bool regexMatch(String str, String pattern){
			return StringUtils.regexMatch(str, pattern);
		}
		/// <summary>Prints tokens to the console.</summary>
		/// <param name="tokens">Tokens list.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.getCopyOfInitialTokens()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.Token"/>
		public static void consolePrintTokens(List<Token> tokens) {
			Expression.showTokens(tokens);
		}
		/// <summary>Prints tokens to the console.</summary>
		/// <param name="tokens">Tokens list.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.getCopyOfInitialTokens()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.Token"/>
		public static void consolePrint(List<Token> tokens) {
			mXparser.consolePrintTokens(tokens);
		}
		/// <summary>Prints tokens to the console.</summary>
		/// <param name="tokens">Tokens list.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.getCopyOfInitialTokens()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.Token"/>
		public static void consolePrintln(List<Token> tokens) {
			mXparser.consolePrintTokens(tokens);
			mXparser.consolePrintln();
		}
		/// <summary>The terms of MathParser.org-mXparser DUAL LICENSE AGREEMENT.</summary>
		public static readonly String LICENSE =
            "mXparser - version " + mXparser.VERSION + "\n"
			+ License.MATHPARSERORG_MXPARSER_DUAL_LICENSE_AGREEMENT;
		/// <summary>Prints to the console the terms of MathParser.org-mXparser DUAL LICENSE AGREEMENT</summary>
		public static void consolePrintLicense() {
			License.consolePrintLicense();
		}
		/// <summary>Gets license info</summary>
		/// <returns>license info as string</returns>
		public static String getLicense() {
			return mXparser.LICENSE;
		}
		/// <summary>Waits given number of milliseconds</summary>
		/// <param name="timeMillis">Number of milliseconds</param>
		public static void wait (int timeMillis){
			Thread.Sleep(timeMillis);
		}
		/// <summary>Method give a signal to other methods to cancel current calculation. This is a flag,
		/// remember to reset this flag after process is cancelled and you are going to start
		/// new calculation process.
		/// <para>Sets only the volatile global flag (domain 0); individual domains also observe this global signal.</para></summary>
		public static void cancelCurrentCalculation() {
			cancelCurrentCalculationFlag = true;
		}
		/// <summary>Resets a flag giving signal to the engine to cancel current calculation.
		///
		/// <see cref="org.mariuszgromada.math.mxparser.mXparser.cancelCurrentCalculation()"/>
		/// <para>Clears only the volatile global flag (domain 0); individual signals and reservations remain unchanged.</para></summary>
		public static void resetCancelCurrentCalculationFlag() {
			cancelCurrentCalculationFlag = false;
		}
		/// <summary>Check whether a flag to cancel current calculation process is set.
		///
		/// <see cref="org.mariuszgromada.math.mxparser.mXparser.cancelCurrentCalculation()"/>
		/// <see cref="org.mariuszgromada.math.mxparser.mXparser.resetCancelCurrentCalculationFlag()"/></summary>
		/// <returns>true in case cancel calculation flag is active,
		///        otherwise false
		/// <para>Reads only the volatile global flag (domain 0); does not read an individual domain or confirm that an operation stopped.</para></returns>
		public static bool isCurrentCalculationCancelled() {
			return cancelCurrentCalculationFlag;
		}
		/*
		 * mXparser version names
		 */
		/// <summary>The version string used for keywords introduced in 1.0.</summary>
		public const String NAMEv10 = "1.0";
		/// <summary>The version string used for keywords introduced in 2.0.</summary>
		public const String NAMEv20 = "2.0";
		/// <summary>The version string used for keywords introduced in 2.3.</summary>
		public const String NAMEv23 = "2.3";
		/// <summary>The version string used for keywords introduced in 2.4.</summary>
		public const String NAMEv24 = "2.4";
		/// <summary>The version string used for keywords introduced in 3.0.</summary>
		public const String NAMEv30 = "3.0";
		/// <summary>The version string used for keywords introduced in 4.0.</summary>
		public const String NAMEv40 = "4.0";
		/// <summary>The version string used for keywords introduced in 4.1.</summary>
		public const String NAMEv41 = "4.1";
		/// <summary>The version string used for keywords introduced in 4.2.</summary>
		public const String NAMEv42 = "4.2";
		/// <summary>The version string used for keywords introduced in 4.3.</summary>
		public const String NAMEv43 = "4.3";
		/// <summary>The version string used for keywords introduced in 4.4.</summary>
		public const String NAMEv44 = "4.4";
		/// <summary>The version string used for keywords introduced in 5.0.</summary>
		public const String NAMEv50 = "5.0";
		/// <summary>The version string used for keywords introduced in 5.1.</summary>
		public const String NAMEv51 = "5.1";
		/// <summary>The version string used for keywords introduced in 5.2.</summary>
		public const String NAMEv52 = "5.2";
		/// <summary>The version string used for keywords introduced in 6.0.</summary>
		public const String NAMEv60 = "6.0";
		/// <summary>The version string used for keywords introduced in 6.1.</summary>
		public const String NAMEv61 = "6.1";
		/// <summary>Since 6.2.0.</summary>
		public const String NAMEv62 = "6.2";
	
		/// <summary>Reads the current global signal OR the specified domain signal, not an operation completion status.
		/// <para>An ID denotes an operation domain, not a thread. Multiple independent graphs
		/// may share an ID deliberately. Signals remain set until reset or release;
		/// calculation never resets them. Cached values and paths without an existing
		/// check can complete normally despite a signal. A query does not prove that
		/// a particular invocation stopped or establish the cause of its result.
		/// </para><para>Reset or release only after all workers and controllers (including timers
		/// and callbacks) have finished. Raw IDs have no ABA or owner authentication
		/// protection: a delayed old controller can affect a later user of the number.
		/// Registry atomics do not make a shared mutable expression graph thread-safe.
		/// Separate WASM modules have separate registries; synchronous single-thread
		/// WASM cannot run a timer controller during calculation. Cross-worker signalling
		/// requires a separately verified shared-memory runtime.</para></summary>
		/// <param name="cancelId">domain in 0..MAX_CANCELLATION_TOKEN_ID; 0 means global cancellation</param>
		/// <returns>true if global cancellation or the specified domain signal is set; false otherwise</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.MAX_CANCELLATION_TOKEN_ID"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static bool isCalculationCancelled(int cancelId) {
			if (cancelId == 0) return cancelCurrentCalculationFlag;
			if (cancelId < 0 || cancelId > MAX_CANCELLATION_TOKEN_ID) throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			return cancelCurrentCalculationFlag || CancellationRegistry.isCancelled(cancelId);
		}

		/// <summary>Atomically sets the sticky signal for this domain; ID 0 sets the global signal. A controller thread may call this while another thread calculates. The worker reacts only at an existing cancellation check.
		/// <para>An ID denotes an operation domain, not a thread. Multiple independent graphs
		/// may share an ID deliberately. Signals remain set until reset or release;
		/// calculation never resets them. Cached values and paths without an existing
		/// check can complete normally despite a signal. A query does not prove that
		/// a particular invocation stopped or establish the cause of its result.
		/// </para><para>Reset or release only after all workers and controllers (including timers
		/// and callbacks) have finished. Raw IDs have no ABA or owner authentication
		/// protection: a delayed old controller can affect a later user of the number.
		/// Registry atomics do not make a shared mutable expression graph thread-safe.
		/// Separate WASM modules have separate registries; synchronous single-thread
		/// WASM cannot run a timer controller during calculation. Cross-worker signalling
		/// requires a separately verified shared-memory runtime.</para></summary>
		/// <param name="cancelId">domain in 0..MAX_CANCELLATION_TOKEN_ID; 0 means global cancellation</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.MAX_CANCELLATION_TOKEN_ID"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static void cancelCalculation(int cancelId) {
			if (cancelId == 0) { cancelCurrentCalculation(); return; }
			CancellationRegistry.cancel(cancelId);
		}

		/// <summary>Atomically clears only the specified signal. ID 0 clears only global cancellation, retaining all individual signals and reservations.
		/// <para>An ID denotes an operation domain, not a thread. Multiple independent graphs
		/// may share an ID deliberately. Signals remain set until reset or release;
		/// calculation never resets them. Cached values and paths without an existing
		/// check can complete normally despite a signal. A query does not prove that
		/// a particular invocation stopped or establish the cause of its result.
		/// </para><para>Reset or release only after all workers and controllers (including timers
		/// and callbacks) have finished. Raw IDs have no ABA or owner authentication
		/// protection: a delayed old controller can affect a later user of the number.
		/// Registry atomics do not make a shared mutable expression graph thread-safe.
		/// Separate WASM modules have separate registries; synchronous single-thread
		/// WASM cannot run a timer controller during calculation. Cross-worker signalling
		/// requires a separately verified shared-memory runtime.</para></summary>
		/// <param name="cancelId">domain in 0..MAX_CANCELLATION_TOKEN_ID; 0 means global cancellation</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.MAX_CANCELLATION_TOKEN_ID"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static void resetCalculationCancellation(int cancelId) {
			if (cancelId == 0) { resetCancelCurrentCalculationFlag(); return; }
			CancellationRegistry.reset(cancelId);
		}

		/// <summary>Atomically reserves a positive free ID, clears its previous signal, then publishes that ID. Never returns 0.
		/// <para>An ID denotes an operation domain, not a thread. Multiple independent graphs
		/// may share an ID deliberately. Signals remain set until reset or release;
		/// calculation never resets them. Cached values and paths without an existing
		/// check can complete normally despite a signal. A query does not prove that
		/// a particular invocation stopped or establish the cause of its result.
		/// </para><para>Reset or release only after all workers and controllers (including timers
		/// and callbacks) have finished. Raw IDs have no ABA or owner authentication
		/// protection: a delayed old controller can affect a later user of the number.
		/// Registry atomics do not make a shared mutable expression graph thread-safe.
		/// Separate WASM modules have separate registries; synchronous single-thread
		/// WASM cannot run a timer controller during calculation. Cross-worker signalling
		/// requires a separately verified shared-memory runtime.</para></summary>
		/// <returns>a reserved, initially clear ID in 1..MAX_CANCELLATION_TOKEN_ID</returns>
		/// <exception cref="InvalidOperationException">if all positive IDs are reserved</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.MAX_CANCELLATION_TOKEN_ID"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static int acquireCancellationTokenId() {
			return CancellationRegistry.acquire();
		}

		/// <summary>Atomically reserves a manually selected positive ID. Success clears its previous signal before publishing success; failure leaves the owner signal unchanged. Reserve manual IDs before using them alongside acquire.
		/// <para>An ID denotes an operation domain, not a thread. Multiple independent graphs
		/// may share an ID deliberately. Signals remain set until reset or release;
		/// calculation never resets them. Cached values and paths without an existing
		/// check can complete normally despite a signal. A query does not prove that
		/// a particular invocation stopped or establish the cause of its result.
		/// </para><para>Reset or release only after all workers and controllers (including timers
		/// and callbacks) have finished. Raw IDs have no ABA or owner authentication
		/// protection: a delayed old controller can affect a later user of the number.
		/// Registry atomics do not make a shared mutable expression graph thread-safe.
		/// Separate WASM modules have separate registries; synchronous single-thread
		/// WASM cannot run a timer controller during calculation. Cross-worker signalling
		/// requires a separately verified shared-memory runtime.</para></summary>
		/// <param name="cancelId">domain in 1..MAX_CANCELLATION_TOKEN_ID; 0 is not reservable</param>
		/// <returns>true if the ID was reserved by this call; false if already reserved</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.MAX_CANCELLATION_TOKEN_ID"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static bool reserveCancellationTokenId(int cancelId) {
			return CancellationRegistry.reserve(cancelId);
		}

		/// <summary>Clears the signal before returning a reserved positive ID to the allocator. An unreserved ID is rejected before clearing its signal; use reset for an unreserved manual domain.
		/// <para>An ID denotes an operation domain, not a thread. Multiple independent graphs
		/// may share an ID deliberately. Signals remain set until reset or release;
		/// calculation never resets them. Cached values and paths without an existing
		/// check can complete normally despite a signal. A query does not prove that
		/// a particular invocation stopped or establish the cause of its result.
		/// </para><para>Reset or release only after all workers and controllers (including timers
		/// and callbacks) have finished. Raw IDs have no ABA or owner authentication
		/// protection: a delayed old controller can affect a later user of the number.
		/// Registry atomics do not make a shared mutable expression graph thread-safe.
		/// Separate WASM modules have separate registries; synchronous single-thread
		/// WASM cannot run a timer controller during calculation. Cross-worker signalling
		/// requires a separately verified shared-memory runtime.</para></summary>
		/// <param name="cancelId">domain in 1..MAX_CANCELLATION_TOKEN_ID; 0 is not reservable</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <exception cref="InvalidOperationException">if cancelId is not reserved</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.MAX_CANCELLATION_TOKEN_ID"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static void releaseCancellationTokenId(int cancelId) {
			CancellationRegistry.release(cancelId);
		}
	}
}
