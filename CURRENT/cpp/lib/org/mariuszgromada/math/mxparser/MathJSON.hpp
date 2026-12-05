/*
 * @(#)MathJSON.hpp        6.2.0    2026-11-29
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

#ifndef ORG_MARIUSZGROMADA_MATH_MXPARSER_MATHJSON_HPP
#define ORG_MARIUSZGROMADA_MATH_MXPARSER_MATHJSON_HPP

#include "org/mariuszgromada/math/mxparser/aliases/AliasesFunctionsStd.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesStd.hpp"
#include "org/mariuszgromada/math/mxparser/aliases/AliasesTypesUser.hpp"
#include "org/mariuszgromada/math/mxparser/wrapper/List.hpp"
#include <cstddef>
#include <string_view>
#include <type_traits>
#include <utility>
#include <vector>

namespace org::mariuszgromada::math::mxparser {

    /** Imports and exports the supported common MathJSON vocabulary.
     * \since 6.2.0
     */
    class API_VISIBLE MathJSON final {
        friend class MathJSONUtils;
        friend class Expression;

        static StringPtr importText(const StringPtr& json) { return json; }
        static StringPtr importText(const String& json) { return S(json); }
        static StringPtr importText(const Char* json) { return S(json); }
        static StringPtr importText(const std::string& json) { return importUtf8(json); }
        static StringPtr importText(const char* json) { return json == nullptr ? nullptr : importUtf8(json); }
        static StringPtr importText(std::nullptr_t) { return nullptr; }
        static StringPtr importUtf8(std::string_view json);

        static wrapper::ListPtr<PrimitiveElementPtr> importDefinitions(
                const wrapper::ListPtr<PrimitiveElementPtr>& definitions) { return definitions; }
        static wrapper::ListPtr<PrimitiveElementPtr> importDefinitions(std::nullptr_t) { return nullptr; }

        template<class... Definitions,
                std::enable_if_t<(std::is_convertible_v<const Definitions&, PrimitiveElementPtr> && ...), int> = 0>
        static wrapper::ListPtr<PrimitiveElementPtr> importDefinitions(const Definitions&... definitions) {
            auto list = wrapper::new_List<PrimitiveElementPtr>(static_cast<int>(sizeof...(definitions)));
            (list->add(PrimitiveElementPtr(definitions)), ...);
            return list;
        }

        template<class Text, class... Definitions>
        using ImportArguments = decltype(importText(std::declval<const Text&>()),
                importDefinitions(std::declval<const Definitions&>()...));

    public:
        /** An immutable warning or error produced during MathJSON conversion. */
        class API_VISIBLE Diagnostic final {
            friend class MathJSONUtils;
            friend class wrapper::List<std::shared_ptr<const Diagnostic>>;
            const String code;
            const String path;
            const int offset;
            const String message;

            Diagnostic(const String& code, const String& path, int offset, const String& message);
            bool operator==(const Diagnostic& other) const { return this == &other; }

        public:
            /** The stable diagnostic code. */
            [[nodiscard]] StringPtr getCode() const;
            /** The JSON Pointer, or an empty string at the root or during export. */
            [[nodiscard]] StringPtr getPath() const;
            /** The zero-based UTF-16 input offset, or -1 if unavailable. */
            [[nodiscard]] int getOffset() const;
            /** The message from the active string resources. */
            [[nodiscard]] StringPtr getMessage() const;
        };

        /** Optional MathJSON conversions. */
        class API_VISIBLE ImportOptions final {
            friend class MathJSONUtils;
            using OptionsPtr = std::shared_ptr<const ImportOptions>;
            const bool kilometresAsScalar;

            explicit ImportOptions(bool kilometres);

        public:
            /** Optional conversions disabled. */
            [[nodiscard]] static OptionsPtr defaults();
            /**
             * Enables or disables projecting quantities in kilometres to scalar metres.
             * \param allowed Whether to allow the projection.
             * \return The resulting import options.
             */
            [[nodiscard]] OptionsPtr withKilometresAsScalar(bool allowed) const;
        };

        using ImportOptionsPtr = std::shared_ptr<const ImportOptions>;
        using DiagnosticPtr = std::shared_ptr<const Diagnostic>;

        /** Outcome of a conversion. @tparam T Successful value type. */
        template<class T>
        class Result final {
            friend class MathJSON;
            friend class MathJSONUtils;
            const T value;
            const DiagnosticPtr error;
            const std::vector<DiagnosticPtr> diagnostics;

            Result(T value, DiagnosticPtr error, std::vector<DiagnosticPtr> diagnostics)
                : value(std::move(value)), error(std::move(error)), diagnostics(std::move(diagnostics)) {}

        public:
            /** Whether conversion returned a value, which may require additional definitions. */
            [[nodiscard]] bool isSuccess() const { return error == nullptr; }
            /** The converted value, or a null pointer on failure. */
            [[nodiscard]] T getValue() const { return value; }
            /** The conversion error, or a null pointer on success. */
            [[nodiscard]] DiagnosticPtr getError() const { return error; }
            /** A fresh list on each call, with warnings in input order. Empty on failure. */
            [[nodiscard]] wrapper::ListPtr<DiagnosticPtr> getDiagnostics() const {
                auto list = wrapper::new_List<DiagnosticPtr>(static_cast<int>(diagnostics.size()));
                for (const auto& diagnostic : diagnostics) list->add(diagnostic);
                return list;
            }
        };

        /** Shared immutable report, returned on both success and conversion failure. */
        template<class T>
        using ResultPtr = std::shared_ptr<const Result<T>>;

        /** Exports a formula referencing user definitions by name, or a root MathJSON Error. */
        [[nodiscard]] static StringPtr exportExpression(const ExpressionPtr& expression);
        /** Exports a formula with the value or conversion error in a structured result. */
        [[nodiscard]] static ResultPtr<StringPtr> exportExpressionWithDiagnostics(const ExpressionPtr& expression);

        /** Exports a closed Block with the definitions needed by the expression, or a root MathJSON Error. */
        [[nodiscard]] static StringPtr exportProgram(const ExpressionPtr& expression);
        /** Exports a closed Block with the value or conversion error in a structured result. */
        [[nodiscard]] static ResultPtr<StringPtr> exportProgramWithDiagnostics(const ExpressionPtr& expression);

        /** Imports a formula or closed Block using the default options. */
        [[nodiscard]] static ResultPtr<ExpressionPtr> importExpression(const StringPtr& json);
        /**
         * Imports a formula or closed Block using the default options and caller-supplied definitions.
         * New expression bodies use explicit multiplication, Unicode keywords and no automatic source repair.
         */
        [[nodiscard]] static ResultPtr<ExpressionPtr> importExpression(const StringPtr& json,
                const wrapper::ListPtr<PrimitiveElementPtr>& definitions);

        /** Imports from StringPtr, String, const Char*, std::string or const char*.
         * Narrow text is UTF-8. Null or invalid UTF-8 input returns INVALID_ARGUMENT.
         * Pass a list or individual definitions.
         */
        template<class Text, class... Definitions, class = ImportArguments<Text, Definitions...>>
        [[nodiscard]] static ResultPtr<ExpressionPtr> importExpression(const Text& json,
                const Definitions&... definitions) {
            return importExpression(importText(json), importDefinitions(definitions...));
        }

        /** Imports a formula or closed Block with explicitly enabled conversion options. */
        [[nodiscard]] static ResultPtr<ExpressionPtr> importExpressionWithOptions(const StringPtr& json,
                const ImportOptionsPtr& options);
        /** Imports a formula or closed Block with explicit options and caller-supplied definitions. */
        [[nodiscard]] static ResultPtr<ExpressionPtr> importExpressionWithOptions(const StringPtr& json,
                const ImportOptionsPtr& options, const wrapper::ListPtr<PrimitiveElementPtr>& definitions);

        /** Same text and definition forms as importExpression, with explicit options. */
        template<class Text, class... Definitions, class = ImportArguments<Text, Definitions...>>
        [[nodiscard]] static ResultPtr<ExpressionPtr> importExpressionWithOptions(const Text& json,
                const ImportOptionsPtr& options, const Definitions&... definitions) {
            return importExpressionWithOptions(importText(json), options, importDefinitions(definitions...));
        }

        /** Imports one Declare or DefineFunction. */
        [[nodiscard]] static ResultPtr<PrimitiveElementPtr> importDefinition(const StringPtr& json);
        /** Imports one Declare or DefineFunction with caller-supplied definitions. */
        [[nodiscard]] static ResultPtr<PrimitiveElementPtr> importDefinition(const StringPtr& json,
                const wrapper::ListPtr<PrimitiveElementPtr>& definitions);

        /** Imports a declaration using the same text and definition forms as importExpression. */
        template<class Text, class... Definitions, class = ImportArguments<Text, Definitions...>>
        [[nodiscard]] static ResultPtr<PrimitiveElementPtr> importDefinition(const Text& json,
                const Definitions&... definitions) {
            return importDefinition(importText(json), importDefinitions(definitions...));
        }

        /** Exports a supported scalar or function declaration, or a root MathJSON Error. */
        [[nodiscard]] static StringPtr exportDefinition(const PrimitiveElementPtr& definition);
        /** Exports a declaration with the value or conversion error in a structured result. */
        [[nodiscard]] static ResultPtr<StringPtr> exportDefinitionWithDiagnostics(const PrimitiveElementPtr& definition);

    private:
        MathJSON() = delete;
        static ResultPtr<StringPtr> exportExpressionWithDiagnostics(Expression& expression);
        template<class T, class Op>
        static ResultPtr<T> convert(Op&& conversion);
        static StringPtr asJson(const ResultPtr<StringPtr>& result);
    };
}

#endif
