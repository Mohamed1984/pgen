

module;

export module Parser:P3_expr;

export import :Terminal;
export import :NonTerminal;
import :N_expr;
import :DiGraph;

		import :N_expr;
		

import :N_expr;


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
	class P3_expr final: public N_expr<Environment>
	{
		public:
		//production elements
				N_expr<Environment> * ______expr_1_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_expr<Environment>& expr = *this;
						{
				

			}
							
			auto&	expr_1= *______expr_1_______ptr;
			expr_1.Evaluate1(env);
							
						delete ______expr_1_______ptr ;
			______expr_1_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_expr<Environment>&  expr  = *this;

						 auto& _1 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______expr_1_______ptr = ( N_expr<Environment>* ) phraseStack.top();
			auto& expr_1 = *______expr_1_______ptr;
			phraseStack.pop();
						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
			
			


						{
				
	expr.var=expr_1.var;

			}
						

			

			
			
			
						 
			delete &_1;  
									 
			delete &_0;  
			

			
			return 3;
		}


		int GetPopNum() override
        {
            return 3;
        }

		virtual ~P3_expr()
		{
			delete ______expr_1_______ptr;
					}
	};
}
