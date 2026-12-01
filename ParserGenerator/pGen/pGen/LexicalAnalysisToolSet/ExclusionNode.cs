using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    class ExclusionNode : OrNode
    {
        

        public override ParseTreeNode Clone()
        {
            ExclusionNode copy = new ExclusionNode();
            if(copy.LeftNode!=null)
                copy.LeftNode = leftNode.Clone();
            if(copy.RightNode!=null)
                copy.RightNode = rightNode.Clone();
            copy.ExcludedChars = ExcludedChars;
            return copy;
        }

        public override void Construct(Parser.Environment env)
        {
            var usedChars = env.referencedChars;
            var excluded = ExcludedChars;
            var otherChar = Parser.Environment.OtherChar;

            var orChars = new SortedSet<char>();

            foreach (var ch in usedChars)
                orChars.Add(ch);

            orChars.ExceptWith(excluded);
            orChars.Add(otherChar);

            //now form the Or tree !
            Queue<ParseTreeNode> q = new Queue<ParseTreeNode>();
            foreach (var ch in orChars)
            {
                var pos = new CharPos(ch);
                q.Enqueue(pos);
            }

            while (q.Count > 1)
            {
                var elem1 = q.Dequeue();
                var elem2 = q.Dequeue();
                var newOr = new OrNode();
                newOr.LeftNode = elem1;
                newOr.RightNode = elem2;
                q.Enqueue(newOr);
            }

            if (orChars.Count == 1)
            {
                //in this special case we can't form an or node with a single character!
                //instead repeat this single character (which should be the other char!)
                var pos=q.Dequeue();
                System.Diagnostics.Debug.Assert(orChars.Contains(otherChar),"The only character possible here is the other character!");
                this.LeftNode = pos;
                this.RightNode = pos;

            }
            else
            {
                var or = q.Dequeue();
                this.LeftNode = or.LeftNode;
                this.RightNode = or.RightNode;
            }
            base.Construct(env);
        }
        public override string ToString()
        {
            return "Exclusion Node";
        }

        public SortedSet<char> ExcludedChars { set; get; }
    }
}
