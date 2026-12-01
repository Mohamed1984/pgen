using System;
using System.Collections.Generic;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    public abstract class ParseTreePosition : ParseTreeNode, IComparable<ParseTreePosition>
    {

        protected ParseTreePosition()
        {
            nullable = false;
            position = positionCounter++;
            firstPos.Add(this);
            lastPos.Add(this);
        }
        private static int positionCounter = 0;

        protected int position;
        public int Pos
        {
            get
            {
                return position;
            }
        }
        public override string ToString()
        {
            return "Position Node:Position=" + position;
        }

        public int CompareTo(ParseTreePosition other)
        {
            if (position > other.position)
                return 1;
            else if (position < other.position)
                return -1;
            else
                return 0;
        }
    }
    public enum PositionType
    {
        NONE, NORMAL, ACCEPTING, MARK, MARKACCEPTING
    }
}
