# Tutorial 1 – A calculator

Goal: a program that reads statements such as `1 + 2 * 3;` and prints their values.
You will write a grammar, generate a parser with pgen, and call it from a small C# program.

Files: [examples/calculator](calculator/) (`grammar.txt`, `Environment.cs`, `Program.cs`, `calculator.csproj`,
`input.txt`, `input-with-error.txt`). Everything below was run exactly as shown.

Concepts introduced: token definitions and actions, discarding white space, productions and actions, attribute
fields, precedence and associativity, `Error` handling, the `Environment` class.

## Step 0 – Prerequisites

* A built `pgen` (see [Building pgen](../overview.md#building-pgen)); the commands below assume `pgen` is on your `PATH`.
* .NET SDK 8 or later.
* LF and CRLF line endings are both supported.

## Step 1 – Define the tokens

The calculator needs numbers and white space; the operators and parentheses will be *inline tokens*
(written as quoted strings directly in the productions).

```text
## RegExpressions

digit  = "0"|"1"|"2"|"3"|"4"|"5"|"6"|"7"|"8"|"9";
number = digit+ ("." digit+)?;
ws     = (" " | \x0009 | \x000D | \x000A)+;

##!
```

* `digit` is a *helper*: it is only used to build `number`, so it will have no entry in the next section.
* `number` is one or more digits, optionally followed by `.` and more digits.
* `ws` is white space. Tab, CR and LF are written as unicode escapes because they cannot be typed inside quotes.

## Step 2 – Say what happens when a token is found

```text
## RegExpression Actions

ws
$$

number
$
	tok.LexVal = new char[lexEnd - lexStart];
	Array.Copy(lexData, lexStart, tok.LexVal, 0, lexEnd - lexStart);
	return tok;
$

Error
$
	env.ErrorFlag = true;
	Console.WriteLine("Line " + tok.LineNo + ": unexpected character '" + lexData[lexStart] + "'");
$

##!
```

* `ws` has an **empty** action `$$`: the white space is matched and thrown away.
* `number` copies the matched text into `tok.LexVal` so the parser can read it, and returns the token.
* `Error` runs when no token matches (for instance for a `$` in the input).
* `digit` does not appear: it is not a token.

Inline tokens such as `"+"` need no entry; pgen creates them when it sees them in a production.

## Step 3 – Write the productions

```text
## Productions

Goal = stmts ;
$$

stmts = stmts stmt | stmt ;
$$

stmt = expr ";" ;
>expr.value : double;
$
	Console.WriteLine(expr.value);
$

expr = expr "+" expr ;
$
	value = expr_1.value + expr_2.value;
$
... (similarly "-", "*", "/")

expr = "(" expr ")" ;
$
	value = expr_1.value;
$

expr = number ;
$
	value = double.Parse(new string(number.LexVal), System.Globalization.CultureInfo.InvariantCulture);
$

##!
```

How to read this:

* `Goal` is the start symbol. A program is a list of statements: `stmts = stmts stmt | stmt`
  (left recursion is fine for LR parsers). The `$$` is an empty code block.
* `>expr.value : double;` declares an **attribute**: every `expr` carries a `double` called `value`.
  The declaration is global for `expr`, so it is written once, here.
* In `expr = expr "+" expr`, the left `expr` is the object being built; the two on the right are `expr_1` and
  `expr_2`. The code assigns the left side's `value` (written as the bare name `value`).
* Actions run when the parser **reduces** the production, bottom-up. By the time `stmt = expr ";"` runs, `expr.value`
  has been computed, so printing it gives the answer.
* `number.LexVal` is the text of the token (`char[]`), converted to `double`.

## Step 4 – Precedence and associativity

The rules `expr = expr "+" expr` are ambiguous: `1 + 2 * 3` could be read two ways. Without extra information pgen
would pick *shift* and print a warning. The Settings section removes the ambiguity:

```text
##Settings

#Prec "+", "-" ;
#Prec "*", "/" ;
#Left "+", "-", "*", "/" ;

##!
```

* Each `#Prec` line is one precedence level; **later lines bind tighter**. `*` and `/` therefore bind tighter than
  `+` and `-`; tokens on the same line share a level.
* `#Left` makes them left associative: `10 - 2 - 3` is `(10 - 2) - 3`.

With `/details`, pgen lists how each conflict was resolved as an `Info` message, for example:

```text
Line 45:Info:shift/Reduce Conflict detected between reducing Production: (EXPR = EXPR, +, EXPR ) and shifting
Productions (EXPR = EXPR, *, EXPR ) by Terminal * and was resolved to shifting based on production precedency information
```

(The line number is the line of the production in the grammar file.)

## Step 5 – Recover from errors

```text
## Error Handling

stmt = Error ";" ;
$
	Console.WriteLine("Line " + Error.LineNo + ": syntax error, statement skipped");
$

##!
```

This extra production for `stmt` says: *when something goes wrong, throw away input up to the next `;` and treat
that as a (bad) statement.* The parser resumes at the following statement, so one typo does not hide all the others.
The code reports the problem; it uses `Error.LineNo`, the line of the offending token.

## Step 6 – Generate the parser

Create a project folder containing `grammar.txt`, then run:

```powershell
pgen grammar.txt Parser /cs /details
```

You should see the progress lines, a list of `Info` messages about conflicts resolved by your precedence settings,
and finally `Code Generated Successfully`. The folder `Parser` now holds about 28 `.cs` files
(see [generated files](../cli-and-runtime.md#generated-files-c)).

> If you only see `Errors Found:` re-run with `/details` to read the messages. pgen also returns a nonzero exit code.

## Step 7 – The environment and the main program

The generated parser needs your `Environment` class (all actions receive it as `env`):

```csharp
namespace Parser
{
    public class Environment : EnvironmentBase
    {
        public override bool ErrorFlag { get; set; }
    }
}
```

and `Program.cs`:

```csharp
var env = new Environment();
try
{
    new Parser().Parse(new StringReader(File.ReadAllText(args[0])), env);
    return 0;
}
catch (ErrorException e)
{
    Console.WriteLine("Parsing failed: " + e.Message);
    return 1;
}
```

`Parse` throws `ErrorException` if any error was reported. The project file is an ordinary console project
that disables nullable annotations (the generated code is not annotated).

## Step 8 – Build and run

```powershell
dotnet build -c Release -o bin
dotnet bin\calculator.dll input.txt
```

`input.txt`:

```text
1 + 2 * 3;
(1 + 2) * 3;
10 - 2 - 3;
8 / 4 / 2;
```

Output:

```text
7
9
5
1
```

`7` shows `*` binds tighter than `+`; `5` and `1` show left associativity.

Now `input-with-error.txt`:

```text
1 + 2;
4 * ;
2 * 21;
```

```text
3
Line 2: syntax error, statement skipped
Parsing failed: Errors Occured during syntax analysis
```

The error in statement 2 was reported and skipped. The third statement is parsed as well, but its action
does **not** run (`42` is not printed): once an error occurred, pgen-generated parsers stop executing production
actions, because the semantic values can no longer be trusted. `Parse` then throws `ErrorException`.

## What to try next

* Add a `%` (modulo) operator: a new inline token in a new production, plus a place for it in the `#Prec` / `#Left` lines.
* Add variables: define `ident`, store values in a `Dictionary<string,double>` on your `Environment`,
  and add `stmt = ident "=" expr ";"`.
* Continue with [Tutorial 2](02-config-language.md).
