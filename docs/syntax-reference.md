# pgen grammar file – syntax reference

This is the complete reference for the grammar file accepted by pgen v7. Everything here was derived from the
generator's own grammar (`parserGrammar.txt`), from its sources, and checked by running pgen on test grammars.
See the [overview](overview.md) for concepts and [examples](examples/README.md) for step-by-step tutorials.

Contents

* [File format](#file-format)
* [Section order and optional sections](#section-order-and-optional-sections)
* [1. RegExpressions section](#1-regexpressions-section)
* [2. RegExpression Actions section](#2-regexpression-actions-section)
* [3. Productions section](#3-productions-section)
* [4. Error Handling section](#4-error-handling-section)
* [5. Settings section](#5-settings-section)
* [6. Head Code section](#6-head-code-section)
* [Diagnostics](#diagnostics)
* [Formal grammar summary](#formal-grammar-summary)

---

## File format

| Topic | Rule |
| --- | --- |
| Encoding | UTF-8 (UTF-16 with a byte-order mark also works). |
| Line endings | LF (`\n`) and CRLF (`\r\n`) are supported. CR is optional before LF. |
| Whitespace | Spaces, tabs, LF and CRLF are ignored between tokens. |
| Comments | `% … %`. May span lines. To write a literal `%` inside a comment use `\%`. Comments cannot be placed inside a `$ … $` code block (there `%` is ordinary text). |
| Identifiers | A letter `A–Z a–z` followed by letters or digits. **No underscore.** (`_` is reserved for occurrence suffixes such as `expr_1`.) Names are case-sensitive. |
| String literals | `"text"`. A double quote inside a string is written twice: `""""` is the one-character string `"`. Strings must contain at least one character. Everything inside quotes is literal (no escapes, no operators). |
| Unicode escapes | `\x0041` – exactly four hexadecimal digits, a single character. Used for characters that are awkward to quote (`\x0009` tab, `\x000D` CR, `\x000A` LF, `\x0020` space). |
| Code blocks | `$ … $`. The text between the dollars is copied verbatim into the generated code. To put a literal `$` in code write `\$` (the backslash is removed). An empty block is written `$$` or `$ $`. |
| Reserved words | `Error`, `RegExpressions`, `RegExpression Actions`, `Productions`, `Error Handling`, `Settings`, `Head Code`, `@Nothing`, `#Prec`, `#Left`, `#Right`. These cannot be used as names of tokens or nonterminals. `Goal` is the required start symbol. |

Sections are delimited by a header (`## Name`) and the terminator `##!`. The space after `##` is optional
(`##Settings` and `## Settings` are the same). `RegExpression Actions`, `Error Handling` and `Head Code`
are each written with exactly one space inside.

## Section order and optional sections

```text
## RegExpressions          required
## RegExpression Actions   required
## Productions             required in practice
## Error Handling          optional
##Settings                 optional
##Head Code                optional
```

When present, the sections must remain in this order. `Error Handling`, `Settings` and `Head Code` may each be
omitted independently: for example, `Head Code` is valid without either earlier optional section, and
`Settings` is valid without `Error Handling`.

An optional section that is present must not be empty, except that `Head Code` may have an empty code block (`$$`).

---

## 1. RegExpressions section

```text
## RegExpressions
name = regular-expression ;
name = regular-expression / lookahead-expression ;
...
##!
```

Each definition gives a name to a regular expression. A name may be used inside **later** definitions
(a name must be defined before it is used). Whether a definition is a *token* or only a *helper* is decided in the
[actions section](#2-regexpression-actions-section): only names that have an entry there become tokens.

### Operators

| Syntax | Meaning | Example |
| --- | --- | --- |
| `"abc"` | The literal text `abc` | `"if"` |
| `\x0041` | One unicode character | `\x000A` |
| `name` | Another (previously defined) regular expression | `digit` |
| `r1 r2` | Concatenation (juxtaposition) | `letter digit` |
| `r1 \| r2` | Alternation | `"a" \| "b"` |
| `r*` | Zero or more | `letter*` |
| `r+` | One or more | `digit+` |
| `r?` | Zero or one | `("." digit+)?` |
| `( r )` | Grouping | `(" " \| \x0009)+` |
| `^"abc"` | Any single character **except** the characters in the string | `^""""` (anything but `"`) |
| `^( "a" "b" )` | Any single character except those in the strings (a whitespace-separated list) | `^("a" "b")` |
| `r1 / r2` | **Lookahead** (trailing context): match `r1` only when followed by `r2`; `r2` is *not* consumed. Only allowed once, at top level of a definition. | `func = ident / "(" ;` |

**Precedence** (tightest first): postfix `* + ?` and the exclusion `^` › concatenation › `|` › `/`.
So `"a" | "b" "c"` is `a` or `bc`, and `"d" "e"* "f"?` is `d`, then any number of `e`, then an optional `f`.

Notes

* A helper definition used in a lookahead definition cannot itself contain a lookahead
  (`can't nest a regular expression X into another one because it has lookahead operator`).
* The characters `\xFFFE`, `\xFFFF` and `\xFDD0` are reserved (buffer reload, end-of-file, "any other character").
* The scanner works on 16-bit characters. The regular expressions may in total distinguish at most **254 character
  groups** (sets of characters that behave identically); exceeding this gives an error. Grammars that list every
  letter individually are fine; very large explicit character sets are the usual cause.
* The exclusion operator never matches end-of-file.

### Examples

```text
letter  = "a"|"b"|"c"|"d"|"e"|"f"|"g"|"h"|"i"|"j"|"k"|"l"|"m"|"n"|"o"|"p"|"q"|"r"|"s"|"t"|"u"|"v"|"w"|"x"|"y"|"z";
digit   = "0"|"1"|"2"|"3"|"4"|"5"|"6"|"7"|"8"|"9";
ident   = letter (letter | digit)*;
number  = digit+ ("." digit+)?;
str     = """" ( ^"""" | """" """" )* """" ;     % "…" with "" as an escaped quote %
comment = "//" (^\x000A)* ;                        % up to the end of the line %
ws      = (" " | \x0009 | \x000D | \x000A)+;
```

(There is no character-range syntax; list the characters.)

---

## 2. RegExpression Actions section

```text
## RegExpression Actions
name  $ code $
name  $$
name                      % no code block: default action %
Error $ code $
##!
```

Each entry names a regular expression from section 1 and gives the code to run when the scanner recognizes it.
This is also what turns a regular expression into a **token**.

### What the code can do

The code is inserted into a `switch` inside `LexicalAnalyzer.GetToken`. These variables are in scope:

| Name | Meaning |
| --- | --- |
| `tok` | The `Terminal` being built: `tok.LexVal` (`char[]`), `tok.TokenType`, `tok.LineNo`, `tok.FileOffset` |
| `lexData` | The character buffer (`char[]`) |
| `lexStart` | Index in `lexData` of the first character of the match |
| `lexEnd` | Index just past the last character of the match (you may change it to give characters back) |
| `env` | Your `Environment` object |

| Action | Effect |
| --- | --- |
| `$ … return tok; $` | The token is returned to the parser. |
| `$$` (empty block) | The match is **discarded** and scanning continues (use for white space and comments). |
| *no block at all* | The default action `return tok;` is used. (`LexVal` is **not** filled in; fill it yourself if the parser needs the text.) |
| code that does not return | Same as an empty block: the token is dropped after the code ran. |

The usual action for tokens whose text matters (identifiers, numbers, strings) is:

```csharp
tok.LexVal = new char[lexEnd - lexStart];
Array.Copy(lexData, lexStart, tok.LexVal, 0, lexEnd - lexStart);
return tok;
```

Inline tokens (quoted strings used in productions) get `LexVal` set automatically.

The line counter is maintained by the scanner automatically by counting `\r` characters.
Do **not** increment it in your own actions.

### The `Error` action

`Error` is a pseudo token: its code runs when the input at the current position matches **no** token. The scanner skips
one character and continues. Typically:

```csharp
env.ErrorFlag = true;
Console.WriteLine("Line " + tok.LineNo + ": unexpected character '" + lexData[lexStart] + "'");
```

Setting `env.ErrorFlag = true` makes `Parse` fail at the end (an `ErrorException`), and suppresses semantic actions of
productions reduced afterwards.

### Token priority

1. The scanner takes the **longest** match.
2. If several tokens match exactly the same text, the one with the **highest priority** wins:
   * **inline tokens** (quoted strings in productions, e.g. `"while"`) beat every declared token;
   * among declared tokens the one **listed last** in the actions section wins.

pgen prints a warning for every ambiguity, e.g.
`Ambiguous two or more regular expressions: id, int, the last one appears in actions section will be considered`.
This is the normal way keywords beat identifiers, and is expected.

A token that uses lookahead (`func = ident / "("`) probes the trailing context, marks the shorter match as accepted and
then leaves the `(` for the next token. In the common `function call` case, tokenizing every name as `ident` and writing
`ident "(" ...` in the productions is simpler and usually better: it avoids duplicate token actions and lexer
ambiguity. Use lookahead when the lexical category itself must change based on what follows.

---

## 3. Productions section

```text
## Productions

head-nonterminal = alternative | alternative | ... ;
>attribute declarations ;                                  optional
$ code $                                                   optional, runs when reduced
>attribute --> dependencies ;                              optional, any number
$ code $

##!
```

### Production heads and right-hand sides

* The left side is a nonterminal name. The first section of a rule is `Name = rhs ;` (terminated by a semicolon).
* The right side is a sequence of **symbols**: a nonterminal name, a token name (a regular expression listed in the
  actions section), or a quoted string (an *inline token*).
* `|` separates alternatives. Each alternative becomes its own production **with its own copy of the code that follows**.
* `@Nothing` is the empty production.
* The start symbol must be named **`Goal`**.
* A name is a *token* if it names a regular expression in the actions section, otherwise it is a nonterminal.
  A nonterminal that never appears on a left side produces a useless-symbol warning.
* The same nonterminal can appear in any number of rules; the productions are collected in the order written.

```text
stmts = stmts stmt | stmt ;
items = @Nothing ;
value = str | number | ident ;
```

### Naming the symbols inside code

Code is placed in a method of a class that derives from the nonterminal's class, so you can use:

| You write | Refers to |
| --- | --- |
| `expr` | The nonterminal on the left side (the object being built). Its attributes can also be used unqualified (`value`). |
| `expr_1`, `expr_2` | The 1st, 2nd … occurrence of the **same** nonterminal on the right side (the left side is occurrence 0). |
| `stmts`, `stmt` | A nonterminal on the right side that differs from the left side. A second occurrence is `stmt_1`. |
| `number`, `ident` | A token on the right side. A second occurrence is `number_1`. |
| `_0`, `_1`, … | The inline tokens (quoted strings) of the production, numbered **among inline tokens only**, from left to right. |
| `x.LexVal` / `x.LineNo` | The text (`char[]`) and the line of a token. `new string(number.LexVal)` gives a `string`. |
| `env` | Your `Environment` object. |

Example – `relexpr = expr "==" expr ;` : `expr` (first), `expr_1` (second), `_0` (the `"=="` token), `relexpr` (result).
Nonterminals do **not** get a line number automatically (`LineNo` is 0 unless you set it); tokens do.

### When code runs

Code runs when the parser **reduces** the production, i.e. bottom-up, left to right: the code of every child runs
before the code of its parent. Once `env.ErrorFlag` is `true` (lexical error, syntax error, error production),
the code of productions is no longer executed.

### Attribute declarations

```text
> expr.value : double ;
> expr.value : double, stmts.count : int ;
> expr.value ;                          % type omitted: only allowed if declared (with type) elsewhere %
```

An attribute becomes a public field of the nonterminal's class (`N_expr.value`). The declaration may sit in any
production in which the nonterminal occurs (it is global for that nonterminal), the type must be consistent
if repeated. Use `Name_k.attr` to name the k-th occurrence in the production. Types are C# type names:
`double`, `string`, `List<string>`, `string[]`, `My.Namespace.Type`.
Only one generic argument is supported (`Dictionary<string,int>` cannot be written).

If the grammar has **no** dependency relations, attributes are plain fields: assign them in the production code and
read them in the code of the parent. This is the most common usage (see the
[calculator tutorial](examples/01-calculator.md)).

### Dependency relations (attribute grammars)

```text
> target-attribute --> dependency1, dependency2, ... ;
$ code that computes target-attribute $
```

A relation states that `target-attribute` is computed by `code` from the listed attributes. The right side may be
empty (`>expr.value --> ;`). pgen then:

* classifies each attribute: an attribute of the left-side nonterminal that has a relation is **synthesized**; an
  attribute of a right-side nonterminal that has a relation is **inherited**;
* requires that **every** synthesized attribute of the left side and **every** inherited attribute of each right-side
  nonterminal gets exactly one relation in **every** production
  (error: `all Synthhesized attributes of nonterminal EXPR and all inherited attributes of elements of the production … should be given attribute evaluation dependecies`);
* checks that the dependencies are not circular (`attribute grammar is cyclic`);
* generates the evaluation order. Synthesized attributes that do not depend on inherited attributes are evaluated
  while parsing, right after the production code block of the same production.

```text
expr = expr "+" expr ;
$$
>expr.value --> expr_1.value, expr_2.value ;
$
	value = expr_1.value + expr_2.value;
$
```

Order inside a production: head → attribute declarations → **production code block** → relations (each with its own
code). Use `$$` for an empty production code block when only relations follow.

When a relation is used anywhere, pgen also keeps the parse tree (the production classes keep their child objects).
The command-line option `/tree` forces this for every grammar.

#### Inherited attributes

Inherited attributes are supported. The following fragment (inherited attribute `idlist.name` receiving `type.name`)
generates a parser that prints `a : integer` / `x : floating point` as expected:

```text
decl = type idlist ";" ;
>type.name : string, idlist.name : string;
$$
>idlist.name --> type.name ;
$
	idlist.name = type.name;
$
```

---

## 4. Error Handling section

```text
## Error Handling
nonterminal = Error pattern... ;      error recovery production
$ code $
nonterminal = token-or-nonterminal... ;   error pattern production
$ code $
##!
```

The section lists *additional* productions for existing nonterminals that describe erroneous input. They never
produce semantic values; their code reports the problem. They **cannot define new nonterminals or new inline
tokens** (`You can't define new terminals in an error production`). Each entry is `Name = alternatives ;` followed by an
optional code block, alternatives separated by `|`. `@Nothing` is allowed. The section, if present, needs at
least one entry.

| Form | Name | Behavior |
| --- | --- | --- |
| `item = ident "=" ";" ;` | **Error pattern** | A known mistake. When the parser recognizes this sequence, the code runs, `env.ErrorFlag` is set, and parsing continues as if the production had been reduced. In conflicts, normal productions win over error patterns. |
| `stmt = Error ";" ;`<br>`stmt = Error ;` | **Error recovery** (synchronization) | When a syntax error occurs, the parser pops its stack back to a state that can shift `Error` (a nonterminal that has such a production), turns the offending token into `Error`, and then **skips input until the rest of the pattern (`";"`) matches**. The code runs, parsing resumes after it. |

Inside the code the symbols of the production can be used by the same names as in normal productions, and the
special token `Error` (`Error.LineNo` is the line of the token that caused the error).

Guidelines

* Put recovery points at natural boundaries: statements (`stmt = Error ";"`), declarations, top-level items.
* `x = Error ;` (no terminator) only discards the offending token itself; it cannot skip ahead.
* If there is no usable recovery point, the parser stops with `ErrorException("unexpected end of file")`.
* After any error, `Parser.Parse` finally throws `ErrorException("Errors Occured during syntax analysis")`, but your
  environment has collected everything reported. Production code is not run any more after the first error, so errors
  that follow are syntax errors only.

---

## 5. Settings section

```text
##Settings
#Prec  token, token, ... ;
#Left  token, token, ... ;
#Right token, token, ... ;
##!
```

The tokens are quoted strings (inline tokens that appear in the productions: `"+"`) or names of declared tokens.
They separate with commas; each statement ends with `;`. At least one statement is required if the section is present.

| Statement | Meaning |
| --- | --- |
| `#Prec a, b ;` | `a` and `b` share one **precedence level**. Each `#Prec` statement is a new level; **later statements have higher precedence**. Tokens never mentioned have level 0. |
| `#Left a, b ;` | Left associative. |
| `#Right a, b ;` | Right associative. |

The precedence and associativity of a *production* are those of the **last** token in its right side that has them.

Shift/reduce conflicts are then resolved as follows (the resolved ones are reported as `Info` messages):

1. production precedence **higher** than the lookahead token → **reduce**; **lower** → **shift**;
2. equal precedence → by associativity of the production: left → reduce, right → shift;
3. otherwise → **shift**, with a *Warning* (`Please revise your grammar if that isn't the required action`).

Reduce/reduce conflicts are errors, except that a normal production wins against an error pattern.

```text
##Settings
#Prec "+", "-" ;          % lower %
#Prec "*", "/" ;          % higher %
#Left "+", "-", "*", "/" ;
##!
```

---

## 6. Head Code section

```text
##Head Code
$
	using System.Text;
$
##!
```

The code is copied to the top of **every** generated source file (before the file's own `using` lines). Use it for
extra `using` directives (C#), or `import` declarations (C++ output, e.g. `import std;` and your own modules).
Because it is repeated in every file it should contain only directives, no declarations.

---

## Diagnostics

pgen reports three kinds of messages (shown with `/details` or written to the log with `/log`).

| Message (abridged) | Kind | Meaning / what to do |
| --- | --- | --- |
| `Ambiguous two or more regular expressions: a, b …` | Warning | Two tokens match the same text; the last listed wins. Expected for keywords vs identifiers. |
| `Terminal X is useless. it was never used in useful production` | Warning | Token never used in a production. Expected for discarded tokens such as white space and comments. |
| `Nonterminal X is useless. it couldn't be derived` / `Production … is useless` | Warning | Unreachable rule. |
| `shift/Reduce Conflict … was resolved to …` | Info | Resolved by precedence/associativity/type. |
| `shift/Reduce Conflict … resolved to shifting since priority is given to shifting` | Warning | Unresolved conflict; revise the grammar or add `#Prec/#Left/#Right`. |
| `Reduce/Reduce Conflict detected between Production …` | Error | The grammar is ambiguous at this point. |
| `cannot nest nonexistant terminal X` | Error | Name used before it is defined (section 1). |
| `Regular expression X not defined` | Error | Name in the actions section does not exist. |
| `The regular expressions specification uses more than 254 character group` | Error | See [section 1 notes](#1-regexpressions-section). |
| `Wrong regular expression section structure!!` / `Wrong productions section structure!!` | Error | Syntax error inside that section, often a missing `##!` or malformed declaration. |
| `Missing semicolon at end of production head?` | Error | `;` missing after the right-hand side. |
| `all Synthhesized attributes … should be given attribute evaluation dependecies` | Error | See [dependency relations](#dependency-relations-attribute-grammars). |
| `Grammar is cyclic` | Error | Some nonterminal derives itself without consuming input. |
| `attribute grammar is cyclic` | Error | Circular attribute dependencies. |

Messages are prefixed `Line n:` – the line in the grammar file (counting `\r`).

---

## Formal grammar summary

An informal EBNF of the file format (`⟨ ⟩` = optional, `{ }` = repeat, literal text in quotes):

```ebnf
GrammarFile      = RegExpSection  ActionsSection  Productions  ⟨ ErrorSection ⟩  ⟨ SettingsSection ⟩  ⟨ HeadSection ⟩ ;

RegExpSection    = "##" "RegExpressions" { RegExpDecl } "##!" ;
RegExpDecl       = Id "=" RegularExpression ⟨ "/" RegularExpression ⟩ ";" ;
RegularExpression= Alternative { "|" Alternative } ;
Alternative      = Item { Item } ;
Item             = String | HexChar | Id | "^" String | "^" "(" String { String } ")"
                 | "(" RegularExpression ")" | Item "*" | Item "+" | Item "?" ;

ActionsSection   = "##" "RegExpression Actions" { ( Id | "Error" ) ⟨ Code ⟩ } "##!" ;

Productions      = "##" "Productions" { Production } "##!" ;
Production       = Id "=" Alternatives ";"  ⟨ ">" AttrDecl { "," AttrDecl } ";" ⟩  ⟨ Code ⟩  { Relation } ;
Alternatives     = Rhs { "|" Rhs } ;
Rhs              = "@Nothing" | { Id | String } ;
AttrDecl         = Name "." Id ⟨ ":" Type ⟩ ;
Name             = Id ⟨ "_" Number ⟩ ;
Relation         = ">" AttrDecl "-->" ⟨ AttrDecl { "," AttrDecl } ⟩ ";" ⟨ Code ⟩ ;
Type             = Type "[" "]" | Type "*" | Type "&" | QualifiedName ⟨ "<" Type ">" ⟩ ;

ErrorSection     = "##" "Error Handling" { Id "=" ErrAlternatives ";" ⟨ Code ⟩ } "##!" ;
ErrAlternatives  = ErrRhs { "|" ErrRhs } ;
ErrRhs           = "@Nothing" | ⟨ "Error" ⟩ { Id | String } ;

SettingsSection  = "##" "Settings" { ( "#Prec" | "#Left" | "#Right" ) TokenRef { "," TokenRef } ";" } "##!" ;
TokenRef         = String | Id ;

HeadSection      = "##" "Head Code" ⟨ Code ⟩ "##!" ;

Code             = "$" … "$"   (a literal $ is written \$)
Comment          = "%" … "%"   (a literal % is written \%)
```
