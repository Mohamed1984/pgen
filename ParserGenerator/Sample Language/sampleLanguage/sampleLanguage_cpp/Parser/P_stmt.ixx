

module;

export module Parser:P_stmt;

export import :Terminal;
export import :NonTerminal;
import :N_stmt;
import :DiGraph;

		import :N_assignstmt;
		

import :N_assignstmt;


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
	class P_stmt final: public N_stmt<Environment>
	{
		public:
		//production elements
				N_assignstmt<Environment> * ______assignstmt_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_stmt<Environment>& stmt = *this;
						{
				

			}
							
			auto&	assignstmt= *______assignstmt_______ptr;
			assignstmt.Evaluate1(env);
							
						delete ______assignstmt_______ptr ;
			______assignstmt_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_stmt<Environment>&  stmt  = *this;

						
			______assignstmt_______ptr = ( N_assignstmt<Environment>* ) phraseStack.top();
			auto& assignstmt = *______assignstmt_______ptr;
			phraseStack.pop();
			
			


						{
				

			}
						

			

			
			
			
						

			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P_stmt()
		{
			delete ______assignstmt_______ptr;
					}
	};
}
