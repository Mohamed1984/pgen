



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_vardecl:  N_vardecl
	{
		//production elements
				public N_type type;
				public N_varName varName;
				public N_initialvalue initialvalue;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_vardecl  vardecl  = this;

						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 initialvalue = ( N_initialvalue ) phraseStack.Pop();
						 varName = ( N_varName ) phraseStack.Pop();
						 type = ( N_type ) phraseStack.Pop();
			
			
	switch(type.typeName)
	{
		case VarType.Number:
			NumberVar newVar=new NumberVar();
			newVar.initialValue=initialvalue.value;
			if(env.symTable.LookUp(varName.Name)!=null)
			{
				env.ErrReporter.AddError(type.LineNo,ERROR_TYPE.SEMANTIC,"identifier "+varName.Name+" is already declared");
			}
			else
				env.symTable.Add(varName.Name,newVar);
			break;
	}


			
			
			
			
			
			return 4;
		}


		public override int GetPopNum()
        {
            return 4;
        }
	}
}



