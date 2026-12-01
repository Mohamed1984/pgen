

  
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
	
	class P4_AttributeType:  N_AttributeType
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_AttributeType  AttributeType  = this;

						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 N_AttributeType  AttributeType_1 = ( N_AttributeType ) phraseStack.Pop();
			
			
	AttributeType.TypeName=AttributeType_1.TypeName+"&";


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

