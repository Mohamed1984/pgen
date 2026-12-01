

module;

export module Parser:P1_decls;

export import :Terminal;
export import :NonTerminal;
import :N_decls;
import :DiGraph;

		import :N_decl;
		

import :N_decl;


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
	class P1_decls final: public N_decls<Environment>
	{
		public:
		//production elements
				N_decl<Environment> * ______decl_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_decls<Environment>&  decls  = *this;

						
			______decl_______ptr = ( N_decl<Environment>* ) phraseStack.top();
			auto& decl = *______decl_______ptr;
			phraseStack.pop();
			
			


			

			

			
			
			
						

						delete ______decl_______ptr ;
			______decl_______ptr=nullptr;
			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P1_decls()
		{
			delete ______decl_______ptr;
					}
	};
}
