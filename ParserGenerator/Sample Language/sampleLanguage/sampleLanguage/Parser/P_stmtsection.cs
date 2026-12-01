



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_stmtsection:  N_stmtsection
	{
		//production elements
				public N_stmts stmts;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_stmtsection  stmtsection  = this;

						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 stmts = ( N_stmts ) phraseStack.Pop();
			
			


						{
				

			}
									stmts.Evaluate1(env);
							
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}



