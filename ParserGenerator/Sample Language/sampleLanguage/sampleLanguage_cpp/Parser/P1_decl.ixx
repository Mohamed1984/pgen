

module;

export module Parser:P1_decl;

export import :Terminal;
export import :NonTerminal;
import :N_decl;
import :DiGraph;

		import :N_inputdecl;
		

import :N_inputdecl;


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
	class P1_decl final: public N_decl<Environment>
	{
		public:
		//production elements
				N_inputdecl<Environment> * ______inputdecl_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_decl<Environment>&  decl  = *this;

						
			______inputdecl_______ptr = ( N_inputdecl<Environment>* ) phraseStack.top();
			auto& inputdecl = *______inputdecl_______ptr;
			phraseStack.pop();
			
			


			

			

			
			
			
						

						delete ______inputdecl_______ptr ;
			______inputdecl_______ptr=nullptr;
			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P1_decl()
		{
			delete ______inputdecl_______ptr;
					}
	};
}
