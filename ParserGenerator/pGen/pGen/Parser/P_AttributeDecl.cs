

  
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
	
	class P_AttributeDecl:  N_AttributeDecl
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_AttributeDecl  AttributeDecl  = this;

						 Terminal  Id = ( Terminal ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 N_NTName  NTName = ( N_NTName ) phraseStack.Pop();
			
			
	AttributeDecl.AttrNTName=NTName.Name;
	AttributeDecl.NTOcIndex=NTName.OcIndex;
	AttributeDecl.TypeName=null;
	AttributeDecl.AttrName=new string(Id.LexVal);
	AttributeDecl.LineNo=Id.LineNo;


			
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}

