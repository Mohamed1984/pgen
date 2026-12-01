using System.Collections.Generic;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    class StarNode : ParseTreeNode
    {
        public override void CreateFirstSet()
        {
            leftNode.CreateFirstSet();

            firstPos.Clear();
            firstPos.CombineSet(leftNode.FirstSet);
            nullable = true;
        }
        public override void CreateLastSet()
        {
            leftNode.CreateLastSet();

            lastPos.Clear();
            lastPos.CombineSet(leftNode.LastSet);
        }
        public override void CreateFollowSet()
        {
            leftNode.CreateFollowSet();

            foreach (ParseTreePosition p1 in leftNode.LastSet.GetPositions())
            {
                p1.FollowSet.CombineSet(leftNode.FirstSet);
            }
        }
        public override void CreateNullable()
        {
            leftNode.CreateNullable();
        }

        public override ParseTreeNode Clone()
        {
            ParseTreeNode copy = new StarNode();
            copy.LeftNode = leftNode.Clone();
            copy.RightNode = null;
            return copy;
        }
        public override string ToString()
        {
            return "Star Node";
        }
    }
}
