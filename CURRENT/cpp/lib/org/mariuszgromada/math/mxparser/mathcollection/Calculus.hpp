/*
 * @(#)Calculus.hpp        6.2.0    2026-11-29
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

#ifndef ORG_MARIUSZGROMADA_MATH_MXPARSER_MATHCOLLECTION_CALCULUS_H
#define ORG_MARIUSZGROMADA_MATH_MXPARSER_MATHCOLLECTION_CALCULUS_H

#include "org/mariuszgromada/math/mxparser/mXparser.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesStd.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesUser.hpp"
#include <stdexcept>

namespace org::mariuszgromada::math::mxparser::mathcollection {
	class API_VISIBLE Calculus {
	public:
		Calculus() = delete;

		/**
		 * \brief Derivative type specification
		 */
		static constexpr int LEFT_DERIVATIVE = 1;
		/** Selects a right-hand numerical derivative. */
		static constexpr int RIGHT_DERIVATIVE = 2;
		/** Selects the general numerical derivative. */
		static constexpr int GENERAL_DERIVATIVE = 3;

		/**
		 * \brief Trapezoid numerical integration
		 * \param f                   the expression
		 * \param x                   the argument
		 * \param a                   form a ...
		 * \param b                   ... to b
		 * \param eps                 the epsilon (error)
		 * \param maxSteps            the maximum number of steps
		 * \return Integral value as double.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 */
		static double integralTrapezoid(const ExpressionPtr &f, const ArgumentPtr &x, double a, double b, double eps, int maxSteps);
		/**
		 * \brief Trapezoid numerical integration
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
		 * \param f                   the expression
		 * \param x                   the argument
		 * \param a                   form a ...
		 * \param b                   ... to b
		 * \param eps                 the epsilon (error)
		 * \param maxSteps            the maximum number of steps
		 * \return Integral value as double.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
		 * \since 6.2.0
		 * \sa org::mariuszgromada::math::mxparser::mathcollection::Calculus::integralTrapezoid
		 * \sa org::mariuszgromada::math::mxparser::mXparser::cancelCalculation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::resetCalculationCancellation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::acquireCancellationTokenId()
		 * \sa org::mariuszgromada::math::mxparser::mXparser::reserveCancellationTokenId(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::releaseCancellationTokenId(int)
		 * \exception std::invalid_argument if cancelId is outside the supported range
		 */
		static double integralTrapezoidWithCancel(const ExpressionPtr &f, const ArgumentPtr &x, double a, double b, double eps, int maxSteps, int cancelId);
		/**
		 * \brief Numerical derivative at x = x0
		 * \param f                   the expression
		 * \param x                   the argument
		 * \param x0                  at point x = x0
		 * \param derType             derivative type (LEFT_DERIVATIVE, RIGHT_DERIVATIVE,
		 *                                 GENERAL_DERIVATIVE
		 * \param eps                 the epsilon (error)
		 * \param maxSteps            the maximum number of steps
		 * \return Derivative value as double.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 */
		static double derivative(const ExpressionPtr &f, const ArgumentPtr &x, double x0, int derType, double eps, int maxSteps);
		/**
		 * \brief Numerical derivative at x = x0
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
		 * \param f                   the expression
		 * \param x                   the argument
		 * \param x0                  at point x = x0
		 * \param derType             derivative type (LEFT_DERIVATIVE, RIGHT_DERIVATIVE,
		 *                                 GENERAL_DERIVATIVE
		 * \param eps                 the epsilon (error)
		 * \param maxSteps            the maximum number of steps
		 * \return Derivative value as double.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
		 * \since 6.2.0
		 * \sa org::mariuszgromada::math::mxparser::mathcollection::Calculus::derivative
		 * \sa org::mariuszgromada::math::mxparser::mXparser::cancelCalculation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::resetCalculationCancellation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::acquireCancellationTokenId()
		 * \sa org::mariuszgromada::math::mxparser::mXparser::reserveCancellationTokenId(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::releaseCancellationTokenId(int)
		 * \exception std::invalid_argument if cancelId is outside the supported range
		 */
		static double derivativeWithCancel(const ExpressionPtr &f, const ArgumentPtr &x, double x0, int derType, double eps, int maxSteps, int cancelId);
		/**
		 * \brief Numerical n-th derivative at x = x0 (you should avoid calculation
		 * of derivatives with order higher than 2).
		 * \param f                   the expression
		 * \param n                   the deriviative order
		 * \param x                   the argument
		 * \param x0                  at point x = x0
		 * \param derType             derivative type (LEFT_DERIVATIVE, RIGHT_DERIVATIVE,
		 *                                 GENERAL_DERIVATIVE
		 * \param eps                 the epsilon (error)
		 * \param maxSteps            the maximum number of steps
		 * \return Derivative value as double.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 */
		static double derivativeNth(const ExpressionPtr &f, double n, const ArgumentPtr &x, double x0, int derType, double eps, int maxSteps);
		/**
		 * \brief Numerical n-th derivative at x = x0 (you should avoid calculation
		 * of derivatives with order higher than 2).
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
		 * \param f                   the expression
		 * \param n                   the deriviative order
		 * \param x                   the argument
		 * \param x0                  at point x = x0
		 * \param derType             derivative type (LEFT_DERIVATIVE, RIGHT_DERIVATIVE,
		 *                                 GENERAL_DERIVATIVE
		 * \param eps                 the epsilon (error)
		 * \param maxSteps            the maximum number of steps
		 * \return Derivative value as double.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
		 * \since 6.2.0
		 * \sa org::mariuszgromada::math::mxparser::mathcollection::Calculus::derivativeNth
		 * \sa org::mariuszgromada::math::mxparser::mXparser::cancelCalculation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::resetCalculationCancellation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::acquireCancellationTokenId()
		 * \sa org::mariuszgromada::math::mxparser::mXparser::reserveCancellationTokenId(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::releaseCancellationTokenId(int)
		 * \exception std::invalid_argument if cancelId is outside the supported range
		 */
		static double derivativeNthWithCancel(const ExpressionPtr &f, double n, const ArgumentPtr &x, double x0, int derType, double eps, int maxSteps, int cancelId);
		/**
		 * \brief Forward difference(1) operator (at x = x0)
		 * \param f                   the expression
		 * \param x                   the argument name
		 * \param x0                  x = x0
		 * \return Forward difference(1) value calculated at x0.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 */
		static double forwardDifference(const ExpressionPtr &f, const ArgumentPtr &x, double x0);
		/**
		 * \brief Forward difference(1) operator (at current value of argument x)
		 * \param f                   the expression
		 * \param x                   the argument name
		 * \return Forward difference(1) value calculated at the current value of argument x.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 */
		static double forwardDifference(const ExpressionPtr &f, const ArgumentPtr &x);
		/**
		 * \brief Backward difference(1) operator (at x = x0).
		 * \param f                   the expression
		 * \param x                   the argument name
		 * \param x0                  x = x0
		 * \return Backward difference value calculated at x0.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 */
		static double backwardDifference(const ExpressionPtr &f, const ArgumentPtr &x, double x0);
		/**
		 * \brief Backward difference(1) operator (at current value of argument x)
		 * \param f                   the expression
		 * \param x                   the argument name
		 * \return Backward difference(1) value calculated at the current value of argument x.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 */
		static double backwardDifference(const ExpressionPtr &f, const ArgumentPtr &x);
		/**
		 * \brief Forward difference(h) operator (at x = x0)
		 * \param f                   the expression
		 * \param h                   the difference
		 * \param x                   the argument name
		 * \param x0                  x = x0
		 * \return Forward difference(h) value calculated at x0.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 */
		static double forwardDifference(const ExpressionPtr &f, double h, const ArgumentPtr &x, double x0);
		/**
		 * \brief Forward difference(h) operator (at the current value of the argument x)
		 * \param f                   the expression
		 * \param h                   the difference
		 * \param x                   the argument name
		 * \return Forward difference(h) value calculated at the current value of the argument x.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 */
		static double forwardDifference(const ExpressionPtr &f, double h, const ArgumentPtr &x);
		/**
		 * \brief Forward difference(h) operator (at the current value of the argument x)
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
		 * \param f                   the expression
		 * \param h                   the difference
		 * \param x                   the argument name
		 * \return Forward difference(h) value calculated at the current value of the argument x.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 * \param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
		 * \since 6.2.0
		 * \sa org::mariuszgromada::math::mxparser::mathcollection::Calculus::forwardDifference
		 * \sa org::mariuszgromada::math::mxparser::mXparser::cancelCalculation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::resetCalculationCancellation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::acquireCancellationTokenId()
		 * \sa org::mariuszgromada::math::mxparser::mXparser::reserveCancellationTokenId(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::releaseCancellationTokenId(int)
		 * \exception std::invalid_argument if cancelId is outside the supported range
		 */
		static double forwardDifferenceWithCancel(const ExpressionPtr &f, double h, const ArgumentPtr &x, int cancelId);
		/**
		 * \brief Backward difference(h) operator (at x = x0)
		 * \param f                   the expression
		 * \param h                   the difference
		 * \param x                   the argument name
		 * \param x0                  x = x0
		 * \return Backward difference(h) value calculated at x0.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 */
		static double backwardDifference(const ExpressionPtr &f, double h, const ArgumentPtr &x, double x0);
		/**
		 * \brief Backward difference(h) operator (at the current value of the argument x)
		 * \param f                   the expression
		 * \param h                   the difference
		 * \param x                   the argument name
		 * \return Backward difference(h) value calculated at the current value of the argument x.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 */
		static double backwardDifference(const ExpressionPtr &f, double h, const ArgumentPtr &x);
		/**
		 * \brief Backward difference(h) operator (at the current value of the argument x)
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
		 * \param f                   the expression
		 * \param h                   the difference
		 * \param x                   the argument name
		 * \return Backward difference(h) value calculated at the current value of the argument x.
		 * \sa org::mariuszgromada::math::mxparser::Expression
		 * \sa org::mariuszgromada::math::mxparser::Argument
		 * \param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
		 * \since 6.2.0
		 * \sa org::mariuszgromada::math::mxparser::mathcollection::Calculus::backwardDifference
		 * \sa org::mariuszgromada::math::mxparser::mXparser::cancelCalculation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::resetCalculationCancellation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::acquireCancellationTokenId()
		 * \sa org::mariuszgromada::math::mxparser::mXparser::reserveCancellationTokenId(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::releaseCancellationTokenId(int)
		 * \exception std::invalid_argument if cancelId is outside the supported range
		 */
		static double backwardDifferenceWithCancel(const ExpressionPtr &f, double h, const ArgumentPtr &x, int cancelId);
		/**
		 * \brief Brent solver (Brent root finder)
		 * \param f  Function given in the Expression form
		 * \param x  Argument
		 * \param a  Left limit
		 * \param b  Right limit
		 * \param eps      Epsilon value (accuracy)
		 * \param maxSteps Maximum number of iterations
		 * \return Function root - if found, otherwise Double.NaN.
		 */
		static double solveBrent(const ExpressionPtr &f, const ArgumentPtr &x, double a, double b, double eps, double maxSteps);
		/**
		 * \brief Brent solver (Brent root finder)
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
		 * \param f  Function given in the Expression form
		 * \param x  Argument
		 * \param a  Left limit
		 * \param b  Right limit
		 * \param eps      Epsilon value (accuracy)
		 * \param maxSteps Maximum number of iterations
		 * \return Function root - if found, otherwise Double.NaN.
		 * \param cancelId cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID
		 * \since 6.2.0
		 * \sa org::mariuszgromada::math::mxparser::mathcollection::Calculus::solveBrent
		 * \sa org::mariuszgromada::math::mxparser::mXparser::cancelCalculation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::resetCalculationCancellation(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::acquireCancellationTokenId()
		 * \sa org::mariuszgromada::math::mxparser::mXparser::reserveCancellationTokenId(int)
		 * \sa org::mariuszgromada::math::mxparser::mXparser::releaseCancellationTokenId(int)
		 * \exception std::invalid_argument if cancelId is outside the supported range
		 */
		static double solveBrentWithCancel(const ExpressionPtr &f, const ArgumentPtr &x, double a, double b, double eps, double maxSteps, int cancelId);

	private:
		static double integralTrapezoidWithCancelInternal(const ExpressionPtr &f, const ArgumentPtr &x, double a, double b, double eps, int maxSteps, int cancelId);
		static double derivativeWithCancelInternal(const ExpressionPtr &f, const ArgumentPtr &x, double x0, int derType, double eps, int maxSteps, int cancelId);
		static double derivativeNthWithCancelInternal(const ExpressionPtr &f, double n, const ArgumentPtr &x, double x0, int derType, double eps, int maxSteps, int cancelId);
		static double forwardDifferenceAtCurrentValue(const ExpressionPtr &f, const ArgumentPtr &x);
		static double backwardDifferenceAtCurrentValue(const ExpressionPtr &f, const ArgumentPtr &x);
		static double forwardDifferenceAt(const ExpressionPtr &f, double h, const ArgumentPtr &x, double x0);
		static double backwardDifferenceAt(const ExpressionPtr &f, double h, const ArgumentPtr &x, double x0);
		static double forwardDifferenceWithCancelInternal(const ExpressionPtr &f, double h, const ArgumentPtr &x, int cancelId);
		static double backwardDifferenceWithCancelInternal(const ExpressionPtr &f, double h, const ArgumentPtr &x, int cancelId);
		static double solveBrentWithCancelInternal(const ExpressionPtr &f, const ArgumentPtr &x, double a, double b, double eps, double maxSteps, int cancelId);
	};
} // namespace org::mariuszgromada::math::mxparser::mathcollection

#endif // ORG_MARIUSZGROMADA_MATH_MXPARSER_MATHCOLLECTION_CALCULUS_H