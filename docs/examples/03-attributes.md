# Tutorial 3 – Attributes and dependency relations

Goal: the calculator of [Tutorial 1](01-calculator.md), but with the data flow declared explicitly. This is pgen's
**attribute grammar** feature: you state *which attributes each value depends on* and pgen checks that the
dependencies are complete and not circular, and generates the evaluation order.

Files: [examples/attributes](attributes/) (`grammar.txt`, `Environment.cs`, `Program.cs`, `attributes.csproj`).
Outputs below were produced by running these files.

## Step 1 – Plain attributes vs. dependency relations

In Tutorial 1 `value` was a plain field: assigned in a production's code and read in its parent's code. pgen did
not know what depended on what.

A **dependency relation** is written after a production's code block:

```text
> target --> source1, source2 ;
$ code that sets target $
```

It says: "`target` is computed from `source1` and `source2`, by this code". pgen then knows the exact data flow of
the grammar and can verify it.

## Step 2 – Tokens and token actions

Identical to Tutorial 1: `number`, `ws`, the `ws` action `$$`, the `number` action that fills `LexVal`, and the `Error`
action.

## Step 3 – Productions with relations

```text
Goal = expr ";" ;
>expr.value : double;
$
	env.Result = expr.value;
$

expr = expr "+" expr ;
$$
>expr.value --> expr_1.value, expr_2.value ;
$
	value = expr_1.value + expr_2.value;
$

expr = "(" expr ")" ;
$$
>expr.value --> expr_1.value ;
$
	value = expr_1.value;
$

expr = number ;
$$
>expr.value --> ;
$
	value = double.Parse(new string(number.LexVal), System.Globalization.CultureInfo.InvariantCulture);
$
```

(`-`, `*`, `/` follow the pattern of `+`; the complete file is in the examples folder.)

Reading it:

* `>expr.value : double;` in `Goal` declares the attribute and its type.
* Each production of `expr` has **one relation for `expr.value`** (the attribute of the production's left side,
  occurrence 0). `expr.value` is therefore a **synthesized** attribute: it is computed from the children.
* `$$` after the rule is the (empty) *production* code block; the relation's own code block follows the relation.
* `>expr.value --> ;` has no sources: `number` is a token, not an attribute.
* `Goal` uses the value in its normal code block: `env.Result = expr.value;` – the `Environment` has a `Result`
  field, so the program can read the result after `Parse` returns (see `Environment.cs` / `Program.cs`).

Order of execution in a production: the production code block first, then each relation's code. The children's
code has already run, because productions are reduced bottom-up.

## Step 4 – What pgen checks

If you forget a relation, pgen refuses to generate the parser. Remove the `/` production's relation and run with
`/details`:

```text
Checking for grammar attribute consistency...Failed. NonTerminal Attributes not consistent.
Errors Found:
Line 59:Error:all Synthhesized attributes of nonterminal EXPR and all inherited attributes of elements of the
production (EXPR = EXPR, /, EXPR ) should be given attribute evaluation dependecies
```

(The message text keeps the spelling of the tool.) When all relations are present you get

```text
Checking for grammar attribute consistency...Success.
Performing semantic analysis...Success.
```

`Performing semantic analysis` is the cycle check on the attribute dependencies: if the relations were circular
(`a` needs `b` and `b` needs `a`) pgen would stop here with `attribute grammar is cyclic`.

pgen keeps the parse tree for grammars that use relations (the production classes hold their children as fields);
this is the same as the `/tree` option.

## Step 5 – Error recovery at the top

```text
## Error Handling

Goal = Error ";" ;
$
	Console.WriteLine("Line " + Error.LineNo + ": syntax error, expression skipped");
$

##!
```

Here recovery is attached to `Goal`: on a syntax error the parser discards input up to the next `;`.

## Step 6 – Generate, build, run

```powershell
pgen grammar.txt Parser /cs /details
dotnet build -c Release -o bin
dotnet bin\attributes.dll "1+2*3;"
```

| Input | Output |
| --- | --- |
| `1+2*3;` | `Result = 7` |
| `(1+2)*3;` | `Result = 9` |
| `10-2-3;` | `Result = 5` |
| `1 + * 2;` | `Line 1: syntax error, expression skipped` then `Parsing failed: Errors Occured during syntax analysis` |
| `1 + 2` | `Parsing failed: unexpected end of file` (the closing `;` is missing, nothing to resynchronize on) |
| `1+;` | `Parsing failed: unexpected end of file` |

The last row is worth understanding: the error is detected *at the `;`*. Recovery turns the offending token into
`Error`, and the pattern `Error ";"` then needs another `;`, which never comes. Recovery patterns work best
when the error is detected **before** the synchronizing token, as with `*` in the fifth row.

## Inherited attributes

An attribute of a right-side nonterminal that you give a relation for is **inherited**: information that flows
*down* the tree, e.g. a declared type reaching each identifier of a list:

```text
decl = type idlist ";" ;
>type.name : string, idlist.name : string;
$$
>idlist.name --> type.name ;
$
	idlist.name = type.name;
$
```

> For `int a, b, c;` a grammar built around this fragment prints `a : integer`, `b : integer`, `c : integer`.

## When to use which style

| Plain attributes (Tutorial 1) | Dependency relations (this tutorial) |
| --- | --- |
| Simple, fast to write | More verbose |
| You are responsible for correct order | pgen checks completeness and cycles |
| Only bottom-up data flow is natural | Supports inherited attributes |
