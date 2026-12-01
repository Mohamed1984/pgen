using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ParserGenerator.SemanticAnalysisToolSet;

using Attribute = ParserGenerator.SemanticAnalysisToolSet.Attribute;

namespace ParserGenerator.SyntaxAnalysisToolSet
{
    public class NonTerminalElement : ParseElementBase, IComparable<NonTerminalElement>
    {

        public NonTerminalElement(string nName)
        {
            Name = nName;
            id = idCounter++;
        }
        //0-->new attribute added 
        //1-->attribute already exists
        //2-->attribute with the same name but different type exists

        public Attribute AddAttribute(string name, string type)
        {
            Attribute attr = null;
            if (AttributeList.ContainsKey(name))
            {
                attr = AttributeList[name];
                if (type != null)
                {
                    if (attr.Type.Equals(type) == false)
                    {
                        throw new ErrorException(ErrorCause.AttributeWithSameNameButDifferentTypeExists);
                    }
                }
                return attr;
            }
            attr = new Attribute(name, type);
            AttributeList.Add(name, attr);
            return attr;
        }
        public Attribute AddSynAttribute(string name, string type)
        {

            Attribute attr = AddAttribute(name, type);
            if (InhAttributeList.ContainsKey(name))
                throw new ErrorException(ErrorCause.InheritedAttributeIsUsedAsSynthesizedAttribute);
            if (!SynAttributeList.ContainsKey(name))
                SynAttributeList.Add(name, attr);
            return attr;
        }
        public Attribute AddInhAttribute(string name, string type)
        {

            Attribute attr = AddAttribute(name, type);
            if (SynAttributeList.ContainsKey(name))
                throw new ErrorException(ErrorCause.SynthesizedAttributeIsUsedAsInheritedAttribute);
            if (!InhAttributeList.ContainsKey(name))
                InhAttributeList.Add(name, attr);
            return attr;
        }
        public Attribute GetAttributeByIndex(int index, out AttributeType type)
        {
            if (index < synAttributeList.Count)
            {
                type = AttributeType.Synthesized;
                return synAttributeList.Values[index];
            }
            else if ((index - synAttributeList.Count) < inhAttributeList.Count)
            {
                type = AttributeType.Inherited;
                return inhAttributeList.Values[index - synAttributeList.Count];
            }
            throw new Exception("Attribute Not Found In this Nonterminal");
        }



        //searches for previously defined attribute and gets its type

        //public string Name;
        private SortedList<string, Attribute> attributeList = new SortedList<string, Attribute>();

        public SortedList<string, Attribute> AttributeList
        {
            get { return attributeList; }
        }

        private SortedList<string, Attribute> synAttributeList = new SortedList<string, Attribute>();

        public SortedList<string, Attribute> SynAttributeList
        {
            get { return synAttributeList; }
        }
        public int GetProductionIndex(Production p)
        {
            for (int i = 0; i < ProductionList.Count; i++)
            {
                if (ProductionList[i] == p)
                    return i;
            }
            throw new ErrorException(ErrorCause.NonTerminalHasntThisProduction);
        }
        private SortedList<string, Attribute> inhAttributeList = new SortedList<string, Attribute>();

        public SortedList<string, Attribute> InhAttributeList
        {
            get { return inhAttributeList; }
        }
        //index into the NonTerminal
        public int GetAttributeIndex(Attribute attr)
        {
            if (synAttributeList.ContainsKey(attr.Name))
                return synAttributeList.IndexOfKey(attr.Name);

            if (inhAttributeList.ContainsKey(attr.Name))
                return inhAttributeList.IndexOfKey(attr.Name) + synAttributeList.Count;
            throw new ErrorException(ErrorCause.AttributeNotDefinedForThatNonTerminal);
        }



        public List<Production> ProductionList = new List<Production>();

        public override ELEMENT_TYPE Type
        {
            get
            {
                return ELEMENT_TYPE.NONTERMINAL;

            }
        }
        /*public List<ProductionBase> GetAllProductions()
        {
            List<ProductionBase> all = new List<ProductionBase>();
            all.AddRange(ProductionList);
            all.AddRange(ErrorProductionList);
            return all;
        }*/
        public override string ToString()
        {
            return "" + Name.ToUpper();
        }



        public int CompareTo(NonTerminalElement other)
        {
            return id.CompareTo(other.id);
        }


        private int id;

        private static int idCounter = 0;


		public string ntTypeName()
		{
			return "N_" + Name;
		}
		public string ntEnumName()
		{
			return "NT_" + Name;
		}
	}

}
