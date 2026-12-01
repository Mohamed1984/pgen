using Parser;
using ParserGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace pGen.CodeGenerator.Csharp
{
    public partial class LexicalAnalyzer
    {
        public LexicalAnalyzer(OutputLanguage outputLanguage)
        {
            Language = outputLanguage;
        }
        public OutputLanguage Language;
        public Parser.Environment env { set; get; }

        public SortedDictionary<int, int[]> markCodeIndices { set; get; }


        public byte[] conversionTable { set; get; }

        public int[,] dfaTable { set; get; }

        public int reloadState { set; get; }

        public string reloadCharStr{set; get;}

        public string eofCharStr { set; get; }

        public string[] tokenStrings { set; get; }


        public void AddDFAState(StateTypes stateType, int CodeIndex)
        {
            
            dfaStateData.Add(new DFAStateData
            {
                type = stateType,
                codeIndex = CodeIndex
            });
            if (stateType == StateTypes.DFAState)
                dfaStateCount++;
            if (stateType == StateTypes.DFAAcceptingState)
            {
                dfaAcceptingStateCodes.Add(CodeIndex);
                dfaAcceptingStateCount++;
            }
            if (stateType == StateTypes.DFAMarkState)
                dfaMarkStateCount++;
            if (stateType == StateTypes.DFAMarkAcceptingState)
            {
                dfaMarkAcceptingStateCodes.Add(CodeIndex);
                dfaMarkAcceptingStateCount++;
            }
            if (stateType == StateTypes.DFAAcceptingMarkedState)
            {
                dfaAcceptingMarkedStateCodes.Add(CodeIndex);
                dfaAcceptingMarkedStateCount++;
            }
            if (stateType == StateTypes.DFAMarkAcceptingMarkedState)
            {
                dfaMarkAcceptingMarkedStateCodes.Add(CodeIndex);
                dfaMarkAcceptingMarkedStateCount++;
            }
        }

        int dfaStateCount = 0;

        int dfaAcceptingStateCount = 0;
        List<int> dfaAcceptingStateCodes=new List<int>();

        int dfaMarkStateCount = 0;

        int dfaMarkAcceptingStateCount=0;
        List<int> dfaMarkAcceptingStateCodes = new List<int>();

        int dfaAcceptingMarkedStateCount = 0;
        List<int> dfaAcceptingMarkedStateCodes = new List<int>();

        int dfaMarkAcceptingMarkedStateCount = 0;
        List<int> dfaMarkAcceptingMarkedStateCodes = new List<int>();

        public enum StateTypes
        {
            DFAState,
            DFAMarkState,
            DFAAcceptingMarkedState,
            DFAAcceptingState,
            DFAMarkAcceptingMarkedState,
            DFAMarkAcceptingState
        }
        public void AddCodeSegment(ParserGenerator.SyntaxAnalysisToolSet.TerminalElement term, char[] lexicalVal)
        {
            var segment = new CodeSegment
            {
                t = term,
                lexVal = lexicalVal
            };
            codeSegments.Add(segment);
        }

        string getStateTypeName(int state)
        {
            var stateData = dfaStateData[state];
            return "" + stateData.type;
        }

        List<CodeSegment> codeSegments = new List<CodeSegment>();

        List<DFAStateData> dfaStateData = new List<DFAStateData>();
        struct CodeSegment
        {
            public ParserGenerator.SyntaxAnalysisToolSet.TerminalElement t;
            public char[] lexVal;
        }

        struct DFAStateData
        {
            public StateTypes type;
            public int codeIndex;
        }

    }


}
