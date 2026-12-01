using System.Collections.Generic;
using System.Collections;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    //this class represents the epslon node
    public class ParseTreeNode
    {
        public ParseTreeNode()
        {
            firstPos = new ParseTreePositionSet();
            lastPos = new ParseTreePositionSet();
            followPos = new ParseTreePositionSet();
            leftNode = null;
            rightNode = null;
        }
        public virtual void CreateFirstSet()
        {
        }
        public virtual void CreateLastSet()
        {
        }
        public virtual void CreateFollowSet()
        {
        }
        public virtual void CreateNullable()
        {
        }

        
        //this method is called to do stuff needed before calling CreateFirstSet, Create...
        public virtual void Construct(Parser.Environment env)
        {
            if (LeftNode != null)
                LeftNode.Construct(env);
            if (RightNode != null)
                RightNode.Construct(env);
        }


        public virtual ParseTreeNode Clone()
        {
            ParseTreeNode copy = new ParseTreeNode();
            return copy;
        }

        public ParseTreePositionSet FirstSet
        {
            get
            {
                return firstPos;
            }
        }
        public ParseTreePositionSet LastSet
        {
            get
            {
                return lastPos;
            }
        }
        public ParseTreePositionSet FollowSet
        {
            get
            {
                return followPos;
            }
        }
        public bool Nullable
        {
            get
            {
                return nullable;
            }
        }

        public ParseTreeNode LeftNode
        {
            get
            {
                return leftNode;
            }
            set
            {
                leftNode = value;
            }
        }
        public ParseTreeNode RightNode
        {
            get
            {
                return rightNode;
            }
            set
            {
                rightNode = value;
            }
        }
        public virtual PositionType Type()
        {
            return PositionType.NONE;
        }

        public override string ToString()
        {
            return "Nothing Node";
        }

        public string[] printMe()
        {
            ArrayList ret = new ArrayList();

            string line = "" + ToString() + "First Set:=" + firstPos + "Last Set:=" + lastPos + "Follow Set:=" + followPos;
            int width = line.Length;

            ret.Add(line);
            for (int i = 0; i < 4; i++)
            {
                line = "|";
                line = line.PadRight(width);
                ret.Add(line);
            }
            if (LeftNode == null)
            {
                line = "|-------null";
                line = line.PadRight(width);
                ret.Add(line);
            }
            else
            {
                string[] lines = LeftNode.printMe();
                line = "|-------" + lines[0];
                ret.Add(line);
                for (int m = 1; m < lines.Length; m++)
                {
                    line = "|       " + lines[m];
                    ret.Add(line);
                }
            }
            for (int i = 0; i < 3; i++)
            {
                line = "|";
                line = line.PadRight(width);
                ret.Add(line);
            }
            if (rightNode == null)
            {
                line = "|-------null";
                line = line.PadRight(width);
                ret.Add(line);
            }
            else
            {
                string[] lines = RightNode.printMe();
                line = "|-------" + lines[0];
                ret.Add(line);
                for (int m = 1; m < lines.Length; m++)
                {
                    line = "        " + lines[m];
                    ret.Add(line);
                }
            }
            for (int i = 0; i < 3; i++)
            {
                line = " ";
                line = line.PadRight(width);
                ret.Add(line);
            }
            string[] r = (string[])ret.ToArray(typeof(string));
            return r;
        }
        protected ParseTreePositionSet firstPos;
        protected ParseTreePositionSet lastPos;
        protected ParseTreePositionSet followPos;
        protected bool nullable = true;


        protected ParseTreeNode leftNode;
        protected ParseTreeNode rightNode;



    }
}
