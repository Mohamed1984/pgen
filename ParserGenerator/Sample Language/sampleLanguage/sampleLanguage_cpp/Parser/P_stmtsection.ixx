

module;

export module Parser:P_stmtsection;

export import :Terminal;
export import :NonTerminal;
import :N_stmtsection;
import :DiGraph;

		import :N_stmts;
		

import :N_stmts;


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
	class P_stmtsection final: public N_stmtsection<Environment>
	{
		public:
		//production elements
				N_stmts<Environment> * ______stmts_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_stmtsection<Environment>&  stmtsection  = *this;

						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______stmts_______ptr = ( N_stmts<Environment>* ) phraseStack.top();
			auto& stmts = *______stmts_______ptr;
			phraseStack.pop();
			
			


						{
				

			}
						stmts.Evaluate1(env);
							

			

			
			
			
						 
			delete &_0;  
						

						delete ______stmts_______ptr ;
			______stmts_______ptr=nullptr;
			
			return 2;
		}


		int GetPopNum() override
        {
            return 2;
        }

		virtual ~P_stmtsection()
		{
			delete ______stmts_______ptr;
					}
	};
}
