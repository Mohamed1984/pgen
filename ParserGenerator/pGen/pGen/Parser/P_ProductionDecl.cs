

  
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
	
	class P_ProductionDecl:  N_ProductionDecl
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_ProductionDecl  ProductionDecl  = this;

						 N_DependecyRelations  DependecyRelations = ( N_DependecyRelations ) phraseStack.Pop();
						 N_CodeBlock  CodeBlock = ( N_CodeBlock ) phraseStack.Pop();
						 N_ProductionAttributeDecls  ProductionAttributeDecls = ( N_ProductionAttributeDecls ) phraseStack.Pop();
						 N_ProductionHead  ProductionHead = ( N_ProductionHead ) phraseStack.Pop();
			
			
	env.AddProductionDecl(CodeBlock.Code,ProductionHead.LineNo);


			
			
			
			
			
			return 4;
		}


		public override int GetPopNum()
        {
            return 4;
        }
	}
}

