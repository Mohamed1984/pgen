using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ParserGenerator.SemanticAnalysisToolSet
{
    public abstract class EvalOperation
    {
        abstract public EvalOpType Type
        {
            get;
        }
    }
    public enum EvalOpType
    {
        DirectEval, ElementEval, None, NewEval
    }


    public class DirectEval : EvalOperation
    {
        public DirectEval(AttributeDependecy ad)
        {
            attrDep = ad;
        }
        public override EvalOpType Type
        {
            get
            {
                return EvalOpType.DirectEval;
            }
        }
        protected AttributeDependecy attrDep;
        public AttributeDependecy Dependecy
        {
            get
            {
                return attrDep;
            }
        }
    }
    public class ElementEval : EvalOperation
    {
        public ElementEval(int ntIndex, int ntOcIndex, int evaluationOrder)
        {
            nTIndex = ntIndex;
            evalOrder = evaluationOrder;
            ntOIndex = ntOcIndex;
        }
        public override EvalOpType Type
        {
            get
            {
                return EvalOpType.ElementEval;
            }
        }
        private int nTIndex;
        private int ntOIndex;

        public int NTIndex
        {
            get { return nTIndex; }
        }
        public int NTOIndex
        {
            get { return ntOIndex; }
        }
        private int evalOrder;

        public int EvalOrder
        {
            get { return evalOrder; }
        }
    }

    public class EvalNone : EvalOperation
    {
        public override EvalOpType Type
        {
            get
            {
                return EvalOpType.None;
            }
        }
    }

    public class NewEval : EvalOperation
    {
        public NewEval(int newEvalFuncIndex)
        {
            newEvalIndex = newEvalFuncIndex;
        }
        public override EvalOpType Type
        {
            get
            {
                return EvalOpType.NewEval;
            }
        }
        private int newEvalIndex;

        public int NewEvalIndex
        {
            get { return newEvalIndex; }
        }
    }
}
