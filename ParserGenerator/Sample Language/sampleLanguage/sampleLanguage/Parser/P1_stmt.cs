



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P1_stmt:  N_stmt
	{
		//production elements
				public N_ifstmt ifstmt;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_stmt stmt = this;
						{
				

			}
										ifstmt.Evaluate1(env);
							
			
			ifstmt = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_stmt  stmt  = this;

						 ifstmt = ( N_ifstmt ) phraseStack.Pop();
			
			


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



