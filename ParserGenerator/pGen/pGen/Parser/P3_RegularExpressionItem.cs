

  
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
	
	class P3_RegularExpressionItem:  N_RegularExpressionItem
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_RegularExpressionItem  RegularExpressionItem  = this;

						 Terminal  _2 = ( Terminal ) phraseStack.Pop();
						 N_StringList  StringList = ( N_StringList ) phraseStack.Pop();
						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			
	RegularExpressionItem.NodeValue=env.FormParseTreeOfExclusion(StringList.Value);


			
			
			
			
			
			return 4;
		}


		public override int GetPopNum()
        {
            return 4;
        }
	}
}

