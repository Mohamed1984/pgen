# pgen overview

pgen (Parser Generator, version 7 sources) reads a single **grammar file** and generates the complete source code of a
**lexical analyzer + LR(1) parser with semantic actions**, in **C#** (default) or **C++** (C++ modules).

You describe a language once:

| You write… | pgen generates… |
| --- | --- |
| Regular expressions for the tokens | A table-driven DFA scanner (`LexicalAnalyzer`, `Terminal`) |
| Context-free productions | Canonical LR(1) `ActionTable` / `GotoTable` and the `SyntaxAnalyzer` driver |
| C# (or C++) code attached to tokens and productions | One class per production that runs your code when the production is recognized |
| Error productions | Error reporting and panic-mode recovery in the parser |
| Precedence / associativity | Shift/reduce conflict resolution inside the tables |

pgen is a code generator: it is not needed at run time. You add the generated files to your own project.

## How the generated parser works

```
 text  ──►  LexicalAnalyzer  ──►  tokens  ──►  SyntaxAnalyzer (LR(1))  ──►  your actions
 (TextReader)   DFA built from your       shift/reduce driven by        run when a production
                regular expressions       ActionTable + GotoTable       is reduced
```

1. **Scanning.** The input is read from a `TextReader` through a 256K-character buffer. The DFA always takes the
   **longest** match. When two token definitions match the same text, the later one wins (see
   [token priority](syntax-reference.md#token-priority)). The action you attached to the token runs and decides
   whether the token is returned to the parser (`return tok;`) or discarded (empty action).
2. **Parsing.** The `SyntaxAnalyzer` is a bottom-up LR(1) parser. Every time it **reduces** a production it creates the
   production's class (`P_expr`, `P1_expr`, …), pops the right-hand side from its stack and executes your action code.
3. **Semantic values.** Terminals carry their text in `Terminal.LexVal`. Nonterminals can carry typed **attributes**
   (fields) that you declare in the grammar and set in actions. Inside an action you refer to the symbols of the
   production by name (`expr_1.value`, `number.LexVal`).
4. **Errors.** Lexical errors run your `Error` token action. Syntax errors are caught by the parser, which reports them
   through [error productions](syntax-reference.md#error-handling-section) and resynchronizes.
   After the first error no further semantic actions are run, and `Parser.Parse` throws `ErrorException` at the end.

## The grammar file at a glance

A grammar file has up to six sections, in this fixed order:

```text
## RegExpressions          ← 1. token definitions (regular expressions)
...
##!

## RegExpression Actions   ← 2. what to do when each token is found
...
##!

## Productions             ← 3. the grammar rules + semantic actions
...
##!

## Error Handling          ← 4. error productions                 (optional)
...
##!

##Settings                 ← 5. precedence and associativity      (optional)
...
##!

##Head Code                ← 6. code placed at the top of every generated file (optional)
...
##!
```

`%  …  %` is a comment and may appear anywhere between tokens of the grammar file. Code blocks are delimited by `$ … $`.
A complete reference is in the [syntax reference](syntax-reference.md); worked examples are in
[examples](examples/README.md).

## Capabilities

* Regular expressions with alternation, concatenation, `*`, `+`, `?`, grouping, character exclusion (`^`),
  unicode escapes (`\x0041`) and trailing-context lookahead (`/`).
* Context-free grammars with canonical **LR(1)** table construction; `@Nothing` (empty) productions.
* Inline tokens: a quoted string used in a production (`"+"`, `"while"`) is a token automatically.
* Operator **precedence** and **associativity** (`#Prec`, `#Left`, `#Right`) to resolve shift/reduce conflicts.
* **Attribute grammars**: typed attributes on nonterminals, with explicit dependency relations (`-->`). pgen checks the
  attribute dependencies for cycles and generates the evaluation order.
* **Error productions**: error *patterns* (known-wrong syntax with a custom message) and error *recovery* points
  (`stmt = Error ";"`).
* Diagnostics: ambiguous token definitions, resolved and unresolved conflicts, useless symbols, cyclic grammars.
* Output languages: C# (`/cs`) and C++ modules (`/cpp`).

## Typical workflow

1. Write `grammar.txt` (LF and CRLF line endings are both supported).
2. Run `pgen grammar.txt Parser /cs /details` and read the diagnostics.
3. Add the generated `Parser\*.cs` files to your project together with your own `Environment` class
   ([details](cli-and-runtime.md#the-environment-class)).
4. Call `new Parser().Parse(textReader, env)`.

## Building pgen

The generator itself lives in `ParserGenerator_v7\pGen\pGen\pGen.csproj` (a .NET console application, currently targeting
.NET 11, with C# T4-based code templates already expanded to `.cs` files).

```powershell
cd ParserGenerator_v7\pGen\pGen
dotnet build -c Release -o ..\..\bin
..\..\bin\pGen.exe /?
```

## Known limitations of v7

* Grammar files may use LF or CRLF line endings. Generated parsers count `\n`, so line numbers are correct for both.
* Optional sections must remain in their defined order, but may be omitted independently.
* Identifiers cannot contain `_` (underscore is used for occurrence suffixes: `expr_1`).
* Only `pgen /cs` output was compiled and run while writing this documentation. The C++ output is generated but
  not compiled here.
* pgen exits with code 0 even when it reports errors; check the text output.
