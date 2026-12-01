using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    class DFAState
    {
        public DFAState(SortedList<char, int> transitionList)
        {
            transitions = transitionList;
        }
        public virtual DFAStateTypes Type
        {
            get
            {
                return DFAStateTypes.NORMAL;
            }
        }
        public int getNextState(char c)
        {
            if (transitions.ContainsKey(c) == false) return 0;
            return transitions[c];
        }
        public SortedList<char, int> transitions = new SortedList<char, int>();
        public int[] MarkCodeIndices;
    }
    enum DFAStateTypes
    {
        NORMAL, ACCEPTING, MARKACCEPTING
    };

    class DFAAcceptingState : DFAState
    {
        public DFAAcceptingState(SortedList<char, int> transitionList, int codeFunctionIndex)
            : base(transitionList)
        {

            codeIndex = codeFunctionIndex;
        }
        public override DFAStateTypes Type
        {
            get
            {
                return DFAStateTypes.ACCEPTING;
            }
        }
        public int CodeIndex
        {
            get
            {
                return codeIndex;
            }
        }
        private int codeIndex;
    }
    class DFAMarkAcceptingState : DFAAcceptingState
    {
        public DFAMarkAcceptingState(SortedList<char, int> transitionList, int codeFunctionIndex)
            : base(transitionList, codeFunctionIndex)
        {

        }
        public override DFAStateTypes Type
        {
            get
            {
                return DFAStateTypes.MARKACCEPTING;
            }
        }
    }
}
