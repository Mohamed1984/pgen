export module SampleLang:SymbolTable;


import std;
using namespace std;



export namespace Parser
{
	enum VarType
	{
		String, Number, Boolean, Address
	};
	class Variable
	{
	public:
		VarType varType;
	};

	class SymbolTable
	{
	public:
		typedef map<u32string, Variable> SymbolMap;

		void Add(u32string key, Variable* value)
		{
			symTable[key] = value;
		}
		Variable* LookUp(u32string key)
		{
			if (symTable.contains(key))
				return symTable[key];
			return nullptr;
		}
		auto GetSymbols()
		{
			return std::views::values(symTable);
		}
		u32string FindKeyOfVar(Variable* var)
		{
			for (auto v : symTable)
			{
				if (v.second == var)
					return v.first;
			}
			return U"";
		}

	protected:
		map<u32string, Variable*> symTable;
	};
}
