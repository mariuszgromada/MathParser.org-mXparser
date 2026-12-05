/*
 * @(#)Calculus.cs        6.2.0    2026-12-02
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

namespace org.mariuszgromada.math.mxparser.mathcollection {
	/// <summary>Calculus - numerical integration, differentiation, etc...</summary>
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
	public sealed class Calculus {
		/// <summary>Derivative type specification</summary>
		public const int LEFT_DERIVATIVE = 1;
		/// <summary>Selects a right-hand numerical derivative.</summary>
		public const int RIGHT_DERIVATIVE = 2;
		/// <summary>Selects the general numerical derivative.</summary>
		public const int GENERAL_DERIVATIVE = 3;
		/// <summary>Trapezoid numerical integration</summary>
		/// <param name="f">the expression</param>
		/// <param name="x">the argument</param>
		/// <param name="a">form a ...</param>
		/// <param name="b">... to b</param>
		/// <param name="eps">the epsilon (error)</param>
		/// <param name="maxSteps">the maximum number of steps</param>
		/// <returns>Integral value as double.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		public static double integralTrapezoid(Expression f, Argument x, double a, double b,
				double eps, int maxSteps) {
			return integralTrapezoidWithCancel(f, x, a, b, eps, maxSteps, 0);
		}
		/// <summary>Trapezoid numerical integration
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
		/// <param name="x">the argument</param>
		/// <param name="a">form a ...</param>
		/// <param name="b">... to b</param>
		/// <param name="eps">the epsilon (error)</param>
		/// <param name="maxSteps">the maximum number of steps</param>
		/// <returns>Integral value as double.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.Calculus.integralTrapezoid(Expression,Argument,double,double,double,int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double integralTrapezoidWithCancel(Expression f, Argument x, double a, double b,
				double eps, int maxSteps, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return integralTrapezoidWithCancelInternal(f, x, a, b, eps, maxSteps, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => integralTrapezoidWithCancelInternal(f, x, a, b, eps, maxSteps, cancelId));
		}

		private static double integralTrapezoidWithCancelInternal(Expression f, Argument x, double a, double b,
				double eps, int maxSteps, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(a) || Double.IsInfinity(a) || Double.IsNaN(b) || Double.IsInfinity(b)
					|| Double.IsNaN(eps) || Double.IsInfinity(eps) || eps < 0)
				return Double.NaN;
			double h = 0.5 * (b-a);
			double fa = MathFunctions.getFunctionValueWithCancel(f, x, a, cancelId);
			double fb = MathFunctions.getFunctionValueWithCancel(f, x, b, cancelId);
			double fah = MathFunctions.getFunctionValueWithCancel(f, x, a + h, cancelId);
			double ft;
			double s = fa + fb + 2 * fah;
			double intF = s * h * 0.5;
			if (Double.IsNaN(s) || Double.IsInfinity(s)) return intF;
			double intFprev = 0;
			double t = a;
			int i, j;
			int n = 1;
			for (i = 1; i <= maxSteps; i++) {
				if (n > int.MaxValue / 2)
					break;
				n += n;
				t = a + 0.5*h;
				intFprev = intF;
				for (j = 1; j <= n; j++) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					ft = MathFunctions.getFunctionValueWithCancel(f, x, t, cancelId);
					s += 2 * ft;
					if (Double.IsNaN(s) || Double.IsInfinity(s)) return s * (h * 0.5) * 0.5;
					t += h;
				}
				h *= 0.5;
				intF = s * h * 0.5;
				if (Math.Abs(intF - intFprev) <= eps)
					return intF;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			return intF;
		}
		/// <summary>Numerical derivative at x = x0</summary>
		/// <param name="f">the expression</param>
		/// <param name="x">the argument</param>
		/// <param name="x0">at point x = x0</param>
		/// <param name="derType">derivative type (LEFT_DERIVATIVE, RIGHT_DERIVATIVE,
		///                                 GENERAL_DERIVATIVE</param>
		/// <param name="eps">the epsilon (error)</param>
		/// <param name="maxSteps">the maximum number of steps</param>
		/// <returns>Derivative value as double.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		public static double derivative(Expression f, Argument x, double x0,
				int derType, double eps, int maxSteps) {
			return derivativeWithCancel(f, x, x0, derType, eps, maxSteps, 0);
		}
		/// <summary>Numerical derivative at x = x0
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
		/// <param name="x">the argument</param>
		/// <param name="x0">at point x = x0</param>
		/// <param name="derType">derivative type (LEFT_DERIVATIVE, RIGHT_DERIVATIVE,
		///                                 GENERAL_DERIVATIVE</param>
		/// <param name="eps">the epsilon (error)</param>
		/// <param name="maxSteps">the maximum number of steps</param>
		/// <returns>Derivative value as double.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.Calculus.derivative(Expression,Argument,double,int,double,int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double derivativeWithCancel(Expression f, Argument x, double x0,
				int derType, double eps, int maxSteps, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return derivativeWithCancelInternal(f, x, x0, derType, eps, maxSteps, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => derivativeWithCancelInternal(f, x, x0, derType, eps, maxSteps, cancelId));
		}

		private static double derivativeWithCancelInternal(Expression f, Argument x, double x0,
				int derType, double eps, int maxSteps, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			const double START_DX = 0.1;
			int step = 0;
			double error = 2.0*eps;
			double y0 = 0.0;
			double derF = 0.0;
			double derFprev = 0.0;
			double dx = 0.0;
			if (derType == LEFT_DERIVATIVE)
				dx = -START_DX;
			else
				dx = START_DX;
			double dy = 0.0;
			if ( (derType == LEFT_DERIVATIVE) || (derType == RIGHT_DERIVATIVE) ) {
				y0 = MathFunctions.getFunctionValueWithCancel(f, x, x0, cancelId);
				dy = MathFunctions.getFunctionValueWithCancel(f, x, x0+dx, cancelId) - y0;
				derF = dy/dx;
			} else
				derF = ( MathFunctions.getFunctionValueWithCancel(f, x, x0+dx, cancelId) - MathFunctions.getFunctionValueWithCancel(f, x, x0-dx, cancelId) ) / (2.0*dx);
			do {
				derFprev = derF;
				dx = dx/2.0;
				if ( (derType == LEFT_DERIVATIVE) || (derType == RIGHT_DERIVATIVE) ) {
					dy = MathFunctions.getFunctionValueWithCancel(f, x, x0+dx, cancelId) - y0;
					derF = dy/dx;
				} else
					derF = ( MathFunctions.getFunctionValueWithCancel(f, x, x0+dx, cancelId) - MathFunctions.getFunctionValueWithCancel(f, x, x0-dx, cancelId) ) / (2.0*dx);
				error = Math.Abs(derF - derFprev);
				step++;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			} while ( (step < maxSteps) && ( (error > eps) || Double.IsNaN(derF) ));
			return derF;
		}
		/// <summary>Numerical n-th derivative at x = x0 (you should avoid calculation
		/// of derivatives with order higher than 2).</summary>
		/// <param name="f">the expression</param>
		/// <param name="n">the deriviative order</param>
		/// <param name="x">the argument</param>
		/// <param name="x0">at point x = x0</param>
		/// <param name="derType">derivative type (LEFT_DERIVATIVE, RIGHT_DERIVATIVE,
		///                                 GENERAL_DERIVATIVE</param>
		/// <param name="eps">the epsilon (error)</param>
		/// <param name="maxSteps">the maximum number of steps</param>
		/// <returns>Derivative value as double.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		public static double derivativeNth(Expression f, double n, Argument x,
				double x0, int derType, double eps, int maxSteps) {
			return derivativeNthWithCancel(f, n, x, x0, derType, eps, maxSteps, 0);
		}
		/// <summary>Numerical n-th derivative at x = x0 (you should avoid calculation
		/// of derivatives with order higher than 2).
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
		/// <param name="n">the deriviative order</param>
		/// <param name="x">the argument</param>
		/// <param name="x0">at point x = x0</param>
		/// <param name="derType">derivative type (LEFT_DERIVATIVE, RIGHT_DERIVATIVE,
		///                                 GENERAL_DERIVATIVE</param>
		/// <param name="eps">the epsilon (error)</param>
		/// <param name="maxSteps">the maximum number of steps</param>
		/// <returns>Derivative value as double.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.Calculus.derivativeNth(Expression,double,Argument,double,int,double,int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double derivativeNthWithCancel(Expression f, double n, Argument x,
				double x0, int derType, double eps, int maxSteps, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return derivativeNthWithCancelInternal(f, n, x, x0, derType, eps, maxSteps, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => derivativeNthWithCancelInternal(f, n, x, x0, derType, eps, maxSteps, cancelId));
		}

		private static double derivativeNthWithCancelInternal(Expression f, double n, Argument x,
				double x0, int derType, double eps, int maxSteps, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(n) || Double.IsInfinity(n) || n < 0) return Double.NaN;
			n = Math.Round(n);
			if (n >= int.MaxValue)
				return Double.NaN;
			int step = 0;
			double error = 2*eps;
			double derFprev = 0;
			double dx = 0.01;
			double derF = 0;
			if (derType == RIGHT_DERIVATIVE)
				for (int i = 0; i <= n; i++) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					derF += MathFunctions.binomCoeffWithCancel(-1,n-i, cancelId) * MathFunctions.binomCoeffWithCancel(n,i, cancelId) * MathFunctions.getFunctionValueWithCancel(f,x,x0+i*dx, cancelId);
				}
			else
				for (int i = 0; i <= n; i++) {
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
					derF += MathFunctions.binomCoeffWithCancel(-1,i, cancelId)*MathFunctions.binomCoeffWithCancel(n,i, cancelId) * MathFunctions.getFunctionValueWithCancel(f,x,x0-i*dx, cancelId);
				}
			derF = derF / Math.Pow(dx, n);
			do {
				derFprev = derF;
				dx = dx/2.0;
				derF = 0;
				if (derType == RIGHT_DERIVATIVE)
					for (int i = 0; i <= n; i++) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						derF += MathFunctions.binomCoeffWithCancel(-1,n-i, cancelId) * MathFunctions.binomCoeffWithCancel(n,i, cancelId) * MathFunctions.getFunctionValueWithCancel(f,x,x0+i*dx, cancelId);
					}
				else
					for (int i = 0; i <= n; i++) {
						if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
						derF += MathFunctions.binomCoeffWithCancel(-1,i, cancelId)*MathFunctions.binomCoeffWithCancel(n,i, cancelId) * MathFunctions.getFunctionValueWithCancel(f,x,x0-i*dx, cancelId);
					}
				derF = derF / Math.Pow(dx, n);
				error = Math.Abs(derF - derFprev);
				step++;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			} while ( (step < maxSteps) && ( (error > eps) || Double.IsNaN(derF) ));
			return derF;
		}
		/// <summary>Forward difference(1) operator (at x = x0)</summary>
		/// <param name="f">the expression</param>
		/// <param name="x">the argument name</param>
		/// <param name="x0">x = x0</param>
		/// <returns>Forward difference(1) value calculated at x0.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double forwardDifference(Expression f, Argument x, double x0) {
			return forwardDifference(f, 1, x, x0);
		}
		/// <summary>Forward difference(1) operator (at current value of argument x)</summary>
		/// <param name="f">the expression</param>
		/// <param name="x">the argument name</param>
		/// <returns>Forward difference(1) value calculated at the current value of argument x.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double forwardDifference(Expression f, Argument x) {
			if (EvaluationContext.hasActiveOperation())
				return forwardDifferenceAtCurrentValue(f, x);
			return EvaluationContext.calculateNumerical(f, () => forwardDifferenceAtCurrentValue(f, x));
		}

		private static double forwardDifferenceAtCurrentValue(Expression f, Argument x) {
			double xb = x.getArgumentValue();
			if (Double.IsNaN(xb))
				return Double.NaN;
			double fv = f.calculate();
			x.setArgumentValue(xb + 1);
			try {
				return f.calculate() - fv;
			} finally {
				x.setArgumentValue(xb);
			}
		}
		/// <summary>Backward difference(1) operator (at x = x0).</summary>
		/// <param name="f">the expression</param>
		/// <param name="x">the argument name</param>
		/// <param name="x0">x = x0</param>
		/// <returns>Backward difference value calculated at x0.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double backwardDifference(Expression f, Argument x, double x0) {
			return backwardDifference(f, 1, x, x0);
		}
		/// <summary>Backward difference(1) operator (at current value of argument x)</summary>
		/// <param name="f">the expression</param>
		/// <param name="x">the argument name</param>
		/// <returns>Backward difference(1) value calculated at the current value of argument x.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double backwardDifference(Expression f, Argument x) {
			if (EvaluationContext.hasActiveOperation())
				return backwardDifferenceAtCurrentValue(f, x);
			return EvaluationContext.calculateNumerical(f, () => backwardDifferenceAtCurrentValue(f, x));
		}

		private static double backwardDifferenceAtCurrentValue(Expression f, Argument x) {
			double xb = x.getArgumentValue();
			if (Double.IsNaN(xb))
				return Double.NaN;
			double fv = f.calculate();
			x.setArgumentValue(xb - 1);
			try {
				return fv - f.calculate();
			} finally {
				x.setArgumentValue(xb);
			}
		}
		/// <summary>Forward difference(h) operator (at x = x0)</summary>
		/// <param name="f">the expression</param>
		/// <param name="h">the difference</param>
		/// <param name="x">the argument name</param>
		/// <param name="x0">x = x0</param>
		/// <returns>Forward difference(h) value calculated at x0.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double forwardDifference(Expression f, double h, Argument x, double x0) {
			if (EvaluationContext.hasActiveOperation())
				return forwardDifferenceAt(f, h, x, x0);
			return EvaluationContext.calculateNumerical(f, () => forwardDifferenceAt(f, h, x, x0));
		}

		private static double forwardDifferenceAt(Expression f, double h, Argument x, double x0) {
			if (Double.IsNaN(x0))
				return Double.NaN;
			double xb = x.getArgumentValue();
			try {
				return MathFunctions.getFunctionValue(f, x, x0+h) - MathFunctions.getFunctionValue(f, x, x0);
			} finally {
				x.setArgumentValue(xb);
			}
		}
		/// <summary>Forward difference(h) operator (at the current value of the argument x)</summary>
		/// <param name="f">the expression</param>
		/// <param name="h">the difference</param>
		/// <param name="x">the argument name</param>
		/// <returns>Forward difference(h) value calculated at the current value of the argument x.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double forwardDifference(Expression f, double h, Argument x) {
			return forwardDifferenceWithCancel(f, h, x, 0);
		}
		/// <summary>Forward difference(h) operator (at the current value of the argument x)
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
		/// <param name="f">the expression</param>
		/// <param name="h">the difference</param>
		/// <param name="x">the argument name</param>
		/// <returns>Forward difference(h) value calculated at the current value of the argument x.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.Calculus.forwardDifference(Expression,double,Argument)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double forwardDifferenceWithCancel(Expression f, double h, Argument x, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return forwardDifferenceWithCancelInternal(f, h, x, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => forwardDifferenceWithCancelInternal(f, h, x, cancelId));
		}

		private static double forwardDifferenceWithCancelInternal(Expression f, double h, Argument x, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			double xb = x.getArgumentValueWithCancel(cancelId);
			if (Double.IsNaN(xb))
				return Double.NaN;
			double fv = f.calculateWithCancel(cancelId);
			x.setArgumentValue(xb + h);
			try {
				return f.calculateWithCancel(cancelId) - fv;
			} finally {
				x.setArgumentValue(xb);
			}
		}
		/// <summary>Backward difference(h) operator (at x = x0)</summary>
		/// <param name="f">the expression</param>
		/// <param name="h">the difference</param>
		/// <param name="x">the argument name</param>
		/// <param name="x0">x = x0</param>
		/// <returns>Backward difference(h) value calculated at x0.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double backwardDifference(Expression f, double h, Argument x, double x0) {
			if (EvaluationContext.hasActiveOperation())
				return backwardDifferenceAt(f, h, x, x0);
			return EvaluationContext.calculateNumerical(f, () => backwardDifferenceAt(f, h, x, x0));
		}

		private static double backwardDifferenceAt(Expression f, double h, Argument x, double x0) {
			if (Double.IsNaN(x0))
				return Double.NaN;
			double xb = x.getArgumentValue();
			try {
				return MathFunctions.getFunctionValue(f, x, x0) - MathFunctions.getFunctionValue(f, x, x0-h);
			} finally {
				x.setArgumentValue(xb);
			}
		}
		/// <summary>Backward difference(h) operator (at the current value of the argument x)</summary>
		/// <param name="f">the expression</param>
		/// <param name="h">the difference</param>
		/// <param name="x">the argument name</param>
		/// <returns>Backward difference(h) value calculated at the current value of the argument x.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		public static double backwardDifference(Expression f, double h, Argument x) {
			return backwardDifferenceWithCancel(f, h, x, 0);
		}
		/// <summary>Backward difference(h) operator (at the current value of the argument x)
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
		/// <param name="f">the expression</param>
		/// <param name="h">the difference</param>
		/// <param name="x">the argument name</param>
		/// <returns>Backward difference(h) value calculated at the current value of the argument x.</returns>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.Calculus.backwardDifference(Expression,double,Argument)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double backwardDifferenceWithCancel(Expression f, double h, Argument x, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return backwardDifferenceWithCancelInternal(f, h, x, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => backwardDifferenceWithCancelInternal(f, h, x, cancelId));
		}

		private static double backwardDifferenceWithCancelInternal(Expression f, double h, Argument x, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			double xb = x.getArgumentValueWithCancel(cancelId);
			if (Double.IsNaN(xb))
				return Double.NaN;
			double fv = f.calculateWithCancel(cancelId);
			x.setArgumentValue(xb - h);
			try {
				return fv - f.calculateWithCancel(cancelId);
			} finally {
				x.setArgumentValue(xb);
			}
		}
		/// <summary>Brent solver (Brent root finder)</summary>
		/// <param name="f">Function given in the Expression form</param>
		/// <param name="x">Argument</param>
		/// <param name="a">Left limit</param>
		/// <param name="b">Right limit</param>
		/// <param name="eps">Epsilon value (accuracy)</param>
		/// <param name="maxSteps">Maximum number of iterations</param>
		/// <returns>Function root - if found, otherwise Double.NaN.</returns>
		public static double solveBrent(Expression f, Argument x, double a, double b, double eps, double maxSteps) {
			return solveBrentWithCancel(f, x, a, b, eps, maxSteps, 0);
		}
		/// <summary>Brent solver (Brent root finder)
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
		/// <param name="f">Function given in the Expression form</param>
		/// <param name="x">Argument</param>
		/// <param name="a">Left limit</param>
		/// <param name="b">Right limit</param>
		/// <param name="eps">Epsilon value (accuracy)</param>
		/// <param name="maxSteps">Maximum number of iterations</param>
		/// <returns>Function root - if found, otherwise Double.NaN.</returns>
		/// <param name="cancelId">cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID</param>
		/// <exception cref="System.ArgumentOutOfRangeException">if cancelId is outside the supported range</exception>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mathcollection.Calculus.solveBrent(Expression,Argument,double,double,double,double)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.cancelCalculation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.resetCalculationCancellation(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.acquireCancellationTokenId()"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.reserveCancellationTokenId(int)"/>
		/// <seealso cref="org.mariuszgromada.math.mxparser.mXparser.releaseCancellationTokenId(int)"/>
		/// <remarks><para>Since: 6.2.0</para></remarks>
		public static double solveBrentWithCancel(Expression f, Argument x, double a, double b, double eps, double maxSteps, int cancelId) {
			if (EvaluationContext.hasActiveOperation())
				return solveBrentWithCancelInternal(f, x, a, b, eps, maxSteps, cancelId);
			return EvaluationContext.calculateNumerical(f,
					() => solveBrentWithCancelInternal(f, x, a, b, eps, maxSteps, cancelId));
		}

		private static double solveBrentWithCancelInternal(Expression f, Argument x, double a, double b, double eps, double maxSteps, int cancelId) {
			if (cancelId < 0 || cancelId > mXparser.MAX_CANCELLATION_TOKEN_ID)
				throw new ArgumentOutOfRangeException("cancelId", "cancelId out of range");
			if (Double.IsNaN(maxSteps) || Double.IsInfinity(maxSteps) || maxSteps > int.MaxValue) return Double.NaN;
			double fa, fb, fc, fs, c, c0, c1, c2;
			double tmp, d, s;
			bool mflag;
			int iter;
			/*
			 * If b is lower than a, swap the endpoints.
			 */
			if (b < a) {
				tmp = a;
				a = b;
				b = tmp;
			}
			fa = MathFunctions.getFunctionValueWithCancel(f, x, a, cancelId);
			fb = MathFunctions.getFunctionValueWithCancel(f, x, b, cancelId);
			/*
			 * If already root then no need to solve
			 */
			if (MathFunctions.abs(fa) <= eps) return a;
			if (MathFunctions.abs(fb) <= eps) return b;
			if (b == a) return Double.NaN;
			if (Double.IsNaN(fa) || Double.IsNaN(fb)) {
				// Preserve the existing fast return when a cancelled bound leaves NaN samples.
				if (mXparser.isCalculationCancelled(cancelId))
					return MathFunctions.roundWithCancel(b, MathFunctions.decimalDigitsBefore(eps) - 1, cancelId);
				return Double.NaN;
			}
			/*
			 * If root not bracketed the perform random search
			 */
			if ((fa < 0) == (fb < 0)) {
				bool rndflag = false;
				double ap, bp;
				for (int i = 0; i < maxSteps; i++) {
					ap = ProbabilityDistributions.rndUniformContinuous(a, b);
					bp = ProbabilityDistributions.rndUniformContinuous(a, b);
					if (bp < ap) {
						tmp = ap;
						ap = bp;
						bp = tmp;
					}
					fa = MathFunctions.getFunctionValueWithCancel(f, x, ap, cancelId);
					fb = MathFunctions.getFunctionValueWithCancel(f, x, bp, cancelId);
					if (MathFunctions.abs(fa) <= eps) return ap;
					if (MathFunctions.abs(fb) <= eps) return bp;
					if (!Double.IsNaN(fa) && !Double.IsNaN(fb) && (fa < 0) != (fb < 0)) {
						rndflag = true;
						a = ap;
						b = bp;
						break;
					}
					if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
				}
				if (!rndflag) return Double.NaN;
			}
			if (MathFunctions.abs(fa) < MathFunctions.abs(fb)) {
				tmp = a;
				a = b;
				b = tmp;
				tmp = fa;
				fa = fb;
				fb = tmp;
			}
			c = a;
			d = c;
			fc = MathFunctions.getFunctionValueWithCancel(f, x, c, cancelId);
			mflag = true;
			iter = 0;
			/*
			 * Perform actual Brent algorithm
			 */
			while ((MathFunctions.abs(fb) > eps) && (MathFunctions.abs(b - a) > eps) && (iter < maxSteps)) {
				if ((fa != fc) && (fb != fc)) {
					c0 = (a * fb * fc) / ((fa - fb) * (fa - fc));
					c1 = (b * fa * fc) / ((fb - fa) * (fb - fc));
					c2 = (c * fa * fb) / ((fc - fa) * (fc - fb));
					s = c0 + c1 + c2;
				} else
					s = b - (fb * (b - a)) / (fb - fa);
				double limit = 0.75 * a + 0.25 * b;
				if (Double.IsNaN(s) || Double.IsInfinity(s) || s <= Math.Min(limit, b) || s >= Math.Max(limit, b) ||
						(mflag && MathFunctions.abs(s - b) >= (MathFunctions.abs(b - c) / 2)) ||
						(!mflag && MathFunctions.abs(s - b) >= (MathFunctions.abs(c - d) / 2))) {
					s = 0.5 * a + 0.5 * b;
					if (s == a || s == b) return Double.NaN;
					mflag = true;
				} else
					mflag = false;
				fs = MathFunctions.getFunctionValueWithCancel(f, x, s, cancelId);
				if (Double.IsNaN(fs)) return Double.NaN;
				d = c;
				c = b;
				fc = fb;
				if ((fa < 0) != (fs < 0)) {
					b = s;
					fb = fs;
				} else {
					a = s;
					fa = fs;
				}
				if (MathFunctions.abs(fa) < MathFunctions.abs(fb)) {
					tmp = a;
					a = b;
					b = tmp;
					tmp = fa;
					fa = fb;
					fb = tmp;
				}
				iter++;
				if (mXparser.isCalculationCancelled(cancelId)) return Double.NaN;
			}
			if (MathFunctions.abs(fb) <= eps || MathFunctions.abs(b - a) <= eps) return b;
			return Double.NaN;
		}
	}
}
