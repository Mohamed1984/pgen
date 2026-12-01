



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_stmt:  N_stmt
	{
		//production elements
				public N_assignstmt assignstmt;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_stmt stmt = this;
						{
				

			}
										assignstmt.Evaluate1(env);
							
			
			assignstmt = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_stmt  stmt  = this;

						 assignstmt = ( N_assignstmt ) phraseStack.Pop();
			
			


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



