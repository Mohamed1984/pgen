

  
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
	
	class P7_RegularExpressionItem:  N_RegularExpressionItem
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_RegularExpressionItem  RegularExpressionItem  = this;

						 N_RegularExpressionItem  RegularExpressionItem_2 = ( N_RegularExpressionItem ) phraseStack.Pop();
						 N_RegularExpressionItem  RegularExpressionItem_1 = ( N_RegularExpressionItem ) phraseStack.Pop();
			
			
	RegularExpressionItem.NodeValue = new ConNode();
    RegularExpressionItem.NodeValue.LeftNode = RegularExpressionItem_1.NodeValue;
    RegularExpressionItem.NodeValue.RightNode = RegularExpressionItem_2.NodeValue;


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

