

module;

export module Parser:P1_ifstmt;

export import :Terminal;
export import :NonTerminal;
import :N_ifstmt;
import :DiGraph;

		import :N_boolexpr;
				import :N_stmts;
				import :N_stmts;
		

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
	class P1_ifstmt final: public N_ifstmt<Environment>
	{
		public:
		//production elements
				N_boolexpr<Environment> * ______boolexpr_______ptr=nullptr;
				N_stmts<Environment> * ______stmts_______ptr=nullptr;
				N_stmts<Environment> * ______stmts_1_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_ifstmt<Environment>& ifstmt = *this;
						{
				

			}
							
			auto&	boolexpr= *______boolexpr_______ptr;
			boolexpr.Evaluate1(env);
										{
				

			}
							
			auto&	stmts= *______stmts_______ptr;
			stmts.Evaluate1(env);
										{
				

			}
							
			auto&	stmts_1= *______stmts_1_______ptr;
			stmts_1.Evaluate1(env);
							
						delete ______boolexpr_______ptr ;
			______boolexpr_______ptr=nullptr;
						delete ______stmts_______ptr ;
			______stmts_______ptr=nullptr;
						delete ______stmts_1_______ptr ;
			______stmts_1_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_ifstmt<Environment>&  ifstmt  = *this;

						 auto& _5 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						 auto& _4 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						 auto& _3 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______stmts_1_______ptr = ( N_stmts<Environment>* ) phraseStack.top();
			auto& stmts_1 = *______stmts_1_______ptr;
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
				
	int nextAddress=env.emitter.GetAddress();
	env.emitter.GotoSetAddress(ifstmt.branchIndex2,nextAddress);

			}
									{
				
	ifstmt.branchIndex=env.emitter.GetAddress();
	env.emitter.IfNotGoto(boolexpr.var);

			}
									{
				
	ifstmt.branchIndex2=env.emitter.GetAddress();
	env.emitter.Goto();
	env.emitter.IfNotGotoSetAddress(ifstmt.branchIndex,ifstmt.branchIndex2+1);

			}
						

			

			
			
			
						 
			delete &_5;  
						 
			delete &_4;  
						 
			delete &_3;  
									 
			delete &_2;  
									 
			delete &_1;  
									 
			delete &_0;  
			

			
			return 9;
		}


		int GetPopNum() override
        {
            return 9;
        }

		virtual ~P1_ifstmt()
		{
			delete ______stmts_1_______ptr;
			delete ______stmts_______ptr;
			delete ______boolexpr_______ptr;
					}
	};
}
