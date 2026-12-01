

  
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
	
	class P1_AttributeInstDecls:  N_AttributeInstDecls
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_AttributeInstDecls  AttributeInstDecls  = this;

						 N_AttributeInstDecl  AttributeInstDecl = ( N_AttributeInstDecl ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 N_AttributeInstDecls  AttributeInstDecls_1 = ( N_AttributeInstDecls ) phraseStack.Pop();
			
			
	AttributeInstDecls_1.ValueList.Add(AttributeInstDecl.Value);
	AttributeInstDecls.ValueList=AttributeInstDecls_1.ValueList;


			
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}

