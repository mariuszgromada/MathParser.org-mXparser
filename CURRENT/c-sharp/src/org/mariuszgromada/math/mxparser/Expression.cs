/*
 * @(#)Expression.cs        6.2.1    2026-12-04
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
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

using org.mariuszgromada.math.mxparser;
using org.mariuszgromada.math.mxparser.mathcollection;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser {
	/// <summary>Expression - base class for real expression definition.
	///
	/// Examples:
	/// <list type="bullet">
	/// <item><description>'1+2'
	/// </description></item><item><description>'sin(x)+1'
	/// </description></item><item><description>'asin(3*x)^10-log(4,8)'
	/// </description></item><item><description>in general 'f(x1,x2,...,xn)' where x1,...,xn are real
	/// arguments
	/// </description></item></list>
	/// <para>
	/// Class provides easy way to define multivariate arithmetic expression.</para></summary>
	/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
	/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
	/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
	/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
	/// <remarks><para>Author: <b>Mariusz Gromada</b><br/>
	///                 <a href="https://mathparser.org">MathParser.org - mXparser project page</a><br/>
	///                 <a href="https://github.com/mariuszgromada/MathParser.org-mXparser">mXparser on GitHub</a><br/>
	///                 <a href="https://payhip.com/INFIMA">INFIMA place to purchase a commercial MathParser.org-mXparser software license</a><br/>
	///                 <a href="mailto:info@mathparser.org">info@mathparser.org</a><br/>
	///                 <a href="https://scalarmath.org/">ScalarMath.org - a powerful math engine and math scripting language</a><br/>
	///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.lite">Scalar Lite</a><br/>
	///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.pro">Scalar Pro</a><br/>
	///                 <a href="https://mathspace.pl">MathSpace.pl</a><br/></para><para>Version: 6.2.1</para></remarks>
	[CLSCompliant(true), Serializable]
	public class Expression : PrimitiveElement {
		[OnDeserialized]
		private void onDeserialized(StreamingContext context) {
#if NET7_0_OR_GREATER
			if (argumentsList == null || functionsList == null || constantsList == null || relatedExpressionsList == null)
				SerializationUtils.rejectRestoredParserState();
#endif
			// The cached options version belongs to the process that validated the expression.
			optionsChangesetNumber = -1;
			markAsNotFullyCompiled();
		}

		[NonSerialized]
		private int activeCancelId = 0;

		/// <summary>Expression type id</summary>
		public const int TYPE_ID = 100;
		/// <summary>The localized description of an expression.</summary>
		public static String TYPE_DESC = ParserSymbol.NA;
        /// <summary>FOUND / NOT_FOUND
        /// used for matching purposes</summary>
        internal const int NOT_FOUND = mXparser.NOT_FOUND;
		internal const int FOUND = mXparser.FOUND;
		/// <summary>Marker for internal processing</summary>
		internal const bool INTERNAL = true;
		/// <summary>For verbose mode purposes</summary>
		private const bool WITH_EXP_STR = true;
		private const bool NO_EXP_STR = false;
        /// <summary>Status of the syntax - no syntax error</summary>
        public const bool NO_SYNTAX_ERRORS = true;
        /// <summary>Status of the syntax - syntax error or syntax status unknown</summary>
        public const bool SYNTAX_ERROR = false;
		/// <summary>Status of the syntax - syntax error or syntax status unknown</summary>
        public const bool SYNTAX_ERROR_OR_STATUS_UNKNOWN = false;
        private const bool SYNTAX_STATUS_UNKNOWN = SYNTAX_ERROR;
        /// <summary>Expression string (for example: "sin(x)+cos(y)")</summary>
        internal String expressionString = StringInvariant.EMPTY;
        /// <summary>Expression string after attempt to clean</summary>
        private String expressionStringCleaned = StringInvariant.EMPTY;
		/// <summary>Expression description</summary>
		private String description = StringInvariant.EMPTY;
		/// <summary>List of arguments</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		internal List<Argument> argumentsList = null;
		/// <summary>List of user defined functions</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		internal List<Function> functionsList = null;
		/// <summary>List of user defined constants</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		internal List<Constant> constantsList = null;
		/// <summary>List of keywords known by the parser</summary>
		private List<KeyWord> keyWordsList = null;
		/// <summary>List of expression tokens (words).
		/// Token class defines all needed
		/// attributes for recognizing the structure of
		/// arithmetic expression. This is the key result when
		/// initial parsing is finished (tokenizeExpressionString() - method).
		/// Token keeps information about:
		///    - token type (for example: function, operator, argument, number, etc...)
		///    - token identifier within given type (sin, cos, operaotr, etc...)
		///    - token value (if token is a number)
		///    - token level - key information regarding sequence (order) of further parsing</summary>
		internal List<Token> initialTokens = null;
        private CompilationDetails initialCompilationDetails = null;
		/// <summary>List of string tokens that should not be considered
		/// while seeking for optional implied multiplication.
		///
		/// Example: sum( x2y, 1, 10, 2*x2y)
		///
		/// Here x2y should always stay as x2y</summary>
		private HashSet<String> neverParseForImpliedMultiplication = null;
		/// <summary>the initialTokens list keeps unchanged information about
		/// found tokens.
		///
		/// While parsing the tokensList is used. The tokensList is the same
		/// as initialTokens list at the beginning of the calculation process.
		/// Each math operation changes tokens list - it means that
		/// tokens are parameters when performing math operation
		/// and the result is also presented as token (usually as a number token)
		/// At the end of the calculation the tokensList should contain only one
		/// element - the result of all calculations.</summary>
		private List<Token> tokensList = null;
		/// <summary>Private scratch state, never shared by clones or serialized.</summary>
		[NonSerialized] private List<Token> reusableTokensSource;
		[NonSerialized] private Token[] reusableTokens;
		[NonSerialized] private int activeCalculations;
		[NonSerialized] private bool tokensFromParent;
        private CompilationDetails compilationDetails = null;
		/// <summary>List of related expressions, for example when
		/// user defined function is used in the expression
		/// or dependent argument was defined. Modification of
		/// function expression calls the method expression modified
		/// flag method to all related expressions.
		///
		/// Related expression usually are used for
		/// - dependent arguments
		/// - recursive arguments
		/// - user functions</summary>
		internal List<Expression> relatedExpressionsList = null;
		/// <summary>Keeps computing time</summary>
		internal double computingTime;
		[NonSerialized] private bool skipSampleTiming;
		/// <summary>Private operator bodies are sampled synchronously within their parent calculation.</summary>
		[NonSerialized] private EvaluationContext sampleEvaluationContext;
		/// <summary>if true then new tokenizing is required
		/// (the initialTokens list needs to be updated)</summary>
		internal bool expressionWasModified = false;
		/// <summary>If recursive mode is on the recursive calls are permitted.
		/// It mean there will be no null pointer exceptions
		/// due to expression, and functions cloning.</summary>
		internal bool recursiveMode = false;
		/// <summary>Verbose mode prints processing info
		/// calls System.out.print* methods</summary>
		private bool verboseMode = false;
		/// <summary>Implied multiplication mode</summary>
		private bool impliedMultiplicationMode = mXparser.impliedMultiplicationMode;
		/// <summary>Fires an error when impliedMultiplicationMode is on
		/// and there is a missing multiplication operator</summary>
		private bool impliedMultiplicationError = false;
		/// <summary>Internal parameter for calculus expressions
		/// to avoid decrease in accuracy.</summary>
		internal bool disableRounding = false;
		internal const bool DISABLE_ROUNDING = true;
		internal const bool KEEP_ROUNDING_SETTINGS = false;
        /// <summary>Status of the expression syntax
        ///
        /// Please referet to the:
        ///    - NO_SYNTAX_ERRORS
        ///    - SYNTAX_ERROR
        ///    - SYNTAX_STATUS_UNKNOWN</summary>
        private bool syntaxStatus = SYNTAX_ERROR;
		private bool isFullyCompiled = false;
        /// <summary>Message after checking the syntax</summary>
        private String errorMessage = StringInvariant.EMPTY;
        /// <summary>Optional message from calculate method</summary>
        private String errorMessageCalculate = StringInvariant.EMPTY;
		private String errorMessageBeforeCalculation;
		private String errorMessageAfterCalculation;
		private bool hasCalculationState;
		[NonSerialized] private EvaluationContext calculationStateContext;
		[NonSerialized] private long calculationStateOperation;
        /// <summary>Flag used internally to mark started recursion
        /// call on the current object, necessary to
        /// avoid infinite loops while recursive syntax
        /// checking (i.e. f -&gt; g and g -&gt; f)
        /// or marking modified flags on the expressions
        /// related to this expression.</summary>
        /// <seealso cref="org.mariuszgromada.math.mxparser.Expression.setExpressionModifiedFlag()"/>
        /// <seealso cref="org.mariuszgromada.math.mxparser.Expression.checkSyntax()"/>
        private bool recursionCallPending = false;
		/// <summary>Internal counter to avoid infinite loops while calculating
		/// expression defined in the way showed by below examples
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
		private const int LOCAL_RECURSION_REJECTED = Int32.MinValue;
		private int recursionCallsCounter = 0;
		/// <summary>Internal indicator for tokenization process
		/// if true, then keywords such as constants
		/// functions etc.. will not be recognized
		/// during tokenization</summary>
		private bool parserKeyWordsOnly = false;
		/// <summary>Internal indicator informing hte parser
		/// that unicode know keywords are enabled
		/// and will be recognized by the parser
		/// as built-in functions or operators</summary>
		private bool unicodeKeyWordsEnabled = mXparser.unicodeKeyWordsEnabled;
		/// <summary>Internal indicator informing the parser
		/// whether to try to fix the expression String.
		/// For example, situations such as:
		/// "++" change to "+",
		/// "+-" changed to "-"
		/// "-+" changed to "-"
		/// "--" changed to "+"</summary>
		private bool attemptToFixExpStrEnabled = mXparser.attemptToFixExpStrEnabled;
		/// <summary>Indicator whether expression was
		/// automatically built for user defined
		/// functions purpose</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		internal bool UDFExpression = false;
		/// <summary>List of parameters provided by the user at run-time</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		internal List<Double> UDFVariadicParamsAtRunTime = null;
		/// <summary>Internal indicator for calculation process
		/// Expression.Calculate() method
		/// It shows whether to build again tokens list
		/// if clone - build again
		/// if not clone - build only at the beginning
		///
		/// Indicator helps to solve the problem with
		/// above definitions
		///
		/// Function f = new Function("f(x) = 2*g(x)");
		/// Function g = new Function("g(x) = 2*f(x)");
		/// f.addDefinitions(g);
		/// g.addDefinitions(f);</summary>
		private bool internalClone = false;
        /// <summary>An indicator of whether an error message
        /// should be passed from the current expression
        /// to the expression that called it.</summary>
        private bool forwardErrorMessage = true;
        /// <summary>mXparser options changeset
        /// used in checkSyntax() method</summary>
        private int optionsChangesetNumber = -1;
		/*=================================================
		 *
		 * Related expressions handling
		 *
		 *=================================================
		 */
		/// <summary>Adds related expression
		/// The same expression could be added more than once
		/// For example when</summary>
		/// <param name="expression">the expression</param>
		internal void addRelatedExpression(Expression expression) {
			if (expression == null || expression == this)
				return;
			if (!relatedExpressionsList.Contains(expression))
				relatedExpressionsList.Add(expression);
		}
		/// <summary>Removes related expression</summary>
		/// <param name="expression">the expression</param>
		internal void removeRelatedExpression(Expression expression) {
			relatedExpressionsList.Remove(expression);
		}
		/// <summary>Prints related expression list</summary>
		internal void showRelatedExpressions() {
			mXparser.consolePrintln();
            mXparser.consolePrintln(description + StringInvariant.SPACE_EQUAL_SPACE + expressionString + StringInvariant.COLON);
            foreach (Expression e in relatedExpressionsList)
                mXparser.consolePrintln(StringInvariant.RIGHT_ARROW_SPACE + e.description + StringInvariant.SPACE_EQUAL_SPACE + e.expressionString);
        }
		/// <summary>Method return error message after
		/// calling checkSyntax() method or
		/// calculate().</summary>
		/// <returns>Error message as string.</returns>
		public String getErrorMessage() {
			return StringUtils.cleanNewLineAtTheEnd(errorMessage);
		}
		/// <summary>Gets syntax status of the expression.</summary>
		/// <returns>true if there are no syntax errors,
		///             false when syntax error was found or
		///             syntax status is unknown</returns>
		public bool getSyntaxStatus() {
			return this.syntaxStatus;
		}
		/// <summary>Package level method for passing
		/// information about errors identified
		/// on the constructors level</summary>
		/// <param name="syntaxStatus">Syntax status</param>
		/// <param name="errorMessage">Error message</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		internal void setSyntaxStatus(bool syntaxStatus, String errorMessage) {
			this.syntaxStatus = syntaxStatus;
			this.errorMessage = errorMessage;
			this.expressionWasModified = false;
			markAsNotFullyCompiled();
        }
        internal void markAsNotFullyCompiled() {
			reusableTokensSource = null;
			reusableTokens = null;
			isFullyCompiled = false;
			initialCompilationDetails = null;
		}
		/// <summary>Sets expression status to modified
		/// Calls setExpressionModifiedFlag() method
		/// to all related expressions.</summary>
		internal void setExpressionModifiedFlag() {
			setExpressionModifiedFlag(null, mXparser.MAX_DEFINITION_RECURSION_DEPTH);
		}

		internal sealed class ReferenceComparer<T> : IEqualityComparer<T> where T : class {
			internal static readonly ReferenceComparer<T> INSTANCE = new ReferenceComparer<T>();

			public bool Equals(T a, T b) {
				return Object.ReferenceEquals(a, b);
			}

			public int GetHashCode(T value) {
				return RuntimeHelpers.GetHashCode(value);
			}
		}

		internal void setExpressionModifiedFlag(HashSet<Expression> visited, int maxDepth) {
			ModificationContinuation continuation = propagateExpressionModifiedFlag(visited, maxDepth);
			if (continuation == null) return;
			ModificationFrame pending = null;
			try {
				while (continuation != null || pending != null) {
					if (continuation != null) {
						// Resume the child before visiting the remaining observers of its ancestors.
						continuation.lastFrame.next = pending;
						pending = continuation.firstFrame;
						continuation = continuation.child.propagateExpressionModifiedFlag(continuation.visited, maxDepth);
					} else {
						ModificationFrame frame = pending;
						pending = frame.next;
						continuation = frame.expression.propagateModifiedObservers(frame.observers, frame.visited, maxDepth);
					}
				}
			} finally {
				clearPendingModifications(pending);
			}
		}

		private ModificationContinuation propagateExpressionModifiedFlag(HashSet<Expression> visited, int remainingDepth) {
			if (recursionCallPending)
				return null;
			if (visited != null && !visited.Add(this))
				return null;
			recursionCallPending = true;
			recursionCallsCounter = 0;
			internalClone = false;
			expressionWasModified = true;
			syntaxStatus = SYNTAX_STATUS_UNKNOWN;
			markAsNotFullyCompiled();
			errorMessage = StringInvariant.EMPTY;
			return propagateModifiedObservers(null, visited, remainingDepth);
		}

		private ModificationContinuation propagateModifiedObservers(List<Expression>.Enumerator? observers,
				HashSet<Expression> visited, int remainingDepth) {
			ModificationContinuation continuation = null;
			bool suspended = false;
			try {
				if (!observers.HasValue) {
					int size = relatedExpressionsList.Count;
					if (size == 0) return null;
					// A chain needs no visited set until paths can diverge.
					if (visited == null && size > 1)
						visited = new HashSet<Expression>(ReferenceComparer<Expression>.INSTANCE);
					observers = relatedExpressionsList.GetEnumerator();
				}
				List<Expression>.Enumerator cursor = observers.Value;
				while (cursor.MoveNext()) {
					Expression child = cursor.Current;
					if (remainingDepth > 1)
						continuation = child.propagateExpressionModifiedFlag(visited, remainingDepth - 1);
					else
						continuation = new ModificationContinuation(child, visited);
					if (continuation != null) {
						continuation.suspend(new ModificationFrame(this, cursor, visited));
						suspended = true;
						return continuation;
					}
				}
				return null;
			} finally {
				if (!suspended) {
					if (continuation != null) clearPendingModifications(continuation.firstFrame);
					recursionCallPending = false;
				}
			}
		}

		private static void clearPendingModifications(ModificationFrame frame) {
			for (; frame != null; frame = frame.next)
				frame.expression.recursionCallPending = false;
		}

		private sealed class ModificationContinuation {
			internal readonly Expression child;
			internal readonly HashSet<Expression> visited;
			internal ModificationFrame firstFrame;
			internal ModificationFrame lastFrame;

			internal ModificationContinuation(Expression child, HashSet<Expression> visited) {
				this.child = child;
				this.visited = visited;
			}

			internal void suspend(ModificationFrame frame) {
				if (lastFrame == null) firstFrame = frame;
				else lastFrame.next = frame;
				lastFrame = frame;
			}
		}

		private sealed class ModificationFrame {
			internal readonly Expression expression;
			internal readonly List<Expression>.Enumerator observers;
			internal readonly HashSet<Expression> visited;
			internal ModificationFrame next;

			internal ModificationFrame(Expression expression, List<Expression>.Enumerator observers, HashSet<Expression> visited) {
				this.expression = expression;
				this.observers = observers;
				this.visited = visited;
			}
		}
		/// <summary>Common variables while expression initializing</summary>
		private void expressionInternalVarsInit() {
			description = StringInvariant.EMPTY;
			errorMessage = StringInvariant.EMPTY;
            errorMessageCalculate = StringInvariant.EMPTY;
            computingTime = 0;
			recursionCallPending = false;
			recursionCallsCounter = 0;
			internalClone = false;
            forwardErrorMessage = true;
            parserKeyWordsOnly = false;
            verboseMode = false;
			syntaxStatus = false;
			isFullyCompiled = false;
            impliedMultiplicationMode = mXparser.impliedMultiplicationMode;
			unicodeKeyWordsEnabled = mXparser.unicodeKeyWordsEnabled;
			attemptToFixExpStrEnabled = mXparser.attemptToFixExpStrEnabled;
			disableRounding = KEEP_ROUNDING_SETTINGS;
		}
		/// <summary>Common elements while expression initializing</summary>
		private void expressionInit() {
			/*
			 * New lists
			 */
			argumentsList = new List<Argument>();
			functionsList = new List<Function>();
			constantsList = new List<Constant>();
			relatedExpressionsList = new List<Expression>();
			/*
			 * Empty description
			 * Silent mode
			 * No recursive mode
			 */
			setSilentMode();
			disableRecursiveMode();
			expressionInternalVarsInit();
		}
		/*=================================================
		 *
		 * Constructors
		 *
		 *=================================================
		 */
		/// <summary>Default constructor - empty expression</summary>
		/// <param name="elements">Optional elements list (variadic - comma separated) of types: Argument, Constant, Function</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.PrimitiveElement"/>
		public Expression(params PrimitiveElement[] elements) : base(Expression.TYPE_ID) {
			expressionString = StringInvariant.EMPTY;
			expressionInit();
			setExpressionModifiedFlag();
			addDefinitions(elements);
		}
		/// <summary>Constructor - creates new expression from expression string.</summary>
		/// <param name="expressionString">definition of the expression</param>
		/// <param name="elements">Optional elements list (variadic - comma separated) of types: Argument, Constant, Function</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.PrimitiveElement"/>
		public Expression(String expressionString, params PrimitiveElement[] elements) : base(Expression.TYPE_ID) {
			expressionInit();
			this.expressionString = expressionString;
			setExpressionModifiedFlag();
			addDefinitions(elements);
		}
		/// <summary>Constructor - creates new expression from expression string.</summary>
		/// <param name="expressionString">definition of the expression</param>
		/// <param name="parserKeyWordsOnly">if true then all keywords such as functions,
		///                            constants, arguments will not be recognized.</param>
		internal Expression(String expressionString, bool parserKeyWordsOnly) : base(Expression.TYPE_ID) {
			expressionInit();
			this.expressionString = expressionString;
			setExpressionModifiedFlag();
			this.parserKeyWordsOnly = parserKeyWordsOnly;
		}
		internal Expression(
			String expressionString
			,List<Token> initialTokens
			,List<Argument> argumentsList
			,List<Function> functionsList
			,List<Constant> constantsList
			,bool disableUlpRounding
			,bool UDFExpression
			,List<Double> UDFVariadicParamsAtRunTime
		) : this(expressionString, initialTokens, argumentsList, functionsList, constantsList, disableUlpRounding,
				UDFExpression, UDFVariadicParamsAtRunTime, mXparser.optionsChangesetNumber) {
			tokensFromParent = false;
		}
		/// <summary>Package level constructor - creates new expression from subexpression
		/// (sublist of the tokens list), arguments list, functions list and
		/// constants list (used by the internal calculus operations, etc...).</summary>
		/// <remarks><para>Parameter <c>expressionString</c>: the expression string</para><para>Parameter <c>initialTokens</c>: the tokens list (starting point - no tokenizing,
		///                                 no syntax checking)</para><para>Parameter <c>argumentsList</c>: the arguments list</para><para>Parameter <c>functionsList</c>: the functions list</para><para>Parameter <c>constantsList</c>: the constants list</para></remarks>
		internal Expression(
			String expressionString
			,List<Token> initialTokens
			,List<Argument> argumentsList
			,List<Function> functionsList
			,List<Constant> constantsList
			,bool disableUlpRounding
			,bool UDFExpression
			,List<Double> UDFVariadicParamsAtRunTime
			,int optionsChangesetNumber
		) : base(Expression.TYPE_ID)
		{
			this.expressionString = expressionString;
			this.initialTokens = initialTokens;
			tokensFromParent = true;
			this.argumentsList = argumentsList;
			this.functionsList = functionsList;
			this.constantsList = constantsList;
			relatedExpressionsList = new List<Expression>();
			expressionWasModified = false;
			syntaxStatus = NO_SYNTAX_ERRORS;
			this.optionsChangesetNumber = optionsChangesetNumber;
			isFullyCompiled = false;
            description = StringInvariant.INTERNAL;
            errorMessage = StringInvariant.EMPTY;
            errorMessageCalculate = StringInvariant.EMPTY;
            computingTime = 0;
			recursionCallPending = false;
			recursionCallsCounter = 0;
			internalClone = false;
            forwardErrorMessage = true;
            parserKeyWordsOnly = false;
            verboseMode = false;
            impliedMultiplicationMode = mXparser.impliedMultiplicationMode;
			unicodeKeyWordsEnabled = mXparser.unicodeKeyWordsEnabled;
			attemptToFixExpStrEnabled = mXparser.attemptToFixExpStrEnabled;
			this.UDFExpression = UDFExpression;
			this.UDFVariadicParamsAtRunTime = UDFVariadicParamsAtRunTime;
			this.disableRounding = disableUlpRounding;
			setSilentMode();
			disableRecursiveMode();
		}
		/// <summary>Package level constructor - creates new expression from expression string,
		/// arguments list, functions list and constants list (used by the
		/// RecursiveArgument class).
		///
		/// No related expressions at the beginning.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		/// <remarks><para>Parameter <c>expressionString</c>: the expression string</para><para>Parameter <c>argumentsList</c>: the arguments list</para><para>Parameter <c>functionsList</c>: the functions list</para><para>Parameter <c>constantsList</c>: the constants list</para><para>Parameter <c>internal</c>: the marker for internal processing</para></remarks>
		internal Expression(String expressionString, List<Argument> argumentsList,
				List<Function> functionsList, List<Constant> constantsList
				,bool i, bool UDFExpression, List<Double> UDFVariadicParamsAtRunTime) : base(Expression.TYPE_ID) {
			this.expressionString = expressionString;
			expressionInternalVarsInit();
			setSilentMode();
			disableRecursiveMode();
			this.argumentsList = argumentsList;
			this.functionsList = functionsList;
			this.constantsList = constantsList;
			this.UDFExpression = UDFExpression;
			this.UDFVariadicParamsAtRunTime = UDFVariadicParamsAtRunTime;
			relatedExpressionsList = new List<Expression>();
			setExpressionModifiedFlag();
		}
		/*
		 * Private constructor - expression cloning.
		 */
		private Expression(Expression expressionToClone, bool isThreadSafeClone, CloneCache cloneCache) : base(Expression.TYPE_ID) {
			expressionString = expressionToClone.expressionString;
			expressionStringCleaned = expressionToClone.expressionStringCleaned;
			description = expressionToClone.description;
			computingTime = expressionToClone.computingTime;
			expressionWasModified = expressionToClone.expressionWasModified;
			recursiveMode = expressionToClone.recursiveMode;
			verboseMode = expressionToClone.verboseMode;
			impliedMultiplicationMode = expressionToClone.impliedMultiplicationMode;
			impliedMultiplicationError = expressionToClone.impliedMultiplicationError;
			disableRounding = expressionToClone.disableRounding;
			syntaxStatus = expressionToClone.syntaxStatus;
			isFullyCompiled = expressionToClone.isFullyCompiled;
			errorMessage = expressionToClone.errorMessage;
			errorMessageCalculate = expressionToClone.errorMessageCalculate;
			errorMessageBeforeCalculation = expressionToClone.errorMessageBeforeCalculation;
			errorMessageAfterCalculation = expressionToClone.errorMessageAfterCalculation;
			parserKeyWordsOnly = expressionToClone.parserKeyWordsOnly;
			unicodeKeyWordsEnabled = expressionToClone.unicodeKeyWordsEnabled;
			attemptToFixExpStrEnabled = expressionToClone.attemptToFixExpStrEnabled;
			UDFExpression = expressionToClone.UDFExpression;
			forwardErrorMessage = expressionToClone.forwardErrorMessage;
			optionsChangesetNumber = expressionToClone.optionsChangesetNumber;
			tokensFromParent = expressionToClone.tokensFromParent;

			if (isThreadSafeClone) {
				// The next tokenization builds fresh keyword and implied-multiplication lookups.
				if (expressionToClone.UDFVariadicParamsAtRunTime != null)
					UDFVariadicParamsAtRunTime = new List<Double>(expressionToClone.UDFVariadicParamsAtRunTime);
				internalClone = expressionToClone.internalClone;
				relatedExpressionsList = new List<Expression>();
				argumentsList = ExpressionUtils.cloneForThreadSafeArgumenstList(this, expressionToClone.argumentsList, cloneCache);
				functionsList = ExpressionUtils.cloneForThreadSafeFunctionsList(this, expressionToClone.functionsList, cloneCache);
				constantsList = ExpressionUtils.cloneForThreadSafeConstantsList(this, expressionToClone.constantsList, cloneCache);
				return;
			}

			hasCalculationState = expressionToClone.hasCalculationState;
			calculationStateContext = expressionToClone.calculationStateContext;
			calculationStateOperation = expressionToClone.calculationStateOperation;
			recursionCallPending = expressionToClone.recursionCallPending;
			recursionCallsCounter = expressionToClone.recursionCallsCounter;
			keyWordsList = expressionToClone.keyWordsList;
			UDFVariadicParamsAtRunTime = expressionToClone.UDFVariadicParamsAtRunTime;
			neverParseForImpliedMultiplication = expressionToClone.neverParseForImpliedMultiplication;
			internalClone = true;
			argumentsList = expressionToClone.argumentsList;
			functionsList = expressionToClone.functionsList;
			constantsList = expressionToClone.constantsList;
			relatedExpressionsList = expressionToClone.relatedExpressionsList;
		}
		/// <summary>Sets (modifies expression) expression string.</summary>
		/// <param name="expressionString">the expression string</param>
		public void setExpressionString(String expressionString) {
			this.expressionString = expressionString;
			expressionStringCleaned = StringInvariant.EMPTY;
			setExpressionModifiedFlag();
		}
		/// <summary>Returns expression string</summary>
		/// <returns>Expression string definition.</returns>
		public String getExpressionString() {
			return expressionString;
		}
		/// <summary>Returns expression string</summary>
		/// <returns>Expression string definition.</returns>
		public String getCanonicalExpressionString() {
			StringBuilder canonicalExpression = new StringBuilder();
			foreach (Token t in getCopyOfInitialTokens())
				canonicalExpression.Append(t.tokenStr);
			return canonicalExpression.ToString();
		}
		/// <summary>Clears expression string</summary>
		public void clearExpressionString() {
			expressionString = StringInvariant.EMPTY;
            expressionStringCleaned = StringInvariant.EMPTY;
            setExpressionModifiedFlag();
		}
		/// <summary>Sets expression description.</summary>
		/// <param name="description">the description string</param>
		public void setDescription(String description) {
			this.description = description ?? StringInvariant.EMPTY;
		}
		/// <summary>Gets expression description.</summary>
		/// <returns>String description.</returns>
		public String getDescription() {
			return description;
		}
		/// <summary>Clears expression description</summary>
		public void clearDescription() {
			this.description = StringInvariant.EMPTY;
		}
		/// <summary>Enables verbose mode.</summary>
		public void setVerboseMode() {
			verboseMode = true;
		}
		/// <summary>Disables verbose mode (default silent mode).</summary>
		public void setSilentMode() {
			verboseMode = false;
		}
		/// <summary>Returns verbose mode status.</summary>
		/// <returns>true if verbose mode is on,
		///             otherwise returns false.</returns>
		public bool getVerboseMode() {
			return verboseMode;
		}
		/// <summary>Sets implied multiplication</summary>
		public void enableImpliedMultiplicationMode() {
			if (impliedMultiplicationMode) return;
			impliedMultiplicationMode = true;
			setExpressionModifiedFlag();
		}
		/// <summary>Disables implied multiplication</summary>
		public void disableImpliedMultiplicationMode() {
			if (!impliedMultiplicationMode) return;
			impliedMultiplicationMode = false;
			setExpressionModifiedFlag();
		}
		/// <summary>Gets implied multiplication status</summary>
		/// <returns>true if implied multiplication is enabled,
		///             otherwise returns false.</returns>
		public bool checkIfImpliedMultiplicationMode() {
			return impliedMultiplicationMode;
		}
		/// <summary>Enables unicode built-in parser keywords, this flag
		/// informs the parser that built-in unicode keywords
		/// are supported and will be recognized as functions or
		/// operators.</summary>
		public void enableUnicodeBuiltinKeyWordsMode() {
			if (unicodeKeyWordsEnabled) return;
			unicodeKeyWordsEnabled = true;
			setExpressionModifiedFlag();
		}
		/// <summary>Disables unicode built-in parser keywords, this flag
		/// informs the parser that built-in unicode keywords
		/// are not supported and will not be recognized as functions or
		/// operators.</summary>
		public void disableUnicodeBuiltinKeyWordsMode() {
			if (!unicodeKeyWordsEnabled) return;
			unicodeKeyWordsEnabled = false;
			setExpressionModifiedFlag();
		}
		/// <summary>Gets unicode built-in parser keywords mode</summary>
		/// <returns>true if unicode built-in parser keywords is enabled,
		///             otherwise returns false.</returns>
		public bool checkIfUnicodeBuiltinKeyWordsMode() {
			return unicodeKeyWordsEnabled;
		}
		/// <summary>Enables attempt to fix the expression String.
		/// For example, situations such as:
		/// "++" change to "+",
		/// "+-" changed to "-"
		/// "-+" changed to "-"
		/// "--" changed to "+"</summary>
		public void enableAttemptToFixExpStrMode() {
			if (attemptToFixExpStrEnabled) return;
			attemptToFixExpStrEnabled = true;
			setExpressionModifiedFlag();
		}
		/// <summary>Disables attempt to fix the expression String.
		/// For example, situations such as:
		/// "++" change to "+",
		/// "+-" changed to "-"
		/// "-+" changed to "-"
		/// "--" changed ro "+"</summary>
		public void disableAttemptToFixExpStrMode() {
			if (!attemptToFixExpStrEnabled) return;
			attemptToFixExpStrEnabled = false;
			setExpressionModifiedFlag();
		}
		/// <summary>Gets attempt to fix expression string mode</summary>
		/// <returns>true attempt to fix expression string mode is enabled,
		///             otherwise returns false.</returns>
		public bool checkIfAttemptToFixExpStrMode() {
			return attemptToFixExpStrEnabled;
		}
		/// <summary>Sets recursive mode</summary>
		internal void setRecursiveMode() {
			recursiveMode = true;
		}
		/// <summary>Disables recursive mode</summary>
		internal void disableRecursiveMode() {
			recursiveMode = false;
		}
		/// <summary>Gets recursive mode status</summary>
		/// <returns>true if recursive mode is enabled,
		///             otherwise returns false.</returns>
		public bool getRecursiveMode() {
			return recursiveMode;
		}
		/// <summary>An indicator of whether an error message
		/// should be passed from the current expression
		/// to the expression that called it.</summary>
		/// <param name="forward">If true then message is being forwarded.</param>
		internal void setForwardErrorMessage(bool forward) {
			if (forward == forwardErrorMessage)
				return;
			errorMessage = StringInvariant.EMPTY;
			errorMessageCalculate = StringInvariant.EMPTY;
			forwardErrorMessage = forward;
		}
		/// <summary>Gets computing time.</summary>
		/// <returns>computing time in seconds.</returns>
		public double getComputingTime() {
			return computingTime;
		}
		/// <summary>Adds user defined elements (such as: Arguments, Constants, Functions)
		/// to the expressions.</summary>
		/// <param name="elements">Elements list (variadic), where Argument, Constant, Function
		///                 extend the same class PrimitiveElement</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.PrimitiveElement"/>
		public void addDefinitions(params PrimitiveElement[] elements) {
			foreach (PrimitiveElement e in elements) {
				if (e == null) continue;
				switch (e.getMyTypeId()) {
					case Argument.TYPE_ID:
                    case RecursiveArgument.TYPE_ID_RECURSIVE:
						addArguments((Argument)e);
						break;
                    case Constant.TYPE_ID:
						addConstants((Constant)e);
						break;
					case Function.TYPE_ID:
						addFunctions((Function)e);
						break;
				}
			}
		}
		/// <summary>Removes user defined elements (such as: Arguments, Constants, Functions)
		/// to the expressions.</summary>
		/// <param name="elements">Elements list (variadic), where Argument, Constant, Function
		///                 extend the same class PrimitiveElement</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.PrimitiveElement"/>
		public void removeDefinitions(params PrimitiveElement[] elements) {
			foreach (PrimitiveElement e in elements) {
				if (e == null) continue;
				switch (e.getMyTypeId()) {
					case Argument.TYPE_ID:
                    case RecursiveArgument.TYPE_ID_RECURSIVE:
						removeArguments((Argument)e);
						break;
                    case Constant.TYPE_ID:
						removeConstants((Constant)e);
						break;
					case Function.TYPE_ID:
						removeFunctions((Function)e);
						break;
				}
			}
		}
		/*=================================================
		 *
		 * Arguments handling API
		 *
		 *=================================================
		 */
		/// <summary>Adds arguments (variadic) to the expression definition.</summary>
		/// <param name="arguments">the arguments list
		///                                 (comma separated list)</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public void addArguments(params Argument[] arguments) {
			foreach (Argument arg in arguments) {
                if (arg == null) continue;
                argumentsList.Add(arg);
                if (arg.getArgumentBodyType() == Argument.BODY_RUNTIME)
                    arg.addRelatedExpression(this);
            }
			setExpressionModifiedFlag();
		}
		/// <summary>Enables to define the arguments (associated with
		/// the expression) based on the given arguments names.</summary>
		/// <param name="argumentsNames">the arguments names (variadic)
		///                                 comma separated list</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public void defineArguments(params String[] argumentsNames) {
			foreach (String argName in argumentsNames) {
				Argument arg = new Argument(argName);
				arg.addRelatedExpression(this);
				argumentsList.Add(arg);
			}
			setExpressionModifiedFlag();
		}
		/// <summary>Enables to define the argument (associated with the expression)
		/// based on the argument name and the argument value.</summary>
		/// <param name="argumentName">the argument name</param>
		/// <param name="argumentValue">the argument value</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public void defineArgument(String argumentName, double argumentValue) {
			Argument arg = new Argument(argumentName, argumentValue);
			arg.addRelatedExpression(this);
			argumentsList.Add(arg);
			setExpressionModifiedFlag();
		}
		/// <summary>Gets argument index from the expression.</summary>
		/// <param name="argumentName">the argument name</param>
		/// <returns>The argument index if the argument name was found,
		///             otherwise returns Argument.NOT_FOUND</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public int getArgumentIndex(String argumentName) {
			int argumentsNumber = argumentsList.Count;
			if (argumentsNumber == 0)
				return NOT_FOUND;

			for (int argumentIndex = 0; argumentIndex < argumentsNumber; argumentIndex++)
				if (argumentsList[argumentIndex].getArgumentName().Equals(argumentName))
					return argumentIndex;

			return NOT_FOUND;
		}
		/// <summary>Gets argument from the expression.</summary>
		/// <param name="argumentName">the argument name</param>
		/// <returns>The argument if the argument name was found,
		///             otherwise returns null.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public Argument getArgument(String argumentName) {
			int argumentIndex = getArgumentIndex(argumentName);
			if (argumentIndex == NOT_FOUND)
				return null;
			return argumentsList[argumentIndex];
		}
		/// <summary>Gets argument from the expression.</summary>
		/// <param name="argumentIndex">the argument index</param>
		/// <returns>Argument if the argument index is between 0 and
		///             the last available argument index (getArgumentsNumber()-1),
		///             otherwise returns null.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public Argument getArgument(int argumentIndex) {
			if (argumentIndex < 0 || argumentIndex >= argumentsList.Count)
				return null;
			return argumentsList[argumentIndex];
		}
		/// <summary>Gets number of arguments associated with the expression.</summary>
		/// <returns>The number of arguments (int &gt;= 0)</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public int getArgumentsNumber() {
			return argumentsList.Count;
		}
		/// <summary>Sets argument value.</summary>
		/// <param name="argumentName">the argument name</param>
		/// <param name="argumentValue">the argument value</param>
		public void setArgumentValue(String argumentName, double argumentValue) {
			int argumentIndex = getArgumentIndex(argumentName);
			if (argumentIndex != NOT_FOUND)
				argumentsList[argumentIndex].setArgumentValue(argumentValue);
		}
		/// <summary>Gets argument vale.</summary>
		/// <param name="argumentName">the argument name</param>
		/// <returns>Argument value if argument name was found,
		///             otherwise return Double.NaN.</returns>
		public double getArgumentValue(String argumentName) {
			int argumentIndex = getArgumentIndex(argumentName);
			if (argumentIndex == NOT_FOUND)
                return Double.NaN;
			return argumentsList[argumentIndex].getArgumentValueWithCancel(activeCancelId);
		}
		/// <summary>Removes first occurrences of the arguments
		/// associated with the expression.</summary>
		/// <param name="argumentsNames">the arguments names
		///                                 (variadic parameters) comma separated
		///                                 list</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public void removeArguments(params String[] argumentsNames) {
			foreach (String argumentName in argumentsNames) {
				int argumentIndex = getArgumentIndex(argumentName);
				if (argumentIndex == NOT_FOUND)
					continue;
				Argument arg = argumentsList[argumentIndex];
				arg.removeRelatedExpression(this);
				argumentsList.RemoveAt(argumentIndex);
			}
			setExpressionModifiedFlag();
		}
		/// <summary>Removes first occurrences of the arguments
		/// associated with the expression.</summary>
		/// <param name="arguments">the arguments (variadic parameters)
		///                                 comma separated list</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public void removeArguments(params Argument[] arguments) {
			foreach (Argument argument in arguments) {
				if (argument == null)
					continue;
				argumentsList.Remove(argument);
				argument.removeRelatedExpression(this);
			}
			setExpressionModifiedFlag();
		}
		/// <summary>Removes all arguments associated with the expression.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
		public void removeAllArguments() {
			foreach (Argument arg in argumentsList)
				arg.removeRelatedExpression(this);
			argumentsList.Clear();
			setExpressionModifiedFlag();
		}
		/*=================================================
		 *
		 * Constants handling API
		 *
		 *=================================================
		 */
		/// <summary>Adds constants (variadic parameters) to the expression definition.</summary>
		/// <param name="constants">the constants
		///                                 (comma separated list)</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public void addConstants(params Constant[] constants) {
			foreach (Constant constant in constants) {
				if (constant == null)
					continue;
				constantsList.Add(constant);
				constant.addRelatedExpression(this);
			}
			setExpressionModifiedFlag();
		}
		/// <summary>Adds constants to the expression definition.</summary>
		/// <param name="constantsList">the list of constants</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public void addConstants(List<Constant> constantsList) {
			foreach (Constant c in constantsList) {
                this.constantsList.Add(c);
                c.addRelatedExpression(this);
			}
			setExpressionModifiedFlag();
		}
		/// <summary>Enables to define the constant (associated with
		/// the expression) based on the constant name and
		/// constant value.</summary>
		/// <param name="constantName">the constant name</param>
		/// <param name="constantValue">the constant value</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public void defineConstant(String constantName, double constantValue) {
			Constant c = new Constant(constantName, constantValue);
			c.addRelatedExpression(this);
			constantsList.Add(c);
			setExpressionModifiedFlag();
		}
		/// <summary>Gets constant index associated with the expression.</summary>
		/// <param name="constantName">the constant name</param>
		/// <returns>Constant index if constant name was found,
		///             otherwise return Constant.NOT_FOUND.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public int getConstantIndex(String constantName) {
			int constantsNumber = constantsList.Count;
			if (constantsNumber == 0)
				return NOT_FOUND;

			for (int constantIndex = 0; constantIndex < constantsNumber; constantIndex++)
				if (constantsList[constantIndex].getConstantName().Equals(constantName))
                    return constantIndex;

			return NOT_FOUND;
		}
		/// <summary>Gets constant associated with the expression.</summary>
		/// <param name="constantName">the constant name</param>
		/// <returns>Constant if constant name was found,
		///             otherwise return null.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public Constant getConstant(String constantName) {
			int constantIndex = getConstantIndex(constantName);
			if (constantIndex == NOT_FOUND)
				return null;
			return constantsList[constantIndex];
		}
		/// <summary>Gets constant associated with the expression.</summary>
		/// <param name="constantIndex">the constant index</param>
		/// <returns>Constant if the constantIndex is between
		///             0 and the last available constant index
		///             (getConstantsNumber() - 1),
		///             otherwise it returns null.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public Constant getConstant(int constantIndex) {
			if (constantIndex < 0 || constantIndex >= constantsList.Count)
				return null;
			return constantsList[constantIndex];
		}
		/// <summary>Gets number of constants associated with the expression.</summary>
		/// <returns>number of constants (int &gt;= 0)</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public int getConstantsNumber() {
			return constantsList.Count;
		}
		/// <summary>Removes first occurrences of the constants
		/// associated with the expression.</summary>
		/// <param name="constantsNames">the constants names (variadic parameters)
		///                                 comma separated list</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public void removeConstants(params String[] constantsNames) {
			foreach (String constantName in constantsNames) {
				int constantIndex = getConstantIndex(constantName);
				if (constantIndex == NOT_FOUND)
                    continue;
				Constant c = constantsList[constantIndex];
				c.removeRelatedExpression(this);
				constantsList.RemoveAt(constantIndex);
			}
			setExpressionModifiedFlag();
		}
		/// <summary>Removes first occurrences of the constants
		/// associated with the expression</summary>
		/// <param name="constants">the constants (variadic parameters)
		///                                 comma separated list</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public void removeConstants(params Constant[] constants) {
			foreach (Constant constant in constants) {
				if (constant == null)
                    continue;
				constantsList.Remove(constant);
				constant.removeRelatedExpression(this);
				setExpressionModifiedFlag();
			}
		}
		/// <summary>Removes all constants
		/// associated with the expression</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
		public void removeAllConstants() {
			foreach (Constant c in constantsList)
				c.removeRelatedExpression(this);
			constantsList.Clear();
			setExpressionModifiedFlag();
		}
		/*=================================================
		 *
		 * Functions handling API
		 *
		 *=================================================
		 */
		/// <summary>Adds functions (variadic parameters) to the expression definition.</summary>
		/// <param name="functions">the functions
		///                                 (variadic parameters) comma separated list</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		public void addFunctions(params Function[] functions) {
			foreach (Function f in functions) {
				if (f == null)
                    continue;
				functionsList.Add(f);
				if (f.getFunctionBodyType() == Function.BODY_RUNTIME)
					f.addRelatedExpression(this);
			}
			setExpressionModifiedFlag();
		}
		/// <summary>Enables to define the function (associated with
		/// the expression) based on the function name,
		/// function expression string and arguments names (variadic parameters).</summary>
		/// <param name="functionName">the function name</param>
		/// <param name="functionExpressionString">the expression string</param>
		/// <param name="argumentsNames">the function arguments names
		///                                           (variadic parameters)
		///                                           comma separated list</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		public void defineFunction(String functionName, String  functionExpressionString,
				params String[] argumentsNames) {
			Function f = new Function(functionName, functionExpressionString, argumentsNames);
			functionsList.Add(f);
			f.addRelatedExpression(this);
			setExpressionModifiedFlag();
		}
		/// <summary>Gets index of function associated with the expression.</summary>
		/// <param name="functionName">the function name</param>
		/// <returns>Function index if function name was found,
		///             otherwise returns Function.NOT_FOUND</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		public int getFunctionIndex(String functionName) {
			int functionsNumber = functionsList.Count;
			if (functionsNumber == 0)
				return NOT_FOUND;

			for (int functionIndex = 0; functionIndex < functionsNumber; functionIndex++)
				if (functionsList[functionIndex].getFunctionName().Equals(functionName))
					return functionIndex;

			return NOT_FOUND;
		}
		/// <summary>Gets function associated with the expression.</summary>
		/// <param name="functionName">the function name</param>
		/// <returns>Function if function name was found,
		///             otherwise returns null.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		public Function getFunction(String functionName) {
			int functionIndex = getFunctionIndex(functionName);
			if (functionIndex == NOT_FOUND)
				return null;
			return functionsList[functionIndex];
		}
		/// <summary>Gets function associated with the expression.</summary>
		/// <param name="functionIndex">the function index</param>
		/// <returns>Function if function index is between 0 and
		///             the last available function index (getFunctionsNumber()-1),
		///             otherwise returns null.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		public Function getFunction(int functionIndex) {
			if (functionIndex < 0 || functionIndex >= functionsList.Count)
				return null;
			return functionsList[functionIndex];
		}
		/// <summary>Gets number of functions associated with the expression.</summary>
		/// <returns>number of functions (int &gt;= 0)</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		public int getFunctionsNumber() {
			return functionsList.Count;
		}
		/// <summary>Removes first occurrences of the functions
		/// associated with the expression.</summary>
		/// <param name="functionsNames">the functions names (variadic parameters)
		///                                 comma separated list</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		public void removeFunctions(params String[] functionsNames) {
			foreach (String functionName in functionsNames) {
				int functionIndex = getFunctionIndex(functionName);
				if (functionIndex == NOT_FOUND)
                    continue;
				Function f = functionsList[functionIndex];
				f.removeRelatedExpression(this);
				functionsList.Remove(f);
			}
			setExpressionModifiedFlag();
		}
		/// <summary>Removes first occurrences of the functions
		/// associated with the expression.</summary>
		/// <param name="functions">the functions (variadic parameters)
		///                                 comma separated list.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		public void removeFunctions(params Function[] functions) {
			foreach (Function function in functions) {
				if (function == null)
                    continue;
				function.removeRelatedExpression(this);
				functionsList.Remove(function);
			}
			setExpressionModifiedFlag();
		}
		/// <summary>Removes all functions
		/// associated with the expression.</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		public void removeAllFunctions() {
			foreach (Function f in functionsList)
				f.removeRelatedExpression(this);
			functionsList.Clear();
			setExpressionModifiedFlag();
		}
		/*=================================================
		 *
		 * Common methods (supporting calculations)
		 *
		 *=================================================
		 */
		/// <summary>Sets given token to the number type / value.
		/// Method should be called only by the SetDecreaseRemove like methods</summary>
		/// <param name="pos">the position on which token
		///                                 should be updated to the given number</param>
		/// <param name="number">the number</param>
		/// <param name="ulpRound">If true, then if <see cref="org.mariuszgromada.math.mxparser.mXparser.ulpRounding"/> = true
		///                                 intelligent ULP rounding is applied.</param>
		private void setToNumber(int pos, double number, bool ulpRound) {
			Token token = tokensList[pos];
            token.tokenTypeId = ParserSymbol.NUMBER_TYPE_ID;
            token.tokenId = ParserSymbol.NUMBER_ID;
            token.keyWord = ParserSymbol.NUMBER_STR;

            if (!mXparser.ulpRounding || disableRounding || !ulpRound) {
				token.tokenValue = number;
				return;
			}

			if (Double.IsNaN(number) || Double.IsInfinity(number)) {
				token.tokenValue = number;
				return;
			}

			int precision = MathFunctions.ulpDecimalDigitsBefore(number);
			if (precision >= 0)
				token.tokenValue = MathFunctions.roundWithCancel(number, precision, activeCancelId);
			else
				token.tokenValue = number;
		}
		private void setToNumber(int pos, double number) {
			setToNumber(pos, number, false);
		}
		/// <summary>SetDecreaseRemove for 1 arg functions
		///
		/// SetDecreaseRemove like methods are called by the methods
		/// calculating values of the unary operation, binary relations
		/// and functions.
		///
		/// 3 things are done by this type of methods
		/// 1) Set token type to number type / value
		/// 2) Decrease level of the token
		/// 3) Remove no longer needed tokens
		///
		/// For example:
		///
		/// Expression string: 1+cos(0)
		/// will be tokened as follows:
		///
		///   idx   :  0   1    2    3   4   5
		///   token :  1   +   cos   (   0   )
		///   level :  0   0    1    2   2   2
		///
		/// Partitions with the highest level will be handled first.
		/// In the case presented above, it means, that the parenthesis will be removed
		///
		///   idx   :  0   1    2    3
		///   token :  1   +   cos   0
		///   level :  0   0    1    2
		///
		/// Next step is to calculate cos(0) = 1
		///
		/// SetDecreaseRemove like methods
		///
		/// 1) Set cos token to 1 (pos=2, result=1):
		///   idx   :  0   1    2    3
		///   token :  1   +    1    0
		///   level :  0   0    1    2
		///
		/// 2) Decrease level (pos=2):
		///   idx   :  0   1    2    3
		///   token :  1   +    1    0
		///   level :  0   0    0    2
		///
		/// 3) Remove no longer needed tokens (pos+1=3):
		///   idx   :  0   1    2
		///   token :  1   +    1
		///   level :  0   0    0</summary>
		/// <param name="pos">the position on which token
		///                                 should be updated to the given number</param>
		/// <param name="result">the number</param>
		/// <param name="ulpRound">If true, then if <see cref="org.mariuszgromada.math.mxparser.mXparser.ulpRounding"/> = true
		///                                 intelligent ULP rounding is applied.</param>
		private void f1SetDecreaseRemove(int pos, double result, bool ulpRound) {
			setToNumber(pos, result, ulpRound);
			tokensList[pos].tokenLevel--;
			tokensList.RemoveAt(pos+1);
		}
		private void f1SetDecreaseRemove(int pos, double result) {
			f1SetDecreaseRemove(pos, result, false);
		}
		/// <summary>SetDecreaseRemove for 2-args functions
		///
		/// For detailed specification refer to the
		///    f1SetDecreaseRemove()</summary>
		/// <param name="pos">the position on which token
		///                                 should be updated to the given number</param>
		/// <param name="result">the number</param>
		/// <param name="ulpRound">If true, then if <see cref="org.mariuszgromada.math.mxparser.mXparser.ulpRounding"/> = true
		///                                 intelligent ULP rounding is applied.</param>
		private void f2SetDecreaseRemove(int pos, double result, bool ulpRound) {
			setToNumber(pos, result, ulpRound);
			tokensList[pos].tokenLevel--;
			if (tokensList.Count - pos >= 3)
				tokensList.RemoveRange(pos+1, 2);
			else {
				tokensList.RemoveAt(pos+2);
				tokensList.RemoveAt(pos+1);
			}
		}
		private void f2SetDecreaseRemove(int pos, double result) {
			f2SetDecreaseRemove(pos, result, false);
		}
		/// <summary>SetDecreaseRemove for 3-args functions
		///
		/// For detailed specification refer to the
		///    f1SetDecreaseRemove()</summary>
		/// <param name="pos">the position on which token
		///                                 should be updated to the given number</param>
		/// <param name="result">the number</param>
		/// <param name="ulpRound">If true, then if <see cref="org.mariuszgromada.math.mxparser.mXparser.ulpRounding"/> = true
		///                                 intelligent ULP rounding is applied.</param>
		private void f3SetDecreaseRemove(int pos, double result, bool ulpRound) {
			setToNumber(pos, result, ulpRound);
			tokensList[pos].tokenLevel--;
			if (tokensList.Count - pos >= 4)
				tokensList.RemoveRange(pos+1, 3);
			else {
				tokensList.RemoveAt(pos+3);
				tokensList.RemoveAt(pos+2);
				tokensList.RemoveAt(pos+1);
			}
		}
		private void f3SetDecreaseRemove(int pos, double result) {
			f3SetDecreaseRemove(pos, result, false);
		}
		/// <summary>SetDecreaseRemove for operators
		///
		/// For detailed specification refer to the
		///    f1SetDecreaseRemove()</summary>
		/// <param name="pos">the position on which token
		///                                 should be updated to the given number</param>
		/// <param name="result">the number</param>
		/// <param name="ulpRound">If true, then if <see cref="org.mariuszgromada.math.mxparser.mXparser.ulpRounding"/> = true
		///                                 intelligent ULP rounding is applied.</param>
		private void opSetDecreaseRemove(int pos, double result, bool ulpRound) {
			setToNumber(pos, result, ulpRound);
			if (pos > 0 && tokensList.Count - pos >= 2) {
				tokensList[pos-1] = tokensList[pos];
				tokensList.RemoveRange(pos, 2);
			} else {
				tokensList.RemoveAt(pos+1);
				tokensList.RemoveAt(pos-1);
			}
		}
		private void opSetDecreaseRemove(int pos, double result) {
			opSetDecreaseRemove(pos, result, false);
		}
		/// <summary>SetDecreaseRemove for calculus operators.
		///
		/// For detailed specification refer to the
		///    f1SetDecreaseRemove()</summary>
		/// <param name="pos">the position on which token
		///                                 should be updated to the given number</param>
		/// <param name="result">the number</param>
		/// <param name="ulpRound">If true, then if <see cref="org.mariuszgromada.math.mxparser.mXparser.ulpRounding"/> = true
		///                                 intelligent ULP rounding is applied.</param>
		private void calcSetDecreaseRemove(int pos, double result, bool ulpRound) {
			setToNumber(pos, result, ulpRound);
			tokensList[pos].tokenLevel--;
			/*
			 * left parethesis position
			 */
			int lPos = pos+1;
			/*
			 * Evaluate right parenthesis position
			 */
			int rPos = lPos+1;
			while (!(tokensList[rPos].tokenTypeId == ParserSymbol.TYPE_ID
					&& tokensList[rPos].tokenId == ParserSymbol.RIGHT_PARENTHESES_ID
					&& tokensList[rPos].tokenLevel == tokensList[lPos].tokenLevel)) {
				rPos++;
			}
			tokensList.RemoveRange(lPos, rPos + 1 - lPos);
		}
		private void calcSetDecreaseRemove(int pos, double result) {
			calcSetDecreaseRemove(pos, result, false);
		}
		/// <summary>SetDecreaseRemove for special functions.
		///
		/// For detailed specification refer to the
		///    f1SetDecreaseRemove()</summary>
		/// <param name="pos">the position on which token
		///                                 should be updated to the given number</param>
		/// <param name="value">the number</param>
		/// <param name="length">the special function range</param>
		/// <param name="ulpRound">If true, then if <see cref="org.mariuszgromada.math.mxparser.mXparser.ulpRounding"/> = true
		///                                 intelligent ULP rounding is applied.</param>
		private void variadicSetDecreaseRemove(int pos, double value, int length, bool ulpRound) {
			setToNumber(pos, value, ulpRound);
			tokensList[pos].tokenLevel--;
			tokensList.RemoveRange(pos + 1, length);
		}
		private void variadicSetDecreaseRemove(int pos, double value, int length) {
			variadicSetDecreaseRemove(pos, value, length, false);
		}
		/// <summary>If set remove method for the if function.</summary>
		/// <param name="pos">the position</param>
		/// <param name="ifCondition">the result of if condition</param>
		/// <param name="ulpRound">If true, then if <see cref="org.mariuszgromada.math.mxparser.mXparser.ulpRounding"/> = true
		///                                 intelligent ULP rounding is applied.</param>
		private void ifSetRemove(int pos, double ifCondition, bool ulpRound) {
			/*
			 * left parethesis position
			 */
			int lPos = pos+1;
			int ifLevel = tokensList[lPos].tokenLevel;
			/*
			 * Evaluate 1 comma position on the same level
			 */
			int c1Pos = lPos+1;
			while ( !(tokensList[c1Pos].tokenTypeId == ParserSymbol.TYPE_ID
					&& tokensList[c1Pos].tokenId == ParserSymbol.COMMA_ID
					&& tokensList[c1Pos].tokenLevel ==  ifLevel) )
				c1Pos++;
			/*
			 * Evaluate 2 comma position on the same level
			 */
			int c2Pos = c1Pos+1;
			while (	!(tokensList[c2Pos].tokenTypeId == ParserSymbol.TYPE_ID
					&& tokensList[c2Pos].tokenId == ParserSymbol.COMMA_ID
					&& tokensList[c2Pos].tokenLevel ==  ifLevel) )
				c2Pos++;
			/*
			 * Evaluate right parenthesis position
			 */
			int rPos = c2Pos+1;
			while (	!(tokensList[rPos].tokenTypeId == ParserSymbol.TYPE_ID
					&& tokensList[rPos].tokenId == ParserSymbol.RIGHT_PARENTHESES_ID
					&& tokensList[rPos].tokenLevel ==  ifLevel) )
				rPos++;
			if (!Double.IsNaN(ifCondition)) {
				if (ifCondition != 0) {
					setToNumber(c2Pos+1, Double.NaN);
					tokensList[c2Pos+1].tokenLevel = ifLevel;
					removeTokens(c2Pos + 2, rPos - 1);
				} else {
					setToNumber(c1Pos+1, Double.NaN);
					tokensList[c1Pos+1].tokenLevel = ifLevel;
					removeTokens(c1Pos + 2, c2Pos - 1);
				}
			} else {
				setToNumber(c1Pos+1, Double.NaN);
				setToNumber(c2Pos+1, Double.NaN);
				tokensList[c1Pos+1].tokenLevel = ifLevel;
				tokensList[c2Pos+1].tokenLevel = ifLevel;
				removeTokens(c2Pos + 2, rPos - 1);
				removeTokens(c1Pos + 2, c2Pos - 1);
			}
			setToNumber(lPos+1, ifCondition, ulpRound);
			tokensList[lPos+1].tokenLevel = ifLevel;
			removeTokens(lPos + 2, c1Pos - 1);
			tokensList[pos].tokenId = Function3Arg.IF_ID;
		}
		private void removeTokens(int from, int to) {
			if (from < to) {
				tokensList.RemoveRange(from, to - from + 1);
			} else if (from == to)
				tokensList.RemoveAt(from);
		}
		private void removeTokensDescending(int from, int to) {
			if (from >= 0 && to < tokensList.Count)
				removeTokens(from, to);
			else
				for (int p = to; p >= from; p--)
					tokensList.RemoveAt(p);
		}
		private void ifSetRemove(int pos, double ifCondition) {
			ifSetRemove(pos, ifCondition, false);
		}
		/// <summary>Creates string tokens list from the subexpression.</summary>
		/// <returns>tokens list representing requested subexpression.</returns>
		/// <remarks><para>Parameter <c>startPos</c>: start position (index)</para><para>Parameter <c>endPos</c>: end position   (index)</para></remarks>
		private static List<Token> createInitialTokens(int startPos, int endPos, List<Token> tokensList) {
			List<Token> tokens = new List<Token>();
			Token t;
			for (int p = startPos; p<= endPos; p++) {
				t = tokensList[p].clone();
				tokens.Add(t);
			}
			return tokens;
		}
		/// <summary>Return number of functions parameters.</summary>
		/// <param name="pos">the function position</param>
		private int getParametersNumber(int pos, SyntaxParameterCounts counts) {
			int lPpos = pos+1;
			if (lPpos == initialTokens.Count)
				return -1;
			if (initialTokens[lPpos].tokenTypeId != ParserSymbol.TYPE_ID || initialTokens[lPpos].tokenId != ParserSymbol.LEFT_PARENTHESES_ID)
				return -1;

			if (counts != null && counts.tokens == initialTokens) {
				if (!counts.prepared) {
					counts.byOpening = countSyntaxParameters(initialTokens);
					counts.prepared = true;
				}
				if (counts.byOpening != null)
					return counts.byOpening[lPpos];
			}

			int tokenLevel = initialTokens[lPpos].tokenLevel;
			/*
			 * Evaluate right parenthesis position
			 */
			int endPos = lPpos+1;
			while (	!(initialTokens[endPos].tokenTypeId == ParserSymbol.TYPE_ID
					&& initialTokens[endPos].tokenId == ParserSymbol.RIGHT_PARENTHESES_ID
					&& initialTokens[endPos].tokenLevel ==  tokenLevel) )
				endPos++;
			if (endPos == lPpos + 1)
				return 0;
			/*
			 * Evaluate number of parameters by
			 * counting number of ',' between parenthesis
			 */
			int numberOfCommas = 0;
			for (int p = lPpos; p < endPos; p++) {
				Token token = initialTokens[p];
				if (token.tokenTypeId == ParserSymbol.TYPE_ID && token.tokenId == ParserSymbol.COMMA_ID && token.tokenLevel == tokenLevel)
					numberOfCommas++;
			}
			return numberOfCommas + 1;
		}

		private sealed class SyntaxParameterCounts {
			internal readonly List<Token> tokens;
			internal bool prepared;
			internal int[] byOpening;

			internal SyntaxParameterCounts(List<Token> tokens) {
				this.tokens = tokens;
			}
		}

		private static int[] countSyntaxParameters(List<Token> tokens) {
			int[] counts = new int[tokens.Count];
			int[] openings = new int[tokens.Count];
			int depth = 0;
			for (int i = 0; i < tokens.Count; i++) {
				Token token = tokens[i];
				if (token.tokenTypeId != ParserSymbol.TYPE_ID)
					continue;
				if (token.tokenId == ParserSymbol.LEFT_PARENTHESES_ID) {
					if (depth > 0 && token.tokenLevel <= tokens[openings[depth - 1]].tokenLevel)
						return null;
					openings[depth++] = i;
					counts[i] = 1;
				} else if (token.tokenId == ParserSymbol.COMMA_ID || token.tokenId == ParserSymbol.RIGHT_PARENTHESES_ID) {
					// Use the original scan for malformed runtime groups so diagnostics keep their order.
					if (depth == 0 || token.tokenLevel != tokens[openings[depth - 1]].tokenLevel)
						return null;
					int opening = openings[depth - 1];
					if (token.tokenId == ParserSymbol.COMMA_ID)
						counts[opening]++;
					else {
						if (i == opening + 1)
							counts[opening] = 0;
						depth--;
					}
				}
			}
			return depth == 0 ? counts : null;
		}

		/// <summary>Gets / returns argument representing given argument name. If
		/// argument name exists on the list of known arguments
		/// the initial status of the found argument is remembered, otherwise new
		/// argument will be created.</summary>
		/// <param name="argumentName">the argument name</param>
		/// <returns>Argument parameter representing given argument name:</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.ArgumentParameter"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		private ArgumentParameter getParamArgument(String argumentName) {
			ArgumentParameter argParam = new ArgumentParameter();
			argParam.index = getArgumentIndex(argumentName);
			argParam.argument = getArgument(argParam.index);
			argParam.presence = FOUND;
			if (argParam.argument == null) {
				argParam.argument = new Argument(argumentName);
				argumentsList.Add(argParam.argument);
				argParam.index = argumentsList.Count-1;
				argParam.presence = NOT_FOUND;
                return argParam;
			}
			argParam.initialValue = argParam.argument.argumentValue;
			argParam.initialType = argParam.argument.argumentType;
			argParam.argument.argumentValue = argParam.argument.getArgumentValueWithCancel(activeCancelId);
			argParam.argument.argumentType = Argument.FREE_ARGUMENT;
			return argParam;
		}
		/// <summary>Clears argument parameter.</summary>
		/// <param name="argParam">the argument parameter.</param>
		private void clearParamArgument(ArgumentParameter argParam) {
			if (argParam.presence == NOT_FOUND) {
				argumentsList.RemoveAt(argParam.index);
				return;
			}
			argParam.argument.argumentValue = argParam.initialValue;
			argParam.argument.argumentType = argParam.initialType;
		}
		/*=================================================
		 *
		 * Math implementations
		 *
		 *=================================================
		 */
		/// <summary>Free Arguments handling.</summary>
		/// <param name="pos">the token position</param>
		private void FREE_ARGUMENT(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.FREE_ARGUMENT, pos);
			Argument argument = argumentsList[ tokensList[pos].tokenId ];
			bool argumentVerboseMode = argument.getVerboseMode();
			if (verboseMode)
				argument.setVerboseMode();
			setToNumber(pos, argument.getArgumentValueWithCancel(activeCancelId));
			if (!argumentVerboseMode)
				argument.setSilentMode();
		}
		/// <summary>Dependent Arguments handling.</summary>
		/// <param name="pos">the token position</param>
		/// <param name="calcStepsRegister">steps register</param>
		private void DEPENDENT_ARGUMENT(int pos, CalcStepsRegister calcStepsRegister) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.DEPENDENT_ARGUMENT, pos);
			Argument argument = argumentsList[ tokensList[pos].tokenId ];
			bool argumentVerboseMode = argument.getVerboseMode();
			if (verboseMode)
				argument.setVerboseMode();
			/*
			 * Handling possible recursive calls that can change
			 * the structure of the tokens list, i.e.
			 *
			 * Argument x = new Argument("x = 2*y");
			 * Argument y = new Argument("y = 2*x");
			 * x.addDefinitions(y);
			 * y.addDefinitions(x);
			 * x.getArgumentValue();
			 */
			int tokensListSizeBefore = tokensList.Count;
			Token tokenBefore = tokensList[pos];
			double argumentValue = argument.getArgumentValueWithCancel(calcStepsRegister, activeCancelId);
			forwardCalculationError(argument.argumentExpression);
			int tokensListSizeAfter = tokensList.Count;
			if (tokensListSizeBefore == tokensListSizeAfter) {
				Token tokenAfter = tokensList[pos];
				if ((tokenBefore.tokenTypeId == tokenAfter.tokenTypeId) && (tokenBefore.tokenId == tokenAfter.tokenId)) {
					setToNumber(pos, argumentValue);
				}
			}
			if (!argumentVerboseMode)
				argument.setSilentMode();
		}
		/// <summary>User functions handling.</summary>
		/// <param name="pos">the token position</param>
		/// <param name="calcStepsRegister">steps register</param>
		private void USER_FUNCTION(int pos, CalcStepsRegister calcStepsRegister) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.USER_FUNCTION, pos);
			Function function;
			Function fun = functionsList[ tokensList[pos].tokenId ];
			if (fun.getRecursiveMode()) {
				function = fun.clone();
				if (recursionCallsCounter == LOCAL_RECURSION_REJECTED)
					function.functionExpression.rejectLocalRecursion(EvaluationContext.current());
				else
					function.functionExpression.recursionCallsCounter = recursionCallsCounter;
			} else
				function = fun;
			function.functionExpression.UDFVariadicParamsAtRunTime = getNumbers(pos);
			int argsNumber = function.getParametersNumber();
			if (!function.isVariadic)
				for (int argIdx = 0; argIdx < argsNumber; argIdx++)
					function.setArgumentValue(argIdx, tokensList[pos + argIdx + 1].tokenValue);
			bool functionVerboseMode = function.getVerboseMode();
			if (verboseMode)
				function.setVerboseMode();
			/*
			 * Handling possible recursive calls that can change
			 * the structure of the tokens list, i.e.
			 *
			 * Function f = new Function("f(x) = 2*g(x)");
			 * Function g = new Function("g(x) = 2*f(x)");
			 * f.addDefinitions(g);
			 * g.addDefinitions(f);
			 */
			int tokensListSizeBefore = tokensList.Count;
			Token tokenBefore = tokensList[pos];
			double value;
			try {
				value = function.calculateWithCancel(calcStepsRegister, activeCancelId);
			} catch (StackOverflowException) {
				EvaluationContext.current().stopAfterStackOverflow();
				throw;
			}
			if (fun.getRecursiveMode()) {
				if (function.functionExpression.recursionCallsCounter == LOCAL_RECURSION_REJECTED)
					rejectLocalRecursion(EvaluationContext.current());
				else
					recursionCallsCounter = function.functionExpression.recursionCallsCounter;
			}
			forwardCalculationError(function.functionExpression);
			int tokensListSizeAfter = tokensList.Count;
			if (tokensListSizeBefore == tokensListSizeAfter) {
				Token tokenAfter = tokensList[pos];
				if ((tokenBefore.tokenTypeId == tokenAfter.tokenTypeId) && (tokenBefore.tokenId == tokenAfter.tokenId)) {
					setToNumber(pos, value);
					tokensList[pos].tokenLevel--;
					if (argsNumber > 0 && argsNumber < tokensList.Count - pos)
						removeTokens(pos + 1, pos + argsNumber);
					else
						for (int argIdx = argsNumber; argIdx > 0; argIdx--)
							tokensList.RemoveAt(pos + argIdx);
				}
			}
			if (!functionVerboseMode)
				function.setSilentMode();
		}
		/// <summary>User constants handling.</summary>
		/// <param name="pos">the token position</param>
		private void USER_CONSTANT(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.USER_CONSTANT, pos);
			Constant constant = constantsList[ tokensList[pos].tokenId ];
			setToNumber(pos, constant.getConstantValue());
		}
		/// <summary>Recursive arguments handling.</summary>
		/// <param name="pos">the token position</param>
		private void RECURSIVE_ARGUMENT(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.RECURSIVE_ARGUMENT, pos);
			double index = tokensList[pos+1].tokenValue;
			RecursiveArgument argument = (RecursiveArgument)argumentsList[ tokensList[pos].tokenId ];
			bool argumentVerboseMode = argument.getVerboseMode();
			if (verboseMode)
				argument.setVerboseMode();
			double result = argument.getArgumentValueWithCancel(index, activeCancelId);
			forwardCalculationError(argument.argumentExpression);
			f1SetDecreaseRemove(pos, result);
			if (!argumentVerboseMode)
				argument.setSilentMode();
		}
		/// <summary>Constants handling.</summary>
		/// <param name="pos">the token position</param>
		private void CONSTANT(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.CONSTANT, pos);
			double constValue = Double.NaN;
            int constantValueId = tokensList[pos].tokenId;
            if (constantValueId == ConstantValue.NPAR_ID)
                constValue = UDFVariadicParamsAtRunTime.Count;
            else
                constValue = MathConstants.getConstantValue(constantValueId);
            setToNumber(pos, constValue);
		}
		/// <summary>Constants handling.</summary>
		/// <param name="pos">the token position</param>
		private void UNIT(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.UNIT, pos);
            setToNumber(pos, Units.getUnitValue(tokensList[pos].tokenId));
        }
		/// <summary>Random Variables handling.</summary>
		/// <param name="pos">the token position</param>
		private void RANDOM_VARIABLE(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.RANDOM_VARIABLE, pos);
			setToNumber(pos, ProbabilityDistributions.getRandomVariableValueWithCancel(tokensList[pos].tokenId, activeCancelId));
        }
		/// <summary>Gets token value</summary>
		/// <param name="tokenIndex">the token index</param>
		/// <returns>the token value</returns>
		private double getTokenValue(int tokenIndex) {
			return tokensList[tokenIndex].tokenValue;
		}
		/// <summary>Tetration handling.</summary>
		/// <param name="pos">the token position</param>
		private void TETRATION(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.TETRATION, pos);
			double a = getTokenValue(pos - 1);
			double n = getTokenValue(pos + 1);
			opSetDecreaseRemove(pos, MathFunctions.tetrationWithCancel(a, n, activeCancelId), true);
		}
		/// <summary>Power handling.</summary>
		/// <param name="pos">the token position</param>
		private void POWER(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.POWER, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, MathFunctions.powerWithCancel(a, b, activeCancelId), true);
		}
		/// <summary>Modulo handling.</summary>
		/// <param name="pos">the token position</param>
		private void MODULO(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.MODULO, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, MathFunctions.mod(a, b) );
		}
		/// <summary>Division handling.</summary>
		/// <param name="pos">the token position</param>
		private void DIVIDE(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.DIVIDE, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			if (disableRounding) {
				double result = Double.NaN;
				if (b != 0) result = a / b;
				opSetDecreaseRemove(pos, result, true);
			}
			else opSetDecreaseRemove(pos, MathFunctions.div(a, b), true);
		}
		/// <summary>Integer division handling.</summary>
		/// <param name="pos">the token position</param>
		private void DIVIDE_QUOTIENT(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.DIVIDE_QUOTIENT, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, MathFunctions.divQuotient(a, b), true);
		}
		/// <summary>NaN-coalescing handling.</summary>
		/// <param name="pos">the token position</param>
		private void NAN_COALESCE(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.NAN_COALESCE, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, Double.IsNaN(a) ? b : a, false);
		}
		/// <summary>Multiplication handling.</summary>
		/// <param name="pos">the token position</param>
		private void MULTIPLY(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.MULTIPLY, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			if (disableRounding) opSetDecreaseRemove(pos, a * b, true);
			else opSetDecreaseRemove(pos, MathFunctions.multiply(a, b), true);
		}
		/// <summary>Addition handling.</summary>
		/// <param name="pos">the token position</param>
		private void PLUS(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.PLUS, pos);
			Token b = tokensList[pos+1];

			if (pos == 0) {
				if (b.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) {
					setToNumber(pos,b.tokenValue);
					tokensList.RemoveAt(pos+1);
				}	
				return;
			}

			Token a = tokensList[pos-1];
			if (a.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID && b.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID)
				if (disableRounding) opSetDecreaseRemove(pos, a.tokenValue + b.tokenValue, true);
				else opSetDecreaseRemove(pos, MathFunctions.plus(a.tokenValue, b.tokenValue), true);
			else if (b.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) {
				setToNumber(pos,b.tokenValue);
				tokensList.RemoveAt(pos+1);
			}
		}
		/// <summary>Subtraction handling</summary>
		/// <param name="pos">the token position</param>
		private void MINUS(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.MINUS, pos);
			Token b = tokensList[pos+1];

			if (pos == 0) {
				if (b.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) {
					setToNumber(pos,-b.tokenValue);
					tokensList.RemoveAt(pos+1);
				}
				return;
			}

			Token a = tokensList[pos-1];
			if (a.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID && b.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID)
				if (disableRounding) opSetDecreaseRemove(pos, a.tokenValue - b.tokenValue, true);
				else opSetDecreaseRemove(pos, MathFunctions.minus(a.tokenValue, b.tokenValue), true);
			else if (b.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) {
				setToNumber(pos,-b.tokenValue);
				tokensList.RemoveAt(pos+1);
			}
		}
		/// <summary>Logical AND</summary>
		/// <param name="pos">the token position</param>
		private void AND(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.and(a, b) );
		}
		/// <summary>Logical OR</summary>
		/// <param name="pos">the token position</param>
		private void OR(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.or(a, b) );
		}
		/// <summary>Logical NAND</summary>
		/// <param name="pos">the token position</param>
		private void NAND(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.nand(a, b) );
		}
		/// <summary>Logical NOR</summary>
		/// <param name="pos">the token position</param>
		private void NOR(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.nor(a, b) );
		}
		/// <summary>Logical XOR</summary>
		/// <param name="pos">the token position</param>
		private void XOR(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.xor(a, b) );
		}
		/// <summary>Logical IMP</summary>
		/// <param name="pos">the token position</param>
		private void IMP(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.imp(a, b) );
		}
		/// <summary>Logical CIMP</summary>
		/// <param name="pos">the token position</param>
		private void CIMP(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.cimp(a, b) );
		}
		/// <summary>Logical NIMP</summary>
		/// <param name="pos">the token position</param>
		private void NIMP(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.nimp(a, b) );
		}
		/// <summary>Logical CNIMP</summary>
		/// <param name="pos">the token position</param>
		private void CNIMP(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.cnimp(a, b) );
		}
		/// <summary>Logical EQV</summary>
		/// <param name="pos">the token position</param>
		private void EQV(int pos) {
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BooleanAlgebra.eqv(a, b) );
		}
		/// <summary>Logical negation</summary>
		/// <param name="pos">the token position</param>
		private void NEG(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.NEG, pos);
			double a = getTokenValue(pos+1);
			setToNumber(pos, BooleanAlgebra.not(a) );
			tokensList.RemoveAt(pos+1);
		}
		/// <summary>Equality relation.</summary>
		/// <param name="pos">the token position</param>
		private void EQ(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.EQ, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BinaryRelations.eq(a, b) );
		}
		/// <summary>Not equals.</summary>
		/// <param name="pos">the token position</param>
		private void NEQ(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.NEQ, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BinaryRelations.neq(a, b) );
		}
		/// <summary>Lower than.</summary>
		/// <param name="pos">the token position</param>
		private void LT(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.LT, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BinaryRelations.lt(a, b) );
		}
		/// <summary>Greater than.</summary>
		/// <param name="pos">the token position</param>
		private void GT(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.GT, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BinaryRelations.gt(a, b) );
		}
		/// <summary>Lower or equal.</summary>
		/// <param name="pos">the token position</param>
		private void LEQ(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.LEQ, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BinaryRelations.leq(a, b) );
		}
		/// <summary>Greater or equal</summary>
		/// <param name="pos">the token position</param>
		private void GEQ(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.GEQ, pos);
			double a = getTokenValue(pos-1);
			double b = getTokenValue(pos+1);
			opSetDecreaseRemove(pos, BinaryRelations.geq(a, b) );
		}
		/// <summary>Square root as unary left operator</summary>
		/// <param name="pos">the token position</param>
		private void SQUARE_ROOT_OPERATOR(int pos) {
			double a = getTokenValue(pos+1);
			setToNumber(pos, MathFunctions.sqrt(a) );
			tokensList.RemoveAt(pos+1);
		}
		/// <summary>Cube root as unary left operator</summary>
		/// <param name="pos">the token position</param>
		private void CUBE_ROOT_OPERATOR(int pos) {
			double a = getTokenValue(pos+1);
			setToNumber(pos, MathFunctions.root(3, a) );
			tokensList.RemoveAt(pos+1);
		}
		/// <summary>Fourth root as unary left operator</summary>
		/// <param name="pos">the token position</param>
		private void FOURTH_ROOT_OPERATOR(int pos) {
			double a = getTokenValue(pos+1);
			setToNumber(pos, MathFunctions.root(4, a) );
			tokensList.RemoveAt(pos+1);
		}
		/// <summary>Bitwise COMPL</summary>
		/// <param name="pos">the token position</param>
		private void BITWISE_COMPL(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.BITWISE_COMPL, pos);
			long a = (long)getTokenValue(pos + 1);
			setToNumber(pos, ~a);
			tokensList.RemoveAt(pos + 1);
		}
		/// <summary>Bitwise AND</summary>
		/// <param name="pos">the token position</param>
		private void BITWISE_AND(int pos) {
			long a = (long)getTokenValue(pos - 1);
			long b = (long)getTokenValue(pos + 1);
			opSetDecreaseRemove(pos, a & b);
		}
		/// <summary>Bitwise OR</summary>
		/// <param name="pos">the token position</param>
		private void BITWISE_OR(int pos) {
			long a = (long)getTokenValue(pos - 1);
			long b = (long)getTokenValue(pos + 1);
			opSetDecreaseRemove(pos, a | b);
		}
		/// <summary>Bitwise XOR</summary>
		/// <param name="pos">the token position</param>
		private void BITWISE_XOR(int pos) {
			long a = (long)getTokenValue(pos - 1);
			long b = (long)getTokenValue(pos + 1);
			opSetDecreaseRemove(pos, a ^ b);
		}
		/// <summary>Bitwise NAND</summary>
		/// <param name="pos">the token position</param>
		private void BITWISE_NAND(int pos) {
			long a = (long)getTokenValue(pos-1);
			long b = (long)getTokenValue(pos+1);
			opSetDecreaseRemove(pos, ~(a & b));
		}
		/// <summary>Bitwise NOR</summary>
		/// <param name="pos">the token position</param>
		private void BITWISE_NOR(int pos) {
			long a = (long)getTokenValue(pos-1);
			long b = (long)getTokenValue(pos+1);
			opSetDecreaseRemove(pos, ~(a | b));
		}
		/// <summary>Bitwise NOR</summary>
		/// <param name="pos">the token position</param>
		private void BITWISE_XNOR(int pos) {
			long a = (long)getTokenValue(pos-1);
			long b = (long)getTokenValue(pos+1);
			opSetDecreaseRemove(pos, ~(a ^ b));
		}
		/// <summary>Bitwise LEFT SHIFT</summary>
		/// <param name="pos">the token position</param>
		private void BITWISE_LEFT_SHIFT(int pos) {
			int a = (int)getTokenValue(pos - 1);
            int b = (int)getTokenValue(pos + 1);
			opSetDecreaseRemove(pos, a << b);
		}
		/// <summary>Bitwise RIGHT SHIFT</summary>
		/// <param name="pos">the token position</param>
		private void BITWISE_RIGHT_SHIFT(int pos) {
            int a = (int)getTokenValue(pos - 1);
            int b = (int)getTokenValue(pos + 1);
			opSetDecreaseRemove(pos, a >> b);
		}
		/// <summary>Sine function</summary>
		/// <param name="pos">the token position</param>
		private void SIN(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.sin(a) );
		}
		/// <summary>Cosine / Trigonometric functions
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void COS(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.cos(a) );
		}
		/// <summary>Tangent / Trigonometric functions
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void TAN(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.tan(a) );
		}
		/// <summary>Cotangent / Trigonometric functions
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void CTAN(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.ctan(a) );
		}
		/// <summary>Secant / Trigonometric functions
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void SEC(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.sec(a) );
		}
		/// <summary>Cosecant / Trigonometric functions
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void COSEC(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.cosec(a) );
		}
		/// <summary>Arcus sine / Inverse trigonometric functions
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ASIN(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.asin(a) );
		}
		/// <summary>Arcus cosine / Inverse trigonometric functions
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ACOS(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.acos(a) );
		}
		/// <summary>Arcus tangent / Inverse trigonometric functions
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ATAN(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.atan(a) );
		}
		/// <summary>2-argument arctangent.</summary>
		private void ATAN2(int pos) {
			double y = getTokenValue(pos+1);
			double x = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.atan2(y, x));
		}
		/// <summary>Arcus cotangent / Inverse trigonometric functions
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ACTAN(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.actan(a) );
		}
		/// <summary>Natural logarithm (base e)
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void LN(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.ln(a) );
		}
		/// <summary>Logarithm - base 2
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void LOG2(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.log2(a) );
		}
		/// <summary>Logarithm - base 10
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void LOG10(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.log10(a) );
		}
		/// <summary>Converts degrees to radius
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void RAD(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.rad(a) );
		}
		/// <summary>Exponential function
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void EXP(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.exp(a) );
		}
		/// <summary>Square root
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void SQRT(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.sqrt(a) );
		}
		/// <summary>Hyperbolic sine
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void SINH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.sinh(a) );
		}
		/// <summary>Hyperbolic cosine
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void COSH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.cosh(a) );
		}
		/// <summary>Hyperbolic tangent
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void TANH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.tanh(a) );
		}
		/// <summary>Hyperbolic cotangent
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void COTH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.coth(a) );
		}
		/// <summary>Hyperbolic secant
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void SECH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.sech(a) );
		}
		/// <summary>Hyperbolic cosecant
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void CSCH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.csch(a) );
		}
		/// <summary>Converts radians to degrees
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void DEG(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.deg(a) );
		}
		/// <summary>Absolut value
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ABS(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.abs(a) );
		}
		/// <summary>Signum function
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void SGN(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.sgn(a) );
		}
		/// <summary>Floor function
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void FLOOR(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.floor(a) );
		}
		/// <summary>Ceil function
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void CEIL(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.ceil(a) );
		}
		/// <summary>Arcus hyperbolic sine
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ARSINH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.arsinh(a) );
		}
		/// <summary>Arcus hyperbolic cosine
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ARCOSH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.arcosh(a) );
		}
		/// <summary>Arcus hyperbolic tangent
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ARTANH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.artanh(a) );
		}
		/// <summary>Arcus hyperbolic cotangent
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ARCOTH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.arcoth(a) );
		}
		/// <summary>Arcus hyperbolic secant
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ARSECH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.arsech(a) );
		}
		/// <summary>Arcus hyperbolic cosecant
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ARCSCH(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.arcsch(a) );
		}
		/// <summary>SA / sinc normalized</summary>
		/// <param name="pos">the token position</param>
		private void SA(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.sa(a) );
		}
		/// <summary>Sinc unnormalized</summary>
		/// <param name="pos">the token position</param>
		private void SINC(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.sinc(a) );
		}
		/// <summary>Bell numbers</summary>
		/// <param name="pos">the token position</param>
		private void BELL_NUMBER(int pos) {
			double n = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.bellNumberWithCancel(n, activeCancelId) );
		}
		/// <summary>Lucas numbers</summary>
		/// <param name="pos">the token position</param>
		private void LUCAS_NUMBER(int pos) {
			double n = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.lucasNumberWithCancel(n, activeCancelId) );
		}
		/// <summary>Fibonacci numbers</summary>
		/// <param name="pos">the token position</param>
		private void FIBONACCI_NUMBER(int pos) {
			double n = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.fibonacciNumberWithCancel(n, activeCancelId) );
		}
		private void CATALAN_NUMBER(int pos) {
			double n = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.catalanNumberWithCancel(n, activeCancelId) );
		}
		/// <summary>Harmonic numbers</summary>
		/// <param name="pos">the token position</param>
		private void HARMONIC_NUMBER(int pos) {
			double n = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, MathFunctions.ordinaryHarmonicNumberWithCancel(n, activeCancelId) );
		}
		/// <summary>Prime test</summary>
		/// <param name="pos">the token position</param>
		private void IS_PRIME(int pos) {
			double n = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, NumberTheory.primeTestWithCancel(n, activeCancelId));
		}
		/// <summary>Prime counting</summary>
		/// <param name="pos">the token position</param>
		private void PRIME_COUNT(int pos) {
			double n = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, NumberTheory.primeCountWithCancel(n, activeCancelId));
		}
		/// <summary>Exponential integral function</summary>
		/// <param name="pos">the token position</param>
		private void EXP_INT(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.exponentialIntegralEiWithCancel(x, activeCancelId));
		}
		/// <summary>Logarithmic exponential integral function</summary>
		/// <param name="pos">the token position</param>
		private void LOG_INT(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.logarithmicIntegralLiWithCancel(x, activeCancelId));
		}
		/// <summary>Offset logarithmic exponential integral function</summary>
		/// <param name="pos">the token position</param>
		private void OFF_LOG_INT(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.offsetLogarithmicIntegralLiWithCancel(x, activeCancelId));
		}
		/// <summary>Factorilal function
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void FACT(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.FACT, pos);
			double a = getTokenValue(pos-1);
			setToNumber(pos, MathFunctions.factorialWithCancel(a, activeCancelId));
			tokensList.RemoveAt(pos-1);
		}
		/// <summary>Percentage
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void PERC(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.PERC, pos);
			double a = getTokenValue(pos - 1);
			setToNumber(pos, MathFunctions.multiply(a, Units.PERC));
			tokensList.RemoveAt(pos - 1);
		}
		/// <summary>Negation
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void NOT(int pos) {
			double a = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, BooleanAlgebra.not(a) );
		}
		/// <summary>Gauss error function</summary>
		/// <param name="pos">the token position</param>
		private void GAUSS_ERF(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.erf(x));
		}
		/// <summary>Gauss complementary error function</summary>
		/// <param name="pos">the token position</param>
		private void GAUSS_ERFC(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.erfc(x));
		}
		/// <summary>Inverse of Gauss error function</summary>
		/// <param name="pos">the token position</param>
		private void GAUSS_ERF_INV(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.erfInv(x));
		}
		/// <summary>Inverse of Gauss complementary error function</summary>
		/// <param name="pos">the token position</param>
		private void GAUSS_ERFC_INV(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.erfcInv(x));
		}
		/// <summary>Unit in The Last Place
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ULP(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, MathFunctions.ulp(x));
		}
		/// <summary>Is Not-a-Number
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ISNAN(int pos) {
			double x = getTokenValue(pos + 1);
			if (Double.IsNaN(x))
				f1SetDecreaseRemove(pos, BooleanAlgebra.TRUE);
			else
				f1SetDecreaseRemove(pos, BooleanAlgebra.FALSE);
		}
		/// <summary>Number of digits in base 10
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void NDIG10(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, NumberTheory.numberOfDigits(x));
		}
		/// <summary>Number of prime factors - distinct
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void NFACT(int pos) {
			double n = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, NumberTheory.numberOfPrimeFactorsWithCancel(n, activeCancelId));
		}
		/// <summary>Arcuus secant
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ARCSEC(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, MathFunctions.asec(x));
		}
		/// <summary>Arcuus cosecant
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void ARCCSC(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, MathFunctions.acosec(x));
		}
		/// <summary>Gamma special function
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void GAMMA(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.gammaWithCancel(x, activeCancelId));
		}
		/// <summary>Lambert-W special function, principal branch 0
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void LAMBERT_W0(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.lambertWWithCancel(x, 0, activeCancelId));
		}
		/// <summary>Lambert-W special function, branch = -1
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void LAMBERT_W1(int pos) {
			double x = getTokenValue(pos + 1);
			f1SetDecreaseRemove(pos, SpecialFunctions.lambertWWithCancel(x, -1, activeCancelId));
		}
		/// <summary>Signum of Gamma special function
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void SGN_GAMMA(int pos) {
			double x = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, SpecialFunctions.sgnGammaWithCancel(x, activeCancelId) );
		}
		/// <summary>Log Gamma special function
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void LOG_GAMMA(int pos) {
			double x = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, SpecialFunctions.logGammaWithCancel(x, activeCancelId) );
		}
		/// <summary>Digamma special function
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void DI_GAMMA(int pos) {
			double x = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, SpecialFunctions.diGammaWithCancel(x, activeCancelId) );
		}
		/// <summary>User Defined Variadic function param value
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void UDF_PARAM(int pos) {
			double value = Double.NaN;
            if (UDFVariadicParamsAtRunTime != null) {
				double x = getTokenValue(pos+1);
				int npar = UDFVariadicParamsAtRunTime.Count;
				if (!Double.IsNaN(x) && !Double.IsPositiveInfinity(x) && !Double.IsNegativeInfinity(x)) {
					int i = (int)MathFunctions.integerPart(x);
					if (i == 0) {
						value = npar;
					} else if (i > 0) {
						if (i <= npar)
							value = UDFVariadicParamsAtRunTime[i - 1];
					} else if (i >= -npar) {
						value = UDFVariadicParamsAtRunTime[npar + i];
					}
				}
			}
			f1SetDecreaseRemove(pos, value);
		}
		private void RND_STUDENT_T(int pos) {
			double v = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, ProbabilityDistributions.rndStudentTWithCancel(v, activeCancelId) );
		}
		private void RND_CHI2(int pos) {
			double k = getTokenValue(pos+1);
			f1SetDecreaseRemove(pos, ProbabilityDistributions.rndChiSquaredWithCancel(k, activeCancelId) );
		}
		/// <summary>Logarithm
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void LOG(int pos) {
			double b = getTokenValue(pos+1);
			double a = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.log(a, b) );
		}
		/// <summary>Creates ArraList&lt;Double&gt; containing function parameters</summary>
		/// <param name="pos">the function position</param>
		/// <returns>List of function parameters.</returns>
		private double[] getNumbersArray(int pos) {
			int end = pos;
			int lastIndex = tokensList.Count - 1;
			do {
				Token token = tokensList[end + 1];
				if (token.tokenTypeId != ParserSymbol.NUMBER_TYPE_ID || token.tokenId != ParserSymbol.NUMBER_ID)
					break;
				end++;
			} while (end < lastIndex);
			double[] numbers = new double[end - pos];
			for (int i = 0; i < numbers.Length; i++)
				numbers[i] = tokensList[pos + i + 1].tokenValue;
			return numbers;
		}

		private List<Double> getNumbers(int pos) {
			List<Double> numbers = new List<Double>();
			int pn = pos;
			int lastIndex = tokensList.Count - 1;
			bool isNumber;
			bool end = false;
			do {
				pn++;
				Token t = tokensList[pn];
				isNumber = false;
				if (t.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID && t.tokenId == ParserSymbol.NUMBER_ID) {
					isNumber = true;
					numbers.Add(t.tokenValue);
				}
				if (pn == lastIndex || !isNumber)
					end = true;
			} while (!end);
			return numbers;
		}
		/// <summary>Modulo
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void MOD(int pos) {
			double a = getTokenValue(pos+1);
			double b = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.mod(a, b) );
		}
		/// <summary>Binomial Coefficient</summary>
		/// <param name="pos">the token position</param>
		private void BINOM_COEFF(int pos) {
			double n = getTokenValue(pos+1);
			double k = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.binomCoeffWithCancel(n,k, activeCancelId) );
		}
		/// <summary>Number of permutations</summary>
		/// <param name="pos">the token position</param>
		private void PERMUTATIONS(int pos) {
			double n = getTokenValue(pos+1);
			double k = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.numberOfPermutationsWithCancel(n, k, activeCancelId) );
		}
		/// <summary>Beta special function</summary>
		/// <param name="pos">the token position</param>
		private void BETA(int pos) {
			double x = getTokenValue(pos+1);
			double y = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, SpecialFunctions.betaWithCancel(x, y, activeCancelId) );
		}
		/// <summary>Log beta special function</summary>
		/// <param name="pos">the token position</param>
		private void LOG_BETA(int pos) {
			double x = getTokenValue(pos+1);
			double y = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, SpecialFunctions.logBetaWithCancel(x, y, activeCancelId) );
		}
		private void PDF_STUDENT_T(int pos) {
			double x = getTokenValue(pos+1);
			double v = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.pdfStudentTWithCancel(x, v, activeCancelId) );
		}
		private void CDF_STUDENT_T(int pos) {
			double x = getTokenValue(pos+1);
			double v = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.cdfStudentTWithCancel(x, v, activeCancelId) );
		}
		private void QNT_STUDENT_T(int pos) {
			double p = getTokenValue(pos+1);
			double v = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.qntStudentTWithCancel(p, v, activeCancelId) );
		}
		private void PDF_CHI2(int pos) {
			double x = getTokenValue(pos+1);
			double k = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.pdfChiSquaredWithCancel(x, k, activeCancelId) );
		}
		private void CDF_CHI2(int pos) {
			double x = getTokenValue(pos+1);
			double k = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.cdfChiSquaredWithCancel(x, k, activeCancelId) );
		}
		private void QNT_CHI2(int pos) {
			double p = getTokenValue(pos+1);
			double k = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.qntChiSquaredWithCancel(p, k, activeCancelId) );
		}
	/// <summary>Bernoulli Number</summary>
	/// <param name="pos">the token position</param>
		private void BERNOULLI_NUMBER(int pos) {
			double m = getTokenValue(pos+1);
			double n = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.bernoulliNumberWithCancel(m, n, activeCancelId) );
		}
		/// <summary>Stirling number of the first kind</summary>
		/// <param name="pos">the token position</param>
		private void STIRLING1_NUMBER(int pos) {
			double n = getTokenValue(pos+1);
			double k = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.Stirling1NumberWithCancel(n, k, activeCancelId) );
		}
		/// <summary>Stirling number of the second kind.</summary>
		/// <param name="pos">the token position</param>
		private void STIRLING2_NUMBER(int pos) {
			double n = getTokenValue(pos+1);
			double k = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.Stirling2NumberWithCancel(n, k, activeCancelId) );
		}
		/// <summary>Worpitzky number.</summary>
		/// <param name="pos">the token position</param>
		private void WORPITZKY_NUMBER(int pos) {
			double n = getTokenValue(pos+1);
			double k = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.worpitzkyNumberWithCancel(n, k, activeCancelId) );
		}
		/// <summary>Euler number</summary>
		/// <param name="pos">the token position</param>
		private void EULER_NUMBER(int pos) {
			double n = getTokenValue(pos+1);
			double k = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.eulerNumberWithCancel(n, k, activeCancelId) );
		}
		/// <summary>Kronecker delta</summary>
		/// <param name="pos">the token position</param>
		private void KRONECKER_DELTA(int pos) {
			double i = getTokenValue(pos+1);
			double j = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.kroneckerDelta(i, j) );
		}
		/// <summary>Euler polynomial</summary>
		/// <param name="pos">the token position</param>
		private void EULER_POLYNOMIAL(int pos) {
			double m = getTokenValue(pos+1);
			double x = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.eulerPolynomialWithCancel(m, x, activeCancelId) );
		}
		/// <summary>Harmonic numbers</summary>
		/// <param name="pos">the token position</param>
		private void HARMONIC2_NUMBER(int pos) {
			double x = getTokenValue(pos+1);
			double n = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, MathFunctions.generalizedHarmonicNumberWithCancel(x, n, activeCancelId) );
		}
		/// <summary>Decimal rounding</summary>
		/// <param name="pos">the token position</param>
		private void ROUND(int pos) {
			double value = getTokenValue(pos + 1);
			int places = (int)getTokenValue(pos + 2);
			f2SetDecreaseRemove(pos, MathFunctions.roundWithCancel(value, places, activeCancelId));
		}
		/// <summary>Random number - Uniform Continuous distribution</summary>
		/// <param name="pos">the token position</param>
		private void RND_VAR_UNIFORM_CONT(int pos) {
			double a = getTokenValue(pos + 1);
			double b = getTokenValue(pos + 2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.rndUniformContinuous(a, b, ProbabilityDistributions.readRandomGenerator()));
		}
		/// <summary>Random number - Uniform Discrete distribution</summary>
		/// <param name="pos">the token position</param>
		private void RND_VAR_UNIFORM_DISCR(int pos) {
			double a = getTokenValue(pos + 1);
			double b = getTokenValue(pos + 2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.rndInteger(a, b, ProbabilityDistributions.readRandomGenerator()));
		}
		/// <summary>Random number - Normal distribution</summary>
		/// <param name="pos">the token position</param>
		private void RND_NORMAL(int pos) {
			double mean = getTokenValue(pos + 1);
			double stddev = getTokenValue(pos + 2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.rndNormalWithCancel(mean, stddev, ProbabilityDistributions.readRandomGenerator(), activeCancelId));
		}
		/// <summary>Random number - Snedecor's F distribution (F-distribution or F-ratio, also known as Fisher–Snedecor distribution)</summary>
		/// <param name="pos">the token position</param>
		private void RND_F_SNEDECOR(int pos) {
			double d1 = getTokenValue(pos+1);
			double d2 = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, ProbabilityDistributions.rndSnedecordFWithCancel(d1, d2, activeCancelId) );
		}
		/// <summary>Number of digits in given numeral system</summary>
		/// <param name="pos">the token position</param>
		private void NDIG(int pos) {
			double number = getTokenValue(pos + 1);
			double numeralSystemBase = getTokenValue(pos + 2);
			f2SetDecreaseRemove(pos, NumberTheory.numberOfDigitsWithCancel(number, numeralSystemBase, activeCancelId));
		}
		/// <summary>Digit at position - base 10 numeral system</summary>
		/// <param name="pos">the token position</param>
		private void DIGIT10(int pos) {
			double number = getTokenValue(pos + 1);
			double position = getTokenValue(pos + 2);
			f2SetDecreaseRemove(pos, NumberTheory.decimalDigitAtPositionWithCancel(number, position, activeCancelId));
		}
		/// <summary>Prime factor value</summary>
		/// <param name="pos">the token position</param>
		private void FACTVAL(int pos) {
			double number = getTokenValue(pos + 1);
			double id = getTokenValue(pos + 2);
			f2SetDecreaseRemove(pos, NumberTheory.primeFactorValueWithCancel(number, id, activeCancelId));
		}
		/// <summary>Prime factor value exponent</summary>
		/// <param name="pos">the token position</param>
		private void FACTEXP(int pos) {
			double number = getTokenValue(pos + 1);
			double id = getTokenValue(pos + 2);
			f2SetDecreaseRemove(pos, NumberTheory.primeFactorExponentWithCancel(number, id, activeCancelId));
		}
		/// <summary>Nth order root</summary>
		/// <param name="pos">the token position</param>
		private void ROOT(int pos) {
			double n = getTokenValue(pos + 1);
			double x = getTokenValue(pos + 2);
			f2SetDecreaseRemove(pos, MathFunctions.root(n, x));
		}
		/// <summary>Lower incomplete special Gamma function</summary>
		/// <param name="pos">the token position</param>
		private void INC_GAMMA_LOWER(int pos) {
			double s = getTokenValue(pos+1);
			double x = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, SpecialFunctions.incompleteGammaLowerWithCancel(s, x, activeCancelId) );
		}
		/// <summary>Upper incomplete special Gamma function</summary>
		/// <param name="pos">the token position</param>
		private void INC_GAMMA_UPPER(int pos) {
			double s = getTokenValue(pos+1);
			double x = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, SpecialFunctions.incompleteGammaUpperWithCancel(s, x, activeCancelId) );
		}
		/// <summary>Lower regularized special Gamma function</summary>
		/// <param name="pos">the token position</param>
		private void REG_GAMMA_LOWER(int pos) {
			double s = getTokenValue(pos+1);
			double x = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, SpecialFunctions.regularizedGammaLowerPWithCancel(s, x, activeCancelId) );
		}
		/// <summary>Lower regularized special Gamma function</summary>
		/// <param name="pos">the token position</param>
		private void REG_GAMMA_UPPER(int pos) {
			double s = getTokenValue(pos+1);
			double x = getTokenValue(pos+2);
			f2SetDecreaseRemove(pos, SpecialFunctions.regularizedGammaUpperQWithCancel(s, x, activeCancelId) );
		}
		/// <summary>IF function</summary>
		/// <param name="pos">the token position</param>
		private void IF_CONDITION(int pos) {
            if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.IF_CONDITION, pos);
            /*
			 * Get condition string
			 * 1st parameter
			 * The goal is to avoid calculation
			 * of not needed part of IF function
			 * Example: If(1=1, 2, sin(3) ) - here sin(3) does not
			 * require to be calculated.
			 */
            List<FunctionParameter> ifParams = ExpressionUtils.getFunctionParameters(pos, tokensList, ExpressionUtils.ParameterContents.FIRST);
			FunctionParameter ifParam = ifParams[0];
			Expression ifExp = new Expression(ifParam.paramStr, ifParam.tokens, argumentsList, functionsList, constantsList, KEEP_ROUNDING_SETTINGS, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
			if (verboseMode)
				ifExp.setVerboseMode();
			ifSetRemove(pos, ifExp.calculateWithCancel(activeCancelId));
		}
		/// <summary>IFF function</summary>
		/// <param name="pos">the token position</param>
		private void IFF(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.IFF, pos);
			/*
			 * Get condition string
			 * 1st parameter
			 */
			List<FunctionParameter> iffParams = ExpressionUtils.getFunctionParameters(pos, tokensList, ExpressionUtils.ParameterContents.CONDITIONS);
			FunctionParameter iffParam = iffParams[0];
			int parametersNumber = iffParams.Count;
			int trueParamNumber;
			int paramNumber;
			paramNumber = 1;
			Expression iffExp;
			double iffValue = 0;
			bool iffCon = true;
			do {
				iffExp = new Expression(iffParam.paramStr, iffParam.tokens, argumentsList, functionsList, constantsList, KEEP_ROUNDING_SETTINGS, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				if (verboseMode)
					iffExp.setVerboseMode();
				iffCon = true;
				iffValue = iffExp.calculateWithCancel(activeCancelId);
				if (iffValue == 0 || Double.IsNaN(iffValue)) {
						paramNumber += 2;
						iffCon = false;
						if (paramNumber < parametersNumber)
							iffParam = iffParams[paramNumber-1];
				}
			} while ( (!iffCon) && (paramNumber < parametersNumber) );
			int from;
			int to;
			int p;
			if (iffCon) {
				trueParamNumber = paramNumber+1;
				from = pos+1;
				to = iffParams[parametersNumber-1].toIndex+1;
				tokensList[from].tokenLevel--;
				tokensList[to].tokenLevel--;
				if (trueParamNumber < parametersNumber) {
					to = iffParams[parametersNumber-1].toIndex;
					from = iffParams[trueParamNumber].fromIndex-1;
					removeTokensDescending(from, to);
				}
				from = iffParams[trueParamNumber-1].fromIndex;
				to = iffParams[trueParamNumber-1].toIndex;
				for (p = from; p <= to; p++)
					tokensList[p].tokenLevel--;
				to = from-1;
				from = pos;
				if (from >= 0 && to < tokensList.Count) {
					removeTokens(pos + 2, to);
					if (to >= pos)
						tokensList.RemoveAt(pos);
				} else
					for (p = to; p >= from; p--)
						if (p != pos + 1)
							tokensList.RemoveAt(p);
			} else {
				to = iffParams[parametersNumber-1].toIndex+1;
				from = pos+1;
				removeTokensDescending(from, to);
				setToNumber(pos, Double.NaN);
				tokensList[pos].tokenLevel--;
			}
		}
		/// <summary>IF
		/// Sets tokens to number token</summary>
		/// <param name="pos">token index (position)</param>
		private void IF(int pos) {
			double ifCondition = tokensList[pos+1].tokenValue;
			double ifTrue = tokensList[pos+2].tokenValue;
			double ifFalse = tokensList[pos+3].tokenValue;
			double result = ifFalse;
			if (ifCondition != 0)
				result = ifTrue;
			if (Double.IsNaN(ifCondition))
				result = Double.NaN;
			f3SetDecreaseRemove(pos, result );
		}
		/// <summary>Characteristic function (a,b)</summary>
		/// <param name="pos">the token position</param>
		private void CHI(int pos) {
			double x = getTokenValue(pos+1);
			double a = getTokenValue(pos+2);
			double b = getTokenValue(pos+3);
			f3SetDecreaseRemove(pos, MathFunctions.chi(x, a, b) );
		}
		/// <summary>Characteristic function [a,b]</summary>
		/// <param name="pos">the token position</param>
		private void CHI_LR(int pos) {
			double x = getTokenValue(pos+1);
			double a = getTokenValue(pos+2);
			double b = getTokenValue(pos+3);
			f3SetDecreaseRemove(pos, MathFunctions.chi_LR(x, a, b) );
		}
		/// <summary>Characteristic function [a,b)</summary>
		/// <param name="pos">the token position</param>
		private void CHI_L(int pos) {
			double x = getTokenValue(pos+1);
			double a = getTokenValue(pos+2);
			double b = getTokenValue(pos+3);
			f3SetDecreaseRemove(pos, MathFunctions.chi_L(x, a, b) );
		}
		/// <summary>Characteristic function (a,b]</summary>
		/// <param name="pos">the token position</param>
		private void CHI_R(int pos) {
			double x = getTokenValue(pos + 1);
			double a = getTokenValue(pos + 2);
			double b = getTokenValue(pos + 3);
			f3SetDecreaseRemove(pos, MathFunctions.chi_R(x, a, b));
		}
		/// <summary>Probability Distribution Function - Uniform Continuous distribution</summary>
		/// <param name="pos">the token position</param>
		private void PDF_UNIFORM_CONT(int pos) {
			double x = getTokenValue(pos + 1);
			double a = getTokenValue(pos + 2);
			double b = getTokenValue(pos + 3);
			f3SetDecreaseRemove(pos, ProbabilityDistributions.pdfUniformContinuous(x, a, b));
		}
		/// <summary>Cumulative Distribution Function - Uniform Continuous distribution</summary>
		/// <param name="pos">the token position</param>
		private void CDF_UNIFORM_CONT(int pos) {
			double x = getTokenValue(pos + 1);
			double a = getTokenValue(pos + 2);
			double b = getTokenValue(pos + 3);
			f3SetDecreaseRemove(pos, ProbabilityDistributions.cdfUniformContinuous(x, a, b));
		}
		/// <summary>Quantile Function - Uniform Continuous distribution</summary>
		/// <param name="pos">the token position</param>
		private void QNT_UNIFORM_CONT(int pos) {
			double q = getTokenValue(pos + 1);
			double a = getTokenValue(pos + 2);
			double b = getTokenValue(pos + 3);
			f3SetDecreaseRemove(pos, ProbabilityDistributions.qntUniformContinuous(q, a, b));
		}
		/// <summary>Probability Distribution Function - Normal distribution</summary>
		/// <param name="pos">the token position</param>
		private void PDF_NORMAL(int pos) {
			double x = getTokenValue(pos + 1);
			double mean = getTokenValue(pos + 2);
			double stddev = getTokenValue(pos + 3);
			f3SetDecreaseRemove(pos, ProbabilityDistributions.pdfNormal(x, mean, stddev));
		}
		/// <summary>Cumulative Distribution Function - Normal distribution</summary>
		/// <param name="pos">the token position</param>
		private void CDF_NORMAL(int pos) {
			double x = getTokenValue(pos + 1);
			double mean = getTokenValue(pos + 2);
			double stddev = getTokenValue(pos + 3);
			f3SetDecreaseRemove(pos, ProbabilityDistributions.cdfNormal(x, mean, stddev));
		}
		/// <summary>Quantile Function - Normal distribution</summary>
		/// <param name="pos">the token position</param>
		private void QNT_NORMAL(int pos) {
			double q = getTokenValue(pos + 1);
			double mean = getTokenValue(pos + 2);
			double stddev = getTokenValue(pos + 3);
			f3SetDecreaseRemove(pos, ProbabilityDistributions.qntNormal(q, mean, stddev));
		}
		/// <summary>Probability Distribution Function - Snedecor's F distribution</summary>
		/// <param name="pos">the token position</param>
		private void PDF_F_SNEDECOR(int pos) {
			double x = getTokenValue(pos+1);
			double d1 = getTokenValue(pos+2);
			double d2 = getTokenValue(pos+3);
			f3SetDecreaseRemove(pos, ProbabilityDistributions.pdfSnedecordFWithCancel(x, d1, d2, activeCancelId) );
		}
		/// <summary>Cumulative Distribution Function - Snedecor's F distribution</summary>
		/// <param name="pos">the token position</param>
		private void CDF_F_SNEDECOR(int pos) {
			double x = getTokenValue(pos+1);
			double d1 = getTokenValue(pos+2);
			double d2 = getTokenValue(pos+3);
			f3SetDecreaseRemove(pos, ProbabilityDistributions.cdfSnedecordFWithCancel(x, d1, d2, activeCancelId) );
		}
		/// <summary>Quantile Function - Snedecor's F distribution</summary>
		/// <param name="pos">the token position</param>
		private void QNT_F_SNEDECOR(int pos) {
			double p = getTokenValue(pos+1);
			double d1 = getTokenValue(pos+2);
			double d2 = getTokenValue(pos+3);
			f3SetDecreaseRemove(pos, ProbabilityDistributions.qntSnedecordFWithCancel(p, d1, d2, activeCancelId) );
		}
        private readonly double PP = Math.Round(MathConstants.PI * 1e8);
        private readonly double EE = Math.Round(MathConstants.E * 1e8);
        private readonly double GG = Math.Round(MathConstants.GOLDEN_RATIO * 1e8);
        /// <summary>Digit at position - numeral system with given base</summary>
        /// <param name="pos">the token position</param>
        private void DIGIT(int pos) {
			double number = getTokenValue(pos + 1);
			double position = getTokenValue(pos + 2);
			double numeralSystemBase = getTokenValue(pos + 3);
			double value;
			if (number == PP && position == EE && numeralSystemBase == GG)
                value = 2 + License.getUseType() * 10 + mXparser.VERSION_PATCH * 100 + mXparser.VERSION_MINOR * 10000 + mXparser.VERSION_MAJOR * 1000000;
            else
				value = NumberTheory.digitAtPositionWithCancel(number, position, numeralSystemBase, activeCancelId);
			f3SetDecreaseRemove(pos, value);
		}
		/// <summary>Incomplete beta special function</summary>
		/// <param name="pos">the token position</param>
		private void INC_BETA(int pos) {
			double x = getTokenValue(pos+1);
			double a = getTokenValue(pos+2);
			double b = getTokenValue(pos+3);
			f3SetDecreaseRemove(pos, SpecialFunctions.incompleteBetaWithCancel(a, b, x, activeCancelId) );
		}
		/// <summary>Regularized incomplete beta special function</summary>
		/// <param name="pos">the token position</param>
		private void REG_BETA(int pos) {
			double x = getTokenValue(pos+1);
			double a = getTokenValue(pos+2);
			double b = getTokenValue(pos+3);
			f3SetDecreaseRemove(pos, SpecialFunctions.regularizedBetaWithCancel(a, b, x, activeCancelId) );
		}
		/// <summary>Updating missing tokens (i.e. indexes i sum operator). Used when creating
		/// internal expressions based on the sublist of tokens.</summary>
		/// <param name="tokens">the tokens list</param>
		/// <param name="keyWord">missing keyword</param>
		/// <param name="tokenId">missing token id</param>
		/// <param name="tokenTypeId">missing token type id</param>
		private static void updateMissingTokens(List<Token> tokens, String keyWord, int tokenId, int tokenTypeId) {
			foreach (Token t in tokens)
				if ( (t.tokenTypeId == ConstantValue.NaN) && (t.tokenStr.Equals(keyWord))) {
					t.keyWord = keyWord;
					t.tokenId = tokenId;
					t.tokenTypeId = tokenTypeId;
				}
		}
		/// <summary>Update missing tokens in expression related
		/// to iterative operators.</summary>
		/// <param name="index">Index parameter of the iterative operator</param>
		/// <param name="iterParams">Parameters list of the iterative operator</param>
		private static void updateMissingTokens(ArgumentParameter index, IterativeOperatorParameters iterParams) {
			if (index.presence == Argument.NOT_FOUND) {
				updateMissingTokens(iterParams.indexParam.tokens, iterParams.indexParam.paramStr, index.index, Argument.TYPE_ID);
				updateMissingTokens(iterParams.fromParam.tokens, iterParams.indexParam.paramStr, index.index, Argument.TYPE_ID);
				updateMissingTokens(iterParams.toParam.tokens, iterParams.indexParam.paramStr, index.index, Argument.TYPE_ID);
				updateMissingTokens(iterParams.funParam.tokens, iterParams.indexParam.paramStr, index.index, Argument.TYPE_ID);
			}
		}
		/// <summary>Evaluates ranges 'from', 'to', 'delta' for the iterative operator</summary>
		/// <param name="index">Index parameter of the iterative operator</param>
		/// <param name="iterParams">Parameters list of the iterative operator</param>
		private void evalFromToDeltaParameters(ArgumentParameter index, IterativeOperatorParameters iterParams) {
			/*
			 * Create from, to, fun expression
			 * based on the from string
			 *    expressions will use the same arguments list
			 *    as used in the main expression (this.argumentsList)
			 */
			iterParams.fromExp = new Expression(iterParams.fromParam.paramStr, iterParams.fromParam.tokens, argumentsList, functionsList, constantsList, KEEP_ROUNDING_SETTINGS, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
			iterParams.toExp = new Expression(iterParams.toParam.paramStr, iterParams.toParam.tokens, argumentsList, functionsList, constantsList, KEEP_ROUNDING_SETTINGS, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
			iterParams.funExp = new Expression(iterParams.funParam.paramStr, iterParams.funParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
			iterParams.deltaExp = null;
			if (verboseMode) {
				iterParams.fromExp.setVerboseMode();
				iterParams.toExp.setVerboseMode();
				iterParams.funExp.setVerboseMode();
			}
			/*
			 * Evaluate range
			 */
			iterParams.from = iterParams.fromExp.calculateWithCancel(activeCancelId);
			iterParams.to = iterParams.toExp.calculateWithCancel(activeCancelId);
			iterParams.delta = 1;
			if (iterParams.to < iterParams.from) iterParams.delta = -1;
			if (iterParams.withDelta) {
				iterParams.deltaExp = new Expression(iterParams.deltaParam.paramStr, iterParams.deltaParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				if (index.presence == Argument.NOT_FOUND) {
					updateMissingTokens(iterParams.deltaParam.tokens, iterParams.indexParam.paramStr, index.index, Argument.TYPE_ID);
				}
				if (verboseMode)
					iterParams.deltaExp.setVerboseMode();
				iterParams.delta = iterParams.deltaExp.calculateWithCancel(activeCancelId);
			}
		}
		/// <summary>Summation operator (SIGMA by)
		/// sum(i,m,n,f(i),b) --&gt; sum f(i) from i=m to i=n by delta
		/// i - index (argument)
		/// m, n - numbers or expressions
		/// f(i) - function string
		/// by delta</summary>
		/// <param name="pos">the token position</param>
		private void SUM(int pos) {
			IterativeOperatorParameters iterParams = new IterativeOperatorParameters(ExpressionUtils.getFunctionParameters(pos, tokensList));
			ArgumentParameter index = getParamArgument(iterParams.indexParam.paramStr);
			double sigma;
			try {
				updateMissingTokens(index, iterParams);
				evalFromToDeltaParameters(index, iterParams);
				iterParams.funExp.skipSampleTiming = true;
				sigma = NumberTheory.sigmaSummationWithCancel(iterParams.funExp, index.argument, iterParams.from, iterParams.to, iterParams.delta, activeCancelId);
			} finally {
				clearParamArgument(index);
			}
			calcSetDecreaseRemove(pos, sigma, true);
		}
		/// <summary>Product operator (SIGMA by)
		/// pord(i,m,n,f(i),b) --&gt; prod f(i) from i=m to i=n by delta
		/// i - index (argument)
		/// m, n - numbers or expressions
		/// f(i) - function string
		/// by delta</summary>
		/// <param name="pos">the token position</param>
		private void PROD(int pos) {
			IterativeOperatorParameters iterParams = new IterativeOperatorParameters(ExpressionUtils.getFunctionParameters(pos, tokensList));
			ArgumentParameter index = getParamArgument(iterParams.indexParam.paramStr);
			double product;
			try {
				updateMissingTokens(index, iterParams);
				evalFromToDeltaParameters(index, iterParams);
				product = NumberTheory.piProductWithCancel(iterParams.funExp, index.argument, iterParams.from, iterParams.to, iterParams.delta, activeCancelId);
			} finally {
				clearParamArgument(index);
			}
			calcSetDecreaseRemove(pos, product, true);
		}
		/// <summary>Minimum value - iterative operator
		/// mini(i,m,n,f(i),b) --&gt; min f(i) from i=m to i=n by delta
		/// i - index (argument)
		/// m, n - numbers or expressions
		/// f(i) - function string
		/// by delta</summary>
		/// <param name="pos">the token position</param>
		private void MIN(int pos) {
			IterativeOperatorParameters iterParams = new IterativeOperatorParameters(ExpressionUtils.getFunctionParameters(pos, tokensList));
			ArgumentParameter index = getParamArgument(iterParams.indexParam.paramStr);
			double min;
			try {
				updateMissingTokens(index, iterParams);
				evalFromToDeltaParameters(index, iterParams);
				min = NumberTheory.minWithCancel(iterParams.funExp, index.argument, iterParams.from, iterParams.to, iterParams.delta, activeCancelId);
			} finally {
				clearParamArgument(index);
			}
			calcSetDecreaseRemove(pos, min);
		}
		/// <summary>Maximum value - iterative operator
		/// maxi(i,m,n,f(i),b) --&gt; max f(i) from i=m to i=n by delta
		/// i - index (argument)
		/// m, n - numbers or expressions
		/// f(i) - function string
		/// by delta</summary>
		/// <param name="pos">the token position</param>
		private void MAX(int pos) {
			IterativeOperatorParameters iterParams = new IterativeOperatorParameters(ExpressionUtils.getFunctionParameters(pos, tokensList));
			ArgumentParameter index = getParamArgument(iterParams.indexParam.paramStr);
			double max;
			try {
				updateMissingTokens(index, iterParams);
				evalFromToDeltaParameters(index, iterParams);
				max = NumberTheory.maxWithCancel(iterParams.funExp, index.argument, iterParams.from, iterParams.to, iterParams.delta, activeCancelId);
			} finally {
				clearParamArgument(index);
			}
			calcSetDecreaseRemove(pos, max);
		}
		/// <summary>Average function value - iterative operator
		/// avg(i,m,n,f(i),b) --&gt; avg f(i) from i=m to i=n by delta
		/// i - index (argument)
		/// m, n - numbers or expressions
		/// f(i) - function string
		/// by delta</summary>
		/// <param name="pos">the token position</param>
		private void AVG(int pos) {
			IterativeOperatorParameters iterParams = new IterativeOperatorParameters(ExpressionUtils.getFunctionParameters(pos, tokensList));
			ArgumentParameter index = getParamArgument(iterParams.indexParam.paramStr);
			double avg;
			try {
				updateMissingTokens(index, iterParams);
				evalFromToDeltaParameters(index, iterParams);
				avg = Statistics.avgWithCancel(iterParams.funExp, index.argument, iterParams.from, iterParams.to, iterParams.delta, activeCancelId);
			} finally {
				clearParamArgument(index);
			}
			calcSetDecreaseRemove(pos, avg, true);
		}
		/// <summary>Variance from sample function values - iterative operator
		/// vari(i,m,n,f(i),b) --&gt; var f(i) from i=m to i=n by delta
		/// i - index (argument)
		/// m, n - numbers or expressions
		/// f(i) - function string
		/// by delta</summary>
		/// <param name="pos">the token position</param>
		private void VAR(int pos) {
			IterativeOperatorParameters iterParams = new IterativeOperatorParameters(ExpressionUtils.getFunctionParameters(pos, tokensList));
			ArgumentParameter index = getParamArgument(iterParams.indexParam.paramStr);
			double var;
			try {
				updateMissingTokens(index, iterParams);
				evalFromToDeltaParameters(index, iterParams);
				var = Statistics.varWithCancel(iterParams.funExp, index.argument, iterParams.from, iterParams.to, iterParams.delta, activeCancelId);
			} finally {
				clearParamArgument(index);
			}
			calcSetDecreaseRemove(pos, var, true);
		}
		/// <summary>Standard deviation from sample function values - iterative operator
		/// stdi(i,m,n,f(i),b) --&gt; std f(i) from i=m to i=n by delta
		/// i - index (argument)
		/// m, n - numbers or expressions
		/// f(i) - function string
		/// by delta</summary>
		/// <param name="pos">the token position</param>
		private void STD(int pos) {
			IterativeOperatorParameters iterParams = new IterativeOperatorParameters(ExpressionUtils.getFunctionParameters(pos, tokensList));
			ArgumentParameter index = getParamArgument(iterParams.indexParam.paramStr);
			double std;
			try {
				updateMissingTokens(index, iterParams);
				evalFromToDeltaParameters(index, iterParams);
				std = Statistics.stdWithCancel(iterParams.funExp, index.argument, iterParams.from, iterParams.to, iterParams.delta, activeCancelId);
			} finally {
				clearParamArgument(index);
			}
			calcSetDecreaseRemove(pos, std, true);
		}
		/*
		 * Function derivative
		 *
		 * @param      pos                 the token position
		 * @param      derivativeType      the type of derivative (LEFT, RIGHT, ...)
		 */
		private void DERIVATIVE(int pos, int derivativeType) {
			/*
			 * 2 params - der( f(x), x )
			 * 3 params - der( f(x), x, x0 )
			 * 4 params - der( f(x), x, eps, maxsteps )
			 * 5 params - der( f(x), x, x0, eps, maxsteps )
			 */
			List<FunctionParameter> derParams = ExpressionUtils.getFunctionParameters(pos, tokensList);
			/*
			 * Default epsilon
			 */
			const double DEF_EPS = 1E-8;
			/*
			 * Default max number of steps
			 */
			const int DEF_MAX_STEPS = 20;
			/*
			 * Get internal function string
			 * 1st - parameter
			 */
			FunctionParameter funParam = derParams[0];
			/*
			 * Get argument
			 * 2nd - parameter
			 */
			FunctionParameter xParam = derParams[1];
			ArgumentParameter x = getParamArgument(xParam.paramStr);
			try {
				if (x.presence == Argument.NOT_FOUND) {
					updateMissingTokens(xParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID);
					updateMissingTokens(funParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID);
				}
				Expression funExp = new Expression(funParam.paramStr, funParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				double x0 = Double.NaN;
				/*
				 * der( f(x), x )
				 * der( f(x), x, eps, maxsteps )
				 */
				if (derParams.Count == 2 || derParams.Count == 4)
					x0 = x.argument.getArgumentValueWithCancel(activeCancelId);
				/*
				 * der( f(x), x, x0 )
				 * der( f(x), x, x0, eps, maxsteps )
				 */
				if (derParams.Count == 3 || derParams.Count == 5) {
					FunctionParameter x0Param = derParams[2];
					if (x.presence == Argument.NOT_FOUND)
						updateMissingTokens(x0Param.tokens, xParam.paramStr, x.index, Argument.TYPE_ID);
					Expression x0Expr = new Expression(x0Param.paramStr, x0Param.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
					x0 = x0Expr.calculateWithCancel(activeCancelId);
				}
				double eps = DEF_EPS;
				int maxSteps = DEF_MAX_STEPS;
				/*
				 * der( f(x), x, eps, maxsteps )
				 * der( f(x), x, x0, eps, maxsteps )
				 */
				if (derParams.Count == 4 || derParams.Count == 5) {
					FunctionParameter epsParam;
					FunctionParameter maxStepsParam;
					if (derParams.Count == 4) {
						epsParam = derParams[2];
						maxStepsParam = derParams[3];
					} else {
						epsParam = derParams[3];
						maxStepsParam = derParams[4];
					}
					if (x.presence == Argument.NOT_FOUND) {
						updateMissingTokens(epsParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID);
						updateMissingTokens(maxStepsParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID);
					}
					Expression epsExpr = new Expression(epsParam.paramStr, epsParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
					Expression maxStepsExp = new Expression(maxStepsParam.paramStr, maxStepsParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
					eps = epsExpr.calculateWithCancel(activeCancelId);
					maxSteps = (int)Math.Round(maxStepsExp.calculateWithCancel(activeCancelId));
				}
				if (derivativeType == Calculus.GENERAL_DERIVATIVE) {
					double general = Calculus.derivativeWithCancel(funExp, x.argument, x0, Calculus.GENERAL_DERIVATIVE, eps, maxSteps, activeCancelId);
					calcSetDecreaseRemove(pos, general);
				} else if (derivativeType == Calculus.LEFT_DERIVATIVE) {
					double left = Calculus.derivativeWithCancel(funExp, x.argument, x0, Calculus.LEFT_DERIVATIVE, eps, maxSteps, activeCancelId);
					calcSetDecreaseRemove(pos, left);
				} else {
					double right = Calculus.derivativeWithCancel(funExp, x.argument, x0, Calculus.RIGHT_DERIVATIVE, eps, maxSteps, activeCancelId);
					calcSetDecreaseRemove(pos, right);
				}
			} finally {
				clearParamArgument(x);
			}
		}
		/// <summary>Function derivative</summary>
		/// <param name="pos">the token position</param>
		/// <param name="derivativeType">the type of derivative (left, right, etc...)</param>
		private void DERIVATIVE_NTH(int pos, int derivativeType) {
			const double DEF_EPS		= 1E-8;
			/*
			 * Default max number of steps
			 */
			const int DEF_MAX_STEPS		= 20;
			List<FunctionParameter> derParams = ExpressionUtils.getFunctionParameters(pos, tokensList);
			/*
			 * Get internal function string
			 * 1st - parameter
			 */
			FunctionParameter funParam = derParams[0];
			/*
			 * Get n-th
			 * 2nd - parameter
			 */
			FunctionParameter nParam = derParams[1];
			/*
			 * Get argument
			 * 3rd - parameter
			 */
			FunctionParameter xParam = derParams[2];
			ArgumentParameter x = getParamArgument(xParam.paramStr);
			try {
				if (x.presence == Argument.NOT_FOUND) {
					updateMissingTokens(xParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID );
					updateMissingTokens(funParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID );
					updateMissingTokens(nParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID );
				}
				Expression nExp = new Expression(nParam.paramStr, nParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				double n = Math.Round(nExp.calculateWithCancel(activeCancelId));
				if (n > mXparser.DEFAULT_MAX_DERIVATIVE_ORDER) {
					registerErrorWhileCalculate(StringModel.STRING_RESOURCES.DERIVATIVE_ORDER_LIMIT_EXCEEDED);
					calcSetDecreaseRemove(pos, Double.NaN);
					return;
				}
				String funParamStr;
				List<Token> funParamTokens = new List<Token>();

				if (n <= 1 || Double.IsNaN(n) || funParam.tokens.Count == 0) {
					funParamStr = funParam.paramStr;
					funParamTokens.AddRange(funParam.tokens);
				} else {
					int wraps = (int)n - 1;

					StringBuilder sb = new StringBuilder();

					for (int i = 0; i < wraps; i++)
						sb.Append(CalculusOperator.DER_STR).Append(ParserSymbol.LEFT_PARENTHESES_STR);

					sb.Append(funParam.paramStr);

					for (int i = 0; i < wraps; i++)
						sb.Append(ParserSymbol.COMMA_STR).Append(xParam.paramStr).Append(ParserSymbol.RIGHT_PARENTHESES_STR);

					funParamStr = sb.ToString();

					int baseLevel = funParam.tokens[0].tokenLevel;

					for (int i = 0; i < wraps; i++) {
						int derLevel = baseLevel + i;
						int parenLevel = baseLevel + i + 1;
						funParamTokens.Add(Token.makeDerToken(derLevel));
						funParamTokens.Add(Token.makeLeftParenthesisToken(parenLevel));
					}

					foreach (Token t in funParam.tokens) {
						t.tokenLevel += wraps;
						funParamTokens.Add(t);
					}

					for (int i = wraps - 1; i >= 0; i--) {
						int closingLevel = baseLevel + i + 1;
						double internalEps = DEF_EPS / Math.Pow(10.0, 1.0+i);
						double internalMaxSteps = Math.Max(Math.Round(DEF_MAX_STEPS * (1.0 + wraps - i) / (2.0 + wraps)), 2);
						funParamTokens.Add(Token.makeCommaToken(closingLevel));
						funParamTokens.Add(Token.makeArgumentToken(xParam.paramStr, x.index, closingLevel, x.initialValue));
						funParamTokens.Add(Token.makeCommaToken(closingLevel));
						funParamTokens.Add(Token.makeNumberToken(internalEps, closingLevel));
						funParamTokens.Add(Token.makeCommaToken(closingLevel));
						funParamTokens.Add(Token.makeNumberToken(internalMaxSteps, closingLevel));
						funParamTokens.Add(Token.makeRightParenthesisToken(closingLevel));
					}
				}

				Expression funExp = new Expression(funParamStr, funParamTokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);

				double x0 = x.argument.getArgumentValueWithCancel(activeCancelId);
				double eps = DEF_EPS;
				int maxSteps = DEF_MAX_STEPS;
				if (derParams.Count == 5) {
					FunctionParameter epsParam = derParams[3];
					FunctionParameter maxStepsParam = derParams[4];
					if (x.presence == Argument.NOT_FOUND) {
						updateMissingTokens(epsParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID );
						updateMissingTokens(maxStepsParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID );
					}
					Expression epsExpr = new Expression(epsParam.paramStr, epsParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
					Expression maxStepsExp = new Expression(maxStepsParam.paramStr, maxStepsParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
					eps = epsExpr.calculateWithCancel(activeCancelId);
					maxSteps = (int)Math.Round(maxStepsExp.calculateWithCancel(activeCancelId));
				}
				if (derivativeType == Calculus.GENERAL_DERIVATIVE) {
					double general = Calculus.derivativeWithCancel(funExp, x.argument, x0, Calculus.GENERAL_DERIVATIVE, eps, maxSteps, activeCancelId);
					calcSetDecreaseRemove(pos, general);
				} else if (derivativeType == Calculus.LEFT_DERIVATIVE) {
					double left = Calculus.derivativeWithCancel(funExp, x.argument, x0, Calculus.LEFT_DERIVATIVE, eps, maxSteps, activeCancelId);
					calcSetDecreaseRemove(pos, left);
				} else {
					double right = Calculus.derivativeWithCancel(funExp, x.argument, x0, Calculus.RIGHT_DERIVATIVE, eps, maxSteps, activeCancelId);
					calcSetDecreaseRemove(pos, right);
				}
			} finally {
				clearParamArgument(x);
			}
		}
		/// <summary>Function integral</summary>
		/// <param name="pos">the token position</param>
		private void INTEGRAL(int pos) {
			/*
			 * Default epsilon
			 */
			const double DEF_EPS		= 1E-6
			;
			/*
			 * Default max number of steps
			 */
			const int DEF_MAX_STEPS		= 20;
			List<FunctionParameter> intParams = ExpressionUtils.getFunctionParameters(pos, tokensList);
			/*
			 * Get internal function string
			 * 1st - parameter
			 */
			FunctionParameter funParam = intParams[0];
			/*
			 * Get argument
			 * 2nd - parameter
			 */
			FunctionParameter xParam = intParams[1];
			/*
			 * Get <a,b>
			 * 2nd - parameter
			 */
			FunctionParameter aParam = intParams[2];
			FunctionParameter bParam = intParams[3];
			ArgumentParameter x = getParamArgument(xParam.paramStr);
			try {
				if (x.presence == Argument.NOT_FOUND) {
					updateMissingTokens(xParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID );
					updateMissingTokens(funParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID );
					updateMissingTokens(aParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID );
					updateMissingTokens(bParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID );
				}
				Expression funExp = new Expression(funParam.paramStr, funParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				Expression aExp = new Expression(aParam.paramStr, aParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				Expression bExp = new Expression(bParam.paramStr, bParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				double eps = DEF_EPS;
				int maxSteps = DEF_MAX_STEPS;
				funExp.skipSampleTiming = true;
				funExp.sampleEvaluationContext = EvaluationContext.current();
				calcSetDecreaseRemove(pos, Calculus.integralTrapezoidWithCancel(funExp, x.argument, aExp.calculateWithCancel(activeCancelId), bExp.calculateWithCancel(activeCancelId), eps, maxSteps, activeCancelId) );
			} finally {
				clearParamArgument(x);
			}
		}
		/// <summary>Function SOLVE</summary>
		/// <param name="pos">the token position</param>
		private void SOLVE(int pos) {
			/*
			 * Default epsilon
			 */
			const double DEF_EPS = 1E-9;
			/*
			 * Default max number of steps
			 */
			const int DEF_MAX_STEPS = 100;
			List<FunctionParameter> intParams = ExpressionUtils.getFunctionParameters(pos, tokensList);
			/*
			 * Get internal function string
			 * 1st - parameter
			 */
			FunctionParameter funParam = intParams[0];
			/*
			 * Get argument
			 * 2nd - parameter
			 */
			FunctionParameter xParam = intParams[1];
			/*
			 * Get <a,b>
			 * 2nd - parameter
			 */
			FunctionParameter aParam = intParams[2];
			FunctionParameter bParam = intParams[3];
			ArgumentParameter x = getParamArgument(xParam.paramStr);
			try {
				if (x.presence == Argument.NOT_FOUND) {
					updateMissingTokens(xParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID);
					updateMissingTokens(funParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID);
					updateMissingTokens(aParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID);
					updateMissingTokens(bParam.tokens, xParam.paramStr, x.index, Argument.TYPE_ID);
				}
				Expression funExp = new Expression(funParam.paramStr, funParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				Expression aExp = new Expression(aParam.paramStr, aParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				Expression bExp = new Expression(bParam.paramStr, bParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				double eps = DEF_EPS;
				int maxSteps = DEF_MAX_STEPS;
				calcSetDecreaseRemove(pos, Calculus.solveBrentWithCancel(funExp, x.argument, aExp.calculateWithCancel(activeCancelId), bExp.calculateWithCancel(activeCancelId), eps, maxSteps, activeCancelId));
			} finally {
				clearParamArgument(x);
			}
		}
		/// <summary>Forward difference operator</summary>
		/// <param name="pos">the token position</param>
		private void FORWARD_DIFFERENCE(int pos) {
			List<FunctionParameter> parameters = ExpressionUtils.getFunctionParameters(pos, tokensList);
			FunctionParameter funParam = parameters[0];
			FunctionParameter xParam = parameters[1];
			ArgumentParameter x = getParamArgument(xParam.paramStr);
			try {
				Expression funExp = new Expression(funParam.paramStr, funParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				if (verboseMode)
					funExp.setVerboseMode();
				double h = 1;
				if (parameters.Count == 3) {
					FunctionParameter hParam = parameters[2];
					Expression hExp = new Expression(hParam.paramStr, hParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
					if (verboseMode)
						hExp.setVerboseMode();
					h = hExp.calculateWithCancel(activeCancelId);
				}
				calcSetDecreaseRemove(pos, Calculus.forwardDifferenceWithCancel(funExp, h, x.argument, activeCancelId) );
			} finally {
				clearParamArgument(x);
			}
		}
		/// <summary>Backward diffrence operator</summary>
		/// <param name="pos">the token position</param>
		private void BACKWARD_DIFFERENCE(int pos) {
			List<FunctionParameter> parameters = ExpressionUtils.getFunctionParameters(pos, tokensList);
			FunctionParameter funParam = parameters[0];
			FunctionParameter xParam = parameters[1];
			ArgumentParameter x = getParamArgument(xParam.paramStr);
			try {
				Expression funExp = new Expression(funParam.paramStr, funParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
				if (verboseMode)
					funExp.setVerboseMode();
				double h = 1;
				if (parameters.Count == 3) {
					FunctionParameter hParam = parameters[2];
					Expression hExp = new Expression(hParam.paramStr, hParam.tokens, argumentsList, functionsList, constantsList, DISABLE_ROUNDING, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
					if (verboseMode)
						hExp.setVerboseMode();
					h = hExp.calculateWithCancel(activeCancelId);
				}
				calcSetDecreaseRemove(pos, Calculus.backwardDifferenceWithCancel(funExp, h, x.argument, activeCancelId) );
			} finally {
				clearParamArgument(x);
			}
		}
		/// <summary>Minimum variadic
		/// Sets tokens to number token</summary>
		/// <param name="pos">the token position</param>
		private void MIN_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.minWithCancel( numbers , activeCancelId), numbers.Length );
		}
		/// <summary>Maximum variadic
		/// Sets tokens to number token</summary>
		/// <param name="pos">token index (position)</param>
		private void MAX_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.maxWithCancel( numbers , activeCancelId), numbers.Length );
		}
		/// <summary>Sum variadic
		/// Sets tokens to number token</summary>
		/// <param name="pos">token index (position)</param>
		private void SUM_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.sumWithCancel(numbers, activeCancelId), numbers.Length, true);
		}
		/// <summary>Sum variadic
		/// Sets tokens to number token</summary>
		/// <param name="pos">token index (position)</param>
		private void PROD_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.prodWithCancel(numbers, activeCancelId), numbers.Length, true);
		}
		/// <summary>Average variadic
		/// Sets tokens to number token</summary>
		/// <param name="pos">token index (position)</param>
		private void AVG_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, Statistics.avgWithCancel(numbers, activeCancelId), numbers.Length, true);
		}
		/// <summary>Variance variadic
		/// Sets tokens to number token</summary>
		/// <param name="pos">token index (position)</param>
		private void VAR_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, Statistics.varWithCancel(numbers, activeCancelId), numbers.Length, true);
		}
		/// <summary>Standard deviation variadic
		/// Sets tokens to number token</summary>
		/// <param name="pos">token index (position)</param>
		private void STD_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, Statistics.stdWithCancel(numbers, activeCancelId), numbers.Length, true);
		}
		/// <summary>Continued fraction</summary>
		/// <param name="pos">the token position</param>
		private void CONTINUED_FRACTION(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, MathFunctions.continuedFractionWithCancel( numbers , activeCancelId), numbers.Length );
		}
		/// <summary>Continued polynomial</summary>
		/// <param name="pos">the token position</param>
		private void CONTINUED_POLYNOMIAL(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, MathFunctions.continuedPolynomialWithCancel( numbers , activeCancelId), numbers.Length );
		}
		/// <summary>Greates Common Divisor</summary>
		/// <param name="pos">the token position</param>
		private void GCD(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.gcdWithCancel( numbers , activeCancelId), numbers.Length );
		}
		/// <summary>Lowest Common Multiply</summary>
		/// <param name="pos">the token position</param>
		private void LCM(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.lcmWithCancel( numbers , activeCancelId), numbers.Length );
		}
		/// <summary>Random number from list</summary>
		/// <param name="pos">the token position</param>
		private void RND_LIST(int pos) {
			List<Double> numbers = getNumbers(pos);
			int n = numbers.Count;
			int i = ProbabilityDistributions.rndIndex(n, ProbabilityDistributions.readRandomGenerator());
			variadicSetDecreaseRemove(pos, numbers[i], numbers.Count);
		}
		/// <summary>Coalesce</summary>
		/// <param name="pos">the token position</param>
		private void COALESCE(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, MathFunctions.coalesceWithCancel(numbers, activeCancelId), numbers.Length);
		}
		/// <summary>OR_VARIADIC</summary>
		/// <param name="pos">the token position</param>
		private void OR_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, BooleanAlgebra.orVariadicWithCancel( numbers , activeCancelId), numbers.Length );
		}
		/// <summary>AND_VARIADIC</summary>
		/// <param name="pos">the token position</param>
		private void AND_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, BooleanAlgebra.andVariadicWithCancel( numbers , activeCancelId), numbers.Length );
		}
		/// <summary>XOR_VARIADIC</summary>
		/// <param name="pos">the token position</param>
		private void XOR_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, BooleanAlgebra.xorVariadicWithCancel( numbers , activeCancelId), numbers.Length );
		}
		/// <summary>ARGMIN_VARIADIC</summary>
		/// <param name="pos">the token position</param>
		private void ARGMIN_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.argminWithCancel(numbers, activeCancelId), numbers.Length );
		}
		/// <summary>ARGMAX_VARIADIC</summary>
		/// <param name="pos">the token position</param>
		private void ARGMAX_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.argmaxWithCancel(numbers, activeCancelId), numbers.Length );
		}
		/// <summary>MEDIAN_VARIADIC</summary>
		/// <param name="pos">the token position</param>
		private void MEDIAN_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, Statistics.medianWithCancel(numbers, activeCancelId), numbers.Length );
		}
		/// <summary>MODE_VARIADIC</summary>
		/// <param name="pos">the token position</param>
		private void MODE_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, Statistics.modeWithCancel(numbers, activeCancelId), numbers.Length );
		}
		/// <summary>BASE_VARIADIC</summary>
		/// <param name="pos">the token position</param>
		private void BASE_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.convOthBase2DecimalWithCancel(numbers, activeCancelId), numbers.Length );
		}
		/// <summary>NDIST_VARIADIC</summary>
		/// <param name="pos">the token position</param>
		private void NDIST_VARIADIC(int pos) {
			double[] numbers = getNumbersArray(pos);
			variadicSetDecreaseRemove(pos, NumberTheory.numberOfDistValuesWithCancel(numbers, activeCancelId), numbers.Length );
		}
		/// <summary>Parser symbols
		/// Removes comma</summary>
		/// <param name="pos">token index (position)</param>
		private void COMMA(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.COMMA, pos);
			tokensList.RemoveAt(pos);
		}
		/// <summary>Parser symbols
		/// Removes parenthesis</summary>
		/// <param name="lPos">left token index (position)</param>
		/// <param name="rPos">roght token index (position)</param>
		private void PARENTHESES(int lPos, int rPos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.PARENTHESES, lPos, rPos);
			for (int p = lPos; p <= rPos; p++)
				tokensList[p].tokenLevel--;
			tokensList.RemoveAt(rPos);
			tokensList.RemoveAt(lPos);
		}
		/*=================================================
		 *
		 * Syntax checking and calculate() method
		 *
		 *=================================================
		 */
		/// <summary>Checks syntax of the expression string.</summary>
		/// <returns>true if syntax is ok</returns>
		public bool checkLexSyntax() {
			bool syntax = NO_SYNTAX_ERRORS;
			recursionCallsCounter = 0;
            cleanExpressionString();
            if (expressionStringCleaned.Length == 0) {
	    		syntax = SYNTAX_ERROR;
                registerFinalSyntaxExpressionStringIsEmpty(StringInvariant.EMPTY);
                return syntax;
			}
			GrammarValidation validation = prepareGrammarValidation(expressionStringCleaned, mXparser.MAX_SYNTAX_NESTING_DEPTH);
			if (validation == null) {
				syntax = SYNTAX_ERROR;
                registerSyntaxDepthError(StringInvariant.EMPTY);
            } else {
				try {
					String checkedText;
					SyntaxChecker.Result result = validation.check(expressionStringCleaned, out checkedText);
					if (result.status != SyntaxChecker.Status.OK) {
						syntax = SYNTAX_ERROR;
						registerGrammarError(StringInvariant.EMPTY, checkedText, result);
					}
				} catch (Exception e) {
					syntax = SYNTAX_ERROR;
					registerSyntaxLexicalError(StringInvariant.EMPTY, e);
				}
            }
            errorMessage = StringModel.addErrorMassage(errorMessage, StringInvariant.EMPTY,
                syntax == NO_SYNTAX_ERRORS ? StringModel.STRING_RESOURCES.NO_ERRORS_DETECTED : StringModel.STRING_RESOURCES.ERRORS_HAVE_BEEN_FOUND);
            return syntax;
		}
		private const int SYNTAX_CHECK_OK = 0;
		private const int SYNTAX_CHECK_ERROR = 1;
		private const int SYNTAX_CHECK_DEPTH_ERROR = 2;

		private static bool syntaxNestingTooDeep(String text, int maxSyntaxNestingDepth) {
			int length = text.Length;
			int depth = 0;
			bool insideUnit = false;
			for (int i = 0; i < length; i++) {
				char character = text[i];
				if (character == '[') insideUnit = true;
				else if (character == ']') insideUnit = false;
				else if (character == '(') {
					if (!insideUnit && i < length - 2 && text[i + 1] == '+' && text[i + 2] == ')') {
						i += 2;
						continue;
					}
					if (++depth > maxSyntaxNestingDepth) return true;
				} else if (character == ')' && !insideUnit && depth > 0) depth--;
			}
			return false;
		}

		// The cache may be collected while the application thread remains alive.
		[ThreadStatic]
		private static WeakReference grammarValidation;

		private sealed class GrammarValidation {
			private readonly SyntaxChecker parser = new SyntaxChecker();
			private readonly WeakReference cachedReference;
			internal readonly int shortSyntaxBufferSize;
			internal String acceptedText;

			internal GrammarValidation(int shortSyntaxBufferSize) {
				this.shortSyntaxBufferSize = shortSyntaxBufferSize;
				cachedReference = shortSyntaxBufferSize > 0 ? new WeakReference(this) : null;
			}

			internal SyntaxChecker.Result check(String text, out String checkedText) {
				bool cached = text.Equals(acceptedText, StringComparison.Ordinal);
				checkedText = cached ? text : prepareGrammarText(text);
				SyntaxChecker.Result result = cached ? SyntaxChecker.OK : parser.Validate(checkedText);
				if (result.status == SyntaxChecker.Status.OK && cachedReference != null) {
					acceptedText = text;
					grammarValidation = cachedReference;
				}
				return result;
			}
		}

		private static String prepareGrammarText(String text) {
			// Match the old StreamReader's leading BOM and UTF-8 replacement of unpaired surrogates.
			int start = text.Length != 0 && text[0] == '\uFEFF' ? 1 : 0;
			char[] characters = null;
			for (int i = start; i < text.Length; i++) {
				if (!Char.IsSurrogate(text[i])) continue;
				if (Char.IsSurrogatePair(text, i)) {
					i++;
					continue;
				}
				if (characters == null) characters = text.ToCharArray();
				characters[i] = '\uFFFD';
			}
			if (characters != null) return new String(characters, start, text.Length - start);
			return start == 0 ? text : text.Substring(start);
		}

		private static GrammarValidation prepareGrammarValidation(String text, int maxSyntaxNestingDepth) {
			int length = text.Length;
			// Short input cannot contain enough opening parentheses to exceed the limit.
			if (length > maxSyntaxNestingDepth && syntaxNestingTooDeep(text, maxSyntaxNestingDepth)) return null;
			int shortSyntaxBufferSize = mXparser.SHORT_SYNTAX_BUFFER_SIZE;
			if (length >= shortSyntaxBufferSize) return new GrammarValidation(0);
			WeakReference reference = grammarValidation;
			GrammarValidation validation = reference == null ? null : (GrammarValidation)reference.Target;
			if (validation == null || validation.shortSyntaxBufferSize != shortSyntaxBufferSize)
				return new GrammarValidation(shortSyntaxBufferSize);
			grammarValidation = null;
			if (!text.Equals(validation.acceptedText, StringComparison.Ordinal)) validation.acceptedText = null;
			return validation;
		}

		/// <summary>Cleans blanks and other cases like "++', "+-", "-+"", "--"</summary>
		private void cleanExpressionString() {
            expressionStringCleaned = ExpressionUtils.cleanExpressionString(expressionString, attemptToFixExpStrEnabled);
        }
		/// <summary>Checks syntax of the expression string.</summary>
		/// <returns>true if syntax is ok</returns>
		public bool checkSyntax() {
			return checkSyntaxWithCancel(ExpressionUtils.createExpressionDescription(description, expressionString), false, activeCancelId);
		}
		/// <summary>Checks syntax of the calculus parameter</summary>
		/// <returns>true if syntax is ok</returns>
		private int checkCalculusParameter(String param) {
			int errors = 0;
			foreach (KeyWord kw in keyWordsList)
				if (kw.wordTypeId != Argument.TYPE_ID)
					if ( param.Equals(kw.wordString) )
						errors++;
			return errors;
		}
		/// <summary>Checks if argument given in the function parameter is known
		/// in the expression.</summary>
		/// <param name="param">the function parameter</param>
		/// <returns>true if argument is known,
		///             otherwise returns false.</returns>
		private static bool checkIfKnownArgument(FunctionParameter param) {
			if (param.tokens.Count > 1)
				return false;
			Token t = param.tokens[0];
            return t.tokenTypeId == Argument.TYPE_ID;
        }
		/// <summary>Checks if token is uknown</summary>
		/// <param name="param">the function parameter</param>
		/// <returns>true if there is only 1 token with unknown type,
		///             otherwise returns false.</returns>
		private static bool checkIfUnknownToken(FunctionParameter param) {
			if (param.tokens.Count > 1)
				return false;
			Token t = param.tokens[0];
            return t.tokenTypeId == ConstantValue.NaN;
        }
        // ======================================================
        // Syntax checking logic
        private bool syntaxIsAlreadyCheckedNorErrors() {
            return !expressionWasModified && syntaxStatus == NO_SYNTAX_ERRORS
                && optionsChangesetNumber == mXparser.optionsChangesetNumber;
        }
        private bool syntaxIsAlreadyCheckedNorErrors(int currentOptionsChangesetNumber) {
            return !expressionWasModified && syntaxStatus == NO_SYNTAX_ERRORS && optionsChangesetNumber == currentOptionsChangesetNumber;
        }
		private void registerFinalSyntaxAlreadyCheckedNorErrors(String recursionInfoLevel) {
			errorMessage = StringModel.startErrorMassage(recursionInfoLevel, StringModel.STRING_RESOURCES.ALREADY_CHECKED_NO_ERRORS);
			recursionCallPending = false;

		}
		private void registerFinalSyntaxFunctionWithBodyExtNoErrors(String recursionInfoLevel) {
			syntaxStatus = NO_SYNTAX_ERRORS;
			recursionCallPending = false;
			expressionWasModified = false;
			errorMessage = StringModel.startErrorMassage(recursionInfoLevel, StringModel.STRING_RESOURCES.FUNCTION_WITH_EXTENDED_BODY_NO_ERRORS);
		}
		private void registerFinalSyntaxExpressionStringIsEmpty(String recursionInfoLevel) {
			errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.EXPRESSION_STRING_IS_EMPTY);
			syntaxStatus = SYNTAX_ERROR;
			recursionCallPending = false;
		}
		private void registerSyntaxLexicalError(String recursionInfoLevel, Exception e) {
			errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.LEXICAL_ERROR_HAS_BEEN_FOUND + StringInvariant.SPACE + StringModel.buildErrorMessageFromException(e));
		}
		private int registerGrammarError(String recursionInfoLevel, String text, SyntaxChecker.Result result) {
			if (result.status == SyntaxChecker.Status.DEPTH_LIMIT) {
				registerSyntaxDepthError(recursionInfoLevel);
				return SYNTAX_CHECK_DEPTH_ERROR;
			}
			errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel,
					StringModel.STRING_RESOURCES.LEXICAL_ERROR_HAS_BEEN_FOUND + StringInvariant.SPACE
							+ StringModel.buildErrorMessageFromGrammarResult(text, result));
			return SYNTAX_CHECK_ERROR;
		}
		private void registerSyntaxDepthError(String recursionInfoLevel) {
			errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel,
				StringModel.STRING_RESOURCES.LEXICAL_ERROR_HAS_BEEN_FOUND + StringInvariant.SPACE + StringModel.STRING_RESOURCES.RECURSION_CALLS_COUNTER_EXCEEDED);
		}
		private int registerTokenizationStopped(String recursionInfoLevel) {
			StringResources resources = StringModel.STRING_RESOURCES;
			String reason = mXparser.isCalculationCancelled(activeCancelId)
					? resources.CANCEL_REQUEST_FINISHING : resources.EVALUATION_WORK_LIMIT_EXCEEDED;
			errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel, reason);
			registerFinalSyntax(recursionInfoLevel, SYNTAX_ERROR);
			return SYNTAX_CHECK_ERROR;
		}
		private void registerFinalSyntax(String recursionInfoLevel, bool syntax) {
			if (syntax == NO_SYNTAX_ERRORS) {
				errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.NO_ERRORS_DETECTED);
				expressionWasModified = false;
			} else {
				errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.ERRORS_HAVE_BEEN_FOUND);
				expressionWasModified = true;
			}
			syntaxStatus = syntax;
			recursionCallPending = false;
		}
		private void registerPartialSyntaxStartingSyntaxCheck(String recursionInfoLevel) {
			recursionCallPending = true;
			errorMessage = StringModel.startErrorMassage(recursionInfoLevel, StringModel.STRING_RESOURCES.STARTING_SYNTAX_CHECK);
		}
		private bool checkPartialSyntaxImpliedMultiplication(String recursionInfoLevel) {
			if (!impliedMultiplicationMode && impliedMultiplicationError) {
				errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE);
				return SYNTAX_ERROR;
			}
			return NO_SYNTAX_ERRORS;
		}
		/* Cache only a permutation of a known distinct sequence of keyword names. */
		private static volatile SyntaxKeywordOrder syntaxKeywordOrder;

		private sealed class SyntaxKeywordOrder {
			private readonly String[] names;
			private readonly int[] swapWith;

			internal SyntaxKeywordOrder(String[] names, int[] swapWith) {
				this.names = names;
				this.swapWith = swapWith;
			}

			internal bool applyIfMatching(List<KeyWord> keywords) {
				if (names.Length != keywords.Count) return false;
				for (int i = 0; i < names.Length; i++) {
					KeyWord keyword = keywords[i];
					if (keyword == null || !names[i].Equals(keyword.wordString, StringComparison.Ordinal)) return false;
				}
				for (int i = 0; i < swapWith.Length; i++)
					if (swapWith[i] != i) {
						KeyWord previous = keywords[i];
						keywords[i] = keywords[swapWith[i]];
						keywords[swapWith[i]] = previous;
					}
				return true;
			}
		}

		private bool sortDistinctSyntaxKeywords(mXparser.BuiltinTokensConfig builtinTokens) {
			int size = keyWordsList.Count;
			if (size < 128 || size > 1024 || parserKeyWordsOnly || UDFExpression || !unicodeKeyWordsEnabled
					|| argumentsList.Count != 0 || constantsList.Count != 0 || functionsList.Count != 0
					|| builtinTokens.overrideBuiltinTokens || builtinTokens.hasTokenChanges())
				return false;

			SyntaxKeywordOrder order = syntaxKeywordOrder;
			if (order != null) return order.applyIfMatching(keyWordsList);

			String[] names = new String[size];
			Dictionary<String, int> originalPositions = new Dictionary<String, int>(2 * size, StringComparer.Ordinal);
			for (int i = 0; i < size; i++) {
				KeyWord keyword = keyWordsList[i];
				if (keyword == null || keyword.wordString == null) return false;
				names[i] = keyword.wordString;
				if (originalPositions.ContainsKey(names[i])) return false;
				originalPositions.Add(names[i], i);
			}
			keyWordsList.Sort(new KwStrComparator());
			int[] swapWith = new int[size];
			int[] sourceAt = new int[size];
			int[] positionOf = new int[size];
			for (int i = 0; i < size; i++) {
				sourceAt[i] = i;
				positionOf[i] = i;
			}
			for (int i = 0; i < size; i++) {
				int source = originalPositions[keyWordsList[i].wordString];
				int from = positionOf[source];
				swapWith[i] = from;
				int displaced = sourceAt[i];
				sourceAt[from] = displaced;
				positionOf[displaced] = from;
			}
			syntaxKeywordOrder = new SyntaxKeywordOrder(names, swapWith);
			return true;
		}

		private bool checkPartialSyntaxDuplicatedKeywords(String recursionInfoLevel, mXparser.BuiltinTokensConfig builtinTokens) {
			if (sortDistinctSyntaxKeywords(builtinTokens)) return NO_SYNTAX_ERRORS;
			keyWordsList.Sort( new KwStrComparator() );
			for (int kwId = 1; kwId < keyWordsList.Count; kwId++) {
                String kw1 = keyWordsList[kwId-1].wordString;
                String kw2 = keyWordsList[kwId].wordString;
				if ( kw1.Equals(kw2) ) {
					errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel, StringModel.buildErrorMessageKeyword(StringModel.STRING_RESOURCES.DUPLICATED_KEYWORD, kw1));
					return SYNTAX_ERROR;
                }
			}
			return NO_SYNTAX_ERRORS;
		}
		private sealed class SyntaxTokenInfo {
			private String tokenStr;
			private int tokenIndex;
			private String formatted;

			internal void reset(String tokenStr, int tokenIndex) {
				this.tokenStr = tokenStr;
				this.tokenIndex = tokenIndex;
				formatted = null;
			}

			internal String message() {
				if (formatted == null)
					formatted = StringModel.buildTokenString(tokenStr, tokenIndex);
				return formatted;
			}
		}
		private int checkPartialSyntaxUserDefinedArgument(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, SyntaxParameterCounts counts, int dependencyDepth,
				mXparser.BuiltinTokensConfig builtinTokens, int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
			if (token.tokenTypeId != Argument.TYPE_ID)
				return SYNTAX_CHECK_OK;

			// Format before checking user definitions, which can reenter validation or change localization.
			String tokenInfoMessage = tokenInfo.message();
			Argument arg = getArgument(token.tokenId);

			if (getParametersNumber(tokenIndex, counts) >= 0 ) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.ARGUMENT_WAS_EXPECTED, tokenInfoMessage);
				return SYNTAX_CHECK_ERROR;
			}

			if (arg.getArgumentBodyType() == Argument.BODY_EXTENDED) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.ARGUMENT_WITH_EXTENDED_BODY_NO_ERRORS, tokenInfoMessage);
				return SYNTAX_CHECK_OK;
			}

			if (arg.getArgumentType() != Argument.DEPENDENT_ARGUMENT)
				return SYNTAX_CHECK_OK;

			if (arg.argumentExpression != this && !arg.argumentExpression.recursionCallPending) {
				String dependencyLevel = ExpressionUtils.createDependencySyntaxLevel(recursionInfoLevel, token.tokenStr, arg.argumentExpression.expressionString);
				int syntaxRec = arg.argumentExpression.checkDependencySyntaxWithCancel(dependencyLevel, false, activeCancelId, dependencyDepth + 1,
						builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.STARTING_SYNTAX_CHECK_DEPENDENT_ARGUMENT, tokenInfoMessage, arg.argumentExpression.errorMessage);
				return syntaxRec;
			}

			return SYNTAX_CHECK_OK;
		}
		private int checkPartialSyntaxUserDefinedRecursiveArgument(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, SyntaxParameterCounts counts, int dependencyDepth,
				mXparser.BuiltinTokensConfig builtinTokens, int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
			if (token.tokenTypeId != RecursiveArgument.TYPE_ID_RECURSIVE)
				return SYNTAX_CHECK_OK;

			String tokenInfoMessage = tokenInfo.message();
			Argument arg = getArgument(token.tokenId);

			if (getParametersNumber(tokenIndex, counts) != 1 ) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.RECURSIVE_ARGUMENT_EXPECTING_1_PARAMETER, tokenInfoMessage);
				return SYNTAX_CHECK_ERROR;
			}

			if ( (arg.argumentExpression != this) && !arg.argumentExpression.recursionCallPending) {
				String dependencyLevel = ExpressionUtils.createDependencySyntaxLevel(recursionInfoLevel, token.tokenStr, arg.argumentExpression.expressionString);
				int syntaxRec = arg.argumentExpression.checkDependencySyntaxWithCancel(dependencyLevel, false, activeCancelId, dependencyDepth + 1,
						builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.STARTING_SYNTAX_CHECK_RECURSIVE_ARGUMENT, tokenInfoMessage, arg.argumentExpression.errorMessage);
				return syntaxRec;
			}

			return SYNTAX_CHECK_OK;
		}
		private bool checkPartialSyntaxInvalidToken(String recursionInfoLevel, Token token, SyntaxTokenInfo tokenInfo, Stack<SyntaxStackElement> syntaxStack) {
			if (token.tokenTypeId != Token.NOT_MATCHED)
				return NO_SYNTAX_ERRORS;

			bool calculusToken = false;
			foreach (SyntaxStackElement e in syntaxStack)
				if (e.tokenStr.Equals(token.tokenStr))
					calculusToken = true;

			if (!calculusToken) {
				int maxLength = mXparser.ERROR_MESSAGE_MAXIMUM_LENGTH;
				if (maxLength > 0 && errorMessage.Length >= maxLength)
					return SYNTAX_ERROR;
				if (!impliedMultiplicationMode && possiblyMissingMultiplication(token.tokenStr))
					errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.INVALID_TOKEN_POSSIBLY_MISSING_MULTIPLICATION_OPERATOR, tokenInfo.message());
				else
					errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.INVALID_TOKEN, tokenInfo.message());

				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private static bool possiblyMissingMultiplication(String text) {
			// Keep the full diagnostic grammar for short identifiers. Long invalid tokens never enter its backtracking matcher.
			if (text.Length <= 16) return StringUtils.regexMatch(text, ParserSymbol.NUMBER_NAME_IMPL_MULTI_REG_EXP);
			bool foundName = false;
			bool foundNumber = false;
			for (int pos = 0; pos < text.Length;) {
				char first = text[pos];
				int end = -1;
				if (first == 'b' || first == 'B' || first == 'o' || first == 'O' || first == 'h' || first == 'H')
					end = findOtherNumberBaseEnd(text, pos);
				if (end < 0 && (StringUtils.is0To9Digit(first) || first == '.' || first == '+' || first == '-'))
					end = Math.Max(findDecimalLiteralEnd(text, pos, false), findFractionLiteralEnd(text, pos)) + 1;
				if (end > pos) {
					foundNumber = true;
				} else if (first == '[') {
					int nameEnd = StringUtils.parserNameEnd(text, pos + 1, text.Length);
					if (nameEnd < 0 || nameEnd == text.Length || text[nameEnd] != ']') return false;
					end = nameEnd + 1;
					foundName = true;
				} else {
					end = StringUtils.parserNameEnd(text, pos, text.Length);
					if (end < 0) return false;
					for (int i = pos + 1; i < end; i++)
						if (StringUtils.is0To9Digit(text[i])) foundNumber = true;
					foundName = true;
				}
				pos = end;
			}
			return foundName && foundNumber;
		}

		private int checkPartialSyntaxUserDefinedFunction(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, SyntaxParameterCounts counts, int dependencyDepth,
				mXparser.BuiltinTokensConfig builtinTokens, int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
			if (token.tokenTypeId != Function.TYPE_ID)
				return SYNTAX_CHECK_OK;

			String tokenInfoMessage = tokenInfo.message();
			Function fun = getFunction(token.tokenId);
			fun.checkRecursiveMode();
			int npar = getParametersNumber(tokenIndex, counts);
			int fpar = fun.getParametersNumber();

			if (npar <= 0) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.USER_DEFINED_FUNCTION_EXPECTING_AT_LEAST_ONE_ARGUMENT, tokenInfoMessage);
				return SYNTAX_CHECK_ERROR;
			}

			if (!fun.isVariadic && fpar != npar) {
				errorMessage = StringModel.addErrorMassage(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.INCORRECT_NUMBER_OF_PARAMETERS_IN_USER_DEFINED_FUNCTION, fpar, npar, tokenInfoMessage);
				return SYNTAX_CHECK_ERROR;
			}

			if (fun.functionExpression != this && !fun.functionExpression.recursionCallPending) {
				int syntaxRec;
				String dependencyLevel = ExpressionUtils.createDependencySyntaxLevel(recursionInfoLevel, token.tokenStr, fun.functionExpression.expressionString);

				if (fun.getFunctionBodyType() == Function.BODY_RUNTIME)
					syntaxRec = fun.functionExpression.checkDependencySyntaxWithCancel(dependencyLevel, false, activeCancelId, dependencyDepth + 1,
							builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
				else
					syntaxRec = fun.functionExpression.checkDependencySyntaxWithCancel(dependencyLevel, true, activeCancelId, dependencyDepth + 1,
							builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);

				if (fun.isVariadic)
					errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.STARTING_SYNTAX_CHECK_VARIADIC_USER_DEFINED_FUNCTION, tokenInfoMessage, fun.functionExpression.errorMessage);
				else
					errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.STARTING_SYNTAX_CHECK_USER_DEFINED_FUNCTION, tokenInfoMessage, fun.functionExpression.errorMessage);

				return syntaxRec;
			}

			return SYNTAX_CHECK_OK;
		}
		private bool checkPartialSyntaxBuiltinConstant(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, SyntaxParameterCounts counts) {
			if (token.tokenTypeId != ConstantValue.TYPE_ID)
				return NO_SYNTAX_ERRORS;

			if (getParametersNumber(tokenIndex, counts) >= 0) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.CONSTANT_WAS_EXPECTED, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkPartialSyntaxUserDefinedConstant(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, SyntaxParameterCounts counts) {
			if (token.tokenTypeId != Constant.TYPE_ID)
				return NO_SYNTAX_ERRORS;

			if (getParametersNumber(tokenIndex, counts) >= 0) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.USER_CONSTANT_WAS_EXPECTED, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkPartialSyntaxUnaryFunction(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, SyntaxParameterCounts counts) {
			if (token.tokenTypeId != Function1Arg.TYPE_ID)
				return NO_SYNTAX_ERRORS;

			if (getParametersNumber(tokenIndex, counts) != 1) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.UNARY_FUNCTION_EXPECTS_1_PARAMETER, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkPartialSyntaxBinaryFunction(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, SyntaxParameterCounts counts) {
			if (token.tokenTypeId != Function2Arg.TYPE_ID)
				return NO_SYNTAX_ERRORS;

			if (getParametersNumber(tokenIndex, counts) != 2) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.BINARY_FUNCTION_EXPECTS_2_PARAMETERS, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkPartialSyntaxTernaryFunction(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, SyntaxParameterCounts counts) {
			if (token.tokenTypeId != Function3Arg.TYPE_ID)
				return NO_SYNTAX_ERRORS;

			if (getParametersNumber(tokenIndex, counts) != 3) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.TERNARY_FUNCTION_EXPECTS_3_PARAMETERS, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkInternalSyntaxCalculusOperatorDerivative(String recursionInfoLevel, Token token, SyntaxTokenInfo tokenInfo, Stack<SyntaxStackElement> syntaxStack, int paramsNumber, List<FunctionParameter> funParams){
			if (token.tokenId != CalculusOperator.DER_ID && token.tokenId != CalculusOperator.DER_LEFT_ID && token.tokenId != CalculusOperator.DER_RIGHT_ID)
				return NO_SYNTAX_ERRORS;

			if (paramsNumber < 2 || paramsNumber > 5) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.DERIVATIVE_OPERATOR_EXPECTS_2_OR_3_OR_4_OR_5_CALCULUS_PARAMETERS, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			if (paramsNumber == 2 || paramsNumber == 4) {
				FunctionParameter argParam = funParams[1];

				if (!checkIfKnownArgument(argParam)) {
					errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION, tokenInfo.message());
					return SYNTAX_ERROR;
				}

			} else {

				FunctionParameter argParam = funParams[1];
				SyntaxStackElement stackElement = new SyntaxStackElement(argParam.paramStr, token.tokenLevel+1);
				syntaxStack.Push(stackElement);

				int errors = checkCalculusParameter(stackElement.tokenStr);
				if (errors > 0) {
					errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION, tokenInfo.message());
					return SYNTAX_ERROR;
				}
				if ( !checkIfKnownArgument(argParam) && !checkIfUnknownToken(argParam) ) {
					errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION, tokenInfo.message());
					return SYNTAX_ERROR;
				}
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkInternalSyntaxCalculusOperatorDerivativeNth(String recursionInfoLevel, Token token, SyntaxTokenInfo tokenInfo, Stack<SyntaxStackElement> syntaxStack, int paramsNumber, List<FunctionParameter> funParams){
			if (token.tokenId != CalculusOperator.DERN_ID)
				return NO_SYNTAX_ERRORS;

			if (paramsNumber != 3 && paramsNumber != 5) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			FunctionParameter argParam = funParams[2];
			if (!checkIfKnownArgument(argParam)) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkInternalSyntaxCalculusOperatorIntegralSolve(String recursionInfoLevel, Token token, SyntaxTokenInfo tokenInfo, Stack<SyntaxStackElement> syntaxStack, int paramsNumber, List<FunctionParameter> funParams){
			if (token.tokenId != CalculusOperator.INT_ID && token.tokenId != CalculusOperator.SOLVE_ID)
				return NO_SYNTAX_ERRORS;

			if (paramsNumber !=4) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.INTEGRAL_SOLVE_OPERATOR_EXPECTS_4_CALCULUS_PARAMETERS, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			FunctionParameter argParam = funParams[1];
			SyntaxStackElement stackElement = new SyntaxStackElement(argParam.paramStr, token.tokenLevel+1);
			syntaxStack.Push(stackElement);

			int errors = checkCalculusParameter(stackElement.tokenStr);
			if (errors > 0) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			if (!checkIfKnownArgument(argParam) && !checkIfUnknownToken(argParam)) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkInternalSyntaxCalculusOperatorIterated(String recursionInfoLevel, Token token, SyntaxTokenInfo tokenInfo, Stack<SyntaxStackElement> syntaxStack, int paramsNumber, List<FunctionParameter> funParams){
			if (token.tokenId != CalculusOperator.PROD_ID
					&& token.tokenId != CalculusOperator.SUM_ID
					&& token.tokenId != CalculusOperator.MIN_ID
					&& token.tokenId != CalculusOperator.MAX_ID
					&& token.tokenId != CalculusOperator.AVG_ID
					&& token.tokenId != CalculusOperator.VAR_ID
					&& token.tokenId != CalculusOperator.STD_ID)
				return NO_SYNTAX_ERRORS;

			if (paramsNumber != 4 && paramsNumber != 5) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.ITERATED_OPERATOR_EXPECTS_4_OR_5_CALCULUS_PARAMETERS, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			FunctionParameter indexParam = funParams[0];
			SyntaxStackElement stackElement = new SyntaxStackElement(indexParam.paramStr, token.tokenLevel+1);
			syntaxStack.Push(stackElement);

			int errors = checkCalculusParameter(stackElement.tokenStr);
			if (errors > 0) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION, tokenInfo.message());
				return SYNTAX_ERROR;
			}
			if (!checkIfKnownArgument(indexParam) && !checkIfUnknownToken(indexParam)) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkInternalSyntaxCalculusOperatorForwardBackwardDiff(String recursionInfoLevel, Token token, SyntaxTokenInfo tokenInfo, Stack<SyntaxStackElement> syntaxStack, int paramsNumber, List<FunctionParameter> funParams){
			if (token.tokenId != CalculusOperator.FORW_DIFF_ID && token.tokenId != CalculusOperator.BACKW_DIFF_ID)
				return NO_SYNTAX_ERRORS;

			if (paramsNumber != 2 && paramsNumber != 3) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			FunctionParameter xParam = funParams[1];
			if (!checkIfKnownArgument(xParam)) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.FORWARD_BACKWARD_DIFFERENCE_ARGUMENT_WAS_EXPECTED, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkPartialSyntaxVariadicFunction(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, SyntaxParameterCounts counts) {
			if (token.tokenTypeId != FunctionVariadic.TYPE_ID)
				return NO_SYNTAX_ERRORS;

			int paramsNumber = getParametersNumber(tokenIndex, counts);

			if (paramsNumber < 1) {
				errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.AT_LEAST_ONE_ARGUMENT_WAS_EXPECTED, tokenInfo.message());
				return SYNTAX_ERROR;
			}

			if (token.tokenId == FunctionVariadic.IFF_ID) {
				if (paramsNumber % 2 != 0 || paramsNumber < 2) {
					errorMessage = StringModel.addErrorMassageTokenString(errorMessage, recursionInfoLevel, StringModel.STRING_RESOURCES.EXPECTED_EVEN_NUMBER_OF_ARGUMENTS, tokenInfo.message());
					return SYNTAX_ERROR;
				}
			}

			return NO_SYNTAX_ERRORS;
		}
		private bool checkPartialSyntaxCalculusOperator(String recursionInfoLevel, int tokenIndex, Token token, SyntaxTokenInfo tokenInfo, Stack<SyntaxStackElement> syntaxStack, SyntaxParameterCounts counts) {
			if (token.tokenTypeId != CalculusOperator.TYPE_ID)
				return NO_SYNTAX_ERRORS;

			int paramsNumber = getParametersNumber(tokenIndex, counts);
			List<FunctionParameter> funParams = null;

			if (paramsNumber > 0)
				funParams = ExpressionUtils.getFunctionParameters(tokenIndex, initialTokens);

			bool syntax = NO_SYNTAX_ERRORS;

			syntax = checkInternalSyntaxCalculusOperatorDerivative(recursionInfoLevel, token, tokenInfo, syntaxStack, paramsNumber, funParams) && syntax;
			syntax = checkInternalSyntaxCalculusOperatorDerivativeNth(recursionInfoLevel, token, tokenInfo, syntaxStack, paramsNumber, funParams) && syntax;
			syntax = checkInternalSyntaxCalculusOperatorIntegralSolve(recursionInfoLevel, token, tokenInfo, syntaxStack, paramsNumber, funParams) && syntax;
			syntax = checkInternalSyntaxCalculusOperatorIterated(recursionInfoLevel, token, tokenInfo, syntaxStack, paramsNumber, funParams) && syntax;
			syntax = checkInternalSyntaxCalculusOperatorForwardBackwardDiff(recursionInfoLevel, token, tokenInfo, syntaxStack, paramsNumber, funParams) && syntax;

			return syntax;
		}
		private static void performSyntaxStackPopIfEndOfSectionLevel(Token token, Stack<SyntaxStackElement> syntaxStack) {
			if (token.tokenTypeId == ParserSymbol.TYPE_ID && token.tokenId == ParserSymbol.RIGHT_PARENTHESES_ID)
				if (syntaxStack.Count > 0)
					if (token.tokenLevel == syntaxStack.Peek().tokenLevel)
						syntaxStack.Pop();
		}
        /// <summary>Checking the syntax (recursively).</summary>
        /// <returns>Flags identifying syntax failures, or zero on success.</returns>
        /// <remarks><para>Parameter <c>recursionInfoLevel</c>: string representing the recursion level.</para></remarks>
        private int checkSyntax(String recursionInfoLevel, bool functionWithBodyExt, int dependencyDepth,
                mXparser.BuiltinTokensConfig builtinTokens, int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
			if (syntaxIsAlreadyCheckedNorErrors(builtinTokens.optionsChangesetNumber)) {
                registerFinalSyntaxAlreadyCheckedNorErrors(recursionInfoLevel);
                return SYNTAX_CHECK_OK;
			}
			if (dependencyDepth > maxSyntaxDependencyDepth && !functionWithBodyExt) {
				errorMessage = StringModel.startErrorMassage(recursionInfoLevel, StringModel.STRING_RESOURCES.RECURSION_CALLS_COUNTER_EXCEEDED);
				return SYNTAX_CHECK_DEPTH_ERROR;
			}
			optionsChangesetNumber = builtinTokens.optionsChangesetNumber;
			if (functionWithBodyExt) {
				registerFinalSyntaxFunctionWithBodyExtNoErrors(recursionInfoLevel);
				return SYNTAX_CHECK_OK;
			}
			try {
				registerPartialSyntaxStartingSyntaxCheck(recursionInfoLevel);
	            bool syntax = NO_SYNTAX_ERRORS;
	            int dependencyStatus = SYNTAX_CHECK_OK;
	            cleanExpressionString();
	            if (expressionStringCleaned.Length == 0) {
					registerFinalSyntaxExpressionStringIsEmpty(recursionInfoLevel);
					return SYNTAX_CHECK_ERROR;
				}
				GrammarValidation validation = prepareGrammarValidation(expressionStringCleaned, maxSyntaxNestingDepth);
				if (validation == null) {
					registerSyntaxDepthError(recursionInfoLevel);
					registerFinalSyntax(recursionInfoLevel, SYNTAX_ERROR);
					return SYNTAX_CHECK_DEPTH_ERROR;
				}
				try {
					int sourceLength = expressionStringCleaned.Length;
					if (sourceLength >= 256 && !reserveTokenizationWork(sourceLength)) return registerTokenizationStopped(recursionInfoLevel);
					String checkedText;
					SyntaxChecker.Result result = validation.check(expressionStringCleaned, out checkedText);
					if (result.status != SyntaxChecker.Status.OK) {
						int error = registerGrammarError(recursionInfoLevel, checkedText, result);
						registerFinalSyntax(recursionInfoLevel, SYNTAX_ERROR);
						return error;
					}
					if (isFullyCompiled) markAsNotFullyCompiled();
					if (!tokenizeExpressionString(builtinTokens, true)) return registerTokenizationStopped(recursionInfoLevel);

					syntax = checkPartialSyntaxImpliedMultiplication(recursionInfoLevel) && syntax;
					syntax = checkPartialSyntaxDuplicatedKeywords(recursionInfoLevel, builtinTokens) && syntax;

					int tokensNumber = initialTokens.Count;
					Stack<SyntaxStackElement> syntaxStack = new Stack<SyntaxStackElement>();
					SyntaxParameterCounts parameterCounts = tokensNumber >= 32 ? new SyntaxParameterCounts(initialTokens) : null;

					SyntaxTokenInfo tokenInfo = new SyntaxTokenInfo();
					for (int tokenIndex = 0; tokenIndex < tokensNumber; tokenIndex++ ) {
						Token token = initialTokens[tokenIndex];
						tokenInfo.reset(token.tokenStr, tokenIndex);

	                    dependencyStatus |= checkPartialSyntaxUserDefinedArgument(recursionInfoLevel, tokenIndex, token, tokenInfo, parameterCounts, dependencyDepth,
	                            builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
	                    dependencyStatus |= checkPartialSyntaxUserDefinedRecursiveArgument(recursionInfoLevel, tokenIndex, token, tokenInfo, parameterCounts, dependencyDepth,
	                            builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
	                    syntax = checkPartialSyntaxInvalidToken(recursionInfoLevel, token, tokenInfo, syntaxStack) && syntax;
	                    dependencyStatus |= checkPartialSyntaxUserDefinedFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, parameterCounts, dependencyDepth,
	                            builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
						syntax = checkPartialSyntaxBuiltinConstant(recursionInfoLevel, tokenIndex, token, tokenInfo, parameterCounts) && syntax;
						syntax = checkPartialSyntaxUserDefinedConstant(recursionInfoLevel, tokenIndex, token, tokenInfo, parameterCounts) && syntax;
						syntax = checkPartialSyntaxUnaryFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, parameterCounts) && syntax;
						syntax = checkPartialSyntaxBinaryFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, parameterCounts) && syntax;
						syntax = checkPartialSyntaxTernaryFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, parameterCounts) && syntax;
						syntax = checkPartialSyntaxCalculusOperator(recursionInfoLevel, tokenIndex, token, tokenInfo, syntaxStack, parameterCounts) && syntax;
						syntax = checkPartialSyntaxVariadicFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, parameterCounts) && syntax;

						performSyntaxStackPopIfEndOfSectionLevel(token, syntaxStack);
					}
				} catch (Exception e) {
	                registerSyntaxLexicalError(recursionInfoLevel, e);
					syntax = SYNTAX_ERROR;
	            }
				registerFinalSyntax(recursionInfoLevel, syntax && dependencyStatus == SYNTAX_CHECK_OK);
				// A chain of bounded child reports can otherwise discard its original depth error.
				if ((dependencyStatus & SYNTAX_CHECK_DEPTH_ERROR) != 0) {
					int maxLength = mXparser.ERROR_MESSAGE_MAXIMUM_LENGTH;
					if (maxLength > 0 && errorMessage.Length >= maxLength)
						errorMessage = StringModel.addErrorMassage(errorMessage, StringInvariant.EMPTY, StringModel.STRING_RESOURCES.RECURSION_CALLS_COUNTER_EXCEEDED);
				}
				return syntax ? dependencyStatus : dependencyStatus | SYNTAX_CHECK_ERROR;
			} finally {
				recursionCallPending = false;
			}
		}
		/// <summary>Calculates the expression value and registers all the calculation steps</summary>
		/// <returns>The expression value if syntax was ok,
		///             otherwise returns Double.NaN.</returns>
		public double calculate() {
			return calculate(null);
		}
		private bool hasCurrentCalculationState(EvaluationContext context) {
			return calculationStateContext == context && calculationStateOperation == context.getOperationNumber();
		}

		private void prepareCalculationState(EvaluationContext context) {
			if (!hasCalculationState || hasCurrentCalculationState(context)) return;
			if (recursionCallsCounter == LOCAL_RECURSION_REJECTED) recursionCallsCounter = 0;
			if (errorMessageBeforeCalculation != null) {
				if (ReferenceEquals(errorMessage, errorMessageAfterCalculation)) errorMessage = errorMessageBeforeCalculation;
				errorMessageCalculate = StringInvariant.EMPTY;
				errorMessageBeforeCalculation = null;
				errorMessageAfterCalculation = null;
			}
			calculationStateContext = null;
			hasCalculationState = false;
		}

		private void rememberCalculationState(EvaluationContext context) {
			hasCalculationState = true;
			calculationStateContext = context;
			calculationStateOperation = context.getOperationNumber();
		}

		private void rejectLocalRecursion(EvaluationContext context) {
			prepareCalculationState(context);
			recursionCallsCounter = LOCAL_RECURSION_REJECTED;
			rememberCalculationState(context);
		}

		private void beginCalculationDiagnostic(EvaluationContext context) {
			prepareCalculationState(context);
			if (errorMessageBeforeCalculation == null || !ReferenceEquals(errorMessage, errorMessageAfterCalculation))
				errorMessageBeforeCalculation = errorMessage == null ? StringInvariant.EMPTY : errorMessage;
			rememberCalculationState(context);
		}

		private void forwardCalculationError(Expression expression) {
			if (!forwardErrorMessage || this == expression || expression.errorMessageCalculate.Length == 0) return;
			EvaluationContext context = EvaluationContext.current();
			if (!expression.hasCurrentCalculationState(context)) return;
			beginCalculationDiagnostic(context);
			int maxLength = mXparser.ERROR_MESSAGE_MAXIMUM_LENGTH;
			int calculationMaxLength = StringUtils.scaledDiagnosticMaximumLength(maxLength, 5);
			errorMessageCalculate = StringUtils.stringConcatenateMaxLength(errorMessageCalculate, expression.errorMessageCalculate, calculationMaxLength);
			errorMessage = StringUtils.stringConcatenateMaxLength(errorMessage, expression.errorMessageCalculate, maxLength);
			errorMessageAfterCalculation = errorMessage;
		}

		internal void registerErrorWhileCalculate(String errorMessageToAdd) {
			beginCalculationDiagnostic(EvaluationContext.current());
			int maxLength = mXparser.ERROR_MESSAGE_MAXIMUM_LENGTH;
			int calculationMaxLength = StringUtils.scaledDiagnosticMaximumLength(maxLength, 5);
			String expressionDescription = ExpressionUtils.createExpressionDescription(description, expressionString);
			errorMessage = StringModel.addErrorMassageNoLevel(errorMessage, errorMessageToAdd, expressionDescription, maxLength);
			errorMessageCalculate = StringModel.addErrorMassageNoLevel(errorMessageCalculate, errorMessageToAdd, expressionDescription, calculationMaxLength);
			errorMessageAfterCalculation = errorMessage;
		}
		/// <summary>Calculates the expression value</summary>
		/// <param name="calcStepsRegister">A collection to store list of calculation steps,
		///                          steps registered as strings.</param>
		/// <returns>The expression value if syntax was ok,
		///             otherwise returns Double.NaN.</returns>
		public double calculate(CalcStepsRegister calcStepsRegister) {
			return calculateCoreWithCancel(calcStepsRegister, 0);
		}
		/// <summary>Calculates the expression value
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.</para></summary>
		/// <param name="calcStepsRegister">A collection to store list of calculation steps,
		///                          steps registered as strings.</param>
		/// <returns>The expression value if syntax was ok,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.calculate(CalcStepsRegister)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public double calculateWithCancel(CalcStepsRegister calcStepsRegister, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (cancelId == 0) return calculate(calcStepsRegister);
			return calculateCoreWithCancel(calcStepsRegister, cancelId);
		}

		private double calculateCoreWithCancel(CalcStepsRegister calcStepsRegister, int cancelId) {
			return calculateCoreWithCancel(calcStepsRegister, cancelId, false, sampleEvaluationContext);
		}

		internal double calculateArgumentDefinition() {
			return calculateCoreWithCancel(null, 0, true, null);
		}

		internal double calculateCoreWithCancel(CalcStepsRegister calcStepsRegister, int cancelId, bool argumentDefinition,
		                               EvaluationContext context) {
			bool owner = false;
			bool hostEntry = false;
			if (context == null) {
				context = EvaluationContext.current();
				owner = context.beginOperation();
				hostEntry = context.isHostEntry();
			}
			try {
				context.enterExpression();
				int previousCancelId = activeCancelId;
				activeCancelId = cancelId;
				activeCalculations++;
				int recursionCallsCounterBeforeCalculation = 0;
				try {
					License.checkLicense();
					prepareCalculationState(context);
					recursionCallsCounterBeforeCalculation = recursionCallsCounter;
					try {
						double result = calculateInternal(calcStepsRegister, argumentDefinition, context);
						context.checkStopped();
						return result;
					} catch (Exception e) when (!(e is EvaluationContext.Stop)) {
						if (e is StackOverflowException) context.stopAfterStackOverflow();
						context.checkStopped();
						restoreAfterFailedCalculation(recursionCallsCounterBeforeCalculation);
						registerErrorWhileCalculate(
								StringModel.STRING_RESOURCES.ERROR_WHILE_EXECUTING_THE_CALCULATE
										+ StringInvariant.SPACE + StringModel.STRING_RESOURCES.EXCEPTION
										+ StringInvariant.COLON_SPACE
										+ StringUtils.getSimpleName(e)
										+ StringInvariant.COLON_SPACE
										+ StringUtils.trimNotNull(e.Message)
						);
						return Double.NaN;
					}
				} finally {
					if (context.isStopped()) restoreAfterFailedCalculation(recursionCallsCounterBeforeCalculation);
					activeCalculations--;
					activeCancelId = previousCancelId;
					context.leaveExpression();
				}
			} catch (EvaluationContext.Stop) when (owner || hostEntry) {
				context.reportStop(this);
				return Double.NaN;
			} finally {
				if (owner) context.endOperation();
			}
		}
		private void restoreAfterFailedCalculation(int recursionCallsCounterBeforeCalculation) {
			recursionCallsCounter = recursionCallsCounterBeforeCalculation;
			if (recursionCallsCounterBeforeCalculation == 0) markAsNotFullyCompiled();
		}
		private String makeStepDescription() {
			String stepDescription;
			if (description.Trim().Length > 0) stepDescription = description.Trim() + StringInvariant.SPACE_EQUAL_SPACE + expressionString.Trim();
			else stepDescription = expressionString.Trim();
			return stepDescription;
		}
		private void registerCalculationStepRecord(CalcStepsRegister calcStepsRegister, int stepsRegisteredCounter, String stepDescription) {
			CalcStepRecord stepRecord = new CalcStepRecord();
			stepRecord.numberGroup = calcStepsRegister.stepNumberGroup;
			stepRecord.numberGroupWithin = stepsRegisteredCounter;
			stepRecord.description = stepDescription;
			stepRecord.content = ExpressionUtils.tokensListToString(tokensList);
			stepRecord.type = calcStepsRegister.stepType;

			if (stepsRegisteredCounter == 1)
				stepRecord.firstInGroup = true;

			calcStepsRegister.calcStepRecords.Add(stepRecord);
		}
		private void registerCalculationStepRecord(CalcStepsRegister calcStepsRegister, int stepsRegisteredCounter, String stepDescription, double result) {
			CalcStepRecord stepRecord = new CalcStepRecord();
			stepRecord.numberGroup = calcStepsRegister.stepNumberGroup;
			stepRecord.numberGroupWithin = stepsRegisteredCounter;
			stepRecord.description = stepDescription;
			stepRecord.content = ExpressionUtils.tokensListToString(tokensList);
			stepRecord.type = calcStepsRegister.stepType;
			stepRecord.lastInGroup = true;
			calcStepsRegister.calcStepRecords.Add(stepRecord);
			calcStepsRegister.stepNumberGroup--;
			if (calcStepsRegister.stepNumberGroup == 0) {
				calcStepsRegister.result = result;
				calcStepsRegister.computingTime = computingTime;
				calcStepsRegister.errorMessage = errorMessage;
			}
		}
		private int calculateFirstAndFullyCompile(CalcStepsRegister calcStepsRegister, String stepDescription,
		                                         EvaluationContext context) {
			/*
			 * position for particular tokens types
			 */
			int calculusPos, ifPos, iffPos, variadicFunPos;
			int depArgPos, recArgPos, f3ArgPos, f2ArgPos;
			int f1ArgPos, userFunPos, plusPos, minusPos;
			int multiplyPos, dividePos, divideQuotientPos, powerPos, tetrationPos;
			int powerNum, powerSignPos, factPos, modPos, percPos;
			int negPos, rootOperGroupPos, andGroupPos, orGroupPos;
			int implGroupPos, bolPos, eqPos, neqPos;
			int ltPos, gtPos, leqPos, geqPos;
			int commaPos, lParPos, rParPos, bitwisePos;
			int bitwiseComplPos, nanCoalescePos;
			int tokensNumber, maxPartLevel;
			bool maxPartLevelNotInterrupted;
			bool depArgFound;
			int lPos, rPos;
			int tokenIndex, pos, p;
			int firstPos;
			Token token, tokenL, tokenR;
			Argument argument;
			List<int> commas = null;
			int emptyLoopCounter = 0;
			bool storeStepsInRegister = true;
			int stepsRegisteredCounter = 0;
			CalcStepRecord.StepType stepTypePrev = CalcStepRecord.StepType.Unknown;

			bool reuseLevelRange = calcStepsRegister == null && !verboseMode && !internalClone
					&& activeCalculations == 1 && !compilationDetails.containsCalculus && !compilationDetails.containsIf
					&& tokensList.Count >= 64;
			int previousLeft = -1;
			int previousRight = -1;


			/* While exist token which needs to bee evaluated */
            do {
				if (storeStepsInRegister && calcStepsRegister != null) {
					stepsRegisteredCounter++;
					registerCalculationStepRecord(calcStepsRegister, stepsRegisteredCounter, stepDescription);
				}

				storeStepsInRegister = true;

				if (mXparser.isCalculationCancelled(activeCancelId)) {
                    registerErrorWhileCalculate(StringModel.STRING_RESOURCES.CANCEL_REQUEST_FINISHING);
                    return -1;
				}

				tokensNumber = tokensList.Count;
				context.consumeWork(tokensNumber);
				bool canReuseLevelRange = reuseLevelRange && !verboseMode;
				firstPos = -1;
				maxPartLevel = -1;
                maxPartLevelNotInterrupted = false;
				lPos = -1; rPos = -1;
                /*
				 * initializing tokens types positions
				 */
                calculusPos = -1; ifPos = -1; iffPos = -1; variadicFunPos = -1;
                recArgPos = -1; depArgPos = -1; f3ArgPos = -1; f2ArgPos = -1;
                f1ArgPos = -1; userFunPos = -1; plusPos = -1; minusPos = -1;
                multiplyPos = -1; dividePos = -1; divideQuotientPos = -1; powerPos = -1; tetrationPos = -1;
                factPos = -1; modPos = -1; percPos = -1; powerNum = 0; powerSignPos = -1;
                negPos = -1; rootOperGroupPos = -1; andGroupPos = -1; orGroupPos = -1;
                implGroupPos = -1; bolPos = -1; eqPos = -1; neqPos = -1;
                ltPos = -1; gtPos = -1; leqPos = -1; geqPos = -1;
                commaPos = -1; lParPos = -1; rParPos = -1; bitwisePos = -1;
                bitwiseComplPos = -1; nanCoalescePos = -1;
                /* calculus or if or iff operations ... */
                p = -1;
				if (compilationDetails.containsCalculus || compilationDetails.containsIf) do {
					p++;
					token = tokensList[p];
					if (token.tokenTypeId == CalculusOperator.TYPE_ID) calculusPos = p;
					else if (token.tokenTypeId == Function3Arg.TYPE_ID && token.tokenId == Function3Arg.IF_CONDITION_ID) ifPos = p;
					else if (token.tokenTypeId == FunctionVariadic.TYPE_ID && token.tokenId == FunctionVariadic.IFF_ID) iffPos = p;
				} while (p < tokensNumber - 1 && calculusPos < 0 && ifPos < 0 && iffPos < 0);
				if (calculusPos < 0 && ifPos < 0 && iffPos < 0) {
					/* Find start index of the tokens with the highest level */
					if (previousLeft >= 0) {
						lPos = previousLeft;
						rPos = previousRight;
					} else {
						for (tokenIndex = 0; tokenIndex < tokensNumber; tokenIndex++) {
							token = tokensList[tokenIndex];
							if (token.tokenLevel > maxPartLevel) {
								maxPartLevel = tokensList[tokenIndex].tokenLevel;
								lPos = tokenIndex;
	                            maxPartLevelNotInterrupted = true;
	                        }

							if (token.tokenLevel < maxPartLevel)
								maxPartLevelNotInterrupted = false;

							if (maxPartLevelNotInterrupted && token.tokenLevel == maxPartLevel)
								rPos = tokenIndex;

							if (token.tokenTypeId == Argument.TYPE_ID) {
								canReuseLevelRange = false;
								argument = argumentsList[ tokensList[tokenIndex].tokenId ];
								/*
								 * Only free arguments can be directly
								 * replaced with numbers. This is in order to
								 * avoid tokensList change in possible
								 * recursive calls from dependent arguments
								 * as dependent arguments will not work
								 * on argument clones. Here we are also checking
								 * if there is dependent argument in expression.
								 */
								if (argument.argumentType == Argument.FREE_ARGUMENT) FREE_ARGUMENT(tokenIndex);
								else depArgPos = tokenIndex;
							} else if (token.tokenTypeId == ConstantValue.TYPE_ID) {
								canReuseLevelRange = false;
								CONSTANT(tokenIndex);
							} else if (token.tokenTypeId == Unit.TYPE_ID) {
								canReuseLevelRange = false;
								UNIT(tokenIndex);
							} else if (token.tokenTypeId == Constant.TYPE_ID) {
								canReuseLevelRange = false;
								USER_CONSTANT(tokenIndex);
							} else if (token.tokenTypeId == RandomVariable.TYPE_ID) {
								canReuseLevelRange = false;
								RANDOM_VARIABLE(tokenIndex);
							}
						}
					}
					if (lPos < 0) {
                        registerErrorWhileCalculate(StringModel.STRING_RESOURCES.INTERNAL_ERROR_STRANGE_TOKEN_LEVEL_FINISHING);
                        return -1;
					}
					/*
					 * If dependent argument was found then dependent arguments
					 * in the tokensList need to replaced one after another in
					 * separate loops as tokensList might change in some other
					 * call done in possible recursive call.
					 *
					 * Argument x = new Argument("x = 2*y");
					 * Argument y = new Argument("y = 2*x");
					 * x.addDefinitions(y);
					 * y.addDefinitions(x);
					 */
					if (depArgPos >= 0) {
						do {
							depArgFound = false;
							int currentTokensNumber = tokensList.Count;
							for (tokenIndex = 0; tokenIndex < currentTokensNumber; tokenIndex++) {
								token = tokensList[tokenIndex];
                                if (token.tokenTypeId != Argument.TYPE_ID)
                                    continue;
                                argument = argumentsList[tokensList[tokenIndex].tokenId];
                                if (argument.argumentType != Argument.DEPENDENT_ARGUMENT)
                                    continue;
								if (calcStepsRegister != null) stepTypePrev = calcStepsRegister.stepType;
								DEPENDENT_ARGUMENT(tokenIndex, calcStepsRegister);
								if (calcStepsRegister != null) {
									calcStepsRegister.stepType = stepTypePrev;
									stepsRegisteredCounter++;
									registerCalculationStepRecord(calcStepsRegister, stepsRegisteredCounter, stepDescription);
								}
								depArgFound = true;
								break;
							}
						} while (depArgFound);
						storeStepsInRegister = false;
					}
					else {
						if (verboseMode) {
                            printSystemInfo(StringModel.STRING_RESOURCES.PARSING + StringInvariant.SPACE + StringUtils.surroundBracketsAddSpace(lPos + StringInvariant.COMMA_SPACE + rPos), WITH_EXP_STR);
                            showParsing(lPos, rPos);
						}
						/* if no calculus operations were found
						 * check for other tokens
						 */
						bool leftIsNumber;
						bool rigthIsNumber;
						for (pos = lPos; pos <= rPos; pos++) {
							leftIsNumber = false;
							rigthIsNumber = false;
							token = tokensList[pos];
							if (pos - 1 >= 0) {
								tokenL = tokensList[pos - 1];
								if (tokenL.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) leftIsNumber = true;
							}
							if (pos + 1 < tokensNumber) {
								tokenR = tokensList[pos + 1];
								if (tokenR.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) rigthIsNumber = true;
							}
							if (token.tokenTypeId == RecursiveArgument.TYPE_ID_RECURSIVE && recArgPos < 0) recArgPos = pos;
							else if (token.tokenTypeId == FunctionVariadic.TYPE_ID && variadicFunPos < 0) variadicFunPos = pos;
							else if (token.tokenTypeId == Function3Arg.TYPE_ID && f3ArgPos < 0) f3ArgPos = pos;
							else if (token.tokenTypeId == Function2Arg.TYPE_ID && f2ArgPos < 0) f2ArgPos = pos;
							else if (token.tokenTypeId == Function1Arg.TYPE_ID && f1ArgPos < 0) f1ArgPos = pos;
							else if (token.tokenTypeId == Function.TYPE_ID && userFunPos < 0) userFunPos = pos;
							else if (token.tokenTypeId == Operator.TYPE_ID) {
								if (token.tokenId == Operator.POWER_ID) {
									powerPos = leftIsNumber && rigthIsNumber ? pos : -1;
									powerNum++;
								} else if (token.tokenId == Operator.TETRATION_ID && leftIsNumber && rigthIsNumber) tetrationPos = pos;
								else if (token.tokenId == Operator.FACT_ID && factPos < 0 && leftIsNumber) factPos = pos;
								else if (token.tokenId == Operator.PERC_ID && percPos < 0 && leftIsNumber) percPos = pos;
								else if ((token.tokenId == Operator.SQUARE_ROOT_ID || token.tokenId == Operator.CUBE_ROOT_ID || token.tokenId == Operator.FOURTH_ROOT_ID) && rootOperGroupPos < 0 && rigthIsNumber) rootOperGroupPos = pos;
								else if (token.tokenId == Operator.MOD_ID && modPos < 0 && leftIsNumber && rigthIsNumber) modPos = pos;
								else if (token.tokenId == Operator.PLUS_ID && plusPos < 0 && rigthIsNumber) plusPos = pos;
								else if (token.tokenId == Operator.MINUS_ID && minusPos < 0 && rigthIsNumber) minusPos = pos;
								else if (token.tokenId == Operator.MULTIPLY_ID && multiplyPos < 0 && leftIsNumber && rigthIsNumber) multiplyPos = pos;
								else if (token.tokenId == Operator.DIVIDE_ID && dividePos < 0 && leftIsNumber && rigthIsNumber) dividePos = pos;
								else if (token.tokenId == Operator.DIVIDE_QUOTIENT_ID && divideQuotientPos < 0 && leftIsNumber && rigthIsNumber) divideQuotientPos = pos;
								else if (token.tokenId == Operator.NAN_COALESCE_ID && nanCoalescePos < 0 && leftIsNumber && rigthIsNumber) nanCoalescePos = pos;
							} else if (token.tokenTypeId == BooleanOperator.TYPE_ID) {
								if (token.tokenId == BooleanOperator.NEG_ID && negPos < 0 && rigthIsNumber) negPos = pos;
								else if (leftIsNumber && rigthIsNumber) {
									if ((token.tokenId == BooleanOperator.AND_ID || token.tokenId == BooleanOperator.NAND_ID) && andGroupPos < 0) andGroupPos = pos;
									else if ((token.tokenId == BooleanOperator.OR_ID || token.tokenId == BooleanOperator.NOR_ID || token.tokenId == BooleanOperator.XOR_ID) && orGroupPos < 0) orGroupPos = pos;
									else if ((token.tokenId == BooleanOperator.IMP_ID || token.tokenId == BooleanOperator.CIMP_ID || token.tokenId == BooleanOperator.NIMP_ID || token.tokenId == BooleanOperator.CNIMP_ID || token.tokenId == BooleanOperator.EQV_ID) && implGroupPos < 0) implGroupPos = pos;
									else if (bolPos < 0) bolPos = pos;
								}
							} else if (token.tokenTypeId == BinaryRelation.TYPE_ID) {
								if (token.tokenId == BinaryRelation.EQ_ID && eqPos < 0 && leftIsNumber && rigthIsNumber) eqPos = pos;
								else if (token.tokenId == BinaryRelation.NEQ_ID && neqPos < 0 && leftIsNumber && rigthIsNumber) neqPos = pos;
								else if (token.tokenId == BinaryRelation.LT_ID && ltPos < 0 && leftIsNumber && rigthIsNumber) ltPos = pos;
								else if (token.tokenId == BinaryRelation.GT_ID && gtPos < 0 && leftIsNumber && rigthIsNumber) gtPos = pos;
								else if (token.tokenId == BinaryRelation.LEQ_ID && leqPos < 0 && leftIsNumber && rigthIsNumber) leqPos = pos;
								else if (token.tokenId == BinaryRelation.GEQ_ID && geqPos < 0 && leftIsNumber && rigthIsNumber) geqPos = pos;
							} else if (token.tokenTypeId == BitwiseOperator.TYPE_ID) {
								if (token.tokenId == BitwiseOperator.COMPL_ID && bitwiseComplPos < 0 && rigthIsNumber) bitwiseComplPos = pos;
								else if (bitwisePos < 0 && leftIsNumber && rigthIsNumber) bitwisePos = pos;
							} else if (token.tokenTypeId == ParserSymbol.TYPE_ID) {
								if (token.tokenId == ParserSymbol.COMMA_ID) {
									if (commaPos < 0) commas = new List<int>();
									commas.Add(pos);
									commaPos = pos;
								} else if (token.tokenId == ParserSymbol.LEFT_PARENTHESES_ID && lParPos < 0) lParPos = pos;
								else if (token.tokenId == ParserSymbol.RIGHT_PARENTHESES_ID && rParPos < 0) rParPos = pos;
							}
						}
						/*
						 * powering should be done using backwards sequence
						 */
						if (powerNum > 0 && powerPos < 0) {
							p = rPos+1;
							do {
								p--;
								token = tokensList[p];
								if (token.tokenTypeId == Operator.TYPE_ID && token.tokenId == Operator.POWER_ID) {
									if (p + 2 <= rPos) {
										Token sign = tokensList[p+1];
										if (sign.tokenTypeId == Operator.TYPE_ID &&
												(sign.tokenId == Operator.MINUS_ID || sign.tokenId == Operator.PLUS_ID) &&
												tokensList[p+2].tokenTypeId == ParserSymbol.NUMBER_TYPE_ID)
											powerSignPos = p+1;
									}
									break;
								}
							} while (p > lPos);
						}
					}
				}
				if (calculusPos >= 0) calculusCalc(calculusPos);
				else if (ifPos >= 0) IF_CONDITION(ifPos);
				else if (iffPos >= 0) IFF(iffPos);
				else if (recArgPos >= 0) RECURSIVE_ARGUMENT(recArgPos);
				else if (variadicFunPos >= 0) variadicFunCalc(variadicFunPos);
				else if (f3ArgPos >= 0) f3ArgCalc(f3ArgPos);
				else if (f2ArgPos >= 0) f2ArgCalc(f2ArgPos);
				else if (f1ArgPos >= 0) f1ArgCalc(f1ArgPos);
				else if (userFunPos >= 0) {
					if (calcStepsRegister != null) stepTypePrev = calcStepsRegister.stepType;
					USER_FUNCTION(userFunPos, calcStepsRegister);
					if (calcStepsRegister != null) calcStepsRegister.stepType = stepTypePrev;
				} else if (tetrationPos >= 0) TETRATION(tetrationPos);
				else if (powerPos >= 0) POWER(powerPos);
				else if (factPos >= 0) FACT(factPos);
				else if (percPos >= 0) PERC(percPos);
				else if (modPos >= 0) MODULO(modPos);
				else if (negPos >= 0) NEG(negPos);
				else if (rootOperGroupPos >= 0) rootOperCalc(rootOperGroupPos);
                else if (powerSignPos >= 0) {
                    if (tokensList[powerSignPos].tokenId == Operator.MINUS_ID) MINUS(powerSignPos);
                    else PLUS(powerSignPos);
                }
				else if (bitwiseComplPos >= 0) BITWISE_COMPL(bitwiseComplPos);
				else if (multiplyPos >= 0 || dividePos >= 0 || divideQuotientPos >= 0) {
					firstPos = ExpressionUtils.findNonNegativeMinimum(multiplyPos, dividePos, divideQuotientPos);
					if (multiplyPos == firstPos) MULTIPLY(multiplyPos);
					else if (dividePos == firstPos) DIVIDE(dividePos);
					else if (divideQuotientPos == firstPos) DIVIDE_QUOTIENT(divideQuotientPos);
				} else
				if (minusPos >= 0 || plusPos >= 0) {
					firstPos = ExpressionUtils.findNonNegativeMinimum(minusPos, plusPos);
					if (minusPos == firstPos) MINUS(minusPos);
					else if (plusPos == firstPos) PLUS(plusPos);
				} else
				if (neqPos >= 0) NEQ(neqPos);
				else if (eqPos >= 0) EQ(eqPos);
				else if (ltPos >= 0) LT(ltPos);
				else if (gtPos >= 0) GT(gtPos);
				else if (leqPos >= 0) LEQ(leqPos);
				else if (geqPos >= 0) GEQ(geqPos);
				else if (commaPos >= 0) {
					for (int i = commas.Count-1; i >= 0; i--)
						COMMA(commas[i]);
					storeStepsInRegister = false;
				} else if (andGroupPos >= 0) bolCalc(andGroupPos);
				else if (orGroupPos >= 0) bolCalc(orGroupPos);
				else if (implGroupPos >= 0) bolCalc(implGroupPos);
				else if (bolPos >= 0) bolCalc(bolPos);
				else if (bitwisePos >= 0) bitwiseCalc(bitwisePos);
				else if (nanCoalescePos >= 0) NAN_COALESCE(nanCoalescePos);
				else if (lParPos >= 0 && rParPos > lParPos) {
					PARENTHESES(lParPos,rParPos);
					storeStepsInRegister = false;
				}

				previousLeft = -1;
				// Only an interior binary arithmetic reduction preserves this highest-level run.
				if (canReuseLevelRange && firstPos > lPos && firstPos < rPos && tokensList.Count == tokensNumber - 2) {
					previousLeft = lPos;
					previousRight = rPos - 2;
				}

				if (verboseMode) {
					showParsing(0, tokensList.Count - 1);
                    printSystemInfo(StringInvariant.SPACE + StringModel.STRING_RESOURCES.DONE + StringInvariant.NEW_LINE, NO_EXP_STR);
                }

				if (tokensList.Count == tokensNumber) emptyLoopCounter++;
				else emptyLoopCounter = 0;

				if (emptyLoopCounter > 10) {
                    registerErrorWhileCalculate(StringModel.STRING_RESOURCES.FATAL_ERROR_DO_NOT_KNOW_WHAT_TO_DO_WITH_THE_ENCOUNTERED_TOKEN);
                    return -1;
				}

			} while (tokensList.Count > 1);

			if (!compilationDetails.containsIf)
				isFullyCompiled = true;

			return stepsRegisteredCounter;
		}

		/*
		 * Only a flat binary add/subtract plan has a predictable contiguous span
		 * of dead tokens. Qualify the full plan before executing any of it.
		 */
		private bool isFlatAddSubPlan(List<CompiledElement> plan, int firstArithmetic) {
			int size = tokensList.Count;
			if (size % 2 == 0 || firstArithmetic < 0) return false;

			int argumentStep = 0;
			for (int position = 0; position < size; position += 2) {
				Token operand = tokensList[position];
				if (operand.tokenTypeId == Argument.TYPE_ID) {
					if (argumentStep >= firstArithmetic || operand.tokenId < 0 || operand.tokenId >= argumentsList.Count)
						return false;
					CompiledElement entry = plan[argumentStep++];
					if (entry == null || entry.toCall != CompiledElement.ToCall.FREE_ARGUMENT || entry.position1 != position)
						return false;
					Argument argument = argumentsList[operand.tokenId];
					if (argument.GetType() != typeof(Argument) || argument.argumentType != Argument.FREE_ARGUMENT
							|| argument.getArgumentBodyType() != Argument.BODY_RUNTIME)
						return false;
				} else if (operand.tokenTypeId != ParserSymbol.NUMBER_TYPE_ID)
					return false;

				if (position + 1 < size) {
					Token operation = tokensList[position + 1];
					if (operation.tokenTypeId != Operator.TYPE_ID) return false;
					CompiledElement entry = plan[firstArithmetic + position / 2];
					if (entry == null || entry.position1 != 1) return false;
					if (operation.tokenId == Operator.PLUS_ID) {
						if (entry.toCall != CompiledElement.ToCall.PLUS) return false;
					} else if (operation.tokenId != Operator.MINUS_ID || entry.toCall != CompiledElement.ToCall.MINUS)
						return false;
				}
			}
			return argumentStep == firstArithmetic;
		}

		private int applyFlatAddSubPlan(List<CompiledElement> plan, int firstArithmetic) {
			int step = 0;
			int operationPos = 1;
			Token left = null;
			try {
				foreach (CompiledElement entry in plan) {
					if (mXparser.isCalculationCancelled(activeCancelId)) break;
					if (step < firstArithmetic)
						FREE_ARGUMENT(entry.position1);
					else {
						if (step == firstArithmetic) left = tokensList[0];
						double a = left.tokenValue;
						double b = tokensList[operationPos + 1].tokenValue;
						double result;
						if (entry.toCall == CompiledElement.ToCall.MINUS)
							result = disableRounding ? a - b : MathFunctions.minus(a, b);
						else
							result = disableRounding ? a + b : MathFunctions.plus(a, b);
						setToNumber(operationPos, result, true);
						left = tokensList[operationPos];
						operationPos += 2;
					}
					step++;
				}
			} finally {
				// Make the usual working list visible on success, cancellation and failure.
				if (operationPos > 1) {
					tokensList[0] = left;
					tokensList.RemoveRange(1, operationPos - 1);
				}
			}
			if (step == plan.Count) return 0;
			registerErrorWhileCalculate(StringModel.STRING_RESOURCES.CANCEL_REQUEST_FINISHING);
			return -1;
		}

		private int rejectCompiledSequence() {
			markAsNotFullyCompiled();
			registerErrorWhileCalculate(StringModel.STRING_RESOURCES.FATAL_ERROR_DO_NOT_KNOW_WHAT_TO_DO_WITH_THE_ENCOUNTERED_TOKEN);
			return -1;
		}

		private int applySequenceFromCompilation(CalcStepsRegister calcStepsRegister, String stepDescription,
		                                         EvaluationContext context) {
			if (initialCompilationDetails == null || initialCompilationDetails.compiledElements == null)
				return rejectCompiledSequence();
			List<CompiledElement> plan = initialCompilationDetails.compiledElements;
			context.consumeWork(plan.Count);
			if (tokensList.Count >= 64 && calcStepsRegister == null && !verboseMode && !internalClone
					&& activeCalculations == 1) {
				int firstArithmetic = plan.Count - tokensList.Count / 2;
				if (isFlatAddSubPlan(plan, firstArithmetic)) return applyFlatAddSubPlan(plan, firstArithmetic);
			}
			int stepsRegisteredCounter = 0;
			CalcStepRecord.StepType stepTypePrev = CalcStepRecord.StepType.Unknown;
			bool storeStepsInRegister = true;
			foreach (CompiledElement compiledElement in plan) {

				if (mXparser.isCalculationCancelled(activeCancelId)) {
					registerErrorWhileCalculate(StringModel.STRING_RESOURCES.CANCEL_REQUEST_FINISHING);
					return -1;
				}
				if (compiledElement == null) return rejectCompiledSequence();
				int pos = compiledElement.position1;
				int tokenCount = tokensList.Count;
				if (pos < 0 || pos >= tokenCount) return rejectCompiledSequence();
				if (compiledElement.toCall == CompiledElement.ToCall.PARENTHESES
						&& (compiledElement.position2 <= pos || compiledElement.position2 >= tokenCount))
					return rejectCompiledSequence();

				if (storeStepsInRegister && calcStepsRegister != null) {
					stepsRegisteredCounter++;
					registerCalculationStepRecord(calcStepsRegister, stepsRegisteredCounter, stepDescription);
				}

				storeStepsInRegister = true;

				if (verboseMode) {
					printSystemInfo(StringModel.STRING_RESOURCES.PARSING + StringInvariant.SPACE + StringUtils.surroundBracketsAddSpace(pos + StringInvariant.COMMA_SPACE + pos), WITH_EXP_STR);
					showParsing(pos,pos);
				}

				switch (compiledElement.toCall) {
					case CompiledElement.ToCall.FREE_ARGUMENT:
						FREE_ARGUMENT(pos);
						storeStepsInRegister = false;
						break;
					case CompiledElement.ToCall.CONSTANT:
						CONSTANT(pos);
						storeStepsInRegister = false;
						break;
					case CompiledElement.ToCall.UNIT:
						UNIT(pos);
						storeStepsInRegister = false;
						break;
					case CompiledElement.ToCall.USER_CONSTANT:
						USER_CONSTANT(pos);
						storeStepsInRegister = false;
						break;
					case CompiledElement.ToCall.RANDOM_VARIABLE:
						RANDOM_VARIABLE(pos);
						storeStepsInRegister = false;
						break;
					case CompiledElement.ToCall.DEPENDENT_ARGUMENT:
						if (calcStepsRegister != null) stepTypePrev = calcStepsRegister.stepType;
						DEPENDENT_ARGUMENT(pos, calcStepsRegister);
						if (calcStepsRegister != null) calcStepsRegister.stepType = stepTypePrev;
						break;
					case CompiledElement.ToCall.calculusCalc: calculusCalc(pos); break;
					case CompiledElement.ToCall.IF_CONDITION: IF_CONDITION(pos); break;
					case CompiledElement.ToCall.IFF: IFF(pos); break;
					case CompiledElement.ToCall.RECURSIVE_ARGUMENT: RECURSIVE_ARGUMENT(pos); break;
					case CompiledElement.ToCall.variadicFunCalc: variadicFunCalc(pos); break;
					case CompiledElement.ToCall.f3ArgCalc: f3ArgCalc(pos); break;
					case CompiledElement.ToCall.f2ArgCalc: f2ArgCalc(pos); break;
					case CompiledElement.ToCall.f1ArgCalc: f1ArgCalc(pos); break;
					case CompiledElement.ToCall.USER_FUNCTION:
						if (calcStepsRegister != null) stepTypePrev = calcStepsRegister.stepType;
						USER_FUNCTION(pos, calcStepsRegister);
						if (calcStepsRegister != null) calcStepsRegister.stepType = stepTypePrev;
						break;
					case CompiledElement.ToCall.TETRATION: TETRATION(pos); break;
					case CompiledElement.ToCall.POWER: POWER(pos); break;
					case CompiledElement.ToCall.FACT: FACT(pos); break;
					case CompiledElement.ToCall.PERC: PERC(pos); break;
					case CompiledElement.ToCall.MODULO: MODULO(pos); break;
					case CompiledElement.ToCall.NEG: NEG(pos); break;
					case CompiledElement.ToCall.rootOperCalc: rootOperCalc(pos); break;
					case CompiledElement.ToCall.BITWISE_COMPL: BITWISE_COMPL(pos); break;
					case CompiledElement.ToCall.MULTIPLY: MULTIPLY(pos); break;
					case CompiledElement.ToCall.DIVIDE: DIVIDE(pos); break;
					case CompiledElement.ToCall.DIVIDE_QUOTIENT: DIVIDE_QUOTIENT(pos); break;
					case CompiledElement.ToCall.MINUS: MINUS(pos); break;
					case CompiledElement.ToCall.PLUS: PLUS(pos); break;
					case CompiledElement.ToCall.NEQ: NEQ(pos); break;
					case CompiledElement.ToCall.EQ: EQ(pos); break;
					case CompiledElement.ToCall.LT: LT(pos); break;
					case CompiledElement.ToCall.GT: GT(pos); break;
					case CompiledElement.ToCall.LEQ: LEQ(pos); break;
					case CompiledElement.ToCall.GEQ: GEQ(pos); break;
					case CompiledElement.ToCall.COMMA:
						COMMA(pos);
						storeStepsInRegister = false;
						break;
					case CompiledElement.ToCall.bolCalc: bolCalc(pos); break;
					case CompiledElement.ToCall.bitwiseCalc: bitwiseCalc(pos); break;
					case CompiledElement.ToCall.NAN_COALESCE: NAN_COALESCE(pos); break;
					case CompiledElement.ToCall.PARENTHESES:
						PARENTHESES(compiledElement.position1, compiledElement.position2);
						storeStepsInRegister = false;
						break;
					default: return rejectCompiledSequence();
				}

				if (verboseMode) {
					showParsing(0,tokensList.Count-1);
					printSystemInfo(StringInvariant.SPACE + StringModel.STRING_RESOURCES.DONE + StringInvariant.NEW_LINE, NO_EXP_STR);
				}

			}
			return tokensList.Count == 1 ? stepsRegisteredCounter : rejectCompiledSequence();
		}
		private double calculateInternal(CalcStepsRegister calcStepsRegister, bool argumentDefinition,
		                                 EvaluationContext context) {
			computingTime = 0;
			bool measureTime = !skipSampleTiming || verboseMode || calcStepsRegister != null;
			long startTime = measureTime ? mXparser.currentTimeMillis() : 0;
			if (verboseMode) {
                printSystemInfo(StringInvariant.NEW_LINE, NO_EXP_STR);
                printSystemInfo(StringInvariant.NEW_LINE, WITH_EXP_STR);
                printSystemInfo(StringModel.STRING_RESOURCES.STARTING + StringInvariant.NEW_LINE, WITH_EXP_STR);
                showArguments();
			}
			/*
			 * check expression syntax and
			 * evaluate expression string tokens
			 *
			 */
			if (!syntaxIsAlreadyCheckedNorErrors() && !tokensFromParent && !(argumentDefinition && tryPrepareIntegerArgumentDefinition()))
				syntaxStatus = checkSyntax();
			if (syntaxStatus == SYNTAX_ERROR) {
				if (verboseMode)
                    printSystemInfo(StringModel.STRING_RESOURCES.PROBLEM_WITH_EXPRESSION_SYNTAX + StringInvariant.NEW_LINE, NO_EXP_STR);
                /*
				 * Recursive counter to avoid infinite loops in expressions
				 * created in they way showed in below examples
				 *
				 * Argument x = new Argument("x = 2*y");
				 * Argument y = new Argument("y = 2*x");
				 * x.addDefinitions(y);
				 * y.addDefinitions(x);
				 *
				 * Function f = new Function("f(x) = 2*g(x)");
				 * Function g = new Function("g(x) = 2*f(x)");
				 * f.addDefinitions(g);
				 * g.addDefinitions(f);
				 *
				 */
                recursionCallsCounter = 0;
				return Double.NaN;
			}
			/*
			 * Building initial tokens only if this is first recursion call
			 * or we have expression clone, helps to solve problem with
			 * definitions similar to the below example
			 *
			 *
			 * Function f = new Function("f(x) = 2*g(x)");
			 * Function g = new Function("g(x) = 2*f(x)");
			 * f.addDefinitions(g);
			 * g.addDefinitions(f);
			 */
			if (recursionCallsCounter == 0 || internalClone)
				copyInitialTokens();
			/*
			 * if nothing to calculate return Double.NaN
			 */
			if (tokensList.Count == 0) {
                registerErrorWhileCalculate(StringModel.STRING_RESOURCES.EXPRESSION_DOES_NOT_CONTAIN_ANY_TOKENS);
                if (verboseMode)
                    printSystemInfo(StringModel.STRING_RESOURCES.EXPRESSION_DOES_NOT_CONTAIN_ANY_TOKENS + StringInvariant.NEW_LINE, NO_EXP_STR);
                recursionCallsCounter = 0;
				return Double.NaN;
			}
			/*
			 * Incrementing recursive counter to avoid infinite loops in expressions
			 * created in they way showed in below examples
			 *
			 * Argument x = new Argument("x = 2*y");
			 * Argument y = new Argument("y = 2*x");
			 * x.addDefinitions(y);
			 * y.addDefinitions(x);
			 *
			 * Function f = new Function("f(x) = 2*g(x)");
			 * Function g = new Function("g(x) = 2*f(x)");
			 * f.addDefinitions(g);
			 * g.addDefinitions(f);
			 *
			 */
			if (recursionCallsCounter == LOCAL_RECURSION_REJECTED || recursionCallsCounter >= mXparser.MAX_RECURSION_CALLS) {
				rejectLocalRecursion(context);
                if (verboseMode)
                    printSystemInfo(StringModel.STRING_RESOURCES.RECURSION_CALLS_COUNTER_EXCEEDED + StringInvariant.NEW_LINE, NO_EXP_STR);
                registerErrorWhileCalculate(StringModel.STRING_RESOURCES.RECURSION_CALLS_COUNTER_EXCEEDED);
                return Double.NaN;
			}
			recursionCallsCounter++;

            if (verboseMode)
                printSystemInfo(StringModel.STRING_RESOURCES.STARTING_CALCULATION_LOOP + StringInvariant.NEW_LINE, WITH_EXP_STR);

            CalcStepsRegister.stepNumberGroupIncrease(calcStepsRegister, this);
			String stepDescription = StringInvariant.EMPTY;
			if (calcStepsRegister != null)
                stepDescription = makeStepDescription();

			if (verboseMode)
				printSystemInfo(StringModel.STRING_RESOURCES.FULLY_COMPILED + StringInvariant.SPACE_EQUAL_SPACE + isFullyCompiled + StringInvariant.NEW_LINE, WITH_EXP_STR);

			int stepsRegisteredCounter;
            if (isFullyCompiled) {
				stepsRegisteredCounter = applySequenceFromCompilation(calcStepsRegister, stepDescription, context);
			} else {
				stepsRegisteredCounter = calculateFirstAndFullyCompile(calcStepsRegister, stepDescription, context);
			}
			if (stepsRegisteredCounter < 0) {
				if (recursionCallsCounter != LOCAL_RECURSION_REJECTED)
					recursionCallsCounter--;
				return Double.NaN;
			}

			if (verboseMode) {
                printSystemInfo(StringModel.STRING_RESOURCES.CALCULATED_VALUE + StringInvariant.COLON_SPACE + tokensList[0].tokenValue + StringInvariant.NEW_LINE, WITH_EXP_STR);
                printSystemInfo(StringModel.STRING_RESOURCES.EXITING + StringInvariant.NEW_LINE, WITH_EXP_STR);
                printSystemInfo(StringInvariant.NEW_LINE, NO_EXP_STR);
            }

			if (measureTime) {
				long endTime = mXparser.currentTimeMillis();
				computingTime = (endTime - startTime) / 1000.0;
			}
			if (recursionCallsCounter != LOCAL_RECURSION_REJECTED)
				recursionCallsCounter--;

			double result = tokensList[0].tokenValue;
			if (!disableRounding) result = ExpressionUtils.roundResult(result, activeCancelId);

			if (calcStepsRegister != null) {
				stepsRegisteredCounter++;
				registerCalculationStepRecord(calcStepsRegister, stepsRegisteredCounter, stepDescription, result);
			}

			if (!compilationDetails.containsIf)
				isFullyCompiled = true;

			return result;
		}

		private void registerCompiledElement(CompiledElement.ToCall toCall, int position) {
			if (initialCompilationDetails.containsIf) return;
			CompiledElement compiledElement = new CompiledElement();
			compiledElement.toCall = toCall;
			compiledElement.position1 = position;
			initialCompilationDetails.compiledElements.Add(compiledElement);
		}
		private void registerCompiledElement(CompiledElement.ToCall toCall, int position1, int position2) {
			if (initialCompilationDetails.containsIf) return;
			CompiledElement compiledElement = new CompiledElement();
			compiledElement.toCall = toCall;
			compiledElement.position1 = position1;
			compiledElement.position2 = position2;
			initialCompilationDetails.compiledElements.Add(compiledElement);
		}
		/// <summary>Calculates unary function</summary>
		/// <param name="pos">token position</param>
		private void f1ArgCalc(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.f1ArgCalc, pos);
			switch (tokensList[pos].tokenId) {
			case Function1Arg.SIN_ID: SIN(pos); break;
			case Function1Arg.COS_ID: COS(pos); break;
			case Function1Arg.TAN_ID: TAN(pos); break;
			case Function1Arg.CTAN_ID: CTAN(pos); break;
			case Function1Arg.SEC_ID: SEC(pos); break;
			case Function1Arg.COSEC_ID: COSEC(pos); break;
			case Function1Arg.ASIN_ID: ASIN(pos); break;
			case Function1Arg.ACOS_ID: ACOS(pos); break;
			case Function1Arg.ATAN_ID: ATAN(pos); break;
			case Function1Arg.ACTAN_ID: ACTAN(pos); break;
			case Function1Arg.LN_ID: LN(pos); break;
			case Function1Arg.LOG2_ID: LOG2(pos); break;
			case Function1Arg.LOG10_ID: LOG10(pos); break;
			case Function1Arg.RAD_ID: RAD(pos); break;
			case Function1Arg.EXP_ID: EXP(pos); break;
			case Function1Arg.SQRT_ID: SQRT(pos); break;
			case Function1Arg.SINH_ID: SINH(pos); break;
			case Function1Arg.COSH_ID: COSH(pos); break;
			case Function1Arg.TANH_ID: TANH(pos); break;
			case Function1Arg.COTH_ID: COTH(pos); break;
			case Function1Arg.SECH_ID: SECH(pos); break;
			case Function1Arg.CSCH_ID: CSCH(pos); break;
			case Function1Arg.DEG_ID: DEG(pos); break;
			case Function1Arg.ABS_ID: ABS(pos); break;
			case Function1Arg.SGN_ID: SGN(pos); break;
			case Function1Arg.FLOOR_ID: FLOOR(pos); break;
			case Function1Arg.CEIL_ID: CEIL(pos); break;
			case Function1Arg.NOT_ID: NOT(pos); break;
			case Function1Arg.ARSINH_ID: ARSINH(pos); break;
			case Function1Arg.ARCOSH_ID: ARCOSH(pos); break;
			case Function1Arg.ARTANH_ID: ARTANH(pos); break;
			case Function1Arg.ARCOTH_ID: ARCOTH(pos); break;
			case Function1Arg.ARSECH_ID: ARSECH(pos); break;
			case Function1Arg.ARCSCH_ID: ARCSCH(pos); break;
			case Function1Arg.SA_ID: SA(pos); break;
			case Function1Arg.SINC_ID: SINC(pos); break;
			case Function1Arg.BELL_NUMBER_ID: BELL_NUMBER(pos); break;
			case Function1Arg.LUCAS_NUMBER_ID: LUCAS_NUMBER(pos); break;
			case Function1Arg.FIBONACCI_NUMBER_ID: FIBONACCI_NUMBER(pos); break;
			case Function1Arg.CATALAN_NUMBER_ID: CATALAN_NUMBER(pos); break;
			case Function1Arg.HARMONIC_NUMBER_ID: HARMONIC_NUMBER(pos); break;
			case Function1Arg.IS_PRIME_ID: IS_PRIME(pos); break;
			case Function1Arg.PRIME_COUNT_ID: PRIME_COUNT(pos); break;
			case Function1Arg.EXP_INT_ID: EXP_INT(pos); break;
			case Function1Arg.LOG_INT_ID: LOG_INT(pos); break;
			case Function1Arg.OFF_LOG_INT_ID: OFF_LOG_INT(pos); break;
			case Function1Arg.GAUSS_ERF_ID: GAUSS_ERF(pos); break;
			case Function1Arg.GAUSS_ERFC_ID: GAUSS_ERFC(pos); break;
			case Function1Arg.GAUSS_ERF_INV_ID: GAUSS_ERF_INV(pos); break;
			case Function1Arg.GAUSS_ERFC_INV_ID: GAUSS_ERFC_INV(pos); break;
			case Function1Arg.ULP_ID: ULP(pos); break;
			case Function1Arg.ISNAN_ID: ISNAN(pos); break;
			case Function1Arg.NDIG10_ID: NDIG10(pos); break;
			case Function1Arg.NFACT_ID: NFACT(pos); break;
			case Function1Arg.ARCSEC_ID: ARCSEC(pos); break;
			case Function1Arg.ARCCSC_ID: ARCCSC(pos); break;
			case Function1Arg.GAMMA_ID: GAMMA(pos); break;
			case Function1Arg.LAMBERT_W0_ID: LAMBERT_W0(pos); break;
			case Function1Arg.LAMBERT_W1_ID: LAMBERT_W1(pos); break;
			case Function1Arg.SGN_GAMMA_ID: SGN_GAMMA(pos); break;
			case Function1Arg.LOG_GAMMA_ID: LOG_GAMMA(pos); break;
			case Function1Arg.DI_GAMMA_ID: DI_GAMMA(pos); break;
			case Function1Arg.PARAM_ID: UDF_PARAM(pos); break;
			case Function1Arg.RND_STUDENT_T_ID: RND_STUDENT_T(pos); break;
			case Function1Arg.RND_CHI2_ID: RND_CHI2(pos); break;
			}
		}
		/// <summary>Calculates binary function</summary>
		/// <param name="pos">Token position</param>
		private void f2ArgCalc(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.f2ArgCalc, pos);
			switch (tokensList[pos].tokenId) {
			case Function2Arg.ATAN2_ID: ATAN2(pos); break;
				case Function2Arg.LOG_ID: LOG(pos); break;
			case Function2Arg.MOD_ID: MOD(pos); break;
			case Function2Arg.BINOM_COEFF_ID: BINOM_COEFF(pos); break;
			case Function2Arg.BERNOULLI_NUMBER_ID: BERNOULLI_NUMBER(pos); break;
			case Function2Arg.STIRLING1_NUMBER_ID: STIRLING1_NUMBER(pos); break;
			case Function2Arg.STIRLING2_NUMBER_ID: STIRLING2_NUMBER(pos); break;
			case Function2Arg.WORPITZKY_NUMBER_ID: WORPITZKY_NUMBER(pos); break;
			case Function2Arg.EULER_NUMBER_ID: EULER_NUMBER(pos); break;
			case Function2Arg.KRONECKER_DELTA_ID: KRONECKER_DELTA(pos); break;
			case Function2Arg.EULER_POLYNOMIAL_ID: EULER_POLYNOMIAL(pos); break;
			case Function2Arg.HARMONIC_NUMBER_ID: HARMONIC2_NUMBER(pos); break;
			case Function2Arg.RND_UNIFORM_CONT_ID: RND_VAR_UNIFORM_CONT(pos); break;
			case Function2Arg.RND_UNIFORM_DISCR_ID: RND_VAR_UNIFORM_DISCR(pos); break;
			case Function2Arg.ROUND_ID: ROUND(pos); break;
			case Function2Arg.RND_NORMAL_ID: RND_NORMAL(pos); break;
			case Function2Arg.NDIG_ID: NDIG(pos); break;
			case Function2Arg.DIGIT10_ID: DIGIT10(pos); break;
			case Function2Arg.FACTVAL_ID: FACTVAL(pos); break;
			case Function2Arg.FACTEXP_ID: FACTEXP(pos); break;
			case Function2Arg.ROOT_ID: ROOT(pos); break;
			case Function2Arg.INC_GAMMA_LOWER_ID: INC_GAMMA_LOWER(pos); break;
			case Function2Arg.INC_GAMMA_UPPER_ID: INC_GAMMA_UPPER(pos); break;
			case Function2Arg.REG_GAMMA_LOWER_ID: REG_GAMMA_LOWER(pos); break;
			case Function2Arg.REG_GAMMA_UPPER_ID: REG_GAMMA_UPPER(pos); break;
			case Function2Arg.PERMUTATIONS_ID: PERMUTATIONS(pos); break;
			case Function2Arg.BETA_ID: BETA(pos); break;
			case Function2Arg.LOG_BETA_ID: LOG_BETA(pos); break;
			case Function2Arg.PDF_STUDENT_T_ID: PDF_STUDENT_T(pos); break;
			case Function2Arg.CDF_STUDENT_T_ID: CDF_STUDENT_T(pos); break;
			case Function2Arg.QNT_STUDENT_T_ID: QNT_STUDENT_T(pos); break;
			case Function2Arg.PDF_CHI2_ID: PDF_CHI2(pos); break;
			case Function2Arg.CDF_CHI2_ID: CDF_CHI2(pos); break;
			case Function2Arg.QNT_CHI2_ID: QNT_CHI2(pos); break;
			case Function2Arg.RND_F_SNEDECOR_ID: RND_F_SNEDECOR(pos); break;
            }
		}
		/// <summary>Calculates function with 3 arguments</summary>
		/// <param name="pos">Token position</param>
		private void f3ArgCalc(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.f3ArgCalc, pos);
			switch (tokensList[pos].tokenId) {
			case Function3Arg.IF_ID: IF(pos); break;
			case Function3Arg.CHI_ID: CHI(pos); break;
			case Function3Arg.CHI_LR_ID: CHI_LR(pos); break;
			case Function3Arg.CHI_L_ID: CHI_L(pos); break;
			case Function3Arg.CHI_R_ID: CHI_R(pos); break;
			case Function3Arg.PDF_UNIFORM_CONT_ID: PDF_UNIFORM_CONT(pos); break;
			case Function3Arg.CDF_UNIFORM_CONT_ID: CDF_UNIFORM_CONT(pos); break;
			case Function3Arg.QNT_UNIFORM_CONT_ID: QNT_UNIFORM_CONT(pos); break;
			case Function3Arg.PDF_NORMAL_ID: PDF_NORMAL(pos); break;
			case Function3Arg.CDF_NORMAL_ID: CDF_NORMAL(pos); break;
			case Function3Arg.QNT_NORMAL_ID: QNT_NORMAL(pos); break;
			case Function3Arg.DIGIT_ID: DIGIT(pos); break;
			case Function3Arg.INC_BETA_ID: INC_BETA(pos); break;
			case Function3Arg.REG_BETA_ID: REG_BETA(pos); break;
			case Function3Arg.PDF_F_SNEDECOR_ID: PDF_F_SNEDECOR(pos); break;
			case Function3Arg.CDF_F_SNEDECOR_ID: CDF_F_SNEDECOR(pos); break;
			case Function3Arg.QNT_F_SNEDECOR_ID: QNT_F_SNEDECOR(pos); break;
			}
		}
		/// <summary>Calculates Variadic function</summary>
		/// <param name="pos">Token position</param>
		private void variadicFunCalc(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.variadicFunCalc, pos);
			switch (tokensList[pos].tokenId) {
			case FunctionVariadic.IFF_ID: IFF(pos); break;
			case FunctionVariadic.MIN_ID: MIN_VARIADIC(pos); break;
			case FunctionVariadic.MAX_ID: MAX_VARIADIC(pos); break;
			case FunctionVariadic.SUM_ID: SUM_VARIADIC(pos); break;
			case FunctionVariadic.PROD_ID: PROD_VARIADIC(pos); break;
			case FunctionVariadic.AVG_ID: AVG_VARIADIC(pos); break;
			case FunctionVariadic.VAR_ID: VAR_VARIADIC(pos); break;
			case FunctionVariadic.STD_ID: STD_VARIADIC(pos); break;
			case FunctionVariadic.CONT_FRAC_ID: CONTINUED_FRACTION(pos); break;
			case FunctionVariadic.CONT_POL_ID: CONTINUED_POLYNOMIAL(pos); break;
			case FunctionVariadic.GCD_ID: GCD(pos); break;
			case FunctionVariadic.LCM_ID: LCM(pos); break;
			case FunctionVariadic.RND_LIST_ID: RND_LIST(pos); break;
			case FunctionVariadic.COALESCE_ID: COALESCE(pos); break;
			case FunctionVariadic.OR_ID: OR_VARIADIC(pos); break;
			case FunctionVariadic.AND_ID: AND_VARIADIC(pos); break;
			case FunctionVariadic.XOR_ID: XOR_VARIADIC(pos); break;
			case FunctionVariadic.ARGMIN_ID: ARGMIN_VARIADIC(pos); break;
			case FunctionVariadic.ARGMAX_ID: ARGMAX_VARIADIC(pos); break;
			case FunctionVariadic.MEDIAN_ID: MEDIAN_VARIADIC(pos); break;
			case FunctionVariadic.MODE_ID: MODE_VARIADIC(pos); break;
			case FunctionVariadic.BASE_ID: BASE_VARIADIC(pos); break;
			case FunctionVariadic.NDIST_ID: NDIST_VARIADIC(pos); break;
			}
		}
		/// <summary>Calculates calculus operators</summary>
		/// <param name="pos"></param>
		private void calculusCalc(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.calculusCalc, pos);
			switch (tokensList[pos].tokenId) {
			case CalculusOperator.SUM_ID: SUM(pos); break;
			case CalculusOperator.PROD_ID: PROD(pos); break;
			case CalculusOperator.MIN_ID: MIN(pos); break;
			case CalculusOperator.MAX_ID: MAX(pos); break;
			case CalculusOperator.AVG_ID: AVG(pos); break;
			case CalculusOperator.VAR_ID: VAR(pos); break;
			case CalculusOperator.STD_ID: STD(pos); break;
			case CalculusOperator.INT_ID: INTEGRAL(pos); break;
			case CalculusOperator.SOLVE_ID: SOLVE(pos); break;
			case CalculusOperator.DER_ID: DERIVATIVE(pos, Calculus.GENERAL_DERIVATIVE); break;
			case CalculusOperator.DER_LEFT_ID: DERIVATIVE(pos, Calculus.LEFT_DERIVATIVE); break;
			case CalculusOperator.DER_RIGHT_ID: DERIVATIVE(pos, Calculus.RIGHT_DERIVATIVE); break;
			case CalculusOperator.DERN_ID: DERIVATIVE_NTH(pos, Calculus.GENERAL_DERIVATIVE); break;
			case CalculusOperator.FORW_DIFF_ID: FORWARD_DIFFERENCE(pos); break;
			case CalculusOperator.BACKW_DIFF_ID: BACKWARD_DIFFERENCE(pos); break;
			}
		}
		/// <summary>Unicode root operators</summary>
		/// <param name="pos"></param>
		private void rootOperCalc(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.rootOperCalc, pos);
			switch (tokensList[pos].tokenId) {
				case Operator.SQUARE_ROOT_ID: SQUARE_ROOT_OPERATOR(pos); break;
				case Operator.CUBE_ROOT_ID: CUBE_ROOT_OPERATOR(pos); break;
				case Operator.FOURTH_ROOT_ID: FOURTH_ROOT_OPERATOR(pos); break;
			}
		}
		/// <summary>Calculates bool operators</summary>
		/// <param name="pos"></param>
		private void bolCalc(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.bolCalc, pos);
			switch (tokensList[pos].tokenId) {
			case BooleanOperator.AND_ID: AND(pos); break;
			case BooleanOperator.CIMP_ID: CIMP(pos); break;
			case BooleanOperator.CNIMP_ID: CNIMP(pos); break;
			case BooleanOperator.EQV_ID: EQV(pos); break;
			case BooleanOperator.IMP_ID: IMP(pos); break;
			case BooleanOperator.NAND_ID: NAND(pos); break;
			case BooleanOperator.NIMP_ID: NIMP(pos); break;
			case BooleanOperator.NOR_ID: NOR(pos); break;
			case BooleanOperator.OR_ID: OR(pos); break;
			case BooleanOperator.XOR_ID: XOR(pos); break;
			}
		}
		/// <summary>Calculates Bitwise operators</summary>
		/// <param name="pos"></param>
		private void bitwiseCalc(int pos) {
			if (!isFullyCompiled) registerCompiledElement(CompiledElement.ToCall.bitwiseCalc, pos);
			switch (tokensList[pos].tokenId) {
			case BitwiseOperator.AND_ID: BITWISE_AND(pos); break;
			case BitwiseOperator.OR_ID: BITWISE_OR(pos); break;
			case BitwiseOperator.XOR_ID: BITWISE_XOR(pos); break;
			case BitwiseOperator.NAND_ID: BITWISE_NAND(pos); break;
			case BitwiseOperator.NOR_ID: BITWISE_NOR(pos); break;
			case BitwiseOperator.XNOR_ID: BITWISE_XNOR(pos); break;
			case BitwiseOperator.LEFT_SHIFT_ID: BITWISE_LEFT_SHIFT(pos); break;
			case BitwiseOperator.RIGHT_SHIFT_ID: BITWISE_RIGHT_SHIFT(pos); break;
			}
		}
		/*=================================================
		 *
		 * Parser methods
		 *
		 *=================================================
		 */
		/// <summary>Creates parser keywords list</summary>
		private void initParserKeyWords() {
			initParserKeyWords(mXparser.getBuiltinTokensConfig(), false);
		}

		private KeyWord initParserKeyWords(mXparser.BuiltinTokensConfig builtinTokens, bool forTokenization) {
			keyWordsList = new List<KeyWord>();
			ExpressionUtils.addParserKeyWords(parserKeyWordsOnly, UDFExpression, unicodeKeyWordsEnabled, keyWordsList);
			// The cached vocabulary places the localized number help entry immediately before the blank.
			// The decimal scanner uses its token metadata, but the name must not participate in keyword matching.
			KeyWord numberKeyword = null;
			if (forTokenization) {
				int numberIndex = keyWordsList.Count - 2;
				numberKeyword = keyWordsList[numberIndex];
				keyWordsList.RemoveAt(numberIndex);
			}
			modifyParserKeyWords(builtinTokens);
			validateParserKeyWords(builtinTokens);
			addUserDefinedKeyWords();
			return numberKeyword;
		}

		private static volatile ArgumentLiteralKeywords argumentLiteralKeywords;

		private sealed class ArgumentLiteralKeywords {
			private readonly String[] names;
			private readonly int numberIndex;

			private ArgumentLiteralKeywords(String[] names, int numberIndex) {
				this.names = names;
				this.numberIndex = numberIndex;
			}

			internal static ArgumentLiteralKeywords capture(List<KeyWord> keywords) {
				String[] names = new String[keywords.Count];
				HashSet<String> distinct = new HashSet<String>();
				int numberIndex = -1;
				for (int i = 0; i < names.Length; i++) {
					KeyWord keyword = keywords[i];
					if (keyword == null || keyword.wordString == null || !distinct.Add(keyword.wordString)) return null;
					names[i] = keyword.wordString;
					if (keyword.wordTypeId == ParserSymbol.NUMBER_TYPE_ID) {
						if (numberIndex >= 0 || keyword.wordId != ParserSymbol.NUMBER_ID) return null;
						numberIndex = i;
					}
				}
				return numberIndex >= 0 ? new ArgumentLiteralKeywords(names, numberIndex) : null;
			}

			internal bool matches(List<KeyWord> keywords) {
				if (keywords.Count != names.Length) return false;
				for (int i = 0; i < names.Length; i++) {
					KeyWord keyword = keywords[i];
					if (keyword == null || !ReferenceEquals(keyword.wordString, names[i])) return false;
					if ((keyword.wordTypeId == ParserSymbol.NUMBER_TYPE_ID) != (i == numberIndex)) return false;
				}
				return keywords[numberIndex].wordId == ParserSymbol.NUMBER_ID;
			}
		}

		// This check is only used on a freshly constructed argument body without definitions.
		private bool tryPrepareIntegerArgumentDefinition() {
			int length = expressionString.Length;
			if (length == 0 || length > 9) return false;
			int value = 0;
			for (int i = 0; i < length; i++) {
				int digit = expressionString[i] - '0';
				if (digit < 0 || digit > 9) return false;
				value = 10 * value + digit;
			}
			mXparser.BuiltinTokensConfig builtinTokens = mXparser.getBuiltinTokensConfig();
			if (!unicodeKeyWordsEnabled || builtinTokens.overrideBuiltinTokens || builtinTokens.hasTokenChanges()) return false;

			List<KeyWord> keywords = ExpressionUtils.getBaseKeyWordsList(false, false, unicodeKeyWordsEnabled);
			ArgumentLiteralKeywords snapshot = argumentLiteralKeywords;
			if (snapshot == null) {
				snapshot = ArgumentLiteralKeywords.capture(keywords);
				if (snapshot == null) return false;
				argumentLiteralKeywords = snapshot;
			} else if (!snapshot.matches(keywords)) return false;

			// A standalone ASCII integer needs only the standard number token and a distinct vocabulary.
			String recursionInfoLevel = ExpressionUtils.createExpressionDescription(description, expressionString);
			optionsChangesetNumber = builtinTokens.optionsChangesetNumber;
			registerPartialSyntaxStartingSyntaxCheck(recursionInfoLevel);
			expressionStringCleaned = expressionString;
			initialTokens = new List<Token>(1);
			Token token = Token.makeNumberToken();
			token.tokenStr = expressionString;
			token.keyWord = ParserSymbol.NUMBER_STR;
			token.tokenValue = value;
			initialTokens.Add(token);
			ExpressionUtils.evaluateTokensLevels(initialTokens);
			registerFinalSyntax(recursionInfoLevel, NO_SYNTAX_ERRORS);
			return true;
		}

		private void modifyParserKeyWords(mXparser.BuiltinTokensConfig builtinTokens) {
			bool toRemove = builtinTokens.tokensToRemove.Count > 0;
			bool toModify = builtinTokens.tokensToModify.Count > 0;

			if (!toRemove && !toModify)
				return;

			List<KeyWord> keyWordsToRemove = new List<KeyWord>();
			for (int i = 0; i < keyWordsList.Count; i++) {
				KeyWord kw = keyWordsList[i];

				if (	kw.wordTypeId == Function1Arg.TYPE_ID ||
						kw.wordTypeId == Function2Arg.TYPE_ID ||
						kw.wordTypeId == Function3Arg.TYPE_ID ||
						kw.wordTypeId == FunctionVariadic.TYPE_ID ||
						kw.wordTypeId == CalculusOperator.TYPE_ID ||
						kw.wordTypeId == ConstantValue.TYPE_ID ||
						kw.wordTypeId == RandomVariable.TYPE_ID ||
						kw.wordTypeId == Unit.TYPE_ID	) {

					if (toRemove)
						if (builtinTokens.tokensToRemove.Contains(kw.wordString))
							keyWordsToRemove.Add(kw);

					String wordString;
					String wordDescription;
					String wordSyntax;
					if (toModify) {
						foreach (TokenModification tm in builtinTokens.tokensToModify) {
							if (!tm.currentToken.Equals(kw.wordString))
								continue;
							wordString = tm.newToken;
							wordDescription = kw.description;
							if (tm.newTokenDescription != null)
								wordDescription = tm.newTokenDescription;
							wordSyntax = kw.syntax.Replace(tm.currentToken, tm.newToken);
							KeyWord newKw = new KeyWord(wordString, wordDescription, kw.wordId, wordSyntax, kw.since, kw.wordTypeId);
							keyWordsList[i] = newKw;
						}
					}
				}

			}

			if (toRemove && keyWordsToRemove.Count > 0)
				foreach (KeyWord kw in keyWordsToRemove)
					keyWordsList.Remove(kw);
		}

		/// <summary>Final validation of keywords</summary>
		private void validateParserKeyWords(mXparser.BuiltinTokensConfig builtinTokens) {
			if (!builtinTokens.overrideBuiltinTokens)
				return;

			/*
			 * Building list of user defined tokens
			 */
			List<String> userDefinedTokens = new List<String>();
			foreach (Argument arg in argumentsList)
				userDefinedTokens.Add( arg.getArgumentName() );
			foreach (Function fun in functionsList)
				userDefinedTokens.Add( fun.getFunctionName() );
			foreach (Constant cons in constantsList)
				userDefinedTokens.Add( cons.getConstantName() );
			/*
			 * If no user defined tokens then exit
			 */
			if (userDefinedTokens.Count == 0) return;
			/*
			 * Building list of built-in tokens to remove
			 */
			List<KeyWord> keyWordsToOverride = new List<KeyWord>();
			foreach (KeyWord kw in keyWordsList)
				if (userDefinedTokens.Contains(kw.wordString))
					keyWordsToOverride.Add(kw);
			/*
			 * If nothing to remove then exit
			 */
			if (keyWordsToOverride.Count == 0) return;
			/*
			 * Performing final override
			 */
			foreach (KeyWord kw in keyWordsToOverride)
				keyWordsList.Remove(kw);
		}

		/// <summary>Method used in case of implied multiplication, where x2x can be understood as x2*x
		///
		/// sum( x2x, 1, 20, 2*x2x)
		///
		/// x2x is not known and it will be prevented from split into x2*x</summary>
		/// <param name="token">The token</param>
		/// <returns>Returns true in case calculus argument was found</returns>
		private bool checkArgumentNameInCalculusOperator(Token token) {
			if (neverParseForImpliedMultiplication.Contains(token.tokenStr)) {
				initialTokens.Add(token);
				return true;
			}
			int initialTokensSize = initialTokens.Count;
			if (initialTokensSize < 2) return false;
			bool argumentNameFound = false;
			if (initialTokensSize >= 2) {
				Token tokenMinus2 = initialTokens[initialTokensSize - 2];
				if (tokenMinus2.tokenTypeId == CalculusOperator.TYPE_ID) {
					switch (tokenMinus2.tokenId) {
						case CalculusOperator.SUM_ID:
						case CalculusOperator.PROD_ID:
						case CalculusOperator.AVG_ID:
						case CalculusOperator.VAR_ID:
						case CalculusOperator.STD_ID:
						case CalculusOperator.MIN_ID:
						case CalculusOperator.MAX_ID:
							argumentNameFound = true;
							break;
					}
				}
			}

			if (initialTokensSize >= 4 && !argumentNameFound) {
				Token tokenMinus4 = initialTokens[initialTokensSize - 4];
				if (tokenMinus4.tokenTypeId == CalculusOperator.TYPE_ID) {
					switch (tokenMinus4.tokenId) {
						case CalculusOperator.INT_ID:
						case CalculusOperator.DER_ID:
						case CalculusOperator.DER_LEFT_ID:
						case CalculusOperator.DER_RIGHT_ID:
						case CalculusOperator.DERN_ID:
						case CalculusOperator.FORW_DIFF_ID:
						case CalculusOperator.BACKW_DIFF_ID:
						case CalculusOperator.SOLVE_ID:
							argumentNameFound = true;
							break;
					}
				}
			}

			if (argumentNameFound) {
				initialTokens.Add(token);
				neverParseForImpliedMultiplication.Add(token.tokenStr);
			}

			return argumentNameFound;
		}
		/// <summary>Check whether we have a case of '[abc]'</summary>
		/// <param name="token">The token</param>
		/// <returns>Returns true in case token is in a form of '[abc]'
		/// otherwise returns false.</returns>
		private bool checkSpecialConstantName(Token token) {
			int tokenStrLenght = token.tokenStr.Length;
			if (tokenStrLenght < 2) return false;
			if (token.tokenStr[0] != '[') return false;
			if (token.tokenStr[tokenStrLenght - 1] != ']') return false;
			initialTokensAdd(token);
			return true;
		}
		/// <summary>Checks whether unknown token represents number literal
		/// provided in different numeral base system, where
		/// base is between 1 and 36.</summary>
		/// <param name="token">The token not know to the parser</param>
		private bool checkOtherNumberBases(Token token) {
			int dotPos = 0;
			int tokenStrLength = token.tokenStr.Length;
			/* find dot position */
			if (tokenStrLength >= 2) {
				if (token.tokenStr[1] == '.')
					dotPos = 1;
			}
			if (dotPos == 0 && tokenStrLength >= 3) {
				if (token.tokenStr[2] == '.')
					dotPos = 2;
			}
			if (dotPos == 0 && tokenStrLength >= 4) {
				if (token.tokenStr[3] == '.')
					dotPos = 3;
			}
			if (dotPos == 0) return false;
			/* check if there is base indicator */
			String baseInd = token.tokenStr.Substring(0, dotPos).ToLowerInvariant();
			String numberLiteral = StringInvariant.EMPTY;
			if (tokenStrLength > dotPos + 1) numberLiteral = token.tokenStr.Substring(dotPos + 1);
			int numeralSystemBase = ExpressionUtils.getNumeralSystemBaseFromBaseInd(baseInd);
			/* if base was found, perform conversion */
			if (numeralSystemBase > 0 && numeralSystemBase <= 36) {
				double tokenValue = NumberTheory.convOthBase2DecimalWithCancel(numberLiteral, numeralSystemBase, activeCancelId);
				if (Double.IsNaN(tokenValue))
					return false;
				token.tokenTypeId = ParserSymbol.NUMBER_TYPE_ID;
				token.tokenId = ParserSymbol.NUMBER_ID;
				token.tokenValue = tokenValue;
				initialTokensAdd(token);
				return true;
			}
			return false;
		}
		private static int findOtherNumberBaseEnd(String text, int start) {
			int length = text.Length;
			int pos = start + 1;
			while (pos < length && pos - start <= 3 && text[pos] != '.') pos++;
			if (pos == length || pos - start > 3) return -1;
			int numeralBase = ExpressionUtils.getNumeralSystemBaseFromBaseInd(text.Substring(start, pos - start).ToLowerInvariant());
			if (numeralBase == 0) return -1;
			int digitsStart = ++pos;
			while (pos < length) {
				int digit = NumberTheory.digitIndex(text[pos]);
				if (numeralBase == 1 ? digit != 1 : digit < 0 || digit >= numeralBase) break;
				pos++;
			}
			return pos > digitsStart || numeralBase == 1 ? pos : -1;
		}

		/// <summary>Adds fraction token to the tokens list</summary>
		/// <param name="token">The token</param>
		private void addFractionToken(Token token) {
			int underscore1stPos = token.tokenStr.IndexOf('_');
			int underscore2ndPos = token.tokenStr.IndexOf('_', underscore1stPos + 1);
			bool mixedFraction = underscore2ndPos > 0;
			double fractionValue;
			if (mixedFraction) {
				String wholeStr = token.tokenStr.Substring(0, underscore1stPos);
				String numeratorStr = token.tokenStr.Substring(underscore1stPos + 1, underscore2ndPos - underscore1stPos - 1);
				String denominatorStr = token.tokenStr.Substring(underscore2ndPos + 1);
				double whole = StringUtils.parseDecimalLiteral(wholeStr);
				double numerator = StringUtils.parseDecimalLiteral(numeratorStr);
				double denominator = StringUtils.parseDecimalLiteral(denominatorStr);
				if (denominator == 0)
					fractionValue = Double.NaN;
				else {
					fractionValue = whole + numerator / denominator;
				}
			}
			else {
				String numeratorStr = token.tokenStr.Substring(0, underscore1stPos);
				String denominatorStr = token.tokenStr.Substring(underscore1stPos + 1);
				double numerator = StringUtils.parseDecimalLiteral(numeratorStr);
				double denominator = StringUtils.parseDecimalLiteral(denominatorStr);
				if (denominator == 0)
					fractionValue = Double.NaN;
				else {
					fractionValue = numerator / denominator;
				}
			}
			token.tokenTypeId = ParserSymbol.NUMBER_TYPE_ID;
			token.tokenId = ParserSymbol.NUMBER_ID;
			token.tokenValue = fractionValue;
			initialTokensAdd(token);
		}
		/// <summary>Checks whether unknown token represents fraction
		/// provided as fraction or mixed fraction</summary>
		/// <param name="token">The token not know to the parser</param>
		private bool checkFraction(Token token) {
			if (token.tokenStr.Length < 3) return false;
			if (findFractionLiteralEnd(token.tokenStr, 0) != token.tokenStr.Length - 1) return false;
			addFractionToken(token);
			return true;
		}
		/// <summary>Finds the longest decimal prefix without copying or rechecking prefixes.
		/// Returns its inclusive end, or -1. An unfinished fraction/exponent keeps
		/// the last complete prefix. allowTrailingDot preserves the .NET tokenizer's
		/// NumberStyles.Float spelling; regex-based callers require fractional digits.</summary>
		private static int findDecimalLiteralEnd(String str, int start, bool allowTrailingDot) {
			int length = str.Length;
			int pos = start;
			if (pos < length && (str[pos] == '+' || str[pos] == '-')) pos++;
			int integerStart = pos;
			while (pos < length && StringUtils.is0To9Digit(str[pos])) pos++;
			int numEnd = pos > integerStart ? pos - 1 : -1;
			if (pos < length && str[pos] == '.') {
				pos++;
				int fractionStart = pos;
				while (pos < length && StringUtils.is0To9Digit(str[pos])) pos++;
				if (pos > fractionStart || (allowTrailingDot && numEnd >= 0)) numEnd = pos - 1;
				else return numEnd;
			}
			if (numEnd < 0) return -1;
			if (pos < length && (str[pos] == 'e' || str[pos] == 'E')) {
				pos++;
				if (pos < length && (str[pos] == '+' || str[pos] == '-')) pos++;
				int exponentStart = pos;
				while (pos < length && StringUtils.is0To9Digit(str[pos])) pos++;
				if (pos > exponentStart) numEnd = pos - 1;
			}
			return numEnd;
		}
		/// <summary>Finds the longest INTEGER_INTEGER or INTEGER_INTEGER_INTEGER prefix.</summary>
		private static int findFractionLiteralEnd(String str, int start) {
			int length = str.Length;
			int pos = start;
			while (pos < length && StringUtils.is0To9Digit(str[pos])) pos++;
			if (pos == start) return -1;
			int numEnd = -1;
			for (int part = 0; part < 2; part++) {
				if (pos >= length || str[pos] != '_') break;
				pos++;
				int partStart = pos;
				while (pos < length && StringUtils.is0To9Digit(str[pos])) pos++;
				if (pos == partStart) break;
				numEnd = pos - 1;
			}
			return numEnd;
		}
		/// <summary>Handles implied multiplication while adding single token to the tokens list
		/// is checking preceding token</summary>
		/// <param name="token">The token</param>
		private void initialTokensAdd(Token token) {
			if (initialTokens.Count == 0) {
				initialTokens.Add(token);
				return;
			}
			/* Start: Implied Multiplication related part*/
			Token precedingToken = initialTokens[initialTokens.Count - 1];
			if (token.isSpecialTokenName()) {
				/* Special constant case [...]
				 * Excluding: '([a]', ';[a]', ',[a]', '+[a]', ....
				 */
				if (!precedingToken.isLeftParenthesis() &&
						!precedingToken.isBinaryOperator() &&
						!precedingToken.isParameterSeparator() &&
						!precedingToken.isUnaryLeftOperator()) {
					if (impliedMultiplicationMode) {
						initialTokens.Add(Token.makeMultiplyToken());
						initialTokens.Add(token);
						return;
					} else impliedMultiplicationError = true;
				}
			}
			else if (precedingToken.isSpecialTokenName()) {
				if (!token.isRightParenthesis() &&
						!token.isBinaryOperator() &&
						!token.isParameterSeparator() &&
						!token.isUnaryRightOperator()) {
					if (impliedMultiplicationMode) {
						initialTokens.Add(Token.makeMultiplyToken());
						initialTokens.Add(token);
						return;
					} else impliedMultiplicationError = true;
				}
			}
			else if (token.isLeftParenthesis()) {
				// ')(' case
				if (precedingToken.isRightParenthesis()) {
					if (impliedMultiplicationMode) {
						initialTokens.Add(Token.makeMultiplyToken());
						initialTokens.Add(token);
						return;
					} else impliedMultiplicationError = true;
				}
				// '2(' case
				if (precedingToken.isNumber()) {
					if (impliedMultiplicationMode) {
						initialTokens.Add(Token.makeMultiplyToken());
						initialTokens.Add(token);
						return;
					} else impliedMultiplicationError = true;
				}
				// 'e(', 'pi(' cases
				if (precedingToken.isIdentifier()) {
					if (impliedMultiplicationMode) {
						initialTokens.Add(Token.makeMultiplyToken());
						initialTokens.Add(token);
						return;
					} else impliedMultiplicationError = true;
				}
			} else if (precedingToken.isRightParenthesis()) {
				// ')2', ')h.1212', ')1_2_3' cases
				if (token.isNumber()) {
					if (impliedMultiplicationMode) {
						initialTokens.Add(Token.makeMultiplyToken());
						initialTokens.Add(token);
						return;
					} else impliedMultiplicationError = true;
				}
				// ')x', ')sin(x)', ')[sdf]' cases
				if (!token.isParameterSeparator() &&
						!token.isBinaryOperator() &&
						!token.isUnaryRightOperator() &&
						!token.isRightParenthesis()) {
					if (impliedMultiplicationMode) {
						initialTokens.Add(Token.makeMultiplyToken());
						initialTokens.Add(token);
						return;
					} else impliedMultiplicationError = true;
				}
			} else if (token.isUnicodeRootOperator()) {
				/* Unicode root operator */
				if (!precedingToken.isLeftParenthesis() &&
						!precedingToken.isBinaryOperator() &&
						!precedingToken.isParameterSeparator() &&
						!precedingToken.isUnaryLeftOperator()) {
					if (impliedMultiplicationMode) {
						initialTokens.Add(Token.makeMultiplyToken());
						initialTokens.Add(token);
						return;
					} else impliedMultiplicationError = true;
				}
			} else if (!token.isLeftParenthesis()
					&& !token.isRightParenthesis()
					&& !token.isBinaryOperator()
					&& !token.isParameterSeparator()
					&& !token.isUnaryRightOperator()) {
				/* Blank support: '2 x', 'n x', 'n sin(x)' */
				if (!precedingToken.isLeftParenthesis() &&
						!precedingToken.isRightParenthesis() &&
						!precedingToken.isBinaryOperator() &&
						!precedingToken.isParameterSeparator() &&
						!precedingToken.isUnaryLeftOperator()) {
					if (impliedMultiplicationMode) {
						initialTokens.Add(Token.makeMultiplyToken());
						initialTokens.Add(token);
						return;
					} else impliedMultiplicationError = true;
				}
			}
			/* End: Implied Multiplication related part*/
			initialTokens.Add(token);
		}
		/// <summary>Assign found known keyword to the token</summary>
		/// <param name="token">The token</param>
		/// <param name="keyWord">The keyword</param>
		private void assignKnownKeyword(Token token, KeyWord keyWord) {
			token.tokenTypeId = keyWord.wordTypeId;
			token.tokenId = keyWord.wordId;
			if (token.tokenTypeId == Argument.TYPE_ID)
				token.tokenValue = argumentsList[token.tokenId].argumentValue;
		}
		/// <summary>Tries to find known keyword for a given token
		/// via string matching</summary>
		/// <param name="tokenStr">Token string</param>
		/// <returns>known keyword if match found, otherwise not matched keyword</returns>
		private KeyWord tryFindKnownKeyword(String tokenStr, TokenizationKeywordIndex keywordIndex) {
			if (keywordIndex != null && tokenStr.Length != 0) {
				int kwId = keywordIndex.first(tokenStr[0]);
				while (kwId >= 0) {
					KeyWord kw = keyWordsList[kwId];
					if (kw.wordString.Equals(tokenStr))
						return kw;
					kwId = keywordIndex.next(kwId);
				}
			} else {
				foreach (KeyWord kw in keyWordsList) {
					if (kw.wordString.Equals(tokenStr))
						return kw;
				}
			}
			return new KeyWord();
		}
		/// <summary>Tries to find known keyword for a given token
		/// via string matching</summary>
		/// <param name="token">The token</param>
		/// <returns>true if keyword matched, otherwise false</returns>
		private bool tryAssignKnownKeyword(Token token) {
			KeyWord keyWord = tryFindKnownKeyword(token.tokenStr, null);
			if (keyWord.wordTypeId != KeyWord.NO_DEFINITION) {
				assignKnownKeyword(token, keyWord);
				return true;
			}
			return false;
		}
		/// <summary>Handles adding token part after single token split
		/// in the proces of parsing implied multiplication.</summary>
		/// <param name="tokenPart">The token part to be added to the token list</param>
		private void initialTokensAddTokenPart(TokenPart tokenPart) {
			Token token = new Token();
			token.tokenStr = tokenPart.str;
			switch (tokenPart.type) {
				case TokenPart.INTEGER:
				case TokenPart.DECIMAL:
					token.tokenValue = StringUtils.parseDecimalLiteral(token.tokenStr);
					token.tokenTypeId = ParserSymbol.NUMBER_TYPE_ID;
					token.tokenId = ParserSymbol.NUMBER_ID;
					initialTokensAdd(token);
					break;
				case TokenPart.FRACTION:
					addFractionToken(token);
					break;
				case TokenPart.OTHER_NUMERAL_BASE:
					checkOtherNumberBases(token);
					break;
				case TokenPart.KNOWN_KEYWORD:
					assignKnownKeyword(token, tokenPart.keyWord);
					initialTokensAdd(token);
					break;
				case TokenPart.UNKNOWN_NAME:
					initialTokensAdd(token);
					break;
			}
		}
		/// <summary>Handles implied multiplication logic in case of a single
		/// continuous string, e.g. no brackets</summary>
		/// <returns>returns true in case there was a reason to parse, otherwise returns false</returns>
		/// <remarks><para>Parameter <c>token</c>: The token</para></remarks>
		private bool checkNumberNameManyImpliedMultiplication(Token token, bool parenthesisIsOnTheRight, TokenizationKeywordIndex keywordIndex) {
			int tokenStrLength = token.tokenStr.Length;
			if (tokenStrLength < 2) return false;
			int longestName = tokenStrLength;
			if (tokenStrLength >= 32) {
				longestName = keywordLength(keyWordsList[0]);
				foreach (String name in neverParseForImpliedMultiplication) longestName = Math.Max(longestName, name.Length);
			}
			if (tokenStrLength >= 256 && !EvaluationContext.numericalWork()
					.tryConsumeNumericalWork((long)tokenStrLength * Math.Min(tokenStrLength, longestName))) return false;
			char c;
			bool canStartDecimal, decimalFound;
			bool canStartOtherNumberBase, otherNumberBaseFound;
			bool canStartFraction, fractionFound;
			bool canStartKeyword, keywordFound;
			bool isDigit;
			String substr = StringInvariant.EMPTY;
			KeyWord parserKeyword, kw;
			int lPos = 0;
			int rPos;
			int lastConsumedPos = -1;
			long nextCancelCheck = 256;
			List<TokenPart> tokenParts = new List<TokenPart>();
			TokenPart tokenPart = null;

			do {
				if (lPos >= nextCancelCheck) {
					if (mXparser.isCalculationCancelled(activeCancelId)) return false;
					nextCancelCheck = (long)lPos + 256;
				}
				canStartDecimal = false;
				canStartOtherNumberBase = false;

				c = token.tokenStr[lPos];
				isDigit = StringUtils.is0To9Digit(c);

				if (isDigit || c == '.' || c == '+' || c == '-')
					canStartDecimal = true;

				canStartFraction = isDigit;

				if (c == 'b' || c == 'B' || c == 'o' || c == 'O' || c == 'h' || c == 'H')
					canStartOtherNumberBase = true;

				canStartKeyword = !canStartDecimal;

				decimalFound = false;
				otherNumberBaseFound = false;
				fractionFound = false;
				keywordFound = false;
				parserKeyword = null;
				// Numeric candidates are scanned once; retain longest-match priority.
				int decimalEnd = canStartDecimal ? findDecimalLiteralEnd(token.tokenStr, lPos, false) : -1;
				int fractionEnd = canStartFraction ? findFractionLiteralEnd(token.tokenStr, lPos) : -1;
				int otherBaseEnd = canStartOtherNumberBase ? findOtherNumberBaseEnd(token.tokenStr, lPos) : -1;
				int nameEnd = lPos + Math.Min(longestName, tokenStrLength - lPos);
				int candidateEnd = canStartDecimal ? Math.Max(decimalEnd, fractionEnd) + 1 : Math.Max(nameEnd, otherBaseEnd);
				for (rPos = candidateEnd; rPos > lPos; rPos--) {
					substr = token.tokenStr.Substring(lPos, rPos - lPos);
					//  Longest possible decimal checking
					if (canStartDecimal) {
						decimalFound = rPos == decimalEnd + 1;
						if (decimalFound)
							break;
					}
					//  Longest possible fraction checking
					if (canStartFraction) {
						fractionFound = rPos == fractionEnd + 1;
						if (fractionFound)
							break;
					}
					//  Longest possible other numeral base checking
					if (canStartOtherNumberBase) {
						otherNumberBaseFound = rPos == otherBaseEnd;
						if (otherNumberBaseFound)
							break;
					}
					//  Longest possible keyword checking
					if (canStartKeyword) {
						kw = tryFindKnownKeyword(substr, keywordIndex);
						if (kw.wordTypeId != KeyWord.NO_DEFINITION) {
							if (!KeyWord.isFunctionForm(kw) || (rPos == tokenStrLength && parenthesisIsOnTheRight)) {
								parserKeyword = kw;
								keywordFound = true;
								break;
							}
						}
						else if (neverParseForImpliedMultiplication.Contains(substr)) {
							keywordFound = true;
							parserKeyword = new KeyWord();
                            break;
                        }
					}
				}

				if (decimalFound || fractionFound || otherNumberBaseFound || keywordFound) {
					// Checking if not recognized token was present
					if (lPos - lastConsumedPos > 1) {
						tokenPart = new TokenPart();
						tokenPart.str = token.tokenStr.Substring(lastConsumedPos + 1, lPos - (lastConsumedPos + 1) );
						tokenPart.type = TokenPart.UNKNOWN_NAME;
						tokenParts.Add(tokenPart);
					}

					tokenPart = new TokenPart();
					tokenPart.str = substr;
					if (decimalFound) {
						if (StringUtils.is0To9Digit(tokenPart.str[0])
								&& tokenPart.str.IndexOf('.') < 0 && tokenPart.str.IndexOf('e') < 0
								&& tokenPart.str.IndexOf('E') < 0) tokenPart.type = TokenPart.INTEGER;
						else tokenPart.type = TokenPart.DECIMAL;
					}

					if (fractionFound) tokenPart.type = TokenPart.FRACTION;
					if (otherNumberBaseFound) tokenPart.type = TokenPart.OTHER_NUMERAL_BASE;
					if (keywordFound) {
						tokenPart.type = TokenPart.KNOWN_KEYWORD;
						tokenPart.keyWord = parserKeyword;
					}

					tokenParts.Add(tokenPart);

					if (rPos > lPos) {
						lastConsumedPos = rPos - 1;
						lPos = rPos;
					} else {
						lastConsumedPos = tokenStrLength - 1;
						lPos = tokenStrLength;
					}
				}
				else {
					lPos++;
				}

			} while (lPos < tokenStrLength);

			if (lPos - lastConsumedPos > 1) {
				tokenPart = new TokenPart();
				tokenPart.str = token.tokenStr.Substring(lastConsumedPos + 1, lPos - (lastConsumedPos + 1) );
				tokenPart.type = TokenPart.UNKNOWN_NAME;
				tokenParts.Add(tokenPart);
			}

			if (tokenParts.Count == 1) {
				initialTokensAddTokenPart(tokenParts[0]);
				return true;
			}

			TokenPart partAtPos = null;
			TokenPart partAtPosPlus1 = null;

			bool foundNameFolloweByInteger;
			do {
				foundNameFolloweByInteger = false;
				int namePos;
				for (namePos = 0; namePos < tokenParts.Count - 1; namePos++) {
					partAtPos = tokenParts[namePos];
					partAtPosPlus1 = tokenParts[namePos + 1];
					if ((partAtPos.type == TokenPart.KNOWN_KEYWORD || partAtPos.type == TokenPart.UNKNOWN_NAME)
							&& partAtPosPlus1.type == TokenPart.INTEGER) {
						foundNameFolloweByInteger = true;
						break;
					}
				}
				if (foundNameFolloweByInteger) {
					partAtPos.str = partAtPos.str + partAtPosPlus1.str;
					partAtPos.type = TokenPart.UNKNOWN_NAME;
					partAtPos.keyWord = null;
					tokenParts.RemoveAt(namePos + 1);
				}
			} while (foundNameFolloweByInteger);

			if (tokenParts.Count == 1) {
				initialTokensAddTokenPart(tokenParts[0]);
				return true;
			}

			for (int i = 0; i < tokenParts.Count; i++) {
				if (i > 0) initialTokens.Add(Token.makeMultiplyToken());
				initialTokensAddTokenPart(tokenParts[i]);
			}

			return true;
		}

		/// <summary>Adds expression token
		/// Method is called by the tokenExpressionString()
		/// while parsing string expression</summary>
		/// <remarks><para>Parameter <c>tokenStr</c>: the token string</para><para>Parameter <c>keyWord</c>: the keyword</para></remarks>
		private void addToken(String tokenStr, KeyWord keyWord, bool parenthesisIsOnTheRight, TokenizationKeywordIndex keywordIndex) {
			Token token = new Token();
			token.tokenStr = tokenStr;
			token.keyWord = keyWord.wordString;
			token.tokenTypeId = keyWord.wordTypeId;
			token.tokenId = keyWord.wordId;
			if (token.tokenTypeId != Token.NOT_MATCHED)
				initialTokensAdd(token);
			if (token.tokenTypeId == Argument.TYPE_ID) {
				token.tokenValue = argumentsList[token.tokenId].argumentValue;
			} else if (token.tokenTypeId == ParserSymbol.NUMBER_TYPE_ID) {
				token.tokenValue = StringUtils.parseDecimalLiteral(token.tokenStr);
				token.keyWord = ParserSymbol.NUMBER_STR;
			} else if (token.tokenTypeId == Token.NOT_MATCHED) {
				bool alternativeMatchFound = checkArgumentNameInCalculusOperator(token);
				if (!alternativeMatchFound) alternativeMatchFound = checkSpecialConstantName(token);
				if (!alternativeMatchFound) alternativeMatchFound = checkOtherNumberBases(token);
				if (!alternativeMatchFound) alternativeMatchFound = checkFraction(token);
				if (impliedMultiplicationMode && !alternativeMatchFound) alternativeMatchFound = checkNumberNameManyImpliedMultiplication(token, parenthesisIsOnTheRight, keywordIndex);
				if (!alternativeMatchFound) initialTokensAdd(token);
			}
		}
		private void addToken(String tokenStr, KeyWord keyWord) {
			addToken(tokenStr, keyWord, false, null);
		}

		private void addUserDefinedKeyWords() {
			if (parserKeyWordsOnly)
				return;
			ExpressionUtils.addArgumentsKeyWords(argumentsList, keyWordsList);
			ExpressionUtils.addFunctionsKeyWords(functionsList, keyWordsList);
			ExpressionUtils.addConstantsKeyWords(constantsList, keyWordsList);
		}

		private const int ASCII_KEYWORD_BUCKETS = 128;

		private sealed class TokenizationKeywordIndex {
			private readonly int[] candidates;
			private readonly List<KeyWord> keywords;
			private Dictionary<char, int> unicodeHeads;

			internal TokenizationKeywordIndex(int[] candidates, List<KeyWord> keywords) {
				this.candidates = candidates;
				this.keywords = keywords;
			}

			internal int first(char first) {
				if (first < ASCII_KEYWORD_BUCKETS) return candidates[first] - 1;
				if (unicodeHeads == null) {
					unicodeHeads = new Dictionary<char, int>();
					for (int i = keywords.Count - 1; i >= 0; i--) {
						char initial = keywords[i].wordString[0];
						if (initial >= ASCII_KEYWORD_BUCKETS) {
							int previous;
							if (unicodeHeads.TryGetValue(initial, out previous)) candidates[ASCII_KEYWORD_BUCKETS + i] = previous;
							unicodeHeads[initial] = i + 1;
						}
					}
				}
				int head;
				return unicodeHeads.TryGetValue(first, out head) ? head - 1 : -1;
			}

			internal int next(int keyword) {
				return candidates[ASCII_KEYWORD_BUCKETS + keyword] - 1;
			}
		}

		private TokenizationKeywordIndex indexKeywords() {
			int size = keyWordsList.Count;
			int[] candidates = new int[ASCII_KEYWORD_BUCKETS + size];
			for (int kwId = size - 1; kwId >= 0; kwId--) {
				KeyWord kw = keyWordsList[kwId];
				if (kw == null || kw.wordString == null || kw.wordString.Length == 0)
					return null;
				char first = kw.wordString[0];
				if (first < ASCII_KEYWORD_BUCKETS) {
					// Store one-based indices so zero marks an empty bucket or the end.
					candidates[ASCII_KEYWORD_BUCKETS + kwId] = candidates[first];
					candidates[first] = kwId + 1;
				}
			}
			return new TokenizationKeywordIndex(candidates, keyWordsList);
		}

		/*
		 * Preserve this port's actual sort order, including ties. Publish only an
		 * immutable integer layout for the first ordinary case of each definition count.
		 */
		private static readonly TokenizationKeywordOrderSlot[] tokenizationKeywordOrders = {
			new TokenizationKeywordOrderSlot(), new TokenizationKeywordOrderSlot(),
			new TokenizationKeywordOrderSlot(), new TokenizationKeywordOrderSlot(),
			new TokenizationKeywordOrderSlot()
		};

		private sealed class TokenizationKeywordOrderSlot {
			internal volatile TokenizationKeywordOrder order;

			internal void publish(TokenizationKeywordOrder completed) {
				lock (this) {
					if (order == null) order = completed;
				}
			}
		}

		private sealed class TokenizationKeywordOrder {
			private readonly int[] lengths;
			private readonly int[] swapWith;

			internal TokenizationKeywordOrder(int[] lengths, int[] swapWith) {
				this.lengths = lengths;
				this.swapWith = swapWith;
			}

			internal bool matches(List<KeyWord> keywords) {
				if (lengths.Length != keywords.Count) return false;
				for (int i = 0; i < lengths.Length; i++)
					if (keywordLength(keywords[i]) != lengths[i]) return false;
				return true;
			}

			internal void apply(List<KeyWord> keywords) {
				for (int i = 0; i < swapWith.Length; i++)
					if (swapWith[i] != i) {
						KeyWord previous = keywords[i];
						keywords[i] = keywords[swapWith[i]];
						keywords[swapWith[i]] = previous;
					}
			}
		}

		private static int keywordLength(KeyWord keyword) {
			return keyword == null || keyword.wordString == null ? -1 : keyword.wordString.Length;
		}

		private void sortTokenizationKeyWords(mXparser.BuiltinTokensConfig builtinTokens) {
			int definitions = parserKeyWordsOnly ? 0 : argumentsList.Count + functionsList.Count + constantsList.Count;
			if (definitions > 4 || keyWordsList.Count > 1024 || parserKeyWordsOnly || UDFExpression || !unicodeKeyWordsEnabled
					|| builtinTokens.overrideBuiltinTokens || builtinTokens.hasTokenChanges()) {
				keyWordsList.Sort(new DescKwLenComparator());
				return;
			}

			TokenizationKeywordOrderSlot slot = tokenizationKeywordOrders[definitions];
			TokenizationKeywordOrder order = slot.order;
			if (order != null) {
				if (order.matches(keyWordsList))
					order.apply(keyWordsList);
				else
					keyWordsList.Sort(new DescKwLenComparator());
				return;
			}

			int size = keyWordsList.Count;
			int[] lengths = new int[size];
			Dictionary<KeyWord, int> originalPositions = new Dictionary<KeyWord, int>(size, ReferenceComparer<KeyWord>.INSTANCE);
			for (int i = 0; i < size; i++) {
				KeyWord keyword = keyWordsList[i];
				lengths[i] = keywordLength(keyword);
				if (lengths[i] < 0) {
					keyWordsList.Sort(new DescKwLenComparator());
					return;
				}
				originalPositions[keyword] = i;
			}
			keyWordsList.Sort(new DescKwLenComparator());
			if (originalPositions.Count != size) return;

			int[] swapWith = new int[size];
			int[] sourceAt = new int[size];
			int[] positionOf = new int[size];
			for (int i = 0; i < size; i++) {
				sourceAt[i] = i;
				positionOf[i] = i;
			}
			for (int i = 0; i < size; i++) {
				int source = originalPositions[keyWordsList[i]];
				int from = positionOf[source];
				swapWith[i] = from;
				int displaced = sourceAt[i];
				sourceAt[from] = displaced;
				positionOf[displaced] = from;
			}
			slot.publish(new TokenizationKeywordOrder(lengths, swapWith));
		}

		private bool reserveTokenizationWork(int length) {
			return !mXparser.isCalculationCancelled(activeCancelId)
					&& EvaluationContext.numericalWork().tryConsumeNumericalWork(length);
		}

		/// <summary>Tokenizing expressiong string</summary>
		private bool tokenizeExpressionString(mXparser.BuiltinTokensConfig builtinTokens, bool prepared) {
			impliedMultiplicationError = false;
            /*
			 * Add parser and argument keywords
			 */
            KeyWord numberKeyword = initParserKeyWords(builtinTokens, true);
            sortTokenizationKeyWords(builtinTokens);
			/*
			 * Evaluate position after sorting for the following keywords types
			 *    plus operator
			 *    minus operator
			 *
			 * Above mentioned information is required
			 * when distinguishing between numbers (regexp) and operators
			 *
			 * For exmaple
			 *
			 * 1-2 : two numbers and one operator, but -2 is also a valid number
			 * (-2)+3 : two number and one operator
			 */
			int plusKwId = ConstantValue.NaN;
			int minusKwId = ConstantValue.NaN;
			for (int kwId = 0; kwId < keyWordsList.Count; kwId++) {
				if (keyWordsList[kwId].wordTypeId == Operator.TYPE_ID) {
					if (keyWordsList[kwId].wordId == Operator.PLUS_ID) plusKwId = kwId;
					if (keyWordsList[kwId].wordId == Operator.MINUS_ID) minusKwId = kwId;
				}
			}
			initialTokens = new List<Token>();
			neverParseForImpliedMultiplication = new HashSet<String>();
			int expLen = expressionString.Length;
			if (expLen == 0) return true;
			/*
			 * Clearing expression string from spaces
			 */
			if (!prepared && (syntaxStatus == SYNTAX_ERROR || syntaxStatus == SYNTAX_STATUS_UNKNOWN)) cleanExpressionString();
			String newExpressionString = expressionStringCleaned;
			/*
			 * words list and tokens list
			 */
			if (newExpressionString.Length == 0) return true;
			if (!prepared && newExpressionString.Length >= 256
					&& !reserveTokenizationWork(newExpressionString.Length)) return false;
			TokenizationKeywordIndex keywordIndex = newExpressionString.Length >= 32 ? indexKeywords() : null;
			int lastPos = 0; /* position of the keyword previously added*/
			int pos = 0; /* current position */
			long nextCancelCheck = 256;
			String tokenStr = StringInvariant.EMPTY;
			bool matchFoundPrev = false; /* unknown keyword (previous) */
            bool matchFound = false; /* unknown keyword (current) */
			KeyWord kw = null;
			String kwStr = StringInvariant.EMPTY;
			char precedingChar;
			char followingChar;
			char firstChar;
			int lastRightBracket = -2;
			bool specialConstFound = false;
			String specialConstStr = StringInvariant.EMPTY;
			/*
			 * Check all available positions in the expression tokens list
			 */
			do {
				if (pos >= nextCancelCheck) {
					if (mXparser.isCalculationCancelled(activeCancelId)) return false;
					nextCancelCheck = (long)pos + 256;
				}
				/* Scan once, and never rescan a suffix whose left boundary rejects it. */
				int numEnd = -1;
				if (pos == 0 || StringUtils.canBeSeparatingChar(newExpressionString[pos - 1]))
					numEnd = findDecimalLiteralEnd(newExpressionString, pos, true);
				if (numEnd >= 0)
					if (numEnd < newExpressionString.Length - 1) {
						followingChar = newExpressionString[numEnd + 1];
						if (!StringUtils.canBeSeparatingChar(followingChar)) numEnd = -1;
					}
				if (numEnd >= 0) {
					/*
					 * If preceding word was unknown
					 *
					 * For example:
					 *    'abc-2'
					 *
					 *   number starts with '-', preceding word 'abc'
					 *   is not known by the parser
					 */
					if (!matchFoundPrev && pos > 0) {
						/*
						 * add preceding word to the list of tokens
						 * as unknown keyword word
						 */
						tokenStr = newExpressionString.Substring(lastPos, pos-lastPos);
						addToken(tokenStr, new KeyWord(), StringUtils.charIsLeftParenthesis(newExpressionString, pos), keywordIndex);
					}
					/*
					 * Check leading operators ('-' or '+')
					 *
					 * For example:
					 *    '2-1' :  1(num) -(op) 2(num) = 1(num)
					 *    -1+2  : -1(num) +(op) 2(num) = 1(num)
					 */
					firstChar = newExpressionString[pos];
					bool leadingOp = true;
					if (firstChar == '-' || firstChar == '+') {
						if (initialTokens.Count > 0) {
							Token lastToken = initialTokens[initialTokens.Count-1];
							if (	(lastToken.tokenTypeId == Operator.TYPE_ID && lastToken.tokenId != Operator.FACT_ID && lastToken.tokenId != Operator.PERC_ID) ||
									lastToken.tokenTypeId == BinaryRelation.TYPE_ID ||
									lastToken.tokenTypeId == BooleanOperator.TYPE_ID ||
									lastToken.tokenTypeId == BitwiseOperator.TYPE_ID ||
									(lastToken.tokenTypeId == ParserSymbol.TYPE_ID && lastToken.tokenId == ParserSymbol.LEFT_PARENTHESES_ID)	)
								leadingOp = false;
							 else leadingOp = true;
						} else leadingOp = false;
					} else leadingOp = false;
					/*
					 * If leading operator was found
					 */
					if (leadingOp) {
						/*
						 * Add leading operator to the tokens list
						 */
						if (firstChar == '-') addToken("-", keyWordsList[minusKwId] );
						if (firstChar == '+') addToken("+", keyWordsList[plusKwId] );
						pos++;
					}
					/*
					 * Add found number to the tokens list
					 */
					tokenStr = newExpressionString.Substring(pos, numEnd+1-pos);
					addToken(tokenStr, numberKeyword);
					/*
					 * change current position (just after the number ends)
					 */
					pos = numEnd+1;
					lastPos = pos;
					/*
					 * Mark match status indicators
					 */
					matchFound = true;
					matchFoundPrev = true;
				} else {
					/*
					 * If there is no number which starts with current position
					 * Check for known keywords
					 */
					matchFound = false;
					firstChar = newExpressionString[pos];
					bool indexed = keywordIndex != null;
					int kwId = indexed ? keywordIndex.first(firstChar) : 0;
					while (kwId >= 0) {
						kw = keyWordsList[kwId];
						kwStr = kw.wordString;
						if (pos + kwStr.Length <= newExpressionString.Length) {
							if (String.CompareOrdinal(newExpressionString, pos, kwStr, 0, kwStr.Length) == 0)
								matchFound = true;
							/*
							 * If keyword is known by the parser
							 * and keyword is not a special keyword of the form [...]
							 */
							if (matchFound && firstChar != '[') {
								/*
								 * If keyword is in the form of identifier
								 * then check preceding and following characters
								 */
								if (	kw.wordTypeId == Argument.TYPE_ID ||
										kw.wordTypeId == RecursiveArgument.TYPE_ID_RECURSIVE ||
										kw.wordTypeId == Function1Arg.TYPE_ID ||
										kw.wordTypeId == Function2Arg.TYPE_ID ||
										kw.wordTypeId == Function3Arg.TYPE_ID ||
										kw.wordTypeId == FunctionVariadic.TYPE_ID ||
										kw.wordTypeId == ConstantValue.TYPE_ID ||
										kw.wordTypeId == Constant.TYPE_ID ||
										kw.wordTypeId == RandomVariable.TYPE_ID ||
										kw.wordTypeId == Unit.TYPE_ID ||
										kw.wordTypeId == Function.TYPE_ID ||
										kw.wordTypeId == CalculusOperator.TYPE_ID	) {
									/*
									 * Checking preceding character
									 */
									if (pos > 0) {
										precedingChar = newExpressionString[pos - 1];
										if (!StringUtils.canBeSeparatingChar(precedingChar)) matchFound = false;
									}
									/*
									 * Checking following character
									 */
									if (matchFound && pos + kwStr.Length < newExpressionString.Length) {
										followingChar = newExpressionString[pos + kwStr.Length];
										if (!StringUtils.canBeSeparatingChar(followingChar)) matchFound = false;
									}
								}
							}
						}
						if (matchFound)
							break;
						if (indexed)
							kwId = keywordIndex.next(kwId);
						else
							kwId = kwId < keyWordsList.Count - 1 ? kwId + 1 : -1;
					}

					/*
					 * If keyword was unknown to the parser
					 * but it might be a special constant keyword in the for [...]
					 */
					specialConstFound = false;
					if (!matchFound) {
						if (firstChar == '[') {
							if (lastRightBracket == -2) lastRightBracket = newExpressionString.LastIndexOf(']');
							if (pos < lastRightBracket) {
								int end = newExpressionString.IndexOf(']', pos + 1);
								specialConstFound = true;
								specialConstStr = newExpressionString.Substring(pos, end + 1 - pos);
							}
						}
					}

					/*
					 * If keyword known by the parser was found
					 */
					if (matchFound || specialConstFound)  {
						/*
						 * if preceding word was not known by the parser
						 */
						if (!matchFoundPrev && pos > 0) {
							/*
							 * Add preceding word to the tokens list
							 * as unknown keyword
							 */
							tokenStr = newExpressionString.Substring(lastPos, pos - lastPos);
							addToken(tokenStr, new KeyWord(), StringUtils.charIsLeftParenthesis(newExpressionString, pos), keywordIndex);
						}
						matchFoundPrev = true;
						/*
						 * Add current (known by the parser or special constant)
						 * keyword to the tokens list
						 */
						if (matchFound) {
							tokenStr = newExpressionString.Substring(pos, kwStr.Length);
							if ( !(kw.wordTypeId == ParserSymbol.TYPE_ID && kw.wordId == ParserSymbol.BLANK_ID) ) {
								addToken(tokenStr, kw);
							}
						} else {
							tokenStr = specialConstStr;
							addToken(tokenStr, new KeyWord(), false, keywordIndex);
						}
						/*
						 * Remember position where las adeed word ends + 1
						 */
						lastPos = pos+ tokenStr.Length;
						/*
						 * Change current position;
						 */
						pos = pos + tokenStr.Length;
					} else {
						/*
						 * Update preceding word indicator
						 */
						matchFoundPrev = false;
						/*
						 * Increment position if possible
						 */
						if (pos < newExpressionString.Length)
							pos++;
					}
				}
			/*
			 * while there is still something to analyse
			 */
			} while (pos < newExpressionString.Length);
			/*
			 * If keyword was not known by the parser
			 * and end with the string end
			 * it needs to be added to the tokens list
			 * as unknown keyword
			 */
			if (!matchFound) {
				tokenStr = newExpressionString.Substring(lastPos, pos - lastPos);
				addToken(tokenStr, new KeyWord(), StringUtils.charIsLeftParenthesis(newExpressionString, pos), keywordIndex);
			}
			/*
			 * Evaluate tokens levels
			 *
			 * token level identifies the sequence of parsing
			 */
			ExpressionUtils.evaluateTokensLevels(initialTokens);
			return true;
		}

		/// <summary>Restore all clone fields before replay; source tokens stay untouched.</summary>
		private void copyReusableTokens() {
			if (reusableTokensSource != initialTokens || reusableTokens == null
					|| reusableTokens.Length != initialTokens.Count) {
				reusableTokens = new Token[initialTokens.Count];
				reusableTokensSource = null;
				tokensList = new List<Token>(initialTokens.Count);
				int initialIndex = 0;
				foreach (Token token in initialTokens) {
					Token workingToken = token.clone();
					reusableTokens[initialIndex++] = workingToken;
					tokensList.Add(workingToken);
				}
				// Commit the cache key only after every token has been cloned.
				reusableTokensSource = initialTokens;
				return;
			}
			tokensList.Clear();
			int index = 0;
			foreach (Token token in initialTokens) {
				Token workingToken = reusableTokens[index++];
				if (!Object.ReferenceEquals(workingToken.keyWord, token.keyWord)) workingToken.keyWord = token.keyWord;
				if (!Object.ReferenceEquals(workingToken.tokenStr, token.tokenStr)) workingToken.tokenStr = token.tokenStr;
				workingToken.tokenId = token.tokenId;
				workingToken.tokenLevel = token.tokenLevel;
				workingToken.tokenTypeId = token.tokenTypeId;
				workingToken.tokenValue = token.tokenValue;
				if (!Object.ReferenceEquals(workingToken.looksLike, token.looksLike)) workingToken.looksLike = token.looksLike;
				tokensList.Add(workingToken);
			}
		}

        /// <summary>copy initial tokens list to tokens list and prepares initial compilation details</summary>
        private void copyInitialTokens() {
			bool prepareInitialTokensListInfo = false;
			if (!isFullyCompiled || initialCompilationDetails == null || initialCompilationDetails.compiledElements == null) {
				isFullyCompiled = false;
				initialCompilationDetails = new CompilationDetails();
				initialCompilationDetails.compiledElements = new List<CompiledElement>();
				prepareInitialTokensListInfo = true;
			}

			// Re-entry must keep fresh token identities for the outer frame's locals.
			if (!prepareInitialTokensListInfo && activeCalculations == 1
					&& !initialCompilationDetails.containsCalculus && !initialCompilationDetails.containsIf) {
				copyReusableTokens();
			} else {
				tokensList = new List<Token>(initialTokens.Count);

				if (prepareInitialTokensListInfo) {
					foreach (Token token in initialTokens) {
						tokensList.Add(token.clone());
						if (token.tokenTypeId == CalculusOperator.TYPE_ID)
							initialCompilationDetails.containsCalculus = true;
						else if (token.tokenTypeId == Function3Arg.TYPE_ID && token.tokenId == Function3Arg.IF_CONDITION_ID)
							initialCompilationDetails.containsIf = true;
						else if (token.tokenTypeId == FunctionVariadic.TYPE_ID && token.tokenId == FunctionVariadic.IFF_ID)
							initialCompilationDetails.containsIf = true;
					}
				} else {
					foreach (Token token in initialTokens)
						tokensList.Add(token.clone());
				}
			}

			if (compilationDetails == null)
				compilationDetails = new CompilationDetails();

			compilationDetails.containsCalculus = initialCompilationDetails.containsCalculus;
			compilationDetails.containsIf = initialCompilationDetails.containsIf;
			compilationDetails.compiledElements = initialCompilationDetails.compiledElements;
		}
		/// <summary>Tokenizes expression string and returns tokens list,
		/// including: string, type, level.</summary>
		/// <returns>Copy of initial tokens.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.Token"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.consolePrintTokens(List{Token})"/>
		public List<Token> getCopyOfInitialTokens() {
            if (expressionString == null) return new List<Token>();
            if (!tokenizeExpressionString(mXparser.getBuiltinTokensConfig(), false)) return new List<Token>();
            return ExpressionUtils.getCopyOfInitialTokens(expressionString, initialTokens);
        }
		/// <summary>Returns this expression in classical mathematical LaTeX notation, without
		/// math-mode delimiters. Values, user function bodies and numerical algorithm
		/// settings are not evaluated. Undefined symbols with unambiguous structure
		/// are supported. This method uses <see cref="org.mariuszgromada.math.mxparser.Expression.getCopyOfInitialTokens()"/> and has
		/// the same tokenization/cache and extension-metadata behavior as that method.
		/// The returned notation describes the formula, not numerical implementation
		/// details such as rounding, angular mode or special values at singularities.</summary>
		/// <returns>A mathematical LaTeX fragment, or an empty string for empty input.</returns>
		/// <exception cref="InvalidOperationException">If the token structure, builtin arity or an
		///         identifier is invalid, or a rendering resource budget is exceeded.</exception>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public String getExpressionAsLaTeX() {
			return LaTeX.exportExpression(this);
		}

        /// <summary>Exports this expression as MathJSON, or returns a root Error.</summary>
        /// <seealso cref="MathJSON.exportProgram"/>
        public String getExpressionAsMathJSON() {
            return MathJSON.exportExpression(this);
        }
        /// <summary>Prints to the console copy of initial tokens. Presents how
        /// expression string is interpreted by the parser.</summary>
        /// <seealso cref="org.mariuszgromada.math.mxparser.Expression.getCopyOfInitialTokens()"/>
        public void consolePrintCopyOfInitialTokens() {
			mXparser.consolePrintTokens(getCopyOfInitialTokens());
		}

		/// <summary>Returns missing user defined arguments names, i.e.
		/// sin(x) + cos(y) where x and y are not defined
		/// function will return x and y.</summary>
		/// <returns>Array of missing user defined arguments names
		/// - distinct strings.</returns>
		public String[] getMissingUserDefinedArguments() {
            return ExpressionUtils.getMissingUserDefinedArguments(getCopyOfInitialTokens());
        }
		/// <summary>Returns missing user defined units names, i.e.
		/// 2*[w] + [q] where [w] and [q] are not defined
		/// function will return [w] and [q].</summary>
		/// <returns>Array of missing user defined units names
		/// - distinct strings.</returns>
		public String[] getMissingUserDefinedUnits() {
            return ExpressionUtils.getMissingUserDefinedUnits(getCopyOfInitialTokens());
        }
		/// <summary>Returns missing user defined functions names, i.e.
		/// sin(x) + fun(x,y) where fun is not defined
		/// function will return fun.</summary>
		/// <returns>Array of missing user defined functions names
		/// - distinct strings.</returns>
		public String[] getMissingUserDefinedFunctions() {
            return ExpressionUtils.getMissingUserDefinedFunctions(getCopyOfInitialTokens());
        }
		/// <summary>Gets initial tokens and returns copied list</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
		internal List<Token> getInitialTokens() {
			return initialTokens;
		}
		/// <summary>Shows parsing (verbose mode purposes).</summary>
		private void showParsing(int lPos, int rPos) {
            ExpressionUtils.showParsing(lPos, rPos, tokensList);
        }
		/// <summary>shows known keywords</summary>
		void showKeyWords() {
            ExpressionUtils.showKeyWords(keyWordsList);
        }
		/// <summary>Returns detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value containing all the help.</returns>
		public String getHelp() {
			return getHelp(StringInvariant.EMPTY);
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
		public String getHelp(String query) {
			initParserKeyWords();
			return ExpressionUtils.getHelp(query, keyWordsList);
		}
		/// <summary>Returns detailed user help on the syntax of mathematical expressions.
		/// Allows simple and advanced searches.</summary>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="caption">If a non-standard caption is to be added, any string other than ""
		/// will replace the standard caption with the one specified by the user.</param>
		/// <returns>One string value containing all the help.</returns>
		public String getHelp(bool addHeader, bool addCaption, String caption) {
			initParserKeyWords();
			return ExpressionUtils.getHelp(StringInvariant.EMPTY, keyWordsList, addHeader, addCaption, caption);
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
		public String getHelp(String query, bool addHeader, bool addCaption, String caption) {
			initParserKeyWords();
			return ExpressionUtils.getHelp(query, keyWordsList, addHeader, addCaption, caption);
		}
		/// <summary>Returns (as CSV) detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value in CSV format containing all the help.</returns>
		public String getHelpAsCsv() {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsCsv(keyWordsList, StringInvariant.QUOTE, StringInvariant.SEMICOLON, true, StringInvariant.EMPTY);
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
		public String getHelpAsCsv(String query) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsCsv(keyWordsList, StringInvariant.QUOTE, StringInvariant.SEMICOLON, true, query);
		}
		/// <summary>Returns (as CSV) detailed user help on the syntax of mathematical expressions.</summary>
		/// <param name="quote">Text qualifier.</param>
		/// <param name="delimiter">Delimiter.</param>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <returns>One string value in CSV format containing all the help.</returns>
		public String getHelpAsCsv(String quote, String delimiter, bool addHeader) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsCsv(keyWordsList, quote, delimiter, addHeader, StringInvariant.EMPTY);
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
		public String getHelpAsCsv(String query, String quote, String delimiter, bool addHeader) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsCsv(keyWordsList, quote, delimiter, addHeader, query);
		}
		/// <summary>Returns (as HTML table) detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value containing all the help. String in HTML table format.</returns>
		public String getHelpAsHtmlTable() {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsHtmlTable(keyWordsList, true, StringInvariant.EMPTY);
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
		public String getHelpAsHtmlTable(String query) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsHtmlTable(keyWordsList, true, query);
		}
		/// <summary>Returns (as HTML table) detailed user help on the syntax of mathematical expressions.</summary>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="addFigure">Indicator whether to add a FIGURE tag.</param>
		/// <param name="caption">If a non-standard caption is to be added, use any string other than "".</param>
		/// <param name="cssClass">If CSS class is to be added, use any string other than "".</param>
		/// <returns>One string value containing all the help. String in HTML table format.</returns>
		public String getHelpAsHtmlTable(bool addHeader, bool addCaption, bool addFigure, String caption, String cssClass) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsHtmlTable(keyWordsList, addHeader, addCaption, addFigure, StringInvariant.EMPTY, caption, cssClass);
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
		public String getHelpAsHtmlTable(String query, bool addHeader, bool addCaption, bool addFigure, String caption, String cssClass) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsHtmlTable(keyWordsList, addHeader, addCaption, addFigure, query, caption, cssClass);
		}
		/// <summary>Returns (as Markdown table) detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value containing all the help. String in Markdown table format.</returns>
		public String getHelpAsMarkdownTable() {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsMarkdownTable(keyWordsList, StringInvariant.EMPTY);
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
		public String getHelpAsMarkdownTable(String query) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsMarkdownTable(keyWordsList, query);
		}
		/// <summary>Returns (as Markdown table) detailed user help on the syntax of mathematical expressions.</summary>
		/// <param name="addHeader">Indicator whether to add a header.</param>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="caption">If a non-standard caption is to be added, use any string other than "".</param>
		/// <returns>One string value containing all the help. String in Markdown table format.</returns>
		public String getHelpAsMarkdownTable(bool addHeader, bool addCaption, String caption) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsMarkdownTable(keyWordsList, addHeader, addCaption, StringInvariant.EMPTY, caption);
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
		public String getHelpAsMarkdownTable(String query, bool addHeader, bool addCaption, String caption) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsMarkdownTable(keyWordsList, addHeader, addCaption, query, caption);
		}
		/// <summary>Returns (as Json) detailed user help on the syntax of mathematical expressions.</summary>
		/// <returns>One string value containing all the help. String in Json format.</returns>
		public String getHelpAsJson() {
			return getHelpAsJson(StringInvariant.EMPTY);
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
		public String getHelpAsJson(String query) {
			return getHelpAsJson(query, true, StringInvariant.EMPTY);
		}
		/// <summary>Returns (as Json) detailed user help on the syntax of mathematical expressions.</summary>
		/// <param name="addCaption">Indicator whether to add caption.</param>
		/// <param name="caption">If a non-standard caption is to be added, use any string other than "".</param>
		/// <returns>One string value containing all the help. String in Json format.</returns>
		public String getHelpAsJson(bool addCaption, String caption) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsJson(keyWordsList, addCaption, StringInvariant.EMPTY, caption);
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
		public String getHelpAsJson(String query, bool addCaption, String caption) {
			initParserKeyWords();
			return ExpressionUtils.getHelpAsJson(keyWordsList, addCaption, query, caption);
		}
		/// <summary>Returns list of keywords known to the parser</summary>
		/// <returns>List of keywords known to the parser.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.KeyWord"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.KeyWord.wordTypeId"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.getHelp()"/>
		public List<KeyWord> getKeyWords() {
			return getKeyWords(StringInvariant.EMPTY);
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
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.getHelp(string)"/>
		public List<KeyWord> getKeyWords(String query) {
			return getKeyWords(query, mXparser.getBuiltinTokensConfig());
		}

		internal List<KeyWord> getKeyWords(String query, mXparser.BuiltinTokensConfig builtinTokens) {
			initParserKeyWords(builtinTokens, false);
			return ExpressionUtils.getKeyWords(query, keyWordsList);
		}
		/*
		 * shows tokens
		 */
		void showTokens() {
			showTokens(tokensList);
		}
		/*
		 * show tokens
		 */
		internal static void showTokens(List<Token> tokensList) {
            ExpressionUtils.showTokens(tokensList);
        }
		/// <summary>shows initial tokens</summary>
		void showInitialTokens() {
			showTokens(initialTokens);
		}
		/*
		 * show arguments
		 */
		private void showArguments() {
			foreach (Argument a in argumentsList) {
				bool vMode = a.getVerboseMode();
				a.setSilentMode();
				printSystemInfo(a.getArgumentName() + StringInvariant.SPACE_EQUAL_SPACE + a.getArgumentValueWithCancel(activeCancelId) + StringInvariant.NEW_LINE, WITH_EXP_STR);
                if (vMode)
					a.setVerboseMode();
			}
		}
		/// <param name="info"></param>
		/// <param name="withExpressionString"></param>
		private void printSystemInfo(String info, bool withExpressionString) {
			if (withExpressionString)
                mXparser.consolePrint(StringUtils.surroundSquareBrackets(description) + StringUtils.surroundSquareBracketsAddSpace(expressionString) + info);
            else
                mXparser.consolePrint(info);
        }
		/// <summary>Expression cloning.</summary>
		internal Expression clone() {
			Expression newExp = new Expression(this, false, null);
            if (initialTokens != null && initialTokens.Count > 0) {
				newExp.initialTokens = createInitialTokens(0, initialTokens.Count-1, initialTokens);
				newExp.initialCompilationDetails = isFullyCompiled ? initialCompilationDetails : null;
            }
			return newExp;
		}
        internal Expression cloneForThreadSafeInternal(CloneCache cloneCache) {
			Expression expressionClone = cloneCache.getExpressionClone(this);
			if (expressionClone == null) {
				cloneCache.cacheCloneInProgress(this);
				try {
					expressionClone = new Expression(this, true, cloneCache);
					if (initialTokens != null && initialTokens.Count > 0) {
						expressionClone.initialTokens = createInitialTokens(0, initialTokens.Count - 1, initialTokens);
						if (isFullyCompiled && initialCompilationDetails != null && initialCompilationDetails.compiledElements != null) {
							CompilationDetails plan = new CompilationDetails();
							plan.containsCalculus = initialCompilationDetails.containsCalculus;
							plan.containsIf = initialCompilationDetails.containsIf;
							// Entries are initialized before insertion and read-only during replay.
							plan.compiledElements = new List<CompiledElement>(initialCompilationDetails.compiledElements);
							expressionClone.initialCompilationDetails = plan;
						}
					}
				} finally {
					cloneCache.clearCloneInProgress(this);
				}
				cloneCache.cacheExpressionClone(this, expressionClone);
			}
			return expressionClone;
		}
		/// <summary>Creates a completely independent 1-1 clone that can be safely used
		/// by a separate thread. If the cloned element contains references
		/// to other elements (e.g. arguments, functions, constants),
		/// then they will also be cloned and the newly created element will
		/// contain references to the corresponding clones.
		/// Important - the API allows you to extract all these clones.</summary>
		/// <returns>Cloned object.</returns>
		/// <exception cref="InvalidOperationException">The definition recursion depth limit is exceeded.</exception>
		/// <seealso cref="mXparser.getMaxAllowedDefinitionRecursionDepth"/>
		public Expression cloneForThreadSafe() {
			CloneCache cloneCache = new CloneCache();
			Expression expressionClone = cloneForThreadSafeInternal(cloneCache);
			cloneCache.addAllAtTheEndElements();
			cloneCache.clearCache();
			return expressionClone;
		}
	
		private bool checkSyntaxWithCancel(String recursionInfoLevel, bool functionWithBodyExt, int cancelId) {
			if (syntaxIsAlreadyCheckedNorErrors()) {
				registerFinalSyntaxAlreadyCheckedNorErrors(recursionInfoLevel);
				return true;
			}
			return checkDependencySyntaxWithCancel(recursionInfoLevel, functionWithBodyExt, cancelId, 0,
					mXparser.getBuiltinTokensConfig(), mXparser.MAX_SYNTAX_NESTING_DEPTH, mXparser.MAX_SYNTAX_DEPENDENCY_DEPTH) == SYNTAX_CHECK_OK;
		}

		private int checkDependencySyntaxWithCancel(String recursionInfoLevel, bool functionWithBodyExt, int cancelId, int dependencyDepth,
				mXparser.BuiltinTokensConfig builtinTokens, int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
			int previousCancelId = activeCancelId;
			activeCancelId = cancelId;
			try {
				return checkSyntax(recursionInfoLevel, functionWithBodyExt, dependencyDepth,
						builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
			}
			finally { activeCancelId = previousCancelId; }
		}

		/// <summary>Calculates the expression value
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.</para></summary>
		/// <returns>The expression value if syntax was ok,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression.calculate()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public double calculateWithCancel(int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (cancelId == 0) return calculate();
			return calculateWithCancel((CalcStepsRegister)null, cancelId);
		}
	}
}
