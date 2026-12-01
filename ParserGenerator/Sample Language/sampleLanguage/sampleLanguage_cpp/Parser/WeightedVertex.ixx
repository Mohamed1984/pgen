export module Parser:WeightedVertex;

import std;

export import :Vertex;
using namespace std;

export namespace ParserUtilities
{
    template<typename T> class WeightedVertex : public Vertex
    {
    public:
        WeightedVertex(const T theKey)
            :key(theKey)
        {
        }
        T& GetKey()
        {
            return key;
        }
        //void SetKey(shared_ptr<T>& k)
        //{
        //    keyPtr = k;
        //}

        Vertex* Clone() override
        {
            return new WeightedVertex<T>(key);
        }

    protected:
        T key;
    };
}
