

module;

export module Parser:P_whilestmt;

export import :Terminal;
export import :NonTerminal;
import :N_whilestmt;
import :DiGraph;

		import :N_boolexpr;
				import :N_stmts;
		

import :N_stmts;


import :N_boolexpr;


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
	class P_whilestmt final: public N_whilestmt<Environment>
	{
		public:
		//production elements
				N_boolexpr<Environment> * ______boolexpr_______ptr=nullptr;
				N_stmts<Environment> * ______stmts_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_whilestmt<Environment>& whilestmt = *this;
						{
				
	whilestmt.L1=env.emitter.GetAddress();

			}
							
			auto&	boolexpr= *______boolexpr_______ptr;
			boolexpr.Evaluate1(env);
										{
				

			}
							
			auto&	stmts= *______stmts_______ptr;
			stmts.Evaluate1(env);
							
						delete ______boolexpr_______ptr ;
			______boolexpr_______ptr=nullptr;
						delete ______stmts_______ptr ;
			______stmts_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_whilestmt<Environment>&  whilestmt  = *this;

						 auto& _4 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						 auto& _3 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						 auto& _2 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______stmts_______ptr = ( N_stmts<Environment>* ) phraseStack.top();
			auto& stmts = *______stmts_______ptr;
			phraseStack.pop();
						 auto& _1 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______boolexpr_______ptr = ( N_boolexpr<Environment>* ) phraseStack.top();
			auto& boolexpr = *______boolexpr_______ptr;
			phraseStack.pop();
						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
			
			


						{
				
	env.emitter.Goto(whilestmt.L1);
	int nextAddress=env.emitter.GetAddress();
	env.emitter.IfNotGotoSetAddress(whilestmt.branchIndex,nextAddress);

			}
									{
				
	whilestmt.branchIndex=env.emitter.GetAddress();
	env.emitter.IfNotGoto(boolexpr.var);

			}
						

			

			
			
			
						 
			delete &_4;  
						 
			delete &_3;  
						 
			delete &_2;  
									 
			delete &_1;  
									 
			delete &_0;  
			

			
			return 7;
		}


		int GetPopNum() override
        {
            return 7;
        }

		virtual ~P_whilestmt()
		{
			delete ______stmts_______ptr;
			delete ______boolexpr_______ptr;
					}
	};
}
