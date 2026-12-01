

module;

export module Parser:P_operand;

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
	class P_operand final: public N_operand<Environment>
	{
		public:
		//production elements
				Terminal * ______id_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_operand<Environment>&  operand  = *this;

						
			______id_______ptr = ( Terminal* ) phraseStack.top();
			auto& id = *______id_______ptr;
			phraseStack.pop();
			
			
	char* str=new char[id.LexValLength];
	//for(int i=0;i<id.LexValLength;i++)
		//str[i]=id.LexVal[i];
	operand.var=u32string(id.LexVal,id.LexValLength);
	if(env.symTable.LookUp(operand.var)==nullptr)
		env.ErrReporter.AddError(id.LineNo,ERROR_TYPE::SEMANTIC,std::format("undeclared identifier {}",UTFConversions::to_string(operand.var)));
	delete[] str;


			

			

			
			
			
						

						delete ______id_______ptr ;
			______id_______ptr=nullptr;
			
			return 1;
		}


		int GetPopNum() override
        {
            return 1;
        }

		virtual ~P_operand()
		{
			delete ______id_______ptr;
					}
	};
}
