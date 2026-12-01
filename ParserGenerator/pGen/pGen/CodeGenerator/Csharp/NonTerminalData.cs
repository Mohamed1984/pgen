using ParserGenerator;
using ParserGenerator.SyntaxAnalysisToolSet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace pGen.CodeGenerator.Csharp
{
    public partial class NonTerminal
    {
        public NonTerminal(OutputLanguage outputLanguage)
        {
            Language = outputLanguage;
        }
        public OutputLanguage Language;
        public Parser.Environment env { set; get; }

        public NonTerminalElement nt { set; get; }

        public List<KeyValuePair<string, string>> attributeList = new List<KeyValuePair<string, string>>();

        public List<int> recursiveEvalFunctionNumbers = new List<int>();

        public List<string> runtimeEvalFunctionNames = new List<string>();

        public List<string> runtimeEvalAttributeNames = new List<string>();
    }
}
