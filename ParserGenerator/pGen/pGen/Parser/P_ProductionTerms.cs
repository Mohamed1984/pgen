

  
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
	
	class P_ProductionTerms:  N_ProductionTerms
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ProductionTerms  ProductionTerms  = this;

						 N_ProductionTerm  ProductionTerm = ( N_ProductionTerm ) phraseStack.Pop();
						 N_ProductionTerms  ProductionTerms_1 = ( N_ProductionTerms ) phraseStack.Pop();
			
			
	ProductionTerms_1.TermList.Add(ProductionTerm.ParseTerm);
	ProductionTerms.TermList=ProductionTerms_1.TermList;


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

