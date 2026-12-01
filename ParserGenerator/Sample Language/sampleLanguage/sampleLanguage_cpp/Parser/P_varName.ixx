

module;

export module Parser:P_varName;

export import :Terminal;
export import :NonTerminal;
import :N_varName;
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
	class P_varName final: public N_varName<Environment>
	{
		public:
		//production elements
				Terminal * ______id_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_varName<Environment>&  varName  = *this;

						
			______id_______ptr = ( Terminal* ) phraseStack.top();
			auto& id = *______id_______ptr;
			phraseStack.pop();
			
			
	u32string newLex{id.LexVal,(unsigned int)id.LexValLength};
	varName.Name=newLex;


			

			

			
			
			
						

						delete ______id_______ptr ;
			______id_______ptr=nullptr;
			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P_varName()
		{
			delete ______id_______ptr;
					}
	};
}
