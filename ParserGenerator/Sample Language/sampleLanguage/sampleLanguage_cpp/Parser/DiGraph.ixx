export module Parser:DiGraph;

import :Visitor;
import :Vertex;
import :Edge;
import :Graph;

import std;

using namespace std;


export namespace ParserUtilities
{

    class DiGraph : public virtual Graph
    {
    public:
        virtual void TopologicalOrderSort(Visitor<Vertex>& visitor) = 0;
        virtual bool IsCyclic() = 0;

        //virtual E<shared_ptr<Edge>> IncidentEdges(const Vertex& vert) = 0;
    };
}