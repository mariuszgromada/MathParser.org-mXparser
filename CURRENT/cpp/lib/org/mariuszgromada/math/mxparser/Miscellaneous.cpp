/*
 * @(#)Miscellaneous.cpp        6.2.0    2026-11-13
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

#include "org/mariuszgromada/math/mxparser/Miscellaneous.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/Token.hpp"
// --------------------------------------------------------------------------
#include "org/mariuszgromada/math/mxparser/Expression.hpp"
#include "org/mariuszgromada/math/mxparser/mXparser.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/ConstantValue.hpp"
#include "org/mariuszgromada/math/mxparser/parsertokens/KeyWord.hpp"
#include "org/mariuszgromada/math/mxparser/StringUtils.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/Double.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/Integer.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/List.hpp"
#include <regex>
#include <string_view>

namespace org::mariuszgromada::math::mxparser::miscellaneous {

	using namespace org::mariuszgromada::math::mxparser;
	using namespace org::mariuszgromada::math::mxparser::wrapper;
	using namespace org::mariuszgromada::math::mxparser::stringutils;
	using namespace org::mariuszgromada::math::mxparser::parsertokens;

	/*=================================================
	*
	* Package level classes and interfaces
	*
	*=================================================
	*/

	/**
	 * \brief Package level class for handling function parameters.
	 */
	API_VISIBLE FunctionParameter::FunctionParameter(const ListPtr<TokenPtr> &tokens, const StringPtr &paramStr, int fromIndex,
	                                     int toIndex) {
		this->tokens = tokens;
		this->paramStr = paramStr;
		this->fromIndex = fromIndex;
		this->toIndex = toIndex;
	}

	/**
	 * \brief Package level class for generating iterative operator parameters
	 */
	API_VISIBLE IterativeOperatorParameters::IterativeOperatorParameters(const ListPtr<FunctionParameterPtr> &functionParameters) {
		/*
		 * Get index string
		 * 1st parameter
		 */
		indexParam = functionParameters->getRef(0);
		/*
		 * Get from string (range from-to)
		 * 2nd parameter
		 */
		fromParam = functionParameters->getRef(1);
		/*
		 * Get to string (range from-to)
		 * 3rd parameter
		 */
		toParam = functionParameters->getRef(2);
		/*
		 * Get internal function strinng
		 * 4th - parameter
		 */
		funParam = functionParameters->getRef(3);
		/*
		 * Get internal function strinng
		 * 5th - parameter
		 */
		deltaParam = nullptr;
		withDelta = false;
		if (functionParameters->size() == 5) {
			deltaParam = functionParameters->getRef(4);
			withDelta = true;
		}
		from = Double::NaN;
		to = Double::NaN;
		delta = Double::NaN;
	}

	/**
	 * \brief Handling argument parameters
	 */
	API_VISIBLE ArgumentParameter::ArgumentParameter() {
		argument = nullptr;
		initialValue = Double::NaN;
		initialType = ConstantValue::NaN;
		presence = Expression::NOT_FOUND;
		index = ConstantValue::NaN;
	}

	/**
	 * \brief Internal token class
	 * which is used with stack while
	 * evaluation of tokens levels
	 */
	API_VISIBLE TokenStackElement::TokenStackElement() {
		tokenIndex = ConstantValue::NaN;
		tokenId = ConstantValue::NaN;
		tokenTypeId = ConstantValue::NaN;
		tokenLevel = ConstantValue::NaN;
		precedingFunction = false;
	}

	/**

	 */
	API_VISIBLE SyntaxStackElement::SyntaxStackElement(const StringPtr &tokenStr, int tokenLevel) {
		this->tokenStr = tokenStr;
		this->tokenLevel = tokenLevel;
	}

	/*
	* ---------------------------------------------------------
	* Comparators for sorting
	* ---------------------------------------------------------
	*/

	/**
	 * \brief Comparator for key word list sorting by key word string.
	 * This king of sorting is used while checking the syntax
	 * (duplicated key word error)
	 */
	API_VISIBLE bool KwStrComparator::operator()(const KeyWordPtr &kw1, const KeyWordPtr &kw2) const {
		const StringPtr &s1 = kw1->wordString;
		const StringPtr &s2 = kw2->wordString;
		return s1->compare(*s2) < 0;
	}

	/**
	 * \brief Comparator for key word list sorting by
	 * descending key word length.
	 * This king of sorting is used while tokenizing
	 * (best match)
	 */
	API_VISIBLE bool DescKwLenComparator::operator()(const KeyWordPtr &kw1, const KeyWordPtr &kw2) const {
		size_t l1 = kw1->wordString->length();
		size_t l2 = kw2->wordString->length();
		return l1 > l2;
	}

	/**
	 * \brief Comparator for key word list sorting by
	 * type of the key word
	 */
	API_VISIBLE bool KwTypeComparator::operator()(const KeyWordPtr &kw1, const KeyWordPtr &kw2) const {
		size_t t1 = kw1->wordTypeId * 1000000 + kw1->wordId * 1000 + kw1->wordString->length();
		size_t t2 = kw2->wordTypeId * 1000000 + kw2->wordId * 1000 + kw2->wordString->length();
		return t1 < t2;
	}

	/*
	* ---------------------------------------------------------
	* Grouping constants by interfaces
	* ---------------------------------------------------------
	*/
	/*
	* Package level class to be used
	* while function, argument, constant definition
	* using only one string, ie:
	* Function "f(x,y) = sin(x) + cos(y)"
	* Constant "a = 5/20"
	*/
	API_VISIBLE HeadEqBody::HeadEqBody(const StringPtr &definitionString) {
		ONLY_PARSER_KEYWORDS = true;
		headStr = nullptr;
		bodyStr = nullptr;
		headTokens = nullptr;
		Char c;
		eqPos = 0;
		int matchStatus = mXparser::NOT_FOUND;
		definitionError = false;
		do {
			c = definitionString->at(eqPos);
			if (c == UTF('=')) matchStatus = mXparser::FOUND;
			else eqPos++;
		} while ((eqPos < definitionString->length()) && (matchStatus == mXparser::NOT_FOUND));
		if ((matchStatus == mXparser::FOUND) && (eqPos > 0) && (eqPos <= definitionString->length() - 2)) {
			headStr = S(StringUtils::trim(definitionString->substr(0, eqPos)));
			bodyStr = S(StringUtils::trim(definitionString->substr(eqPos + 1)));
			headTokens = simpleHeadTokens(headStr);
			if (headTokens == nullptr) {
				ExpressionPtr headExpression = new_Expression(headStr, ONLY_PARSER_KEYWORDS);
				headExpression->disableImpliedMultiplicationMode();
				headTokens = headExpression->getCopyOfInitialTokens();
			}
		} else {
			definitionError = true;
			headStr = StringInvariant::EMPTY;
			bodyStr = StringInvariant::EMPTY;
			headTokens = nullptr;
			eqPos = -1;
		}
	}

	HeadEqBody::Definition HeadEqBody::classifyDefinition(const StringPtr &definition) {
		if (definition == nullptr) return Definition::Invalid;
		const std::wstring_view text(*definition);
		const auto assignment = text.find(UTF('='));
		const auto head = text.substr(0, assignment);
		std::size_t pos = 0;
		auto readName = [&]() {
			if (pos == head.size()) return false;
			const Char first = head[pos++];
			if (!isAsciiHeadNameStart(first)) return StringUtils::isUnicodeName(first);
			while (pos < head.size()) {
				const Char next = head[pos];
				if (!isAsciiHeadNameStart(next) && !(next >= UTF('0') && next <= UTF('9'))) break;
				++pos;
			}
			return true;
		};
		if (assignment == std::wstring_view::npos)
			return readName() && pos == head.size() ? Definition::Name : Definition::Invalid;

		// Match the native ECMAScript whitespace class independently of the size of the definition.
		const std::regex_traits<Char> traits;
		const Char spaceClass[] = UTF("s");
		const auto space = traits.lookup_classname(spaceClass, spaceClass + 1);
		auto isSpace = [&](Char c) { return traits.isctype(c, space); };
		auto skipSpace = [&]() {
			while (pos < head.size() && isSpace(head[pos])) ++pos;
		};
		auto consume = [&](Char c) {
			if (pos == head.size() || head[pos] != c) return false;
			++pos;
			return true;
		};

		skipSpace();
		Definition kind = Definition::Value;
		const bool bracketed = consume(UTF('['));
		if (!readName()) return Definition::Invalid;
		if (bracketed) {
			if (!consume(UTF(']'))) return Definition::Invalid;
			kind = Definition::Unit;
		}
		skipSpace();
		if (!bracketed && consume(UTF('('))) {
			skipSpace();
			if (head.substr(pos, 3) == UTF("...")) {
				pos += 3;
				skipSpace();
				kind = Definition::Variadic;
			} else {
				kind = Definition::OneParameter;
				do {
					skipSpace();
					if (!readName()) return Definition::Invalid;
					skipSpace();
					if (pos == head.size() || head[pos] != UTF(',')) break;
					kind = Definition::FixedParameters;
				} while (consume(UTF(',')));
			}
			if (!consume(UTF(')'))) return Definition::Invalid;
			skipSpace();
		}
		if (pos != head.size()) return Definition::Invalid;

		// Probe the CRT's dot behavior on only the possible line terminators, never on a definition.
		static const String nonDot = [] {
			const std::wregex dot(UTF("."));
			const Char candidates[] = {UTF('\n'), UTF('\r'), UTF('\u0085'), UTF('\u2028'), UTF('\u2029')};
			String result;
			for (Char c : candidates)
				if (!std::regex_match(&c, &c + 1, dot)) result.push_back(c);
			return result;
		}();
		const auto body = text.substr(assignment + 1);
		// Equivalent to a nonempty dot span with optional whitespace on both sides.
		std::size_t first = 0;
		while (first < body.size() && isSpace(body[first])) ++first;
		if (first == body.size())
			return body.find_first_not_of(nonDot) != std::wstring_view::npos ? kind : Definition::Invalid;
		std::size_t last = body.size();
		while (isSpace(body[last - 1])) --last;
		return body.substr(first, last - first).find_first_of(nonDot) == std::wstring_view::npos
				? kind : Definition::Invalid;
	}

	API_VISIBLE bool HeadEqBody::isAsciiHeadNameStart(Char c) {
		return (c >= UTF('a') && c <= UTF('z')) || (c >= UTF('A') && c <= UTF('Z')) || c == UTF('_');
	}

	API_VISIBLE ListPtr<TokenPtr> HeadEqBody::simpleHeadTokens(StringPtr head) {
		if (head->empty() || mXparser::getBuiltinTokensConfig()->hasTokenChanges()) return nullptr;
		if (head->find(UTF(' ')) != String::npos) head = ExpressionUtils::cleanExpressionString(head, false);
		for (std::size_t i = 0; i < head->length(); i++) {
			Char c = head->at(i);
			if (!isAsciiHeadNameStart(c) && !(c >= UTF('0') && c <= UTF('9')) && c != UTF('(') && c != UTF(',') && c != UTF(')')) return nullptr;
		}

		// Only the three ordinary separators may match the live parser-only vocabulary.
		KeyWordPtr left = nullptr, right = nullptr, comma = nullptr;
		ListPtr<KeyWordPtr> keywords = ExpressionUtils::getBaseKeyWordsList(true, false, mXparser::unicodeKeyWordsEnabled);
		if (keywords == nullptr) return nullptr;
		for (const KeyWordPtr &kw : *keywords) {
			if (kw == nullptr || kw->wordString == nullptr || kw->wordString->empty()) return nullptr;
			const StringPtr &word = kw->wordString;
			if (head->find(*word) == String::npos) continue;
			if (kw->wordTypeId != ParserSymbol::TYPE_ID) return nullptr;
			if (*word == UTF("(") && kw->wordId == ParserSymbol::LEFT_PARENTHESES_ID && left == nullptr) left = kw;
			else if (*word == UTF(")") && kw->wordId == ParserSymbol::RIGHT_PARENTHESES_ID && right == nullptr) right = kw;
			else if (*word == UTF(",") && kw->wordId == ParserSymbol::COMMA_ID && comma == nullptr) comma = kw;
			else return nullptr;
		}

		ListPtr<TokenPtr> tokens = new_List<TokenPtr>();
		std::size_t pos = 0;
		bool inParameters = false;
		while (pos < head->length()) {
			std::size_t start = pos;
			if (!isAsciiHeadNameStart(head->at(pos++))) return nullptr;
			while (pos < head->length()) {
				Char c = head->at(pos);
				if (!isAsciiHeadNameStart(c) && !(c >= UTF('0') && c <= UTF('9'))) break;
				pos++;
			}
			TokenPtr name = new_Token();
			name->tokenStr = S(head->substr(start, pos - start));
			name->keyWord = ParserSymbol::EMPTY;
			tokens->add(name);
			if (pos == head->length()) {
				if (inParameters) return nullptr;
				break;
			}
			Char delimiter = head->at(pos++);
			KeyWordPtr separator;
			if (!inParameters && delimiter == UTF('(')) {
				separator = left;
				inParameters = true;
			} else if (inParameters && delimiter == UTF(',')) separator = comma;
			else if (inParameters && delimiter == UTF(')')) separator = right;
			else return nullptr;
			if (separator == nullptr || (delimiter == UTF(')')) != (pos == head->length())) return nullptr;
			TokenPtr token = new_Token();
			token->tokenStr = S(head->substr(pos - 1, 1));
			token->keyWord = separator->wordString;
			token->tokenTypeId = separator->wordTypeId;
			token->tokenId = separator->wordId;
			tokens->add(token);
		}
		ExpressionUtils::evaluateTokensLevels(tokens);
		return ExpressionUtils::classifyInitialTokens(head, tokens, false);
	}

	/**
	 * \brief Data structure used internally for token to be modified list
	 */
	API_VISIBLE TokenModification::TokenModification() {
		currentToken = nullptr;
		newToken = nullptr;
		newTokenDescription = nullptr;
	}

	/**
	 * \brief Data structure used in tokenization
	 * searching for implied multiplication
	 * in case of a token i a form of one name
	 * for instance x2x2 = x2*x2
	 */
	API_VISIBLE TokenPart::TokenPart() {
		str = nullptr;
		type = ConstantValue::NaN;
		keyWord = nullptr;
	}

	/*
	 * --------------------------------
	 */
	API_VISIBLE CompiledElement::CompiledElement() {
		toCall = ToCall::Null;
		position1 = ConstantValue::NaN;
		position2 = ConstantValue::NaN;
	}

	/*
	 * --------------------------------
	 */
	API_VISIBLE CompilationDetails::CompilationDetails() {
		containsCalculus = false;
		containsIf = false;
		compiledElements = nullptr;
	}
} // org::mariuszgromada::math::mxparser::miscellaneous
