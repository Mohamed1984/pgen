



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P3_boolexpr:  N_boolexpr
	{
		//production elements
				public N_boolexpr boolexpr_1;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_boolexpr boolexpr = this;
						{
				

			}
										boolexpr_1.Evaluate1(env);
							
			
			boolexpr_1 = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_boolexpr  boolexpr  = this;

						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 boolexpr_1 = ( N_boolexpr ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			


						{
				
	boolexpr.var=boolexpr_1.var;

			}
						
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}



