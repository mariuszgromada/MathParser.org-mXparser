# mXparser for JavaScript and TypeScript

`@mathparser.org/mxparser` is the only official npm package for
MathParser.org-mXparser.

MathParser.org-mXparser is a mathematical expression parser and formula
evaluator for Java, Android, .NET, and C++17, with JavaScript and TypeScript
support through WebAssembly.

mXparser evaluates formulas supplied as text. It provides built-in functions,
operators, constants, and units, and supports user-defined arguments, constants,
and functions. Its mathematical tools include summation, numerical derivatives
and integrals, equation solving, and probability distributions.

## 6.2.1 — Scorpia

6.2.1 updates the syntax validator and standardizes the Scorpia name across the 6.2 series. Version 6.2.0 reported the name Sagitara at runtime.

The legacy `mx.syntaxchecker` namespace and associated exports such as `CharStream` and `ParseException` are removed from JavaScript and TypeScript. Use `Expression.checkLexSyntax()`, `Expression.checkSyntax()`, and `Expression.getErrorMessage()` to validate expressions and read diagnostics.

### Highlights of the 6.2 series

- **JavaScript and TypeScript.** The C++17 engine runs through WebAssembly in
  modern browsers and in Node.js. The ESM
  package includes TypeScript declarations.
- **Formula exchange.** LaTeX import and export, plus MathJSON for expressions,
  definitions, and programs.
- **Per-calculation cancellation.** Independent cancellation of individual
  calculations or groups.
- **New expression syntax.** The NaN-coalescing operator `??` and the
  quadrant-aware arctangent `atan2`.
- **Localization.** Eleven new languages and improved locale matching and diagnostics.
- **Performance and resource controls.** Faster parsing and repeated evaluation,
  with nine new global settings for resource limits and parser configuration.

## Documentation and licensing

- [mXparser website](https://mathparser.org/)
- [Online tutorial](https://mathparser.org/mxparser-tutorial/)
- [GitHub repository](https://github.com/mariuszgromada/MathParser.org-mXparser)
- [JavaScript and TypeScript source](https://github.com/mariuszgromada/MathParser.org-mXparser/tree/master/CURRENT/javascript)

The package includes the [mXparser license agreement](LICENSE.txt) and
[third-party license notices](docs/THIRD_PARTY_LICENSES.md).
