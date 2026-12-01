# FuzzTest

FuzzTest runs the public mXparser API with deterministic, generated scenarios. Run it explicitly from the repository root. The Java worker compiles with Maven test sources. C# has a dedicated .NET 8 executable. C++17 exposes a separate CMake target.

## Run with process supervision

Use Java and Maven from the project's usual toolchain and Python 3.9 or newer. These commands use PowerShell. On Unix, use a colon between the two classpath entries.

~~~powershell
mvn -f CURRENT/java/pom.xml test-compile
$classpath = 'CURRENT/java/target/test-classes;CURRENT/java/target/classes'
$worker = 'org.mariuszgromada.math.mxparser.test.FuzzTest'
python tools/fuzz/run.py --out out/fuzz-java --rules tools/fuzz/fuzz-test-v1.json --cases 60 --seed 0000000000000000 -- java -cp $classpath $worker
~~~

## Exercise the full Java public method inventory

~~~powershell
python tools/fuzz/run.py --out out/fuzz-java-api --rules tools/fuzz/fuzz-test-api-v2.json --cases 12000 --seed c0dec0def00dcafe -- java -cp $classpath $worker
~~~

The v2 catalog retains the six workflows and adds 943 public Java method signatures, including the 603 text or numeric overloads. It covers publicly accessible concrete library methods, with generated JavaCC classes, the tutorial and constructors outside this inventory. Each overload has a stable scenario ID and an exact descriptor. The first 949 indices select every scenario once. Subsequent indices repeat the round with new deterministic fixture variations.

The API cases use small numeric domains, structured text, real expressions and definitions, and valid objects for the selected overload. Cases with a named oracle verify an independent result or observable state change. The other API cases test invocation and normal completion on their fixture inputs. For example, the catalog checks sampled expression values by arithmetic, new function definitions by evaluation, and conversion and serialization against independent expected values. Reflection resolves only exact public signatures declared by library classes.

The v2 case record stores the overload, oracle and fixture variation for replay. Observations of timing and process-wide status may depend on earlier cases in the same worker. File-based serialization uses locally generated data and a temporary file next to the worker events. License confirmation exercises rejection of invalid signatures. The same launcher and replay command support v1, v2 and v3 records.

The standard v2 catalog checks its signatures against the compiled Java library before selecting any cases. Use `--scenario` to select from that inventory, even for a short run of a single overload.

## Required coverage for the main Java package

The v3 catalog covers the exact package `org.mariuszgromada.math.mxparser`. Its preflight requires every public executable method and constructor on a publicly accessible class, including nested classes. Public overloads have separate descriptors. For each of the 17 constructors with text input, preflight also requires all four profiles: valid input, valid boundary input, expected rejection and raw text. Callback implementations supply real runtime inputs for the extension interfaces.

~~~powershell
$rules = 'tools/fuzz/fuzz-test-main-api-v3.json'
python tools/fuzz/run.py --out out/fuzz-java-main --rules $rules --cases 12000 --seed c0dec0def00dcafe -- java -cp $classpath $worker
~~~

For intensive testing of text constructors, run the focused campaign. At 34,000 cases each overload receives 2,000 attempts, split evenly across its four profiles.

~~~powershell
$filters = foreach ($scenario in (Get-Content -Raw $rules | ConvertFrom-Json).scenarios) {
    if ($scenario.id -like 'ctor.text.*') {
        '--scenario'
        $scenario.id
    }
}
python tools/fuzz/run.py --out out/fuzz-java-text-constructors --rules $rules --cases 34000 --seed 70b3cfa4d21e9846 @filters -- java -cp $classpath $worker
~~~

Valid and boundary cases build formulas and definitions with independently calculated results, including fixed-arity and variadic function definitions. They also cover long names and formulas, nested parentheses, Unicode multiplication, line endings and whitespace. The rejection profile checks that malformed inputs return a syntax error. It includes missing, malformed and duplicate names in the function parameter list. The raw profile varies the textual arguments independently, including mixed Unicode, control characters, empty strings and occasional null values. Its check is normal completion of construction and syntax inspection. Each record retains the constructor descriptor, profile and fixture seed. Replay with the same version of the Java FuzzTest fixture generates the same arguments, which are also recorded in the event log.

## Run with C#

Build the optional project with the repository's .NET SDK. Use the same catalog, seed and case selection as in Java to compare prepared hashes.

~~~powershell
dotnet build CURRENT/c-sharp/tests-and-release/FuzzTest/FuzzTest.csproj -c Release
$csharpWorker = 'CURRENT/c-sharp/tests-and-release/FuzzTest/bin/Release/net8.0/FuzzTest.dll'
$rules = 'tools/fuzz/fuzz-test-main-api-v3.json'
python tools/fuzz/run.py --out out/fuzz-csharp-main --rules $rules --cases 12000 --seed c0dec0def00dcafe -- dotnet $csharpWorker
python tools/fuzz/run.py --out out/fuzz-csharp-api --rules tools/fuzz/fuzz-test-api-v2.json --cases 12000 --seed c0dec0def00dcafe -- dotnet $csharpWorker
python tools/fuzz/run.py --out out/fuzz-csharp-specific --rules tools/fuzz/fuzz-test-csharp-api-v2.json --cases 24 --seed c0dec0def00dcafe -- dotnet $csharpWorker
~~~

The shared v3 catalog exercises 473 declared C# methods and 28 public constructors in the main package. The C# catalog adds `mXparser.currentTimeMillis` and both `MathFunctions.canonicalRound` overloads. Shared scenarios also exercise enum parsing and enumeration through `System.Enum`. For the 12 methods of Java's public `EvaluationContext` and Java's serialization version query, the event log records `applicable: false` and `invoked: false`. These cases retain their shared record hashes and contribute zero C# API invocations.

The C# worker accepts the shared control catalog and Java replay files. For text constructors, reuse the v3 `$filters` command above and pass `dotnet $csharpWorker` after `--`.

## Run with C++17

Configure `CURRENT/cpp` with the repository's C++ toolchain. Build `FuzzTest` explicitly. The example uses a single-configuration Windows build with Ninja.

~~~powershell
cmake -S CURRENT/cpp -B out/fuzz-cpp-build -G Ninja -DCMAKE_BUILD_TYPE=Release
cmake --build out/fuzz-cpp-build --target FuzzTest
$cppWorker = 'out/fuzz-cpp-build/tests/FuzzTest.exe'
$rules = 'tools/fuzz/fuzz-test-main-api-v3.json'
python tools/fuzz/run.py --out out/fuzz-cpp-main --rules $rules --cases 12000 --seed c0dec0def00dcafe -- $cppWorker
python tools/fuzz/run.py --out out/fuzz-cpp-api --rules tools/fuzz/fuzz-test-api-v2.json --cases 12000 --seed c0dec0def00dcafe -- $cppWorker
~~~

The shared v3 catalog exercises 485 C++ method selectors and 24 constructors, including all 17 shared text overloads. The three Java-specific enum and serialization queries and the four absent default constructors (`SerializationUtils`, `StringModel`, `StringUtils`, `mXparser`) record `applicable: false` and `invoked: false`. C++ convenience overloads, template instantiations and native-only helpers outside the shared catalog require their own scenarios. The C++ worker supports v1, the control catalog, Java replay files and the v3 constructor filter above. On Unix, use the executable path without `.exe`.

All three workers check the same expected syntax and values. The C++ worker reports library exceptions from constructor scenarios and the launcher preserves their inputs for replay.

## Run options

Use a new output directory for each run. Pass the worker executable and its arguments after `--`. The launcher writes a report, per-process JSONL event files and console logs. An assertion, crash, timeout or unexpected exception also saves the prepared input as `case-<index>.json`. The launcher continues in a fresh process after a crash, timeout or unexpected exception. Case outcomes and worker exit codes are recorded in `report.json`. Unexpected exception stack traces are in the worker's stderr log.

- `--cases N` counts matching cases. Repeat `--scenario ID` to select several scenarios. Use `--start I` to begin at a global index, or `--case I --seed HEX` to regenerate one case. The report records the effective seed.
- `--startup-timeout`, `--prepare-timeout` and `--case-timeout` take seconds. Defaults are 30, 5 and 5.
- `--compare PATH` compares the ordered index and case hash pairs against a previous completed report.
- Launcher exit codes are `0` for all cases passing, `1` for a completed selection with one or more failures, and `2` for a launcher, worker startup, protocol or comparison failure.

The shared runtime catalogs are `fuzz-test-v1.json` and `fuzz-test-controls-v1.json` in this directory. Use `--control` with the control catalog to check the assertion, exception, abort and timeout reports. Control cases deliberately produce failures and exercise the same reporting and exit rules.

## Replay a failure

Pass the saved case file and omit generation options. Add `--control` when replaying a control record. A replay can also take an ordered array of records from one run. Export and import calls are executed again with the recorded inputs and expectations. Recording preserves the exact text produced by the original export in the corresponding event file.

~~~powershell
python tools/fuzz/run.py --out out/fuzz-java-replay --replay out/fuzz-java/case-4.json -- java -cp $classpath $worker
~~~

For a direct run without process supervision, give the Java program a new event file in an existing directory.

~~~powershell
java -cp $classpath $worker --events out/fuzz-java-direct.jsonl --rules tools/fuzz/fuzz-test-v1.json --case 0 --seed 0000000000000000
~~~

The direct worker uses `0` for pass, `1` for a completed run with assertion failures, `2` for input or harness errors and `3` after an unexpected exception. The intentional abort control exits immediately with `70`. The launcher enforces time limits, attributes crashes and restarts the worker.

## Reproducibility checks for v1

These are the first three full 64-bit generator outputs for each seed and global case index.

| Seed | Index | Outputs |
| --- | ---: | --- |
| `0000000000000000` | 0 | `e220a8397b1dcdaf`, `6e789e6aa1b965f4`, `06c45d188009454f` |
| `0000000000000000` | 1 | `c42c5a1aa3820138`, `37ad5fdd5756bd3d`, `af57978921422ad5` |
| `ffffffffffffffff` | 0 | `e4d971771b652c20`, `e99ff867dbf682c9`, `382ff84cb27281e9` |
| `0123456789abcdef` | 4294967295 | `8d757cbcb113fbd0`, `217b9394302c83f9`, `a09fa9b4bcfe5f7a` |

For seed `0000000000000000` and index `0`, the normal catalog generates `(2)*x+(-23)` with expected values `41, -49, 41`. The `case.prepared` SHA-256 is `8cea009bbf63d4cb4e68a3e4e12b3e06314fd0e4fb414cbd50af0bbbae7d5bda`.
