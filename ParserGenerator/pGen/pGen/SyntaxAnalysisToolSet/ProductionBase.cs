using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ParserGenerator.SyntaxAnalysisToolSet
{
    public class ProductionBase
    {
        public ProductionBase(NonTerminalElement nt)
        {
            Order = orderCounter++;
            NonTerminal = nt;
        }

        public NonTerminalElement NonTerminal { set; get; }
        public List<ParseElementBase> ProdElements = new List<ParseElementBase>();
        public string AssocCode = "";
        public int Order = 0;

        private static int orderCounter = 0;
        /*public int GetPrecGroup()
        {
            for (int i = ProdElements.Count - 1; i >= 0; i--)
            {
                if (ProdElements[i].Type == ELEMENT_TYPE.TERMINAL)
                {
                    TerminalElement t = (TerminalElement)ProdElements[i];
                    if(t.precGroupId>0)
                        return t.precGroupId;
                }
            }

            return 0;
        }*/
        public int GetPrecIndex()
        {
            for (int i = ProdElements.Count - 1; i >= 0; i--)
            {
                if (ProdElements[i].Type == ELEMENT_TYPE.TERMINAL)
                {
                    TerminalElement t = (TerminalElement)ProdElements[i];
                    if (t.precIndex > 0)
                        return t.precIndex;
                }
            }
            return 0;
        }

        public ASSOCIATIVITY GetAssociativity()
        {
            for (int i = ProdElements.Count - 1; i >= 0; i--)
            {
                if (ProdElements[i].Type == ELEMENT_TYPE.TERMINAL)
                {
                    TerminalElement t = (TerminalElement)ProdElements[i];
                    if (t.assoc != ASSOCIATIVITY.NONE)
                        return t.assoc;
                }
            }
            return ASSOCIATIVITY.NONE;
        }
        public override string ToString()
        {
            string str = "(" + NonTerminal + " = ";
            if (ProdElements.Count > 0)
                str = str + ProdElements[0];
            for (int i = 1; i < ProdElements.Count; i++)
            {
                str = str + ", " + ProdElements[i];
            }
            str = str + " )";
            return str;
        }

        //theline number at which it was defined
        public int LineNo { set; get; }
    }

}
