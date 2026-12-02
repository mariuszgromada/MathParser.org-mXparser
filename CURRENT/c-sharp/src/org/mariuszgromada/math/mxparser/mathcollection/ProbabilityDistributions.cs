/*
 * @(#)ProbabilityDistributions.cs        6.2.0    2026-11-13
 *
 * MathParser.org-mXparser DUAL LICENSE AGREEMENT as of date 2024-05-19
 * The most up-to-date license is available at the below link:
 * - https://mathparser.org/mxparser-license
 *
 * AUTHOR: Copyright 2010 - 2024 Mariusz Gromada - All rights reserved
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
using System.Threading;

namespace org.mariuszgromada.math.mxparser.mathcollection {
	/// <summary>ProbabilityDistributions - random number generators, PDF - Probability Distribution Functions,
	/// CDF - Cumulative Distribution Functions, QNT - Quantile Functions (Inverse Cumulative Distribution
	/// Functions).</summary>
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
	public class ProbabilityDistributions {
		private const int RANDOM_REJECTION_LIMIT = 128;
		/// <summary>Random number generator for simulation. It is not cryptographic.</summary>
#if NET6_0_OR_GREATER
		public static Random randomGenerator = Random.Shared;
#else
		public static Random randomGenerator = new SynchronizedRandom();

		private sealed class SynchronizedRandom : Random {
			private readonly object sync = new object();
			public override int Next() { lock (sync) return base.Next(); }
			public override int Next(int maximum) { lock (sync) return base.Next(maximum); }
			public override int Next(int minimum, int maximum) { lock (sync) return base.Next(minimum, maximum); }
			public override double NextDouble() { lock (sync) return base.NextDouble(); }
			public override void NextBytes(byte[] buffer) { lock (sync) base.NextBytes(buffer); }
		}
#endif

		internal static Random readRandomGenerator() {
#if NET35
			return Interlocked.CompareExchange(ref randomGenerator, null, null);
#else
			return Volatile.Read(ref randomGenerator);
#endif
		}
		/// <summary>Random number from Uniform Continuous distribution over interval [a, b).</summary>
		/// <param name="a">Interval limit - left / lower.</param>
		/// <param name="b">Interval limit - right / upper.</param>
		/// <param name="rnd">Random number generator.</param>
		/// <returns>Double.NaN if a or b is null, or b is lower than a -
		///                otherwise returns random number.</returns>
		public static double rndUniformContinuous(double a, double b, Random rnd) {
			if (Double.IsNaN(a)) return Double.NaN;
			if (Double.IsNaN(b)) return Double.NaN;
			if (b < a) return Double.NaN;
			if (a == b) return a;
			if (rnd == null) return Double.NaN;
			return a + rnd.NextDouble() * (b - a);
		}
		/// <summary>Random number from dUniform Continuous distribution over interval [a, b).</summary>
		/// <param name="a">Interval limit - left / lower.</param>
		/// <param name="b">Interval limit - right / upper.</param>
		/// <returns>Double.NaN if a or b is null, or b is lower than a -
		///                otherwise returns random number.</returns>
		public static double rndUniformContinuous(double a, double b) {
			return rndUniformContinuous(a, b, readRandomGenerator());
		}
		/// <summary>Random number from Uniform Continuous distribution over interval [0, 1).</summary>
		/// <param name="rnd">Random number generator.</param>
		/// <returns>Random number.</returns>
		public static double rndUniformContinuous(Random rnd) {
			return rnd == null ? Double.NaN : rnd.NextDouble();
		}
		/// <summary>Random number from Uniform Continuous distribution over interval [0, 1).</summary>
		/// <returns>Random number.</returns>
		public static double randomUniformContinuous() {
			return rndUniformContinuous(readRandomGenerator());
		}
		/// <summary>PDF - Probability Distribution Function - Uniform Continuous distribution
		/// over interval [a, b).</summary>
		/// <param name="x">Point to evaluate pdf function.</param>
		/// <param name="a">Interval limit - left / lower.</param>
		/// <param name="b">Interval limit - right / upper.</param>
		/// <returns>Double.NaN if a or b is null, or b is lower than a -
		///                otherwise function value.</returns>
		public static double pdfUniformContinuous(double x, double a, double b) {
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(a)) return Double.NaN;
			if (Double.IsNaN(b)) return Double.NaN;
			if (b < a) return Double.NaN;
			if (a == b) {
				if (x == a) return 1;
				else return 0;
			}
			if ((x < a) || (x > b)) return 0;
			if (x == Double.NegativeInfinity) return 0.0;
			if (x == Double.PositiveInfinity) return 0.0;
			return 1.0 / (b - a);
		}
		/// <summary>CDF - Cumulative Distribution Function - Uniform Continuous distribution
		/// over interval [a, b).</summary>
		/// <param name="x">Point to evaluate cdf function.</param>
		/// <param name="a">Interval limit - left / lower.</param>
		/// <param name="b">Interval limit - right / upper.</param>
		/// <returns>Double.NaN if a or b is null, or b is lower than a -
		///                otherwise function value.</returns>
		public static double cdfUniformContinuous(double x, double a, double b) {
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(a)) return Double.NaN;
			if (Double.IsNaN(b)) return Double.NaN;
			if (b < a) return Double.NaN;
			if (a == b) {
				if (x < a) return 0.0;
				else return 1.0;
			}
			if (x < a) return 0.0;
			if (x >= b) return 1.0;
			if (x == Double.NegativeInfinity) return 0.0;
			if (x == Double.PositiveInfinity) return 1.0;
			return (x - a) / (b - a);
		}
		/// <summary>QNT - Quantile Function - Uniform Continuous distribution over interval [a, b).
		/// (Inverse of Cumulative Distribution Function).</summary>
		/// <param name="q">Quantile.</param>
		/// <param name="a">Interval limit - left / lower.</param>
		/// <param name="b">Interval limit - right / upper.</param>
		/// <returns>Double.NaN if a or b is null, or b is lower than a
		///                or q is lower than 0 or q is greater than 1 -
		///                otherwise function value.</returns>
		public static double qntUniformContinuous(double q, double a, double b) {
			if (Double.IsNaN(q)) return Double.NaN;
			if (Double.IsNaN(a)) return Double.NaN;
			if (Double.IsNaN(b)) return Double.NaN;
			if ((q < 0.0) || (q > 1.0)) return Double.NaN;
			if (b < a) return Double.NaN;
			if (a == b) {
				if (q == 1.0) return b;
				else return Double.NaN;
			}
			if (q == 0.0) return a;
			if (q == 1.0) return b;
			return a + q * (b - a);
		}
		/// <summary>Random number from Uniform Discrete distribution.
		/// over set interval (a, a+1, ..., b-1, b).</summary>
		/// <param name="a">Interval limit - left / lower.</param>
		/// <param name="b">Interval limit - right / upper.</param>
		/// <param name="rnd">Random number generator.</param>
		/// <returns>Double.NaN if a or b is null, or b is lower than a -
		///                otherwise returns random number.</returns>
		public static double rndInteger(int a, int b, Random rnd) {
			if (b < a) return Double.NaN;
			if (a == b) return a;
			if (rnd == null) return Double.NaN;
			long n = (long)b - a + 1;
			if (n <= int.MaxValue) return (long)a + rnd.Next((int)n);
			for (int attempt = 0; attempt < RANDOM_REJECTION_LIMIT; attempt++) {
				int value = unchecked((int)(((uint)rnd.Next(65536) << 16) | (uint)rnd.Next(65536)));
				if (value >= a && value <= b) return value;
			}
			return Double.NaN;
		}
		/// <summary>Random number from Uniform Discrete distribution.
		/// over set interval (a, a+1, ..., b-1, b).</summary>
		/// <param name="a">Interval limit - left / lower.</param>
		/// <param name="b">Interval limit - right / upper.</param>
		/// <param name="rnd">Random number generator.</param>
		/// <returns>Double.NaN if a or b is null, or b is lower than a -
		///                otherwise returns random number.</returns>
		public static double rndInteger(double a, double b, Random rnd) {
			if (Double.IsNaN(a)) return Double.NaN;
			if (Double.IsNaN(b)) return Double.NaN;
			return rndInteger((int)a, (int)b, rnd);
		}
		/// <summary>Random number from Uniform Discrete distribution.
		/// over set interval (a, a+1, ..., b-1, b).</summary>
		/// <param name="a">Interval limit - left / lower.</param>
		/// <param name="b">Interval limit - right / upper.</param>
		/// <returns>Double.NaN if a or b is null, or b is lower than a -
		///                otherwise returns random number.</returns>
		public static double rndInteger(int a, int b) {
			return rndInteger(a, b, readRandomGenerator());
		}
		/// <summary>Random integer.</summary>
		/// <param name="rnd">Random number generator.</param>
		/// <returns>Returns random number.</returns>
		public static int rndInteger(Random rnd) {
			return rnd == null ? -1 : rnd.Next(int.MinValue, int.MaxValue);
		}
		/// <summary>Random index from 0 to n-1,</summary>
		/// <param name="n">Bound.</param>
		/// <param name="rnd">Random number generator.</param>
		/// <returns>if n &lt;= 0 or the generator is unavailable returns -1, otherwise random index.</returns>
		public static int rndIndex(int n, Random rnd) {
			if (n <= 0 || rnd == null) return -1;
			return rnd.Next(n);
		}
		/// <summary>Random index from 0 to n-1,</summary>
		/// <param name="n">Bound.</param>
		/// <returns>if n &lt;= 0 or the generator is unavailable returns -1, otherwise random index.</returns>
		public static int rndIndex(int n) {
			return rndIndex(n, readRandomGenerator());
		}
		/// <summary>Random integer.</summary>
		/// <returns>Double.NaN if a or b is null, or b is lower than a -
		///                otherwise returns random number.</returns>
		public static int rndInteger() {
			return rndInteger(readRandomGenerator());
		}
		/// <summary>Random number from normal distribution N(mean, stddev).</summary>
		/// <param name="mean">Mean value.</param>
		/// <param name="stddev">Standard deviation.</param>
		/// <param name="rnd">Random number generator.</param>
		/// <returns>Double.NaN if mean or stddev or rnd is null or stddev is lower than 0 -
		///                          otherwise random number.</returns>
		public static double rndNormal(double mean, double stddev, Random rnd) {
			return rndNormalWithCancel(mean, stddev, rnd, 0);
		}
		/// <summary>Random number from normal distribution N(mean, stddev).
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
		/// <param name="mean">Mean value.</param>
		/// <param name="stddev">Standard deviation.</param>
		/// <param name="rnd">Random number generator.</param>
		/// <returns>Double.NaN if mean or stddev or rnd is null or stddev is lower than 0 -
		///                          otherwise random number.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.rndNormal(double,double,Random)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double rndNormalWithCancel(double mean, double stddev, Random rnd, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(mean)) return Double.NaN;
			if (Double.IsNaN(stddev)) return Double.NaN;
			if (rnd == null) return Double.NaN;
			if (stddev < 0) return Double.NaN;
			if (stddev == 0) return mean;
			double x, a, v1;
			double b, v2;
			double r, fac;
			bool polarTransform;
			int attempts = 0;
			do {
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				a = rnd.NextDouble();
				b = rnd.NextDouble();
				v1 = 2.0 * a - 1.0;
				v2 = 2.0 * b - 1.0;
				r = (v1 * v1) + (v2 * v2);
				if (r >= 1.0 || r == 0.0) {
					x = 0.0;
					polarTransform = false;
				} else {
					fac = MathFunctions.sqrt(-2.0 * MathFunctions.ln(r) / r);
					x = v1 * fac;
					polarTransform = true;
				}
			} while (!polarTransform && ++attempts < RANDOM_REJECTION_LIMIT);
			if (!polarTransform) return Double.NaN;
			return mean + (stddev * x);
		}
		/// <summary>Random number from normal distribution N(mean, stddev).</summary>
		/// <param name="mean">Mean value.</param>
		/// <param name="stddev">Standard deviation.</param>
		/// <returns>Double.NaN if mean or stddev is null or stddev is lower than 0 -
		///                          otherwise random number.</returns>
		public static double rndNormal(double mean, double stddev) {
			return rndNormal(mean, stddev, readRandomGenerator());
		}
		/// <summary>PDF - Probability Distribution Function - Normal distribution N(mean, stddev).</summary>
		/// <param name="x">Point to evaluate pdf function.</param>
		/// <param name="mean">Mean value.</param>
		/// <param name="stddev">Standard deviation.</param>
		/// <returns>Double.NaN if mean or stddev is null or stddev is lower than 0 -
		///                          otherwise function value.</returns>
		public static double pdfNormal(double x, double mean, double stddev) {
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(mean)) return Double.NaN;
			if (Double.IsNaN(stddev)) return Double.NaN;
			if (stddev < 0) return Double.NaN;
			if (stddev == 0) {
				if (x == mean) return 1.0;
				else return 0;
			}
			if (x == Double.NegativeInfinity) return 0.0;
			if (x == Double.PositiveInfinity) return 0.0;
			double d = (x - mean) / stddev;
			return MathFunctions.exp(-0.5 * d * d) / (MathConstants.SQRT2Pi * stddev);
		}
		/// <summary>CDF - Cumulative Distribution Function - Normal distribution N(mean, stddev).</summary>
		/// <param name="x">Point to evaluate pdf function.</param>
		/// <param name="mean">Mean value.</param>
		/// <param name="stddev">Standard deviation.</param>
		/// <returns>Double.NaN if mean or stddev is null or stddev is lower than 0 -
		///                          otherwise function value.</returns>
		public static double cdfNormal(double x, double mean, double stddev) {
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(mean)) return Double.NaN;
			if (Double.IsNaN(stddev)) return Double.NaN;
			if (stddev < 0) return Double.NaN;
			if (stddev == 0) {
				if (x < mean) return 0.0;
				else return 1.0;
			}
			if (x == Double.NegativeInfinity) return 0.0;
			if (x == Double.PositiveInfinity) return 1.0;
			return 0.5 * SpecialFunctions.erfc((mean - x) / (stddev * MathConstants.SQRT2));
		}
		/// <summary>QNT - Quantile Function - Normal distribution N(mean, stddev).
		/// (Inverse of Cumulative Distribution Function).</summary>
		/// <param name="q">Quantile.</param>
		/// <param name="mean">Mean value.</param>
		/// <param name="stddev">Standard deviation.</param>
		/// <returns>Double.NaN if mean or stddev is null or stddev is lower than 0
		///                          or q is lower than 0 or q is greater than 1 -
		///                          otherwise function value.</returns>
		public static double qntNormal(double q, double mean, double stddev) {
			if (Double.IsNaN(q)) return Double.NaN;
			if (Double.IsNaN(mean)) return Double.NaN;
			if (Double.IsNaN(stddev)) return Double.NaN;
			if ((q < 0.0) || (q > 1.0)) return Double.NaN;
			if (stddev < 0) return Double.NaN;
			if (stddev == 0) {
				if (q == 1.0) return mean;
				else return Double.NaN;
			}
			if (q == 0.0) return Double.NegativeInfinity;
			if (q == 1.0) return Double.PositiveInfinity;
			return mean - (stddev * MathConstants.SQRT2 * SpecialFunctions.erfcInv(2.0 * q));
		}
		/// <summary>Probability distribution function - Student's t-distribution</summary>
		/// <param name="x">Given point.</param>
		/// <param name="v">Number of degrees of freedom.</param>
		/// <returns>Returns the PDF of Student's t-distribution.</returns>
		public static double pdfStudentT(double x, double v){
			return pdfStudentTWithCancel(x, v, 0);
		}
		/// <summary>Probability distribution function - Student's t-distribution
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
		/// <param name="x">Given point.</param>
		/// <param name="v">Number of degrees of freedom.</param>
		/// <returns>Returns the PDF of Student's t-distribution.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.pdfStudentT(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double pdfStudentTWithCancel(double x, double v, int cancelId){
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(v)) return Double.NaN;
			if (v <= 0) return Double.NaN;
			if (x == Double.NegativeInfinity) return 0;
			if (x == Double.PositiveInfinity) return 0;

			if (BinaryRelations.isEqualOrAlmost(v, 1))
				return 1.0 / ( MathConstants.PI * (1.0 + x*x) );

			if (BinaryRelations.isEqualOrAlmost(v, 2))
				return 1.0 / ( 2.0 * MathConstants.SQRT2 * Math.Pow(1 + x*x / 2.0, 1.5) );

			if (BinaryRelations.isEqualOrAlmost(v, 3))
				return 2.0 / ( MathConstants.PI * MathConstants.SQRT3 * Math.Pow(1.0 + x*x / 3.0, 2.0) );

			if (BinaryRelations.isEqualOrAlmost(v, 4))
				return 3.0 / ( 8.0 * Math.Pow(1.0 + x*x / 4, 2.5) );

			if (BinaryRelations.isEqualOrAlmost(v, 5))
				return 8.0 / ( 3.0 * MathConstants.PI * MathConstants.SQRT5 * Math.Pow(1.0 + x*x / 5.0, 3.0) );

			if (v == Double.PositiveInfinity)
				return 1.0 / MathConstants.SQRT2Pi * Math.Exp(-x*x / 2.0);
			if (v > 200.0)
				return Math.Exp(SpecialFunctions.logGammaWithCancel((v + 1.0)/2.0, cancelId)
						- SpecialFunctions.logGammaWithCancel(v/2.0, cancelId)
						- 0.5 * (Math.Log(v) + Math.Log(MathConstants.PI))
						- ((v + 1.0)/2.0) * Math.Log(1.0 + x*x/v));

			return SpecialFunctions.gammaWithCancel((v + 1.0) / 2.0, cancelId) / (Math.Sqrt(v*MathConstants.PI) * SpecialFunctions.gammaWithCancel(v/2.0, cancelId)) * Math.Pow(1.0 + x*x/v, -((v + 1.0)/2.0));
		}
		/// <summary>Cumulative distribution function - Student's t-distribution
		/// for positive arguments</summary>
		/// <returns>Returns the CDF of Student's t-distribution.</returns>
		/// <remarks><para>Parameter <c>x</c>: Given point.</para><para>Parameter <c>v</c>: Number of degrees of freedom.</para></remarks>
		private static double cdfStudentTPositiveXWithCancel(double x, double v, int cancelId) {
			if (BinaryRelations.isEqualOrAlmost(v, 1.0))
				return 0.5 + MathConstants.PIINV * Math.Atan(x);

			if (BinaryRelations.isEqualOrAlmost(v, 2.0))
				return 0.5 + x / ( 2.0 * MathConstants.SQRT2 * Math.Sqrt(1 + x*x / 2.0 ) );

			if (BinaryRelations.isEqualOrAlmost(v, 3.0))
				return 0.5 + MathConstants.PIINV * ( 1.0 / MathConstants.SQRT3 * x / (1.0 + x*x / 3.0) + Math.Atan(x / MathConstants.SQRT3) );

			if (BinaryRelations.isEqualOrAlmost(v, 4.0))
				return 0.5 + 3.0/8.0 * x / Math.Sqrt(1 + x*x / 4.0) * (1.0 - 1.0/12.0 * x*x / (1.0 + x*x /4.0) );

			if (BinaryRelations.isEqualOrAlmost(v, 5.0))
				return 0.5 + MathConstants.PIINV * ( x / ( MathConstants.SQRT5 * (1.0 + x*x / 5.0) ) * (1.0 + 2.0 / (3.0 * (1.0 + x*x / 5.0) ) ) + Math.Atan(x / MathConstants.SQRT5) );

			if (v == Double.PositiveInfinity)
				return 0.5 * (1.0 + SpecialFunctions.erf(x / MathConstants.SQRT2) );
			if (v > 200.0)
				return 1.0 - 0.5 * SpecialFunctions.regularizedBetaWithCancel(v/2.0, 0.5, v/(v+x*x), cancelId);

			return 1.0 / 2.0 + x * SpecialFunctions.gammaWithCancel((v + 1.0) / 2.0, cancelId) * SpecialFunctions.hypergeometricFWithCancel(1.0 / 2.0, (v + 1.0) / 2.0, 3.0/2.0, -Math.Pow(x, 2.0) / v, 300, 1e-14, cancelId) / (Math.Sqrt(MathConstants.PI * v) * SpecialFunctions.gammaWithCancel(v / 2.0, cancelId));
		}
		/// <summary>Cumulative distribution function - Student's t-distribution</summary>
		/// <param name="x">Given point.</param>
		/// <param name="v">Number of degrees of freedom.</param>
		/// <returns>Returns the CDF of Student's t-distribution.</returns>
		public static double cdfStudentT(double x, double v){
			return cdfStudentTWithCancel(x, v, 0);
		}
		/// <summary>Cumulative distribution function - Student's t-distribution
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
		/// <param name="x">Given point.</param>
		/// <param name="v">Number of degrees of freedom.</param>
		/// <returns>Returns the CDF of Student's t-distribution.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.cdfStudentT(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double cdfStudentTWithCancel(double x, double v, int cancelId){
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(v)) return Double.NaN;
			if (v <= 0) return Double.NaN;
			if (x == Double.NegativeInfinity) return 0;
			if (x == Double.PositiveInfinity) return 1;
			if (BinaryRelations.isEqualOrAlmost(x, 0))
				return 0.5;

			if (x > 0)
				return cdfStudentTPositiveXWithCancel(x, v, cancelId);
			else if (v > 200.0 && v < Double.PositiveInfinity)
				return 0.5 * SpecialFunctions.regularizedBetaWithCancel(v/2.0, 0.5, v/(v+x*x), cancelId);
			else
				return 1.0 - cdfStudentTPositiveXWithCancel(-x, v, cancelId);
		}

		private sealed class StudentQuantileSolver {
			internal readonly Constant probability = new Constant("p", 1);
			internal readonly Constant degreesOfFreedom = new Constant("v", 1);
			internal readonly Expression expression;

			internal StudentQuantileSolver() {
				expression = new Expression("solve( cStud(x, v) - p, x, -100000000000000.0, 100000000000000.0)",
						probability, degreesOfFreedom);
				expression.checkSyntax();
			}
		}

		[ThreadStatic]
		private static StudentQuantileSolver studentQuantileSolver;
		/// <summary>Quantile function (Inverse cumulative distribution function)
		/// - Student's t-distribution</summary>
		/// <param name="p">Probability</param>
		/// <param name="v">Number of degrees of freedom.</param>
		/// <returns>Returns the quantile of Student's t-distribution</returns>
		public static double qntStudentT(double p, double v){
			return qntStudentTWithCancel(p, v, 0);
		}
		/// <summary>Quantile function (Inverse cumulative distribution function)
		/// - Student's t-distribution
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
		/// <param name="p">Probability</param>
		/// <param name="v">Number of degrees of freedom.</param>
		/// <returns>Returns the quantile of Student's t-distribution</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.qntStudentT(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double qntStudentTWithCancel(double p, double v, int cancelId){
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(p)) return Double.NaN;
			if (Double.IsNaN(v)) return Double.NaN;
			if (v <= 0.0) return Double.NaN;

			if( BinaryRelations.isEqualOrAlmost(p, 0.0) )
				return Double.NegativeInfinity;
			if( BinaryRelations.isEqualOrAlmost(p, 1.0) )
				return Double.PositiveInfinity;

			if ( (p < 0.0) || (p > 1.0) ) return Double.NaN;

			if (BinaryRelations.isEqualOrAlmost(p, 0.5))
				return 0;
			if (v > 32 && !Double.IsInfinity(v) && !EvaluationContext.hasActiveOperation())
				return EvaluationContext.calculateNumerical(null, () => qntStudentTWithCancel(p, v, cancelId));

			double q, a;
			if( BinaryRelations.isEqualOrAlmost(v, 1.0) )
				return Math.Tan(MathConstants.PI*(p - 0.5));

			if( BinaryRelations.isEqualOrAlmost(v, 2.0) ) {
				a = 4.0 * p * (1.0 - p);
				return (2.0 * p - 1.0) * Math.Sqrt(2.0 / a);
			}

			if ( BinaryRelations.isEqualOrAlmost(v, 4.0) ) {
				a = 4 * p * (1.0 - p);
				q = Math.Cos(1.0/3.0 * Math.Acos(Math.Sqrt(a)))/Math.Sqrt(a);
				return Math.Sign(p - 0.5) * 2.0 * Math.Sqrt(q - 1);
			}

			double x;
			if (v == Double.PositiveInfinity)
				x = MathConstants.SQRT2 * SpecialFunctions.erfInv(2.0 * Math.Max(p, 1.0 - p) - 1);
			else {
				x = SpecialFunctions.inverseRegularizedBetaWithCancel(0.5 * v, 0.5, 2.0 * Math.Min(p, 1.0 - p), cancelId);
				x = Math.Sqrt(v * (1.0 - x) / x);
			}

			if (Double.IsNaN(x)) {
				if (BinaryRelations.isEqualOrAlmost(v % 2, 0))
					x = qntChengFuStudentTAlgorithmWithCancel(p, v, cancelId);
				else
					x = qntHillsAlgorithm396(p, v);
			}

			if (Double.IsNaN(x)) {
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				StudentQuantileSolver solver = studentQuantileSolver;
				if (solver == null) studentQuantileSolver = solver = new StudentQuantileSolver();
				solver.probability.setConstantValue(Math.Max(p, 1.0 - p));
				solver.degreesOfFreedom.setConstantValue(v);
				x = solver.expression.calculateWithCancel(cancelId);
			}

			return p >= 0.5 ? x : -x;
		}

		/// <summary>Pseudo-random number from Student's t-distribution</summary>
		/// <param name="v">Number of degrees of freedom.</param>
		/// <returns>returns Pseudo-random number from Student's t-distribution</returns>
		public static double rndStudentT(double v) {
			return rndStudentTWithCancel(v, 0);
		}
		/// <summary>Pseudo-random number from Student's t-distribution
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
		/// <param name="v">Number of degrees of freedom.</param>
		/// <returns>returns Pseudo-random number from Student's t-distribution</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.rndStudentT(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double rndStudentTWithCancel(double v, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(v)) return Double.NaN;
			if (v <= 0) return Double.NaN;
			return qntStudentTWithCancel(rndUniformContinuous(readRandomGenerator()), v, cancelId);
		}
		/*
		 * Cheng Fu approximation of quantile function of
		 * Student's t-distribution
		 */
		private static double qntChengFuStudentTAlgorithmWithCancel(double p, double v, int cancelId){
			if (Double.IsNaN(p)) return Double.NaN;
			if (Double.IsNaN(v)) return Double.NaN;
			if (v <= 0.0) return Double.NaN;
			if ( (p < 0.0) || (p > 1.0) ) return Double.NaN;
			double a, qi, i, gy, j, qip1, q, k;
			k = Math.Ceiling( v / 2.0);
			a = 1 - p;
			if (a != 0.5) {
				if (k > 9007199254740992.0 || (k > 16 && !EvaluationContext.consumeNumericalWork((long)(20 * k))))
					return Double.NaN;
				qi = Math.Sqrt( 2.0 * Math.Pow(1.0 - 2.0*a, 2.0)/(1.0 - Math.Pow(1.0 - 2.0*a, 2.0)));
				for (i = 0.0; i < 20.0; i = i + 1.0){
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					gy = 0.0;
					for (j = 0.0; j <= k - 1.0; j = j + 1.0){
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						gy = gy + MathFunctions.factorialWithCancel(2.0*j, cancelId) / Math.Pow(2.0, 2.0*j) / Math.Pow( MathFunctions.factorialWithCancel(j, cancelId), 2.0) * Math.Pow(1.0 + Math.Pow(qi, 2.0)/(2.0*k), -j);
					}
					qip1 = 1.0 / Math.Sqrt(1/(2.0*k) * (Math.Pow(gy/(1.0 - 2.0*a), 2.0) - 1.0));
					qi = qip1;
				}
				if (a > 0.5) {
					q = -qi;
				} else {
					q = qi;
				}
			} else {
				q = 0.0;
			}
			return q;
		}
		/*
		 * Hills 396 approximation of quantile function of
		 * Student's t-distribution
		 */
		private static double qntHillsAlgorithm396(double p, double v) {
			if (Double.IsNaN(p)) return Double.NaN;
			if (Double.IsNaN(v)) return Double.NaN;
			if (v <= 0) return Double.NaN;
			if ((p < 0.0) || (p > 1.0)) return Double.NaN;
			double q, z;
			bool negate;
			if (p > 0.5) {
				negate = false;
				z = 2.0 * (1.0 - p);
			} else {
				negate = true;
				z = 2.0 * p;
			}
			double a, b, c, d, x, y;
			a = 1.0 / (v - 0.5);
			b = 48.0 / (a*a);
			c = ((20700.0 * a/b - 98.0) * a - 16.0) * a + 96.36;
			d = ((94.5/(b + c) - 3.0)/b + 1.0) * Math.Sqrt(a * MathConstants.PIBY2) * v;
			x = z*d;
			y = Math.Pow(x, 2.0 / v);

			if (y > 0.05 + a) {
				x = qntNormal(z*0.5, 0.0, 1.0);
				y = x*x;
				if (v < 5.0) c = c + 0.3 * (v - 4.5)*(x + 0.6);
				c = c + (((0.05*d*x - 5.0)*x - 7.0)*x - 2.0)*x + b;
				y = (((((0.4*y + 6.3)*y + 36.0)*y + 94.5)/c - y - 3.0)/b + 1.0) * x;
				y = a*y*y;
				if(y > 0.002) y = Math.Exp(y) - 1.0;
				else y = y + 0.5*y*y;
			} else y = ((1/(((v + 6)/(v*y) - 0.089 * d - 0.822)*(v + 2.0)*3.0) + 0.5/(v + 4.0))*y - 1)*(v + 1.0)/(v + 2.0) + 1.0/y;
			q = Math.Sqrt(v*y);
			if (negate) q = -q;
			return q;
		}
		/// <summary>Probability distribution function - Chi-Squared distribution</summary>
		/// <param name="x">Given point.</param>
		/// <param name="k">Number of degrees of freedom.</param>
		/// <returns>Returns the PDF of Chi-Squared t-distribution.</returns>
		public static double pdfChiSquared(double x, double k) {
			return pdfChiSquaredWithCancel(x, k, 0);
		}
		/// <summary>Probability distribution function - Chi-Squared distribution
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
		/// <param name="x">Given point.</param>
		/// <param name="k">Number of degrees of freedom.</param>
		/// <returns>Returns the PDF of Chi-Squared t-distribution.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.pdfChiSquared(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double pdfChiSquaredWithCancel(double x, double k, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(k)) return Double.NaN;
			k = Math.Round(k);
			if (k < 1.0) return Double.NaN;
			if (x < 0.0) return 0.0;
			if (BinaryRelations.isEqualOrAlmost(x, 0.0)) return 0.0;
			if (k > 200.0)
				return Math.Exp((k/2.0 - 1.0)*Math.Log(x) - x/2.0
						- k/2.0 * 0.69314718055994530942 - SpecialFunctions.logGammaWithCancel(k/2.0, cancelId));
			return ( Math.Pow(x, k/2.0 - 1.0) * Math.Exp(-x/2.0) ) / ( Math.Pow(2, k/2.0) * SpecialFunctions.gammaWithCancel(k / 2.0, cancelId) );
		}
		/// <summary>Cumulative distribution function - Chi-Squared distribution</summary>
		/// <param name="x">Given point.</param>
		/// <param name="k">Number of degrees of freedom.</param>
		/// <returns>Returns the CDF of Chi-Squared distribution.</returns>
		public static double cdfChiSquared(double x, double k) {
			return cdfChiSquaredWithCancel(x, k, 0);
		}
		/// <summary>Cumulative distribution function - Chi-Squared distribution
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
		/// <param name="x">Given point.</param>
		/// <param name="k">Number of degrees of freedom.</param>
		/// <returns>Returns the CDF of Chi-Squared distribution.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.cdfChiSquared(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double cdfChiSquaredWithCancel(double x, double k, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(k)) return Double.NaN;
			k = Math.Round(k);
			if (k < 1.0) return Double.NaN;
			if (x < 0.0) return 0.0;
			if (BinaryRelations.isEqualOrAlmost(x, 0.0)) return 0.0;
			return SpecialFunctions.regularizedGammaLowerPWithCancel(k/2.0, x/2.0, cancelId);
		}
		/// <summary>Quantile function (Inverse cumulative distribution function)
		/// - Chi-Squared distribution</summary>
		/// <param name="p">Probability</param>
		/// <param name="k">Number of degrees of freedom.</param>
		/// <returns>Returns the quantile of Chi-Squared distribution</returns>
		public static double qntChiSquared(double p, double k) {
			return qntChiSquaredWithCancel(p, k, 0);
		}
		/// <summary>Quantile function (Inverse cumulative distribution function)
		/// - Chi-Squared distribution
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
		/// <param name="p">Probability</param>
		/// <param name="k">Number of degrees of freedom.</param>
		/// <returns>Returns the quantile of Chi-Squared distribution</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.qntChiSquared(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double qntChiSquaredWithCancel(double p, double k, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(p)) return Double.NaN;
			if (Double.IsNaN(k)) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(p, 0.0)) return 0.0;
			if (BinaryRelations.isEqualOrAlmost(p, 1.0)) return Double.PositiveInfinity;
			if ((p < 0.0) || (p > 1.0)) return Double.NaN;
			k = Math.Round(k);
			if (k < 1.0) return Double.NaN;
			return 2.0 * SpecialFunctions.inverseRegularizedGammaLowerPWithCancel(k/2.0, p, cancelId);
		}
		/// <summary>Pseudo-random number from Chi-Squared distribution</summary>
		/// <param name="k">Number of degrees of freedom.</param>
		/// <returns>returns Pseudo-random number from Chi-Squared distribution</returns>
		public static double rndChiSquared(double k) {
			return rndChiSquaredWithCancel(k, 0);
		}
		/// <summary>Pseudo-random number from Chi-Squared distribution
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
		/// <param name="k">Number of degrees of freedom.</param>
		/// <returns>returns Pseudo-random number from Chi-Squared distribution</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.rndChiSquared(double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double rndChiSquaredWithCancel(double k, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(k)) return Double.NaN;
			k = Math.Round(k);
			if (k < 1.0) return Double.NaN;
			return qntChiSquaredWithCancel(rndUniformContinuous(readRandomGenerator()), k, cancelId);
		}
		/// <summary>Probability distribution function - Snedecor's F distribution (F-distribution or F-ratio,
		/// also known as Fisher–Snedecor distribution)</summary>
		/// <param name="x">Real value</param>
		/// <param name="d1">Number of degrees of freedom - 1</param>
		/// <param name="d2">Number of degrees of freedom - 2</param>
		/// <returns>Returns the PDF of Snedecor's F distribution (F-distribution or F-ratio,
		/// also known as Fisher–Snedecor distribution)</returns>
		public static double pdfSnedecordF(double x, double d1, double d2) {
			return pdfSnedecordFWithCancel(x, d1, d2, 0);
		}
		/// <summary>Probability distribution function - Snedecor's F distribution (F-distribution or F-ratio,
		/// also known as Fisher–Snedecor distribution)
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
		/// <param name="x">Real value</param>
		/// <param name="d1">Number of degrees of freedom - 1</param>
		/// <param name="d2">Number of degrees of freedom - 2</param>
		/// <returns>Returns the PDF of Snedecor's F distribution (F-distribution or F-ratio,
		/// also known as Fisher–Snedecor distribution)</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.pdfSnedecordF(double,double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double pdfSnedecordFWithCancel(double x, double d1, double d2, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(d1)) return Double.NaN;
			if (Double.IsNaN(d2)) return Double.NaN;
			if (Double.IsInfinity(d1)) return Double.NaN;
			if (Double.IsInfinity(d2)) return Double.NaN;
			if (d1 < 0.0) return Double.NaN;
			if (d2 < 0.0) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(d1, 0.0)) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(d2, 0.0)) return Double.NaN;
			if (x == Double.PositiveInfinity) return 0.0;
			if (x == Double.NegativeInfinity) return 0.0;
			if (x < 0.0) return 0.0;
			if (BinaryRelations.isEqualOrAlmost(x, 0.0)) return 0.0;
			double d1div2 = d1 / 2.0;
			double d2div2 = d2 / 2.0;
			if (d1 + d2 > 200.0) {
				double logRatio = Math.Log(d1) - Math.Log(d2) + Math.Log(x);
				double logSum = logRatio > 0.0 ? logRatio + Math.Log(1.0 + Math.Exp(-logRatio)) : Math.Log(1.0 + Math.Exp(logRatio));
				return Math.Exp(d1div2*logRatio - (d1div2 + d2div2)*logSum - Math.Log(x)
						- SpecialFunctions.logBetaWithCancel(d1div2, d2div2, cancelId));
			}
			return ( ( Math.Pow(d1*x, d1div2) * Math.Pow(d2, d2div2) ) / Math.Pow(d1*x + d2, d1div2 + d2div2 ) ) / ( x * SpecialFunctions.betaWithCancel(d1div2, d2div2, cancelId) );
		}
		/// <summary>Cumulative distribution function - Snedecor's F distribution (F-distribution or F-ratio,
		/// also known as Fisher–Snedecor distribution)</summary>
		/// <param name="x">Real value</param>
		/// <param name="d1">Number of degrees of freedom - 1</param>
		/// <param name="d2">Number of degrees of freedom - 2</param>
		/// <returns>Returns the CDF of Snedecor's F distribution (F-distribution or F-ratio,
		///              also known as Fisher–Snedecor distribution)</returns>
		public static double cdfSnedecordF(double x, double d1, double d2) {
			return cdfSnedecordFWithCancel(x, d1, d2, 0);
		}
		/// <summary>Cumulative distribution function - Snedecor's F distribution (F-distribution or F-ratio,
		/// also known as Fisher–Snedecor distribution)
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
		/// <param name="x">Real value</param>
		/// <param name="d1">Number of degrees of freedom - 1</param>
		/// <param name="d2">Number of degrees of freedom - 2</param>
		/// <returns>Returns the CDF of Snedecor's F distribution (F-distribution or F-ratio,
		///              also known as Fisher–Snedecor distribution)</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.cdfSnedecordF(double,double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double cdfSnedecordFWithCancel(double x, double d1, double d2, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(x)) return Double.NaN;
			if (Double.IsNaN(d1)) return Double.NaN;
			if (Double.IsNaN(d2)) return Double.NaN;
			if (Double.IsInfinity(d1)) return Double.NaN;
			if (Double.IsInfinity(d2)) return Double.NaN;
			if (d1 < 0.0) return Double.NaN;
			if (d2 < 0.0) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(d1, 0.0)) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(d2, 0.0)) return Double.NaN;
			if (x == Double.PositiveInfinity) return 1.0;
			if (x == Double.NegativeInfinity) return 0.0;
			if (x < 0.0) return 0.0;
			if (BinaryRelations.isEqualOrAlmost(x, 0.0)) return 0.0;
			return SpecialFunctions.regularizedBetaWithCancel( d1/2.0, d2/2.0, (d1*x)/(d1*x + d2), cancelId);
		}
		/// <summary>Quantile function (Inverse cumulative distribution function) - Snedecor's F distribution (F-distribution
		/// or F-ratio, also known as Fisher–Snedecor distribution)</summary>
		/// <param name="p">Probability</param>
		/// <param name="d1">Number of degrees of freedom - 1</param>
		/// <param name="d2">Number of degrees of freedom - 2</param>
		/// <returns>Returns the quantile of Snedecor's F distribution (F-distribution or F-ratio,
		///              also known as Fisher–Snedecor distribution)</returns>
		public static double qntSnedecordF(double p, double d1, double d2) {
			return qntSnedecordFWithCancel(p, d1, d2, 0);
		}
		/// <summary>Quantile function (Inverse cumulative distribution function) - Snedecor's F distribution (F-distribution
		/// or F-ratio, also known as Fisher–Snedecor distribution)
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
		/// <param name="p">Probability</param>
		/// <param name="d1">Number of degrees of freedom - 1</param>
		/// <param name="d2">Number of degrees of freedom - 2</param>
		/// <returns>Returns the quantile of Snedecor's F distribution (F-distribution or F-ratio,
		///              also known as Fisher–Snedecor distribution)</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.qntSnedecordF(double,double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double qntSnedecordFWithCancel(double p, double d1, double d2, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(p)) return Double.NaN;
			if (Double.IsNaN(d1)) return Double.NaN;
			if (Double.IsNaN(d2)) return Double.NaN;
			if (Double.IsInfinity(d1)) return Double.NaN;
			if (Double.IsInfinity(d2)) return Double.NaN;
			if (d1 < 0.0) return Double.NaN;
			if (d2 < 0.0) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(d1, 0.0)) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(d2, 0.0)) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(p, 0.0)) return 0.0;
			if (BinaryRelations.isEqualOrAlmost(p, 1.0)) return Double.PositiveInfinity;
			if (p < 0.0) return Double.NaN;
			if (p > 1.0) return Double.NaN;
			double regBetaInv = SpecialFunctions.inverseRegularizedBetaWithCancel(d1/2.0, d2/2.0, p, cancelId);
			return (d2 * regBetaInv) / ( d1 * (1 - regBetaInv) );
		}
		/// <summary>Pseudo-random number from Snedecor's F distribution (F-distribution or F-ratio,
		/// also known as Fisher–Snedecor distribution)</summary>
		/// <param name="d1">Number of degrees of freedom - 1</param>
		/// <param name="d2">Number of degrees of freedom - 2</param>
		/// <returns>Returns Pseudo-random number from Snedecor's F distribution (F-distribution
		///              or F-ratio, also known as Fisher–Snedecor distribution)</returns>
		public static double rndSnedecordF(double d1, double d2) {
			return rndSnedecordFWithCancel(d1, d2, 0);
		}
		/// <summary>Pseudo-random number from Snedecor's F distribution (F-distribution or F-ratio,
		/// also known as Fisher–Snedecor distribution)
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
		/// <param name="d1">Number of degrees of freedom - 1</param>
		/// <param name="d2">Number of degrees of freedom - 2</param>
		/// <returns>Returns Pseudo-random number from Snedecor's F distribution (F-distribution
		///              or F-ratio, also known as Fisher–Snedecor distribution)</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.rndSnedecordF(double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double rndSnedecordFWithCancel(double d1, double d2, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(d1)) return Double.NaN;
			if (Double.IsNaN(d2)) return Double.NaN;
			if (Double.IsInfinity(d1)) return Double.NaN;
			if (Double.IsInfinity(d2)) return Double.NaN;
			if (d1 < 0.0) return Double.NaN;
			if (d2 < 0.0) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(d1, 0.0)) return Double.NaN;
			if (BinaryRelations.isEqualOrAlmost(d2, 0.0)) return Double.NaN;
			return qntSnedecordFWithCancel(rndUniformContinuous(readRandomGenerator()), d1, d2, cancelId);
		}
        /// <summary>Returns random variable value, where random variable is represented by the
        /// token id in the RandomVariable class</summary>
        /// <param name="randomVariableId">Please refer to RandomVariable class.</param>
        /// <returns>Returns random variable value if id is known, otherwise Double.NaN is returned.</returns>
        /// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.RandomVariable"/>
        public static double getRandomVariableValue(int randomVariableId) {
			return getRandomVariableValueWithCancel(randomVariableId, 0);
		}
		/// <summary>Returns random variable value, where random variable is represented by the
		/// token id in the RandomVariable class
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
		/// <param name="randomVariableId">Please refer to RandomVariable class.</param>
		/// <returns>Returns random variable value if id is known, otherwise Double.NaN is returned.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.parsertokens.RandomVariable"/>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.ProbabilityDistributions.getRandomVariableValue(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double getRandomVariableValueWithCancel(int randomVariableId, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			switch (randomVariableId) {
				case RandomVariable.UNIFORM_ID:
					return ProbabilityDistributions.rndUniformContinuous(ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT_ID:
					return ProbabilityDistributions.rndInteger(ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT1_ID:
					return ProbabilityDistributions.rndInteger(-10, 10, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT2_ID:
					return ProbabilityDistributions.rndInteger(-100, 100, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT3_ID:
					return ProbabilityDistributions.rndInteger(-1000, 1000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT4_ID:
					return ProbabilityDistributions.rndInteger(-10000, 10000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT5_ID:
					return ProbabilityDistributions.rndInteger(-100000, 100000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT6_ID:
					return ProbabilityDistributions.rndInteger(-1000000, 1000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT7_ID:
					return ProbabilityDistributions.rndInteger(-10000000, 10000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT8_ID:
					return ProbabilityDistributions.rndInteger(-100000000, 100000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.INT9_ID:
					return ProbabilityDistributions.rndInteger(-1000000000, 1000000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_ID:
					return ProbabilityDistributions.rndInteger(0, 2147483646, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_1_ID:
					return ProbabilityDistributions.rndInteger(0, 10, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_2_ID:
					return ProbabilityDistributions.rndInteger(0, 100, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_3_ID:
					return ProbabilityDistributions.rndInteger(0, 1000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_4_ID:
					return ProbabilityDistributions.rndInteger(0, 10000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_5_ID:
					return ProbabilityDistributions.rndInteger(0, 100000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_6_ID:
					return ProbabilityDistributions.rndInteger(0, 1000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_7_ID:
					return ProbabilityDistributions.rndInteger(0, 10000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_8_ID:
					return ProbabilityDistributions.rndInteger(0, 100000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT0_9_ID:
					return ProbabilityDistributions.rndInteger(0, 1000000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_ID:
					return ProbabilityDistributions.rndInteger(1, 2147483646, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_1_ID:
					return ProbabilityDistributions.rndInteger(1, 10, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_2_ID:
					return ProbabilityDistributions.rndInteger(1, 100, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_3_ID:
					return ProbabilityDistributions.rndInteger(1, 1000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_4_ID:
					return ProbabilityDistributions.rndInteger(1, 10000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_5_ID:
					return ProbabilityDistributions.rndInteger(1, 100000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_6_ID:
					return ProbabilityDistributions.rndInteger(1, 1000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_7_ID:
					return ProbabilityDistributions.rndInteger(1, 10000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_8_ID:
					return ProbabilityDistributions.rndInteger(1, 100000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NAT1_9_ID:
					return ProbabilityDistributions.rndInteger(1, 1000000000, ProbabilityDistributions.readRandomGenerator());
				case RandomVariable.NOR_ID:
					return ProbabilityDistributions.rndNormalWithCancel(0.0, 1.0, ProbabilityDistributions.readRandomGenerator(), cancelId);
			}
			return Double.NaN;
		}
	}
}
