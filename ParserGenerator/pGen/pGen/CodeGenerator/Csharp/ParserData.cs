using ParserGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace pGen.CodeGenerator.Csharp
{
    public partial class ParserCode
    {
        public ParserCode(OutputLanguage outputLanguage)
        {
            Language = outputLanguage;
        }
        public OutputLanguage Language;
        public bool FormRecursiveEvaluator { set; get; }

        public bool FormRuntimeEvaluator { set; get; }

        public List<int> goalEvaluateNums = new List<int>();
    }
}
