/*
 * @(#)NumberTheory.java        6.2.0    2026-12-04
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
package org.mariuszgromada.math.mxparser.mathcollection;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

import org.mariuszgromada.math.mxparser.Argument;
import org.mariuszgromada.math.mxparser.EvaluationContext;
import org.mariuszgromada.math.mxparser.Expression;
import org.mariuszgromada.math.mxparser.mXparser;
import org.mariuszgromada.math.mxparser.parsertokens.ConstantValue;

/**
 * NumberTheory - summation / products etc...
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
 * @version        6.2.0
 */
public final class NumberTheory {
	private static final int MAX_UNARY_DIGITS = 1_000_000;
	/** Default initial search size for converting a number to a fraction. */
	public static final long DEFAULT_TO_FRACTION_INIT_SEARCH_SIZE = 10000;
	/**
	 * Initial search size 1 ... n for the toFraction method
	 * @see NumberTheory#toFraction(double)
	 */
	private static long TO_FRACTION_INIT_SEARCH_SIZE = DEFAULT_TO_FRACTION_INIT_SEARCH_SIZE;
	/**
	 * Sets initial search size for the toFraction method
	 *
	 * @param n initial search size, has to be non-zero positive.
	 * @see NumberTheory#toFraction(double)
	 */
	public static void setToFractionInitSearchSize(long n) {
		if (n >= 0) TO_FRACTION_INIT_SEARCH_SIZE = n;
	}
	/**
	 * Gets initial search size used by the toFraction method
	 *
	 * @return initial search size used by the toFraction method
	 * @see NumberTheory#toFraction(double)
	 */
	public static long getToFractionInitSearchSize() {
		return TO_FRACTION_INIT_SEARCH_SIZE;
	}
	/**
	 * Minimum function.
	 *
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 *
	 * @return     if a,b &lt;&gt; Double.NaN returns Math.min(a, b),
	 *             otherwise returns Double.NaN.
	 */
	public static double min(double a, double b) {
		if (Double.isNaN(a) || Double.isNaN(b))
			return Double.NaN;
		return Math.min(a, b);
	}
	/**
	 * Minimum function.
	 *
	 * @param      numbers             the a function parameter
	 *
	 * @return     if each number form numbers &lt;&gt; Double.NaN returns the smallest number,
	 *             otherwise returns Double.NaN.
	 */
	public static double min(double... numbers) {
		return minWithCancel(numbers, 0);
	}

	/**
	 * Minimum function.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the a function parameter
	 *
	 * @return     if each number form numbers &lt;&gt; Double.NaN returns the smallest number,
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see min(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double minWithCancel(double[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return Double.NaN;
		if (numbers.length == 0) return Double.NaN;
		double min = Double.POSITIVE_INFINITY;
		for (double number : numbers) {
			if (Double.isNaN(number))
				return Double.NaN;
			if (number < min)
				min = number;
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
		}
		return min;
	}
	/**
	 * Arg-Min function.
	 *
	 * @param      numbers             the a function parameter
	 *
	 * @return     Returns the index of the first smallest number,
	 *             otherwise returns Double.NaN.
	 */
	public static double argmin(double... numbers) {
		return argminWithCancel(numbers, 0);
	}

	/**
	 * Arg-Min function.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the a function parameter
	 *
	 * @return     Returns the index of the first smallest number,
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see argmin(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double argminWithCancel(double[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return Double.NaN;
		if (numbers.length == 0) return Double.NaN;
		double min = Double.POSITIVE_INFINITY;
		double minIndex = -1;
		for (int i = 0; i < numbers.length; i++) {
			double number = numbers[i];
			if (Double.isNaN(number))
				return Double.NaN;
			if (BinaryRelations.lt(number, min) == BooleanAlgebra.TRUE) {
				min = number;
				minIndex = i;
			}
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
		}
		return minIndex + 1;
	}
	/**
	 * Maximum function.
	 *
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 *
	 * @return     if a,b &lt;&gt; Double.NaN returns Math.max(a, b),
	 *             otherwise returns Double.NaN.
	 */
	public static double max(double a, double b) {
		if (Double.isNaN(a) || Double.isNaN(b))
			return Double.NaN;
		return Math.max(a, b);
	}
	/**
	 * Maximum function.
	 *
	 * @param      numbers             the a function parameter
	 *
	 * @return     if each number form numbers &lt;&gt; Double.NaN returns the highest number,
	 *             otherwise returns Double.NaN.
	 */
	public static double max(double... numbers) {
		return maxWithCancel(numbers, 0);
	}

	/**
	 * Maximum function.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the a function parameter
	 *
	 * @return     if each number form numbers &lt;&gt; Double.NaN returns the highest number,
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see max(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double maxWithCancel(double[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return Double.NaN;
		if (numbers.length == 0) return Double.NaN;
		double max = Double.NEGATIVE_INFINITY;
		for (double number : numbers) {
			if (Double.isNaN(number))
				return Double.NaN;
			if (number > max)
				max = number;
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
		}
		return max;
	}
	/**
	 * Arg-Max function.
	 *
	 * @param      numbers             the a function parameter
	 *
	 * @return     Returns the index of the first biggest number,
	 *             otherwise returns Double.NaN.
	 */
	public static double argmax(double... numbers) {
		return argmaxWithCancel(numbers, 0);
	}

	/**
	 * Arg-Max function.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the a function parameter
	 *
	 * @return     Returns the index of the first biggest number,
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see argmax(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double argmaxWithCancel(double[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return Double.NaN;
		if (numbers.length == 0) return Double.NaN;
		double max = Double.NEGATIVE_INFINITY;
		double maxIndex = -1;
		for (int i = 0; i < numbers.length; i++) {
			double number = numbers[i];
			if (Double.isNaN(number))
				return Double.NaN;
			if (BinaryRelations.gt(number, max) == BooleanAlgebra.TRUE) {
				max = number;
				maxIndex = i;
			}
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
		}
		return maxIndex + 1;
	}
	/**
	 * Sorts the range in place, carrying the original ordering when requested.
	 * @param array         Array to be sorted
	 * @param initOrder     Array to be swapped together with sorted array
	 * @param leftIndex     Starting left index.
	 * @param rightIndex    Starting right index.
	 */
	private static void sortAscWithCancel(double[] array, int[] initOrder, int leftIndex, int rightIndex, int cancelId) {
		int depthLimit = 2 * (31 - Integer.numberOfLeadingZeros(rightIndex - leftIndex + 1));
		int depth = depthLimit;
		int[] pending = null;
		int pendingCount = 0;
		for (;;) {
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

	private static boolean siftSortHeapWithCancel(double[] array, int[] initOrder, int offset, int root, int size, int cancelId) {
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
	/**
	 * Array sort - ascending - quick sort algorithm.
	 * @param array  Array to be sorted
	 * @return       Sorts array and additionally returns
	 *               initial ordering swapped according to sort order.
	 */
	public static int[] sortAsc(double[] array) {
		return sortAscWithCancel(array, 0);
	}

	/**
	 * Array sort - ascending - quick sort algorithm.
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns the partially initialized ordering array.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param array  Array to be sorted
	 * @return       Sorts array and additionally returns
	 *               initial ordering swapped according to sort order.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see sortAsc(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static int[] sortAscWithCancel(double[] array, int cancelId) {
		return sortAscWithCancel(array, cancelId, true);
	}

	static void sortValuesAscWithCancel(double[] array, int cancelId) {
		sortAscWithCancel(array, cancelId, false);
	}

	private static int[] sortAscWithCancel(double[] array, int cancelId, boolean trackOrder) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (array == null) return null;
		int[] initOrder = trackOrder ? new int[array.length] : null;
		// Preserve the cancellation checks before the first array mutation.
		for (int i = 0; i < array.length; i++) {
			if (initOrder != null)
				initOrder[i] = i;
			if (mXparser.isCalculationCancelled(cancelId)) return initOrder;
		}
		if (array.length < 2) return initOrder;
		sortAscWithCancel(array, initOrder, 0, array.length-1, cancelId);
		return initOrder;
	}
	/**
	 * Returns list of distinct values found in a given array.
	 * @param array The array
	 * @param returnOrderByDescFreqAndAscOrigPos Indicator whether to apply final ordering based
	 *                                           on descending value frequency and ascending initial position.
	 * @return List of values in the form of: first index - value index, second index: 0 - value, 1 - value count,
	 *                                        2 - minimal value position in original array
	 */
	public static double[][] getDistValues(double[] array, boolean returnOrderByDescFreqAndAscOrigPos) {
		return getDistValuesWithCancel(array, returnOrderByDescFreqAndAscOrigPos, 0);
	}

	/**
	 * Returns list of distinct values found in a given array.
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it breaks the current loop and continues the existing method flow.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param array The array
	 * @param returnOrderByDescFreqAndAscOrigPos Indicator whether to apply final ordering based
	 *                                           on descending value frequency and ascending initial position.
	 * @return List of values in the form of: first index - value index, second index: 0 - value, 1 - value count,
	 *                                        2 - minimal value position in original array
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see getDistValues(double[],boolean)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double[][] getDistValuesWithCancel(double[] array, boolean returnOrderByDescFreqAndAscOrigPos, int cancelId) {
		return getDistValuesWithCancel(array, returnOrderByDescFreqAndAscOrigPos, false, cancelId);
	}

	static double getModeWithCancel(double[] array, int cancelId) {
		double[][] values = getDistValuesWithCancel(array, true, true, cancelId);
		return values == null || values.length == 0 ? Double.NaN : values[0][0];
	}

	private static double[][] getDistValuesWithCancel(double[] array, boolean returnOrderByDescFreqAndAscOrigPos,
			boolean firstGroupOnly, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (array == null) return null;
		/*
		 * double[n][3] is returned
		 * double[i][value]         - unique value
		 * double[i][count]         - number of appearance in data
		 * double[i][initPosFirst]  - initial first position in data
		 */
		final int value = 0;
		final int count = 1;
		final int initPosFirst = 2;
		if (array.length > Integer.MAX_VALUE / 3) return new double[0][3];
		double[][] distVal = new double[array.length][3];
		if (array.length == 0) return distVal;
		if (array.length == 1) {
			distVal[0][value] = array[0];
			distVal[0][count] = 1;
			distVal[0][initPosFirst] = 0;
			return distVal;
		}
		/*
		 * Sort ascending by value
		 */
		int[] initPos = sortAscWithCancel(array, cancelId);
		int unqCnt = collectDistinctGroups(array, initPos, distVal, cancelId);
		double[][] distValFinal = new double[unqCnt][3];
		double maxBase = 0;
		int copied = 0;
		for (; copied < unqCnt; copied++) {
			if (mXparser.isCalculationCancelled(cancelId)) break;
			distValFinal[copied][value] = distVal[copied][value];
			distValFinal[copied][count] = distVal[copied][count];
			distValFinal[copied][initPosFirst] = distVal[copied][initPosFirst];
			if (distVal[copied][count] > maxBase) maxBase = distVal[copied][count];
			if (distVal[copied][initPosFirst] > maxBase) maxBase = distVal[copied][initPosFirst];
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
			key[keyed] = (maxBase - distVal[keyed][count] - 1) * maxBase + distVal[keyed][initPosFirst];
		}
		// Bounded, distinct integer keys are strictly ordered even with a small epsilon.
		if (firstGroupOnly && unqCnt > 0 && copied == unqCnt && keyed == unqCnt
				&& array.length <= (1 << 20)
				&& (BinaryRelations.checkIfExactMode() || BinaryRelations.getEpsilon() <= 0.25)) {
			int firstGroup = 0;
			int searched = 1;
			for (; searched < unqCnt; searched++) {
				if (mXparser.isCalculationCancelled(cancelId)) break;
				if (key[searched] < key[firstGroup]) firstGroup = searched;
			}
			if (searched == unqCnt && !mXparser.isCalculationCancelled(cancelId)) {
				distValFinal[0][value] = distVal[firstGroup][value];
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
			distValFinal[i][value] = distVal[ keyInitOrder[i] ][value];
			distValFinal[i][count] = distVal[ keyInitOrder[i] ][count];
			distValFinal[i][initPosFirst] = distVal[ keyInitOrder[i] ][initPosFirst];
		}
		return distValFinal;
	}

	private static int collectDistinctGroups(double[] array, int[] initPos, double[][] distVal, int cancelId) {
		final int value = 0;
		final int count = 1;
		final int initPosFirst = 2;
		boolean storeGroups = distVal != null;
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
		for (int i = 1; i < array.length; i++) {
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
			if ( ( BinaryRelations.eq(unqValue, array[i]) == BooleanAlgebra.FALSE ) && (i < array.length-1) ) {
				/* if new value found and not end of the list */
				/*
				 * Store analyzed value
				 */
				if (storeGroups) {
					distVal[unqCnt][value] = unqValue;
					distVal[unqCnt][count] = unqValCnt;
					distVal[unqCnt][initPosFirst] = unqValMinPos;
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
			} else if ( ( BinaryRelations.eq(unqValue, array[i]) == BooleanAlgebra.FALSE ) && (i == array.length-1) ) {
				/* if new value found and end of the list */
				/*
				 * Store analyzed value
				 */
				if (storeGroups) {
					distVal[unqCnt][value] = unqValue;
					distVal[unqCnt][count] = unqValCnt;
					distVal[unqCnt][initPosFirst] = unqValMinPos;
				}
				/*
				 * Increase unique values counter
				 */
				unqCnt++;
				/*
				 * Store last value
				 */
				if (storeGroups) {
					distVal[unqCnt][value] = array[i];
					distVal[unqCnt][count] = 1;
					distVal[unqCnt][initPosFirst] = initPos[i];
				}
				/*
				 * Increase unique values counter
				 */
				unqCnt++;
			} else if (i == array.length-1) {
				/* if no new vale and end of the list */
				/*
				 * Store analyzed value
				 */
				if (storeGroups) {
					distVal[unqCnt][value] = unqValue;
					distVal[unqCnt][count] = unqValCnt;
					distVal[unqCnt][initPosFirst] = unqValMinPos;
				}
				/*
				 * Increase unique values counter
				 */
				unqCnt++;
			}
		}
		return unqCnt;
	}
	/**
	 * Returns number of unique values found the list of numbers
	 * @param numbers    The list of numbers
	 * @return           Number of unique values. If list is null or any Double.NaN
	 *                   is found then Double.NaN is returned.
	 */
	public static double numberOfDistValues(double... numbers) {
		return numberOfDistValuesWithCancel(numbers, 0);
	}

	/**
	 * Returns number of unique values found the list of numbers
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param numbers    The list of numbers
	 * @return           Number of unique values. If list is null or any Double.NaN
	 *                   is found then Double.NaN is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see numberOfDistValues(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double numberOfDistValuesWithCancel(double[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return Double.NaN;
		if (numbers.length == 0) return 0;
		for (double v : numbers) {
			if (Double.isNaN(v)) return Double.NaN;
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
		}
		if (numbers.length == 1) return 1;
		if (numbers.length > Integer.MAX_VALUE / 3) return 0;
		int[] initPos = sortAscWithCancel(numbers, cancelId);
		return collectDistinctGroups(numbers, initPos, null, cancelId);
	}
	/**
	 * Greatest common divisor (GCD)
	 *
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 * @return     GCD(a,b)
	 */
	public static long gcd(long a, long b) {
		return gcdWithCancel(a, b, 0);
	}

	/**
	 * Greatest common divisor (GCD)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns 0L (the defined Java NaN-to-long conversion).
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 * @return     GCD(a,b)
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see gcd(long,long)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static long gcdWithCancel(long a, long b, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (a == 0 && b == 0) return -1;
		// The negative domain can represent the magnitude of Long.MIN_VALUE.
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
		return a == Long.MIN_VALUE ? Long.MIN_VALUE : -a;
	}
	/**
	 * Greatest common divisor (GCD)
	 *
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 *
	 * @return     if a, b &lt;&gt; Double.NaN returns gcd( (int)Math.round(a),(int)Math.round(b) ),
	 *             otherwise returns Double.NaN.
	 */
	public static double gcd(double a, double b) {
		return gcdWithCancel(a, b, 0);
	}

	/**
	 * Greatest common divisor (GCD)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 *
	 * @return     if a, b &lt;&gt; Double.NaN returns gcd( (int)Math.round(a),(int)Math.round(b) ),
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see gcd(double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double gcdWithCancel(double a, double b, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (Double.isNaN(a) || Double.isNaN(b))
			return Double.NaN;
		if (a < 0) a = -a;
		if (b < 0) b = -b;
		a = MathFunctions.floor( MathFunctions.abs(a) );
		b = MathFunctions.floor( MathFunctions.abs(b) );
		if ( (a == 0) && (b != 0) ) return b;
		if ( (a != 0) && (b == 0) ) return a;
		if (a == 0) return Double.NaN;
		if (b == 0) return Double.NaN;
		if (a == b) return a;
		while (b != 0.0) {
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			double remainder = a % b;
			a = b;
			b = remainder;
			if (Double.isNaN(b)) return Double.NaN;
		}
		return a;
	}
	/**
	 * Greatest common divisor (GCD)
	 *
	 * @param      numbers             the numbers
	 *
	 * @return     GCD(a_1,...,a_n) a_1,...,a_n in numbers
	 */
	public static long gcd(long... numbers) {
		return gcdWithCancel(numbers, 0);
	}

	/**
	 * Greatest common divisor (GCD)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns 0L (the defined Java NaN-to-long conversion).
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the numbers
	 *
	 * @return     GCD(a_1,...,a_n) a_1,...,a_n in numbers
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see gcd(long[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static long gcdWithCancel(long[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return -1;
		if (numbers.length == 0) return -1;
		if (numbers.length == 1)
			if (numbers[0] >= 0) return numbers[0];
			else return -numbers[0];
		if (numbers.length == 2)
			return gcdWithCancel( numbers[0], numbers[1] , cancelId);
		for (int i = 1; i < numbers.length; i++) {
			if (mXparser.isCalculationCancelled(cancelId)) return (long)Double.NaN;
			numbers[i] = gcdWithCancel( numbers[i-1], numbers[i] , cancelId);
		}

		return numbers[numbers.length-1];
	}
	/**
	 * Greatest common divisor (GCD)
	 *
	 * @param      numbers             the numbers
	 *
	 * @return     if each number form numbers &lt;&gt; Double.NaN returns
	 *             GCD(a_1,...,a_n) a_1,...,a_n in numbers,
	 *             otherwise returns Double.NaN.
	 */
	public static double gcd(double... numbers) {
		return gcdWithCancel(numbers, 0);
	}

	/**
	 * Greatest common divisor (GCD)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the numbers
	 *
	 * @return     if each number form numbers &lt;&gt; Double.NaN returns
	 *             GCD(a_1,...,a_n) a_1,...,a_n in numbers,
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see gcd(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double gcdWithCancel(double[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return Double.NaN;
		if (numbers.length == 0) return Double.NaN;
		if (numbers.length == 1)
			return MathFunctions.floor( MathFunctions.abs( numbers[0] ) );
		if (numbers.length == 2)
			return gcdWithCancel( numbers[0], numbers[1] , cancelId);
		for (int i = 1; i < numbers.length; i++) {
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			numbers[i] = gcdWithCancel( numbers[i-1], numbers[i] , cancelId);
		}
		return numbers[numbers.length-1];
	}
	/**
	 * Latest common multiply (LCM)
	 *
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 *
	 * @return     LCM(a,b)
	 */
	public static long lcm(long a, long b) {
		return lcmWithCancel(a, b, 0);
	}

	/**
	 * Latest common multiply (LCM)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 *
	 * @return     LCM(a,b)
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @throws ArithmeticException if a cancelled gcd supplies a zero divisor
	 * @since 6.2.0
	 * @see lcm(long,long)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static long lcmWithCancel(long a, long b, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if ( (a == 0) || (b == 0) )
			return 0;
		// Every nonzero multiple of this magnitude is outside the positive long range.
		if (a == Long.MIN_VALUE || b == Long.MIN_VALUE) return Long.MIN_VALUE;
		a = Math.abs(a);
		b = Math.abs(b);
		return (a / gcdWithCancel(a, b, cancelId)) * b;
	}
	/**
	 * Latest common multiply (LCM)
	 *
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 *
	 * @return     if a, b &lt;&gt; Double.NaN returns lcm( (int)Math.round(a), (int)Math.round(b) ),
	 *             otherwise returns Double.NaN.
	 */
	public static double lcm(double a, double b) {
		return lcmWithCancel(a, b, 0);
	}

	/**
	 * Latest common multiply (LCM)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      a                   the a function parameter
	 * @param      b                   the b function parameter
	 *
	 * @return     if a, b &lt;&gt; Double.NaN returns lcm( (int)Math.round(a), (int)Math.round(b) ),
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see lcm(double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double lcmWithCancel(double a, double b, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (Double.isNaN(a) || Double.isNaN(b))
			return Double.NaN;
		a = MathFunctions.floor( MathFunctions.abs(a) );
		b = MathFunctions.floor( MathFunctions.abs(b) );
		return (a*b) / gcdWithCancel(a, b, cancelId);
	}
	/**
	 * Latest common multiply (LCM)
	 *
	 * @param      numbers             the numbers
	 *
	 * @return     LCM(a_1,...,a_n) a_1,...,a_n in numbers
	 */
	public static long lcm(long... numbers) {
		return lcmWithCancel(numbers, 0);
	}

	/**
	 * Latest common multiply (LCM)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns 0L (the defined Java NaN-to-long conversion).
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the numbers
	 *
	 * @return     LCM(a_1,...,a_n) a_1,...,a_n in numbers
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @throws ArithmeticException if a cancelled gcd supplies a zero divisor
	 * @since 6.2.0
	 * @see lcm(long[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static long lcmWithCancel(long[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return -1;
		if (numbers.length == 0) return -1;
		if (numbers.length == 1)
			if (numbers[0] >= 0) return numbers[0];
			else return -numbers[0];
		if (numbers.length == 2)
			return lcmWithCancel( numbers[0], numbers[1] , cancelId);
		for (int i = 1; i < numbers.length; i++) {
			if (mXparser.isCalculationCancelled(cancelId)) return (long)Double.NaN;
			numbers[i] = lcmWithCancel( numbers[i-1], numbers[i] , cancelId);
		}
		return numbers[numbers.length-1];
	}
	/**
	 * Latest common multiply (LCM)
	 *
	 * @param      numbers             the numbers
	 *
	 * @return     if each number form numbers &lt;&gt; Double.NaN returns
	 *             LCM(a_1,...,a_n) a_1,...,a_n in numbers,
	 *             otherwise returns Double.NaN.
	 */
	public static double lcm(double... numbers) {
		return lcmWithCancel(numbers, 0);
	}

	/**
	 * Latest common multiply (LCM)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the numbers
	 *
	 * @return     if each number form numbers &lt;&gt; Double.NaN returns
	 *             LCM(a_1,...,a_n) a_1,...,a_n in numbers,
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see lcm(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double lcmWithCancel(double[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return Double.NaN;
		if (numbers.length == 0) return Double.NaN;
		if (numbers.length == 1)
			return MathFunctions.floor( MathFunctions.abs( numbers[0] ) );
		if (numbers.length == 2)
			return lcmWithCancel( numbers[0], numbers[1] , cancelId);
		for (int i = 1; i < numbers.length; i++) {
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			numbers[i] = lcmWithCancel( numbers[i-1], numbers[i] , cancelId);
		}
		return numbers[numbers.length-1];
	}
	/**
	 * Adding numbers.
	 *
	 * @param      numbers             the numbers
	 *
	 * @return     if each number from numbers &lt;&gt; Double.NaN returns
	 *             sum(a_1,...,a_n) a_1,...,a_n in numbers,
	 *             otherwise returns Double.NaN.
	 */
	public static double sum(double... numbers) {
		return sumWithCancel(numbers, 0);
	}

	/**
	 * Adding numbers.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the numbers
	 *
	 * @return     if each number from numbers &lt;&gt; Double.NaN returns
	 *             sum(a_1,...,a_n) a_1,...,a_n in numbers,
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see sum(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double sumWithCancel(double[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return Double.NaN;
		if (numbers.length == 0) return Double.NaN;
		if (numbers.length == 1) return numbers[0];
		if (mXparser.checkIfCanonicalRounding()) {
			BigDecimal dsum = BigDecimal.ZERO;
			for (double xi : numbers) {
				if ( Double.isNaN(xi) ) return Double.NaN;
				if ( Double.isInfinite(xi)) return Double.NaN;
				dsum = dsum.add(BigDecimal.valueOf(xi));
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return dsum.doubleValue();
		} else {
			double sum = 0;
			for (double xi : numbers) {
				if ( Double.isNaN(xi) ) return Double.NaN;
				if ( Double.isInfinite(xi)) return Double.NaN;
				sum += xi;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return sum;
		}
	}
	/**
	 * Numbers multiplication.
	 *
	 * @param      numbers             the numbers
	 *
	 * @return     if each number from numbers &lt;&gt; Double.NaN returns
	 *             prod(a_1,...,a_n) a_1,...,a_n in numbers,
	 *             otherwise returns Double.NaN.
	 */
	public static double prod(double... numbers) {
		return prodWithCancel(numbers, 0);
	}

	/**
	 * Numbers multiplication.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      numbers             the numbers
	 *
	 * @return     if each number from numbers &lt;&gt; Double.NaN returns
	 *             prod(a_1,...,a_n) a_1,...,a_n in numbers,
	 *             otherwise returns Double.NaN.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see prod(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double prodWithCancel(double[] numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numbers == null) return Double.NaN;
		if (numbers.length == 0) return Double.NaN;
		if (numbers.length == 1) return numbers[0];
		if (mXparser.checkIfCanonicalRounding()) {
			BigDecimal dprod = BigDecimal.ONE;
			DecimalProduct grouped = numbers.length >= DecimalProduct.MIN_GROUPED_FACTORS
					? new DecimalProduct(dprod) : null;
			for (double xi : numbers) {
				if ( Double.isNaN(xi) ) return Double.NaN;
				if ( Double.isInfinite(xi)) return Double.NaN;
				BigDecimal factor = BigDecimal.valueOf(xi);
				if (grouped == null) dprod = dprod.multiply(factor);
				else if (!grouped.multiply(factor)) return Double.NaN;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return grouped == null ? dprod.doubleValue() : grouped.doubleValue();
		} else {
			double prod = 1;
			for (double xi : numbers) {
				if ( Double.isNaN(xi) ) return Double.NaN;
				if ( Double.isInfinite(xi)) return Double.NaN;
				prod *= xi;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return prod;
		}
	}

	/**
	 * Prime test
	 *
	 * @param n           The number to be tested.
	 *
	 * @return true if number is prime, otherwise false
	 */
	public static boolean primeTest(long n) {
		return primeTestWithCancel(n, 0);
	}

	/**
	 * Prime test
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns false.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param n           The number to be tested.
	 *
	 * @return true if number is prime, otherwise false
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see primeTest(long)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static boolean primeTestWithCancel(long n, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		return primeTestCoreWithCancel(n, cancelId, null, false) > 0;
	}
	private static final int NUMBER_THEORY_WORK_BLOCK = 64;

	private static int primeTestCoreWithCancel(long n, int cancelId, EvaluationContext work, boolean allowStandaloneWorkLimit) {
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
		long top = (long)Math.sqrt(n);
		/*
		 * Supporting variable indicating odd end of primes cache
		 */
		long primesCacheOddEnd = 3;
		/*
		 * If prime cache exist
		 */
		PrimesCache cache = mXparser.primesCache;
		if (cache != null)
			if ( cache.cacheStatus == PrimesCache.CACHING_FINISHED ) {
					/*
					 * If prime cache is ready and number we are querying
					 * is in cache the cache answer will be returned
					 */
					if ( n <= cache.maxNumInCache )
						return cache.getPrimeFlag((int)n);
					else {
						/*
						 * If number is bigger than maximum stored in cache
						 * the we are querying each prime in cache
						 * and checking if it is a divisor of n
						 */
						long topCache = Math.min(top, cache.maxNumInCache);
						if (work == null && top >= 2 * NUMBER_THEORY_WORK_BLOCK)
							work = EvaluationContext.numericalWork(allowStandaloneWorkLimit);
						long nextWorkCheck = 3;
						long i;
						for (i = 3; i <= topCache; i+=2) {
							if (work != null && i == nextWorkCheck) {
								int block = work.reserveNumericalWorkBlock((int)Math.min(NUMBER_THEORY_WORK_BLOCK, (topCache - i) / 2 + 1));
								if (block == 0) return -1;
								nextWorkCheck += 2L * block;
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
		for (long i = primesCacheOddEnd; i <= top; i+=2) {
			if (work != null && i == nextWorkCheck) {
				int block = work.reserveNumericalWorkBlock((int)Math.min(NUMBER_THEORY_WORK_BLOCK, (top - i) / 2 + 1));
				if (block == 0) return -1;
				nextWorkCheck += 2L * block;
			}
			if (n % i == 0) return 0;
			if (mXparser.isCalculationCancelled(cancelId)) return 0;
		}
		return 1;
	}
	/**
	 * Prime test
	 *
	 * @param n        The number to be tested.
	 *
	 * @return true if number is prime, otherwise false
	 */
	public static double primeTest(double n) {
		return primeTestWithCancel(n, 0);
	}

	/**
	 * Prime test
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param n        The number to be tested.
	 *
	 * @return true if number is prime, otherwise false
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see primeTest(double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double primeTestWithCancel(double n, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if ( Double.isNaN(n) ) return Double.NaN;
		int result = primeTestCoreWithCancel((long)n, cancelId, null, true);
		return result < 0 ? Double.NaN : result;
	}
	/**
	 * Prime counting function
	 *
	 * @param n number
	 *
	 * @return Number of primes below or equal x
	 */
	public static long primeCount(long n) {
		return primeCountWithCancel(n, 0);
	}

	/**
	 * Prime counting function
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns 0L (the defined Java NaN-to-long conversion).
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param n number
	 *
	 * @return Number of primes below or equal x
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see primeCount(long)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static long primeCountWithCancel(long n, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		long result = primeCountCoreWithCancel(n, cancelId);
		return result < 0 ? (long)Double.NaN : result;
	}
	private static long primeCountCoreWithCancel(long n, int cancelId) {
		if (n <= 1) return 0;
		if (n == 2) return 1;
		EvaluationContext work = n > 16 ? EvaluationContext.numericalWork() : null;
		if (work != null && !work.tryConsumeNumericalWork(n - 2)) return -1;
		long numberOfPrimes = 1;
		for (long i = 3; ; i++) {
			if (mXparser.isCalculationCancelled(cancelId)) return (long)Double.NaN;
			int result = primeTestCoreWithCancel(i, cancelId, work, false);
			if (result < 0) return -1;
			if (result > 0) numberOfPrimes++;
			if (i == n) break;
		}
		return numberOfPrimes;
	}
	/**
	 * Prime counting function
	 *
	 * @param n number
	 *
	 * @return Number of primes below or equal x
	 */
	public static double primeCount(double n) {
		return primeCountWithCancel(n, 0);
	}

	/**
	 * Prime counting function
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param n number
	 *
	 * @return Number of primes below or equal x
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see primeCount(double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double primeCountWithCancel(double n, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		long result = primeCountCoreWithCancel((long)n, cancelId);
		return result < 0 ? Double.NaN : result;
	}
	private static final class DecimalProduct {
		private static final int BLOCK_SIZE = 32;
		private static final int MIN_GROUPED_FACTORS = 5000;
		// Bound the exact coefficient to approximately one million decimal digits.
		private static final int MAX_COEFFICIENT_BITS = 3_321_928;

		private BigDecimal product;
		private BigDecimal block;
		private int factors;
		private final EvaluationContext work = EvaluationContext.numericalWork();

		DecimalProduct(BigDecimal prefix) {
			product = prefix;
		}

		boolean multiply(BigDecimal factor) {
			if (product.signum() == 0) return true;
			block = block == null ? factor : block.multiply(factor);
			if (++factors == BLOCK_SIZE) {
				if (!canMultiplyBlock()) return false;
				product = product.multiply(block);
				block = null;
				factors = 0;
			}
			return true;
		}

		private boolean canMultiplyBlock() {
			long scale = (long)product.scale() + block.scale();
			if (scale < Integer.MIN_VALUE || scale > Integer.MAX_VALUE) return false;
			if (block.signum() == 0) return true;
			int productBits = product.unscaledValue().bitLength();
			int blockBits = block.unscaledValue().bitLength();
			if (productBits > MAX_COEFFICIENT_BITS - blockBits) return false;
			// Estimate multiplication work from the operand sizes in 32-bit words.
			return work.tryConsumeNumericalWork(((productBits + 32L) / 32) * ((blockBits + 32L) / 32));
		}

		double doubleValue() {
			if (block == null) return product.doubleValue();
			return canMultiplyBlock() ? product.multiply(block).doubleValue() : Double.NaN;
		}
	}

	private static final class CanonicalAccumulator {
		private static final double EXACT_INTEGER_LIMIT = 0x1.0p53;
		private double integerResult;
		private BigDecimal decimalResult;
		private DecimalProduct groupedProduct;
		private int decimalMultiplications;

		CanonicalAccumulator(double initialValue) {
			integerResult = initialValue;
		}

		private boolean acceptExactResult(double result) {
			// A mathematical result outside this range cannot round into its interior.
			if (result <= -EXACT_INTEGER_LIMIT || result >= EXACT_INTEGER_LIMIT) return false;
			integerResult = result;
			return true;
		}

		void add(double value) {
			if (decimalResult == null) {
				if (MathFunctions.isSmallCanonicalInteger(value) && acceptExactResult(integerResult + value)) return;
				decimalResult = BigDecimal.valueOf((long) integerResult);
			}
			decimalResult = decimalResult.add(BigDecimal.valueOf(value));
		}

		boolean multiply(double value, boolean groupProduct) {
			if (decimalResult == null) {
				if (MathFunctions.isSmallCanonicalInteger(value) && acceptExactResult(integerResult * value)) return true;
				decimalResult = BigDecimal.valueOf((long) integerResult);
			}
			BigDecimal factor = BigDecimal.valueOf(value);
			if (groupedProduct != null) return groupedProduct.multiply(factor);
			decimalResult = decimalResult.multiply(factor);
			if (groupProduct && ++decimalMultiplications == DecimalProduct.BLOCK_SIZE)
				groupedProduct = new DecimalProduct(decimalResult);
			return true;
		}

		double productValue() {
			return groupedProduct == null ? doubleValue() : groupedProduct.doubleValue();
		}

		double doubleValue() {
			if (decimalResult != null) return decimalResult.doubleValue();
			return integerResult == 0 ? 0 : integerResult;
		}
	}
	/**
	 * Summation operator (SIGMA FROM i = a, to b,  f(i) by delta
	 *
	 * @param      f                   the expression
	 * @param      index               the name of index argument
	 * @param      from                FROM index = form
	 * @param      to                  TO index = to
	 * @param      delta               BY delta
	 *
	 * @return     summation operation (for empty summation operations returns 0).
	 */
	public static double sigmaSummation(Expression f, Argument index, double from, double to, double delta) {
		return sigmaSummationWithCancel(f, index, from, to, delta, 0);
	}

	/**
	 * Summation operator (SIGMA FROM i = a, to b,  f(i) by delta
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      f                   the expression
	 * @param      index               the name of index argument
	 * @param      from                FROM index = form
	 * @param      to                  TO index = to
	 * @param      delta               BY delta
	 *
	 * @return the sum, zero for empty summation, or Double.NaN if the step cannot advance the index
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see sigmaSummation(org.mariuszgromada.math.mxparser.Expression,org.mariuszgromada.math.mxparser.Argument,double,double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double sigmaSummationWithCancel(Expression f, Argument index, double from, double to, double delta, int cancelId) {
		if (EvaluationContext.hasActiveOperation())
			return sigmaSummationWithCancelInternal(f, index, from, to, delta, cancelId);
		return EvaluationContext.calculateNumerical(f,
				() -> sigmaSummationWithCancelInternal(f, index, from, to, delta, cancelId));
	}

	private static double sigmaSummationWithCancelInternal(Expression f, Argument index, double from, double to, double delta, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if ( (Double.isNaN(delta) ) || (Double.isNaN(from) ) || (Double.isNaN(to) ) || (delta == 0) )
			return Double.NaN;
		EvaluationContext context = EvaluationContext.current();
		double fval;
		double i;
		if (mXparser.checkIfCanonicalRounding()) {
			CanonicalAccumulator result = new CanonicalAccumulator(0);
			if ( (to >= from) && (delta > 0) ) {
				for (i = from; i < to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId, context);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result.add(fval);
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				if ( delta - (i - to) > 0.5 * delta) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId, context);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result.add(fval);
				}
			} else if ( (to <= from) && (delta < 0) ) {
				for (i = from; i > to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId, context);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result.add(fval);
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				if ( -delta - (to - i) > -0.5 * delta) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId, context);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result.add(fval);
				}
			} else if (from == to) {
				fval = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId, context);
				if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
				result.add(fval);
			}
			return result.doubleValue();
		} else {
			double result = 0;
			if ( (to >= from) && (delta > 0) ) {
				for (i = from; i < to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId, context);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result += fval;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				if ( delta - (i - to) > 0.5 * delta) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId, context);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result += fval;
				}
			} else if ( (to <= from) && (delta < 0) ) {
				for (i = from; i > to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId, context);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result += fval;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				if ( -delta - (to - i) > -0.5 * delta) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId, context);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result += fval;
				}
			} else if (from == to) {
				fval = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId, context);
				if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
				result += fval;
			}
			return result;
		}
	}
	/**
	 * Product operator
	 *
	 * @param      f                   the expression
	 * @param      index               the name of index argument
	 * @param      from                FROM index = form
	 * @param      to                  TO index = to
	 * @param      delta               BY delta
	 *
	 * @return     product operation (for empty product operations returns 1).
	 *
	 * @see        Expression
	 * @see        Argument
	 */
	public static double piProduct(Expression f, Argument index, double from, double to, double delta) {
		return piProductWithCancel(f, index, from, to, delta, 0);
	}

	/**
	 * Product operator
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      f                   the expression
	 * @param      index               the name of index argument
	 * @param      from                FROM index = form
	 * @param      to                  TO index = to
	 * @param      delta               BY delta
	 *
	 * @return the product, one for empty product, or Double.NaN if the step cannot advance the index
	 *
	 * @see        Expression
	 * @see        Argument
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see piProduct(org.mariuszgromada.math.mxparser.Expression,org.mariuszgromada.math.mxparser.Argument,double,double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double piProductWithCancel(Expression f, Argument index, double from, double to, double delta, int cancelId) {
		if (EvaluationContext.hasActiveOperation())
			return piProductWithCancelInternal(f, index, from, to, delta, cancelId);
		return EvaluationContext.calculateNumerical(f,
				() -> piProductWithCancelInternal(f, index, from, to, delta, cancelId));
	}

	private static double piProductWithCancelInternal(Expression f, Argument index, double from, double to, double delta, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if ( (Double.isNaN(delta) ) || (Double.isNaN(from) ) || (Double.isNaN(to) ) || (delta == 0) )
			return Double.NaN;
		double fval;
		double i;
		if (mXparser.checkIfCanonicalRounding()) {
			CanonicalAccumulator result = new CanonicalAccumulator(1);
			// Estimate the workload only. Iteration and endpoint selection below are unchanged.
			boolean groupProduct = (to - from) / delta >= DecimalProduct.MIN_GROUPED_FACTORS - 1;
			if ( (to >= from) && (delta > 0) ) {
				for (i = from; i < to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					if (!result.multiply(fval, groupProduct)) return Double.NaN;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				if ( delta - (i - to) > 0.5 * delta) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					if (!result.multiply(fval, groupProduct)) return Double.NaN;
				}
			} else if ( (to <= from) && (delta < 0) ) {
				for (i = from; i > to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					if (!result.multiply(fval, groupProduct)) return Double.NaN;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				if ( -delta - (to - i) > -0.5 * delta) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					if (!result.multiply(fval, groupProduct)) return Double.NaN;
				}
			} else if (from == to) {
				fval = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId);
				if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
				if (!result.multiply(fval, groupProduct)) return Double.NaN;
			}
			return result.productValue();
		} else {
			double result = 1;
			if ( (to >= from) && (delta > 0) ) {
				for (i = from; i < to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result *= fval;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				if ( delta - (i - to) > 0.5 * delta) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result *= fval;
				}
			} else if ( (to <= from) && (delta < 0) ) {
				for (i = from; i > to; ) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					fval = MathFunctions.getFunctionValueWithCancel(f, index, i, cancelId);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result *= fval;
					double next = i + delta;
					if (next == i) return Double.NaN;
					i = next;
				}
				if ( -delta - (to - i) > -0.5 * delta) {
					fval = MathFunctions.getFunctionValueWithCancel(f, index, to, cancelId);
					if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
					result *= fval;
				}
			} else if (from == to) {
				fval = MathFunctions.getFunctionValueWithCancel(f, index, from, cancelId);
				if (Double.isNaN(fval) || Double.isInfinite(fval)) return Double.NaN;
				result *= fval;
			}
			return result;
		}
	}
	/**
	 * Minimum value - iterative operator.
	 *
	 * @param      f                   the expression
	 * @param      index               the name of index argument
	 * @param      from                FROM index = form
	 * @param      to                  TO index = to
	 * @param      delta               BY delta
	 *
	 * @return     product operation (for empty product operations returns 1).
	 *
	 * @see        Expression
	 * @see        Argument
	 */
	public static double min(Expression f, Argument index, double from, double to, double delta) {
		return minWithCancel(f, index, from, to, delta, 0);
	}

	/**
	 * Minimum value - iterative operator.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      f                   the expression
	 * @param      index               the name of index argument
	 * @param      from                FROM index = form
	 * @param      to                  TO index = to
	 * @param      delta               BY delta
	 *
	 * @return the minimum sampled value, positive infinity if no comparable sample is retained,
	 *         or Double.NaN on error, observed cancellation, or a step that cannot advance the index
	 * @see        Expression
	 * @see        Argument
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see min(org.mariuszgromada.math.mxparser.Expression,org.mariuszgromada.math.mxparser.Argument,double,double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double minWithCancel(Expression f, Argument index, double from, double to, double delta, int cancelId) {
		if (EvaluationContext.hasActiveOperation())
			return minWithCancelInternal(f, index, from, to, delta, cancelId);
		return EvaluationContext.calculateNumerical(f,
				() -> minWithCancelInternal(f, index, from, to, delta, cancelId));
	}

	private static double minWithCancelInternal(Expression f, Argument index, double from, double to, double delta, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if ( (Double.isNaN(delta) ) || (Double.isNaN(from) ) || (Double.isNaN(to) ) || (delta == 0) )
			return Double.NaN;
		double min = Double.POSITIVE_INFINITY;
		double v;
		if ( (to >= from) && (delta > 0) ) {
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
		} else if ( (to <= from) && (delta < 0) ) {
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
	/**
	 * Maximum value - iterative operator.
	 *
	 * @param      f                   the expression
	 * @param      index               the name of index argument
	 * @param      from                FROM index = form
	 * @param      to                  TO index = to
	 * @param      delta               BY delta
	 *
	 * @return     product operation (for empty product operations returns 1).
	 *
	 * @see        Expression
	 * @see        Argument
	 */
	public static double max(Expression f, Argument index, double from, double to, double delta) {
		return maxWithCancel(f, index, from, to, delta, 0);
	}

	/**
	 * Maximum value - iterative operator.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param      f                   the expression
	 * @param      index               the name of index argument
	 * @param      from                FROM index = form
	 * @param      to                  TO index = to
	 * @param      delta               BY delta
	 *
	 * @return the maximum sampled value, negative infinity if no comparable sample is retained,
	 *         or Double.NaN on error, observed cancellation, or a step that cannot advance the index
	 * @see        Expression
	 * @see        Argument
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see max(org.mariuszgromada.math.mxparser.Expression,org.mariuszgromada.math.mxparser.Argument,double,double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double maxWithCancel(Expression f, Argument index, double from, double to, double delta, int cancelId) {
		if (EvaluationContext.hasActiveOperation())
			return maxWithCancelInternal(f, index, from, to, delta, cancelId);
		return EvaluationContext.calculateNumerical(f,
				() -> maxWithCancelInternal(f, index, from, to, delta, cancelId));
	}

	private static double maxWithCancelInternal(Expression f, Argument index, double from, double to, double delta, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if ( (Double.isNaN(delta) ) || (Double.isNaN(from) ) || (Double.isNaN(to) ) || (delta == 0) )
			return Double.NaN;
		double max = Double.NEGATIVE_INFINITY;
		double v;
		if ( (to >= from) && (delta > 0) ) {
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
		} else if ( (to <= from) && (delta < 0) ) {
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
    /**
     * Return regular expression representing number literal
     * string in given numeral system with base between 1 and 36.
     *
     * @param numeralSystemBase    Base of numeral system, base between 1 and 36
     * @return        Regular expression string if base between 1 and 36,
     *                otherwise empty string "" is returned.
     */
	/**
	 * Digit index based on digit character for numeral systems with
	 * base between 1 and 36.
	 *
	 * @param digitChar   Digit character (lower or upper case) representing digit in numeral
	 *                    systems with base between 1 and 36. Digits:
	 *                    0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8,
	 *                    9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F, 16:G,
	 *                    17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O,
	 *                    25:P, 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W,
	 *                    33:X, 34:Y, 35:Z
	 * @return            Returns digit index if digit char was recognized,
	 *                    otherwise returns -1.
	 */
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
	/**
	 * Character representing digit for numeral systems with base
	 * between 1 and 36.
	 *
	 * @param digitIndex   Digit index between 0 and 35
	 * @return             Digit character representing digit
	 *                     for numeral systems with base between 1 and 36.
	 *                     Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7,
	 *                     8:8, 9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F,
	 *                     16:G, 17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N,
	 *                     24:O, 25:P, 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V,
	 *                     32:W, 33:X, 34:Y, 35:Z. If digit index is put of range
	 *                     '?' is returned.
	 */
	public static char digitChar(int digitIndex) {
		switch (digitIndex) {
			case  0: return '0';
			case  1: return '1';
			case  2: return '2';
			case  3: return '3';
			case  4: return '4';
			case  5: return '5';
			case  6: return '6';
			case  7: return '7';
			case  8: return '8';
			case  9: return '9';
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
	/**
	 * Recognition of numeral system base in which number literal represents
	 * number.
	 * Examples: 2 for b2.1001 or b.1001, 1 for b1.111, 23 for b23.123afg
	 * 16 for b16.123acdf or h.123acdf.
	 *
	 * @param numberLiteral Number literal string.
	 *
	 * Base format: b1. b2. b. b3. b4. b5. b6. b7. b8. o. b9. b10. b11. b12.
	 * b13. b14. b15. b16. h. b17. b18. b19. b20. b21. b22. b23. b24. b25. b26.
	 * b27. b28. b29. b30. b31. b32. b33. b34. b35. b36.
	 *
	 * Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8, 9:9, 10:A, 11:B, 12:C,
	 * 13:D, 14:E, 15:F, 16:G, 17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O, 25:P,
	 * 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W, 33:X, 34:Y, 35:Z
	 *
	 * @return  If number literal fits numeral system definition then numeral
	 *          system base is returned (base between 1 and 36), otherwise
	 *          -1 is returned.
	 */
	public static int getNumeralSystemBase(String numberLiteral) {
		if (numberLiteral == null || numberLiteral.length() < 2) return -1;
		int length = numberLiteral.length();
		int pos = 0;
		char prefix = numberLiteral.charAt(pos++);
		if (prefix == '+' || prefix == '-') prefix = numberLiteral.charAt(pos++);
		int base;
		if (prefix == 'b' || prefix == 'B') {
			base = 2;
			char firstDigit = pos < length ? numberLiteral.charAt(pos) : 0;
			if (firstDigit >= '0' && firstDigit <= '9') {
				base = firstDigit - '0';
				pos++;
				if (base == 0) return -1;
				char secondDigit = pos < length ? numberLiteral.charAt(pos) : 0;
				if (secondDigit >= '0' && secondDigit <= '9') {
					base = 10 * base + secondDigit - '0';
					pos++;
				}
			}
		} else if (prefix == 'o' || prefix == 'O') base = 8;
		else if (prefix == 'h' || prefix == 'H') base = 16;
		else return -1;
		if (base > 36 || pos == length || numberLiteral.charAt(pos++) != '.') return -1;
		if (base != 1 && pos == length) return -1;
		while (pos < length) {
			int digit = digitIndex(numberLiteral.charAt(pos++));
			if (base == 1 ? digit != 1 : digit < 0 || digit >= base) return -1;
		}
		return base;
	}
	/**
	 * Other base (base between 1 and 36) number literal conversion to decimal number.
	 *
	 * @param numberLiteral    Number literal in given numeral system with base between
	 *                         1 and 36. Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7,
	 *                         8:8, 9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F, 16:G, 17:H,
	 *                         18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O, 25:P, 26:Q, 27:R,
	 *                         28:S, 29:T, 30:U, 31:V, 32:W, 33:X, 34:Y, 35:Z
	 * @param numeralSystemBase             Numeral system base, between 1 and 36
	 * @return                 Decimal number after conversion. If conversion was not
	 *                         possible the Double.NaN is returned.
	 */
	public static double convOthBase2Decimal(String numberLiteral, int numeralSystemBase) {
		return convOthBase2DecimalWithCancel(numberLiteral, numeralSystemBase, 0);
	}

	/**
	 * Other base (base between 1 and 36) number literal conversion to decimal number.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param numberLiteral    Number literal in given numeral system with base between
	 *                         1 and 36. Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7,
	 *                         8:8, 9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F, 16:G, 17:H,
	 *                         18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O, 25:P, 26:Q, 27:R,
	 *                         28:S, 29:T, 30:U, 31:V, 32:W, 33:X, 34:Y, 35:Z
	 * @param numeralSystemBase             Numeral system base, between 1 and 36
	 * @return                 Decimal number after conversion. If conversion was not
	 *                         possible the Double.NaN is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see convOthBase2Decimal(java.lang.String,int)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double convOthBase2DecimalWithCancel(String numberLiteral, int numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numberLiteral == null) return Double.NaN;
		numberLiteral = numberLiteral.trim();
		if (numberLiteral.isEmpty()) {
			if (numeralSystemBase == 1) return 0;
			else return Double.NaN;
		}
		if (numeralSystemBase < 1) return Double.NaN;
		if (numeralSystemBase > 36) return Double.NaN;
		char signChar = numberLiteral.charAt(0);
		double sign = 1.0;
		if (signChar == '-') {
			sign = -1.0;
			numberLiteral = numberLiteral.substring(1);
		} else if (signChar == '+') {
			sign = 1.0;
			numberLiteral = numberLiteral.substring(1);
		}
		int length = numberLiteral.length();
		double decValue = 0;
		int digit;
		for (int i = 0; i < length; i++ ) {
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			digit = digitIndex( numberLiteral.charAt(i) );
			if (numeralSystemBase > 1) {
				if ( (digit >= 0) && (digit < numeralSystemBase) ) decValue = numeralSystemBase * decValue + digit;
				else return Double.NaN;
			} else {
				if (digit == 1) decValue = numeralSystemBase * decValue + digit;
				else return Double.NaN;
			}
		}
		return sign * decValue;
	}
	/**
	 * Other base (base between 1 and 36) number literal conversion to decimal number.
	 * Base specification included in number literal.
	 *
	 * Examples: 2 for b2.1001 or b.1001, 1 for b1.111, 23 for b23.123afg
	 * 16 for b16.123acdf or h.123acdf.
	 *
	 * @param numberLiteral Number literal string.
	 *
	 * Base format: b1. b2. b. b3. b4. b5. b6. b7. b8. o. b9. b10. b11. b12.
	 * b13. b14. b15. b16. h. b17. b18. b19. b20. b21. b22. b23. b24. b25. b26.
	 * b27. b28. b29. b30. b31. b32. b33. b34. b35. b36.
	 *
	 * Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8, 9:9, 10:A, 11:B, 12:C,
	 * 13:D, 14:E, 15:F, 16:G, 17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O, 25:P,
	 * 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W, 33:X, 34:Y, 35:Z
	 *
	 * @return     Decimal number after conversion. If conversion was not
	 *             possible the Double.NaN is returned.
	 */
	public static double convOthBase2Decimal(String numberLiteral) {
		if (numberLiteral == null) return Double.NaN;
		numberLiteral = numberLiteral.trim();
		int numberLiteralStrLenght = numberLiteral.length();
		if (numberLiteralStrLenght < 2) return Double.NaN;
		int numeralSystemBase = getNumeralSystemBase(numberLiteral);
		if (numeralSystemBase == -1) return Double.NaN;
		/* find dot position */
		int dotPos = numberLiteral.indexOf('.');
		if (dotPos == 0) return Double.NaN;
		char signChar = numberLiteral.charAt(0);
		double sign = 1.0;
		if (signChar == '-') sign = -1;
		String finalLiteral = "";
		if (numberLiteralStrLenght > dotPos+1) finalLiteral = numberLiteral.substring(dotPos+1);
		return sign * convOthBase2Decimal(finalLiteral, numeralSystemBase);
	}
	/**
	 * Other base to decimal conversion.
	 *
	 * @param numeralSystemBase   Numeral system base has to be above 0.
	 * @param digits              List of digits
	 * @return                    Number after conversion. If conversion is not possible then
	 *                            Double.NaN is returned.
	 */
	public static double convOthBase2Decimal(int numeralSystemBase, int... digits) {
		return convOthBase2DecimalWithCancel(numeralSystemBase, digits, 0);
	}

	/**
	 * Other base to decimal conversion.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param numeralSystemBase   Numeral system base has to be above 0.
	 * @param digits              List of digits
	 * @return                    Number after conversion. If conversion is not possible then
	 *                            Double.NaN is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see convOthBase2Decimal(int,int[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double convOthBase2DecimalWithCancel(int numeralSystemBase, int[] digits, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numeralSystemBase < 1) return Double.NaN;
		if (digits == null) return Double.NaN;
		int length = digits.length;
		if (length == 0) {
			if (numeralSystemBase == 1) return 0;
			else return Double.NaN;
		}
		double decValue = 0;
		for (int digit : digits) {
			if (numeralSystemBase > 1) {
				if (digit >= 0 && digit < numeralSystemBase) decValue = numeralSystemBase * decValue + digit;
				else return Double.NaN;
			} else {
				if (digit == 1) decValue = numeralSystemBase * decValue + digit;
				else return Double.NaN;
			}
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
		}
		return decValue;
	}
	/**
	 * Other base to decimal conversion.
	 *
	 * @param numeralSystemBase   Numeral system base has to be above 0.
	 * @param digits              List of digits
	 * @return                    Number after conversion. If conversion is not possible then
	 *                            Double.NaN is returned.
	 */
	public static double convOthBase2Decimal(double numeralSystemBase, double... digits) {
		return convOthBase2DecimalWithCancel(numeralSystemBase, digits, 0);
	}

	/**
	 * Other base to decimal conversion.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param numeralSystemBase   Numeral system base has to be above 0.
	 * @param digits              List of digits
	 * @return                    Number after conversion. If conversion is not possible then
	 *                            Double.NaN is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see convOthBase2Decimal(double,double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double convOthBase2DecimalWithCancel(double numeralSystemBase, double[] digits, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numeralSystemBase < 0) return Double.NaN;
		if (Double.isNaN(numeralSystemBase)) return Double.NaN;
		int numeralSystemBaseInt = (int)MathFunctions.floor(numeralSystemBase);
		if (digits == null) return Double.NaN;
		int length = digits.length;
		if (length == 0) {
			if (numeralSystemBaseInt == 1) return 0;
			else return Double.NaN;
		}
		int[] digitsInt = new int[length];
		double digit;
		for (int i = 0; i < length; i++ ) {
			digit = digits[i];
			if (Double.isNaN(digit)) return Double.NaN;
			digitsInt[i] = (int)digit;
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
		}
		return convOthBase2DecimalWithCancel(numeralSystemBaseInt, digitsInt, cancelId);
	}
	/**
	 * Other base to decimal conversion.
	 *
	 * @param baseAndDigits   Numeral system base and digits specification.
	 *                        Numeral system base is placed at index 0, rest of
	 *                        array is interpreted as digits. Numeral system base
	 *                        has to be above 0.
	 * @return                Number after conversion. If conversion is not possible then
	 *                        Double.NaN is returned.
	 */
	public static double convOthBase2Decimal(int[] baseAndDigits) {
		return convOthBase2DecimalWithCancel(baseAndDigits, 0);
	}

	/**
	 * Other base to decimal conversion.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param baseAndDigits   Numeral system base and digits specification.
	 *                        Numeral system base is placed at index 0, rest of
	 *                        array is interpreted as digits. Numeral system base
	 *                        has to be above 0.
	 * @return                Number after conversion. If conversion is not possible then
	 *                        Double.NaN is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see convOthBase2Decimal(int[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double convOthBase2DecimalWithCancel(int[] baseAndDigits, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (baseAndDigits == null) return Double.NaN;
		if (baseAndDigits.length == 0) return Double.NaN;
		int numeralSystemBase = baseAndDigits[0];
		int[] digits = new int[baseAndDigits.length-1];
		for (int i = 1; i < baseAndDigits.length; i++) {
			digits[i-1] = baseAndDigits[i];
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
		}
		return convOthBase2DecimalWithCancel(numeralSystemBase, digits, cancelId);
	}
	/**
	 * Other base to decimal conversion.
	 *
	 * @param baseAndDigits   Numeral system base and digits specification.
	 *                        Numeral system base is placed at index 0, rest of
	 *                        array is interpreted as digits. Numeral system base
	 *                        has to be above 0.
	 * @return                Number after conversion. If conversion is not possible then
	 *                        Double.NaN is returned.
	 */
	public static double convOthBase2Decimal(double[] baseAndDigits) {
		return convOthBase2DecimalWithCancel(baseAndDigits, 0);
	}

	/**
	 * Other base to decimal conversion.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param baseAndDigits   Numeral system base and digits specification.
	 *                        Numeral system base is placed at index 0, rest of
	 *                        array is interpreted as digits. Numeral system base
	 *                        has to be above 0.
	 * @return                Number after conversion. If conversion is not possible then
	 *                        Double.NaN is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see convOthBase2Decimal(double[])
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double convOthBase2DecimalWithCancel(double[] baseAndDigits, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (baseAndDigits == null) return Double.NaN;
		if (baseAndDigits.length == 0) return Double.NaN;
		double numeralSystemBase = baseAndDigits[0];
		double[] digits = new double[baseAndDigits.length-1];
		for (int i = 1; i < baseAndDigits.length; i++) {
			digits[i-1] = baseAndDigits[i];
			if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
		}
		return convOthBase2DecimalWithCancel(numeralSystemBase, digits, cancelId);
	}
	/**
	 * Decimal number to other numeral system conversion with base
	 * between 1 and 36.
	 *
	 * @param decimalNumber    Decimal number
	 * @param numeralSystemBase       Numeral system base between 1 and 36
	 * @return           Number literal representing decimal number in
	 *                   given numeral system. Digits
	 *                   0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8,
	 *                   9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F, 16:G,
	 *                   17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O,
	 *                   25:P, 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W,
	 *                   33:X, 34:Y, 35:Z. If conversion was not possible
	 *                   the "NaN" string is returned.
	 */
	public static String convDecimal2OthBase(double decimalNumber, int numeralSystemBase) {
		return formatNumberInBaseWithCancel(decimalNumber, numeralSystemBase, 0);
	}

	/**
	 * Decimal number to other numeral system conversion with base
	 * between 1 and 36.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns the string "NaN".
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param decimalNumber    Decimal number
	 * @param numeralSystemBase       Numeral system base between 1 and 36
	 * @return           Number literal representing decimal number in
	 *                   given numeral system. Digits
	 *                   0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8,
	 *                   9:9, 10:A, 11:B, 12:C, 13:D, 14:E, 15:F, 16:G,
	 *                   17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O,
	 *                   25:P, 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W,
	 *                   33:X, 34:Y, 35:Z. If conversion was not possible
	 *                   the "NaN" string is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see convDecimal2OthBase(double,int)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static String formatNumberInBaseWithCancel(double decimalNumber, int numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (!Double.isFinite(decimalNumber)) return "NaN";
		if (numeralSystemBase < 1) return "NaN";
		if (numeralSystemBase > 36) return "NaN";
		if (decimalNumber == 0.0) {
			if (numeralSystemBase > 1) return "0";
			else return "";
		}
		double intPart = MathFunctions.floor( MathFunctions.abs(decimalNumber) );
		double sign = MathFunctions.sgn(decimalNumber);
		String signChar = "";
		if (sign < 0) signChar = "-";
		if (intPart < numeralSystemBase) return signChar + digitChar( (int)intPart );
		if (numeralSystemBase == 1) {
			if (intPart > MAX_UNARY_DIGITS) return "NaN";
			char[] repeat = new char[(int)intPart];
			Arrays.fill(repeat, '1');
			return signChar + new String(repeat);
		}
		StringBuilder numberLiteral = new StringBuilder();
		double quotient = intPart;
		while (quotient >= 1.0) {
			int remainder = (int)(quotient % numeralSystemBase);
			quotient = MathFunctions.floor(quotient / numeralSystemBase);
			numberLiteral.append(digitChar(remainder));
			if (mXparser.isCalculationCancelled(cancelId)) return "NaN";
		}
		numberLiteral.append(signChar);
		return numberLiteral.reverse().toString();
	}
	/**
	 * Decimal number to other numeral system conversion with base
	 * between 1 and 36.
	 *
	 * @param decimalNumber    Decimal number
	 * @param numeralSystemBase       Numeral system base between 1 and 36
	 * @param format     If 1 then always bxx. is used, i.e. b1. or b16.
	 *                   If 2 then for binary b. is used, for octal o. is used,
	 *                   for hexadecimal h. is used, otherwise bxx. is used
	 *                   where xx is the numeral system base specification.
	 *
	 * @return           Number literal representing decimal number in
	 *                   given numeral system.
	 *
	 * Base format: b1. b2. b. b3. b4. b5. b6. b7. b8. o. b9. b10. b11. b12.
	 * b13. b14. b15. b16. h. b17. b18. b19. b20. b21. b22. b23. b24. b25. b26.
	 * b27. b28. b29. b30. b31. b32. b33. b34. b35. b36.
	 *
	 * Digits: 0:0, 1:1, 2:2, 3:3, 4:4, 5:5, 6:6, 7:7, 8:8, 9:9, 10:A, 11:B, 12:C,
	 * 13:D, 14:E, 15:F, 16:G, 17:H, 18:I, 19:J, 20:K, 21:L, 22:M, 23:N, 24:O, 25:P,
	 * 26:Q, 27:R, 28:S, 29:T, 30:U, 31:V, 32:W, 33:X, 34:Y, 35:Z
	 *
	 * If conversion was not possible the "NaN" string is returned.
	 */
	public static String convDecimal2OthBase(double decimalNumber, int numeralSystemBase, int format) {
		if (Double.isNaN(decimalNumber)) return "NaN";
		if (numeralSystemBase < 1) return "NaN";
		if (numeralSystemBase > 36) return "NaN";
		String prefix = "";
		if ( (format == 1) || (format == 2) ) prefix = "b" + numeralSystemBase + ".";
		if (format == 2) {
			if (numeralSystemBase == 2) prefix = "b.";
			if (numeralSystemBase == 8) prefix = "o.";
			if (numeralSystemBase == 16) prefix = "h.";
		}
		String sign = "";
		if (decimalNumber < 0) sign = "-";
		String numberLiteral = convDecimal2OthBase(MathFunctions.abs(decimalNumber), numeralSystemBase);
		return numberLiteral.equals("NaN") ? numberLiteral : sign + prefix + numberLiteral;
	}
	/**
	 * Number of digits needed to represent given number in base 10 numeral system.
	 * @param number   The number
	 * @return         Number of digits needed to represent given number in base 10 numeral system.
	 */
	public static int numberOfDigits(long number) {
		// The negative magnitude also represents Long.MIN_VALUE.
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
	private static final double[] INTEGER_DIGIT_THRESHOLDS = {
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
	/**
	 * Number of digits needed to represent given number in base 10 numeral system.
	 * @param number   The number
	 * @return         Number of digits needed to represent given number in base 10 numeral system.
	 *                 If number is NaN the NaN is returned. If number is infinite then
	 *                 Double.POSITIVE_INFINITY is returned.
	 */
	public static double numberOfDigits(double number) {
		if (Double.isNaN(number)) return Double.NaN;
		if (Double.isInfinite(number)) return Double.POSITIVE_INFINITY;

		double value = Math.abs(number);
		if (value < 10) return 1;

		// All thresholds are integral, so taking the floor first cannot change the comparison.
		int places = Math.getExponent(value) * 1233 >> 12;
		if (value >= INTEGER_DIGIT_THRESHOLDS[places + 1]) return places + 2;
		if (value < INTEGER_DIGIT_THRESHOLDS[places]) return places;
		return places + 1;
	}
	/**
	 * Number of digits needed to represent given number in numeral system with given base.
	 * @param number              The number
	 * @param numeralSystemBase   Numeral system base above 0
	 * @return                    Returns number of digits. In case when numeralSystemBase is lower than
	 *                            1 then -1 is returned.
	 */
	public static long numberOfDigits(long number, long numeralSystemBase) {
		return numberOfDigitsWithCancel(number, numeralSystemBase, 0);
	}

	/**
	 * Number of digits needed to represent given number in numeral system with given base.
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns 0L (the defined Java NaN-to-long conversion).
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number              The number
	 * @param numeralSystemBase   Numeral system base above 0
	 * @return                    Returns number of digits. In case when numeralSystemBase is lower than
	 *                            1 then -1 is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see numberOfDigits(long,long)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static long numberOfDigitsWithCancel(long number, long numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (numeralSystemBase < 1) return -1;
		if (numeralSystemBase == 10) return numberOfDigits(number);
		if (number > 0) number = -number;
		if (numeralSystemBase == 1) return number == Long.MIN_VALUE ? -1 : -number;
		if (number > -numeralSystemBase) return 1;
		long quotient = number;
		long digitsNum = 0;
		while (quotient < 0) {
			if (mXparser.isCalculationCancelled(cancelId)) return (long)Double.NaN;
			quotient = quotient / numeralSystemBase;
			digitsNum++;
		}
		return digitsNum;
	}
	/**
	 * Number of digits needed to represent given number (its integer part) in numeral system with given base.
	 * @param number              The number
	 * @param numeralSystemBase   Numeral system base above 0
	 * @return                    Returns number of digits. In case when numeralSystemBase is lower than
	 *                            1 then Double.NaN is returned. If number or numeralSystemBase is Double.NaN
	 *                            then Double.NaN is returned. If numeralSystemBase is infinite then Double.NaN
	 *                            is returned.
	 */
	public static double numberOfDigits(double number, double numeralSystemBase) {
		return numberOfDigitsWithCancel(number, numeralSystemBase, 0);
	}

	/**
	 * Number of digits needed to represent given number (its integer part) in numeral system with given base.
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number              The number
	 * @param numeralSystemBase   Numeral system base above 0
	 * @return                    Returns number of digits. In case when numeralSystemBase is lower than
	 *                            1 then Double.NaN is returned. If number or numeralSystemBase is Double.NaN
	 *                            then Double.NaN is returned. If numeralSystemBase is infinite then Double.NaN
	 *                            is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see numberOfDigits(double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double numberOfDigitsWithCancel(double number, double numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (Double.isNaN(number)) return Double.NaN;
		if (Double.isNaN(numeralSystemBase)) return Double.NaN;
		if (Double.isInfinite(numeralSystemBase)) return Double.NaN;
		if (numeralSystemBase < 1.0) return Double.NaN;
		if (Double.isInfinite(number)) return Double.POSITIVE_INFINITY;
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
	/**
	 * Digit at position - numeral system with given base
	 *
	 * @param number              The number
	 * @param position            Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).
	 * @param numeralSystemBase   Base of numeral system - above 0
	 * @return                    Return digit at given position. If digit finding was not possible then -1 is returned.
	 */
	public static int digitAtPosition(long number, int position, int numeralSystemBase) {
		return digitAtPositionWithCancel(number, position, numeralSystemBase, 0);
	}

	/**
	 * Digit at position - numeral system with given base
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns 0 (the defined Java NaN-to-int conversion).
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number              The number
	 * @param position            Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).
	 * @param numeralSystemBase   Base of numeral system - above 0
	 * @return                    Return digit at given position. If digit finding was not possible then -1 is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see digitAtPosition(long,int,int)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static int digitAtPositionWithCancel(long number, int position, int numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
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
			if (mXparser.isCalculationCancelled(cancelId)) return (int)Double.NaN;
			digit = (int)-(quotient % numeralSystemBase);
			quotient = quotient / numeralSystemBase;
			digitIndex--;
			digits[digitIndex] = digit;
		}
		if (position >= 1) return digits[position-1];
		else return digits[digitsNum+position-1];
	}
	/**
	 * Digit at position - numeral system with base 10
	 *
	 * @param number              The number
	 * @param position            Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).
	 * @return                    Return digit at given position. If digit finding was not possible then -1 is returned.
	 */
	public static int digitAtPosition(long number, int position) {
		return digitAtPosition(number, position, 10);
	}
	/**
	 * Digit at position - numeral system with given base
	 *
	 * @param number              The number
	 * @param position            Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).
	 * @param numeralSystemBase   Base of numeral system - above 0
	 * @return                    Return digit at given position. If digit finding was not possible then Double.NaN is returned.
	 */
	public static double digitAtPosition(double number, double position, double numeralSystemBase) {
		return digitAtPositionWithCancel(number, position, numeralSystemBase, 0);
	}

	/**
	 * Digit at position - numeral system with given base
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * At this method's existing cancellation checks it returns Double.NaN.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number              The number
	 * @param position            Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).
	 * @param numeralSystemBase   Base of numeral system - above 0
	 * @return                    Return digit at given position. If digit finding was not possible then Double.NaN is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see digitAtPosition(double,double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double digitAtPositionWithCancel(double number, double position, double numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (Double.isNaN(number)) return Double.NaN;
		if (Double.isNaN(position)) return Double.NaN;
		if (Double.isNaN(numeralSystemBase)) return Double.NaN;
		if (Double.isInfinite(number)) return Double.NaN;
		if (Double.isInfinite(position)) return Double.NaN;
		if (Double.isInfinite(numeralSystemBase)) return Double.NaN;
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
		if (position >= 1) return digits[(int)(position-1)];
		else return digits[(int)(digitsNum+position-1)];
	}
	/**
	 * Digit at position - numeral system with base 10
	 *
	 * @param number              The number
	 * @param position            Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).
	 * @return                    Return digit at given position. If digit finding was not possible then Double.NaN is returned.
	 */
	public static double digitAtPosition(double number, double position) {
		return decimalDigitAtPositionWithCancel(number, position, 0);
	}

	/**
	 * Digit at position - numeral system with base 10
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number              The number
	 * @param position            Position from 1 ... n (left to right) or from 0 ... -(n-1) (right to left).
	 * @return                    Return digit at given position. If digit finding was not possible then Double.NaN is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see digitAtPosition(double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double decimalDigitAtPositionWithCancel(double number, double position, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		return digitAtPositionWithCancel(number, position, 10.0, cancelId);
	}
	/**
	 * Prime decomposition (prime factorization)
	 *
	 * @param number     Number to be decomposed
	 * @return           List of prime factors (non-distinct)
	 */
	public static long[] primeFactors(long number) {
		return primeFactorsWithCancel(number, 0);
	}

	/**
	 * Prime decomposition (prime factorization)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns an empty long array.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number     Number to be decomposed
	 * @return           List of prime factors (non-distinct)
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see primeFactors(long)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static long[] primeFactorsWithCancel(long number, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		long[] longZeroArray = new long[0];
		long[] factors;
		if (number == 0) return longZeroArray;
		if (number < 0) number = -number;
		if (number == 1) {
			factors = new long[1];
			factors[0] = 1;
			return factors;
		}
		PrimesCache cache = mXparser.primesCache;
		if (cache != null)
			if (cache.getCacheStatus() == PrimesCache.CACHING_FINISHED)
				if (number <= Integer.MAX_VALUE)
					if ( cache.primeTest((int)number) == PrimesCache.IS_PRIME ) {
						factors = new long[1];
						factors[0] = number;
						return factors;
					}
		long n = number;
		List<Long> factorsList = new ArrayList<>();
		EvaluationContext work = n > NUMBER_THEORY_WORK_BLOCK * NUMBER_THEORY_WORK_BLOCK
				? EvaluationContext.numericalWork() : null;
		long nextWorkCheck = 2;
		if (mXparser.isCalculationCancelled(cancelId)) return longZeroArray;
		for (long i = 2; i <= n / i; i++) {
			if (work != null && i == nextWorkCheck) {
				if (mXparser.isCalculationCancelled(cancelId)) return longZeroArray;
				int block = work.reserveNumericalWorkBlock((int)Math.min(NUMBER_THEORY_WORK_BLOCK, (long)Math.sqrt(n) - i + 1));
				if (block == 0) return longZeroArray;
				nextWorkCheck += block;
			}
			while (n % i == 0) {
				factorsList.add(i);
				n /= i;
				if (mXparser.isCalculationCancelled(cancelId)) return longZeroArray;
			}
		}
		if (n > 1) factorsList.add(n);
		int nfact = factorsList.size();
		factors = new long[nfact];
		for (int i = 0; i < nfact; i++) {
			factors[i] = factorsList.get(i);
			if (mXparser.isCalculationCancelled(cancelId)) return longZeroArray;
		}
        return factors;
	}
	/**
	 * Prime decomposition (prime factorization)
	 *
	 * @param number     Number to be decomposed
	 * @return           List of prime factors (non-distinct)
	 */
	public static double[] primeFactors(double number) {
		return primeFactorsWithCancel(number, 0);
	}

	/**
	 * Prime decomposition (prime factorization)
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it returns an empty double array.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number     Number to be decomposed
	 * @return           List of prime factors (non-distinct)
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see primeFactors(double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double[] primeFactorsWithCancel(double number, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		double[] doubleZeroArray = new double[0];
		double[] factors;
		if (Double.isNaN(number)) return doubleZeroArray;
		if (Double.isInfinite(number)) return doubleZeroArray;
		number = MathFunctions.floor( MathFunctions.abs(number) );
		if (number == 0.0) return doubleZeroArray;
		if (number == 1.0) {
			factors = new double[1];
			factors[0] = 1.0;
			return factors;
		}
		PrimesCache cache = mXparser.primesCache;
		if (cache != null)
			if (cache.getCacheStatus() == PrimesCache.CACHING_FINISHED)
				if (number <= Integer.MAX_VALUE)
					if ( cache.primeTest((int)number) == PrimesCache.IS_PRIME ) {
						factors = new double[1];
						factors[0] = number;
						return factors;
					}
		double n = number;
		List<Double> factorsList = new ArrayList<>();
		EvaluationContext work = n > NUMBER_THEORY_WORK_BLOCK * NUMBER_THEORY_WORK_BLOCK
				? EvaluationContext.numericalWork() : null;
		double nextWorkCheck = 2.0;
		if (mXparser.isCalculationCancelled(cancelId)) return doubleZeroArray;
		for (double i = 2.0; i <= MathFunctions.floor(n / i); MathFunctions.floor(i++)) {
			if (i == 9007199254740992.0) return doubleZeroArray;
			if (work != null && i == nextWorkCheck) {
				if (mXparser.isCalculationCancelled(cancelId)) return doubleZeroArray;
				int block = work.reserveNumericalWorkBlock((int)Math.min(NUMBER_THEORY_WORK_BLOCK, Math.floor(Math.sqrt(n)) - i + 1));
				if (block == 0) return doubleZeroArray;
				nextWorkCheck += block;
			}
			while (n % i == 0) {
				factorsList.add(i);
				n = MathFunctions.floor(n / i);
				if (mXparser.isCalculationCancelled(cancelId)) return doubleZeroArray;
			}
		}
		if (n > 1.0) factorsList.add(n);
		int nfact = factorsList.size();
		factors = new double[nfact];
		for (int i = 0; i < nfact; i++) {
			factors[i] = factorsList.get(i);
			if (mXparser.isCalculationCancelled(cancelId)) return doubleZeroArray;
		}
        return factors;
	}
	/**
	 * Prime decomposition (prime factorization) - returns number of distinct prime factors
	 *
	 * @param number     Number to be decomposed
	 * @return           Number of distinct prime factors
	 */
	public static double numberOfPrimeFactors(double number) {
		return numberOfPrimeFactorsWithCancel(number, 0);
	}

	/**
	 * Prime decomposition (prime factorization) - returns number of distinct prime factors
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number     Number to be decomposed
	 * @return           Number of distinct prime factors
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see numberOfPrimeFactors(double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double numberOfPrimeFactorsWithCancel(double number, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (Double.isNaN(number)) return Double.NaN;
		double[] factors = primeFactorsWithCancel(number, cancelId);
		if (factors.length <= 1) return factors.length;
		double[][] factorsDist = NumberTheory.getDistValuesWithCancel(factors, false, cancelId);
		return factorsDist.length;
	}
	/**
	 * Prime decomposition (prime factorization) - returns prime factor value
	 *
	 * @param number     Number to be decomposed
	 * @param id         Factor id
	 * @return           Factor value if factor id between 1 and numberOfPrimeFactors, otherwise 1 is returned.
	 *                   For NaN of infinite parameters Double NaN is returned. For number eq 0 Double.NaN
	 *                   is returned.
	 */
	public static double primeFactorValue(double number, double id) {
		return primeFactorValueWithCancel(number, id, 0);
	}

	/**
	 * Prime decomposition (prime factorization) - returns prime factor value
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number     Number to be decomposed
	 * @param id         Factor id
	 * @return           Factor value if factor id between 1 and numberOfPrimeFactors, otherwise 1 is returned.
	 *                   For NaN of infinite parameters Double NaN is returned. For number eq 0 Double.NaN
	 *                   is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see primeFactorValue(double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double primeFactorValueWithCancel(double number, double id, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (Double.isNaN(number)) return Double.NaN;
		if (Double.isNaN(id)) return Double.NaN;
		if (Double.isInfinite(number)) return Double.NaN;
		if (Double.isInfinite(id)) return Double.NaN;
		number = MathFunctions.floor( MathFunctions.abs(number) );
		if (number == 0.0) return Double.NaN;
		if (id < 1) return 1;
		id = MathFunctions.floor(id);
		if (id > Integer.MAX_VALUE) return 1;
		double[] factors = primeFactorsWithCancel(number, cancelId);
		double[][] factorsDist = NumberTheory.getDistValuesWithCancel(factors, false, cancelId);
		int nfact = factorsDist.length;
		if (id > nfact) return 1;
		return factorsDist[(int)(id-1)][0];
	}
	/**
	 * Prime decomposition (prime factorization) - returns prime factor exponent
	 *
	 * @param number     Number to be decomposed
	 * @param id         Factor id
	 * @return           Factor exponent if factor id between 1 and numberOfPrimeFactors, otherwise 0 is returned.
	 *                   For NaN of infinite parameters Double NaN is returned. For number eq 0 Double.NaN
	 *                   is returned.
	 */
	public static double primeFactorExponent(double number, double id) {
		return primeFactorExponentWithCancel(number, id, 0);
	}

	/**
	 * Prime decomposition (prime factorization) - returns prime factor exponent
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param number     Number to be decomposed
	 * @param id         Factor id
	 * @return           Factor exponent if factor id between 1 and numberOfPrimeFactors, otherwise 0 is returned.
	 *                   For NaN of infinite parameters Double NaN is returned. For number eq 0 Double.NaN
	 *                   is returned.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see primeFactorExponent(double,double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double primeFactorExponentWithCancel(double number, double id, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (Double.isNaN(number)) return Double.NaN;
		if (Double.isNaN(id)) return Double.NaN;
		if (Double.isInfinite(number)) return Double.NaN;
		if (Double.isInfinite(id)) return Double.NaN;
		number = MathFunctions.floor( MathFunctions.abs(number) );
		if (number == 0.0) return Double.NaN;
		if (id < 1) return 0;
		id = MathFunctions.floor(id);
		if (id > Integer.MAX_VALUE) return 0;
		double[] factors = primeFactorsWithCancel(number, cancelId);
		double[][] factorsDist = NumberTheory.getDistValuesWithCancel(factors, false, cancelId);
		int nfact = factorsDist.length;
		if (id > nfact) return 0;
		return factorsDist[(int)(id-1)][1];
	}
	/**
	 * Creates array representing fraction (sign, numerator and denominator).
	 *
	 * @param sign        Sign of the number represented by fraction
	 * @param numerator   Numerator from the fraction
	 * @param denominator Denominator from the fraction
	 *
	 * @return Returns array containing sign, numerator and denominator.
	 * Sign at index 0, numerator at index 1, denominator at index 2.
	 */
	private static double[] fractionToDoubleArray(double sign, double numerator, double denominator) {
		double[] fraction = new double[3];
		fraction[0] = sign;
		fraction[1] = numerator;
		fraction[2] = denominator;
		return fraction;
	}
	/**
	 * Creates array representing mixed fraction (sign, whole number, numerator and denominator).
	 *
	 * @param sign        Sign of the number represented by fraction
	 * @param whole       Whole number
	 * @param numerator   Numerator from the fraction
	 * @param denominator Denominator from the fraction
	 *
	 * @return Returns array containing whole number, numerator and denominator.
	 * Sign at index 0, whole number at index 1, numerator at index 2, denominator at index 3.
	 */
	private static double[] mixedFractionToDoubleArray(double sign, double whole, double numerator, double denominator) {
		double[] mixedFraction = new double[4];
		mixedFraction[0] = sign;
		mixedFraction[1] = whole;
		mixedFraction[2] = numerator;
		mixedFraction[3] = denominator;
		return mixedFraction;
	}
	/**
	 * Converts double value to its fraction representation.
	 *
	 * @param value Value to be converted
	 *
	 * @return Array representing fraction. Sign at index 0,
	 * numerator at index 1, denominator at index 2.
	 * If conversion is not possible then Double.NaN is
	 * assigned to all the fields.
	 */
	public static double[] toFraction(double value) {
		return toFractionWithCancel(value, 0);
	}

	/**
	 * Converts double value to its fraction representation.
	 *
	 * <p>Cancellation is cooperative at the existing checks only. ID 0 uses global
	 * cancellation; positive IDs combine the global signal with the domain signal.
	 * This method does not clear either signal. Cached values and fast returns
	 * may complete normally despite a pending signal. Separate IDs do not make
	 * a shared mutable expression graph safe for concurrent calculations.
	 * Array parameters are fixed arrays, not token-bearing varargs.
	 * At this method's existing cancellation checks it breaks the current loop and continues the existing method flow.
	 * <p>There is no uniform cancellation result across the WithCancel family.
	 * The existing returns of this method remain in effect; a caller using a
	 * sentinel may throw an exception. Querying the signal does not establish
	 * whether this particular call observed cancellation.
	 * @param value Value to be converted
	 *
	 * @return Array representing fraction. Sign at index 0,
	 * numerator at index 1, denominator at index 2.
	 * If conversion is not possible then Double.NaN is
	 * assigned to all the fields.
	 * @param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
	 * @throws IllegalArgumentException if cancelId is outside the supported range
	 * @since 6.2.0
	 * @see toFraction(double)
	 * @see mXparser#cancelCalculation(int)
	 * @see mXparser#resetCalculationCancellation(int)
	 * @see mXparser#acquireCancellationTokenId()
	 * @see mXparser#reserveCancellationTokenId(int)
	 * @see mXparser#releaseCancellationTokenId(int)
	 */
	public static double[] toFractionWithCancel(double value, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
			throw new IllegalArgumentException("cancelId out of range");
		if (Double.isNaN(value)) return fractionToDoubleArray(Double.NaN, Double.NaN, Double.NaN);
		if (Double.isInfinite(value)) return fractionToDoubleArray(Double.NaN, Double.NaN, Double.NaN);
		if (value == 0) return fractionToDoubleArray(0, 0, 1);
		double sign = 1;
		if (value < 0) {
			value = -value;
			sign = -1;
		}
		double valueRound0 = MathFunctions.roundHalfUpWithCancel(value, 0, cancelId);
		double valueInt = Math.floor(value);
		double valueIntNumOfDigits = NumberTheory.numberOfDigits(valueInt);
 		double multiplier = 1;
 		for (int place = 1; place < valueIntNumOfDigits-1; place++)
 			multiplier = Math.floor(multiplier * 10);
		final double ERROR = BinaryRelations.DEFAULT_COMPARISON_EPSILON * multiplier;
		/*
		 * If already integer
		 */
		if (value >= 1) {
			if (Math.abs(value - valueRound0) <= ERROR)
				return fractionToDoubleArray(sign, valueInt, 1);
		}
		int ulpPosition = MathFunctions.ulpDecimalDigitsBefore(value);
		/*
		 * If ulp position shows no place for decimals
		 */
		if (ulpPosition <= 0 ) return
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
			if ( ( Math.abs(quotient - quotientRound0) <= ERROR) || ( Math.abs(fracDecimal - valueDecimal) <= ERROR) ) {
				numerator = n;
				denominator = quotientRound0;
				gcd = NumberTheory.gcdWithCancel(numerator, denominator, cancelId);
				numerator = Math.floor(numerator / gcd);
				denominator = Math.floor(denominator / gcd);
				return fractionToDoubleArray(sign, Math.floor(valueInt * denominator + numerator), denominator);
			}
		}
		/*
		 * Second step based o GCD if initial search was not successful
		 */
 		double valueRound = MathFunctions.roundHalfUpWithCancel(value, ulpPosition, cancelId);
 		multiplier = 1;
 		for (int place = 1; place < ulpPosition; place++)
 			multiplier = Math.floor(multiplier * 10);
 		double initNumerator = Math.floor(valueRound * multiplier);
 		double initDenominator = multiplier;
 		gcd = NumberTheory.gcdWithCancel(initNumerator, initDenominator, cancelId);
 		numerator = Math.floor(initNumerator / gcd);
 		denominator = Math.floor(initDenominator / gcd);
 		double finalQuotient;
 		double a, b;
 		if (denominator > numerator) {
 			a = denominator;
 			b = numerator;
 		} else {
 			a = numerator;
 			b = denominator;
 		}
 		finalQuotient = a / b;
 		int finalQuotientUlpPos = MathFunctions.ulpDecimalDigitsBefore(finalQuotient);
 		if (finalQuotientUlpPos > 0)
 			finalQuotient = MathFunctions.roundHalfUpWithCancel(finalQuotient, finalQuotientUlpPos-1, cancelId);
 		double finalQuotientFloor = Math.floor(finalQuotient);
 		if (Math.abs(finalQuotient - finalQuotientFloor) <= ERROR) {
 			numerator = Math.floor(numerator / b);
 			denominator = Math.floor(denominator / b);
 		}
		return fractionToDoubleArray(sign, numerator, denominator);
	}
	/**
	 * Converts double value to its mixed fraction representation.
	 *
	 * @param value Value to be converted
	 *
	 * @return Array representing fraction.
	 * Sign at index 0, whole number at index 1,
	 * numerator at index 2, denominator at index 3.
	 * If conversion is not possible then Double.NaN is
	 * assigned to both numerator and denominator.
	 */
	public static double[] toMixedFraction(double value) {
		double[] fraction = toFraction(value);
		double sign = fraction[0];
		double numerator = fraction[1];
		double denominator = fraction[2];
		if (Double.isNaN(numerator))
			return mixedFractionToDoubleArray(Double.NaN, Double.NaN, Double.NaN, Double.NaN);
		if (Double.isNaN(denominator))
			return mixedFractionToDoubleArray(Double.NaN, Double.NaN, Double.NaN, Double.NaN);
		if (numerator < denominator)
			return mixedFractionToDoubleArray(sign, 0, numerator, denominator);
		double whole = Math.floor(numerator / denominator);
		numerator = Math.floor(numerator - whole * denominator);
		return mixedFractionToDoubleArray(sign, whole, numerator, denominator);
	}
	/**
	 * Converts array representing fraction to fraction string representation.
	 *
	 * @param fraction    Array representing fraction (including mix fractions)
	 * @return  String representation of fraction.
	 *
	 * @see NumberTheory#toFraction(double)
	 * @see NumberTheory#toMixedFraction(double)
	 */
	public static String fractionToString(double[] fraction) {
		boolean mixedFraction = false;
		if ( (fraction.length !=3) && (fraction.length !=4) )
			return ConstantValue.NAN_STR;
		final int signIdx = 0;
		final int wholeIdx = 1;
		final int numeratorIdx;
		final int denominatorIdx;
		if (fraction.length == 4) {
			mixedFraction = true;
			numeratorIdx = 2;
			denominatorIdx = 3;
		} else {
			numeratorIdx = 1;
			denominatorIdx = 2;
		}
		if (Double.isNaN(fraction[0])) return ConstantValue.NAN_STR;
		if (Double.isNaN(fraction[1])) return ConstantValue.NAN_STR;
		if (Double.isNaN(fraction[2])) return ConstantValue.NAN_STR;
		if (mixedFraction)
			if (Double.isNaN(fraction[3])) return ConstantValue.NAN_STR;
		double sign = fraction[signIdx];
		double numerator = fraction[numeratorIdx];
		double denominator = fraction[denominatorIdx];
		String numeratorStr = String.format("%.0f", numerator);
		String denominatorStr = String.format("%.0f", denominator);
		if (!mixedFraction) {
			if (numerator == 0) return "0";
			if (denominator == 1) {
				if (sign >= 0)
					return numeratorStr;
				else
					return "-" + numeratorStr;
			} else {
				if (sign >= 0)
					return numeratorStr + "/" + denominatorStr;
				else
					return "-" + numeratorStr + "/" + denominatorStr;
			}
		} else {
			double whole = fraction[wholeIdx];
			String wholeStr = String.format("%.0f", whole);
			if (numerator == 0) {
				if (whole == 0)
					return "0";
				else {
					if (sign >= 0)
						return wholeStr;
					else
						return "-" + wholeStr;
				}
			} else {
				if (whole == 0) {
					if (sign >= 0)
						return numeratorStr + "/" + denominatorStr;
					else
						return "-" + numeratorStr + "/" + denominatorStr;
				} else {
					if (sign >= 0)
						return wholeStr + "+" + numeratorStr + "/" + denominatorStr;
					else
						return "-" + wholeStr + "-" + numeratorStr + "/" + denominatorStr;
				}
			}
		}
	}
	/**
	 * Converts number to its fraction string representation.
	 *
	 * @param value   Given number
	 * @return  String representation of fraction.
	 *
	 * @see NumberTheory#toFraction(double)
	 * @see NumberTheory#fractionToString(double[])
	 */
	public static String toFractionString(double value) {
		return fractionToString( toFraction(value) );
	}
	/**
	 * Converts number to its mixed fraction string representation.
	 *
	 * @param value   Given number
	 * @return  String representation of fraction.
	 *
	 * @see NumberTheory#toMixedFraction(double)
	 * @see NumberTheory#fractionToString(double[])
	 */
	public static String toMixedFractionString(double value) {
		return fractionToString( toMixedFraction(value) );
	}
}
