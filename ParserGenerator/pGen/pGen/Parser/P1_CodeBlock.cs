

  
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
	
	class P1_CodeBlock:  N_CodeBlock
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_CodeBlock  CodeBlock  = this;

			
			
	CodeBlock.IsEmpty=true;
	CodeBlock.Code="";


			
			
			
			
			
			return 0;
		}


		public override int GetPopNum()
        {
            return 0;
        }
	}
}

