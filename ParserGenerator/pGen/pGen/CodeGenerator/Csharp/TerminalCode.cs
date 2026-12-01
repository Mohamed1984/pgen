using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParserGenerator;
using ParserGenerator.SyntaxAnalysisToolSet;

namespace pGen.CodeGenerator.Csharp
{
    public partial class Terminal
    {
        public Terminal(OutputLanguage outputLanguage)
        {
            Language = outputLanguage;
        }
        public OutputLanguage Language;

        public List<string> DeclaredTerminalNames = new List<string>();
        public List<string> InlineTerminalNames = new List<string>();
    }
}
