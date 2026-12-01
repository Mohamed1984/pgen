using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;
using ParserUtilities;

namespace ParserGenerator.SemanticAnalysisToolSet
{
    public class ReachableNodesVisitor : ParserUtilities.Visitor<Vertex>
    {
        public ReachableNodesVisitor(DiGraph g)
        {
            bArray = new BitArray(g.NumberOfVertices, false);
        }

        private BitArray bArray;

        public BitArray ConnectedMask
        {
            get { return bArray; }
        }

        public void Visit(Vertex obj)
        {
            bArray[obj.Number] = true;
        }

        public bool HasDone()
        {
            return false;
        }
        public override string ToString()
        {
            string ret = "{";
            for (int i = 0; i < bArray.Count; i++)
                ret = ret + "" + bArray[i] + ",";
            ret = ret + "}";
            return ret;
        }

    }
}
