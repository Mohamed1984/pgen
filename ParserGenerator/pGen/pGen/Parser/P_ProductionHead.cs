

  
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
	
	class P_ProductionHead:  N_ProductionHead
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ProductionHead  ProductionHead  = this;

						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 N_ProductionExp  ProductionExp = ( N_ProductionExp ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 Terminal  Id = ( Terminal ) phraseStack.Pop();
			
			
	env.CurProdBaseNT = env.GetProductionBaseNT(Id.LexVal,false,Id.LineNo);
	env.CurProdList=ProductionExp.ProductionList;
	ProductionHead.LineNo=Id.LineNo;


			
			
			
			
			
			return 4;
		}


		public override int GetPopNum()
        {
            return 4;
        }
	}
}

