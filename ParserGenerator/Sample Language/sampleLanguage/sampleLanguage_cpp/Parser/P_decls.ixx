

module;

export module Parser:P_decls;

export import :Terminal;
export import :NonTerminal;
import :N_decls;
import :DiGraph;

		import :N_decls;
				import :N_decl;
		

import :N_decl;


import :N_decls;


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
	class P_decls final: public N_decls<Environment>
	{
		public:
		//production elements
				N_decls<Environment> * ______decls_1_______ptr=nullptr;
				N_decl<Environment> * ______decl_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_decls<Environment>&  decls  = *this;

						
			______decl_______ptr = ( N_decl<Environment>* ) phraseStack.top();
			auto& decl = *______decl_______ptr;
			phraseStack.pop();
						
			______decls_1_______ptr = ( N_decls<Environment>* ) phraseStack.top();
			auto& decls_1 = *______decls_1_______ptr;
			phraseStack.pop();
			
			


			

			

			
			
			
									

						delete ______decls_1_______ptr ;
			______decls_1_______ptr=nullptr;
						delete ______decl_______ptr ;
			______decl_______ptr=nullptr;
			
			return 2;
		}


		int GetPopNum() override
        {
            return 2;
        }

		virtual ~P_decls()
		{
			delete ______decl_______ptr;
			delete ______decls_1_______ptr;
					}
	};
}
