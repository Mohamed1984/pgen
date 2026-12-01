using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ParserGenerator;
using ParserGenerator.LexicalAnalysisToolSet;

namespace ParserGenerator.SyntaxAnalysisToolSet
{
    public class TerminalElement : ParseElementBase, IComparable<TerminalElement>
    {
        public TerminalElement(string regExpName, ParseTreeNode regExpTree, string theCode, int codeIndex)
        {
            regName = regExpName;
            assoc = ASSOCIATIVITY.NONE;
            //precGroupId = 0;
            precIndex = 0;
            regTree = regExpTree;
            code = theCode;
            CodeIndex = codeIndex;
            Name = regName;
        }
        public string regName;
        public ParseTreeNode regTree;
        public ASSOCIATIVITY assoc;
        //public int precGroupId;
        public int precIndex;
        public string code = "";
        public int CodeIndex = 0;
        //public string Name;
        public override string ToString()
        {
            return "" + Name;
        }

        public int CompareTo(TerminalElement other)
        {
            return CodeIndex.CompareTo(other.CodeIndex);
        }

        //theline number at which it was defined
        public int LineNo { set; get; }
    }
}