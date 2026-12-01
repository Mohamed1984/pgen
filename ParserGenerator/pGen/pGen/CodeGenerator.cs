using pGen.Properties;
using System.Diagnostics;
using System.Collections.Generic;

using ParserGenerator.LexicalAnalysisToolSet;
using ParserGenerator.SyntaxAnalysisToolSet;
using ParserGenerator.SemanticAnalysisToolSet;
using ParserGenerator.Evaluation;


using ActionTableState = System.Collections.Generic.SortedList<ParserGenerator.SyntaxAnalysisToolSet.TerminalElement, ParserGenerator.SyntaxAnalysisToolSet.Action>;

using GotoTableState = System.Collections.Generic.SortedList<string, int>;

namespace ParserGenerator
{
    public enum OutputLanguage
    {
        Cs,Cpp
    }
    class CodeGenerator
    {
        #region public interface
        public CodeGenerator(Evaluator eval, Parser.Environment environment)
        {
            ev = eval;
            env = environment;
        }
        public void SetOutputLanguage(OutputLanguage outLang)
        {
            OutputLanguage = outLang;
            if (OutputLanguage == OutputLanguage.Cs)
                fileExtension = "cs";
            else if (OutputLanguage == OutputLanguage.Cpp)
                fileExtension = "ixx";
        }
        public OutputLanguage OutputLanguage = OutputLanguage.Cpp;
        //options
        public bool FormParseTree = false;
        public bool FormRecursiveEvaluator = false;
        public bool FormRuntimeEvaluator = false;
        private string fileExtension = string.Empty;
        public CodeFileText[] GetCodeFiles()
        {
            List<CodeFileText> fileList = new List<CodeFileText>
            {
                formTerminalClass(),
                formLexicalAnalyzer(),
                formSyntaxAnalyzer(),
                formActionTable(),
                formGotoTable(),
                formNTBaseClass()
            };
            fileList.AddRange(formNTDerivedClasses());
            fileList.AddRange(formProdClasses());
            fileList.AddRange(formAuxiliaryFiles());
            fileList.Add(formParser());
            return fileList.ToArray();
        }
        #endregion

        #region code generation

        #region parser generation

        protected CodeFileText formParser()
        {
            pGen.CodeGenerator.Csharp.ParserCode gen = new pGen.CodeGenerator.Csharp.ParserCode(OutputLanguage);

            gen.FormRecursiveEvaluator = FormRecursiveEvaluator;
            gen.FormRuntimeEvaluator = FormRuntimeEvaluator;


            //resetTab();
            //resetBuffer();
            //add(Resources.parse1);
            //line();
            //add recursive evaluator calls for the goal
            if (FormRecursiveEvaluator)
            {
                int goalNTIndex = env.NonTerminalList.IndexOfKey("Goal");
                NTEvaluation eval = ev.ntEvalList[goalNTIndex];
                int evalFuncNum = eval.AttributeOrder.Count;
                for (int i = 1; i < evalFuncNum; i++)
                {
                    //line("sret.Evaluate" + i + "(env)");
                    gen.goalEvaluateNums.Add(i);
                }
            }
            //if (FormRuntimeEvaluator)
            //    add(Resources.parse2);
            //line(Resources.parse3);

            //if (FormRuntimeEvaluator)
            //    add(Resources.parse4);
            //incTab();
            //blockEnd();
            CodeFileText file = new CodeFileText();
            file.fileName = "Parser."+fileExtension;
            file.code = gen.TransformText();
            return file;
        }

        #endregion

        #region auxiliary classes
        public CodeFileText[] formAuxiliaryFiles()
        {
            resetTab();
            int fileCount = 12;
            var filelist = new List<CodeFileText>();

            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.ParseElementClass_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.ParseElementClass_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "ParseElement." + fileExtension,
                code = b.ToString()
            });

            //resetBuffer();
            //if (OutputLanguage == OutputLanguage.Cs)
            //    add(Resources.TerminalClass_cs);
            //else if (OutputLanguage == OutputLanguage.Cpp)
            //    add(Resources.TerminalClass_cpp);
            //flist[1].fileName = "Terminal."+fileExtension;;
            //flist[1].code = b.ToString();

            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.EnvironmentBase_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.EnvironmentBase_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "EnvironmentBase." + fileExtension,
                code = b.ToString()
            });



            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.DiGraph_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.DiGraph_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "DiGraph." + fileExtension,
                code = b.ToString()
            });


            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.DiGraphAsList_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.DiGraphAsList_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "DiGraphAsList." + fileExtension,
                code = b.ToString()
            });


            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.Edge_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.Edge_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "Edge." + fileExtension,
                code = b.ToString()
            });

            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.Graph_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.Graph_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "Graph." + fileExtension,
                code = b.ToString()
            });


            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.GraphAsList_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.GraphAsList_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "GraphAsList." + fileExtension,
                code = b.ToString()
            });

            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.GraphException_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.GraphException_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "GraphException." + fileExtension,
            code = b.ToString()
        });



            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.Vertex_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.Vertex_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "Vertex." + fileExtension,
                code = b.ToString()
            });

            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.Visitor_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.Visitor_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "Visitor." + fileExtension,
                code = b.ToString()
            });



            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.WeightedEdge_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.WeightedEdge_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "WeightedEdge." + fileExtension,
                code = b.ToString()
            });

            resetBuffer();
            if (OutputLanguage == OutputLanguage.Cs)
                add(Resources.WeightedVertex_cs);
            else if (OutputLanguage == OutputLanguage.Cpp)
                add(Resources.WeightedVertex_cpp);
            filelist.Add(new CodeFileText
            {
                fileName = "WeightedVertex." + fileExtension,
                code = b.ToString()
            });

            resetBuffer();
            add(Resources.text_conversion);
            if (OutputLanguage == OutputLanguage.Cpp)
                filelist.Add(new CodeFileText
                {
                    fileName = "text_conversion.ixx",
                    code = b.ToString()
                });
            //resetBuffer();
            //add(Resources.ErrorReporter);
            //flist[13].fileName = "ErrorReporter."+fileExtension;;
            //flist[13].code = b.ToString();

            return filelist.ToArray();
        }

        #endregion

        #region lexical analyzer generation
        private CodeFileText formTerminalClass()
        {
            pGen.CodeGenerator.Csharp.Terminal gen = new pGen.CodeGenerator.Csharp.Terminal(OutputLanguage);

            foreach (TerminalElement t in env.TerminalList)
            {

                string tokenString = t.regName;
                if (env.IsInlineTerminal(t))
                    gen.InlineTerminalNames.Add(tokenString);
                else
                    gen.DeclaredTerminalNames.Add(tokenString);
            }

            CodeFileText output = new CodeFileText();
            output.fileName = "Terminal." + fileExtension;
            output.code = gen.TransformText();
            return output;
        }
        private CodeFileText formLexicalAnalyzer()
        {
            pGen.CodeGenerator.Csharp.LexicalAnalyzer gen = new pGen.CodeGenerator.Csharp.LexicalAnalyzer(OutputLanguage);

            gen.env = env;


            //DFAEntryList
            DFAState[] dfa = ev.DFAStates;

            //we will form the DFA table 
            //it consists of matrix of no of states x no of groups
            //groupIdCounter contains no of groups +1
            //we will add extra column for reload state group
            int dfaWidth = ev.groupIdCounter + 1;
            int dfaHeight = dfa.Length;
            int reloadGroupNumber = ev.groupIdCounter;
            int reloadState = dfa.Length;

            //now add mark code indices to mark states
            //state 0 is not mark

            SortedDictionary<int, int[]> markCodeIndices = new SortedDictionary<int, int[]>();

            for (int i = 1; i < dfa.Length; i++)
            {
                DFAState entry = dfa[i];
                //check if it contains marks
                if (entry.MarkCodeIndices.Length > 0)
                {
                    //write code to initialize the array
                    //check if it is normal or accepting or mark accepting
                    //if (entry.Type == DFAStateTypes.NORMAL)
                    //{
                        markCodeIndices[i] = entry.MarkCodeIndices;
                    //}
                }
            }

            gen.markCodeIndices = markCodeIndices;

            //generate user code cases
            int index = 0;
            foreach (TerminalElement t in env.TerminalList)//int i = 0; i < env.TerminalList.Count; i++)
            {
                if (/*t != null &&*/ t.CodeIndex != -1)
                {
                    char[] lexVal = null;
                    if (env.IsInlineTerminal(t))
                    {
                        lexVal = t.Name.ToCharArray();
                    }
                    gen.AddCodeSegment(t, lexVal);
                }
                index++;
            }
            //add the reload char group to conversion table
            ev.ConversionTable[reloadChar] = (byte)reloadGroupNumber;
            gen.conversionTable = ev.ConversionTable;


            //now generate DFA table

            //now form DFA
            int[,] table = new int[dfaHeight, dfaWidth];
            //first row is state 0 ignore it
            for (int i = 1; i < dfa.Length; i++)
            {
                DFAState curState = dfa[i];
                var stateTrans = curState.transitions;
                foreach (char ch in stateTrans.Keys)
                {
                    table[i, ch] = stateTrans[ch];
                }
            }
            //now write the reloadChar group column
            for (int i = 0; i < dfaHeight; i++)
            {
                table[i, reloadGroupNumber] = reloadState;
            }
            //now the DFA is formed write it


            gen.dfaTable = table;

            //now write the DFA state List

            DFAState zeroEntry = new DFAMarkAcceptingState(null, 0);
            zeroEntry.MarkCodeIndices = new int[0];
            dfa[0] = zeroEntry;

            for (int i = 0; i < dfa.Length; i++)
            {
                //DFAEntry entry = (DFAEntry)dfa[i];
                DFAState curState = dfa[i];
                DFAAcceptingState aState;
                switch (curState.Type)
                {
                    case DFAStateTypes.NORMAL:
                        if (curState.MarkCodeIndices.Length > 0)
                        {
                            gen.AddDFAState(pGen.CodeGenerator.Csharp.LexicalAnalyzer.StateTypes.DFAMarkState, 0);
                        }
                        else
                        {
                            gen.AddDFAState(pGen.CodeGenerator.Csharp.LexicalAnalyzer.StateTypes.DFAState, 0);
                        }
                        break;
                    case DFAStateTypes.ACCEPTING:
                        aState = (DFAAcceptingState)curState;
                        if (curState.MarkCodeIndices.Length > 0)
                        {
                            gen.AddDFAState(pGen.CodeGenerator.Csharp.LexicalAnalyzer.StateTypes.DFAAcceptingMarkedState, aState.CodeIndex);

                        }
                        else
                        {
                            gen.AddDFAState(pGen.CodeGenerator.Csharp.LexicalAnalyzer.StateTypes.DFAAcceptingState, aState.CodeIndex);

                        }
                        break;
                    case DFAStateTypes.MARKACCEPTING:
                        aState = (DFAAcceptingState)curState;
                        if (curState.MarkCodeIndices.Length > 0)
                        {
                            gen.AddDFAState(pGen.CodeGenerator.Csharp.LexicalAnalyzer.StateTypes.DFAMarkAcceptingMarkedState, aState.CodeIndex);

                        }
                        else
                        {
                            gen.AddDFAState(pGen.CodeGenerator.Csharp.LexicalAnalyzer.StateTypes.DFAMarkAcceptingState, aState.CodeIndex);
                        }
                        break;
                }

            }

            gen.reloadState = reloadState;


            string hexStr = string.Format("{0:X}", (int)reloadChar);
            gen.reloadCharStr = hexStr;


            hexStr = string.Format("{0:X}", (int)Parser.Environment.EOF);
            gen.eofCharStr = "" + hexStr;

            //now add token names
            List<string> tokenStrings = new List<string>();
            index = 0;
            foreach (TerminalElement t in env.TerminalList)
            {

                //if (t != null)
                //{
                string tokenString = t.regName;
                tokenStrings.Add(tokenString);

                index++;
            }
            gen.tokenStrings = tokenStrings.ToArray();


            CodeFileText output = new CodeFileText();
            output.fileName = "LexicalAnalyzer." + fileExtension;
            output.code = gen.TransformText();
            return output;
        }

        #endregion

        #region syntax analyzer generation


        private CodeFileText formSyntaxAnalyzer()
        {
            pGen.CodeGenerator.Csharp.SyntaxAnalyzer gen = new pGen.CodeGenerator.Csharp.SyntaxAnalyzer(OutputLanguage);


            gen.env = env;


            gen.FormRuntimeEvaluator = FormRuntimeEvaluator;

            //add inlineTokens array

            foreach (TerminalElement t in env.TerminalList)
            {
                gen.inlineTokenMap.Add(new KeyValuePair<string, string>(t.Name, t.regName));
            }

            //now start to write error routines
            for (int i = 0; i < env.NonTerminalList.Count; i++)
            {
                for (int j = 0; j < env.NonTerminalList.Values[i].ProductionList.Count; j++)
                {
                    Production prod = env.NonTerminalList.Values[i].ProductionList[j];
                    if (prod.prodType != ProdType.Normal)
                    {
                        writeErrorRoutine(gen, prod);
                    }
                }
            }
            //if (FormRuntimeEvaluator)
            //    line(Resources.sa4);
            //line(Resources.sa5);
            //line("private int[] syncList = new int[]{");
            //setTab(9);
            //line();
            for (int i = 0; i < ev.syncStateList.Count; i++)
            {
                gen.syncStateList.Add(ev.syncStateList[i]);

                //add("" + ev.syncStateList[i] + ",");
                //if (i % 10 == 0) line();
            }
            //eat(1);
            //add("};");
            //line();
            //setTab(2);
            
            CodeFileText output = new CodeFileText();
            output.fileName = "SyntaxAnalyzer."+fileExtension;
            output.code = gen.TransformText();
            return output;
        }

        private void writeErrorRoutine(pGen.CodeGenerator.Csharp.SyntaxAnalyzer gen, Production p)
        {

            List<KeyValuePair<string, string>> popList = new List<KeyValuePair<string, string>>();
            writeErrorProductionPops(p, popList);

            NonTerminalElement nt = (NonTerminalElement)p.NonTerminal;

            gen.AddErrorRoutine(errRoutineName(p), nt.Name, p.AssocCode, popList);
        }

        //private void writeErrorRoutine1(Production p)
        //{
        //    line("public void " + errRoutineName(p) + "()");
        //    line("{");
        //    incTab();
        //    writeErrorProductionPops1(p);

        //    NonTerminalElement nt = (NonTerminalElement)p.NonTerminal;

        //    line(ntType(nt) + " " + nt.Name + "= new " + ntType(nt) + "();");

        //    line("int gotoState = gotoTable.Goto(stateStack.Peek(),NonTerminalTypes." + ntEnumName(p.NonTerminal) + ");");

        //    line("env.ErrorFlag= true;");


        //    line(p.AssocCode);


        //    line("phraseStack.Push(" + nt.Name + ");");



        //    line("stateStack.Push(gotoState);");

        //    decTab();
        //    line("}");
        //    line();
        //}

        private void writeErrorProductionPops(Production p, List<KeyValuePair<string, string>> popList)
        {
            for (int i = p.ProdElements.Count - 1; i >= 0; i--)
            {
                //writeProductionPop(p, i, true, true);

                Debug.Assert(i < p.ProdElements.Count, "invalid production element index");
                ParseElementBase pe = p.ProdElements[i];
                int OcIndex = 0;
                switch (pe.Type)
                {
                    case ELEMENT_TYPE.TERMINAL:
                        TerminalElement t = (TerminalElement)pe;
                        OcIndex = p.GetOccurenceIndex(i);

                        if (env.IsInlineTerminal(t) == false)
                        {
                            popList.Add(new KeyValuePair<string, string>("Terminal", t.regName + "" + numPostFix(OcIndex)));
                        }
                        else
                        {
                            if (t.CodeIndex == -1)//the error terminal
                            {
                                popList.Add(new KeyValuePair<string, string>("Terminal", "Error"));
                            }
                            else
                            {
                                int inlineTokenOcIndex = getInlineTokenOcIndex(p, i);
                                popList.Add(new KeyValuePair<string, string>("Terminal", "_" + inlineTokenOcIndex));
                            }
                        }

                        break;
                    case ELEMENT_TYPE.NONTERMINAL:
                        NonTerminalElement nt = (NonTerminalElement)pe;
                        OcIndex = p.GetOccurenceIndex(i);
                        popList.Add(new KeyValuePair<string, string>(nt.ntTypeName(), nt.Name + numPostFix(OcIndex)));

                        break;
                }
            }

        }
        //private void writeErrorProductionPops1(Production p)
        //{
        //    for (int i = p.ProdElements.Count - 1; i >= 0; i--)
        //        writeProductionPop(p, i, true, true);
        //}

        private void writeProductionPop(Production p, int elementIndex, bool isErrorProd, bool newNTVars, pGen.CodeGenerator.Csharp.Production gen)
        {
            Debug.Assert(elementIndex < p.ProdElements.Count, "invalid production element index");
            ParseElementBase pe = p.ProdElements[elementIndex];
            int OcIndex = 0;

            string type = "";
            string varName = "";

            switch (pe.Type)
            {
                case ELEMENT_TYPE.TERMINAL:
                    TerminalElement t = (TerminalElement)pe;
                    OcIndex = p.GetOccurenceIndex(elementIndex);
                    //string theLine = "";

                    if (env.IsInlineTerminal(t) == false)
                    {

                        type = "Terminal";
                        varName = t.regName + "" + numPostFix(OcIndex);

                        if (newNTVars)
                            gen.AddOnParsePopLine(type, varName, true,true);
                        else
                            gen.AddOnParsePopLine(type, varName, false,true);
                    }
                    else
                    {
                        if (t.CodeIndex == -1)//the error terminal
                        {
                            
                            type = "Terminal";
                            varName = "Error";
                            gen.AddOnParsePopLine(type, varName, true, true);
                        }
                        else
                        {
                            int inlineTokenOcIndex = getInlineTokenOcIndex(p, elementIndex);
                            
                            type = "Terminal";
                            varName = "_" + inlineTokenOcIndex;
                            gen.AddOnParsePopLine(type, varName, true, true);
                        }
                    }
                    //line(theLine);
                    
                    break;
                case ELEMENT_TYPE.NONTERMINAL:
                    NonTerminalElement nt = (NonTerminalElement)pe;
                    OcIndex = p.GetOccurenceIndex(elementIndex);
                    //line(ntPop(nt, OcIndex, newNTVars));
                    

                    type = nt.ntTypeName();
                    varName = nt.Name + numPostFix(OcIndex);

                    if (newNTVars)
                        gen.AddOnParsePopLine(type, varName, true, false);
                    else
                        gen.AddOnParsePopLine(type, varName, false, false);
                    break;
            }
        }


        private int getInlineTokenOcIndex(Production p, int elementIndex)
        {

            Debug.Assert(p.ProdElements[elementIndex].Type == ELEMENT_TYPE.TERMINAL &&
            env.IsInlineTerminal((TerminalElement)p.ProdElements[elementIndex]), "should be inline token !!!");

            int tokenIndex = 0;
            for (int i = 0; i < elementIndex; i++)
            {
                ParseElementBase pe = p.ProdElements[i];
                if (pe.Type == ELEMENT_TYPE.TERMINAL && env.IsInlineTerminal((TerminalElement)pe))
                    tokenIndex++;
            }
            return tokenIndex++;
        }


        #region syntax analysis helper methods
        private string ntPop(NonTerminalElement nt, int ntOccurenceNum, bool newNTVars)
        {
            if (newNTVars)
                return "" + nt.ntTypeName() + " " + nt.Name + numPostFix(ntOccurenceNum) + " = (" + nt.ntTypeName() + ")" + "phraseStack.Pop();";
            else
                return
                    nt.Name + numPostFix(ntOccurenceNum) + " = (" + nt.ntTypeName() + ")" + "phraseStack.Pop();";

        }
        
        private string prodName(Production p)
        {

            int curProdIndex = p.NonTerminal.GetProductionIndex(p);
            return prodName(p, curProdIndex);
        }
        private string prodName(Production p, int curProdIndex)
        {


            NonTerminalElement nt = p.NonTerminal;
            return "P" + numToStr(curProdIndex) + "_" + nt.Name;
        }
        private string numPostFix(int num)
        {
            if (num == 0)
                return "";
            else
                return
                    "_" + num;
        }
        private string numToStr(int num)
        {
            if (num == 0)
                return "";
            else
                return
                     "" + num;
        }
        private string errRoutineName(Production p)
        {
            int prodIndex = p.NonTerminal.GetProductionIndex(p);
            return "OnErr" + p.NonTerminal.Name + "" + numPostFix(prodIndex);
        }

        #endregion

        #endregion

        #region action table generation

        private CodeFileText formActionTable()
        {
            pGen.CodeGenerator.Csharp.ActionTable gen = new pGen.CodeGenerator.Csharp.ActionTable(OutputLanguage);

            gen.env = env;


            for (int i = 0; i < ev.actionTable.Count; i++)
            {
                ActionTableState curState = ev.actionTable[i];

                List<pGen.CodeGenerator.Csharp.actionEntryTerminal> terminalList = new List<pGen.CodeGenerator.Csharp.actionEntryTerminal>();

                foreach (TerminalElement t in curState.Keys)
                {
                    pGen.CodeGenerator.Csharp.actionEntryTerminal entry = new pGen.CodeGenerator.Csharp.actionEntryTerminal();
                    entry.terminal = t.regName;

                    Action curAction = curState[t];
                    switch (curAction.ActionType)
                    {
                        case ACTION_TYPE.Shift:
                            ShiftAction sAction = (ShiftAction)curAction;

                            entry.action = ACTION_TYPE.Shift;
                            entry.actionParameter = "" + sAction.ShiftState;

                            break;
                        case ACTION_TYPE.Reduce:
                            ReduceAction ra = (ReduceAction)curAction;

                            entry.action = ACTION_TYPE.Reduce;
                            entry.actionParameter = "" + prodName(ra.Production);//prodCreator(ra.Production);

                            break;
                        case ACTION_TYPE.Accept:

                            entry.action = ACTION_TYPE.Accept;
                            entry.actionParameter = "";

                            break;
                        case ACTION_TYPE.ErrorReduce:
                            ErrorReduceAction era = (ErrorReduceAction)curAction;

                            entry.action = ACTION_TYPE.ErrorReduce;
                            entry.actionParameter = ""+//"Sa." +
                                errRoutineName(era.Production);

                            break;
                        case ACTION_TYPE.ErrorPatternReduce:
                            ErrorPatternReduceAction rpa = (ErrorPatternReduceAction)curAction;

                            entry.action = ACTION_TYPE.ErrorPatternReduce;
                            entry.actionParameter = ""+//"Sa." +
                                errRoutineName(rpa.Production);

                            break;
                    }
                    terminalList.Add(entry);
                }
                gen.AddActionEntry(i, terminalList);
            }

            gen.actionTableSize = ev.actionTable.Count;


            for (int i = 0; i < env.NonTerminalList.Count; i++)
            {
                for (int j = 0; j < env.NonTerminalList.Values[i].ProductionList.Count; j++)
                {
                    if (env.NonTerminalList.Values[i].ProductionList[j].prodType !=
                            ProdType.Normal)
                        continue;
                    Production prod = env.NonTerminalList.Values[i].ProductionList[j];

                    gen.productionCreators.Add(new KeyValuePair<string, string>(prodCreator(prod, j), prodName(prod)));
                }
            }

            CodeFileText file = new CodeFileText();
            file.fileName = "ActionTable."+fileExtension;
            file.code = gen.TransformText();
            return file;
        }





        private string prodCreator(Production p, int ntPosition)
        {
            return "Create" + prodName(p, ntPosition);
        }
        private string prodCreator(Production p)
        {
            return "Create" + prodName(p);
        }
        #endregion

        #region goto table generation
        private CodeFileText formGotoTable()
        {
            pGen.CodeGenerator.Csharp.GotoTable gen = new pGen.CodeGenerator.Csharp.GotoTable(OutputLanguage);

            //fill goto table
            for (int i = 0; i < ev.gotoTable.Count; i++)
            {
                List<KeyValuePair<string, int>> transitionList = new List<KeyValuePair<string, int>>();

                GotoTableState state = ev.gotoTable[i];
                for (int j = 0; j < state.Count; j++)
                {
                    NonTerminalElement nt = env.NonTerminalList[state.Keys[j]];

                    transitionList.Add(new KeyValuePair<string, int>(nt.ntEnumName(), state.Values[j]));
                }

                gen.AddGotoEntry(i, transitionList);
            }

            gen.gotoTableSize = ev.gotoTable.Count;

            CodeFileText file = new CodeFileText();
            file.fileName = "GotoTable."+fileExtension;
            file.code = gen.TransformText();
            return file;
        }
        #endregion

        #region nonterminal class formers

        protected CodeFileText formNTBaseClass()
        {
            pGen.CodeGenerator.Csharp.NTBase gen = new pGen.CodeGenerator.Csharp.NTBase(OutputLanguage);
            gen.env = env;
            gen.FormRuntimeEvaluator = FormRuntimeEvaluator;

            //write non terminal names
            for (int i = 0; i < env.NonTerminalList.Count; i++)
            {
                gen.nts.Add(env.NonTerminalList.Values[i]);
            }

            CodeFileText file = new CodeFileText();
            file.fileName = "NonTerminal."+fileExtension;
            file.code = gen.TransformText();
            return file;
        }
        protected CodeFileText[] formNTDerivedClasses()
        {
            CodeFileText[] retArr = new CodeFileText[env.NonTerminalList.Count];
            for (int i = 0; i < env.NonTerminalList.Count; i++)
            {
                retArr[i] = formNTClass(env.NonTerminalList.Values[i]);
            }
            return retArr;
        }
        private CodeFileText formNTClass(NonTerminalElement nt)
        {
            pGen.CodeGenerator.Csharp.NonTerminal gen = new pGen.CodeGenerator.Csharp.NonTerminal(OutputLanguage);
            gen.env = env;
            gen.nt = nt;

            //declare nonterminal attributes
            for (int i = 0; i < nt.AttributeList.Count; i++)
            {
                Attribute attr = nt.AttributeList.Values[i];
                if (attr.Type != null)
                {
                    gen.attributeList.Add(new KeyValuePair<string, string>(attr.Type, attr.Name));
                }
            }

            if (FormRecursiveEvaluator)
            {
                //write recursive evaluators
                //function 1 will be put in onparse
                //find index of the nt
                int ntIndex = env.NonTerminalList.IndexOfKey(nt.Name);
                NTEvaluation eval = ev.ntEvalList[ntIndex];
                for (int i = 1; i < eval.GetEvalFuncsNum(); i++)
                {
                    gen.recursiveEvalFunctionNumbers.Add(i);
                }
            }
            else if (FormRuntimeEvaluator)
            {
                //write code for run-time dependecy
                //write Synthesized attributes evaluators virtual functions
                foreach (Attribute attr in nt.SynAttributeList.Values)
                {
                    gen.runtimeEvalFunctionNames.Add(attrEval(attr, nt, 0));
                }
                //form synthesized attribute vertices (initialized)
                foreach (Attribute attr in nt.SynAttributeList.Values)
                {
                    gen.runtimeEvalAttributeNames.Add(attrVertex(attr, nt));
                }
                //form inherited attribute vertices (not initialized)
                foreach (Attribute attr in nt.InhAttributeList.Values)
                {
                    gen.runtimeEvalAttributeNames.Add(attrVertex(attr, nt));
                }
            }

            CodeFileText file = new CodeFileText();
            file.fileName = nt.ntTypeName() +"."+ fileExtension;
            file.code = gen.TransformText();
            return file;
        }
        private string attrEval(Attribute attr, NonTerminalElement nt, int NTOIndex)
        {
            return "Eval" + nt.Name + numPostFix(NTOIndex) + attr.Name;
        }


        private string attrVertex(Attribute attr, NonTerminalElement nt)
        {
            int ocIndex = nt.GetAttributeIndex(attr);
            return attr.Name + "Vertex";
        }
        #endregion

        #region production class formers
        protected CodeFileText[] formProdClasses()
        {
            List<CodeFileText> fileList = new List<CodeFileText>(128);
            foreach (NonTerminalElement nt in env.NonTerminalList.Values)
            {
                for (int i = 0; i < nt.ProductionList.Count; i++)
                {
                    if (nt.ProductionList[i].prodType == ProdType.Normal)
                        fileList.Add(formProdClass(nt.ProductionList[i], i));
                }
            }
            return fileList.ToArray();
        }



        protected CodeFileText formProdClass(Production p, int ntProdIndex)
        {
            pGen.CodeGenerator.Csharp.Production gen = new pGen.CodeGenerator.Csharp.Production(OutputLanguage);
            gen.env = env;

            NonTerminalElement baseNT = p.NonTerminal;
            int ntIndex = env.NonTerminalList.IndexOfKey(baseNT.Name);
            int prodIndex = baseNT.GetProductionIndex(p);
            List<string> varsToNull = new List<string>();
            

            gen.productionName = prodName(p);
            gen.baseNTType = baseNT.ntTypeName();

            if (FormParseTree == true || FormRuntimeEvaluator || FormRecursiveEvaluator)
            {
                //add production structure


                //add the ProdElements
                for (int i = 0; i < p.ProdElements.Count; i++)
                {
                    ParseElementBase pe = p.ProdElements[i];
                    int ntOcIndex = p.GetOccurenceIndex(i);

                    switch (pe.Type)
                    {
                        case ELEMENT_TYPE.NONTERMINAL:
                            NonTerminalElement eNt = (NonTerminalElement)pe;

                            var varToNullName = eNt.Name+ numPostFix(ntOcIndex);

                            varsToNull.Add(varToNullName);
                            gen.AddProductionElement(eNt.ntTypeName(), eNt.Name + numPostFix(ntOcIndex),false);
                            break;
                        case ELEMENT_TYPE.TERMINAL:
                            TerminalElement terminal = (TerminalElement)pe;
                            if (env.IsInlineTerminal(terminal) == false)
                            {
                                var tName = terminal.regName + numPostFix(ntOcIndex);
                                gen.AddProductionElement("Terminal", tName,true);
                                varsToNull.Add(tName);
                            }
                            break;
                    }
                }
            }
            if (FormRuntimeEvaluator)
            {
                /*write evaluation functions body for synthesized attributes of
                 * the base and inherited attributes of ProdElements
                 */

                foreach (AttributeDependecy ad in p.DependecyList)
                {
                    bool isOverride = false;

                   
                    if (ad.BaseAttr.NTOIndex == 0 && ad.BaseAttr.NT == baseNT)
                    {
                        isOverride = true;
                        
                    }
                    
                    gen.AddRuntimeEvalFunction(attrEval(ad.BaseAttr.TheAttribute,
                        ad.BaseAttr.NT, ad.BaseAttr.NTOIndex), ad.AssocCode, isOverride,
                        baseNT.ntTypeName(), baseNT.Name);
                }
            }

        //if recursive functions used generate evaluate functions

            else if (FormRecursiveEvaluator)
            {
                List<List<EvalOperation>> evalFuncs = ev.prodEvalData[ntIndex][prodIndex].Operations;
                for (int i = 1; i < evalFuncs.Count; i++)
                {
                    List<pGen.CodeGenerator.Csharp.RecursiveEvalOp> opList = new List<pGen.CodeGenerator.Csharp.RecursiveEvalOp>();

                    var varsToNullParam = varsToNull;

                    if (i != evalFuncs.Count - 1)
                        varsToNullParam = new List<string>();

                    writeEvalFunctionBody(evalFuncs, i, varsToNullParam, opList);

                    gen.AddRecursiveEvalFunction(i, baseNT.ntTypeName(), baseNT.Name, opList, varsToNullParam);
                }
            }
            gen.FormRuntimeEvaluator = FormRuntimeEvaluator;



            gen.baseNTName = baseNT.Name;
            //write base nonterminal variable
            
            //pop ProdElements from the stack 
            for (int i = p.ProdElements.Count - 1; i >= 0; i--)
            {
                writeProductionPop(p, i, false, !FormParseTree, gen);
            }

            //line( baseNT.Name + ".LineNo ="+p.ProdElements[0].Name+".LineNo;");

            //write user code
            gen.assocCode = p.AssocCode;

            if (FormRecursiveEvaluator)
            {
                List<pGen.CodeGenerator.Csharp.RecursiveEvalOp> evalList = new List<pGen.CodeGenerator.Csharp.RecursiveEvalOp>();

                //add eval0 function code here
                List<List<EvalOperation>> evalFuncs = ev.prodEvalData[ntIndex][prodIndex].Operations;

                if (evalFuncs.Count == 1)
                {
                    writeEvalFunctionBody(evalFuncs, 0, varsToNull, evalList);
                    gen.onParseVarsToNull = varsToNull;
                }
                else if (evalFuncs.Count > 1)
                {
                    writeEvalFunctionBody(evalFuncs, 0, null, evalList);
                    gen.onParseVarsToNull = new List<string>();
                }

                gen.onParseRecursiveOps = evalList;
            }
            else if (FormRuntimeEvaluator)
            {

                //if run-time attribute dependcy determination
                //first fill synthesized attributes of the base nonterminal
                foreach (Attribute attr in baseNT.SynAttributeList.Values)
                {
                    line(attrVertex(attr, baseNT) + ".Key = " +
                        attrEval(attr, baseNT, 0) + ";");

                    gen.thisNTVertexAsssignments.Add(new pGen.CodeGenerator.Csharp.VertexAssignment
                    {
                        attributeName = attrVertex(attr, baseNT),
                        attributeValue = attrEval(attr, baseNT, 0)
                    });
                        //attrVertex(attr, baseNT), attrEval(attr, baseNT, 0)));
                }

                //second fill inherited attribut vertex of the ProdElements
                for (int i = 0; i < p.ProdElements.Count; i++)
                {
                    ParseElementBase pe = p.ProdElements[i];
                    if (pe.Type == ELEMENT_TYPE.NONTERMINAL)
                    {
                        NonTerminalElement attrNT = (NonTerminalElement)pe;
                        int ocIndex = p.GetOccurenceIndex(i);
                        foreach (Attribute attr in attrNT.InhAttributeList.Values)
                        {
                            
                            gen.otherNTVertexAsssignments.Add(new pGen.CodeGenerator.Csharp.VertexAssignment
                            {
                                objectName = attrNT.Name + numPostFix(ocIndex),
                                attributeName = attrVertex(attr, attrNT),
                                attributeValue = attrEval(attr, attrNT, ocIndex)
                            });
                            //gen.vertexAsssignments.Add(new KeyValuePair<string, string>(
                        //attrNT.Name + numPostFix(ocIndex) +
                        //        "." + attrVertex(attr, attrNT), attrEval(attr, attrNT, ocIndex)));
                        }
                    }
                }
                
                //second add base nonterminal 's attribute vertex to the graph
                foreach (Attribute attr in baseNT.SynAttributeList.Values)
                {
                    gen.addedVertices.Add(attrVertex(attr, baseNT));
                }
                foreach (Attribute attr in baseNT.InhAttributeList.Values)
                {
                    gen.addedVertices.Add(attrVertex(attr, baseNT));
                }
                //third add edges to the graph
                foreach (AttributeDependecy ad in p.DependecyList)
                {
                    AttributeInstance baseAttr = ad.BaseAttr;
                    foreach (AttributeInstance dependent in ad.DependentAttrs)
                    {
                        
                        gen.AddOnParseEdge(dependent.NT.Name + numPostFix(dependent.NTOIndex),
                            attrVertex(dependent.TheAttribute, dependent.NT),
                             baseAttr.NT.Name + numPostFix(baseAttr.NTOIndex),
                            attrVertex(baseAttr.TheAttribute, baseAttr.NT));
                    }
                }

            }

            gen.OnParsePopNum = p.ProdElements.Count;

           
            CodeFileText file = new CodeFileText();
            file.fileName = prodName(p, ntProdIndex) + "."+fileExtension;
            file.code = gen.TransformText();
            return file;
        }
        


        private void writeEvalFunctionBody(List<List<EvalOperation>> evalFuncs, int funcIndex, List<string> varsToNull, List<pGen.CodeGenerator.Csharp.RecursiveEvalOp> opList)
        {
            int i = funcIndex;


            for (int j = 0; j < evalFuncs[i].Count; j++)
            {
                EvalOperation op = evalFuncs[i][j];
                switch (op.Type)
                {
                    case EvalOpType.DirectEval:
                        DirectEval evalD = (DirectEval)op;

                        opList.Add(new pGen.CodeGenerator.Csharp.RecursiveEvalOp
                        {
                            isEvalFunction = false,
                            assocCode = evalD.Dependecy.AssocCode
                        });
                        break;
                    case EvalOpType.ElementEval:
                        ElementEval evalE = (ElementEval)op;
                        NonTerminalElement ntEvaluated = env.NonTerminalList.Values[evalE.NTIndex];

                        opList.Add(new pGen.CodeGenerator.Csharp.RecursiveEvalOp
                        {
                            isEvalFunction = true,
                            evalFuncIndex = evalE.EvalOrder,
                            evalObjectName = ntEvaluated.Name + numPostFix(evalE.NTOIndex)
                        });
                        break;
                    default:
                        Debug.Assert(true, "Operation in evaluate functions is either evaluate or attribute calculation");
                        break;
                }
            }
            

        }

        //private string ntEvaluateFuncCall(NonTerminalElement nt, int ocIndex, int evalOrder)
        //{
        //    return "" + nt.Name + numPostFix(ocIndex) + ".Evaluate" + evalOrder + "(env);";
        //}


        #endregion

        #endregion

        #region helper Methods
        protected void blockStart()
        {
            line("{");
            incTab();
        }
        protected void blockEnd()
        {
            decTab();
            line("}");
        }
        protected void add(string str)
        {
            b.Append(str);
        }
        protected void line()
        {
            b.AppendLine();
            b.Append(tabIndent);
        }
        protected void line(string str)
        {
            b.AppendLine();
            b.Append(tabIndent);
            b.Append(str);
        }

        protected void incTab()
        {
            tabIndent.Append("\t");
        }
        protected void incTab(int num)
        {
            for (int i = 0; i < num; i++)
                tabIndent.Append("\t");
        }
        protected void decTab(int num)
        {
            if (num <= tabIndent.Length)
                tabIndent.Remove(tabIndent.Length - num, num);
        }
        protected void setTab(int num)
        {
            resetTab();
            incTab(num);
        }
        protected void decTab()
        {
            Debug.Assert(tabIndent.Length != 0, "incorrect tab configuration");
            if (tabIndent.Length != 0)
            {
                tabIndent.Remove(tabIndent.Length - 1, 1);
            }
        }
        protected void resetTab()
        {
            tabIndent.Remove(0, tabIndent.Length);
        }
        protected void lines(string str)
        {
            line();
            string newStr = str.Replace("\n", "\n" + tabIndent);
            b.Append(newStr);
        }
        protected void eat(int num)
        {
            b.Remove(b.Length - num, num);
        }
        protected void resetBuffer()
        {
            b.Remove(0, b.Length);
        }
        #endregion

        #region internal data structures
        System.Text.StringBuilder b = new System.Text.StringBuilder();
        //protected SyntaxAnalyzer sa;
        protected Evaluator ev;
        protected Parser.Environment env;
        System.Text.StringBuilder tabIndent = new System.Text.StringBuilder();
        #endregion

        #region some predefined data
        char reloadChar = '\xFFFE';
        #endregion
    }
}
