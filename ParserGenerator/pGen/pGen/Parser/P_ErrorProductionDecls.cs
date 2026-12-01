

  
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
	
	class P_ErrorProductionDecls:  N_ErrorProductionDecls
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ErrorProductionDecls  ErrorProductionDecls  = this;

						 N_ErrorProductionDecl  ErrorProductionDecl = ( N_ErrorProductionDecl ) phraseStack.Pop();
						 N_ErrorProductionDecls  ErrorProductionDecls_1 = ( N_ErrorProductionDecls ) phraseStack.Pop();
			
			

			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

