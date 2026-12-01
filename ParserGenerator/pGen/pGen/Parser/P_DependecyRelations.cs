

  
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
	
	class P_DependecyRelations:  N_DependecyRelations
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_DependecyRelations  DependecyRelations  = this;

						 N_DependecyRelation  DependecyRelation = ( N_DependecyRelation ) phraseStack.Pop();
						 N_DependecyRelations  DependecyRelations_1 = ( N_DependecyRelations ) phraseStack.Pop();
			
			

			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

