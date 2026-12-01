using System.Collections.Generic;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    class ConNode : ParseTreeNode
    {
        public override void CreateFirstSet()
        {
            leftNode.CreateFirstSet();
            rightNode.CreateFirstSet();

            firstPos.Clear();
            firstPos.CombineSet(leftNode.FirstSet);

            if (leftNode.Nullable == true)
            {
                firstPos.CombineSet(rightNode.FirstSet);
            }
        }
        public override void CreateLastSet()
        {
            leftNode.CreateLastSet();
            rightNode.CreateLastSet();
            lastPos.Clear();

            lastPos.CombineSet(rightNode.LastSet);
            if (rightNode.Nullable == true)
            {
                lastPos.CombineSet(leftNode.LastSet);
            }
        }
        public override void CreateNullable()
        {
            leftNode.CreateNullable();
            rightNode.CreateNullable();
            if (leftNode.Nullable && rightNode.Nullable)
                nullable = true;
            else
                nullable = false;
        }
        public override void CreateFollowSet()
        {
            leftNode.CreateFollowSet();
            rightNode.CreateFollowSet();
            foreach (ParseTreePosition p1 in leftNode.LastSet.GetPositions())
            {
                p1.FollowSet.CombineSet(rightNode.FirstSet);
            }


        }

        public override string ToString()
        {
            return "Concatenation Node";
        }

        public override ParseTreeNode Clone()
        {
            ParseTreeNode copy = new ConNode();
            copy.LeftNode = leftNode.Clone();
            copy.RightNode = rightNode.Clone();
            return copy;
        }
    }
}
