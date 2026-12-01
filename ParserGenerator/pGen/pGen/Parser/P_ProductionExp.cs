

  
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
	
	class P_ProductionExp:  N_ProductionExp
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ProductionExp  ProductionExp  = this;

						 N_ProductionContent  ProductionContent = ( N_ProductionContent ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 N_ProductionExp  ProductionExp_1 = ( N_ProductionExp ) phraseStack.Pop();
			
			
	ProductionExp_1.ProductionList.Add(ProductionContent.Prod);
	ProductionExp.ProductionList=ProductionExp_1.ProductionList;


			
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}

