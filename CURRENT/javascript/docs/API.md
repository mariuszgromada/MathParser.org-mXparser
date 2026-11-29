# Public API and native runtime

This binding exposes the reviewed public Java/C# API where implemented by the
native C++ engine. C++ implementation helpers, private managed members and
native-only copy/move facilities are not public JavaScript APIs. `Random`,
`IRandom` and `ReaderStream` provide the necessary native transport interfaces.

## Ownership

Release owned native handles with `.delete()` in a `finally` block. Native
dependencies retain their own shared references. Different JavaScript wrappers
can refer to the same C++ object: use `isAliasOf()` for native identity, not `===`.
`cloneHandle()` retains an alias; `clone()` and `cloneForThreadSafe()` use native
cloning. Deliberate mutually owning user definitions still require the existing
definition-removal methods before releasing their final handles.

Embind can also release smart-pointer handles through FinalizationRegistry, but
the callback is not guaranteed to execute or to run promptly. Use explicit
`.delete()` for deterministic cleanup. Releasing a handle does not destroy an
object still owned by another native dependency or handle. The WASM memory buffer
may retain its high-water size after objects are freed; freed space can be reused.
Automatic finalization does not collect deliberately established native owning
cycles. The tutorial demonstrates disconnecting both sides of such a cycle.

Extension callbacks are synchronous and must implement their native interface,
including `clone()`. Variadic callback parameters are borrowed native lists;
use `cloneHandle()` to retain an owned alias beyond the callback.

## Types and overloads

The shipped TypeScript declarations describe the public binding. JavaScript
numbers normally select native double overloads; `mx.int32(value)` selects a
signed 32-bit int overload where supported. Native 64-bit integer values use
`bigint`. Byte transport uses `Uint8Array`. A returned help JSON document remains
a string; parse it explicitly if needed.

## NaN-coalescing and atan2 (6.2)

In an expression, `a ?? b` returns `a` when its value is not NaN, and `b`
otherwise. Both operands are evaluated by the ordinary expression reducer,
including callbacks on the right. The operator supports normal precompilation
and repeated calculation. This binary operator has the
lowest precedence within an argument or parenthesized expression; for example,
`1+2 ?? 9` returns 3 and `2*[NaN] ?? 3` returns 3. Use parentheses to
choose different grouping. Syntax checking still validates both operands.

The operator preserves the surrounding rounding settings, including inside
numerical algorithms. With the default settings, `floor((0.7+0.1)*10) ?? 0`
returns 8. Intermediate values remain available to subsequent operations:
`((1e-16+0) ?? 0)/1e-16` returns 1.
Selecting an operand applies no additional ULP rounding, matching `coalesce`.
Rounding during operand calculations and at the end of the expression still
follows the current settings.

`atan2(y, x)` returns the angle of the vector `(x, y)`, taking both coordinates
and their signs into account. Use it in expressions or call
`mx.MathFunctions.atan2(y, x)`. The current native radian/degree mode applies:
the result lies in `[-pi, pi]` or `[-180, 180]`. NaN, infinities and signed zero
follow the native numerical contract. Both new keywords appear in localized help
in all eight supported languages.

## Serialization and console

`SerializationUtils` uses the native cereal binary format and its existing
security opt-in. Enable it explicitly with
`enableBinarySerializationIamAwareOfSecurityRisks()` and disable it when finished.
Browser file methods address the module's virtual filesystem, not host files.

`mXparser.consolePrint*` preserves native prefixes, counters and output buffering.
JavaScript `console.log` is a separate host console operation.

## Native differences

- `CharStream` initially uses the C++ tab size of 1; use `setTabSize(8)` if needed.
- `ParseException` retains native token value-copy and formatting behavior.
- Native stdio selectors replace managed `PrintStream` objects.
- `SyntaxChecker.jj_nt` is read-only: it exposes the actual borrowed cached token,
  but arbitrary raw-pointer assignment is not supported. Other borrowed syntax
  views retain their ownership and generation restrictions.
- Managed platform/encoding APIs with no native counterpart are not simulated.
- Synchronous calculations block their JavaScript execution thread. This public
  build uses no pthreads and requires no cross-origin isolation. Applications may
  place a module instance in a Worker; that does not make calculate asynchronous.

These adaptations do not replace native mathematics, parsing, dependency
invalidation, cloning or serialization with JavaScript implementations.

## Limits and failure lifecycle

See [Limits and security](LIMITS.md) for untrusted-input isolation, stack overflow,
permanent module failure, the current 2 GiB memory ceiling, explicit self/mutual
cycles and JS extension serialization. After a fatal native failure, subsequent
native calls report `MXPARSER_MODULE_UNUSABLE`; that instance cannot be repaired
by restoring a stack pointer or releasing its handles. Ordinary controlled
errors and independent module instances retain their existing behavior.

`NumberTheory.gcd/lcm` return `number` for double inputs and `bigint` for int64
pairs or nonempty bigint inputs. An empty plain JS array selects the double path;
a dynamically sized bigint array therefore has a `number | bigint` return type.
The explicit number/bigint distinction is reflected in the declarations and
checked both by TypeScript and actual runtime `typeof` tests.

## LaTeX import and export

```js
const expression = new mx.Expression('sin(x)^2+cos(x)^2');
try {
    console.log(expression.getExpressionAsLaTeX()); // \sin^{2}x+\cos^{2}x
} finally {
    expression.delete();
}

const result = mx.LaTeX.importFunction('f(x)=x^2');
const value = result.getValue();
const error = result.getError();
try {
    if (value) console.log(value.calculate(4)); // 16
    if (error) console.error(error.getMessage(), error.getOffset(), error.getEndOffset());
} finally {
    value?.delete();
    error?.delete();
    result.delete();
}
```

The export methods use the engine's initial tokens and require no evaluation.
The resulting fragment has no math-mode delimiters. `mx.LaTeX.exportExpressionWithDiagnostics(expression)`
returns a result containing the fragment or one diagnostic. `mx.LaTeX.exportExpression(expression)`
and the instance method throw on invalid or unsupported source.

`mx.LaTeX.importExpression(text, ...definitions)` returns an mXparser
expression with lexical syntax already checked. Call `checkSyntax()` to resolve
names and validate the complete expression. `importDefinition` returns an
`Argument`, `Function` or `Constant` as a `PrimitiveElement`. The methods
`importArgument`, `importFunction` and `importConstant` return the corresponding
type and report a diagnostic if the input declares another kind.

The optional definitions can be supplied as individual native handles or as one
array of handles. Entries of `null` inside an array are skipped. Passing `null`
as the entire container is an invalid argument. Imported objects retain their
native dependencies. Each returned value or diagnostic handle has its own
lifetime and must be released with `delete()`.

Malformed or unsupported input produces one diagnostic and no value. Source
ranges use zero-based UTF-16 offsets with an exclusive end. A missing offset
or token index is reported as `-1`. The importer accepts mathematical fragments
including fractions, standard function notation, and scalar piecewise expressions.
It rejects TeX document commands and matrix environments. Input is limited to
1,000,000 UTF-16 units, 100,000 nodes and 128 levels of recursive grammar.

## Per-calculation cancellation

[Cancellation](CANCELLATION.md) documents the 148 new canonical public methods,
MAX_CANCELLATION_TOKEN_ID, strict ID conversion, fixed-array overloads,
RecursiveArgument dispatch and actual synchronous WASM delivery limitations.
Native implementation-only cores and recursion-counter helpers stay hidden.
