export module Parser:Edge;


import :Vertex;
import :GraphException;


import std;

using namespace std;

export namespace ParserUtilities
{
    class Edge
    {
    
    public:
        Edge(Vertex& vertex0, Vertex& vertex1) :
            v0(vertex0), v1(vertex1)
        {
        }
    protected:
        Vertex& v0;
        Vertex& v1;
    public:
        Vertex& GetV0()
        {
            return v0;
        }
        Vertex& GetV1()
        {
            return v1;
        }

        

        Vertex& Mate(Vertex& vert)
        {
            if (v0 == vert)
                return v1;
            else if (v1 == vert)
                return v0;
            else
                throw GraphException("Vertex is not in the edge");
        }



        virtual Edge* Clone()
        {
            return new Edge(v0, v1);
        }
    };
}
