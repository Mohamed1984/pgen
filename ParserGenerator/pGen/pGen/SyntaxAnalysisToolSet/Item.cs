using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ParserGenerator;

namespace ParserGenerator.SyntaxAnalysisToolSet
{
    public class Item : IComparable<Item>
    {
        public Item(Production prod, ushort dotPos, TerminalElement f, ProdType itemProductionType)
        {
            production = prod;
            dotPosition = dotPos;
            followTerminal = f;
            itemType = itemProductionType;
        }
        private Production production;
        private ushort dotPosition;
        private TerminalElement followTerminal;

        private ProdType itemType;

        internal TerminalElement FollowTerminal
        {
            get { return followTerminal; }
        }

        public Production ItemProduction
        {
            get { return production; }
        }


        internal ushort DotPosition
        {
            get { return dotPosition; }
        }

        internal ProdType ItemProdType
        {
            set
            {
                itemType = value;
            }
            get
            {
                return itemType;
            }
        }
        /*public int CompareTo(object obj)
        {
            if (obj.GetType() != typeof(Item))
                return -1;
            else
            {
                return new ItemComparer().Compare(this, (Item)obj);
            }
        }*/

        public override string ToString()
        {
            string str = "(" + ItemProduction.NonTerminal + "=";
            for (int i = 0; i < ItemProduction.ProdElements.Count; i++)
            {
                if (i == DotPosition)
                    str += ".";
                str += ItemProduction.ProdElements[i];
            }
            str += "," + followTerminal + ")";
            return str;
        }

        public int CompareTo(Item other)
        {
            //ProductionComparer pComparer = new ProductionComparer();
            int ret = ItemProduction.CompareTo(other.ItemProduction);
            if (ret != 0)
                return ret;

            if (DotPosition > other.DotPosition)
                return 1;
            else if (DotPosition < other.DotPosition)
                return -1;

            ret = FollowTerminal.CompareTo(other.FollowTerminal);
            if (ret != 0)
                return ret;

            ret = ItemProdType.CompareTo(other.ItemProdType);

            return ret;
        }
    }
}
