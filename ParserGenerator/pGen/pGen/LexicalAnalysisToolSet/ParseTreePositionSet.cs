using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;

namespace ParserGenerator.LexicalAnalysisToolSet
{
    public class ParseTreePositionSet
    {
        public ParseTreePositionSet()
        {
        }

        public ParseTreePositionSet(IEnumerable<ParseTreePosition> ar)
        {
            foreach (ParseTreePosition p in ar)
            {
                Add(p);
            }
        }

        public ParseTreePositionSet Clone()
        {
            ParseTreePositionSet ret = new ParseTreePositionSet();

            ret.charList.UnionWith(charList);
            ret.accList.UnionWith(accList);
            ret.markList.UnionWith(markList);
            ret.maccList.UnionWith(maccList);
            return ret;
        }
        public void Add(ParseTreePosition p)
        {
            switch (p.Type())
            {
                case PositionType.NORMAL:
                    charList.Add((CharPos)p);
                    break;
                case PositionType.ACCEPTING:
                    accList.Add((AcceptingNode)p);
                    break;
                case PositionType.MARK:
                    markList.Add((MarkNode)p);
                    break;
                case PositionType.MARKACCEPTING:
                    maccList.Add((MarkAcceptingNode)p);
                    break;
                default:
                    throw new Exception("Logic error: trial to put invalid position in a set");
            }
        }

        public void Clear()
        {
            charList.Clear();
            accList.Clear();
            markList.Clear();
            maccList.Clear();
        }
        public bool Contains(ParseTreePosition p)
        {
            if (p is CharPos && charList.Contains((CharPos)p))
                return true;

            if (p is AcceptingNode && accList.Contains((AcceptingNode)p))
                return true;

            if (p is MarkNode && markList.Contains((MarkNode)p))
                return true;

            if (p is MarkAcceptingNode && maccList.Contains((MarkAcceptingNode)p))
                return true;

            return false;
        }

        //adds another set to the current one
        public void CombineSet(ParseTreePositionSet x)
        {
            charList.UnionWith(x.charList);
            accList.UnionWith(x.accList);
            markList.UnionWith(x.markList);
            maccList.UnionWith(x.maccList);
            //ArrayList ProdElements = x.GetPositions();
            //foreach (ParseTreePosition p in ProdElements)
            //{
            //    Add(p);
            //}
        }

        public SortedSet<CharPos> GetCharPositions()
        {
            SortedSet<CharPos> s = new SortedSet<CharPos>();
            s.UnionWith(charList);
            return s;
        }

        public SortedSet<AcceptingNode> GetAcceptingPositions()
        {
            SortedSet<AcceptingNode> s = new SortedSet<AcceptingNode>();
            s.UnionWith(accList);
            return s;
        }
        public SortedSet<MarkNode> GetMarkPositions()
        {
            SortedSet<MarkNode> s = new SortedSet<MarkNode>();
            s.UnionWith(markList);
            return s;
        }


        public SortedSet<MarkAcceptingNode> GetMarkAcceptingPositions()
        {
            SortedSet<MarkAcceptingNode> s = new SortedSet<MarkAcceptingNode>();
            s.UnionWith(maccList);
            return s;
        }

        public SortedSet<ParseTreePosition> GetPositions()
        {
            SortedSet<ParseTreePosition> s = new SortedSet<ParseTreePosition>();
            s.UnionWith(charList);
            s.UnionWith(accList);
            s.UnionWith(markList);
            s.UnionWith(maccList);
            return s;
        }

        //static CharPosComparer comparer = new CharPosComparer();
        public char[] GetFollowChars()
        {
            SortedSet<char> ret = new SortedSet<char>();
            //Dictionary<char, char> ret = new Dictionary<char, char>();
            foreach (CharPos p in charList)
            {
                ret.Add(p.Ch);
                //if (!ret.ContainsKey(p.Ch))
                //  ret[p.Ch]='0';
            }
            foreach (MarkNode markNode in markList)
            {
                foreach (CharPos cp in markNode.FollowSet.charList)
                {
                    ret.Add(cp.Ch);
                    //if (!ret.ContainsKey(cp.Ch))
                    //  ret[cp.Ch] = '0';
                }
            }

            char[] retCh = new char[ret.Count];
            ret.CopyTo(retCh, 0);
            return retCh;

        }

        public ParseTreePositionSet GetFollowPositions(char c)
        {
            ParseTreePositionSet ret = addFollowPositions(
                new ParseTreePositionSet(), charList, c);

            foreach (MarkNode markNode in markList)
            {
                ret = addFollowPositions(
                    ret, markNode.FollowSet.charList, c);
            }
            return ret;
        }
        private ParseTreePositionSet addFollowPositions(ParseTreePositionSet result, SortedSet<CharPos> charList, char c)
        {
            ParseTreePositionSet ret = result;

            //bool charFound=false;

            foreach (CharPos cp in charList)
            {
                if (cp.Ch == c)
                    ret.CombineSet(cp.FollowSet);
            }
            //CharPos val = new CharPos(c, 0);

            //charList.Sort();

            //int Index = 0;
            //while (Index < charList.Count)
            //{
            //    if (val.CompareTo( charList[Index]) == 0)
            //        break;
            //    Index++;
            //}
            //if (charFound==false)
            //    return ret;

            //while (true)
            //{
            //    if (Index >= charList.Count)
            //        break;
            //    CharPos curPos = (CharPos)charList[Index];
            //    if (curPos.Ch != c)
            //        break;
            //    ParseTreePositionSet follow = curPos.FollowSet;
            //    ret.CombineSet(follow);
            //    Index++;
            //}
            return ret;
        }

        public bool IsEqualSet(ParseTreePositionSet s)
        {
            if (!charList.SetEquals(s.charList))
                return false;
            if (!accList.SetEquals(s.accList))
                return false;
            if (!markList.SetEquals(s.markList))
                return false;
            if (!maccList.SetEquals(s.maccList))
                return false;
            return true;
        }

        /*
         private bool isEqualArrays(ArrayList x, ArrayList y)
         {
             if (x.Count != y.Count)
                 return false;
             foreach (object o1 in x)
             {
                 if (!y.Contains(o1))
                     return false;
             }
             return true;
         }
         */
        public override string ToString()
        {
            string ret = "{";
            foreach (ParseTreePosition pos in charList)
            {
                ret = ret + pos.Pos + ",";
            }
            foreach (ParseTreePosition pos in accList)
            {
                ret = ret + "ACC" + pos.Pos + ",";
            }
            foreach (ParseTreePosition pos in markList)
            {
                ret = ret + "M" + pos.Pos + ",";
            }
            foreach (ParseTreePosition pos in maccList)
            {
                ret = ret + "MACC" + pos.Pos + ",";
            }
            ret = ret + "}";
            return ret;
        }

        private SortedSet<CharPos> charList = new SortedSet<CharPos>();
        private SortedSet<AcceptingNode> accList = new SortedSet<AcceptingNode>();
        private SortedSet<MarkNode> markList = new SortedSet<MarkNode>();
        private SortedSet<MarkAcceptingNode> maccList = new SortedSet<MarkAcceptingNode>();
    }
    //class CharPosComparer : IComparer
    //{

    //    public int Compare(object x, object y)
    //    {
    //        CharPos cx = (CharPos)x;
    //        CharPos cy = (CharPos)y;
    //        if (cx.Ch > cy.Ch)
    //            return 1;
    //        if (cx.Ch < cy.Ch)
    //            return -1;
    //        return 0;
    //    }
    //}
}
