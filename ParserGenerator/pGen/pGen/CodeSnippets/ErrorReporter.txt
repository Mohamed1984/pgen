using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;

namespace Parser
{
    public class ErrorReporter
    {
        public void AddError(int lineNo, ERROR_TYPE type, string msg)
        {
            string err = "";
            err = "Line " + lineNo + ":";
            switch (type)
            {
                case ERROR_TYPE.LEXICAL:
                    err = err + "Lexical Error :";
                    break;
                case ERROR_TYPE.SYNTAX:
                    err = err + "Syntax Error :";
                    break;
            }
            err = err + msg;
            errList.Add(err);
        }
        public string[] GetErrorList()
        {
            return (string[])errList.ToArray(typeof(string));
        }
        public int ErrorCount
        {
            get
            {
                return errList.Count;
            }
        }

        private bool errorFlag = false;

        public bool ErrorFlag
        {
            get { return errorFlag; }
            set { errorFlag = value; }
        }
        private ArrayList errList = new ArrayList();
    }
    public enum ERROR_TYPE
    {
        LEXICAL, SYNTAX, SEMANTIC
    }
}
