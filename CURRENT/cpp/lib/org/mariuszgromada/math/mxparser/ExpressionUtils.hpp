/*
 * @(#)ExpressionUtils.hpp        6.1.0    2024-10-06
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

#ifndef ORG_MARIUSZGROMADA_MATH_MXPARSER_EXPRESSIONUTILS_H
#define ORG_MARIUSZGROMADA_MATH_MXPARSER_EXPRESSIONUTILS_H

#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesStd.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesUser.hpp"

namespace org::mariuszgromada::math::mxparser {
	class MathJSONUtils;
}

namespace org::mariuszgromada::math::mxparser::expressionutils {
	USING_FRIENDS_NAMESPACES;

	class API_VISIBLE ExpressionUtils {
		friend class ::org::mariuszgromada::math::mxparser::MathJSONUtils;
	public:
		ExpressionUtils() = delete;

		static void addUDFSpecificParserKeyWords(const ListPtr<KeyWordPtr> &keyWordsList);
		static void addArgumentsKeyWords(const ListPtr<ArgumentPtr> &argumentsList, const ListPtr<KeyWordPtr> &keyWordsList);
		static void addFunctionsKeyWords(const ListPtr<FunctionPtr> &functionsList, const ListPtr<KeyWordPtr> &keyWordsList);
		static void addConstantsKeyWords(const ListPtr<ConstantPtr> &constantsList, const ListPtr<KeyWordPtr> &keyWordsList);

		static void addKeyWord(const StringPtr &wordStringPtr, const StringPtr &wordDescription, int wordId,
		                       const StringPtr &wordSyntax, const StringPtr &wordSince, int wordTypeId,
		                       const ListPtr<KeyWordPtr> &keyWordsList);
		static void addKeyWordUnicode(const StringPtr &wordStringPtr, const StringPtr &wordDescription, int wordId,
		                              const StringPtr &wordSyntax, const StringPtr &wordSince, int wordTypeId,
		                              bool unicodeKeyWordsEnabled, const ListPtr<KeyWordPtr> &keyWordsList);

		static ListPtr<KeyWordPtr> baseKeyWordsListParUdfUni111;
		static ListPtr<KeyWordPtr> baseKeyWordsListParUdfUni110;
		static ListPtr<KeyWordPtr> baseKeyWordsListParUdfUni101;
		static ListPtr<KeyWordPtr> baseKeyWordsListParUdfUni100;
		static ListPtr<KeyWordPtr> baseKeyWordsListParUdfUni011;
		static ListPtr<KeyWordPtr> baseKeyWordsListParUdfUni010;
		static ListPtr<KeyWordPtr> baseKeyWordsListParUdfUni001;
		static ListPtr<KeyWordPtr> baseKeyWordsListParUdfUni000;

		static void addParserKeyWords(bool parserKeyWordsOnly, bool UDFExpression, bool unicodeKeyWordsEnabled, const ListPtr<KeyWordPtr> &keyWordsList);
		static ListPtr<KeyWordPtr> getBaseKeyWordsList(bool parserKeyWordsOnly, bool UDFExpression, bool unicodeKeyWordsEnabled);
		static void makeAllParserKeyWords();
		static ListPtr<KeyWordPtr> makeParserKeyWords(bool parserKeyWordsOnly, bool UDFExpression, bool unicodeKeyWordsEnabled);
		static ListPtr<FunctionParameterPtr> getFunctionParameters(int pos, const ListPtr<TokenPtr> &tokensList);
		static StringPtr cleanExpressionString(const StringPtr &expressionStringPtr, bool attemptToFixExpStrEnabled);
		static StringPtr createExpressionDescription(const StringPtr &description, const StringPtr &expressionStringPtr);
		static ListPtr<TokenPtr> getCopyOfInitialTokens(const StringPtr &expressionStringPtr, const ListPtr<TokenPtr> &initialTokens);
		static ArrayPtr<StringPtr> getMissingUserDefinedArguments(const ListPtr<TokenPtr> &tokens);
		static ArrayPtr<StringPtr> getMissingUserDefinedUnits(const ListPtr<TokenPtr> &tokens);
		static ArrayPtr<StringPtr> getMissingUserDefinedFunctions(const ListPtr<TokenPtr> &tokens);
		static void showKeyWords(const ListPtr<KeyWordPtr> &keyWordsList);
		static StringPtr getHelp(const StringPtr &query, const ListPtr<KeyWordPtr> &keyWordsList, bool addHeader, bool addCaption, const StringPtr &caption);
		static StringPtr getHelp(const StringPtr &query, const ListPtr<KeyWordPtr> &keyWordsList);
		static StringPtr getHelpAsCsv(const ListPtr<KeyWordPtr> &keyWordsList, const StringPtr &quote, const StringPtr &delimiter, bool addHeader, const StringPtr &query);
		static StringPtr getHelpAsHtmlTable(const ListPtr<KeyWordPtr> &keyWordsList, bool addHeader, bool addCaption,
		                                    bool addFigure, const StringPtr &query, const StringPtr &caption, const StringPtr &cssClass);
		static StringPtr getHelpAsHtmlTable(const ListPtr<KeyWordPtr> &keyWordsList, bool addHeadline, const StringPtr &query);
		static StringPtr getHelpAsMarkdownTable(const ListPtr<KeyWordPtr> &keyWordsList, const StringPtr &query);
		static StringPtr getHelpAsMarkdownTable(const ListPtr<KeyWordPtr> &keyWordsList, bool addHeader, bool addCaption, const StringPtr &query, const StringPtr &caption);
		static StringPtr getHelpAsJson(const ListPtr<KeyWordPtr> &keyWordsList, bool addCaption, const StringPtr &query, const StringPtr &caption);
		static ListPtr<KeyWordPtr> getKeyWords(const StringPtr &query, const ListPtr<KeyWordPtr> &keyWordsList);
		static void showParsing(int lPos, int rPos, const ListPtr<TokenPtr> &tokensList);
		static void showTokens(const ListPtr<TokenPtr> &tokensList);
		static StringPtr tokenToString(const TokenPtr &token);
		static StringPtr tokensListToString(const ListPtr<TokenPtr> &tokensList);
		static void evaluateTokensLevels(const ListPtr<TokenPtr> &initialTokens);
		static int getNumeralSystemBaseFromBaseInd(const StringPtr &baseInd);
		static int findNonNegativeMinimum(int a, int b);
		static int findNonNegativeMinimum(int a, int b, int c);
		static ListPtr<ArgumentPtr> cloneForThreadSafeArgumenstList(
			const ExpressionPtr &relatedExpressionThatInitiatedClone, const ListPtr<ArgumentPtr> &argumentsListToClone, const CloneCachePtr &cloneCache);
		static ListPtr<FunctionPtr> cloneForThreadSafeFunctionsList(
			const ExpressionPtr &relatedExpressionThatInitiatedClone, const ListPtr<FunctionPtr> &functionsListToClone, const CloneCachePtr &cloneCache);
		static ListPtr<ConstantPtr> cloneForThreadSafeConstantsList(
			const ExpressionPtr &relatedExpressionThatInitiatedClone, const ListPtr<ConstantPtr> &constantsListToClone, const CloneCachePtr &cloneCache);

	private:
		friend class miscellaneous::HeadEqBody;
		friend class ::org::mariuszgromada::math::mxparser::Expression;
		static const int MAX_DIAGNOSTIC_CONTEXT_LENGTH;
		static StringPtr createDependencySyntaxLevel(const StringPtr &level, const StringPtr &token, const StringPtr &expressionString);
		static double roundResult(double result, int cancelId);
		enum class ParameterContents { ALL, FIRST, CONDITIONS };
		static ListPtr<FunctionParameterPtr> getFunctionParametersWithContents(int pos, const ListPtr<TokenPtr> &tokensList,
		                                                                      ParameterContents contents);
		static ListPtr<TokenPtr> classifyInitialTokens(const StringPtr &expressionString, const ListPtr<TokenPtr> &initialTokens, bool copyTokens);
		static void makeParserKeyWords(bool parserKeyWordsOnly, bool UDFExpression, bool unicodeKeyWordsEnabled, const ListPtr<KeyWordPtr> &keyWordsList);
		static StringPtr cleanMinusMinus(const StringPtr &expressionStringPtr);

		static const StringPtr FUNCTION;
		static const StringPtr ARGUMENT;
		static const StringPtr UNITCONST;
		static const StringPtr ERROR;

		static void buildHtmlTableRows(const ListPtr<KeyWordPtr> &keyWordsList, bool addHeader, const StringBuilderPtr &stringBuilder);
		static void buildMarkdownTableRows(const ListPtr<KeyWordPtr> &keyWordsList, bool addHeader, const StringBuilderPtr &stringBuilder);
		static StringPtr makeJsonKeyValuePair(const StringPtr &key, const StringPtr &value);
		static void buildJsonRows(const ListPtr<KeyWordPtr> &keyWordsList, const StringBuilderPtr &stringBuilder);
		static StringPtr buildHelpCaption(const StringPtr &query);
		static StringPtr selectCaption(const StringPtr &query, const StringPtr &caption);
		static StringPtr makeCssClassDef(const StringPtr &cssClass);

		static const StringPtr KEY_ADVANCED_SEARCH_TAG;
		static const StringPtr DESC_ADVANCED_SEARCH_TAG;
		static const StringPtr SYN_ADVANCED_SEARCH_TAG;
		static const StringPtr SINCE_ADVANCED_SEARCH_TAG;
		static const StringPtr KEYID_ADVANCED_SEARCH_TAG;
		static const StringPtr TYPEID_ADVANCED_SEARCH_TAG;
		static const StringPtr TYPE_ADVANCED_SEARCH_TAG;

		static StringPtr buildHelpSearchLine(const KeyWordPtr &kw, bool advancedSearch);
		static bool containsAdvancedSearchTag(const StringPtr &query, const StringPtr &tag);
		static bool checkIfAdvancedSearch(const StringPtr &query);

	};

} // namespace org::mariuszgromada::math::mxparser::expressionutils

#endif // ORG_MARIUSZGROMADA_MATH_MXPARSER_EXPRESSIONUTILS_H
