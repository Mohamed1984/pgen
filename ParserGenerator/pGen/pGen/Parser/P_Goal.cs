

  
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
	
	class P_Goal:  N_Goal
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_Goal  Goal  = this;

						 N_HeadSection  HeadSection = ( N_HeadSection ) phraseStack.Pop();
						 N_SettingsSection  SettingsSection = ( N_SettingsSection ) phraseStack.Pop();
						 N_ErrorSection  ErrorSection = ( N_ErrorSection ) phraseStack.Pop();
						 N_ProductionsSection  ProductionsSection = ( N_ProductionsSection ) phraseStack.Pop();
						 N_RegExpActionsSection  RegExpActionsSection = ( N_RegExpActionsSection ) phraseStack.Pop();
						 N_RegExpDeclsSection  RegExpDeclsSection = ( N_RegExpDeclsSection ) phraseStack.Pop();
			
			
	env.FormCombinedTree();


			
			
			
			
			
			return 6;
		}


		public override int GetPopNum()
        {
            return 6;
        }
	}
}

