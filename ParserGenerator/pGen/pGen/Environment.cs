using ParserGenerator;
using ParserGenerator.LexicalAnalysisToolSet;
using ParserGenerator.SemanticAnalysisToolSet;
using ParserGenerator.SyntaxAnalysisToolSet;
using System;
using System.Collections;
using System.Collections.Generic;

using Attribute = ParserGenerator.SemanticAnalysisToolSet.Attribute;

namespace Parser
{
	public class Environment : EnvironmentBase
	{
		public Environment()
		{
			er = new ErrorReporter();

			regList = new SortedList<string, ParseTreeNode>();

			ErrorTerminal = new TerminalElement("_ERROR", null, null, -1);

			AddTerminal(ErrorTerminal);

			formEOFTerminal();
			formMGoalNonTerminal();
		}

		#region parse work outputs
		public bool AttributTransformationUsed = false;
		public ParseTreeNode CombinedTree;
		public SortedList<string, NonTerminalElement> NonTerminalList = new SortedList<string, NonTerminalElement>();
		public TerminalElement ErrorTerminal;
		public SortedSet<TerminalElement> TerminalList = new SortedSet<TerminalElement>();
		public string lexErrorCode = "";
		public string headCode = "";
		public Production MGoalProduction;

		public TerminalElement eofTerminal;
		//public string eofActionString="//decrement lStart so that we return eof again next time\r\nlStart--;\r\nreturn tok;";

		public string tokenActionString = "\nreturn tok;\n";
		public string defaultActionString = null;
		public const char EOF = '\xffff';
		public const char OtherChar = '\xfdd0';

		public int RegExpSectionLineNo = 0;

		//this set contains all characters that the user used explicitly in its grammar definition
		//this set is actually used to find its complement ! the unused characters group !
		//the user can reference the unused character group using the exclusion operator
		public SortedSet<char> referencedChars = new SortedSet<char>();
		#endregion

		#region ouput public methods
		public ErrorReporter ErrReporter
		{
			get
			{
				return er;
			}
		}
		public override bool ErrorFlag
		{
			set
			{
				ErrFlag = true;
			}
			get
			{
				return ErrFlag;
			}
		}

		public void ReportError(int lineNo, ERROR_TYPE type, string msg)
		{
			er.AddError(lineNo, type, "Error:" + msg);
			ErrFlag = true;
		}
		public void ReportWarning(int lineNo, ERROR_TYPE type, string msg)
		{
			er.AddError(lineNo, type, "Warning:" + msg);
		}
		public void ReportInfo(int lineNo, ERROR_TYPE type, string msg)
		{
			er.AddError(lineNo, type, "Info:" + msg);
		}


		public SortedList<int, List<int>> GetIndicesData(Production prod, out int prodAttrNum)
		{
			//this contains  the occurence number of nonterminal in a production and 
			//the absIndex of that nonterminal in the production
			//base nonterminal has absIndex=0
			SortedList<int, List<int>> ntIndexData = new SortedList<int, List<int>>();

			int keyIndex = NonTerminalList.IndexOfKey(prod.NonTerminal.Name);
			ntIndexData[keyIndex] = new List<int>();
			ntIndexData[keyIndex].Add(0);


			int attrOffset = prod.NonTerminal.InhAttributeList.Count + prod.NonTerminal.SynAttributeList.Count;
			foreach (ParseElementBase pe in prod.ProdElements)
			{
				if (pe.Type == ParserGenerator.SyntaxAnalysisToolSet.ELEMENT_TYPE.NONTERMINAL)
				{
					NonTerminalElement nt = (NonTerminalElement)pe;
					keyIndex = NonTerminalList.IndexOfKey(nt.Name);
					if (ntIndexData.ContainsKey(keyIndex) == false)
					{
						ntIndexData[keyIndex] = new List<int>();
					}

					ntIndexData[keyIndex].Add(attrOffset);
					attrOffset += nt.InhAttributeList.Count + nt.SynAttributeList.Count;
				}
			}
			prodAttrNum = attrOffset;
			return ntIndexData;
		}

		public string GetRegExpNameByCodeIndex(int codeIndex)
		{
			foreach (TerminalElement t in TerminalList)
			{
				if (t.CodeIndex == codeIndex)
				{
					return t.Name;
				}
			}
			return "";
		}
		#endregion

		#region temporary parse work area
		public SortedList<string, ParseTreeNode> regList;

		private ErrorReporter er = null;

		private SortedDictionary<String, TerminalElement> regExpTerminalDict = new SortedDictionary<string, TerminalElement>();

		private SortedDictionary<String, TerminalElement> inlineTerminalDict = new SortedDictionary<string, TerminalElement>();

		private int inlineTokenCounter = 0;

		public NonTerminalElement CurProdBaseNT = null;
		public List<Production> CurProdList = new List<Production>();

		private SortedList<string, int> ntOccurences = new SortedList<string, int>();

		int precCounter = 1;

		#endregion


		#region helper functions
		private void formEOFTerminal()
		{

			CharPos cp = new CharPos(EOF);
			ConNode head = new ConNode();
			AcceptingNode acc = new AcceptingNode();
			acc.CodeIndex = TerminalList.Count;
			head.LeftNode = cp;
			head.RightNode = acc;
			string regName = "_EOF";
			TerminalElement t = new TerminalElement(regName, head, "", TerminalList.Count);
			eofTerminal = t;
			AddTerminal(t);
		}
		private void formMGoalNonTerminal()
		{
			string goalName = "Goal";
			string mGoalName = "_MGoal";
			NonTerminalElement goal = new NonTerminalElement(goalName);

			NonTerminalElement mg = new NonTerminalElement(mGoalName);

			Production p = new Production(mg, false);
			p.ProdElements.Add(goal);
			mg.ProductionList.Add(p);
			NonTerminalList.Add(goalName, goal);
			//NonTerminalList.Add(mGoalName, mg);
			MGoalProduction = p;
		}
		private TerminalElement formRegExpForInlineToken(char[] token, int LineNo)
		{
			foreach (var ch in token)
			{
				referencedChars.Add(ch);
			}
			string regName = "_" + inlineTokenCounter;
			inlineTokenCounter++;
			//form the tree
			ConNode head = new ConNode();
			int cindex = TerminalList.Count;
			AcceptingNode aNode = new AcceptingNode();
			aNode.CodeIndex = cindex;
			head.RightNode = aNode;

			Queue<ParseTreeNode> treeFormer = new Queue<ParseTreeNode>();
			for (int i = token.Length - 1; i >= 0; i--)
				treeFormer.Enqueue(new CharPos(token[i]));

			while (treeFormer.Count > 1)
			{
				int initialCount = treeFormer.Count;
				//if odd number
				if (initialCount % 2 != 0)
				{
					ParseTreeNode n = treeFormer.Dequeue();
					treeFormer.Enqueue(n);
				}
				for (int i = 0; i < initialCount / 2; i++)
				{
					ParseTreeNode right = treeFormer.Dequeue();
					ParseTreeNode left = treeFormer.Dequeue();
					ConNode root = new ConNode();
					root.LeftNode = left;
					root.RightNode = right;
					treeFormer.Enqueue(root);
				}
			}
			head.LeftNode = treeFormer.Dequeue();

			regList.Add(regName, head);
			TerminalElement newTerm = new TerminalElement(regName, head, tokenActionString, cindex);
			newTerm.Name = new string(token);
			AddInlineTerminal(newTerm.Name, newTerm);
			newTerm.LineNo = LineNo;
			return newTerm;
		}

		private bool checkAttributeValid(string attrNTName, string attrName, int OcIndex, string attrType, int LineNo)
		{
			if (ntOccurences.ContainsKey(attrNTName) == false)
			{
				ReportError(LineNo, ERROR_TYPE.SEMANTIC, "non terminal " + attrNTName + " of attribute " + attrName + " not found in production");
				return false;
			}
			else if (OcIndex >= ntOccurences[attrNTName])
			{
				ReportError(LineNo, ERROR_TYPE.SEMANTIC, "attribute " + attrName + " nonterminal index is more than the index of last nonterminal " + attrNTName);
				return false;
			}
			return true;
		}

		public bool IsInlineTerminal(TerminalElement t)
		{
			if (t.regName[0] == '_')
				return true;
			return false;
		}
		#endregion

		#region syntax analyzer access methods
		public void AddTerminal(TerminalElement t)
		{
			TerminalList.Add(t);
			regExpTerminalDict.Add(t.Name, t);
		}
		public void AddInlineTerminal(string value, TerminalElement t)
		{
			TerminalList.Add(t);
			inlineTerminalDict.Add(value, t);
		}
		public ParseTreeNode FormParseTreeOfString(char[] str)
		{
			foreach (var ch in str)
			{
				referencedChars.Add(ch);
			}

			ParseTreeNode result = new CharPos(str[0]);

			for (int i = 1; i < str.Length; i++)
			{
				CharPos cp = new CharPos(str[i]);

				ConNode tNode = new ConNode();
				tNode.LeftNode = result;
				tNode.RightNode = cp;
				result = tNode;
			}
			return result;
		}

		public ParseTreeNode FormParseTreeOfExclusion(char[] str)
		{

			var node = new ExclusionNode { ExcludedChars = new SortedSet<char>() };
			foreach (var ch in str)
			{
				node.ExcludedChars.Add(ch);
			}

			//add EOF to excluded chars such that it is not included in the terminal characters
			node.ExcludedChars.Add(EOF);
			return node;
		}
		public ParseTreeNode IncludeRegExp(char[] data, int LineNo)
		{
			ParseTreeNode ret;
			string regName = new string(data);
			if (regList.ContainsKey(regName) == true)
			{

				ParseTreeNode no = regList[regName];

				if (no.Type() == PositionType.MARK)
				{
					ReportError(LineNo, ERROR_TYPE.SYNTAX, "can't nest a regular expression " + regName + " into another one because it has lookahead operator");
				}
				ret = no.Clone();
			}
			else
			{
				ReportError(LineNo, ERROR_TYPE.SYNTAX, "cannot nest nonexistant terminal " + regName);

				ret = new ParseTreeNode();
			}
			return ret;
		}


		public void ProcessTokenAction(char[] regExpName, string theCode, int LineNo)
		{
			string regName = new string(regExpName);

			if (regList.ContainsKey(regName) == false)
			{
				ReportError(LineNo, ERROR_TYPE.SYNTAX, "Regular expression " + regName + " not defined");
				return;
			}
			ParseTreeNode no = regList[regName];
			int cindex = TerminalList.Count;
			ConNode head = new ConNode();

			if (no.Type() != PositionType.MARK)
			{
				AcceptingNode acc = new AcceptingNode();

				acc.CodeIndex = cindex;
				head.LeftNode = no;
				head.RightNode = acc;
			}
			else
			{
				MarkAcceptingNode rend = new MarkAcceptingNode();

				ConNode c1 = new ConNode();
				ConNode c2 = new ConNode();
				ParseTreeNode lNode = no.LeftNode;
				ParseTreeNode rNode = no.RightNode;
				c1.LeftNode = lNode;
				c1.RightNode = no;
				c2.LeftNode = c1;
				c2.RightNode = rNode;
				head.LeftNode = c2;
				head.RightNode = rend;

				MarkNode mNode = (MarkNode)no;
				mNode.LeftNode = null;
				mNode.RightNode = null;
				mNode.AssociatedMarkAcceptingNode = rend;

				rend.CodeIndex = cindex;
			}
			TerminalElement newTerm = new TerminalElement(regName, head, theCode, cindex);
			newTerm.LineNo = LineNo;
			AddTerminal(newTerm);
		}

		//form combined tree of all terminal declarations
		public void FormCombinedTree()
		{

			CombinedTree = null;


			//replace each exclusion node with its equivalent OR Node
			foreach (var terminal in TerminalList)
			{
				if (terminal != null && terminal.CodeIndex != -1)
				{
					terminal.regTree.Construct(this);
				}
			}

			//create nullable, first set, last set, followset
			Queue<ParseTreeNode> treeFormer = new Queue<ParseTreeNode>();
			foreach (TerminalElement td in TerminalList)
			{
				if (td != null && td.CodeIndex != -1)
				{
					td.regTree.CreateNullable();
					td.regTree.CreateFirstSet();
					td.regTree.CreateLastSet();
					td.regTree.CreateFollowSet();
					treeFormer.Enqueue(td.regTree);
				}
			}
			while (treeFormer.Count > 1)
			{
				OrNode newHead = new OrNode();
				newHead.LeftNode = treeFormer.Dequeue();
				newHead.RightNode = treeFormer.Dequeue();
				treeFormer.Enqueue(newHead);
			}
			CombinedTree = treeFormer.Dequeue();

			foreach (TerminalElement td in TerminalList)
			{
				if (td != null)
					td.regTree = null;
			}
		}

		public TerminalElement GetTerminalByRegName(char[] name)
		{
			return regExpTerminalDict[new string(name)];
		}

		public TerminalElement GetInlineTerminalByValue(char[] value)
		{
			return inlineTerminalDict[new string(value)];
		}

		public TerminalElement GetInlineToken(char[] inlineTokenString, bool isErrorProd, int LineNo)
		{
			string tName = new string(inlineTokenString);
			if (inlineTerminalDict.ContainsKey(tName))
			{
				return inlineTerminalDict[tName];
			}
			else
			{
				if (isErrorProd == false)
					return formRegExpForInlineToken(inlineTokenString, LineNo);
				else
				{
					ReportError(LineNo, ERROR_TYPE.SEMANTIC, "" + tName + " : You can't define new terminals in an error production !");
					return null;
				}
			}
		}

		public NonTerminalElement GetNTByName(char[] ntNameChs, bool IsErrorNT, int LineNo)
		{
			string ntName = new string(ntNameChs);
			if (IsErrorNT == false)
			{
				if (NonTerminalList.ContainsKey(ntName))
				{
					return NonTerminalList[ntName];
				}
				else
				{
					NonTerminalElement newNT = new NonTerminalElement(ntName);
					NonTerminalList.Add(ntName, newNT);
					return newNT;
				}
			}
			else
			{
				if (NonTerminalList.ContainsKey(ntName))
				{
					return NonTerminalList[ntName];
				}
				else
				{
					ReportError(LineNo, ERROR_TYPE.SEMANTIC, "You can't define new nonterminals " + ntName + " in an error production");
					return null;
				}
			}
		}
		public NonTerminalElement GetProductionBaseNT(char[] ntName, bool isErrorProd, int LineNo)
		{
			string idstr = new string(ntName);

			if (ntOccurences.ContainsKey(idstr) == false)
				ntOccurences.Add(idstr, 1);
			else
			{
				ntOccurences[idstr] = ntOccurences[idstr] + 1;
			}
			return GetNTByName(ntName, isErrorProd, LineNo);

		}

		public ParseElementBase GetProductionIdItem(char[] idval, bool isErrorProd, int LineNo)
		{
			string idstr = new string(idval);
			if (regExpTerminalDict.ContainsKey(idstr))
			{
				return GetTerminalByRegName(idval);
			}
			else
			{
				if (ntOccurences.ContainsKey(idstr) == false)
					ntOccurences.Add(idstr, 1);
				else
				{
					ntOccurences[idstr] = ntOccurences[idstr] + 1;
				}
				return GetNTByName(idval, isErrorProd, LineNo);
			}
		}

		public Attribute ProcessAttributeDecl(string attrNTName, string attrName, int OcIndex, string attrType, int LineNo)
		{
			if (checkAttributeValid(attrNTName, attrName, OcIndex, attrType, LineNo) == false)
				return null;

			NonTerminalElement attrNT = NonTerminalList[attrNTName];
			try
			{
				return attrNT.AddAttribute(attrName, attrType);
			}
			catch (ParserGenerator.SyntaxAnalysisToolSet.ErrorException e)
			{
				ReportError(LineNo, ERROR_TYPE.SEMANTIC, "attribute " + attrNTName + "." + attrName + " has already been defined with different type");
			}

			return null;
		}

		public AttributeInstance ProcessAttributeInstDecl(string attrNTName, string attrName, int OcIndex, string attrType, bool isBaseNT, int LineNo)
		{

			if (checkAttributeValid(attrNTName, attrName, OcIndex, attrType, LineNo) == false)
				return null;

			NonTerminalElement attrNT = NonTerminalList[attrNTName];

			Attribute attr = null;
			if (isBaseNT)
			{
				if (CurProdBaseNT == attrNT && OcIndex == 0)
					attr = attrNT.AddSynAttribute(attrName, attrType);
				else
					attr = attrNT.AddInhAttribute(attrName, attrType);

			}
			else
			{
				attr = attrNT.AddAttribute(attrName, attrType);
			}

			AttributeInstance attrInst = new AttributeInstance(attrNT, attr, OcIndex);
			return attrInst;
		}

		public AttributeDependecy ProcessDependecyRelation(AttributeInstance baseAttr, List<AttributeInstance> dependentAttrs, string code)
		{
			AttributTransformationUsed = true;
			AttributeDependecy ad = new AttributeDependecy();

			ad.BaseAttr = baseAttr;

			//parse base 
			foreach (AttributeInstance ai in dependentAttrs)
			{
				ad.DependentAttrs.Add(ai);
			}
			ad.AssocCode = code;

			foreach (Production p in CurProdList)
			{
				p.AddAttributeDependecy(ad);
			}
			return ad;
		}

		public void AddProductionDecl(string code, int LineNo)
		{
			foreach (Production p in CurProdList)
			{
				p.AssocCode = code;
				p.NonTerminal = CurProdBaseNT;
				CurProdBaseNT.ProductionList.Add(p);
				p.LineNo = LineNo;
			}
			CurProdList = new List<Production>();
			CurProdBaseNT = null;
		}


		public TerminalElement GetSettingsTerminalById(char[] idChs, int LineNo)
		{
			string idstr = new string(idChs);
			if (regExpTerminalDict.ContainsKey(idstr))
			{
				return regExpTerminalDict[idstr];
			}
			else
			{
				ReportError(LineNo, ERROR_TYPE.SYNTAX, "Regular expression " + idstr + " is not declared");
				return null;
			}
		}

		public TerminalElement GetSettingsTerminalByString(char[] tokChs, int LineNo)
		{
			string tokstr = new string(tokChs);
			if (inlineTerminalDict.ContainsKey(tokstr))
			{
				return inlineTerminalDict[tokstr];
			}
			else
			{
				ReportError(LineNo, ERROR_TYPE.SYNTAX, "token " + tokstr + " were not defined in any previous declaration");
				return null;
			}
		}
		public void ProcessPrecSetting(List<TerminalElement> terminalList, int LineNo)
		{
			//int precCounter = 1;

			foreach (TerminalElement td in terminalList)
			{
				//td.precGroupId = precGroupCounter;
				td.precIndex = precCounter;
			}

			precCounter++;
		}
		public void ProcessLeftSetting(List<TerminalElement> terminalList, int LineNo)
		{
			foreach (TerminalElement t in terminalList)
			{
				t.assoc = ASSOCIATIVITY.LEFT;
			}
		}

		public void ProcessRightSetting(List<TerminalElement> terminalList, int LineNo)
		{
			foreach (TerminalElement t in terminalList)
			{
				t.assoc = ASSOCIATIVITY.RIGHT;
			}
		}
		#endregion

		#region private fields
		private bool ErrFlag = false;

		#endregion

	}
}
