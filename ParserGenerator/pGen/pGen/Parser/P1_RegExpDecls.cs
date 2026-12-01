

  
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
	
	class P1_RegExpDecls:  N_RegExpDecls
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_RegExpDecls  RegExpDecls  = this;

						 N_RegExpDecl  RegExpDecl = ( N_RegExpDecl ) phraseStack.Pop();
						 N_RegExpDecls  RegExpDecls_1 = ( N_RegExpDecls ) phraseStack.Pop();
			
			
	env.regList.Add(RegExpDecl.RegName,RegExpDecl.NodeValue);


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

