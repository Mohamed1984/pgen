export module Parser:WeightedEdge;

import std;
import :Edge;

using namespace std;

export namespace ParserUtilities
{
    template<typename T> class WeightedEdge : public Edge
    {
    public:
        WeightedEdge(Vertex& v0, Vertex& v1,const T theKey)
            : Edge(v0, v1),key(theKey)
        {
            //keyPtr = theKey;
        }
        /*void SetKey(shared_ptr<T>& theKey)
        {
            keyPtr = theKey;
        }*/
        T& GetKey() const
        {
            return key;
        }

        Edge* Clone() override
        {
            return new WeightedEdge<T>(v0, v1, key);
        }
    protected:

        T key;
        
    };
}