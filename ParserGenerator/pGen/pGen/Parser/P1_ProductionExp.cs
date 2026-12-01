

  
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
	
	class P1_ProductionExp:  N_ProductionExp
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ProductionExp  ProductionExp  = this;

						 N_ProductionContent  ProductionContent = ( N_ProductionContent ) phraseStack.Pop();
			
			
	ProductionExp.ProductionList=new List<Production>();
	ProductionExp.ProductionList.Add(ProductionContent.Prod);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

