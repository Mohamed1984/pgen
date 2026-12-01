using System.Collections.Generic;
using System.Linq;
using System.Text;
using ParserUtilities;
using ParserGenerator.SyntaxAnalysisToolSet;

namespace ParserGenerator.SemanticAnalysisToolSet
{
    public class ProductionEval
    {
        public ProductionEval(int noOfEvalFuncs)
        {
            /*NonTerminal = nt;
            pIndex = prodIndex;*/
            operationList = new List<List<EvalOperation>>();
            for (int i = 0; i < noOfEvalFuncs; i++)
                operationList.Add(new List<EvalOperation>());

            curEvalFunc = 0;
        }
        public void AddEvalOperation(DirectEval de)
        {
            operationList[curEvalFunc].Add(de);
        }
        public void AddEvalOperation(ElementEval ee)
        {
            operationList[curEvalFunc].Add(ee);
        }
        public void SetNewEvalFunc(NewEval ne)
        {
            curEvalFunc = ne.NewEvalIndex;
        }
        /*protected NonTerminalElement NonTerminal;
        protected int pIndex=0;*/
        protected List<List<EvalOperation>> operationList;
        protected int curEvalFunc = 0;
        public List<List<EvalOperation>> Operations
        {
            get
            {
                return operationList;
            }
        }
    }


    class ProdAttrEvalVisitor : Visitor<Vertex>
    {
        public ProdAttrEvalVisitor(Production production,
            List<NTEvaluation> ntEvaluationList,
            IList<NonTerminalElement> nonterminalList, int noOfEvaluationFunctions)
        {
            prod = production;
            ntEvalList = ntEvaluationList;
            ntList = nonterminalList;
            pEval = new ProductionEval(noOfEvaluationFunctions);
        }

        protected Production prod;
        protected List<NTEvaluation> ntEvalList;
        protected ProductionEval pEval;
        protected IList<NonTerminalElement> ntList;


        public ProductionEval ResultProdEval
        {
            get
            {
                return pEval;
            }
        }

        public void Visit(Vertex obj)
        {
            EvalOperation[] eOps = prod.GetEvalOperation(obj.Number, ntList, ntEvalList);
            foreach (EvalOperation eOp in eOps)
            {
                switch (eOp.Type)
                {
                    case EvalOpType.DirectEval:
                        pEval.AddEvalOperation((DirectEval)eOp);
                        break;
                    case EvalOpType.ElementEval:
                        pEval.AddEvalOperation((ElementEval)eOp);
                        break;
                    case EvalOpType.NewEval:
                        NewEval ne = (NewEval)eOp;
                        pEval.SetNewEvalFunc(ne);
                        break;
                    case EvalOpType.None:
                        break;
                }
            }
        }

        public bool HasDone()
        {
            return false;
        }


    }
}
