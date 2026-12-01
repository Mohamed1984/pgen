

module;

export module Parser:P5_expr;

export import :Terminal;
export import :NonTerminal;
import :N_expr;
import :DiGraph;

		import :N_operand;
		

import :N_operand;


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
	class P5_expr final: public N_expr<Environment>
	{
		public:
		//production elements
				N_operand<Environment> * ______operand_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_expr<Environment>& expr = *this;
			
						delete ______operand_______ptr ;
			______operand_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_expr<Environment>&  expr  = *this;

						
			______operand_______ptr = ( N_operand<Environment>* ) phraseStack.top();
			auto& operand = *______operand_______ptr;
			phraseStack.pop();
			
			
	expr.var=operand.var;


						{
				
	

			}
						

			

			
			
			
						

			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P5_expr()
		{
			delete ______operand_______ptr;
					}
	};
}
