

  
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
	
	class P_ProductionContent:  N_ProductionContent
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ProductionContent  ProductionContent  = this;

						 N_ProductionTerms  ProductionTerms = ( N_ProductionTerms ) phraseStack.Pop();
			
			
	ProductionContent.Prod=new Production(null,false);
	foreach(ParseElementBase e in ProductionTerms.TermList){
		ProductionContent.Prod.ProdElements.Add(e);
	}
	ProductionContent.Prod.prodType=ProdType.Normal;


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

