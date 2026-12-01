

  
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
	
	class P5_RegularExpressionItem:  N_RegularExpressionItem
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_RegularExpressionItem  RegularExpressionItem  = this;

						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 N_RegularExpressionItem  RegularExpressionItem_1 = ( N_RegularExpressionItem ) phraseStack.Pop();
			
			
	RegularExpressionItem.NodeValue = new ConNode();
    StarNode s = new StarNode();
    s.LeftNode = RegularExpressionItem_1.NodeValue;
            
    RegularExpressionItem.NodeValue.LeftNode = RegularExpressionItem_1.NodeValue.Clone();
    RegularExpressionItem.NodeValue.RightNode = s;
                


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

