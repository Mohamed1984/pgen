



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_boolexpr:  N_boolexpr
	{
		//production elements
				public N_boolexpr boolexpr_1;
				public N_boolexpr boolexpr_2;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_boolexpr boolexpr = this;
						{
				

			}
										boolexpr_1.Evaluate1(env);
										{
				

			}
										boolexpr_2.Evaluate1(env);
							
			
			boolexpr_1 = null ;
			
			boolexpr_2 = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_boolexpr  boolexpr  = this;

						 boolexpr_2 = ( N_boolexpr ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 boolexpr_1 = ( N_boolexpr ) phraseStack.Pop();
			
			


						{
				
	boolexpr.var=env.emitter.And(boolexpr_1.var,boolexpr_2.var);

			}
						
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}



