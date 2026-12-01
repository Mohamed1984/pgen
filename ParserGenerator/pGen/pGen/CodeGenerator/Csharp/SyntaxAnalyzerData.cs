using ParserGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace pGen.CodeGenerator.Csharp
{
    public partial class SyntaxAnalyzer
    {
        public SyntaxAnalyzer(OutputLanguage outputLanguage)
        {
            Language = outputLanguage;
        }
        public OutputLanguage Language;
        public Parser.Environment env { set; get; }

        public bool FormRuntimeEvaluator { set; get; }

        public List<KeyValuePair<string, string>> inlineTokenMap = new List<KeyValuePair<string, string>>();

        public List<int> syncStateList = new List<int>();

        public void AddErrorRoutine(string RoutineName, string NtName,string AssocCode,List<KeyValuePair<string, string>> popList)
        {
            errorRoutines.Add(new ErrorRoutine
            {
                routineName = RoutineName,
                ntName = NtName,
                assocCode=AssocCode,
                pops=popList
            });

        }


        private List<ErrorRoutine> errorRoutines = new List<ErrorRoutine>();
        struct ErrorRoutine
        {
            
            public string routineName;
            public string ntName;
            public string assocCode;
            public List<KeyValuePair<string, string>> pops;
        }
    }
}
