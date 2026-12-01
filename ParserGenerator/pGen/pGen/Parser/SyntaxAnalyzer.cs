

  
	using ParserGenerator;
	using System.Collections;
	using ParserGenerator.SemanticAnalysisToolSet;
	using ParserGenerator.LexicalAnalysisToolSet;
	using ParserGenerator.SyntaxAnalysisToolSet;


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
                            inlineTokenMap["Id"] = TOKENS.Id;
                            inlineTokenMap["Ws"] = TOKENS.Ws;
                            inlineTokenMap["Number"] = TOKENS.Number;
                            inlineTokenMap["NewLine"] = TOKENS.NewLine;
                            inlineTokenMap["HexLetter"] = TOKENS.HexLetter;
                            inlineTokenMap["String"] = TOKENS.String;
                            inlineTokenMap["Code"] = TOKENS.Code;
                            inlineTokenMap["Comment"] = TOKENS.Comment;
                            inlineTokenMap["##"] = TOKENS._0;
                            inlineTokenMap["RegExpressions"] = TOKENS._1;
                            inlineTokenMap["##!"] = TOKENS._2;
                            inlineTokenMap["="] = TOKENS._3;
                            inlineTokenMap[";"] = TOKENS._4;
                            inlineTokenMap["/"] = TOKENS._5;
                            inlineTokenMap["^"] = TOKENS._6;
                            inlineTokenMap["("] = TOKENS._7;
                            inlineTokenMap[")"] = TOKENS._8;
                            inlineTokenMap["*"] = TOKENS._9;
                            inlineTokenMap["+"] = TOKENS._10;
                            inlineTokenMap["?"] = TOKENS._11;
                            inlineTokenMap["|"] = TOKENS._12;
                            inlineTokenMap["RegExpression Actions"] = TOKENS._13;
                            inlineTokenMap["Error"] = TOKENS._14;
                            inlineTokenMap["Productions"] = TOKENS._15;
                            inlineTokenMap["@Nothing"] = TOKENS._16;
                            inlineTokenMap[">"] = TOKENS._17;
                            inlineTokenMap[","] = TOKENS._18;
                            inlineTokenMap["."] = TOKENS._19;
                            inlineTokenMap[":"] = TOKENS._20;
                            inlineTokenMap["<"] = TOKENS._21;
                            inlineTokenMap["["] = TOKENS._22;
                            inlineTokenMap["]"] = TOKENS._23;
                            inlineTokenMap["&"] = TOKENS._24;
                            inlineTokenMap["_"] = TOKENS._25;
                            inlineTokenMap["::"] = TOKENS._26;
                            inlineTokenMap["-->"] = TOKENS._27;
                            inlineTokenMap["Head Code"] = TOKENS._28;
                            inlineTokenMap["Settings"] = TOKENS._29;
                            inlineTokenMap["#Prec"] = TOKENS._30;
                            inlineTokenMap["#Left"] = TOKENS._31;
                            inlineTokenMap["#Right"] = TOKENS._32;
                            inlineTokenMap["Error Handling"] = TOKENS._33;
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
		
		public void OnErrDependecyRelation_2 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_DependecyRelation DependecyRelation = new N_DependecyRelation ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_DependecyRelation );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"Wrong dependecy relation!!");



            phraseStack.Push(DependecyRelation );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrDependecyRelation_3 (Environment env)
        {
         
						N_CodeBlock CodeBlock = (N_CodeBlock) phraseStack.Pop(); 
			stateStack.Pop();
						N_AttributeInstDecls AttributeInstDecls = (N_AttributeInstDecls) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						N_AttributeInstDeclBase AttributeInstDeclBase = (N_AttributeInstDeclBase) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal _0 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_DependecyRelation DependecyRelation = new N_DependecyRelation ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_DependecyRelation );

            env.ErrorFlag= true;


            
	env.ReportError(_0.LineNo,ERROR_TYPE.SYNTAX,"Missing ';' at end of prouction attribute dependecy relation?");



            phraseStack.Push(DependecyRelation );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrGoal_8 (Environment env)
        {
         
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_Goal Goal = new N_Goal ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_Goal );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"unexpected token "+new string(Error.LexVal));



            phraseStack.Push(Goal );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrPrecSetting_1 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_PrecSetting PrecSetting = new N_PrecSetting ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_PrecSetting );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"Wrong precedency specification !!");



            phraseStack.Push(PrecSetting );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrProductionAttributeDecls_2 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_ProductionAttributeDecls ProductionAttributeDecls = new N_ProductionAttributeDecls ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_ProductionAttributeDecls );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"Wrong attribute declarations !!");



            phraseStack.Push(ProductionAttributeDecls );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrProductionAttributeDecls_3 (Environment env)
        {
         
						N_AttributeDecls AttributeDecls = (N_AttributeDecls) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal _0 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_ProductionAttributeDecls ProductionAttributeDecls = new N_ProductionAttributeDecls ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_ProductionAttributeDecls );

            env.ErrorFlag= true;


            
	env.ReportError(_0.LineNo,ERROR_TYPE.SYNTAX,"Missing semicolon at end of production attributes declaration?");



            phraseStack.Push(ProductionAttributeDecls );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrProductionHead_1 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_ProductionHead ProductionHead = new N_ProductionHead ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_ProductionHead );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"Wrong production head structure!!");



            phraseStack.Push(ProductionHead );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrProductionHead_2 (Environment env)
        {
         
						N_CodeBlock CodeBlock = (N_CodeBlock) phraseStack.Pop(); 
			stateStack.Pop();
						N_ProductionExp ProductionExp = (N_ProductionExp) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal _0 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Id = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_ProductionHead ProductionHead = new N_ProductionHead ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_ProductionHead );

            env.ErrorFlag= true;


            
	env.ReportError(Id.LineNo,ERROR_TYPE.SYNTAX,"Missing semicolon at end of production head?");



            phraseStack.Push(ProductionHead );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrProductionsSection_2 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_ProductionsSection ProductionsSection = new N_ProductionsSection ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_ProductionsSection );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"Wrong productions section structure!!");



            phraseStack.Push(ProductionsSection );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrRegExpActionsSection_1 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_RegExpActionsSection RegExpActionsSection = new N_RegExpActionsSection ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_RegExpActionsSection );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"Wrong regular expression actions structure structure!!");



            phraseStack.Push(RegExpActionsSection );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrRegExpDecl_2 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_RegExpDecl RegExpDecl = new N_RegExpDecl ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_RegExpDecl );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"Wrong regular expression specification");



            phraseStack.Push(RegExpDecl );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrRegExpDecl_3 (Environment env)
        {
         
						Terminal _2 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						N_RegularExpression RegularExpression_1 = (N_RegularExpression) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						N_RegularExpression RegularExpression = (N_RegularExpression) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal _0 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Id = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_RegExpDecl RegExpDecl = new N_RegExpDecl ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_RegExpDecl );

            env.ErrorFlag= true;


            
	env.ReportError(Id.LineNo,ERROR_TYPE.SYNTAX,"Missing semicolon at end of regular expression declaration?");



            phraseStack.Push(RegExpDecl );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrRegExpDeclsSection_1 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_RegExpDeclsSection RegExpDeclsSection = new N_RegExpDeclsSection ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_RegExpDeclsSection );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"Wrong regular expression section structure!!");



            phraseStack.Push(RegExpDeclsSection );



            stateStack.Push(gotoState);

           
        }

		
		public void OnErrTerminalList_4 (Environment env)
        {
         
						Terminal _1 = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
						Terminal Error = (Terminal) phraseStack.Pop(); 
			stateStack.Pop();
			            

			N_TerminalList TerminalList = new N_TerminalList ();

            int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes.NT_TerminalList );

            env.ErrorFlag= true;


            
	env.ReportError(Error.LineNo,ERROR_TYPE.SYNTAX,"Wrong terminal list!!");



            phraseStack.Push(TerminalList );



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
 2, 5, 9, 15, 24, 39, 41, 43, 60, 66,
 67, 68, 111, 162,        };
	}
}
