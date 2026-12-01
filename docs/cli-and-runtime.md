# Command line, generated code and runtime integration

## Command line

```text
pgen <inputFile> [outputFolder] [options]
```

| Argument / option | Meaning |
| --- | --- |
| `inputFile` | The grammar file (see [syntax reference](syntax-reference.md)). |
| `outputFolder` | Folder for the generated files; created if missing. Default: `output`. Must come right after the input file. |
| `/cs` | Generate C# (default). |
| `/cpp` | Generate C++ modules (`.ixx`). |
| `/details` | Print the progress and **all errors, warnings and infos** to the console. |
| `/log` | Write the same trace to `parseLog.txt` in the current directory. |
| `/tree` | Keep the parse tree: production classes keep their child objects (fields). Implied when the grammar uses dependency relations. |
| `/cyclic` | Thorough attribute-cycle test (already enabled by default in v7). |
| `/?` | Show help. |

Examples

```powershell
pgen grammar.txt Parser /cs /details
pgen grammar.txt build\parser /cpp /log
```

Things to know

* **Without `/details` (or `/log`) the individual error messages are not shown** – you only see `Errors Found:`.
  Always run with `/details` while developing a grammar.
* Exit code `0` means generation succeeded. Grammar, I/O and command-line errors return a nonzero exit code.
  Look for `Code Generated Successfully` in normal output and/or check the process status in scripts and CI.
* Typical successful output with `/details`:

  ```text
  Starting Syntax Analysis...
  Syntax Analysis Succeeded.
  Checking if cycles present in grammar...Success.
  Forming DFA...Success. DFA formation completed successfully
  Forming parse tables...Success. Forming parse tables succeeded
  Checking for grammar attribute consistency...Success.
  Searching for useless nonterminals and terminals.
  Performing semantic analysis...Success.
  Lexical & Parsing tables computed successfully.
  Code Generated Successfully
  ```
* The output folder is overwritten file by file; put your own code **outside** it.

## Generated files (C#)

All files are in namespace `Parser` (support code in namespace `ParserUtilities`).

| File | Content |
| --- | --- |
| `Parser.cs` | The `Parser` class (entry point) and `ErrorException`. |
| `Terminal.cs` | `enum TOKENS` (declared tokens, then `_ERROR`, `_EOF`, then inline tokens `_0`, `_1`, …) and the `Terminal` class. |
| `LexicalAnalyzer.cs` | The DFA tables and `GetToken`, containing your token actions. |
| `SyntaxAnalyzer.cs` | The LR(1) driver, error recovery, and the routines of your error productions. |
| `ActionTable.cs`, `GotoTable.cs` | The LR(1) tables. |
| `NonTerminal.cs` | Base class and the `NonTerminalTypes` enum. |
| `N_<name>.cs` | One class per nonterminal; holds its **attributes** as public fields. |
| `P_<name>.cs`, `P1_<name>.cs`, `P2_<name>.cs`, … | One class per production (first production of `<name>` is `P_`, then `P1_`, `P2_`, …). Contains your production code in `OnParse`. |
| `ParseElement.cs`, `EnvironmentBase.cs` | Base types. |
| `DiGraph*.cs`, `Graph*.cs`, `Edge.cs`, `Vertex.cs`, `Visitor.cs`, `Weighted*.cs`, `GraphException.cs` | Small graph library used by attribute evaluation. |

Add **all** the generated files to your project; regenerate them whenever the grammar changes.
The generated code is not nullable-annotated and produces compiler warnings; disable nullable context
(`<Nullable>disable</Nullable>`) and suppress `CS0162;CS0168;CS0219;CS0414;CS0649` as in the
[example projects](examples/calculator/calculator.csproj).

With `/cpp` the files have the extension `.ixx` (C++ modules named `Parser`, `Parser:Terminal`, …) and
`text_conversion.ixx` is added. The C++ output requires a C++20/23 toolchain with `import std;`.

## The Environment class

You must provide a class named **`Environment`** in namespace **`Parser`** that derives from the generated
`EnvironmentBase`. It is the object passed to every action as `env`, so it is the natural place for your symbol
tables, output, results and error list.

```csharp
namespace Parser
{
    public class Environment : EnvironmentBase
    {
        public override bool ErrorFlag { get; set; }   // required

        // anything your actions need:
        public double Result;
        public List<string> Log = new List<string>();
    }
}
```

`ErrorFlag` must behave like a normal property. The generated code sets it to `true` when an error is
detected; your actions may set it too (for example for semantic errors).

For C++ the equivalent is a type satisfying the concept `EnvironmentBase`: members `SetErrorFlag(bool)`
and `bool GetErrorFlag()`.

## Running the parser

```csharp
using System.IO;

var env = new Parser.Environment();
try
{
    new Parser.Parser().Parse(new StringReader(text), env);   // any TextReader
}
catch (Parser.ErrorException e)
{
    // syntax/lexical errors: e.Message is
    //   "Errors Occured during syntax analysis"   – errors were reported (env.ErrorFlag was set)
    //   "unexpected end of file"                  – error that could not be recovered from
}
```

* `Parse` runs scanning, parsing and your actions, and returns normally only if no error occurred.
* After an error, no further production actions are executed, but error productions and token `Error` actions still run.
  Use your `Environment` (not exceptions) to collect what you reported.
* Line numbers count `\n` characters seen so far plus one, so LF and CRLF inputs report the same values.

## Using the generated code from your own classes

* Token text: `tok.LexVal` is a `char[]`; use `new string(x.LexVal)`.
* Nonterminal attributes are public fields on `N_<name>`; for example `expr.value` in a parent production's code.
* `Parse` returns `void` and discards the root object. Deliver results to your program through `env`, for example by
  assigning to an `env` field in the action of the `Goal` production (see the [attribute tutorial](examples/03-attributes.md)).

## Reusing a grammar file in a project (MSBuild)

A convenient set-up is to regenerate the parser before every build:

```xml
<Target Name="GenerateParser" BeforeTargets="BeforeBuild">
  <Exec Command="&quot;$(PgenPath)&quot; &quot;$(MSBuildProjectDirectory)\grammar.txt&quot; &quot;$(MSBuildProjectDirectory)\Parser&quot; /cs" />
</Target>
```

Grammar files may use LF or CRLF line endings.
