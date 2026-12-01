



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P4_boolexpr:  N_boolexpr
	{
		//production elements
				public N_relexpr relexpr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_boolexpr boolexpr = this;
						{
				

			}
										relexpr.Evaluate1(env);
							
			
			relexpr = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_boolexpr  boolexpr  = this;

						 relexpr = ( N_relexpr ) phraseStack.Pop();
			
			


						{
				
	boolexpr.var=relexpr.var;

			}
						
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}



