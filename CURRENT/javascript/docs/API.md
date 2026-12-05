<!--
@(#)API.md        6.2.0    2026-11-29

MathParser.org-mXparser DUAL LICENSE AGREEMENT as of date 2024-05-19
The most up-to-date license is available at the below link:
- https://mathparser.org/mxparser-license

AUTHOR: Copyright 2010 - 2026 Mariusz Gromada - All rights reserved
PUBLISHER: INFIMA - https://payhip.com/infima

SOFTWARE means source code and/or binary form and/or documentation.
PRODUCT: MathParser.org-mXparser SOFTWARE
LICENSE: DUAL LICENSE AGREEMENT

BY INSTALLING, COPYING, OR OTHERWISE USING THE PRODUCT, YOU AGREE TO BE
BOUND BY ALL OF THE TERMS AND CONDITIONS OF THE DUAL LICENSE AGREEMENT.

The AUTHOR & PUBLISHER provide the PRODUCT under the DUAL LICENSE AGREEMENT
model designed to meet the needs of both non-commercial use and commercial
use.

NON-COMMERCIAL USE means any use or activity where a fee is not charged
and the purpose is not the sale of a good or service, and the use or
activity is not intended to produce a profit. Examples of NON-COMMERCIAL USE
include:

1. Non-commercial open-source software.
2. Non-commercial mobile applications.
3. Non-commercial desktop software.
4. Non-commercial web applications/solutions.
5. Non-commercial use in research, scholarly and educational context.

The above list is non-exhaustive and illustrative only.

COMMERCIAL USE means any use or activity where a fee is charged or the
purpose is the sale of a good or service, or the use or activity is
intended to produce a profit. COMMERCIAL USE examples:

1. OEMs (Original Equipment Manufacturers).
2. ISVs (Independent Software Vendors).
3. VARs (Value Added Resellers).
4. Other distributors that combine and distribute commercially licensed
   software.

The above list is non-exhaustive and illustrative only.

IN CASE YOU WANT TO USE THE PRODUCT COMMERCIALLY, YOU MUST PURCHASE THE
APPROPRIATE LICENSE FROM "INFIMA" ONLINE STORE, STORE ADDRESS:

1. https://mathparser.org/order-commercial-license
2. https://payhip.com/infima

NON-COMMERCIAL LICENSE

Redistribution and use of the PRODUCT in source and/or binary forms,
with or without modification, are permitted provided that the following
conditions are met:

1. Redistributions of source code must retain the unmodified content of
   the entire MathParser.org-mXparser DUAL LICENSE AGREEMENT, including
   the definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE,
   the NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
   and the following DISCLAIMER.
2. Redistributions in binary form must reproduce the entire content of
   MathParser.org-mXparser DUAL LICENSE AGREEMENT in the documentation
   and/or other materials provided with the distribution, including the
   definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE, the
   NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
   and the following DISCLAIMER.
3. Any form of redistribution requires confirmation and signature of
   the NON-COMMERCIAL USE by successfully calling the method:
      License.iConfirmNonCommercialUse(...)
   The method call is used only internally for logging purposes, and
   there is no connection with other external services, and no data is
   sent or collected. The lack of a method call (or its successful call)
   does not affect the operation of the PRODUCT in any way. Please see
   the API documentation.

COMMERCIAL LICENSE

 1. Before purchasing a commercial license, the AUTHOR & PUBLISHER allow
    you to download, install, and use up to three copies of the PRODUCT to
    perform integration tests, confirm the quality of the PRODUCT, and
    its suitability. The testing period should be limited to fourteen
    days. Tests should be performed under the test environments conditions
    and not for profit generation.
 2. Provided that you purchased a license from "INFIMA" online store
    (store address: https://mathparser.org/order-commercial-license or
    https://payhip.com/infima), and you comply with all terms and
    conditions below, and you have acknowledged and understood the
    following DISCLAIMER, the AUTHOR & PUBLISHER grant you a nonexclusive
    license with the following rights:
 3. The license is granted only to you, the person or entity that made
    the purchase, identified and confirmed by the data provided during
    the purchase.
 4. If you purchased a license in the "ONE-TIME PURCHASE" model, the
    license is granted only for the PRODUCT version specified in the
    purchase. The upgrade policy gives you additional rights, described
    in the dedicated section below.
 5. If you purchased a license in the "SUBSCRIPTION" model, you may
    install and use any version of the PRODUCT during the subscription
    validity period.
 6. If you purchased a "SINGLE LICENSE" you may install and use the
    PRODUCT on/from one workstation that is located/accessible at/from
    any of your premises.
 7. Additional copies of the PRODUCT may be installed and used on/from
    more than one workstation, limited to the number of workstations
    purchased per order.
 8. If you purchased a "SITE LICENSE", the PRODUCT may be installed
    and used on/from all workstations located/accessible at/from any
    of your premises.
 9. You may incorporate the unmodified PRODUCT into your own products
    and software.
10. If you purchased a license with the "SOURCE CODE" option, you may
    modify the PRODUCT's source code and incorporate the modified source
    code into your own products and/or software.
11. Provided that the license validity period has not expired, you may
    distribute your product and/or software with the incorporated
    PRODUCT royalty-free.
12. You may make copies of the PRODUCT for backup and archival purposes.
13. Any form of redistribution requires confirmation and signature of
    the COMMERCIAL USE by successfully calling the method:
       License.iConfirmCommercialUse(...)
    The method call is used only internally for logging purposes, and
    there is no connection with other external services, and no data is
    sent or collected. The lack of a method call (or its successful call)
    does not affect the operation of the PRODUCT in any way. Please see
    the API documentation.
14. The AUTHOR & PUBLISHER reserve all rights not expressly granted to
    you in this agreement.

ADDITIONAL CLARIFICATION ON WORKSTATION

A workstation is a device, a remote device, or a virtual device, used by
you, your employees, or other entities to whom you have commissioned
tasks. For example, the number of workstations may refer to the number
of software developers, engineers, architects, scientists, and other
professionals who use the PRODUCT on your behalf. The number of
workstations is not the number of copies of your end-product that you
distribute to your end-users.

By purchasing the COMMERCIAL LICENSE, you only pay for the number of
workstations, while the number of copies/users of your final product
(delivered to your end-users) is not limited.

Below are some examples to help you select the right license size:

Example 1: Single Workstation License
Only one developer works on the development of your application. You do
not use separate environments for testing, meaning you design, create,
test, and compile your final application on one environment. In this
case, you need a license for a single workstation.

Example 2: Up to 5 Workstations License
Two developers are working on the development of your application.
Additionally, one tester conducts tests in a separate environment.
You use three workstations in total, so you need a license for up to
five workstations.

Example 3: Up to 20 Workstations License
Ten developers are working on the development of your application.
Additionally, five testers conduct tests in separate environments.
You use fifteen workstations in total, so you need a license for
up to twenty workstations.

Example 4: Site License
Several dozen developers and testers work on the development of your
application using multiple environments. You have a large,
multi-disciplinary team involved in creating your solution. As your team
is growing and you want to avoid licensing limitations, the best choice
would be a site license.

UPGRADE POLICY

The PRODUCT is versioned according to the following convention:

   [MAJOR].[MINOR].[PATCH]

1. COMMERCIAL LICENSE holders can install and use the updated version
   for bug fixes free of charge, i.e. if you have purchased a license
   for the [MAJOR].[MINOR] version (e.g., 5.0), you can freely install
   all releases specified in the [PATCH] version (e.g., 5.0.2).
   The license terms remain unchanged after the update.
2. COMMERCIAL LICENSE holders for the [MAJOR].[MINOR] version (e.g., 5.0)
   can install and use the updated version [MAJOR].[MINOR + 1] free of
   charge, i.e., plus one release in the [MINOR] range (e.g., 5.1). The
   license terms remain unchanged after the update.
3. COMMERCIAL LICENSE holders who wish to upgrade their version, but are
   not eligible for the free upgrade, can claim a discount when
   purchasing the upgrade. For this purpose, please contact us via e-mail.

DISCLAIMER

THIS PRODUCT IS PROVIDED BY THE AUTHOR & PUBLISHER "AS IS" AND ANY EXPRESS
OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL AUTHOR OR PUBLISHER OR CONTRIBUTORS BE
LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR
CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF
SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN
CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE)
ARISING IN ANY WAY OUT OF THE USE OF THIS PRODUCT, EVEN IF ADVISED OF
THE POSSIBILITY OF SUCH DAMAGE.

THE VIEWS AND CONCLUSIONS CONTAINED IN THE PRODUCT AND DOCUMENTATION ARE
THOSE OF THE AUTHORS AND SHOULD NOT BE INTERPRETED AS REPRESENTING
OFFICIAL POLICIES, EITHER EXPRESSED OR IMPLIED, OF THE AUTHOR OR PUBLISHER.

CONTACT

- e-mail: info@mathparser.org
- website: https://mathparser.org
- source code: https://github.com/mariuszgromada/MathParser.org-mXparser
- online store: https://mathparser.org/order-commercial-license
- online store: https://payhip.com/infima
-->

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

## MathJSON interchange

MathJSON imports and exports the supported common mathematical vocabulary. The
WebAssembly engine performs the conversion and returns ordinary mXparser
expressions, arguments, constants and functions.

```js
const result = mx.MathJSON.importExpression('["Add",2,["Power",3,2]]');
const expression = result.getValue();
const error = result.getError();
try {
    if (expression) {
        console.log(expression.calculate()); // 11
        console.log(expression.getExpressionAsMathJSON());
    } else {
        console.log(error.getCode(), error.getPath(), error.getMessage());
    }
} finally {
    expression?.delete();
    error?.delete();
    result.delete();
}
```

`exportExpression` exchanges a formula. `exportProgram` includes the
supported declarations in a closed `Block`. `importDefinition` and
`exportDefinition` exchange a single declaration. Pass existing
definitions as separate arguments or as an array when importing. The imported
expression retains the original native definitions and sees subsequent changes.

The three simple exports return JSON text, including a root `Error` when
conversion fails. Their `WithDiagnostics` forms return a `MathJSON.Result`.
Import uses `Result` and defaults to lossless conversions.
Use `MathJSON.ImportOptions.defaults().withKilometresAsScalar(true)` to opt in
to converting kilometres to scalar metres. Warnings are available through
`getDiagnostics()` in input order.
Diagnostic messages use the active `StringResources`. Offsets count UTF-16
code units. Release every returned native handle, including result, options
and diagnostic handles, using `delete()`.

## Per-calculation cancellation

[Cancellation](CANCELLATION.md) documents the 148 new canonical public methods,
MAX_CANCELLATION_TOKEN_ID, strict ID conversion, fixed-array overloads,
RecursiveArgument dispatch and actual synchronous WASM delivery limitations.
Native implementation-only cores and recursion-counter helpers stay hidden.
