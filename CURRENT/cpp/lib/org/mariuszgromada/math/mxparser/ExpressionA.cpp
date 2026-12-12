/*
 * @(#)ExpressionA.cpp        6.2.0    2026-12-04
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

#include "org/mariuszgromada/math/mxparser/LaTeX.hpp"
#include "org/mariuszgromada/math/mxparser/MathJSON.hpp"
#include "org/mariuszgromada/math/mxparser/Expression.hpp"
// --------------------------------------------------------------------------
#include "org/mariuszgromada/math/mxparser/Argument.hpp"
#include "org/mariuszgromada/math/mxparser/CalcStepsRegister.hpp"
#include "org/mariuszgromada/math/mxparser/CloneCache.hpp"
#include "org/mariuszgromada/math/mxparser/Constant.hpp"
#include "org/mariuszgromada/math/mxparser/EvaluationContext.hpp"
#include "org/mariuszgromada/math/mxparser/Function.hpp"
#include "org/mariuszgromada/math/mxparser/License.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/BinaryRelations.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/BooleanAlgebra.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/Calculus.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/MathConstants.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/MathFunctions.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/NumberTheory.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/ProbabilityDistributions.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/SpecialFunctions.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/Statistics.hpp"
#include "org/mariuszgromada/math/mxparser/mathcollection/Units.hpp"
#include "org/mariuszgromada/math/mxparser/Miscellaneous.hpp"
#include "org/mariuszgromada/math/mxparser/mXparser.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/BinaryRelation.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/BitwiseOperator.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/BooleanOperator.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/CalculusOperator.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/ConstantValue.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Function1Arg.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Function2Arg.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Function3Arg.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/FunctionVariadic.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/KeyWord.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Operator.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/ParserSymbol.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/RandomVariable.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Token.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Unit.hpp"
#include "org/mariuszgromada/math/mxparser/RecursiveArgument.hpp"
#include "org/mariuszgromada/math/mxparser/StringInvariant.hpp"
#include "org/mariuszgromada/math/mxparser/syntaxchecker/CharStream.hpp"
#include "org/mariuszgromada/math/mxparser/syntaxchecker/SyntaxChecker.hpp"
#include "org/mariuszgromada/math/mxparser/syntaxchecker/SyntaxCheckerTokenManager.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/Math.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/PtrsSet.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/SystemUtils.hpp"
#include <algorithm>
#include <array>
#include <atomic>
#include <cstdint>
#include <limits>
#include <optional>
#include <string_view>
#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>

namespace org::mariuszgromada::math::mxparser::parsertokens {
	namespace {
		thread_local const StringPtr* cachedNumberKeyword = nullptr;

		struct NumberKeywordCache {
			StringPtr keyword;

			// An earlier-initialized thread-local object can calculate during its destructor.
			~NumberKeywordCache() { cachedNumberKeyword = &ParserSymbol::NUMBER_STR; }
		};

		const StringPtr &updateNumberKeywordCache(const StringPtr &defaultKeyword) {
			// Retain the original string, with a control block local to the evaluating thread.
			static thread_local NumberKeywordCache cache;
			try {
				cache.keyword = StringPtr(std::make_shared<StringPtr>(defaultKeyword), defaultKeyword.get());
			} catch (const OutOfMemoryError &) {
				return ParserSymbol::NUMBER_STR;
			}
			cachedNumberKeyword = &cache.keyword;
			return cache.keyword;
		}
	}

	const StringPtr &ParserSymbol::numberKeywordForReduction() {
		// Preserve the exact owner of any caller-replaced public label.
		if (!NUMBER_STR || NUMBER_STR != defaultNumberKeyword
				|| NUMBER_STR.owner_before(defaultNumberKeyword) || defaultNumberKeyword.owner_before(NUMBER_STR))
			return NUMBER_STR;

		const StringPtr* keyword = cachedNumberKeyword;
		if (keyword != nullptr && keyword->get() == NUMBER_STR.get()) return *keyword;
		return updateNumberKeywordCache(defaultNumberKeyword);
	}
}

namespace org::mariuszgromada::math::mxparser::syntaxchecker {
	const SyntaxCheckerTokenManager *exchangePooledExpressionSyntaxTokenManager(
			const SyntaxCheckerTokenManager *manager) noexcept;

	namespace {
		bool syntaxNestingTooDeep(const StringPtr &text, int maxSyntaxNestingDepth) {
			std::size_t length = text->length();
			int depth = 0;
			bool insideUnit = false;
			for (std::size_t i = 0; i < length; i++) {
				Char character = (*text)[i];
				if (character == UTF('[')) insideUnit = true;
				else if (character == UTF(']')) insideUnit = false;
				else if (character == UTF('(')) {
					if (!insideUnit && i < length - 2 && (*text)[i + 1] == UTF('+') && (*text)[i + 2] == UTF(')')) {
						i += 2;
						continue;
					}
					if (++depth > maxSyntaxNestingDepth) return true;
				} else if (character == UTF(')') && !insideUnit && depth > 0) depth--;
			}
			return false;
		}

		thread_local bool tokenCacheClosed = false;

		struct TokenBlockCache {
			std::array<void *, 32> blocks{};
			std::size_t count = 0;

			~TokenBlockCache() {
				tokenCacheClosed = true;
				while (count != 0) ::operator delete(blocks[--count]);
			}
		};

		TokenBlockCache *tokenBlockCache() {
			if (tokenCacheClosed) return nullptr;
			static thread_local TokenBlockCache cache;
			return &cache;
		}

		class RecycledSyntaxToken final : public JavaCCToken {
		public:
			RecycledSyntaxToken(int kind, const JJString &image) : JavaCCToken(kind, image) {}

			void *operator new(std::size_t size) {
				TokenBlockCache *cache = tokenBlockCache();
				if (cache != nullptr && cache->count != 0) return cache->blocks[--cache->count];
				return ::operator new(size);
			}

			void operator delete(void *block) noexcept {
				TokenBlockCache *cache = tokenBlockCache();
				if (cache != nullptr && cache->count < cache->blocks.size())
					cache->blocks[cache->count++] = block;
				else
					::operator delete(block);
			}
		};

		class ScopedExpressionSyntaxTokenPool {
			const SyntaxCheckerTokenManager *previous;
		public:
			explicit ScopedExpressionSyntaxTokenPool(const SyntaxCheckerTokenManager *manager)
				: previous(exchangePooledExpressionSyntaxTokenManager(manager)) {}

			~ScopedExpressionSyntaxTokenPool() { exchangePooledExpressionSyntaxTokenManager(previous); }
		};
	}

	JavaCCToken *newPooledExpressionSyntaxToken(int kind, const JJString &image) {
		return new RecycledSyntaxToken(kind, image);
	}

	namespace {
		class ExpressionGrammarValidation {
		public:
			const int shortSyntaxBufferSize;
			const CharStreamPtr stream;
			SyntaxCheckerTokenManagerPtr tokenManager;
			const SyntaxCheckerPtr parser;
			std::optional<String> acceptedText;

			ExpressionGrammarValidation(const StringPtr &text, int shortSyntaxBufferSize)
				: shortSyntaxBufferSize(shortSyntaxBufferSize),
				  stream(shortSyntaxBufferSize > 0 ? std::make_shared<CharStream>(*text, 0, 0, shortSyntaxBufferSize)
				                    : new_CharStream(text)),
				  tokenManager(new_SyntaxCheckerTokenManager(stream)),
				  parser(new_SyntaxChecker(tokenManager)) {}

			void reset(const StringPtr &text) {
				acceptedText.reset();
				stream->ReInit(*text, 0, 0, shortSyntaxBufferSize);
				tokenManager->ReInit(stream.get(), 0);
				parser->ReInit(tokenManager.get());
			}

			bool check(const StringPtr &text) {
				if (acceptedText && *acceptedText == *text) return true;
				if (shortSyntaxBufferSize == 0) return parser->checkSyntax();
				ScopedExpressionSyntaxTokenPool pool(tokenManager.get());
				if (!parser->checkSyntax()) return false;
				acceptedText = *text;
				return true;
			}
		};

		thread_local bool grammarValidationClosed = false;

		struct GrammarValidationSlot {
			std::unique_ptr<ExpressionGrammarValidation> context;

			~GrammarValidationSlot() { grammarValidationClosed = true; }
		};

		GrammarValidationSlot &grammarValidationSlot() {
			static thread_local GrammarValidationSlot slot;
			return slot;
		}

		std::unique_ptr<ExpressionGrammarValidation> prepareGrammarValidation(const StringPtr &text, int maxSyntaxNestingDepth, int shortSyntaxBufferSize) {
			std::size_t length = text->size();
			// Short input cannot contain enough opening parentheses to exceed the limit.
			if (length > static_cast<std::size_t>(maxSyntaxNestingDepth) && syntaxNestingTooDeep(text, maxSyntaxNestingDepth)) return nullptr;
			// Leave one slot free for EOF; larger inputs keep the normal growable stream.
			if (grammarValidationClosed || length == 0 || length >= static_cast<std::size_t>(shortSyntaxBufferSize))
				return std::make_unique<ExpressionGrammarValidation>(text, 0);
			auto &cached = grammarValidationSlot().context;
			if (!cached || cached->shortSyntaxBufferSize != shortSyntaxBufferSize)
				return std::make_unique<ExpressionGrammarValidation>(text, shortSyntaxBufferSize);
			auto validation = std::move(cached);
			if (!validation->acceptedText || *validation->acceptedText != *text) validation->reset(text);
			return validation;
		}
	}
}

namespace org::mariuszgromada::math::mxparser {
	using namespace org::mariuszgromada::math::mxparser::expressionutils;
	using namespace org::mariuszgromada::math::mxparser::wrapper;
	using namespace org::mariuszgromada::math::mxparser::mathcollection;
	using namespace org::mariuszgromada::math::mxparser::stringutils;
	using namespace org::mariuszgromada::math::mxparser::miscellaneous;
	using namespace org::mariuszgromada::math::mxparser::parsertokens;

	API_VISIBLE StringPtr Expression::TYPE_DESC = nullptr;
	API_VISIBLE const ListPtr<ExpressionPtr> Expression::LIST_PTR_OF_EXPRESSION_PTR_ALWAYS_EMPTY = new_List<ExpressionPtr>();

	API_VISIBLE StringPtr Expression::StringInvariantEMPTY() {
		return StringInvariant::EMPTY;
	}

	STATIC_VARS_INITI_CPP(Expression,
		STATIC_VARS_INITI_DEPENDENCY(ParserSymbol);
		STATIC_VARS_INITI_DEPENDENCY(StringInvariant);
		STATIC_VARS_PARTIAL_INITI_DEPENDENCY(StringModel);

		INIT_WITH_NA(TYPE_DESC);
	);


	/*=================================================
	 *
	 * Related expressions handling
	 *
	 *=================================================
	 */
	/**
	 * \brief Adds related expression
	 * The same expression could be added more than once
	 * For example when
	 * \param expression          the expression
	 */
	API_VISIBLE void Expression::addRelatedExpression(const ExpressionPtr &expression) {
		if (expression == nullptr || expression == THIS(Expression))
			return;
		for (int i = relatedExpressionsList->size() - 1; i >= 0; i--) {
			const ExpressionPtr related = relatedExpressionsList->getRef(i).lock();
			if (related == expression) return;
			if (related == nullptr) relatedExpressionsList->remove(i);
		}
		relatedExpressionsList->add(expression);
	}

	/**
	 * \brief Removes related expression
	 * \param expression          the expression
	 */
	API_VISIBLE void Expression::removeRelatedExpression(const ExpressionPtr &expression) {
		for (int i = relatedExpressionsList->size() - 1; i >= 0; i--) {
			const ExpressionPtr related = relatedExpressionsList->getRef(i).lock();
			if (related == nullptr || related == expression) relatedExpressionsList->remove(i);
		}
	}

	/**
	 * \brief Prints related expression list
	 */
	API_VISIBLE void Expression::showRelatedExpressions() const {
		mXparser::consolePrintln();
		mXparser::consolePrintln(
			description + StringInvariant::SPACE_EQUAL_SPACE + expressionString + StringInvariant::COLON);
		for (const std::weak_ptr<Expression>& observer : *relatedExpressionsList)
			if (const ExpressionPtr e = observer.lock())
				mXparser::consolePrintln(
					StringInvariant::RIGHT_ARROW_SPACE + e->description + StringInvariant::SPACE_EQUAL_SPACE + e->
					expressionString);
	}

	API_VISIBLE StringPtr Expression::getErrorMessage() const {
		return StringUtils::cleanNewLineAtTheEnd(errorMessage);
	}

	API_VISIBLE bool Expression::getSyntaxStatus() const {
		return this->syntaxStatus;
	}

	/**
	 * \brief Package level method for passing
	 * information about errors identified
	 * on the constructors level
	 * \param syntaxStatus Syntax status
	 * \param errorMessage Error message
	 * \sa org::mariuszgromada::math::mxparser::Function
	 */
	API_VISIBLE void Expression::setSyntaxStatus(bool syntaxStatus, const StringPtr &errorMessage) {
		this->syntaxStatus = syntaxStatus;
		this->errorMessage = errorMessage;
		this->expressionWasModified = false;
		markAsNotFullyCompiled();
	}

	API_VISIBLE void Expression::markAsNotFullyCompiled() {
		reusableTokensSource = nullptr;
		reusableTokens = nullptr;
		isFullyCompiled = false;
		initialCompilationDetails = nullptr;
	}

	struct Expression::ModificationFrame {
		using Iterator = std::vector<std::weak_ptr<Expression>>::iterator;

		Expression *expression;
		ModifiedExpressions *visited;
		std::unique_ptr<ModifiedExpressions> branchVisited;
		Iterator observer;
		Iterator end;
		ExpressionPtr child;
		std::unique_ptr<ModificationFrame> next;

		ModificationFrame(Expression *expression, ModifiedExpressions *visited)
				: expression(expression), visited(visited) {}

		ModificationFrame(ModificationFrame &&frame) noexcept
				: expression(std::exchange(frame.expression, nullptr)), visited(frame.visited),
				  branchVisited(std::move(frame.branchVisited)), observer(frame.observer), end(frame.end),
				  child(std::move(frame.child)) {}

		~ModificationFrame() {
			// A parent's pin keeps this expression alive while its frame is active.
			child.reset();
			if (expression != nullptr) expression->recursionCallPending = false;
		}
	};

	struct Expression::ModificationContinuation {
		// The first suspended frame pins this observer until the recursive call returns.
		Expression *child;
		ModifiedExpressions *visited;
		std::unique_ptr<ModificationFrame> firstFrame;
		ModificationFrame *lastFrame = nullptr;

		ModificationContinuation(Expression *child, ModifiedExpressions *visited)
				: child(child), visited(visited) {}

		~ModificationContinuation() {
			clearPendingModifications(std::move(firstFrame));
		}

		void suspend(std::unique_ptr<ModificationFrame> frame) {
			ModificationFrame *last = frame.get();
			if (lastFrame == nullptr) firstFrame = std::move(frame);
			else lastFrame->next = std::move(frame);
			lastFrame = last;
		}
	};

	/**
	 * \brief Sets expression status to modified
	 * Calls setExpressionModifiedFlag() method
	 * to all related expressions.
	 */
	API_VISIBLE void Expression::setExpressionModifiedFlag() {
		setExpressionModifiedFlag(nullptr, mXparser::getMaxAllowedDefinitionRecursionDepth());
	}

	void Expression::setExpressionModifiedFlag(ModifiedExpressions *visited, int maxDepth) {
		auto continuation = propagateExpressionModifiedFlag(visited, maxDepth);
		if (continuation == nullptr) return;
		std::unique_ptr<ModificationFrame> pending;
		try {
			while (continuation != nullptr || pending != nullptr) {
				if (continuation != nullptr) {
					// Resume the child before visiting the remaining observers of its ancestors.
					continuation->lastFrame->next = std::move(pending);
					pending = std::move(continuation->firstFrame);
					continuation = continuation->child->propagateExpressionModifiedFlag(continuation->visited, maxDepth);
				} else {
					auto frame = std::move(pending);
					pending = std::move(frame->next);
					continuation = propagateModifiedObservers(*frame, maxDepth);
				}
			}
		} catch (...) {
			clearPendingModifications(std::move(pending));
			throw;
		}
	}

	std::unique_ptr<Expression::ModificationContinuation> Expression::propagateExpressionModifiedFlag(
			ModifiedExpressions *visited, int remainingDepth) {
		if (recursionCallPending) return nullptr;
		if (visited != nullptr) {
			// Releasing a native owner may run a caller's deleter and revalidate an earlier node.
			if (reusableTokensSource || reusableTokens || initialCompilationDetails || errorMessage.use_count() == 1)
				visited->clear();
			else if (!visited->insert(this).second)
				return nullptr;
		}
		recursionCallPending = true;
		ModificationFrame frame(this, visited);
		recursionCallsCounter = 0;
		internalClone = false;
		expressionWasModified = true;
		syntaxStatus = SYNTAX_STATUS_UNKNOWN;
		markAsNotFullyCompiled();
		errorMessage = StringInvariant::EMPTY;
		int size = relatedExpressionsList->size();
		if (size == 0) return nullptr;
		// A chain needs no visited set until paths can diverge.
		if (visited == nullptr && size > 1) {
			frame.branchVisited = std::make_unique<ModifiedExpressions>();
			frame.visited = frame.branchVisited.get();
		}
		frame.observer = relatedExpressionsList->begin();
		frame.end = relatedExpressionsList->end();
		return propagateModifiedObservers(frame, remainingDepth);
	}

	std::unique_ptr<Expression::ModificationContinuation> Expression::propagateModifiedObservers(
			ModificationFrame &frame, int remainingDepth) {
		while (frame.observer != frame.end) {
			if (frame.child == nullptr) {
				frame.child = frame.observer->lock();
				if (frame.child != nullptr) {
					std::unique_ptr<ModificationContinuation> continuation;
					if (remainingDepth > 1)
						continuation = frame.child->propagateExpressionModifiedFlag(frame.visited, remainingDepth - 1);
					else
						continuation = std::make_unique<ModificationContinuation>(frame.child.get(), frame.visited);
					if (continuation != nullptr) {
						continuation->suspend(std::make_unique<ModificationFrame>(std::move(frame)));
						return continuation;
					}
				}
			}
			// A resumed frame still owns the same pin. Release it before advancing the cursor.
			// Releasing the last observer pin can reenter through a caller-owned deleter.
			if (frame.visited != nullptr && frame.child.use_count() == 1) frame.visited->clear();
			frame.child.reset();
			++frame.observer;
		}
		return nullptr;
	}

	void Expression::clearPendingModifications(std::unique_ptr<ModificationFrame> frame) {
		while (frame != nullptr) {
			auto next = std::move(frame->next);
			frame = std::move(next);
		}
	}

	/**
	 * \brief Common variables while expression initializing
	 */
	API_VISIBLE void Expression::expressionInternalVarsInit() {
		description = StringInvariant::EMPTY;
		errorMessage = StringInvariant::EMPTY;
		errorMessageCalculate = StringInvariant::EMPTY;
		computingTime = 0;
		recursionCallPending = false;
		recursionCallsCounter = 0;
		internalClone = false;
		forwardErrorMessage = true;
		parserKeyWordsOnly = false;
		verboseMode = false;
		syntaxStatus = false;
		isFullyCompiled = false;
		impliedMultiplicationMode = mXparser::impliedMultiplicationMode;
		unicodeKeyWordsEnabled = mXparser::unicodeKeyWordsEnabled;
		attemptToFixExpStrEnabled = mXparser::attemptToFixExpStrEnabled;
		disableRounding = KEEP_ROUNDING_SETTINGS;
	}

	/**
	 * \brief Common elements while expression initializing
	 */
	API_VISIBLE void Expression::expressionInit() {
		/*
		 * New lists
		 */
		argumentsList = new_List<ArgumentPtr>(0);
		functionsList = new_List<FunctionPtr>(0);
		constantsList = new_List<ConstantPtr>(0);
		relatedExpressionsList = new_List<std::weak_ptr<Expression>>(0);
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
	API_VISIBLE void Expression::executeConstructorConst() {
		expressionString = StringInvariant::EMPTY;
		expressionInit();
		setExpressionModifiedFlag();
	}

	/**
	 * \brief Constructor - creates new expression from expression string.
	 * \param expressionString    definition of the expression
	 * \param parserKeyWordsOnly  if true then all keywords such as functions,
	 *                            constants, arguments will not be recognized.
	 */
	API_VISIBLE void Expression::executeConstructorConst(const StringPtr &expressionString, bool parserKeyWordsOnly) {
		expressionInit();
		this->expressionString = expressionString;
		setExpressionModifiedFlag();
		this->parserKeyWordsOnly = parserKeyWordsOnly;
	}

	API_VISIBLE void Expression::executeConstructorConst(StringPtr &expressionString, bool parserKeyWordsOnly) {
		executeConstructorConst(CONST_STRING_PTR(expressionString), parserKeyWordsOnly);
	}

	API_VISIBLE void Expression::executeConstructorConst(const String &expressionString, bool parserKeyWordsOnly) {
		executeConstructorConst(S(expressionString), parserKeyWordsOnly);
	}

	API_VISIBLE void Expression::executeConstructorConst(String &expressionString, bool parserKeyWordsOnly) {
		executeConstructorConst(CONST_STRING(expressionString), parserKeyWordsOnly);
	}

	/**
	 * \brief Package level constructor - creates new expression from subexpression
	 * (sublist of the tokens list), arguments list, functions list and
	 * constants list (used by the internal calculus operations, etc...).
	 * \param expressionString    the expression string
	 * \param initialTokens       the tokens list (starting point - no tokenizing,
	 *                                 no syntax checking)
	 * \param argumentsList       the arguments list
	 * \param functionsList       the functions list
	 * \param constantsList       the constants list
	 * \param disableUlpRounding Whether ULP rounding is disabled.
	 * \param UDFExpression Whether this is a user-defined function expression.
	 * \param UDFVariadicParamsAtRunTime The variadic parameter values supplied at runtime.
	 */
	API_VISIBLE void Expression::executeConstructorConst(const StringPtr &expressionString, const ListPtr<TokenPtr> &initialTokens,
	                                         const ListPtr<ArgumentPtr> &argumentsList,
	                                         const ListPtr<FunctionPtr> &functionsList,
	                                         const ListPtr<ConstantPtr> &constantsList, bool disableUlpRounding,
	                                         bool UDFExpression, const ListPtr<double> &UDFVariadicParamsAtRunTime) {
		executeConstructorConst(expressionString, initialTokens, argumentsList, functionsList, constantsList, disableUlpRounding,
		                        UDFExpression, UDFVariadicParamsAtRunTime, mXparser::optionsChangesetNumber.load(std::memory_order_acquire));
		tokensFromParent = false;
	}

	void Expression::executeConstructorConst(const StringPtr &expressionString, const ListPtr<TokenPtr> &initialTokens,
	                                         const ListPtr<ArgumentPtr> &argumentsList, const ListPtr<FunctionPtr> &functionsList,
	                                         const ListPtr<ConstantPtr> &constantsList, bool disableUlpRounding, bool UDFExpression,
	                                         const ListPtr<double> &UDFVariadicParamsAtRunTime, int optionsChangesetNumber) {
		this->expressionString = expressionString;
		this->initialTokens = initialTokens;
		tokensFromParent = true;
		this->argumentsList = argumentsList;
		this->functionsList = functionsList;
		this->constantsList = constantsList;
		retainWeakDefinitionOwners();
		relatedExpressionsList = new_List<std::weak_ptr<Expression>>();
		expressionWasModified = false;
		syntaxStatus = NO_SYNTAX_ERRORS;
		this->optionsChangesetNumber = optionsChangesetNumber;
		isFullyCompiled = false;
		description = StringInvariant::INTERNAL;
		errorMessage = StringInvariant::EMPTY;
		errorMessageCalculate = StringInvariant::EMPTY;
		computingTime = 0;
		recursionCallPending = false;
		recursionCallsCounter = 0;
		internalClone = false;
		forwardErrorMessage = true;
		parserKeyWordsOnly = false;
		verboseMode = false;
		impliedMultiplicationMode = mXparser::impliedMultiplicationMode;
		unicodeKeyWordsEnabled = mXparser::unicodeKeyWordsEnabled;
		attemptToFixExpStrEnabled = mXparser::attemptToFixExpStrEnabled;
		this->UDFExpression = UDFExpression;
		this->UDFVariadicParamsAtRunTime = UDFVariadicParamsAtRunTime;
		this->disableRounding = disableUlpRounding;
		setSilentMode();
		disableRecursiveMode();
	}

	API_VISIBLE void Expression::executeConstructorConst(StringPtr &expressionString, ListPtr<TokenPtr> &initialTokens,
	                                         ListPtr<ArgumentPtr> &argumentsList, ListPtr<FunctionPtr> &functionsList,
	                                         ListPtr<ConstantPtr> &constantsList, bool disableUlpRounding,
	                                         bool UDFExpression, ListPtr<double> &UDFVariadicParamsAtRunTime) {
		executeConstructorConst(CONST_STRING_PTR(expressionString),
		                        CONST_LIST_TOKEN(initialTokens),
		                        CONST_LIST_ARGUMENT(argumentsList),
		                        CONST_LIST_FUNCTION(functionsList),
		                        CONST_LIST_CONSTANT(constantsList), disableUlpRounding,
		                        UDFExpression, CONST_LIST_DOUBLE(UDFVariadicParamsAtRunTime));
	}

	ExpressionPtr Expression::new_ExpressionFromParent(const StringPtr &expressionString, const ListPtr<TokenPtr> &initialTokens,
	                                                   const ListPtr<ArgumentPtr> &argumentsList, const ListPtr<FunctionPtr> &functionsList,
	                                                   const ListPtr<ConstantPtr> &constantsList, bool disableUlpRounding, bool UDFExpression,
	                                                   const ListPtr<double> &UDFVariadicParamsAtRunTime, int optionsChangesetNumber) {
		ExpressionPtr expression = std::make_shared<Expression>(expressionString, initialTokens, argumentsList, functionsList, constantsList,
		                                                        disableUlpRounding, UDFExpression, UDFVariadicParamsAtRunTime, optionsChangesetNumber);
		expression->postConstructorSync();
		return expression;
	}

	/**
	 * \brief Package level constructor - creates new expression from expression string,
	 * arguments list, functions list and constants list (used by the
	 * RecursiveArgument class).
	 *
	 * No related expressions at the beginning.
	 * \param expressionString    the expression string
	 * \param argumentsList       the arguments list
	 * \param functionsList       the functions list
	 * \param constantsList       the constants list
	 * \param internal            the marker for internal processing
	 * \sa org::mariuszgromada::math::mxparser::Argument
	 * \sa org::mariuszgromada::math::mxparser::RecursiveArgument
	 * \sa org::mariuszgromada::math::mxparser::Function
	 * \sa org::mariuszgromada::math::mxparser::Constant
	 * \param UDFExpression Whether this is a user-defined function expression.
	 * \param UDFVariadicParamsAtRunTime The variadic parameter values supplied at runtime.
	 */
	API_VISIBLE void Expression::executeConstructorConst(const StringPtr &expressionString,
	                                         const ListPtr<ArgumentPtr> &argumentsList,
	                                         const ListPtr<FunctionPtr> &functionsList,
	                                         const ListPtr<ConstantPtr> &constantsList, bool internal,
	                                         bool UDFExpression, const ListPtr<double> &UDFVariadicParamsAtRunTime) {
		this->expressionString = expressionString;
		expressionInternalVarsInit();
		setSilentMode();
		disableRecursiveMode();
		this->argumentsList = argumentsList;
		this->functionsList = functionsList;
		this->constantsList = constantsList;
		retainWeakDefinitionOwners();
		this->UDFExpression = UDFExpression;
		this->UDFVariadicParamsAtRunTime = UDFVariadicParamsAtRunTime;
		relatedExpressionsList = new_List<std::weak_ptr<Expression>>();
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::executeConstructorConst(StringPtr &expressionString, ListPtr<ArgumentPtr> &argumentsList,
	                                         ListPtr<FunctionPtr> &functionsList, ListPtr<ConstantPtr> &constantsList,
	                                         bool internal, bool UDFExpression,
	                                         ListPtr<double> &UDFVariadicParamsAtRunTime) {
		executeConstructorConst(CONST_STRING_PTR(expressionString),
		                        CONST_LIST_ARGUMENT(argumentsList),
		                        CONST_LIST_FUNCTION(functionsList),
		                        CONST_LIST_CONSTANT(constantsList), internal, UDFExpression,
		                        CONST_LIST_DOUBLE(UDFVariadicParamsAtRunTime));
	}

	/*
	 * Private constructor - expression cloning.
	 */
	API_VISIBLE void Expression::executeConstructorConst(const ExpressionPtr &expressionToClone, bool isThreadSafeClone,
	                                         const CloneCachePtr &cloneCache) {
		expressionString = expressionToClone->expressionString;
		expressionStringCleaned = expressionToClone->expressionStringCleaned;
		description = expressionToClone->description;
		computingTime = expressionToClone->computingTime;
		expressionWasModified = expressionToClone->expressionWasModified;
		recursiveMode = expressionToClone->recursiveMode;
		verboseMode = expressionToClone->verboseMode;
		impliedMultiplicationMode = expressionToClone->impliedMultiplicationMode;
		impliedMultiplicationError = expressionToClone->impliedMultiplicationError;
		disableRounding = expressionToClone->disableRounding;
		syntaxStatus = expressionToClone->syntaxStatus;
		isFullyCompiled = expressionToClone->isFullyCompiled;
		errorMessage = expressionToClone->errorMessage;
		errorMessageCalculate = expressionToClone->errorMessageCalculate;
		errorMessageBeforeCalculation = expressionToClone->errorMessageBeforeCalculation;
		errorMessageAfterCalculation = expressionToClone->errorMessageAfterCalculation;
		parserKeyWordsOnly = expressionToClone->parserKeyWordsOnly;
		unicodeKeyWordsEnabled = expressionToClone->unicodeKeyWordsEnabled;
		attemptToFixExpStrEnabled = expressionToClone->attemptToFixExpStrEnabled;
		UDFExpression = expressionToClone->UDFExpression;
		forwardErrorMessage = expressionToClone->forwardErrorMessage;
		optionsChangesetNumber = expressionToClone->optionsChangesetNumber;
		tokensFromParent = expressionToClone->tokensFromParent;


		if (isThreadSafeClone) {
			// The next tokenization builds fresh keyword and implied-multiplication lookups.
			if (expressionToClone->UDFVariadicParamsAtRunTime != nullptr) {
				UDFVariadicParamsAtRunTime = new_List<double>();
				UDFVariadicParamsAtRunTime->addAll(expressionToClone->UDFVariadicParamsAtRunTime);
			}
			internalClone = expressionToClone->internalClone;
			relatedExpressionsList = new_List<std::weak_ptr<Expression>>();
			registerThreadSafeCloneElementsToPostConstructorSync(expressionToClone, cloneCache);
			return;
		}

		hasCalculationState = expressionToClone->hasCalculationState;
		calculationStateContext = expressionToClone->calculationStateContext;
		calculationStateOperation = expressionToClone->calculationStateOperation;
		recursionCallPending = expressionToClone->recursionCallPending;
		recursionCallsCounter = expressionToClone->recursionCallsCounter;
		keyWordsList = expressionToClone->keyWordsList;
		UDFVariadicParamsAtRunTime = expressionToClone->UDFVariadicParamsAtRunTime;
		neverParseForImpliedMultiplication = expressionToClone->neverParseForImpliedMultiplication;
		internalClone = true;
		argumentsList = expressionToClone->argumentsList;
		functionsList = expressionToClone->functionsList;
		constantsList = expressionToClone->constantsList;
		retainWeakDefinitionOwners();
		relatedExpressionsList = expressionToClone->relatedExpressionsList;
	}

	API_VISIBLE void Expression::executeConstructorConst(ExpressionPtr &expressionToClone, bool isThreadSafeClone,
	                                         CloneCachePtr &cloneCache) {
		executeConstructorConst(CONST_EXPRESSION(expressionToClone), isThreadSafeClone,
		                        CONST_CLONE_CACHE(cloneCache));
	}


	API_VISIBLE void Expression::executeConstructorConst(const StringPtr &expressionString) {
		expressionInit();
		this->expressionString = expressionString;
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::executeConstructorConst(StringPtr &expressionString) {
		executeConstructorConst(CONST_STRING_PTR(expressionString));
	}

	API_VISIBLE void Expression::executeConstructorConst(const String &expressionString) {
		executeConstructorConst(S(expressionString));
	}

	API_VISIBLE void Expression::executeConstructorConst(String &expressionString) {
		executeConstructorConst(CONST_STRING(expressionString));
	}

	API_VISIBLE void Expression::setExpressionString(const StringPtr &expressionString) {
		this->expressionString = expressionString;
		expressionStringCleaned = StringInvariant::EMPTY;
		setExpressionModifiedFlag();
	}

	API_VISIBLE StringPtr Expression::getExpressionString() {
		return expressionString;
	}

	API_VISIBLE StringPtr Expression::getCanonicalExpressionString() {
		StringBuilderPtr canonicalExpression = new_StringBuilder();
		ListPtr<TokenPtr> tokens = getCopyOfInitialTokens();
		for (const TokenPtr& t : *tokens)
			canonicalExpression->append(t->tokenStr);
		return canonicalExpression->toString();
	}

	API_VISIBLE void Expression::clearExpressionString() {
		expressionString = StringInvariant::EMPTY;
		expressionStringCleaned = StringInvariant::EMPTY;
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::setDescription(const StringPtr &description) {
		this->description = description;
	}

	API_VISIBLE StringPtr Expression::getDescription() {
		return description;
	}

	API_VISIBLE void Expression::clearDescription() {
		this->description = StringInvariant::EMPTY;
	}

	API_VISIBLE void Expression::setVerboseMode() {
		verboseMode = true;
	}

	API_VISIBLE void Expression::setSilentMode() {
		verboseMode = false;
	}

	API_VISIBLE bool Expression::getVerboseMode() const {
		return verboseMode;
	}

	API_VISIBLE void Expression::enableImpliedMultiplicationMode() {
		if (impliedMultiplicationMode) return;
		impliedMultiplicationMode = true;
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::disableImpliedMultiplicationMode() {
		if (!impliedMultiplicationMode) return;
		impliedMultiplicationMode = false;
		setExpressionModifiedFlag();
	}

	API_VISIBLE bool Expression::checkIfImpliedMultiplicationMode() const {
		return impliedMultiplicationMode;
	}

	API_VISIBLE void Expression::enableUnicodeBuiltinKeyWordsMode() {
		if (unicodeKeyWordsEnabled) return;
		unicodeKeyWordsEnabled = true;
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::disableUnicodeBuiltinKeyWordsMode() {
		if (!unicodeKeyWordsEnabled) return;
		unicodeKeyWordsEnabled = false;
		setExpressionModifiedFlag();
	}

	API_VISIBLE bool Expression::checkIfUnicodeBuiltinKeyWordsMode() const {
		return unicodeKeyWordsEnabled;
	}

	API_VISIBLE void Expression::enableAttemptToFixExpStrMode() {
		if (attemptToFixExpStrEnabled) return;
		attemptToFixExpStrEnabled = true;
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::disableAttemptToFixExpStrMode() {
		if (!attemptToFixExpStrEnabled) return;
		attemptToFixExpStrEnabled = false;
		setExpressionModifiedFlag();
	}

	API_VISIBLE bool Expression::checkIfAttemptToFixExpStrMode() const {
		return attemptToFixExpStrEnabled;
	}

	/**
	 * \brief Sets recursive mode
	 */
	API_VISIBLE void Expression::setRecursiveMode() {
		recursiveMode = true;
	}

	/**
	 * \brief Disables recursive mode
	 */
	API_VISIBLE void Expression::disableRecursiveMode() {
		recursiveMode = false;
	}

	API_VISIBLE bool Expression::getRecursiveMode() const {
		return recursiveMode;
	}

	/**
	 * \brief An indicator of whether an error message
	 * should be passed from the current expression
	 * to the expression that called it.
	 * \param forward If true then message is being forwarded.
	 */
	API_VISIBLE void Expression::setForwardErrorMessage(bool forward) {
		if (forward == forwardErrorMessage) return;
		errorMessage = StringInvariant::EMPTY;
		errorMessageCalculate = StringInvariant::EMPTY;
		forwardErrorMessage = forward;
	}

	API_VISIBLE double Expression::getComputingTime() const {
		return computingTime;
	}

	API_VISIBLE void Expression::addDefinitions(const ListPtr<PrimitiveElementPtr> &elements) {
		if (elements == nullptr)
			throw std::invalid_argument("Native definition list must not be null");
		for (const PrimitiveElementPtr &e: *elements)
			addDefinitions(e);
	}

	API_VISIBLE void Expression::addDefinitions(const PrimitiveElementPtr &element) {
		if (element == nullptr) return;
		switch (element->getMyTypeId()) {
			case Argument::TYPE_ID:
			case RecursiveArgument::TYPE_ID_RECURSIVE:
				addArguments(CONST_ARGUMENT(PtrCast<Argument, PrimitiveElement>(element)));
				break;
			case Constant::TYPE_ID:
				addConstants(CONST_CONSTANT(PtrCast<Constant, PrimitiveElement>(element)));
				break;
			case Function::TYPE_ID:
				addFunctions(CONST_FUNCTION(PtrCast<Function, PrimitiveElement>(element)));
				break;
			default: break;
		}
	}

	API_VISIBLE void Expression::removeDefinitions(const ListPtr<PrimitiveElementPtr> &elements) {
		for (const PrimitiveElementPtr &e : *elements)
			removeDefinitions(e);
	}

	API_VISIBLE void Expression::removeDefinitions(const PrimitiveElementPtr &element) {
		if (element == nullptr) return;;
		switch (element->getMyTypeId()) {
			case Argument::TYPE_ID:
			case RecursiveArgument::TYPE_ID_RECURSIVE:
				removeArguments(CONST_ARGUMENT(PtrCast<Argument, PrimitiveElement>(element)));
				break;
			case Constant::TYPE_ID:
				removeConstants(CONST_CONSTANT(PtrCast<Constant, PrimitiveElement>(element)));
				break;
			case Function::TYPE_ID:
				removeFunctions(CONST_FUNCTION(PtrCast<Function, PrimitiveElement>(element)));
				break;
			default:
				break;
		}
	}

	/*=================================================
	 *
	 * Arguments handling API
	 *
	 *=================================================
	 */
	API_VISIBLE void Expression::addArguments(const ListPtr<ArgumentPtr> &arguments) {
		for (const ArgumentPtr &arg : *arguments)
			addArguments(arg);
	}

	API_VISIBLE void Expression::addArguments(const ArgumentPtr &argument) {
		if (argument == nullptr) return;
		if (argumentBodyOwner.expired() && argument->argumentExpression.get() == this) {
			argumentBodyOwner = argument;
			isDefinitionBody = true;
			retainWeakDefinitionOwners();
		}
		argumentsList->add(argument);

		if (argument->getArgumentBodyType() == Argument::BODY_RUNTIME) {
			if (iAmFullyConstructed)
				argument->addRelatedExpression(THIS(Expression));
			else
				addRelatedExpressionToPostConstructorSync(argument);
		}

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::defineArguments(const ListPtr<StringPtr> &argumentsNames) {
		for (const StringPtr& argName : *argumentsNames)
			defineArguments(argName);
	}

	API_VISIBLE void Expression::defineArguments(const StringPtr &argumentName) {
		if (argumentName == nullptr) return;
		ArgumentPtr arg = new_Argument(argumentName);
		arg->addRelatedExpression(THIS(Expression));
		argumentsList->add(arg);
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::defineArgument(const StringPtr &argumentName, double argumentValue) {
		ArgumentPtr arg = new_Argument(argumentName, argumentValue);
		arg->addRelatedExpression(THIS(Expression));
		argumentsList->add(arg);
		setExpressionModifiedFlag();
	}

	API_VISIBLE int Expression::getArgumentIndex(const StringPtr &argumentName) const {
		int argumentsNumber = argumentsList->size();
		if (argumentsNumber == 0)
			return NOT_FOUND;

		for (int argumentIndex = 0; argumentIndex < argumentsNumber; argumentIndex++)
			if (*argumentsList->get(argumentIndex)->getArgumentName() == *argumentName)
				return argumentIndex;

		return NOT_FOUND;
	}

	API_VISIBLE ArgumentPtr Expression::getArgument(const StringPtr &argumentName) const {
		int argumentIndex = getArgumentIndex(argumentName);
		if (argumentIndex == NOT_FOUND)
			return nullptr;
		return argumentsList->get(argumentIndex);
	}

	API_VISIBLE ArgumentPtr Expression::getArgument(int argumentIndex) const {
		if (argumentIndex < 0 || argumentIndex >= argumentsList->size())
			return nullptr;
		return argumentsList->get(argumentIndex);
	}

	API_VISIBLE int Expression::getArgumentsNumber() const {
		return argumentsList->size();
	}

	API_VISIBLE void Expression::setArgumentValue(const StringPtr &argumentName, double argumentValue) {
		int argumentIndex = getArgumentIndex(argumentName);
		if (argumentIndex != NOT_FOUND)
			argumentsList->get(argumentIndex)->setArgumentValue(argumentValue);
	}

	API_VISIBLE double Expression::getArgumentValue(const StringPtr &argumentName) {
		int argumentIndex = getArgumentIndex(argumentName);
		if (argumentIndex == NOT_FOUND)
			return Double::NaN;
		return argumentsList->get(argumentIndex)->getArgumentValueWithCancel(activeCancelId);
	}

	API_VISIBLE void Expression::removeArguments(const ListPtr<StringPtr> &argumentsNames) {
		for (const StringPtr& argumentName : *argumentsNames)
			removeArguments(argumentName);

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeArguments(const StringPtr &argumentName) {
		if (argumentName == nullptr) return;
		int argumentIndex = getArgumentIndex(argumentName);
		if (argumentIndex == NOT_FOUND) return;;
		const ArgumentPtr& arg = argumentsList->get(argumentIndex);
		arg->removeRelatedExpression(THIS(Expression));
		argumentsList->remove(argumentIndex);
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeArguments(const ListPtr<ArgumentPtr> &arguments) {
		for (const ArgumentPtr &argument : *arguments)
			removeArguments(argument);

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeArguments(const ArgumentPtr &argument) {
		if (argument == nullptr) return;
		argumentsList->remove(argument);
		argument->removeRelatedExpression(THIS(Expression));
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeAllArguments() {
		for (int i = 0; i < argumentsList->size(); i++)
			argumentsList->get(i)->removeRelatedExpression(THIS(Expression));
		argumentsList->clear();
		setExpressionModifiedFlag();
	}

	/*=================================================
	 *
	 * Constants handling API
	 *
	 *=================================================
	 */
	API_VISIBLE void Expression::addConstants(const ListPtr<ConstantPtr> &constants) {
		for (const ConstantPtr &constant : *constants)
			addConstants(constant);

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::addConstants(const ConstantPtr &constant) {
		if (constant == nullptr) return;
		constantsList->add(constant);

		if (iAmFullyConstructed)
			constant->addRelatedExpression(THIS(Expression));
		else
			addRelatedExpressionToPostConstructorSync(constant);

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::defineConstant(const StringPtr &constantName, double constantValue) {
		ConstantPtr c = new_Constant(constantName, constantValue);
		c->addRelatedExpression(THIS(Expression));
		constantsList->add(c);
		setExpressionModifiedFlag();
	}

	API_VISIBLE int Expression::getConstantIndex(const StringPtr &constantName) const {
		int constantsNumber = constantsList->size();
		if (constantsNumber == 0)
			return NOT_FOUND;

		for (int constantIndex = 0; constantIndex < constantsNumber; constantIndex++)
			if (*constantsList->getRef(constantIndex)->getConstantName() == *constantName)
				return constantIndex;

		return NOT_FOUND;
	}

	API_VISIBLE ConstantPtr Expression::getConstant(const StringPtr &constantName) const {
		int constantIndex = getConstantIndex(constantName);
		if (constantIndex == NOT_FOUND)
			return nullptr;
		return constantsList->getRef(constantIndex);
	}

	API_VISIBLE ConstantPtr Expression::getConstant(int constantIndex) const {
		if (constantIndex < 0 || constantIndex >= constantsList->size())
			return nullptr;
		return constantsList->getRef(constantIndex);
	}

	API_VISIBLE int Expression::getConstantsNumber() const {
		return constantsList->size();
	}

	API_VISIBLE void Expression::removeConstants(const ListPtr<StringPtr> &constantsNames) {
		for (const StringPtr& constantName : *constantsNames)
			removeConstants(constantName);

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeConstants(const StringPtr &constantName) {
		if (constantName == nullptr) return;
		int constantIndex = getConstantIndex(constantName);
		if (constantIndex == NOT_FOUND) return;
		const ConstantPtr& c = constantsList->getRef(constantIndex);
		c->removeRelatedExpression(THIS(Expression));
		constantsList->remove(constantIndex);
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeConstants(const ListPtr<ConstantPtr> &constants) {
		for (const ConstantPtr & constant: *constants)
			removeConstants(constant);

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeConstants(const ConstantPtr &constant) {
		if (constant == nullptr) return;
		constantsList->remove(constant);
		constant->removeRelatedExpression(THIS(Expression));
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeAllConstants() {
		for (const ConstantPtr & c: *constantsList)
			c->removeRelatedExpression(THIS(Expression));
		constantsList->clear();
		setExpressionModifiedFlag();
	}

	/*=================================================
	 *
	 * Functions handling API
	 *
	 *=================================================
	 */
	API_VISIBLE void Expression::addFunctions(const ListPtr<FunctionPtr> &functions) {
		for (const FunctionPtr &f: *functions)
			addFunctions(f);

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::addFunctions(const FunctionPtr &function) {
		if (function == nullptr) return;
		if (functionBodyOwner.expired() && function->functionExpression.get() == this) {
			functionBodyOwner = function;
			isDefinitionBody = true;
			retainWeakDefinitionOwners();
		}
		functionsList->add(function);

		if (function->getFunctionBodyType() == Function::BODY_RUNTIME) {
			if (iAmFullyConstructed)
				function->addRelatedExpression(THIS(Expression));
			else
				addRelatedExpressionToPostConstructorSync(function);
		}

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::defineFunction(const StringPtr &functionName, const StringPtr &functionExpressionString,
	                                const ListPtr<StringPtr> &argumentsNames) {
		FunctionPtr f = new_Function(functionName, functionExpressionString, argumentsNames);
		functionsList->add(f);
		f->addRelatedExpression(THIS(Expression));
		setExpressionModifiedFlag();
	}

	API_VISIBLE int Expression::getFunctionIndex(const StringPtr &functionName) const {
		int functionsNumber = functionsList->size();
		if (functionsNumber == 0)
			return NOT_FOUND;

		for (int functionIndex = 0; functionIndex < functionsNumber; functionIndex++)
			if (*functionsList->get(functionIndex)->getFunctionName() == *functionName)
				return functionIndex;

		return NOT_FOUND;
	}

	API_VISIBLE FunctionPtr Expression::getFunction(const StringPtr &functionName) const {
		int functionIndex = getFunctionIndex(functionName);
		if (functionIndex == NOT_FOUND)
			return nullptr;
		return functionsList->get(functionIndex);
	}

	API_VISIBLE FunctionPtr Expression::getFunction(int functionIndex) const {
		if (functionIndex < 0 || functionIndex >= functionsList->size())
			return nullptr;
		return functionsList->get(functionIndex);
	}

	API_VISIBLE int Expression::getFunctionsNumber() const {
		return functionsList->size();
	}

	API_VISIBLE void Expression::removeFunctions(const ListPtr<StringPtr> &functionsNames) {
		for (const StringPtr& functionName : *functionsNames)
			removeFunctions(functionName);

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeFunctions(const StringPtr &functionName) {
		if (functionName == nullptr) return;
		int functionIndex = getFunctionIndex(functionName);
		if (functionIndex == NOT_FOUND) return;
		const FunctionPtr& f = functionsList->get(functionIndex);
		f->removeRelatedExpression(THIS(Expression));
		functionsList->remove(f);
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeFunctions(const ListPtr<FunctionPtr> &functions) {
		for (const FunctionPtr &function : *functions)
			removeFunctions(function);

		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeFunctions(const FunctionPtr &function) {
		if (function == nullptr) return;
		function->removeRelatedExpression(THIS(Expression));
		functionsList->remove(function);
		setExpressionModifiedFlag();
	}

	API_VISIBLE void Expression::removeAllFunctions() {
		for (int i = 0; i < functionsList->size(); i++)
			functionsList->get(i)->removeRelatedExpression(THIS(Expression));
		functionsList->clear();
		setExpressionModifiedFlag();
	}

	/*=================================================
	 *
	 * Common methods (supporting calculations)
	 *
	 *=================================================
	 */
	/**
	 * \brief Sets given token to the number type / value.
	 * Method should be called only by the SetDecreaseRemove like methods
	 * \param pos                 the position on which token
	 *                                 should be updated to the given number
	 * \param number              the number
	 * \param ulpRound            If true, then if {mXparser#ulpRounding} = true
	 *                                 intelligent ULP rounding is applied.
	 */
	API_VISIBLE void Expression::setToNumber(int pos, double number, bool ulpRound) {
		const TokenPtr& token = tokensList->getRef(pos);
		token->tokenTypeId = ParserSymbol::NUMBER_TYPE_ID;
		token->tokenId = ParserSymbol::NUMBER_ID;
		{
			StringPtr keyword(ParserSymbol::numberKeywordForReduction());
			token->keyWord.swap(keyword);
		}

		if (!mXparser::ulpRounding || disableRounding || !ulpRound) {
			token->tokenValue = number;
			return;
		}

		if (Double::isNaN(number) || Double::isInfinite(number)) {
			token->tokenValue = number;
			return;
		}

		int precision = MathFunctions::ulpDecimalDigitsBefore(number);
		if (precision >= 0)
			token->tokenValue = MathFunctions::roundWithCancel(number, precision, activeCancelId);
		else
			token->tokenValue = number;
	}

	API_VISIBLE void Expression::setToNumber(int pos, double number) {
		setToNumber(pos, number, false);
	}

	/**
	 * \brief SetDecreaseRemove for 1 arg functions
	 *
	 * SetDecreaseRemove like methods are called by the methods
	 * calculating values of the unary operation, binary relations
	 * and functions.
	 *
	 * 3 things are done by this type of methods
	 * 1) Set token type to number type / value
	 * 2) Decrease level of the token
	 * 3) Remove no longer needed tokens
	 *
	 * For example:
	 *
	 * Expression string: 1+cos(0)
	 * will be tokened as follows:
	 *
	 *   idx   :  0   1    2    3   4   5
	 *   token :  1   +   cos   (   0   )
	 *   level :  0   0    1    2   2   2
	 *
	 * Partitions with the highest level will be handled first.
	 * In the case presented above, it means, that the parenthesis will be removed
	 *
	 *   idx   :  0   1    2    3
	 *   token :  1   +   cos   0
	 *   level :  0   0    1    2
	 *
	 * Next step is to calculate cos(0) = 1
	 *
	 * SetDecreaseRemove like methods
	 *
	 * 1) Set cos token to 1 (pos=2, result=1):
	 *   idx   :  0   1    2    3
	 *   token :  1   +    1    0
	 *   level :  0   0    1    2
	 *
	 * 2) Decrease level (pos=2):
	 *   idx   :  0   1    2    3
	 *   token :  1   +    1    0
	 *   level :  0   0    0    2
	 *
	 * 3) Remove no longer needed tokens (pos+1=3):
	 *   idx   :  0   1    2
	 *   token :  1   +    1
	 *   level :  0   0    0
	 * \param pos                 the position on which token
	 *                                 should be updated to the given number
	 * \param result              the number
	 * \param ulpRound            If true, then if {mXparser#ulpRounding} = true
	 *                                 intelligent ULP rounding is applied.
	 */
	API_VISIBLE void Expression::f1SetDecreaseRemove(int pos, double result, bool ulpRound) {
		setToNumber(pos, result, ulpRound);
		tokensList->getRef(pos)->tokenLevel--;
		tokensList->remove(pos + 1);
	}

	API_VISIBLE void Expression::f1SetDecreaseRemove(int pos, double result) {
		f1SetDecreaseRemove(pos, result, false);
	}

	/**
	 * \brief SetDecreaseRemove for 2-args functions
	 *
	 * For detailed specification refer to the
	 *    f1SetDecreaseRemove()
	 * \param pos                 the position on which token
	 *                                 should be updated to the given number
	 * \param result              the number
	 * \param ulpRound            If true, then if {mXparser#ulpRounding} = true
	 *                                 intelligent ULP rounding is applied.
	 */
	API_VISIBLE void Expression::f2SetDecreaseRemove(int pos, double result, bool ulpRound) {
		setToNumber(pos, result, ulpRound);
		tokensList->getRef(pos)->tokenLevel--;
		if (tokensList->size() - pos >= 3)
			tokensList->clearSubList(pos + 1, pos + 3);
		else {
			(void)tokensList->getRef(pos + 2);
			tokensList->remove(pos + 2);
			(void)tokensList->getRef(pos + 1);
			tokensList->remove(pos + 1);
		}
	}

	API_VISIBLE void Expression::f2SetDecreaseRemove(int pos, double result) {
		f2SetDecreaseRemove(pos, result, false);
	}

	/**
	 * \brief SetDecreaseRemove for 3-args functions
	 *
	 * For detailed specification refer to the
	 *    f1SetDecreaseRemove()
	 * \param pos                 the position on which token
	 *                                 should be updated to the given number
	 * \param result              the number
	 * \param ulpRound            If true, then if {mXparser#ulpRounding} = true
	 *                                 intelligent ULP rounding is applied.
	 */
	API_VISIBLE void Expression::f3SetDecreaseRemove(int pos, double result, bool ulpRound) {
		setToNumber(pos, result, ulpRound);
		tokensList->getRef(pos)->tokenLevel--;
		if (tokensList->size() - pos >= 4)
			tokensList->clearSubList(pos + 1, pos + 4);
		else {
			(void)tokensList->getRef(pos + 3);
			tokensList->remove(pos + 3);
			(void)tokensList->getRef(pos + 2);
			tokensList->remove(pos + 2);
			(void)tokensList->getRef(pos + 1);
			tokensList->remove(pos + 1);
		}
	}

	API_VISIBLE void Expression::f3SetDecreaseRemove(int pos, double result) {
		f3SetDecreaseRemove(pos, result, false);
	}

	/**
	 * \brief SetDecreaseRemove for operators
	 *
	 * For detailed specification refer to the
	 *    f1SetDecreaseRemove()
	 * \param pos                 the position on which token
	 *                                 should be updated to the given number
	 * \param result              the number
	 * \param ulpRound            If true, then if {mXparser#ulpRounding} = true
	 *                                 intelligent ULP rounding is applied.
	 */
	API_VISIBLE void Expression::opSetDecreaseRemove(int pos, double result, bool ulpRound) {
		setToNumber(pos, result, ulpRound);
		if (pos > 0 && tokensList->size() - pos >= 2) {
			tokensList->setRetainedToken(pos - 1, tokensList->get(pos));
			tokensList->clearSubList(pos, pos + 2);
		} else {
			(void)tokensList->getRef(pos + 1);
			tokensList->remove(pos + 1);
			(void)tokensList->getRef(pos - 1);
			tokensList->remove(pos - 1);
		}
	}

	API_VISIBLE void Expression::opSetDecreaseRemove(int pos, double result) {
		opSetDecreaseRemove(pos, result, false);
	}

	/**
	 * \brief SetDecreaseRemove for calculus operators.
	 *
	 * For detailed specification refer to the
	 *    f1SetDecreaseRemove()
	 * \param pos                 the position on which token
	 *                                 should be updated to the given number
	 * \param result              the number
	 * \param ulpRound            If true, then if {mXparser#ulpRounding} = true
	 *                                 intelligent ULP rounding is applied.
	 */
	API_VISIBLE void Expression::calcSetDecreaseRemove(int pos, double result, bool ulpRound) {
		setToNumber(pos, result, ulpRound);
		tokensList->getRef(pos)->tokenLevel--;
		/*
		 * left parenthesis position
		 */
		int lPos = pos + 1;
		/*
		 * Evaluate right parenthesis position
		 */
		int rPos = lPos + 1;
		while (!(tokensList->getRef(rPos)->tokenTypeId == ParserSymbol::TYPE_ID
		         && tokensList->getRef(rPos)->tokenId == ParserSymbol::RIGHT_PARENTHESES_ID
		         && tokensList->getRef(rPos)->tokenLevel == tokensList->getRef(lPos)->tokenLevel)) {
			rPos++;
		}
		tokensList->clearSubList(lPos, rPos + 1);
	}

	API_VISIBLE void Expression::calcSetDecreaseRemove(int pos, double result) {
		calcSetDecreaseRemove(pos, result, false);
	}

	/**
	 * \brief SetDecreaseRemove for special functions.
	 *
	 * For detailed specification refer to the
	 *    f1SetDecreaseRemove()
	 * \param pos                 the position on which token
	 *                                 should be updated to the given number
	 * \param value              the number
	 * \param length              the special function range
	 * \param ulpRound            If true, then if {mXparser#ulpRounding} = true
	 *                                 intelligent ULP rounding is applied.
	 */
	API_VISIBLE void Expression::variadicSetDecreaseRemove(int pos, double value, int length, bool ulpRound) {
		setToNumber(pos, value, ulpRound);
		tokensList->getRef(pos)->tokenLevel--;
		tokensList->clearSubList(pos + 1, pos + length + 1);
	}

	API_VISIBLE void Expression::variadicSetDecreaseRemove(int pos, double value, int length) {
		variadicSetDecreaseRemove(pos, value, length, false);
	}

	/**
	 * \brief If set remove method for the if function->
	 * \param pos                 the position
	 * \param ifCondition         the result of if condition
	 * \param ulpRound            If true, then if {mXparser#ulpRounding} = true
	 *                                 intelligent ULP rounding is applied.
	 */
	API_VISIBLE void Expression::ifSetRemove(int pos, double ifCondition, bool ulpRound) {
		/*
		 * left parethesis position
		 */
		int lPos = pos + 1;
		int ifLevel = tokensList->getRef(lPos)->tokenLevel;
		/*
		 * Evaluate 1 comma position on the same level
		 */
		int c1Pos = lPos + 1;
		while (!(tokensList->getRef(c1Pos)->tokenTypeId == ParserSymbol::TYPE_ID
		         && tokensList->getRef(c1Pos)->tokenId == ParserSymbol::COMMA_ID
		         && tokensList->getRef(c1Pos)->tokenLevel == ifLevel))
			c1Pos++;
		/*
		 * Evaluate 2 comma position on the same level
		 */
		int c2Pos = c1Pos + 1;
		while (!(tokensList->getRef(c2Pos)->tokenTypeId == ParserSymbol::TYPE_ID
		         && tokensList->getRef(c2Pos)->tokenId == ParserSymbol::COMMA_ID
		         && tokensList->getRef(c2Pos)->tokenLevel == ifLevel))
			c2Pos++;
		/*
		 * Evaluate right parenthesis position
		 */
		int rPos = c2Pos + 1;
		while (!(tokensList->getRef(rPos)->tokenTypeId == ParserSymbol::TYPE_ID
		         && tokensList->getRef(rPos)->tokenId == ParserSymbol::RIGHT_PARENTHESES_ID
		         && tokensList->getRef(rPos)->tokenLevel == ifLevel))
			rPos++;
		if (!Double::isNaN(ifCondition)) {
			if (ifCondition != 0) {
				setToNumber(c2Pos + 1, Double::NaN);
				tokensList->getRef(c2Pos + 1)->tokenLevel = ifLevel;
				removeTokens(c2Pos + 2, rPos - 1);
			} else {
				setToNumber(c1Pos + 1, Double::NaN);
				tokensList->getRef(c1Pos + 1)->tokenLevel = ifLevel;
				removeTokens(c1Pos + 2, c2Pos - 1);
			}
		} else {
			setToNumber(c1Pos + 1, Double::NaN);
			setToNumber(c2Pos + 1, Double::NaN);
			tokensList->getRef(c1Pos + 1)->tokenLevel = ifLevel;
			tokensList->getRef(c2Pos + 1)->tokenLevel = ifLevel;
			removeTokens(c2Pos + 2, rPos - 1);
			removeTokens(c1Pos + 2, c2Pos - 1);
		}
		setToNumber(lPos + 1, ifCondition, ulpRound);
		tokensList->getRef(lPos + 1)->tokenLevel = ifLevel;
		removeTokens(lPos + 2, c1Pos - 1);
		tokensList->getRef(pos)->tokenId = Function3Arg::IF_ID;
	}

	API_VISIBLE void Expression::removeTokens(int from, int to) {
		if (from < to) {
			tokensList->clearSubList(from, to + 1);
		} else if (from == to)
			tokensList->remove(from);
	}

	API_VISIBLE void Expression::removeTokensDescending(int from, int to) {
		if (from >= 0 && to < tokensList->size())
			removeTokens(from, to);
		else
			for (int p = to; p >= from; p--)
				tokensList->remove(p);
	}

	API_VISIBLE void Expression::ifSetRemove(int pos, double ifCondition) {
		ifSetRemove(pos, ifCondition, false);
	}

	/**
	 * \brief Creates string tokens list from the subexpression.
	 * \param startPos            start position (index)
	 * \param endPos              end position   (index)
	 * \return tokens list representing requested subexpression.
	 * \param tokensList The token list.
	 */
	API_VISIBLE ListPtr<TokenPtr> Expression::createInitialTokens(int startPos, int endPos, const ListPtr<TokenPtr> &tokensList) {
		ListPtr<TokenPtr> tokens = new_List<TokenPtr>();
		for (int p = startPos; p <= endPos; p++) {
			const TokenPtr& t = Token::clone(tokensList->getRef(p));
			tokens->add(t);
		}
		return tokens;
	}

	/**
	 * \brief Return number of functions parameters.
	 * \param pos                 the function position
	 */
	API_VISIBLE int Expression::getParametersNumber(int pos, SyntaxParameterCounts *counts) {
		if (initialTokens == nullptr) return -1;
		const int tokensNumber = initialTokens->size();
		if (pos < 0 || pos >= tokensNumber - 1) return -1;
		int lPpos = pos + 1;
		if (initialTokens->getRef(lPpos)->tokenTypeId != ParserSymbol::TYPE_ID || initialTokens->getRef(lPpos)->tokenId !=
		    ParserSymbol::LEFT_PARENTHESES_ID)
			return -1;

		if (counts != nullptr && counts->tokens == initialTokens) {
			if (!counts->prepared) {
				counts->byOpening = countSyntaxParameters(initialTokens);
				counts->prepared = true;
			}
			if (counts->byOpening != nullptr)
				return (*counts->byOpening)(lPpos);
		}

		int tokenLevel = initialTokens->getRef(lPpos)->tokenLevel;
		/*
		 * Evaluate right parenthesis position
		 */
		int endPos = lPpos + 1;
		while (endPos < tokensNumber && !(initialTokens->getRef(endPos)->tokenTypeId == ParserSymbol::TYPE_ID
		         && initialTokens->getRef(endPos)->tokenId == ParserSymbol::RIGHT_PARENTHESES_ID
		         && initialTokens->getRef(endPos)->tokenLevel == tokenLevel))
			endPos++;
		if (endPos == tokensNumber) return -1;
		if (endPos == lPpos + 1)
			return 0;
		/*
		 * Evaluate number of parameters by
		 * counting number of ',' between parenthesis
		 */
		int numberOfCommas = 0;
		for (int p = lPpos; p < endPos; p++) {
			const TokenPtr& token = initialTokens->getRef(p);
			if (token->tokenTypeId == ParserSymbol::TYPE_ID && token->tokenId == ParserSymbol::COMMA_ID && token->
			    tokenLevel == tokenLevel)
				numberOfCommas++;
		}
		return numberOfCommas + 1;
	}

	API_VISIBLE ArrayPtr<int> Expression::countSyntaxParameters(const ListPtr<TokenPtr> &tokens) {
		ArrayPtr<int> counts = new_int(tokens->size());
		ArrayPtr<int> openings = new_int(tokens->size());
		int depth = 0;
		for (int i = 0; i < tokens->size(); i++) {
			const TokenPtr &token = tokens->getRef(i);
			if (token->tokenTypeId != ParserSymbol::TYPE_ID)
				continue;
			if (token->tokenId == ParserSymbol::LEFT_PARENTHESES_ID) {
				if (depth > 0 && token->tokenLevel <= tokens->getRef((*openings)(depth - 1))->tokenLevel)
					return nullptr;
				(*openings)(depth++) = i;
				(*counts)(i) = 1;
			} else if (token->tokenId == ParserSymbol::COMMA_ID || token->tokenId == ParserSymbol::RIGHT_PARENTHESES_ID) {
				// Use the original scan for malformed runtime groups so diagnostics keep their order.
				if (depth == 0 || token->tokenLevel != tokens->getRef((*openings)(depth - 1))->tokenLevel)
					return nullptr;
				int opening = (*openings)(depth - 1);
				if (token->tokenId == ParserSymbol::COMMA_ID)
					(*counts)(opening)++;
				else {
					if (i == opening + 1)
						(*counts)(opening) = 0;
					depth--;
				}
			}
		}
		return depth == 0 ? counts : nullptr;
	}

	/**
	 * \brief Gets / returns argument representing given argument name. If
	 * argument name exists on the list of known arguments
	 * the initial status of the found argument is remembered, otherwise new
	 * argument will be created.
	 * \param argumentName        the argument name
	 * \return Argument parameter representing given argument name:
	 * \sa org::mariuszgromada::math::mxparser::miscellaneous::ArgumentParameter
	 * \sa org::mariuszgromada::math::mxparser::Argument
	 */
	ArgumentParameterPtr Expression::getParamArgument(const StringPtr &argumentName) {
		ArgumentParameterPtr argParam = new_ArgumentParameter();
		argParam->index = getArgumentIndex(argumentName);
		argParam->argument = getArgument(argParam->index);
		argParam->presence = FOUND;
		if (argParam->argument == nullptr) {
			argParam->argument = new_Argument(argumentName);
			argumentsList->add(argParam->argument);
			argParam->index = argumentsList->size() - 1;
			argParam->presence = NOT_FOUND;
			return argParam;
		}
		argParam->initialValue = argParam->argument->argumentValue;
		argParam->initialType = argParam->argument->argumentType;
		argParam->argument->argumentValue = argParam->argument->getArgumentValueWithCancel(activeCancelId);
		argParam->argument->argumentType = Argument::FREE_ARGUMENT;
		return argParam;
	}

	/**
	 * \brief Clears argument parameter.
	 * \param argParam            the argument parameter.
	 */
	API_VISIBLE void Expression::clearParamArgument(const ArgumentParameterPtr &argParam) {
		if (argParam->presence == NOT_FOUND) {
			argumentsList->remove(argParam->index);
			return;
		}
		argParam->argument->argumentValue = argParam->initialValue;
		argParam->argument->argumentType = argParam->initialType;
	}

	/*=================================================
	 *
	 * Syntax checking and calculate() method
	 *
	 *=================================================
	 */
	API_VISIBLE bool Expression::checkLexSyntax() {
		bool syntax = NO_SYNTAX_ERRORS;
		recursionCallsCounter = 0;
		if (expressionString == nullptr || expressionString->empty()) {
			syntax = SYNTAX_ERROR;
			errorMessage = StringModel::getStringResources()->EXPRESSION_STRING_IS_EMPTY + StringInvariant::NEW_LINE;
			return syntax;
		}
		cleanExpressionString();

		auto validation = syntaxchecker::prepareGrammarValidation(expressionStringCleaned,
				mXparser::MAX_SYNTAX_NESTING_DEPTH.load(std::memory_order_relaxed),
				mXparser::SHORT_SYNTAX_BUFFER_SIZE.load(std::memory_order_relaxed));
		if (!validation) {
			syntax = SYNTAX_ERROR;
			registerSyntaxDepthError(StringInvariant::EMPTY);
		} else {
			syntax = validation->check(expressionStringCleaned);
			if (syntax && validation->shortSyntaxBufferSize > 0)
				syntaxchecker::grammarValidationSlot().context = std::move(validation);
			if (!syntax)
				registerSyntaxLexicalError(StringInvariant::EMPTY, validation->parser->errorMessages,
				                           validation->tokenManager->errorMessages);
		}

		errorMessage = StringModel::addErrorMassage(errorMessage, StringInvariant::EMPTY,
			syntax == NO_SYNTAX_ERRORS ? StringModel::getStringResources()->NO_ERRORS_DETECTED : StringModel::getStringResources()->ERRORS_HAVE_BEEN_FOUND);
		return syntax;
	}

	/**
	 * \brief Cleans blanks and other cases like "++', "+-", "-+"", "--"
	 */
	API_VISIBLE void Expression::cleanExpressionString() {
		expressionStringCleaned = ExpressionUtils::cleanExpressionString(expressionString, attemptToFixExpStrEnabled);
	}

	API_VISIBLE bool Expression::checkSyntax() {
		return checkSyntaxWithCancel(ExpressionUtils::createExpressionDescription(description, expressionString), false, activeCancelId);
	}

	/**
	 * \brief Checks syntax of the calculus parameter
	 * \return true if syntax is ok
	 */
	API_VISIBLE int Expression::checkCalculusParameter(const StringPtr &param) {
		int errors = 0;
		for (const KeyWordPtr &kw : *keyWordsList)
			if (kw->wordTypeId != Argument::TYPE_ID)
				if (*param == *kw->wordString)
					errors++;
		return errors;
	}

	/**
	 * \brief Checks if argument given in the function parameter is known
	 * in the expression.
	 * \param param               the function parameter
	 * \return true if argument is known,
	 *             otherwise returns false.
	 */
	API_VISIBLE bool Expression::checkIfKnownArgument(const FunctionParameterPtr &param) {
		if (param->tokens->size() > 1)
			return false;
		const TokenPtr& t = param->tokens->getRef(0);
		return t->tokenTypeId == Argument::TYPE_ID;
	}

	/**
	 * \brief Checks if token is uknown
	 * \param param               the function parameter
	 * \return true if there is only 1 token with unknown type,
	 *             otherwise returns false.
	 */
	API_VISIBLE bool Expression::checkIfUnknownToken(const FunctionParameterPtr &param) {
		if (param->tokens->size() > 1)
			return false;
		const TokenPtr& t = param->tokens->getRef(0);
		return t->tokenTypeId == ConstantValue::NaN;
	}

	// ======================================================
	// Syntax checking logic
	API_VISIBLE bool Expression::syntaxIsAlreadyCheckedNorErrors() {
		return !expressionWasModified && syntaxStatus == NO_SYNTAX_ERRORS && optionsChangesetNumber ==
		       mXparser::optionsChangesetNumber.load(std::memory_order_acquire);
	}

	API_VISIBLE bool Expression::syntaxIsAlreadyCheckedNorErrors(int currentOptionsChangesetNumber) {
		return !expressionWasModified && syntaxStatus == NO_SYNTAX_ERRORS && optionsChangesetNumber == currentOptionsChangesetNumber;
	}

	API_VISIBLE void Expression::registerFinalSyntaxAlreadyCheckedNorErrors(const StringPtr &recursionInfoLevel) {
		errorMessage = StringModel::startErrorMassage(recursionInfoLevel,
		                                              StringModel::getStringResources()->ALREADY_CHECKED_NO_ERRORS);
		recursionCallPending = false;
	}

	API_VISIBLE void Expression::registerFinalSyntaxFunctionWithBodyExtNoErrors(const StringPtr &recursionInfoLevel) {
		syntaxStatus = NO_SYNTAX_ERRORS;
		recursionCallPending = false;
		expressionWasModified = false;
		errorMessage = StringModel::startErrorMassage(recursionInfoLevel,
		                                              StringModel::getStringResources()->
		                                              FUNCTION_WITH_EXTENDED_BODY_NO_ERRORS);
	}

	API_VISIBLE void Expression::registerFinalSyntaxExpressionStringIsEmpty(const StringPtr &recursionInfoLevel) {
		errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel,
		                                            StringModel::getStringResources()->EXPRESSION_STRING_IS_EMPTY);
		syntaxStatus = SYNTAX_ERROR;
		recursionCallPending = false;
	}

	API_VISIBLE void Expression::registerSyntaxLexicalErrorFromParserErrorMessage(const StringPtr &recursionInfoLevel,
	                                                                  const ErrorMessagePtr &parserErrorMessege) {
		int maxLength = mXparser::ERROR_MESSAGE_MAXIMUM_LENGTH.load(std::memory_order_relaxed);
		if (maxLength > 0 && errorMessage->length() >= static_cast<std::size_t>(maxLength))
			return;
		StringPtr errMsgToAdd;
		switch (parserErrorMessege->errorType) {
			case ErrorMessage::ErrorType::UnexpectedToken:
				errMsgToAdd = StringModel::buildErrorMessageFromUnexpectedTokenError(parserErrorMessege);
				break;
			case ErrorMessage::ErrorType::ParseError:
				errMsgToAdd = StringModel::buildErrorMessageFromParseError(parserErrorMessege);
				break;
			case ErrorMessage::ErrorType::OtherError:
				errMsgToAdd = StringModel::buildErrorMessageFromOtherError(parserErrorMessege);
				break;
			case ErrorMessage::ErrorType::LexicalErrorDetails:
				errMsgToAdd = StringModel::buildErrorMessageFromLexicalErrorDetails(parserErrorMessege);
				break;
			case ErrorMessage::ErrorType::LexicalErrorGeneral:
				errMsgToAdd = StringModel::buildErrorMessageFromLexicalErrorGeneral(parserErrorMessege);
				break;
			case ErrorMessage::ErrorType::Null:
				errMsgToAdd = StringModel::getStringResources()->UNEXPECTED_EXCEPTION_WAS_ENCOUNTERED;
				break;
		}
		errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel, errMsgToAdd);
	}

	API_VISIBLE void Expression::registerSyntaxLexicalError(const StringPtr &recursionInfoLevel,
	                                            const VectorPtr<ErrorMessagePtr> &syntaxCheckerErrorMessages,
	                                            const VectorPtr<ErrorMessagePtr> &tokenMmanagerErrorMessages) {
		for (const ErrorMessagePtr& errMsg : *syntaxCheckerErrorMessages)
			registerSyntaxLexicalErrorFromParserErrorMessage(recursionInfoLevel, errMsg);

		for (const ErrorMessagePtr& errMsg : *tokenMmanagerErrorMessages)
			registerSyntaxLexicalErrorFromParserErrorMessage(recursionInfoLevel, errMsg);

		errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel,
		                                            StringModel::getStringResources()->LEXICAL_ERROR_HAS_BEEN_FOUND);
	}

	void Expression::registerSyntaxDepthError(const StringPtr &recursionInfoLevel) {
		errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel,
			StringModel::getStringResources()->LEXICAL_ERROR_HAS_BEEN_FOUND + StringInvariant::SPACE + StringModel::getStringResources()->RECURSION_CALLS_COUNTER_EXCEEDED);
	}

	int Expression::registerTokenizationStopped(const StringPtr &recursionInfoLevel) {
		StringResourcesPtr resources = StringModel::getStringResources();
		StringPtr reason = mXparser::isCalculationCancelled(activeCancelId)
				? resources->CANCEL_REQUEST_FINISHING : resources->EVALUATION_WORK_LIMIT_EXCEEDED;
		errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel, reason);
		registerFinalSyntax(recursionInfoLevel, SYNTAX_ERROR);
		return SYNTAX_CHECK_ERROR;
	}

	API_VISIBLE void Expression::registerFinalSyntax(const StringPtr &recursionInfoLevel, bool syntax) {
		if (syntax == NO_SYNTAX_ERRORS) {
			errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel,
			                                            StringModel::getStringResources()->NO_ERRORS_DETECTED);
			expressionWasModified = false;
		} else {
			errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel,
			                                            StringModel::getStringResources()->ERRORS_HAVE_BEEN_FOUND);
			expressionWasModified = true;
		}
		syntaxStatus = syntax;
		recursionCallPending = false;
	}

	API_VISIBLE void Expression::registerPartialSyntaxStartingSyntaxCheck(const StringPtr &recursionInfoLevel) {
		recursionCallPending = true;
		errorMessage = StringModel::startErrorMassage(recursionInfoLevel,
		                                              StringModel::getStringResources()->STARTING_SYNTAX_CHECK);
	}

	API_VISIBLE bool Expression::checkPartialSyntaxImpliedMultiplication(const StringPtr &recursionInfoLevel) {
		if (!impliedMultiplicationMode && impliedMultiplicationError) {
			errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel,
			                                            StringModel::getStringResources()->
			                                            MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE);
			return SYNTAX_ERROR;
		}
		return NO_SYNTAX_ERRORS;
	}

	namespace {
		constexpr int MAX_SYNTAX_ORDER_KEYWORDS = 1024;
		constexpr int MAX_SYNTAX_ORDER_CHARACTERS = 8192;
		using KeywordName = std::basic_string_view<Char>;

		struct SyntaxKeywordOrder {
			int size;
			std::array<Char, MAX_SYNTAX_ORDER_CHARACTERS> names;
			std::array<std::uint16_t, MAX_SYNTAX_ORDER_KEYWORDS + 1> offsets;
			std::array<std::uint16_t, MAX_SYNTAX_ORDER_KEYWORDS> swapWith;

			bool applyIfMatching(const ListPtr<KeyWordPtr> &keywords) const {
				if (size != keywords->size()) return false;
				for (int i = 0; i < size; i++) {
					const KeyWordPtr &keyword = keywords->getRef(i);
					KeywordName name(names.data() + offsets[i], offsets[i + 1] - offsets[i]);
					if (!keyword || !keyword->wordString || name != KeywordName(*keyword->wordString)) return false;
				}
				for (int i = 0; i < size; i++)
					if (swapWith[i] != i)
						(*keywords)[i].swap((*keywords)[swapWith[i]]);
				return true;
			}
		};

		SyntaxKeywordOrder syntaxKeywordOrder{};
		std::atomic<bool> syntaxKeywordOrderReady{false};
		std::atomic_flag syntaxKeywordOrderClaimed = ATOMIC_FLAG_INIT;

		bool captureSyntaxKeywordOrder(const ListPtr<KeyWordPtr> &keywords, int size) {
			// Snapshot the characters, since native callers can edit a shared String in place.
			auto order = std::make_unique<SyntaxKeywordOrder>();
			order->size = size;
			std::unordered_map<KeywordName, int> originalPositions;
			originalPositions.reserve(size);
			for (int i = 0; i < size; i++) {
				const KeyWordPtr &keyword = keywords->getRef(i);
				if (!keyword || !keyword->wordString) return false;
				KeywordName name(*keyword->wordString);
				if (name.length() > static_cast<size_t>(MAX_SYNTAX_ORDER_CHARACTERS - order->offsets[i])) return false;
				std::copy(name.begin(), name.end(), order->names.begin() + order->offsets[i]);
				order->offsets[i + 1] = static_cast<std::uint16_t>(order->offsets[i] + name.length());
				KeywordName saved(order->names.data() + order->offsets[i], name.length());
				if (!originalPositions.emplace(saved, i).second) return false;
			}
			std::sort(keywords->begin(), keywords->end(), KwStrComparator());
			std::vector<int> sourceAt(size);
			std::vector<int> positionOf(size);
			for (int i = 0; i < size; i++) {
				sourceAt[i] = i;
				positionOf[i] = i;
			}
			for (int i = 0; i < size; i++) {
				int source = originalPositions.at(KeywordName(*keywords->getRef(i)->wordString));
				int from = positionOf[source];
				order->swapWith[i] = static_cast<std::uint16_t>(from);
				int displaced = sourceAt[i];
				sourceAt[from] = displaced;
				positionOf[displaced] = from;
			}
			if (!syntaxKeywordOrderClaimed.test_and_set(std::memory_order_relaxed)) {
				syntaxKeywordOrder = *order;
				syntaxKeywordOrderReady.store(true, std::memory_order_release);
			}
			return true;
		}
	}

	API_VISIBLE bool Expression::sortDistinctSyntaxKeywords(const BuiltinTokensConfigPtr &builtinTokens) {
		int size = keyWordsList->size();
		if (size < 128 || size > MAX_SYNTAX_ORDER_KEYWORDS || parserKeyWordsOnly || UDFExpression || !unicodeKeyWordsEnabled
				|| !argumentsList->isEmpty() || !constantsList->isEmpty() || !functionsList->isEmpty()
				|| builtinTokens->overrideBuiltinTokens || builtinTokens->hasTokenChanges())
			return false;

		if (syntaxKeywordOrderReady.load(std::memory_order_acquire))
			return syntaxKeywordOrder.applyIfMatching(keyWordsList);
		return captureSyntaxKeywordOrder(keyWordsList, size);
	}

	API_VISIBLE bool Expression::checkPartialSyntaxDuplicatedKeywords(const StringPtr &recursionInfoLevel, const BuiltinTokensConfigPtr &builtinTokens) {
		if (sortDistinctSyntaxKeywords(builtinTokens)) return NO_SYNTAX_ERRORS;
		std::sort(keyWordsList->begin(), keyWordsList->end(), KwStrComparator());
		for (int kwId = 1; kwId < keyWordsList->size(); kwId++) {
			StringPtr kw1 = keyWordsList->getRef(kwId - 1)->wordString;
			StringPtr kw2 = keyWordsList->getRef(kwId)->wordString;
			if (*kw1 == *kw2) {
				errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel,
				                                            StringModel::buildErrorMessageKeyword(
					                                            StringModel::getStringResources()->DUPLICATED_KEYWORD,
					                                            kw1));
				return SYNTAX_ERROR;
			}
		}
		return NO_SYNTAX_ERRORS;
	}

	void Expression::SyntaxTokenInfo::reset(const StringPtr &tokenStr, int tokenIndex) {
		this->tokenStr = tokenStr;
		this->tokenIndex = tokenIndex;
		formatted = nullptr;
	}

	StringPtr Expression::SyntaxTokenInfo::message() {
		if (formatted == nullptr)
			formatted = StringModel::buildTokenString(tokenStr, tokenIndex);
		return formatted;
	}

	API_VISIBLE int Expression::checkPartialSyntaxUserDefinedArgument(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                       const TokenPtr &token, SyntaxTokenInfo &tokenInfo,
	                                                       SyntaxParameterCounts *counts, int dependencyDepth,
	                                                       const BuiltinTokensConfigPtr &builtinTokens, int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
		if (token->tokenTypeId != Argument::TYPE_ID)
			return SYNTAX_CHECK_OK;

		// Format before checking user definitions, which can reenter validation or change localization.
		StringPtr tokenInfoMessage = tokenInfo.message();
		ArgumentPtr arg = getArgument(token->tokenId);

		if (getParametersNumber(tokenIndex, counts) >= 0) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->ARGUMENT_WAS_EXPECTED,
			                                                       tokenInfoMessage);
			return SYNTAX_CHECK_ERROR;
		}

		if (arg->getArgumentBodyType() == Argument::BODY_EXTENDED) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       ARGUMENT_WITH_EXTENDED_BODY_NO_ERRORS,
			                                                       tokenInfoMessage);
			return SYNTAX_CHECK_OK;
		}

		if (arg->getArgumentType() != Argument::DEPENDENT_ARGUMENT)
			return SYNTAX_CHECK_OK;

		if (arg->argumentExpression != THIS(Expression) && !arg->argumentExpression->recursionCallPending) {
			StringPtr dependencyLevel = ExpressionUtils::createDependencySyntaxLevel(recursionInfoLevel, token->tokenStr, arg->argumentExpression->expressionString);
			int syntaxRec = arg->argumentExpression->checkDependencySyntaxWithCancel(dependencyLevel, false, activeCancelId, dependencyDepth + 1,
					builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       STARTING_SYNTAX_CHECK_DEPENDENT_ARGUMENT,
			                                                       tokenInfoMessage,
			                                                       arg->argumentExpression->errorMessage);
			return syntaxRec;
		}

		return SYNTAX_CHECK_OK;
	}

	API_VISIBLE int Expression::checkPartialSyntaxUserDefinedRecursiveArgument(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                                const TokenPtr &token,
	                                                                SyntaxTokenInfo &tokenInfo, SyntaxParameterCounts *counts,
	                                                                int dependencyDepth, const BuiltinTokensConfigPtr &builtinTokens,
	                                                                int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
		if (token->tokenTypeId != RecursiveArgument::TYPE_ID_RECURSIVE)
			return SYNTAX_CHECK_OK;

		StringPtr tokenInfoMessage = tokenInfo.message();
		ArgumentPtr arg = getArgument(token->tokenId);

		if (getParametersNumber(tokenIndex, counts) != 1) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       RECURSIVE_ARGUMENT_EXPECTING_1_PARAMETER,
			                                                       tokenInfoMessage);
			return SYNTAX_CHECK_ERROR;
		}

		if ((arg->argumentExpression != THIS(Expression)) && !arg->argumentExpression->recursionCallPending) {
			StringPtr dependencyLevel = ExpressionUtils::createDependencySyntaxLevel(recursionInfoLevel, token->tokenStr, arg->argumentExpression->expressionString);
			int syntaxRec = arg->argumentExpression->checkDependencySyntaxWithCancel(dependencyLevel, false, activeCancelId, dependencyDepth + 1,
					builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       STARTING_SYNTAX_CHECK_RECURSIVE_ARGUMENT,
			                                                       tokenInfoMessage,
			                                                       arg->argumentExpression->errorMessage);
			return syntaxRec;
		}

		return SYNTAX_CHECK_OK;
	}


	bool Expression::possiblyMissingMultiplication(const StringPtr &text) {
		if (text->size() <= 16 || ParserSymbol::NUMBER_NAME_IMPL_MULTI_REG_EXP == nullptr
				|| *ParserSymbol::NUMBER_NAME_IMPL_MULTI_REG_EXP != *ParserSymbol::defaultImpliedMultiplicationPattern)
			return StringUtils::regexMatch(text, ParserSymbol::NUMBER_NAME_IMPL_MULTI_REG_EXP);
		const int length = CAST_INT(text->size());
		auto isNameLetter = [](Char c) {
			return c == UTF('_') || (c >= UTF('A') && c <= UTF('Z')) || (c >= UTF('a') && c <= UTF('z'));
		};
		auto nameEnd = [&](int start) {
			if (start >= length) return -1;
			if (!isNameLetter((*text)[start])) return StringUtils::isUnicodeName((*text)[start]) ? start + 1 : -1;
			int end = start + 1;
			while (end < length && (isNameLetter((*text)[end]) || StringUtils::is0To9Digit((*text)[end]))) end++;
			return end;
		};
		bool foundName = false;
		bool foundNumber = false;
		for (int pos = 0; pos < length;) {
			Char first = (*text)[pos];
			int end = -1;
			if (first == UTF('b') || first == UTF('B') || first == UTF('o') || first == UTF('O') || first == UTF('h') || first == UTF('H'))
				end = findOtherBaseLiteralEnd(text, pos) + 1;
			if (end <= pos && (StringUtils::is0To9Digit(first) || first == UTF('.') || first == UTF('+') || first == UTF('-')))
				end = std::max(findDecimalLiteralEnd(text, pos, false), findFractionLiteralEnd(text, pos)) + 1;
			if (end > pos) {
				foundNumber = true;
			} else if (first == UTF('[')) {
				end = nameEnd(pos + 1);
				if (end < 0 || end == length || (*text)[end] != UTF(']')) return false;
				end++;
				foundName = true;
			} else {
				end = nameEnd(pos);
				if (end < 0) return false;
				for (int i = pos + 1; i < end; i++)
					if (StringUtils::is0To9Digit((*text)[i])) foundNumber = true;
				foundName = true;
			}
			pos = end;
		}
		return foundName && foundNumber;
	}

	API_VISIBLE bool Expression::checkPartialSyntaxInvalidToken(const StringPtr &recursionInfoLevel, const TokenPtr &token,
	                                                SyntaxTokenInfo &tokenInfo,
	                                                const StackPtr<SyntaxStackElementPtr> &syntaxStack) {
		if (token->tokenTypeId != Token::NOT_MATCHED)
			return NO_SYNTAX_ERRORS;

		bool calculusToken = false;
		for (const SyntaxStackElementPtr& e : *syntaxStack)
			if (*e->tokenStr == *token->tokenStr)
				calculusToken = true;

		if (!calculusToken) {
			int maxLength = mXparser::ERROR_MESSAGE_MAXIMUM_LENGTH.load(std::memory_order_relaxed);
			if (maxLength > 0 && errorMessage->length() >= static_cast<std::size_t>(maxLength))
				return SYNTAX_ERROR;
			if (!impliedMultiplicationMode && possiblyMissingMultiplication(token->tokenStr))
				errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
				                                                       StringModel::getStringResources()->
				                                                       INVALID_TOKEN_POSSIBLY_MISSING_MULTIPLICATION_OPERATOR,
				                                                       tokenInfo.message());
			else
				errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
				                                                       StringModel::getStringResources()->INVALID_TOKEN,
				                                                       tokenInfo.message());

			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE int Expression::checkPartialSyntaxUserDefinedFunction(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                       const TokenPtr &token, SyntaxTokenInfo &tokenInfo,
	                                                       SyntaxParameterCounts *counts, int dependencyDepth,
	                                                       const BuiltinTokensConfigPtr &builtinTokens, int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
		if (token->tokenTypeId != Function::TYPE_ID)
			return SYNTAX_CHECK_OK;

		StringPtr tokenInfoMessage = tokenInfo.message();
		FunctionPtr fun = getFunction(token->tokenId);
		fun->checkRecursiveMode();
		int npar = getParametersNumber(tokenIndex, counts);
		int fpar = fun->getParametersNumber();

		if (npar <= 0) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       USER_DEFINED_FUNCTION_EXPECTING_AT_LEAST_ONE_ARGUMENT,
			                                                       tokenInfoMessage);
			return SYNTAX_CHECK_ERROR;
		}

		if (!fun->isVariadic && fpar != npar) {
			errorMessage = StringModel::addErrorMassage(errorMessage, recursionInfoLevel,
			                                            StringModel::getStringResources()->
			                                            INCORRECT_NUMBER_OF_PARAMETERS_IN_USER_DEFINED_FUNCTION, fpar,
			                                            npar, tokenInfoMessage);
			return SYNTAX_CHECK_ERROR;
		}

		if (fun->functionExpression != THIS(Expression) && !fun->functionExpression->recursionCallPending) {
			int syntaxRec;
			StringPtr dependencyLevel = ExpressionUtils::createDependencySyntaxLevel(recursionInfoLevel, token->tokenStr, fun->functionExpression->expressionString);

			if (fun->getFunctionBodyType() == Function::BODY_RUNTIME)
				syntaxRec = fun->functionExpression->checkDependencySyntaxWithCancel(dependencyLevel, false, activeCancelId, dependencyDepth + 1,
						builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
			else
				syntaxRec = fun->functionExpression->checkDependencySyntaxWithCancel(dependencyLevel, true, activeCancelId, dependencyDepth + 1,
						builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);

			if (fun->isVariadic)
				errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
				                                                       StringModel::getStringResources()->
				                                                       STARTING_SYNTAX_CHECK_VARIADIC_USER_DEFINED_FUNCTION,
				                                                       tokenInfoMessage,
				                                                       fun->functionExpression->errorMessage);
			else
				errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
				                                                       StringModel::getStringResources()->
				                                                       STARTING_SYNTAX_CHECK_USER_DEFINED_FUNCTION,
				                                                       tokenInfoMessage,
				                                                       fun->functionExpression->errorMessage);

			return syntaxRec;
		}

		return SYNTAX_CHECK_OK;
	}

	API_VISIBLE bool Expression::checkPartialSyntaxBuiltinConstant(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                   const TokenPtr &token, SyntaxTokenInfo &tokenInfo, SyntaxParameterCounts *counts) {
		if (token->tokenTypeId != ConstantValue::TYPE_ID)
			return NO_SYNTAX_ERRORS;

		if (getParametersNumber(tokenIndex, counts) >= 0) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->CONSTANT_WAS_EXPECTED,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkPartialSyntaxUserDefinedConstant(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                       const TokenPtr &token, SyntaxTokenInfo &tokenInfo, SyntaxParameterCounts *counts) {
		if (token->tokenTypeId != Constant::TYPE_ID)
			return NO_SYNTAX_ERRORS;

		if (getParametersNumber(tokenIndex, counts) >= 0) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       USER_CONSTANT_WAS_EXPECTED, tokenInfo.message());
			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkPartialSyntaxUnaryFunction(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                 const TokenPtr &token, SyntaxTokenInfo &tokenInfo, SyntaxParameterCounts *counts) {
		if (token->tokenTypeId != Function1Arg::TYPE_ID)
			return NO_SYNTAX_ERRORS;

		if (getParametersNumber(tokenIndex, counts) != 1) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       UNARY_FUNCTION_EXPECTS_1_PARAMETER,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkPartialSyntaxBinaryFunction(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                  const TokenPtr &token, SyntaxTokenInfo &tokenInfo, SyntaxParameterCounts *counts) {
		if (token->tokenTypeId != Function2Arg::TYPE_ID)
			return NO_SYNTAX_ERRORS;

		if (getParametersNumber(tokenIndex, counts) != 2) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       BINARY_FUNCTION_EXPECTS_2_PARAMETERS,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkPartialSyntaxTernaryFunction(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                   const TokenPtr &token, SyntaxTokenInfo &tokenInfo, SyntaxParameterCounts *counts) {
		if (token->tokenTypeId != Function3Arg::TYPE_ID)
			return NO_SYNTAX_ERRORS;

		if (getParametersNumber(tokenIndex, counts) != 3) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       TERNARY_FUNCTION_EXPECTS_3_PARAMETERS,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkInternalSyntaxCalculusOperatorDerivative(const StringPtr &recursionInfoLevel,
	                                                               const TokenPtr &token,
	                                                               SyntaxTokenInfo &tokenInfo,
	                                                               const StackPtr<SyntaxStackElementPtr> &syntaxStack,
	                                                               int paramsNumber,
	                                                               const ListPtr<FunctionParameterPtr> &funParams) {
		if (token->tokenId != CalculusOperator::DER_ID && token->tokenId != CalculusOperator::DER_LEFT_ID && token->
		    tokenId != CalculusOperator::DER_RIGHT_ID)
			return NO_SYNTAX_ERRORS;

		if (paramsNumber < 2 || paramsNumber > 5) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       DERIVATIVE_OPERATOR_EXPECTS_2_OR_3_OR_4_OR_5_CALCULUS_PARAMETERS,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		if (paramsNumber == 2 || paramsNumber == 4) {
			const FunctionParameterPtr& argParam = funParams->getRef(1);

			if (!checkIfKnownArgument(argParam)) {
				errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
				                                                       StringModel::getStringResources()->
				                                                       ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION,
				                                                       tokenInfo.message());
				return SYNTAX_ERROR;
			}
		} else {
			const FunctionParameterPtr& argParam = funParams->getRef(1);
			SyntaxStackElementPtr stackElement = new_SyntaxStackElement(argParam->paramStr, token->tokenLevel + 1);
			syntaxStack->push(stackElement);

			int errors = checkCalculusParameter(stackElement->tokenStr);
			if (errors > 0) {
				errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
				                                                       StringModel::getStringResources()->
				                                                       DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION,
				                                                       tokenInfo.message());
				return SYNTAX_ERROR;
			}
			if (!checkIfKnownArgument(argParam) && !checkIfUnknownToken(argParam)) {
				errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
				                                                       StringModel::getStringResources()->
				                                                       ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION,
				                                                       tokenInfo.message());
				return SYNTAX_ERROR;
			}
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkInternalSyntaxCalculusOperatorDerivativeNth(const StringPtr &recursionInfoLevel,
	                                                                  const TokenPtr &token,
	                                                                  SyntaxTokenInfo &tokenInfo,
	                                                                  const StackPtr<SyntaxStackElementPtr> &
	                                                                  syntaxStack, int paramsNumber,
	                                                                  const ListPtr<FunctionParameterPtr> &funParams) {
		if (token->tokenId != CalculusOperator::DERN_ID)
			return NO_SYNTAX_ERRORS;

		if (paramsNumber != 3 && paramsNumber != 5) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		const FunctionParameterPtr& argParam = funParams->getRef(2);
		if (!checkIfKnownArgument(argParam)) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkInternalSyntaxCalculusOperatorIntegralSolve(const StringPtr &recursionInfoLevel,
	                                                                  const TokenPtr &token,
	                                                                  SyntaxTokenInfo &tokenInfo,
	                                                                  const StackPtr<SyntaxStackElementPtr> &
	                                                                  syntaxStack, int paramsNumber,
	                                                                  const ListPtr<FunctionParameterPtr> &funParams) {
		if (token->tokenId != CalculusOperator::INT_ID && token->tokenId != CalculusOperator::SOLVE_ID)
			return NO_SYNTAX_ERRORS;

		if (paramsNumber != 4) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       INTEGRAL_SOLVE_OPERATOR_EXPECTS_4_CALCULUS_PARAMETERS,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		const FunctionParameterPtr& argParam = funParams->getRef(1);
		SyntaxStackElementPtr stackElement = new_SyntaxStackElement(argParam->paramStr, token->tokenLevel + 1);
		syntaxStack->push(stackElement);

		int errors = checkCalculusParameter(stackElement->tokenStr);
		if (errors > 0) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		if (!checkIfKnownArgument(argParam) && !checkIfUnknownToken(argParam)) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkInternalSyntaxCalculusOperatorIterated(const StringPtr &recursionInfoLevel,
	                                                             const TokenPtr &token,
	                                                             SyntaxTokenInfo &tokenInfo,
	                                                             const StackPtr<SyntaxStackElementPtr> &syntaxStack,
	                                                             int paramsNumber,
	                                                             const ListPtr<FunctionParameterPtr> &funParams) {
		if (token->tokenId != CalculusOperator::PROD_ID
		    && token->tokenId != CalculusOperator::SUM_ID
		    && token->tokenId != CalculusOperator::MIN_ID
		    && token->tokenId != CalculusOperator::MAX_ID
		    && token->tokenId != CalculusOperator::AVG_ID
		    && token->tokenId != CalculusOperator::VAR_ID
		    && token->tokenId != CalculusOperator::STD_ID)
			return NO_SYNTAX_ERRORS;

		if (paramsNumber != 4 && paramsNumber != 5) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       ITERATED_OPERATOR_EXPECTS_4_OR_5_CALCULUS_PARAMETERS,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		const FunctionParameterPtr& indexParam = funParams->getRef(0);
		SyntaxStackElementPtr stackElement = new_SyntaxStackElement(indexParam->paramStr, token->tokenLevel + 1);
		syntaxStack->push(stackElement);

		int errors = checkCalculusParameter(stackElement->tokenStr);
		if (errors > 0) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}
		if (!checkIfKnownArgument(indexParam) && !checkIfUnknownToken(indexParam)) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkInternalSyntaxCalculusOperatorForwardBackwardDiff(
		const StringPtr &recursionInfoLevel, const TokenPtr &token, SyntaxTokenInfo &tokenInfo,
		const StackPtr<SyntaxStackElementPtr> &syntaxStack, int paramsNumber,
		const ListPtr<FunctionParameterPtr> &funParams) {
		if (token->tokenId != CalculusOperator::FORW_DIFF_ID && token->tokenId != CalculusOperator::BACKW_DIFF_ID)
			return NO_SYNTAX_ERRORS;

		if (paramsNumber != 2 && paramsNumber != 3) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		const FunctionParameterPtr& xParam = funParams->getRef(1);
		if (!checkIfKnownArgument(xParam)) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       FORWARD_BACKWARD_DIFFERENCE_ARGUMENT_WAS_EXPECTED,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkPartialSyntaxVariadicFunction(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                    const TokenPtr &token, SyntaxTokenInfo &tokenInfo, SyntaxParameterCounts *counts) {
		if (token->tokenTypeId != FunctionVariadic::TYPE_ID)
			return NO_SYNTAX_ERRORS;

		int paramsNumber = getParametersNumber(tokenIndex, counts);

		if (paramsNumber < 1) {
			errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
			                                                       StringModel::getStringResources()->
			                                                       AT_LEAST_ONE_ARGUMENT_WAS_EXPECTED,
			                                                       tokenInfo.message());
			return SYNTAX_ERROR;
		}

		if (token->tokenId == FunctionVariadic::IFF_ID) {
			if (paramsNumber % 2 != 0 || paramsNumber < 2) {
				errorMessage = StringModel::addErrorMassageTokenString(errorMessage, recursionInfoLevel,
				                                                       StringModel::getStringResources()->
				                                                       EXPECTED_EVEN_NUMBER_OF_ARGUMENTS,
				                                                       tokenInfo.message());
				return SYNTAX_ERROR;
			}
		}

		return NO_SYNTAX_ERRORS;
	}

	API_VISIBLE bool Expression::checkPartialSyntaxCalculusOperator(const StringPtr &recursionInfoLevel, int tokenIndex,
	                                                    const TokenPtr &token, SyntaxTokenInfo &tokenInfo,
	                                                    const StackPtr<SyntaxStackElementPtr> &syntaxStack, SyntaxParameterCounts *counts) {
		if (token->tokenTypeId != CalculusOperator::TYPE_ID)
			return NO_SYNTAX_ERRORS;

		int paramsNumber = getParametersNumber(tokenIndex, counts);
		ListPtr<FunctionParameterPtr> funParams = nullptr;

		if (paramsNumber > 0)
			funParams = ExpressionUtils::getFunctionParameters(tokenIndex, initialTokens);

		bool syntax = NO_SYNTAX_ERRORS;

		syntax = checkInternalSyntaxCalculusOperatorDerivative(recursionInfoLevel, token, tokenInfo, syntaxStack,
		                                                       paramsNumber, funParams) && syntax;
		syntax = checkInternalSyntaxCalculusOperatorDerivativeNth(recursionInfoLevel, token, tokenInfo,
		                                                          syntaxStack, paramsNumber, funParams) && syntax;
		syntax = checkInternalSyntaxCalculusOperatorIntegralSolve(recursionInfoLevel, token, tokenInfo,
		                                                          syntaxStack, paramsNumber, funParams) && syntax;
		syntax = checkInternalSyntaxCalculusOperatorIterated(recursionInfoLevel, token, tokenInfo, syntaxStack,
		                                                     paramsNumber, funParams) && syntax;
		syntax = checkInternalSyntaxCalculusOperatorForwardBackwardDiff(recursionInfoLevel, token, tokenInfo,
		                                                                syntaxStack, paramsNumber, funParams) && syntax;

		return syntax;
	}

	API_VISIBLE void Expression::performSyntaxStackPopIfEndOfSectionLevel(const TokenPtr &token,
	                                                          const StackPtr<SyntaxStackElementPtr> &syntaxStack) {
		if (token->tokenTypeId == ParserSymbol::TYPE_ID && token->tokenId == ParserSymbol::RIGHT_PARENTHESES_ID)
			if (!syntaxStack->isEmpty())
				if (token->tokenLevel == syntaxStack->top()->tokenLevel)
					syntaxStack->pop();
	}

	/**
	 * \brief Checking the syntax (recursively).
	 * \param recursionInfoLevel               string representing the recursion level.
	 * \return Flags identifying syntax failures, or zero on success.
	 * \param functionWithBodyExt Whether the function body is supplied by an extension.
	 * \param dependencyDepth The current syntax dependency depth.
	 */
	API_VISIBLE int Expression::checkSyntax(const StringPtr &recursionInfoLevel, bool functionWithBodyExt, int dependencyDepth,
	                                       const BuiltinTokensConfigPtr &builtinTokens, int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
		if (syntaxIsAlreadyCheckedNorErrors(builtinTokens->optionsChangesetNumber)) {
			registerFinalSyntaxAlreadyCheckedNorErrors(recursionInfoLevel);
			return SYNTAX_CHECK_OK;
		}
		if (dependencyDepth > maxSyntaxDependencyDepth && !functionWithBodyExt) {
			errorMessage = StringModel::startErrorMassage(recursionInfoLevel, StringModel::getStringResources()->RECURSION_CALLS_COUNTER_EXCEEDED);
			return SYNTAX_CHECK_DEPTH_ERROR;
		}
		optionsChangesetNumber = builtinTokens->optionsChangesetNumber;
		if (functionWithBodyExt) {
			registerFinalSyntaxFunctionWithBodyExtNoErrors(recursionInfoLevel);
			return SYNTAX_CHECK_OK;
		}
		struct ClearSyntaxPending {
			bool &pending;
			~ClearSyntaxPending() { pending = false; }
		} clearSyntaxPending{recursionCallPending};
		registerPartialSyntaxStartingSyntaxCheck(recursionInfoLevel);
		bool syntax = NO_SYNTAX_ERRORS;
		int dependencyStatus = SYNTAX_CHECK_OK;
		cleanExpressionString();
		if (expressionStringCleaned->empty()) {
			registerFinalSyntaxExpressionStringIsEmpty(recursionInfoLevel);
			return SYNTAX_CHECK_ERROR;
		}
		auto validation = syntaxchecker::prepareGrammarValidation(expressionStringCleaned, maxSyntaxNestingDepth,
				mXparser::SHORT_SYNTAX_BUFFER_SIZE.load(std::memory_order_relaxed));
		if (!validation) {
			registerSyntaxDepthError(recursionInfoLevel);
			registerFinalSyntax(recursionInfoLevel, SYNTAX_ERROR);
			return SYNTAX_CHECK_DEPTH_ERROR;
		}
		std::size_t sourceLength = expressionStringCleaned->size();
		if (sourceLength >= 256 && !reserveTokenizationWork(sourceLength)) return registerTokenizationStopped(recursionInfoLevel);
		syntax = validation->check(expressionStringCleaned);
		if (syntax && validation->shortSyntaxBufferSize > 0)
			syntaxchecker::grammarValidationSlot().context = std::move(validation);

		if (syntax) {
			if (isFullyCompiled) markAsNotFullyCompiled();
			if (!tokenizeExpressionString(builtinTokens, true)) return registerTokenizationStopped(recursionInfoLevel);

			syntax = checkPartialSyntaxImpliedMultiplication(recursionInfoLevel) && syntax;
			syntax = checkPartialSyntaxDuplicatedKeywords(recursionInfoLevel, builtinTokens) && syntax;

			int tokensNumber = initialTokens->size();
			StackPtr<SyntaxStackElementPtr> syntaxStack = new_Stack<SyntaxStackElementPtr>();
			SyntaxParameterCounts parameterCounts(tokensNumber >= 32 ? initialTokens : nullptr);
			SyntaxParameterCounts *counts = tokensNumber >= 32 ? &parameterCounts : nullptr;

			SyntaxTokenInfo tokenInfo;
			for (int tokenIndex = 0; tokenIndex < tokensNumber; tokenIndex++) {
				const TokenPtr& token = initialTokens->getRef(tokenIndex);
				tokenInfo.reset(token->tokenStr, tokenIndex);

				dependencyStatus |= checkPartialSyntaxUserDefinedArgument(recursionInfoLevel, tokenIndex, token, tokenInfo, counts, dependencyDepth,
						builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
				dependencyStatus |= checkPartialSyntaxUserDefinedRecursiveArgument(recursionInfoLevel, tokenIndex, token, tokenInfo, counts, dependencyDepth,
						builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
				syntax = checkPartialSyntaxInvalidToken(recursionInfoLevel, token, tokenInfo, syntaxStack) &&
				         syntax;
				dependencyStatus |= checkPartialSyntaxUserDefinedFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, counts, dependencyDepth,
						builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
				syntax = checkPartialSyntaxBuiltinConstant(recursionInfoLevel, tokenIndex, token, tokenInfo, counts) &&
				         syntax;
				syntax = checkPartialSyntaxUserDefinedConstant(recursionInfoLevel, tokenIndex, token, tokenInfo, counts)
				         && syntax;
				syntax = checkPartialSyntaxUnaryFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, counts) &&
				         syntax;
				syntax = checkPartialSyntaxBinaryFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, counts) &&
				         syntax;
				syntax = checkPartialSyntaxTernaryFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, counts) &&
				         syntax;
				syntax = checkPartialSyntaxCalculusOperator(recursionInfoLevel, tokenIndex, token, tokenInfo,
				                                            syntaxStack, counts) && syntax;
				syntax = checkPartialSyntaxVariadicFunction(recursionInfoLevel, tokenIndex, token, tokenInfo, counts) &&
				         syntax;

				performSyntaxStackPopIfEndOfSectionLevel(token, syntaxStack);
			}
		} else {
			registerSyntaxLexicalError(recursionInfoLevel, validation->parser->errorMessages, validation->tokenManager->errorMessages);
		}
		registerFinalSyntax(recursionInfoLevel, syntax && dependencyStatus == SYNTAX_CHECK_OK);
		// A chain of bounded child reports can otherwise discard its original depth error.
		if ((dependencyStatus & SYNTAX_CHECK_DEPTH_ERROR) != 0) {
			int maxLength = mXparser::ERROR_MESSAGE_MAXIMUM_LENGTH.load(std::memory_order_relaxed);
			if (maxLength > 0 && errorMessage->length() >= static_cast<std::size_t>(maxLength))
				errorMessage = StringModel::addErrorMassage(errorMessage, StringInvariant::EMPTY, StringModel::getStringResources()->RECURSION_CALLS_COUNTER_EXCEEDED);
		}
		return syntax ? dependencyStatus : dependencyStatus | SYNTAX_CHECK_ERROR;
	}

	API_VISIBLE double Expression::calculate() {
		return calculate(CalcStepsRegister::Null);
	}

	bool Expression::hasCurrentCalculationState(const EvaluationContext& context) const {
		return calculationStateContext == context.getIdentity()
				&& calculationStateOperation == context.getOperationNumber();
	}

	void Expression::prepareCalculationState(const EvaluationContext& context) {
		if (!hasCalculationState || hasCurrentCalculationState(context)) return;
		if (recursionCallsCounter == LOCAL_RECURSION_REJECTED) recursionCallsCounter = 0;
		if (errorMessageBeforeCalculation != nullptr) {
			if (errorMessage == errorMessageAfterCalculation) errorMessage = errorMessageBeforeCalculation;
			errorMessageCalculate = StringInvariant::EMPTY;
			errorMessageBeforeCalculation.reset();
			errorMessageAfterCalculation.reset();
		}
		calculationStateContext = 0;
		hasCalculationState = false;
	}

	void Expression::rememberCalculationState(const EvaluationContext& context) {
		hasCalculationState = true;
		calculationStateContext = context.getIdentity();
		calculationStateOperation = context.getOperationNumber();
	}

	void Expression::rejectLocalRecursion(const EvaluationContext& context) {
		prepareCalculationState(context);
		recursionCallsCounter = LOCAL_RECURSION_REJECTED;
		rememberCalculationState(context);
	}

	void Expression::beginCalculationDiagnostic(const EvaluationContext& context) {
		prepareCalculationState(context);
		if (errorMessageBeforeCalculation == nullptr || errorMessage != errorMessageAfterCalculation)
			errorMessageBeforeCalculation = errorMessage == nullptr ? StringInvariant::EMPTY : errorMessage;
		rememberCalculationState(context);
	}

	void Expression::forwardCalculationError(const ExpressionPtr& expression) {
		if (!forwardErrorMessage || this == expression.get() || expression->errorMessageCalculate->empty()) return;
		const EvaluationContext& context = EvaluationContext::current();
		if (!expression->hasCurrentCalculationState(context)) return;
		beginCalculationDiagnostic(context);
		int maxLength = mXparser::ERROR_MESSAGE_MAXIMUM_LENGTH.load(std::memory_order_relaxed);
		int calculationMaxLength = StringUtils::scaledDiagnosticMaximumLength(maxLength, 5);
		errorMessageCalculate = StringUtils::stringConcatenateDiagnosticParts(errorMessageCalculate,
				expression->errorMessageCalculate, calculationMaxLength);
		errorMessage = StringUtils::stringConcatenateDiagnosticParts(errorMessage, expression->errorMessageCalculate,
				maxLength);
		errorMessageAfterCalculation = errorMessage;
	}

	API_VISIBLE void Expression::registerErrorWhileCalculate(const StringPtr &errorMessageToAdd) {
		beginCalculationDiagnostic(EvaluationContext::current());
		int maxLength = mXparser::ERROR_MESSAGE_MAXIMUM_LENGTH.load(std::memory_order_relaxed);
		int calculationMaxLength = StringUtils::scaledDiagnosticMaximumLength(maxLength, 5);
		StringPtr expressionDescription = ExpressionUtils::createExpressionDescription(description, expressionString);
		errorMessage = StringModel::addErrorMassageNoLevel(errorMessage, errorMessageToAdd, expressionDescription,
		                                                   maxLength);
		errorMessageCalculate = StringModel::addErrorMassageNoLevel(errorMessageCalculate, errorMessageToAdd,
		                                                            expressionDescription, calculationMaxLength);
		errorMessageAfterCalculation = errorMessage;
	}

	API_VISIBLE double Expression::calculate(const CalcStepsRegisterPtr &calcStepsRegister) {
		return calculateCoreWithCancel(calcStepsRegister, 0);
	}

	API_VISIBLE double Expression::calculateWithCancel(const CalcStepsRegisterPtr &calcStepsRegister, int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID)
			throw std::invalid_argument("cancelId out of range");
		if (cancelId == 0) return calculate(calcStepsRegister);
		return calculateCoreWithCancel(calcStepsRegister, cancelId);
	}

	API_VISIBLE double Expression::calculateCoreWithCancel(const CalcStepsRegisterPtr &calcStepsRegister, int cancelId) {
		return calculateCoreWithCancel(calcStepsRegister, cancelId, false, sampleEvaluationContext);
	}

	API_VISIBLE double Expression::calculateArgumentDefinition() {
		return calculateCoreWithCancel(nullptr, 0, true, nullptr);
	}

	double Expression::calculateCoreWithCancel(const CalcStepsRegisterPtr &calcStepsRegister, int cancelId,
			bool argumentDefinition, EvaluationContext* context) {
		bool owner = false;
		bool hostEntry = false;
		if (context == nullptr) {
			context = &EvaluationContext::current();
			owner = context->beginOperation();
			hostEntry = context->isHostEntry();
		}
		struct RestoreOperation {
			EvaluationContext& context;
			bool owner;
			~RestoreOperation() { if (owner) context.endOperation(); }
		} restoreOperation{*context, owner};
		auto calculate = [&]() {
			context->enterExpression();
			struct RestoreExpression {
				Expression& expression;
				EvaluationContext& context;
				int previousCancelId;
				int recursionCallsCounterBeforeCalculation = 0;
				bool restoreCalculation = false;
				~RestoreExpression() {
					if (restoreCalculation) expression.restoreAfterFailedCalculation(recursionCallsCounterBeforeCalculation);
					--expression.activeCalculations;
					expression.activeCancelId = previousCancelId;
					context.leaveExpression();
				}
			} restoreExpression{*this, *context, activeCancelId};
			activeCancelId = cancelId;
			++activeCalculations;
			License::checkLicense();
			prepareCalculationState(*context);
			restoreExpression.recursionCallsCounterBeforeCalculation = recursionCallsCounter;
			restoreExpression.restoreCalculation = true;
			try {
				double result = calculateInternal(calcStepsRegister, argumentDefinition, *context);
				context->checkStopped();
				restoreExpression.restoreCalculation = false;
				return result;
			} catch (const std::exception& e) {
				restoreAfterFailedCalculation(restoreExpression.recursionCallsCounterBeforeCalculation);
				restoreExpression.restoreCalculation = false;
				context->checkStopped();
				registerErrorWhileCalculate(
						StringModel::getStringResources()->ERROR_WHILE_EXECUTING_THE_CALCULATE
						+ StringInvariant::SPACE + StringModel::getStringResources()->EXCEPTION
						+ StringInvariant::COLON_SPACE + S(typeid(e).name())
						+ StringInvariant::COLON_SPACE + StringUtils::trimNotNull(S(e.what())));
				return Double::NaN;
			} catch (const EvaluationContext::CallbackFailure&) {
				restoreAfterFailedCalculation(restoreExpression.recursionCallsCounterBeforeCalculation);
				restoreExpression.restoreCalculation = false;
				context->checkStopped();
				registerErrorWhileCalculate(StringModel::getStringResources()->ERROR_WHILE_EXECUTING_THE_CALCULATE
						+ StringInvariant::SPACE + StringModel::getStringResources()->EXCEPTION);
				return Double::NaN;
			}
		};
		if (!owner && !hostEntry) return calculate();
		try {
			return calculate();
		} catch (const EvaluationContext::Stop&) {
			context->reportStop(*this);
			return Double::NaN;
		}
	}

	void Expression::restoreAfterFailedCalculation(int recursionCallsCounterBeforeCalculation) {
		recursionCallsCounter = recursionCallsCounterBeforeCalculation;
		if (recursionCallsCounterBeforeCalculation == 0) markAsNotFullyCompiled();
	}

	API_VISIBLE StringPtr Expression::makeStepDescription() {
		StringPtr stepDescription;
		if (!StringUtils::trim(description)->empty())
			stepDescription = StringUtils::trim(description) + StringInvariant::SPACE_EQUAL_SPACE + StringUtils::trim(
				                  expressionString);
		else stepDescription = StringUtils::trim(expressionString);
		return stepDescription;
	}

	API_VISIBLE void Expression::registerCalculationStepRecord(const CalcStepsRegisterPtr &calcStepsRegister,
	                                               int stepsRegisteredCounter, const StringPtr &stepDescription) {
		CalcStepRecordPtr stepRecord = new_CalcStepRecord();
		stepRecord->numberGroup = calcStepsRegister->stepNumberGroup;
		stepRecord->numberGroupWithin = stepsRegisteredCounter;
		stepRecord->description = stepDescription;
		stepRecord->content = ExpressionUtils::tokensListToString(tokensList);
		stepRecord->type = calcStepsRegister->stepType;

		if (stepsRegisteredCounter == 1)
			stepRecord->firstInGroup = true;

		calcStepsRegister->calcStepRecords->add(stepRecord);
	}

	API_VISIBLE void Expression::registerCalculationStepRecord(const CalcStepsRegisterPtr &calcStepsRegister,
	                                               int stepsRegisteredCounter, const StringPtr &stepDescription,
	                                               double result) const {
		CalcStepRecordPtr stepRecord = new_CalcStepRecord();
		stepRecord->numberGroup = calcStepsRegister->stepNumberGroup;
		stepRecord->numberGroupWithin = stepsRegisteredCounter;
		stepRecord->description = stepDescription;
		stepRecord->content = ExpressionUtils::tokensListToString(tokensList);
		stepRecord->type = calcStepsRegister->stepType;
		stepRecord->lastInGroup = true;
		calcStepsRegister->calcStepRecords->add(stepRecord);
		calcStepsRegister->stepNumberGroup--;
		if (calcStepsRegister->stepNumberGroup == 0) {
			calcStepsRegister->result = result;
			calcStepsRegister->computingTime = computingTime;
			calcStepsRegister->errorMessage = errorMessage;
		}
	}

	API_VISIBLE int Expression::calculateFirstAndFullyCompile(const CalcStepsRegisterPtr &calcStepsRegister,
			const StringPtr &stepDescription, EvaluationContext& context) {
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
		//TokenPtr token, tokenL, tokenR;
		//ArgumentPtr argument;
		ListPtr<int> commas = nullptr;
		int emptyLoopCounter = 0;
		bool storeStepsInRegister = true;
		int stepsRegisteredCounter = 0;
		CalcStepRecord::StepType stepTypePrev = CalcStepRecord::StepType::Unknown;

		bool reuseLevelRange = calcStepsRegister == nullptr && !verboseMode && !internalClone
				&& activeCalculations == 1 && !compilationDetails->containsCalculus && !compilationDetails->containsIf
				&& tokensList->size() >= 64;
		int previousLeft = -1;
		int previousRight = -1;


		/* While exist token which needs to bee evaluated */
		do {
			if (storeStepsInRegister && calcStepsRegister != nullptr) {
				stepsRegisteredCounter++;
				registerCalculationStepRecord(calcStepsRegister, stepsRegisteredCounter, stepDescription);
			}

			storeStepsInRegister = true;

			if (mXparser::isCalculationCancelled(activeCancelId)) {
				registerErrorWhileCalculate(StringModel::getStringResources()->CANCEL_REQUEST_FINISHING);
				return -1;
			}

			tokensNumber = tokensList->size();
			context.consumeWork(tokensNumber);
			bool canReuseLevelRange = reuseLevelRange && !verboseMode;
			firstPos = -1;
			maxPartLevel = -1;
			maxPartLevelNotInterrupted = false;
			lPos = -1;
			rPos = -1;
			/*
			 * initializing tokens types positions
			 */
			calculusPos = -1;
			ifPos = -1;
			iffPos = -1;
			variadicFunPos = -1;
			recArgPos = -1;
			depArgPos = -1;
			f3ArgPos = -1;
			f2ArgPos = -1;
			f1ArgPos = -1;
			userFunPos = -1;
			plusPos = -1;
			minusPos = -1;
			multiplyPos = -1;
			dividePos = -1;
			divideQuotientPos = -1;
			powerPos = -1;
			tetrationPos = -1;
			factPos = -1;
			modPos = -1;
			percPos = -1;
			powerNum = 0;
			powerSignPos = -1;
			negPos = -1;
			rootOperGroupPos = -1;
			andGroupPos = -1;
			orGroupPos = -1;
			implGroupPos = -1;
			bolPos = -1;
			eqPos = -1;
			neqPos = -1;
			ltPos = -1;
			gtPos = -1;
			leqPos = -1;
			geqPos = -1;
			commaPos = -1;
			lParPos = -1;
			rParPos = -1;
			bitwisePos = -1;
			bitwiseComplPos = -1;
			nanCoalescePos = -1;
			/* calculus or if or iff operations ... */
			p = -1;
			if (compilationDetails->containsCalculus || compilationDetails->containsIf)
				do {
					p++;
					const TokenPtr& token = tokensList->getRef(p);
					if (token->tokenTypeId == CalculusOperator::TYPE_ID) calculusPos = p;
					else if (token->tokenTypeId == Function3Arg::TYPE_ID && token->tokenId == Function3Arg::IF_CONDITION_ID) ifPos = p;
					else if (token->tokenTypeId == FunctionVariadic::TYPE_ID && token->tokenId == FunctionVariadic::IFF_ID) iffPos = p;
				} while (p < tokensNumber - 1 && calculusPos < 0 && ifPos < 0 && iffPos < 0);
			if (calculusPos < 0 && ifPos < 0 && iffPos < 0) {
				/* Find start index of the tokens with the highest level */
				if (previousLeft >= 0) {
					lPos = previousLeft;
					rPos = previousRight;
				} else {
					for (tokenIndex = 0; tokenIndex < tokensNumber; tokenIndex++) {
						const TokenPtr& token = tokensList->getRef(tokenIndex);

						if (token->tokenLevel > maxPartLevel) {
							maxPartLevel = tokensList->getRef(tokenIndex)->tokenLevel;
							lPos = tokenIndex;
							maxPartLevelNotInterrupted = true;
						}

						if (token->tokenLevel < maxPartLevel)
							maxPartLevelNotInterrupted = false;

						if (maxPartLevelNotInterrupted && token->tokenLevel == maxPartLevel)
							rPos = tokenIndex;

						if (token->tokenTypeId == Argument::TYPE_ID) {
							canReuseLevelRange = false;
							const ArgumentPtr& argument = argumentsList->get(tokensList->getRef(tokenIndex)->tokenId);
							/*
							 * Only free arguments can be directly
							 * replaced with numbers. This is in order to
							 * aAPI_VISIBLE void Expression::tokensList change in possible
							 * recursive calls from dependent arguments
							 * as dependent arguments will not work
							 * on argument clones. Here we are also checking
							 * if there is dependent argument in expression.
							 */
							if (argument->argumentType == Argument::FREE_ARGUMENT) FREE_ARGUMENT(tokenIndex);
							else depArgPos = tokenIndex;
						} else if (token->tokenTypeId == ConstantValue::TYPE_ID) {
							canReuseLevelRange = false;
							CONSTANT(tokenIndex);
						} else if (token->tokenTypeId == Unit::TYPE_ID) {
							canReuseLevelRange = false;
							UNIT(tokenIndex);
						} else if (token->tokenTypeId == Constant::TYPE_ID) {
							canReuseLevelRange = false;
							USER_CONSTANT(tokenIndex);
						} else if (token->tokenTypeId == RandomVariable::TYPE_ID) {
							canReuseLevelRange = false;
							RANDOM_VARIABLE(tokenIndex);
						}
					}
				}
				if (lPos < 0) {
					registerErrorWhileCalculate(StringModel::getStringResources()->INTERNAL_ERROR_STRANGE_TOKEN_LEVEL_FINISHING);
					return -1;
				}
				/*
				 * If dependent argument was found then dependent arguments
				 * in the tokensList need to replaced one after another in
				 * separate loops as tokensList might change in some other
				 * call done in possible recursive call.
				 *
				 * Argument x = new_Argument("x = 2*y");
				 * Argument y = new_Argument("y = 2*x");
				 * x->addDefinitions(y);
				 * y->addDefinitions(x);
				 */
				if (depArgPos >= 0) {
					do {
						depArgFound = false;
						int currentTokensNumber = tokensList->size();
						for (tokenIndex = 0; tokenIndex < currentTokensNumber; tokenIndex++) {
							const TokenPtr& token = tokensList->getRef(tokenIndex);
							if (token->tokenTypeId != Argument::TYPE_ID)
								continue;
							const ArgumentPtr& argument = argumentsList->get(tokensList->getRef(tokenIndex)->tokenId);
							if (argument->argumentType != Argument::DEPENDENT_ARGUMENT)
								continue;
							if (calcStepsRegister != nullptr) stepTypePrev = calcStepsRegister->stepType;
							DEPENDENT_ARGUMENT(tokenIndex, calcStepsRegister);
							if (calcStepsRegister != nullptr) {
								calcStepsRegister->stepType = stepTypePrev;
								stepsRegisteredCounter++;
								registerCalculationStepRecord(calcStepsRegister, stepsRegisteredCounter, stepDescription);
							}
							depArgFound = true;
							break;
						}
					} while (depArgFound);
					storeStepsInRegister = false;
				} else {
					if (verboseMode) {
						printSystemInfo(
							StringModel::getStringResources()->PARSING + StringInvariant::SPACE +
							StringUtils::surroundBracketsAddSpace(StringUtils::toString(lPos) + StringInvariant::COMMA_SPACE + StringUtils::toString(rPos)), WITH_EXP_STR);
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
						const TokenPtr& token = tokensList->getRef(pos);
						if (pos - 1 >= 0) {
							const TokenPtr& tokenL = tokensList->getRef(pos - 1);
							if (tokenL->tokenTypeId == ParserSymbol::NUMBER_TYPE_ID) leftIsNumber = true;
						}
						if (pos + 1 < tokensNumber) {
							const TokenPtr& tokenR = tokensList->getRef(pos + 1);
							if (tokenR->tokenTypeId == ParserSymbol::NUMBER_TYPE_ID) rigthIsNumber = true;
						}
						if (token->tokenTypeId == RecursiveArgument::TYPE_ID_RECURSIVE && recArgPos < 0) recArgPos = pos;
						else if (token->tokenTypeId == FunctionVariadic::TYPE_ID && variadicFunPos < 0) variadicFunPos = pos;
						else if (token->tokenTypeId == Function3Arg::TYPE_ID && f3ArgPos < 0) f3ArgPos = pos;
						else if (token->tokenTypeId == Function2Arg::TYPE_ID && f2ArgPos < 0) f2ArgPos = pos;
						else if (token->tokenTypeId == Function1Arg::TYPE_ID && f1ArgPos < 0) f1ArgPos = pos;
						else if (token->tokenTypeId == Function::TYPE_ID && userFunPos < 0) userFunPos = pos;
						else if (token->tokenTypeId == Operator::TYPE_ID) {
							if (token->tokenId == Operator::POWER_ID) {
								powerPos = leftIsNumber && rigthIsNumber ? pos : -1;
								powerNum++;
							} else if (token->tokenId == Operator::TETRATION_ID && leftIsNumber && rigthIsNumber) tetrationPos = pos;
							else if (token->tokenId == Operator::FACT_ID && factPos < 0 && leftIsNumber) factPos = pos;
							else if (token->tokenId == Operator::PERC_ID && percPos < 0 && leftIsNumber) percPos = pos;
							else if ((token->tokenId == Operator::SQUARE_ROOT_ID || token->tokenId == Operator::CUBE_ROOT_ID || token->tokenId == Operator::FOURTH_ROOT_ID) && rootOperGroupPos < 0 && rigthIsNumber) rootOperGroupPos = pos;
							else if (token->tokenId == Operator::MOD_ID && modPos < 0 && leftIsNumber && rigthIsNumber) modPos = pos;
							else if (token->tokenId == Operator::PLUS_ID && plusPos < 0 && rigthIsNumber) plusPos = pos;
							else if (token->tokenId == Operator::MINUS_ID && minusPos < 0 && rigthIsNumber) minusPos = pos;
							else if (token->tokenId == Operator::MULTIPLY_ID && multiplyPos < 0 && leftIsNumber && rigthIsNumber) multiplyPos = pos;
							else if (token->tokenId == Operator::DIVIDE_ID && dividePos < 0 && leftIsNumber && rigthIsNumber) dividePos = pos;
							else if (token->tokenId == Operator::DIVIDE_QUOTIENT_ID && divideQuotientPos < 0 && leftIsNumber && rigthIsNumber) divideQuotientPos = pos;
							else if (token->tokenId == Operator::NAN_COALESCE_ID && nanCoalescePos < 0 && leftIsNumber && rigthIsNumber) nanCoalescePos = pos;
						} else if (token->tokenTypeId == BooleanOperator::TYPE_ID) {
							if (token->tokenId == BooleanOperator::NEG_ID && negPos < 0 && rigthIsNumber) negPos = pos;
							else if (leftIsNumber && rigthIsNumber) {
								if ((token->tokenId == BooleanOperator::AND_ID || token->tokenId == BooleanOperator::NAND_ID) && andGroupPos < 0) andGroupPos = pos;
								else if ((token->tokenId == BooleanOperator::OR_ID || token->tokenId == BooleanOperator::NOR_ID || token->tokenId == BooleanOperator::XOR_ID) && orGroupPos < 0) orGroupPos = pos;
								else if ((token->tokenId == BooleanOperator::IMP_ID || token->tokenId == BooleanOperator::CIMP_ID || token->tokenId == BooleanOperator::NIMP_ID || token->tokenId == BooleanOperator::CNIMP_ID || token->tokenId == BooleanOperator::EQV_ID) && implGroupPos < 0) implGroupPos = pos;
								else if (bolPos < 0) bolPos = pos;
							}
						} else if (token->tokenTypeId == BinaryRelation::TYPE_ID) {
							if (token->tokenId == BinaryRelation::EQ_ID && eqPos < 0 && leftIsNumber && rigthIsNumber) eqPos = pos;
							else if (token->tokenId == BinaryRelation::NEQ_ID && neqPos < 0 && leftIsNumber && rigthIsNumber) neqPos = pos;
							else if (token->tokenId == BinaryRelation::LT_ID && ltPos < 0 && leftIsNumber && rigthIsNumber) ltPos = pos;
							else if (token->tokenId == BinaryRelation::GT_ID && gtPos < 0 && leftIsNumber && rigthIsNumber) gtPos = pos;
							else if (token->tokenId == BinaryRelation::LEQ_ID && leqPos < 0 && leftIsNumber && rigthIsNumber) leqPos = pos;
							else if (token->tokenId == BinaryRelation::GEQ_ID && geqPos < 0 && leftIsNumber && rigthIsNumber) geqPos = pos;
						} else if (token->tokenTypeId == BitwiseOperator::TYPE_ID) {
							if (token->tokenId == BitwiseOperator::COMPL_ID && bitwiseComplPos < 0 && rigthIsNumber) bitwiseComplPos = pos;
							else if (bitwisePos < 0 && leftIsNumber && rigthIsNumber) bitwisePos = pos;
						} else if (token->tokenTypeId == ParserSymbol::TYPE_ID) {
							if (token->tokenId == ParserSymbol::COMMA_ID) {
								if (commaPos < 0) commas = new_List<int>();
								commas->add(pos);
								commaPos = pos;
							} else if (token->tokenId == ParserSymbol::LEFT_PARENTHESES_ID && lParPos < 0) lParPos = pos;
							else if (token->tokenId == ParserSymbol::RIGHT_PARENTHESES_ID && rParPos < 0) rParPos = pos;
						}
					}
					/*
					 * powering should be done using backwards sequence
					 */
					if (powerNum > 0 && powerPos < 0) {
						p = rPos+1;
						do {
							p--;
							const TokenPtr &token = tokensList->getRef(p);
							if (token->tokenTypeId == Operator::TYPE_ID && token->tokenId == Operator::POWER_ID) {
								if (p + 2 <= rPos) {
									const TokenPtr &sign = tokensList->getRef(p+1);
									if (sign->tokenTypeId == Operator::TYPE_ID &&
											(sign->tokenId == Operator::MINUS_ID || sign->tokenId == Operator::PLUS_ID) &&
											tokensList->getRef(p+2)->tokenTypeId == ParserSymbol::NUMBER_TYPE_ID)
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
				if (calcStepsRegister != nullptr) stepTypePrev = calcStepsRegister->stepType;
				USER_FUNCTION(userFunPos, calcStepsRegister);
				if (calcStepsRegister != nullptr) calcStepsRegister->stepType = stepTypePrev;
			} else if (tetrationPos >= 0) TETRATION(tetrationPos);
			else if (powerPos >= 0) POWER(powerPos);
			else if (factPos >= 0) FACT(factPos);
			else if (percPos >= 0) PERC(percPos);
			else if (modPos >= 0) MODULO(modPos);
			else if (negPos >= 0) NEG(negPos);
			else if (rootOperGroupPos >= 0) rootOperCalc(rootOperGroupPos);
			else if (powerSignPos >= 0) {
				if (tokensList->getRef(powerSignPos)->tokenId == Operator::MINUS_ID) MINUS(powerSignPos);
				else PLUS(powerSignPos);
			}
			else if (bitwiseComplPos >= 0) BITWISE_COMPL(bitwiseComplPos);
			else if (multiplyPos >= 0 || dividePos >= 0 || divideQuotientPos >= 0) {
				firstPos = ExpressionUtils::findNonNegativeMinimum(multiplyPos, dividePos, divideQuotientPos);
				if (multiplyPos == firstPos) MULTIPLY(multiplyPos);
				else if (dividePos == firstPos) DIVIDE(dividePos);
				else if (divideQuotientPos == firstPos) DIVIDE_QUOTIENT(divideQuotientPos);
			} else if (minusPos >= 0 || plusPos >= 0) {
				firstPos = ExpressionUtils::findNonNegativeMinimum(minusPos, plusPos);
				if (minusPos == firstPos) MINUS(minusPos);
				else if (plusPos == firstPos) PLUS(plusPos);
			} else if (neqPos >= 0) NEQ(neqPos);
			else if (eqPos >= 0) EQ(eqPos);
			else if (ltPos >= 0) LT(ltPos);
			else if (gtPos >= 0) GT(gtPos);
			else if (leqPos >= 0) LEQ(leqPos);
			else if (geqPos >= 0) GEQ(geqPos);
			else if (commaPos >= 0) {
				for (int i = commas->size() - 1; i >= 0; i--)
					COMMA((*commas)[i]);
				storeStepsInRegister = false;
			} else if (andGroupPos >= 0) bolCalc(andGroupPos);
			else if (orGroupPos >= 0) bolCalc(orGroupPos);
			else if (implGroupPos >= 0) bolCalc(implGroupPos);
			else if (bolPos >= 0) bolCalc(bolPos);
			else if (bitwisePos >= 0) bitwiseCalc(bitwisePos);
			else if (nanCoalescePos >= 0) NAN_COALESCE(nanCoalescePos);
			else if (lParPos >= 0 && rParPos > lParPos) {
				PARENTHESES(lParPos, rParPos);
				storeStepsInRegister = false;
			}

			previousLeft = -1;
			// Only an interior binary arithmetic reduction preserves this highest-level run.
			if (canReuseLevelRange && firstPos > lPos && firstPos < rPos && tokensList->size() == tokensNumber - 2) {
				previousLeft = lPos;
				previousRight = rPos - 2;
			}

			if (verboseMode) {
				showParsing(0, tokensList->size() - 1);
				printSystemInfo(
					StringInvariant::SPACE + StringModel::getStringResources()->DONE + StringInvariant::NEW_LINE,
					NO_EXP_STR);
			}

			if (tokensList->size() == tokensNumber) emptyLoopCounter++;
			else emptyLoopCounter = 0;

			if (emptyLoopCounter > 10) {
				registerErrorWhileCalculate(
					StringModel::getStringResources()->FATAL_ERROR_DO_NOT_KNOW_WHAT_TO_DO_WITH_THE_ENCOUNTERED_TOKEN);
				return -1;
			}
		} while (tokensList->size() > 1);

		if (!compilationDetails->containsIf)
			isFullyCompiled = true;

		return stepsRegisteredCounter;
	}

	/*
	 * Only a flat binary add/subtract plan has a predictable contiguous span
	 * of dead tokens. Qualify the full plan before executing any of it.
	 */
	bool Expression::isFlatAddSubPlan(const ListPtr<CompiledElementPtr> &plan, int firstArithmetic) {
		int size = tokensList->size();
		if (size % 2 == 0 || firstArithmetic < 0) return false;

		int argumentStep = 0;
		for (int position = 0; position < size; position += 2) {
			const TokenPtr &operand = tokensList->getRef(position);
			if (operand->tokenTypeId == Argument::TYPE_ID) {
				if (argumentStep >= firstArithmetic || operand->tokenId < 0 || operand->tokenId >= argumentsList->size())
					return false;
				const CompiledElementPtr &entry = plan->getRef(argumentStep++);
				if (entry == nullptr || entry->toCall != CompiledElement::ToCall::FREE_ARGUMENT || entry->position1 != position)
					return false;
				const ArgumentPtr &argument = argumentsList->getRef(operand->tokenId);
				const Argument &object = *argument;
				if (typeid(object) != typeid(Argument) || argument->argumentType != Argument::FREE_ARGUMENT
						|| argument->getArgumentBodyType() != Argument::BODY_RUNTIME)
					return false;
			} else if (operand->tokenTypeId != ParserSymbol::NUMBER_TYPE_ID)
				return false;

			if (position + 1 < size) {
				const TokenPtr &operation = tokensList->getRef(position + 1);
				if (operation->tokenTypeId != Operator::TYPE_ID) return false;
				const CompiledElementPtr &entry = plan->getRef(firstArithmetic + position / 2);
				if (entry == nullptr || entry->position1 != 1) return false;
				if (operation->tokenId == Operator::PLUS_ID) {
					if (entry->toCall != CompiledElement::ToCall::PLUS) return false;
				} else if (operation->tokenId != Operator::MINUS_ID || entry->toCall != CompiledElement::ToCall::MINUS)
					return false;
			}
		}
		return argumentStep == firstArithmetic;
	}

	int Expression::applyFlatAddSubPlan(const ListPtr<CompiledElementPtr> &plan, int firstArithmetic) {
		int step = 0;
		int operationPos = 1;
		TokenPtr left = nullptr;
		auto materialize = [&] {
			// Make the usual working list visible on success, cancellation and failure.
			if (operationPos > 1) {
				tokensList->setRetainedToken(0, std::move(left));
				tokensList->clearSubList(1, operationPos);
			}
		};
		try {
			for (const CompiledElementPtr &entry : *plan) {
				if (mXparser::isCalculationCancelled(activeCancelId)) break;
				if (step < firstArithmetic)
					FREE_ARGUMENT(entry->position1);
				else {
					if (step == firstArithmetic) left = tokensList->getRef(0);
					double a = left->tokenValue;
					double b = tokensList->getRef(operationPos + 1)->tokenValue;
					double result;
					if (entry->toCall == CompiledElement::ToCall::MINUS)
						result = disableRounding ? a - b : MathFunctions::minus(a, b);
					else
						result = disableRounding ? a + b : MathFunctions::plus(a, b);
					setToNumber(operationPos, result, true);
					left = tokensList->getRef(operationPos);
					operationPos += 2;
				}
				step++;
			}
		} catch (...) {
			materialize();
			throw;
		}
		materialize();
		if (step == plan->size()) return 0;
		registerErrorWhileCalculate(StringModel::getStringResources()->CANCEL_REQUEST_FINISHING);
		return -1;
	}

	int Expression::rejectCompiledSequence() {
		markAsNotFullyCompiled();
		registerErrorWhileCalculate(StringModel::getStringResources()->FATAL_ERROR_DO_NOT_KNOW_WHAT_TO_DO_WITH_THE_ENCOUNTERED_TOKEN);
		return -1;
	}

	API_VISIBLE int Expression::applySequenceFromCompilation(const CalcStepsRegisterPtr &calcStepsRegister,
			const StringPtr &stepDescription, EvaluationContext& context) {
		int stepsRegisteredCounter = 0;
		CalcStepRecord::StepType stepTypePrev = CalcStepRecord::StepType::Unknown;
		bool storeStepsInRegister = true;
		// Keep the iterated plan alive across user callbacks, as a Java iterator does.
		if (initialCompilationDetails == nullptr || initialCompilationDetails->compiledElements == nullptr)
			return rejectCompiledSequence();
		ListPtr<CompiledElementPtr> compiledElements = initialCompilationDetails->compiledElements;
		context.consumeWork(compiledElements->size());
		if (tokensList->size() >= 64 && calcStepsRegister == nullptr && !verboseMode && !internalClone
				&& activeCalculations == 1) {
			int firstArithmetic = compiledElements->size() - tokensList->size() / 2;
			if (isFlatAddSubPlan(compiledElements, firstArithmetic)) return applyFlatAddSubPlan(compiledElements, firstArithmetic);
		}
		for (const CompiledElementPtr &compiledElement: *compiledElements) {
			if (mXparser::isCalculationCancelled(activeCancelId)) {
				registerErrorWhileCalculate(StringModel::getStringResources()->CANCEL_REQUEST_FINISHING);
				return -1;
			}

			if (compiledElement == nullptr) return rejectCompiledSequence();
			int pos = compiledElement->position1;
			int tokenCount = tokensList->size();
			if (static_cast<unsigned int>(pos) >= static_cast<unsigned int>(tokenCount))
				return rejectCompiledSequence();
			if (compiledElement->toCall == CompiledElement::ToCall::PARENTHESES
					&& (compiledElement->position2 <= pos || compiledElement->position2 >= tokenCount))
				return rejectCompiledSequence();

			if (storeStepsInRegister && calcStepsRegister != nullptr) {
				stepsRegisteredCounter++;
				registerCalculationStepRecord(calcStepsRegister, stepsRegisteredCounter, stepDescription);
			}

			storeStepsInRegister = true;

			if (verboseMode) {
				printSystemInfo(
					StringModel::getStringResources()->PARSING + StringInvariant::SPACE +
					StringUtils::surroundBracketsAddSpace(StringUtils::toString(pos) + StringInvariant::COMMA_SPACE + StringUtils::toString(pos)),
					WITH_EXP_STR);
				showParsing(pos, pos);
			}

			switch (compiledElement->toCall) {
				case CompiledElement::ToCall::FREE_ARGUMENT:
					FREE_ARGUMENT(pos);
					storeStepsInRegister = false;
					break;
				case CompiledElement::ToCall::CONSTANT:
					CONSTANT(pos);
					storeStepsInRegister = false;
					break;
				case CompiledElement::ToCall::UNIT:
					UNIT(pos);
					storeStepsInRegister = false;
					break;
				case CompiledElement::ToCall::USER_CONSTANT:
					USER_CONSTANT(pos);
					storeStepsInRegister = false;
					break;
				case CompiledElement::ToCall::RANDOM_VARIABLE:
					RANDOM_VARIABLE(pos);
					storeStepsInRegister = false;
					break;
				case CompiledElement::ToCall::DEPENDENT_ARGUMENT:
					if (calcStepsRegister != nullptr) stepTypePrev = calcStepsRegister->stepType;
					DEPENDENT_ARGUMENT(pos, calcStepsRegister);
					if (calcStepsRegister != nullptr) calcStepsRegister->stepType = stepTypePrev;
					break;
				case CompiledElement::ToCall::calculusCalc: calculusCalc(pos);
					break;
				case CompiledElement::ToCall::IF_CONDITION: IF_CONDITION(pos);
					break;
				case CompiledElement::ToCall::IFF: IFF(pos);
					break;
				case CompiledElement::ToCall::RECURSIVE_ARGUMENT: RECURSIVE_ARGUMENT(pos);
					break;
				case CompiledElement::ToCall::variadicFunCalc: variadicFunCalc(pos);
					break;
				case CompiledElement::ToCall::f3ArgCalc: f3ArgCalc(pos);
					break;
				case CompiledElement::ToCall::f2ArgCalc: f2ArgCalc(pos);
					break;
				case CompiledElement::ToCall::f1ArgCalc: f1ArgCalc(pos);
					break;
				case CompiledElement::ToCall::USER_FUNCTION:
					if (calcStepsRegister != nullptr) stepTypePrev = calcStepsRegister->stepType;
					USER_FUNCTION(pos, calcStepsRegister);
					if (calcStepsRegister != nullptr) calcStepsRegister->stepType = stepTypePrev;
					break;
				case CompiledElement::ToCall::TETRATION: TETRATION(pos);
					break;
				case CompiledElement::ToCall::POWER: POWER(pos);
					break;
				case CompiledElement::ToCall::FACT: FACT(pos);
					break;
				case CompiledElement::ToCall::PERC: PERC(pos);
					break;
				case CompiledElement::ToCall::MODULO: MODULO(pos);
					break;
				case CompiledElement::ToCall::NEG: NEG(pos);
					break;
				case CompiledElement::ToCall::rootOperCalc: rootOperCalc(pos);
					break;
				case CompiledElement::ToCall::BITWISE_COMPL: BITWISE_COMPL(pos);
					break;
				case CompiledElement::ToCall::MULTIPLY: MULTIPLY(pos);
					break;
				case CompiledElement::ToCall::DIVIDE: DIVIDE(pos);
					break;
				case CompiledElement::ToCall::DIVIDE_QUOTIENT: DIVIDE_QUOTIENT(pos);
					break;
				case CompiledElement::ToCall::MINUS: MINUS(pos);
					break;
				case CompiledElement::ToCall::PLUS: PLUS(pos);
					break;
				case CompiledElement::ToCall::NEQ: NEQ(pos);
					break;
				case CompiledElement::ToCall::EQ: EQ(pos);
					break;
				case CompiledElement::ToCall::LT: LT(pos);
					break;
				case CompiledElement::ToCall::GT: GT(pos);
					break;
				case CompiledElement::ToCall::LEQ: LEQ(pos);
					break;
				case CompiledElement::ToCall::GEQ: GEQ(pos);
					break;
				case CompiledElement::ToCall::COMMA:
					COMMA(pos);
					storeStepsInRegister = false;
					break;
				case CompiledElement::ToCall::bolCalc: bolCalc(pos);
					break;
				case CompiledElement::ToCall::bitwiseCalc: bitwiseCalc(pos);
					break;
				case CompiledElement::ToCall::NAN_COALESCE: NAN_COALESCE(pos);
					break;
				case CompiledElement::ToCall::PARENTHESES:
					PARENTHESES(compiledElement->position1, compiledElement->position2);
					storeStepsInRegister = false;
					break;
				default: return rejectCompiledSequence();
			}

			if (verboseMode) {
				showParsing(0, tokensList->size() - 1);
				printSystemInfo(
					StringInvariant::SPACE + StringModel::getStringResources()->DONE + StringInvariant::NEW_LINE,
					NO_EXP_STR);
			}
		}

		return tokensList->size() == 1 ? stepsRegisteredCounter : rejectCompiledSequence();
	}

	API_VISIBLE double Expression::calculateInternal(const CalcStepsRegisterPtr &calcStepsRegister) {
		return calculateCoreWithCancel(calcStepsRegister, activeCancelId);
	}

	double Expression::calculateInternal(const CalcStepsRegisterPtr &calcStepsRegister, bool argumentDefinition,
			EvaluationContext& context) {
		computingTime = 0;
		bool measureTime = !skipSampleTiming || verboseMode || calcStepsRegister != nullptr;
		Long startTime = measureTime ? SystemUtils::currentTimeMillis() : 0;
		if (verboseMode) {
			printSystemInfo(StringInvariant::NEW_LINE, NO_EXP_STR);
			printSystemInfo(StringInvariant::NEW_LINE, WITH_EXP_STR);
			printSystemInfo(StringModel::getStringResources()->STARTING + StringInvariant::NEW_LINE, WITH_EXP_STR);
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
				printSystemInfo(
					StringModel::getStringResources()->PROBLEM_WITH_EXPRESSION_SYNTAX + StringInvariant::NEW_LINE,
					NO_EXP_STR);
			/*
			 * Recursive counter to aAPI_VISIBLE void Expression::infinite loops in expressions
			 * created in they way showed in below examples
			 *
			 * Argument x = new_Argument("x = 2*y");
			 * Argument y = new_Argument("y = 2*x");
			 * x->addDefinitions(y);
			 * y->addDefinitions(x);
			 *
			 * Function f = new_Function("f(x) = 2*g(x)");
			 * Function g = new_Function("g(x) = 2*f(x)");
			 * f->addDefinitions(g);
			 * g->addDefinitions(f);
			 *
			 */
			recursionCallsCounter = 0;
			return Double::NaN;
		}
		/*
		 * Building initial tokens only if this is first recursion call
		 * or we have expression clone, helps to solve problem with
		 * definitions similar to the below example
		 *
		 *
		 * Function f = new_Function("f(x) = 2*g(x)");
		 * Function g = new_Function("g(x) = 2*f(x)");
		 * f->addDefinitions(g);
		 * g->addDefinitions(f);
		 */
		if (recursionCallsCounter == 0 || internalClone)
			copyInitialTokens();
		/*
		 * if nothing to calculate return Double::NaN
		 */
		if (tokensList->isEmpty()) {
			registerErrorWhileCalculate(StringModel::getStringResources()->EXPRESSION_DOES_NOT_CONTAIN_ANY_TOKENS);
			if (verboseMode)
				printSystemInfo(
					StringModel::getStringResources()->EXPRESSION_DOES_NOT_CONTAIN_ANY_TOKENS + StringInvariant::NEW_LINE,
					NO_EXP_STR);
			recursionCallsCounter = 0;
			return Double::NaN;
		}
		/*
		 * Incrementing recursive counter to aAPI_VISIBLE void Expression::infinite loops in expressions
		 * created in they way showed in below examples
		 *
		 * Argument x = new_Argument("x = 2*y");
		 * Argument y = new_Argument("y = 2*x");
		 * x->addDefinitions(y);
		 * y->addDefinitions(x);
		 *
		 * Function f = new_Function("f(x) = 2*g(x)");
		 * Function g = new_Function("g(x) = 2*f(x)");
		 * f->addDefinitions(g);
		 * g->addDefinitions(f);
		 *
		 */
		if (recursionCallsCounter == LOCAL_RECURSION_REJECTED || recursionCallsCounter >= mXparser::MAX_RECURSION_CALLS) {
			if (verboseMode)
				printSystemInfo(
					StringModel::getStringResources()->RECURSION_CALLS_COUNTER_EXCEEDED + StringInvariant::NEW_LINE,
					NO_EXP_STR);
			registerErrorWhileCalculate(StringModel::getStringResources()->RECURSION_CALLS_COUNTER_EXCEEDED);
			rejectLocalRecursion(context);
			return Double::NaN;
		}
		recursionCallsCounter++;

		if (verboseMode)
			printSystemInfo(StringModel::getStringResources()->STARTING_CALCULATION_LOOP + StringInvariant::NEW_LINE,
			                WITH_EXP_STR);

		CalcStepsRegister::stepNumberGroupIncrease(calcStepsRegister, THIS(Expression));
		StringPtr stepDescription = StringInvariant::EMPTY;
		if (calcStepsRegister != nullptr)
			stepDescription = makeStepDescription();

		if (verboseMode)
			printSystemInfo(
				StringModel::getStringResources()->FULLY_COMPILED + StringInvariant::SPACE_EQUAL_SPACE +
				StringUtils::toString(isFullyCompiled) + StringInvariant::NEW_LINE, WITH_EXP_STR);

		int stepsRegisteredCounter;
		if (isFullyCompiled) {
			stepsRegisteredCounter = applySequenceFromCompilation(calcStepsRegister, stepDescription, context);
		} else {
			stepsRegisteredCounter = calculateFirstAndFullyCompile(calcStepsRegister, stepDescription, context);
		}
		if (stepsRegisteredCounter < 0) {
			if (recursionCallsCounter != LOCAL_RECURSION_REJECTED)
				recursionCallsCounter--;
			return Double::NaN;
		}

		if (verboseMode) {
			printSystemInfo(
				StringModel::getStringResources()->CALCULATED_VALUE + StringInvariant::COLON_SPACE +
				StringUtils::toString(tokensList->getRef(0)->tokenValue) + StringInvariant::NEW_LINE, WITH_EXP_STR);
			printSystemInfo(StringModel::getStringResources()->EXITING + StringInvariant::NEW_LINE, WITH_EXP_STR);
			printSystemInfo(StringInvariant::NEW_LINE, NO_EXP_STR);
		}

		if (measureTime) {
			Long endTime = SystemUtils::currentTimeMillis();
			computingTime = CAST_DOUBLE(endTime - startTime) / 1000.0;
		}
		if (recursionCallsCounter != LOCAL_RECURSION_REJECTED)
			recursionCallsCounter--;

		double result = tokensList->getRef(0)->tokenValue;
		if (!disableRounding) result = ExpressionUtils::roundResult(result, activeCancelId);

		if (calcStepsRegister != nullptr) {
			stepsRegisteredCounter++;
			registerCalculationStepRecord(calcStepsRegister, stepsRegisteredCounter, stepDescription, result);
		}

		return result;
	}

	API_VISIBLE void Expression::registerCompiledElement(CompiledElement::ToCall toCall, int position) {
		if (initialCompilationDetails == nullptr)
			throw std::runtime_error("Initial compilation details must not be null");
		if (initialCompilationDetails->containsIf) return;
		CompiledElementPtr compiledElement = new_CompiledElement();
		compiledElement->toCall = toCall;
		compiledElement->position1 = position;
		initialCompilationDetails->compiledElements->add(compiledElement);
	}

	API_VISIBLE void Expression::registerCompiledElement(CompiledElement::ToCall toCall, int position1, int position2) {
		if (initialCompilationDetails == nullptr)
			throw std::runtime_error("Initial compilation details must not be null");
		if (initialCompilationDetails->containsIf) return;
		CompiledElementPtr compiledElement = new_CompiledElement();
		compiledElement->toCall = toCall;
		compiledElement->position1 = position1;
		compiledElement->position2 = position2;
		initialCompilationDetails->compiledElements->add(compiledElement);
	}

	/**
	 * \brief Calculates unary function
	 * \param pos    token position
	 */
	API_VISIBLE void Expression::f1ArgCalc(int pos) {
		if (!isFullyCompiled) registerCompiledElement(CompiledElement::ToCall::f1ArgCalc, pos);
		switch (tokensList->getRef(pos)->tokenId) {
			case Function1Arg::SIN_ID: SIN(pos);
				break;
			case Function1Arg::COS_ID: COS(pos);
				break;
			case Function1Arg::TAN_ID: TAN(pos);
				break;
			case Function1Arg::CTAN_ID: CTAN(pos);
				break;
			case Function1Arg::SEC_ID: SEC(pos);
				break;
			case Function1Arg::COSEC_ID: COSEC(pos);
				break;
			case Function1Arg::ASIN_ID: ASIN(pos);
				break;
			case Function1Arg::ACOS_ID: ACOS(pos);
				break;
			case Function1Arg::ATAN_ID: ATAN(pos);
				break;
			case Function1Arg::ACTAN_ID: ACTAN(pos);
				break;
			case Function1Arg::LN_ID: LN(pos);
				break;
			case Function1Arg::LOG2_ID: LOG2(pos);
				break;
			case Function1Arg::LOG10_ID: LOG10(pos);
				break;
			case Function1Arg::RAD_ID: RAD(pos);
				break;
			case Function1Arg::EXP_ID: EXP(pos);
				break;
			case Function1Arg::SQRT_ID: SQRT(pos);
				break;
			case Function1Arg::SINH_ID: SINH(pos);
				break;
			case Function1Arg::COSH_ID: COSH(pos);
				break;
			case Function1Arg::TANH_ID: TANH(pos);
				break;
			case Function1Arg::COTH_ID: COTH(pos);
				break;
			case Function1Arg::SECH_ID: SECH(pos);
				break;
			case Function1Arg::CSCH_ID: CSCH(pos);
				break;
			case Function1Arg::DEG_ID: DEG(pos);
				break;
			case Function1Arg::ABS_ID: ABS(pos);
				break;
			case Function1Arg::SGN_ID: SGN(pos);
				break;
			case Function1Arg::FLOOR_ID: FLOOR(pos);
				break;
			case Function1Arg::CEIL_ID: CEIL(pos);
				break;
			case Function1Arg::NOT_ID: NOT(pos);
				break;
			case Function1Arg::ARSINH_ID: ARSINH(pos);
				break;
			case Function1Arg::ARCOSH_ID: ARCOSH(pos);
				break;
			case Function1Arg::ARTANH_ID: ARTANH(pos);
				break;
			case Function1Arg::ARCOTH_ID: ARCOTH(pos);
				break;
			case Function1Arg::ARSECH_ID: ARSECH(pos);
				break;
			case Function1Arg::ARCSCH_ID: ARCSCH(pos);
				break;
			case Function1Arg::SA_ID: SA(pos);
				break;
			case Function1Arg::SINC_ID: SINC(pos);
				break;
			case Function1Arg::BELL_NUMBER_ID: BELL_NUMBER(pos);
				break;
			case Function1Arg::LUCAS_NUMBER_ID: LUCAS_NUMBER(pos);
				break;
			case Function1Arg::FIBONACCI_NUMBER_ID: FIBONACCI_NUMBER(pos);
				break;
			case Function1Arg::CATALAN_NUMBER_ID: CATALAN_NUMBER(pos);
				break;
			case Function1Arg::HARMONIC_NUMBER_ID: HARMONIC_NUMBER(pos);
				break;
			case Function1Arg::IS_PRIME_ID: IS_PRIME(pos);
				break;
			case Function1Arg::PRIME_COUNT_ID: PRIME_COUNT(pos);
				break;
			case Function1Arg::EXP_INT_ID: EXP_INT(pos);
				break;
			case Function1Arg::LOG_INT_ID: LOG_INT(pos);
				break;
			case Function1Arg::OFF_LOG_INT_ID: OFF_LOG_INT(pos);
				break;
			case Function1Arg::GAUSS_ERF_ID: GAUSS_ERF(pos);
				break;
			case Function1Arg::GAUSS_ERFC_ID: GAUSS_ERFC(pos);
				break;
			case Function1Arg::GAUSS_ERF_INV_ID: GAUSS_ERF_INV(pos);
				break;
			case Function1Arg::GAUSS_ERFC_INV_ID: GAUSS_ERFC_INV(pos);
				break;
			case Function1Arg::ULP_ID: ULP(pos);
				break;
			case Function1Arg::ISNAN_ID: ISNAN(pos);
				break;
			case Function1Arg::NDIG10_ID: NDIG10(pos);
				break;
			case Function1Arg::NFACT_ID: NFACT(pos);
				break;
			case Function1Arg::ARCSEC_ID: ARCSEC(pos);
				break;
			case Function1Arg::ARCCSC_ID: ARCCSC(pos);
				break;
			case Function1Arg::GAMMA_ID: GAMMA(pos);
				break;
			case Function1Arg::LAMBERT_W0_ID: LAMBERT_W0(pos);
				break;
			case Function1Arg::LAMBERT_W1_ID: LAMBERT_W1(pos);
				break;
			case Function1Arg::SGN_GAMMA_ID: SGN_GAMMA(pos);
				break;
			case Function1Arg::LOG_GAMMA_ID: LOG_GAMMA(pos);
				break;
			case Function1Arg::DI_GAMMA_ID: DI_GAMMA(pos);
				break;
			case Function1Arg::PARAM_ID: UDF_PARAM(pos);
				break;
			case Function1Arg::RND_STUDENT_T_ID: RND_STUDENT_T(pos);
				break;
			case Function1Arg::RND_CHI2_ID: RND_CHI2(pos);
				break;
			default:
				break;
		}
	}

	/**
	 * \brief Calculates binary function
	 * \param pos   Token position
	 */
	API_VISIBLE void Expression::f2ArgCalc(int pos) {
		if (!isFullyCompiled) registerCompiledElement(CompiledElement::ToCall::f2ArgCalc, pos);
		switch (tokensList->getRef(pos)->tokenId) {
			case Function2Arg::ATAN2_ID: ATAN2(pos); break;
			case Function2Arg::LOG_ID: LOG(pos);
				break;
			case Function2Arg::MOD_ID: MOD(pos);
				break;
			case Function2Arg::BINOM_COEFF_ID: BINOM_COEFF(pos);
				break;
			case Function2Arg::BERNOULLI_NUMBER_ID: BERNOULLI_NUMBER(pos);
				break;
			case Function2Arg::STIRLING1_NUMBER_ID: STIRLING1_NUMBER(pos);
				break;
			case Function2Arg::STIRLING2_NUMBER_ID: STIRLING2_NUMBER(pos);
				break;
			case Function2Arg::WORPITZKY_NUMBER_ID: WORPITZKY_NUMBER(pos);
				break;
			case Function2Arg::EULER_NUMBER_ID: EULER_NUMBER(pos);
				break;
			case Function2Arg::KRONECKER_DELTA_ID: KRONECKER_DELTA(pos);
				break;
			case Function2Arg::EULER_POLYNOMIAL_ID: EULER_POLYNOMIAL(pos);
				break;
			case Function2Arg::HARMONIC_NUMBER_ID: HARMONIC2_NUMBER(pos);
				break;
			case Function2Arg::RND_UNIFORM_CONT_ID: RND_VAR_UNIFORM_CONT(pos);
				break;
			case Function2Arg::RND_UNIFORM_DISCR_ID: RND_VAR_UNIFORM_DISCR(pos);
				break;
			case Function2Arg::ROUND_ID: ROUND(pos);
				break;
			case Function2Arg::RND_NORMAL_ID: RND_NORMAL(pos);
				break;
			case Function2Arg::NDIG_ID: NDIG(pos);
				break;
			case Function2Arg::DIGIT10_ID: DIGIT10(pos);
				break;
			case Function2Arg::FACTVAL_ID: FACTVAL(pos);
				break;
			case Function2Arg::FACTEXP_ID: FACTEXP(pos);
				break;
			case Function2Arg::ROOT_ID: ROOT(pos);
				break;
			case Function2Arg::INC_GAMMA_LOWER_ID: INC_GAMMA_LOWER(pos);
				break;
			case Function2Arg::INC_GAMMA_UPPER_ID: INC_GAMMA_UPPER(pos);
				break;
			case Function2Arg::REG_GAMMA_LOWER_ID: REG_GAMMA_LOWER(pos);
				break;
			case Function2Arg::REG_GAMMA_UPPER_ID: REG_GAMMA_UPPER(pos);
				break;
			case Function2Arg::PERMUTATIONS_ID: PERMUTATIONS(pos);
				break;
			case Function2Arg::BETA_ID: BETA(pos);
				break;
			case Function2Arg::LOG_BETA_ID: LOG_BETA(pos);
				break;
			case Function2Arg::PDF_STUDENT_T_ID: PDF_STUDENT_T(pos);
				break;
			case Function2Arg::CDF_STUDENT_T_ID: CDF_STUDENT_T(pos);
				break;
			case Function2Arg::QNT_STUDENT_T_ID: QNT_STUDENT_T(pos);
				break;
			case Function2Arg::PDF_CHI2_ID: PDF_CHI2(pos);
				break;
			case Function2Arg::CDF_CHI2_ID: CDF_CHI2(pos);
				break;
			case Function2Arg::QNT_CHI2_ID: QNT_CHI2(pos);
				break;
			case Function2Arg::RND_F_SNEDECOR_ID: RND_F_SNEDECOR(pos);
				break;
			default:
				break;
		}
	}

	/**
	 * \brief Calculates function with 3 arguments
	 * \param pos   Token position
	 */
	API_VISIBLE void Expression::f3ArgCalc(int pos) {
		if (!isFullyCompiled) registerCompiledElement(CompiledElement::ToCall::f3ArgCalc, pos);
		switch (tokensList->getRef(pos)->tokenId) {
			case Function3Arg::IF_ID: IF(pos);
				break;
			case Function3Arg::CHI_ID: CHI(pos);
				break;
			case Function3Arg::CHI_LR_ID: CHI_LR(pos);
				break;
			case Function3Arg::CHI_L_ID: CHI_L(pos);
				break;
			case Function3Arg::CHI_R_ID: CHI_R(pos);
				break;
			case Function3Arg::PDF_UNIFORM_CONT_ID: PDF_UNIFORM_CONT(pos);
				break;
			case Function3Arg::CDF_UNIFORM_CONT_ID: CDF_UNIFORM_CONT(pos);
				break;
			case Function3Arg::QNT_UNIFORM_CONT_ID: QNT_UNIFORM_CONT(pos);
				break;
			case Function3Arg::PDF_NORMAL_ID: PDF_NORMAL(pos);
				break;
			case Function3Arg::CDF_NORMAL_ID: CDF_NORMAL(pos);
				break;
			case Function3Arg::QNT_NORMAL_ID: QNT_NORMAL(pos);
				break;
			case Function3Arg::DIGIT_ID: DIGIT(pos);
				break;
			case Function3Arg::INC_BETA_ID: INC_BETA(pos);
				break;
			case Function3Arg::REG_BETA_ID: REG_BETA(pos);
				break;
			case Function3Arg::PDF_F_SNEDECOR_ID: PDF_F_SNEDECOR(pos);
				break;
			case Function3Arg::CDF_F_SNEDECOR_ID: CDF_F_SNEDECOR(pos);
				break;
			case Function3Arg::QNT_F_SNEDECOR_ID: QNT_F_SNEDECOR(pos);
				break;
			default:
				break;
		}
	}

	/**
	 * \brief Calculates Variadic function
	 * \param pos   Token position
	 */
	API_VISIBLE void Expression::variadicFunCalc(int pos) {
		if (!isFullyCompiled) registerCompiledElement(CompiledElement::ToCall::variadicFunCalc, pos);
		switch (tokensList->getRef(pos)->tokenId) {
			case FunctionVariadic::IFF_ID: IFF(pos);
				break;
			case FunctionVariadic::MIN_ID: MIN_VARIADIC(pos);
				break;
			case FunctionVariadic::MAX_ID: MAX_VARIADIC(pos);
				break;
			case FunctionVariadic::SUM_ID: SUM_VARIADIC(pos);
				break;
			case FunctionVariadic::PROD_ID: PROD_VARIADIC(pos);
				break;
			case FunctionVariadic::AVG_ID: AVG_VARIADIC(pos);
				break;
			case FunctionVariadic::VAR_ID: VAR_VARIADIC(pos);
				break;
			case FunctionVariadic::STD_ID: STD_VARIADIC(pos);
				break;
			case FunctionVariadic::CONT_FRAC_ID: CONTINUED_FRACTION(pos);
				break;
			case FunctionVariadic::CONT_POL_ID: CONTINUED_POLYNOMIAL(pos);
				break;
			case FunctionVariadic::GCD_ID: GCD(pos);
				break;
			case FunctionVariadic::LCM_ID: LCM(pos);
				break;
			case FunctionVariadic::RND_LIST_ID: RND_LIST(pos);
				break;
			case FunctionVariadic::COALESCE_ID: COALESCE(pos);
				break;
			case FunctionVariadic::OR_ID: OR_VARIADIC(pos);
				break;
			case FunctionVariadic::AND_ID: AND_VARIADIC(pos);
				break;
			case FunctionVariadic::XOR_ID: XOR_VARIADIC(pos);
				break;
			case FunctionVariadic::ARGMIN_ID: ARGMIN_VARIADIC(pos);
				break;
			case FunctionVariadic::ARGMAX_ID: ARGMAX_VARIADIC(pos);
				break;
			case FunctionVariadic::MEDIAN_ID: MEDIAN_VARIADIC(pos);
				break;
			case FunctionVariadic::MODE_ID: MODE_VARIADIC(pos);
				break;
			case FunctionVariadic::BASE_ID: BASE_VARIADIC(pos);
				break;
			case FunctionVariadic::NDIST_ID: NDIST_VARIADIC(pos);
				break;
			default:
				break;
		}
	}

	/**
	 * \brief Calculates calculus operators
	 * \param pos
	 */
	API_VISIBLE void Expression::calculusCalc(int pos) {
		if (!isFullyCompiled) registerCompiledElement(CompiledElement::ToCall::calculusCalc, pos);
		switch (tokensList->getRef(pos)->tokenId) {
			case CalculusOperator::SUM_ID: SUM(pos);
				break;
			case CalculusOperator::PROD_ID: PROD(pos);
				break;
			case CalculusOperator::MIN_ID: MINIMUM(pos);
				break;
			case CalculusOperator::MAX_ID: MAXIMUM(pos);
				break;
			case CalculusOperator::AVG_ID: AVG(pos);
				break;
			case CalculusOperator::VAR_ID: VAR(pos);
				break;
			case CalculusOperator::STD_ID: STD(pos);
				break;
			case CalculusOperator::INT_ID: INTEGRAL(pos);
				break;
			case CalculusOperator::SOLVE_ID: SOLVE(pos);
				break;
			case CalculusOperator::DER_ID: DERIVATIVE(pos, Calculus::GENERAL_DERIVATIVE);
				break;
			case CalculusOperator::DER_LEFT_ID: DERIVATIVE(pos, Calculus::LEFT_DERIVATIVE);
				break;
			case CalculusOperator::DER_RIGHT_ID: DERIVATIVE(pos, Calculus::RIGHT_DERIVATIVE);
				break;
			case CalculusOperator::DERN_ID: DERIVATIVE_NTH(pos, Calculus::GENERAL_DERIVATIVE);
				break;
			case CalculusOperator::FORW_DIFF_ID: FORWARD_DIFFERENCE(pos);
				break;
			case CalculusOperator::BACKW_DIFF_ID: BACKWARD_DIFFERENCE(pos);
				break;
			default:
				break;
		}
	}

	/**
	 * \brief Unicode root operators
	 * \param pos
	 */
	API_VISIBLE void Expression::rootOperCalc(int pos) {
		if (!isFullyCompiled) registerCompiledElement(CompiledElement::ToCall::rootOperCalc, pos);
		switch (tokensList->getRef(pos)->tokenId) {
			case Operator::SQUARE_ROOT_ID: SQUARE_ROOT_OPERATOR(pos);
				break;
			case Operator::CUBE_ROOT_ID: CUBE_ROOT_OPERATOR(pos);
				break;
			case Operator::FOURTH_ROOT_ID: FOURTH_ROOT_OPERATOR(pos);
				break;
			default:
				break;
		}
	}

	/**
	 * \brief Calculates bool operators
	 * \param pos
	 */
	API_VISIBLE void Expression::bolCalc(int pos) {
		if (!isFullyCompiled) registerCompiledElement(CompiledElement::ToCall::bolCalc, pos);
		switch (tokensList->getRef(pos)->tokenId) {
			case BooleanOperator::AND_ID: AND(pos);
				break;
			case BooleanOperator::CIMP_ID: CIMP(pos);
				break;
			case BooleanOperator::CNIMP_ID: CNIMP(pos);
				break;
			case BooleanOperator::EQV_ID: EQV(pos);
				break;
			case BooleanOperator::IMP_ID: IMP(pos);
				break;
			case BooleanOperator::NAND_ID: NAND(pos);
				break;
			case BooleanOperator::NIMP_ID: NIMP(pos);
				break;
			case BooleanOperator::NOR_ID: NOR(pos);
				break;
			case BooleanOperator::OR_ID: OR(pos);
				break;
			case BooleanOperator::XOR_ID: XOR(pos);
				break;
			default:
				break;
		}
	}

	/**
	 * \brief Calculates Bitwise operators
	 * \param pos
	 */
	API_VISIBLE void Expression::bitwiseCalc(int pos) {
		if (!isFullyCompiled) registerCompiledElement(CompiledElement::ToCall::bitwiseCalc, pos);
		switch (tokensList->getRef(pos)->tokenId) {
			case BitwiseOperator::AND_ID: BITWISE_AND(pos);
				break;
			case BitwiseOperator::OR_ID: BITWISE_OR(pos);
				break;
			case BitwiseOperator::XOR_ID: BITWISE_XOR(pos);
				break;
			case BitwiseOperator::NAND_ID: BITWISE_NAND(pos);
				break;
			case BitwiseOperator::NOR_ID: BITWISE_NOR(pos);
				break;
			case BitwiseOperator::XNOR_ID: BITWISE_XNOR(pos);
				break;
			case BitwiseOperator::LEFT_SHIFT_ID: BITWISE_LEFT_SHIFT(pos);
				break;
			case BitwiseOperator::RIGHT_SHIFT_ID: BITWISE_RIGHT_SHIFT(pos);
				break;
			default:
				break;
		}
	}

	/*=================================================
	 *
	 * Parser methods
	 *
	 *=================================================
	 */
	/**
	 * \brief Creates parser keywords list
	 */
	API_VISIBLE void Expression::initParserKeyWords() {
		initParserKeyWords(mXparser::getBuiltinTokensConfig(), false);
	}

	KeyWordPtr Expression::initParserKeyWords(const BuiltinTokensConfigPtr &builtinTokens, bool forTokenization) {
		keyWordsList = new_List<KeyWordPtr>();
		ExpressionUtils::addParserKeyWords(parserKeyWordsOnly, UDFExpression, unicodeKeyWordsEnabled, keyWordsList);
		// The cached vocabulary places the localized number help entry immediately before the blank.
		// The decimal scanner uses its token metadata, but the name must not participate in keyword matching.
		KeyWordPtr numberKeyword;
		if (forTokenization) {
			int numberIndex = keyWordsList->size() - 2;
			numberKeyword = keyWordsList->getRef(numberIndex);
			keyWordsList->remove(numberIndex);
		}
		modifyParserKeyWords(builtinTokens);
		validateParserKeyWords(builtinTokens);
		addUserDefinedKeyWords();
		return numberKeyword;
	}

	namespace {
		struct ArgumentLiteralKeywords {
			std::vector<String> names;
			int numberIndex = -1;

			static std::optional<ArgumentLiteralKeywords> capture(const ListPtr<KeyWordPtr> &keywords) {
				ArgumentLiteralKeywords result;
				result.names.reserve(keywords->size());
				std::unordered_set<String> distinct;
				for (int i = 0; i < keywords->size(); i++) {
					const KeyWordPtr &keyword = keywords->getRef(i);
					if (!keyword || !keyword->wordString || !distinct.insert(*keyword->wordString).second)
						return std::nullopt;
					// StringPtr contents are publicly mutable, so retain a value snapshot.
					result.names.push_back(*keyword->wordString);
					if (keyword->wordTypeId == ParserSymbol::NUMBER_TYPE_ID) {
						if (result.numberIndex >= 0 || keyword->wordId != ParserSymbol::NUMBER_ID) return std::nullopt;
						result.numberIndex = i;
					}
				}
				if (result.numberIndex < 0) return std::nullopt;
				return result;
			}

			bool matches(const ListPtr<KeyWordPtr> &keywords) const {
				if (keywords->size() != static_cast<int>(names.size())) return false;
				for (int i = 0; i < keywords->size(); i++) {
					const KeyWordPtr &keyword = keywords->getRef(i);
					if (!keyword || !keyword->wordString || *keyword->wordString != names[i]) return false;
					if ((keyword->wordTypeId == ParserSymbol::NUMBER_TYPE_ID) != (i == numberIndex)) return false;
				}
				return keywords->getRef(numberIndex)->wordId == ParserSymbol::NUMBER_ID;
			}
		};

		struct ArgumentLiteralKeywordsCache {
			ArgumentLiteralKeywords snapshot;
			std::atomic<bool> ready{false};
			std::atomic_flag claimed = ATOMIC_FLAG_INIT;
		};
	}

	// This check is only used on a freshly constructed argument body without definitions.
	API_VISIBLE bool Expression::tryPrepareIntegerArgumentDefinition() {
		const size_t length = expressionString->size();
		if (length == 0 || length > 9) return false;
		int value = 0;
		for (size_t i = 0; i < length; i++) {
			int digit = (*expressionString)[i] - '0';
			if (digit < 0 || digit > 9) return false;
			value = 10 * value + digit;
		}
		const BuiltinTokensConfigPtr builtinTokens = mXparser::getBuiltinTokensConfig();
		if (!unicodeKeyWordsEnabled || builtinTokens->overrideBuiltinTokens || builtinTokens->hasTokenChanges()) return false;
		// Preserve the native numeric parser's public locale override.
		const auto &locale = SystemUtils::classicLocale;
		if (!locale || *locale != std::locale::classic()) return false;

		const ListPtr<KeyWordPtr> keywords = ExpressionUtils::getBaseKeyWordsList(false, false, unicodeKeyWordsEnabled);
		static ArgumentLiteralKeywordsCache cache;
		if (!cache.ready.load(std::memory_order_acquire)) {
			auto snapshot = ArgumentLiteralKeywords::capture(keywords);
			if (!snapshot) return false;
			if (!cache.claimed.test_and_set(std::memory_order_relaxed)) {
				cache.snapshot = std::move(*snapshot);
				cache.ready.store(true, std::memory_order_release);
			}
		} else if (!cache.snapshot.matches(keywords)) return false;

		// A standalone ASCII integer needs only the standard number token and a distinct vocabulary.
		const StringPtr recursionInfoLevel = ExpressionUtils::createExpressionDescription(description, expressionString);
		optionsChangesetNumber = builtinTokens->optionsChangesetNumber;
		registerPartialSyntaxStartingSyntaxCheck(recursionInfoLevel);
		expressionStringCleaned = S(*expressionString);
		initialTokens = new_List<TokenPtr>(1);
		TokenPtr token = Token::makeNumberToken();
		token->tokenStr = S(*expressionStringCleaned);
		token->keyWord = ParserSymbol::NUMBER_STR;
		token->tokenValue = value;
		initialTokens->add(token);
		ExpressionUtils::evaluateTokensLevels(initialTokens);
		registerFinalSyntax(recursionInfoLevel, NO_SYNTAX_ERRORS);
		return true;
	}

	API_VISIBLE void Expression::modifyParserKeyWords(const BuiltinTokensConfigPtr &builtinTokens) {
		bool toRemove = !builtinTokens->tokensToRemove->isEmpty();
		bool toModify = !builtinTokens->tokensToModify->isEmpty();

		if (!toRemove && !toModify)
			return;

		ListPtr<KeyWordPtr> keyWordsToRemove = new_List<KeyWordPtr>();
		for (int i = 0; i < keyWordsList->size(); i++) {
			const KeyWordPtr& kw = keyWordsList->getRef(i);

			if (kw->wordTypeId == Function1Arg::TYPE_ID ||
			    kw->wordTypeId == Function2Arg::TYPE_ID ||
			    kw->wordTypeId == Function3Arg::TYPE_ID ||
			    kw->wordTypeId == FunctionVariadic::TYPE_ID ||
			    kw->wordTypeId == CalculusOperator::TYPE_ID ||
			    kw->wordTypeId == ConstantValue::TYPE_ID ||
			    kw->wordTypeId == RandomVariable::TYPE_ID ||
			    kw->wordTypeId == Unit::TYPE_ID) {
				if (toRemove)
					if (builtinTokens->containsRemovedToken(kw->wordString))
						keyWordsToRemove->add(kw);

				StringPtr wordString;
				StringPtr wordDescription;
				StringPtr wordSyntax;
				if (toModify) {
					for (const TokenModificationPtr &tm : *builtinTokens->tokensToModify) {
						if (*tm->currentToken != *kw->wordString)
							continue;
						wordString = S(*tm->newToken);
						wordDescription = kw->description;
						if (tm->newTokenDescription != nullptr)
							wordDescription = S(*tm->newTokenDescription);
						wordSyntax = StringUtils::replace(kw->syntax, tm->currentToken, tm->newToken);
						KeyWordPtr newKw = new_KeyWord(wordString, wordDescription, kw->wordId, wordSyntax, kw->since,
						                               kw->wordTypeId);
						keyWordsList->set(i, newKw);
					}
				}
			}
		}

		if (toRemove && !keyWordsToRemove->isEmpty())
			for (const KeyWordPtr &kw : *keyWordsToRemove)
				keyWordsList->remove(kw);
	}

	/**
	 * \brief Final validation of keywords
	 */
	API_VISIBLE void Expression::validateParserKeyWords(const BuiltinTokensConfigPtr &builtinTokens) {
		if (!builtinTokens->overrideBuiltinTokens)
			return;

		/*
		 * Building list of user defined tokens
		 */
		ListPtr<StringPtr> userDefinedTokens = new_List<StringPtr>();
		for (int i = 0; i < argumentsList->size(); i++)
			userDefinedTokens->add(argumentsList->get(i)->getArgumentName());
		for (int i = 0; i < functionsList->size(); i++)
			userDefinedTokens->add(functionsList->get(i)->getFunctionName());
		for (const ConstantPtr &cons : *constantsList)
			userDefinedTokens->add(cons->getConstantName());
		/*
		 * If no user defined tokens then exit
		 */
		if (userDefinedTokens->isEmpty()) return;
		/*
		 * Building list of built-in tokens to remove
		 */
		ListPtr<KeyWordPtr> keyWordsToOverride = new_List<KeyWordPtr>();
		for (const KeyWordPtr &kw : *keyWordsList)
			if (userDefinedTokens->containsByPtrDeref(kw->wordString))
				keyWordsToOverride->add(kw);
		/*
		 * If nothing to remove then exit
		 */
		if (keyWordsToOverride->isEmpty()) return;
		/*
		 * Performing final override
		 */
		for (const KeyWordPtr &kw : *keyWordsToOverride)
			keyWordsList->remove(kw);
	}

	// Tokenization owns the names in neverParseForImpliedMultiplication and does
	// not mutate them. The temporary index leaves the serialized set untouched.
	struct Expression::ImpliedMultiplicationNames {
		std::array<std::wstring_view, 4> small;
		size_t size = 0;
		size_t longestName = 0;
		std::optional<std::unordered_set<std::wstring_view>> index;

		bool contains(std::wstring_view name) const {
			if (index) return index->find(name) != index->end();
			return std::find(small.begin(), small.begin() + size, name) != small.begin() + size;
		}

		void add(std::wstring_view name) {
			longestName = std::max(longestName, name.size());
			if (size < small.size()) {
				small[size++] = name;
				return;
			}
			if (!index) index.emplace(small.begin(), small.end());
			index->insert(name);
		}
	};

	/**
	 * \brief Method used in case of implied multiplication, where x2x can be understood as x2*x
	 *
	 * sum( x2x, 1, 20, 2*x2x)
	 *
	 * x2x is not known and it will be prevented from split into x2*x
	 * \param token The token
	 * \return Returns true in case calculus argument was found
	 */
	API_VISIBLE bool Expression::checkArgumentNameInCalculusOperator(const TokenPtr &token) {
		return checkArgumentNameInCalculusOperator(token, nullptr);
	}

	bool Expression::checkArgumentNameInCalculusOperator(const TokenPtr &token, ImpliedMultiplicationNames *names) {
		if (names ? names->contains(*token->tokenStr) : neverParseForImpliedMultiplication->containsByPtrDeref(token->tokenStr)) {
			initialTokens->add(token);
			return true;
		}
		int initialTokensSize = initialTokens->size();
		if (initialTokensSize < 2) return false;
		bool argumentNameFound = false;
		if (initialTokensSize >= 2) {
			const TokenPtr& tokenMinus2 = initialTokens->getRef(initialTokensSize - 2);
			if (tokenMinus2->tokenTypeId == CalculusOperator::TYPE_ID) {
				switch (tokenMinus2->tokenId) {
					case CalculusOperator::SUM_ID:
					case CalculusOperator::PROD_ID:
					case CalculusOperator::AVG_ID:
					case CalculusOperator::VAR_ID:
					case CalculusOperator::STD_ID:
					case CalculusOperator::MIN_ID:
					case CalculusOperator::MAX_ID:
						argumentNameFound = true;
						break;
					default:
						break;
				}
			}
		}

		if (initialTokensSize >= 4 && !argumentNameFound) {
			const TokenPtr& tokenMinus4 = initialTokens->getRef(initialTokensSize - 4);
			if (tokenMinus4->tokenTypeId == CalculusOperator::TYPE_ID) {
				switch (tokenMinus4->tokenId) {
					case CalculusOperator::INT_ID:
					case CalculusOperator::DER_ID:
					case CalculusOperator::DER_LEFT_ID:
					case CalculusOperator::DER_RIGHT_ID:
					case CalculusOperator::DERN_ID:
					case CalculusOperator::FORW_DIFF_ID:
					case CalculusOperator::BACKW_DIFF_ID:
					case CalculusOperator::SOLVE_ID:
						argumentNameFound = true;
						break;
					default:
						break;
				}
			}
		}

		if (argumentNameFound) {
			initialTokens->add(token);
			neverParseForImpliedMultiplication->add(token->tokenStr);
			if (names) names->add(*token->tokenStr);
		}

		return argumentNameFound;
	}

	/**
	 * \brief Check whether we have a case of '[abc]'
	 * \param token  The token
	 * \return Returns true in case token is in a form of '[abc]'
	 * otherwise returns false.
	 */
	API_VISIBLE bool Expression::checkSpecialConstantName(const TokenPtr &token) {
		int tokenStrLenght = CAST_INT(token->tokenStr->length());
		if (tokenStrLenght < 2) return false;
		if (token->tokenStr->at(0) != UTF('[')) return false;
		if (token->tokenStr->at(tokenStrLenght - 1) != UTF(']')) return false;
		initialTokensAdd(token);
		return true;
	}

	/**
	 * \brief Checks whether unknown token represents number literal
	 * provided in different numeral base system, where
	 * base is between 1 and 36.
	 * \param token   The token not know to the parser
	 */
	API_VISIBLE bool Expression::checkOtherNumberBases(const TokenPtr &token) {
		int dotPos = 0;
		int tokenStrLength = CAST_INT(token->tokenStr->length());
		/* find dot position */
		if (tokenStrLength >= 2) {
			if (token->tokenStr->at(1) == UTF('.'))
				dotPos = 1;
		}
		if (dotPos == 0 && tokenStrLength >= 3) {
			if (token->tokenStr->at(2) == UTF('.'))
				dotPos = 2;
		}
		if (dotPos == 0 && tokenStrLength >= 4) {
			if (token->tokenStr->at(3) == UTF('.'))
				dotPos = 3;
		}
		if (dotPos == 0) return false;
		/* check if there is base indicator */
		StringPtr baseInd = StringUtils::toLowerCase(S(token->tokenStr->substr(0, dotPos)));
		StringPtr numberLiteral = StringInvariant::EMPTY;
		if (tokenStrLength > dotPos + 1) numberLiteral = S(token->tokenStr->substr(dotPos + 1));
		int numeralSystemBase = ExpressionUtils::getNumeralSystemBaseFromBaseInd(baseInd);
		/* if base was found, perform conversion */
		if (numeralSystemBase > 0 && numeralSystemBase <= 36) {
			double tokenValue = NumberTheory::convOthBase2DecimalWithCancel(numberLiteral, numeralSystemBase, activeCancelId);
			if (Double::isNaN(tokenValue))
				return false;
			token->tokenTypeId = ParserSymbol::NUMBER_TYPE_ID;
			token->tokenId = ParserSymbol::NUMBER_ID;
			token->tokenValue = tokenValue;
			initialTokensAdd(token);
			return true;
		}
		return false;
	}

	/**
	 * \brief Adds fraction token to the tokens list
	 * \param token The token
	 */
	API_VISIBLE void Expression::addFractionToken(const TokenPtr &token) {
		int underscore1stPos = CAST_INT(token->tokenStr->find(UTF('_')));
		int underscore2ndPos = CAST_INT(token->tokenStr->find(UTF('_'), underscore1stPos + 1));
		bool mixedFraction = underscore2ndPos > 0;
		double fractionValue;
		if (mixedFraction) {
			StringPtr wholeStr = S(token->tokenStr->substr(0, underscore1stPos));
			StringPtr numeratorStr = S(
				token->tokenStr->substr(underscore1stPos + 1, underscore2ndPos - (underscore1stPos + 1)));
			StringPtr denominatorStr = S(token->tokenStr->substr(underscore2ndPos + 1));
			double whole = Double::parseDouble(wholeStr);
			double numerator = Double::parseDouble(numeratorStr);
			double denominator = Double::parseDouble(denominatorStr);
			if (denominator == 0) {
				fractionValue = Double::NaN;
			} else {
				fractionValue = whole + numerator / denominator;
			}
		} else {
			StringPtr numeratorStr = S(token->tokenStr->substr(0, underscore1stPos));
			StringPtr denominatorStr = S(token->tokenStr->substr(underscore1stPos + 1));
			double numerator = Double::parseDouble(numeratorStr);
			double denominator = Double::parseDouble(denominatorStr);
			if (denominator == 0)
				fractionValue = Double::NaN;
			else {
				fractionValue = numerator / denominator;
			}
		}
		token->tokenTypeId = ParserSymbol::NUMBER_TYPE_ID;
		token->tokenId = ParserSymbol::NUMBER_ID;
		token->tokenValue = fractionValue;
		initialTokensAdd(token);
	}

	/**
	 * \brief Checks whether unknown token represents fraction
	 * provided as fraction or mixed fraction
	 * \param token   The token not know to the parser
	 */
	API_VISIBLE bool Expression::checkFraction(const TokenPtr &token) {
		if (token->tokenStr->length() < 3) return false;
		if (findFractionLiteralEnd(token->tokenStr, 0) != CAST_INT(token->tokenStr->length()) - 1) return false;
		addFractionToken(token);
		return true;
	}

	/**
	 * \brief Finds the longest decimal prefix without copying or rechecking prefixes.
	 * Returns its inclusive end, or -1. An unfinished fraction/exponent keeps
	 * the last complete prefix. allowTrailingDot preserves the .NET tokenizer's
	 * NumberStyles.Float spelling; regex-based callers require fractional digits.
	 */
	API_VISIBLE int Expression::findDecimalLiteralEnd(const StringPtr &str, int start, bool allowTrailingDot) {
		int length = CAST_INT(str->length());
		int pos = start;
		if (pos < length && (str->at(pos) == UTF('+') || str->at(pos) == UTF('-'))) pos++;
		int integerStart = pos;
		while (pos < length && StringUtils::is0To9Digit(str->at(pos))) pos++;
		int numEnd = pos > integerStart ? pos - 1 : -1;
		if (pos < length && str->at(pos) == UTF('.')) {
			pos++;
			int fractionStart = pos;
			while (pos < length && StringUtils::is0To9Digit(str->at(pos))) pos++;
			if (pos > fractionStart || (allowTrailingDot && numEnd >= 0)) numEnd = pos - 1;
			else return numEnd;
		}
		if (numEnd < 0) return -1;
		if (pos < length && (str->at(pos) == UTF('e') || str->at(pos) == UTF('E'))) {
			pos++;
			if (pos < length && (str->at(pos) == UTF('+') || str->at(pos) == UTF('-'))) pos++;
			int exponentStart = pos;
			while (pos < length && StringUtils::is0To9Digit(str->at(pos))) pos++;
			if (pos > exponentStart) numEnd = pos - 1;
		}
		return numEnd;
	}
	/**
	 * \brief Finds the longest INTEGER_INTEGER or INTEGER_INTEGER_INTEGER prefix.
	 */
	API_VISIBLE int Expression::findFractionLiteralEnd(const StringPtr &str, int start) {
		int length = CAST_INT(str->length());
		int pos = start;
		while (pos < length && StringUtils::is0To9Digit(str->at(pos))) pos++;
		if (pos == start) return -1;
		int numEnd = -1;
		for (int part = 0; part < 2; part++) {
			if (pos >= length || str->at(pos) != UTF('_')) break;
			pos++;
			int partStart = pos;
			while (pos < length && StringUtils::is0To9Digit(str->at(pos))) pos++;
			if (pos == partStart) break;
			numEnd = pos - 1;
		}
		return numEnd;
	}

	// Long stock other-base tokens cannot use the recursive native regex engine.
	int Expression::findOtherBaseLiteralEnd(const StringPtr &str, int start) {
		const int length = CAST_INT(str->length());
		int dot = start + 1;
		while (dot < length && dot - start <= 3 && (*str)[dot] != UTF('.')) dot++;
		if (dot == length || dot - start > 3) return -1;
		const int base = ExpressionUtils::getNumeralSystemBaseFromBaseInd(
				StringUtils::toLowerCase(S(str->substr(start, dot - start))));
		if (base == 0) return -1;
		int end = dot + 1;
		while (end < length) {
			const int digit = NumberTheory::digitIndex((*str)[end]);
			if (base == 1 ? digit != 1 : digit < 0 || digit >= base) break;
			end++;
		}
		return end > dot + 1 || base == 1 ? end - 1 : -1;
	}
	/**
	 * \brief Handles implied multiplication while adding single token to the tokens list
	 * is checking preceding token
	 * \param token The token
	 */
	API_VISIBLE void Expression::initialTokensAdd(const TokenPtr &token) {
		if (initialTokens->isEmpty()) {
			initialTokens->add(token);
			return;
		}
		/* Start: Implied Multiplication related part*/
		const TokenPtr& precedingToken = initialTokens->getRef(initialTokens->size() - 1);
		if (Token::isSpecialTokenName(token)) {
			/* Special constant case [...]
			 * Excluding: '([a]', ';[a]', ',[a]', '+[a]', ....
			 */
			if (!Token::isLeftParenthesis(precedingToken) &&
			    !Token::isBinaryOperator(precedingToken) &&
			    !Token::isParameterSeparator(precedingToken) &&
			    !Token::isUnaryLeftOperator(precedingToken)) {
				if (impliedMultiplicationMode) {
					initialTokens->add(Token::makeMultiplyToken());
					initialTokens->add(token);
					return;
				} else impliedMultiplicationError = true;
			}
		} else if (Token::isSpecialTokenName(precedingToken)) {
			if (!Token::isRightParenthesis(token) &&
			    !Token::isBinaryOperator(token) &&
			    !Token::isParameterSeparator(token) &&
			    !Token::isUnaryRightOperator(token)) {
				if (impliedMultiplicationMode) {
					initialTokens->add(Token::makeMultiplyToken());
					initialTokens->add(token);
					return;
				} else impliedMultiplicationError = true;
			}
		} else if (Token::isLeftParenthesis(token)) {
			// ')(' case
			if (Token::isRightParenthesis(precedingToken)) {
				if (impliedMultiplicationMode) {
					initialTokens->add(Token::makeMultiplyToken());
					initialTokens->add(token);
					return;
				} else impliedMultiplicationError = true;
			}
			// '2(' case
			if (Token::isNumber(precedingToken)) {
				if (impliedMultiplicationMode) {
					initialTokens->add(Token::makeMultiplyToken());
					initialTokens->add(token);
					return;
				} else impliedMultiplicationError = true;
			}
			// 'e(', 'pi(' cases
			if (Token::isIdentifier(precedingToken)) {
				if (impliedMultiplicationMode) {
					initialTokens->add(Token::makeMultiplyToken());
					initialTokens->add(token);
					return;
				} else impliedMultiplicationError = true;
			}
		} else if (Token::isRightParenthesis(precedingToken)) {
			// ')2', ')h.1212', ')1_2_3' cases
			if (Token::isNumber(token)) {
				if (impliedMultiplicationMode) {
					initialTokens->add(Token::makeMultiplyToken());
					initialTokens->add(token);
					return;
				} else impliedMultiplicationError = true;
			}
			// ')x', ')sin(x)', ')[sdf]' cases
			if (!Token::isParameterSeparator(token) &&
			    !Token::isBinaryOperator(token) &&
			    !Token::isUnaryRightOperator(token) &&
			    !Token::isRightParenthesis(token)) {
				if (impliedMultiplicationMode) {
					initialTokens->add(Token::makeMultiplyToken());
					initialTokens->add(token);
					return;
				} else impliedMultiplicationError = true;
			}
		} else if (Token::isUnicodeRootOperator(token)) {
			/* Unicode root operator */
			if (!Token::isLeftParenthesis(precedingToken) &&
			    !Token::isBinaryOperator(precedingToken) &&
			    !Token::isParameterSeparator(precedingToken) &&
			    !Token::isUnaryLeftOperator(precedingToken)) {
				if (impliedMultiplicationMode) {
					initialTokens->add(Token::makeMultiplyToken());
					initialTokens->add(token);
					return;
				} else impliedMultiplicationError = true;
			}
		} else if (!Token::isLeftParenthesis(token)
		           && !Token::isRightParenthesis(token)
		           && !Token::isBinaryOperator(token)
		           && !Token::isParameterSeparator(token)
		           && !Token::isUnaryRightOperator(token)) {
			/* Blank support: '2 x', 'n x', 'n sin(x)' */
			if (!Token::isLeftParenthesis(precedingToken) &&
			    !Token::isRightParenthesis(precedingToken) &&
			    !Token::isBinaryOperator(precedingToken) &&
			    !Token::isParameterSeparator(precedingToken) &&
			    !Token::isUnaryLeftOperator(precedingToken)) {
				if (impliedMultiplicationMode) {
					initialTokens->add(Token::makeMultiplyToken());
					initialTokens->add(token);
					return;
				} else impliedMultiplicationError = true;
			}
		}
		/* End: Implied Multiplication related part*/
		initialTokens->add(token);
	}

	/**
	 * \brief Assign found known keyword to the token
	 * \param token   The token
	 * \param keyWord  The keyword
	 */
	API_VISIBLE void Expression::assignKnownKeyword(const TokenPtr &token, const KeyWordPtr &keyWord) {
		token->tokenTypeId = keyWord->wordTypeId;
		token->tokenId = keyWord->wordId;
		if (token->tokenTypeId == Argument::TYPE_ID)
			token->tokenValue = argumentsList->get(token->tokenId)->argumentValue;
	}

	struct Expression::TokenizationKeywordIndex {
		const ArrayPtr<int> candidates;
		const ListPtr<KeyWordPtr> keywords;
		std::optional<std::unordered_map<Char, int>> unicodeHeads;

		TokenizationKeywordIndex(ArrayPtr<int> candidates, const ListPtr<KeyWordPtr> &keywords)
				: candidates(std::move(candidates)), keywords(keywords) {}

		int first(Char initial) {
			if (static_cast<unsigned int>(initial) < ASCII_KEYWORD_BUCKETS) return (*candidates)(CAST_INT(initial)) - 1;
			if (!unicodeHeads) {
				unicodeHeads.emplace();
				for (int i = keywords->size() - 1; i >= 0; i--) {
					Char c = keywords->getRef(i)->wordString->front();
					if (static_cast<unsigned int>(c) >= ASCII_KEYWORD_BUCKETS) {
						int &head = (*unicodeHeads)[c];
						(*candidates)(ASCII_KEYWORD_BUCKETS + i) = head;
						head = i + 1;
					}
				}
			}
			auto found = unicodeHeads->find(initial);
			return found != unicodeHeads->end() ? found->second - 1 : -1;
		}

		int next(int keyword) const { return (*candidates)(ASCII_KEYWORD_BUCKETS + keyword) - 1; }
	};

	/**
	 * \brief Tries to find known keyword for a given token
	 * via string matching
	 * \param tokenStr  Token string
	 * \return known keyword if match found, otherwise not matched keyword
	 */
	API_VISIBLE KeyWordPtr Expression::tryFindKnownKeyword(const StringPtr &tokenStr, TokenizationKeywordIndex *keywordIndex) {
		if (keywordIndex != nullptr && !tokenStr->empty()) {
			int kwId = keywordIndex->first(tokenStr->front());
			while (kwId >= 0) {
				const KeyWordPtr &kw = keyWordsList->getRef(kwId);
				if (*kw->wordString == *tokenStr)
					return kw;
				kwId = keywordIndex->next(kwId);
			}
		} else {
			for (const KeyWordPtr &kw : *keyWordsList) {
				if (*kw->wordString == *tokenStr)
					return kw;
			}
		}
		return new_KeyWord();
	}

	/**
	 * \brief Tries to find known keyword for a given token
	 * via string matching
	 * \param token The token
	 * \return true if keyword matched, otherwise false
	 */
	API_VISIBLE bool Expression::tryAssignKnownKeyword(const TokenPtr &token) {
		KeyWordPtr keyWord = tryFindKnownKeyword(token->tokenStr, nullptr);
		if (keyWord->wordTypeId != KeyWord::NO_DEFINITION) {
			assignKnownKeyword(token, keyWord);
			return true;
		}
		return false;
	}

	namespace {
		double parseTokenDouble(const StringPtr &text) {
			const size_t length = text->size();
			if (length == 0) return Double::parseDouble(text);
			const bool negative = (*text)[0] == '-';
			size_t i = negative || (*text)[0] == '+' ? 1 : 0;
			// Up to 15 decimal digits fit exactly in a double, including after applying a sign.
			if (i == length || length - i > 15) return Double::parseDouble(text);
			std::uint64_t integer = 0;
			for (; i < length; i++) {
				const Char digit = (*text)[i];
				if (digit < '0' || digit > '9') return Double::parseDouble(text);
				integer = integer * 10 + static_cast<unsigned int>(digit - '0');
			}
			// The public stream locale can be replaced or edited by a native caller.
			const auto &locale = SystemUtils::classicLocale;
			if (!locale || *locale != std::locale::classic()) return Double::parseDouble(text);
			const double value = static_cast<double>(integer);
			return negative ? -value : value;
		}
	}

	/**
	 * \brief Handles adding token part after single token split
	 * in the proces of parsing implied multiplication.
	 * \param tokenPart  The token part to be added to the token list
	 */
	API_VISIBLE void Expression::initialTokensAddTokenPart(const TokenPartPtr &tokenPart) {
		TokenPtr token = new_Token();
		token->tokenStr = tokenPart->str;
		switch (tokenPart->type) {
			case TokenPart::INTEGER:
			case TokenPart::DECIMAL:
				token->tokenValue = parseTokenDouble(token->tokenStr);
				token->tokenTypeId = ParserSymbol::NUMBER_TYPE_ID;
				token->tokenId = ParserSymbol::NUMBER_ID;
				initialTokensAdd(token);
				break;
			case TokenPart::FRACTION:
				addFractionToken(token);
				break;
			case TokenPart::OTHER_NUMERAL_BASE:
				checkOtherNumberBases(token);
				break;
			case TokenPart::KNOWN_KEYWORD:
				assignKnownKeyword(token, tokenPart->keyWord);
				initialTokensAdd(token);
				break;
			case TokenPart::UNKNOWN_NAME:
				initialTokensAdd(token);
				break;
			default: break;
		}
	}

	/**
	 * \brief Handles implied multiplication logic in case of a single
	 * continuous string, e.g. no brackets
	 * \param token The token
	 * \return returns true in case there was a reason to parse, otherwise returns false
	 * \param parenthesisIsOnTheRight Whether a parenthesis follows this token.
	 */
	API_VISIBLE bool Expression::checkNumberNameManyImpliedMultiplication(const TokenPtr &token, bool parenthesisIsOnTheRight, TokenizationKeywordIndex *keywordIndex) {
		return checkNumberNameManyImpliedMultiplication(token, parenthesisIsOnTheRight, keywordIndex, nullptr);
	}

	bool Expression::checkNumberNameManyImpliedMultiplication(const TokenPtr &token, bool parenthesisIsOnTheRight,
		TokenizationKeywordIndex *keywordIndex, const ImpliedMultiplicationNames *names) {
		int tokenStrLength = CAST_INT(token->tokenStr->length());
		if (tokenStrLength < 2) return false;
		int longestName = tokenStrLength;
		if (tokenStrLength >= 32 && names != nullptr && !keyWordsList->isEmpty()) {
			const KeyWordPtr &first = keyWordsList->getRef(0);
			if (first != nullptr && first->wordString != nullptr)
				longestName = CAST_INT(std::min(first->wordString->size(), static_cast<std::size_t>(tokenStrLength)));
			longestName = std::max(longestName, CAST_INT(std::min(names->longestName, static_cast<std::size_t>(tokenStrLength))));
		}
		if (tokenStrLength >= 256) {
			std::optional<EvaluationContext> standalone;
			EvaluationContext *work = EvaluationContext::numericalWork(standalone);
			if (work != nullptr && !work->tryConsumeNumericalWork(CAST_LONG(tokenStrLength) * std::min(tokenStrLength, longestName))) return false;
		}
		Char c;
		bool canStartDecimal, decimalFound;
		bool canStartOtherNumberBase, otherNumberBaseFound;
		bool canStartFraction, fractionFound;
		bool canStartKeyword, keywordFound;
		bool isDigit;
		StringPtr substr = StringInvariant::EMPTY;
		KeyWordPtr parserKeyword, kw;
		int lPos = 0;
		int rPos;
		int lastConsumedPos = -1;
		Long nextCancelCheck = 256;
		ListPtr<TokenPartPtr> tokenParts = new_List<TokenPartPtr>();
		TokenPartPtr tokenPart = nullptr;

		do {
			if (lPos >= nextCancelCheck) {
				if (mXparser::isCalculationCancelled(activeCancelId)) return false;
				nextCancelCheck = CAST_LONG(lPos) + 256;
			}
			canStartDecimal = false;
			canStartOtherNumberBase = false;

			c = token->tokenStr->at(lPos);
			isDigit = StringUtils::is0To9Digit(c);

			if (isDigit || c == UTF('.') || c == UTF('+') || c == UTF('-'))
				canStartDecimal = true;

			canStartFraction = isDigit;

			if (c == UTF('b') || c == UTF('B') || c == UTF('o') || c == UTF('O') || c == UTF('h') || c == UTF('H'))
				canStartOtherNumberBase = true;

			canStartKeyword = !canStartDecimal;

			decimalFound = false;
			otherNumberBaseFound = false;
			fractionFound = false;
			keywordFound = false;
			parserKeyword = nullptr;
			// Numeric candidates are scanned once; retain longest-match priority.
			int decimalEnd = canStartDecimal ? findDecimalLiteralEnd(token->tokenStr, lPos, false) : -1;
			int fractionEnd = canStartFraction ? findFractionLiteralEnd(token->tokenStr, lPos) : -1;
			int numberEnd = std::max(decimalEnd, fractionEnd);
			const bool scanOtherBase = canStartOtherNumberBase
					&& *ParserSymbol::BASE_OTHER_REG_EXP == *ParserSymbol::defaultOtherBasePattern;
			const int otherBaseEnd = scanOtherBase ? findOtherBaseLiteralEnd(token->tokenStr, lPos) : -1;
			int nameEnd = lPos + std::min(longestName, tokenStrLength - lPos);
			int candidateEnd = canStartDecimal ? numberEnd + 1
					: (canStartOtherNumberBase && !scanOtherBase ? tokenStrLength : std::max(nameEnd, otherBaseEnd + 1));
			for (rPos = candidateEnd; rPos > lPos; rPos--) {
				substr = S(token->tokenStr->substr(lPos, rPos - lPos));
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
					otherNumberBaseFound = scanOtherBase ? rPos == otherBaseEnd + 1
							: StringUtils::regexMatch(substr, ParserSymbol::BASE_OTHER_REG_EXP);
					if (otherNumberBaseFound)
						break;
				}
				//  Longest possible keyword checking
				if (canStartKeyword) {
					kw = tryFindKnownKeyword(substr, keywordIndex);
					if (kw->wordTypeId != KeyWord::NO_DEFINITION) {
						if (!KeyWord::isFunctionForm(kw) || (rPos == tokenStrLength && parenthesisIsOnTheRight)) {
							parserKeyword = kw;
							keywordFound = true;
							break;
						}
					} else if (names ? names->contains(*substr) : neverParseForImpliedMultiplication->containsByPtrDeref(substr)) {
						keywordFound = true;
						parserKeyword = new_KeyWord();
						break;
					}
				}
			}

			if (decimalFound || fractionFound || otherNumberBaseFound || keywordFound) {
				// Checking if not recognized token was present
				if (lPos - lastConsumedPos > 1) {
					tokenPart = new_TokenPart();
					tokenPart->str = S(token->tokenStr->substr(lastConsumedPos + 1, lPos - (lastConsumedPos + 1)));
					tokenPart->type = TokenPart::UNKNOWN_NAME;
					tokenParts->add(tokenPart);
				}

				tokenPart = new_TokenPart();
				tokenPart->str = substr;
				if (decimalFound) {
					if (StringUtils::is0To9Digit(tokenPart->str->at(0))
							&& tokenPart->str->find(UTF('.')) == String::npos && tokenPart->str->find(UTF('e')) == String::npos
							&& tokenPart->str->find(UTF('E')) == String::npos) tokenPart->type = TokenPart::INTEGER;
					else tokenPart->type = TokenPart::DECIMAL;
				}

				if (fractionFound) tokenPart->type = TokenPart::FRACTION;
				if (otherNumberBaseFound) tokenPart->type = TokenPart::OTHER_NUMERAL_BASE;
				if (keywordFound) {
					tokenPart->type = TokenPart::KNOWN_KEYWORD;
					tokenPart->keyWord = parserKeyword;
				}

				tokenParts->add(tokenPart);

				if (rPos > lPos) {
					lastConsumedPos = rPos - 1;
					lPos = rPos;
				} else {
					lastConsumedPos = tokenStrLength - 1;
					lPos = tokenStrLength;
				}
			} else {
				lPos++;
			}
		} while (lPos < tokenStrLength);

		if (lPos - lastConsumedPos > 1) {
			tokenPart = new_TokenPart();
			tokenPart->str = S(token->tokenStr->substr(lastConsumedPos + 1, lPos - (lastConsumedPos + 1)));
			tokenPart->type = TokenPart::UNKNOWN_NAME;
			tokenParts->add(tokenPart);
		}

		if (tokenParts->size() == 1) {
			initialTokensAddTokenPart(tokenParts->getRef(0));
			return true;
		}

		TokenPartPtr partAtPos = nullptr;
		TokenPartPtr partAtPosPlus1 = nullptr;

		bool foundNameFolloweByInteger;
		do {
			foundNameFolloweByInteger = false;
			int namePos;
			for (namePos = 0; namePos < tokenParts->size() - 1; namePos++) {
				partAtPos = tokenParts->getRef(namePos);
				partAtPosPlus1 = tokenParts->getRef(namePos + 1);
				if ((partAtPos->type == TokenPart::KNOWN_KEYWORD || partAtPos->type == TokenPart::UNKNOWN_NAME)
				    && partAtPosPlus1->type == TokenPart::INTEGER) {
					foundNameFolloweByInteger = true;
					break;
				}
			}
			if (foundNameFolloweByInteger) {
				partAtPos->str = partAtPos->str + partAtPosPlus1->str;
				partAtPos->type = TokenPart::UNKNOWN_NAME;
				partAtPos->keyWord = nullptr;
				tokenParts->remove(namePos + 1);
			}
		} while (foundNameFolloweByInteger);

		if (tokenParts->size() == 1) {
			initialTokensAddTokenPart(tokenParts->getRef(0));
			return true;
		}

		for (int i = 0; i < tokenParts->size(); i++) {
			if (i > 0) initialTokens->add(Token::makeMultiplyToken());
			initialTokensAddTokenPart(tokenParts->getRef(i));
		}

		return true;
	}

	/**
	 * \brief Adds expression token
	 * Method is called by the tokenExpressionString()
	 * while parsing string expression
	 * \param tokenStr            the token string
	 * \param keyWord             the keyword
	 * \param parenthesisIsOnTheRight Whether a parenthesis follows this token.
	 */
	API_VISIBLE void Expression::addToken(const StringPtr &tokenStr, const KeyWordPtr &keyWord, bool parenthesisIsOnTheRight, TokenizationKeywordIndex *keywordIndex) {
		addToken(tokenStr, keyWord, parenthesisIsOnTheRight, keywordIndex, nullptr);
	}

	void Expression::addToken(const StringPtr &tokenStr, const KeyWordPtr &keyWord, bool parenthesisIsOnTheRight,
		TokenizationKeywordIndex *keywordIndex, ImpliedMultiplicationNames *names) {
		TokenPtr token = new_Token();
		token->tokenStr = tokenStr;
		token->keyWord = keyWord->wordString;
		token->tokenTypeId = keyWord->wordTypeId;
		token->tokenId = keyWord->wordId;
		if (token->tokenTypeId != Token::NOT_MATCHED)
			initialTokensAdd(token);
		if (token->tokenTypeId == Argument::TYPE_ID) {
			token->tokenValue = argumentsList->get(token->tokenId)->argumentValue;
		} else if (token->tokenTypeId == ParserSymbol::NUMBER_TYPE_ID) {
			token->tokenValue = parseTokenDouble(token->tokenStr);
			token->keyWord = ParserSymbol::NUMBER_STR;
		} else if (token->tokenTypeId == Token::NOT_MATCHED) {
			bool alternativeMatchFound = checkArgumentNameInCalculusOperator(token, names);
			if (!alternativeMatchFound) alternativeMatchFound = checkSpecialConstantName(token);
			if (!alternativeMatchFound) alternativeMatchFound = checkOtherNumberBases(token);
			if (!alternativeMatchFound) alternativeMatchFound = checkFraction(token);
			if (impliedMultiplicationMode && !alternativeMatchFound)
				alternativeMatchFound = checkNumberNameManyImpliedMultiplication(token, parenthesisIsOnTheRight, keywordIndex, names);
			if (!alternativeMatchFound) initialTokensAdd(token);
		}
	}

	API_VISIBLE void Expression::addToken(const StringPtr &tokenStr, const KeyWordPtr &keyWord) {
		addToken(tokenStr, keyWord, false, nullptr, nullptr);
	}

	API_VISIBLE void Expression::addUserDefinedKeyWords() {
		if (parserKeyWordsOnly)
			return;
		ExpressionUtils::addArgumentsKeyWords(argumentsList, keyWordsList);
		ExpressionUtils::addFunctionsKeyWords(functionsList, keyWordsList);
		ExpressionUtils::addConstantsKeyWords(constantsList, keyWordsList);
	}

	API_VISIBLE ArrayPtr<int> Expression::indexAsciiKeywords() {
		int size = keyWordsList->size();
		ArrayPtr<int> candidates = new_int(ASCII_KEYWORD_BUCKETS + size);
		for (int kwId = size - 1; kwId >= 0; kwId--) {
			const KeyWordPtr &kw = keyWordsList->getRef(kwId);
			if (kw == nullptr || kw->wordString == nullptr || kw->wordString->empty())
				return nullptr;
			Char first = kw->wordString->at(0);
			if (static_cast<unsigned int>(first) < ASCII_KEYWORD_BUCKETS) {
				// Store one-based indices so zero marks an empty bucket or the end.
				(*candidates)(ASCII_KEYWORD_BUCKETS + kwId) = (*candidates)(CAST_INT(first));
				(*candidates)(CAST_INT(first)) = kwId + 1;
			}
		}
		return candidates;
	}

	namespace {
		constexpr int MAX_CACHED_KEYWORDS = 1024;

		size_t keywordLength(const KeyWordPtr &keyword) {
			return keyword && keyword->wordString ? keyword->wordString->length() : std::numeric_limits<size_t>::max();
		}

		struct TokenizationKeywordOrder {
			int size;
			std::array<std::uint16_t, MAX_CACHED_KEYWORDS> lengths;
			std::array<std::uint16_t, MAX_CACHED_KEYWORDS> swapWith;

			bool matches(const ListPtr<KeyWordPtr> &keywords) const {
				if (size != keywords->size()) return false;
				for (int i = 0; i < size; i++)
					if (keywordLength(keywords->getRef(i)) != lengths[i]) return false;
				return true;
			}

			void apply(const ListPtr<KeyWordPtr> &keywords) const {
				for (int i = 0; i < size; i++)
					if (swapWith[i] != i)
						(*keywords)[i].swap((*keywords)[swapWith[i]]);
			}
		};

		struct TokenizationKeywordOrderSlot {
			std::atomic<bool> ready{false};
			std::atomic_flag claimed = ATOMIC_FLAG_INIT;
			TokenizationKeywordOrder order{};
		};

		// Bounded process storage has no thread-local block or teardown of owning objects.
		std::array<TokenizationKeywordOrderSlot, 5> tokenizationKeywordOrders{};

		void captureTokenizationKeywordOrder(const ListPtr<KeyWordPtr> &keywords, TokenizationKeywordOrderSlot &slot) {
			TokenizationKeywordOrder order{};
			const int size = keywords->size();
			std::unordered_map<const KeyWord *, int> originalPositions;
			originalPositions.reserve(size);
			for (int i = 0; i < size; i++) {
				const KeyWordPtr &keyword = keywords->getRef(i);
				const size_t length = keywordLength(keyword);
				if (length > std::numeric_limits<std::uint16_t>::max()) {
					std::sort(keywords->begin(), keywords->end(), DescKwLenComparator());
					return;
				}
				order.lengths[i] = static_cast<std::uint16_t>(length);
				originalPositions[keyword.get()] = i;
			}
			std::sort(keywords->begin(), keywords->end(), DescKwLenComparator());
			if (originalPositions.size() != static_cast<size_t>(size)) return;

			std::vector<int> sourceAt(size);
			std::vector<int> positionOf(size);
			for (int i = 0; i < size; i++) {
				sourceAt[i] = i;
				positionOf[i] = i;
			}
			for (int i = 0; i < size; i++) {
				int source = originalPositions.at(keywords->getRef(i).get());
				int from = positionOf[source];
				order.swapWith[i] = static_cast<std::uint16_t>(from);
				int displaced = sourceAt[i];
				sourceAt[from] = displaced;
				positionOf[displaced] = from;
			}
			order.size = size;
			if (!slot.claimed.test_and_set(std::memory_order_relaxed)) {
				slot.order = order;
				slot.ready.store(true, std::memory_order_release);
			}
		}
	}

	void Expression::sortTokenizationKeyWords(const BuiltinTokensConfigPtr &builtinTokens) {
		int definitions = parserKeyWordsOnly ? 0 : argumentsList->size() + functionsList->size() + constantsList->size();
		if (definitions > 4 || keyWordsList->size() > MAX_CACHED_KEYWORDS || parserKeyWordsOnly || UDFExpression || !unicodeKeyWordsEnabled
				|| builtinTokens->overrideBuiltinTokens || builtinTokens->hasTokenChanges()) {
			std::sort(keyWordsList->begin(), keyWordsList->end(), DescKwLenComparator());
			return;
		}

		TokenizationKeywordOrderSlot &slot = tokenizationKeywordOrders[definitions];
		if (slot.ready.load(std::memory_order_acquire)) {
			if (slot.order.matches(keyWordsList))
				slot.order.apply(keyWordsList);
			else
				std::sort(keyWordsList->begin(), keyWordsList->end(), DescKwLenComparator());
			return;
		}

		captureTokenizationKeywordOrder(keyWordsList, slot);
	}

	bool Expression::reserveTokenizationWork(std::size_t length) {
		if (mXparser::isCalculationCancelled(activeCancelId) || length > static_cast<std::size_t>(Integer::MAX_VALUE)) return false;
		std::optional<EvaluationContext> standalone;
		EvaluationContext *work = EvaluationContext::numericalWork(standalone);
		return work == nullptr || work->tryConsumeNumericalWork(CAST_LONG(length));
	}

	/**
	 * \brief Tokenizing expression string
	 */
	API_VISIBLE bool Expression::tokenizeExpressionString(const BuiltinTokensConfigPtr &builtinTokens, bool prepared) {
		impliedMultiplicationError = false;
		/*
		 * Add parser and argument keywords
		 */
		KeyWordPtr numberKeyword = initParserKeyWords(builtinTokens, true);
		sortTokenizationKeyWords(builtinTokens);
		/*
		 * Evaluate position after sorting for the following keywords types
		 *    plus operator
		 *    minus operator
		 *
		 * Above-mentioned information is required
		 * when distinguishing between numbers (regexp) and operators
		 *
		 * For example
		 *
		 * 1-2 : two numbers and one operator, but -2 is also a valid number
		 * (-2)+3 : two number and one operator
		 */
		int plusKwId = ConstantValue::NaN;
		int minusKwId = ConstantValue::NaN;
		for (int kwId = 0; kwId < keyWordsList->size(); kwId++) {
			if (keyWordsList->getRef(kwId)->wordTypeId == Operator::TYPE_ID) {
				if (keyWordsList->getRef(kwId)->wordId == Operator::PLUS_ID) plusKwId = kwId;
				if (keyWordsList->getRef(kwId)->wordId == Operator::MINUS_ID) minusKwId = kwId;
			}
		}
		initialTokens = new_List<TokenPtr>();
		neverParseForImpliedMultiplication = new_PtrsSet<String>();
		ImpliedMultiplicationNames impliedMultiplicationNames;
		if (expressionString->empty()) return true;
		/*
		 * Clearing expression string from spaces
		 */
		if (!prepared && (syntaxStatus == SYNTAX_ERROR || syntaxStatus == SYNTAX_STATUS_UNKNOWN)) cleanExpressionString();
		StringPtr newExpressionString = expressionStringCleaned;
		/*
		 * words list and tokens list
		 */
		if (newExpressionString->empty()) return true;
		if (!prepared && newExpressionString->size() >= 256
				&& !reserveTokenizationWork(newExpressionString->size())) return false;
		std::optional<TokenizationKeywordIndex> keywordIndexStorage;
		if (newExpressionString->size() >= 32) {
			ArrayPtr<int> candidates = indexAsciiKeywords();
			if (candidates != nullptr) keywordIndexStorage.emplace(std::move(candidates), keyWordsList);
		}
		TokenizationKeywordIndex *keywordIndex = keywordIndexStorage ? &*keywordIndexStorage : nullptr;
		int lastPos = 0; /* position of the keyword previously added*/
		int pos = 0; /* current position */
		Long nextCancelCheck = 256;
		StringPtr tokenStr = StringInvariant::EMPTY;
		bool matchFoundPrev = false; /* unknown keyword (previous) */
		bool matchFound = false; /* unknown keyword (current) */
		KeyWordPtr matchedKw = nullptr;
		StringPtr sub = StringInvariant::EMPTY;
		StringPtr matchedKwStr = StringInvariant::EMPTY;
		Char precedingChar;
		Char followingChar;
		Char firstChar;
		std::size_t lastRightBracket = String::npos;
		bool bracketSearchDone = false;
		bool specialConstFound = false;
		StringPtr specialConstStr = StringInvariant::EMPTY;
		/*
		 * Check all available positions in the expression tokens list
		 */
		do {
			if (pos >= nextCancelCheck) {
				if (mXparser::isCalculationCancelled(activeCancelId)) return false;
				nextCancelCheck = CAST_LONG(pos) + 256;
			}
			/* Scan once, and never rescan a suffix whose left boundary rejects it. */
			int numEnd = -1;
			if (pos == 0 || StringUtils::canBeSeparatingChar(newExpressionString->at(pos - 1)))
				numEnd = findDecimalLiteralEnd(newExpressionString, pos, false);
			if (numEnd >= 0)
				if (numEnd < newExpressionString->length() - 1) {
					followingChar = newExpressionString->at(numEnd + 1);
					if (!StringUtils::canBeSeparatingChar(followingChar)) numEnd = -1;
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
					tokenStr = S(newExpressionString->substr(lastPos, pos - lastPos));
					addToken(tokenStr, new_KeyWord(), StringUtils::charIsLeftParenthesis(newExpressionString, pos), keywordIndex, &impliedMultiplicationNames);
				}
				/*
				 * Check leading operators ('-' or '+')
				 *
				 * For example:
				 *    '2-1' :  1(num) -(op) 2(num) = 1(num)
				 *    -1+2  : -1(num) +(op) 2(num) = 1(num)
				 */
				firstChar = newExpressionString->at(pos);
				bool leadingOp = true;
				if (firstChar == UTF('-') || firstChar == UTF('+')) {
					if (!initialTokens->isEmpty()) {
						const TokenPtr& lastToken = initialTokens->getRef(initialTokens->size() - 1);
						if ((lastToken->tokenTypeId == Operator::TYPE_ID && lastToken->tokenId != Operator::FACT_ID &&
						     lastToken->tokenId != Operator::PERC_ID) ||
						    lastToken->tokenTypeId == BinaryRelation::TYPE_ID ||
						    lastToken->tokenTypeId == BooleanOperator::TYPE_ID ||
						    lastToken->tokenTypeId == BitwiseOperator::TYPE_ID ||
						    (lastToken->tokenTypeId == ParserSymbol::TYPE_ID && lastToken->tokenId ==
						     ParserSymbol::LEFT_PARENTHESES_ID))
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
					if (firstChar == UTF('-')) addToken(S(UTF("-")), keyWordsList->getRef(minusKwId));
					if (firstChar == UTF('+')) addToken(S(UTF("+")), keyWordsList->getRef(plusKwId));
					pos++;
				}
				/*
				 * Add found number to the tokens list
				 */
				tokenStr = S(newExpressionString->substr(pos, numEnd + 1 - pos));
				addToken(tokenStr, numberKeyword);
				/*
				 * change current position (just after the number ends)
				 */
				pos = numEnd + 1;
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
				firstChar = newExpressionString->at(pos);
				bool indexed = keywordIndex != nullptr;
				int kwId = indexed ? keywordIndex->first(firstChar) : 0;
				while (kwId >= 0) {
					const KeyWordPtr& kw = keyWordsList->getRef(kwId);
					const StringPtr& kwStr = kw->wordString;
					if (pos + kwStr->length() <= newExpressionString->length()) {
						if (newExpressionString->compare(pos, kwStr->length(), *kwStr) == 0)
							matchFound = true;
						/*
						 * If keyword is known by the parser
						 * and keyword is not a special keyword of the form [...]
						 */
						if (matchFound && firstChar != UTF('[')) {
							/*
							 * If keyword is in the form of identifier
							 * then check preceding and following characters
							 */
							if (kw->wordTypeId == Argument::TYPE_ID ||
							    kw->wordTypeId == RecursiveArgument::TYPE_ID_RECURSIVE ||
							    kw->wordTypeId == Function1Arg::TYPE_ID ||
							    kw->wordTypeId == Function2Arg::TYPE_ID ||
							    kw->wordTypeId == Function3Arg::TYPE_ID ||
							    kw->wordTypeId == FunctionVariadic::TYPE_ID ||
							    kw->wordTypeId == ConstantValue::TYPE_ID ||
							    kw->wordTypeId == Constant::TYPE_ID ||
							    kw->wordTypeId == RandomVariable::TYPE_ID ||
							    kw->wordTypeId == Unit::TYPE_ID ||
							    kw->wordTypeId == Function::TYPE_ID ||
							    kw->wordTypeId == CalculusOperator::TYPE_ID) {
								/*
								 * Checking preceding character
								 */
								if (pos > 0) {
									precedingChar = newExpressionString->at(pos - 1);
									if (!StringUtils::canBeSeparatingChar(precedingChar)) matchFound = false;
								}
								/*
								 * Checking following character
								 */
								if (matchFound && pos + kwStr->length() < newExpressionString->length()) {
									followingChar = newExpressionString->at(pos + kwStr->length());
									if (!StringUtils::canBeSeparatingChar(followingChar)) matchFound = false;
								}
							}
						}
					}
					if (matchFound)
						break;
					if (indexed)
						kwId = keywordIndex->next(kwId);
					else
						kwId = kwId < keyWordsList->size() - 1 ? kwId + 1 : -1;
				}
				// Borrow only during the read-only scan. Keep Java-style owning references
				// before addToken or any other operation that could change the dictionary.
				if (matchFound) {
					matchedKw = keyWordsList->getRef(kwId);
					matchedKwStr = matchedKw->wordString;
				}


				/*
				 * If keyword was unknown to the parser
				 * but it might be a special constant keyword in the for [...]
				 */
				specialConstFound = false;
				if (!matchFound) {
					if (firstChar == UTF('[')) {
						if (!bracketSearchDone) {
							lastRightBracket = newExpressionString->rfind(UTF(']'));
							bracketSearchDone = true;
						}
						if (lastRightBracket != String::npos && static_cast<std::size_t>(pos) < lastRightBracket) {
							const std::size_t end = newExpressionString->find(UTF(']'), pos + 1);
							specialConstFound = true;
							specialConstStr = S(newExpressionString->substr(pos, end + 1 - pos));
						}
					}
				}

				/*
				 * If keyword known by the parser was found
				 */
				if (matchFound || specialConstFound) {
					/*
					 * if preceding word was not known by the parser
					 */
					if (!matchFoundPrev && pos > 0) {
						/*
						 * Add preceding word to the tokens list
						 * as unknown keyword
						 */
						tokenStr = S(newExpressionString->substr(lastPos, pos - lastPos));
						addToken(tokenStr, new_KeyWord(), StringUtils::charIsLeftParenthesis(newExpressionString, pos), keywordIndex, &impliedMultiplicationNames);
					}
					matchFoundPrev = true;
					/*
					 * Add current (known by the parser or special constant)
					 * keyword to the tokens list
					 */
					if (matchFound) {
						tokenStr = S(newExpressionString->substr(pos, matchedKwStr->length()));
						if (!(matchedKw->wordTypeId == ParserSymbol::TYPE_ID && matchedKw->wordId == ParserSymbol::BLANK_ID)) {
							addToken(tokenStr, matchedKw);
						}
					} else {
						tokenStr = specialConstStr;
						addToken(tokenStr, new_KeyWord(), false, keywordIndex, &impliedMultiplicationNames);
					}
					/*
					 * Remember position where last added word ends + 1
					 */
					lastPos = pos + CAST_INT(tokenStr->length());
					/*
					 * Change current position;
					 */
					pos = pos + CAST_INT(tokenStr->length());
				} else {
					/*
					 * Update preceding word indicator
					 */
					matchFoundPrev = false;
					/*
					 * Increment position if possible
					 */
					if (pos < newExpressionString->length())
						pos++;
				}
			}
			/*
			 * while there is still something to analyse
			 */
		} while (pos < newExpressionString->length());
		/*
		 * If keyword was not known by the parser
		 * and end with the string end
		 * it needs to be added to the tokens list
		 * as unknown keyword
		 */
		if (!matchFound) {
			tokenStr = S(newExpressionString->substr(lastPos, pos - lastPos));
			addToken(tokenStr, new_KeyWord(), StringUtils::charIsLeftParenthesis(newExpressionString, pos), keywordIndex, &impliedMultiplicationNames);
		}
		/*
		 * Evaluate tokens levels
		 *
		 * token level identifies the sequence of parsing
		 */
		ExpressionUtils::evaluateTokensLevels(initialTokens);
		return true;
	}


	/** Restore all clone fields before replay; the source tokens stay untouched. */
	API_VISIBLE void Expression::copyReusableTokens() {
		if (reusableTokensSource != initialTokens || reusableTokens == nullptr
				|| reusableTokens->length != initialTokens->size()) {
			reusableTokens = new_Array<TokenPtr>(initialTokens->size());
			reusableTokensSource = nullptr;
			tokensList = new_List<TokenPtr>(initialTokens->size());
			int index = 0;
			for (const TokenPtr &token : *initialTokens) {
				TokenPtr workingToken = Token::cloneFast(token);
				(*reusableTokens)(index++) = workingToken;
				tokensList->add(workingToken);
			}
			// Commit the cache key only after every token has been cloned.
			reusableTokensSource = initialTokens;
			return;
		}
		tokensList->clear();
		int index = 0;
		for (const TokenPtr &token : *initialTokens) {
			const TokenPtr &workingToken = (*reusableTokens)(index++);
			if (workingToken->keyWord != token->keyWord) workingToken->keyWord = token->keyWord;
			if (workingToken->tokenStr != token->tokenStr) workingToken->tokenStr = token->tokenStr;
			workingToken->tokenId = token->tokenId;
			workingToken->tokenLevel = token->tokenLevel;
			workingToken->tokenTypeId = token->tokenTypeId;
			workingToken->tokenValue = token->tokenValue;
			if (workingToken->looksLike != token->looksLike) workingToken->looksLike = token->looksLike;
			tokensList->add(workingToken);
		}
	}

	/**
	 * \brief copy initial tokens list to tokens list and prepares initial compilation details
	 */
	API_VISIBLE void Expression::copyInitialTokens() {
		bool prepareInitialTokensListInfo = false;
		if (!isFullyCompiled || initialCompilationDetails == nullptr || initialCompilationDetails->compiledElements == nullptr) {
			isFullyCompiled = false;
			initialCompilationDetails = new_CompilationDetails();
			initialCompilationDetails->compiledElements = new_List<CompiledElementPtr>();
			prepareInitialTokensListInfo = true;
		}

		// Re-entry must keep fresh token identities for the outer frame's locals.
		if (!prepareInitialTokensListInfo && activeCalculations == 1
				&& !initialCompilationDetails->containsCalculus && !initialCompilationDetails->containsIf) {
			copyReusableTokens();
		} else if (prepareInitialTokensListInfo) {
			tokensList = new_List<TokenPtr>(initialTokens->size());
			for (const TokenPtr &token : *initialTokens) {
				tokensList->addOwned(Token::cloneFast(token));
				if (token->tokenTypeId == CalculusOperator::TYPE_ID)
					initialCompilationDetails->containsCalculus = true;
				else if (token->tokenTypeId == Function3Arg::TYPE_ID && token->tokenId == Function3Arg::IF_CONDITION_ID)
					initialCompilationDetails->containsIf = true;
				else if (token->tokenTypeId == FunctionVariadic::TYPE_ID && token->tokenId == FunctionVariadic::IFF_ID)
					initialCompilationDetails->containsIf = true;
			}
		} else {
			tokensList = std::make_shared<List<TokenPtr>>(initialTokens->size());
			for (const TokenPtr &token : *initialTokens) {
				tokensList->addOwned(std::make_shared<Token>(token));
			}
		}

		if (compilationDetails == nullptr)
			compilationDetails = new_CompilationDetails();

		compilationDetails->containsCalculus = initialCompilationDetails->containsCalculus;
		compilationDetails->containsIf = initialCompilationDetails->containsIf;
		if (compilationDetails->compiledElements != initialCompilationDetails->compiledElements)
			compilationDetails->compiledElements = initialCompilationDetails->compiledElements;
	}

	API_VISIBLE ListPtr<TokenPtr> Expression::getCopyOfInitialTokens() {
		if (expressionString == nullptr) return new_List<TokenPtr>();
		if (!tokenizeExpressionString(mXparser::getBuiltinTokensConfig(), false)) return new_List<TokenPtr>();
		return ExpressionUtils::getCopyOfInitialTokens(expressionString, initialTokens);
	}

    API_VISIBLE StringPtr Expression::getExpressionAsLaTeX() {
        return LaTeX::exportExpression(*this);
    }

    API_VISIBLE StringPtr Expression::getExpressionAsMathJSON() {
        return MathJSON::asJson(MathJSON::exportExpressionWithDiagnostics(*this));
    }

	API_VISIBLE void Expression::consolePrintCopyOfInitialTokens() {
		mXparser::consolePrintTokens(getCopyOfInitialTokens());
	}

	API_VISIBLE ArrayPtr<StringPtr> Expression::getMissingUserDefinedArguments() {
		return ExpressionUtils::getMissingUserDefinedArguments(getCopyOfInitialTokens());
	}

	API_VISIBLE ArrayPtr<StringPtr> Expression::getMissingUserDefinedUnits() {
		return ExpressionUtils::getMissingUserDefinedUnits(getCopyOfInitialTokens());
	}

	API_VISIBLE ArrayPtr<StringPtr> Expression::getMissingUserDefinedFunctions() {
		return ExpressionUtils::getMissingUserDefinedFunctions(getCopyOfInitialTokens());
	}

	/**
	 * \brief Gets initial tokens and returns copied list
	 * \sa org::mariuszgromada::math::mxparser::Function
	 */
	API_VISIBLE ListPtr<TokenPtr> Expression::getInitialTokens() {
		return initialTokens;
	}

	/**
	 * \brief Shows parsing (verbose mode purposes).
	 */
	API_VISIBLE void Expression::showParsing(int lPos, int rPos) const {
		ExpressionUtils::showParsing(lPos, rPos, tokensList);
	}

	/**
	 * \brief shows known keywords
	 */
	API_VISIBLE void Expression::showKeyWords() const {
		ExpressionUtils::showKeyWords(keyWordsList);
	}

	API_VISIBLE StringPtr Expression::getHelp() {
		return getHelp(StringInvariant::EMPTY);
	}

	API_VISIBLE StringPtr Expression::getHelp(const StringPtr &query) {
		initParserKeyWords();
		return ExpressionUtils::getHelp(query, keyWordsList);
	}

	API_VISIBLE StringPtr Expression::getHelp(bool addHeader, bool addCaption, const StringPtr &caption) {
		initParserKeyWords();
		return ExpressionUtils::getHelp(StringInvariant::EMPTY, keyWordsList, addHeader, addCaption, caption);
	}

	API_VISIBLE StringPtr Expression::getHelp(const StringPtr &query, bool addHeader, bool addCaption, const StringPtr &caption) {
		initParserKeyWords();
		return ExpressionUtils::getHelp(query, keyWordsList, addHeader, addCaption, caption);
	}

	API_VISIBLE StringPtr Expression::getHelpAsCsv() {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsCsv(keyWordsList, StringInvariant::QUOTE, StringInvariant::SEMICOLON, true,
		                                     StringInvariant::EMPTY);
	}

	API_VISIBLE StringPtr Expression::getHelpAsCsv(const StringPtr &query) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsCsv(keyWordsList, StringInvariant::QUOTE, StringInvariant::SEMICOLON, true,
		                                     query);
	}

	API_VISIBLE StringPtr Expression::getHelpAsCsv(const StringPtr &quote, const StringPtr &delimiter, bool addHeader) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsCsv(keyWordsList, quote, delimiter, addHeader, StringInvariant::EMPTY);
	}

	API_VISIBLE StringPtr Expression::getHelpAsCsv(const StringPtr &query, const StringPtr &quote, const StringPtr &delimiter,
	                                   bool addHeader) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsCsv(keyWordsList, quote, delimiter, addHeader, query);
	}

	API_VISIBLE StringPtr Expression::getHelpAsHtmlTable() {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsHtmlTable(keyWordsList, true, StringInvariant::EMPTY);
	}

	API_VISIBLE StringPtr Expression::getHelpAsHtmlTable(const StringPtr &query) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsHtmlTable(keyWordsList, true, query);
	}

	API_VISIBLE StringPtr Expression::getHelpAsHtmlTable(bool addHeader, bool addCaption, bool addFigure, const StringPtr &caption,
	                                         const StringPtr &cssClass) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsHtmlTable(keyWordsList, addHeader, addCaption, addFigure,
		                                           StringInvariant::EMPTY, caption, cssClass);
	}

	API_VISIBLE StringPtr Expression::getHelpAsHtmlTable(const StringPtr &query, bool addHeader, bool addCaption, bool addFigure,
	                                         const StringPtr &caption, const StringPtr &cssClass) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsHtmlTable(keyWordsList, addHeader, addCaption, addFigure, query, caption,
		                                           cssClass);
	}

	API_VISIBLE StringPtr Expression::getHelpAsMarkdownTable() {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsMarkdownTable(keyWordsList, StringInvariant::EMPTY);
	}

	API_VISIBLE StringPtr Expression::getHelpAsMarkdownTable(const StringPtr &query) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsMarkdownTable(keyWordsList, query);
	}

	API_VISIBLE StringPtr Expression::getHelpAsMarkdownTable(bool addHeader, bool addCaption, const StringPtr &caption) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsMarkdownTable(keyWordsList, addHeader, addCaption, StringInvariant::EMPTY,
		                                               caption);
	}

	API_VISIBLE StringPtr Expression::getHelpAsMarkdownTable(const StringPtr &query, bool addHeader, bool addCaption,
	                                             const StringPtr &caption) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsMarkdownTable(keyWordsList, addHeader, addCaption, query, caption);
	}

	API_VISIBLE StringPtr Expression::getHelpAsJson() {
		return getHelpAsJson(StringInvariant::EMPTY);
	}

	API_VISIBLE StringPtr Expression::getHelpAsJson(const StringPtr &query) {
		return getHelpAsJson(query, true, StringInvariant::EMPTY);
	}

	API_VISIBLE StringPtr Expression::getHelpAsJson(bool addCaption, const StringPtr &caption) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsJson(keyWordsList, addCaption, StringInvariant::EMPTY, caption);
	}

	API_VISIBLE StringPtr Expression::getHelpAsJson(const StringPtr &query, bool addCaption, const StringPtr &caption) {
		initParserKeyWords();
		return ExpressionUtils::getHelpAsJson(keyWordsList, addCaption, query, caption);
	}

	API_VISIBLE ListPtr<KeyWordPtr> Expression::getKeyWords() {
		return getKeyWords(StringInvariant::EMPTY);
	}

	API_VISIBLE ListPtr<KeyWordPtr> Expression::getKeyWords(const StringPtr &query) {
		return getKeyWords(query, mXparser::getBuiltinTokensConfig());
	}

	ListPtr<KeyWordPtr> Expression::getKeyWords(const StringPtr &query, const BuiltinTokensConfigPtr &builtinTokens) {
		initParserKeyWords(builtinTokens, false);
		return ExpressionUtils::getKeyWords(query, keyWordsList);
	}

	/*
	 * shows tokens
	 */
	API_VISIBLE void Expression::showTokens() const {
		showTokens(tokensList);
	}

	/*
	 * show tokens
	 */
	API_VISIBLE void Expression::showTokens(const ListPtr<TokenPtr> &tokensList) {
		ExpressionUtils::showTokens(tokensList);
	}

	/**
	 * \brief shows initial tokens
	 */
	API_VISIBLE void Expression::showInitialTokens() const {
		showTokens(initialTokens);
	}

	/*
	 * show arguments
	 */
	API_VISIBLE void Expression::showArguments() const {
		for (int i = 0; i < argumentsList->size(); i++) {
			const ArgumentPtr a = argumentsList->get(i);
			bool vMode = a->getVerboseMode();
			a->setSilentMode();
			printSystemInfo(
				a->getArgumentName() + StringInvariant::SPACE_EQUAL_SPACE + StringUtils::toString(a->getArgumentValueWithCancel(activeCancelId))
				+ StringInvariant::NEW_LINE, WITH_EXP_STR);
			if (vMode)
				a->setVerboseMode();
		}
	}

	/**
	 * \param info
	 * \param withExpressionString
	 */
	API_VISIBLE void Expression::printSystemInfo(const StringPtr &info, bool withExpressionString) const {
		if (withExpressionString)
			mXparser::consolePrint(
				StringUtils::surroundSquareBrackets(description) + StringUtils::surroundSquareBracketsAddSpace(
					expressionString == nullptr ? StringInvariant::EMPTY : expressionString) + info);
		else
			mXparser::consolePrint(info);
	}

	/**
	 * \brief Expression cloning.
	 */
	//@Override
	API_VISIBLE ExpressionPtr Expression::clone() {
		ExpressionPtr newExp = new_Expression(THIS(Expression), false, CloneCache::Null);
		if (initialTokens != nullptr && !initialTokens->isEmpty()) {
			newExp->initialTokens = createInitialTokens(0, initialTokens->size() - 1, initialTokens);
			newExp->initialCompilationDetails = isFullyCompiled ? initialCompilationDetails : nullptr;
		}
		return newExp;
	}

	API_VISIBLE void Expression::retainWeakDefinitionOwners() {
		const ArgumentPtr argumentOwner = argumentBodyOwner.lock();
		const FunctionPtr functionOwner = functionBodyOwner.lock();
		if (argumentOwner && argumentsList != nullptr) {
			argumentsList->setSelfTest([](const ArgumentPtr& a, const void* list) {
				return a && a->argumentExpression && a->argumentExpression->argumentsList.get() == list;
			});
			argumentsList->makeSelfWeak(argumentOwner);
			argumentOwner->refreshSelfReferencePin();
			for (int i = 0; i < argumentsList->size(); i++) {
				const ArgumentPtr a = argumentsList->get(i);
				if (a && a->argumentExpression && a->argumentExpression->argumentsList == argumentsList) a->refreshSelfReferencePin();
			}
		}
		if (functionOwner && functionsList != nullptr) {
			functionsList->setSelfTest([](const FunctionPtr& f, const void* list) {
				return f && f->functionExpression && f->functionExpression->functionsList.get() == list;
			});
			functionsList->makeSelfWeak(functionOwner);
			functionOwner->refreshSelfReferencePin();
			for (int i = 0; i < functionsList->size(); i++) {
				const FunctionPtr f = functionsList->get(i);
				if (f && f->functionExpression && f->functionExpression->functionsList == functionsList) f->refreshSelfReferencePin();
			}
		}
		const bool independentView = !isDefinitionBody;
		if (argumentsList != nullptr) argumentsList->configureSelfPin(weakArgumentOwnerKeepAlive, nullptr, independentView);
		if (functionsList != nullptr) functionsList->configureSelfPin(weakFunctionOwnerKeepAlive, nullptr, independentView);
	}

	API_VISIBLE ExpressionPtr Expression::cloneForThreadSafeInternal(const CloneCachePtr &cloneCache) {
		const ExpressionPtr thisPtr = THIS(Expression);
		ExpressionPtr expressionClone = cloneCache->getExpressionClone(thisPtr);
		if (expressionClone == nullptr) {
			{
				CloneCache::InProgress inProgress(*cloneCache, thisPtr);
				expressionClone = new_Expression(thisPtr, true, cloneCache);
				if (initialTokens != nullptr && !initialTokens->isEmpty()) {
					expressionClone->initialTokens = createInitialTokens(0, initialTokens->size() - 1, initialTokens);
					if (isFullyCompiled && initialCompilationDetails != nullptr && initialCompilationDetails->compiledElements != nullptr) {
						CompilationDetailsPtr plan = new_CompilationDetails();
						plan->containsCalculus = initialCompilationDetails->containsCalculus;
						plan->containsIf = initialCompilationDetails->containsIf;
						// Entries are initialized before insertion and read-only during replay.
						plan->compiledElements = new_List<CompiledElementPtr>();
						plan->compiledElements->addAll(initialCompilationDetails->compiledElements);
						expressionClone->initialCompilationDetails = plan;
					}
				}
			}
			cloneCache->cacheExpressionClone(thisPtr, expressionClone);
		}
		return expressionClone;
	}

	API_VISIBLE ExpressionPtr Expression::cloneForThreadSafe() {
		CloneCachePtr cloneCache = new_CloneCache();
		ExpressionPtr expressionClone = cloneForThreadSafeInternal(cloneCache);
		cloneCache->addAllAtTheEndElements();
		cloneCache->clearCache();
		return expressionClone;
	}


	API_VISIBLE double Expression::calculateWithCancel(int cancelId) {
		if (cancelId < 0 || cancelId > mXparser::MAX_CANCELLATION_TOKEN_ID) throw std::invalid_argument("cancelId out of range");
		if (cancelId == 0) return calculate();
		return calculateWithCancel(CalcStepsRegister::Null, cancelId);
	}

	API_VISIBLE bool Expression::checkSyntaxWithCancel(const StringPtr &recursionInfoLevel, bool functionWithBodyExt, int cancelId) {
		if (syntaxIsAlreadyCheckedNorErrors()) {
			registerFinalSyntaxAlreadyCheckedNorErrors(recursionInfoLevel);
			return true;
		}
		const BuiltinTokensConfigPtr builtinTokens = mXparser::getBuiltinTokensConfig();
		return checkDependencySyntaxWithCancel(recursionInfoLevel, functionWithBodyExt, cancelId, 0, builtinTokens,
				mXparser::MAX_SYNTAX_NESTING_DEPTH.load(std::memory_order_relaxed),
				mXparser::MAX_SYNTAX_DEPENDENCY_DEPTH.load(std::memory_order_relaxed)) == SYNTAX_CHECK_OK;
	}

	int Expression::checkDependencySyntaxWithCancel(const StringPtr &recursionInfoLevel, bool functionWithBodyExt,
	                                                int cancelId, int dependencyDepth, const BuiltinTokensConfigPtr &builtinTokens,
	                                                int maxSyntaxNestingDepth, int maxSyntaxDependencyDepth) {
		struct RestoreCancelId {
			int &field;
			int previous;
			~RestoreCancelId() { field = previous; }
		} restoreCancelId{activeCancelId, activeCancelId};
		activeCancelId = cancelId;
		return checkSyntax(recursionInfoLevel, functionWithBodyExt, dependencyDepth,
				builtinTokens, maxSyntaxNestingDepth, maxSyntaxDependencyDepth);
	}
} // org::mariuszgromada::math::mxparser
