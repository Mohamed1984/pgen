



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_operand:  N_operand
	{
		//production elements
				public Terminal id;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_operand  operand  = this;

						 id = ( Terminal ) phraseStack.Pop();
			
			
	var=new string(id.LexVal);
	if(env.symTable.LookUp(var)==null)
		env.ErrReporter.AddError(id.LineNo,ERROR_TYPE.SEMANTIC,"undeclared identifier "+var);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}



