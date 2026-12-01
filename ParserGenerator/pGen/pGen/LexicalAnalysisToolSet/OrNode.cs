using System.Collections.Generic;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    class OrNode : ParseTreeNode
    {
        public override void CreateFirstSet()
        {
            leftNode.CreateFirstSet();
            rightNode.CreateFirstSet();

            firstPos.Clear();


            firstPos.CombineSet(leftNode.FirstSet);
            firstPos.CombineSet(rightNode.FirstSet);
        }
        public override void CreateLastSet()
        {
            leftNode.CreateLastSet();
            rightNode.CreateLastSet();
            lastPos.Clear();
            lastPos.CombineSet(rightNode.LastSet);
            lastPos.CombineSet(leftNode.LastSet);
        }
        public override void CreateNullable()
        {
            leftNode.CreateNullable();
            rightNode.CreateNullable();
            if (leftNode.Nullable || rightNode.Nullable)
            {
                nullable = true;
            }
            else
                nullable = false;
        }
        public override void CreateFollowSet()
        {
            leftNode.CreateFollowSet();
            rightNode.CreateFollowSet();
        }

        public override ParseTreeNode Clone()
        {
            ParseTreeNode copy = new OrNode();
            copy.LeftNode = leftNode.Clone();
            copy.RightNode = rightNode.Clone();
            return copy;
        }

        public override string ToString()
        {
            return "Or Node";
        }

    }
}
