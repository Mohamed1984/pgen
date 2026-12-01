using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using ParserGenerator.LexicalAnalysisToolSet;
using ParserGenerator.SyntaxAnalysisToolSet;
using ParserGenerator.SemanticAnalysisToolSet;
using Parser;
using ParserUtilities;

using TransitionList = System.Collections.Generic.SortedList<char, int>;
using ActionTableState=System.Collections.Generic.SortedList<ParserGenerator.SyntaxAnalysisToolSet.TerminalElement, ParserGenerator.SyntaxAnalysisToolSet.Action>;
using GotoTableState=System.Collections.Generic.SortedList<string, int>;

using DagSet=System.Collections.Generic.List<System.Collections.Generic.List<ParserUtilities.DiGraph>>;

using DFAState = ParserGenerator.LexicalAnalysisToolSet.DFAState;
using DFAAcceptingState = ParserGenerator.LexicalAnalysisToolSet.DFAAcceptingState;
using DFAMarkAcceptingState = ParserGenerator.LexicalAnalysisToolSet.DFAMarkAcceptingState;
//using DFAAcceptingState = ParserGenerator.LexicalAnalysisToolSet.DFAAcceptingState;

using Action = ParserGenerator.SyntaxAnalysisToolSet.Action;
using AcceptAction = ParserGenerator.SyntaxAnalysisToolSet.AcceptAction;
using ReduceAction = ParserGenerator.SyntaxAnalysisToolSet.ReduceAction;
using ShiftAction = ParserGenerator.SyntaxAnalysisToolSet.ShiftAction;
using ErrorReduceAction = ParserGenerator.SyntaxAnalysisToolSet.ErrorReduceAction;
using ErrorPatternReduceAction = ParserGenerator.SyntaxAnalysisToolSet.ErrorPatternReduceAction;

using ELEMENT_TYPE = ParserGenerator.SyntaxAnalysisToolSet.ELEMENT_TYPE;


namespace ParserGenerator.Evaluation
{
    class Evaluator
    {

        #region public interface
        public Evaluator(Parser.Environment environment)
        {
            //sa = syntaxAnalyzer;
            env = environment;
            //errReporter = err;
            //warReporter = war;
            //infoReporter = info;
            groupSizes.Add(0, 64 * 1024);

        }

        public void Evaluate(bool performCyclicTest)
        {
            StrongACyclic = false;
            ACyclic = false;
            //checkif grammar is cyclic
            Trace.Write("Checking if cycles present in grammar...");
            if (isGrammarCyclic() == true)
            {
                Trace.WriteLine("Failed. Grammar is cyclic.");
                throw new ParserGenerator.SyntaxAnalysisToolSet.ErrorException(ErrorCause.GrammarIsCyclic);
            }
            Trace.WriteLine("Success.");


            Trace.Write("Forming DFA...");
            bool result;
            formDFA();
            Trace.WriteLineIf(env.ErrorFlag, "Failed. Errors Occured during DFA formation ,continue to parsing table formation");
            Trace.WriteLineIf(!env.ErrorFlag, "Success. DFA formation completed successfully");
            Trace.Write("Forming parse tables...");
            formParseTables();
            if (env.ErrorFlag)
            {
                Trace.WriteLine("Failed.");
                throw new ParserGenerator.SyntaxAnalysisToolSet.ErrorException(ErrorCause.ParseTableFormationFailed);
            }

            Trace.WriteLine("Success. Forming parse tables succeeded");
            Trace.Write("Checking for grammar attribute consistency...");
            result = checkAttributeConsistency();
            if (result == false)
            {
                Trace.WriteLine("Failed. NonTerminal Attributes not consistent.");
                throw new ParserGenerator.SyntaxAnalysisToolSet.ErrorException(ErrorCause.NonTerminalsAttributesNotConsistent);
            }
            Trace.WriteLine("Success.");

            Trace.WriteLine("Searching for useless nonterminals and terminals.");
            checkUselessParseElements();

            Trace.Write("Performing semantic analysis...");
            result = DoSemanticAnalysis(true);

            if (result == true)
            {
                Trace.WriteLine("Success.");
                StrongACyclic = true;
                return;
            }
            
            StrongACyclic = false;

            if (performCyclicTest == false)
            {
                Trace.WriteLine("Failed. attribute grammar is not strong acyclic. you should enable grammar strong cyclic test.");
                throw new ParserGenerator.SyntaxAnalysisToolSet.ErrorException(ErrorCause.GrammarAttributesIsNotStrongACyclic);
            }


            Trace.WriteLine("Failed.");
            Trace.Write("Running ordinary grammar cyclic test...");
            result = DoSemanticAnalysis(false);
            if (result == true)
            {
                Trace.WriteLine("Success. attribute grammar is not cyclic.");
                ACyclic = true;
                return;
            }
            Trace.WriteLine("Failed. attribute grammar is cyclic. you should revise it.");
            throw new ParserGenerator.SyntaxAnalysisToolSet.ErrorException(ErrorCause.GrammarAttributesIsCyclic);
        }

       
        public bool StrongACyclic = true;
        public bool ACyclic = false;

        public byte[] ConversionTable
        {
            get
            {
                return convTable;
            }
        }


        public ParserGenerator.LexicalAnalysisToolSet.DFAState[] DFAStates
        {
            get
            {
                return dfaStates;
            }
        }

        #endregion

        #region DFA Evaluator
        //inputs :combined tree 
        private void formDFA()
        {

            ParseTreeNode combinedTree = env.CombinedTree;
            combinedTree.CreateNullable();
            combinedTree.CreateFirstSet();
            combinedTree.CreateLastSet();
            combinedTree.CreateFollowSet();

            List<DFAEntry> DFATable = new List<DFAEntry>();
            DFATable.Add(null);
            /*string[] tree = CombinedTree.printMe();
            for (int k = 0; k < tree.Length; k++)
            {
                Program.logStream.WriteLine(tree[k]);
            }*/

            int dfaIndex = 1;
            DFATable.Add(null);
            DFATable[dfaIndex] = new DFAEntry();
            ParseTreePositionSet curSet = combinedTree.FirstSet;
            DFAEntry curEntry = DFATable[dfaIndex];
            curEntry.positions = curSet;
            while (dfaIndex < DFATable.Count)
            {
                curEntry = DFATable[dfaIndex];
                curSet = curEntry.positions;
                TransitionList tList = new TransitionList();
                char[] chs = curSet.GetFollowChars();
                int newIndex = 0;
                //dictionary of group number,list of chars in that group
                //each group represents a set of chars involved in a transition
                SortedList<int, List<char>> tranSets = new SortedList<int, List<char>>();

                for (int i = 0; i < chs.Length; i++)
                {
                    ParseTreePositionSet follow = curSet.GetFollowPositions(chs[i]);
                    newIndex = getDFAEntryByPositions(DFATable, follow);

                    if (newIndex == -1)
                    {
                        DFAEntry entry = new DFAEntry();
                        entry.positions = follow;
                        newIndex = DFATable.Count;
                        DFATable.Add(entry);
                    }
                    if (tranSets.ContainsKey(newIndex) == false)
                    {
                        tranSets[newIndex] = new List<char>();
                    }
                    tranSets[newIndex].Add(chs[i]);
                    tList.Add(chs[i], newIndex);
                }
                foreach (List<char> trChs in tranSets.Values)
                {
                    //divide into groups each group has the same group index
                    //key-->group id value-->list of chars in that group
                    SortedList<byte, List<char>> groups = new SortedList<byte, List<char>>();


                    foreach (char ch in trChs)
                    {
                        byte groupId = convTable[(ushort)ch];
                        if (groups.ContainsKey(groupId) == false)
                        {
                            groups[groupId] = new List<char>();
                        }
                        groups[groupId].Add(ch);
                    }
                    //now the transition characters are partitioned into groups based on their group id
                    //pass on each group of the transition group and compare its size with that of the whole group
                    foreach (byte trGroupId in groups.Keys)
                    {
                        int wholeSize = groupSizes[trGroupId];
                        int partialGroupSize = groups[trGroupId].Count;
                        //if partialGroupSize== wholeSize do nothing
                        if (partialGroupSize < wholeSize)
                        {
                            //create new group and modify the group sizes
                            byte newId = (byte)groupIdCounter;
                            
                            foreach (char realChar in groups[trGroupId])
                            {
                                if(realChar!=Parser.Environment.OtherChar)//otherwise let it point to 0 group
                                    convTable[(ushort)realChar] = newId;
                                
                            }
                            groupSizes[newId] = partialGroupSize;
                            groupSizes[trGroupId] = wholeSize - partialGroupSize;

                            //if otherChar is the only character don't increase groupIdCounter because it is not used!
                            if(!(partialGroupSize==1 && groups[trGroupId][0]==Parser.Environment.OtherChar))
                                groupIdCounter++;

                            if (groupIdCounter > 254)
                            {
                                env.ReportError(env.RegExpSectionLineNo, ERROR_TYPE.SEMANTIC, "The regular expressions specification uses more than 254 character group");
                            }
                        }
                    }

                }
                SortedSet<AcceptingNode> accs = curSet.GetAcceptingPositions();
                SortedSet<MarkAcceptingNode> maccs = curSet.GetMarkAcceptingPositions();
                SortedSet<MarkNode> marks = curSet.GetMarkPositions();

                if ((accs.Count + maccs.Count) > 1)
                {

                    string warString = "Ambiguous two or more regular expressions: ";
                    foreach (AcceptingNode an in accs)
                    {
                        warString = warString + " " + env.GetRegExpNameByCodeIndex(an.CodeIndex) + ",";
                    }
                    foreach (MarkAcceptingNode an in maccs)
                    {
                        warString = warString + " " + env.GetRegExpNameByCodeIndex(an.CodeIndex) + ",";
                    }
                    warString = warString + "the last one appears in actions section will be considered";

                    env.ReportWarning(env.RegExpSectionLineNo, Parser.ERROR_TYPE.SEMANTIC, warString);
                }

                if (accs.Count > 0 || maccs.Count > 0)
                {
                    //find entry with max code index
                    AcceptingNode maxANode = null;
                    foreach (AcceptingNode node in accs)
                    {
                        //AcceptingNode node = accNode;
                        if (maxANode == null)
                            maxANode = node;
                        else if (node.CodeIndex > maxANode.CodeIndex)
                            maxANode = node;
                    }

                    //find entry with max code index
                    MarkAcceptingNode maxMANode = null;
                    foreach (MarkAcceptingNode node in maccs)
                    {
                        //MarkAcceptingNode node = maccNode;
                        if (maxMANode == null)
                            maxMANode = node;
                        else if (node.CodeIndex > maxMANode.CodeIndex)
                            maxMANode = node;
                    }
                    if (maxMANode == null || (maxANode != null && maxANode.CodeIndex > maxMANode.CodeIndex))
                    {
                        curEntry.state = new DFAAcceptingState(
                            tList, maxANode.CodeIndex);
                    }
                    else
                    {
                        curEntry.state = new DFAMarkAcceptingState(
                            tList, maxMANode.CodeIndex);
                    }
                }
                else
                {
                    curEntry.state = new DFAState(
                        tList);
                }
                if (marks.Count > 0)
                {
                    ArrayList cindices = new ArrayList();
                    foreach (MarkNode curMNode in marks)//int i = 0; i < marks.Count; i++)
                    {
                        //MarkNode curMNode = (MarkNode)marks[i];

                        if (cindices.Contains(curMNode.AssociatedMarkAcceptingNode.CodeIndex) == false)
                            cindices.Add(curMNode.AssociatedMarkAcceptingNode.CodeIndex);
                    }
                    int[] ciArr = (int[])cindices.ToArray(typeof(int));
                    curEntry.state.MarkCodeIndices = ciArr;
                }
                else
                {
                    curEntry.state.MarkCodeIndices = new int[0];
                }
                dfaIndex++;
            }
            for (int i = 1; i < DFATable.Count; i++)
            {
                DFAEntry entry = DFATable[i];
                entry.positions = null;
                var trs = entry.state.transitions;
                TransitionList newTrs = new TransitionList();
                foreach (char ch in trs.Keys)
                {
                    byte gId = convTable[(ushort)ch];
                    if (Program.DebugFlag.Enabled)
                    {
                        if (newTrs.ContainsKey((char)gId) &&
                            newTrs[(char)gId] != trs[ch])
                            throw new System.Exception("characters on the same group should be on the same transition");
                    }
                    newTrs[(char)gId] = trs[ch];
                }
                entry.state.transitions = newTrs;
            }
            env.CombinedTree = null;
            dfaStates = new DFAState[DFATable.Count];
            for (int i = 0; i < DFATable.Count; i++)
            {
                if (DFATable[i] != null)
                    dfaStates[i] = DFATable[i].state;
            }

        }
        private int getDFAEntryByPositions(List<DFAEntry> DFATable, ParseTreePositionSet p)
        {
            for (int i = 1; i < DFATable.Count; i++)
            {
                DFAEntry e = DFATable[i];
                if (e.positions.IsEqualSet(p))
                    return i;
            }
            return -1;
        }


        private DFAState[] dfaStates;
        private byte[] convTable = new byte[64 * 1024];
        private Dictionary<byte, int> groupSizes = new Dictionary<byte, int>();
        internal int groupIdCounter = 1;
        private Parser.Environment env;
        //private SyntaxAnalyzer sa = null;
        //private ErrorReporter errReporter = null;
        //private ErrorReporter warReporter = null;
        //private ErrorReporter infoReporter = null;
        /*char[] letterChars = new Char[] { 'a', 'b' };
        char[] digitChars = new char[] { '1', '2' };
        char[] otherChars = new char[] { '@' };*/



        #endregion DFA Evaluator

        #region SyntaxAnalysis
        private void formParseTables()
        {
            List<ItemSet> setsList = new List<ItemSet>();
            int state = 0;
            ItemSet curSet = new ItemSet();
            curSet.items.Add(new Item(env.MGoalProduction, 0, env.eofTerminal,ProdType.Normal), 0);

            setsList.Add(curSet);

            //sorted list of states with state number as parameter
            SortedList<ItemSet, int> sortedSetsList = new SortedList<ItemSet, int>();
            sortedSetsList.Add(setsList[0], 0);

            while (state < setsList.Count)
            {
                actionTable.Add(new ActionTableState());
                gotoTable.Add(new GotoTableState());

                ActionTableState curActionState = actionTable[state];
                GotoTableState curGotoState = gotoTable[state];

                curSet = setsList[state].Closure();
                //form list of terminals and nonterminals
                //
                List<ParseElementBase> pList = new List<ParseElementBase>();

                //last reduce item
                Item lastReduceItem = null;
                foreach (Item item in curSet.items.Keys)
                {
                    if (item.DotPosition < item.ItemProduction.ProdElements.Count)
                    {
                        ParseElementBase pe = item.ItemProduction.ProdElements[item.DotPosition];
                        int fIndex = pList.BinarySearch(pe);
                        if (fIndex < 0)
                        {
                            pList.Insert(~fIndex, pe);

                        }
                        //check for error recovery states
                        if (item.DotPosition == 0)
                        {
                            if (item.ItemProduction.ProdElements.Count > 0
                                && item.ItemProduction.prodType == ProdType.ErrorReduce)
                            {
                                //this is error recovery state

                                if (syncStateList.BinarySearch(state) < 0)
                                {
                                    //add the new sync entry
                                    syncStateList.Add(state);
                                    syncStateList.Sort();
                                }
                            }
                        }
                    }
                    else
                    {
                        if (Program.DebugFlag.Enabled == true && item.DotPosition > item.ItemProduction.ProdElements.Count)
                            throw new System.Exception("invalid item dot position");
                        //the dot is at right position
                        //add the follow terminal to follow list for that base nonterminal of the item

                        //do reduce operations
                        TerminalElement follow = item.FollowTerminal;
                        //prepare the action
                        Action curAction = null;
                        if (item.ItemProduction == env.MGoalProduction && item.FollowTerminal == env.eofTerminal)
                        {
                            //this is accept action
                            AcceptAction aa = new AcceptAction();
                            aa.Production = item.ItemProduction;
                            curAction = aa;

                        }
                        else if (item.ItemProduction.prodType == ProdType.Normal)
                        {
                            curAction = new ReduceAction(item.ItemProduction);
                        }
                        else if (item.ItemProduction.prodType == ProdType.ErrorReduce)
                        {
                            curAction = new ErrorReduceAction(item.ItemProduction);
                        }
                        else if (item.ItemProduction.prodType == ProdType.ErrorPattern)
                        {
                            curAction = new ErrorPatternReduceAction(item.ItemProduction);
                        }

                        //check if conflict happens
                        if (curActionState.ContainsKey(follow))
                        {
                            //conflict happens resolve it
                            GeneralReduceAction prevAction = (GeneralReduceAction)curActionState[follow];
                            Production prevProd = prevAction.Production;
                            Production curProd = item.ItemProduction;

                            if (item.ItemProdType!=ProdType.ErrorPattern &&  lastReduceItem.ItemProdType==ProdType.ErrorPattern)
                            {
                                curActionState[follow] = curAction;
                                lastReduceItem = item;
                                env.ReportInfo(curProd.LineNo, ERROR_TYPE.SEMANTIC, "Reduce/Reduce Conflict detected between Production:" + prevProd + " and Production " + curProd + " by Terminal " + follow + " and was resolved to production " + curProd + " according to their type");
                            }
                            else if (item.ItemProdType==ProdType.ErrorPattern && lastReduceItem.ItemProdType!=ProdType.ErrorPattern)
                            {
                                env.ReportInfo(curProd.LineNo, ERROR_TYPE.SEMANTIC, "Reduce/Reduce Conflict detected between Production:" + prevProd + " and Production " + curProd + " by Terminal " + follow + " and was resolved to production " + prevProd + " according to their type");
                            }
                            //remove reduce/reduce conflict resolution by production order
                            //else if (curProd.Order < prevProd.Order)
                            //{
                            //    curActionState[follow] = curAction;
                            //    lastReduceItem = item;
                            //    env.ReportInfo(curProd.LineNo, ERROR_TYPE.SEMANTIC, "Reduce/Reduce Conflict detected between Production:" + prevProd + " and Production " + curProd + " by Terminal " + follow + " and was resolved to production " + curProd + " according to their order in grammar file");
                            //}
                            //else
                           //{
                             //   env.ReportInfo(curProd.LineNo, ERROR_TYPE.SEMANTIC, "Reduce/Reduce Conflict detected between Production:" + prevProd + " and Production " + curProd + " by Terminal " + follow + " and was resolved to production " + prevProd + " according to their order in grammar file");
                            //}
                            else
                            {
								env.ReportError(curProd.LineNo, ERROR_TYPE.SEMANTIC, "Reduce/Reduce Conflict detected between Production:" + prevProd + " and Production " + curProd + " by Terminal " + follow);
							}
                        }
                        else
                        {
                            curActionState[follow] = curAction;
                            lastReduceItem = item;
                        }
                    }
                }
                //ItemSet closureSet = curSet.Closure();

                //create Action Table Shift Entries & Goto Table entries
                foreach (ParseElementBase pe in pList)
                {

                    ItemSet gotoSet = curSet.Goto(pe);
                    if (gotoSet.items.Count == 0)
                        continue;
                    int newState = 0;
                    int equalIndex = sortedSetsList.IndexOfKey(gotoSet);
                    if (equalIndex == -1)
                    {
                        newState = setsList.Count;
                        sortedSetsList.Add(gotoSet, newState);
                        setsList.Add(gotoSet);
                    }
                    else
                    {
                        newState = sortedSetsList.Values[equalIndex];
                    }

                    switch (pe.Type)
                    {
                        case ELEMENT_TYPE.TERMINAL:
                            TerminalElement t = (TerminalElement)pe;
                            ShiftAction sAction = new ShiftAction(newState);
                            //check if conflict occurs
                            Production prevProd;

                            if (curActionState.ContainsKey(t) == true)
                            {
                                prevProd = ((GeneralReduceAction)curActionState[t]).Production;

                                bool reduceChosen = true;

                                //first step : get type & precedence & associativity of shift set
                                ProdType shiftSetProdType = ProdType.ErrorPattern;
                                int shiftSetPrecIndex = -1;
                                ASSOCIATIVITY shiftSetAssoc = ASSOCIATIVITY.NONE;
                                Production highestOrderProd = null;
                                Production highestPrecProd = null;
                                Production highestAssocProd = null;
                                foreach (Item it in gotoSet.items.Keys)
                                {
                                    if (highestOrderProd == null)
                                        highestOrderProd = it.ItemProduction;
                                    if (it.ItemProdType !=ProdType.ErrorPattern)
                                    {
                                        shiftSetProdType = it.ItemProdType;//choose max type
                                        highestOrderProd = it.ItemProduction;
                                    }
                                    if (it.ItemProduction.GetPrecIndex() >= shiftSetPrecIndex)
                                    {
                                        shiftSetPrecIndex = it.ItemProduction.GetPrecIndex();
                                        highestPrecProd = it.ItemProduction;
                                        if (it.ItemProduction.GetAssociativity() >= shiftSetAssoc)
                                        {
                                            shiftSetAssoc = it.ItemProduction.GetAssociativity();
                                            highestAssocProd = it.ItemProduction;
                                        }
                                    }
                                }

                                if (shiftSetProdType!=ProdType.ErrorPattern && lastReduceItem.ItemProdType==ProdType.ErrorPattern)
                                {
                                    reduceChosen = false;
                                    env.ReportInfo(prevProd.LineNo, ERROR_TYPE.SEMANTIC, "shift/Reduce Conflict detected between reducing Production: " + prevProd + " and shifting Productions " + highestOrderProd + " by Terminal " + t + " and was resolved to shifting  based on their type");
                                }
                                else if (shiftSetProdType==ProdType.ErrorPattern &&  lastReduceItem.ItemProdType!=ProdType.ErrorPattern)
                                {
                                    reduceChosen = true;
                                    env.ReportInfo(prevProd.LineNo, ERROR_TYPE.SEMANTIC, "shift/Reduce Conflict detected between reducing Production:" + prevProd + " and shifting Productions " + highestOrderProd + " by Terminal " + t + " and was resolved to reducing by production " + prevProd + " based on their type");

                                }
                                else if (prevProd.GetPrecIndex() > t.precIndex)
                                {
                                    reduceChosen = true;
                                    env.ReportInfo(prevProd.LineNo, ERROR_TYPE.SEMANTIC, "shift/Reduce Conflict detected between reducing Production: " + prevProd + " and shifting Productions " + highestPrecProd + " by Terminal " + t + " and was resolved to reducing  based on production precedency information");
                                }
                                else if(prevProd.GetPrecIndex() < t.precIndex)
                                {
                                    reduceChosen = false;
                                    env.ReportInfo(prevProd.LineNo, ERROR_TYPE.SEMANTIC, "shift/Reduce Conflict detected between reducing Production:" + prevProd + " and shifting Productions " + highestPrecProd+ " by Terminal " + t + " and was resolved to shifting based on production precedency information");
                                }
                                else if (prevProd.GetAssociativity()==ASSOCIATIVITY.LEFT)
                                {
                                    reduceChosen = true;
                                    env.ReportInfo(prevProd.LineNo, ERROR_TYPE.SEMANTIC, "shift/Reduce Conflict detected between reducing Production: " + prevProd + " and shifting Productions " +highestAssocProd + " by Terminal " + t + " and was resolved to reducing  based on production associativity information");
                                }
                                else if (prevProd.GetAssociativity() == ASSOCIATIVITY.RIGHT)
                                {
                                    reduceChosen = false;
                                    env.ReportInfo(prevProd.LineNo, ERROR_TYPE.SEMANTIC, "shift/Reduce Conflict detected between reducing Production:" + prevProd + " and shifting Productions " + highestAssocProd + " by Terminal " + t + " and was resolved to shifting based on production associativity information");
                                }
                                else
                                {
                                    reduceChosen = false;
                                    env.ReportWarning(prevProd.LineNo, ERROR_TYPE.SEMANTIC, "shift/Reduce Conflict detected between reducing Production:" + prevProd + " and shifting by "+gotoSet.items.Keys[0]+" Terminal " + t + " and was resolved to shifting since priority is given to shifting. Please revise your grammar if that isn't the required action");
                                }

                                if (reduceChosen == false)
                                {
                                    curActionState[t] = sAction;
                                }
                            }
                            else
                            {
                                curActionState[t] = sAction;
                            }
                            break;
                        case ELEMENT_TYPE.NONTERMINAL:
                            NonTerminalElement nt = (NonTerminalElement)pe;
                            curGotoState[nt.Name] = newState;
                            break;
                    }
                }
                state++;
            }
            setsList = null;
        }

        //should return a terminal list
        internal static List<TerminalElement> First(Production p, ushort firstElemIndex, TerminalElement lastTerm)
        {
            List<NonTerminalElement> visitedSet = new List<NonTerminalElement>();
            List<TerminalElement> ret = First(p, firstElemIndex, lastTerm, visitedSet);

            return ret;
        }
        private static List<TerminalElement> First(Production p, ushort firstElemIndex, TerminalElement lastTerm, List<NonTerminalElement> visitedSet)
        {
            List<TerminalElement> tList = new List<TerminalElement>();
            if (Program.DebugFlag.Enabled == true)
            {
                if (firstElemIndex > p.ProdElements.Count)
                    throw new System.Exception("First method called with illegal first element index");
            }
            int tIndex;
            if (firstElemIndex == p.ProdElements.Count)
            {
                if (lastTerm != null)
                {
                    tIndex = tList.BinarySearch(lastTerm);
                    if (tIndex < 0)
                    {
                        tList.Insert(~tIndex, lastTerm);

                    }
                }
                return tList;
            }
            int k;
            for (k = firstElemIndex; k < p.ProdElements.Count; k++)
            {

                ParseElementBase element = p.ProdElements[k];
                if (element.Type == ELEMENT_TYPE.TERMINAL)
                {
                    tIndex = tList.BinarySearch((TerminalElement)element);
                    if (tIndex < 0)
                    {
                        tList.Insert(~tIndex, (TerminalElement)element);
                    }
                    return tList;
                }


                NonTerminalElement ntElement = (NonTerminalElement)element;
                int findIndex = visitedSet.BinarySearch(ntElement);
                if (findIndex >= 0)
                    continue;
                visitedSet.Add(ntElement);
                visitedSet.Sort();

                bool nullPresent = false;
                for (int i = 0; i < ntElement.ProductionList.Count; i++)
                {
                    if (ntElement.ProductionList[i].ProdElements.Count == 0)
                        nullPresent = true;
                    else
                    {
                        List<TerminalElement> firstSet = First(ntElement.ProductionList[i], 0, null, visitedSet);
                        foreach (TerminalElement ft in firstSet)
                        {
                            tIndex = tList.BinarySearch(ft);
                            if (tIndex < 0)
                            {
                                tList.Insert(~tIndex, ft);
                            }
                        }
                    }
                }
                if (nullPresent == false)
                    break;
            }
            if (k == p.ProdElements.Count && lastTerm != null)
            {
                tIndex = tList.BinarySearch(lastTerm);
                if (tIndex < 0)
                {
                    tList.Insert(~tIndex, lastTerm);
                }
            }
            return tList;

        }



        //list of error synchronization states
        internal List<int> syncStateList = new List<int>();
        internal List<ActionTableState> actionTable = new List<ActionTableState>();
        internal List<GotoTableState> gotoTable = new List<GotoTableState>();
        
#endregion

#region grammar check

        private void checkUselessParseElements()
        {
            


            SortedList<NonTerminalElement, bool> usefulNts = new SortedList<NonTerminalElement, bool>();
            List<Production> usefulProds = new List<Production>();
            SortedSet<TerminalElement> usefulTerminals = new SortedSet<TerminalElement>();
            usefulTerminals.Add(env.eofTerminal);

            //add useful nonterminals and productions to useful sets
            usefulNts.Add(env.MGoalProduction.NonTerminal, false);

            bool change = false;
            do
            {
                change = false;
                for (int i = 0; i < usefulNts.Count; i++)
                {
                    NonTerminalElement nt = usefulNts.Keys[i];
                    if (usefulNts[nt] == false)//not checked yet
                    {
                        usefulNts[nt] = true;
                        change = true;
                        for (int j = 0; j < nt.ProductionList.Count; j++)
                        {
                            Production prod = nt.ProductionList[j];
                            usefulProds.Add(prod);
                            foreach (ParseElementBase pe in prod.ProdElements)
                            {
                                if (pe.Type == ELEMENT_TYPE.NONTERMINAL)
                                {
                                    NonTerminalElement ntElem = (NonTerminalElement)pe;
                                    if (usefulNts.ContainsKey(ntElem) == false)
                                    {
                                        usefulNts[ntElem] = false;
                                    }
                                }
                                else if (pe.Type == ELEMENT_TYPE.TERMINAL)
                                {
                                    TerminalElement tElem = (TerminalElement)pe;
                                    if (usefulTerminals.Contains(tElem) == false)
                                    {
                                        usefulTerminals.Add(tElem);
                                    }
                                }
                            }
                        }
                    }
                }
            } while (change == true);

            SortedSet<NonTerminalElement> allNts = new SortedSet<NonTerminalElement>(env.NonTerminalList.Values);
            SortedSet<Production> allProds = new SortedSet<Production>();
            //fill all production set
            foreach (NonTerminalElement nt in allNts)
            {
                foreach (Production p in nt.ProductionList)
                {
                    allProds.Add(p);
                }
            }
            SortedSet<TerminalElement> allTerminals = new SortedSet<TerminalElement>(env.TerminalList);

            allNts.ExceptWith(usefulNts.Keys);
            allProds.ExceptWith(usefulProds);
            allTerminals.ExceptWith(usefulTerminals);
            foreach (NonTerminalElement nt in allNts)
            {
                env.ReportWarning(0, ERROR_TYPE.SEMANTIC, "Nonterminal " + nt + " is useless. it couldn't be derived by this grammar");
            }
            foreach (Production p in allProds)
            {
                env.ReportWarning(p.LineNo, ERROR_TYPE.SEMANTIC, "Production " + p + " is useless. it was never used");
            }
            foreach (TerminalElement t in allTerminals)
            {
                env.ReportWarning(t.LineNo, ERROR_TYPE.SEMANTIC, "Terminal " + t + " is useless. it was never used in useful production");
            }
        }

        private SortedSet<NonTerminalElement> getNullableNonTerminals()
        {
            //get all null productions
            var ntList = env.NonTerminalList.Values;
            var nullList = new SortedSet<NonTerminalElement>();
            //foreach (var nt in ntList)
            //{
            //    foreach (Production p in nt.ProductionList)
            //    {
            //        if (p.ProdElements.Count == 0)
            //        {
            //            nullList.Add(nt);
            //            break;
            //        }
            //    }
            //}
            
            //find all nullable nonterminals
            bool change = false;
            do
            {
                change = false;
                foreach (var nt in ntList)
                {
                    foreach (var p in nt.ProductionList)
                    {
                        int i = 0;
                        for (i = 0; i < p.ProdElements.Count; i++)
                        {
                            var pe = p.ProdElements[i];
                                                        
                            if (pe.Type != ELEMENT_TYPE.NONTERMINAL)
                                break;

                            var nte = (NonTerminalElement)pe;
                            if (!nullList.Contains(nte))
                                break;
                        }
                        if (i == p.ProdElements.Count)//nullable nonterminal
                        {
                            if (nullList.Contains(nt) == false)
                            {
                                nullList.Add(nt);
                                change = true;
                            }
                            break;
                        }
                        //else continue !!!
                    }
                }
            } while (change == true);

            return nullList;
        }
        
        private bool isGrammarCyclic()
        {
            var ntList = env.NonTerminalList.Values;
            //construct nonterminals dependecy graph
            //form vertices
            var graph = new DiGraphAsList();
            var vertices = new WeightedVertex<NonTerminalElement>[ntList.Count];
            for (int i = 0; i < ntList.Count; i++)
            {
                vertices[i] = new WeightedVertex<NonTerminalElement>(ntList[i]);
                graph.AddVertex(vertices[i]);
            }

            var nullList = getNullableNonTerminals();
            //now null list is ready
            //populate the graph with these productions
            //1. single productions
            //2. productions with more than one element at the right side but the last N-1 are nullable!!
            var potentiallyCyclicNTs = new SortedSet<NonTerminalElement>();
            foreach (var nt in ntList)
            {
                foreach (Production p in nt.ProductionList)
                {
                    //check if the production is one with the correct type
                    if (p.ProdElements.Count == 0)//not null productions
                        continue;
                    if (p.ProdElements[0].Type != ELEMENT_TYPE.NONTERMINAL)//not that,the first element is terminal 
                        continue;
                    if (p.ProdElements.Count > 1)//if one it is of the required type
                    {
                        int i = 0;
                        for (i = 1; i < p.ProdElements.Count; i++)
                        {
                            if (p.ProdElements[i].Type != ELEMENT_TYPE.NONTERMINAL)
                                break;
                            var nte = (NonTerminalElement)p.ProdElements[i];
                            if (nullList.Contains(nte) == false)
                                break;
                        }
                        if (i != p.ProdElements.Count)
                            continue;
                    }
                    //now we have a production with the required conditions
                    //create a dependecy from first element to production head
                    int firstElemIndex = env.NonTerminalList.Keys.IndexOf(p.ProdElements[0].Name);
                    int headIndex = env.NonTerminalList.Keys.IndexOf(p.NonTerminal.Name);
                    potentiallyCyclicNTs.Add(p.NonTerminal);
                    if (graph.IsEdge(vertices[firstElemIndex], vertices[headIndex]) == false)
                        graph.AddEdge(new Edge(
                            vertices[firstElemIndex], vertices[headIndex]
                            ));
                }
            }
            //now dependecy graph is formed check for cycles
            bool isCyclic=graph.IsCyclic();
            if (isCyclic)//report the cyclic nonterminals
            {
                var v = new NonCyclicNodesVisitor();
                graph.TopologicalOrderSort(v);
                potentiallyCyclicNTs.ExceptWith(v.NonCyclicList);
                string errStr = "You grammar has a cycle which may be caused by the following nonterminals ";
                foreach (NonTerminalElement nte in potentiallyCyclicNTs)
                {
                    errStr = errStr + nte+", ";
                }
                env.ReportError(0, ERROR_TYPE.SEMANTIC, errStr);
            }
            return isCyclic;
        }
        private class NonCyclicNodesVisitor : Visitor<Vertex>
        {
            public SortedSet<NonTerminalElement> NonCyclicList = new SortedSet<NonTerminalElement>(); 
            public void Visit(Vertex obj)
            {
                WeightedVertex<NonTerminalElement> ntVertex = (WeightedVertex<NonTerminalElement>)obj;
                NonCyclicList.Add(ntVertex.Key);
            }

            public bool HasDone()
            {
                return false;
            }
        }
        
        

#endregion

        #region semantic analysis
        private bool checkAttributeConsistency()
        {
            foreach (NonTerminalElement nt in env.NonTerminalList.Values)
            {
                foreach (Production p in nt.ProductionList)
                {
                    if (p.prodType != ProdType.Normal)
                        continue;
                    //check all attributes are given dependecies
                    int attrNum = nt.SynAttributeList.Count;
                    foreach (ParseElementBase pe in p.ProdElements)
                    {
                        if (pe.Type == ELEMENT_TYPE.NONTERMINAL)
                        {
                            NonTerminalElement elementNT = (NonTerminalElement)pe;
                            attrNum += elementNT.InhAttributeList.Count;
                        }
                    }
                    int actualDepNum = p.DependecyList.Count;
                    if (actualDepNum != attrNum)
                    {
                        env.ReportError(p.LineNo,ERROR_TYPE.SEMANTIC,"all Synthhesized attributes of nonterminal " + nt + " and all inherited attributes of elements of the production " + p + " should be given attribute evaluation dependecies");
                        return false;
                    }
                    //form production index data
                    int prodAttrNum = 0;
                    p.indexData = env.GetIndicesData(p, out prodAttrNum);
                    p.attrNum = prodAttrNum;
                    //form attribute instance nonterminal index data
                    foreach (AttributeDependecy ad in p.DependecyList)
                    {
                        NonTerminalElement attrNT = ad.BaseAttr.NT;
                        int attrNTIndex = env.NonTerminalList.IndexOfKey(ad.BaseAttr.NT.Name);
                        ad.BaseAttr.attrProdIndex = p.indexData[attrNTIndex][ad.BaseAttr.NTOIndex] + attrNT.GetAttributeIndex(ad.BaseAttr.TheAttribute);
                        foreach (AttributeInstance ai in ad.DependentAttrs)
                        {
                            attrNT = ai.NT;
                            attrNTIndex = env.NonTerminalList.IndexOfKey(ai.NT.Name);
                            try
                            {
                                ai.attrProdIndex = p.indexData[attrNTIndex][ai.NTOIndex] + attrNT.GetAttributeIndex(ai.TheAttribute);
                            }
                            catch (ParserGenerator.SyntaxAnalysisToolSet.ErrorException e)
                            {
                                if (e.Cause == ErrorCause.AttributeNotDefinedForThatNonTerminal)
                                {
                                    env.ReportError(p.LineNo,ERROR_TYPE.SEMANTIC,"Production Dependecy " + ad + " in Production " + p + " uses attribute " + ai.TheAttribute + " which is not declared as synthesized or inherited.");
                                }
                                else
                                {
                                    throw e;
                                }
                            }
                        }

                    }
                }
            }
            return true;
        }


        //return true on success
        private bool DoSemanticAnalysis(bool doStrongCyclicTest)
        {
            IList<NonTerminalElement> ntList = env.NonTerminalList.Values;
            //list of nonterminal which contains list of productions
            List<List<DiGraph>> ntProdDeps = new List<List<DiGraph>>();

            //list of dag sets for each nonterminal
            DagSet dagSets = new DagSet();

            for (int m = 0; m < ntList.Count; m++)
            {
                NonTerminalElement nt = ntList[m];
                DiGraph graph = new DiGraphAsList();
                int numOfAttrs = nt.InhAttributeList.Count + nt.SynAttributeList.Count;
                for (int i = 0; i < numOfAttrs; i++)
                {
                    graph.AddVertex(new Vertex());
                }
                dagSets.Add(new List<DiGraph>());
                dagSets[m].Add(graph);
            }
            //form dag for each production
            foreach (NonTerminalElement nt in ntList)
            {
                List<DiGraph> curNTGraphs = new List<DiGraph>();
                ntProdDeps.Add(curNTGraphs);
                foreach (Production prod in nt.ProductionList)
                {
                    if (prod.prodType == ProdType.Normal)
                        curNTGraphs.Add(getProdDigraph(prod, env.NonTerminalList));
                    else
                        curNTGraphs.Add(null);
                }
            }
            try
            {
                bool changed = false;
                do
                {
                    changed = false;
                    for (int i = 0; i < dagSets.Count; i++)
                    {
                        List<DiGraph> ntDagSet = dagSets[i];
                        for (int j = 0; j < ntDagSet.Count; j++)
                        {
                            for (int m = 0; m < ntList[i].ProductionList.Count; m++)
                            {
                                Production prod = ntList[i].ProductionList[m];
                                if (prod.prodType != ProdType.Normal)
                                    continue;
                                int baseVNum = dagSets[i][j].NumberOfVertices;
                                DiGraph DP = ntProdDeps[i][m];
                                if (doStrongCyclicTest == false)
                                {
                                    if (addProdToNT(
                                        i, ntList, baseVNum, DP,
                                        prod, dagSets) == true)
                                        changed = true;
                                }
                                else
                                {
                                    //perform strong cyclic test
                                    DiGraph newD = addNTSDepSetToNT(
                                        baseVNum, DP, prod,
                                        dagSets, null);
                                    int retIndex = FindEqualDag(ntDagSet, newD);
                                    if (retIndex == -1)
                                    {
                                        changed = true;
                                        ntDagSet[0] = newD;
                                    }
                                }
                            }

                        }
                    }
                } while (changed == true);
            }
            catch (CyclicException ce)
            {
                return false;
            }
            if (doStrongCyclicTest)
            {
                //form recursive evaluation of attributes data
                //first form nonterminals data
                ntEvalList = new List<NTEvaluation>();
                for (int i = 0; i < ntList.Count; i++)
                {
                    NTAttrEvalVisitor visitor = new NTAttrEvalVisitor(ntList[i]);
                    DiGraph ntGraph = dagSets[i][0];
                    ntGraph.TopologicalOrderSort(visitor);
                    ntEvalList.Add(visitor.EvalResult);
                }
                //form production eval data
                for (int i = 0; i < ntList.Count; i++)
                {
                    prodEvalData.Add(new List<ProductionEval>());
                    for (int j = 0; j < ntList[i].ProductionList.Count; j++)
                    {
                        if (ntList[i].ProductionList[j].prodType != ProdType.Normal)
                            continue;
                        int baseVNum = dagSets[i][0].NumberOfVertices;
                        DiGraph DP = ntProdDeps[i][j];
                        int numOfEvalFuncs = ntEvalList[i].GetEvalFuncsNum();
                        DiGraph fullGraph = addNTSDepSetToNT(
                            baseVNum, DP, ntList[i].ProductionList[j],
                            dagSets, null, true);
                        ProdAttrEvalVisitor visitor = new ProdAttrEvalVisitor(
                            ntList[i].ProductionList[j], ntEvalList,
                            ntList, numOfEvalFuncs);
                        fullGraph.TopologicalOrderSort(visitor);
                        prodEvalData[i].Add(
                            visitor.ResultProdEval);
                    }
                }
            }
            return true;
        }

        private BitArray getReachableVertices(DiGraph g, Vertex v)
        {
            ReachableNodesVisitor visitor = new ReachableNodesVisitor(g);
            g.DepthFirstTraversal(v, visitor);
            return visitor.ConnectedMask;
        }

        private DiGraph getProdDigraph(Production prod, SortedList<string, NonTerminalElement> ntList)
        {
            DiGraph retGraph = new DiGraphAsList();

            int vertexNum = prod.attrNum;
            Vertex[] varray = new Vertex[vertexNum];
            for (int i = 0; i < vertexNum; i++)
                varray[i] = new Vertex();
            for (int i = 0; i < varray.Length; i++)
            {
                retGraph.AddVertex(varray[i]);
            }
            foreach (AttributeDependecy ad in prod.DependecyList)
            {
                int index2 = ad.BaseAttr.attrProdIndex;
                int index1 = 0;
                foreach (AttributeInstance ai in ad.DependentAttrs)
                {
                    index1 = ai.attrProdIndex;
                    Edge newEdge = new Edge(varray[index1], varray[index2]);
                    retGraph.AddEdge(newEdge);
                }
            }
            return retGraph;
        }

        private int FindEqualDag(List<DiGraph> dagList, DiGraph dag)
        {
            bool dagsEqual = false;
            for (int i = 0; i < dagList.Count; i++)
            {
                if (dag.NumberOfVertices != dagList[i].NumberOfVertices ||
                    dag.NumberOfEdges != dagList[i].NumberOfEdges)
                    continue;
                dagsEqual = true;
                foreach (Edge e in dagList[i].Edges())
                {
                    Vertex v0 = e.V0;
                    Vertex v1 = e.V1;
                    if (dag.IsEdge(v0, v1) == false)
                    {
                        dagsEqual = false;
                        break;
                    }
                }
                if (dagsEqual)
                    return i;
            }
            return -1;
        }

        //this method will return true if new dags was added
        private bool addProdToNT(int ntIndex, IList<NonTerminalElement> ntList, int baseVNum, DiGraph DP, Production prod, DagSet dagSet)
        {
            //this double array will carry 
            //all possible combinations of indices of nonterminal dags
            List<List<int>> nDagSelectorMaxs = new List<List<int>>();
            List<List<int>> nDagSelectors = new List<List<int>>();
            for (int i = 0; i < prod.indexData.Keys.Count; i++)
            {
                int ntElementIndex = prod.indexData.Keys[i];

                List<int> newSetsIndicesMax = new List<int>(prod.indexData.Values[i].Count);
                List<int> newSetsIndices = new List<int>(prod.indexData.Values[i].Count);

                nDagSelectorMaxs.Add(newSetsIndicesMax);
                nDagSelectors.Add(newSetsIndices);
                for (int j = 0; j < prod.indexData.Values[i].Count; j++)
                {
                    newSetsIndices.Add(0);
                    newSetsIndicesMax.Add(dagSet[ntElementIndex].Count - 1);
                }
            }
            //
            bool changed = false;
            do
            {
                DiGraph newGraph = addNTSDepSetToNT(baseVNum, DP, prod, dagSet, nDagSelectors);
                int iFound = FindEqualDag(dagSet[ntIndex], newGraph);
                if (iFound == -1)
                {
                    dagSet[ntIndex].Add(newGraph);
                    changed = true;
                }

            } while (getNextPermutations(nDagSelectors, nDagSelectorMaxs) == true);
            return changed;

        }
        //returns true if more permutations are possible
        private bool getNextPermutations(List<List<int>> nDagSelector, List<List<int>> maxs)
        {
            for (int i = 0; i < maxs.Count; i++)
            {
                for (int j = 0; j < maxs[i].Count; j++)
                {
                    if (nDagSelector[i][j] == maxs[i][j])
                    {
                        nDagSelector[i][j] = 0;
                    }
                    else
                    {
                        nDagSelector[i][j]++;
                        return true;
                    }
                }
            }
            return false;

        }

        //it is assumed that the nonterminals in the production
        //will not add any new vertices to DP
        //this method will return null if cycle is found
        //if ntDagSelector is null then first dag will be used
        private DiGraph addNTSDepSetToNT(int baseVNum, DiGraph DP, Production prod, DagSet dagSet,
            //first set contains data of nonterminals present in the production
            //second set contains dag indices that will be selected
            //for each related ntIndex in production's index data
            List<List<int>> ntDagSelector, bool returnFullGraph)
        {
            //copy DP to new dag D
            DiGraph D = new DiGraphAsList();
            Vertex[] varray = new Vertex[DP.NumberOfVertices];
            for (int i = 0; i < DP.NumberOfVertices; i++)
            {
                varray[i] = new Vertex();
                D.AddVertex(varray[i]);
            }
            foreach (Edge e in DP.Edges())
            {
                Vertex v0 = varray[e.V0.Number];
                Vertex v1 = varray[e.V1.Number];
                if (!D.IsEdge(v0, v1))
                    D.AddEdge(new Edge(v0, v1));
            }
            //now add production attributes dependecies to the graph
            SortedList<int, List<int>> indexData = prod.indexData;
            for (int i = 0; i < indexData.Values.Count; i++)
            {
                int ntIndex = indexData.Keys[i];
                for (int j = 0; j < indexData.Values[i].Count; j++)
                {
                    int selGraph = 0;
                    if (ntDagSelector != null)
                        selGraph = ntDagSelector[i][j];
                    int ntAttrIndex = indexData.Values[i][j];
                    DiGraph g2 = dagSet[ntIndex][selGraph];
                    foreach (Edge e in g2.Edges())
                    {
                        Vertex v0 = varray[e.V0.Number + ntAttrIndex];
                        Vertex v1 = varray[e.V1.Number + ntAttrIndex];
                        //several productions' graphs can contribute the same edge
                        if (!D.IsEdge(v0, v1))
                            D.AddEdge(new Edge(v0, v1));
                    }
                }
            }
            //now the new dag is calculated
            //check for circularity
            if (D.IsCyclic())
            {
                throw new CyclicException();
            }
            if (returnFullGraph == true)
                return D;
            //form new dag for the base NonTerminal
            DiGraph newGraph = new DiGraphAsList();
            //add vertices
            for (int i = 0; i < baseVNum; i++)
            {
                newGraph.AddVertex(varray[i]);
            }
            //add edges
            for (int i = 0; i < baseVNum; i++)
            {
                //foreach vertex in base nt find reachable vertices in the base nt
                BitArray rVertices = getReachableVertices(D, varray[i]);
                for (int j = 0; j < baseVNum; j++)
                {
                    if (rVertices[j] == true && i != j)
                    {
                        //if there is a path from i to j add edge (i,j)
                        newGraph.AddEdge(new Edge(varray[i], varray[j]));
                    }
                }
            }
            return newGraph;
        }

        private DiGraph addNTSDepSetToNT(int baseVNum, DiGraph DP, Production prod, DagSet dagSet,

            List<List<int>> ntDagSelector)
        {
            return addNTSDepSetToNT(baseVNum, DP, prod, dagSet, ntDagSelector, false);
        }
        internal List<List<ProductionEval>> prodEvalData = new List<List<ProductionEval>>();
        internal List<NTEvaluation> ntEvalList;
        #endregion
    }
    #region HelperClasses
    class DFAEntry
    {
        public DFAState state;
        public ParseTreePositionSet positions;
    }
    internal class CyclicException : System.Exception
    {
    }
    #endregion HelperClasses
}      