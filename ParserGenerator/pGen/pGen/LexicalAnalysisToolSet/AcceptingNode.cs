using System.Collections.Generic;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    public class AcceptingNode : ParseTreePosition
    {
        public AcceptingNode()
        {
        }
        public int CodeIndex
        {
            set
            {
                codeIndex = value;
            }
            get
            {
                return codeIndex;
            }
        }
        public override string ToString()
        {
            return "Accepting Node:Position=" + position + " CodeIndex=" + CodeIndex;
        }
        protected int codeIndex;
        public override ParseTreeNode Clone()
        {
            AcceptingNode node = new AcceptingNode();
            node.CodeIndex = CodeIndex;
            return node;
        }
        public override PositionType Type()
        {
            return PositionType.ACCEPTING;
        }
    }
}
