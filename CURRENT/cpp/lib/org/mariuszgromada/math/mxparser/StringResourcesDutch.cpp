/*
 * @(#)StringResourcesDutch.cpp        6.2.1    2026-12-03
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

#include "org/mariuszgromada/math/mxparser/StringResourcesDutch.hpp"
// --------------------------------------------------------------------------
#include "org/mariuszgromada/math/mxparser/StringInvariant.hpp"

namespace org::mariuszgromada::math::mxparser {
	using namespace org::mariuszgromada::math::mxparser::stringutils;

	API_VISIBLE StringResourcesDutch::StringResourcesDutch() {
		USER_LANGUAGE = S(UTF("Nederlands"));
		// LaTeX diagnostics
		LATEX_INVALID_ARGUMENT = S(UTF("Ongeldig argument voor LaTeX-conversie"));
		LATEX_RESOURCE_LIMIT = S(UTF("De resourcelimiet voor LaTeX-conversie is overschreden"));
		LATEX_INVALID_MXPARSER_SOURCE = S(UTF("Ongeldige mXparser-expressie voor export naar LaTeX"));
		LATEX_INVALID_SYNTAX = S(UTF("Ongeldige LaTeX-syntaxis"));
		LATEX_UNSUPPORTED_NOTATION = S(UTF("Niet-ondersteunde LaTeX-notatie"));
		LATEX_AMBIGUOUS_NOTATION = S(UTF("Dubbelzinnige LaTeX-notatie"));

		// MathJSON diagnostics
		MATHJSON_INVALID_ARGUMENT = S(UTF("Ongeldig argument voor MathJSON-conversie"));
		MATHJSON_INVALID_JSON = S(UTF("Ongeldige JSON-syntaxis"));
		MATHJSON_INVALID_SHAPE = S(UTF("Ongeldige MathJSON-structuur"));
		MATHJSON_INPUT_ERROR_NODE = S(UTF("De MathJSON-invoer heeft een Error-knooppunt als wortel"));
		MATHJSON_INVALID_NAME = S(UTF("Ongeldige naam in MathJSON: {0}"));
		MATHJSON_NAME_COLLISION = S(UTF("Naamconflict bij MathJSON-conversie"));
		MATHJSON_UNRESOLVED_REFERENCE = S(UTF("Ontbrekende definitie: {0}"));
		MATHJSON_EXTERNAL_DEFINITION = S(UTF("De expressie vereist een externe definitie: {0}"));
		MATHJSON_MXPARSER_EXTENSION = S(UTF("Bewerking of verwijzing die specifiek is voor mXparser: {0}"));
		MATHJSON_WRONG_ARGUMENT_COUNT = S(UTF("Onjuist aantal argumenten voor {0}"));
		MATHJSON_UNSUPPORTED_CONSTRUCT = S(UTF("Niet-ondersteunde MathJSON-constructie"));
		MATHJSON_UNSUPPORTED_NUMBER = S(UTF("Niet-ondersteund getal bij MathJSON-conversie"));
		MATHJSON_UNSUPPORTED_DEFINITION = S(UTF("Niet-ondersteunde definitie of binding bij MathJSON-conversie"));
		MATHJSON_BUILTIN_SPELLING_UNAVAILABLE = S(UTF("De notatie van het ingebouwde element is niet beschikbaar: {0}"));
		MATHJSON_INVALID_MXPARSER_SOURCE = S(UTF("Ongeldige mXparser-expressie"));
		MATHJSON_EMISSION_MISMATCH = S(UTF("De MathJSON-conversie kon de expressie niet behouden"));
		MATHJSON_RESOURCE_LIMIT = S(UTF("De limiet voor MathJSON-conversie is overschreden ({0})"));
		MATHJSON_UNIT_PROJECTED_TO_SCALAR = S(UTF("De grootheid is omgerekend naar meters"));
		// -------------------------------------------------
		STARTING_SYNTAX_CHECK = S(UTF("De syntaxis wordt gecontroleerd…"));
		NO_ERRORS_DETECTED = S(UTF("Geen fouten gevonden."));
		NO_ERRORS_DETECTED_IN_ARGUMENT_DEFINITION = S(UTF("Geen fouten gevonden in de argumentdefinitie."));
		NO_ERRORS_DETECTED_IN_RECURSIVE_ARGUMENT_DEFINITION = S(UTF("Geen fouten gevonden in de definitie van het recursieve argument."));
		NO_ERRORS_DETECTED_IN_FUNCTION_DEFINITION = S(UTF("Geen fouten gevonden in de functiedefinitie."));
		NO_ERRORS_DETECTED_IN_CONSTANT_DEFINITION = S(UTF("Geen fouten gevonden in de definitie van de constante."));
		LEXICAL_ERROR_HAS_BEEN_FOUND = S(UTF("Er is een lexicale fout gevonden."));
		ERRORS_HAVE_BEEN_FOUND = S(UTF("Er zijn fouten gevonden."));
		ALREADY_CHECKED_NO_ERRORS = S(UTF("De syntaxis is al gecontroleerd en er zijn geen fouten gevonden."));
		SYNTAX_STATUS_UNKNOWN = S(UTF("Het resultaat van de syntaxiscontrole is onbekend."));
		PROBLEM_WITH_EXPRESSION_SYNTAX = S(UTF("Er is een probleem met de syntaxis van de expressie."));
		// -------------------------------------------------
		ENCOUNTERED = S(UTF("Aangetroffen"));
		AT_INDEX = S(UTF("op positie"));
		WAS_EXPECTING = S(UTF("Verwacht"));
		WAS_EXPECTING_ONE_OF = S(UTF("Een van de volgende opties werd verwacht"));
		WHILE_PARSING = S(UTF("tijdens het parseren"));
		BUT_GOT = S(UTF("maar gevonden"));
		LEXICAL_ERROR = S(UTF("Lexicale fout"));
		AFTER = S(UTF("na invoer"));
		UNEXPECTED_EXCEPTION_WAS_ENCOUNTERED = S(UTF("Er is een onverwachte uitzondering opgetreden. Waarschijnlijk is dit een fout in de parser. Meld deze fout."));
		UNEXPECTED_TOKEN_MANAGER_ERROR_WAS_ENCOUNTERED = S(UTF("Er is een onverwachte fout opgetreden in de lexicale analyse. Waarschijnlijk is dit een fout in de parser. Meld deze fout."));
		// -------------------------------------------------
		EXPRESSION_STRING_IS_EMPTY = S(UTF("De tekenreeks van de expressie is leeg."));
		EXPRESSION_DOES_NOT_CONTAIN_ANY_TOKENS = S(UTF("De expressie bevat geen tokens."));
		DUPLICATED_KEYWORD = S(UTF("Er zijn dubbele trefwoorden gevonden. Controleer de door de gebruiker gedefinieerde elementen. Overweeg de optie om ingebouwde tokens te overschrijven."));
		ELEMENT = S(UTF("Element"));
		ERROR = S(UTF("Fout"));
		EXCEPTION = S(UTF("Uitzondering"));
		TOKEN = S(UTF("Token"));
		INDEX = S(UTF("index"));
		INVALID_TOKEN = S(UTF("Ongeldig token."));
		INVALID_TOKEN_POSSIBLY_MISSING_MULTIPLICATION_OPERATOR = S(UTF("Ongeldig token. Mogelijk ontbreekt een vermenigvuldigingsteken. Probeer de modus voor impliciete vermenigvuldiging."));
		EXPRESSION_TOKENS = S(UTF("Tokens van de expressie"));
		NULL_TOKENS_LIST = S(UTF("De tokenlijst is null"));
		// -------------------------------------------------
		FUNCTION_WITH_EXTENDED_BODY_NO_ERRORS = S(UTF("Een door de gebruiker gedefinieerde functie met een externe implementatie wordt verondersteld foutloos te zijn."));
		ARGUMENT_WITH_EXTENDED_BODY_NO_ERRORS = S(UTF("Een door de gebruiker gedefinieerd argument met een externe implementatie wordt verondersteld foutloos te zijn."));
		PROVIDED_EXTENSION_IS_NULL = S(UTF("De opgegeven uitbreiding is null."));
		PROVIDED_STRING_IS_NULL = S(UTF("De opgegeven tekenreeks is null."));
		PROVIDED_ELEMENTS_ARE_NULL = S(UTF("De opgegeven elementen zijn null."));
		MULTIPLICATION_OPERATOR_MISSING_TRY_IMPLIED_MULTIPLICATION_MODE = S(UTF("Mogelijk ontbreekt een vermenigvuldigingsteken. Probeer de modus voor impliciete vermenigvuldiging."));
		// -------------------------------------------------
		STARTING_SYNTAX_CHECK_DEPENDENT_ARGUMENT = S(UTF("De syntaxis van het door de gebruiker gedefinieerde afhankelijke argument wordt gecontroleerd."));
		STARTING_SYNTAX_CHECK_RECURSIVE_ARGUMENT = S(UTF("De syntaxis van het door de gebruiker gedefinieerde recursieve argument wordt gecontroleerd."));
		STARTING_SYNTAX_CHECK_USER_DEFINED_FUNCTION = S(UTF("De syntaxis van de door de gebruiker gedefinieerde functie wordt gecontroleerd."));
		STARTING_SYNTAX_CHECK_VARIADIC_USER_DEFINED_FUNCTION = S(UTF("De syntaxis van de door de gebruiker gedefinieerde functie met een variabel aantal argumenten wordt gecontroleerd."));
		// -------------------------------------------------
		ARGUMENT_WAS_EXPECTED = S(UTF("Er werd een door de gebruiker gedefinieerd argument verwacht."));
		RECURSIVE_ARGUMENT_EXPECTING_1_PARAMETER = S(UTF("Een door de gebruiker gedefinieerd recursief argument vereist één parameter."));
		// -------------------------------------------------
		INCORRECT_NUMBER_OF_PARAMETERS_IN_USER_DEFINED_FUNCTION = S(UTF("Onjuist aantal parameters voor de door de gebruiker gedefinieerde functie."));
		// -------------------------------------------------
		INCORRECT_NUMBER_OF_FUNCTION_PARAMETERS = S(UTF("Onjuist aantal functieparameters."));
		EXPECTED = S(UTF("Verwacht"));
		PROVIDED = S(UTF("opgegeven"));
		USER_DEFINED_FUNCTION_EXPECTING_AT_LEAST_ONE_ARGUMENT = S(UTF("Onjuist aantal parameters voor de door de gebruiker gedefinieerde functie. Er is ten minste één argument vereist."));
		EXPECTED_EVEN_NUMBER_OF_ARGUMENTS = S(UTF("Er werd een even aantal argumenten verwacht."));
		// -------------------------------------------------
		INVALID_FUNCTION_NAME = S(UTF("Ongeldige functienaam."));
		INVALID_ARGUMENT_NAME = S(UTF("Ongeldige argumentnaam."));
		INVALID_CONSTANT_NAME = S(UTF("Ongeldige naam voor de constante."));
		INVALID_FUNCTION_DEFINITION = S(UTF("Ongeldige functiedefinitie."));
		INVALID_ARGUMENT_DEFINITION = S(UTF("Ongeldige argumentdefinitie."));
		INVALID_CONSTANT_DEFINITION = S(UTF("Ongeldige definitie van de constante."));
		PATTERN_DOES_NOT_MATCH = S(UTF("De tekst komt niet overeen met het patroon."));
		PATTERN_EXAMPLES = S(UTF("Voorbeelden die bij het patroon passen"));
		// -------------------------------------------------
		CONSTANT_WAS_EXPECTED = S(UTF("Er werd een constante waarde verwacht."));
		USER_CONSTANT_WAS_EXPECTED = S(UTF("Er werd een door de gebruiker gedefinieerde constante verwacht."));
		// -------------------------------------------------
		UNARY_FUNCTION_EXPECTS_1_PARAMETER = S(UTF("Een functie met één argument vereist één parameter."));
		BINARY_FUNCTION_EXPECTS_2_PARAMETERS = S(UTF("Een functie met twee argumenten vereist twee parameters."));
		TERNARY_FUNCTION_EXPECTS_3_PARAMETERS = S(UTF("Een functie met drie argumenten vereist drie parameters."));
		// -------------------------------------------------
		DERIVATIVE_OPERATOR_EXPECTS_2_OR_3_OR_4_OR_5_CALCULUS_PARAMETERS = S(UTF("De afgeleide-operator vereist 2, 3, 4 of 5 parameters."));
		ARGUMENT_WAS_EXPECTED_IN_A_DERIVATIVE_OPERATOR_INVOCATION = S(UTF("Er werd een argument verwacht bij de aanroep van de afgeleide-operator."));
		DUPLICATED_KEYWORDS_WERE_FOUND_IN_THE_CALCULUS_OPERATOR_INVOCATION = S(UTF("Er zijn dubbele trefwoorden gevonden bij de aanroep van de analyseoperator. Controleer de parameters van de operator."));
		ONE_TOKEN_WAS_EXPECTED_IN_THE_CALCULUS_OPERATOR_INVOCATION = S(UTF("Er werd één token verwacht bij de aanroep van de analyseoperator (een argument of een onbekende)."));
		NTH_ORDER_DERIVATIVE_OPERATOR_EXPECTS_3_OR_5_CALCULUS_PARAMETERS = S(UTF("De operator voor de afgeleide van orde n vereist 3 of 5 parameters."));
		INTEGRAL_SOLVE_OPERATOR_EXPECTS_4_CALCULUS_PARAMETERS = S(UTF("De operator voor integreren of oplossen vereist 4 parameters."));
		ITERATED_OPERATOR_EXPECTS_4_OR_5_CALCULUS_PARAMETERS = S(UTF("De iteratieoperator vereist 4 of 5 parameters."));
		FORWARD_BACKWARD_DIFFERENCE_EXPECTS_2_OR_3_PARAMETERS = S(UTF("De operator voor het voorwaartse of achterwaartse verschil vereist 2 of 3 parameters."));
		FORWARD_BACKWARD_DIFFERENCE_ARGUMENT_WAS_EXPECTED = S(UTF("Er werd een argument verwacht bij de aanroep van de operator voor het voorwaartse of achterwaartse verschil."));
		AT_LEAST_ONE_ARGUMENT_WAS_EXPECTED = S(UTF("Er werd ten minste één argument verwacht."));
		// -------------------------------------------------
		ERROR_WHILE_EXECUTING_THE_CALCULATE = S(UTF("Er is een fout opgetreden tijdens het rekenen."));
		RECURSION_CALLS_COUNTER_EXCEEDED = S(UTF("Het maximale aantal recursieve aanroepen is overschreden."));
		EVALUATION_DEPTH_LIMIT_EXCEEDED = S(UTF("De maximale evaluatiediepte is overschreden."));
		EVALUATION_STACK_OVERFLOW = S(UTF("De stack is tijdens de evaluatie uitgeput."));
		EVALUATION_WORK_LIMIT_EXCEEDED = S(UTF("De limiet voor het rekenwerk tijdens de evaluatie is overschreden."));
		DERIVATIVE_ORDER_LIMIT_EXCEEDED = S(UTF("De orde van de afgeleide overschrijdt het toegestane maximum."));
		RECURSION_CALLS_COUNTER = S(UTF("Teller van recursieve aanroepen"));
		STARTING_CALCULATION_LOOP = S(UTF("De rekenlus wordt gestart."));
		CANCEL_REQUEST_FINISHING = S(UTF("De berekening stopt na een verzoek om annulering."));
		INTERNAL_ERROR_STRANGE_TOKEN_LEVEL_FINISHING = S(UTF("Interne fout: onverwacht tokenniveau. De berekening stopt. Waarschijnlijk is dit een fout in de parser. Meld deze fout."));
		FATAL_ERROR_DO_NOT_KNOW_WHAT_TO_DO_WITH_THE_ENCOUNTERED_TOKEN = S(UTF("Fatale fout: het aangetroffen token kan niet worden verwerkt. Waarschijnlijk is dit een fout in de parser. Meld deze fout."));
		MAXIMUM_ERROR_MESSAGE_LENGTH_EXCEEDED = S(UTF("De maximale lengte van het foutbericht is overschreden."));
		// -------------------------------------------------
		STARTING = S(UTF("Bezig met starten…"));
		PARSING = S(UTF("Bezig met parseren"));
		FULLY_COMPILED = S(UTF("Volledig gecompileerd"));
		CALCULATED_VALUE = S(UTF("Berekende waarde"));
		EXITING = S(UTF("Wordt afgesloten."));
		DONE = S(UTF("klaar."));
		// -------------------------------------------------
		KEYWORD = S(UTF("Trefwoord"));
		SYNTAX = S(UTF("Syntaxis"));
		NUMBER = S(UTF("Getal"));
		NUMBER_LITERAL = S(UTF("Numerieke literal"));
		TYPE = S(UTF("Type"));
		SINCE = S(UTF("Sinds versie"));
		DESCRIPTION = S(UTF("Beschrijving"));
		// -------------------------------------------------
		CALC_STEPS_REGISTER_IS_EMPTY = S(UTF("Het register met rekenstappen is leeg."));
		CALC_STEPS_REGISTER_FOR = S(UTF("Register met rekenstappen voor"));
		ARGUMENT = S(UTF("Argument"));
		FUNCTION = S(UTF("Functie"));
		EXPRESSION = S(UTF("Expressie"));
		RESULT = S(UTF("resultaat"));
		COMPUTING_TIME = S(UTF("Rekentijd"));
		GROUP_SHORT = S(UTF("gr."));
		NUMBER_SHORT = S(UTF("nr."));
		FIRST = S(UTF("eerste"));
		LAST = S(UTF("laatste"));
		DESCRIPTION_SHORT = S(UTF("beschr."));
		STEP = S(UTF("stap"));
		// -------------------------------------------------
		SERIALIZATION_PERFORMED = S(UTF("Serialisatie uitgevoerd:"));
		DESERIALIZATION_PERFORMED = S(UTF("Deserialisatie uitgevoerd:"));
		NULL_OBJECT_PROVIDED = S(UTF("Er is null doorgegeven in plaats van een object."));
		NULL_FILE_PATH_PROVIDED = S(UTF("Er is null doorgegeven in plaats van een bestandspad."));
		FILE_PATH_ZERO_LENGTH_PROVIDED = S(UTF("Het bestandspad is leeg."));
		FILE_PATH_IS_NOT_A_FILE = S(UTF("Het pad verwijst niet naar een bestand:"));
		FILE_PATH_NOT_EXISTS = S(UTF("Het bestandspad bestaat niet:"));
		NULL_DATA_PROVIDED = S(UTF("Er is null doorgegeven in plaats van gegevens."));
		BINARY_SERIALIZATION_ENABLED = S(UTF("Binaire serialisatie is ingeschakeld. Gebruik deze mogelijkheid bewust en alleen voor zover nodig."));
		BINARY_SERIALIZATION_DISABLED = S(UTF("Binaire serialisatie is uitgeschakeld. Schakel deze mogelijkheid alleen in als u de beveiligingsrisico’s begrijpt."));
		// -------------------------------------------------
		USER_DEFINED_EXPRESSION = S(UTF("Door de gebruiker gedefinieerde expressie"));
		USER_DEFINED_ARGUMENT = S(UTF("Door de gebruiker gedefinieerd argument"));
		USER_DEFINED_CONSTANT = S(UTF("Door de gebruiker gedefinieerde constante"));
		USER_DEFINED_FUNCTION = S(UTF("Door de gebruiker gedefinieerde functie"));
		USER_DEFINED_RECURSIVE_ARGUMENT = S(UTF("Door de gebruiker gedefinieerd recursief argument"));
		// -------------------------------------------------
		HELP_CONTENT_LIMITED_TO_QUERY = S(UTF("Help die overeenkomt met de zoekopdracht"));
		ALL_HELP_CONTENT = S(UTF("Volledige helpinhoud."));
		CAPTION = S(UTF("Bijschrift"));
		// -------------------------------------------------
		WARNING_BINARY_SERIALIZATION_SECURITY_RISKS =
			S(UTF("BEVEILIGINGSWAARSCHUWING:")) + StringInvariant::NEW_LINE
			+ UTF("Deserialisatie van gegevens uit een niet-vertrouwde bron kan leiden tot beveiligingslekken in uw toepassing.") + StringInvariant::NEW_LINE
			+ UTF("Afhankelijk van de instellingen voor deserialisatie kunnen zulke gegevens leiden tot het uitvoeren van willekeurige code of een denial-of-serviceaanval.") + StringInvariant::NEW_LINE
			+ UTF("Niet-vertrouwde gegevens kunnen via het netwerk binnenkomen, bijvoorbeeld van een willekeurige client, of uit lokale opslag waarin ze mogelijk zijn gemanipuleerd.") + StringInvariant::NEW_LINE
			+ UTF("Een tussenpartij kan gegevens ook wijzigen tijdens transport via een verbinding zonder authenticatie. Andere bronnen zijn eveneens mogelijk.") + StringInvariant::NEW_LINE
			+ UTF("MathParser.org-mXparser biedt geen middelen om de authenticiteit van gegevens te controleren of ze tegen manipulatie te beschermen.") + StringInvariant::NEW_LINE
			+ UTF("Controleer met een geschikte methode de authenticiteit van de gegevens voordat u ze deserialiseert.") + StringInvariant::NEW_LINE
			+ UTF("Neem deze risico’s serieus. Projecten, bedrijven en gebruikers van serialisatiebibliotheken hebben al schade ondervonden door deserialisatie van niet-vertrouwde gebruikersgegevens.") + StringInvariant::NEW_LINE
			;
		// -------------------------------------------------
		BINARY_RELATION = S(UTF("Binaire relatie"));
		BITWISE_OPERATOR = S(UTF("Bitsgewijze operator"));
		BOOLEAN_OPERATOR = S(UTF("Logische operator"));
		CALCULUS_OPERATOR = S(UTF("Analyseoperator"));
		CONSTANT_VALUE = S(UTF("Constante waarde"));
		FUNCTION_1_ARG = S(UTF("Functie met één argument"));
		FUNCTION_2_ARG = S(UTF("Functie met twee argumenten"));
		FUNCTION_3_ARG = S(UTF("Functie met drie argumenten"));
		FUNCTION_VARIADIC = S(UTF("Functie met een variabel aantal argumenten"));
		OPERATOR = S(UTF("Operator"));
		PARSER_SYMBOL = S(UTF("Parsersymbool"));
		RANDOM_VARIABLE = S(UTF("Stochastische variabele"));
		UNIT = S(UTF("Eenheid"));
		DIMENSIONLESS_UNIT = S(UTF("Dimensieloze eenheid"));
		ITERATED_OPERATOR = S(UTF("Iteratieoperator"));
		// -------------------------------------------------
		RATIO_FRACTION = S(UTF("Verhouding / breuk"));
		METRIC_PREFIX = S(UTF("Metrisch voorvoegsel"));
		UNIT_OF_LENGTH = S(UTF("Lengte-eenheid"));
		UNIT_OF_AREA = S(UTF("Oppervlakte-eenheid"));
		UNIT_OF_VOLUME = S(UTF("Volume-eenheid"));
		UNIT_OF_TIME = S(UTF("Tijdseenheid"));
		UNIT_OF_MASS = S(UTF("Massa-eenheid"));
		UNIT_OF_INFORMATION = S(UTF("Eenheid van informatie"));
		UNIT_OF_ENERGY = S(UTF("Energie-eenheid"));
		UNIT_OF_SPEED = S(UTF("Snelheidseenheid"));
		UNIT_OF_ACCELERATION = S(UTF("Versnellingseenheid"));
		UNIT_OF_ANGLE = S(UTF("Hoekeenheid"));
		// -------------------------------------------------
		PHYSICAL_CONSTANT = S(UTF("Natuurkundige constante"));
		ASTRONOMICAL_CONSTANT = S(UTF("Astronomische constante"));
		MATHEMATICAL_CONSTANT = S(UTF("Wiskundige constante"));
		// -------------------------------------------------
		PROBABILITY_DISTRIBUTION_FUNCTION = S(UTF("Kansdichtheidsfunctie"));
		CUMULATIVE_DISTRIBUTION_FUNCTION = S(UTF("Cumulatieve verdelingsfunctie"));
		QUANTILE_FUNCTION = S(UTF("Kwantielfunctie (inverse van de cumulatieve verdelingsfunctie)"));
		// -------------------------------------------------
		STUDENTS_T_DISTRIBUTION = S(UTF("Student-t-verdeling"));
		CHI_SQUARED_DISTRIBUTION = S(UTF("Chikwadraatverdeling"));
		SNEDECORS_F_DISTRIBUTION = S(UTF("F-verdeling van Snedecor (Fisher–Snedecorverdeling)"));
		UNIFORM_CONTINUOUS_DISTRIBUTION = S(UTF("Continue uniforme verdeling"));
		UNIFORM_DISCRETE_DISTRIBUTION = S(UTF("Discrete uniforme verdeling"));
		NORMAL_DISTRIBUTION = S(UTF("Normale verdeling"));
		// -------------------------------------------------
		RANDOM_INTEGER = S(UTF("Willekeurig geheel getal"));
		RANDOM_NATURAL_NUMBER = S(UTF("Willekeurig positief geheel getal"));
		RANDOM_NATURAL_NUMBER_INCLUDING_0 = S(UTF("Willekeurig natuurlijk getal, inclusief nul"));
		// -------------------------------------------------
		SPECIAL_FUNCTION = S(UTF("Speciale functie"));
		// -------------------------------------------------
		SEMI_MAJOR_AXIS = S(UTF("Halve lange as"));
		// -------------------------------------------------
		BINARY_RELATION_EQ = S(UTF("Gelijkheid"));
		BINARY_RELATION_NEQ = S(UTF("Ongelijkheid (niet gelijk aan)"));
		BINARY_RELATION_LT = S(UTF("Kleiner dan"));
		BINARY_RELATION_GT = S(UTF("Groter dan"));
		BINARY_RELATION_LEQ = S(UTF("Kleiner dan of gelijk aan"));
		BINARY_RELATION_GEQ = S(UTF("Groter dan of gelijk aan"));
		// -------------------------------------------------
		BITWISE_OPERATOR_COMPL = S(UTF("Bitsgewijs complement (NOT)"));
		BITWISE_OPERATOR_AND = S(UTF("Bitsgewijze EN (AND)"));
		BITWISE_OPERATOR_XOR = S(UTF("Bitsgewijze exclusieve OF (XOR)"));
		BITWISE_OPERATOR_OR = S(UTF("Bitsgewijze OF (OR)"));
		BITWISE_OPERATOR_LEFT_SHIFT = S(UTF("Bitsgewijze verschuiving naar links met teken"));
		BITWISE_OPERATOR_RIGHT_SHIFT = S(UTF("Bitsgewijze verschuiving naar rechts met teken"));
		BITWISE_OPERATOR_NAND = S(UTF("Negatie van bitsgewijze EN (NAND)"));
		BITWISE_OPERATOR_NOR = S(UTF("Negatie van bitsgewijze OF (NOR)"));
		BITWISE_OPERATOR_XNOR = S(UTF("Negatie van bitsgewijze exclusieve OF (XNOR)"));
		// -------------------------------------------------
		BOOLEAN_OPERATOR_AND = S(UTF("Logische conjunctie"));
		BOOLEAN_OPERATOR_OR = S(UTF("Logische disjunctie"));
		BOOLEAN_OPERATOR_NEG = S(UTF("Negatie"));
		BOOLEAN_OPERATOR_NAND = S(UTF("Sheffer-streep (negatie van de conjunctie)"));
		BOOLEAN_OPERATOR_NOR = S(UTF("Gezamenlijke negatie (NOR)"));
		BOOLEAN_OPERATOR_XOR = S(UTF("Exclusieve disjunctie"));
		BOOLEAN_OPERATOR_IMP = S(UTF("Implicatie"));
		BOOLEAN_OPERATOR_CIMP = S(UTF("Omgekeerde implicatie"));
		BOOLEAN_OPERATOR_NIMP = S(UTF("Negatie van de implicatie"));
		BOOLEAN_OPERATOR_CNIMP = S(UTF("Negatie van de omgekeerde implicatie"));
		BOOLEAN_OPERATOR_EQV = S(UTF("Logische equivalentie"));
		// -------------------------------------------------
		CALCULUS_OPERATOR_SUM = S(UTF("Som"));
		CALCULUS_OPERATOR_PROD = S(UTF("Product"));
		CALCULUS_OPERATOR_INT = S(UTF("Bepaalde integraal"));
		CALCULUS_OPERATOR_DER = S(UTF("Afgeleide"));
		CALCULUS_OPERATOR_DER_LEFT = S(UTF("Linkerafgeleide"));
		CALCULUS_OPERATOR_DER_RIGHT = S(UTF("Rechterafgeleide"));
		CALCULUS_OPERATOR_DERN = S(UTF("Afgeleide van orde n"));
		CALCULUS_OPERATOR_FORW_DIFF = S(UTF("Voorwaarts verschil"));
		CALCULUS_OPERATOR_BACKW_DIFF = S(UTF("Achterwaarts verschil"));
		CALCULUS_OPERATOR_AVG = S(UTF("Rekenkundig gemiddelde"));
		CALCULUS_OPERATOR_VAR = S(UTF("Gecorrigeerde steekproefvariantie (met deler n − 1)"));
		CALCULUS_OPERATOR_STD = S(UTF("Steekproefstandaardafwijking (vierkantswortel van de gecorrigeerde variantie)"));
		CALCULUS_OPERATOR_MIN = S(UTF("Kleinste waarde"));
		CALCULUS_OPERATOR_MAX = S(UTF("Grootste waarde"));
		CALCULUS_OPERATOR_SOLVE = S(UTF("Vergelijkingen oplossen (nulpunten zoeken)"));
		// -------------------------------------------------
		CONSTANT_VALUE_PI = S(UTF("Pi (het getal van Archimedes of Ludolph)"));
		CONSTANT_VALUE_EULER = S(UTF("Het getal van Euler of Napier (grondtal van de natuurlijke logaritme)"));
		CONSTANT_VALUE_EULER_MASCHERONI = S(UTF("Constante van Euler en Mascheroni"));
		CONSTANT_VALUE_GOLDEN_RATIO = S(UTF("Gulden snede"));
		CONSTANT_VALUE_PLASTIC = S(UTF("Plastisch getal"));
		CONSTANT_VALUE_EMBREE_TREFETHEN = S(UTF("Constante van Embree en Trefethen"));
		CONSTANT_VALUE_FEIGENBAUM_DELTA = S(UTF("Feigenbaumconstante δ"));
		CONSTANT_VALUE_FEIGENBAUM_ALPHA = S(UTF("Feigenbaumconstante α"));
		CONSTANT_VALUE_TWIN_PRIME = S(UTF("Constante voor priemtweelingen"));
		CONSTANT_VALUE_MEISSEL_MERTEENS = S(UTF("Constante van Meissel en Mertens"));
		CONSTANT_VALUE_BRAUN_TWIN_PRIME = S(UTF("Constante van Brun voor priemtweelingen"));
		CONSTANT_VALUE_BRAUN_PRIME_QUADR = S(UTF("Constante van Brun voor priemvierlingen"));
		CONSTANT_VALUE_BRUIJN_NEWMAN = S(UTF("Constante van de Bruijn en Newman"));
		CONSTANT_VALUE_CATALAN = S(UTF("Constante van Catalan"));
		CONSTANT_VALUE_LANDAU_RAMANUJAN = S(UTF("Constante van Landau en Ramanujan"));
		CONSTANT_VALUE_VISWANATH = S(UTF("Constante van Viswanath"));
		CONSTANT_VALUE_LEGENDRE = S(UTF("Constante van Legendre"));
		CONSTANT_VALUE_RAMANUJAN_SOLDNER = S(UTF("Constante van Ramanujan en Soldner"));
		CONSTANT_VALUE_ERDOS_BORWEIN = S(UTF("Constante van Erdős en Borwein"));
		CONSTANT_VALUE_BERNSTEIN = S(UTF("Constante van Bernstein"));
		CONSTANT_VALUE_GAUSS_KUZMIN_WIRSING = S(UTF("Constante van Gauss, Koezmin en Wirsing"));
		CONSTANT_VALUE_HAFNER_SARNAK_MCCURLEY = S(UTF("Constante van Hafner, Sarnak en McCurley"));
		CONSTANT_VALUE_GOLOMB_DICKMAN = S(UTF("Constante van Golomb en Dickman"));
		CONSTANT_VALUE_CAHEN = S(UTF("Constante van Cahen"));
		CONSTANT_VALUE_LAPLACE_LIMIT = S(UTF("Limietconstante van Laplace"));
		CONSTANT_VALUE_ALLADI_GRINSTEAD = S(UTF("Constante van Alladi en Grinstead"));
		CONSTANT_VALUE_LENGYEL = S(UTF("Constante van Lengyel"));
		CONSTANT_VALUE_LEVY = S(UTF("Constante van Lévy"));
		CONSTANT_VALUE_APERY = S(UTF("Constante van Apéry"));
		CONSTANT_VALUE_MILLS = S(UTF("Constante van Mills"));
		CONSTANT_VALUE_BACKHOUSE = S(UTF("Constante van Backhouse"));
		CONSTANT_VALUE_PORTER = S(UTF("Constante van Porter"));
		CONSTANT_VALUE_LIEB_QUARE_ICE = S(UTF("Constante van Lieb voor vierkant ijs"));
		CONSTANT_VALUE_NIVEN = S(UTF("Constante van Niven"));
		CONSTANT_VALUE_SIERPINSKI = S(UTF("Constante van Sierpiński"));
		CONSTANT_VALUE_KHINCHIN = S(UTF("Constante van Chintchin"));
		CONSTANT_VALUE_FRANSEN_ROBINSON = S(UTF("Constante van Fransen en Robinson"));
		CONSTANT_VALUE_LANDAU = S(UTF("Constante van Landau"));
		CONSTANT_VALUE_PARABOLIC = S(UTF("Parabolische constante"));
		CONSTANT_VALUE_OMEGA = S(UTF("Omegaconstante"));
		CONSTANT_VALUE_MRB = S(UTF("MRB-constante"));
		CONSTANT_VALUE_LI2 = S(UTF("Logaritmische integraal in het punt 2"));
		CONSTANT_VALUE_GOMPERTZ = S(UTF("Constante van Gompertz"));
		CONSTANT_VALUE_LIGHT_SPEED = S(UTF("Lichtsnelheid in vacuüm"));
		CONSTANT_VALUE_GRAVITATIONAL_CONSTANT = S(UTF("Gravitatieconstante"));
		CONSTANT_VALUE_GRAVIT_ACC_EARTH = S(UTF("Valversnelling op aarde"));
		CONSTANT_VALUE_PLANCK_CONSTANT = S(UTF("Constante van Planck"));
		CONSTANT_VALUE_PLANCK_CONSTANT_REDUCED = S(UTF("Gereduceerde constante van Planck (constante van Dirac)"));
		CONSTANT_VALUE_PLANCK_LENGTH = S(UTF("Plancklengte"));
		CONSTANT_VALUE_PLANCK_MASS = S(UTF("Planckmassa"));
		CONSTANT_VALUE_PLANCK_TIME = S(UTF("Plancktijd"));
		CONSTANT_VALUE_LIGHT_YEAR = S(UTF("Lichtjaar"));
		CONSTANT_VALUE_ASTRONOMICAL_UNIT = S(UTF("Astronomische eenheid"));
		CONSTANT_VALUE_PARSEC = S(UTF("Parsec"));
		CONSTANT_VALUE_KILOPARSEC = S(UTF("Kiloparsec"));
		CONSTANT_VALUE_EARTH_RADIUS_EQUATORIAL = S(UTF("Equatoriale straal van de aarde"));
		CONSTANT_VALUE_EARTH_RADIUS_POLAR = S(UTF("Polaire straal van de aarde"));
		CONSTANT_VALUE_EARTH_RADIUS_MEAN = S(UTF("Gemiddelde straal van de aarde"));
		CONSTANT_VALUE_EARTH_MASS = S(UTF("Massa van de aarde"));
		CONSTANT_VALUE_EARTH_SEMI_MAJOR_AXIS = S(UTF("Afstand tussen de aarde en de zon"));
		CONSTANT_VALUE_MOON_RADIUS_MEAN = S(UTF("Gemiddelde straal van de maan"));
		CONSTANT_VALUE_MOON_MASS = S(UTF("Massa van de maan"));
		CONSTANT_VALUE_MOON_SEMI_MAJOR_AXIS = S(UTF("Afstand tussen de maan en de aarde"));
		CONSTANT_VALUE_SOLAR_RADIUS = S(UTF("Gemiddelde straal van de zon"));
		CONSTANT_VALUE_SOLAR_MASS = S(UTF("Massa van de zon"));
		CONSTANT_VALUE_MERCURY_RADIUS_MEAN = S(UTF("Gemiddelde straal van Mercurius"));
		CONSTANT_VALUE_MERCURY_MASS = S(UTF("Massa van Mercurius"));
		CONSTANT_VALUE_MERCURY_SEMI_MAJOR_AXIS = S(UTF("Afstand tussen Mercurius en de zon"));
		CONSTANT_VALUE_VENUS_RADIUS_MEAN = S(UTF("Gemiddelde straal van Venus"));
		CONSTANT_VALUE_VENUS_MASS = S(UTF("Massa van Venus"));
		CONSTANT_VALUE_VENUS_SEMI_MAJOR_AXIS = S(UTF("Afstand tussen Venus en de zon"));
		CONSTANT_VALUE_MARS_RADIUS_MEAN = S(UTF("Gemiddelde straal van Mars"));
		CONSTANT_VALUE_MARS_MASS = S(UTF("Massa van Mars"));
		CONSTANT_VALUE_MARS_SEMI_MAJOR_AXIS = S(UTF("Afstand tussen Mars en de zon"));
		CONSTANT_VALUE_JUPITER_RADIUS_MEAN = S(UTF("Gemiddelde straal van Jupiter"));
		CONSTANT_VALUE_JUPITER_MASS = S(UTF("Massa van Jupiter"));
		CONSTANT_VALUE_JUPITER_SEMI_MAJOR_AXIS = S(UTF("Afstand tussen Jupiter en de zon"));
		CONSTANT_VALUE_SATURN_RADIUS_MEAN = S(UTF("Gemiddelde straal van Saturnus"));
		CONSTANT_VALUE_SATURN_MASS = S(UTF("Massa van Saturnus"));
		CONSTANT_VALUE_SATURN_SEMI_MAJOR_AXIS = S(UTF("Afstand tussen Saturnus en de zon"));
		CONSTANT_VALUE_URANUS_RADIUS_MEAN = S(UTF("Gemiddelde straal van Uranus"));
		CONSTANT_VALUE_URANUS_MASS = S(UTF("Massa van Uranus"));
		CONSTANT_VALUE_URANUS_SEMI_MAJOR_AXIS = S(UTF("Afstand tussen Uranus en de zon"));
		CONSTANT_VALUE_NEPTUNE_RADIUS_MEAN = S(UTF("Gemiddelde straal van Neptunus"));
		CONSTANT_VALUE_NEPTUNE_MASS = S(UTF("Massa van Neptunus"));
		CONSTANT_VALUE_NEPTUNE_SEMI_MAJOR_AXIS = S(UTF("Afstand tussen Neptunus en de zon"));
		CONSTANT_VALUE_TRUE = S(UTF("De logische waarde waar, weergegeven als 1"));
		CONSTANT_VALUE_FALSE = S(UTF("De logische waarde onwaar, weergegeven als 0"));
		CONSTANT_VALUE_NPAR = S(UTF("Automatisch aangemaakte constante voor een door de gebruiker gedefinieerde functie, die het aantal meegegeven argumenten teruggeeft"));
		CONSTANT_VALUE_NAN = S(UTF("Geen getal (NaN)"));
		// -------------------------------------------------
		FUNCTION_1_ARG_SIN = S(UTF("Sinus"));
		FUNCTION_1_ARG_COS = S(UTF("Cosinus"));
		FUNCTION_1_ARG_TAN = S(UTF("Tangens"));
		FUNCTION_1_ARG_CTAN = S(UTF("Cotangens"));
		FUNCTION_1_ARG_SEC = S(UTF("Secans"));
		FUNCTION_1_ARG_COSEC = S(UTF("Cosecans"));
		FUNCTION_1_ARG_ASIN = S(UTF("Arcsinus"));
		FUNCTION_1_ARG_ACOS = S(UTF("Arccosinus"));
		FUNCTION_1_ARG_ATAN = S(UTF("Arctangens"));
		FUNCTION_1_ARG_ACTAN = S(UTF("Arccotangens"));
		FUNCTION_1_ARG_LN = S(UTF("Natuurlijke logaritme (grondtal e)"));
		FUNCTION_1_ARG_LOG2 = S(UTF("Binaire logaritme (grondtal 2)"));
		FUNCTION_1_ARG_LOG10 = S(UTF("Decimale logaritme (grondtal 10)"));
		FUNCTION_1_ARG_RAD = S(UTF("Omrekening van graden naar radialen"));
		FUNCTION_1_ARG_EXP = S(UTF("Exponentiële functie"));
		FUNCTION_1_ARG_SQRT = S(UTF("Vierkantswortel"));
		FUNCTION_1_ARG_SINH = S(UTF("Hyperbolische sinus"));
		FUNCTION_1_ARG_COSH = S(UTF("Hyperbolische cosinus"));
		FUNCTION_1_ARG_TANH = S(UTF("Hyperbolische tangens"));
		FUNCTION_1_ARG_COTH = S(UTF("Hyperbolische cotangens"));
		FUNCTION_1_ARG_SECH = S(UTF("Hyperbolische secans"));
		FUNCTION_1_ARG_CSCH = S(UTF("Hyperbolische cosecans"));
		FUNCTION_1_ARG_DEG = S(UTF("Omrekening van radialen naar graden"));
		FUNCTION_1_ARG_ABS = S(UTF("Absolute waarde"));
		FUNCTION_1_ARG_SGN = S(UTF("Tekenfunctie (signum)"));
		FUNCTION_1_ARG_FLOOR = S(UTF("Afronden naar beneden op een geheel getal"));
		FUNCTION_1_ARG_CEIL = S(UTF("Afronden naar boven op een geheel getal"));
		FUNCTION_1_ARG_NOT = S(UTF("Negatie"));
		FUNCTION_1_ARG_ARSINH = S(UTF("Inverse hyperbolische sinus"));
		FUNCTION_1_ARG_ARCOSH = S(UTF("Inverse hyperbolische cosinus"));
		FUNCTION_1_ARG_ARTANH = S(UTF("Inverse hyperbolische tangens"));
		FUNCTION_1_ARG_ARCOTH = S(UTF("Inverse hyperbolische cotangens"));
		FUNCTION_1_ARG_ARSECH = S(UTF("Inverse hyperbolische secans"));
		FUNCTION_1_ARG_ARCSCH = S(UTF("Inverse hyperbolische cosecans"));
		FUNCTION_1_ARG_SA = S(UTF("Genormaliseerde sinc-functie"));
		FUNCTION_1_ARG_SINC = S(UTF("Ongenormaliseerde sinc-functie"));
		FUNCTION_1_ARG_BELL_NUMBER = S(UTF("Getal van Bell"));
		FUNCTION_1_ARG_LUCAS_NUMBER = S(UTF("Getal van Lucas"));
		FUNCTION_1_ARG_FIBONACCI_NUMBER = S(UTF("Getal van Fibonacci"));
		FUNCTION_1_ARG_CATALAN_NUMBER = S(UTF("Getal van Catalan"));
		FUNCTION_1_ARG_HARMONIC_NUMBER = S(UTF("Harmonisch getal"));
		FUNCTION_1_ARG_IS_PRIME = S(UTF("Priemgetaltest"));
		FUNCTION_1_ARG_PRIME_COUNT = S(UTF("Aantal priemgetallen tot en met het opgegeven getal"));
		FUNCTION_1_ARG_EXP_INT = S(UTF("Exponentiële integraal"));
		FUNCTION_1_ARG_LOG_INT = S(UTF("Logaritmische integraal"));
		FUNCTION_1_ARG_OFF_LOG_INT = S(UTF("Verschoven logaritmische integraal"));
		FUNCTION_1_ARG_GAUSS_ERF = S(UTF("Gaussische foutfunctie"));
		FUNCTION_1_ARG_GAUSS_ERFC = S(UTF("Complementaire Gaussische foutfunctie"));
		FUNCTION_1_ARG_GAUSS_ERF_INV = S(UTF("Inverse van de Gaussische foutfunctie"));
		FUNCTION_1_ARG_GAUSS_ERFC_INV = S(UTF("Inverse van de complementaire Gaussische foutfunctie"));
		FUNCTION_1_ARG_ULP = S(UTF("Eenheid op de laatste positie (ULP)"));
		FUNCTION_1_ARG_ISNAN = S(UTF("Geeft waar terug als de waarde NaN is, anders onwaar"));
		FUNCTION_1_ARG_NDIG10 = S(UTF("Aantal cijfers in het tientallig stelsel"));
		FUNCTION_1_ARG_NFACT = S(UTF("Aantal verschillende priemfactoren in de priemfactorontbinding"));
		FUNCTION_1_ARG_ARCSEC = S(UTF("Arcsecans"));
		FUNCTION_1_ARG_ARCCSC = S(UTF("Arccosecans"));
		FUNCTION_1_ARG_GAMMA = S(UTF("Gammafunctie"));
		FUNCTION_1_ARG_LAMBERT_W0 = S(UTF("Lambert-W-functie, hoofdtak 0 (omegafunctie of productlogaritme)"));
		FUNCTION_1_ARG_LAMBERT_W1 = S(UTF("Lambert-W-functie, tak −1 (omegafunctie of productlogaritme)"));
		FUNCTION_1_ARG_SGN_GAMMA = S(UTF("Teken van de gammafunctie"));
		FUNCTION_1_ARG_LOG_GAMMA = S(UTF("Logaritme van de gammafunctie"));
		FUNCTION_1_ARG_DI_GAMMA = S(UTF("Digammafunctie, de logaritmische afgeleide van de gammafunctie"));
		FUNCTION_1_ARG_PARAM = S(UTF("Automatisch aangemaakte functie die voor een door de gebruiker gedefinieerde functie de waarde van het argument op index i teruggeeft"));
		// -------------------------------------------------
		FUNCTION_2_ARG_ATAN2 = S(UTF("Arctangens met twee argumenten"));
		FUNCTION_2_ARG_LOG = S(UTF("Logaritme"));
		FUNCTION_2_ARG_MOD = S(UTF("Rest bij deling (modulo)"));
		FUNCTION_2_ARG_BINOM_COEFF = S(UTF("Binomiaalcoëfficiënt, het aantal combinaties van k elementen uit een verzameling van n elementen"));
		FUNCTION_2_ARG_BERNOULLI_NUMBER = S(UTF("Bernoulligetallen"));
		FUNCTION_2_ARG_STIRLING1_NUMBER = S(UTF("Stirlinggetallen van de eerste soort"));
		FUNCTION_2_ARG_STIRLING2_NUMBER = S(UTF("Stirlinggetallen van de tweede soort"));
		FUNCTION_2_ARG_WORPITZKY_NUMBER = S(UTF("Getal van Worpitzky"));
		FUNCTION_2_ARG_EULER_NUMBER = S(UTF("Getal van Euler"));
		FUNCTION_2_ARG_KRONECKER_DELTA = S(UTF("Kroneckerdelta"));
		FUNCTION_2_ARG_EULER_POLYNOMIAL = S(UTF("Eulerpolynoom"));
		FUNCTION_2_ARG_HARMONIC_NUMBER = S(UTF("Harmonisch getal"));
		FUNCTION_2_ARG_ROUND = S(UTF("Afronden op de dichtstbijzijnde waarde, precies halverwege van nul af (HALF_UP)"));
		FUNCTION_2_ARG_NDIG = S(UTF("Aantal cijfers waarmee het getal in een stelsel met het gegeven grondtal wordt weergegeven"));
		FUNCTION_2_ARG_DIGIT10 = S(UTF("Cijfer op positie 1 tot en met n van links, of 0 tot en met −(n−1) van rechts, in het tientallig stelsel"));
		FUNCTION_2_ARG_FACTVAL = S(UTF("Waarde van de priemfactor op positie 1 tot en met nfact(n), met de priemfactoren oplopend gerangschikt"));
		FUNCTION_2_ARG_FACTEXP = S(UTF("Exponent (multipliciteit) van de priemfactor op positie 1 tot en met nfact(n), met de priemfactoren oplopend gerangschikt op hun waarde"));
		FUNCTION_2_ARG_ROOT = S(UTF("Wortel van orde n"));
		FUNCTION_2_ARG_INC_GAMMA_LOWER = S(UTF("Onderste onvolledige gammafunctie"));
		FUNCTION_2_ARG_INC_GAMMA_UPPER = S(UTF("Bovenste onvolledige gammafunctie"));
		FUNCTION_2_ARG_REG_GAMMA_LOWER = S(UTF("Geregulariseerde onderste gammafunctie P"));
		FUNCTION_2_ARG_REG_GAMMA_UPPER = S(UTF("Geregulariseerde bovenste gammafunctie Q"));
		FUNCTION_2_ARG_PERMUTATIONS = S(UTF("Aantal k-permutaties zonder herhaling uit een verzameling van n elementen"));
		FUNCTION_2_ARG_BETA = S(UTF("Bètafunctie (Eulerintegraal van de eerste soort)"));
		FUNCTION_2_ARG_LOG_BETA = S(UTF("Logaritme van de bètafunctie (Eulerintegraal van de eerste soort)"));
		// -------------------------------------------------
		FUNCTION_3_ARG_IF = S(UTF("Voorwaardelijke functie (als)"));
		FUNCTION_3_ARG_CHI = S(UTF("Indicatorfunctie voor x in (a, b)"));
		FUNCTION_3_ARG_CHI_LR = S(UTF("Indicatorfunctie voor x in [a, b]"));
		FUNCTION_3_ARG_CHI_L = S(UTF("Indicatorfunctie voor x in [a, b)"));
		FUNCTION_3_ARG_CHI_R = S(UTF("Indicatorfunctie voor x in (a, b]"));
		FUNCTION_3_ARG_DIGIT = S(UTF("Cijfer op positie 1 tot en met n van links, of 0 tot en met −(n−1) van rechts, in het stelsel met het gegeven grondtal"));
		FUNCTION_3_ARG_INC_BETA = S(UTF("Onvolledige bètafunctie (onvolledige Eulerintegraal van de eerste soort)"));
		FUNCTION_3_ARG_REG_BETA = S(UTF("Geregulariseerde onvolledige bètafunctie (geregulariseerde onvolledige Eulerintegraal van de eerste soort)"));
		// -------------------------------------------------
		FUNCTION_VARIADIC_IFF = S(UTF("Voorwaardelijke functie met meerdere takken"));
		FUNCTION_VARIADIC_MIN = S(UTF("Minimum"));
		FUNCTION_VARIADIC_MAX = S(UTF("Maximum"));
		FUNCTION_VARIADIC_CONT_FRAC = S(UTF("Kettingbreuk"));
		FUNCTION_VARIADIC_CONT_POL = S(UTF("Polynoom in de teller van een kettingbreuk (continuant)"));
		FUNCTION_VARIADIC_GCD = S(UTF("Grootste gemene deler"));
		FUNCTION_VARIADIC_LCM = S(UTF("Kleinste gemene veelvoud"));
		FUNCTION_VARIADIC_SUM = S(UTF("Som"));
		FUNCTION_VARIADIC_PROD = S(UTF("Product"));
		FUNCTION_VARIADIC_AVG = S(UTF("Rekenkundig gemiddelde"));
		FUNCTION_VARIADIC_VAR = S(UTF("Gecorrigeerde steekproefvariantie (met deler n − 1)"));
		FUNCTION_VARIADIC_STD = S(UTF("Steekproefstandaardafwijking (vierkantswortel van de gecorrigeerde variantie)"));
		FUNCTION_VARIADIC_RND_LIST = S(UTF("Willekeurig getal uit de opgegeven lijst"));
		FUNCTION_VARIADIC_COALESCE = S(UTF("Geeft de eerste waarde terug die geen NaN is"));
		FUNCTION_VARIADIC_OR = S(UTF("Logische disjunctie (OR) met een variabel aantal argumenten"));
		FUNCTION_VARIADIC_AND = S(UTF("Logische conjunctie (AND) met een variabel aantal argumenten"));
		FUNCTION_VARIADIC_XOR = S(UTF("Exclusieve disjunctie (XOR) met een variabel aantal argumenten"));
		FUNCTION_VARIADIC_ARGMIN = S(UTF("Positie van het eerste voorkomen van het minimum (geteld vanaf 1)"));
		FUNCTION_VARIADIC_ARGMAX = S(UTF("Positie van het eerste voorkomen van het maximum (geteld vanaf 1)"));
		FUNCTION_VARIADIC_MEDIAN = S(UTF("Steekproefmediaan"));
		FUNCTION_VARIADIC_MODE = S(UTF("Modus (de waarde die het vaakst voorkomt)"));
		FUNCTION_VARIADIC_BASE = S(UTF("Geeft het getal terug dat door een lijst cijfers in het stelsel met het gegeven grondtal wordt weergegeven"));
		FUNCTION_VARIADIC_NDIST = S(UTF("Aantal verschillende waarden"));
		// -------------------------------------------------
		OPERATOR_PLUS = S(UTF("Optellen"));
		OPERATOR_MINUS = S(UTF("Aftrekken"));
		OPERATOR_MULTIPLY = S(UTF("Vermenigvuldigen"));
		OPERATOR_DIVIDE = S(UTF("Delen"));
		OPERATOR_DIVIDE_QUOTIENT = S(UTF("Gehele deling (quotiënt)"));
		OPERATOR_NAN_COALESCE = S(UTF("Eerste waarde die geen NaN is"));
		OPERATOR_POWER = S(UTF("Machtsverheffing"));
		OPERATOR_FACT = S(UTF("Faculteit"));
		OPERATOR_MOD = S(UTF("Rest bij deling (modulo)"));
		OPERATOR_PERC = S(UTF("Percentage"));
		OPERATOR_TETRATION = S(UTF("Tetratie (vierde hyperbewerking, machtstoren)"));
		OPERATOR_SQUARE_ROOT = S(UTF("Vierkantswortel"));
		OPERATOR_CUBE_ROOT = S(UTF("Derdemachtswortel"));
		OPERATOR_FOURTH_ROOT = S(UTF("Vierdemachtswortel"));
		// -------------------------------------------------
		PARSER_SYMBOL_LEFT_PARENTHESES = S(UTF("Openingshaakje"));
		PARSER_SYMBOL_RIGHT_PARENTHESES = S(UTF("Sluitingshaakje"));
		PARSER_SYMBOL_COMMA = S(UTF("Komma (scheidingsteken voor functieparameters)"));
		PARSER_SYMBOL_SEMI = S(UTF("Puntkomma (scheidingsteken voor functieparameters)"));
		PARSER_SYMBOL_BLANK = S(UTF("Witruimteteken"));
		PARSER_SYMBOL_NUMBER_INTEGER = S(UTF("Geheel getal"));
		PARSER_SYMBOL_NUMBER_DECIMAL = S(UTF("Decimaal getal"));
		PARSER_SYMBOL_NUMBER_LEADING_ZERO = S(UTF("Met voorloopnul"));
		PARSER_SYMBOL_NUMBER_SCI_NOTATION = S(UTF("Wetenschappelijke notatie"));
		PARSER_SYMBOL_NUMBER_NO_LEADING_ZERO = S(UTF("Zonder voorloopnul"));
		PARSER_SYMBOL_NUMBER_FRACTIONS = S(UTF("Breuken"));
		PARSER_SYMBOL_NUMBER_OTHER_NUMERAL_SYSTEMS = S(UTF("Andere talstelsels"));
		PARSER_SYMBOL_UNICODE_MATH = S(UTF(" - Wiskundig Unicode-symbool"));
		// -------------------------------------------------
		DIMENSIONLESS_UNIT_PERC = S(UTF("Procent"));
		DIMENSIONLESS_UNIT_PERM = S(UTF("Promille"));
		DIMENSIONLESS_UNIT_YOTTA = S(UTF("Yotta (10^24)"));
		DIMENSIONLESS_UNIT_ZETTA = S(UTF("Zetta (10^21)"));
		DIMENSIONLESS_UNIT_EXA = S(UTF("Exa (10^18)"));
		DIMENSIONLESS_UNIT_PETA = S(UTF("Peta (10^15)"));
		DIMENSIONLESS_UNIT_TERA = S(UTF("Tera (10^12)"));
		DIMENSIONLESS_UNIT_GIGA = S(UTF("Giga (10^9)"));
		DIMENSIONLESS_UNIT_MEGA = S(UTF("Mega (10^6)"));
		DIMENSIONLESS_UNIT_KILO = S(UTF("Kilo (10^3)"));
		DIMENSIONLESS_UNIT_HECTO = S(UTF("Hecto (10^2)"));
		DIMENSIONLESS_UNIT_DECA = S(UTF("Deca (10^1)"));
		DIMENSIONLESS_UNIT_DECI = S(UTF("Deci (10^-1)"));
		DIMENSIONLESS_UNIT_CENTI = S(UTF("Centi (10^-2)"));
		DIMENSIONLESS_UNIT_MILLI = S(UTF("Milli (10^-3)"));
		DIMENSIONLESS_UNIT_MICRO = S(UTF("Micro (10^-6)"));
		DIMENSIONLESS_UNIT_NANO = S(UTF("Nano (10^-9)"));
		DIMENSIONLESS_UNIT_PICO = S(UTF("Pico (10^-12)"));
		DIMENSIONLESS_UNIT_FEMTO = S(UTF("Femto (10^-15)"));
		DIMENSIONLESS_UNIT_ATTO = S(UTF("Atto (10^-18)"));
		DIMENSIONLESS_UNIT_ZEPTO = S(UTF("Zepto (10^-21)"));
		DIMENSIONLESS_UNIT_YOCTO = S(UTF("Yocto (10^-24)"));
		// -------------------------------------------------
		UNIT_METRE = S(UTF("Meter"));
		UNIT_KILOMETRE = S(UTF("Kilometer"));
		UNIT_CENTIMETRE = S(UTF("Centimeter"));
		UNIT_MILLIMETRE = S(UTF("Millimeter"));
		UNIT_INCH = S(UTF("Inch (duim)"));
		UNIT_YARD = S(UTF("Yard"));
		UNIT_FEET = S(UTF("Voet"));
		UNIT_MILE = S(UTF("Mijl"));
		UNIT_NAUTICAL_MILE = S(UTF("Zeemijl"));
		UNIT_METRE2 = S(UTF("Vierkante meter"));
		UNIT_CENTIMETRE2 = S(UTF("Vierkante centimeter"));
		UNIT_MILLIMETRE2 = S(UTF("Vierkante millimeter"));
		UNIT_ARE = S(UTF("Are"));
		UNIT_HECTARE = S(UTF("Hectare"));
		UNIT_ACRE = S(UTF("Acre"));
		UNIT_KILOMETRE2 = S(UTF("Vierkante kilometer"));
		UNIT_MILLIMETRE3 = S(UTF("Kubieke millimeter"));
		UNIT_CENTIMETRE3 = S(UTF("Kubieke centimeter"));
		UNIT_METRE3 = S(UTF("Kubieke meter"));
		UNIT_KILOMETRE3 = S(UTF("Kubieke kilometer"));
		UNIT_MILLILITRE = S(UTF("Milliliter"));
		UNIT_LITRE = S(UTF("Liter"));
		UNIT_GALLON = S(UTF("Gallon"));
		UNIT_PINT = S(UTF("Pint"));
		UNIT_SECOND = S(UTF("Seconde"));
		UNIT_MILLISECOND = S(UTF("Milliseconde"));
		UNIT_MINUTE = S(UTF("Minuut"));
		UNIT_HOUR = S(UTF("Uur"));
		UNIT_DAY = S(UTF("Dag"));
		UNIT_WEEK = S(UTF("Week"));
		UNIT_JULIAN_YEAR = S(UTF("Juliaans jaar = 365,25 dagen"));
		UNIT_KILOGRAM = S(UTF("Kilogram"));
		UNIT_GRAM = S(UTF("Gram"));
		UNIT_MILLIGRAM = S(UTF("Milligram"));
		UNIT_DECAGRAM = S(UTF("Decagram"));
		UNIT_TONNE = S(UTF("Ton"));
		UNIT_OUNCE = S(UTF("Ounce"));
		UNIT_POUND = S(UTF("Pound (Brits pond)"));
		UNIT_BIT = S(UTF("Bit"));
		UNIT_KILOBIT = S(UTF("Kilobit"));
		UNIT_MEGABIT = S(UTF("Megabit"));
		UNIT_GIGABIT = S(UTF("Gigabit"));
		UNIT_TERABIT = S(UTF("Terabit"));
		UNIT_PETABIT = S(UTF("Petabit"));
		UNIT_EXABIT = S(UTF("Exabit"));
		UNIT_ZETTABIT = S(UTF("Zettabit"));
		UNIT_YOTTABIT = S(UTF("Yottabit"));
		UNIT_BYTE = S(UTF("Byte"));
		UNIT_KILOBYTE = S(UTF("Kilobyte"));
		UNIT_MEGABYTE = S(UTF("Megabyte"));
		UNIT_GIGABYTE = S(UTF("Gigabyte"));
		UNIT_TERABYTE = S(UTF("Terabyte"));
		UNIT_PETABYTE = S(UTF("Petabyte"));
		UNIT_EXABYTE = S(UTF("Exabyte"));
		UNIT_ZETTABYTE = S(UTF("Zettabyte"));
		UNIT_YOTTABYTE = S(UTF("Yottabyte"));
		UNIT_JOULE = S(UTF("Joule"));
		UNIT_ELECTRONO_VOLT = S(UTF("Elektronvolt"));
		UNIT_KILO_ELECTRONO_VOLT = S(UTF("Kilo-elektronvolt"));
		UNIT_MEGA_ELECTRONO_VOLT = S(UTF("Mega-elektronvolt"));
		UNIT_GIGA_ELECTRONO_VOLT = S(UTF("Giga-elektronvolt"));
		UNIT_TERA_ELECTRONO_VOLT = S(UTF("Tera-elektronvolt"));
		UNIT_METRE_PER_SECOND = S(UTF("Meter per seconde"));
		UNIT_KILOMETRE_PER_HOUR = S(UTF("Kilometer per uur"));
		UNIT_MILE_PER_HOUR = S(UTF("Mijl per uur"));
		UNIT_KNOT = S(UTF("Knoop"));
		UNIT_METRE_PER_SECOND2 = S(UTF("Meter per seconde kwadraat"));
		UNIT_KILOMETRE_PER_HOUR2 = S(UTF("Kilometer per uur kwadraat"));
		UNIT_MILE_PER_HOUR2 = S(UTF("Mijl per uur kwadraat"));
		UNIT_RADIAN_ARC = S(UTF("Radiaal"));
		UNIT_DEGREE_ARC = S(UTF("Booggraad"));
		UNIT_MINUTE_ARC = S(UTF("Boogminuut"));
		UNIT_SECOND_ARC = S(UTF("Boogseconde"));
	}

} // namespace org::mariuszgromada::math::mxparser
