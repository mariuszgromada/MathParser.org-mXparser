# Regeneracja walidatorów JavaCC R3 w mXparserze

`SyntaxChecker.jj` definiuje tokeny i składnię walidatorów Rust, Java, C# i C++. Po zmianie reguł w tym pliku wygeneruj źródła za pomocą osobnego repozytorium `javacc-mxparser`. Szablony w `templates/` zachowują przestrzenie nazw i nagłówki potrzebne mXparserowi.

Uruchom w katalogu głównym mXparsera. Ustaw ścieżkę do lokalnego repozytorium generatora.

```powershell
$env:JAVACC_GENERATOR = 'C:\ścieżka\do\javacc-mxparser'
python "$env:JAVACC_GENERATOR/run.py" javacc/SyntaxChecker.jj --language all --template-dir javacc/templates --output-dir out/javacc-r3
```

Wyniki znajdziesz w `out/javacc-r3`. `--language` może wybrać `rust`, `java`, `c-sharp` lub `cpp`. Przejrzyj wygenerowaną zmianę i przeprowadź weryfikację przed instalacją w odpowiednich portach `CURRENT/`. Do generowania wystarczą Python i JDK 17. Możesz użyć tej samej gramatyki bez opcji `--template-dir`, aby uzyskać samodzielny moduł z publicznym wywołaniem leksera z neutralnego szablonu generatora.

## Weryfikacja integracji

```powershell
python javacc/verify.py --reference-only
python javacc/verify.py --language all
```

Próby porównują tokeny i wyniki walidacji z osobną instancją oryginalnego generatora JavaCC 8.1.0 dla Javy. `--build-dir` wskazuje katalog roboczy. Domyślnie jest to `out/javacc-r3-verify` w repozytorium mXparsera. Pełny przebieg potrzebuje kompilatora Rusta, SDK .NET 8 oraz kompilatora C++17. Na Windows przygotuj środowisko x64 Visual Studio. Dodatkowe ścieżki kompilatorów można przekazać przez `--rustc` oraz zmienne `JAVACC_JAVA`, `JAVACC_DOTNET` i `JAVACC_CXX`.

`tests/fixtures` zawiera korpus porównawczy z mXparsera 6.2.0 i udostępnionych testów 6.2.1. Korpus łączy 5 002 przypadki z `inputs.b64` z kolumną `prepared` w `ExpressionTest.tsv`. `token-images.txt` zawiera 133 pozycje z tabeli Javy mXparsera.

Sondy aplikacyjne przyjmują dwa niezależnie skompilowane drzewa. Ścieżki i argumenty są dostępne przez `--help`. `tests/observe_expression.py` przygotowuje próbę instrumentowaną w osobnym katalogu.

Sondy integracyjne korzystają z helperów testowych generatora. Zapisz używaną rewizję generatora razem z wynikiem weryfikacji.
