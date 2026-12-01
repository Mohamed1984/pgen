

  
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
	
	class P1_ErrorProductionTerms:  N_ErrorProductionTerms
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ErrorProductionTerms  ErrorProductionTerms  = this;

						 N_ErrorProductionTerm  ErrorProductionTerm = ( N_ErrorProductionTerm ) phraseStack.Pop();
			
			
	ErrorProductionTerms.TermList=new List<ParseElementBase>();
	ErrorProductionTerms.TermList.Add(ErrorProductionTerm.ParseTerm);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

