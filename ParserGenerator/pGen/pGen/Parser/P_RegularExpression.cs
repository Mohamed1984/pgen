

  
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
	
	class P_RegularExpression:  N_RegularExpression
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_RegularExpression  RegularExpression  = this;

						 N_RegularExpressionItem  RegularExpressionItem = ( N_RegularExpressionItem ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 N_RegularExpression  RegularExpression_1 = ( N_RegularExpression ) phraseStack.Pop();
			
			
	RegularExpression.NodeValue = new OrNode();
    RegularExpression.NodeValue.LeftNode = RegularExpression_1.NodeValue;
    RegularExpression.NodeValue.RightNode = RegularExpressionItem.NodeValue;


			
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}

