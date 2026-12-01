



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P2_stmt:  N_stmt
	{
		//production elements
				public N_whilestmt whilestmt;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_stmt stmt = this;
						{
				

			}
										whilestmt.Evaluate1(env);
							
			
			whilestmt = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_stmt  stmt  = this;

						 whilestmt = ( N_whilestmt ) phraseStack.Pop();
			
			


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



