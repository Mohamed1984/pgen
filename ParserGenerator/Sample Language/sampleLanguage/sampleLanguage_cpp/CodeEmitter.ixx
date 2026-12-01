
export module SampleLang:CodeEmitter;


import :SymbolTable;

import std;

import Conversions;

using namespace std;

#define assert(condition)

export namespace Parser
{
	class StringVar : public Variable
	{
	public:
		StringVar()
		{
			varType = VarType::String;
			initialValue = U"";
		}
		u32string initialValue;
	};
	class NumberVar : public Variable
	{
	public:
		NumberVar()
		{
			varType = VarType::Number;

		}
		float initialValue;
	};
	class BooleanVar : public Variable
	{
	public:
		BooleanVar()
		{
			varType = VarType::Boolean;
		}
		bool value;
	};
	class AddressVar : public Variable
	{
	public:
		AddressVar()
		{
			varType = VarType::Address;
		}
		int address;
	};

	enum InstrType
	{
		Add, Sub, Mul, Div, Or, And, Not, More, Less, Equal, NotEqual, Copy, Goto, Input, Output,
		IfGoto, IfNotGoto, Nop, Halt
	};

	class Instruction
	{
	public:
		InstrType instrType;
		Variable* op1;
		Variable* op2;
		Variable* result;
	};
	


	class CodeEmitter
	{
	public:
		CodeEmitter(SymbolTable& symbolTable)
			:symTable(symbolTable)
		{

		}
		void Input(u32string varName)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Input;
			Variable* v = symTable.LookUp(varName);
			i->op1 = v;
			insts.push_back(i);
		}
		void Output(u32string varName)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Output;
			Variable* v = symTable.LookUp(varName);
			i->op1 = v;
			insts.push_back(i);
		}
		void Copy(u32string dest, u32string src)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Copy;
			Variable* vDest = symTable.LookUp(dest);
			Variable* vSrc = symTable.LookUp(src);
			i->op1 = vSrc;
			i->result = vDest;
			insts.push_back(i);
		}
		u32string Add(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Add;
			NumberVar* va = (NumberVar*)symTable.LookUp(a);
			NumberVar* vb = (NumberVar*)symTable.LookUp(b);
			NumberVar* vr = new NumberVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		u32string Minus(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Sub;
			NumberVar* va = (NumberVar*)symTable.LookUp(a);
			NumberVar* vb = (NumberVar*)symTable.LookUp(b);
			NumberVar* vr = new NumberVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		u32string Mul(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Mul;
			NumberVar* va = (NumberVar*)symTable.LookUp(a);
			NumberVar* vb = (NumberVar*)symTable.LookUp(b);
			NumberVar* vr = new NumberVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		u32string Div(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Div;
			NumberVar* va = (NumberVar*)symTable.LookUp(a);
			NumberVar* vb = (NumberVar*)symTable.LookUp(b);
			NumberVar* vr = new NumberVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}


		void IfNotGoto(u32string boolean)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::IfNotGoto;
			BooleanVar* bVar = (BooleanVar*)symTable.LookUp(boolean);
			int jumpAddress = 0;
			AddressVar* jumpVar = new AddressVar();
			jumpVar->address = jumpAddress;
			i->op1 = bVar;
			i->result = jumpVar;
			insts.push_back(i);
		}
		void Goto()
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Goto;

			int jumpAddress = 0;
			AddressVar* jumpVar = new AddressVar();
			jumpVar->address = jumpAddress;

			i->result = jumpVar;
			insts.push_back(i);
		}
		void Goto(int address)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Goto;
			AddressVar* jumpVar = new AddressVar();
			jumpVar->address = address;
			i->result = jumpVar;
			insts.push_back(i);
		}
		void IfNotGotoSetAddress(int branchIndex, int address)
		{
			Instruction* i = insts[branchIndex];
			assert(i->instrType == InstrType::IfNotGoto);
			AddressVar* addressVar = (AddressVar*)i->result;
			addressVar->address = address;
		}
		void GotoSetAddress(int branchIndex, int address)
		{

			Instruction* i = insts[branchIndex];
			assert(i->instrType == InstrType::Goto);
			AddressVar* addressVar = (AddressVar*)i->result;
			addressVar->address = address;
		}
		u32string And(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::And;
			BooleanVar* va = (BooleanVar*)symTable.LookUp(a);
			BooleanVar* vb = (BooleanVar*)symTable.LookUp(b);
			BooleanVar* vr = new BooleanVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		u32string Or(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Or;
			BooleanVar* va = (BooleanVar*)symTable.LookUp(a);
			BooleanVar* vb = (BooleanVar*)symTable.LookUp(b);
			BooleanVar* vr = new BooleanVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		u32string Not(u32string a)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Not;
			Variable* va = symTable.LookUp(a);
			BooleanVar* vr = new BooleanVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		u32string Equal(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Equal;
			NumberVar* va = (NumberVar*)symTable.LookUp(a);
			NumberVar* vb = (NumberVar*)symTable.LookUp(b);
			BooleanVar* vr = new BooleanVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		u32string More(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::More;
			NumberVar* va = (NumberVar*)symTable.LookUp(a);
			NumberVar* vb = (NumberVar*)symTable.LookUp(b);
			BooleanVar* vr = new BooleanVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		u32string Less(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Less;
			NumberVar* va = (NumberVar*)symTable.LookUp(a);
			NumberVar* vb = (NumberVar*)symTable.LookUp(b);
			BooleanVar* vr = new BooleanVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		u32string NotEqual(u32string a, u32string b)
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::NotEqual;
			NumberVar* va = (NumberVar*)symTable.LookUp(a);
			NumberVar* vb = (NumberVar*)symTable.LookUp(b);
			BooleanVar* vr = new BooleanVar();
			u32string rName = newTemp();
			i->op1 = va;
			i->op2 = vb;
			i->result = vr;
			symTable.Add(rName, vr);
			insts.push_back(i);
			return rName;
		}
		void Nop()
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Nop;
			insts.push_back(i);
		}
		void Halt()
		{
			Instruction* i = new Instruction();
			i->instrType = InstrType::Halt;
			insts.push_back(i);
		}
		int GetAddress()
		{
			return insts.size();
		}
	private:
		u32string newTemp()
		{
			auto str=  std::format("_t{}", tempCounter++);

			return UTFConversions::to_u32string(str);
		}
	public:
		vector<Instruction*>& GetInstructions()
		{
				return insts;
		}

		virtual ~CodeEmitter()
		{
			for (auto var : evalStack)
				delete var;
			for (auto inst : insts)
				delete inst;
		}
	private:
		int tempCounter = 0;
		SymbolTable& symTable;
		vector<Variable*> evalStack;
		vector<Instruction*> insts;
	};

}
