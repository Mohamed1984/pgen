

module;

export module Parser:P_declsection;

export import :Terminal;
export import :NonTerminal;
import :N_declsection;
import :DiGraph;

		import :N_decls;
		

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
	class P_declsection final: public N_declsection<Environment>
	{
		public:
		//production elements
				N_decls<Environment> * ______decls_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_declsection<Environment>&  declsection  = *this;

						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______decls_______ptr = ( N_decls<Environment>* ) phraseStack.top();
			auto& decls = *______decls_______ptr;
			phraseStack.pop();
			
			


			

			

			
			
			
						 
			delete &_0;  
						

						delete ______decls_______ptr ;
			______decls_______ptr=nullptr;
			
			return 2;
		}


		int GetPopNum() override
        {
            return 2;
        }

		virtual ~P_declsection()
		{
			delete ______decls_______ptr;
					}
	};
}
