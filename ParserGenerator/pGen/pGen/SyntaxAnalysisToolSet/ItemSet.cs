using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ParserGenerator.Evaluation;
using ParserGenerator;

namespace ParserGenerator.SyntaxAnalysisToolSet
{
    public class ItemSet : ICloneable, IComparable<ItemSet>
    {
        public SortedList<Item, byte> items = new SortedList<Item, byte>();
        public ItemSet Closure()
        {
            ItemSet newSet = (ItemSet)this.Clone();
            while (true)
            {
                bool change = false;

                for (int i = 0; i < newSet.items.Count; i++)
                {
                    Item item = newSet.items.Keys[i];
                    ////don't expand error patterns
                    //if (item.ItemProduction.prodType == ProdType.ErrorPattern)
                    //    continue;

                    if (item.DotPosition < item.ItemProduction.ProdElements.Count)
                    {
                        ParseElementBase pe = item.ItemProduction.ProdElements[item.DotPosition];
                        if (pe.Type == ELEMENT_TYPE.NONTERMINAL)
                        {
                            List<TerminalElement> followTerms = Evaluator.First(item.ItemProduction, (ushort)(item.DotPosition + 1), item.FollowTerminal);
                            for (int j = 0; j < followTerms.Count; j++)
                            {
                                TerminalElement followTerm = followTerms[j];
                                NonTerminalElement newNT = (NonTerminalElement)pe;
                                //List<Production> newProdList = newNT.GetAllProductions();
                                Item newItem = null;
                                foreach (Production prod in newNT.ProductionList)
                                {
                                    if (prod.prodType == ProdType.ErrorPattern)
                                        newItem = new Item(prod, 0, followTerm, ProdType.ErrorPattern);
                                    else
                                        newItem = new Item(prod, 0, followTerm, item.ItemProdType);

                                    //int oldItemIndex = newSet.items.IndexOfKey(newItem);
                                    //Item oldItem = null;
                                    //if (oldItemIndex > -1)
                                    //{
                                    //    oldItem = newSet.items.Keys[oldItemIndex];
                                    //}
                                    //newItem = new Item(prod, 0, followTerm);
                                    if (newSet.items.ContainsKey(newItem) == false)//oldItemIndex < 0 || (oldItemIndex >= 0 && oldItem.ItemProdType == ProdType.ErrorPattern && newItem.ItemProdType!=ProdType.ErrorPattern))
                                    {
                                        newSet.items[newItem] = 0;
                                        change = true;
                                    }
                                }
                            }
                        }
                    }

                }
                if (change == false)
                    break;
            }
            return newSet;
        }
        public ItemSet Goto(ParseElementBase element)
        {
            ItemSet newSet = new ItemSet();
            for (int i = 0; i < items.Count; i++)
            {
                Item item = (Item)items.Keys[i];
                if (item.DotPosition < item.ItemProduction.ProdElements.Count)
                {
                    ParseElementBase curElem = item.ItemProduction.ProdElements[item.DotPosition];
                    if (curElem == element)
                    {
                        Item newItem = new Item(item.ItemProduction, (ushort)(item.DotPosition + 1), item.FollowTerminal, item.ItemProdType);
                        newSet.items[newItem] = 0;
                    }
                }
            }
            return newSet;
        }
        public object Clone()
        {
            ItemSet ret = new ItemSet();
            foreach (Item i in items.Keys)
            {
                ret.items.Add(i, 0);
            }
            return ret;
        }
        public override bool Equals(object obj)
        {
            if (obj.GetType() != typeof(ItemSet))
                return false;
            ItemSet other = (ItemSet)obj;
            if (items.Count != other.items.Count)
                return false;
            //ItemComparer comparer = new ItemComparer();
            for (int i = 0; i < items.Keys.Count; i++)
            {
                if (items.Keys[i].CompareTo(other.items.Keys[i]) != 0)
                    return false;
            }
            return true;
        }



        public int CompareTo(ItemSet other)
        {
            //ItemComparer comparer = new ItemComparer();
            if (items.Count > other.items.Count)
                return 1;
            else if (items.Count < other.items.Count)
                return -1;
            else
            {
                for (int i = 0; i < items.Count; i++)
                {
                    int result = items.Keys[i].CompareTo(other.items.Keys[i]);
                    if (result != 0)
                        return result;
                }
            }
            return 0;
        }
    }
}