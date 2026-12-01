

module;

export module Parser:P3_relexpr;

export import :Terminal;
export import :NonTerminal;
import :N_relexpr;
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
	class P3_relexpr final: public N_relexpr<Environment>
	{
		public:
		//production elements
				N_expr<Environment> * ______expr_______ptr=nullptr;
				N_expr<Environment> * ______expr_1_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_relexpr<Environment>& relexpr = *this;
						{
				
			}
							
			auto&	expr= *______expr_______ptr;
			expr.Evaluate1(env);
										{
				
			}
							
			auto&	expr_1= *______expr_1_______ptr;
			expr_1.Evaluate1(env);
							
						delete ______expr_______ptr ;
			______expr_______ptr=nullptr;
						delete ______expr_1_______ptr ;
			______expr_1_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_relexpr<Environment>&  relexpr  = *this;

						
			______expr_1_______ptr = ( N_expr<Environment>* ) phraseStack.top();
			auto& expr_1 = *______expr_1_______ptr;
			phraseStack.pop();
						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______expr_______ptr = ( N_expr<Environment>* ) phraseStack.top();
			auto& expr = *______expr_______ptr;
			phraseStack.pop();
			
			


						{
				
	Variable* var1=env.symTable.LookUp(expr.var);
	Variable* var2=env.symTable.LookUp(expr_1.var);
	if(var1->varType!=VarType::Number )
	{
		env.ErrReporter.AddError(expr.LineNo,ERROR_TYPE::SEMANTIC,std::format("variable {} must have type number",UTFConversions::to_string(expr.var)));
	}
	else if(var2->varType!=VarType::Number )
	{
		env.ErrReporter.AddError(expr.LineNo,ERROR_TYPE::SEMANTIC,std::format("variable {} must have type number",UTFConversions::to_string(expr_1.var)));
	}
	else
	{
		relexpr.var=env.emitter.NotEqual(expr.var,expr_1.var);
	}

			}
						

			

			
			
			
									 
			delete &_0;  
						

			
			return 3;
		}


		int GetPopNum() override
        {
            return 3;
        }

		virtual ~P3_relexpr()
		{
			delete ______expr_1_______ptr;
			delete ______expr_______ptr;
					}
	};
}
