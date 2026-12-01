export module Parser:GraphAsList;

import :Vertex;
import :Edge;
import :Graph;
import :GraphException;
import :Visitor;


import std;

using namespace std;

export namespace ParserUtilities
{
    class CountingVisitor : public Visitor<Vertex>
    {
    public:
        void Visit(Vertex& obj) override
        {
            count++;
        }

        bool HasDone() const override
        {
            return false;
        }

    private:
        int count = 0;

    public:
        int GetCount()
        {
            return count;
        }
    };


    class GraphAsList : public virtual Graph
    {
    public:
        //GraphAsList()
        //{
        //    //vertexList = vector<shared_ptr<Vertex>>();
        //    //int a = 0;
        //    //vertexComparer = Comparer<Vertex>.Create((Vertex v1, Vertex v2) => { return v1.Number.CompareTo(v2.Number); });
        //}
        virtual span<Vertex*> Vertices() override
        {
            return span(vertexList);
        }
        virtual span<Edge*> Edges() override
        {
            return span(edgesList);
        }
        virtual Vertex& operator[](int i) override
        {
            return *(vertexList[i]);
        }
        //protected:
            //struct VertexComparer
            //{
           //     bool operator()(const shared_ptr<Vertex>& a, const shared_ptr<Vertex>& b) const {
           //         return a < b;
           //     }
           // };
            //IComparer<Vertex> vertexComparer;

    public:
        auto EmanatingEdges(const Vertex& vert)
        {
            if (vert.GetNumber() >= vertexList.size())
                throw GraphException("Trial to get emanating edges from nonexistant vertex");

            auto& edgeList = emanatingAdjacenyList[vert.GetNumber()];

            return std::views::values(edgeList);
        }

        auto EmanatingVertices(const Vertex& vert)
        {
            if (vert.GetNumber() >= vertexList.size())
                throw GraphException("Trial to get emanating edges from nonexistant vertex");


            //return new EmanatingEdgesEnumerable(adjacenyLists[vert.Number], vert);

            auto& edgeMap = emanatingAdjacenyList[vert.GetNumber()];

            return std::views::keys(edgeMap)
                | std::views::transform([&](int p) {return vertexList[p]; });
        }

        

        /*virtual void AddVertex(unique_ptr<Vertex> vertPtr) override
        {
            auto vert = vertPtr.release();
            addVertex(vert);
        }
        virtual void AddEdge(unique_ptr<Edge> edgePtr) override
        {
            auto edge = edgePtr.release();

            addEdge(edge);
        }*/
    protected:

        virtual void addVertex(Vertex* vert) override
        {
            vert->SetNumber(vertexList.size());

            vertexList.push_back(vert);

            emanatingAdjacenyList.push_back(EdgeMap());
        }
        virtual void addEdge(Edge* edge) override
        {

            edgesList.push_back(edge);

            //verify the two vertices are here
            if (edge->GetV0().GetNumber() >= vertexList.size()
                || edge->GetV1().GetNumber() >= vertexList.size())
                throw new GraphException("Edge vertices not found in graph");
            for (auto& e : EmanatingEdges(edge->GetV0()))
            {
                if (e->GetV1() == edge->GetV1())
                    throw new GraphException("Edge already added to the graph");
            }
            emanatingAdjacenyList[edge->GetV0().GetNumber()][edge->GetV1().GetNumber()] = edge;
            emanatingAdjacenyList[edge->GetV1().GetNumber()][edge->GetV0().GetNumber()] = edge;

        }
    public:



        bool IsEdge(const Vertex& vert0, const Vertex& vert1) const override
        {
            if (vert0.GetNumber() >= vertexList.size()
                || vert1.GetNumber() >= vertexList.size())
                return false;
            auto vList = emanatingAdjacenyList[vert0.GetNumber()];

            if (vList.contains(vert1.GetNumber()))
                return true;

            return false;
        }


        Edge& GetEdge(const Vertex& vert0, const Vertex& vert1) override
        {
            if (IsEdge(vert0, vert1))
            {
                auto& edgeList = emanatingAdjacenyList[vert0.GetNumber()];
                return *(edgeList[vert1.GetNumber()]);
            }
            throw new GraphException("trial to get Edge not found in graph");
        }

        void DepthFirstTraversal(Vertex& vert, Visitor<Vertex>& visitor) override
        {
            //auto verticesVisited = std::make_unique<bool>(vertexList.size());
            bool* visited = new bool[vertexList.size()];
            for (int i = 0; i < vertexList.size(); i++)
                visited[i] = false;
            DepthFirstTraversal(vert, visitor, visited);
            delete[] visited;
        }

    private:
        void DepthFirstTraversal(Vertex& vert, Visitor<Vertex>& visitor, bool* verticesVisited)
        {
            if (visitor.HasDone())
                return;

            for (auto e : EmanatingEdges(vert))
            {
                if (verticesVisited[e->GetV1().GetNumber()] == false)
                {
                    DepthFirstTraversal(e->GetV1(), visitor, verticesVisited);
                    verticesVisited[e->GetV1().GetNumber()] = true;
                }

            }
            visitor.Visit(vert);
        }

    public:
        void BreadthFirstTraversal(Vertex& vert, Visitor<Vertex>& visitor) override
        {
            //auto visitedArray = make_unique<bool>(edgesList.size());
            auto visited = new bool[vertexList.size()];
            for (int i = 0; i < vertexList.size(); i++)
                visited[i] = false;

            queue<Vertex*> queue;// = new Queue<Vertex>();

            queue.push(&vert);

            Vertex* current = nullptr;
            while (queue.size() != 0)
            {
                if (visitor.HasDone())
                    return;

                current = queue.front();
                queue.pop();

                visitor.Visit(*current);
                visited[current->GetNumber()] = true;
                for (auto& e : EmanatingEdges(*current))
                {
                    if (visited[e->GetV1().GetNumber()] == false)
                        queue.push(&(e->GetV1()));
                }


            }
            delete[] visited;
        }

        typedef map<int, Edge*> EdgeMap;
    protected:
        //int numberOfEdges = 0;

        



        vector<EdgeMap> emanatingAdjacenyList;

        //typedef decltype(std::views::keys(emanatingAdjacenyList[0]).begin()) VertexIterator;
        //typedef decltype(std::views::values(emanatingAdjacenyList[0]).begin()) EdgeIterator;



        public:
        bool IsConnected() override
        {
            CountingVisitor cv;// = new CountingVisitor();
            if (vertexList.size() == 0)
                return true;
            BreadthFirstTraversal(*(vertexList[0]), cv);
            if (cv.GetCount() == vertexList.size())
                return true;
            return false;
        }


        int GetNumberOfVertices() override
        {
            return vertexList.size();
        }
        int GetNumberOfEdges() override
        {
            return edgesList.size();
        }



        GraphAsList* Clone()
        {
            auto graph = new GraphAsList();

            for (auto& v : vertexList)
            {
                graph->addVertex(v);
            }

            for (auto& edge : edgesList)
            {
                graph->addEdge(edge);
            }

            return graph;
        }
    protected:
        vector<Vertex*> vertexList;
        vector<Edge*> edgesList;
    };

}
