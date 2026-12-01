

  
	using ParserGenerator;
	using System.Collections;
	using ParserGenerator.SemanticAnalysisToolSet;
	using ParserGenerator.LexicalAnalysisToolSet;
	using ParserGenerator.SyntaxAnalysisToolSet;


using System;
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;
//using AttributeVertex = Utilities.WeightedVertex<Parser.SyntaxAnalyzer.EvaluateAttribute>;

namespace Parser
{
    abstract class NonTerminal : ParseElement
    {
        //this property will be implemented in each nonterminal class
        abstract public NonTerminalTypes NonTerminalType
        {
            get;
        }
        public override ELEMENT_TYPE Type
        {
            get
            {
                return ELEMENT_TYPE.NONTERMINAL;
            }
        }
        //declare nonterminal attributes here

        //fill nonterminal structure and do after detection processing
        //returns number of items to pop from stack
        public virtual int OnParse(Stack<ParseElement> phraseStack, Environment env, NonTerminal baseNT  )
		{
            return 0; 
        }

		
        public virtual int GetPopNum()
        {
            return 0;
        }
        //define virtual functions here that will evaluate the synthesized attributes

        public delegate void EvaluateAttribute(Environment env); 

        //define delegate vetex variables here that will carry references to evaluators of 
        //synthesized & inherited attributes they are in the form WeightedVertex<delegate type>
    }
    public enum NonTerminalTypes
    {
	 NT_AttributeDecl,
	 NT_AttributeDecls,
	 NT_AttributeInstDecl,
	 NT_AttributeInstDeclBase,
	 NT_AttributeInstDecls,
	 NT_AttributeType,
	 NT_ClassFullName,
	 NT_CodeBlock,
	 NT_DependecyRelation,
	 NT_DependecyRelations,
	 NT_ErrorProductionContent,
	 NT_ErrorProductionDecl,
	 NT_ErrorProductionDecls,
	 NT_ErrorProductionExp,
	 NT_ErrorProductionHead,
	 NT_ErrorProductionTerm,
	 NT_ErrorProductionTerms,
	 NT_ErrorSection,
	 NT_Goal,
	 NT_HeadSection,
	 NT_LeftAssociationSetting,
	 NT_NTName,
	 NT_PrecSetting,
	 NT_ProductionAttributeDecls,
	 NT_ProductionContent,
	 NT_ProductionDecl,
	 NT_ProductionDecls,
	 NT_ProductionExp,
	 NT_ProductionHead,
	 NT_ProductionsSection,
	 NT_ProductionTerm,
	 NT_ProductionTerms,
	 NT_RegAction,
	 NT_RegActions,
	 NT_RegExpActionsSection,
	 NT_RegExpDecl,
	 NT_RegExpDecls,
	 NT_RegExpDeclsSection,
	 NT_RegularExpression,
	 NT_RegularExpressionItem,
	 NT_RightAssociationSetting,
	 NT_Setting,
	 NT_SettingsDecls,
	 NT_SettingsSection,
	 NT_StringList,
	 NT_TerminalList,
	 NT_TypeId,
		}
}


