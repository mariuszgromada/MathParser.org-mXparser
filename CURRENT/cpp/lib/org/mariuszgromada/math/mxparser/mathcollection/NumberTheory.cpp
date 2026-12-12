/*
 * @(#)NumberTheory.cpp        6.2.0    2026-12-02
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

#include "org/mariuszgromada/math/mxparser/NativeNumericConversion.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/NumberTheory.hpp"
#include "org/mariuszgromada/math/mxparser/EvaluationContext.hpp"
// --------------------------------------------------------------------------
#include "org/mariuszgromada/math/mxparser/aliases/AliasesFunctionsStd.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/BinaryRelations.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/BooleanAlgebra.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/MathFunctions.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/PrimesCache.hpp"
#include "org/mariuszgromada/math/mxparser/mXparser.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/ConstantValue.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/ParserSymbol.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/Array.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/BigDecimal.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/Double.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/List.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/Math.hpp"
#include <algorithm>
#include <cstdio>
#include <limits>
#include <optional>
#include <stdexcept>

namespace org::mariuszgromada::math::mxparser::mathcollection {
	using namespace org::mariuszgromada::math::mxparser;
	using namespace org::mariuszgromada::math::mxparser::wrapper;
	using namespace org::mariuszgromada::math::mxparser::parsertokens;
	using namespace org::mariuszgromada::math::mxparser::mathcollection;

	API_VISIBLE void NumberTheory::setToFractionInitSearchSize(Long n) {
		if (n >= 0) TO_FRACTION_INIT_SEARCH_SIZE = n;
	}

	API_VISIBLE Long NumberTheory::getToFractionInitSearchSize() {
		return TO_FRACTION_INIT_SEARCH_SIZE;
	}

	API_VISIBLE double NumberTheory::min(double a, double b) {
		if (Double::isNaN(a) || Double::isNaN(b))
			return Double::NaN;
		return Math::min(a, b);
	}

	API_VISIBLE double NumberTheory::min(const ArrayPtr<double> &numbers) {
		return minWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::minWithCancel(const ArrayPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return Double::NaN;
		if (numbers->length == 0) return Double::NaN;
		double min = Double::POSITIVE_INFINITY;
		for (double number: *numbers) {
			if (Double::isNaN(number))
				return Double::NaN;
			if (number < min)
				min = number;
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return min;
	}

	API_VISIBLE double NumberTheory::min(const ListPtr<double> &numbers) {
		return minWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::minWithCancel(const ListPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr) return Double::NaN;
		if (numbers->size() == 0) return Double::NaN;
		double min = Double::POSITIVE_INFINITY;
		for (double number: *numbers) {
			if (Double::isNaN(number))
				return Double::NaN;
			if (number < min)
				min = number;
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return min;
	}

	API_VISIBLE double NumberTheory::argmin(const ArrayPtr<double> &numbers) {
		return argminWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::argminWithCancel(const ArrayPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return Double::NaN;
		if (numbers->length == 0) return Double::NaN;
		double min = Double::POSITIVE_INFINITY;
		double minIndex = -1;
		for (int i = 0; i < numbers->length; i++) {
			double number = (*numbers)(i);
			if (Double::isNaN(number))
				return Double::NaN;
			if (BinaryRelations::lt(number, min) == BooleanAlgebra::TRUE) {
				min = number;
				minIndex = i;
			}
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return minIndex + 1;
	}

	API_VISIBLE double NumberTheory::argmin(const ListPtr<double> &numbers) {
		return argminWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::argminWithCancel(const ListPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr) return Double::NaN;
		if (numbers->size() == 0) return Double::NaN;
		double min = Double::POSITIVE_INFINITY;
		double minIndex = -1;
		for (int i = 0; i < numbers->size(); i++) {
			double number = numbers->get(i);
			if (Double::isNaN(number))
				return Double::NaN;
			if (BinaryRelations::lt(number, min) == BooleanAlgebra::TRUE) {
				min = number;
				minIndex = i;
			}
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return minIndex + 1;
	}

	API_VISIBLE double NumberTheory::max(double a, double b) {
		if (Double::isNaN(a) || Double::isNaN(b))
			return Double::NaN;
		return Math::max(a, b);
	}

	API_VISIBLE double NumberTheory::max(const ArrayPtr<double> &numbers) {
		return maxWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::maxWithCancel(const ArrayPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return Double::NaN;
		if (numbers->length == 0) return Double::NaN;
		double max = Double::NEGATIVE_INFINITY;
		for (double number: *numbers) {
			if (Double::isNaN(number))
				return Double::NaN;
			if (number > max)
				max = number;
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return max;
	}

	API_VISIBLE double NumberTheory::max(const ListPtr<double> &numbers) {
		return maxWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::maxWithCancel(const ListPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr) return Double::NaN;
		if (numbers->size() == 0) return Double::NaN;
		double max = Double::NEGATIVE_INFINITY;
		for (double number: *numbers) {
			if (Double::isNaN(number))
				return Double::NaN;
			if (number > max)
				max = number;
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return max;
	}

	API_VISIBLE double NumberTheory::argmax(const ArrayPtr<double> &numbers) {
		return argmaxWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::argmaxWithCancel(const ArrayPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return Double::NaN;
		if (numbers->length == 0) return Double::NaN;
		double max = Double::NEGATIVE_INFINITY;
		double maxIndex = -1;
		for (int i = 0; i < numbers->length; i++) {
			double number = (*numbers)(i);
			if (Double::isNaN(number))
				return Double::NaN;
			if (BinaryRelations::gt(number, max) == BooleanAlgebra::TRUE) {
				max = number;
				maxIndex = i;
			}
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return maxIndex + 1;
	}

	API_VISIBLE double NumberTheory::argmax(const ListPtr<double> &numbers) {
		return argmaxWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::argmaxWithCancel(const ListPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr) return Double::NaN;
		if (numbers->size() == 0) return Double::NaN;
		double max = Double::NEGATIVE_INFINITY;
		double maxIndex = -1;
		for (int i = 0; i < numbers->size(); i++) {
			double number = numbers->get(i);
			if (Double::isNaN(number))
				return Double::NaN;
			if (BinaryRelations::gt(number, max) == BooleanAlgebra::TRUE) {
				max = number;
				maxIndex = i;
			}
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return maxIndex + 1;
	}

	static void heapSortAscWithCancel(const ArrayPtr<double> &array, const ArrayPtr<int> &initOrder,
	                                  int leftIndex, int rightIndex, int cancelId);
	static bool siftSortHeapWithCancel(const ArrayPtr<double> &array, const ArrayPtr<int> &initOrder,
	                                  int offset, int root, int size, int cancelId);
	static void swapSortEntries(const ArrayPtr<double> &array, const ArrayPtr<int> &initOrder, int i, int j);

	/**
	 * \brief Sorting array - ascending - quick sort algorithm. Initial ordering swapped according to sort order.
	 * \param array         Array to be sorted
	 * \param initOrder     Array to be swapped together with sorted array
	 * \param leftIndex     Starting left index->
	 * \param rightIndex    Starting right index->
	 * \param cancelId The cancellation domain in 0..MAX_CANCELLATION_TOKEN_ID.
	 */
	API_VISIBLE void NumberTheory::sortAscWithCancel(const ArrayPtr<double> &array, const ArrayPtr<int> &initOrder, int leftIndex, int rightIndex, int cancelId) {
		const Array<double> &values = *array;
		int depthLimit = 0;
		for (int size = rightIndex - leftIndex + 1; size > 1; size >>= 1) depthLimit += 2;
		int depth = depthLimit;
		int pending[3 * 2 * std::numeric_limits<int>::digits];
		int pendingCount = 0;
		for (;;) {
			if (depth == 0) {
				heapSortAscWithCancel(array, initOrder, leftIndex, rightIndex, cancelId);
			} else {
				int i = leftIndex;
				int j = rightIndex;
				double pivot = values(leftIndex + (rightIndex - leftIndex) / 2);
				do {
					while (i <= rightIndex && BinaryRelations::lt(values(i), pivot) == BooleanAlgebra::TRUE) {
						i++;
						if (mXparser::isCalculationCancelled(cancelId)) return;
					}
					while (j >= leftIndex && BinaryRelations::gt(values(j), pivot) == BooleanAlgebra::TRUE) {
						j--;
						if (mXparser::isCalculationCancelled(cancelId)) return;
					}
					if (i <= j) {
						swapSortEntries(array, initOrder, i, j);
						i++;
						j--;
					}
					if (mXparser::isCalculationCancelled(cancelId)) return;
				} while (i <= j);
				if (mXparser::isCalculationCancelled(cancelId)) return;
				depth--;
				if (leftIndex < j) {
					if (i < rightIndex) {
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
			if (pendingCount == 0 || mXparser::isCalculationCancelled(cancelId)) return;
			depth = pending[--pendingCount];
			rightIndex = pending[--pendingCount];
			leftIndex = pending[--pendingCount];
		}
	}

	static void heapSortAscWithCancel(const ArrayPtr<double> &array, const ArrayPtr<int> &initOrder, int leftIndex, int rightIndex, int cancelId) {
		int size = rightIndex - leftIndex + 1;
		for (int root = size / 2 - 1; root >= 0; root--)
			if (!siftSortHeapWithCancel(array, initOrder, leftIndex, root, size, cancelId)) return;
		for (int end = size - 1; end > 0; end--) {
			if (mXparser::isCalculationCancelled(cancelId)) return;
			swapSortEntries(array, initOrder, leftIndex, leftIndex + end);
			if (!siftSortHeapWithCancel(array, initOrder, leftIndex, 0, end, cancelId)) return;
		}
	}

	static bool siftSortHeapWithCancel(const ArrayPtr<double> &array, const ArrayPtr<int> &initOrder, int offset, int root, int size, int cancelId) {
		while (root < size / 2) {
			if (mXparser::isCalculationCancelled(cancelId)) return false;
			int child = 2 * root + 1;
			if (child + 1 < size && BinaryRelations::gt((*array)(offset + child + 1), (*array)(offset + child)) == BooleanAlgebra::TRUE)
				child++;
			if (BinaryRelations::gt((*array)(offset + child), (*array)(offset + root)) != BooleanAlgebra::TRUE) break;
			swapSortEntries(array, initOrder, offset + root, offset + child);
			root = child;
		}
		return true;
	}

	static void swapSortEntries(const ArrayPtr<double> &array, const ArrayPtr<int> &initOrder, int i, int j) {
		double value = (*array)(i);
		(*array)(i) = (*array)(j);
		(*array)(j) = value;
		if (initOrder != nullptr) {
			int order = (*initOrder)(i);
			(*initOrder)(i) = (*initOrder)(j);
			(*initOrder)(j) = order;
		}
	}

	ArrayPtr<int> API_VISIBLE NumberTheory::sortAsc(const ArrayPtr<double> &array) {
		return sortAscWithCancel(array, 0);
	}

	ArrayPtr<int> API_VISIBLE NumberTheory::sortAscWithCancel(const ArrayPtr<double> &array, int cancelId) {
		return sortAscWithCancel(array, cancelId, true);
	}

	API_VISIBLE void NumberTheory::sortValuesAscWithCancel(const ArrayPtr<double> &array, int cancelId) {
		sortAscWithCancel(array, cancelId, false);
	}

	ArrayPtr<int> API_VISIBLE NumberTheory::sortAscWithCancel(const ArrayPtr<double> &array, int cancelId, bool trackOrder) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (array == nullptr) return nullptr;
		ArrayPtr<int> initOrder = trackOrder ? new_int(array->length) : nullptr;
		// Preserve the cancellation checks before the first array mutation.
		for (int i = 0; i < array->length; i++) {
			if (initOrder != nullptr)
				(*initOrder)(i) = i;
			if (mXparser::isCalculationCancelled(cancelId)) return initOrder;
		}
		if (array->length < 2) return initOrder;
		sortAscWithCancel(array, initOrder, 0, array->length - 1, cancelId);
		return initOrder;
	}

	API_VISIBLE ArrayPtr<double> NumberTheory::getDistValues(const ArrayPtr<double> &array,
	                                                bool returnOrderByDescFreqAndAscOrigPos) {
		return getDistValuesWithCancel(array, returnOrderByDescFreqAndAscOrigPos, 0);
	}

	API_VISIBLE ArrayPtr<double> NumberTheory::getDistValuesWithCancel(const ArrayPtr<double> &array,
	                                                bool returnOrderByDescFreqAndAscOrigPos, int cancelId) {
		return getDistValuesWithCancel(array, returnOrderByDescFreqAndAscOrigPos, false, cancelId);
	}

	double NumberTheory::getModeWithCancel(const ArrayPtr<double> &array, int cancelId) {
		ArrayPtr<double> values = getDistValuesWithCancel(array, true, true, cancelId);
		return values == nullptr || values->rows == 0 ? Double::NaN : (*values)(0, 0);
	}

	ArrayPtr<double> NumberTheory::getDistValuesWithCancel(const ArrayPtr<double> &array, bool returnOrderByDescFreqAndAscOrigPos,
	                                                      bool firstGroupOnly, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (array == nullptr) return nullptr;
		/*
		 * double(n, 3) is returned
		 * double(i, value)         - unique value
		 * double(i, count)         - number of appearance in data
		 * double(i, initPosFirst)  - initial first position in data
		 */
		const int value = 0;
		const int count = 1;
		const int initPosFirst = 2;
		if (array->rows > Integer::MAX_VALUE / 3) return new_Array<double>(0, 3);
		ArrayPtr<double> distVal = new_Array<double>(array->rows, 3);
		if (array->rows == 0) return distVal;
		if (array->rows == 1) {
			(*distVal)(0, value) = (*array)(0);
			(*distVal)(0, count) = 1;
			(*distVal)(0, initPosFirst) = 0;
			return distVal;
		}
		/*
		 * Sort ascending by value
		 */
		ArrayPtr<int> initPos = sortAscWithCancel(array, cancelId); 
		int unqCnt = collectDistinctGroups(array, initPos, distVal, cancelId);
		ArrayPtr<double> distValFinal = new_Array<double>(unqCnt, 3);
		double maxBase = 0;
		int copied = 0;
		for (; copied < unqCnt; copied++) {
			if (mXparser::isCalculationCancelled(cancelId)) break;
			(*distValFinal)(copied, value) = (*distVal)(copied, value);
			(*distValFinal)(copied, count) = (*distVal)(copied, count);
			(*distValFinal)(copied, initPosFirst) = (*distVal)(copied, initPosFirst);
			if ((*distVal)(copied, count) > maxBase) maxBase = (*distVal)(copied, count);
			if ((*distVal)(copied, initPosFirst) > maxBase) maxBase = (*distVal)(copied, initPosFirst);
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
		ArrayPtr<double> key = new_double(unqCnt);
		int keyed = 0;
		for (; keyed < unqCnt; keyed++) {
			if (mXparser::isCalculationCancelled(cancelId)) break;
			(*key)(keyed) = (maxBase - (*distVal)(keyed, count) - 1) * maxBase + (*distVal)(keyed, initPosFirst);
		}

		// Bounded, distinct integer keys are strictly ordered even with a small epsilon.
		if (firstGroupOnly && unqCnt > 0 && copied == unqCnt && keyed == unqCnt
				&& array->length <= (1 << 20)
				&& (BinaryRelations::checkIfExactMode() || BinaryRelations::getEpsilon() <= 0.25)) {
			int firstGroup = 0;
			int searched = 1;
			for (; searched < unqCnt; searched++) {
				if (mXparser::isCalculationCancelled(cancelId)) break;
				if ((*key)(searched) < (*key)(firstGroup)) firstGroup = searched;
			}
			if (searched == unqCnt && !mXparser::isCalculationCancelled(cancelId)) {
				(*distValFinal)(0, value) = (*distVal)(firstGroup, value);
				return distValFinal;
			}
		}
		/*
		 * Sorting descending
		 */
		ArrayPtr<int> keyInitOrder = sortAscWithCancel(key, cancelId);
		/*
		 * Getting final ordering
		 */
		for (int i = 0; i < unqCnt; i++) {
			if (mXparser::isCalculationCancelled(cancelId)) break;
			(*distValFinal)(i, value) = (*distVal)((*keyInitOrder)(i), value);
			(*distValFinal)(i, count) = (*distVal)((*keyInitOrder)(i), count);
			(*distValFinal)(i, initPosFirst) = (*distVal)((*keyInitOrder)(i), initPosFirst);
		}
		return distValFinal;
	}

	int NumberTheory::collectDistinctGroups(const ArrayPtr<double> &array, const ArrayPtr<int> &initPos,
	                                        const ArrayPtr<double> &distVal, int cancelId) {
		const int value = 0;
		const int count = 1;
		const int initPosFirst = 2;
		bool storeGroups = distVal != nullptr;
		/*
		 * Building unique values list
		 */
		double unqValue = (*array)(0);
		int unqValCnt = 1;
		int unqValMinPos = storeGroups ? (*initPos)(0) : 0;
		/*
		 * This will be the number of found unique values
		 */
		int unqCnt = 0;
		/*
		 * Iterating from the second element
		 * First element is considered above
		 */
		for (int i = 1; i < array->rows; i++) {
			if (mXparser::isCalculationCancelled(cancelId)) break;
			/* if the same value */
			if (BinaryRelations::eq(unqValue, (*array)(i)) == BooleanAlgebra::TRUE && storeGroups) {
				/*
				 * - increase counter
				 * - check if found smaller original position
				 */
				unqValCnt++;
				if ((*initPos)(i) < unqValMinPos)
					unqValMinPos = (*initPos)(i);
			}
			if ((BinaryRelations::eq(unqValue, (*array)(i)) == BooleanAlgebra::FALSE) && (i < array->length - 1)) {
				/* if new value found and not end of the list */
				/*
				 * Store analyzed value
				 */
				if (storeGroups) {
					(*distVal)(unqCnt, value) = unqValue;
					(*distVal)(unqCnt, count) = unqValCnt;
					(*distVal)(unqCnt, initPosFirst) = unqValMinPos;
				}
				/*
				 * Increase unique values counter
				 */
				unqCnt++;
				/*
				 * Initiate new value to be further iterated
				 */
				unqValue = (*array)(i);
				unqValCnt = 1;
				if (storeGroups) unqValMinPos = (*initPos)(i);
			} else if ((BinaryRelations::eq(unqValue, (*array)(i)) == BooleanAlgebra::FALSE) && (
				           i == array->length - 1)) {
				/* if new value found and end of the list */
				/*
				 * Store analyzed value
				 */
				if (storeGroups) {
					(*distVal)(unqCnt, value) = unqValue;
					(*distVal)(unqCnt, count) = unqValCnt;
					(*distVal)(unqCnt, initPosFirst) = unqValMinPos;
				}
				/*
				 * Increase unique values counter
				 */
				unqCnt++;
				/*
				 * Store last value
				 */
				if (storeGroups) {
					(*distVal)(unqCnt, value) = (*array)(i);
					(*distVal)(unqCnt, count) = 1;
					(*distVal)(unqCnt, initPosFirst) = (*initPos)(i);
				}
				/*
				 * Increase unique values counter
				 */
				unqCnt++;
			} else if (i == array->rows - 1) {
				/* if no new vale and end of the list */
				/*
				 * Store analyzed value
				 */
				if (storeGroups) {
					(*distVal)(unqCnt, value) = unqValue;
					(*distVal)(unqCnt, count) = unqValCnt;
					(*distVal)(unqCnt, initPosFirst) = unqValMinPos;
				}
				/*
				 * Increase unique values counter
				 */
				unqCnt++;
			}
		}
		return unqCnt;
	}

	API_VISIBLE double NumberTheory::numberOfDistValues(const ArrayPtr<double> &numbers) {
		return numberOfDistValuesWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::numberOfDistValuesWithCancel(const ArrayPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return Double::NaN;
		if (numbers->rows == 0) return 0;
		for (double v: *numbers) {
			if (Double::isNaN(v)) return Double::NaN;
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		if (numbers->rows == 1) return 1;
		// The native array wrapper also accepts multidimensional inputs.
		if (numbers->rows != numbers->length)
			return getDistValuesWithCancel(numbers, false, cancelId)->rows;
		if (numbers->rows > Integer::MAX_VALUE / 3) return 0;
		ArrayPtr<int> initPos = sortAscWithCancel(numbers, cancelId);
		return collectDistinctGroups(numbers, initPos, nullptr, cancelId);
	}

	API_VISIBLE Long NumberTheory::gcd(Long a, Long b) {
		return gcdWithCancel(a, b, 0);
	}

	API_VISIBLE Long NumberTheory::gcdWithCancel(Long a, Long b, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		// Preserve native rejection of the signed minimum for the public long API.
		if (a == std::numeric_limits<Long>::min()) native_numeric_detail::checkedNativeAbsoluteLong(a, "NumberTheory.gcd");
		if (b == std::numeric_limits<Long>::min()) native_numeric_detail::checkedNativeAbsoluteLong(b, "NumberTheory.gcd");
		if (a == 0 && b == 0) return -1;
		if (a > 0) a = -a;
		if (b > 0) b = -b;
		if (a == 0) a = b;
		else if (a != b) {
			while (b != 0) {
				if (mXparser::isCalculationCancelled(cancelId)) return 0;
				if (b == -1) return 1;
				Long remainder = a % b;
				a = b;
				b = remainder;
			}
		}
		return -a;
	}

	API_VISIBLE double NumberTheory::gcd(double a, double b) {
		return gcdWithCancel(a, b, 0);
	}

	API_VISIBLE double NumberTheory::gcdWithCancel(double a, double b, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(a) || Double::isNaN(b))
			return Double::NaN;
		if (a < 0) a = -a;
		if (b < 0) b = -b;
		a = MathFunctions::floor(MathFunctions::abs(a));
		b = MathFunctions::floor(MathFunctions::abs(b));
		if ((a == 0) && (b != 0)) return b;
		if ((a != 0) && (b == 0)) return a;
		if (a == 0) return Double::NaN;
		if (b == 0) return Double::NaN;
		if (a == b) return a;
		while (b != 0.0) {
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			double remainder = std::fmod(a, b);
			a = b;
			b = remainder;
			if (Double::isNaN(b)) return Double::NaN;
		}
		return a;
	}

	API_VISIBLE Long NumberTheory::gcd(const ArrayPtr<Long> &numbers) {
		return gcdWithCancel(numbers, 0);
	}

	API_VISIBLE Long NumberTheory::gcdWithCancel(const ArrayPtr<Long> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return -1;
		if (numbers->length == 0) return -1;
		if (numbers->length == 1) {
			if ((*numbers)(0) >= 0) return (*numbers)(0);
			return native_numeric_detail::checkedNativeAbsoluteLong((*numbers)(0), "NumberTheory.gcd");
		}
		if (numbers->length == 2)
			return gcdWithCancel((*numbers)(0), (*numbers)(1), cancelId);
		for (int i = 1; i < numbers->length; i++) {
			if (mXparser::isCalculationCancelled(cancelId)) return Long{0};
			(*numbers)(i) = gcdWithCancel((*numbers)(i - 1), (*numbers)(i), cancelId);
		}

		return (*numbers)(numbers->length - 1);
	}

	API_VISIBLE double NumberTheory::gcd(const ArrayPtr<double> &numbers) {
		return gcdWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::gcdWithCancel(const ArrayPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return Double::NaN;
		if (numbers->length == 0) return Double::NaN;
		if (numbers->length == 1)
			return MathFunctions::floor(MathFunctions::abs((*numbers)(0)));
		if (numbers->length == 2)
			return gcdWithCancel((*numbers)(0), (*numbers)(1), cancelId);
		for (int i = 1; i < numbers->length; i++) {
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			(*numbers)(i) = gcdWithCancel((*numbers)(i - 1), (*numbers)(i), cancelId);
		}
		return (*numbers)(numbers->length - 1);
	}

	API_VISIBLE Long NumberTheory::lcm(Long a, Long b) {
		return lcmWithCancel(a, b, 0);
	}

	API_VISIBLE Long NumberTheory::lcmWithCancel(Long a, Long b, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		a = native_numeric_detail::checkedNativeAbsoluteLong(a, "NumberTheory.lcm");
		b = native_numeric_detail::checkedNativeAbsoluteLong(b, "NumberTheory.lcm");
		if ((a == 0) || (b == 0))
			return 0;
		return native_numeric_detail::checkedNativeLongQuotient(
			native_numeric_detail::checkedNonnegativeLongProduct(a, b, "NumberTheory.lcm"),
			gcdWithCancel(a, b, cancelId), "NumberTheory.lcm");
	}

	API_VISIBLE double NumberTheory::lcm(double a, double b) {
		return lcmWithCancel(a, b, 0);
	}

	API_VISIBLE double NumberTheory::lcmWithCancel(double a, double b, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(a) || Double::isNaN(b))
			return Double::NaN;
		a = MathFunctions::floor(MathFunctions::abs(a));
		b = MathFunctions::floor(MathFunctions::abs(b));
		return (a * b) / gcdWithCancel(a, b, cancelId);
	}

	API_VISIBLE Long NumberTheory::lcm(const ArrayPtr<Long> &numbers) {
		return lcmWithCancel(numbers, 0);
	}

	API_VISIBLE Long NumberTheory::lcmWithCancel(const ArrayPtr<Long> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return -1;
		if (numbers->length == 0) return -1;
		if (numbers->length == 1) {
			if ((*numbers)(0) >= 0) return (*numbers)(0);
			return native_numeric_detail::checkedNativeAbsoluteLong((*numbers)(0), "NumberTheory.lcm");
		}
		if (numbers->length == 2)
			return lcmWithCancel((*numbers)(0), (*numbers)(1), cancelId);
		for (int i = 1; i < numbers->length; i++) {
			if (mXparser::isCalculationCancelled(cancelId)) return Long{0};
			(*numbers)(i) = lcmWithCancel((*numbers)(i - 1), (*numbers)(i), cancelId);
		}
		return (*numbers)(numbers->length - 1);
	}

	API_VISIBLE double NumberTheory::lcm(const ArrayPtr<double> &numbers) {
		return lcmWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::lcmWithCancel(const ArrayPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return Double::NaN;
		if (numbers->length == 0) return Double::NaN;
		if (numbers->length == 1)
			return MathFunctions::floor(MathFunctions::abs((*numbers)(0)));
		if (numbers->length == 2)
			return lcmWithCancel((*numbers)(0), (*numbers)(1), cancelId);
		for (int i = 1; i < numbers->length; i++) {
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			(*numbers)(i) = lcmWithCancel((*numbers)(i - 1), (*numbers)(i), cancelId);
		}
		return (*numbers)(numbers->length - 1);
	}

	API_VISIBLE double NumberTheory::sum(const ArrayPtr<double> &numbers) {
		return sumWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::sumWithCancel(const ArrayPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return Double::NaN;
		if (numbers->length == 0) return Double::NaN;
		if (numbers->length == 1) return (*numbers)(0);
		if (mXparser::checkIfCanonicalRounding()) {
			BigDecimal dsum = BigDecimal::ZERO;
			for (double xi: *numbers) {
				if (Double::isNaN(xi)) return Double::NaN;
				if (Double::isInfinite(xi)) return Double::NaN;
				dsum = dsum.add(BigDecimal::valueOf(xi));
				if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			}
			return dsum.doubleValue();
		} else {
			double sum = 0;
			for (double xi: *numbers) {
				if (Double::isNaN(xi)) return Double::NaN;
				if (Double::isInfinite(xi)) return Double::NaN;
				sum += xi;
				if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			}
			return sum;
		}
	}

	API_VISIBLE double NumberTheory::prod(const ArrayPtr<double> &numbers) {
		return prodWithCancel(numbers, 0);
	}

	API_VISIBLE double NumberTheory::prodWithCancel(const ArrayPtr<double> &numbers, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numbers == nullptr || numbers->data == nullptr) return Double::NaN;
		if (numbers->length == 0) return Double::NaN;
		if (numbers->length == 1) return (*numbers)(0);
		if (mXparser::checkIfCanonicalRounding()) {
			BigDecimal dprod = BigDecimal::ONE;
			for (double xi: *numbers) {
				if (Double::isNaN(xi)) return Double::NaN;
				if (Double::isInfinite(xi)) return Double::NaN;
				dprod = dprod.multiply(BigDecimal::valueOf(xi));
				if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			}
			return dprod.doubleValue();
		} else {
			double prod = 1;
			for (double xi: *numbers) {
				if (Double::isNaN(xi)) return Double::NaN;
				if (Double::isInfinite(xi)) return Double::NaN;
				prod *= xi;
				if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			}
			return prod;
		}
	}

	API_VISIBLE bool NumberTheory::primeTest(Long n) {
		return primeTestWithCancel(n, 0);
	}

	API_VISIBLE bool NumberTheory::primeTestWithCancel(Long n, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		return primeTestCoreWithCancel(n, cancelId, nullptr, false) > 0;
	}

	int NumberTheory::primeTestCoreWithCancel(Long n, int cancelId, EvaluationContext* work, bool allowStandaloneWorkLimit) {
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
		Long top = CAST_LONG(Math::sqrt(n));
		std::optional<EvaluationContext> standalone;
		/*
		 * Supporting variable indicating odd end of primes cache
		 */
		Long primesCacheOddEnd = 3;
		/*
		 * If prime cache exist
		 */
		PrimesCachePtr cache = std::atomic_load_explicit(&mXparser::primesCache, std::memory_order_acquire);
		if (cache != nullptr)
			if ( cache->cacheStatus == PrimesCache::CACHING_FINISHED ) {
					/*
					 * If prime cache is ready and number we are querying
					 * is in cache the cache answer will be returned
					 */
					if ( n <= cache->maxNumInCache )
						return cache->getPrimeFlag(CAST_INT(n));
					else {
						/*
						 * If number is bigger than maximum stored in cache
						 * the we are querying each prime in cache
						 * and checking if it is a divisor of n
						 */
						Long topCache = Math::min(top, CAST_LONG(cache->maxNumInCache));
						if (work == nullptr && top >= 2 * NUMBER_THEORY_WORK_BLOCK)
							work = EvaluationContext::numericalWork(standalone, allowStandaloneWorkLimit);
						Long nextWorkCheck = 3;
						Long i;
						for (i = 3; i <= topCache; i += 2) {
							if (work != nullptr && i == nextWorkCheck) {
								int block = work->reserveNumericalWorkBlock((int)Math::min(CAST_LONG(NUMBER_THEORY_WORK_BLOCK), (topCache - i) / 2 + 1));
								if (block == 0) return -1;
								nextWorkCheck += 2L * block;
							}
							if (cache->getPrimeFlag(CAST_INT(i)) != 0)
								if (n % i == 0) return 0;
							if (mXparser::isCalculationCancelled(cancelId)) return 0;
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
		if (work == nullptr && top >= 2 * NUMBER_THEORY_WORK_BLOCK)
			work = EvaluationContext::numericalWork(standalone, allowStandaloneWorkLimit);
		Long nextWorkCheck = primesCacheOddEnd;
		for (Long i = primesCacheOddEnd; i <= top; i += 2) {
			if (work != nullptr && i == nextWorkCheck) {
				int block = work->reserveNumericalWorkBlock((int)Math::min(CAST_LONG(NUMBER_THEORY_WORK_BLOCK), (top - i) / 2 + 1));
				if (block == 0) return -1;
				nextWorkCheck += 2L * block;
			}
			if (n % i == 0) return 0;
			if (mXparser::isCalculationCancelled(cancelId)) return 0;
		}
		return 1;
	}

	API_VISIBLE double NumberTheory::primeTest(double n) {
		return primeTestWithCancel(n, 0);
	}

	API_VISIBLE double NumberTheory::primeTestWithCancel(double n, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(n)) return Double::NaN;
		int result = primeTestCoreWithCancel(native_numeric_detail::checkedNativeLong(n, "NumberTheory.primeTest"),
				cancelId, nullptr, true);
		return result < 0 ? Double::NaN : CAST_DOUBLE(result);
	}

	API_VISIBLE Long NumberTheory::primeCount(Long n) {
		return primeCountWithCancel(n, 0);
	}

	API_VISIBLE Long NumberTheory::primeCountWithCancel(Long n, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		Long result = primeCountCoreWithCancel(n, cancelId);
		return result < 0 ? Long{0} : result;
	}

	Long NumberTheory::primeCountCoreWithCancel(Long n, int cancelId) {
		if (n <= 1) return 0;
		if (n == 2) return 1;
		std::optional<EvaluationContext> standalone;
		EvaluationContext* work = n > 16 ? EvaluationContext::numericalWork(standalone) : nullptr;
		if (work != nullptr && !work->tryConsumeNumericalWork(n - 2)) return -1;
		Long numberOfPrimes = 1;
		for (Long i = 3; ; i++) {
			if (mXparser::isCalculationCancelled(cancelId)) return Long{0};
			int result = primeTestCoreWithCancel(i, cancelId, work, false);
			if (result < 0) return -1;
			if (result > 0) numberOfPrimes++;
			if (i == n) break;
		}
		return numberOfPrimes;
	}

	API_VISIBLE double NumberTheory::primeCount(double n) {
		return primeCountWithCancel(n, 0);
	}

	API_VISIBLE double NumberTheory::primeCountWithCancel(double n, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(n)) return 0.0;
		Long result = primeCountCoreWithCancel(native_numeric_detail::checkedNativeLong(n, "NumberTheory.primeCount"), cancelId);
		return result < 0 ? Double::NaN : CAST_DOUBLE(result);
	}
	namespace {
		class CanonicalAccumulator final {
			static constexpr double EXACT_INTEGER_LIMIT = 0x1.0p53;
			double integerResult;
			// Native BigDecimal stores a long double and canonicalizes only when returning a double.
			std::optional<long double> decimalResult;

			bool acceptExactResult(double result) {
				// A mathematical result outside this range cannot round into its interior.
				if (result <= -EXACT_INTEGER_LIMIT || result >= EXACT_INTEGER_LIMIT) return false;
				integerResult = result;
				return true;
			}

		public:
			explicit CanonicalAccumulator(double initialValue) : integerResult(initialValue) {}

			void add(double value) {
				if (!decimalResult) {
					if (native_numeric_detail::isSmallCanonicalInteger(value) && acceptExactResult(integerResult + value)) return;
					decimalResult.emplace(integerResult);
				}
				*decimalResult += static_cast<long double>(value);
			}

			void multiply(double value) {
				if (!decimalResult) {
					if (native_numeric_detail::isSmallCanonicalInteger(value) && acceptExactResult(integerResult * value)) return;
					decimalResult.emplace(integerResult);
				}
				*decimalResult *= static_cast<long double>(value);
			}

			double doubleValue() const {
				if (decimalResult) return BigDecimal::valueOf(*decimalResult).doubleValue();
				// Native reParseDouble already returns exact integers, including signed zero, directly.
				return integerResult;
			}
		};
	}

	API_VISIBLE double NumberTheory::sigmaSummation(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to,
	                                    double delta) {
		return sigmaSummationWithCancel(f, index, from, to, delta, 0);
	}

	API_VISIBLE double NumberTheory::sigmaSummationWithCancel(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to,
	                                    double delta, int cancelId) {
		if (EvaluationContext::hasActiveOperation())
			return sigmaSummationWithCancelInternal(f, index, from, to, delta, cancelId);
		return EvaluationContext::calculateNumerical(f, [&] { return sigmaSummationWithCancelInternal(f, index, from, to, delta, cancelId); });
	}

	double NumberTheory::sigmaSummationWithCancelInternal(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to,
	                                    double delta, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if ((Double::isNaN(delta)) || (Double::isNaN(from)) || (Double::isNaN(to)) || (delta == 0))
			return Double::NaN;
		EvaluationContext& context = EvaluationContext::current();
		double fval;
		double i;
		if (mXparser::checkIfCanonicalRounding()) {
			CanonicalAccumulator result(0);
			if ((to >= from) && (delta > 0)) {
				for (i = from; i < to; ) {
					if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
					fval = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId, context);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result.add(fval);
					double next = i + delta;
					if (next == i) return Double::NaN;
					i = next;
				}
				if (delta - (i - to) > 0.5 * delta) {
					fval = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId, context);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result.add(fval);
				}
			} else if ((to <= from) && (delta < 0)) {
				for (i = from; i > to; ) {
					if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
					fval = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId, context);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result.add(fval);
					double next = i + delta;
					if (next == i) return Double::NaN;
					i = next;
				}
				if (-delta - (to - i) > -0.5 * delta) {
					fval = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId, context);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result.add(fval);
				}
			} else if (from == to) {
				fval = MathFunctions::getFunctionValueWithCancel(f, index, from, cancelId, context);
				if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
				result.add(fval);
			}
			return result.doubleValue();
		} else {
			double result = 0;
			if ((to >= from) && (delta > 0)) {
				for (i = from; i < to; ) {
					if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
					fval = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId, context);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result += fval;
					double next = i + delta;
					if (next == i) return Double::NaN;
					i = next;
				}
				if (delta - (i - to) > 0.5 * delta) {
					fval = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId, context);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result += fval;
				}
			} else if ((to <= from) && (delta < 0)) {
				for (i = from; i > to; ) {
					if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
					fval = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId, context);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result += fval;
					double next = i + delta;
					if (next == i) return Double::NaN;
					i = next;
				}
				if (-delta - (to - i) > -0.5 * delta) {
					fval = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId, context);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result += fval;
				}
			} else if (from == to) {
				fval = MathFunctions::getFunctionValueWithCancel(f, index, from, cancelId, context);
				if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
				result += fval;
			}
			return result;
		}
	}

	API_VISIBLE double NumberTheory::piProduct(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to,
	                               double delta) {
		return piProductWithCancel(f, index, from, to, delta, 0);
	}

	API_VISIBLE double NumberTheory::piProductWithCancel(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to,
	                               double delta, int cancelId) {
		if (EvaluationContext::hasActiveOperation())
			return piProductWithCancelInternal(f, index, from, to, delta, cancelId);
		return EvaluationContext::calculateNumerical(f, [&] { return piProductWithCancelInternal(f, index, from, to, delta, cancelId); });
	}

	double NumberTheory::piProductWithCancelInternal(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to,
	                               double delta, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if ((Double::isNaN(delta)) || (Double::isNaN(from)) || (Double::isNaN(to)) || (delta == 0))
			return Double::NaN;
		double fval;
		double i;
		if (mXparser::checkIfCanonicalRounding()) {
			CanonicalAccumulator result(1);
			if ((to >= from) && (delta > 0)) {
				for (i = from; i < to; ) {
					if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
					fval = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result.multiply(fval);
					double next = i + delta;
					if (next == i) return Double::NaN;
					i = next;
				}
				if (delta - (i - to) > 0.5 * delta) {
					fval = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result.multiply(fval);
				}
			} else if ((to <= from) && (delta < 0)) {
				for (i = from; i > to; ) {
					if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
					fval = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result.multiply(fval);
					double next = i + delta;
					if (next == i) return Double::NaN;
					i = next;
				}
				if (-delta - (to - i) > -0.5 * delta) {
					fval = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result.multiply(fval);
				}
			} else if (from == to) {
				fval = MathFunctions::getFunctionValueWithCancel(f, index, from, cancelId);
				if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
				result.multiply(fval);
			}
			return result.doubleValue();
		} else {
			double result = 1;
			if ((to >= from) && (delta > 0)) {
				for (i = from; i < to; ) {
					if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
					fval = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result *= fval;
					double next = i + delta;
					if (next == i) return Double::NaN;
					i = next;
				}
				if (delta - (i - to) > 0.5 * delta) {
					fval = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result *= fval;
				}
			} else if ((to <= from) && (delta < 0)) {
				for (i = from; i > to; ) {
					if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
					fval = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result *= fval;
					double next = i + delta;
					if (next == i) return Double::NaN;
					i = next;
				}
				if (-delta - (to - i) > -0.5 * delta) {
					fval = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId);
					if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
					result *= fval;
				}
			} else if (from == to) {
				fval = MathFunctions::getFunctionValueWithCancel(f, index, from, cancelId);
				if (Double::isNaN(fval) || Double::isInfinite(fval)) return Double::NaN;
				result *= fval;
			}
			return result;
		}
	}

	API_VISIBLE double NumberTheory::min(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to, double delta) {
		return minWithCancel(f, index, from, to, delta, 0);
	}

	API_VISIBLE double NumberTheory::minWithCancel(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to, double delta, int cancelId) {
		if (EvaluationContext::hasActiveOperation())
			return minWithCancelInternal(f, index, from, to, delta, cancelId);
		return EvaluationContext::calculateNumerical(f, [&] { return minWithCancelInternal(f, index, from, to, delta, cancelId); });
	}

	double NumberTheory::minWithCancelInternal(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to, double delta, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if ((Double::isNaN(delta)) || (Double::isNaN(from)) || (Double::isNaN(to)) || (delta == 0))
			return Double::NaN;
		double min = Double::POSITIVE_INFINITY;
		double v;
		if ((to >= from) && (delta > 0)) {
			for (double i = from; i < to; ) {
				if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
				v = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId);
				if (v < min) min = v;
				double next = i + delta;
				if (next == i) return Double::NaN;
				i = next;
			}
			v = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId);
			if (v < min) min = v;
		} else if ((to <= from) && (delta < 0)) {
			for (double i = from; i > to; ) {
				if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
				v = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId);
				if (v < min) min = v;
				double next = i + delta;
				if (next == i) return Double::NaN;
				i = next;
			}
			v = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId);
			if (v < min) min = v;
		} else if (from == to)
			min = MathFunctions::getFunctionValueWithCancel(f, index, from, cancelId);
		return min;
	}

	API_VISIBLE double NumberTheory::max(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to, double delta) {
		return maxWithCancel(f, index, from, to, delta, 0);
	}

	API_VISIBLE double NumberTheory::maxWithCancel(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to, double delta, int cancelId) {
		if (EvaluationContext::hasActiveOperation())
			return maxWithCancelInternal(f, index, from, to, delta, cancelId);
		return EvaluationContext::calculateNumerical(f, [&] { return maxWithCancelInternal(f, index, from, to, delta, cancelId); });
	}

	double NumberTheory::maxWithCancelInternal(const ExpressionPtr &f, const ArgumentPtr &index, double from, double to, double delta, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if ((Double::isNaN(delta)) || (Double::isNaN(from)) || (Double::isNaN(to)) || (delta == 0))
			return Double::NaN;
		double max = Double::NEGATIVE_INFINITY;
		double v;
		if ((to >= from) && (delta > 0)) {
			for (double i = from; i < to; ) {
				if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
				v = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId);
				if (v > max) max = v;
				double next = i + delta;
				if (next == i) return Double::NaN;
				i = next;
			}
			v = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId);
			if (v > max) max = v;
		} else if ((to <= from) && (delta < 0)) {
			for (double i = from; i > to; ) {
				if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
				v = MathFunctions::getFunctionValueWithCancel(f, index, i, cancelId);
				if (v > max) max = v;
				double next = i + delta;
				if (next == i) return Double::NaN;
				i = next;
			}
			v = MathFunctions::getFunctionValueWithCancel(f, index, to, cancelId);
			if (v > max) max = v;
		} else if (from == to)
			max = MathFunctions::getFunctionValueWithCancel(f, index, from, cancelId);
		return max;
	}

	/**
	 * \brief Return regular expression representing number literal
	 * string in given numeral system with base between 1 and 36.
	 * \param numeralSystemBase    Base of numeral system, base between 1 and 36
	 * \return Regular expression string if base between 1 and 36,
	 *                otherwise empty string "" is returned.
	 */

	API_VISIBLE int NumberTheory::digitIndex(Char digitChar) {
		switch (digitChar) {
			case UTF('0'): return 0;
			case UTF('1'): return 1;
			case UTF('2'): return 2;
			case UTF('3'): return 3;
			case UTF('4'): return 4;
			case UTF('5'): return 5;
			case UTF('6'): return 6;
			case UTF('7'): return 7;
			case UTF('8'): return 8;
			case UTF('9'): return 9;
			case UTF('A'): return 10;
			case UTF('B'): return 11;
			case UTF('C'): return 12;
			case UTF('D'): return 13;
			case UTF('E'): return 14;
			case UTF('F'): return 15;
			case UTF('G'): return 16;
			case UTF('H'): return 17;
			case UTF('I'): return 18;
			case UTF('J'): return 19;
			case UTF('K'): return 20;
			case UTF('L'): return 21;
			case UTF('M'): return 22;
			case UTF('N'): return 23;
			case UTF('O'): return 24;
			case UTF('P'): return 25;
			case UTF('Q'): return 26;
			case UTF('R'): return 27;
			case UTF('S'): return 28;
			case UTF('T'): return 29;
			case UTF('U'): return 30;
			case UTF('V'): return 31;
			case UTF('W'): return 32;
			case UTF('X'): return 33;
			case UTF('Y'): return 34;
			case UTF('Z'): return 35;
			case UTF('a'): return 10;
			case UTF('b'): return 11;
			case UTF('c'): return 12;
			case UTF('d'): return 13;
			case UTF('e'): return 14;
			case UTF('f'): return 15;
			case UTF('g'): return 16;
			case UTF('h'): return 17;
			case UTF('i'): return 18;
			case UTF('j'): return 19;
			case UTF('k'): return 20;
			case UTF('l'): return 21;
			case UTF('m'): return 22;
			case UTF('n'): return 23;
			case UTF('o'): return 24;
			case UTF('p'): return 25;
			case UTF('q'): return 26;
			case UTF('r'): return 27;
			case UTF('s'): return 28;
			case UTF('t'): return 29;
			case UTF('u'): return 30;
			case UTF('v'): return 31;
			case UTF('w'): return 32;
			case UTF('x'): return 33;
			case UTF('y'): return 34;
			case UTF('z'): return 35;
			default: break;
		}
		return -1;
	}

	API_VISIBLE Char NumberTheory::digitChar(int digitIndex) {
		switch (digitIndex) {
			case 0: return UTF('0');
			case 1: return UTF('1');
			case 2: return UTF('2');
			case 3: return UTF('3');
			case 4: return UTF('4');
			case 5: return UTF('5');
			case 6: return UTF('6');
			case 7: return UTF('7');
			case 8: return UTF('8');
			case 9: return UTF('9');
			case 10: return UTF('A');
			case 11: return UTF('B');
			case 12: return UTF('C');
			case 13: return UTF('D');
			case 14: return UTF('E');
			case 15: return UTF('F');
			case 16: return UTF('G');
			case 17: return UTF('H');
			case 18: return UTF('I');
			case 19: return UTF('J');
			case 20: return UTF('K');
			case 21: return UTF('L');
			case 22: return UTF('M');
			case 23: return UTF('N');
			case 24: return UTF('O');
			case 25: return UTF('P');
			case 26: return UTF('Q');
			case 27: return UTF('R');
			case 28: return UTF('S');
			case 29: return UTF('T');
			case 30: return UTF('U');
			case 31: return UTF('V');
			case 32: return UTF('W');
			case 33: return UTF('X');
			case 34: return UTF('Y');
			case 35: return UTF('Z');
			default: break;
		}
		return UTF('?');
	}

	API_VISIBLE int NumberTheory::getNumeralSystemBase(const StringPtr &numberLiteral) {
		if (numberLiteral == nullptr) return -1;
		const int directBase = [&] {
			if (numberLiteral->size() < 2) return -1;
			const auto length = numberLiteral->size();
			std::size_t pos = 0;
			Char prefix = (*numberLiteral)[pos++];
			if (prefix == UTF('+') || prefix == UTF('-')) prefix = (*numberLiteral)[pos++];
			int base;
			if (prefix == UTF('b') || prefix == UTF('B')) {
				base = 2;
				Char firstDigit = pos < length ? (*numberLiteral)[pos] : Char{};
				if (firstDigit >= UTF('0') && firstDigit <= UTF('9')) {
					base = firstDigit - UTF('0');
					pos++;
					if (base == 0) return -1;
					Char secondDigit = pos < length ? (*numberLiteral)[pos] : Char{};
					if (secondDigit >= UTF('0') && secondDigit <= UTF('9')) {
						base = 10 * base + secondDigit - UTF('0');
						pos++;
					}
				}
			} else if (prefix == UTF('o') || prefix == UTF('O')) base = 8;
			else if (prefix == UTF('h') || prefix == UTF('H')) base = 16;
			else return -1;
			if (base > 36 || pos == length || (*numberLiteral)[pos++] != UTF('.')) return -1;
			if (base != 1 && pos == length) return -1;
			while (pos < length) {
				int digit = digitIndex((*numberLiteral)[pos++]);
				if (base == 1 ? digit != 1 : digit < 0 || digit >= base) return -1;
			}
			return base;
		}();
		for (int base = 1; base <= 36; base++)
			if (ParserSymbol::matchesDefinition(numberLiteral, ParserSymbol::basePattern(base), base == directBase))
				return base;
		return -1;
	}

	API_VISIBLE double NumberTheory::convOthBase2Decimal(const StringPtr &numberLiteralLong, int numeralSystemBase) {
		return convOthBase2DecimalWithCancel(numberLiteralLong, numeralSystemBase, 0);
	}

	API_VISIBLE double NumberTheory::convOthBase2DecimalWithCancel(const StringPtr &numberLiteralLong, int numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numberLiteralLong == nullptr) return Double::NaN;
		StringPtr numberLiteral = StringUtils::trim(numberLiteralLong);
		if (numberLiteral->empty()) {
			if (numeralSystemBase == 1) return 0;
			else return Double::NaN;
		}
		if (numeralSystemBase < 1) return Double::NaN;
		if (numeralSystemBase > 36) return Double::NaN;
		Char signChar = numberLiteral->at(0);
		double sign = 1.0;
		if (signChar == UTF('-')) {
			sign = -1.0;
			numberLiteral = S(numberLiteral->substr(1));
		} else if (signChar == UTF('+')) {
			sign = 1.0;
			numberLiteral = S(numberLiteral->substr(1));
		}
		int length = CAST_INT(numberLiteral->length());
		double decValue = 0;
		int digit;
		for (int i = 0; i < length; i++) {
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			digit = digitIndex(numberLiteral->at(i));
			if (numeralSystemBase > 1) {
				if ((digit >= 0) && (digit < numeralSystemBase)) decValue = numeralSystemBase * decValue + digit;
				else return Double::NaN;
			} else {
				if (digit == 1) decValue = numeralSystemBase * decValue + digit;
				else return Double::NaN;
			}
		}
		return sign * decValue;
	}

	API_VISIBLE double NumberTheory::convOthBase2Decimal(const StringPtr &numberLiteralLong) {
		if (numberLiteralLong == nullptr) return Double::NaN;
		StringPtr numberLiteral = StringUtils::trim(numberLiteralLong);
		int numberLiteralStrLenght = CAST_INT(numberLiteral->length());
		if (numberLiteralStrLenght < 2) return Double::NaN;
		int numeralSystemBase = getNumeralSystemBase(numberLiteral);
		if (numeralSystemBase == -1) return Double::NaN;
		/* find dot position */
		int dotPos = CAST_INT(numberLiteral->find(UTF('.')));
		if (dotPos == 0) return Double::NaN;
		Char signChar = numberLiteral->at(0);
		double sign = 1.0;
		if (signChar == UTF('-')) sign = -1;
		StringPtr finalLiteral = StringInvariant::EMPTY;
		if (numberLiteralStrLenght > dotPos + 1) finalLiteral = S(numberLiteral->substr(dotPos + 1));
		return sign * convOthBase2Decimal(finalLiteral, numeralSystemBase);
	}

	API_VISIBLE double NumberTheory::convOthBase2Decimal(int numeralSystemBase, const ArrayPtr<int> &digits) {
		return convOthBase2DecimalWithCancel(numeralSystemBase, digits, 0);
	}

	API_VISIBLE double NumberTheory::convOthBase2DecimalWithCancel(int numeralSystemBase, const ArrayPtr<int> &digits, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numeralSystemBase < 1) return Double::NaN;
		if (digits == nullptr) return Double::NaN;
		int length = digits->length;
		if (length == 0) {
			if (numeralSystemBase == 1) return 0;
			else return Double::NaN;
		}
		double decValue = 0;
		for (int digit: *digits) {
			if (numeralSystemBase > 1) {
				if (digit >= 0 && digit < numeralSystemBase) decValue = numeralSystemBase * decValue + digit;
				else return Double::NaN;
			} else {
				if (digit == 1) decValue = numeralSystemBase * decValue + digit;
				else return Double::NaN;
			}
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return decValue;
	}

	API_VISIBLE double NumberTheory::convOthBase2Decimal(double numeralSystemBase, const ArrayPtr<double> &digits) {
		return convOthBase2DecimalWithCancel(numeralSystemBase, digits, 0);
	}

	API_VISIBLE double NumberTheory::convOthBase2DecimalWithCancel(double numeralSystemBase, const ArrayPtr<double> &digits, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numeralSystemBase < 0) return Double::NaN;
		if (Double::isNaN(numeralSystemBase)) return Double::NaN;
		int numeralSystemBaseInt = native_numeric_detail::checkedNativeInt(MathFunctions::floor(numeralSystemBase), "NumberTheory.convOthBase2Decimal");
		if (digits == nullptr) return Double::NaN;
		int length = digits->length;
		if (length == 0) {
			if (numeralSystemBaseInt == 1) return 0;
			else return Double::NaN;
		}
		ArrayPtr<int> digitsInt = new_int(length);
		double digit;
		for (int i = 0; i < length; i++) {
			digit = (*digits)(i);
			if (Double::isNaN(digit)) return Double::NaN;
			(*digitsInt)(i) = native_numeric_detail::checkedNativeInt(digit, "NumberTheory.convOthBase2Decimal");
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return convOthBase2DecimalWithCancel(numeralSystemBaseInt, digitsInt, cancelId);
	}

	API_VISIBLE double NumberTheory::convOthBase2Decimal(const ArrayPtr<int> &baseAndDigits) {
		return convOthBase2DecimalWithCancel(baseAndDigits, 0);
	}

	API_VISIBLE double NumberTheory::convOthBase2DecimalWithCancel(const ArrayPtr<int> &baseAndDigits, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (baseAndDigits == nullptr) return Double::NaN;
		if (baseAndDigits->length == 0) return Double::NaN;
		int numeralSystemBase = (*baseAndDigits)(0);
		ArrayPtr<int> digits = new_int(baseAndDigits->length - 1);
		for (int i = 1; i < baseAndDigits->length; i++) {
			(*digits)(i - 1) = (*baseAndDigits)(i);
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return convOthBase2DecimalWithCancel(numeralSystemBase, digits, cancelId);
	}

	API_VISIBLE double NumberTheory::convOthBase2Decimal(const ArrayPtr<double> &baseAndDigits) {
		return convOthBase2DecimalWithCancel(baseAndDigits, 0);
	}

	API_VISIBLE double NumberTheory::convOthBase2DecimalWithCancel(const ArrayPtr<double> &baseAndDigits, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (baseAndDigits == nullptr) return Double::NaN;
		if (baseAndDigits->length == 0) return Double::NaN;
		double numeralSystemBase = (*baseAndDigits)(0);
		ArrayPtr<double> digits = new_double(baseAndDigits->length - 1);
		for (int i = 1; i < baseAndDigits->length; i++) {
			(*digits)(i - 1) = (*baseAndDigits)(i);
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
		}
		return convOthBase2DecimalWithCancel(numeralSystemBase, digits, cancelId);
	}

	API_VISIBLE StringPtr NumberTheory::convDecimal2OthBase(double decimalNumber, int numeralSystemBase) {
		return formatNumberInBaseWithCancel(decimalNumber, numeralSystemBase, 0);
	}

	API_VISIBLE StringPtr NumberTheory::formatNumberInBaseWithCancel(double decimalNumber, int numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(decimalNumber)) return S(UTF("NaN"));
		if (numeralSystemBase < 1) return S(UTF("NaN"));
		if (numeralSystemBase > 36) return S(UTF("NaN"));
		if (decimalNumber == 0.0) {
			if (numeralSystemBase > 1) return S(UTF("0"));
			else return StringInvariant::EMPTY;
		}
		double intPart = MathFunctions::floor(MathFunctions::abs(decimalNumber));
		double sign = MathFunctions::sgn(decimalNumber);
		StringPtr signChar = StringInvariant::EMPTY;
		if (sign < 0) signChar = S(UTF("-"));
		if (intPart < numeralSystemBase) return S(*signChar) + S(digitChar(CAST_INT(intPart)));
		if (numeralSystemBase == 1) {
			int count = native_numeric_detail::checkedNativeInt(intPart, "NumberTheory.convDecimal2OthBase");
			if (count > 1000000) return S(UTF("NaN"));
			return signChar + S(String(count, UTF('1')));
		}
		String digits;
		double quotient = intPart;
		while (quotient >= 1.0) {
			int remainder = native_numeric_detail::checkedNativeInt(Math::mod(quotient, numeralSystemBase), "NumberTheory.convDecimal2OthBase");
			quotient = MathFunctions::floor(quotient / numeralSystemBase);
			digits.push_back(digitChar(remainder));
			if (mXparser::isCalculationCancelled(cancelId)) return S(UTF("NaN"));
		}
		if (sign < 0) digits.push_back(UTF('-'));
		std::reverse(digits.begin(), digits.end());
		return S(digits);
	}

	API_VISIBLE StringPtr NumberTheory::convDecimal2OthBase(double decimalNumber, int numeralSystemBase, int format) {
		if (Double::isNaN(decimalNumber)) return S(UTF("NaN"));
		if (numeralSystemBase < 1) return S(UTF("NaN"));
		if (numeralSystemBase > 36) return S(UTF("NaN"));
		StringPtr prefix = StringInvariant::EMPTY;
		if ((format == 1) || (format == 2)) prefix = UTF("b") + StringUtils::toString(numeralSystemBase) + UTF(".");
		if (format == 2) {
			if (numeralSystemBase == 2) prefix = S(UTF("b."));
			if (numeralSystemBase == 8) prefix = S(UTF("o."));
			if (numeralSystemBase == 16) prefix = S(UTF("h."));
		}
		StringPtr sign = StringInvariant::EMPTY;
		if (decimalNumber < 0) sign = S(UTF("-"));
		StringPtr numberLiteral = convDecimal2OthBase(MathFunctions::abs(decimalNumber), numeralSystemBase);
		return *numberLiteral == UTF("NaN") ? numberLiteral : sign + prefix + numberLiteral;
	}

	API_VISIBLE int NumberTheory::numberOfDigits(Long number) {
		if (number < 0) number = native_numeric_detail::checkedNativeAbsoluteLong(number, "NumberTheory.numberOfDigits");
		if (number < 10) return 1;
		if (number < 100) return 2;
		if (number < 1000) return 3;
		if (number < 10000) return 4;
		if (number < 100000) return 5;
		if (number < 1000000) return 6;
		if (number < 10000000) return 7;
		if (number < 100000000) return 8;
		if (number < 1000000000) return 9;
		if (number < 10000000000LL) return 10;
		if (number < 100000000000LL) return 11;
		if (number < 1000000000000LL) return 12;
		if (number < 10000000000000LL) return 13;
		if (number < 100000000000000LL) return 14;
		if (number < 1000000000000000LL) return 15;
		if (number < 10000000000000000LL) return 16;
		if (number < 100000000000000000LL) return 17;
		if (number < 1000000000000000000LL) return 18;
		return 19;
	}

	API_VISIBLE double NumberTheory::numberOfDigits(double number) {
		if (Double::isNaN(number)) return Double::NaN;
		if (Double::isInfinite(number)) return Double::POSITIVE_INFINITY;
		if (number < 0.0) number = -number;
		// All thresholds are integral, so taking the floor first cannot change the comparison.
		if (number < 10.0) return 1;
		return Double::numberOfIntegerDigits(number);
	}

	API_VISIBLE Long NumberTheory::numberOfDigits(Long number, Long numeralSystemBase) {
		return numberOfDigitsWithCancel(number, numeralSystemBase, 0);
	}

	API_VISIBLE Long NumberTheory::numberOfDigitsWithCancel(Long number, Long numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numeralSystemBase < 1) return -1;
		if (number < 0) number = native_numeric_detail::checkedNativeAbsoluteLong(number, "NumberTheory.numberOfDigits");
		if (numeralSystemBase == 10) return numberOfDigits(number);
		if (numeralSystemBase == 1) return CAST_INT(number);
		if (number < numeralSystemBase) return 1;
		Long quotient = number;
		Long digitsNum = 0;
		while (quotient >= 1) {
			if (mXparser::isCalculationCancelled(cancelId)) return Long{0};
			quotient = quotient / numeralSystemBase;
			digitsNum++;
		}
		return digitsNum;
	}

	API_VISIBLE double NumberTheory::numberOfDigits(double number, double numeralSystemBase) {
		return numberOfDigitsWithCancel(number, numeralSystemBase, 0);
	}

	API_VISIBLE double NumberTheory::numberOfDigitsWithCancel(double number, double numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(number)) return Double::NaN;
		if (Double::isNaN(numeralSystemBase)) return Double::NaN;
		if (Double::isInfinite(numeralSystemBase)) return Double::NaN;
		if (numeralSystemBase < 1.0) return Double::NaN;
		if (Double::isInfinite(number)) return Double::POSITIVE_INFINITY;
		if (number < 0.0) number = -number;
		number = MathFunctions::floor(number);
		numeralSystemBase = MathFunctions::floor(numeralSystemBase);
		if (numeralSystemBase == 10.0) return numberOfDigits(number);
		if (numeralSystemBase == 1.0) return native_numeric_detail::checkedNativeInt(number, "NumberTheory.numberOfDigits");
		if (number < numeralSystemBase) return 1;
		double quotient = number;
		double digitsNum = 0;
		while (quotient >= 1.0) {
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			quotient = MathFunctions::floor(quotient / numeralSystemBase);
			digitsNum++;
		}
		return digitsNum;
	}

	API_VISIBLE int NumberTheory::digitAtPosition(Long number, int position, int numeralSystemBase) {
		return digitAtPositionWithCancel(number, position, numeralSystemBase, 0);
	}

	API_VISIBLE int NumberTheory::digitAtPositionWithCancel(Long number, int position, int numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (numeralSystemBase < 1) return -1;
		if (number < 0) number = native_numeric_detail::checkedNativeAbsoluteLong(number, "NumberTheory.digitAtPosition");
		// Keep the legacy native decimal position range while reporting the full digit count.
		int digitsNum = numeralSystemBase == 10 ? Math::min(numberOfDigits(number), 10)
			: CAST_INT(numberOfDigitsWithCancel(number, numeralSystemBase, cancelId));
		// Java int negation wraps at MIN_VALUE; avoid undefined C++ negation.
		const int negativeDigitsNum = digitsNum == Integer::MIN_VALUE ? digitsNum : -digitsNum;
		if (position <= negativeDigitsNum) {
			if (numeralSystemBase > 1) return 0;
			else return -1;
		}
		if (position > digitsNum) return -1;
		if (numeralSystemBase == 1) return 1;
		ArrayPtr<int> digits = new_int(digitsNum);
		Long quotient = number;
		int digit;
		int digitIndex = digitsNum;
		while (quotient >= 1) {
			if (mXparser::isCalculationCancelled(cancelId)) return 0;
			digit = CAST_INT(quotient % numeralSystemBase);
			quotient = quotient / numeralSystemBase;
			digitIndex--;
			// Preserve the implicit Java array bound failure before an unsafe write.
			if (digitIndex < 0) throw std::out_of_range("NumberTheory.digitAtPosition digit index outside the native array");
			(*digits)(digitIndex) = digit;
		}
		if (position >= 1) return (*digits)(position - 1);
		else return (*digits)(digitsNum + position - 1);
	}

	API_VISIBLE int NumberTheory::digitAtPosition(Long number, int position) {
		return digitAtPosition(number, position, 10);
	}

	API_VISIBLE double NumberTheory::digitAtPosition(double number, double position, double numeralSystemBase) {
		return digitAtPositionWithCancel(number, position, numeralSystemBase, 0);
	}

	API_VISIBLE double NumberTheory::digitAtPositionWithCancel(double number, double position, double numeralSystemBase, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(number)) return Double::NaN;
		if (Double::isNaN(position)) return Double::NaN;
		if (Double::isNaN(numeralSystemBase)) return Double::NaN;
		if (Double::isInfinite(number)) return Double::NaN;
		if (Double::isInfinite(position)) return Double::NaN;
		if (Double::isInfinite(numeralSystemBase)) return Double::NaN;
		if (numeralSystemBase < 1.0) return Double::NaN;
		if (number < 0) number = -number;
		number = MathFunctions::floor(number);
		numeralSystemBase = MathFunctions::floor(numeralSystemBase);
		int digitsNum = native_numeric_detail::checkedNativeInt(numberOfDigitsWithCancel(number, numeralSystemBase, cancelId), "NumberTheory.digitAtPosition");
		if (position <= -digitsNum) {
			if (numeralSystemBase > 1.0) return 0;
			else return Double::NaN;
		}
		if (position > digitsNum) return Double::NaN;
		if (numeralSystemBase == 1.0) return 1.0;
		ArrayPtr<double> digits = new_double(digitsNum);
		double quotient = number;
		double digit;
		int digitIndex = digitsNum;
		while (quotient >= 1.0) {
			if (mXparser::isCalculationCancelled(cancelId)) return Double::NaN;
			digit = MathFunctions::floor(Math::mod(quotient, numeralSystemBase));
			quotient = MathFunctions::floor(quotient / numeralSystemBase);
			digitIndex--;
			if (digitIndex < 0) return Double::NaN;
			(*digits)(digitIndex) = digit;
		}
		if (position >= 1) return (*digits)(CAST_INT(position - 1));
		else return (*digits)(CAST_INT(digitsNum + position - 1));
	}

	API_VISIBLE double NumberTheory::digitAtPosition(double number, double position) {
		return decimalDigitAtPositionWithCancel(number, position, 0);
	}

	API_VISIBLE double NumberTheory::decimalDigitAtPositionWithCancel(double number, double position, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		return digitAtPositionWithCancel(number, position, 10.0, cancelId);
	}

	API_VISIBLE ArrayPtr<Long> NumberTheory::primeFactors(Long number) {
		return primeFactorsWithCancel(number, 0);
	}

	API_VISIBLE ArrayPtr<Long> NumberTheory::primeFactorsWithCancel(Long number, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		ArrayPtr<Long> longZeroArray = new_Long(0);
		ArrayPtr<Long> factors;
		if (number == 0) return longZeroArray;
		if (number < 0) number = native_numeric_detail::checkedNativeAbsoluteLong(number, "NumberTheory.primeFactors");
		if (number == 1) {
			factors = new_Long(1);
			(*factors)(0) = 1;
			return factors;
		}
		PrimesCachePtr cache = std::atomic_load_explicit(&mXparser::primesCache, std::memory_order_acquire);
		if (cache != nullptr)
			if (cache->getCacheStatus() == PrimesCache::CACHING_FINISHED)
				if (number <= Integer::MAX_VALUE)
					if (cache->primeTest(CAST_INT(number)) == PrimesCache::IS_PRIME) {
						factors = new_Long(1);
						(*factors)(0) = number;
						return factors;
					}
		Long n = number;
		ListPtr<Long> factorsList = new_List<Long>();
		std::optional<EvaluationContext> standalone;
		EvaluationContext* work = n > NUMBER_THEORY_WORK_BLOCK * NUMBER_THEORY_WORK_BLOCK
				? EvaluationContext::numericalWork(standalone) : nullptr;
		Long nextWorkCheck = 2;
		if (mXparser::isCalculationCancelled(cancelId)) return longZeroArray;
		for (Long i = 2; i <= n / i; i++) {
			if (work != nullptr && i == nextWorkCheck) {
				if (mXparser::isCalculationCancelled(cancelId)) return longZeroArray;
				int block = work->reserveNumericalWorkBlock((int)Math::min(CAST_LONG(NUMBER_THEORY_WORK_BLOCK), CAST_LONG(Math::sqrt(n)) - i + 1));
				if (block == 0) return longZeroArray;
				nextWorkCheck += block;
			}
			while (n % i == 0) {
				factorsList->add(i);
				n /= i;
				if (mXparser::isCalculationCancelled(cancelId)) return longZeroArray;
			}
		}
		if (n > 1) factorsList->add(n);
		int nfact = factorsList->size();
		factors = new_Long(nfact);
		for (int i = 0; i < nfact; i++) {
			(*factors)(i) = factorsList->get(i);
			if (mXparser::isCalculationCancelled(cancelId)) return longZeroArray;
		}
		return factors;
	}

	API_VISIBLE ArrayPtr<double> NumberTheory::primeFactors(double number) {
		return primeFactorsWithCancel(number, 0);
	}

	API_VISIBLE ArrayPtr<double> NumberTheory::primeFactorsWithCancel(double number, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		ArrayPtr<double> doubleZeroArray = new_double(0);
		ArrayPtr<double> factors;
		if (Double::isNaN(number)) return doubleZeroArray;
		if (Double::isInfinite(number)) return doubleZeroArray;
		number = MathFunctions::floor(MathFunctions::abs(number));
		if (number == 0.0) return doubleZeroArray;
		if (number == 1.0) {
			factors = new_double(1);
			(*factors)(0) = 1.0;
			return factors;
		}
		PrimesCachePtr cache = std::atomic_load_explicit(&mXparser::primesCache, std::memory_order_acquire);
		if (cache != nullptr)
			if (cache->getCacheStatus() == PrimesCache::CACHING_FINISHED)
				if (number <= Integer::MAX_VALUE)
					if (cache->primeTest(CAST_INT(number)) == PrimesCache::IS_PRIME) {
						factors = new_double(1);
						(*factors)(0) = number;
						return factors;
					}
		double n = number;
		ListPtr<double> factorsList = new_List<double>();
		std::optional<EvaluationContext> standalone;
		EvaluationContext* work = n > NUMBER_THEORY_WORK_BLOCK * NUMBER_THEORY_WORK_BLOCK
				? EvaluationContext::numericalWork(standalone) : nullptr;
		double nextWorkCheck = 2.0;
		if (mXparser::isCalculationCancelled(cancelId)) return doubleZeroArray;
		for (double i = 2.0; i <= MathFunctions::floor(n / i); MathFunctions::floor(i++)) {
			if (i == 9007199254740992.0) return doubleZeroArray;
			if (work != nullptr && i == nextWorkCheck) {
				if (mXparser::isCalculationCancelled(cancelId)) return doubleZeroArray;
				int block = work->reserveNumericalWorkBlock((int)Math::min(CAST_DOUBLE(NUMBER_THEORY_WORK_BLOCK), Math::floor(Math::sqrt(n)) - i + 1));
				if (block == 0) return doubleZeroArray;
				nextWorkCheck += block;
			}
			while (Math::mod(n, i) == 0) {
				factorsList->add(i);
				n = MathFunctions::floor(n / i);
				if (mXparser::isCalculationCancelled(cancelId)) return doubleZeroArray;
			}
		}
		if (n > 1.0) factorsList->add(n);
		int nfact = factorsList->size();
		factors = new_double(nfact);
		for (int i = 0; i < nfact; i++) {
			(*factors)(i) = factorsList->get(i);
			if (mXparser::isCalculationCancelled(cancelId)) return doubleZeroArray;
		}
		return factors;
	}

	API_VISIBLE double NumberTheory::numberOfPrimeFactors(double number) {
		return numberOfPrimeFactorsWithCancel(number, 0);
	}

	API_VISIBLE double NumberTheory::numberOfPrimeFactorsWithCancel(double number, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(number)) return Double::NaN;
		ArrayPtr<double> factors = primeFactorsWithCancel(number, cancelId);
		if (factors->rows <= 1) return factors->rows;
		ArrayPtr<double> factorsDist = NumberTheory::getDistValuesWithCancel(factors, false, cancelId);
		return factorsDist->rows;
	}

	API_VISIBLE double NumberTheory::primeFactorValue(double number, double id) {
		return primeFactorValueWithCancel(number, id, 0);
	}

	API_VISIBLE double NumberTheory::primeFactorValueWithCancel(double number, double id, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(number)) return Double::NaN;
		if (Double::isNaN(id)) return Double::NaN;
		if (Double::isInfinite(number)) return Double::NaN;
		if (Double::isInfinite(id)) return Double::NaN;
		number = MathFunctions::floor(MathFunctions::abs(number));
		if (number == 0.0) return Double::NaN;
		if (id < 1) return 1;
		id = MathFunctions::floor(id);
		if (id > Integer::MAX_VALUE) return 1;
		ArrayPtr<double> factors = primeFactorsWithCancel(number, cancelId);
		ArrayPtr<double> factorsDist = NumberTheory::getDistValuesWithCancel(factors, false, cancelId);
		int nfact = factorsDist->rows;
		if (id > nfact) return 1;
		return (*factorsDist)(CAST_INT(id - 1), 0);
	}

	API_VISIBLE double NumberTheory::primeFactorExponent(double number, double id) {
		return primeFactorExponentWithCancel(number, id, 0);
	}

	API_VISIBLE double NumberTheory::primeFactorExponentWithCancel(double number, double id, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(number)) return Double::NaN;
		if (Double::isNaN(id)) return Double::NaN;
		if (Double::isInfinite(number)) return Double::NaN;
		if (Double::isInfinite(id)) return Double::NaN;
		number = MathFunctions::floor(MathFunctions::abs(number));
		if (number == 0.0) return Double::NaN;
		if (id < 1) return 0;
		id = MathFunctions::floor(id);
		if (id > Integer::MAX_VALUE) return 0;
		ArrayPtr<double> factors = primeFactorsWithCancel(number, cancelId);
		ArrayPtr<double> factorsDist = NumberTheory::getDistValuesWithCancel(factors, false, cancelId);
		int nfact = factorsDist->rows;
		if (id > nfact) return 0;
		return (*factorsDist)(CAST_INT(id - 1), 1);
	}

	/**
	 * \brief Creates array representing fraction (sign, numerator and denominator).
	 * \param sign        Sign of the number represented by fraction
	 * \param numerator   Numerator from the fraction
	 * \param denominator Denominator from the fraction
	 * \return Returns array containing sign, numerator and denominator.
	 * Sign at index 0, numerator at index 1, denominator at index 2.
	 */
	API_VISIBLE ArrayPtr<double> NumberTheory::fractionToDoubleArray(double sign, double numerator, double denominator) {
		ArrayPtr<double> fraction = new_double(3);
		(*fraction)(0) = sign;
		(*fraction)(1) = numerator;
		(*fraction)(2) = denominator;
		return fraction;
	}

	/**
	 * \brief Creates array representing mixed fraction (sign, whole number, numerator and denominator).
	 * \param sign        Sign of the number represented by fraction
	 * \param whole       Whole number
	 * \param numerator   Numerator from the fraction
	 * \param denominator Denominator from the fraction
	 * \return Returns array containing whole number, numerator and denominator.
	 * Sign at index 0, whole number at index 1, numerator at index 2, denominator at index 3.
	 */
	API_VISIBLE ArrayPtr<double> NumberTheory::mixedFractionToDoubleArray(double sign, double whole, double numerator,
	                                                          double denominator) {
		ArrayPtr<double> mixedFraction = new_double(4);
		(*mixedFraction)(0) = sign;
		(*mixedFraction)(1) = whole;
		(*mixedFraction)(2) = numerator;
		(*mixedFraction)(3) = denominator;
		return mixedFraction;
	}

	API_VISIBLE ArrayPtr<double> NumberTheory::toFraction(double value) {
		return toFractionWithCancel(value, 0);
	}

	API_VISIBLE ArrayPtr<double> NumberTheory::toFractionWithCancel(double value, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (Double::isNaN(value)) return fractionToDoubleArray(Double::NaN, Double::NaN, Double::NaN);
		if (Double::isInfinite(value)) return fractionToDoubleArray(Double::NaN, Double::NaN, Double::NaN);
		if (value == 0) return fractionToDoubleArray(0, 0, 1);
		double sign = 1;
		if (value < 0) {
			value = -value;
			sign = -1;
		}
		double valueRound0 = MathFunctions::roundHalfUpWithCancel(value, 0, cancelId);
		double valueInt = Math::floor(value);
		double valueIntNumOfDigits = NumberTheory::numberOfDigits(valueInt);
		double multiplier = 1;
		for (int place = 1; place < valueIntNumOfDigits - 1; place++)
			multiplier = Math::floor(multiplier * 10);
		const double ERROR = BinaryRelations::DEFAULT_COMPARISON_EPSILON * multiplier;
		/*
		 * If already integer
		 */
		if (value >= 1) {
			if (Math::abs(value - valueRound0) <= ERROR)
				return fractionToDoubleArray(sign, valueInt, 1);
		}
		int ulpPosition = MathFunctions::ulpDecimalDigitsBefore(value);
		/*
		 * If ulp position shows no place for decimals
		 */
		if (ulpPosition <= 0)
			return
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
		while (n <= CAST_DOUBLE(TO_FRACTION_INIT_SEARCH_SIZE)) {
			if (mXparser::isCalculationCancelled(cancelId)) break;
			n++;
			quotient = n / valueDecimal;
			quotientRound0 = MathFunctions::roundHalfUpWithCancel(quotient, 0, cancelId);
			fracDecimal = n / quotientRound0;
			if ((Math::abs(quotient - quotientRound0) <= ERROR) || (Math::abs(fracDecimal - valueDecimal) <= ERROR)) {
				numerator = n;
				denominator = quotientRound0;
				gcd = NumberTheory::gcdWithCancel(numerator, denominator, cancelId);
				numerator = Math::floor(numerator / gcd);
				denominator = Math::floor(denominator / gcd);
				return fractionToDoubleArray(sign, Math::floor(valueInt * denominator + numerator), denominator);
			}
		}
		/*
		 * Second step based o GCD if initial search was not successful
		 */
		double valueRound = MathFunctions::roundHalfUpWithCancel(value, ulpPosition, cancelId);
		multiplier = 1;
		for (int place = 1; place < ulpPosition; place++)
			multiplier = Math::floor(multiplier * 10);
		double initNumerator = Math::floor(valueRound * multiplier);
		double initDenominator = multiplier;
		gcd = NumberTheory::gcdWithCancel(initNumerator, initDenominator, cancelId);
		numerator = Math::floor(initNumerator / gcd);
		denominator = Math::floor(initDenominator / gcd);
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
		int finalQuotientUlpPos = MathFunctions::ulpDecimalDigitsBefore(finalQuotient);
		if (finalQuotientUlpPos > 0)
			finalQuotient = MathFunctions::roundHalfUpWithCancel(finalQuotient, finalQuotientUlpPos - 1, cancelId);
		double finalQuotientFloor = Math::floor(finalQuotient);
		if (Math::abs(finalQuotient - finalQuotientFloor) <= ERROR) {
			numerator = Math::floor(numerator / b);
			denominator = Math::floor(denominator / b);
		}
		return fractionToDoubleArray(sign, numerator, denominator);
	}

	API_VISIBLE ArrayPtr<double> NumberTheory::toMixedFraction(double value) {
		ArrayPtr<double> fraction = toFraction(value);
		double sign = (*fraction)(0);
		double numerator = (*fraction)(1);
		double denominator = (*fraction)(2);
		if (Double::isNaN(numerator))
			return mixedFractionToDoubleArray(Double::NaN, Double::NaN, Double::NaN, Double::NaN);
		if (Double::isNaN(denominator))
			return mixedFractionToDoubleArray(Double::NaN, Double::NaN, Double::NaN, Double::NaN);
		if (numerator < denominator)
			return mixedFractionToDoubleArray(sign, 0, numerator, denominator);
		double whole = Math::floor(numerator / denominator);
		numerator = Math::floor(numerator - whole * denominator);
		return mixedFractionToDoubleArray(sign, whole, numerator, denominator);
	}

	API_VISIBLE StringPtr NumberTheory::fractionToString(const ArrayPtr<double> &fraction) {
		bool mixedFraction = false;
		if (fraction->length != 3 && fraction->length != 4) return ConstantValue::NAN_STR;
		const int signIdx = 0;
		const int wholeIdx = 1;
		int numeratorIdx;
		int denominatorIdx;
		if (fraction->length == 4) {
			mixedFraction = true;
			numeratorIdx = 2;
			denominatorIdx = 3;
		} else {
			numeratorIdx = 1;
			denominatorIdx = 2;
		}
		if (Double::isNaN((*fraction)(0))) return ConstantValue::NAN_STR;
		if (Double::isNaN((*fraction)(1))) return ConstantValue::NAN_STR;
		if (Double::isNaN((*fraction)(2))) return ConstantValue::NAN_STR;
		if (mixedFraction) if (Double::isNaN((*fraction)(3))) return ConstantValue::NAN_STR;
		double sign = (*fraction)(signIdx);
		double numerator = (*fraction)(numeratorIdx);
		double denominator = (*fraction)(denominatorIdx);
		StringPtr numeratorStr = S(Double::decimalFormat(numerator, 0));
		StringPtr denominatorStr = S(Double::decimalFormat(denominator, 0));
		if (!mixedFraction) {
			if (numerator == 0) return S(UTF("0"));
			if (denominator == 1) {
				if (sign >= 0)
					return numeratorStr;
				else
					return UTF("-") + numeratorStr;
			} else {
				if (sign >= 0)
					return numeratorStr + UTF("/") + denominatorStr;
				else
					return UTF("-") + numeratorStr + UTF("/") + denominatorStr;
			}
		} else {
			double whole = (*fraction)(wholeIdx);
			StringPtr wholeStr = S(Double::decimalFormat(whole, 0));
			if (numerator == 0) {
				if (whole == 0)
					return S(UTF("0"));
				else {
					if (sign >= 0)
						return wholeStr;
					else
						return UTF("-") + wholeStr;
				}
			} else {
				if (whole == 0) {
					if (sign >= 0)
						return numeratorStr + UTF("/") + denominatorStr;
					else
						return UTF("-") + numeratorStr + UTF("/") + denominatorStr;
				} else {
					if (sign >= 0)
						return wholeStr + UTF("+") + numeratorStr + UTF("/") + denominatorStr;
					else
						return UTF("-") + wholeStr + UTF("-") + numeratorStr + UTF("/") + denominatorStr;
				}
			}
		}
	}

	API_VISIBLE StringPtr NumberTheory::toFractionString(double value) {
		return fractionToString(toFraction(value));
	}

	API_VISIBLE StringPtr NumberTheory::toMixedFractionString(double value) {
		return fractionToString(toMixedFraction(value));
	}
} // org::mariuszgromada::math::mxparser::mathcollection
