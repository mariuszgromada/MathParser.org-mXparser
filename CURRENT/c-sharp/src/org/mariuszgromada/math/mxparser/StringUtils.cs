/*
 * @(#)StringUtils.cs        6.2.0    2026-11-13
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
using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser {

    /// <summary>A class containing all string utils.</summary>
    /// <remarks><para>Author: <b>Mariusz Gromada</b><br/>
    ///                 <a href="https://mathparser.org">MathParser.org - mXparser project page</a><br/>
    ///                 <a href="https://github.com/mariuszgromada/MathParser.org-mXparser">mXparser on GitHub</a><br/>
    ///                 <a href="https://payhip.com/INFIMA">INFIMA place to purchase a commercial MathParser.org-mXparser software license</a><br/>
    ///                 <a href="mailto:info@mathparser.org">info@mathparser.org</a><br/>
    ///                 <a href="https://scalarmath.org/">ScalarMath.org - a powerful math engine and math scripting language</a><br/>
    ///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.lite">Scalar Lite</a><br/>
    ///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.pro">Scalar Pro</a><br/>
    ///                 <a href="https://mathspace.pl">MathSpace.pl</a><br/></para><para>Version: 6.2.0</para></remarks>
    public sealed class StringUtils {
		private static readonly Regex UNICODE_PARSER_NAME = new Regex("^(" + ParserSymbol.UNICODE_NAME_REG_EXP + ")$");

		/// <summary>Function used to introduce some compatibility
		/// between JAVA and C# while regexp matching.</summary>
		/// <param name="str">String</param>
		/// <param name="pattern">Pattern (regexp)</param>
		/// <returns>True if pattern matches entirely, False otherwise</returns>
		public static bool regexMatch(String str, String pattern){
			if (str == null) return Regex.IsMatch(str, "^(" + pattern + ")$");
			int end = str.Length;
			if (end > 0 && str[end - 1] == '\n') end--;
			if (ParserSymbol.nameOnlyTokenRegExp.Equals(pattern)) return parserNameEnd(str, 0, end) == end;
			if (ParserSymbol.nameOnlyTokenOptBracketsRegExp.Equals(pattern)) return parserNameOrUnit(str, 0, end);
			if (ParserSymbol.unitOnlyTokenRegExp.Equals(pattern)) return end > 0 && str[0] == '[' && parserNameOrUnit(str, 0, end);
			if (ParserSymbol.constArgDefStrRegExp.Equals(pattern)) return parserDefinition(str, false, false, false, false);
			if (ParserSymbol.constUnitgDefStrRegExp.Equals(pattern)) return parserDefinition(str, true, false, false, false);
			if (ParserSymbol.functionDefStrRegExp.Equals(pattern)) return parserDefinition(str, false, true, false, false);
			if (ParserSymbol.function1ArgDefStrRegExp.Equals(pattern)) return parserDefinition(str, false, true, true, false);
			if (ParserSymbol.functionVariadicDefStrRegExp.Equals(pattern)) return parserDefinition(str, false, true, false, true);
			return Regex.IsMatch(str, "^(" + pattern + ")$");
		}

		internal static int parserNameEnd(String text, int start, int end) {
			if (start >= end) return -1;
			char first = text[start];
			if (!parserNameLetter(first))
				return first >= 128 && UNICODE_PARSER_NAME.IsMatch(text.Substring(start, 1)) ? start + 1 : -1;
			int pos = start + 1;
			while (pos < end) {
				char c = text[pos];
				if (!parserNameLetter(c) && !is0To9Digit(c)) break;
				pos++;
			}
			return pos;
		}

		private static bool parserNameLetter(char c) {
			return c == '_' || c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z';
		}

		private static bool parserNameOrUnit(String text, int start, int end) {
			if (start < end && text[start] == '[')
				return text[end - 1] == ']' && parserNameEnd(text, start + 1, end - 1) == end - 1;
			return parserNameEnd(text, start, end) == end;
		}

		private static bool parserDefinition(String text, bool unit, bool function, bool unary, bool variadic) {
			int equal = text.IndexOf('=');
			if (equal < 0 || !parserDefinitionBody(text, equal + 1)) return false;
			int start = skipPatternSpace(text, 0, equal);
			int end = equal;
			while (end > start && patternSpace(text[end - 1])) end--;
			if (!function) return unit ? parserNameOrUnit(text, start, end) : parserNameEnd(text, start, end) == end;

			int pos = parserNameEnd(text, start, end);
			if (pos < 0) return false;
			pos = skipPatternSpace(text, pos, end);
			if (pos >= end || text[pos++] != '(' || text[end - 1] != ')') return false;
			end--;
			pos = skipPatternSpace(text, pos, end);
			if (variadic)
				return end - pos >= 3 && String.CompareOrdinal(text, pos, "...", 0, 3) == 0 && skipPatternSpace(text, pos + 3, end) == end;

			int count = 0;
			while (pos < end) {
				int nameEnd = parserNameEnd(text, pos, end);
				if (nameEnd < 0) return false;
				count++;
				pos = skipPatternSpace(text, nameEnd, end);
				if (pos == end) return !unary || count == 1;
				if (text[pos++] != ',') return false;
				pos = skipPatternSpace(text, pos, end);
			}
			return false;
		}

		private static bool parserDefinitionBody(String text, int begin) {
			int end = text.Length;
			int start = skipPatternSpace(text, begin, end);
			if (start == end) {
				// A body containing only whitespace still needs one character matched by '.'.
				for (int i = begin; i < end; i++)
					if (text[i] != '\n') return true;
				return false;
			}
			while (patternSpace(text[end - 1])) end--;
			for (int i = start; i < end; i++) {
				char c = text[i];
				if (c == '\n') return false;
			}
			return true;
		}

		private static int skipPatternSpace(String text, int pos, int end) {
			while (pos < end && patternSpace(text[pos])) pos++;
			return pos;
		}

		private static bool patternSpace(char c) {
			return Char.IsWhiteSpace(c);
		}

		// Call only for a decimal spelling already validated by the lexer. Older runtimes
		// return false on overflow where newer runtimes return signed infinity.
		internal static double parseDecimalLiteral(String text) {
			double value;
			if (Double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return value;
			return text[0] == '-' ? Double.NegativeInfinity : Double.PositiveInfinity;
		}
        internal static String surroundBrackets(String str) {
            return StringInvariant.LEFT_BRACKET + str + StringInvariant.RIGHT_BRACKET;
        }
        internal static String surroundBracketsAddSpace(String str) {
            return surroundBrackets(str) + StringInvariant.SPACE;
        }
        internal static String surroundSquareBrackets(String str) {
            return StringInvariant.LEFT_SQUARE_BRACKET + str + StringInvariant.RIGHT_SQUARE_BRACKET;
        }
        internal static String surroundSquareBracketsAddSpace(String str) {
            return surroundSquareBrackets(str) + StringInvariant.SPACE;
        }
        internal static String surroundApostrophe(String str) {
            return StringInvariant.APOSTROPHE + str + StringInvariant.APOSTROPHE;
        }
        internal static String surroundApostropheAddSpace(String str) {
            return surroundApostrophe(str) + StringInvariant.SPACE;
        }
        internal static String surroundQuote(String str) {
            return StringInvariant.QUOTE + str + StringInvariant.QUOTE;
        }
        internal static String surroundQuoteAddSpace(String str) {
            return surroundQuote(str) + StringInvariant.SPACE;
        }
        internal static String trimNotNull(String str) {
            if (str != null) return str.Trim();
            else return StringInvariant.EMPTY;
        }
        internal static String stringConcatenateMaxLength(String str1, String str2, int maxLength) {
            if (maxLength == 0 || (long) str1.Length + str2.Length <= maxLength)
                return str1 + str2;
            return stringConcatenateMaxLength(maxLength, str1, str2);
        }

        internal static String stringConcatenateMaxLength(int maxLength, params String[] parts) {
            long length = 0;
            foreach (String part in parts)
                length += (part ?? String.Empty).Length;
            if (maxLength == 0 || length <= maxLength) {
                if (length > Int32.MaxValue) throw new ArithmeticException();
                StringBuilder result = new StringBuilder((int) length);
                foreach (String part in parts)
                    result.Append(part);
                return result.ToString();
            }

            String marker = StringModel.STRING_RESOURCES.MAXIMUM_ERROR_MESSAGE_LENGTH_EXCEEDED;
            if (String.IsNullOrEmpty(marker))
                marker = StringInvariant.DOTS;
            marker = diagnosticPrefix(marker, scaledDiagnosticMaximumLength(maxLength, 8));
            int headLength = maxLength / 3;
            int tailLength = maxLength - headLength - marker.Length - 2 * StringInvariant.NEW_LINE.Length;
            StringBuilder bounded = new StringBuilder(maxLength);
            if (headLength == 0 || tailLength <= 0) {
                appendDiagnosticRange(bounded, length - maxLength, length, parts);
                if (Char.IsLowSurrogate(bounded[0]))
                    bounded[0] = '\ufffd';
                return bounded.ToString();
            }
            appendDiagnosticRange(bounded, 0, headLength, parts);
            if (Char.IsHighSurrogate(bounded[headLength - 1]))
                bounded[headLength - 1] = '\ufffd';
            bounded.Append(StringInvariant.NEW_LINE).Append(marker).Append(StringInvariant.NEW_LINE);
            int tailStart = bounded.Length;
            appendDiagnosticRange(bounded, length - tailLength, length, parts);
            if (Char.IsLowSurrogate(bounded[tailStart]))
                bounded[tailStart] = '\ufffd';
            return bounded.ToString();
        }

        private static void appendDiagnosticRange(StringBuilder result, long start, long end, String[] parts) {
            long offset = 0;
            foreach (String part in parts) {
                String text = part ?? String.Empty;
                long next = offset + text.Length;
                if (next > start && offset < end) {
                    int copyStart = (int) Math.Max(0, start - offset);
                    int copyEnd = (int) Math.Min(text.Length, end - offset);
                    result.Append(text, copyStart, copyEnd - copyStart);
                }
                if (next >= end)
                    return;
                offset = next;
            }
        }

        internal static String diagnosticPrefix(String text, int maxLength) {
            if (text == null || maxLength == 0 || text.Length <= maxLength)
                return text;
            if (maxLength <= StringInvariant.DOTS.Length) {
                if (Char.IsHighSurrogate(text[maxLength - 1]))
                    return text.Substring(0, maxLength - 1) + '\ufffd';
                return text.Substring(0, maxLength);
            }
            int end = maxLength - StringInvariant.DOTS.Length;
            if (Char.IsHighSurrogate(text[end - 1]))
                end--;
            return text.Substring(0, end) + StringInvariant.DOTS;
        }
        internal static int scaledDiagnosticMaximumLength(int maxLength, int divisor) {
            return maxLength == 0 ? 0 : Math.Max(1, maxLength / divisor);
        }
        internal static String getSimpleName(Object obj) {
            if (obj == null)
                return "<NULL>";
            else
                return obj.GetType().Name;
        }
        internal static bool isUnicodeName(char c) {
            switch (c) {
                case 'α':
                case 'β':
                case 'γ':
                case 'δ':
                case 'ε':
                case 'ζ':
                case 'η':
                case 'θ':
                case 'ι':
                case 'κ':
                case 'λ':
                case 'μ':
                case 'ν':
                case 'ξ':
                case 'ο':
                case 'π':
                case 'ρ':
                case 'ς':
                case 'σ':
                case 'τ':
                case 'υ':
                case 'φ':
                case 'χ':
                case 'ψ':
                case 'ω':
                case 'Α':
                case 'Β':
                case 'Γ':
                case 'Δ':
                case 'Ε':
                case 'Ζ':
                case 'Η':
                case 'Θ':
                case 'Ι':
                case 'Κ':
                case 'Λ':
                case 'Μ':
                case 'Ν':
                case 'Ξ':
                case 'Ο':
                case 'Π':
                case 'Ρ':
                case 'Σ':
                case 'Τ':
                case 'Υ':
                case 'Φ':
                case 'Χ':
                case 'Ψ':
                case 'Ω':
                case '∑':
                case '∏':
                case 'ℿ':
                case '∆':
                case '∇':
                case '∫':
                case 'ℼ':
                case 'ℇ':
                case 'ⅇ':
                case 'ℯ':
                case '∂':
                    return true;
            }
            return false;
        }
        internal static bool isUnicodeOperator(char c) {
            switch (c) {
                case '∜':
                case '∛':
                case '√':
                case '⊻':
                case '⊽':
                case '⊼':
                case '⇔':
                case '⇍':
                case '⇏':
                case '⇐':
                case '⇒':
                case '¬':
                case '∧':
                case '∨':
                case '⋝':
                case '≥':
                case '⋜':
                case '≤':
                case '≠':
                case '÷':
                case '∙':
                case '⨉':
                case '×':
                    return true;
            }
            return false;
        }
        internal static bool isNotSpecialChar(char c) {
            switch (c) {
                case '+':
                case '-':
                case '*':
                case '/':
                case '^':
                case ',':
                case ';':
                case '(':
                case ')':
                case '|':
                case '&':
                case '=':
                case '>':
                case '<':
                case '~':
                case '\\':
                case '#':
                case '@':
                case ']':
                case '[':
                case ':':
                    return false;
            }
            return !isUnicodeOperator(c);
        }
        internal static bool is0To9Digit(char c) {
            switch (c) {
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                    return true;
            }
            return false;
        }
        internal static bool canBeSeparatingChar(char c) {
            switch (c) {
                case '?':
                case ' ':
                case ',':
                case ';':
                case '|':
                case '&':
                case '+':
                case '-':
                case '*':
                case '\\':
                case '/':
                case '(':
                case ')':
                case '=':
                case '>':
                case '<':
                case '~':
                case '^':
                case '#':
                case '%':
                case '@':
                case '!':
                case '[':
                case ']':
                case ':':
                    return true;
            }
            return isUnicodeOperator(c);
        }
        internal static bool isBlankChar(char c) {
            switch (c) {
                case ' ':
                case '\n':
                case '\r':
                case '\t':
                case '\f':
                    return true;
            }
            return false;
        }
		internal static bool charIsLeftParenthesis(String str, int pos) {
			int len = str.Length;
			if (pos >= len) return false;
			return str[pos] == '(';
		}
        internal static String repeatString(String str, int times) {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < times; i++)
                result.Append(str);
            return result.ToString();
        }
        /*
		 * Text adjusting.
		 */
        internal static String getLeftSpaces(String maxStr, String str) {
            if (str.Length >= maxStr.Length) return str;
            return repeatString(StringInvariant.SPACE, maxStr.Length - str.Length) + str;
        }
        /*
		 * Text adjusting.
		 */
        internal static String getRightSpaces(String maxStr, String str) {
            if (str.Length >= maxStr.Length) return str;
            return str + repeatString(StringInvariant.SPACE, maxStr.Length - str.Length);
        }
        internal static void consolePrintln() {
            Console.WriteLine();
        }
        internal static void consolePrintln(Object o) {
            Console.WriteLine(o);
        }
        internal static void errorPrintln() {
            Console.Error.WriteLine();
        }
        internal static void errorPrintln(Object o) {
            Console.Error.WriteLine(o);
        }
        internal static String cleanForHtml(String text) {
            return text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        }
        internal static String cleanForMarkdownLine(String text) {
            return text.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ');
        }
        internal static String cleanForMarkdown(String text) {
            return cleanForMarkdownLine(text).Replace("\\", "\\\\").Replace("|", "\\|");
        }
        internal static String cleanForJson(String text) {
            if (text == null) return StringInvariant.EMPTY;
            int start = 0;
            while (start < text.Length) {
                char ch = text[start];
                if (ch < 0x20 || ch == '"' || ch == '\\') break;
                start++;
            }
            if (start == text.Length) return text;

            StringBuilder escaped = new StringBuilder(text.Length);
            escaped.Append(text, 0, start);
            String hex = "0123456789abcdef";
            for (int i = start; i < text.Length; i++) {
                char ch = text[i];
                switch (ch) {
                    case '"': escaped.Append("\\\""); break;
                    case '\\': escaped.Append("\\\\"); break;
                    case '\b': escaped.Append("\\b"); break;
                    case '\f': escaped.Append("\\f"); break;
                    case '\n': escaped.Append("\\n"); break;
                    case '\r': escaped.Append("\\r"); break;
                    case '\t': escaped.Append("\\t"); break;
                    default:
                        if (ch < 0x20) escaped.Append("\\u00").Append(hex[ch >> 4]).Append(hex[ch & 15]);
                        else escaped.Append(ch);
                        break;
                }
            }
            return escaped.ToString();
        }
        internal static void stringBuilderPartsAppend(StringBuilder stringBuilder, params String[] partsToAppend) {
            foreach (String part in partsToAppend) {
                stringBuilder.Append(part);
            }
        }
        internal static void stringBuilderLinesAppend(StringBuilder stringBuilder, params String[] linesToAppend) {
            foreach (String line in linesToAppend) {
                stringBuilder.Append(line);
                stringBuilder.Append(StringInvariant.NEW_LINE);
            }
        }
        internal static void stringBuilderPartsAppendDelimited(
                String partTagLeft
                ,String partTagRight
                ,String delimiter
                ,bool clearForHtml
                ,bool clearForMarkdown
                ,bool clearForJson
                ,StringBuilder stringBuilder
                ,params String[] partsToAppend
        ) {
            int n = 0;
            foreach (String part in partsToAppend) {
                n++;
                if (n > 1) stringBuilder.Append(delimiter);
                stringBuilder.Append(partTagLeft);

                String partFinal = part;
                if (clearForHtml)
                    partFinal = cleanForHtml(partFinal);
                if (clearForMarkdown)
                    partFinal = cleanForMarkdown(partFinal);

                if (clearForJson)
                    partFinal = cleanForJson(partFinal);

                stringBuilder.Append(partFinal);

                stringBuilder.Append(partTagRight);
            }
        }
        internal static void stringBuilderPartsAppendDelimited(String partQuote, String delimiter, StringBuilder stringBuilder, params String[] partsToAppend) {
            String doubledQuote = partQuote + partQuote;
            bool escapeQuote = partQuote != null && partQuote.Length != 0;
            int n = 0;
            foreach (String part in partsToAppend) {
                if (++n > 1) stringBuilder.Append(delimiter);
                stringBuilder.Append(partQuote);
                stringBuilder.Append(escapeQuote && part != null ? part.Replace(partQuote, doubledQuote) : part);
                stringBuilder.Append(partQuote);
            }
        }
        internal static void stringBuilderPartsAppendDelimitedRow(
                String partTagLeft
                ,String partTagRight
                ,String delimiter
                ,String rowBeforeTag
                ,String rowAfterTag
                ,bool clearForHtml
                ,bool clearForMarkdown
                ,bool clearForJson
                ,StringBuilder stringBuilder
                ,params String[] partsToAppend
        ) {
            bool tagBefore = rowBeforeTag == null || rowBeforeTag.Length > 0;
            bool tagAfter = rowAfterTag == null || rowAfterTag.Length > 0;

            if (tagBefore) stringBuilder.Append(rowBeforeTag);
            stringBuilderPartsAppendDelimited(partTagLeft, partTagRight, delimiter, clearForHtml, clearForMarkdown, clearForJson, stringBuilder, partsToAppend);
            if (tagAfter) stringBuilder.Append(rowAfterTag);
        }
        internal static void stringBuilderPartsAppendDelimitedRow(
                String partQuote
                ,String delimiter
                ,bool newLineBefore
                ,bool clearForHtml
                ,bool clearForMarkdown
                ,bool clearForJson
                ,StringBuilder stringBuilder
                ,params String[] partsToAppend
        ) {
            if (newLineBefore)
                stringBuilderPartsAppendDelimitedRow(partQuote, partQuote, delimiter, StringInvariant.NEW_LINE, StringInvariant.EMPTY, clearForHtml, clearForMarkdown, clearForJson, stringBuilder, partsToAppend);
            else
                stringBuilderPartsAppendDelimitedRow(partQuote, partQuote, delimiter, StringInvariant.EMPTY, StringInvariant.EMPTY, clearForHtml, clearForMarkdown, clearForJson, stringBuilder, partsToAppend);
        }
        internal static void stringBuilderPartsAppendDelimitedRow(
                String partQuote
                ,String delimiter
                ,bool newLineBefore
                ,StringBuilder stringBuilder
                ,params String[] partsToAppend
        ) {
            if (newLineBefore) stringBuilder.Append(StringInvariant.NEW_LINE);
            stringBuilderPartsAppendDelimited(partQuote, delimiter, stringBuilder, partsToAppend);
        }

        private const String HTML_TD_START_TAG = "<td>";
        private const String HTML_TD_END_TAG = "</td>";
        private const String HTML_TH_START_TAG = "<th>";
        private const String HTML_TH_END_TAG = "</th>";
        private const String HTML_TR_START_TAG = "<tr>";
        private static readonly String HTML_TR_END_TAG = "</tr>" + StringInvariant.NEW_LINE;

        internal static void stringBuilderPartsAppendHtmlTableRow(StringBuilder stringBuilder, params String[] partsToAppend) {
            stringBuilderPartsAppendDelimitedRow(
                    HTML_TD_START_TAG
                    ,HTML_TD_END_TAG
                    ,StringInvariant.EMPTY
                    , HTML_TR_START_TAG
                    ,HTML_TR_END_TAG
                    ,true
                    ,false
                    ,false
                    ,stringBuilder
                    ,partsToAppend
            );
        }

        internal static void stringBuilderPartsAppendHtmlTableHead(StringBuilder stringBuilder, params String[] partsToAppend) {
            stringBuilderPartsAppendDelimitedRow(
                    HTML_TH_START_TAG
                    ,HTML_TH_END_TAG
                    ,StringInvariant.EMPTY
                    ,HTML_TR_START_TAG
                    ,HTML_TR_END_TAG
                    ,true
                    ,false
                    ,false
                    ,stringBuilder
                    ,partsToAppend);
        }
        private const String MARKDOWN_DELIMITER = "|";
        private const String MARKDOWN_ROW_BEFORE_TAG = "|";
        private static readonly String MARKDOWN_ROW_AFTER_TAG = "|" + StringInvariant.NEW_LINE;
        private const String MARKDOWN_HEADER_TAG = "---";
        internal static void stringBuilderPartsAppendMarkdownTableRow(StringBuilder stringBuilder, params String[] partsToAppend) {
            stringBuilderPartsAppendDelimitedRow(
                    StringInvariant.EMPTY
                    ,StringInvariant.EMPTY
                    ,MARKDOWN_DELIMITER
                    ,MARKDOWN_ROW_BEFORE_TAG
                    ,MARKDOWN_ROW_AFTER_TAG
                    ,false
                    ,true
                    ,false
                    ,stringBuilder
                    ,partsToAppend
            );
        }

        internal static void stringBuilderPartsAppendMarkdownTableHead(bool addHeader, StringBuilder stringBuilder, params String[] partsToAppend) {
            if (!addHeader) {
                String[] mdTableEmptyHeader = new String[partsToAppend.Length];
                for (int i = 0; i < mdTableEmptyHeader.Length; i++)
                    mdTableEmptyHeader[i] = "   ";
                stringBuilderPartsAppendDelimitedRow(
                        StringInvariant.EMPTY
                        ,StringInvariant.EMPTY
                        ,MARKDOWN_DELIMITER
                        ,MARKDOWN_ROW_BEFORE_TAG
                        ,MARKDOWN_ROW_AFTER_TAG
                        ,false
                        ,false
                        ,false
                        ,stringBuilder
                        ,mdTableEmptyHeader
                );
            } else
                stringBuilderPartsAppendDelimitedRow(
                        StringInvariant.EMPTY
                        ,StringInvariant.EMPTY
                        ,MARKDOWN_DELIMITER
                        ,MARKDOWN_ROW_BEFORE_TAG
                        ,MARKDOWN_ROW_AFTER_TAG
                        ,false
                        ,true
                        ,false
                        ,stringBuilder
                        ,partsToAppend
                );

            String[] mdTableStructure = new String[partsToAppend.Length];
            for (int i = 0; i < mdTableStructure.Length; i++)
                mdTableStructure[i] = MARKDOWN_HEADER_TAG;

            stringBuilderPartsAppendDelimitedRow(
                    StringInvariant.EMPTY
                    ,StringInvariant.EMPTY
                    ,MARKDOWN_DELIMITER
                    ,MARKDOWN_ROW_BEFORE_TAG
                    ,MARKDOWN_ROW_AFTER_TAG
                    ,false
                    ,false
                    ,false
                    ,stringBuilder
                    ,mdTableStructure
            );
        }

        internal const String JSON_ROW_INDENTATION_TAG = "  ";
        private static readonly String JSON_PART_INDENTATION_TAG = JSON_ROW_INDENTATION_TAG + JSON_ROW_INDENTATION_TAG;
        private static readonly String JSON_ROW_BEFORE_TAG = StringInvariant.NEW_LINE
                + JSON_ROW_INDENTATION_TAG
                + StringInvariant.LEFT_CURLY_BRACKET
                + StringInvariant.NEW_LINE
                ;
        private static readonly String JSON_ROW_AFTER_TAG = StringInvariant.NEW_LINE
                        + JSON_ROW_INDENTATION_TAG
                        + StringInvariant.RIGHT_CURLY_BRACKET
                ;
        private static readonly String JSON_PART_DELIMITER = StringInvariant.COMMA + StringInvariant.NEW_LINE;
        internal static void stringBuilderPartsAppendJsonRow(StringBuilder stringBuilder, params String[] partsToAppend) {
            stringBuilderPartsAppendDelimitedRow(
                    JSON_PART_INDENTATION_TAG
                    ,StringInvariant.EMPTY
                    ,JSON_PART_DELIMITER
                    ,JSON_ROW_BEFORE_TAG
                    ,JSON_ROW_AFTER_TAG
                    ,false
                    ,false
                    ,false
                    ,stringBuilder
                    ,partsToAppend
            );
        }
        internal static String cleanNewLineAtTheEnd(String str) {
            int length = str.Length;

            if (length == 0)
                return str;

            if (str.EndsWith(StringInvariant.NEW_LINE))
                return str.Substring(0, length - StringInvariant.NEW_LINE.Length);

            return str;
        }
		/// <summary>Converts integer number to hex string (plain text)</summary>
		/// <param name="number">Integer number</param>
		/// <returns>Hex string (i.e. FF23)</returns>
		public static String numberToHexString(int number) {
			return number.ToString("X");
		}
		/// <summary>Converts long number to hex string (plain text)</summary>
		/// <param name="number">Long number</param>
		/// <returns>Hex string (i.e. FF23)</returns>
		public static String numberToHexString(long number) {
			return number.ToString("X");
		}
		/// <summary>Converts (long)double number to hex string (plain text)</summary>
		/// <param name="number">Double number</param>
		/// <returns>Hex string (i.e. FF23)</returns>
		public static String numberToHexString(double number) {
			return numberToHexString((long)number);
		}
		/// <summary>Converts hex string into ASCII string, where each letter is
		/// represented by two hex digits (byte) from the hex string.</summary>
		/// <param name="hexString">Hex string (i.e. 48656C6C6F)</param>
		/// <returns>ASCII string (i.e. '48656C6C6F' = 'Hello')</returns>
		public static String hexString2AsciiString(String hexString) {
			if (hexString == null || hexString.Length % 2 != 0) return StringInvariant.EMPTY;
			StringBuilder asciiString = new StringBuilder(hexString.Length / 2);
			for (int i = 0; i < hexString.Length; i += 2) {
				int high = mathcollection.NumberTheory.digitIndex(hexString[i]);
				int low = mathcollection.NumberTheory.digitIndex(hexString[i + 1]);
				if (high < 0 || high >= 16 || low < 0 || low >= 16) return StringInvariant.EMPTY;
				asciiString.Append((char)(high * 16 + low));
			}
			return asciiString.ToString();
		}

		private static String numericHexToAsciiString(String hexString) {
			if (hexString.Length % 2 != 0) hexString = "0" + hexString;
			return hexString2AsciiString(hexString);
		}

		/// <summary>Converts number into ASCII string, where each letter is
		/// represented by two hex digits (byte) from the hex representation
		/// of the original number</summary>
		/// <param name="number">Integer number (i.e. 310939249775 = '48656C6C6F')</param>
		/// <returns>ASCII string (i.e. '48656C6C6F' = 'Hello')</returns>
		public static String numberToAsciiString(int number) {
			return numericHexToAsciiString(numberToHexString(number));
		}
		/// <summary>Converts number into ASCII string, where each letter is
		/// represented by two hex digits (byte) from the hex representation
		/// of the original number</summary>
		/// <param name="number">Long number (i.e. 310939249775 = '48656C6C6F')</param>
		/// <returns>ASCII string (i.e. '48656C6C6F' = 'Hello')</returns>
		public static String numberToAsciiString(long number) {
			return numericHexToAsciiString(numberToHexString(number));
		}
		/// <summary>Converts (long)double number into ASCII string, where each letter is
		/// represented by two hex digits (byte) from the hex representation
		/// of the original number cast to long type.</summary>
		/// <param name="number">Double number (i.e. 310939249775 = '48656C6C6F')</param>
		/// <returns>ASCII string (i.e. '48656C6C6F' = 'Hello')</returns>
		public static String numberToAsciiString(double number) {
			return numericHexToAsciiString(numberToHexString(number));
		}
        /// <summary>Counts non-overlapping, case-sensitive occurrences of a substring.</summary>
        /// <param name="str">The text to search.</param>
        /// <param name="toFind">The literal substring to count.</param>
        /// <returns>The count; -1 if either input is null, or 0 for an empty input or substring.</returns>
        public static int countOccurrences(String str, String toFind) {
            if (str == null || toFind == null) return -1;
            int strLen = str.Length;
            int toFindLen = toFind.Length;
            if (strLen == 0 || toFindLen == 0 || toFindLen > strLen) return 0;
            return (strLen - str.Replace(toFind, StringInvariant.EMPTY).Length) / toFindLen;
        }
        /// <summary>Counts lines separated by a newline character, including an empty trailing line.</summary>
        /// <param name="text">The text to inspect.</param>
        /// <returns>The line count; 0 for empty text, or -1 for null.</returns>
        public static int countLines(String text) {
            if (text == null) return -1;
            if (text.Length == 0) return 0;
            return countOccurrences(text, "\n") + 1;
        }
    }
}
