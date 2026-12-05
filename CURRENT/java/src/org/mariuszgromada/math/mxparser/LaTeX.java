/*
 * @(#)LaTeX.java        6.2.0    2026-12-01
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

package org.mariuszgromada.math.mxparser;

/**
 * Converts between mathematical LaTeX fragments and mXparser expressions or definitions.
 *
 * @since 6.2.0
 */
public final class LaTeX {
    /**
     * Exports an expression without math-mode delimiters.
     * Uses the expression's tokenization and extension metadata without evaluating it.
     *
     * @param expression the expression to export
     * @return the LaTeX fragment, or an empty string for empty input
     * @throws IllegalArgumentException if the expression is null
     * @throws IllegalStateException if the expression cannot be rendered or a resource limit is exceeded
     */
    public static String exportExpression(Expression expression) {
        if (expression == null) throw new IllegalArgumentException("Expression must not be null");
        try {
            return LaTeXUtils.exportExpression(expression);
        } catch (LaTeXUtils.ExportFailure failure) {
            throw new IllegalStateException(failure.getMessage());
        }
    }

    /**
     * Exports an expression without math-mode delimiters and reports conversion errors.
     *
     * @param expression the expression to export
     * @return the LaTeX fragment or one diagnostic
     */
    public static Result<String> exportExpressionWithDiagnostics(Expression expression) {
        if (expression == null)
            return error("INVALID_ARGUMENT", StringModel.getStringResources().LATEX_INVALID_ARGUMENT, -1);
        if (expression.getExpressionString() == null)
            return error("INVALID_MXPARSER_SOURCE", StringModel.getStringResources().LATEX_INVALID_MXPARSER_SOURCE, -1);
        try {
            return new Result<>(LaTeXUtils.exportExpression(expression), null);
        } catch (LaTeXUtils.ExportFailure failure) {
            StringResources resources = StringModel.getStringResources();
            if (failure.resourceLimit)
                return error("RESOURCE_LIMIT", resources.LATEX_RESOURCE_LIMIT, failure.tokenIndex);
            return error("INVALID_MXPARSER_SOURCE", resources.LATEX_INVALID_MXPARSER_SOURCE, failure.tokenIndex);
        } catch (Exception failure) {
            return error("INVALID_MXPARSER_SOURCE", StringModel.getStringResources().LATEX_INVALID_MXPARSER_SOURCE, -1);
        }
    }

    /**
     * Imports a scalar LaTeX formula.
     * @param latex the formula, with optional math-mode delimiters
     * @param definitions optional native elements referenced by the formula
     * @return a lexically valid expression or one diagnostic
     */
    public static Result<Expression> importExpression(String latex, PrimitiveElement... definitions) {
        try {
            return new Result<>(LaTeXUtils.Import.expression(latex, definitions), null);
        } catch (LaTeXUtils.Import.Failure failure) {
            return importError(failure);
        } catch (Exception failure) {
            return invalidImport();
        }
    }

    /**
     * Imports one argument, function or bracketed constant declaration.
     * @param latex the declaration
     * @param definitions optional native elements referenced by the body
     * @return the declared element or one diagnostic
     */
    public static Result<PrimitiveElement> importDefinition(String latex, PrimitiveElement... definitions) {
        return importDefinition(latex, PrimitiveElement.class, definitions);
    }

    /**
     * Imports one free or dependent argument declaration.
     * @param latex the declaration
     * @param definitions optional native elements referenced by the body
     * @return the declared argument or one diagnostic
     */
    public static Result<Argument> importArgument(String latex, PrimitiveElement... definitions) {
        return importDefinition(latex, Argument.class, definitions);
    }

    /**
     * Imports one function declaration.
     * @param latex the declaration
     * @param definitions optional native elements referenced by the body
     * @return the declared function or one diagnostic
     */
    public static Result<Function> importFunction(String latex, PrimitiveElement... definitions) {
        return importDefinition(latex, Function.class, definitions);
    }

    /**
     * Imports one bracketed constant declaration.
     * @param latex the declaration
     * @param definitions optional native elements
     * @return the declared constant or one diagnostic
     */
    public static Result<Constant> importConstant(String latex, PrimitiveElement... definitions) {
        return importDefinition(latex, Constant.class, definitions);
    }

    private static <T extends PrimitiveElement> Result<T> importDefinition(String latex, Class<T> type,
                                                                           PrimitiveElement[] definitions) {
        try {
            return new Result<>(LaTeXUtils.Import.definition(latex, type, definitions), null);
        } catch (LaTeXUtils.Import.Failure failure) {
            return importError(failure);
        } catch (Exception failure) {
            return invalidImport();
        }
    }

    private static <T> Result<T> importError(LaTeXUtils.Import.Failure failure) {
        StringResources resources = StringModel.getStringResources();
        String message;
        switch (failure.code) {
            case INVALID_ARGUMENT: message = resources.LATEX_INVALID_ARGUMENT; break;
            case UNSUPPORTED_NOTATION: message = resources.LATEX_UNSUPPORTED_NOTATION; break;
            case AMBIGUOUS_NOTATION: message = resources.LATEX_AMBIGUOUS_NOTATION; break;
            case RESOURCE_LIMIT: message = resources.LATEX_RESOURCE_LIMIT; break;
            default: message = resources.LATEX_INVALID_SYNTAX;
        }
        return new Result<>(null, new Diagnostic(failure.code.name(), message, failure.offset, failure.end, -1));
    }

    private static <T> Result<T> invalidImport() {
        return new Result<>(null, new Diagnostic("INVALID_SYNTAX", StringModel.getStringResources().LATEX_INVALID_SYNTAX,
                -1, -1, -1));
    }

    private static Result<String> error(String code, String message, int tokenIndex) {
        return new Result<>(null, new Diagnostic(code, message, -1, -1, tokenIndex));
    }

    /**
     * Outcome of a LaTeX conversion.
     * @param <T> the successful value type
     */
    public static final class Result<T> {
        private final T value;
        private final Diagnostic error;

        private Result(T value, Diagnostic error) {
            this.value = value;
            this.error = error;
        }

        /** @return whether conversion succeeded */
        public boolean isSuccess() { return error == null; }

        /** @return the converted value, or null on failure */
        public T getValue() { return value; }

        /** @return the conversion error, or null on success */
        public Diagnostic getError() { return error; }
    }

    /** An immutable error produced during LaTeX conversion. */
    public static final class Diagnostic {
        private final String code;
        private final String message;
        private final int offset;
        private final int endOffset;
        private final int tokenIndex;

        private Diagnostic(String code, String message, int offset, int endOffset, int tokenIndex) {
            this.code = code;
            this.message = message == null ? StringInvariant.EMPTY : message;
            this.offset = offset;
            this.endOffset = endOffset;
            this.tokenIndex = tokenIndex;
        }

        /** @return the stable diagnostic code */
        public String getCode() { return code; }

        /** @return the message from the active string resources, possibly empty */
        public String getMessage() { return message; }

        /** @return the zero-based UTF-16 input offset, or -1 if unavailable */
        public int getOffset() { return offset; }

        /** @return the exclusive UTF-16 input end offset, or -1 if unavailable */
        public int getEndOffset() { return endOffset; }

        /** @return the zero-based mXparser token index, or -1 if unavailable */
        public int getTokenIndex() { return tokenIndex; }
    }

    private LaTeX() {}
}
