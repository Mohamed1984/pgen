

module;

export module Parser:P_stmts;

export import :Terminal;
export import :NonTerminal;
import :N_stmts;
import :DiGraph;

		import :N_stmts;
				import :N_stmt;
		

import :N_stmt;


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
	class P_stmts final: public N_stmts<Environment>
	{
		public:
		//production elements
				N_stmts<Environment> * ______stmts_1_______ptr=nullptr;
				N_stmt<Environment> * ______stmt_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_stmts<Environment>& stmts = *this;
						{
				

			}
							
			auto&	stmts_1= *______stmts_1_______ptr;
			stmts_1.Evaluate1(env);
										{
				

			}
							
			auto&	stmt= *______stmt_______ptr;
			stmt.Evaluate1(env);
							
						delete ______stmts_1_______ptr ;
			______stmts_1_______ptr=nullptr;
						delete ______stmt_______ptr ;
			______stmt_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_stmts<Environment>&  stmts  = *this;

						
			______stmt_______ptr = ( N_stmt<Environment>* ) phraseStack.top();
			auto& stmt = *______stmt_______ptr;
			phraseStack.pop();
						
			______stmts_1_______ptr = ( N_stmts<Environment>* ) phraseStack.top();
			auto& stmts_1 = *______stmts_1_______ptr;
			phraseStack.pop();
			
			


						{
				

			}
						

			

			
			
			
									

			
			return 2;
		}


		int GetPopNum() override
        {
            return 2;
        }

		virtual ~P_stmts()
		{
			delete ______stmt_______ptr;
			delete ______stmts_1_______ptr;
					}
	};
}
