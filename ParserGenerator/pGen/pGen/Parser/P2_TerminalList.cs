

  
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
	
	class P2_TerminalList:  N_TerminalList
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_TerminalList  TerminalList  = this;

						 Terminal  String = ( Terminal ) phraseStack.Pop();
			
			
	TerminalList.ValueList=new List<TerminalElement>();
	TerminalElement e=env.GetSettingsTerminalByString(String.LexVal,String.LineNo);
	TerminalList.ValueList.Add(e);


			
			
			
			
			
			return 1;
		}


		public override int GetPopNum()
        {
            return 1;
        }
	}
}

