# pgen examples

Three complete, runnable examples with step-by-step guides. Each example folder contains the grammar and the
handwritten C# code around it; the generated parser is **not** checked in – you create it in step 1 below.

| Tutorial | Folder | What you learn |
| --- | --- | --- |
| [1. A calculator](01-calculator.md) | [calculator](calculator/) | Tokens, actions, productions, attributes, precedence, error recovery, Environment |
| [2. A configuration-file language](02-config-language.md) | [config-language](config-language/) | Character exclusion, comments, lookahead, `@Nothing`, error patterns vs. recovery, Head Code |
| [3. Attributes and dependency relations](03-attributes.md) | [attributes](attributes/) | `-->` relations, consistency checks, synthesized/inherited attributes |

## Running any example

Requirements: a built `pgen` ([how](../overview.md#building-pgen)) and the .NET 8 SDK.

```powershell
cd docs\examples\calculator
pgen grammar.txt Parser /cs /details        # 1. generate the parser into .\Parser
dotnet build -c Release -o bin              # 2. compile it with the handwritten files
dotnet bin\calculator.dll input.txt         # 3. run
```

(The `attributes` example takes the expression text as its argument instead of a file name.)

Notes

* The grammar files use CRLF, but LF files are also accepted. Generated parsers report the same line numbers for LF and CRLF input.
* The project files turn off nullable annotations and a few warnings because generated code is not annotated.
* If `dotnet` reports that .NET 8 is not installed, either install it or set `DOTNET_ROLL_FORWARD=Major`.
