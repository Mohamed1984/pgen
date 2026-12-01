

  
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
	
	class P1_RegExpDecl:  N_RegExpDecl
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_RegExpDecl  RegExpDecl  = this;

						 Terminal  _2 = ( Terminal ) phraseStack.Pop();
						 N_RegularExpression  RegularExpression_1 = ( N_RegularExpression ) phraseStack.Pop();
						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 N_RegularExpression  RegularExpression = ( N_RegularExpression ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 Terminal  Id = ( Terminal ) phraseStack.Pop();
			
			
	RegExpDecl.NodeValue=new MarkNode(null);
	RegExpDecl.NodeValue.LeftNode=RegularExpression.NodeValue;
	RegExpDecl.NodeValue.RightNode=RegularExpression_1.NodeValue;
	RegExpDecl.RegName=new string(Id.LexVal);


			
			
			
			
			
			return 6;
		}


		public override int GetPopNum()
        {
            return 6;
        }
	}
}

