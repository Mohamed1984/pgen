using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Parser
{
    public class Environment:EnvironmentBase
    {
        public Environment()
        {
            symTable = new SymbolTable();
            emitter = new CodeEmitter(symTable);
            ErrReporter = new ErrorReporter();
        }
        public override bool ErrorFlag
        {
            set;
            get;
        }

        public string NewNumVarName()
        {
            varCounter++;

            return "v" + varCounter;
        }

        private int varCounter = 0;
        public CodeEmitter emitter;
        public SymbolTable symTable;
        public ErrorReporter ErrReporter;
    }
}
