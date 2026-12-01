

module;

export module Parser:P_assignstmt;

export import :Terminal;
export import :NonTerminal;
import :N_assignstmt;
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
	class P_assignstmt final: public N_assignstmt<Environment>
	{
		public:
		//production elements
				Terminal * ______id_______ptr=nullptr;
				N_expr<Environment> * ______expr_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_assignstmt<Environment>& assignstmt = *this;
						{
				

			}
							
			auto&	expr= *______expr_______ptr;
			expr.Evaluate1(env);
							
						delete ______id_______ptr ;
			______id_______ptr=nullptr;
						delete ______expr_______ptr ;
			______expr_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_assignstmt<Environment>&  assignstmt  = *this;

						 auto& _1 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______expr_______ptr = ( N_expr<Environment>* ) phraseStack.top();
			auto& expr = *______expr_______ptr;
			phraseStack.pop();
						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______id_______ptr = ( Terminal* ) phraseStack.top();
			auto& id = *______id_______ptr;
			phraseStack.pop();
			
			

						{
				
	//char* str=new char[id.LexValLength];
	//for(int i=0;i<id.LexValLength;i++)
		//str[i]=id.LexVal[i];
	u32string varName{id.LexVal,(unsigned int)id.LexValLength};
	Variable* var=env.symTable.LookUp(varName);
	if(var==nullptr)
		env.symTable.Add(varName,new NumberVar());
	env.emitter.Copy(varName,expr.var);

			}
						

			

			
			
			
						 
			delete &_1;  
									 
			delete &_0;  
						

			
			return 4;
		}


		int GetPopNum() override
        {
            return 4;
        }

		virtual ~P_assignstmt()
		{
			delete ______expr_______ptr;
			delete ______id_______ptr;
					}
	};
}
