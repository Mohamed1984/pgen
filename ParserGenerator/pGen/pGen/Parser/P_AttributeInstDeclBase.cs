

  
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
	
	class P_AttributeInstDeclBase:  N_AttributeInstDeclBase
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_AttributeInstDeclBase  AttributeInstDeclBase  = this;

						 N_AttributeDecl  AttributeDecl = ( N_AttributeDecl ) phraseStack.Pop();
			
			
	AttributeInstDeclBase.Value=env.ProcessAttributeInstDecl(AttributeDecl.AttrNTName,AttributeDecl.AttrName,AttributeDecl.NTOcIndex,AttributeDecl.TypeName,true,AttributeDecl.LineNo);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

