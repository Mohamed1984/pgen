using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Parser
{
    public class CodeEmitter
    {

        public CodeEmitter(SymbolTable symbolTable)
        {
            symTable = symbolTable;
        }
        public void Input(string varName)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Input;
            Variable v = symTable.LookUp(varName);
            i.op1 = v;
            insts.Add(i);
        }
        public void Output(string varName)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Output;
            Variable v = symTable.LookUp(varName);
            i.op1 = v;
            insts.Add(i);
        }
        public void Copy(string dest, string src)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Copy;
            Variable vDest = symTable.LookUp(dest);
            Variable vSrc = symTable.LookUp(src);
            i.op1 = vSrc;
            i.result = vDest;
            insts.Add(i);
        }
        public string Add(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Add;
            NumberVar va = (NumberVar)symTable.LookUp(a);
            NumberVar vb = (NumberVar)symTable.LookUp(b);
            NumberVar vr = new NumberVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public string Minus(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Sub;
            NumberVar va = (NumberVar)symTable.LookUp(a);
            NumberVar vb = (NumberVar)symTable.LookUp(b);
            NumberVar vr = new NumberVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public string Mul(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Mul;
            NumberVar va = (NumberVar)symTable.LookUp(a);
            NumberVar vb = (NumberVar)symTable.LookUp(b);
            NumberVar vr = new NumberVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public string Div(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Div;
            NumberVar va = (NumberVar)symTable.LookUp(a);
            NumberVar vb = (NumberVar)symTable.LookUp(b);
            NumberVar vr = new NumberVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }


        public void IfNotGoto(string boolean)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.IfNotGoto;
            BooleanVar bVar = (BooleanVar)symTable.LookUp(boolean);
            int jumpAddress = 0;
            AddressVar jumpVar = new AddressVar();
            jumpVar.address = jumpAddress;
            i.op1 = bVar;
            i.result = jumpVar;
            insts.Add(i);
        }
        public void Goto()
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Goto;

            int jumpAddress = 0;
            AddressVar jumpVar = new AddressVar();
            jumpVar.address = jumpAddress;

            i.result = jumpVar;
            insts.Add(i);
        }
        public void Goto(int address)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Goto;
            AddressVar jumpVar = new AddressVar();
            jumpVar.address = address;
            i.result = jumpVar;
            insts.Add(i);
        }
        public void IfNotGotoSetAddress(int branchIndex, int address)
        {

            Instruction i = insts[branchIndex];
            Debug.Assert(i.instrType == InstrType.IfNotGoto);
            AddressVar addressVar = (AddressVar)i.result;
            addressVar.address = address;
        }
        public void GotoSetAddress(int branchIndex, int address)
        {

            Instruction i = insts[branchIndex];
            Debug.Assert(i.instrType == InstrType.Goto);
            AddressVar addressVar = (AddressVar)i.result;
            addressVar.address = address;
        }
        public string And(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.And;
            BooleanVar va = (BooleanVar)symTable.LookUp(a);
            BooleanVar vb = (BooleanVar)symTable.LookUp(b);
            BooleanVar vr = new BooleanVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public string Or(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Or;
            BooleanVar va = (BooleanVar)symTable.LookUp(a);
            BooleanVar vb = (BooleanVar)symTable.LookUp(b);
            BooleanVar vr = new BooleanVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public string Not(string a)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Not;
            Variable va = symTable.LookUp(a);
            BooleanVar vr = new BooleanVar();
            string rName = newTemp();
            i.op1 = va;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public string Equal(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Equal;
            NumberVar va = (NumberVar)symTable.LookUp(a);
            NumberVar vb = (NumberVar)symTable.LookUp(b);
            BooleanVar vr = new BooleanVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public string More(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.More;
            NumberVar va = (NumberVar)symTable.LookUp(a);
            NumberVar vb = (NumberVar)symTable.LookUp(b);
            BooleanVar vr = new BooleanVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public string Less(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Less;
            NumberVar va = (NumberVar)symTable.LookUp(a);
            NumberVar vb = (NumberVar)symTable.LookUp(b);
            BooleanVar vr = new BooleanVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public string NotEqual(string a, string b)
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.NotEqual;
            NumberVar va = (NumberVar)symTable.LookUp(a);
            NumberVar vb = (NumberVar)symTable.LookUp(b);
            BooleanVar vr = new BooleanVar();
            string rName = newTemp();
            i.op1 = va;
            i.op2 = vb;
            i.result = vr;
            symTable.Add(rName, vr);
            insts.Add(i);
            return rName;
        }
        public void Nop()
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Nop;
            insts.Add(i);
        }
        public void Halt()
        {
            Instruction i = new Instruction();
            i.instrType = InstrType.Halt;
            insts.Add(i);
        }
        public int GetAddress()
        {
            return insts.Count;
        }
        private string newTemp()
        {
            return "_t" + tempCounter++;
        }
        public List<Instruction> Instructions
        {
            get
            {
                return insts;
            }
        }
        int tempCounter = 0;
        SymbolTable symTable;
        List<Variable> evalStack = new List<Variable>();
        List<Instruction> insts = new List<Instruction>();
    }
    abstract public class Variable
    {
        public VarType varType;
    }
    public class StringVar : Variable
    {
        public StringVar()
        {
            varType = VarType.String;
            initialValue = "";
        }
        public string initialValue;
    }
    public class NumberVar : Variable
    {
        public NumberVar()
        {
            varType = VarType.Number;

        }
        public float initialValue;
    }
    public class BooleanVar : Variable
    {
        public BooleanVar()
        {
            varType = VarType.Boolean;
        }
        public bool value;
    }
    public class AddressVar : Variable
    {
        public AddressVar()
        {
            varType = VarType.Address;
        }
        public int address;
    }
    public enum VarType
    {
        String, Number, Boolean, Address
    }
    public class Instruction
    {
        public InstrType instrType;
        public Variable op1;
        public Variable op2;
        public Variable result;
    }
    public enum InstrType
    {
        Add, Sub, Mul, Div, Or, And, Not, More, Less, Equal, NotEqual, Copy, Goto, Input, Output,
        IfGoto, IfNotGoto, Nop, Halt
    }
}
