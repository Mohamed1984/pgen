

  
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
	
	class P_ErrorProductionDecl:  N_ErrorProductionDecl
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ErrorProductionDecl  ErrorProductionDecl  = this;

						 N_CodeBlock  CodeBlock = ( N_CodeBlock ) phraseStack.Pop();
						 N_ErrorProductionHead  ErrorProductionHead = ( N_ErrorProductionHead ) phraseStack.Pop();
			
			
	env.AddProductionDecl(CodeBlock.Code,ErrorProductionHead.LineNo);


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

