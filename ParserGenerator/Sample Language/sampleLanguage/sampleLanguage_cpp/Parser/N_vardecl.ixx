




export module Parser:N_vardecl;

export import :NonTerminal;


import std;
import SampleLang;
using namespace std;
import Conversions;


using namespace ParserUtilities;

namespace Parser
{

	template<EnvironmentBase Environment>
	class N_vardecl:public NonTerminal<Environment>
    {
		//this property will be implemented in each nonterminal class
		public:
		NonTerminalTypes GetNonTerminalType() override
		{
			return NonTerminalTypes::NT_vardecl;
		}
	
		ELEMENT_TYPE GetType() override
        {
			return ELEMENT_TYPE::NONTERMINAL;
        }
        //declare nonterminal attributes here
        
		
		
		
		
	};
}
