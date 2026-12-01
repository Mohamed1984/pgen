



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P1_operand:  N_operand
	{
		//production elements
				public Terminal num;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_operand  operand  = this;

						 num = ( Terminal ) phraseStack.Pop();
			
			
	var=env.NewNumVarName();
	NumberVar numVar=new NumberVar();
	numVar.initialValue=float.Parse(new string(num.LexVal));
	env.symTable.Add(var,numVar);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}



