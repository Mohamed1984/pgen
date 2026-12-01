
module;

#include <cassert>

export module Parser:SyntaxAnalyzer;

import :LexicalAnalyzer;
export import :N_Goal;
import :GotoTable;
import :ActionTable;
import :DiGraphAsList;

import std;

using namespace std;

using namespace ParserUtilities;


import std;
import SampleLang;
using namespace std;
import Conversions;



namespace Parser
{
   
    export class ErrorException : public exception
        {
        public:
            ErrorException(string errDesc)
                :exception(errDesc.c_str())
            {
            }
        };

    template<std::ranges::forward_range InRng,EnvironmentBase Environment>
    requires std::is_same_v<char32_t, std::ranges::range_value_t<InRng>>
    class SyntaxAnalyzer final
    {
        public:
        SyntaxAnalyzer()
        {
						                inlineTokenMap[u"_ERROR"] = TOKENS::_ERROR;
                            inlineTokenMap[u"_EOF"] = TOKENS::_EOF;
                            inlineTokenMap[u"ws"] = TOKENS::ws;
                            inlineTokenMap[u"num"] = TOKENS::num;
                            inlineTokenMap[u"id"] = TOKENS::id;
                            inlineTokenMap[u"EOL"] = TOKENS::EOL;
                            inlineTokenMap[u"%"] = TOKENS::_0;
                            inlineTokenMap[u";"] = TOKENS::_1;
                            inlineTokenMap[u"number"] = TOKENS::_2;
                            inlineTokenMap[u":="] = TOKENS::_3;
                            inlineTokenMap[u"input"] = TOKENS::_4;
                            inlineTokenMap[u"if"] = TOKENS::_5;
                            inlineTokenMap[u"then"] = TOKENS::_6;
                            inlineTokenMap[u"end"] = TOKENS::_7;
                            inlineTokenMap[u"else"] = TOKENS::_8;
                            inlineTokenMap[u"while"] = TOKENS::_9;
                            inlineTokenMap[u"do"] = TOKENS::_10;
                            inlineTokenMap[u"output"] = TOKENS::_11;
                            inlineTokenMap[u"&&"] = TOKENS::_12;
                            inlineTokenMap[u"||"] = TOKENS::_13;
                            inlineTokenMap[u"!"] = TOKENS::_14;
                            inlineTokenMap[u"("] = TOKENS::_15;
                            inlineTokenMap[u")"] = TOKENS::_16;
                            inlineTokenMap[u"=="] = TOKENS::_17;
                            inlineTokenMap[u">"] = TOKENS::_18;
                            inlineTokenMap[u"<"] = TOKENS::_19;
                            inlineTokenMap[u"!="] = TOKENS::_20;
                            inlineTokenMap[u"+"] = TOKENS::_21;
                            inlineTokenMap[u"-"] = TOKENS::_22;
                            inlineTokenMap[u"*"] = TOKENS::_23;
                            inlineTokenMap[u"/"] = TOKENS::_24;
            		}
		
        
        N_Goal<Environment>* AnalyzeSyntax(InRng& code,Environment& env)
        {
            la.Init(code);
            while (stateStack.empty() == false)
                stateStack.pop();
            while (phraseStack.empty() == false)
                phraseStack.pop();
            stateStack.push(0);
            auto tokPtr =&la.GetToken(env);
            auto errorRecoveryMode = false;
            int errorStackOffset = 0;
            while (true)
            {
                const Action* ac = actionTable.GetAction(stateStack.top(), tokPtr->TokenType);
                switch (ac->GetActionType())
                {
                    case ACTION_TYPE::Shift:
                    {
                        phraseStack.push(tokPtr);
                        ShiftAction& sa = *(ShiftAction*)ac;
                        stateStack.push(sa.ShiftState);
                        tokPtr = &la.GetToken(env);
                        if (errorRecoveryMode)
                            errorStackOffset++;
                    }
                        break;
                    case ACTION_TYPE::Accept:
                    {
                        auto goal = (N_Goal<Environment>*)phraseStack.top();
                        phraseStack.pop();

                        delete tokPtr;

                        return goal;
                    }
                    case ACTION_TYPE::Reduce:
                    {
                        ReduceAction* ra = (ReduceAction*)ac;
                        NonTerminal<Environment>* nt = (NonTerminal<Environment>*)ra->CreateNonTerminal();
                        int popnum;

                        if (env.GetErrorFlag() == false)
                            popnum = nt->OnParse(phraseStack, env, *nt   );
                        else
                        {
                            popnum = nt->GetPopNum();
                            for (int i = 0; i < popnum; i++)
                            {
                                delete phraseStack.top();
                                phraseStack.pop();
                            }
                        }

                        for (int i = 0; i < popnum; i++)
                            stateStack.pop();

                        int gotoState = gotoTable.Goto(stateStack.top(), nt->GetNonTerminalType());
                        phraseStack.push(nt);
                        stateStack.push(gotoState);
                        if (errorRecoveryMode)
                            errorStackOffset -= popnum - 1;
                    }
                        break;
                    
                    case ACTION_TYPE::ErrorReduce:
                    {
                        //must be in error recovery state
                        assert(errorRecoveryMode == true);
                            //"illegal ErrorReduce", "Error reduction can occur only in error recovery mode");
                        errorRecoveryMode = false;
                        ErrorReduceAction<Environment>* erAction = (ErrorReduceAction<Environment>*)ac;
                        erAction->ErrRoutine(phraseStack,stateStack,env);
                   }
                        break;
                    case ACTION_TYPE::ErrorPatternReduce:
                        //if (errorRecoveryMode == false)
                        {
                            ErrorPatternReduceAction<Environment>* epr =
                                (ErrorPatternReduceAction<Environment>*)ac;
                            epr->ErrRoutine(phraseStack,stateStack,env);
                            break;
                        }
                    case ACTION_TYPE::Error:
                    env.SetErrorFlag(true);
                    if (errorRecoveryMode == false)
                    {
                        while (phraseStack.empty()==false)
                        {
                            int state = stateStack.top();
                            if (std::binary_search(&syncList[0], &syncList[91], state))
                                break;
                            
                            delete phraseStack.top();
                            phraseStack.pop();
                            stateStack.pop();
                        }
                        errorRecoveryMode = true;
                        //push error keyword
                        tokPtr->TokenType = TOKENS::_ERROR;
                        errorStackOffset = -1;
                    }
                    else
                    {
                        for (int i = 0; i < errorStackOffset; i++)
                        {
                            stateStack.pop();
                            delete phraseStack.top();
                            phraseStack.pop();
                        }
                        //assert(phraseStack.top->TokenType == TOKENS::_ERROR);
						//if direct double error simply skip the current input token
						if (errorStackOffset == 0 && tokPtr->TokenType != TOKENS::_EOF)//Error token is on top of stack// && tokPtr->TokenType!=TOKENS::_EOF)
						{
                            delete tokPtr;
                            tokPtr = &la.GetToken(env);
                        }
						else if (errorStackOffset < 0 && tokPtr->TokenType != TOKENS::_EOF)//we are at start of stack - no error token - try starting again
						{
							errorRecoveryMode = false;
                            delete tokPtr;
							tokPtr = &la.GetToken(env);
						}
						else if(errorStackOffset>0 && tokPtr->TokenType != TOKENS::_EOF
							|| errorStackOffset>=0 && tokPtr->TokenType==TOKENS::_EOF && phraseStack.size()>1)//we made some shifts/reductions then error again
						{//or we shifted the error terminal and had eof
							//assert(phraseStack.top()-> == TOKENS::_ERROR);
							//remove the error token
							delete phraseStack.top();
                            phraseStack.pop();
							stateStack.pop();
							//if we are at synchronizing state remove till
							//the previous synchronizing state
							//remove synchronizing state then
							//remove till preceding synchronizing state
							while (phraseStack.empty() == false)
							{
								delete phraseStack.top();
                                phraseStack.pop();
								stateStack.pop();
								int state = stateStack.top();
								if (std::binary_search(&syncList[0], &syncList[91], state))
									break;
							}
							//now insert error token
							tokPtr->TokenType = TOKENS::_ERROR;
							errorStackOffset = -1;
						}
						else//if eof and we have empty phrase stack or error eof pattern
						{
                            delete tokPtr;
                            //delete any remaining on the phrase stack
                            while (phraseStack.empty() == false)
                            {
                                delete phraseStack.top();
                                phraseStack.pop();
                                stateStack.pop();
                            }
							throw ErrorException("unexpected end of file");
						}
                    }
                    break;
                }
            }
        }
        /*private string getTokenName(TOKENS tokenID)
        {
			int tokIndex=Array.BinarySearch(tokensIDs,tokenID);
			return tokensNames[tokIndex];
        }*/

        //private void popFromPhraseStack()
        //{
        //    delete phraseStack.top();
        //    phraseStack.pop();
        //}

        public:

				private:
        LexicalAnalyzer<InRng> la;
        stack<ParseElement*> phraseStack;
        stack<int> stateStack;
        inline const static ActionTable<Environment> actionTable;
        static GotoTable gotoTable;
        const int ERROR_MAX = 40; 
        //Environment* envPtr;

		map<u16string, TOKENS> inlineTokenMap;
        
		//error states
        //must be sorted
		const static inline int syncList[91]{
		 0,
 2, 3, 12, 20, 21, 32, 40, 41, 45, 46,
 57, 58, 59, 60, 61, 62, 63, 64, 65, 66,
 67, 68, 78, 79, 80, 81, 82, 83, 84, 85,
 86, 94, 95, 96, 97, 104, 110, 115, 119, 127,
 128, 133, 134, 135, 136, 137, 138, 139, 140, 141,
 142, 147, 155, 159, 167, 168, 178, 179, 180, 181,
 184, 185, 186, 187, 193, 195, 204, 209, 217, 218,
 219, 220, 226, 241, 243, 244, 246, 247, 248, 249,
 260, 261, 266, 267, 275, 276, 279, 282, 286, 289,
        };
	};


    //put error routines here
		
        template<EnvironmentBase Environment>
		void OnErrdecl_2 (stack<ParseElement*>& phraseStack, stack<int>& stateStack, Environment& env)
        {
         
						Terminal& _1 = *(Terminal*) phraseStack.top(); 
            phraseStack.pop();
			stateStack.pop();
						Terminal& Error = *(Terminal*) phraseStack.top(); 
            phraseStack.pop();
			stateStack.pop();
			            

			auto& decl = *new N_decl<Environment> ();

            int gotoState = GotoTable::Goto(stateStack.top(),NonTerminalTypes::NT_decl );

            env.SetErrorFlag(true);


            
	env.ErrReporter.AddError(Error.LineNo,ERROR_TYPE::LEXICAL,"Unexpected end of declaration");



            phraseStack.push(&decl );



            stateStack.push(gotoState);

           delete &_1; 
		   delete &Error; 
		           }

		
        template<EnvironmentBase Environment>
		void OnErrexpr_6 (stack<ParseElement*>& phraseStack, stack<int>& stateStack, Environment& env)
        {
         
						Terminal& _1 = *(Terminal*) phraseStack.top(); 
            phraseStack.pop();
			stateStack.pop();
						Terminal& Error = *(Terminal*) phraseStack.top(); 
            phraseStack.pop();
			stateStack.pop();
			            

			auto& expr = *new N_expr<Environment> ();

            int gotoState = GotoTable::Goto(stateStack.top(),NonTerminalTypes::NT_expr );

            env.SetErrorFlag(true);


            
	env.ErrReporter.AddError(Error.LineNo,ERROR_TYPE::LEXICAL,"Unexpected end of expression");



            phraseStack.push(&expr );



            stateStack.push(gotoState);

           delete &_1; 
		   delete &Error; 
		           }

		
        template<EnvironmentBase Environment>
		void OnErrstmt_4 (stack<ParseElement*>& phraseStack, stack<int>& stateStack, Environment& env)
        {
         
						Terminal& _1 = *(Terminal*) phraseStack.top(); 
            phraseStack.pop();
			stateStack.pop();
						Terminal& Error = *(Terminal*) phraseStack.top(); 
            phraseStack.pop();
			stateStack.pop();
			            

			auto& stmt = *new N_stmt<Environment> ();

            int gotoState = GotoTable::Goto(stateStack.top(),NonTerminalTypes::NT_stmt );

            env.SetErrorFlag(true);


            
	env.ErrReporter.AddError(Error.LineNo,ERROR_TYPE::LEXICAL,"Unexpected end of statement");



            phraseStack.push(&stmt );



            stateStack.push(gotoState);

           delete &_1; 
		   delete &Error; 
		           }

		}
