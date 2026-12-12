/*
 * @(#)NumberTheory.cs        6.2.0    2026-12-02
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
using System.Text;
using System.Collections.Generic;
using System.Globalization;

namespace org.mariuszgromada.math.mxparser.mathcollection {
	/// <summary>NumberTheory - summation / products etc...</summary>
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
	public sealed class NumberTheory {
		private const int MAX_UNARY_DIGITS = 1_000_000;
		/// <summary>Default initial search size for converting a number to a fraction.</summary>
		public static long DEFAULT_TO_FRACTION_INIT_SEARCH_SIZE = 10000;
		/// <summary>Initial search size 1 ... n for the toFraction method</summary>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		private static long TO_FRACTION_INIT_SEARCH_SIZE = DEFAULT_TO_FRACTION_INIT_SEARCH_SIZE;
		/// <summary>Sets initial search size for the toFraction method</summary>
		/// <param name="n">initial search size, has to be non-zero positive.</param>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		public static void setToFractionInitSearchSize(long n) {
			if (n >= 0) TO_FRACTION_INIT_SEARCH_SIZE = n;
		}
		/// <summary>Gets initial search size used by the toFraction method</summary>
		/// <returns>initial search size used by the toFraction method</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		public static long getToFractionInitSearchSize() {
			return TO_FRACTION_INIT_SEARCH_SIZE;
		}
		/// <summary>Minimum function.</summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>if a,b &lt;&gt; Double.NaN returns Math.min(a, b),
		///             otherwise returns Double.NaN.</returns>
		public static double min(double a, double b) {
			if (Double.IsNaN(a) || Double.IsNaN(b))
				return Double.NaN;
			return Math.Min(a, b);
		}
		/// <summary>Minimum function.</summary>
		/// <param name="numbers">the a function parameter</param>
		/// <returns>if each number form numbers &lt;&gt; Double.NaN returns the smallest number,
		///             otherwise returns Double.NaN.</returns>
		public static double min(params double[] numbers) {
			return minWithCancel(numbers, 0);
		}
		/// <summary>Minimum function.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the a function parameter</param>
		/// <returns>if each number form numbers &lt;&gt; Double.NaN returns the smallest number,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.min(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double minWithCancel(double[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return Double.NaN;
			if (numbers.Length == 0) return Double.NaN;
			double min = Double.PositiveInfinity;
			foreach (double number in numbers) {
				if (Double.IsNaN(number))
					return Double.NaN;
				if (number < min)
					min = number;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return min;
		}
		/// <summary>Arg-Min function.</summary>
		/// <param name="numbers">the a function parameter</param>
		/// <returns>Returns the index of the first smallest number,
		///             otherwise returns Double.NaN.</returns>
		public static double argmin(params double[] numbers) {
			return argminWithCancel(numbers, 0);
		}
		/// <summary>Arg-Min function.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the a function parameter</param>
		/// <returns>Returns the index of the first smallest number,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.argmin(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double argminWithCancel(double[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return Double.NaN;
			if (numbers.Length == 0) return Double.NaN;
			double min = Double.PositiveInfinity;
			double minIndex = -1;
			for (int i = 0; i < numbers.Length; i++) {
				double number = numbers[i];
				if (Double.IsNaN(number))
					return Double.NaN;
				if (BinaryRelations.lt(number, min) == BooleanAlgebra.TRUE) {
					min = number;
					minIndex = i;
				}
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return minIndex + 1;
		}
		/// <summary>Maximum function.</summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>if a,b &lt;&gt; Double.NaN returns Math.max(a, b),
		///             otherwise returns Double.NaN.</returns>
		public static double max(double a, double b) {
			if (Double.IsNaN(a) || Double.IsNaN(b))
				return Double.NaN;
			return Math.Max(a, b);
		}
		/// <summary>Maximum function.</summary>
		/// <param name="numbers">the a function parameter</param>
		/// <returns>if each number form numbers &lt;&gt; Double.NaN returns the highest number,
		///             otherwise returns Double.NaN.</returns>
		public static double max(params double[] numbers) {
			return maxWithCancel(numbers, 0);
		}
		/// <summary>Maximum function.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the a function parameter</param>
		/// <returns>if each number form numbers &lt;&gt; Double.NaN returns the highest number,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.max(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double maxWithCancel(double[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return Double.NaN;
			if (numbers.Length == 0) return Double.NaN;
			double max = Double.NegativeInfinity;
			foreach (double number in numbers) {
				if (Double.IsNaN(number))
					return Double.NaN;
				if (number > max)
					max = number;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return max;
		}
		/// <summary>Arg-Max function.</summary>
		/// <param name="numbers">the a function parameter</param>
		/// <returns>Returns the index of the first biggest number,
		///             otherwise returns Double.NaN.</returns>
		public static double argmax(params double[] numbers) {
			return argmaxWithCancel(numbers, 0);
		}
		/// <summary>Arg-Max function.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the a function parameter</param>
		/// <returns>Returns the index of the first biggest number,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.argmax(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double argmaxWithCancel(double[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return Double.NaN;
			if (numbers.Length == 0) return Double.NaN;
			double max = Double.NegativeInfinity;
			double maxIndex = -1;
			for (int i = 0; i < numbers.Length; i++) {
				double number = numbers[i];
				if (Double.IsNaN(number))
					return Double.NaN;
				if (BinaryRelations.gt(number, max) == BooleanAlgebra.TRUE) {
					max = number;
					maxIndex = i;
				}
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return maxIndex + 1;
		}
        /// <summary>Sorting array - ascending - quick sort algorithm. Initial ordering swapped according to sort order.</summary>
        /// <remarks><para>Parameter <c>array</c>: Array to be sorted</para><para>Parameter <c>initOrder</c>: Array to be swapped together with sorted array</para><para>Parameter <c>leftIndex</c>: Starting left index.</para><para>Parameter <c>rightIndex</c>: Starting right index.</para></remarks>
		private static void sortAscWithCancel(double[] array, int[] initOrder, int leftIndex, int rightIndex, int cancelId) {
			int depthLimit = 0;
			for (int size = rightIndex - leftIndex + 1; size > 1; size >>= 1) depthLimit += 2;
			int depth = depthLimit;
			int[] pending = null;
			int pendingCount = 0;
			while (true) {
				if (depth == 0) {
					heapSortAscWithCancel(array, initOrder, leftIndex, rightIndex, cancelId);
				} else {
					int i = leftIndex;
					int j = rightIndex;
					double pivot = array[leftIndex + (rightIndex - leftIndex) / 2];
					do {
						while (i <= rightIndex && BinaryRelations.lt(array[i], pivot) == BooleanAlgebra.TRUE) {
							i++;
							if (mXparser.isCalculationCancelled(cancelId)) return;
						}
						while (j >= leftIndex && BinaryRelations.gt(array[j], pivot) == BooleanAlgebra.TRUE) {
							j--;
							if (mXparser.isCalculationCancelled(cancelId)) return;
						}
						if (i <= j) {
							swapSortEntries(array, initOrder, i, j);
							i++;
							j--;
						}
						if (mXparser.isCalculationCancelled(cancelId)) return;
					} while (i <= j);
					if (mXparser.isCalculationCancelled(cancelId)) return;
					depth--;
					if (leftIndex < j) {
						if (i < rightIndex) {
							if (pending == null)
								pending = new int[3 * depthLimit];
							pending[pendingCount++] = i;
							pending[pendingCount++] = rightIndex;
							pending[pendingCount++] = depth;
						}
						rightIndex = j;
						continue;
					}
					if (i < rightIndex) {
						leftIndex = i;
						continue;
					}
				}
				if (pendingCount == 0 || mXparser.isCalculationCancelled(cancelId)) return;
				depth = pending[--pendingCount];
				rightIndex = pending[--pendingCount];
				leftIndex = pending[--pendingCount];
			}
		}

		private static void heapSortAscWithCancel(double[] array, int[] initOrder, int leftIndex, int rightIndex, int cancelId) {
			int size = rightIndex - leftIndex + 1;
			for (int root = size / 2 - 1; root >= 0; root--)
				if (!siftSortHeapWithCancel(array, initOrder, leftIndex, root, size, cancelId)) return;
			for (int end = size - 1; end > 0; end--) {
				if (mXparser.isCalculationCancelled(cancelId)) return;
				swapSortEntries(array, initOrder, leftIndex, leftIndex + end);
				if (!siftSortHeapWithCancel(array, initOrder, leftIndex, 0, end, cancelId)) return;
			}
		}

		private static bool siftSortHeapWithCancel(double[] array, int[] initOrder, int offset, int root, int size, int cancelId) {
			while (root < size / 2) {
				if (mXparser.isCalculationCancelled(cancelId)) return false;
				int child = 2 * root + 1;
				if (child + 1 < size && BinaryRelations.gt(array[offset + child + 1], array[offset + child]) == BooleanAlgebra.TRUE)
					child++;
				if (BinaryRelations.gt(array[offset + child], array[offset + root]) != BooleanAlgebra.TRUE) break;
				swapSortEntries(array, initOrder, offset + root, offset + child);
				root = child;
			}
			return true;
		}

#if !NET35
		[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
#endif
		private static void swapSortEntries(double[] array, int[] initOrder, int i, int j) {
			double value = array[i];
			array[i] = array[j];
			array[j] = value;
			if (initOrder != null) {
				int order = initOrder[i];
				initOrder[i] = initOrder[j];
				initOrder[j] = order;
			}
		}
		/// <summary>Array sort - ascending - quick sort algorithm.</summary>
		/// <param name="array">Array to be sorted</param>
		/// <returns>Sorts array and additionally returns
		///               initial ordering swapped according to sort order.</returns>
		public static int[] sortAsc(double[] array) {
			return sortAscWithCancel(array, 0);
		}
		/// <summary>Array sort - ascending - quick sort algorithm.
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns the partially initialized ordering array.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="array">Array to be sorted</param>
		/// <returns>Sorts array and additionally returns
		///               initial ordering swapped according to sort order.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.sortAsc(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static int[] sortAscWithCancel(double[] array, int cancelId) {
			return sortAscWithCancel(array, cancelId, true);
		}

		internal static void sortValuesAscWithCancel(double[] array, int cancelId) {
			sortAscWithCancel(array, cancelId, false);
		}

		private static int[] sortAscWithCancel(double[] array, int cancelId, bool trackOrder) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (array == null) return null;
			int[] initOrder = trackOrder ? new int[array.Length] : null;
			// Preserve the cancellation checks before the first array mutation.
			for (int i = 0; i < array.Length; i++) {
				if (initOrder != null)
					initOrder[i] = i;
				if (mXparser.isCalculationCancelled(cancelId)) return initOrder;
			}
			if (array.Length < 2) return initOrder;
			sortAscWithCancel(array, initOrder, 0, array.Length - 1, cancelId);
			return initOrder;
		}
		/// <summary>Returns list of distinct values found in a given array.</summary>
		/// <param name="array">The array</param>
		/// <param name="returnOrderByDescFreqAndAscOrigPos">Indicator whether to apply final ordering based
		///                                           on descending value frequency and ascending initial position.</param>
		/// <returns>List of values in the form of: first index - value index, second index: 0 - value, 1 - value count,
		///                                        2 - minimal value position in original array</returns>
		public static double[,] getDistValues(double[] array, bool returnOrderByDescFreqAndAscOrigPos) {
			return getDistValuesWithCancel(array, returnOrderByDescFreqAndAscOrigPos, 0);
		}
		/// <summary>Returns list of distinct values found in a given array.
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it breaks the current loop and continues the existing method flow.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="array">The array</param>
		/// <param name="returnOrderByDescFreqAndAscOrigPos">Indicator whether to apply final ordering based
		///                                           on descending value frequency and ascending initial position.</param>
		/// <returns>List of values in the form of: first index - value index, second index: 0 - value, 1 - value count,
		///                                        2 - minimal value position in original array</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.getDistValues(double[],bool)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double[,] getDistValuesWithCancel(double[] array, bool returnOrderByDescFreqAndAscOrigPos, int cancelId) {
			return getDistValuesWithCancel(array, returnOrderByDescFreqAndAscOrigPos, false, cancelId);
		}

		internal static double getModeWithCancel(double[] array, int cancelId) {
			double[,] values = getDistValuesWithCancel(array, true, true, cancelId);
			return values == null || values.GetLength(0) == 0 ? Double.NaN : values[0, 0];
		}

		private static double[,] getDistValuesWithCancel(double[] array, bool returnOrderByDescFreqAndAscOrigPos,
				bool firstGroupOnly, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (array == null) return null;
			/*
			 * double[n][3] is returned
			 * double[i][value]         - unique value
			 * double[i][count]         - number of appearance in data
			 * double[i][initPosFirst]  - initial first position in data
			 */
			const int value = 0;
			const int count = 1;
			const int initPosFirst = 2;
			if (array.Length > int.MaxValue / 3) return new double[0, 3];
			double[,] distVal = new double[array.Length, 3];
			if (array.Length == 0) return distVal;
			if (array.Length == 1) {
				distVal[0, value] = array[0];
				distVal[0, count] = 1;
				distVal[0, initPosFirst] = 0;
				return distVal;
			}
			/*
			 * Sort ascending by value
			 */
			int[] initPos = sortAscWithCancel(array, cancelId);
			int unqCnt = collectDistinctGroups(array, initPos, distVal, cancelId);
			double[,] distValFinal = new double[unqCnt, 3];
			double maxBase = 0;
			int copied = 0;
			for (; copied < unqCnt; copied++) {
				if (mXparser.isCalculationCancelled(cancelId)) break;
				distValFinal[copied, value] = distVal[copied, value];
				distValFinal[copied, count] = distVal[copied, count];
				distValFinal[copied, initPosFirst] = distVal[copied, initPosFirst];
				if (distVal[copied, count] > maxBase) maxBase = distVal[copied, count];
				if (distVal[copied, initPosFirst] > maxBase) maxBase = distVal[copied, initPosFirst];
			}
			if (!returnOrderByDescFreqAndAscOrigPos) return distValFinal;
			/*
			 * This will be numeral system with base maxBase,
			 * so we need to increment with 1 to have digits interpretation
			 * for 0 ... maxBase - 1
			 */
			maxBase++;
			/*
			 * Making ordering key
			 * - greater count lower ordering key value at first component
			 * - lower position lower ordering key value at second component
			 */
			double[] key = new double[unqCnt];
			int keyed = 0;
			for (; keyed < unqCnt; keyed++) {
				if (mXparser.isCalculationCancelled(cancelId)) break;
				key[keyed] = (maxBase - distVal[keyed, count] - 1) * maxBase + distVal[keyed, initPosFirst];
			}

			// Bounded, distinct integer keys are strictly ordered even with a small epsilon.
			if (firstGroupOnly && unqCnt > 0 && copied == unqCnt && keyed == unqCnt
					&& array.Length <= (1 << 20)
					&& (BinaryRelations.checkIfExactMode() || BinaryRelations.getEpsilon() <= 0.25)) {
				int firstGroup = 0;
				int searched = 1;
				for (; searched < unqCnt; searched++) {
					if (mXparser.isCalculationCancelled(cancelId)) break;
					if (key[searched] < key[firstGroup]) firstGroup = searched;
				}
				if (searched == unqCnt && !mXparser.isCalculationCancelled(cancelId)) {
					distValFinal[0, value] = distVal[firstGroup, value];
					return distValFinal;
				}
			}
			/*
			 * Sorting descending
			 */
			int[] keyInitOrder = sortAscWithCancel(key, cancelId);
			/*
			 * Getting final ordering
			 */
			for (int i = 0; i < unqCnt; i++) {
				if (mXparser.isCalculationCancelled(cancelId)) break;
				distValFinal[i, value] = distVal[keyInitOrder[i], value];
				distValFinal[i, count] = distVal[keyInitOrder[i], count];
				distValFinal[i, initPosFirst] = distVal[keyInitOrder[i], initPosFirst];
			}
			return distValFinal;
		}

		private static int collectDistinctGroups(double[] array, int[] initPos, double[,] distVal, int cancelId) {
			const int value = 0;
			const int count = 1;
			const int initPosFirst = 2;
			bool storeGroups = distVal != null;
			/*
			 * Building unique values list
			 */
			double unqValue = array[0];
			int unqValCnt = 1;
			int unqValMinPos = storeGroups ? initPos[0] : 0;
			/*
			 * This will be the number of found unique values
			 */
			int unqCnt = 0;
			/*
			 * Iterating from the second element
			 * First element is considered above
			 */
			for (int i = 1; i < array.Length; i++) {
				if (mXparser.isCalculationCancelled(cancelId)) break;
				/* if the same value */
				if ( BinaryRelations.eq(unqValue, array[i]) == BooleanAlgebra.TRUE && storeGroups ) {
					/*
					 * - increase counter
					 * - check if found smaller original position
					 */
					unqValCnt++;
					if (initPos[i] < unqValMinPos)
						unqValMinPos = initPos[i];
				}
				if ( ( BinaryRelations.eq(unqValue, array[i]) == BooleanAlgebra.FALSE ) && (i < array.Length-1) ) {
					/* if new value found and not end of the list */
					/*
					 * Store analyzed value
					 */
					if (storeGroups) {
						distVal[unqCnt, value] = unqValue;
						distVal[unqCnt, count] = unqValCnt;
						distVal[unqCnt, initPosFirst] = unqValMinPos;
					}
					/*
					 * Increase unique values counter
					 */
					unqCnt++;
					/*
					 * Initiate new value to be further iterated
					 */
					unqValue = array[i];
					unqValCnt = 1;
					if (storeGroups) unqValMinPos = initPos[i];
				} else if ( ( BinaryRelations.eq(unqValue, array[i]) == BooleanAlgebra.FALSE ) && (i == array.Length-1) ) {
					/* if new value found and end of the list */
					/*
					 * Store analyzed value
					 */
					if (storeGroups) {
						distVal[unqCnt, value] = unqValue;
						distVal[unqCnt, count] = unqValCnt;
						distVal[unqCnt, initPosFirst] = unqValMinPos;
					}
					/*
					 * Increase unique values counter
					 */
					unqCnt++;
					/*
					 * Store last value
					 */
					if (storeGroups) {
						distVal[unqCnt, value] = array[i];
						distVal[unqCnt, count] = 1;
						distVal[unqCnt, initPosFirst] = initPos[i];
					}
					/*
					 * Increase unique values counter
					 */
					unqCnt++;
				} else if (i == array.Length-1) {
					/* if no new vale and end of the list */
					/*
					 * Store analyzed value
					 */
					if (storeGroups) {
						distVal[unqCnt, value] = unqValue;
						distVal[unqCnt, count] = unqValCnt;
						distVal[unqCnt, initPosFirst] = unqValMinPos;
					}
					/*
					 * Increase unique values counter
					 */
					unqCnt++;
				}
			}
			return unqCnt;
		}

		/// <summary>Returns number of unique values found the list of numbers</summary>
		/// <param name="numbers">The list of numbers</param>
		/// <returns>Number of unique values. If list is null or any Double.NaN
		///                   is found then Double.NaN is returned.</returns>
		public static double numberOfDistValues(params double[] numbers) {
			return numberOfDistValuesWithCancel(numbers, 0);
		}
		/// <summary>Returns number of unique values found the list of numbers
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">The list of numbers</param>
		/// <returns>Number of unique values. If list is null or any Double.NaN
		///                   is found then Double.NaN is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.numberOfDistValues(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double numberOfDistValuesWithCancel(double[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return Double.NaN;
			if (numbers.Length == 0) return 0;
			foreach (double v in numbers) {
				if (Double.IsNaN(v)) return Double.NaN;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			if (numbers.Length == 1) return 1;
			if (numbers.Length > int.MaxValue / 3) return 0;
			int[] initPos = sortAscWithCancel(numbers, cancelId);
			return collectDistinctGroups(numbers, initPos, null, cancelId);
		}
		/// <summary>Greatest common divisor (GCD)</summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>GCD(a,b)</returns>
		public static long gcd(long a, long b) {
			return gcdWithCancel(a, b, 0);
		}
		/// <summary>Greatest common divisor (GCD)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns 0L (the canonical integral cancellation sentinel).
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>GCD(a,b)</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.gcd(long,long)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static long gcdWithCancel(long a, long b, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (a == 0 && b == 0) return -1;
			// The negative domain can represent the magnitude of long.MinValue.
			if (a > 0) a = -a;
			if (b > 0) b = -b;
			if (a == 0) a = b;
			else if (a != b) {
				while (b != 0) {
					if (mXparser.isCalculationCancelled(cancelId)) return 0;
					if (b == -1) return 1;
					long remainder = a % b;
					a = b;
					b = remainder;
				}
			}
			return a == long.MinValue ? long.MinValue : -a;
		}
		/// <summary>Greatest common divisor (GCD)</summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>if a, b &lt;&gt; Double.NaN returns gcd( (int)Math.round(a),(int)Math.round(b) ),
		///             otherwise returns Double.NaN.</returns>
		public static double gcd(double a, double b) {
			return gcdWithCancel(a, b, 0);
		}
		/// <summary>Greatest common divisor (GCD)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>if a, b &lt;&gt; Double.NaN returns gcd( (int)Math.round(a),(int)Math.round(b) ),
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.gcd(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double gcdWithCancel(double a, double b, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(a) || Double.IsNaN(b))
				return Double.NaN;
			if (a < 0) a = -a;
			if (b < 0) b = -b;
			a = MathFunctions.floor(MathFunctions.abs(a));
			b = MathFunctions.floor(MathFunctions.abs(b));
			if ((a == 0) && (b != 0)) return b;
			if ((a != 0) && (b == 0)) return a;
			if (a == 0) return Double.NaN;
			if (b == 0) return Double.NaN;
			if (a == b) return a;
			while (b != 0.0) {
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				double remainder = a % b;
				a = b;
				b = remainder;
				if (Double.IsNaN(b)) return Double.NaN;
			}
			return a;
		}
		/// <summary>Greatest common divisor (GCD)</summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>GCD(a_1,...,a_n) a_1,...,a_n in numbers</returns>
		public static long gcd(params long[] numbers) {
			return gcdWithCancel(numbers, 0);
		}
		/// <summary>Greatest common divisor (GCD)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns 0L (the canonical integral cancellation sentinel).
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>GCD(a_1,...,a_n) a_1,...,a_n in numbers</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.gcd(long[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static long gcdWithCancel(long[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return -1;
			if (numbers.Length == 0) return -1;
			if (numbers.Length == 1)
				if (numbers[0] >= 0) return numbers[0];
				else return -numbers[0];
			if (numbers.Length == 2)
				return gcdWithCancel(numbers[0], numbers[1], cancelId);
			for (int i = 1; i < numbers.Length; i++) {
				if (mXparser.isCalculationCancelled(cancelId)) return 0L;
				numbers[i] = gcdWithCancel(numbers[i - 1], numbers[i], cancelId);
			}
			return numbers[numbers.Length - 1];
		}
		/// <summary>Greatest common divisor (GCD)</summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>if each number form numbers &lt;&gt; Double.NaN returns
		///             GCD(a_1,...,a_n) a_1,...,a_n in numbers,
		///             otherwise returns Double.NaN.</returns>
		public static double gcd(params double[] numbers) {
			return gcdWithCancel(numbers, 0);
		}
		/// <summary>Greatest common divisor (GCD)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>if each number form numbers &lt;&gt; Double.NaN returns
		///             GCD(a_1,...,a_n) a_1,...,a_n in numbers,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.gcd(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double gcdWithCancel(double[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return Double.NaN;
			if (numbers.Length == 0) return Double.NaN;
			if (numbers.Length == 1)
				return MathFunctions.floor(MathFunctions.abs(numbers[0]));
			if (numbers.Length == 2)
				return gcdWithCancel(numbers[0], numbers[1], cancelId);
			for (int i = 1; i < numbers.Length; i++) {
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				numbers[i] = gcdWithCancel(numbers[i - 1], numbers[i], cancelId);
			}
			return numbers[numbers.Length - 1];
		}
		/// <summary>Latest common multiply (LCM)</summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>LCM(a,b)</returns>
		public static long lcm(long a, long b) {
			return lcmWithCancel(a, b, 0);
		}
		/// <summary>Latest common multiply (LCM)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>LCM(a,b)</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <exception cref="System.DivideByZeroException">if a cancelled gcd supplies a zero divisor</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.lcm(long,long)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static long lcmWithCancel(long a, long b, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if ( (a == 0) || (b == 0) )
				return 0;
			// Every nonzero multiple of this magnitude is outside the positive long range.
			if (a == long.MinValue || b == long.MinValue) return long.MinValue;
			a = Math.Abs(a);
			b = Math.Abs(b);
			return (a / gcdWithCancel(a, b, cancelId)) * b;
		}
		/// <summary>Latest common multiply (LCM)</summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>if a, b &lt;&gt; Double.NaN returns lcm( (int)Math.round(a), (int)Math.round(b) ),
		///             otherwise returns Double.NaN.</returns>
		public static double lcm(double a, double b) {
			return lcmWithCancel(a, b, 0);
		}
		/// <summary>Latest common multiply (LCM)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="a">the a function parameter</param>
		/// <param name="b">the b function parameter</param>
		/// <returns>if a, b &lt;&gt; Double.NaN returns lcm( (int)Math.round(a), (int)Math.round(b) ),
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.lcm(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double lcmWithCancel(double a, double b, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(a) || Double.IsNaN(b))
				return Double.NaN;
			a = MathFunctions.floor(MathFunctions.abs(a));
			b = MathFunctions.floor(MathFunctions.abs(b));
			return (a * b) / gcdWithCancel(a, b, cancelId);
		}
		/// <summary>Latest common multiply (LCM)</summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>LCM(a_1,...,a_n) a_1,...,a_n in numbers</returns>
		public static long lcm(params long[] numbers) {
			return lcmWithCancel(numbers, 0);
		}
		/// <summary>Latest common multiply (LCM)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns 0L (the canonical integral cancellation sentinel).
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>LCM(a_1,...,a_n) a_1,...,a_n in numbers</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <exception cref="System.DivideByZeroException">if a cancelled gcd supplies a zero divisor</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.lcm(long[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static long lcmWithCancel(long[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return -1;
			if (numbers.Length == 0) return -1;
			if (numbers.Length == 1)
				if (numbers[0] >= 0) return numbers[0];
				else return -numbers[0];
			if (numbers.Length == 2)
				return lcmWithCancel(numbers[0], numbers[1], cancelId);
			for (int i = 1; i < numbers.Length; i++) {
				if (mXparser.isCalculationCancelled(cancelId)) return 0L;
				numbers[i] = lcmWithCancel(numbers[i - 1], numbers[i], cancelId);
			}
			return numbers[numbers.Length - 1];
		}
		/// <summary>Latest common multiply (LCM)</summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>if each number form numbers &lt;&gt; Double.NaN returns
		///             LCM(a_1,...,a_n) a_1,...,a_n in numbers,
		///             otherwise returns Double.NaN.</returns>
		public static double lcm(params double[] numbers) {
			return lcmWithCancel(numbers, 0);
		}
		/// <summary>Latest common multiply (LCM)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>if each number form numbers &lt;&gt; Double.NaN returns
		///             LCM(a_1,...,a_n) a_1,...,a_n in numbers,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.lcm(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double lcmWithCancel(double[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return Double.NaN;
			if (numbers.Length == 0) return Double.NaN;
			if (numbers.Length == 1)
				return MathFunctions.floor(MathFunctions.abs(numbers[0]));
			if (numbers.Length == 2)
				return lcmWithCancel(numbers[0], numbers[1], cancelId);
			for (int i = 1; i < numbers.Length; i++) {
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				numbers[i] = lcmWithCancel(numbers[i - 1], numbers[i], cancelId);
			}
			return numbers[numbers.Length - 1];
		}
		/// <summary>Adding numbers.</summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>if each number from numbers &lt;&gt; Double.NaN returns
		///             sum(a_1,...,a_n) a_1,...,a_n in numbers,
		///             otherwise returns Double.NaN.</returns>
		public static double sum(params double[] numbers) {
			return sumWithCancel(numbers, 0);
		}
		/// <summary>Adding numbers.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>if each number from numbers &lt;&gt; Double.NaN returns
		///             sum(a_1,...,a_n) a_1,...,a_n in numbers,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.sum(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double sumWithCancel(double[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return Double.NaN;
			if (numbers.Length == 0) return Double.NaN;
			if (numbers.Length == 1) return numbers[0];
			double sum = 0;
			if (mXparser.checkIfCanonicalRounding()) {
				decimal dsum = Decimal.Zero;
				decimal dxi = Decimal.Zero;
				bool decimalStillInRange = true;
				foreach (double xi in numbers) {
					if ( Double.IsNaN(xi) ) return Double.NaN;
					if ( Double.IsInfinity(xi)) return Double.NaN;
					sum += xi;
					if (decimalStillInRange) {
						if (MathFunctions.isNotInDecimalRange(xi)) decimalStillInRange = false;
						if (MathFunctions.isNotInDecimalRange(sum)) decimalStillInRange = false;
						if (decimalStillInRange) {
							dxi = (decimal)xi;
							dsum = dsum + dxi;
						}
					}
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				}
				if (decimalStillInRange) return (double)dsum;
				else return sum;
			} else {
				foreach (double xi in numbers) {
					if ( Double.IsNaN(xi) ) return Double.NaN;
					if ( Double.IsInfinity(xi)) return Double.NaN;
					sum += xi;
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				}
				return sum;
			}
		}

		/// <summary>Numbers multiplication.</summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>if each number from numbers &lt;&gt; Double.NaN returns
		///             prod(a_1,...,a_n) a_1,...,a_n in numbers,
		///             otherwise returns Double.NaN.</returns>
		public static double prod(params double[] numbers) {
			return prodWithCancel(numbers, 0);
		}
		/// <summary>Numbers multiplication.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numbers">the numbers</param>
		/// <returns>if each number from numbers &lt;&gt; Double.NaN returns
		///             prod(a_1,...,a_n) a_1,...,a_n in numbers,
		///             otherwise returns Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.prod(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double prodWithCancel(double[] numbers, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numbers == null) return Double.NaN;
			if (numbers.Length == 0) return Double.NaN;
			if (numbers.Length == 1) return numbers[0];
			double prod = 1;
			if (mXparser.checkIfCanonicalRounding()) {
				decimal dprod = Decimal.One;
				decimal dxi = Decimal.One;
				bool decimalStillInRange = true;
				foreach (double xi in numbers) {
					if ( Double.IsNaN(xi) ) return Double.NaN;
					if ( Double.IsInfinity(xi)) return Double.NaN;
					prod *= xi;
					if (decimalStillInRange) {
						if (MathFunctions.isNotInDecimalRange(xi)) decimalStillInRange = false;
						if (MathFunctions.isNotInDecimalRange(prod)) decimalStillInRange = false;
						if (decimalStillInRange) {
							dxi = (decimal)xi;
							dprod = dprod * dxi;
						}
					}
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				}
				if (decimalStillInRange) return (double)dprod;
				else return prod;
			}
			else {
				foreach (double xi in numbers) {
					if ( Double.IsNaN(xi) ) return Double.NaN;
					if ( Double.IsInfinity(xi)) return Double.NaN;
					prod *= xi;
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				}
			}
			return prod;
		}
		/// <summary>Prime test</summary>
		/// <param name="n">The number to be tested.</param>
		/// <returns>true if number is prime, otherwise false</returns>
		public static bool primeTest(long n) {
			return primeTestWithCancel(n, 0);
		}
		/// <summary>Prime test
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns false.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="n">The number to be tested.</param>
		/// <returns>true if number is prime, otherwise false</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.primeTest(long)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static bool primeTestWithCancel(long n, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			return primeTestCoreWithCancel(n, cancelId, null, false) > 0;
		}
		private const int NUMBER_THEORY_WORK_BLOCK = 64;

		private static int primeTestCoreWithCancel(long n, int cancelId, EvaluationContext work, bool allowStandaloneWorkLimit) {
			/*
			 * 2 is a prime :-)
			 */
			if (n == 2) return 1;
			/*
			 * Even number is not a prime
			 */
			if (n % 2 == 0) return 0;
			/*
			 * Everything <= 1 is not a prime
			 */
			if (n <= 1) return 0;
			/*
			 * Will be searching for divisors till sqrt(n)
			 */
			long top = (long)Math.Sqrt(n);
			/*
			 * Supporting variable indicating odd end of primes cache
			 */
			long primesCacheOddEnd = 3;
			/*
			 * If prime cache exist
			 */
			PrimesCache cache = mXparser.readPrimesCache();
			if (cache != null)
				if (cache.cacheStatus == PrimesCache.CACHING_FINISHED) {
						/*
						 * If prime cache is ready and number we are querying
						 * is in cache the cache answer will be returned
						 */
						if (n <= cache.maxNumInCache)
							return cache.getPrimeFlag((int)n);
						else {
							/*
							 * If number is bigger than maximum stored in cache
							 * the we are querying each prime in cache
							 * and checking if it is a divisor of n
							 */
							long topCache = Math.Min(top, cache.maxNumInCache);
							if (work == null && top >= 2 * NUMBER_THEORY_WORK_BLOCK)
								work = EvaluationContext.numericalWork(allowStandaloneWorkLimit);
						long nextCachedWorkCheck = 3;
							long i;
							for (i = 3; i <= topCache; i += 2) {
							if (work != null && i == nextCachedWorkCheck) {
									int block = work.reserveNumericalWorkBlock((int)Math.Min(NUMBER_THEORY_WORK_BLOCK, (topCache - i) / 2 + 1));
									if (block == 0) return -1;
								nextCachedWorkCheck += 2L * block;
								}
								if (cache.getPrimeFlag((int)i) != 0)
									if (n % i == 0) return 0;
								if (mXparser.isCalculationCancelled(cancelId)) return 0;
							}
							/*
							 * If no prime divisor of n in primes cache
							 * we are seting the odd end of prime cache
							 */
							primesCacheOddEnd = i;
						}
				}
			/*
			 * Finally we are checking any odd number that
			 * still left and is below sqrt(n) agains being
			 * divisor of n
			 */
			if (work == null && top >= 2 * NUMBER_THEORY_WORK_BLOCK)
				work = EvaluationContext.numericalWork(allowStandaloneWorkLimit);
			long nextWorkCheck = primesCacheOddEnd;
			for (long i = primesCacheOddEnd; i <= top; i += 2) {
				if (work != null && i == nextWorkCheck) {
					int block = work.reserveNumericalWorkBlock((int)Math.Min(NUMBER_THEORY_WORK_BLOCK, (top - i) / 2 + 1));
					if (block == 0) return -1;
					nextWorkCheck += 2L * block;
				}
				if (n % i == 0) return 0;
				if (mXparser.isCalculationCancelled(cancelId)) return 0;
			}
			return 1;
		}
		/// <summary>Prime test</summary>
		/// <param name="n">The number to be tested.</param>
		/// <returns>true if number is prime, otherwise false</returns>
		public static double primeTest(double n) {
			return primeTestWithCancel(n, 0);
		}
		/// <summary>Prime test
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="n">The number to be tested.</param>
		/// <returns>true if number is prime, otherwise false</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.primeTest(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double primeTestWithCancel(double n, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if ( Double.IsNaN(n) ) return Double.NaN;
			int result = primeTestCoreWithCancel((long)n, cancelId, null, true);
			return result < 0 ? Double.NaN : result;
		}
		/// <summary>Prime counting function</summary>
		/// <param name="n">number</param>
		/// <returns>Number of primes below or equal x</returns>
		public static long primeCount(long n) {
			return primeCountWithCancel(n, 0);
		}
		/// <summary>Prime counting function
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns 0L (the canonical integral cancellation sentinel).
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="n">number</param>
		/// <returns>Number of primes below or equal x</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.primeCount(long)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static long primeCountWithCancel(long n, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			long result = primeCountCoreWithCancel(n, cancelId);
			return result < 0 ? 0L : result;
		}
		private static long primeCountCoreWithCancel(long n, int cancelId) {
			if (n <= 1) return 0;
			if (n == 2) return 1;
			EvaluationContext work = n > 16 ? EvaluationContext.numericalWork() : null;
			if (work != null && !work.tryConsumeNumericalWork(n - 2)) return -1;
			long numberOfPrimes = 1;
			for (long i = 3; ; i++) {
				if (mXparser.isCalculationCancelled(cancelId)) return 0L;
				int result = primeTestCoreWithCancel(i, cancelId, work, false);
				if (result < 0) return -1;
				if (result > 0) numberOfPrimes++;
				if (i == n) break;
			}
			return numberOfPrimes;
		}
		/// <summary>Prime counting function</summary>
		/// <param name="n">number</param>
		/// <returns>Number of primes below or equal x</returns>
		public static double primeCount(double n) {
			return primeCountWithCancel(n, 0);
		}
		/// <summary>Prime counting function
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="n">number</param>
		/// <returns>Number of primes below or equal x</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.primeCount(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double primeCountWithCancel(double n, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			long result = primeCountCoreWithCancel((long)n, cancelId);
			return result < 0 ? Double.NaN : result;
		}
		class CanonicalAccumulator {
			internal const bool SUMMATION = true;
			internal const bool MULTIPLICATION = false;
			internal double fval;
			double result;
			decimal dfval;
			decimal dresult;
			bool decimalStillInRange;
			bool useCanonicalBackend;
			internal CanonicalAccumulator(bool summation) {
				if (summation) {
					fval = 0;
					dfval = Decimal.Zero;
					result = 0;
					dresult = Decimal.Zero;
					decimalStillInRange = true;
				} else {
					fval = 1;
					dfval = Decimal.One;
					result = 1;
					dresult = Decimal.One;
					decimalStillInRange = true;
				}
			}
			internal void add() {
				double previousResult = result;
				result += fval;
				if (!useCanonicalBackend) {
					// Preserve decimal's zero sign when nonzero terms cancel or the sample is negative zero.
					if (MathFunctions.isSmallCanonicalInteger(fval) && !MathFunctions.isNotInDecimalRange(result)
					    && (result != 0 || (previousResult == 0 && BitConverter.DoubleToInt64Bits(fval) == 0))) return;
					dresult = (long)previousResult;
					useCanonicalBackend = true;
				}
				if (decimalStillInRange) {
					if (MathFunctions.isNotInDecimalRange(fval)) decimalStillInRange = false;
					if (MathFunctions.isNotInDecimalRange(result)) decimalStillInRange = false;
					if (decimalStillInRange) {
						dfval = (decimal)fval;
						dresult = dresult + dfval;
					}
				}
			}
			internal void multiply() {
				double previousResult = result;
				result *= fval;
				if (!useCanonicalBackend) {
					if (MathFunctions.isSmallCanonicalInteger(fval) && !MathFunctions.isNotInDecimalRange(result)
					    && result != 0) return;
					dresult = (long)previousResult;
					useCanonicalBackend = true;
				}
				if (decimalStillInRange) {
					if (MathFunctions.isNotInDecimalRange(fval)) decimalStillInRange = false;
					if (MathFunctions.isNotInDecimalRange(result)) decimalStillInRange = false;
					if (decimalStillInRange) {
						dfval = (decimal)fval;
						dresult = dresult * dfval;
					}
				}
			}
			internal double getResult() {
				if (!useCanonicalBackend) return result;
				if (decimalStillInRange) return (double)dresult;
				else return result;
			}
		}
		/// <summary>Summation operator (SIGMA FROM i = a, to b,  f(i) by delta</summary>
		/// <param name="f">the expression</param>
		/// <param name="index">the name of index argument</param>
		/// <param name="from">FROM index = form</param>
		/// <param name="to">TO index = to</param>
		/// <param name="delta">BY delta</param>
		/// <returns>summation operation (for empty summation operations returns 0).</returns>
		public static double sigmaSummation(Expression f, Argument index, double from, double to, double delta) {
			return sigmaSummationWithCancel(f, index, from, to, delta, 0);
		}
		/// <summary>Summation operator (SIGMA FROM i = a, to b,  f(i) by delta
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="f">the expression</param>
		/// <param name="index">the name of index argument</param>
		/// <param name="from">FROM index = form</param>
		/// <param name="to">TO index = to</param>
		/// <param name="delta">BY delta</param>
		/// <returns>The sum, zero for empty summation, or Double.NaN if the step cannot advance the index.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.sigmaSummation(Expression,Argument,double,double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double sigmaSummationWithCancel(Expression f, Argument index, double from, double to, double delta, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return sigmaSummationWithCancelInternal(f, index, from, to, delta, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => sigmaSummationWithCancelInternal(f, index, from, to, delta, cancelId));
		}

		private static double sigmaSummationWithCancelInternal(Expression f, Argument index, double from, double to, double delta, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if ( (Double.IsNaN(delta) ) || (Double.IsNaN(from) ) || (Double.IsNaN(to) ) || (delta == 0) )
				return Double.NaN;
			EvaluationContext context = EvaluationContext.current();
			double i;
			CanonicalAccumulator opRes = new CanonicalAccumulator(CanonicalAccumulator.SUMMATION);
			if (mXparser.checkIfCanonicalRounding()) {
				if ( (to >= from) && (delta > 0) ) {
					for (i = from; i < to; ) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId, context);
						if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
						opRes.add();
						double next = i + delta;
						if (next == i) return Double.NaN;
						i = next;
					}
					if ( delta - (i - to) > 0.5 * delta) {
						opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId, context);
						if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
						opRes.add();
					}
				} else if ( (to <= from) && (delta < 0) ) {
					for (i = from; i > to; ) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId, context);
						if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
						opRes.add();
						double next = i + delta;
						if (next == i) return Double.NaN;
						i = next;
					}
					if ( -delta - (to - i) > -0.5 * delta) {
						opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId, context);
						if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
						opRes.add();
					}
				} else if (from == to) {
					opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId, context);
					if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
					opRes.add();
				}
				return opRes.getResult();
			} else {
				double fval = 0;
				double result = 0;
				if ( (to >= from) && (delta > 0) ) {
					for (i = from; i < to; ) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId, context);
						if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
						result += fval;
						double next = i + delta;
						if (next == i) return Double.NaN;
						i = next;
					}
					if ( delta - (i - to) > 0.5 * delta) {
						fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId, context);
						if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
						result += fval;
					}
				} else if ( (to <= from) && (delta < 0) ) {
					for (i = from; i > to; ) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId, context);
						if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
						result += fval;
						double next = i + delta;
						if (next == i) return Double.NaN;
						i = next;
					}
					if ( -delta - (to - i) > -0.5 * delta) {
						fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId, context);
						if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
						result += fval;
					}
				} else if (from == to) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId, context);
					if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
					result += fval;
				}
				return result;
			}
		}
		/// <summary>Product operator</summary>
		/// <param name="f">the expression</param>
		/// <param name="index">the name of index argument</param>
		/// <param name="from">FROM index = form</param>
		/// <param name="to">TO index = to</param>
		/// <param name="delta">BY delta</param>
		/// <returns>product operation (for empty product operations returns 1).</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double piProduct(Expression f, Argument index, double from, double to, double delta) {
			return piProductWithCancel(f, index, from, to, delta, 0);
		}
		/// <summary>Product operator
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="f">the expression</param>
		/// <param name="index">the name of index argument</param>
		/// <param name="from">FROM index = form</param>
		/// <param name="to">TO index = to</param>
		/// <param name="delta">BY delta</param>
		/// <returns>The product, one for empty product, or Double.NaN if the step cannot advance the index.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.piProduct(Expression,Argument,double,double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double piProductWithCancel(Expression f, Argument index, double from, double to, double delta, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return piProductWithCancelInternal(f, index, from, to, delta, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => piProductWithCancelInternal(f, index, from, to, delta, cancelId));
		}

		private static double piProductWithCancelInternal(Expression f, Argument index, double from, double to, double delta, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if ((Double.IsNaN(delta)) || (Double.IsNaN(from)) || (Double.IsNaN(to)) || (delta == 0))
				return Double.NaN;
			double i;
			CanonicalAccumulator opRes = new CanonicalAccumulator(CanonicalAccumulator.MULTIPLICATION);
			if (mXparser.checkIfCanonicalRounding()) {
				if ( (to >= from) && (delta > 0) ) {
					for (i = from; i < to; ) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
						if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
						opRes.multiply();
						double next = i + delta;
						if (next == i) return Double.NaN;
						i = next;
					}
					if ( delta - (i - to) > 0.5 * delta) {
						opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
						if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
						opRes.multiply();

					}
				} else if ( (to <= from) && (delta < 0) ) {
					for (i = from; i > to; ) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
						if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
						opRes.multiply();
						double next = i + delta;
						if (next == i) return Double.NaN;
						i = next;
					}
					if ( -delta - (to - i) > -0.5 * delta) {
						opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
						if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
						opRes.multiply();
					}
				} else if (from == to) {
					opRes.fval = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId);
					if (Double.IsNaN(opRes.fval) || Double.IsInfinity(opRes.fval)) return Double.NaN;
					opRes.multiply();
				}
				return opRes.getResult();
			} else {
				double fval = 1;
				double result = 1;
				if ( (to >= from) && (delta > 0) ) {
					for (i = from; i < to; ) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
						if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
						result *= fval;
						double next = i + delta;
						if (next == i) return Double.NaN;
						i = next;
					}
					if ( delta - (i - to) > 0.5 * delta) {
						fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
						if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
						result *= fval;
					}
				} else if ( (to <= from) && (delta < 0) ) {
					for (i = from; i > to; ) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
						if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
						result *= fval;
						double next = i + delta;
						if (next == i) return Double.NaN;
						i = next;
					}
					if ( -delta - (to - i) > -0.5 * delta) {
						fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
						if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
						result *= fval;
					}
				} else if (from == to) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId);
					if (Double.IsNaN(fval) || Double.IsInfinity(fval)) return Double.NaN;
					result *= fval;
				}
				return result;
			}
		}

		/// <summary>Minimum value - iterative operator.</summary>
		/// <param name="f">the expression</param>
		/// <param name="index">the name of index argument</param>
		/// <param name="from">FROM index = form</param>
		/// <param name="to">TO index = to</param>
		/// <param name="delta">BY delta</param>
		/// <returns>product operation (for empty product operations returns 1).</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double min(Expression f, Argument index, double from, double to, double delta) {
			return minWithCancel(f, index, from, to, delta, 0);
		}
		/// <summary>Minimum value - iterative operator.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="f">the expression</param>
		/// <param name="index">the name of index argument</param>
		/// <param name="from">FROM index = form</param>
		/// <param name="to">TO index = to</param>
		/// <param name="delta">BY delta</param>
		/// <returns>The minimum sampled value, positive infinity if no comparable sample is retained,
		/// or Double.NaN on error, observed cancellation, or a step that cannot advance the index.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.min(Expression,Argument,double,double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double minWithCancel(Expression f, Argument index, double from, double to, double delta, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return minWithCancelInternal(f, index, from, to, delta, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => minWithCancelInternal(f, index, from, to, delta, cancelId));
		}

		private static double minWithCancelInternal(Expression f, Argument index, double from, double to, double delta, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if ((Double.IsNaN(delta)) || (Double.IsNaN(from)) || (Double.IsNaN(to)) || (delta == 0))
				return Double.NaN;
			double min = Double.PositiveInfinity;
			double v;
			if ((to >= from) && (delta > 0)) {
				for (double i = from; i < to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					v = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
					if (v < min) min = v;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				v = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
				if (v < min) min = v;
			} else if ((to <= from) && (delta < 0)) {
				for (double i = from; i > to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					v = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
					if (v < min) min = v;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				v = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
				if (v < min) min = v;
			} else if (from == to)
				min = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId);
			return min;
		}
		/// <summary>Maximum value - iterative operator.</summary>
		/// <param name="f">the expression</param>
		/// <param name="index">the name of index argument</param>
		/// <param name="from">FROM index = form</param>
		/// <param name="to">TO index = to</param>
		/// <param name="delta">BY delta</param>
		/// <returns>product operation (for empty product operations returns 1).</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double max(Expression f, Argument index, double from, double to, double delta) {
			return maxWithCancel(f, index, from, to, delta, 0);
		}
		/// <summary>Maximum value - iterative operator.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="f">the expression</param>
		/// <param name="index">the name of index argument</param>
		/// <param name="from">FROM index = form</param>
		/// <param name="to">TO index = to</param>
		/// <param name="delta">BY delta</param>
		/// <returns>The maximum sampled value, negative infinity if no comparable sample is retained,
		/// or Double.NaN on error, observed cancellation, or a step that cannot advance the index.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.max(Expression,Argument,double,double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double maxWithCancel(Expression f, Argument index, double from, double to, double delta, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return maxWithCancelInternal(f, index, from, to, delta, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => maxWithCancelInternal(f, index, from, to, delta, cancelId));
		}

		private static double maxWithCancelInternal(Expression f, Argument index, double from, double to, double delta, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if ((Double.IsNaN(delta)) || (Double.IsNaN(from)) || (Double.IsNaN(to)) || (delta == 0))
				return Double.NaN;
			double max = Double.NegativeInfinity;
			double v;
			if ((to >= from) && (delta > 0)) {
				for (double i = from; i < to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					v = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
					if (v > max) max = v;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				v = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
				if (v > max) max = v;
			} else if ((to <= from) && (delta < 0)) {
				for (double i = from; i > to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					v = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
					if (v > max) max = v;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				v = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
				if (v > max) max = v;
			} else if (from == to)
				max = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId);
			return max;
		}
		/// <summary>Digit index based on digit character for numeral systems with
		/// base between 1 and 36.</summary>
		/// <param name="digitChar">Digit character (lower or upper case) representing digit in numeral
		///                    systems with base between 1 and 36. Digits:
		///                    0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8,
		///                    9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F, 16:G,
		///                    17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O,
		///                    25:P, 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W,
		///                    33:X, 34:Y, 35:Z</param>
		/// <returns>Returns digit index if digit char was recognized,
		///                    otherwise returns -1.</returns>
		public static int digitIndex(char digitChar) {
			switch (digitChar) {
				case '0': return 0;
				case '1': return 1;
				case '2': return 2;
				case '3': return 3;
				case '4': return 4;
				case '5': return 5;
				case '6': return 6;
				case '7': return 7;
				case '8': return 8;
				case '9': return 9;
				case 'A': return 10;
				case 'B': return 11;
				case 'C': return 12;
				case 'D': return 13;
				case 'E': return 14;
				case 'F': return 15;
				case 'G': return 16;
				case 'H': return 17;
				case 'I': return 18;
				case 'J': return 19;
				case 'K': return 20;
				case 'L': return 21;
				case 'M': return 22;
				case 'N': return 23;
				case 'O': return 24;
				case 'P': return 25;
				case 'Q': return 26;
				case 'R': return 27;
				case 'S': return 28;
				case 'T': return 29;
				case 'U': return 30;
				case 'V': return 31;
				case 'W': return 32;
				case 'X': return 33;
				case 'Y': return 34;
				case 'Z': return 35;
				case 'a': return 10;
				case 'b': return 11;
				case 'c': return 12;
				case 'd': return 13;
				case 'e': return 14;
				case 'f': return 15;
				case 'g': return 16;
				case 'h': return 17;
				case 'i': return 18;
				case 'j': return 19;
				case 'k': return 20;
				case 'l': return 21;
				case 'm': return 22;
				case 'n': return 23;
				case 'o': return 24;
				case 'p': return 25;
				case 'q': return 26;
				case 'r': return 27;
				case 's': return 28;
				case 't': return 29;
				case 'u': return 30;
				case 'v': return 31;
				case 'w': return 32;
				case 'x': return 33;
				case 'y': return 34;
				case 'z': return 35;
			}
			return -1;
		}
		/// <summary>Character representing digit for numeral systems with base
		/// between 1 and 36.</summary>
		/// <param name="digitIndex">Digit index between 0 and 35</param>
		/// <returns>Digit character representing digit
		///                     for numeral systems with base between 1 and 36.
		///                     Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7,
		///                     8:8, 9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F,
		///                     16:G, 17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N,
		///                     24:O, 25:P, 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V,
		///                     32:W, 33:X, 34:Y, 35:Z. If digit index is put of range
		///                     '?' is returned.</returns>
		public static char digitChar(int digitIndex) {
			switch (digitIndex) {
				case 0: return '0';
				case 1: return '1';
				case 2: return '2';
				case 3: return '3';
				case 4: return '4';
				case 5: return '5';
				case 6: return '6';
				case 7: return '7';
				case 8: return '8';
				case 9: return '9';
				case 10: return 'A';
				case 11: return 'B';
				case 12: return 'C';
				case 13: return 'D';
				case 14: return 'E';
				case 15: return 'F';
				case 16: return 'G';
				case 17: return 'H';
				case 18: return 'I';
				case 19: return 'J';
				case 20: return 'K';
				case 21: return 'L';
				case 22: return 'M';
				case 23: return 'N';
				case 24: return 'O';
				case 25: return 'P';
				case 26: return 'Q';
				case 27: return 'R';
				case 28: return 'S';
				case 29: return 'T';
				case 30: return 'U';
				case 31: return 'V';
				case 32: return 'W';
				case 33: return 'X';
				case 34: return 'Y';
				case 35: return 'Z';
			}
			return '?';
		}
		/// <summary>Recognition of numeral system base in which number literal represents
		/// number.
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
		/// <returns>If number literal fits numeral system definition then numeral
		///          system base is returned (base between 1 and 36), otherwise
		///          -1 is returned.</returns>
		public static int getNumeralSystemBase(String numberLiteral) {
			if (numberLiteral == null || numberLiteral.Length < 2) return -1;
			int length = numberLiteral.Length;
			if (numberLiteral[length - 1] == '\n') length--;
			if (length < 2) return -1;
			int pos = 0;
			char prefix = numberLiteral[pos++];
			if (prefix == '+' || prefix == '-') prefix = numberLiteral[pos++];
			int numeralBase;
			if (prefix == 'b' || prefix == 'B') {
				numeralBase = 2;
				char firstDigit = pos < length ? numberLiteral[pos] : '\0';
				if (firstDigit >= '0' && firstDigit <= '9') {
					numeralBase = firstDigit - '0';
					pos++;
					if (numeralBase == 0) return -1;
					char secondDigit = pos < length ? numberLiteral[pos] : '\0';
					if (secondDigit >= '0' && secondDigit <= '9') {
						numeralBase = 10 * numeralBase + secondDigit - '0';
						pos++;
					}
				}
			} else if (prefix == 'o' || prefix == 'O') numeralBase = 8;
			else if (prefix == 'h' || prefix == 'H') numeralBase = 16;
			else return -1;
			if (numeralBase > 36 || pos == length || numberLiteral[pos++] != '.') return -1;
			if (numeralBase != 1 && pos == length) return -1;
			while (pos < length) {
				int digit = digitIndex(numberLiteral[pos++]);
				if (numeralBase == 1 ? digit != 1 : digit < 0 || digit >= numeralBase) return -1;
			}
			return numeralBase;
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
			return convOthBase2DecimalWithCancel(numberLiteral, numeralSystemBase, 0);
		}
		/// <summary>Other base (base between 1 and 36) number literal conversion to decimal number.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numberLiteral">Number literal in given numeral system with base between
		///                         1 and 36. Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7,
		///                         8:8, 9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F, 16:G, 17:H,
		///                         18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O, 25:P, 26:Q, 27:R,
		///                         28:S, 29:T, 30:U, 31:V, 32:W, 33:X, 34:Y, 35:Z</param>
		/// <param name="numeralSystemBase">Numeral system base, between 1 and 36</param>
		/// <returns>Decimal number after conversion. If conversion was not
		///                         possible the Double.NaN is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.convOthBase2Decimal(string,int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double convOthBase2DecimalWithCancel(String numberLiteral, int numeralSystemBase, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numberLiteral == null) return Double.NaN;
			numberLiteral = numberLiteral.Trim();
			if (numberLiteral.Length == 0) {
				if (numeralSystemBase == 1) return 0;
				else return Double.NaN;
			}
			if (numeralSystemBase < 1) return Double.NaN;
			if (numeralSystemBase > 36) return Double.NaN;
			char signChar = numberLiteral[0];
			double sign = 1.0;
			if (signChar == '-') {
				sign = -1.0;
				numberLiteral = numberLiteral.Substring(1);
			}
			else if (signChar == '+') {
				sign = 1.0;
				numberLiteral = numberLiteral.Substring(1);
			}
			int length = numberLiteral.Length;
			double decValue = 0;
			int digit;
			for (int i = 0; i < length; i++) {
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				digit = digitIndex(numberLiteral[i]);
				if (numeralSystemBase > 1) {
					if ((digit >= 0) && (digit < numeralSystemBase)) decValue = numeralSystemBase * decValue + digit;
					else return Double.NaN;
				}
				else {
					if (digit == 1) decValue = numeralSystemBase * decValue + digit;
					else return Double.NaN;
				}
			}
			return sign * decValue;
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
			if (numberLiteral == null) return Double.NaN;
			numberLiteral = numberLiteral.Trim();
			int numberLiteralStrLenght = numberLiteral.Length;
			if (numberLiteralStrLenght < 2) return Double.NaN;
			int numeralSystemBase = getNumeralSystemBase(numberLiteral);
			if (numeralSystemBase == -1) return Double.NaN;
			/* find dot position */
			int dotPos = numberLiteral.IndexOf('.');
			if (dotPos == 0) return Double.NaN;
			char signChar = numberLiteral[0];
			double sign = 1.0;
			if (signChar == '-') sign = -1;
			String finalLiteral = "";
			if (numberLiteralStrLenght > dotPos + 1) finalLiteral = numberLiteral.Substring(dotPos + 1);
			return sign * convOthBase2Decimal(finalLiteral, numeralSystemBase);
		}
		/// <summary>Other base to decimal conversion.</summary>
		/// <param name="numeralSystemBase">Numeral system base has to be above 0.</param>
		/// <param name="digits">List of digits</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                            Double.NaN is returned.</returns>
		public static double convOthBase2Decimal(int numeralSystemBase, params int[] digits) {
			return convOthBase2DecimalWithCancel(numeralSystemBase, digits, 0);
		}
		/// <summary>Other base to decimal conversion.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numeralSystemBase">Numeral system base has to be above 0.</param>
		/// <param name="digits">List of digits</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                            Double.NaN is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.convOthBase2Decimal(int,int[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double convOthBase2DecimalWithCancel(int numeralSystemBase, int[] digits, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numeralSystemBase < 1) return Double.NaN;
			if (digits == null) return Double.NaN;
			int length = digits.Length;
			if (length == 0) {
				if (numeralSystemBase == 1) return 0;
				else return Double.NaN;
			}
			double decValue = 0;
			foreach (int digit in digits) {
				if (numeralSystemBase > 1) {
					if (digit >= 0 && digit < numeralSystemBase) decValue = numeralSystemBase * decValue + digit;
					else return Double.NaN;
				}
				else {
					if (digit == 1) decValue = numeralSystemBase * decValue + digit;
					else return Double.NaN;
				}
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return decValue;
		}
		/// <summary>Other base to decimal conversion.</summary>
		/// <param name="numeralSystemBase">Numeral system base has to be above 0.</param>
		/// <param name="digits">List of digits</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                            Double.NaN is returned.</returns>
		public static double convOthBase2Decimal(double numeralSystemBase, params double[] digits) {
			return convOthBase2DecimalWithCancel(numeralSystemBase, digits, 0);
		}
		/// <summary>Other base to decimal conversion.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="numeralSystemBase">Numeral system base has to be above 0.</param>
		/// <param name="digits">List of digits</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                            Double.NaN is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.convOthBase2Decimal(double,double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double convOthBase2DecimalWithCancel(double numeralSystemBase, double[] digits, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numeralSystemBase < 0) return Double.NaN;
			if (Double.IsNaN(numeralSystemBase)) return Double.NaN;
			int numeralSystemBaseInt = (int)MathFunctions.floor(numeralSystemBase);
			if (digits == null) return Double.NaN;
			int length = digits.Length;
			if (length == 0) {
				if (numeralSystemBaseInt == 1) return 0;
				else return Double.NaN;
			}
			int[] digitsInt = new int[length];
			double digit;
			for (int i = 0; i < length; i++) {
				digit = digits[i];
				if (Double.IsNaN(digit)) return Double.NaN;
				digitsInt[i] = (int)digit;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return convOthBase2DecimalWithCancel(numeralSystemBaseInt, digitsInt, cancelId);
		}
		/// <summary>Other base to decimal conversion.</summary>
		/// <param name="baseAndDigits">Numeral system base and digits specification.
		///                        Numeral system base is placed at index 0, rest of
		///                        array is interpreted as digits. Numeral system base
		///                        has to be above 0.</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                        Double.NaN is returned.</returns>
		public static double convOthBase2Decimal(int[] baseAndDigits) {
			return convOthBase2DecimalWithCancel(baseAndDigits, 0);
		}
		/// <summary>Other base to decimal conversion.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="baseAndDigits">Numeral system base and digits specification.
		///                        Numeral system base is placed at index 0, rest of
		///                        array is interpreted as digits. Numeral system base
		///                        has to be above 0.</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                        Double.NaN is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.convOthBase2Decimal(int[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double convOthBase2DecimalWithCancel(int[] baseAndDigits, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (baseAndDigits == null) return Double.NaN;
			if (baseAndDigits.Length == 0) return Double.NaN;
			int numeralSystemBase = baseAndDigits[0];
			int[] digits = new int[baseAndDigits.Length - 1];
			for (int i = 1; i < baseAndDigits.Length; i++) {
				digits[i - 1] = baseAndDigits[i];
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return convOthBase2DecimalWithCancel(numeralSystemBase, digits, cancelId);
		}
		/// <summary>Other base to decimal conversion.</summary>
		/// <param name="baseAndDigits">Numeral system base and digits specification.
		///                        Numeral system base is placed at index 0, rest of
		///                        array is interpreted as digits. Numeral system base
		///                        has to be above 0.</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                        Double.NaN is returned.</returns>
		public static double convOthBase2Decimal(double[] baseAndDigits) {
			return convOthBase2DecimalWithCancel(baseAndDigits, 0);
		}
		/// <summary>Other base to decimal conversion.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="baseAndDigits">Numeral system base and digits specification.
		///                        Numeral system base is placed at index 0, rest of
		///                        array is interpreted as digits. Numeral system base
		///                        has to be above 0.</param>
		/// <returns>Number after conversion. If conversion is not possible then
		///                        Double.NaN is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.convOthBase2Decimal(double[])"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double convOthBase2DecimalWithCancel(double[] baseAndDigits, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (baseAndDigits == null) return Double.NaN;
			if (baseAndDigits.Length == 0) return Double.NaN;
			double numeralSystemBase = baseAndDigits[0];
			double[] digits = new double[baseAndDigits.Length - 1];
			for (int i = 1; i < baseAndDigits.Length; i++) {
				digits[i - 1] = baseAndDigits[i];
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return convOthBase2DecimalWithCancel(numeralSystemBase, digits, cancelId);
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
			return formatNumberInBaseWithCancel(decimalNumber, numeralSystemBase, 0);
		}
		/// <summary>Decimal number to other numeral system conversion with base
		/// between 1 and 36.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns the string "NaN".
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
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
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.convDecimal2OthBase(double,int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static String formatNumberInBaseWithCancel(double decimalNumber, int numeralSystemBase, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(decimalNumber) || Double.IsInfinity(decimalNumber)) return "NaN";
			if (numeralSystemBase < 1) return "NaN";
			if (numeralSystemBase > 36) return "NaN";
			if (decimalNumber == 0.0) {
				if (numeralSystemBase > 1) return "0";
				else return "";
			}
			double intPart = MathFunctions.floor(MathFunctions.abs(decimalNumber));
			double sign = MathFunctions.sgn(decimalNumber);
			String signChar = "";
			if (sign < 0) signChar = "-";
			if (intPart < numeralSystemBase) return signChar + digitChar((int)intPart);
			if (numeralSystemBase == 1) {
				if (intPart > MAX_UNARY_DIGITS) return "NaN";
				return signChar + new String('1', (int)intPart);
			}
			StringBuilder digits = new StringBuilder();
			double quotient = intPart;
			while (quotient >= 1.0) {
				int remainder = (int)(quotient % numeralSystemBase);
				quotient = MathFunctions.floor(quotient / numeralSystemBase);
				digits.Append(digitChar(remainder));
				if (mXparser.isCalculationCancelled(cancelId)) return "NaN";
			}
			if (sign < 0) digits.Append('-');
			char[] numberLiteral = new char[digits.Length];
			for (int i = 0; i < numberLiteral.Length; i++)
				numberLiteral[i] = digits[numberLiteral.Length - 1 - i];
			return new String(numberLiteral);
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
			if (Double.IsNaN(decimalNumber)) return "NaN";
			if (numeralSystemBase < 1) return "NaN";
			if (numeralSystemBase > 36) return "NaN";
			String prefix = "";
			if ((format == 1) || (format == 2)) prefix = "b" + numeralSystemBase + ".";
			if (format == 2) {
				if (numeralSystemBase == 2) prefix = "b.";
				if (numeralSystemBase == 8) prefix = "o.";
				if (numeralSystemBase == 16) prefix = "h.";
			}
			String sign = "";
			if (decimalNumber < 0) sign = "-";
			String numberLiteral = convDecimal2OthBase(MathFunctions.abs(decimalNumber), numeralSystemBase);
			return numberLiteral.Equals("NaN") ? numberLiteral : sign + prefix + numberLiteral;
		}
		/// <summary>Number of digits needed to represent given number in base 10 numeral system.</summary>
		/// <param name="number">The number</param>
		/// <returns>Number of digits needed to represent given number in base 10 numeral system.</returns>
		public static int numberOfDigits(long number) {
			// The negative magnitude also represents long.MinValue.
			if (number > 0) number = -number;
			if (number > -10) return 1;
			if (number > -100) return 2;
			if (number > -1000) return 3;
			if (number > -10000) return 4;
			if (number > -100000) return 5;
			if (number > -1000000) return 6;
			if (number > -10000000) return 7;
			if (number > -100000000) return 8;
			if (number > -1000000000) return 9;
			if (number > -10000000000L) return 10;
			if (number > -100000000000L) return 11;
			if (number > -1000000000000L) return 12;
			if (number > -10000000000000L) return 13;
			if (number > -100000000000000L) return 14;
			if (number > -1000000000000000L) return 15;
			if (number > -10000000000000000L) return 16;
			if (number > -100000000000000000L) return 17;
			if (number > -1000000000000000000L) return 18;
			return 19;
		}
		private static readonly double[] INTEGER_DIGIT_THRESHOLDS = {
			1e0, 1e1, 1e2, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9,
			1e10, 1e11, 1e12, 1e13, 1e14, 1e15, 1e16, 1e17, 1e18, 1e19,
			1e20, 1e21, 1e22, 1e23, 1e24, 1e25, 1e26, 1e27, 1e28, 1e29,
			1e30, 1e31, 1e32, 1e33, 1e34, 1e35, 1e36, 1e37, 1e38, 1e39,
			1e40, 1e41, 1e42, 1e43, 1e44, 1e45, 1e46, 1e47, 1e48, 1e49,
			1e50, 1e51, 1e52, 1e53, 1e54, 1e55, 1e56, 1e57, 1e58, 1e59,
			1e60, 1e61, 1e62, 1e63, 1e64, 1e65, 1e66, 1e67, 1e68, 1e69,
			1e70, 1e71, 1e72, 1e73, 1e74, 1e75, 1e76, 1e77, 1e78, 1e79,
			1e80, 1e81, 1e82, 1e83, 1e84, 1e85, 1e86, 1e87, 1e88, 1e89,
			1e90, 1e91, 1e92, 1e93, 1e94, 1e95, 1e96, 1e97, 1e98, 1e99,
			1e100, 1e101, 1e102, 1e103, 1e104, 1e105, 1e106, 1e107, 1e108, 1e109,
			1e110, 1e111, 1e112, 1e113, 1e114, 1e115, 1e116, 1e117, 1e118, 1e119,
			1e120, 1e121, 1e122, 1e123, 1e124, 1e125, 1e126, 1e127, 1e128, 1e129,
			1e130, 1e131, 1e132, 1e133, 1e134, 1e135, 1e136, 1e137, 1e138, 1e139,
			1e140, 1e141, 1e142, 1e143, 1e144, 1e145, 1e146, 1e147, 1e148, 1e149,
			1e150, 1e151, 1e152, 1e153, 1e154, 1e155, 1e156, 1e157, 1e158, 1e159,
			1e160, 1e161, 1e162, 1e163, 1e164, 1e165, 1e166, 1e167, 1e168, 1e169,
			1e170, 1e171, 1e172, 1e173, 1e174, 1e175, 1e176, 1e177, 1e178, 1e179,
			1e180, 1e181, 1e182, 1e183, 1e184, 1e185, 1e186, 1e187, 1e188, 1e189,
			1e190, 1e191, 1e192, 1e193, 1e194, 1e195, 1e196, 1e197, 1e198, 1e199,
			1e200, 1e201, 1e202, 1e203, 1e204, 1e205, 1e206, 1e207, 1e208, 1e209,
			1e210, 1e211, 1e212, 1e213, 1e214, 1e215, 1e216, 1e217, 1e218, 1e219,
			1e220, 1e221, 1e222, 1e223, 1e224, 1e225, 1e226, 1e227, 1e228, 1e229,
			1e230, 1e231, 1e232, 1e233, 1e234, 1e235, 1e236, 1e237, 1e238, 1e239,
			1e240, 1e241, 1e242, 1e243, 1e244, 1e245, 1e246, 1e247, 1e248, 1e249,
			1e250, 1e251, 1e252, 1e253, 1e254, 1e255, 1e256, 1e257, 1e258, 1e259,
			1e260, 1e261, 1e262, 1e263, 1e264, 1e265, 1e266, 1e267, 1e268, 1e269,
			1e270, 1e271, 1e272, 1e273, 1e274, 1e275, 1e276, 1e277, 1e278, 1e279,
			1e280, 1e281, 1e282, 1e283, 1e284, 1e285, 1e286, 1e287, 1e288, 1e289,
			1e290, 1e291, 1e292, 1e293, 1e294, 1e295, 1e296, 1e297, 1e298, 1e299,
			1e300, 1e301, 1e302, 1e303, 1e304, 1e305, 1e306, 1e307, 1e308
		};
		/// <summary>Number of digits needed to represent given number in base 10 numeral system.</summary>
		/// <param name="number">The number</param>
		/// <returns>Number of digits needed to represent given number in base 10 numeral system.
		///                 If number is NaN the NaN is returned. If number is infinite then
		///                 Double.POSITIVE_INFINITY is returned.</returns>
		public static double numberOfDigits(double number) {
			if (Double.IsNaN(number)) return Double.NaN;
			if (Double.IsInfinity(number)) return Double.PositiveInfinity;

			double value = Math.Abs(number);
			if (value < 10) return 1;

			// All thresholds are integral, so taking the floor first cannot change the comparison.
			int places = ((int)((BitConverter.DoubleToInt64Bits(value) >> 52) & 0x7ff) - 1023) * 1233 >> 12;
			if (value >= INTEGER_DIGIT_THRESHOLDS[places + 1]) return places + 2;
			if (value < INTEGER_DIGIT_THRESHOLDS[places]) return places;
			return places + 1;
		}
		/// <summary>Number of digits needed to represent given number in numeral system with given base.</summary>
		/// <param name="number">The number</param>
		/// <param name="numeralSystemBase">Numeral system base above 0</param>
		/// <returns>Returns number of digits. In case when numeralSystemBase is lower than
		///                            1 then -1 is returned.</returns>
		public static long numberOfDigits(long number, long numeralSystemBase) {
			return numberOfDigitsWithCancel(number, numeralSystemBase, 0);
		}
		/// <summary>Number of digits needed to represent given number in numeral system with given base.
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns 0L (the canonical integral cancellation sentinel).
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">The number</param>
		/// <param name="numeralSystemBase">Numeral system base above 0</param>
		/// <returns>Returns number of digits. In case when numeralSystemBase is lower than
		///                            1 then -1 is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.numberOfDigits(long,long)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static long numberOfDigitsWithCancel(long number, long numeralSystemBase, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numeralSystemBase < 1) return -1;
			if (numeralSystemBase == 10) return numberOfDigits(number);
			if (number > 0) number = -number;
			if (numeralSystemBase == 1) return number == long.MinValue ? -1 : -number;
			if (number > -numeralSystemBase) return 1;
			long quotient = number;
			long digitsNum = 0;
			while (quotient < 0) {
				if (mXparser.isCalculationCancelled(cancelId)) return 0L;
				quotient = quotient / numeralSystemBase;
				digitsNum++;
			}
			return digitsNum;
		}
		/// <summary>Number of digits needed to represent given number (its integer part) in numeral system with given base.</summary>
		/// <param name="number">The number</param>
		/// <param name="numeralSystemBase">Numeral system base above 0</param>
		/// <returns>Returns number of digits. In case when numeralSystemBase is lower than
		///                            1 then Double.NaN is returned. If number or numeralSystemBase is Double.NaN
		///                            then Double.NaN is returned. If numeralSystemBase is infinite then Double.NaN
		///                            is returned.</returns>
		public static double numberOfDigits(double number, double numeralSystemBase) {
			return numberOfDigitsWithCancel(number, numeralSystemBase, 0);
		}
		/// <summary>Number of digits needed to represent given number (its integer part) in numeral system with given base.
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">The number</param>
		/// <param name="numeralSystemBase">Numeral system base above 0</param>
		/// <returns>Returns number of digits. In case when numeralSystemBase is lower than
		///                            1 then Double.NaN is returned. If number or numeralSystemBase is Double.NaN
		///                            then Double.NaN is returned. If numeralSystemBase is infinite then Double.NaN
		///                            is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.numberOfDigits(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double numberOfDigitsWithCancel(double number, double numeralSystemBase, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(number)) return Double.NaN;
			if (Double.IsNaN(numeralSystemBase)) return Double.NaN;
			if (Double.IsInfinity(numeralSystemBase)) return Double.NaN;
			if (numeralSystemBase < 1.0) return Double.NaN;
			if (Double.IsInfinity(number)) return Double.PositiveInfinity;
			if (number < 0.0) number = -number;
			number = MathFunctions.floor(number);
			numeralSystemBase = MathFunctions.floor(numeralSystemBase);
			if (numeralSystemBase == 10.0) return numberOfDigits(number);
			if (numeralSystemBase == 1.0) return (int)number;
			if (number < numeralSystemBase) return 1;
			double quotient = number;
			double digitsNum = 0;
			while (quotient >= 1.0) {
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				quotient = MathFunctions.floor(quotient / numeralSystemBase);
				digitsNum++;
			}
			return digitsNum;
		}
		/// <summary>Digit at position - numeral system with given base</summary>
		/// <param name="number">The number</param>
		/// <param name="position">Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).</param>
		/// <param name="numeralSystemBase">Base of numeral system - above 0</param>
		/// <returns>Return digit at given position. If digit finding was not possible then -1 is returned.</returns>
		public static int digitAtPosition(long number, int position, int numeralSystemBase) {
			return digitAtPositionWithCancel(number, position, numeralSystemBase, 0);
		}
		/// <summary>Digit at position - numeral system with given base
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns 0 (the canonical integral cancellation sentinel).
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">The number</param>
		/// <param name="position">Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).</param>
		/// <param name="numeralSystemBase">Base of numeral system - above 0</param>
		/// <returns>Return digit at given position. If digit finding was not possible then -1 is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.digitAtPosition(long,int,int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static int digitAtPositionWithCancel(long number, int position, int numeralSystemBase, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (numeralSystemBase < 1) return -1;
			if (number > 0) number = -number;
			if (numeralSystemBase == 1) {
				long digitPosition = position >= 1 ? position : 1L - position;
				return number <= -digitPosition ? 1 : -1;
			}
			int digitsNum = (int)numberOfDigitsWithCancel(number, numeralSystemBase, cancelId);
			if (position <= -digitsNum) return 0;
			if (position > digitsNum) return -1;
			int[] digits = new int[digitsNum];
			long quotient = number;
			int digit;
			int digitIndex = digitsNum;
			while (quotient < 0) {
				if (mXparser.isCalculationCancelled(cancelId)) return 0;
				digit = (int)-(quotient % numeralSystemBase);
				quotient = quotient / numeralSystemBase;
				digitIndex--;
				digits[digitIndex] = digit;
			}
			if (position >= 1) return digits[position - 1];
			else return digits[digitsNum + position - 1];
		}
		/// <summary>Digit at position - numeral system with base 10</summary>
		/// <param name="number">The number</param>
		/// <param name="position">Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).</param>
		/// <returns>Return digit at given position. If digit finding was not possible then -1 is returned.</returns>
		public static int digitAtPosition(long number, int position) {
			return digitAtPosition(number, position, 10);
		}
		/// <summary>Digit at position - numeral system with given base</summary>
		/// <param name="number">The number</param>
		/// <param name="position">Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).</param>
		/// <param name="numeralSystemBase">Base of numeral system - above 0</param>
		/// <returns>Return digit at given position. If digit finding was not possible then Double.NaN is returned.</returns>
		public static double digitAtPosition(double number, double position, double numeralSystemBase) {
			return digitAtPositionWithCancel(number, position, numeralSystemBase, 0);
		}
		/// <summary>Digit at position - numeral system with given base
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// At this method's existing cancellation checks it returns Double.NaN.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">The number</param>
		/// <param name="position">Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).</param>
		/// <param name="numeralSystemBase">Base of numeral system - above 0</param>
		/// <returns>Return digit at given position. If digit finding was not possible then Double.NaN is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.digitAtPosition(double,double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double digitAtPositionWithCancel(double number, double position, double numeralSystemBase, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(number)) return Double.NaN;
			if (Double.IsNaN(position)) return Double.NaN;
			if (Double.IsNaN(numeralSystemBase)) return Double.NaN;
			if (Double.IsInfinity(number)) return Double.NaN;
			if (Double.IsInfinity(position)) return Double.NaN;
			if (Double.IsInfinity(numeralSystemBase)) return Double.NaN;
			if (numeralSystemBase < 1.0) return Double.NaN;
			if (number < 0) number = -number;
			number = MathFunctions.floor(number);
			numeralSystemBase = MathFunctions.floor(numeralSystemBase);
			int digitsNum = (int)numberOfDigitsWithCancel(number, numeralSystemBase, cancelId);
			if (position <= -digitsNum) {
				if (numeralSystemBase > 1.0) return 0;
				else return Double.NaN;
			}
			if (position > digitsNum) return Double.NaN;
			if (numeralSystemBase == 1.0) return 1.0;
			double[] digits = new double[digitsNum];
			double quotient = number;
			double digit;
			int digitIndex = digitsNum;
			while (quotient >= 1.0) {
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				digit = MathFunctions.floor(quotient % numeralSystemBase);
				quotient = MathFunctions.floor(quotient / numeralSystemBase);
				digitIndex--;
				if (digitIndex < 0) return Double.NaN;
				digits[digitIndex] = digit;
			}
			if (position >= 1) return digits[(int)(position - 1)];
			else return digits[(int)(digitsNum + position - 1)];
		}
		/// <summary>Digit at position - numeral system with base 10</summary>
		/// <param name="number">The number</param>
		/// <param name="position">Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).</param>
		/// <returns>Return digit at given position. If digit finding was not possible then Double.NaN is returned.</returns>
		public static double digitAtPosition(double number, double position) {
			return decimalDigitAtPositionWithCancel(number, position, 0);
		}
		/// <summary>Digit at position - numeral system with base 10
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">The number</param>
		/// <param name="position">Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).</param>
		/// <returns>Return digit at given position. If digit finding was not possible then Double.NaN is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.digitAtPosition(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double decimalDigitAtPositionWithCancel(double number, double position, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			return digitAtPositionWithCancel(number, position, 10.0, cancelId);
		}
		/// <summary>Prime decomposition (prime factorization)</summary>
		/// <param name="number">Number to be decomposed</param>
		/// <returns>List of prime factors (non-distinct)</returns>
		public static long[] primeFactors(long number) {
			return primeFactorsWithCancel(number, 0);
		}
		/// <summary>Prime decomposition (prime factorization)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns an empty long array.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">Number to be decomposed</param>
		/// <returns>List of prime factors (non-distinct)</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.primeFactors(long)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static long[] primeFactorsWithCancel(long number, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			long[] longZeroArray = new long[0];
			long[] factors;
			if (number == 0) return longZeroArray;
			if (number < 0) number = -number;
			if (number == 1) {
				factors = new long[1];
				factors[0] = 1;
				return factors;
			}
			PrimesCache cache = mXparser.readPrimesCache();
			if (cache != null)
				if (cache.getCacheStatus() == PrimesCache.CACHING_FINISHED)
					if (number <= int.MaxValue)
						if (cache.primeTest((int)number) == PrimesCache.IS_PRIME) {
							factors = new long[1];
							factors[0] = number;
							return factors;
						}
			long n = number;
			List<long> factorsList = new List<long>();
			EvaluationContext work = n > NUMBER_THEORY_WORK_BLOCK * NUMBER_THEORY_WORK_BLOCK
					? EvaluationContext.numericalWork() : null;
			long nextWorkCheck = 2;
			if (mXparser.isCalculationCancelled(cancelId)) return longZeroArray;
			for (long i = 2; i <= n / i; i++) {
				if (work != null && i == nextWorkCheck) {
					if (mXparser.isCalculationCancelled(cancelId)) return longZeroArray;
					int block = work.reserveNumericalWorkBlock((int)Math.Min(NUMBER_THEORY_WORK_BLOCK, (long)Math.Sqrt(n) - i + 1));
					if (block == 0) return longZeroArray;
					nextWorkCheck += block;
				}
				while (n % i == 0) {
					factorsList.Add(i);
					n /= i;
					if (mXparser.isCalculationCancelled(cancelId)) return longZeroArray;
				}
			}
			if (n > 1) factorsList.Add(n);
			int nfact = factorsList.Count;
			factors = new long[nfact];
			for (int i = 0; i < nfact; i++) {
				factors[i] = factorsList[i];
				if (mXparser.isCalculationCancelled(cancelId)) return longZeroArray;
			}
			return factors;
		}
		/// <summary>Prime decomposition (prime factorization)</summary>
		/// <param name="number">Number to be decomposed</param>
		/// <returns>List of prime factors (non-distinct)</returns>
		public static double[] primeFactors(double number) {
			return primeFactorsWithCancel(number, 0);
		}
		/// <summary>Prime decomposition (prime factorization)
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it returns an empty double array.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">Number to be decomposed</param>
		/// <returns>List of prime factors (non-distinct)</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.primeFactors(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double[] primeFactorsWithCancel(double number, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			double[] doubleZeroArray = new double[0];
			double[] factors;
			if (Double.IsNaN(number)) return doubleZeroArray;
			if (Double.IsInfinity(number)) return doubleZeroArray;
			number = MathFunctions.floor(MathFunctions.abs(number));
			if (number == 0.0) return doubleZeroArray;
			if (number == 1.0) {
				factors = new double[1];
				factors[0] = 1.0;
				return factors;
			}
			PrimesCache cache = mXparser.readPrimesCache();
			if (cache != null)
				if (cache.getCacheStatus() == PrimesCache.CACHING_FINISHED)
					if (number <= int.MaxValue)
						if (cache.primeTest((int)number) == PrimesCache.IS_PRIME) {
							factors = new double[1];
							factors[0] = number;
							return factors;
						}
			double n = number;
			List<double> factorsList = new List<double>();
			EvaluationContext work = n > NUMBER_THEORY_WORK_BLOCK * NUMBER_THEORY_WORK_BLOCK
					? EvaluationContext.numericalWork() : null;
			double nextWorkCheck = 2.0;
			if (mXparser.isCalculationCancelled(cancelId)) return doubleZeroArray;
			for (double i = 2.0; i <= MathFunctions.floor(n / i); MathFunctions.floor(i++)) {
				if (i == 9007199254740992.0) return doubleZeroArray;
				if (work != null && i == nextWorkCheck) {
					if (mXparser.isCalculationCancelled(cancelId)) return doubleZeroArray;
					int block = work.reserveNumericalWorkBlock((int)Math.Min(NUMBER_THEORY_WORK_BLOCK, Math.Floor(Math.Sqrt(n)) - i + 1));
					if (block == 0) return doubleZeroArray;
					nextWorkCheck += block;
				}
				while (n % i == 0) {
					factorsList.Add(i);
					n = MathFunctions.floor(n / i);
					if (mXparser.isCalculationCancelled(cancelId)) return doubleZeroArray;
				}
			}
			if (n > 1.0) factorsList.Add(n);
			int nfact = factorsList.Count;
			factors = new double[nfact];
			for (int i = 0; i < nfact; i++) {
				factors[i] = factorsList[i];
				if (mXparser.isCalculationCancelled(cancelId)) return doubleZeroArray;
			}
			return factors;
		}
		/// <summary>Prime decomposition (prime factorization) - returns number of distinct prime factors</summary>
		/// <param name="number">Number to be decomposed</param>
		/// <returns>Number of distinct prime factors</returns>
		public static double numberOfPrimeFactors(double number) {
			return numberOfPrimeFactorsWithCancel(number, 0);
		}
		/// <summary>Prime decomposition (prime factorization) - returns number of distinct prime factors
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">Number to be decomposed</param>
		/// <returns>Number of distinct prime factors</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.numberOfPrimeFactors(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double numberOfPrimeFactorsWithCancel(double number, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(number)) return Double.NaN;
			double[] factors = primeFactorsWithCancel(number, cancelId);
			if (factors.Length <= 1) return factors.Length;
			double[,] factorsDist = NumberTheory.getDistValuesWithCancel(factors, false, cancelId);
			return factorsDist.GetLength(0);
		}
		/// <summary>Prime decomposition (prime factorization) - returns prime factor value</summary>
		/// <param name="number">Number to be decomposed</param>
		/// <param name="id">Factor id</param>
		/// <returns>Factor value if factor id between 1 and numberOfPrimeFactors, otherwise 1 is returned.
		///                   For NaN of infinite parameters Double NaN is returned. For number eq 0 Double.NaN
		///                   is returned.</returns>
		public static double primeFactorValue(double number, double id) {
			return primeFactorValueWithCancel(number, id, 0);
		}
		/// <summary>Prime decomposition (prime factorization) - returns prime factor value
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">Number to be decomposed</param>
		/// <param name="id">Factor id</param>
		/// <returns>Factor value if factor id between 1 and numberOfPrimeFactors, otherwise 1 is returned.
		///                   For NaN of infinite parameters Double NaN is returned. For number eq 0 Double.NaN
		///                   is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.primeFactorValue(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double primeFactorValueWithCancel(double number, double id, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(number)) return Double.NaN;
			if (Double.IsNaN(id)) return Double.NaN;
			if (Double.IsInfinity(number)) return Double.NaN;
			if (Double.IsInfinity(id)) return Double.NaN;
			number = MathFunctions.floor(MathFunctions.abs(number));
			if (number == 0.0) return Double.NaN;
			if (id < 1) return 1;
			id = MathFunctions.floor(id);
			if (id > int.MaxValue) return 1;
			double[] factors = primeFactorsWithCancel(number, cancelId);
			double[,] factorsDist = NumberTheory.getDistValuesWithCancel(factors, false, cancelId);
			int nfact = factorsDist.GetLength(0);
			if (id > nfact) return 1;
			return factorsDist[(int)(id - 1), 0];
		}
		/// <summary>Prime decomposition (prime factorization) - returns prime factor exponent</summary>
		/// <param name="number">Number to be decomposed</param>
		/// <param name="id">Factor id</param>
		/// <returns>Factor exponent if factor id between 1 and numberOfPrimeFactors, otherwise 0 is returned.
		///                   For NaN of infinite parameters Double NaN is returned. For number eq 0 Double.NaN
		///                   is returned.</returns>
		public static double primeFactorExponent(double number, double id) {
			return primeFactorExponentWithCancel(number, id, 0);
		}
		/// <summary>Prime decomposition (prime factorization) - returns prime factor exponent
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="number">Number to be decomposed</param>
		/// <param name="id">Factor id</param>
		/// <returns>Factor exponent if factor id between 1 and numberOfPrimeFactors, otherwise 0 is returned.
		///                   For NaN of infinite parameters Double NaN is returned. For number eq 0 Double.NaN
		///                   is returned.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.primeFactorExponent(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double primeFactorExponentWithCancel(double number, double id, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(number)) return Double.NaN;
			if (Double.IsNaN(id)) return Double.NaN;
			if (Double.IsInfinity(number)) return Double.NaN;
			if (Double.IsInfinity(id)) return Double.NaN;
			number = MathFunctions.floor(MathFunctions.abs(number));
			if (number == 0.0) return Double.NaN;
			if (id < 1) return 0;
			id = MathFunctions.floor(id);
			if (id > int.MaxValue) return 0;
			double[] factors = primeFactorsWithCancel(number, cancelId);
			double[,] factorsDist = NumberTheory.getDistValuesWithCancel(factors, false, cancelId);
			int nfact = factorsDist.GetLength(0);
			if (id > nfact) return 0;
			return factorsDist[(int)(id - 1), 1];
		}
		/// <summary>Creates array representing fraction (sign, numerator and denominator).</summary>
		/// <param name="sign">Sign of the number represented by fraction</param>
		/// <param name="numerator">Numerator from the fraction</param>
		/// <param name="denominator">Denominator from the fraction</param>
		/// <returns>Returns array containing sign, numerator and denominator.
		/// Sign at index 0, numerator at index 1, denominator at index 2.</returns>
		private static double[] fractionToDoubleArray(double sign, double numerator, double denominator) {
			double[] fraction = new double[3];
			fraction[0] = sign;
			fraction[1] = numerator;
			fraction[2] = denominator;
			return fraction;
		}
		/// <summary>Creates array representing mixed fraction (sign, whole number, numerator and denominator).</summary>
		/// <param name="sign">Sign of the number represented by fraction</param>
		/// <param name="whole">Whole number</param>
		/// <param name="numerator">Numerator from the fraction</param>
		/// <param name="denominator">Denominator from the fraction</param>
		/// <returns>Returns array containing whole number, numerator and denominator.
		/// Sign at index 0, whole number at index 1, numerator at index 2, denominator at index 3.</returns>
		private static double[] mixedFractionToDoubleArray(double sign, double whole, double numerator, double denominator) {
			double[] mixedFraction = new double[4];
			mixedFraction[0] = sign;
			mixedFraction[1] = whole;
			mixedFraction[2] = numerator;
			mixedFraction[3] = denominator;
			return mixedFraction;
		}
		/// <summary>Converts double value to its fraction representation.</summary>
		/// <param name="value">Value to be converted</param>
		/// <returns>Array representing fraction. Sign at index 0,
		/// numerator at index 1, denominator at index 2.
		/// If conversion is not possible then Double.NaN is
		/// assigned to all the fields.</returns>
		public static double[] toFraction(double value) {
			return toFractionWithCancel(value, 0);
		}
		/// <summary>Converts double value to its fraction representation.
		///
		/// <para>Cancellation is cooperative at the existing checks only. ID 0 uses global
		/// cancellation; positive IDs combine the global signal with the domain signal.
		/// This method does not clear either signal. Cached values and fast returns
		/// may complete normally despite a pending signal. Separate IDs do not make
		/// a shared mutable expression graph safe for concurrent calculations.
		/// Array parameters are fixed arrays, not token-bearing varargs.
		/// At this method's existing cancellation checks it breaks the current loop and continues the existing method flow.
		/// </para><para>There is no uniform cancellation result across the WithCancel family.
		/// The existing returns of this method remain in effect; a caller using a
		/// sentinel may throw an exception. Querying the signal does not establish
		/// whether this particular call observed cancellation.</para></summary>
		/// <param name="value">Value to be converted</param>
		/// <returns>Array representing fraction. Sign at index 0,
		/// numerator at index 1, denominator at index 2.
		/// If conversion is not possible then Double.NaN is
		/// assigned to all the fields.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double[] toFractionWithCancel(double value, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(value)) return fractionToDoubleArray(Double.NaN, Double.NaN, Double.NaN);
			if (Double.IsInfinity(value)) return fractionToDoubleArray(Double.NaN, Double.NaN, Double.NaN);
			if (value == 0) return fractionToDoubleArray(0, 0, 1);
			double sign = 1;
			if (value < 0) {
				value = -value;
				sign = -1;
			}
			double valueRound0 = MathFunctions.roundHalfUpWithCancel(value, 0, cancelId);
			double valueInt = Math.Floor(value);
			double valueIntNumOfDigits = NumberTheory.numberOfDigits(valueInt);
			double multiplier = 1;
			for (int place = 1; place < valueIntNumOfDigits-1; place++)
				multiplier = Math.Floor(multiplier * 10);
			double ERROR = BinaryRelations.DEFAULT_COMPARISON_EPSILON * multiplier;
			/*
			 * If already integer
			 */
			if (value >= 1) {
				if (Math.Abs(value - valueRound0) <= ERROR)
					return fractionToDoubleArray(sign, valueInt, 1);
			}
			int ulpPosition = MathFunctions.ulpDecimalDigitsBefore(value);
			/*
			 * If ulp position shows no place for decimals
			 */
			if (ulpPosition <= 0) return
				   fractionToDoubleArray(sign, valueInt, 1);
			/*
			 * Initial search
			 */
			double numerator;
			double denominator;
			double gcd;
			double valueDecimal = value - valueInt;
			double fracDecimal;
			double n = 0;
			double quotient;
			double quotientRound0;
			while (n <= TO_FRACTION_INIT_SEARCH_SIZE) {
				if (mXparser.isCalculationCancelled(cancelId)) break;
				n++;
				quotient = n / valueDecimal;
				quotientRound0 = MathFunctions.roundHalfUpWithCancel(quotient, 0, cancelId);
				fracDecimal = n / quotientRound0;
				if ( ( Math.Abs(quotient - quotientRound0) <= ERROR) || ( Math.Abs(fracDecimal - valueDecimal) <= ERROR) ) {
					numerator = n;
					denominator = quotientRound0;
					gcd = NumberTheory.gcdWithCancel(numerator, denominator, cancelId);
					numerator = Math.Floor(numerator / gcd);
					denominator = Math.Floor(denominator / gcd);
					return fractionToDoubleArray(sign, Math.Floor(valueInt * denominator + numerator), denominator);
				}
			}
			/*
			 * Second step based o GCD if initial search was not successful
			 */
			double valueRound = MathFunctions.roundHalfUpWithCancel(value, ulpPosition, cancelId);
			multiplier = 1;
			for (int place = 1; place < ulpPosition; place++)
				multiplier = Math.Floor(multiplier * 10);
			double initNumerator = Math.Floor(valueRound * multiplier);
			double initDenominator = multiplier;
			gcd = NumberTheory.gcdWithCancel(initNumerator, initDenominator, cancelId);
			numerator = Math.Floor(initNumerator / gcd);
			denominator = Math.Floor(initDenominator / gcd);
			double finalQuotient;
			double a, b;
			if (denominator > numerator) {
				a = denominator;
				b = numerator;
			}
			else {
				a = numerator;
				b = denominator;
			}
			finalQuotient = a / b;
			int finalQuotientUlpPos = MathFunctions.ulpDecimalDigitsBefore(finalQuotient);
			if (finalQuotientUlpPos > 0)
				finalQuotient = MathFunctions.roundHalfUpWithCancel(finalQuotient, finalQuotientUlpPos - 1, cancelId);
			double finalQuotientFloor = Math.Floor(finalQuotient);
			if (Math.Abs(finalQuotient - finalQuotientFloor) <= ERROR) {
				numerator = Math.Floor(numerator / b);
				denominator = Math.Floor(denominator / b);
			}
			return fractionToDoubleArray(sign, numerator, denominator);
		}
		/// <summary>Converts double value to its mixed fraction representation.</summary>
		/// <param name="value">Value to be converted</param>
		/// <returns>Array representing fraction.
		/// Sign at index 0, whole number at index 1,
		/// numerator at index 2, denominator at index 3.
		/// If conversion is not possible then Double.NaN is
		/// assigned to both numerator and denominator.</returns>
		public static double[] toMixedFraction(double value) {
			double[] fraction = toFraction(value);
			double sign = fraction[0];
			double numerator = fraction[1];
			double denominator = fraction[2];
			if (Double.IsNaN(numerator))
				return mixedFractionToDoubleArray(Double.NaN, Double.NaN, Double.NaN, Double.NaN);
			if (Double.IsNaN(denominator))
				return mixedFractionToDoubleArray(Double.NaN, Double.NaN, Double.NaN, Double.NaN);
			if (numerator < denominator)
				return mixedFractionToDoubleArray(sign, 0, numerator, denominator);
			double whole = Math.Floor(numerator / denominator);
			numerator = Math.Floor(numerator - whole * denominator);
			return mixedFractionToDoubleArray(sign, whole, numerator, denominator);
		}
		/// <summary>Converts array representing fraction to fraction string representation.</summary>
		/// <param name="fraction">Array representing fraction (including mix fractions)</param>
		/// <returns>String representation of fraction.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toMixedFraction(double)"/>
		public static String fractionToString(double[] fraction) {
			bool mixedFraction = false;
			if ((fraction.Length != 3) && (fraction.Length != 4))
				return ConstantValue.NAN_STR;
			int signIdx = 0;
			int wholeIdx = 1;
			int numeratorIdx;
			int denominatorIdx;
			if (fraction.Length == 4) {
				mixedFraction = true;
				numeratorIdx = 2;
				denominatorIdx = 3;
			}
			else {
				numeratorIdx = 1;
				denominatorIdx = 2;
			}
			if (Double.IsNaN(fraction[0])) return ConstantValue.NAN_STR;
			if (Double.IsNaN(fraction[1])) return ConstantValue.NAN_STR;
			if (Double.IsNaN(fraction[2])) return ConstantValue.NAN_STR;
			if (mixedFraction)
				if (Double.IsNaN(fraction[3])) return ConstantValue.NAN_STR;
			double sign = fraction[signIdx];
			double numerator = fraction[numeratorIdx];
			double denominator = fraction[denominatorIdx];
			String numeratorStr = String.Format("{0:0}", numerator);
			String denominatorStr = String.Format("{0:0}", denominator);
			if (!mixedFraction) {
				if (numerator == 0) return "0";
				if (denominator == 1) {
					if (sign >= 0)
						return numeratorStr;
					else
						return "-" + numeratorStr;
				}
				else {
					if (sign >= 0)
						return numeratorStr + "/" + denominatorStr;
					else
						return "-" + numeratorStr + "/" + denominatorStr;
				}
			}
			else {
				double whole = fraction[wholeIdx];
				String wholeStr = String.Format("{0:0}", whole);
				if (numerator == 0) {
					if (whole == 0)
						return "0";
					else {
						if (sign >= 0)
							return wholeStr;
						else
							return "-" + wholeStr;
					}
				}
				else {
					if (whole == 0) {
						if (sign >= 0)
							return numeratorStr + "/" + denominatorStr;
						else
							return "-" + numeratorStr + "/" + denominatorStr;
					}
					else {
						if (sign >= 0)
							return wholeStr + "+" + numeratorStr + "/" + denominatorStr;
						else
							return "-" + wholeStr + "-" + numeratorStr + "/" + denominatorStr;
					}
				}
			}
		}
		/// <summary>Converts number to its fraction string representation.</summary>
		/// <param name="value">Given number</param>
		/// <returns>String representation of fraction.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toFraction(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.fractionToString(double[])"/>
		public static String toFractionString(double value) {
			return fractionToString(toFraction(value));
		}
		/// <summary>Converts number to its mixed fraction string representation.</summary>
		/// <param name="value">Given number</param>
		/// <returns>String representation of fraction.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.toMixedFraction(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.NumberTheory.fractionToString(double[])"/>
		public static String toMixedFractionString(double value) {
			return fractionToString(toMixedFraction(value));
		}
	}
}
