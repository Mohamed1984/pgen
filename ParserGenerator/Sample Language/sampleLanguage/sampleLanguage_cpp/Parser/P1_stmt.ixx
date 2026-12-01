

module;

export module Parser:P1_stmt;

export import :Terminal;
export import :NonTerminal;
import :N_stmt;
import :DiGraph;

		import :N_ifstmt;
		

import :N_ifstmt;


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
	class P1_stmt final: public N_stmt<Environment>
	{
		public:
		//production elements
				N_ifstmt<Environment> * ______ifstmt_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_stmt<Environment>& stmt = *this;
						{
				

			}
							
			auto&	ifstmt= *______ifstmt_______ptr;
			ifstmt.Evaluate1(env);
							
						delete ______ifstmt_______ptr ;
			______ifstmt_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_stmt<Environment>&  stmt  = *this;

						
			______ifstmt_______ptr = ( N_ifstmt<Environment>* ) phraseStack.top();
			auto& ifstmt = *______ifstmt_______ptr;
			phraseStack.pop();
			
			


						{
				

			}
						

			

			
			
			
						

			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P1_stmt()
		{
			delete ______ifstmt_______ptr;
					}
	};
}
