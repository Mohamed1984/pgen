




export module Parser:N_varName;

export import :NonTerminal;


import std;
import SampleLang;
using namespace std;
import Conversions;


using namespace ParserUtilities;

namespace Parser
{

	template<EnvironmentBase Environment>
	class N_varName:public NonTerminal<Environment>
    {
		//this property will be implemented in each nonterminal class
		public:
		NonTerminalTypes GetNonTerminalType() override
		{
			return NonTerminalTypes::NT_varName;
		}
	
		ELEMENT_TYPE GetType() override
        {
			return ELEMENT_TYPE::NONTERMINAL;
        }
        //declare nonterminal attributes here
        
		
		u32string  Name ;
		
		
		
		
	};
}
