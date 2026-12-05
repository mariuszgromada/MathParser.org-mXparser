// Console helpers from CURRENT/cpp/tests/Miscellaneous.hpp, using the public WASM API.
export function testExprSettingsInit(mx) {
    const parser = mx.mXparser;
    parser.setDefaultOptions();
    parser.setEpsilonComparison();
    parser.setDefaultEpsilon();
    parser.enableUlpRounding();
    parser.enableCanonicalRounding();
    parser.enableImpliedMultiplicationMode();
    parser.enableUnicodeBuiltinKeyWordsMode();
    parser.setRadiansMode();
    parser.enableSpecialCases();
}

export function testSynSettingsInit(mx) {
    mx.mXparser.setDefaultOptions();
}

export function testApiSettingsInit(mx) {
    mx.mXparser.setDefaultOptions();
    mx.mXparser.disableSelectBestMatchingLanguage();
}

export function consolePrintSuiteStart(mx, type) {
    const parser = mx.mXparser;
    parser.consolePrintln('\n=================================================');
    parser.consolePrintln('Starting tests: ' + type);
    parser.consolePrintSettings();
    parser.consolePrintln('\n=================================================');
}

export function consolePrintTestStart(mx, type, id, description) {
    const parser = mx.mXparser;
    const prefix = '[' + type + '/' + id + ']';
    parser.consolePrintln();
    parser.consolePrintln(prefix + ' ------------ TEST INIT: ' + description);
    parser.consolePrintln('-- Options before');
    parser.consolePrintSettings('---- ');
    parser.consolePrint(prefix + ' Starting test: ' + description + ' ...... ');
}

export function consolePrintTestApiStart(mx, id, description) {
    consolePrintTestStart(mx, 'API', id, description);
}

export function consolePrintTestExprStart(mx, id, description) {
    consolePrintTestStart(mx, 'Expr', id, description);
}

export function consolePrintTestSynStart(mx, id, description) {
    consolePrintTestStart(mx, 'Syn', id, description);
}

export function consolePrintTestApiEnd(mx, result) {
    mx.mXparser.consolePrint('Test finished, result = ' + result + ' --> result ');
    mx.mXparser.consolePrintln(result ? 'OK' : 'ERROR');
}

function consolePrintResult(mx, result, expression) {
    const parser = mx.mXparser;
    parser.consolePrintln((result ? 'OK' : 'ERROR') + ', time = ' + expression.getComputingTime());
    if (result) return;

    parser.consolePrintln('------------ OPTIONS AFTER ------------');
    parser.consolePrintln('getImpliedMultiplicationMode = ' + expression.checkIfImpliedMultiplicationMode());
    parser.consolePrintln('getCanonicalExpressionString = ' + expression.getCanonicalExpressionString());
    parser.consolePrintSettings();
    parser.consolePrintln('getErrorMessage = ' + expression.getErrorMessage());
    parser.consolePrintln('checkLexSyntax = ' + expression.checkLexSyntax());
    parser.consolePrintln('checkSyntax = ' + expression.checkSyntax());
    parser.consolePrintln('getCopyOfInitialTokens = ');
    const tokens = expression.getCopyOfInitialTokens();
    try {
        parser.consolePrintTokens(tokens);
    } finally {
        for (const token of tokens) token?.delete();
    }
}

export function consolePrintTestExprEnd(mx, actual, expected, result, expression) {
    mx.mXparser.consolePrint(
        'Test finished, calculated = ' + actual + ' expected = ' + expected +
        ' diff = ' + mx.MathFunctions.abs(actual - expected) + ' --> result ');
    consolePrintResult(mx, result, expression);
}

export function consolePrintTestSynEnd(mx, actual, expected, result, expression) {
    mx.mXparser.consolePrint('Test finished, received = ' + actual + ' expected = ' + expected + ' --> result ');
    consolePrintResult(mx, result, expression);
}
