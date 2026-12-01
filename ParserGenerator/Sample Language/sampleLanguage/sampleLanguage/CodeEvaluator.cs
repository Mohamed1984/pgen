using System.Collections.Generic;
using System.Text;

namespace Parser
{
    class CodeEvaluator
    {
        public CodeEvaluator(List<Instruction> iList, SymbolTable sym)
        {
            instList = iList;
            symTable = sym;
        }
        public void Evaluate()
        {
            int ip = 0;
            NumberVar num1, num2, numr;
            BooleanVar b1, b2, br;
            AddressVar a1, a2, ar;
            StringVar s1, s2, sr;
            string input = "";
            while (true)
            {
                Instruction inst = instList[ip];
                switch (inst.instrType)
                {
                    case InstrType.Copy:
                        switch (inst.op1.varType)
                        {
                            case VarType.Address:
                                a1 = (AddressVar)inst.op1;
                                ar = (AddressVar)inst.result;
                                ar.address = a1.address;
                                break;
                            case VarType.Boolean:
                                b1 = (BooleanVar)inst.op1;
                                br = (BooleanVar)inst.result;
                                br.value = b1.value;
                                break;
                            case VarType.Number:
                                num1 = (NumberVar)inst.op1;
                                numr = (NumberVar)inst.result;
                                numr.initialValue = num1.initialValue;
                                break;
                            case VarType.String:
                                s1 = (StringVar)inst.op1;
                                sr = (StringVar)inst.result;
                                sr.initialValue = s1.initialValue;
                                break;
                        }
                        ip++;
                        break;
                    case InstrType.Add:
                        num1 = (NumberVar)inst.op1;
                        num2 = (NumberVar)inst.op2;
                        numr = (NumberVar)inst.result;
                        numr.initialValue = num1.initialValue + num2.initialValue;
                        ip++;
                        break;
                    case InstrType.Sub:
                        num1 = (NumberVar)inst.op1;
                        num2 = (NumberVar)inst.op2;
                        numr = (NumberVar)inst.result;
                        numr.initialValue = num1.initialValue - num2.initialValue;
                        ip++;
                        break;
                    case InstrType.Mul:
                        num1 = (NumberVar)inst.op1;
                        num2 = (NumberVar)inst.op2;
                        numr = (NumberVar)inst.result;
                        numr.initialValue = num1.initialValue * num2.initialValue;
                        ip++;
                        break;
                    case InstrType.Div:
                        num1 = (NumberVar)inst.op1;
                        num2 = (NumberVar)inst.op2;
                        numr = (NumberVar)inst.result;
                        numr.initialValue = num1.initialValue / num2.initialValue;
                        ip++;
                        break;
                    case InstrType.And:
                        b1 = (BooleanVar)inst.op1;
                        b2 = (BooleanVar)inst.op2;
                        br = (BooleanVar)inst.result;
                        br.value = b1.value && b2.value;
                        ip++;
                        break;
                    case InstrType.Or:
                        b1 = (BooleanVar)inst.op1;
                        b2 = (BooleanVar)inst.op2;
                        br = (BooleanVar)inst.result;
                        br.value = b1.value || b2.value;
                        ip++;
                        break;
                    case InstrType.Not:
                        b1 = (BooleanVar)inst.op1;

                        br = (BooleanVar)inst.result;
                        br.value = !b1.value;
                        ip++;
                        break;
                    case InstrType.NotEqual:
                        num1 = (NumberVar)inst.op1;
                        num2 = (NumberVar)inst.op2;
                        br = (BooleanVar)inst.result;
                        br.value = num1.initialValue != num2.initialValue;
                        ip++;
                        break;
                    case InstrType.Less:
                        num1 = (NumberVar)inst.op1;
                        num2 = (NumberVar)inst.op2;
                        br = (BooleanVar)inst.result;
                        br.value = num1.initialValue < num2.initialValue;
                        ip++;
                        break;
                    case InstrType.More:
                        num1 = (NumberVar)inst.op1;
                        num2 = (NumberVar)inst.op2;
                        br = (BooleanVar)inst.result;
                        br.value = num1.initialValue > num2.initialValue;
                        ip++;
                        break;
                    case InstrType.Equal:
                        num1 = (NumberVar)inst.op1;
                        num2 = (NumberVar)inst.op2;
                        br = (BooleanVar)inst.result;
                        br.value = num1.initialValue == num2.initialValue;
                        ip++;
                        break;
                    case InstrType.Nop:
                        ip++;
                        break;
                    case InstrType.Halt:
                        ip++;
                        return;
                        break;
                    case InstrType.Goto:
                        ar = (AddressVar)inst.result;
                        ip = ar.address;
                        break;
                    case InstrType.IfGoto:
                        b1 = (BooleanVar)inst.op1;
                        ar = (AddressVar)inst.result;
                        if (b1.value)
                            ip = ar.address;
                        else
                            ip++;
                        break;
                    case InstrType.IfNotGoto:
                        b1 = (BooleanVar)inst.op1;
                        ar = (AddressVar)inst.result;
                        if (!b1.value)
                            ip = ar.address;
                        else
                            ip++;
                        break;
                    case InstrType.Input:
                        System.Console.Write("Enter value of variable(" +
                            symTable.FindKeyOfVar(inst.op1) + "):");
                        input = System.Console.ReadLine();
                        num1 = (NumberVar)inst.op1;
                        num1.initialValue = float.Parse(input);
                        ip++;
                        break;
                    case InstrType.Output:
                        System.Console.Write("The value of variable(" +
                            symTable.FindKeyOfVar(inst.op1) + ")=");
                        num1 = (NumberVar)inst.op1;
                        System.Console.WriteLine("" + num1.initialValue);
                        ip++;
                        break;
                }
            }
        }
        SymbolTable symTable;
        List<Instruction> instList;
    }
}
