



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_declsection:  N_declsection
	{
		//production elements
				public N_decls decls;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_declsection  declsection  = this;

						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 decls = ( N_decls ) phraseStack.Pop();
			
			


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}



