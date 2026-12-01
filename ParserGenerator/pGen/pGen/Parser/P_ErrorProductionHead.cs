

  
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
	
	class P_ErrorProductionHead:  N_ErrorProductionHead
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ErrorProductionHead  ErrorProductionHead  = this;

						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 N_ErrorProductionExp  ErrorProductionExp = ( N_ErrorProductionExp ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 Terminal  Id = ( Terminal ) phraseStack.Pop();
			
			
	env.CurProdBaseNT = env.GetProductionBaseNT(Id.LexVal,true,Id.LineNo);
	env.CurProdList=ErrorProductionExp.ProductionList;
	ErrorProductionHead.LineNo=Id.LineNo;


			
			
			
			
			
			return 4;
		}


		public override int GetPopNum()
        {
            return 4;
        }
	}
}

