

module;

export module Parser:P1_operand;

export import :Terminal;
export import :NonTerminal;
import :N_operand;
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
	class P1_operand final: public N_operand<Environment>
	{
		public:
		//production elements
				Terminal * ______num_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_operand<Environment>&  operand  = *this;

						
			______num_______ptr = ( Terminal* ) phraseStack.top();
			auto& num = *______num_______ptr;
			phraseStack.pop();
			
			
	operand.var=env.NewNumVarName();
	NumberVar& numVar=*new NumberVar();
	//char* str=new char[num.LexValLength];
	//for(int i=0;i<num.LexValLength;i++)
		//str[i]=num.LexVal[i];
	numVar.initialValue=std::stof(UTFConversions::to_string(u32string(num.LexVal,num.LexValLength)));
	env.symTable.Add(operand.var,&numVar);


			

			

			
			
			
						

						delete ______num_______ptr ;
			______num_______ptr=nullptr;
			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P1_operand()
		{
			delete ______num_______ptr;
					}
	};
}
