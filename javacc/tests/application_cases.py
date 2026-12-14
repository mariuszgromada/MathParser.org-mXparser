"""Inputs used for native mXparser diagnostics and ExpressionTest comparisons."""
from verify import corpus


def application_cases():
    cases, expressions, _ = corpus()
    prepared = [(text, fix) for _, text, fix, _, _ in expressions]
    utf8_cases = [(s, "false") for s in cases if not any(0xd800 <= ord(c) <= 0xdfff for c in s)]
    diagnostics = [(s, flag) for s in ("1++2", "1+", "sin(", "2+3)", "(1", "[x", "π+√2", "𝑥", "(1\r\n2",
                                       "1\t)", "\n1+\n", "1)", "")
                   for flag in ("false", "true")]
    nesting = [(prefix * count + "x" + ")" * count, "false")
               for prefix in ("(", "f(", "1+2√a√f(1,", "1+2(1)√2√a√f(1,") for count in (256, 600)]
    return list(dict.fromkeys(prepared + utf8_cases + diagnostics + nesting)), expressions
