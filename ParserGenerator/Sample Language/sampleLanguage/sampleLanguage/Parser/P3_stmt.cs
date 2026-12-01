



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P3_stmt:  N_stmt
	{
		//production elements
				public N_outputstmt outputstmt;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_stmt stmt = this;
						{
				

			}
										outputstmt.Evaluate1(env);
							
			
			outputstmt = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_stmt  stmt  = this;

						 outputstmt = ( N_outputstmt ) phraseStack.Pop();
			
			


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



