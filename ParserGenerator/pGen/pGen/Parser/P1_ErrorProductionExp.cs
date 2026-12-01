

  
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
	
	class P1_ErrorProductionExp:  N_ErrorProductionExp
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ErrorProductionExp  ErrorProductionExp  = this;

						 N_ErrorProductionContent  ErrorProductionContent = ( N_ErrorProductionContent ) phraseStack.Pop();
			
			
	ErrorProductionExp.ProductionList=new List<Production>();
	ErrorProductionExp.ProductionList.Add(ErrorProductionContent.Prod);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

