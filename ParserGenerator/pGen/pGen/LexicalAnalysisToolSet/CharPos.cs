using System.Collections.Generic;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    public class CharPos : ParseTreePosition
    {

        public CharPos(char c)
        {

            ch = c;
        }
        public override ParseTreeNode Clone()
        {
            CharPos pos = new CharPos(ch);

            return pos;
        }
        protected char ch;
        public char Ch
        {
            get
            {
                return ch;
            }
        }

        public override PositionType Type()
        {
            return PositionType.NORMAL;
        }
        public override string ToString()
        {
            return "Char Node:Position=" + position + " Char=" + ch;
        }
    }
}
