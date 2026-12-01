

  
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
	
	class P_DependecyRelation:  N_DependecyRelation
	{
		//production elements
				
		//runtime evaluation functions
		

		//recursive evaluation functions
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_DependecyRelation  DependecyRelation  = this;

						 N_CodeBlock  CodeBlock = ( N_CodeBlock ) phraseStack.Pop();
						 Terminal  _2 = ( Terminal ) phraseStack.Pop();
						 N_AttributeInstDecls  AttributeInstDecls = ( N_AttributeInstDecls ) phraseStack.Pop();
						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 N_AttributeInstDeclBase  AttributeInstDeclBase = ( N_AttributeInstDeclBase ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
			
			
	DependecyRelation.Value=env.ProcessDependecyRelation(AttributeInstDeclBase.Value, AttributeInstDecls.ValueList,CodeBlock.Code);


			
			
			
			
			
			return 6;
		}


		public override int GetPopNum()
        {
            return 6;
        }
	}
}

