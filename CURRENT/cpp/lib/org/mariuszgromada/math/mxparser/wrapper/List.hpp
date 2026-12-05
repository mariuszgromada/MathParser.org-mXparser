/*
 * @(#)List.hpp        6.2.0    2026-12-01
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

#ifndef ORG_MARIUSZGROMADA_MATH_MXPARSER_WRAPPER_LIST_H
#define ORG_MARIUSZGROMADA_MATH_MXPARSER_WRAPPER_LIST_H

#include "org/mariuszgromada/math/mxparser/aliases/AliasesFunctionsStd.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesStd.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesUser.hpp"
#include <cstddef>
#include <mutex>
#include <memory>
#include <set>
#include <utility>
#include <type_traits>
#include <vector>

namespace org::mariuszgromada::math::mxparser::wrapper {

	namespace detail {
		// Only private native definition lists mark self slots. Other lists retain
		// their original strong-value storage and do not allocate this metadata.
		template<typename T> struct SelfSlotType {
			static constexpr bool supported = false;
			using Weak = std::weak_ptr<void>;
			static T lock(const Weak&) { return T{}; }
			static Weak observe(const T&) { return {}; }
			static bool matches(const Weak&, const T&) { return false; }
		};
		template<typename T> struct SelfSlotType<std::shared_ptr<T>> {
			static constexpr bool supported = true;
			using Weak = std::weak_ptr<T>;
			static std::shared_ptr<T> lock(const Weak& value) { return value.lock(); }
			static Weak observe(const std::shared_ptr<T>& value) { return value; }
			static bool matches(const Weak& owner, const std::shared_ptr<T>& value) { return value && owner.lock() == value; }
		};

		/*
		 * Keep the real vector storage, iterator types and serialization shape.
		 * Single and short-range shared_ptr erasure use specialized paths.
		 * Other value types retain std::vector's original move/exception behavior.
		 */
		template<typename T> struct ListElementEraser {
			static void erase(std::vector<T>& values, std::size_t index) {
				using Difference = typename std::vector<T>::difference_type;
				values.erase(values.begin() + static_cast<Difference>(index));
			}
		};

		template<typename U> struct ListElementEraser<std::shared_ptr<U>> {
			using Value = std::shared_ptr<U>;
			using Vector = std::vector<Value>;
			using Difference = typename Vector::difference_type;

			static void erase(Vector& values, std::size_t index) {
#if !defined(NDEBUG) || defined(_GLIBCXX_DEBUG) || defined(_GLIBCXX_ASSERTIONS) || \
    (defined(_ITERATOR_DEBUG_LEVEL) && _ITERATOR_DEBUG_LEVEL != 0) || \
    (defined(_MSVC_STL_HARDENING) && _MSVC_STL_HARDENING != 0) || \
    (defined(_MSVC_STL_HARDENING_VECTOR) && _MSVC_STL_HARDENING_VECTOR != 0) || \
    (defined(_LIBCPP_ENABLE_ASSERTIONS) && _LIBCPP_ENABLE_ASSERTIONS != 0) || \
    (defined(_LIBCPP_DEBUG_LEVEL) && _LIBCPP_DEBUG_LEVEL != 0) || \
    (defined(_LIBCPP_HARDENING_MODE) && defined(_LIBCPP_HARDENING_MODE_NONE) && \
     _LIBCPP_HARDENING_MODE != _LIBCPP_HARDENING_MODE_NONE)
				// Keep the standard library's checked-iterator diagnostics in debug builds.
				values.erase(values.begin() + static_cast<Difference>(index));
#else
				const std::size_t count = values.size();
				// Invalid indices retain the standard library's diagnostics/contract.
				// Short-circuit before subtracting: the fast path handles valid slots only.
				if (index >= count || count - index - 1 < 9) {
					values.erase(values.begin() + static_cast<Difference>(index));
					return;
				}
				eraseLongShift(values, index);
#endif
			}

			// Native representation adapter. Caller excludes weak-self metadata.
			// Invalid/short/other-width and hardened cases retain the original range.
			static bool eraseSmallRange(Vector& values, std::size_t first, std::size_t last) {
#if !defined(NDEBUG) || defined(_GLIBCXX_DEBUG) || defined(_GLIBCXX_ASSERTIONS) || \
    (defined(_ITERATOR_DEBUG_LEVEL) && _ITERATOR_DEBUG_LEVEL != 0) || \
    (defined(_MSVC_STL_HARDENING) && _MSVC_STL_HARDENING != 0) || \
    (defined(_MSVC_STL_HARDENING_VECTOR) && _MSVC_STL_HARDENING_VECTOR != 0) || \
    (defined(_LIBCPP_ENABLE_ASSERTIONS) && _LIBCPP_ENABLE_ASSERTIONS != 0) || \
    (defined(_LIBCPP_DEBUG_LEVEL) && _LIBCPP_DEBUG_LEVEL != 0) || \
    (defined(_LIBCPP_HARDENING_MODE) && defined(_LIBCPP_HARDENING_MODE_NONE) && \
     _LIBCPP_HARDENING_MODE != _LIBCPP_HARDENING_MODE_NONE)
				(void)values; (void)first; (void)last;
				return false;
#else
				if (first >= last || last > values.size()) return false;
				const std::size_t width = last - first;
				if (values.size() - last < 9) return false;
				if (width == 2) eraseSmallRangeShift<2>(values, first);
				else if (width == 3) eraseSmallRangeShift<3>(values, first);
				else return false;
				return true;
#endif
			}

		private:
			template<std::size_t Width>
			static void eraseSmallRangeShift(Vector& values, std::size_t first) {
				const std::size_t remaining = values.size() - Width;
				Value* hole = values.data() + first;
				Value* const stop = values.data() + remaining;
				// Reproduce the original range's first ownership-changing moves in order.
				// The guard guarantees at least Width survivors to move into these slots.
				for (std::size_t i = 0; i < Width; ++i)
					hole[i] = std::move(hole[i + Width]);
				hole += Width;
				// Each destination is now a moved-from, genuinely empty shared_ptr.
				while (stop - hole >= 32) {
					hole[0].swap(hole[0 + Width]);
					hole[1].swap(hole[1 + Width]);
					hole[2].swap(hole[2 + Width]);
					hole[3].swap(hole[3 + Width]);
					hole[4].swap(hole[4 + Width]);
					hole[5].swap(hole[5 + Width]);
					hole[6].swap(hole[6 + Width]);
					hole[7].swap(hole[7 + Width]);
					hole[8].swap(hole[8 + Width]);
					hole[9].swap(hole[9 + Width]);
					hole[10].swap(hole[10 + Width]);
					hole[11].swap(hole[11 + Width]);
					hole[12].swap(hole[12 + Width]);
					hole[13].swap(hole[13 + Width]);
					hole[14].swap(hole[14 + Width]);
					hole[15].swap(hole[15 + Width]);
					hole[16].swap(hole[16 + Width]);
					hole[17].swap(hole[17 + Width]);
					hole[18].swap(hole[18 + Width]);
					hole[19].swap(hole[19 + Width]);
					hole[20].swap(hole[20 + Width]);
					hole[21].swap(hole[21 + Width]);
					hole[22].swap(hole[22 + Width]);
					hole[23].swap(hole[23 + Width]);
					hole[24].swap(hole[24 + Width]);
					hole[25].swap(hole[25 + Width]);
					hole[26].swap(hole[26 + Width]);
					hole[27].swap(hole[27 + Width]);
					hole[28].swap(hole[28 + Width]);
					hole[29].swap(hole[29 + Width]);
					hole[30].swap(hole[30 + Width]);
					hole[31].swap(hole[31 + Width]);
					hole += 32;
				}
				while (hole != stop) {
					hole[0].swap(hole[Width]);
					++hole;
				}
				// Retain range-overload size/destruction semantics; all tail owners empty.
				values.erase(values.begin() + static_cast<Difference>(remaining), values.end());
			}

			// Keep the long loop separate so the common short-erase dispatch remains
			// small and can be inlined independently in the evaluator.
			static void eraseLongShift(Vector& values, std::size_t index) {
				Value* hole = values.data() + index;
				Value* const last = values.data() + values.size() - 1;
				// The first assignment is the same ownership-changing operation as in
				// vector::erase: replace the erased owner with its successor. This also
				// handles owning aliases whose stored pointer is nullptr. It leaves the
				// source slot empty and preserves the normal first-release ordering.
				*hole = std::move(hole[1]);
				++hole;

				// The destination is always empty. swap transfers ownership into that
				// hole and leaves the next source empty, without move-assignment cleanup
				// for each surviving element. Public shared_ptr operations only: no
				// memcpy, layout assumptions, manual destruction or deferred reclamation.
				// A fixed small block exposes adjacent swaps to the optimizer and avoids
				// a costly dependency chain seen with a simple single-swap loop.
#if defined(__clang__)
				while (last - hole >= 8) {
					hole[0].swap(hole[1]);
					hole[1].swap(hole[2]);
					hole[2].swap(hole[3]);
					hole[3].swap(hole[4]);
					hole[4].swap(hole[5]);
					hole[5].swap(hole[6]);
					hole[6].swap(hole[7]);
					hole[7].swap(hole[8]);
					hole += 8;
				}
#else
				while (last - hole >= 32) {
					hole[0].swap(hole[1]);
					hole[1].swap(hole[2]);
					hole[2].swap(hole[3]);
					hole[3].swap(hole[4]);
					hole[4].swap(hole[5]);
					hole[5].swap(hole[6]);
					hole[6].swap(hole[7]);
					hole[7].swap(hole[8]);
					hole[8].swap(hole[9]);
					hole[9].swap(hole[10]);
					hole[10].swap(hole[11]);
					hole[11].swap(hole[12]);
					hole[12].swap(hole[13]);
					hole[13].swap(hole[14]);
					hole[14].swap(hole[15]);
					hole[15].swap(hole[16]);
					hole[16].swap(hole[17]);
					hole[17].swap(hole[18]);
					hole[18].swap(hole[19]);
					hole[19].swap(hole[20]);
					hole[20].swap(hole[21]);
					hole[21].swap(hole[22]);
					hole[22].swap(hole[23]);
					hole[23].swap(hole[24]);
					hole[24].swap(hole[25]);
					hole[25].swap(hole[26]);
					hole[26].swap(hole[27]);
					hole[27].swap(hole[28]);
					hole[28].swap(hole[29]);
					hole[29].swap(hole[30]);
					hole[30].swap(hole[31]);
					hole[31].swap(hole[32]);
					hole += 32;
				}
				while (last - hole >= 8) {
					hole[0].swap(hole[1]);
					hole[1].swap(hole[2]);
					hole[2].swap(hole[3]);
					hole[3].swap(hole[4]);
					hole[4].swap(hole[5]);
					hole[5].swap(hole[6]);
					hole[6].swap(hole[7]);
					hole[7].swap(hole[8]);
					hole += 8;
				}
#endif
				while (hole != last) {
					hole[0].swap(hole[1]);
					++hole;
				}
				// The last shared_ptr is now genuinely empty. No owner is retained in
				// unused capacity, and every surviving object keeps its control block.
				values.pop_back();
			}
		};
	} // namespace detail


	template<typename T>
	class API_VISIBLE List {
	public:
		// Explicit declaration permits portable member-level DLL instantiation.
		~List() = default;

		List() {
			vectorList = new_Vector<T>();
			vectorList->reserve(10);
		}

		explicit List(int size) {
			vectorList = new_Vector<T>();
			vectorList->reserve(size > 0 ? size : 0);
		}

		void add(const T &element) {
			const int index = size();
			const bool weak = prepareWeakSelfSlot(index, element);
			try {
				if constexpr (detail::SelfSlotType<T>::supported) {
					// Avoid a temporary strong owner on the ordinary shared_ptr path.
					if (weak) vectorList->push_back(T{});
					else vectorList->push_back(element);
				} else vectorList->push_back(weak ? T{} : element);
			}
			catch (...) { if (weak) selfSlots->positions.erase(index); throw; }
			refreshSelfPins();
		}

		// Technical native adapter for a newly created owner. Existing add remains
		// non-consuming; metadata-backed and generic paths use its original logic.
		void addOwned(T element) {
			if constexpr (detail::SelfSlotType<T>::supported) {
				if (!selfSlots) {
					vectorList->push_back(std::move(element));
					return;
				}
			}
			add(element);
		}

		void addAll(const ListPtr<T> &listToAdd) {
			const int count = listToAdd->size();
			if constexpr (detail::SelfSlotType<T>::supported) {
				if (!listToAdd->selfSlots) {
					// getRef keeps native aliases and avoids a temporary owner per entry.
					for (int i = 0; i < count; i++) add(listToAdd->getRef(i));
					return;
				}
			}
			for (int i = 0; i < count; i++) add(listToAdd->get(i));
		}

		void add(int index, const T &element) {
			if (selfSlots) {
				std::set<int> positions;
				for (int position : selfSlots->positions) positions.insert(position >= index ? position + 1 : position);
				selfSlots->positions.swap(positions);
			}
			vectorList->insert(vectorList->begin() + index, element);
			storeSelfWeakly(index, element);
			refreshSelfPins();
		}

		T get(int index) const {
			if (selfSlots && selfSlots->positions.count(index)) return detail::SelfSlotType<T>::lock(selfSlots->owner);
			return vectorList->at(index);
		}

		const T& getRef(int index) const {
			return vectorList->at(index);
		}

		T top() const {
			return get(CAST_INT(vectorList->size()) - 1);
		}

		const T& topRef() const {
			return vectorList->back();
		}

		void pop() const {
			if (selfSlots) selfSlots->positions.erase(CAST_INT(vectorList->size()) - 1);
			vectorList->pop_back();
			refreshSelfPins();
		}

		void set(int index, const T &element) {
			(void)vectorList->at(index);
			const bool weak = prepareWeakSelfSlot(index, element);
			if (!weak && selfSlots) selfSlots->positions.erase(index);
			vectorList->at(index) = weak ? T{} : element;
			refreshSelfPins();
		}

		bool isEmpty() {
			return vectorList->empty();
		}

		bool contains(const T &element) {
			for (int i = 0; i < CAST_INT(vectorList->size()); i++) {
				if (get(i) == element) return true;
			}
			return false;
		}

		bool contains(const T &element) const {
			for (int i = 0; i < CAST_INT(vectorList->size()); i++) {
				if (get(i) == element) return true;
			}
			return false;
		}

		bool containsByPtrDeref(const T &element) {
			if (element == nullptr) return false;
			for (int i = 0; i < CAST_INT(vectorList->size()); i++) {
				const T entry = get(i);
				if (entry != nullptr && *entry == *element) return true;
			}
			return false;
		}

		bool containsByPtrDeref(const T &element) const {
			if (element == nullptr) return false;
			for (int i = 0; i < CAST_INT(vectorList->size()); i++) {
				const T entry = get(i);
				if (entry != nullptr && *entry == *element) return true;
			}
			return false;
		}

		void remove(int index) {
			eraseSelfPositions(index, index + 1);
			eraseVectorElement(index);
			refreshSelfPins();
		}

		void remove(const T &element) {
			for (int i = 0; i < size(); i++) {
				if (get(i) == element) { remove(i); return; }
			}
		}

		void removeByPtrDeref(const T &element) const {
			if (element == nullptr) return;
			for (int i = 0; i < CAST_INT(vectorList->size()); i++) {
				const T entry = get(i);
				if (entry != nullptr && *entry == *element) {
					eraseSelfPositions(i, i + 1);
					eraseVectorElement(i);
					refreshSelfPins();
					return;
				}
			}
		}

		void clearSubList(int startIndexInclusive, int endIndexExclusive) {
			eraseSelfPositions(startIndexInclusive, endIndexExclusive);
			if constexpr (detail::SelfSlotType<T>::supported) {
				// Preserve the range overload for tail erases: some standard libraries
				// update size before destruction in single erase, but after it in range erase.
				// Only a valid, non-tail shared_ptr slot has an identical first move and
				// an empty final destructor. Weak-self lists retain the original overload.
				if (!selfSlots && startIndexInclusive >= 0 && endIndexExclusive > startIndexInclusive
					&& endIndexExclusive - startIndexInclusive == 1
					&& static_cast<std::size_t>(endIndexExclusive) < vectorList->size()) {
					eraseVectorElement(startIndexInclusive);
					refreshSelfPins();
					return;
				}
				if (!selfSlots && startIndexInclusive >= 0 && detail::ListElementEraser<T>::eraseSmallRange(*vectorList,
						static_cast<std::size_t>(startIndexInclusive), static_cast<std::size_t>(endIndexExclusive))) {
					refreshSelfPins();
					return;
				}
			}
			auto vectorListBegin = vectorList->begin();
			vectorList->erase(vectorListBegin + startIndexInclusive, vectorListBegin + endIndexExclusive);
			refreshSelfPins();
		}

		void clear() {
			vectorList->clear();
			if (selfSlots) selfSlots->positions.clear();
			refreshSelfPins();
		}

		[[nodiscard]] bool isEmpty() const {
			return vectorList->empty();
		}

		int size() {
			return CAST_INT(vectorList->size());
		}

		void push(const T &element) {
			add(element);
		}

		T &operator[](size_t index) {
			return (*vectorList)[index];
		}

		const T &operator[](size_t index) const {
			return (*vectorList)[index];
		}

		typename std::vector<T>::iterator begin() {
			return vectorList->begin();
		}

		typename std::vector<T>::const_iterator begin() const {
			return vectorList->begin();
		}

		typename std::vector<T>::iterator end() {
			return vectorList->end();
		}

		typename std::vector<T>::const_iterator end() const {
			return vectorList->end();
		}

		mutable std::mutex mtx;

	private:
		// Engine-only bridge: get() supplies a retained owner for this parameter.
		// Original public set/get and metadata-backed/hardened paths stay intact.
		void setRetainedToken(int index, T element) {
#if !defined(NDEBUG) || defined(_GLIBCXX_DEBUG) || defined(_GLIBCXX_ASSERTIONS) || \
    (defined(_ITERATOR_DEBUG_LEVEL) && _ITERATOR_DEBUG_LEVEL != 0) || \
    (defined(_MSVC_STL_HARDENING) && _MSVC_STL_HARDENING != 0) || \
    (defined(_MSVC_STL_HARDENING_VECTOR) && _MSVC_STL_HARDENING_VECTOR != 0) || \
    (defined(_LIBCPP_ENABLE_ASSERTIONS) && _LIBCPP_ENABLE_ASSERTIONS != 0) || \
    (defined(_LIBCPP_DEBUG_LEVEL) && _LIBCPP_DEBUG_LEVEL != 0) || \
    (defined(_LIBCPP_HARDENING_MODE) && defined(_LIBCPP_HARDENING_MODE_NONE) && \
     _LIBCPP_HARDENING_MODE != _LIBCPP_HARDENING_MODE_NONE)
			set(index, element);
#else
			if constexpr (std::is_same_v<T, org::mariuszgromada::math::mxparser::parsertokens::TokenPtr>) {
				if (!selfSlots) {
					// Keep element alive through any callback caused by overwriting the slot.
					T& destination = vectorList->at(index);
					T replacement(element);
					destination.swap(replacement);
					return;
				}
			}
			set(index, element);
#endif
		}

		void eraseVectorElement(int index) const {
			if (selfSlots) {
				// Definition lists with weak-self metadata retain the exact old erase
				// path and its interaction with self pins and destructor callbacks.
				vectorList->erase(vectorList->begin() + index);
				return;
			}
			detail::ListElementEraser<T>::erase(*vectorList, static_cast<std::size_t>(index));
		}

		VectorPtr<T> vectorList = nullptr;

		friend class org::mariuszgromada::math::mxparser::Expression;
		friend class org::mariuszgromada::math::mxparser::Argument;
		friend class org::mariuszgromada::math::mxparser::Function;
		friend class org::mariuszgromada::math::mxparser::PrimitiveElement;
		friend class org::mariuszgromada::math::mxparser::RecursiveArgument;

		struct SelfPin {
			T value{};
			const void* excludedOwner = nullptr;
			const void* sourceList = nullptr;
			bool enabled = true;
		};
		struct SelfSlots {
			typename detail::SelfSlotType<T>::Weak owner;
			std::set<int> positions;
			std::vector<std::weak_ptr<SelfPin>> views;
			mutable std::recursive_mutex viewsMutex;
			bool (*isIntrinsicSelf)(const T&, const void*) = nullptr;
		};
		std::unique_ptr<SelfSlots> selfSlots;

		T lockSelfOwner() const {
			return selfSlots ? detail::SelfSlotType<T>::lock(selfSlots->owner) : T{};
		}

		T lockReferencedSelfOwner() const {
			return selfSlots && !selfSlots->positions.empty() ? lockSelfOwner() : T{};
		}

		void makeSelfWeak(const T& owner) {
			if constexpr (detail::SelfSlotType<T>::supported) {
			if (owner == T{}) return;
			if (selfSlots && lockSelfOwner() != owner && !selfSlots->positions.empty()) return;
			if (!selfSlots) selfSlots = std::make_unique<SelfSlots>();
			selfSlots->owner = detail::SelfSlotType<T>::observe(owner);
			for (int i = 0; i < size(); i++) {
				if (vectorList->at(i) == owner) {
					selfSlots->positions.insert(i);
					vectorList->at(i) = T{};
				}
			}
			refreshSelfPins();
			}
		}

		bool prepareWeakSelfSlot(int index, const T& element) {
			if constexpr (detail::SelfSlotType<T>::supported) {
				if (!selfSlots || !element) return false;
				const std::lock_guard<std::recursive_mutex> lock(selfSlots->viewsMutex);
				if (selfSlots->positions.empty() && selfSlots->isIntrinsicSelf && selfSlots->isIntrinsicSelf(element, this))
					selfSlots->owner = detail::SelfSlotType<T>::observe(element);
				if (detail::SelfSlotType<T>::matches(selfSlots->owner, element)) {
					// Allocate metadata before publishing a self entry, so failure
					// cannot strand a new strong constructor self cycle.
					selfSlots->positions.insert(index);
					return true;
				}
			}
			return false;
		}

		void storeSelfWeakly(int index, const T& element) {
			if (selfSlots && detail::SelfSlotType<T>::matches(selfSlots->owner, element)) {
				selfSlots->positions.insert(index);
				vectorList->at(index) = T{};
			}
		}

		void refreshSelfPins() const {
			if (!selfSlots) return;
			const std::lock_guard<std::recursive_mutex> lock(selfSlots->viewsMutex);
			if constexpr (detail::SelfSlotType<T>::supported) {
				if (selfSlots->positions.empty() && selfSlots->isIntrinsicSelf) {
					for (int i = 0; i < CAST_INT(vectorList->size()); i++) {
						const T candidate = vectorList->at(i);
						if (candidate && selfSlots->isIntrinsicSelf(candidate, this)) {
							const_cast<List*>(this)->makeSelfWeak(candidate);
							break;
						}
					}
				}
			}
			refreshSelfPinsLocked();
		}

		void refreshSelfPinsLocked() const {
			if constexpr (detail::SelfSlotType<T>::supported) {
				if (!selfSlots) return;
				const T target = lockReferencedSelfOwner();
				for (size_t i = selfSlots->views.size(); i-- > 0;) {
					const auto view = selfSlots->views[i].lock();
					if (!view) { selfSlots->views.erase(selfSlots->views.begin() + i); continue; }
					view->value = view->enabled && target.get() != view->excludedOwner ? target : T{};
				}
			}
		}

		void configureSelfPin(std::shared_ptr<SelfPin>& view, const void* excludedOwner, bool enabled) {
			if (!enabled || !selfSlots) { view.reset(); return; }
			const std::lock_guard<std::recursive_mutex> lock(selfSlots->viewsMutex);
			if (!view || view->sourceList != this) {
				view = std::make_shared<SelfPin>();
				view->sourceList = this;
				selfSlots->views.push_back(view);
			}
			view->excludedOwner = excludedOwner;
			view->enabled = enabled;
			refreshSelfPinsLocked();
		}

		void setSelfTest(bool (*test)(const T&, const void*)) {
			if (!selfSlots) selfSlots = std::make_unique<SelfSlots>();
			const std::lock_guard<std::recursive_mutex> lock(selfSlots->viewsMutex);
			selfSlots->isIntrinsicSelf = test;
		}

		void eraseSelfPositions(int start, int end) const {
			if (!selfSlots) return;
			std::set<int> positions;
			for (int position : selfSlots->positions) {
				if (position < start) positions.insert(position);
				else if (position >= end) positions.insert(position - (end - start));
			}
			selfSlots->positions.swap(positions);
		}

		static inline const int serialClassID = 71;
		static inline const Long serialVersionUID = getSerialVersionUID(serialClassID);
		friend class cereal::access;
		template<class Archive>
		void serialize(Archive& archive) {
			if constexpr (Archive::is_saving::value) {
				if (selfSlots && !selfSlots->positions.empty()) {
					// Keep the original List/vector/shared_ptr binary shape and order.
					auto values = new_Vector<T>();
					values->reserve(vectorList->size());
					for (int i = 0; i < size(); i++) values->push_back(get(i));
					archive(cereal::make_nvp("vectorList", values));
					return;
				}
			}
			if constexpr (Archive::is_loading::value) selfSlots.reset();
			archive(NVP(vectorList));
			// A nested Function can tag this list while its vector is loading.
			// Preserve that tag, then convert self entries after vector assignment.
			if constexpr (Archive::is_loading::value) {
				if (selfSlots) makeSelfWeak(lockSelfOwner());
			}
		}
	};

	template<typename T>
	ListPtr<T> new_List() {
		return std::make_shared<List<T>>();;
	}

	template<typename T>
	ListPtr<T> new_List(int size) {
		return std::make_shared<List<T>>(size);
	}

	template<typename T>
	StackPtr<T> new_Stack() {
		return std::make_shared<List<T>>();
	}

	inline ListPtr<int> new_ListInt() {
		return std::make_shared<List<int>>();
	}

} // namespace org::mariuszgromada::math::mxparser::wrapper

#endif // ORG_MARIUSZGROMADA_MATH_MXPARSER_WRAPPER_LIST_H
