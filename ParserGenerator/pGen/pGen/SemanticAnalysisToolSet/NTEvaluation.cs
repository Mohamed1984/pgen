using System.Collections.Generic;
using System.Linq;
using System.Text;
using ParserGenerator;
using ParserGenerator.SyntaxAnalysisToolSet;
using ParserUtilities;

namespace ParserGenerator.SemanticAnalysisToolSet
{

    public class NTEvaluation
    {
        public NTEvaluation()
        {
            attrOrder.Add(new List<Attribute>());
        }
        public void AddToOrder(Attribute attr, AttributeType type)
        {
            if (type == AttributeType.Inherited)
            {
                attrOrder.Add(new List<Attribute>());
            }
            attrOrder[attrOrder.Count - 1].Add(attr);
        }
        public int GetEvalFuncIndex(Attribute attr)
        {
            for (int i = 0; i < attrOrder.Count; i++)
            {
                for (int j = 0; j < attrOrder[i].Count; j++)
                {
                    if (attrOrder[i][j] == attr)
                        return i;
                }
            }
            throw new System.Exception("You requested nonexistant attribute 's eval Function");
        }
        public List<List<Attribute>> AttributeOrder
        {
            get
            {
                return attrOrder;
            }
        }
        public int GetEvalFuncsNum()
        {
            return attrOrder.Count;
        }
        protected List<List<Attribute>> attrOrder = new List<List<Attribute>>();
    }


    class NTAttrEvalVisitor : Visitor<Vertex>
    {
        public NTAttrEvalVisitor(NonTerminalElement nonTerminal)
        {
            nt = nonTerminal;
        }

        public NTEvaluation EvalResult
        {
            get
            {
                return result;
            }
        }
        protected NTEvaluation result = new NTEvaluation();
        protected NonTerminalElement nt;



        public void Visit(Vertex obj)
        {
            AttributeType type = AttributeType.Inherited;
            Attribute attr = nt.GetAttributeByIndex(obj.Number, out type);
            result.AddToOrder(attr, type);
        }

        public bool HasDone()
        {
            return false;
        }


    }


    public class AttributeDependecy
    {
        public AttributeInstance BaseAttr;
        public List<AttributeInstance> DependentAttrs = new List<AttributeInstance>();
        public string AssocCode = "";
        public override string ToString()
        {
            string retStr = "";
            if (BaseAttr.NTOIndex == 0)
                retStr = "(" + BaseAttr.NT + "." + BaseAttr.TheAttribute + "-->";
            else
                retStr = "(" + BaseAttr.NT + "." + BaseAttr.TheAttribute + "_" + BaseAttr.NTOIndex + "-->";

            foreach (AttributeInstance ai in DependentAttrs)
            {
                if (ai.NTOIndex > 0)
                    retStr = retStr + ", " + ai.NT + "_" + ai.NTOIndex + "." + ai.TheAttribute;
                else
                    retStr = retStr + ", " + ai.NT + "." + ai.TheAttribute;
            }
            retStr = retStr + ")";
            return retStr;
        }
    }

    public class Attribute
    {

        public Attribute(string name, string type)
        {
            attrName = name;
            attrType = type;
            //attrNonTerminal = nt;
        }

        public string Name
        {
            get { return attrName; }

        }

        public string Type
        {
            get { return attrType; }

        }
        /*public NonTerminalElement AttrNonTerminal
        {
            get { return attrNonTerminal; }
            set { attrNonTerminal = value; }
        }
        private NonTerminalElement attrNonTerminal = null;*/
        private string attrType = "";
        private string attrName = "";
        public override string ToString()
        {
            return attrName;
        }

    }


    public class AttributeInstance
    {
        //ntIndex between 0 and less than the number of ocurences of the nonterminal
        public AttributeInstance(NonTerminalElement nt, Attribute attr, int ntOccurenceIndex)
        {
            TheAttribute = attr;
            NTOIndex = ntOccurenceIndex;
            NT = nt;
        }
        public NonTerminalElement NT;
        public Attribute TheAttribute = null;
        public int NTOIndex = 0;
        //index of this attribute in the production
        public int attrProdIndex = 0;
    }

    public enum AttributeType
    {
        Synthesized, Inherited
    };



}
