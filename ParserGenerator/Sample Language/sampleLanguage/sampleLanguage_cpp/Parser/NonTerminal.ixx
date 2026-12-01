



export module Parser:NonTerminal;

export import :ParseElement;
export import :EnvironmentBase;
import :DiGraph;
export import :WeightedVertex;

import std;
using namespace std;
using namespace ParserUtilities;


import std;
import SampleLang;
using namespace std;
import Conversions;


namespace Parser
{
	enum NonTerminalTypes
    {
	 NT_assignstmt,
	 NT_boolexpr,
	 NT_decl,
	 NT_decls,
	 NT_declsection,
	 NT_expr,
	 NT_Goal,
	 NT_ifstmt,
	 NT_initialvalue,
	 NT_inputdecl,
	 NT_operand,
	 NT_outputstmt,
	 NT_relexpr,
	 NT_stmt,
	 NT_stmts,
	 NT_stmtsection,
	 NT_type,
	 NT_vardecl,
	 NT_varName,
	 NT_whilestmt,
		};
	
    template<EnvironmentBase Environment>
    class NonTerminal : public ParseElement
    {
    public:
        //this property will be implemented in each nonterminal class
        virtual NonTerminalTypes GetNonTerminalType()=0;

        ELEMENT_TYPE GetType() override
        {

            return ELEMENT_TYPE::NONTERMINAL;
        }
        //declare nonterminal attributes here

        //fill nonterminal structure and do after detection processing
        //returns number of items to pop from stack
        
        virtual int OnParse(stack<ParseElement*>& phraseStack, Environment& env, NonTerminal<Environment>& baseNT)
        {
            return 0;
        }


        virtual int GetPopNum()
        {
            return 0;
        }

        //define virtual functions here that will evaluate the synthesized attributes

        using EvaluateAttribute= void (NonTerminal<Environment>::*)(Environment& env);
        using AVertex= WeightedVertex<pair<NonTerminal<Environment>*, EvaluateAttribute>>;

        //define delegate vetex variables here that will carry references to evaluators of 
        //synthesized & inherited attributes they are in the form WeightedVertex<delegate type>
    };
}
