

module;

export module Parser:P_Goal;

export import :Terminal;
export import :NonTerminal;
import :N_Goal;
import :DiGraph;

		import :N_declsection;
				import :N_stmtsection;
		

import :N_stmtsection;


import :N_declsection;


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
	class P_Goal final: public N_Goal<Environment>
	{
		public:
		//production elements
				N_declsection<Environment> * ______declsection_______ptr=nullptr;
				N_stmtsection<Environment> * ______stmtsection_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_Goal<Environment>&  Goal  = *this;

						
			______stmtsection_______ptr = ( N_stmtsection<Environment>* ) phraseStack.top();
			auto& stmtsection = *______stmtsection_______ptr;
			phraseStack.pop();
						
			______declsection_______ptr = ( N_declsection<Environment>* ) phraseStack.top();
			auto& declsection = *______declsection_______ptr;
			phraseStack.pop();
			
			


			

			

			
			
			
									

						delete ______declsection_______ptr ;
			______declsection_______ptr=nullptr;
						delete ______stmtsection_______ptr ;
			______stmtsection_______ptr=nullptr;
			
			return 2;
		}


		int GetPopNum() override
        {
            return 2;
        }

		virtual ~P_Goal()
		{
			delete ______stmtsection_______ptr;
			delete ______declsection_______ptr;
					}
	};
}
