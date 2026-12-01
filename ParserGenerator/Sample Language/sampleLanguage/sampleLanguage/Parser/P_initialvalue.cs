



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_initialvalue:  N_initialvalue
	{
		//production elements
				public Terminal num;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_initialvalue  initialvalue  = this;

						 num = ( Terminal ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			
	value=float.Parse(new string(num.LexVal));


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}



