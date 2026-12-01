

module;

export module Parser:P1_boolexpr;

export import :Terminal;
export import :NonTerminal;
import :N_boolexpr;
import :DiGraph;

		import :N_boolexpr;
				import :N_boolexpr;
		

import :N_boolexpr;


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
	class P1_boolexpr final: public N_boolexpr<Environment>
	{
		public:
		//production elements
				N_boolexpr<Environment> * ______boolexpr_1_______ptr=nullptr;
				N_boolexpr<Environment> * ______boolexpr_2_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_boolexpr<Environment>& boolexpr = *this;
						{
				

			}
							
			auto&	boolexpr_1= *______boolexpr_1_______ptr;
			boolexpr_1.Evaluate1(env);
										{
				

			}
							
			auto&	boolexpr_2= *______boolexpr_2_______ptr;
			boolexpr_2.Evaluate1(env);
							
						delete ______boolexpr_1_______ptr ;
			______boolexpr_1_______ptr=nullptr;
						delete ______boolexpr_2_______ptr ;
			______boolexpr_2_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_boolexpr<Environment>&  boolexpr  = *this;

						
			______boolexpr_2_______ptr = ( N_boolexpr<Environment>* ) phraseStack.top();
			auto& boolexpr_2 = *______boolexpr_2_______ptr;
			phraseStack.pop();
						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______boolexpr_1_______ptr = ( N_boolexpr<Environment>* ) phraseStack.top();
			auto& boolexpr_1 = *______boolexpr_1_______ptr;
			phraseStack.pop();
			
			


						{
				
	boolexpr.var=env.emitter.Or(boolexpr_1.var,boolexpr_2.var);

			}
						

			

			
			
			
									 
			delete &_0;  
						

			
			return 3;
		}


		int GetPopNum() override
        {
            return 3;
        }

		virtual ~P1_boolexpr()
		{
			delete ______boolexpr_2_______ptr;
			delete ______boolexpr_1_______ptr;
					}
	};
}
