using ParserGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace pGen.CodeGenerator.Csharp
{
    public partial class GotoTable
    {
        public GotoTable(OutputLanguage outputLanguage)
        {
            Language = outputLanguage;
        }
        public OutputLanguage Language;
        public int gotoTableSize { set; get; }

        public void AddGotoEntry(int Index,List<KeyValuePair<string, int>> transitionList)
        {
            gotoTable.Add(new gotoTableEntry
            {
                index = Index,
                transitions = transitionList
            });
        }


        private List<gotoTableEntry> gotoTable = new List<gotoTableEntry>();
    }

    public struct gotoTableEntry
    {
        public int index;
        public List<KeyValuePair<string, int>> transitions;
    }
}
