

module;

export module Parser:P3_stmt;

export import :Terminal;
export import :NonTerminal;
import :N_stmt;
import :DiGraph;

		import :N_outputstmt;
		

import :N_outputstmt;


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
	class P3_stmt final: public N_stmt<Environment>
	{
		public:
		//production elements
				N_outputstmt<Environment> * ______outputstmt_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				void Evaluate1(Environment& env) override
		{
			N_stmt<Environment>& stmt = *this;
						{
				

			}
							
			auto&	outputstmt= *______outputstmt_______ptr;
			outputstmt.Evaluate1(env);
							
						delete ______outputstmt_______ptr ;
			______outputstmt_______ptr=nullptr;
					}
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_stmt<Environment>&  stmt  = *this;

						
			______outputstmt_______ptr = ( N_outputstmt<Environment>* ) phraseStack.top();
			auto& outputstmt = *______outputstmt_______ptr;
			phraseStack.pop();
			
			


						{
				

			}
						

			

			
			
			
						

			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P3_stmt()
		{
			delete ______outputstmt_______ptr;
					}
	};
}
