



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P1_stmts:  N_stmts
	{
		//production elements
				public N_stmt stmt;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_stmts stmts = this;
						{
				

			}
										stmt.Evaluate1(env);
							
			
			stmt = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_stmts  stmts  = this;

						 stmt = ( N_stmt ) phraseStack.Pop();
			
			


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



