

module;

export module Parser:P_outputstmt;

export import :Terminal;
export import :NonTerminal;
import :N_outputstmt;
import :DiGraph;

		import :N_varName;
		

import :N_varName;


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
	class P_outputstmt final: public N_outputstmt<Environment>
	{
		public:
		//production elements
				N_varName<Environment> * ______varName_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_outputstmt<Environment>& outputstmt = *this;
			
						delete ______varName_______ptr ;
			______varName_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_outputstmt<Environment>&  outputstmt  = *this;

						 auto& _1 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______varName_______ptr = ( N_varName<Environment>* ) phraseStack.top();
			auto& varName = *______varName_______ptr;
			phraseStack.pop();
						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
			
			


						{
				
	env.emitter.Output(varName.Name);

			}
						

			

			
			
			
						 
			delete &_1;  
									 
			delete &_0;  
			

			
			return 3;
		}


		int GetPopNum() override
        {
            return 3;
        }

		virtual ~P_outputstmt()
		{
			delete ______varName_______ptr;
					}
	};
}
