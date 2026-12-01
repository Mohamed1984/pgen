# pgen documentation

pgen is a parser generator: from one grammar file it generates a lexical analyzer, an LR(1) parser and the
glue for your semantic actions, in C# or C++. This documentation covers **version 7**.

| Document | Read it to… |
| --- | --- |
| [Overview](overview.md) | Understand what pgen does, how the generated parser works, the file layout, how to build pgen, known limitations |
| [Examples](examples/README.md) | Learn by doing – three tested step-by-step tutorials |
| &nbsp;&nbsp;[1. Calculator](examples/01-calculator.md) | First grammar, precedence, error recovery |
| &nbsp;&nbsp;[2. Configuration language](examples/02-config-language.md) | Strings, comments, lookahead, error patterns |
| &nbsp;&nbsp;[3. Attributes](examples/03-attributes.md) | Dependency relations (attribute grammars) |
| [Syntax reference](syntax-reference.md) | Look up every construct of the grammar file |
| [Command line, generated code and runtime](cli-and-runtime.md) | Run pgen, understand the output files, integrate the parser |

Quick start

```powershell
pgen grammar.txt Parser /cs /details
```

then add `Parser\*.cs` and a small `Environment` class to your project, and call
`new Parser().Parse(textReader, env)`.

Important things to know before you start

1. Grammar files may use LF or CRLF line endings.
2. Use `/details` to see error messages; failures return a nonzero exit code.
3. Optional sections may be omitted independently, but must remain in their defined order when present.
4. After the first error, production actions stop running.

Sources of this documentation: the v7 generator source code, `parserGrammar.txt` (the grammar of grammar files),
`Parser specs.doc` (the original Arabic specification), the sample language grammars in `Sample Language`, and
experiments with the generator. `pgen.md` is the earlier draft that these documents replace.
