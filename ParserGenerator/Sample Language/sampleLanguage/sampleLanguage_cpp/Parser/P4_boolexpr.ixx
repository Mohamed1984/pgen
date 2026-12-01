

module;

export module Parser:P4_boolexpr;

export import :Terminal;
export import :NonTerminal;
import :N_boolexpr;
import :DiGraph;

		import :N_relexpr;
		

import :N_relexpr;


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
	class P4_boolexpr final: public N_boolexpr<Environment>
	{
		public:
		//production elements
				N_relexpr<Environment> * ______relexpr_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_boolexpr<Environment>& boolexpr = *this;
						{
				

			}
							
			auto&	relexpr= *______relexpr_______ptr;
			relexpr.Evaluate1(env);
							
						delete ______relexpr_______ptr ;
			______relexpr_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_boolexpr<Environment>&  boolexpr  = *this;

						
			______relexpr_______ptr = ( N_relexpr<Environment>* ) phraseStack.top();
			auto& relexpr = *______relexpr_______ptr;
			phraseStack.pop();
			
			


						{
				
	boolexpr.var=relexpr.var;

			}
						

			

			
			
			
						

			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P4_boolexpr()
		{
			delete ______relexpr_______ptr;
					}
	};
}
