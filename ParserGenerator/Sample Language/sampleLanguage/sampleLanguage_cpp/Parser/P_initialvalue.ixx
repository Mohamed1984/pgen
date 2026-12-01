

module;

export module Parser:P_initialvalue;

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
	class P_initialvalue final: public N_initialvalue<Environment>
	{
		public:
		//production elements
				Terminal * ______num_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_initialvalue<Environment>&  initialvalue  = *this;

						
			______num_______ptr = ( Terminal* ) phraseStack.top();
			auto& num = *______num_______ptr;
			phraseStack.pop();
						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
			
			
	initialvalue.value=std::stof(UTFConversions::to_string(u32string(num.LexVal,num.LexValLength)));


			

			

			
			
			
									 
			delete &_0;  
			

						delete ______num_______ptr ;
			______num_______ptr=nullptr;
			
			return 2;
		}


		int GetPopNum() override
        {
            return 2;
        }

		virtual ~P_initialvalue()
		{
			delete ______num_______ptr;
					}
	};
}
