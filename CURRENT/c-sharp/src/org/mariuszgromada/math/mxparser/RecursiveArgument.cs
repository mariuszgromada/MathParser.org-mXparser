/*
 * @(#)RecursiveArgument.cs        6.2.0    2026-12-02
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
using org.mariuszgromada.math.mxparser.parsertokens;
using System;
#if NET7_0_OR_GREATER
using System.Runtime.Serialization;
#endif
using System.Collections.Generic;

namespace org.mariuszgromada.math.mxparser {
	/// <summary>RecursiveArgument class enables to declare the argument
	/// (variable) which is defined in a recursive way. Such an argument
	/// can be used in further processing in expressions, functions and dependent
	/// or recursive arguments.<br/>
	///
	/// For example:
	/// <list type="bullet">
	/// <item><description>'fib(n) = fin(n-1)+fib(n-2), fib(0) = 0, fib(1) = 1'
	/// </description></item><item><description>'factorial(n) = n*factorial(n-1), factorial(0) = 1'
	/// </description></item></list>
	/// <para>
	/// When creating an argument you should avoid:
	/// <list type="bullet">
	/// <item><description>names reserved as parser keywords, in general words known in mathematical language
	/// as function names, operators (for example:
	/// sin, cos, +, -, etc...). Please be informed that after associating
	/// the argument with the expression, function or dependent/recursive argument
	/// its name will be recognized by the parser as reserved key word.
	/// It means that it could not be the same as any other key word known
	/// by the parser for this particular expression.
	/// </description></item><item><description>defining statements with increasing index: 'a(n) = a(n+1) + ... ', otherwise
	/// you will get Double.NaN
	/// </description></item><item><description>if recursion is not properly defined you will get Double.NaN in the result.
	/// This is due to the recursion counter inside of the recursive argument. Calculating
	/// n-th element requires no more than n recursion steps (usually less than n).
	/// </description></item><item><description>For negative 'n' you will get Double.NaN.
	///
	/// </description></item></list></para></summary>
	/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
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
	[CLSCompliant(true), Serializable]
	public class RecursiveArgument : Argument {
#if NET7_0_OR_GREATER
		[OnDeserialized]
		private void onDeserialized(StreamingContext context) {
			if (baseValues == null) SerializationUtils.rejectRestoredParserState();
		}
#endif
		/// <summary>Type identifier for recursive arguments.</summary>
		public const int TYPE_ID_RECURSIVE = 102;
		/// <summary>The localized description of a recursive argument.</summary>
		public static String TYPE_DESC_RECURSIVE = ParserSymbol.NA;
        /// <summary>Base values</summary>
        private List<Double> baseValues = new List<Double>();
		/// <summary>To avoid never ending loops</summary>
		private int recursiveCounter = -1;
		private int startingIndex = 0;
		private void initRecursiveArgument() {
			argumentType = RECURSIVE_ARGUMENT;
			recursiveCounter = -1;
			argumentExpression.addArguments(n);
			argumentExpression.addArguments(this);
		}
		private void initRecursiveArgument(params PrimitiveElement[] elements) {
			initRecursiveArgument();
			argumentExpression.addDefinitions(elements);
		}
		/// <summary>Constructor - creates recursive argument.</summary>
		/// <param name="argumentName">the argument name</param>
		/// <param name="recursiveExpressionString">the recursive expression string</param>
		/// <param name="indexName">index argument name</param>
		public RecursiveArgument(String argumentName, String recursiveExpressionString, String indexName) : base(argumentName, recursiveExpressionString) {
			if (!syntaxStatusDefinition)
				return;
			n = new Argument(indexName);
			initRecursiveArgument();
		}
		/// <summary>Constructor - creates recursive argument.</summary>
		/// <param name="argumentName">the argument name</param>
		/// <param name="recursiveExpressionString">the recursive expression string</param>
		/// <param name="n">the index argument</param>
		/// <param name="elements">Optional elements list (variadic - comma
		///                                           separated) of types: Argument, Constant, Function</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.PrimitiveElement"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public RecursiveArgument(String argumentName, String recursiveExpressionString, Argument n, params PrimitiveElement[] elements) : base(argumentName, recursiveExpressionString) {
			if (!syntaxStatusDefinition)
				return;
			this.n = n;
			initRecursiveArgument(elements);
		}
		/// <summary>Constructor - creates argument based on the argument definition string.</summary>
		/// <param name="argumentDefinitionString">Argument definition string, i.e.:
		///                                             <list type="bullet">
		///                                                <item><description>'x' - only argument name
		///                                                </description></item><item><description>'x=5' - argument name and argument value
		///                                                </description></item><item><description>'x=2*5' - argument name and argument value given as simple expression
		///                                                </description></item><item><description>'x=2*y' - argument name and argument expression (dependent argument 'x' on argument 'y')
		///                                                </description></item><item><description>'x(n)=x(n-1)+x(n-2)' - for recursive arguments)
		///                                             </description></item></list></param>
		/// <param name="elements">Optional elements list
		///                                            (variadic - comma separated) of types: Argument,
		///                                            Constant, Function</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.PrimitiveElement"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public RecursiveArgument(String argumentDefinitionString, params PrimitiveElement[] elements) : base(true, argumentDefinitionString) {
			if (!syntaxStatusDefinition)
				return;
			initRecursiveArgument(elements);
		}
		/*
		 * Private constructor used for cloning
		 */
		private RecursiveArgument(RecursiveArgument recursiveArgumentToClone, CloneCache cloneCache) : base(recursiveArgumentToClone, true, cloneCache) {
			if (recursiveArgumentToClone.baseValues != null)
				baseValues.AddRange(recursiveArgumentToClone.baseValues);
			recursiveCounter = recursiveArgumentToClone.recursiveCounter;
			startingIndex = recursiveArgumentToClone.startingIndex;
		}
		private const int MAX_BASE_CASE_INDEX = 1_000_000;

		/// <summary>Adds base case</summary>
		/// <param name="index">the base case index</param>
		/// <param name="value">the base case value</param>
		public void addBaseCase(int index, double value) {
			if (index < 0) return;
			if (baseValues == null) baseValues = new List<Double>();
			int recSize = baseValues.Count;
			if (index < recSize) {
                baseValues[index] = value;
				return;
            }
			if (index > MAX_BASE_CASE_INDEX) return;
			/*
			 * Expand base values array if necessary
			 */
			for (int i = recSize; i < index; i++)
				baseValues.Add( Double.NaN );
			baseValues.Add(value);
		}
		private void rememberCalculatedValue(int index, double value) {
			if (Double.IsNaN(value))
				return;
			// Reuse existing slots above the limit without growing the list automatically.
			int limit = mXparser.MAX_AUTOMATIC_BASE_VALUES;
			int size = baseValues.Count;
			if (index >= size && (index > MAX_BASE_CASE_INDEX || (limit > 0 && index >= limit)))
				return;
			// A normal cache append is covered by the evaluation entry. Account for wider gaps.
			if (index - size >= 32) EvaluationContext.current().consumeWork((long)index - size + 1);
			addBaseCase(index, value);
		}
		/// <summary>Clears all based cases and stored calculated values</summary>
		public void resetAllCases() {
			baseValues.Clear();
			recursiveCounter = -1;
		}
		/// <summary>Gets recursive argument value</summary>
		/// <param name="index">the index</param>
		/// <returns>value as double</returns>
		public double getArgumentValue(double index) {
			return getArgumentValueCoreWithCancel(index, 0);
		}
		/// <summary>Gets recursive argument value
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.</para></summary>
		/// <param name="index">the index</param>
		/// <returns>value as double</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument.getArgumentValue(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public double getArgumentValueWithCancel(double index, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (cancelId == 0) return getArgumentValue(index);
			return getArgumentValueCoreWithCancel(index, cancelId);
		}

		private double getArgumentValueCoreWithCancel(double index, int cancelId) {
			/*
			 * Remember starting index
			 */
			if (recursiveCounter == -1)
				startingIndex = (int)Math.Round(index);
			int recSize = baseValues.Count;
			int idx = (int)Math.Round(index);
			/*
			 * Count recursive calls
			 */
			recursiveCounter++;
			if (recursiveCounter > startingIndex || idx > startingIndex) {
                /* stop never ending loop
				 * decrease recursive counter and
				 * return Double.NaN
				 */
                recursiveCounter--;
                return Double.NaN;
            }
			/*
			 * if recursive counter is still lower than starting index
			 * and current index is not increasing
			 */
			if (idx >= 0 && idx < recSize && !Double.IsNaN(baseValues[idx])) {
				/*
				 * decrease recursive counter and return value
				 * if recursive value for the current index was already
				 * calculated and remembered in the base values table
				 */
				recursiveCounter--;
				return baseValues[idx];
			}
			if (idx < 0) {
                /*
				 * decrease recursive counter and
				 * return Double.NaN for negative index call
				 */
                recursiveCounter--;
                return Double.NaN;
            }
			/*
			 * value is to be calculated by the recursive calls
			 */
			/*
			 * Set n to the current index
			 */
			if (n == null) {
				recursiveCounter--;
				return Double.NaN;
			}
			try {
				if (recursiveCounter == 0 && !EvaluationContext.hasActiveOperation())
					return EvaluationContext.calculateNumerical(null, () => calculateRecursiveValue(idx, cancelId));
				return calculateRecursiveValue(idx, cancelId);
			} finally {
				recursiveCounter--;
			}
		}

		private double calculateRecursiveValue(int idx, int cancelId) {
			n.setArgumentValue(idx);
			/*
			 * create new expression
			 */
			Expression newExp = new Expression(
					base.argumentExpression.expressionString
					,base.argumentExpression.argumentsList
					,base.argumentExpression.functionsList
					,base.argumentExpression.constantsList
					,Expression.INTERNAL
					,base.argumentExpression.UDFExpression
					,base.argumentExpression.UDFVariadicParamsAtRunTime);
			newExp.setDescription(base.getArgumentName());
			if (base.getVerboseMode())
				newExp.setVerboseMode();
			/*
			 * perform recursive call
			 */
			double value = newExp.calculateWithCancel(cancelId);
			rememberCalculatedValue(idx, value);
			return value;
		}
        new internal RecursiveArgument cloneForThreadSafeInternal(CloneCache cloneCache) {
			RecursiveArgument recursiveArgumentClone = (RecursiveArgument) cloneCache.getArgumentClone(this);
			if (recursiveArgumentClone == null) {
				cloneCache.cacheCloneInProgress(this);
				try {
					recursiveArgumentClone = new RecursiveArgument(this, cloneCache);
				} finally {
					cloneCache.clearCloneInProgress(this);
				}
				cloneCache.cacheArgumentClone(this, recursiveArgumentClone);
			}
			return recursiveArgumentClone;
		}
        new internal RecursiveArgument cloneForThreadSafeInternal(Expression relatedExpressionThatInitiatedClone, CloneCache cloneCache) {
			RecursiveArgument recursiveArgumentClone = cloneForThreadSafeInternal(cloneCache);
			recursiveArgumentClone.addRelatedExpression(relatedExpressionThatInitiatedClone);
			return recursiveArgumentClone;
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
		new public RecursiveArgument cloneForThreadSafe() {
			CloneCache cloneCache = new CloneCache();
			RecursiveArgument recursiveArgumentClone = cloneForThreadSafeInternal(cloneCache);
			cloneCache.addAllAtTheEndElements();
			cloneCache.clearCache();
			return recursiveArgumentClone;
		}
	}
}
