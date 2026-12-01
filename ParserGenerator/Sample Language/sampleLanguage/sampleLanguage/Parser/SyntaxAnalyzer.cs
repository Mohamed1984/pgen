



using System;  
using System.Collections.Generic; 
using System.Text;
using ParserUtilities;
using System.Diagnostics;
using System.IO;
using AttributeVertex = ParserUtilities.WeightedVertex<Parser.NonTerminal.EvaluateAttribute>;


namespace Parser
{
    class SyntaxAnalyzer
    {
        public SyntaxAnalyzer()
        {
            actionTable = new ActionTable(this);
						                inlineTokenMap["_ERROR"] = TOKENS._ERROR;
                            inlineTokenMap["_EOF"] = TOKENS._EOF;
                            inlineTokenMap["ws"] = TOKENS.ws;
                            inlineTokenMap["num"] = TOKENS.num;
                            inlineTokenMap["id"] = TOKENS.id;
                            inlineTokenMap["EOL"] = TOKENS.EOL;
                            inlineTokenMap["%"] = TOKENS._0;
                            inlineTokenMap[";"] = TOKENS._1;
                            inlineTokenMap["number"] = TOKENS._2;
                            inlineTokenMap[":="] = TOKENS._3;
                            inlineTokenMap["input"] = TOKENS._4;
                            inlineTokenMap["if"] = TOKENS._5;
                            inlineTokenMap["then"] = TOKENS._6;
                            inlineTokenMap["end"] = TOKENS._7;
                            inlineTokenMap["else"] = TOKENS._8;
                            inlineTokenMap["while"] = TOKENS._9;
                            inlineTokenMap["do"] = TOKENS._10;
                            inlineTokenMap["output"] = TOKENS._11;
                            inlineTokenMap["&&"] = TOKENS._12;
                            inlineTokenMap["||"] = TOKENS._13;
                            inlineTokenMap["!"] = TOKENS._14;
                            inlineTokenMap["("] = TOKENS._15;
                            inlineTokenMap[")"] = TOKENS._16;
                            inlineTokenMap["=="] = TOKENS._17;
                            inlineTokenMap[">"] = TOKENS._18;
                            inlineTokenMap["<"] = TOKENS._19;
                            inlineTokenMap["!="] = TOKENS._20;
                            inlineTokenMap["+"] = TOKENS._21;
                            inlineTokenMap["-"] = TOKENS._22;
                            inlineTokenMap["*"] = TOKENS._23;
                            inlineTokenMap["/"] = TOKENS._24;
            		}
		
        public N_Goal AnalyzeSyntax(TextReader code,Environment env)
        {
            la.Init(code);
            stateStack.Clear();
            phraseStack.Clear();
            stateStack.Push(0);
            var tok = la.GetToken(env);
            var errorRecoveryMode = false;
            int errorStackOffset = 0;
            while (true)
            {
                Action ac = actionTable.GetAction(stateStack.Peek(), tok.TokenType);
                switch (ac.ActionType)
                {
                    case ACTION_TYPE.Shift:
                        phraseStack.Push(tok);
                        ShiftAction sa = (ShiftAction)ac;
                        stateStack.Push(sa.ShiftState);
                        tok = la.GetToken(env);
                        if (errorRecoveryMode)
                            errorStackOffset++;
                        break;
                    case ACTION_TYPE.Accept:
                        return (N_Goal)phraseStack.Pop();

                    case ACTION_TYPE.Reduce:
                        ReduceAction ra = (ReduceAction)ac;
                        NonTerminal nt = ra.CreateNonTerminal();
                        int popnum;

                        if (env.ErrorFlag == false)
                            popnum = nt.OnParse(phraseStack, env, nt  );
                        else
                        {
                            popnum = nt.GetPopNum();
                            for (int i = 0; i < popnum; i++)
                                phraseStack.Pop();
                        }

                        for (int i = 0; i < popnum; i++)
                            stateStack.Pop();

                        int gotoState = gotoTable.Goto(stateStack.Peek(), nt.NonTerminalType);
                        phraseStack.Push(nt);
                        stateStack.Push(gotoState);
                        if (errorRecoveryMode)
                            errorStackOffset -= popnum - 1;
                        break;
                    case ACTION_TYPE.ErrorReduce:
                        //must be in error recovery state
                        Debug.Assert(errorRecoveryMode == true,
                            "illegal ErrorReduce", "Error reduction can occur only in error recovery mode");
                        errorRecoveryMode = false;
                        ErrorReduceAction erAction = (ErrorReduceAction)ac;
                        erAction.ErrRoutine(env);
                        break;
                    case ACTION_TYPE.ErrorPatternReduce:
						env.ErrorFlag=true;
                        {
                            ErrorPatternReduceAction epr =
                                (ErrorPatternReduceAction)ac;



                            epr.ErrRoutine(env);
                        }
                        break;
					case ACTION_TYPE.Error:
                        env.ErrorFlag=true;
                        if (errorRecoveryMode == false)
                        {
                            while (phraseStack.Count > 0)
                            {
                                int state = stateStack.Peek();
                                if (Array.BinarySearch(syncList, state) >= 0)
                                    break;
                                phraseStack.Pop();
                                stateStack.Pop();
                            }
                            errorRecoveryMode = true;
                            //push error keyword
                            tok.TokenType = TOKENS._ERROR;
                            errorStackOffset = -1;
                        }
                        else
                        {
                            for (int i = 0; i < errorStackOffset; i++)
                            {
                                stateStack.Pop();
                                phraseStack.Pop();
                            }
                            //assert(phraseStack.top->TokenType == TOKENS::_ERROR);
                            //if direct double error simply skip the current input token
                            if (errorStackOffset == 0 && tok.TokenType != TOKENS._EOF)//Error token is on top of stack// && tokPtr->TokenType!=TOKENS::_EOF)
                                tok = la.GetToken(env);
                            else if (errorStackOffset < 0 && tok.TokenType != TOKENS._EOF)//we are at start of stack - no error token - try starting again
                            {
                                errorRecoveryMode = false;
                                tok = la.GetToken(env);
                            }
                            else if (errorStackOffset > 0 && tok.TokenType != TOKENS._EOF
                                || errorStackOffset >= 0 && tok.TokenType == TOKENS._EOF && phraseStack.Count > 1)//we made some shifts/reductions then error again
                            {//or we shifted the error terminal and had eof
                             //assert(phraseStack.top()-> == TOKENS::_ERROR);
                             //remove the error token
                                phraseStack.Pop();
                                stateStack.Pop();
                                //if we are at synchronizing state remove till
                                //the previous synchronizing state
                                //remove synchronizing state then
                                //remove till preceding synchronizing state
                                while (phraseStack.Count>0)
                                {
                                    phraseStack.Pop();
                                    stateStack.Pop();
                                    int state = stateStack.Peek();
                                    if (Array.BinarySearch(syncList, state) >= 0)
                                        break;
                                }
                                //now insert error token
                                tok.TokenType = TOKENS._ERROR;
                                errorStackOffset = -1;
                            }
                            else//if eof and we have empty phrase stack or error eof pattern
                            {
                                throw new ErrorException("unexpected end of file");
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

        //put error routines here
		
		public void OnErrdecl_2 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_decl decl = new N_decl ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_decl );

            env.ErrorFlag= true;


            



            phraseStack.Push(decl );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrexpr_6 (Environment env)
        {
         
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_expr expr = new N_expr ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_expr );

            env.ErrorFlag= true;


            



            phraseStack.Push(expr );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrstmt_4 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_stmt stmt = new N_stmt ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_stmt );

            env.ErrorFlag= true;


            



            phraseStack.Push(stmt );



            stateStack.Push(gotoState);

           
        }

		


				private LexicalAnalyzer la = new LexicalAnalyzer();
        private Stack<ParseElement> phraseStack = new Stack<ParseElement>();
        private Stack<int> stateStack = new Stack<int>();
        private ActionTable actionTable;
        private GotoTable gotoTable = new GotoTable();
        private const int ERROR_MAX = 40;
        private Environment env = null;

		private SortedDictionary<string, TOKENS> inlineTokenMap = new SortedDictionary<string, TOKENS>();
        
		//error states
        //must be sorted
		private int[] syncList = new int[]{
		 0,
 2, 3, 12, 20, 21, 32, 40, 41, 45, 46,
 57, 58, 59, 60, 61, 62, 63, 64, 65, 66,
 67, 68, 77, 78, 79, 80, 81, 82, 83, 84,
 85, 93, 94, 95, 96, 102, 108, 113, 117, 125,
 126, 131, 132, 133, 134, 135, 136, 137, 138, 139,
 140, 144, 152, 156, 164, 165, 175, 176, 177, 178,
 180, 181, 182, 183, 188, 190, 199, 204, 212, 213,
 214, 215, 220, 235, 237, 238, 240, 241, 242, 243,
 253, 254, 259, 260, 268, 269, 272, 275, 279, 282,
        };
	}
}
