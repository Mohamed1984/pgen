



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P3_expr:  N_expr
	{
		//production elements
				public N_expr expr_1;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_expr expr = this;
						{
				

			}
										expr_1.Evaluate1(env);
							
			
			expr_1 = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_expr  expr  = this;

						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 expr_1 = ( N_expr ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			


						{
				
	expr.var=expr_1.var;

			}
						
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}



