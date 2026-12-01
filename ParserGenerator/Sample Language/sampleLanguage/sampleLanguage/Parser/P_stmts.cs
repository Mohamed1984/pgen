



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_stmts:  N_stmts
	{
		//production elements
				public N_stmts stmts_1;
				public N_stmt stmt;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_stmts stmts = this;
						{
				

			}
										stmts_1.Evaluate1(env);
										{
				

			}
										stmt.Evaluate1(env);
							
			
			stmts_1 = null ;
			
			stmt = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_stmts  stmts  = this;

						 stmt = ( N_stmt ) phraseStack.Pop();
						 stmts_1 = ( N_stmts ) phraseStack.Pop();
			
			


						{
				

			}
						
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}



