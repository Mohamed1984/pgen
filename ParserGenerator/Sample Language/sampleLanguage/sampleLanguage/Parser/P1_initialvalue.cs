



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P1_initialvalue:  N_initialvalue
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_initialvalue  initialvalue  = this;

			
			
	value=0;


			
			
			
			
			
			return 0;
		}


		public override int GetPopNum()
        {
            return 0;
        }
	}
}



