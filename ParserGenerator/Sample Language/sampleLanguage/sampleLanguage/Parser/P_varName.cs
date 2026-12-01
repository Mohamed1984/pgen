



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_varName:  N_varName
	{
		//production elements
				public Terminal id;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_varName  varName  = this;

						 id = ( Terminal ) phraseStack.Pop();
			
			
	string newLex=new string(id.LexVal);
	Name=newLex;


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}



