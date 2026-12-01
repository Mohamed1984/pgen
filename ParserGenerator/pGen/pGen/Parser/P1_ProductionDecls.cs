

  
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
	
	class P1_ProductionDecls:  N_ProductionDecls
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ProductionDecls  ProductionDecls  = this;

						 N_ProductionDecl  ProductionDecl = ( N_ProductionDecl ) phraseStack.Pop();
						 N_ProductionDecls  ProductionDecls_1 = ( N_ProductionDecls ) phraseStack.Pop();
			
			

			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

