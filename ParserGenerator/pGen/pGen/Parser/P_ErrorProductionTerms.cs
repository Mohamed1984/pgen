

  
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
	
	class P_ErrorProductionTerms:  N_ErrorProductionTerms
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ErrorProductionTerms  ErrorProductionTerms  = this;

						 N_ErrorProductionTerm  ErrorProductionTerm = ( N_ErrorProductionTerm ) phraseStack.Pop();
						 N_ErrorProductionTerms  ErrorProductionTerms_1 = ( N_ErrorProductionTerms ) phraseStack.Pop();
			
			
	ErrorProductionTerms_1.TermList.Add(ErrorProductionTerm.ParseTerm);
	ErrorProductionTerms.TermList=ErrorProductionTerms_1.TermList;


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

