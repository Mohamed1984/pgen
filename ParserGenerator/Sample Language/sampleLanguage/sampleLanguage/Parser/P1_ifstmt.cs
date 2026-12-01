



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P1_ifstmt:  N_ifstmt
	{
		//production elements
				public N_boolexpr boolexpr;
				public N_stmts stmts;
				public N_stmts stmts_1;
				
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
										{
				

			}
										stmts_1.Evaluate1(env);
							
			
			boolexpr = null ;
			
			stmts = null ;
			
			stmts_1 = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ifstmt  ifstmt  = this;

						 Terminal  _5 = ( Terminal ) phraseStack.Pop();
						 Terminal  _4 = ( Terminal ) phraseStack.Pop();
						 Terminal  _3 = ( Terminal ) phraseStack.Pop();
						 stmts_1 = ( N_stmts ) phraseStack.Pop();
						 Terminal  _2 = ( Terminal ) phraseStack.Pop();
						 stmts = ( N_stmts ) phraseStack.Pop();
						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 boolexpr = ( N_boolexpr ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			


						{
				
	int nextAddress=env.emitter.GetAddress();
	env.emitter.GotoSetAddress(branchIndex2,nextAddress);

			}
									{
				
	branchIndex=env.emitter.GetAddress();
	env.emitter.IfNotGoto(boolexpr.var);

			}
									{
				
	branchIndex2=env.emitter.GetAddress();
	env.emitter.Goto();
	env.emitter.IfNotGotoSetAddress(branchIndex,branchIndex2+1);

			}
						
			
			
			
			
			return 9;
		}


		public override int GetPopNum()
        {
            return 9;
        }
	}
}



