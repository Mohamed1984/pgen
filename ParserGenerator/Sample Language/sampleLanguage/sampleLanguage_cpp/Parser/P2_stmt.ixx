

module;

export module Parser:P2_stmt;

export import :Terminal;
export import :NonTerminal;
import :N_stmt;
import :DiGraph;

		import :N_whilestmt;
		

import :N_whilestmt;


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
	class P2_stmt final: public N_stmt<Environment>
	{
		public:
		//production elements
				N_whilestmt<Environment> * ______whilestmt_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_stmt<Environment>& stmt = *this;
						{
				

			}
							
			auto&	whilestmt= *______whilestmt_______ptr;
			whilestmt.Evaluate1(env);
							
						delete ______whilestmt_______ptr ;
			______whilestmt_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_stmt<Environment>&  stmt  = *this;

						
			______whilestmt_______ptr = ( N_whilestmt<Environment>* ) phraseStack.top();
			auto& whilestmt = *______whilestmt_______ptr;
			phraseStack.pop();
			
			


						{
				

			}
						

			

			
			
			
						

			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P2_stmt()
		{
			delete ______whilestmt_______ptr;
					}
	};
}
