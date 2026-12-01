

  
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
	
	class P_TerminalList:  N_TerminalList
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_TerminalList  TerminalList  = this;

						 Terminal  String = ( Terminal ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 N_TerminalList  TerminalList_1 = ( N_TerminalList ) phraseStack.Pop();
			
			
	TerminalElement e=env.GetSettingsTerminalByString(String.LexVal,String.LineNo);
	TerminalList_1.ValueList.Add(e);
	TerminalList.ValueList=TerminalList_1.ValueList;


			
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}

