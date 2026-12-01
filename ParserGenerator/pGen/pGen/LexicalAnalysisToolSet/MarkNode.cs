using System.Collections.Generic;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    public class MarkNode : ParseTreePosition
    {
        public MarkNode(MarkAcceptingNode accNode)
        {
            AssociatedMarkAcceptingNode = accNode;
        }
        public override ParseTreeNode Clone()
        {
            MarkNode pos = new MarkNode(AssociatedMarkAcceptingNode);
            pos.AssociatedMarkAcceptingNode = AssociatedMarkAcceptingNode;
            return pos;
        }
        public override PositionType Type()
        {
            return PositionType.MARK;
        }
        public MarkAcceptingNode AssociatedMarkAcceptingNode = null;
        public override string ToString()
        {
            return "Mark Node:Position=" + position + " accepting node=" + AssociatedMarkAcceptingNode;
        }
    }
}
