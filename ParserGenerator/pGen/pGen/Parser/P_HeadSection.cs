

  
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
	
	class P_HeadSection:  N_HeadSection
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_HeadSection  HeadSection  = this;

						 Terminal  _2 = ( Terminal ) phraseStack.Pop();
						 N_CodeBlock  CodeBlock = ( N_CodeBlock ) phraseStack.Pop();
						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			
	env.headCode=CodeBlock.Code;


			
			
			
			
			
			return 4;
		}


		public override int GetPopNum()
        {
            return 4;
        }
	}
}

