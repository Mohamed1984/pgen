

  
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
	
	class P1_AttributeDecls:  N_AttributeDecls
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_AttributeDecls  AttributeDecls  = this;

						 N_AttributeDecl  AttributeDecl = ( N_AttributeDecl ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 N_AttributeDecls  AttributeDecls_1 = ( N_AttributeDecls ) phraseStack.Pop();
			
			
	env.ProcessAttributeDecl(AttributeDecl.AttrNTName,AttributeDecl.AttrName,AttributeDecl.NTOcIndex,AttributeDecl.TypeName,AttributeDecl.LineNo);


			
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}

