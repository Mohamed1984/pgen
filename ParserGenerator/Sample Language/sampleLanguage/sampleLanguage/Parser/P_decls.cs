



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_decls:  N_decls
	{
		//production elements
				public N_decls decls_1;
				public N_decl decl;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_decls  decls  = this;

						 decl = ( N_decl ) phraseStack.Pop();
						 decls_1 = ( N_decls ) phraseStack.Pop();
			
			


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}



