

  
	using ParserGenerator;
	using System.Collections;
	using ParserGenerator.SemanticAnalysisToolSet;
	using ParserGenerator.LexicalAnalysisToolSet;
	using ParserGenerator.SyntaxAnalysisToolSet;

  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	
	class P1_Setting:  N_Setting
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_Setting  Setting  = this;

						 N_LeftAssociationSetting  LeftAssociationSetting = ( N_LeftAssociationSetting ) phraseStack.Pop();
			
			

			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

