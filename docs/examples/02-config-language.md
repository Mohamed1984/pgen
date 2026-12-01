# Tutorial 2 – A configuration-file language

Goal: parse files such as

```text
// application settings
name = "He said ""hi""";   // a string with an escaped quote
size = 42;
copy = upper(name);
last = upper(lower(size));
```

Files: [examples/config-language](config-language/) (`grammar.txt`, `Environment.cs`, `Program.cs`,
`config-language.csproj`, `good.cfg`, `bad.cfg`). All outputs below were produced by running these files.

Concepts introduced: character exclusion (`^`), comments as discarded tokens, **lookahead** (`/`),
token priority, `@Nothing`, **error patterns**, **error recovery**, Head Code, and collecting results in the
`Environment`.

Prerequisite: [Tutorial 1](01-calculator.md).

## Step 1 – Tokens

```text
letter = "a"|"b"|"c"|...|"z";                       % all 26 letters are listed in the file %
digit  = "0"|"1"|"2"|"3"|"4"|"5"|"6"|"7"|"8"|"9";

ident   = letter (letter | digit)*;
func    = ident / "(" ;
number  = digit+;
str     = """" ( ^"""" | """" """" )* """" ;
comment = "//" (^\x000A)* ;
ws      = (" " | \x0009 | \x000D | \x000A)+;
```

Reading the less obvious ones:

* `str` – a string starts and ends with `"` (written `""""`, a string containing one quote).
  Inside, either any character **except** a quote (`^""""`) or a doubled quote (`"""" """"`, i.e. `""`) is allowed.
  That is the usual "double the quote to escape it" convention.
* `comment` – `//` followed by any number of characters that are not a line feed (`^\x000A`). Files with CRLF
  endings keep the `\r` inside the comment, which is harmless.
* `func = ident / "("` – **lookahead**. `func` matches an identifier **only if** a `(` follows; the `(` is not
  part of the token and is read again as the next token. This lets the grammar tell a function name from a plain
  name without needing to look ahead in the parser. This example uses the feature deliberately; for a real language
  it is often simpler to tokenize every name as `ident` and write `ident "(" value ")"` in the grammar.

## Step 2 – Token actions

```text
ws
$$

comment
$$

ident
$
	tok.LexVal = new char[lexEnd - lexStart];
	Array.Copy(lexData, lexStart, tok.LexVal, 0, lexEnd - lexStart);
	return tok;
$

func
$
	(same as ident)
$

number
$
	(same as ident)
$

str
$
	tok.LexVal = new char[lexEnd - lexStart - 2];
	Array.Copy(lexData, lexStart + 1, tok.LexVal, 0, lexEnd - lexStart - 2);
	return tok;
$

Error
$
	env.ErrorFlag = true;
	env.Log.Add("lexical error at line " + tok.LineNo);
$
```

* White space and comments are discarded (`$$`), like in Tutorial 1.
* `str` strips the surrounding quotes by copying from `lexStart + 1` and dropping two characters. (The doubled
  quotes inside are left doubled; unescaping them would be a loop in this action.)
* **Token priority.** For input `upper(` both `ident` (5 characters) and the marked portion of `func` match. The scanner
  probes the `(`, chooses the lookahead token and leaves `(` for the next token; no ambiguity warning is printed.
  If two tokens match **exactly the same text**, the one **listed last** in this section wins and pgen prints an
  `Ambiguous two or more regular expressions` warning. Inline tokens (keywords written as quoted strings in
  productions) always win over declared tokens such as `ident`.

## Step 3 – Productions

```text
Goal = items ;
$$

items = @Nothing ;
$$

items = items item ;
$$

item = ident "=" value ";" ;
$
	env.Log.Add("set " + new string(ident.LexVal) + " (line " + ident.LineNo + ")");
$

value = str | number | ident ;
$
	env.Log.Add("  simple value");
$

value = func "(" value ")" ;
$
	env.Log.Add("  call " + new string(func.LexVal));
$
```

* `items = @Nothing` is the **empty production**, so an empty file is valid and the list is built by
  appending (`items = items item`).
* `value = str | number | ident ;` – three alternatives. pgen creates three productions, each with a copy of the
  code that follows.
* `value = func "(" value ")"` – a (possibly nested) call. `func` is the lookahead token from Step 1.
* The actions only add lines to `env.Log` to show the **order** in which they run: bottom-up, so the value of a
  `set` is logged before the `set` line itself.

## Step 4 – Error handling: patterns and recovery

```text
## Error Handling

item = Error ";" ;
$
	env.Log.Add("recovered: skipped a bad item near line " + Error.LineNo);
$

item = ident "=" ";" ;
$
	env.Log.Add("missing value after '='");
$

##!
```

The section holds two different kinds of entries:

| Entry | Kind | When it fires |
| --- | --- | --- |
| `item = ident "=" ";"` | **Error pattern** – a specific known mistake | The parser recognizes exactly this token sequence (`name = ;`) and runs your message. Parsing carries on. |
| `item = Error ";"` | **Error recovery** | Any other syntax error inside an `item`: input is skipped up to the next `;`. |

Error productions may only use tokens and nonterminals that already exist in the normal productions.

## Step 5 – Settings and Head Code

```text
##Settings

#Left "=" ;

##!

##Head Code
$
	using System.Text;
$
##!
```

`Head Code` is copied to the top of every generated file; it is the place for `using` directives that your action
code needs. `Settings` is included here to demonstrate its syntax; in this grammar it is harmless because there
are no operator conflicts to resolve. All three final sections are independent and may be omitted individually
while preserving this order ([section rules](../syntax-reference.md#section-order-and-optional-sections)).

## Step 6 – The environment and main program

```csharp
public class Environment : EnvironmentBase
{
    public override bool ErrorFlag { get; set; }
    public List<string> Log = new List<string>();   // messages produced by the grammar actions
}
```

`Program.cs` parses the file named on the command line, prints `Parsing failed: …` on `ErrorException`, and then
prints `env.Log`.

## Step 7 – Generate, build, run

```powershell
pgen grammar.txt Parser /cs /details
dotnet build -c Release -o bin
dotnet bin\config-language.dll good.cfg
```

pgen reports two warnings you can ignore: `ws` and `comment` are "useless" (they are discarded by the scanner so
no production uses them).

Output for `good.cfg`:

```text
  simple value
set name (line 2)
  simple value
set size (line 3)
  simple value
  call upper
set copy (line 4)
  simple value
  call lower
  call upper
set last (line 5)
```

Line numbers are right (`//` comment is line 1, ignored; the `""` escape and the trailing comment are handled),
and the nested call `upper(lower(size))` is evaluated inside-out.

Now `bad.cfg`:

```text
a = 1;
broken = ;
x = 1 2;
b = 2;
```

```text
Parsing failed: Errors Occured during syntax analysis
  simple value
set a (line 1)
missing value after '='
recovered: skipped a bad item near line 3
```

* Line 2 (`broken = ;`) matches the error **pattern**: the message is logged.
* Line 3 (`x = 1 2;`) is not a pattern: the parser fails at `2`, skips to `;`, and logs the **recovery** message.
* Line 4 (`b = 2;`) *is* parsed, but its action is not run (no `set b`): after the first error pgen-generated
  parsers no longer execute production actions.

> Exact behavior to remember: line numbers count line-feed (`\n`) characters. LF and CRLF input files therefore
> report the same line numbers.

## What to try next

* Add `true` / `false` keywords: write `value = "true" ;` – inline tokens beat `ident`, so no further change
  is needed.
* Unescape `""` in `str` inside its action.
* Continue with [Tutorial 3](03-attributes.md).
