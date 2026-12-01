

  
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
	
	class P2_ErrorProductionContent:  N_ErrorProductionContent
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ErrorProductionContent  ErrorProductionContent  = this;

						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			
	ErrorProductionContent.Prod=new Production(null,false);

	ErrorProductionContent.Prod.ProdElements.Add(env.ErrorTerminal);

	ErrorProductionContent.Prod.prodType=ProdType.ErrorReduce;


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

