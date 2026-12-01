using ParserGenerator;
using ParserGenerator.SyntaxAnalysisToolSet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace pGen.CodeGenerator.Csharp
{
    public partial class ActionTable
    {
        public ActionTable(OutputLanguage outputLanguage)
        {
            Language = outputLanguage;
        }
        public OutputLanguage Language;
        public Parser.Environment env { set; get; }

        public void AddActionEntry(int index, List<actionEntryTerminal> terminalList)
        {
            actionEntries.Add(new ActionEntry 
            {
                actionIndex=index,
                terminals=terminalList
            });
        }


        private List<ActionEntry> actionEntries = new List<ActionEntry>();

        //first entry--> function name
        //second entry--> production class name
        public List<KeyValuePair<string, string>> productionCreators = new List<KeyValuePair<string, string>>();

        struct ActionEntry
        {

            public int actionIndex;
            public List<actionEntryTerminal> terminals;
        }
        public int actionTableSize { set; get; }
    }
    
    public struct actionEntryTerminal
    {
        public string terminal;
        public ACTION_TYPE action;
        public string actionParameter;
    }
}
