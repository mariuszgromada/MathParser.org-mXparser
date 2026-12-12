/*
 * @(#)StringResourcesKorean.cpp        6.2.0    2026-12-03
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

#include "org/mariuszgromada/math/mxparser/StringResourcesKorean.hpp"
// --------------------------------------------------------------------------
#include "org/mariuszgromada/math/mxparser/StringInvariant.hpp"

namespace org::mariuszgromada::math::mxparser {
	using namespace org::mariuszgromada::math::mxparser::stringutils;

	API_VISIBLE StringResourcesKorean::StringResourcesKorean() {
		USER_LANGUAGE = S(UTF("한국어"));
		// LaTeX diagnostics
		LATEX_INVALID_ARGUMENT = S(UTF("잘못된 LaTeX 변환 인수"));
		LATEX_RESOURCE_LIMIT = S(UTF("LaTeX 변환 리소스 한도 초과"));
		LATEX_INVALID_MXPARSER_SOURCE = S(UTF("LaTeX로 내보낼 mXparser 식이 잘못되었습니다"));
		LATEX_INVALID_SYNTAX = S(UTF("잘못된 LaTeX 구문"));
		LATEX_UNSUPPORTED_NOTATION = S(UTF("지원되지 않는 LaTeX 표기"));
		LATEX_AMBIGUOUS_NOTATION = S(UTF("여러 가지로 해석할 수 있는 LaTeX 표기"));

		// MathJSON diagnostics
		MATHJSON_INVALID_ARGUMENT = S(UTF("잘못된 MathJSON 변환 인수"));
		MATHJSON_INVALID_JSON = S(UTF("잘못된 JSON 구문"));
		MATHJSON_INVALID_SHAPE = S(UTF("잘못된 MathJSON 구조"));
		MATHJSON_INPUT_ERROR_NODE = S(UTF("MathJSON 입력의 루트가 Error 노드입니다"));
		MATHJSON_INVALID_NAME = S(UTF("잘못된 MathJSON 이름: {0}"));
		MATHJSON_NAME_COLLISION = S(UTF("MathJSON 변환 중 이름 충돌"));
		MATHJSON_UNRESOLVED_REFERENCE = S(UTF("정의가 없습니다: {0}"));
		MATHJSON_EXTERNAL_DEFINITION = S(UTF("식에 외부 정의가 필요합니다: {0}"));
		MATHJSON_MXPARSER_EXTENSION = S(UTF("mXparser 전용 연산 또는 참조: {0}"));
		MATHJSON_WRONG_ARGUMENT_COUNT = S(UTF("{0}의 인수 개수가 잘못되었습니다"));
		MATHJSON_UNSUPPORTED_CONSTRUCT = S(UTF("지원되지 않는 MathJSON 구문 요소"));
		MATHJSON_UNSUPPORTED_NUMBER = S(UTF("MathJSON 변환에서 지원되지 않는 수"));
		MATHJSON_UNSUPPORTED_DEFINITION = S(UTF("MathJSON 변환에서 지원되지 않는 정의 또는 바인딩"));
		MATHJSON_BUILTIN_SPELLING_UNAVAILABLE = S(UTF("기본 제공 요소의 표기를 사용할 수 없습니다: {0}"));
		MATHJSON_INVALID_MXPARSER_SOURCE = S(UTF("잘못된 mXparser 식"));
		MATHJSON_EMISSION_MISMATCH = S(UTF("MathJSON 변환에서 원래 식을 보존할 수 없습니다"));
		MATHJSON_RESOURCE_LIMIT = S(UTF("MathJSON 변환 한도를 초과했습니다({0})"));
		MATHJSON_UNIT_PROJECTED_TO_SCALAR = S(UTF("물리량을 미터로 환산했습니다"));
		// -------------------------------------------------
		STARTING_SYNTAX_CHECK = S(UTF("구문 검사를 시작합니다..."));
		NO_ERRORS_DETECTED = S(UTF("오류가 발견되지 않았습니다."));
		NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION = S(UTF("인수 정의에서 오류가 발견되지 않았습니다."));
		NO_ERRORS_DETECTED_IN_RECURSIVE_ARGUMENT_DEFINITION = S(UTF("재귀 인수 정의에서 오류가 발견되지 않았습니다."));
		NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION = S(UTF("함수 정의에서 오류가 발견되지 않았습니다."));
		NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION = S(UTF("상수 정의에서 오류가 발견되지 않았습니다."));
		LEXICAL_ERROR_HAS_BEEN_FOUND = S(UTF("어휘 분석 오류가 발견되었습니다."));
		ERRORS_HAVE_BEEN_FOUND = S(UTF("오류가 발견되었습니다."));
		ALREADY_CHECKED_NO_ERRORS = S(UTF("이미 구문 검사를 마쳤으며 오류가 없었습니다."));
		SYNTAX_STATUS_UNKNOWN = S(UTF("구문 검사 상태를 알 수 없습니다."));
		PROBLEM_WITH_EXPRESSION_SYNTAX = S(UTF("식의 구문에 문제가 있습니다."));
		// -------------------------------------------------
		ENCOUNTERED = S(UTF("발견된 토큰"));
		AT_INDEX = S(UTF("위치"));
		WAS_EXPECTING = S(UTF("예상한 토큰"));
		WAS_EXPECTING_ONE_OF = S(UTF("예상한 토큰은 다음 중 하나입니다"));
		WHILE_PARSING = S(UTF("구문 분석 중"));
		BUT_GOT = S(UTF("— 실제 토큰"));
		LEXICAL_ERROR = S(UTF("어휘 분석 오류"));
		AFTER = S(UTF("— 앞선 입력"));
		UNEXPECTED_EXCEPTION_WAS_ENCOUNTERED = S(UTF("예기치 않은 예외가 발생했습니다. 파서 오류일 수 있으니 신고해 주세요."));
		UNEXPECTED_TOKEN_MANAGER_ERROR_WAS_ENCOUNTERED = S(UTF("어휘 분석기에서 예기치 않은 오류가 발생했습니다. 파서 오류일 수 있으니 신고해 주세요."));
		// -------------------------------------------------
		EXPRESSION_STRING_IS_EMPTY = S(UTF("식의 문자열이 비어 있습니다."));
		EXPRESSION_DOES_NOT_CONTAIN_ANY_TOKENS = S(UTF("식에 토큰이 없습니다."));
		DUPLICATED_KEYWORD = S(UTF("중복된 키워드가 발견되었습니다. 사용자 정의 요소를 확인하세요. 기본 제공 토큰을 덮어쓰는 옵션을 사용할 수 있습니다."));
		ELEMENT = S(UTF("요소"));
		ERROR = S(UTF("오류"));
		EXCEPTION = S(UTF("예외"));
		TOKEN = S(UTF("토큰"));
		INDEX = S(UTF("인덱스"));
		INVALID_TOKEN = S(UTF("잘못된 토큰입니다."));
		INVALID_TOKEN_POSSIBLY_MISSING_MULTIPLICATION_OPERATOR = S(UTF("잘못된 토큰입니다. 곱셈 연산자가 빠졌을 수 있습니다. 암시적 곱셈 모드를 사용해 보세요."));
		EXPRESSION_TOKENS = S(UTF("식의 토큰"));
		NULL_TOKENS_LIST = S(UTF("토큰 목록이 null입니다"));
		// -------------------------------------------------
		FUNCTION_WITH_EXTENDED_BODY_NO_ERRORS = S(UTF("확장 본문이 있는 사용자 정의 함수입니다. 오류가 없다고 가정합니다."));
		ARGUMENT_WITH_EXTENDED_BODY_NO_ERRORS = S(UTF("확장 본문이 있는 사용자 정의 인수입니다. 오류가 없다고 가정합니다."));
		PROVIDED_EXTENSION_IS_NULL = S(UTF("전달된 확장이 null입니다."));
		PROVIDED_STRING_IS_NULL = S(UTF("전달된 문자열이 null입니다."));
		PROVIDED_ELEMENTS_ARE_NULL = S(UTF("전달된 요소가 null입니다."));
		MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE = S(UTF("곱셈 연산자가 빠졌을 수 있습니다. 암시적 곱셈 모드를 사용해 보세요."));
		// -------------------------------------------------
		STARTING_SYNTAX_CHECK_DEPENDENT_ARGUMENT = S(UTF("사용자 정의 종속 인수의 구문을 검사합니다."));
		STARTING_SYNTAX_CHECK_RECURSIVE_ARGUMENT = S(UTF("사용자 정의 재귀 인수의 구문을 검사합니다."));
		STARTING_SYNTAX_CHECK_USER_DEFINED_FUNCTION = S(UTF("사용자 정의 함수의 구문을 검사합니다."));
		STARTING_SYNTAX_CHECK_VARIADIC_USER_DEFINED_FUNCTION = S(UTF("사용자 정의 가변 인수 함수의 구문을 검사합니다."));
		// -------------------------------------------------
		ARGUMENT_WAS_EXPECTED = S(UTF("사용자 정의 인수가 필요합니다."));
		RECURSIVE_ARGUMENT_EXPECTING_1_PARAMETER = S(UTF("사용자 정의 재귀 인수에는 매개변수가 하나 필요합니다."));
		// -------------------------------------------------
		INCORRECT_NUMBER_OF_PARAMETERS_IN_USER_DEFINED_FUNCTION = S(UTF("사용자 정의 함수의 매개변수 개수가 잘못되었습니다."));
		// -------------------------------------------------
		INCORRECT_NUMBER_OF_FUNCTION_PARAMETERS = S(UTF("함수의 매개변수 개수가 잘못되었습니다."));
		EXPECTED = S(UTF("필요한 개수"));
		PROVIDED = S(UTF("전달된 개수"));
		USER_DEFINED_FUNCTION_EXPECTING_AT_LEAST_ONE_ARGUMENT = S(UTF("사용자 정의 함수의 매개변수 개수가 잘못되었습니다. 인수가 하나 이상 필요합니다."));
		EXPECTED_EVEN_NUMBER_OF_ARGUMENTS = S(UTF("짝수 개의 인수가 필요합니다."));
		// -------------------------------------------------
		INVALID_FUNCTION_NAME = S(UTF("잘못된 함수 이름입니다."));
		INVALID_ARGUMENT_NAME = S(UTF("잘못된 인수 이름입니다."));
		INVALID_CONSTANT_NAME = S(UTF("잘못된 상수 이름입니다."));
		INVALID_FUNCTION_DEFINITION = S(UTF("잘못된 함수 정의입니다."));
		INVALID_ARGUMENT_DEFINITION = S(UTF("잘못된 인수 정의입니다."));
		INVALID_CONSTANT_DEFINITION = S(UTF("잘못된 상수 정의입니다."));
		PATTERN_DOES_NOT_MATCH = S(UTF("패턴과 일치하지 않습니다."));
		PATTERN_EXAMPLES = S(UTF("패턴 예"));
		// -------------------------------------------------
		CONSTANT_WAS_EXPECTED = S(UTF("상숫값이 필요합니다."));
		USER_CONSTANT_WAS_EXPECTED = S(UTF("사용자 정의 상수가 필요합니다."));
		// -------------------------------------------------
		UNARY_FUNCTION_EXPECTS_1_PARAMETER = S(UTF("단항 함수에는 매개변수가 1개 필요합니다."));
		BINARY_FUNCTION_EXPECTS_2_PARAMETERS = S(UTF("이항 함수에는 매개변수가 2개 필요합니다."));
		TERNARY_FUNCTION_EXPECTS_3_PARAMETERS = S(UTF("삼항 함수에는 매개변수가 3개 필요합니다."));
		// -------------------------------------------------
		DERIVATIVE_OPERATOR_EXPECTS_2_OR_3_OR_4_OR_5_CALCULUS_PARAMETERS = S(UTF("미분 연산자에는 매개변수가 2개, 3개, 4개 또는 5개 필요합니다."));
		ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION = S(UTF("미분 연산자 호출에는 인수가 필요합니다."));
		DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION = S(UTF("미적분 연산자 호출에서 중복된 키워드가 발견되었습니다. 연산자의 매개변수를 확인하세요."));
		ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION = S(UTF("미적분 연산자 호출에는 인수 또는 미지수를 나타내는 토큰 하나가 필요합니다."));
		NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS = S(UTF("n계 미분 연산자에는 매개변수가 3개 또는 5개 필요합니다."));
		INTEGRAL_SOLVE_OPERATOR_EXPECTS_4_CALCULUS_PARAMETERS = S(UTF("적분 또는 방정식 풀이 연산자에는 매개변수가 4개 필요합니다."));
		ITERATED_OPERATOR_EXPECTS_4_OR_5_CALCULUS_PARAMETERS = S(UTF("반복 연산자에는 매개변수가 4개 또는 5개 필요합니다."));
		FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS = S(UTF("전진 또는 후진 차분 연산자에는 매개변수가 2개 또는 3개 필요합니다."));
		FORWARD_BACKWARD_DIFFERENCE_ARGUMENT_WAS_EXPECTED = S(UTF("전진 또는 후진 차분 연산자 호출에는 인수가 필요합니다."));
		AT_LEAST_ONE_ARGUMENT_WAS_EXPECTED = S(UTF("인수가 하나 이상 필요합니다."));
		// -------------------------------------------------
		ERROR_WHILE_EXECUTING_THE_CALCULATE = S(UTF("계산 중 오류가 발생했습니다."));
		RECURSION_CALLS_COUNTER_EXCEEDED = S(UTF("허용된 최대 재귀 호출 횟수를 초과했습니다."));
		EVALUATION_DEPTH_LIMIT_EXCEEDED = S(UTF("최대 계산 깊이를 초과했습니다."));
		EVALUATION_STACK_OVERFLOW = S(UTF("계산 중 스택 공간이 부족해졌습니다."));
		EVALUATION_WORK_LIMIT_EXCEEDED = S(UTF("계산 작업량 한도를 초과했습니다."));
		DERIVATIVE_ORDER_LIMIT_EXCEEDED = S(UTF("미분 차수가 허용된 상한을 초과합니다."));
		RECURSION_CALLS_COUNTER = S(UTF("재귀 호출 횟수"));
		STARTING_CALCULATION_LOOP = S(UTF("계산 반복을 시작합니다."));
		CANCEL_REQUEST_FINISHING = S(UTF("취소 요청을 받아 계산을 종료합니다."));
		INTERNAL_ERROR_STRANGE_TOKEN_LEVEL_FINISHING = S(UTF("내부 오류로 계산을 종료합니다. 예상하지 못한 토큰 레벨입니다. 파서 오류일 수 있으니 신고해 주세요."));
		FATAL_ERROR_DO_NOT_KNOW_WHAT_TO_DO_WITH_THE_ENCOUNTERED_TOKEN = S(UTF("치명적 오류로 발견된 토큰을 처리할 수 없습니다. 파서 오류일 수 있으니 신고해 주세요."));
		MAXIMUM_ERROR_MESSAGE_LENGTH_EXCEEDED = S(UTF("오류 메시지의 최대 길이를 초과했습니다."));
		// -------------------------------------------------
		STARTING = S(UTF("시작하는 중..."));
		PARSING = S(UTF("구문 분석"));
		FULLY_COMPILED = S(UTF("컴파일 완료"));
		CALCULATED_VALUE = S(UTF("계산된 값"));
		EXITING = S(UTF("종료합니다."));
		DONE = S(UTF("완료."));
		// -------------------------------------------------
		KEYWORD = S(UTF("키워드"));
		SYNTAX = S(UTF("구문"));
		NUMBER = S(UTF("수"));
		NUMBER_LITERAL = S(UTF("숫자 리터럴"));
		TYPE = S(UTF("유형"));
		SINCE = S(UTF("도입 버전"));
		DESCRIPTION = S(UTF("설명"));
		// -------------------------------------------------
		CALC_STEPS_REGISTER_IS_EMPTY = S(UTF("계산 단계 기록이 비어 있습니다."));
		CALC_STEPS_REGISTER_FOR = S(UTF("계산 단계 기록:"));
		ARGUMENT = S(UTF("인수"));
		FUNCTION = S(UTF("함수"));
		EXPRESSION = S(UTF("식"));
		RESULT = S(UTF("결과"));
		COMPUTING_TIME = S(UTF("계산 시간"));
		GROUP_SHORT = S(UTF("그룹"));
		NUMBER_SHORT = S(UTF("번호"));
		FIRST = S(UTF("첫째"));
		LAST = S(UTF("마지막"));
		DESCRIPTION_SHORT = S(UTF("설명"));
		STEP = S(UTF("단계"));
		// -------------------------------------------------
		SERIALIZATION_PERFORMED = S(UTF("직렬화가 완료되었습니다:"));
		DESERIALIZATION_PERFORMED = S(UTF("역직렬화가 완료되었습니다:"));
		NULL_OBJECT_PROVIDED = S(UTF("객체로 null이 전달되었습니다."));
		NULL_FILE_PATH_PROVIDED = S(UTF("파일 경로로 null이 전달되었습니다."));
		FILE_PATH_ZERO_LENGTH_PROVIDED = S(UTF("파일 경로가 비어 있습니다."));
		FILE_PATH_IS_NOT_A_FILE = S(UTF("이 경로는 파일을 가리키지 않습니다:"));
		FILE_PATH_NOT_EXISTS = S(UTF("파일 경로가 존재하지 않습니다:"));
		NULL_DATA_PROVIDED = S(UTF("데이터로 null이 전달되었습니다."));
		BINARY_SERIALIZATION_ENABLED = S(UTF("바이너리 직렬화가 활성화되어 있습니다. 위험을 이해한 상태에서 필요한 경우에만 사용하세요."));
		BINARY_SERIALIZATION_DISABLED = S(UTF("바이너리 직렬화가 비활성화되어 있습니다. 보안 위험을 이해한다면 활성화할 수 있습니다."));
		// -------------------------------------------------
		USER_DEFINED_EXPRESSION = S(UTF("사용자 정의 식"));
		USER_DEFINED_ARGUMENT = S(UTF("사용자 정의 인수"));
		USER_DEFINED_CONSTANT = S(UTF("사용자 정의 상수"));
		USER_DEFINED_FUNCTION = S(UTF("사용자 정의 함수"));
		USER_DEFINED_RECURSIVE_ARGUMENT = S(UTF("사용자 정의 재귀 인수"));
		// -------------------------------------------------
		HELP_CONTENT_LIMITED_TO_QUERY = S(UTF("검색 조건과 일치하는 도움말"));
		ALL_HELP_CONTENT = S(UTF("전체 도움말."));
		CAPTION = S(UTF("제목"));
		// -------------------------------------------------
		WARNING_BINARY_SERIALIZATION_SECURITY_RISKS =
			S(UTF("보안 경고:")) + StringInvariant::NEW_LINE
			+ UTF("신뢰할 수 없는 출처의 데이터를 역직렬화하면 애플리케이션에 보안 취약점이 생길 수 있습니다.") + StringInvariant::NEW_LINE
			+ UTF("역직렬화 설정에 따라 해당 데이터로 인해 임의 코드 실행이나 서비스 거부가 발생할 수 있습니다.") + StringInvariant::NEW_LINE
			+ UTF("이러한 데이터는 네트워크 클라이언트 등 신뢰할 수 없는 출처에서 전달될 수 있습니다.") + StringInvariant::NEW_LINE
			+ UTF("인증되지 않은 연결로 전송되는 동안 중간에서 변조되거나 로컬 저장소에서 조작될 수도 있습니다.") + StringInvariant::NEW_LINE
			+ UTF("MathParser.org-mXparser는 데이터의 진위를 확인하거나 변조를 막는 기능을 제공하지 않습니다.") + StringInvariant::NEW_LINE
			+ UTF("역직렬화하기 전에 적절한 방법으로 데이터의 진위를 확인하세요.") + StringInvariant::NEW_LINE
			+ UTF("신뢰할 수 없는 사용자 데이터를 역직렬화하여 피해를 입은 프로젝트, 기업, 직렬화 라이브러리 사용자가 많습니다.") + StringInvariant::NEW_LINE
			;
		// -------------------------------------------------
		BINARY_RELATION = S(UTF("이항 관계"));
		BITWISE_OPERATOR = S(UTF("비트 연산자"));
		BOOLEAN_OPERATOR = S(UTF("논리 연산자"));
		CALCULUS_OPERATOR = S(UTF("미적분 연산자"));
		CONSTANT_VALUE = S(UTF("상숫값"));
		FUNCTION_1_ARG = S(UTF("단항 함수"));
		FUNCTION_2_ARG = S(UTF("이항 함수"));
		FUNCTION_3_ARG = S(UTF("삼항 함수"));
		FUNCTION_VARIADIC = S(UTF("가변 인수 함수"));
		OPERATOR = S(UTF("연산자"));
		PARSER_SYMBOL = S(UTF("파서 기호"));
		RANDOM_VARIABLE = S(UTF("확률변수"));
		UNIT = S(UTF("단위"));
		DIMENSIONLESS_UNIT = S(UTF("무차원 단위"));
		ITERATED_OPERATOR = S(UTF("반복 연산자"));
		// -------------------------------------------------
		RATIO_FRACTION = S(UTF("비 / 분수"));
		METRIC_PREFIX = S(UTF("미터법 접두어"));
		UNIT_OF_LENGTH = S(UTF("길이 단위"));
		UNIT_OF_AREA = S(UTF("넓이 단위"));
		UNIT_OF_VOLUME = S(UTF("부피 단위"));
		UNIT_OF_TIME = S(UTF("시간 단위"));
		UNIT_OF_MASS = S(UTF("질량 단위"));
		UNIT_OF_INFORMATION = S(UTF("정보 단위"));
		UNIT_OF_ENERGY = S(UTF("에너지 단위"));
		UNIT_OF_SPEED = S(UTF("속력 단위"));
		UNIT_OF_ACCELERATION = S(UTF("가속도 단위"));
		UNIT_OF_ANGLE = S(UTF("각도 단위"));
		// -------------------------------------------------
		PHYSICAL_CONSTANT = S(UTF("물리 상수"));
		ASTRONOMICAL_CONSTANT = S(UTF("천문 상수"));
		MATHEMATICAL_CONSTANT = S(UTF("수학 상수"));
		// -------------------------------------------------
		PROBABILITY_DISTRIBUTION_FUNCTION = S(UTF("확률밀도"));
		CUMULATIVE_DISTRIBUTION_FUNCTION = S(UTF("누적분포함수"));
		QUANTILE_FUNCTION = S(UTF("분위수 함수(누적분포함수의 역함수)"));
		// -------------------------------------------------
		STUDENTS_T_DISTRIBUTION = S(UTF("스튜던트 t 분포"));
		CHI_SQUARED_DISTRIBUTION = S(UTF("카이제곱 분포"));
		SNEDECORS_F_DISTRIBUTION = S(UTF("피셔–스네데커 F 분포"));
		UNIFORM_CONTINUOUS_DISTRIBUTION = S(UTF("연속 균등분포"));
		UNIFORM_DISCRETE_DISTRIBUTION = S(UTF("이산 균등분포"));
		NORMAL_DISTRIBUTION = S(UTF("정규분포"));
		// -------------------------------------------------
		RANDOM_INTEGER = S(UTF("무작위 정수"));
		RANDOM_NATURAL_NUMBER = S(UTF("무작위 자연수"));
		RANDOM_NATURAL_NUMBER_INCLUDING_0 = S(UTF("0을 포함하는 무작위 자연수"));
		// -------------------------------------------------
		SPECIAL_FUNCTION = S(UTF("특수함수"));
		// -------------------------------------------------
		SEMI_MAJOR_AXIS = S(UTF("장반경"));
		// -------------------------------------------------
		BINARY_RELATION_EQ = S(UTF("같음"));
		BINARY_RELATION_NEQ = S(UTF("같지 않음"));
		BINARY_RELATION_LT = S(UTF("작음"));
		BINARY_RELATION_GT = S(UTF("큼"));
		BINARY_RELATION_LEQ = S(UTF("작거나 같음"));
		BINARY_RELATION_GEQ = S(UTF("크거나 같음"));
		// -------------------------------------------------
		BITWISE_OPERATOR_COMPL = S(UTF("비트 보수(NOT)"));
		BITWISE_OPERATOR_AND = S(UTF("비트 논리곱(AND)"));
		BITWISE_OPERATOR_XOR = S(UTF("비트 배타적 논리합(XOR)"));
		BITWISE_OPERATOR_OR = S(UTF("비트 논리합(OR)"));
		BITWISE_OPERATOR_LEFT_SHIFT = S(UTF("부호 있는 왼쪽 비트 시프트"));
		BITWISE_OPERATOR_RIGHT_SHIFT = S(UTF("부호 있는 오른쪽 비트 시프트"));
		BITWISE_OPERATOR_NAND = S(UTF("비트 논리곱의 부정(NAND)"));
		BITWISE_OPERATOR_NOR = S(UTF("비트 논리합의 부정(NOR)"));
		BITWISE_OPERATOR_XNOR = S(UTF("비트 배타적 논리합의 부정(XNOR)"));
		// -------------------------------------------------
		BOOLEAN_OPERATOR_AND = S(UTF("논리곱"));
		BOOLEAN_OPERATOR_OR = S(UTF("논리합"));
		BOOLEAN_OPERATOR_NEG = S(UTF("부정"));
		BOOLEAN_OPERATOR_NAND = S(UTF("셰퍼 획"));
		BOOLEAN_OPERATOR_NOR = S(UTF("피어스 화살표(논리합의 부정)"));
		BOOLEAN_OPERATOR_XOR = S(UTF("배타적 논리합"));
		BOOLEAN_OPERATOR_IMP = S(UTF("함의"));
		BOOLEAN_OPERATOR_CIMP = S(UTF("역함의"));
		BOOLEAN_OPERATOR_NIMP = S(UTF("함의의 부정"));
		BOOLEAN_OPERATOR_CNIMP = S(UTF("역함의의 부정"));
		BOOLEAN_OPERATOR_EQV = S(UTF("논리적 동치"));
		// -------------------------------------------------
		CALCULUS_OPERATOR_SUM = S(UTF("합(Σ)"));
		CALCULUS_OPERATOR_PROD = S(UTF("곱(Π)"));
		CALCULUS_OPERATOR_INT = S(UTF("정적분"));
		CALCULUS_OPERATOR_DER = S(UTF("미분"));
		CALCULUS_OPERATOR_DER_LEFT = S(UTF("좌미분"));
		CALCULUS_OPERATOR_DER_RIGHT = S(UTF("우미분"));
		CALCULUS_OPERATOR_DERN = S(UTF("n계 미분"));
		CALCULUS_OPERATOR_FORW_DIFF = S(UTF("전진 차분"));
		CALCULUS_OPERATOR_BACKW_DIFF = S(UTF("후진 차분"));
		CALCULUS_OPERATOR_AVG = S(UTF("산술평균"));
		CALCULUS_OPERATOR_VAR = S(UTF("불편분산"));
		CALCULUS_OPERATOR_STD = S(UTF("불편분산의 제곱근"));
		CALCULUS_OPERATOR_MIN = S(UTF("최솟값"));
		CALCULUS_OPERATOR_MAX = S(UTF("최댓값"));
		CALCULUS_OPERATOR_SOLVE = S(UTF("방정식 풀이(근 찾기)"));
		// -------------------------------------------------
		CONSTANT_VALUE_PI = S(UTF("원주율 π(아르키메데스 수 또는 루돌프 수)"));
		CONSTANT_VALUE_EULER = S(UTF("오일러 수 또는 네이피어 수(자연로그의 밑)"));
		CONSTANT_VALUE_EULER_MASCHERONI = S(UTF("오일러–마스케로니 상수"));
		CONSTANT_VALUE_GOLDEN_RATIO = S(UTF("황금비"));
		CONSTANT_VALUE_PLASTIC = S(UTF("플라스틱 수"));
		CONSTANT_VALUE_EMBREE_TREFETHEN = S(UTF("Embree–Trefethen 상수"));
		CONSTANT_VALUE_FEIGENBAUM_DELTA = S(UTF("파이겐바움 델타 상수"));
		CONSTANT_VALUE_FEIGENBAUM_ALPHA = S(UTF("파이겐바움 알파 상수"));
		CONSTANT_VALUE_TWIN_PRIME = S(UTF("쌍둥이 소수 상수"));
		CONSTANT_VALUE_MEISSEL_MERTEENS = S(UTF("Meissel–Mertens 상수"));
		CONSTANT_VALUE_BRAUN_TWIN_PRIME = S(UTF("쌍둥이 소수에 대한 브룬 상수"));
		CONSTANT_VALUE_BRAUN_PRIME_QUADR = S(UTF("네쌍둥이 소수에 대한 브룬 상수"));
		CONSTANT_VALUE_BRUIJN_NEWMAN = S(UTF("드 브라윈–뉴먼 상수"));
		CONSTANT_VALUE_CATALAN = S(UTF("카탈랑 상수"));
		CONSTANT_VALUE_LANDAU_RAMANUJAN = S(UTF("란다우–라마누잔 상수"));
		CONSTANT_VALUE_VISWANATH = S(UTF("Viswanath 상수"));
		CONSTANT_VALUE_LEGENDRE = S(UTF("르장드르 상수"));
		CONSTANT_VALUE_RAMANUJAN_SOLDNER = S(UTF("라마누잔–졸드너 상수"));
		CONSTANT_VALUE_ERDOS_BORWEIN = S(UTF("에르되시–보와인 상수"));
		CONSTANT_VALUE_BERNSTEIN = S(UTF("베른슈타인 상수"));
		CONSTANT_VALUE_GAUSS_KUZMIN_WIRSING = S(UTF("Gauss–Kuzmin–Wirsing 상수"));
		CONSTANT_VALUE_HAFNER_SARNAK_MCCURLEY = S(UTF("Hafner–Sarnak–McCurley 상수"));
		CONSTANT_VALUE_GOLOMB_DICKMAN = S(UTF("골롬–딕먼 상수"));
		CONSTANT_VALUE_CAHEN = S(UTF("Cahen 상수"));
		CONSTANT_VALUE_LAPLACE_LIMIT = S(UTF("라플라스 한계 상수"));
		CONSTANT_VALUE_ALLADI_GRINSTEAD = S(UTF("Alladi–Grinstead 상수"));
		CONSTANT_VALUE_LENGYEL = S(UTF("Lengyel 상수"));
		CONSTANT_VALUE_LEVY = S(UTF("레비 상수"));
		CONSTANT_VALUE_APERY = S(UTF("아페리 상수"));
		CONSTANT_VALUE_MILLS = S(UTF("밀스 상수"));
		CONSTANT_VALUE_BACKHOUSE = S(UTF("Backhouse 상수"));
		CONSTANT_VALUE_PORTER = S(UTF("Porter 상수"));
		CONSTANT_VALUE_LIEB_QUARE_ICE = S(UTF("리프의 정사각 얼음 상수"));
		CONSTANT_VALUE_NIVEN = S(UTF("니븐 상수"));
		CONSTANT_VALUE_SIERPINSKI = S(UTF("시에르핀스키 상수"));
		CONSTANT_VALUE_KHINCHIN = S(UTF("힌친 상수"));
		CONSTANT_VALUE_FRANSEN_ROBINSON = S(UTF("Fransen–Robinson 상수"));
		CONSTANT_VALUE_LANDAU = S(UTF("란다우 상수"));
		CONSTANT_VALUE_PARABOLIC = S(UTF("포물선 상수"));
		CONSTANT_VALUE_OMEGA = S(UTF("오메가 상수"));
		CONSTANT_VALUE_MRB = S(UTF("MRB 상수"));
		CONSTANT_VALUE_LI2 = S(UTF("2에서의 로그 적분"));
		CONSTANT_VALUE_GOMPERTZ = S(UTF("곰페르츠 상수"));
		CONSTANT_VALUE_LIGHT_SPEED = S(UTF("진공에서의 광속"));
		CONSTANT_VALUE_GRAVITATIONAL_CONSTANT = S(UTF("만유인력 상수"));
		CONSTANT_VALUE_GRAVIT_ACC_EARTH = S(UTF("지구의 중력 가속도"));
		CONSTANT_VALUE_PLANCK_CONSTANT = S(UTF("플랑크 상수"));
		CONSTANT_VALUE_PLANCK_CONSTANT_REDUCED = S(UTF("축약 플랑크 상수(디랙 상수)"));
		CONSTANT_VALUE_PLANCK_LENGTH = S(UTF("플랑크 길이"));
		CONSTANT_VALUE_PLANCK_MASS = S(UTF("플랑크 질량"));
		CONSTANT_VALUE_PLANCK_TIME = S(UTF("플랑크 시간"));
		CONSTANT_VALUE_LIGHT_YEAR = S(UTF("광년"));
		CONSTANT_VALUE_ASTRONOMICAL_UNIT = S(UTF("천문 단위"));
		CONSTANT_VALUE_PARSEC = S(UTF("파섹"));
		CONSTANT_VALUE_KILOPARSEC = S(UTF("킬로파섹"));
		CONSTANT_VALUE_EARTH_RADIUS_EQUATORIAL = S(UTF("지구의 적도 반지름"));
		CONSTANT_VALUE_EARTH_RADIUS_POLAR = S(UTF("지구의 극반지름"));
		CONSTANT_VALUE_EARTH_RADIUS_MEAN = S(UTF("지구의 평균 반지름"));
		CONSTANT_VALUE_EARTH_MASS = S(UTF("지구의 질량"));
		CONSTANT_VALUE_EARTH_SEMI_MAJOR_AXIS = S(UTF("지구와 태양 사이의 거리(궤도의 장반경)"));
		CONSTANT_VALUE_MOON_RADIUS_MEAN = S(UTF("달의 평균 반지름"));
		CONSTANT_VALUE_MOON_MASS = S(UTF("달의 질량"));
		CONSTANT_VALUE_MOON_SEMI_MAJOR_AXIS = S(UTF("달과 지구 사이의 거리(궤도의 장반경)"));
		CONSTANT_VALUE_SOLAR_RADIUS = S(UTF("태양의 평균 반지름"));
		CONSTANT_VALUE_SOLAR_MASS = S(UTF("태양의 질량"));
		CONSTANT_VALUE_MERCURY_RADIUS_MEAN = S(UTF("수성의 평균 반지름"));
		CONSTANT_VALUE_MERCURY_MASS = S(UTF("수성의 질량"));
		CONSTANT_VALUE_MERCURY_SEMI_MAJOR_AXIS = S(UTF("수성과 태양 사이의 거리(궤도의 장반경)"));
		CONSTANT_VALUE_VENUS_RADIUS_MEAN = S(UTF("금성의 평균 반지름"));
		CONSTANT_VALUE_VENUS_MASS = S(UTF("금성의 질량"));
		CONSTANT_VALUE_VENUS_SEMI_MAJOR_AXIS = S(UTF("금성과 태양 사이의 거리(궤도의 장반경)"));
		CONSTANT_VALUE_MARS_RADIUS_MEAN = S(UTF("화성의 평균 반지름"));
		CONSTANT_VALUE_MARS_MASS = S(UTF("화성의 질량"));
		CONSTANT_VALUE_MARS_SEMI_MAJOR_AXIS = S(UTF("화성과 태양 사이의 거리(궤도의 장반경)"));
		CONSTANT_VALUE_JUPITER_RADIUS_MEAN = S(UTF("목성의 평균 반지름"));
		CONSTANT_VALUE_JUPITER_MASS = S(UTF("목성의 질량"));
		CONSTANT_VALUE_JUPITER_SEMI_MAJOR_AXIS = S(UTF("목성과 태양 사이의 거리(궤도의 장반경)"));
		CONSTANT_VALUE_SATURN_RADIUS_MEAN = S(UTF("토성의 평균 반지름"));
		CONSTANT_VALUE_SATURN_MASS = S(UTF("토성의 질량"));
		CONSTANT_VALUE_SATURN_SEMI_MAJOR_AXIS = S(UTF("토성과 태양 사이의 거리(궤도의 장반경)"));
		CONSTANT_VALUE_URANUS_RADIUS_MEAN = S(UTF("천왕성의 평균 반지름"));
		CONSTANT_VALUE_URANUS_MASS = S(UTF("천왕성의 질량"));
		CONSTANT_VALUE_URANUS_SEMI_MAJOR_AXIS = S(UTF("천왕성과 태양 사이의 거리(궤도의 장반경)"));
		CONSTANT_VALUE_NEPTUNE_RADIUS_MEAN = S(UTF("해왕성의 평균 반지름"));
		CONSTANT_VALUE_NEPTUNE_MASS = S(UTF("해왕성의 질량"));
		CONSTANT_VALUE_NEPTUNE_SEMI_MAJOR_AXIS = S(UTF("해왕성과 태양 사이의 거리(궤도의 장반경)"));
		CONSTANT_VALUE_TRUE = S(UTF("1로 표시되는 논릿값 참"));
		CONSTANT_VALUE_FALSE = S(UTF("0으로 표시되는 논릿값 거짓"));
		CONSTANT_VALUE_NPAR = S(UTF("사용자 정의 함수에 자동으로 생성되며 전달된 매개변수 개수를 반환하는 상수"));
		CONSTANT_VALUE_NAN = S(UTF("수가 아닌 값(NaN)"));
		// -------------------------------------------------
		FUNCTION_1_ARG_SIN = S(UTF("사인"));
		FUNCTION_1_ARG_COS = S(UTF("코사인"));
		FUNCTION_1_ARG_TAN = S(UTF("탄젠트"));
		FUNCTION_1_ARG_CTAN = S(UTF("코탄젠트"));
		FUNCTION_1_ARG_SEC = S(UTF("시컨트"));
		FUNCTION_1_ARG_COSEC = S(UTF("코시컨트"));
		FUNCTION_1_ARG_ASIN = S(UTF("아크사인"));
		FUNCTION_1_ARG_ACOS = S(UTF("아크코사인"));
		FUNCTION_1_ARG_ATAN = S(UTF("아크탄젠트"));
		FUNCTION_1_ARG_ACTAN = S(UTF("아크코탄젠트"));
		FUNCTION_1_ARG_LN = S(UTF("자연로그(밑 e)"));
		FUNCTION_1_ARG_LOG2 = S(UTF("이진로그(밑 2)"));
		FUNCTION_1_ARG_LOG10 = S(UTF("상용로그(밑 10)"));
		FUNCTION_1_ARG_RAD = S(UTF("도를 라디안으로 변환"));
		FUNCTION_1_ARG_EXP = S(UTF("지수함수"));
		FUNCTION_1_ARG_SQRT = S(UTF("제곱근"));
		FUNCTION_1_ARG_SINH = S(UTF("쌍곡사인"));
		FUNCTION_1_ARG_COSH = S(UTF("쌍곡코사인"));
		FUNCTION_1_ARG_TANH = S(UTF("쌍곡탄젠트"));
		FUNCTION_1_ARG_COTH = S(UTF("쌍곡코탄젠트"));
		FUNCTION_1_ARG_SECH = S(UTF("쌍곡시컨트"));
		FUNCTION_1_ARG_CSCH = S(UTF("쌍곡코시컨트"));
		FUNCTION_1_ARG_DEG = S(UTF("라디안을 도로 변환"));
		FUNCTION_1_ARG_ABS = S(UTF("절댓값"));
		FUNCTION_1_ARG_SGN = S(UTF("부호 함수"));
		FUNCTION_1_ARG_FLOOR = S(UTF("내림"));
		FUNCTION_1_ARG_CEIL = S(UTF("올림"));
		FUNCTION_1_ARG_NOT = S(UTF("부정"));
		FUNCTION_1_ARG_ARSINH = S(UTF("역쌍곡사인"));
		FUNCTION_1_ARG_ARCOSH = S(UTF("역쌍곡코사인"));
		FUNCTION_1_ARG_ARTANH = S(UTF("역쌍곡탄젠트"));
		FUNCTION_1_ARG_ARCOTH = S(UTF("역쌍곡코탄젠트"));
		FUNCTION_1_ARG_ARSECH = S(UTF("역쌍곡시컨트"));
		FUNCTION_1_ARG_ARCSCH = S(UTF("역쌍곡코시컨트"));
		FUNCTION_1_ARG_SA = S(UTF("정규화된 sinc 함수"));
		FUNCTION_1_ARG_SINC = S(UTF("정규화하지 않은 sinc 함수"));
		FUNCTION_1_ARG_BELL_NUMBER = S(UTF("벨 수"));
		FUNCTION_1_ARG_LUCAS_NUMBER = S(UTF("뤼카 수"));
		FUNCTION_1_ARG_FIBONACCI_NUMBER = S(UTF("피보나치 수"));
		FUNCTION_1_ARG_CATALAN_NUMBER = S(UTF("카탈랑 수"));
		FUNCTION_1_ARG_HARMONIC_NUMBER = S(UTF("조화수"));
		FUNCTION_1_ARG_IS_PRIME = S(UTF("소수 판정"));
		FUNCTION_1_ARG_PRIME_COUNT = S(UTF("소수 개수 세기"));
		FUNCTION_1_ARG_EXP_INT = S(UTF("지수 적분"));
		FUNCTION_1_ARG_LOG_INT = S(UTF("로그 적분"));
		FUNCTION_1_ARG_OFF_LOG_INT = S(UTF("오프셋 로그 적분"));
		FUNCTION_1_ARG_GAUSS_ERF = S(UTF("가우스 오차 함수"));
		FUNCTION_1_ARG_GAUSS_ERFC = S(UTF("가우스 상보 오차 함수"));
		FUNCTION_1_ARG_GAUSS_ERF_INV = S(UTF("가우스 오차 함수의 역함수"));
		FUNCTION_1_ARG_GAUSS_ERFC_INV = S(UTF("가우스 상보 오차 함수의 역함수"));
		FUNCTION_1_ARG_ULP = S(UTF("최하위 자릿값 단위(ULP)"));
		FUNCTION_1_ARG_ISNAN = S(UTF("값이 NaN이면 참, 그 외에는 거짓을 반환합니다"));
		FUNCTION_1_ARG_NDIG10 = S(UTF("10진법에서 수의 자릿수"));
		FUNCTION_1_ARG_NFACT = S(UTF("소인수분해에서 서로 다른 소인수의 개수"));
		FUNCTION_1_ARG_ARCSEC = S(UTF("아크시컨트"));
		FUNCTION_1_ARG_ARCCSC = S(UTF("아크코시컨트"));
		FUNCTION_1_ARG_GAMMA = S(UTF("감마 함수"));
		FUNCTION_1_ARG_LAMBERT_W0 = S(UTF("람베르트 W 함수의 주가지(0). 오메가 함수 또는 곱의 로그라고도 합니다"));
		FUNCTION_1_ARG_LAMBERT_W1 = S(UTF("람베르트 W 함수의 −1번 가지. 오메가 함수 또는 곱의 로그라고도 합니다"));
		FUNCTION_1_ARG_SGN_GAMMA = S(UTF("감마 함수의 부호"));
		FUNCTION_1_ARG_LOG_GAMMA = S(UTF("감마 함수의 로그"));
		FUNCTION_1_ARG_DI_GAMMA = S(UTF("디감마 함수(감마 함수의 로그 도함수)"));
		FUNCTION_1_ARG_PARAM = S(UTF("사용자 정의 함수에 자동으로 생성되며 인덱스 'i'에 있는 매개변수의 값을 반환하는 함수"));
		// -------------------------------------------------
		FUNCTION_2_ARG_ATAN2 = S(UTF("두 인수의 아크탄젠트"));
		FUNCTION_2_ARG_LOG = S(UTF("로그"));
		FUNCTION_2_ARG_MOD = S(UTF("나머지"));
		FUNCTION_2_ARG_BINOM_COEFF = S(UTF("이항계수(n개에서 k개를 고르는 조합의 수)"));
		FUNCTION_2_ARG_BERNOULLI_NUMBER = S(UTF("베르누이 수"));
		FUNCTION_2_ARG_STIRLING1_NUMBER = S(UTF("제1종 스털링 수"));
		FUNCTION_2_ARG_STIRLING2_NUMBER = S(UTF("제2종 스털링 수"));
		FUNCTION_2_ARG_WORPITZKY_NUMBER = S(UTF("Worpitzky 수"));
		FUNCTION_2_ARG_EULER_NUMBER = S(UTF("오일러 수"));
		FUNCTION_2_ARG_KRONECKER_DELTA = S(UTF("크로네커 델타"));
		FUNCTION_2_ARG_EULER_POLYNOMIAL = S(UTF("오일러 다항식"));
		FUNCTION_2_ARG_HARMONIC_NUMBER = S(UTF("조화수"));
		FUNCTION_2_ARG_ROUND = S(UTF("가장 가까운 값으로 반올림(정확히 중간이면 0에서 멀어지는 쪽, HALF_UP)"));
		FUNCTION_2_ARG_NDIG = S(UTF("주어진 진법에서 수를 나타내는 자릿수"));
		FUNCTION_2_ARG_DIGIT10 = S(UTF("10진법에서 왼쪽부터 1 ... n 또는 오른쪽부터 0 ... -(n-1) 위치의 숫자"));
		FUNCTION_2_ARG_FACTVAL = S(UTF("소인수분해에서 1부터 nfact(n)까지 해당 위치의 소인수 값. 소인수는 값의 오름차순으로 정렬됩니다"));
		FUNCTION_2_ARG_FACTEXP = S(UTF("소인수분해에서 1부터 nfact(n)까지 해당 위치의 소인수 지수(중복도). 소인수는 값의 오름차순으로 정렬됩니다"));
		FUNCTION_2_ARG_ROOT = S(UTF("n제곱근"));
		FUNCTION_2_ARG_INC_GAMMA_LOWER = S(UTF("하부 불완전 감마 함수"));
		FUNCTION_2_ARG_INC_GAMMA_UPPER = S(UTF("상부 불완전 감마 함수"));
		FUNCTION_2_ARG_REG_GAMMA_LOWER = S(UTF("정규화된 하부 불완전 감마 함수 P"));
		FUNCTION_2_ARG_REG_GAMMA_UPPER = S(UTF("정규화된 상부 불완전 감마 함수 Q"));
		FUNCTION_2_ARG_PERMUTATIONS = S(UTF("n개에서 k개를 골라 순서대로 배열하는 순열의 수"));
		FUNCTION_2_ARG_BETA = S(UTF("베타 함수(제1종 오일러 적분)"));
		FUNCTION_2_ARG_LOG_BETA = S(UTF("베타 함수의 로그(제1종 오일러 적분의 로그)"));
		// -------------------------------------------------
		FUNCTION_3_ARG_IF = S(UTF("조건 함수"));
		FUNCTION_3_ARG_CHI = S(UTF("x가 열린 구간 (a,b)에 속하는지 나타내는 지시 함수"));
		FUNCTION_3_ARG_CHI_LR = S(UTF("x가 닫힌 구간 [a,b]에 속하는지 나타내는 지시 함수"));
		FUNCTION_3_ARG_CHI_L = S(UTF("x가 반열린 구간 [a,b)에 속하는지 나타내는 지시 함수"));
		FUNCTION_3_ARG_CHI_R = S(UTF("x가 반열린 구간 (a,b]에 속하는지 나타내는 지시 함수"));
		FUNCTION_3_ARG_DIGIT = S(UTF("주어진 진법에서 왼쪽부터 1 ... n 또는 오른쪽부터 0 ... -(n-1) 위치의 숫자"));
		FUNCTION_3_ARG_INC_BETA = S(UTF("불완전 베타 함수(제1종 불완전 오일러 적분)"));
		FUNCTION_3_ARG_REG_BETA = S(UTF("정규화된 불완전 베타 함수(정규화된 제1종 불완전 오일러 적분)"));
		// -------------------------------------------------
		FUNCTION_VARIADIC_IFF = S(UTF("조건 함수"));
		FUNCTION_VARIADIC_MIN = S(UTF("최솟값"));
		FUNCTION_VARIADIC_MAX = S(UTF("최댓값"));
		FUNCTION_VARIADIC_CONT_FRAC = S(UTF("연분수"));
		FUNCTION_VARIADIC_CONT_POL = S(UTF("연분수의 분자 다항식(continuant)"));
		FUNCTION_VARIADIC_GCD = S(UTF("최대공약수"));
		FUNCTION_VARIADIC_LCM = S(UTF("최소공배수"));
		FUNCTION_VARIADIC_SUM = S(UTF("합"));
		FUNCTION_VARIADIC_PROD = S(UTF("곱"));
		FUNCTION_VARIADIC_AVG = S(UTF("산술평균"));
		FUNCTION_VARIADIC_VAR = S(UTF("불편분산"));
		FUNCTION_VARIADIC_STD = S(UTF("불편분산의 제곱근"));
		FUNCTION_VARIADIC_RND_LIST = S(UTF("주어진 목록에서 무작위로 고른 수"));
		FUNCTION_VARIADIC_COALESCE = S(UTF("NaN이 아닌 첫 값을 반환합니다"));
		FUNCTION_VARIADIC_OR = S(UTF("가변 인수 논리합(OR)"));
		FUNCTION_VARIADIC_AND = S(UTF("가변 인수 논리곱(AND)"));
		FUNCTION_VARIADIC_XOR = S(UTF("가변 인수 배타적 논리합(XOR)"));
		FUNCTION_VARIADIC_ARGMIN = S(UTF("최솟값이 처음 나타나는 인수의 위치(1부터 시작)"));
		FUNCTION_VARIADIC_ARGMAX = S(UTF("최댓값이 처음 나타나는 인수의 위치(1부터 시작)"));
		FUNCTION_VARIADIC_MEDIAN = S(UTF("표본의 중앙값"));
		FUNCTION_VARIADIC_MODE = S(UTF("최빈값(가장 자주 나타나는 값)"));
		FUNCTION_VARIADIC_BASE = S(UTF("주어진 진법에서 숫자 목록이 나타내는 수를 반환합니다"));
		FUNCTION_VARIADIC_NDIST = S(UTF("서로 다른 값의 개수"));
		// -------------------------------------------------
		OPERATOR_PLUS = S(UTF("덧셈"));
		OPERATOR_MINUS = S(UTF("뺄셈"));
		OPERATOR_MULTIPLY = S(UTF("곱셈"));
		OPERATOR_DIVIDE = S(UTF("나눗셈"));
		OPERATOR_DIVIDE_QUOTIENT = S(UTF("정수 나눗셈(몫)"));
		OPERATOR_NAN_COALESCE = S(UTF("NaN이 아닌 첫 값"));
		OPERATOR_POWER = S(UTF("거듭제곱"));
		OPERATOR_FACT = S(UTF("팩토리얼"));
		OPERATOR_MOD = S(UTF("나머지"));
		OPERATOR_PERC = S(UTF("백분율"));
		OPERATOR_TETRATION = S(UTF("테트레이션(4단계 하이퍼 연산, 거듭제곱 탑)"));
		OPERATOR_SQUARE_ROOT = S(UTF("제곱근"));
		OPERATOR_CUBE_ROOT = S(UTF("세제곱근"));
		OPERATOR_FOURTH_ROOT = S(UTF("네제곱근"));
		// -------------------------------------------------
		PARSER_SYMBOL_LEFT_PARENTHESES = S(UTF("여는 괄호"));
		PARSER_SYMBOL_RIGHT_PARENTHESES = S(UTF("닫는 괄호"));
		PARSER_SYMBOL_COMMA = S(UTF("쉼표(함수 매개변수 구분)"));
		PARSER_SYMBOL_SEMI = S(UTF("세미콜론(함수 매개변수 구분)"));
		PARSER_SYMBOL_BLANK = S(UTF("공백 문자"));
		PARSER_SYMBOL_NUMBER_INTEGER = S(UTF("정수"));
		PARSER_SYMBOL_NUMBER_DECIMAL = S(UTF("십진수"));
		PARSER_SYMBOL_NUMBER_LEADING_ZERO = S(UTF("선행 0 있음"));
		PARSER_SYMBOL_NUMBER_SCI_NOTATION = S(UTF("과학적 표기법"));
		PARSER_SYMBOL_NUMBER_NO_LEADING_ZERO = S(UTF("선행 0 없음"));
		PARSER_SYMBOL_NUMBER_FRACTIONS = S(UTF("분수"));
		PARSER_SYMBOL_NUMBER_OTHER_NUMERAL_SYSTEMS = S(UTF("다른 진법"));
		PARSER_SYMBOL_UNICODE_MATH = S(UTF(" - 유니코드 수학 기호"));
		// -------------------------------------------------
		DIMENSIONLESS_UNIT_PERC = S(UTF("백분율"));
		DIMENSIONLESS_UNIT_PERM = S(UTF("천분율"));
		DIMENSIONLESS_UNIT_YOTTA = S(UTF("요타(10^24)"));
		DIMENSIONLESS_UNIT_ZETTA = S(UTF("제타(10^21)"));
		DIMENSIONLESS_UNIT_EXA = S(UTF("엑사(10^18)"));
		DIMENSIONLESS_UNIT_PETA = S(UTF("페타(10^15)"));
		DIMENSIONLESS_UNIT_TERA = S(UTF("테라(10^12)"));
		DIMENSIONLESS_UNIT_GIGA = S(UTF("기가(10^9)"));
		DIMENSIONLESS_UNIT_MEGA = S(UTF("메가(10^6)"));
		DIMENSIONLESS_UNIT_KILO = S(UTF("킬로(10^3)"));
		DIMENSIONLESS_UNIT_HECTO = S(UTF("헥토(10^2)"));
		DIMENSIONLESS_UNIT_DECA = S(UTF("데카(10^1)"));
		DIMENSIONLESS_UNIT_DECI = S(UTF("데시(10^-1)"));
		DIMENSIONLESS_UNIT_CENTI = S(UTF("센티(10^-2)"));
		DIMENSIONLESS_UNIT_MILLI = S(UTF("밀리(10^-3)"));
		DIMENSIONLESS_UNIT_MICRO = S(UTF("마이크로(10^-6)"));
		DIMENSIONLESS_UNIT_NANO = S(UTF("나노(10^-9)"));
		DIMENSIONLESS_UNIT_PICO = S(UTF("피코(10^-12)"));
		DIMENSIONLESS_UNIT_FEMTO = S(UTF("펨토(10^-15)"));
		DIMENSIONLESS_UNIT_ATTO = S(UTF("아토(10^-18)"));
		DIMENSIONLESS_UNIT_ZEPTO = S(UTF("젭토(10^-21)"));
		DIMENSIONLESS_UNIT_YOCTO = S(UTF("욕토(10^-24)"));
		// -------------------------------------------------
		UNIT_METRE = S(UTF("미터"));
		UNIT_KILOMETRE = S(UTF("킬로미터"));
		UNIT_CENTIMETRE = S(UTF("센티미터"));
		UNIT_MILLIMETRE = S(UTF("밀리미터"));
		UNIT_INCH = S(UTF("인치"));
		UNIT_YARD = S(UTF("야드"));
		UNIT_FEET = S(UTF("피트"));
		UNIT_MILE = S(UTF("마일"));
		UNIT_NAUTICAL_MILE = S(UTF("해리"));
		UNIT_METRE2 = S(UTF("제곱미터"));
		UNIT_CENTIMETRE2 = S(UTF("제곱센티미터"));
		UNIT_MILLIMETRE2 = S(UTF("제곱밀리미터"));
		UNIT_ARE = S(UTF("아르"));
		UNIT_HECTARE = S(UTF("헥타르"));
		UNIT_ACRE = S(UTF("에이커"));
		UNIT_KILOMETRE2 = S(UTF("제곱킬로미터"));
		UNIT_MILLIMETRE3 = S(UTF("세제곱밀리미터"));
		UNIT_CENTIMETRE3 = S(UTF("세제곱센티미터"));
		UNIT_METRE3 = S(UTF("세제곱미터"));
		UNIT_KILOMETRE3 = S(UTF("세제곱킬로미터"));
		UNIT_MILLILITRE = S(UTF("밀리리터"));
		UNIT_LITRE = S(UTF("리터"));
		UNIT_GALLON = S(UTF("갤런"));
		UNIT_PINT = S(UTF("파인트"));
		UNIT_SECOND = S(UTF("초"));
		UNIT_MILLISECOND = S(UTF("밀리초"));
		UNIT_MINUTE = S(UTF("분"));
		UNIT_HOUR = S(UTF("시간"));
		UNIT_DAY = S(UTF("일"));
		UNIT_WEEK = S(UTF("주"));
		UNIT_JULIAN_YEAR = S(UTF("율리우스년 = 365.25일"));
		UNIT_KILOGRAM = S(UTF("킬로그램"));
		UNIT_GRAM = S(UTF("그램"));
		UNIT_MILLIGRAM = S(UTF("밀리그램"));
		UNIT_DECAGRAM = S(UTF("데카그램"));
		UNIT_TONNE = S(UTF("톤"));
		UNIT_OUNCE = S(UTF("온스"));
		UNIT_POUND = S(UTF("파운드"));
		UNIT_BIT = S(UTF("비트"));
		UNIT_KILOBIT = S(UTF("킬로비트"));
		UNIT_MEGABIT = S(UTF("메가비트"));
		UNIT_GIGABIT = S(UTF("기가비트"));
		UNIT_TERABIT = S(UTF("테라비트"));
		UNIT_PETABIT = S(UTF("페타비트"));
		UNIT_EXABIT = S(UTF("엑사비트"));
		UNIT_ZETTABIT = S(UTF("제타비트"));
		UNIT_YOTTABIT = S(UTF("요타비트"));
		UNIT_BYTE = S(UTF("바이트"));
		UNIT_KILOBYTE = S(UTF("킬로바이트"));
		UNIT_MEGABYTE = S(UTF("메가바이트"));
		UNIT_GIGABYTE = S(UTF("기가바이트"));
		UNIT_TERABYTE = S(UTF("테라바이트"));
		UNIT_PETABYTE = S(UTF("페타바이트"));
		UNIT_EXABYTE = S(UTF("엑사바이트"));
		UNIT_ZETTABYTE = S(UTF("제타바이트"));
		UNIT_YOTTABYTE = S(UTF("요타바이트"));
		UNIT_JOULE = S(UTF("줄"));
		UNIT_ELECTRONO_VOLT = S(UTF("전자볼트"));
		UNIT_KILO_ELECTRONO_VOLT = S(UTF("킬로전자볼트"));
		UNIT_MEGA_ELECTRONO_VOLT = S(UTF("메가전자볼트"));
		UNIT_GIGA_ELECTRONO_VOLT = S(UTF("기가전자볼트"));
		UNIT_TERA_ELECTRONO_VOLT = S(UTF("테라전자볼트"));
		UNIT_METRE_PER_SECOND = S(UTF("초당 미터"));
		UNIT_KILOMETRE_PER_HOUR = S(UTF("시간당 킬로미터"));
		UNIT_MILE_PER_HOUR = S(UTF("시간당 마일"));
		UNIT_KNOT = S(UTF("노트(시간당 해리)"));
		UNIT_METRE_PER_SECOND2 = S(UTF("초 제곱당 미터"));
		UNIT_KILOMETRE_PER_HOUR2 = S(UTF("시간 제곱당 킬로미터"));
		UNIT_MILE_PER_HOUR2 = S(UTF("시간 제곱당 마일"));
		UNIT_RADIAN_ARC = S(UTF("라디안"));
		UNIT_DEGREE_ARC = S(UTF("도"));
		UNIT_MINUTE_ARC = S(UTF("각분"));
		UNIT_SECOND_ARC = S(UTF("각초"));
	}

} // namespace org::mariuszgromada::math::mxparser
