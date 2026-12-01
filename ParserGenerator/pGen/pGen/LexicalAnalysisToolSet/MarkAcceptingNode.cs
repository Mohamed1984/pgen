using System.Collections.Generic;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    public class MarkAcceptingNode : AcceptingNode
    {
        public MarkAcceptingNode()
        {

        }
        public override ParseTreeNode Clone()
        {
            MarkAcceptingNode node = new MarkAcceptingNode();
            return node;
        }
        public override PositionType Type()
        {
            return PositionType.MARKACCEPTING;
        }
        public override string ToString()
        {
            return "Mark Accepting Node:Position=" + position + " CodeIndex=" + CodeIndex;
        }
    }
}
