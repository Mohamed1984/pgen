

module;

export module Parser:P_inputdecl;

export import :Terminal;
export import :NonTerminal;
import :N_inputdecl;
import :DiGraph;

		import :N_type;
				import :N_varName;
		

import :N_varName;


import :N_type;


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
	class P_inputdecl final: public N_inputdecl<Environment>
	{
		public:
		//production elements
				N_type<Environment> * ______type_______ptr=nullptr;
				N_varName<Environment> * ______varName_______ptr=nullptr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		int OnParse(stack<ParseElement*>& phraseStack,Environment& env,NonTerminal<Environment>& baseNT ) override
		{
			N_inputdecl<Environment>&  inputdecl  = *this;

						 auto& _1 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
						
			______varName_______ptr = ( N_varName<Environment>* ) phraseStack.top();
			auto& varName = *______varName_______ptr;
			phraseStack.pop();
						
			______type_______ptr = ( N_type<Environment>* ) phraseStack.top();
			auto& type = *______type_______ptr;
			phraseStack.pop();
						 auto& _0 = *( Terminal* ) phraseStack.top();  
			phraseStack.pop();
			
			
	switch(type.typeName)
	{
	case VarType::Number:
			NumberVar& newVar=*new NumberVar();
			newVar.initialValue=0;
			if(env.symTable.LookUp(varName.Name)!=nullptr)
			{
				env.ErrReporter.AddError(type.LineNo,ERROR_TYPE::SEMANTIC,std::format("identifier {} is already declared",UTFConversions::to_string(varName.Name)));
			}
			else
			{
				env.symTable.Add(varName.Name,&newVar);
				env.emitter.Input(varName.Name);
			}
			break;
	}


			

			

			
			
			
						 
			delete &_1;  
												 
			delete &_0;  
			

						delete ______type_______ptr ;
			______type_______ptr=nullptr;
						delete ______varName_______ptr ;
			______varName_______ptr=nullptr;
			
			return 4;
		}


		int GetPopNum() override
        {
            return 4;
        }

		virtual ~P_inputdecl()
		{
			delete ______varName_______ptr;
			delete ______type_______ptr;
					}
	};
}
