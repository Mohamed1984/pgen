

  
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
	
	class P1_RegAction:  N_RegAction
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_RegAction  RegAction  = this;

						 N_CodeBlock  CodeBlock = ( N_CodeBlock ) phraseStack.Pop();
						 Terminal  Id = ( Terminal ) phraseStack.Pop();
			
			
	if(CodeBlock.IsEmpty==false){
		env.ProcessTokenAction(Id.LexVal,CodeBlock.Code,Id.LineNo);
	}
	else
	{
		env.ProcessTokenAction(Id.LexVal,env.tokenActionString,Id.LineNo);
	}


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

