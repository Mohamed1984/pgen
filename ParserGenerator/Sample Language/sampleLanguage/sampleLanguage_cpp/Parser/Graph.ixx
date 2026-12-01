export module Parser:Graph;

import std;

import :Vertex;
import :WeightedVertex;
import :Edge;
import :WeightedEdge;
import :Visitor;

using namespace std;

//typedef ParserUtilities::Visitor<ParserUtilities::Vertex> GraphVisitor;

export namespace ParserUtilities
{
    class Graph
    {
    public:
        virtual int GetNumberOfVertices() = 0;

        virtual int GetNumberOfEdges() = 0;

        Vertex& AddVertex()
        {
            auto newV = new Vertex();
            addVertex(newV);
            return *newV;
        }

        template<typename T>
        WeightedVertex<T>& AddVertex(const T key)
        {
            auto newV = new WeightedVertex(key);
            addVertex(newV);
            return *newV;
        }

        //implementation of non directed graphs
        Edge& AddEdge(Vertex& v0, Vertex& v1)
        {
            auto newEdge = new Edge(v0, v1);
            addEdge(newEdge);
            return *newEdge;
        }

        template<typename T>
        WeightedEdge<T>& AddEdge(Vertex& v0, Vertex& v1, T key)
        {
            auto newEdge = new WeightedEdge(v0, v1, key);
            addEdge(newEdge);
            return *newEdge;
        }
    protected:

        virtual void addVertex(Vertex* vert)=0;
        
        virtual void addEdge(Edge* edge) = 0;
        
    public:

        //virtual void AddVertex(unique_ptr<Vertex> vert) = 0;
        ////implementation of non directed graphs
        //virtual void AddEdge(unique_ptr<Edge> edge) = 0;

        virtual span<Vertex*> Vertices() = 0;

        virtual span<Edge*> Edges() = 0;

        virtual Vertex& operator[](int i) = 0;


        virtual bool IsEdge(const Vertex& vert0, const Vertex& vert1) const = 0;

        virtual Edge& GetEdge(const Vertex& vert0,const Vertex& vert1) = 0;

        virtual bool IsConnected() = 0;

        virtual void DepthFirstTraversal(Vertex& vert,Visitor<Vertex>& visitor) = 0;

        virtual void BreadthFirstTraversal(Vertex& vert,Visitor<Vertex>& visitor) = 0;

        //virtual Enumerator<Edge> EmanatingEdges(Vertex vert) = 0;
        
    };
}
