using System.Collections.Generic;
using System.Linq;
using System.Text;
using ParserGenerator;

namespace ParserGenerator.SyntaxAnalysisToolSet
{


    public abstract class Action
    {
        public abstract ACTION_TYPE ActionType
        {
            get;
        }
    }
    public class ShiftAction : Action
    {
        public ShiftAction(int sstate)
        {
            ShiftState = sstate;
        }
        public override ACTION_TYPE ActionType
        {
            get
            {
                return ACTION_TYPE.Shift;
            }
        }

        public int ShiftState;
    }
    public abstract class GeneralReduceAction : Action
    {
        public Production Production;
    }
    public class ReduceAction : GeneralReduceAction
    {
        public ReduceAction(Production p)
        {
            Production = p;
        }
        public override ACTION_TYPE ActionType
        {
            get
            {
                return ACTION_TYPE.Reduce;
            }
        }
    }
    public class AcceptAction : GeneralReduceAction
    {
        public override ACTION_TYPE ActionType
        {
            get { return ACTION_TYPE.Accept; }
        }
    }
    public class ErrorReduceAction : ReduceAction
    {
        public ErrorReduceAction(Production p)
            : base(p)
        {

        }
        public override ACTION_TYPE ActionType
        {
            get { return ACTION_TYPE.ErrorReduce; }
        }
    }
    public class ErrorPatternReduceAction : ReduceAction
    {
        public ErrorPatternReduceAction(Production p)
            : base(p)
        {

        }
        public override ACTION_TYPE ActionType
        {
            get { return ACTION_TYPE.ErrorPatternReduce; }
        }
    }

    public enum ACTION_TYPE
    {
        Shift, Reduce, Accept, ErrorReduce, ErrorPatternReduce
    };

}
