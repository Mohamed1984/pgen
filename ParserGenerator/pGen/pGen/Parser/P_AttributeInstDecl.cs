

  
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
	
	class P_AttributeInstDecl:  N_AttributeInstDecl
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_AttributeInstDecl  AttributeInstDecl  = this;

						 N_AttributeDecl  AttributeDecl = ( N_AttributeDecl ) phraseStack.Pop();
			
			
	AttributeInstDecl.Value=env.ProcessAttributeInstDecl(AttributeDecl.AttrNTName,AttributeDecl.AttrName,AttributeDecl.NTOcIndex,AttributeDecl.TypeName,false,AttributeDecl.LineNo);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

