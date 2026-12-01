



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_outputstmt:  N_outputstmt
	{
		//production elements
				public N_varName varName;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_outputstmt outputstmt = this;
			
			
			varName = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_outputstmt  outputstmt  = this;

						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 varName = ( N_varName ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			


						{
				
	env.emitter.Output(varName.Name);

			}
						
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}



