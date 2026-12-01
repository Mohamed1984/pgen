using ParserGenerator;
using ParserGenerator.SyntaxAnalysisToolSet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace pGen.CodeGenerator.Csharp
{
    public partial class NTBase
    {
        public NTBase(OutputLanguage outputLanguage)
        {
            Language = outputLanguage;
        }
        public OutputLanguage Language;
        public bool FormRuntimeEvaluator { set; get; }

        public Parser.Environment env { set; get; }


		public List<NonTerminalElement> nts = new List<NonTerminalElement>();

		//public List<string> ntNames = new List<string>();
    }
}
