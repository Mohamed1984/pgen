

  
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
	
	class P1_ProductionTerms:  N_ProductionTerms
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ProductionTerms  ProductionTerms  = this;

						 N_ProductionTerm  ProductionTerm = ( N_ProductionTerm ) phraseStack.Pop();
			
			
	ProductionTerms.TermList=new List<ParseElementBase>();
	ProductionTerms.TermList.Add(ProductionTerm.ParseTerm);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

