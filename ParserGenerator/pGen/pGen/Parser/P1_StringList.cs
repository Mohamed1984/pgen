

  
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
	
	class P1_StringList:  N_StringList
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_StringList  StringList  = this;

						 Terminal  String = ( Terminal ) phraseStack.Pop();
						 N_StringList  StringList_1 = ( N_StringList ) phraseStack.Pop();
			
			
	char[] newList=new char[StringList_1.Value.Length+String.LexVal.Length];
	StringList_1.Value.CopyTo(newList,0);
	String.LexVal.CopyTo(newList,StringList_1.Value.Length);
	StringList.Value=newList;


			
			
			
			
			
			return 2;
		}


		public override int GetPopNum()
        {
            return 2;
        }
	}
}

