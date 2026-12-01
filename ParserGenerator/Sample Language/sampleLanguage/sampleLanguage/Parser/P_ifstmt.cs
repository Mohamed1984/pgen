



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_ifstmt:  N_ifstmt
	{
		//production elements
				public N_boolexpr boolexpr;
				public N_stmts stmts;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_ifstmt ifstmt = this;
						{
				

			}
										boolexpr.Evaluate1(env);
										{
				

			}
										stmts.Evaluate1(env);
							
			
			boolexpr = null ;
			
			stmts = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ifstmt  ifstmt  = this;

						 Terminal  _4 = ( Terminal ) phraseStack.Pop();
						 Terminal  _3 = ( Terminal ) phraseStack.Pop();
						 Terminal  _2 = ( Terminal ) phraseStack.Pop();
						 stmts = ( N_stmts ) phraseStack.Pop();
						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 boolexpr = ( N_boolexpr ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			


						{
				
	int endAddress=env.emitter.GetAddress()+1;
	env.emitter.IfNotGotoSetAddress(branchIndex,endAddress);

			}
									{
				
	branchIndex=env.emitter.GetAddress();
	env.emitter.IfNotGoto(boolexpr.var);
	

			}
									{
				

			}
						
			
			
			
			
			return 7;
		}


		public override int GetPopNum()
        {
            return 7;
        }
	}
}



