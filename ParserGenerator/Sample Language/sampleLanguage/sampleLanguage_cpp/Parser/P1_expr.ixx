

module;

export module Parser:P1_expr;

export import :Terminal;
export import :NonTerminal;
import :N_expr;
import :DiGraph;

		import :N_expr;
				import :N_expr;
		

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
	class P1_expr final: public N_expr<Environment>
	{
		public:
		//production elements
				N_expr<Environment> * ______expr_1_______ptr=nullptr;
				N_expr<Environment> * ______expr_2_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_expr<Environment>& expr = *this;
						{
				

			}
							
			auto&	expr_1= *______expr_1_______ptr;
			expr_1.Evaluate1(env);
										{
				

			}
							
			auto&	expr_2= *______expr_2_______ptr;
			expr_2.Evaluate1(env);
							
						delete ______expr_1_______ptr ;
			______expr_1_______ptr=nullptr;
						delete ______expr_2_______ptr ;
			______expr_2_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_expr<Environment>&  expr  = *this;

						
			______expr_2_______ptr = ( N_expr<Environment>* ) phraseStack.top();
			auto& expr_2 = *______expr_2_______ptr;
			phraseStack.pop();
						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______expr_1_______ptr = ( N_expr<Environment>* ) phraseStack.top();
			auto& expr_1 = *______expr_1_______ptr;
			phraseStack.pop();
			
			


						{
				
	Variable* var1=env.symTable.LookUp(expr_1.var);
	Variable* var2=env.symTable.LookUp(expr_2.var);
	if(var1->varType!=VarType::Number )
	{
		env.ErrReporter.AddError(expr.LineNo,ERROR_TYPE::SEMANTIC,std::format("variable {} must have type number",UTFConversions::to_string(expr_1.var)));
	}
	else if(var2->varType!=VarType::Number )
	{
		env.ErrReporter.AddError(expr.LineNo,ERROR_TYPE::SEMANTIC,std::format("variable {} must have type number",UTFConversions::to_string(expr_2.var)));
	}
	else
	{
		expr.var=env.emitter.Minus(expr_1.var,expr_2.var);
	}

			}
						

			

			
			
			
									 
			delete &_0;  
						

			
			return 3;
		}


		int GetPopNum() override
        {
            return 3;
        }

		virtual ~P1_expr()
		{
			delete ______expr_2_______ptr;
			delete ______expr_1_______ptr;
					}
	};
}
