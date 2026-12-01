

module;

export module Parser:P1_stmts;

export import :Terminal;
export import :NonTerminal;
import :N_stmts;
import :DiGraph;

		import :N_stmt;
		

import :N_stmt;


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
	class P1_stmts final: public N_stmts<Environment>
	{
		public:
		//production elements
				N_stmt<Environment> * ______stmt_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_stmts<Environment>& stmts = *this;
						{
				

			}
							
			auto&	stmt= *______stmt_______ptr;
			stmt.Evaluate1(env);
							
						delete ______stmt_______ptr ;
			______stmt_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_stmts<Environment>&  stmts  = *this;

						
			______stmt_______ptr = ( N_stmt<Environment>* ) phraseStack.top();
			auto& stmt = *______stmt_______ptr;
			phraseStack.pop();
			
			


						{
				

			}
						

			

			
			
			
						

			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P1_stmts()
		{
			delete ______stmt_______ptr;
					}
	};
}
