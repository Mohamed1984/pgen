

  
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
	
	class P_AttributeInstDecls:  N_AttributeInstDecls
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_AttributeInstDecls  AttributeInstDecls  = this;

						 N_AttributeInstDecl  AttributeInstDecl = ( N_AttributeInstDecl ) phraseStack.Pop();
			
			
	AttributeInstDecls.ValueList=new List<AttributeInstance>();
	AttributeInstDecls.ValueList.Add(AttributeInstDecl.Value);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

