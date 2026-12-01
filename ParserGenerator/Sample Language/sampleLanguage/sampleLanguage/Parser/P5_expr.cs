



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P5_expr:  N_expr
	{
		//production elements
				public N_operand operand;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_expr expr = this;
			
			
			operand = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_expr  expr  = this;

						 operand = ( N_operand ) phraseStack.Pop();
			
			
	expr.var=operand.var;


						{
				
	

			}
						
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}



