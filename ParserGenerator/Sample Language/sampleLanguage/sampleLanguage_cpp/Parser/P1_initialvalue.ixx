

module;

export module Parser:P1_initialvalue;

export import :Terminal;
export import :NonTerminal;
import :N_initialvalue;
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
	class P1_initialvalue final: public N_initialvalue<Environment>
	{
		public:
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_initialvalue<Environment>&  initialvalue  = *this;

			
			
	initialvalue.value=0;


			

			

			
			
			
			

			
			return 0;
		}


		int GetPopNum() override
        {
            return 0;
        }

		virtual ~P1_initialvalue()
		{
					}
	};
}
