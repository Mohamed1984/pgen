using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using ParserGenerator.SemanticAnalysisToolSet;

using Attribute = ParserGenerator.SemanticAnalysisToolSet.Attribute;

namespace ParserGenerator.SyntaxAnalysisToolSet
{

    public class Production : ProductionBase, IComparable<Production>
    {
        public Production(NonTerminalElement nt, bool isErrorProd)
            : base(nt)
        {
        }
        public void AddAttributeDependecy(AttributeDependecy attrdep)
        {
            foreach (AttributeDependecy ad in DependecyList)
            {
                if (ad.BaseAttr.TheAttribute == attrdep.BaseAttr.TheAttribute && ad.BaseAttr.NTOIndex == attrdep.BaseAttr.NTOIndex)
                    throw new ErrorException(ErrorCause.AttributeAlreadyhadItsDependeciesSpecified);
            }
            DependecyList.Add(attrdep);
        }

        private List<AttributeDependecy> dependecyList = new List<AttributeDependecy>();

        public List<AttributeDependecy> DependecyList
        {
            get { return dependecyList; }
        }

        //key-->index of nonterminal value-->list of occurences places
        public SortedList<int, List<int>> indexData = new SortedList<int, List<int>>();
        public int attrNum = 0;

        public EvalOperation[] GetEvalOperation(int prodAttrIndex, IList<NonTerminalElement> ntList, List<NTEvaluation> ntEvalList)
        {
            for (int i = 0; i < indexData.Keys.Count; i++)
            {
                //index in the nonterminal list
                int ntIndex = indexData.Keys[i];
                for (int j = 0; j < indexData.Values[i].Count; j++)
                {
                    //offset of nt in the production
                    int ntProdAttrOffset = indexData.Values[i][j];
                    int ntAttrNum = ntList[ntIndex].SynAttributeList.Count +
                        ntList[ntIndex].InhAttributeList.Count;
                    if (prodAttrIndex >= ntProdAttrOffset &&
                        prodAttrIndex < (ntProdAttrOffset + ntAttrNum))
                    {
                        //attribute nt and position was found
                        NonTerminalElement attrNT = ntList[ntIndex];
                        int ntOIndex = j;
                        int attrNTOffset = prodAttrIndex - ntProdAttrOffset;
                        AttributeType type = AttributeType.Inherited;
                        Attribute attr = attrNT.GetAttributeByIndex(attrNTOffset, out type);

                        if ((attrNT == NonTerminal && ntOIndex == 0 && type == AttributeType.Synthesized) ||
                            (attrNT != NonTerminal && type == AttributeType.Inherited) ||
                            (attrNT == NonTerminal && ntOIndex != 0 && type == AttributeType.Inherited))
                        {
                            AttributeDependecy foundAd = null;
                            foreach (AttributeDependecy ad in DependecyList)
                            {
                                if (ad.BaseAttr.TheAttribute == attr &&
                                    ad.BaseAttr.NT == attrNT &&
                                    ad.BaseAttr.NTOIndex == ntOIndex)
                                {
                                    foundAd = ad;
                                    break;
                                }
                            }
                            if (foundAd == null)
                            {
                                if (type == AttributeType.Synthesized)
                                    throw new Exception(
                                        "Attribute Dependecy haven't one of the production base nonterminal 's synthesized attributes");
                                else
                                    throw new Exception(
                                    "Attribute Dependecy haven't one of the production element nonterminal 's inherited attributes");
                            }

                            DirectEval dOp =
                                new DirectEval(foundAd);
                            EvalOperation[] evalOperations = null;

                            //if evaluation of element inherited attribute takes place
                            if (ntOIndex != 0 || (ntOIndex == 0 && attrNT != NonTerminal))
                            {
                                ElementEval eEval = new ElementEval(
                                    ntIndex, ntOIndex,
                                    ntEvalList[ntIndex].GetEvalFuncIndex(
                                    attr)
                                );
                                evalOperations = new EvalOperation[2];
                                evalOperations[1] = eEval;
                            }
                            else
                                evalOperations = new EvalOperation[1];
                            evalOperations[0] = dOp;

                            return evalOperations;
                        }
                        else if ((attrNT != NonTerminal || attrNT == NonTerminal && ntOIndex != 0)
                                && type == AttributeType.Synthesized)
                        {
                            EvalOperation[] ops = new EvalOperation[1];
                            ops[0] = new EvalNone();
                            return ops;
                        }
                        else if (attrNT == NonTerminal && ntOIndex == 0 && type == AttributeType.Inherited)
                        {
                            EvalOperation[] ops = new EvalOperation[1];
                            int findex = ntEvalList[ntIndex].GetEvalFuncIndex(
                                attr);
                            ops[0] = new NewEval(findex);
                            return ops;
                        }
                        else
                        {
                            throw new Exception("Impossible exception control shouldn't flow here");
                        }

                    }
                }
            }
            throw new Exception("GetEvalFuncIndex:Attribute Not Found in the production");
        }
        public ProdType prodType;
        /*public int GetTerminalOccurenceIndex(TerminalElement t)
        {
            int ret = -1;
            
            for (int i = 0; i < ProdElements.Count; i++)
            {
                if (ProdElements[i].Type == ELEMENT_TYPE.TERMINAL)
                {
                    TerminalElement ft = (TerminalElement)ProdElements[i];
                    if (ft == t)
                        ret++;
                }
            }
            Debug.Assert(ret == -1, "the NonTerminal is not found");
            return ret;
        }*/
        public int GetOccurenceIndex(int prodIndex)
        {
            Debug.Assert(prodIndex < ProdElements.Count, "element cannot be found in the production");

            int ret = -1;
            if (ProdElements[prodIndex] == NonTerminal)
                ret++;
            for (int i = 0; i <= prodIndex; i++)
            {
                if (ProdElements[i] == ProdElements[prodIndex])
                {
                    ret++;
                }
            }
            Debug.Assert(ret != -1, "the nonTerminal is not found in the production");
            return ret;
        }



        public int CompareTo(Production other)
        {
            //NonTerminalComparer ntComparer = new NonTerminalComparer();
            //TerminalComparer tComparer = new TerminalComparer();
            int ret = NonTerminal.CompareTo(other.NonTerminal);

            if (ret != 0)
                return ret;
            else
            {
                if (ProdElements.Count > other.ProdElements.Count)
                    return -1;
                else if (ProdElements.Count < other.ProdElements.Count)
                    return 1;
                else
                {
                    for (int i = 0; i < ProdElements.Count; i++)
                    {
                        ParseElementBase xpe = ProdElements[i];
                        ParseElementBase ype = other.ProdElements[i];
                        if (xpe.Type == ELEMENT_TYPE.NONTERMINAL && ype.Type == ELEMENT_TYPE.TERMINAL)
                            return 1;
                        else if (xpe.Type == ELEMENT_TYPE.TERMINAL && ype.Type == ELEMENT_TYPE.NONTERMINAL)
                            return -1;
                        else
                        {
                            if (xpe.Type == ELEMENT_TYPE.TERMINAL)
                            {
                                TerminalElement xterm = (TerminalElement)xpe;
                                TerminalElement yterm = (TerminalElement)ype;
                                ret = xterm.CompareTo(yterm);
                                if (ret != 0)
                                    return ret;
                            }
                            else
                            {

                                ret = ((NonTerminalElement)xpe).CompareTo((NonTerminalElement)ype);
                                if (ret != 0)
                                    return ret;
                            }
                        }

                    }
                }
            }
            return 0;
        }
    }



    //the numbers indicate priority
    //higher number-->higher priority
    public enum ProdType
    {
        Normal = 2, ErrorReduce = 0, ErrorPattern = 1
    }

}
