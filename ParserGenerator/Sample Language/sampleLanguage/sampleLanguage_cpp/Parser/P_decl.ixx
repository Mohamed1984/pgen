

module;

export module Parser:P_decl;

export import :Terminal;
export import :NonTerminal;
import :N_decl;
import :DiGraph;

		import :N_vardecl;
		

import :N_vardecl;


import std;


import std;
import SampleLang;
using namespace std;
import Conversions;


using namespace std;
using namespace ParserUtilities;

namespace Parser
{
	template<EnvironmentBase Environment>
	class P_decl final: public N_decl<Environment>
	{
		public:
		//production elements
				N_vardecl<Environment> * ______vardecl_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_decl<Environment>&  decl  = *this;

						
			______vardecl_______ptr = ( N_vardecl<Environment>* ) phraseStack.top();
			auto& vardecl = *______vardecl_______ptr;
			phraseStack.pop();
			
			


			

			

			
			
			
						

						delete ______vardecl_______ptr ;
			______vardecl_______ptr=nullptr;
			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P_decl()
		{
			delete ______vardecl_______ptr;
					}
	};
}
