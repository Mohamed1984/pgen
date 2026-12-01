

  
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
	
	class P_ErrorProductionExp:  N_ErrorProductionExp
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ErrorProductionExp  ErrorProductionExp  = this;

						 N_ErrorProductionContent  ErrorProductionContent = ( N_ErrorProductionContent ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 N_ErrorProductionExp  ErrorProductionExp_1 = ( N_ErrorProductionExp ) phraseStack.Pop();
			
			
	ErrorProductionExp_1.ProductionList.Add(ErrorProductionContent.Prod);
	ErrorProductionExp.ProductionList=ErrorProductionExp_1.ProductionList;


			
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}

