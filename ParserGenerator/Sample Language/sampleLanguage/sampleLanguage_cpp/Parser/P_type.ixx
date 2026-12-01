

module;

export module Parser:P_type;

export import :Terminal;
export import :NonTerminal;
import :N_type;
import :DiGraph;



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
	class P_type final: public N_type<Environment>
	{
		public:
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_type<Environment>&  type  = *this;

						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
			
			
	type.typeName=VarType::Number;


			

			

			
			
			
						 
			delete &_0;  
			

			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P_type()
		{
					}
	};
}
