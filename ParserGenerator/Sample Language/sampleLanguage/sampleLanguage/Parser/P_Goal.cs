



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_Goal:  N_Goal
	{
		//production elements
				public N_declsection declsection;
				public N_stmtsection stmtsection;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_Goal  Goal  = this;

						 stmtsection = ( N_stmtsection ) phraseStack.Pop();
						 declsection = ( N_declsection ) phraseStack.Pop();
			
			


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}



