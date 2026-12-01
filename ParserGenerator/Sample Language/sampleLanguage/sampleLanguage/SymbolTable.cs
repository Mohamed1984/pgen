using System.Collections.Generic;
using System.Collections;
using System.Text;

namespace Parser
{
    public class SymbolTable
    {
        public void Add(string key, Variable value)
        {
            symTable[key] = value;
        }
        public Variable LookUp(string key)
        {
            if (symTable.ContainsKey(key))
                return symTable[key];
            return null;
        }
        public IEnumerable<Variable> GetSymbols()
        {
            return symTable.Values;
        }
        public string FindKeyOfVar(Variable var)
        {
            for (int i = 0; i < symTable.Values.Count; i++)
            {
                Variable v = symTable.Values[i];
                if (v == var)
                    return symTable.Keys[i];
            }
            return "";
        }
        protected SortedList<string, Variable> symTable = new SortedList<string, Variable>(128);
    }
}
