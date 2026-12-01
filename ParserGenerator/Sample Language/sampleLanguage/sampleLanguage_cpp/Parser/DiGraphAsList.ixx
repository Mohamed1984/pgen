export module Parser:DiGraphAsList;


import :DiGraph;
import :GraphAsList;
import :GraphException;

import std;

using namespace std;

export namespace ParserUtilities
{
    class DiGraphAsList : public virtual GraphAsList, public virtual DiGraph
    {
    /*public:
        void AddVertex(unique_ptr<Vertex> vert) override
        {
            auto v = vert.release();
            addVertex(v);
        }

        void AddEdge(unique_ptr<Edge> edge) override
        {
            auto e = edge.release();
            addEdge(e);
        }*/

    protected:
        virtual void addVertex(Vertex* vert) override
        {
            vert->SetNumber(vertexList.size());
            vertexList.push_back(vert);
            emanatingAdjacenyList.push_back(EdgeMap());
            incidentAdjacenyList.push_back(EdgeMap());
        }

        virtual void addEdge(Edge* edge) override
        {

            edgesList.push_back(edge);

            //verify the two vertices are here
            if (edge->GetV0().GetNumber() >= vertexList.size() ||
                edge->GetV1().GetNumber() >= vertexList.size())
                throw GraphException("Edge vertices not found in graph");

            if (emanatingAdjacenyList[edge->GetV0().GetNumber()]
                .contains(edge->GetV1().GetNumber()))
                throw GraphException("Edge already added to the graph");

            emanatingAdjacenyList[edge->GetV0().GetNumber()][edge->GetV1().GetNumber()] = edge;
            incidentAdjacenyList[edge->GetV1().GetNumber()][edge->GetV0().GetNumber()] = edge;

        }
    public:

        auto IncidentEdges(const Vertex& vert)
        {
            auto& m=incidentAdjacenyList[vert.GetNumber()];
            return std::views::values(m);
            //return new IncidentEdgeEnumerable(vertexList, emanatingAdjacenyList, vert);
        }

        auto IncidentVertices(Vertex& vert)
        {
            auto& m = incidentAdjacenyList[vert.GetNumber()];
            return std::views::keys(m)
                | std::views::transform([&](int index) {return vertexList[index]; });
            //return std::span(ks.begin(), ks.end());

            //return incidentAdjacenyList[vert.Number].Keys;
            //return new IncidentEdgeEnumerable(vertexList, emanatingAdjacenyList, vert);
        }


        void TopologicalOrderSort(Visitor<Vertex>& visitor) override
        {
            //auto inDegreesArray = make_unique<unsigned short>(vertexList.size());
            auto inDegrees = new unsigned short[vertexList.size()];
            for (int i = 0; i < vertexList.size(); i++)
                inDegrees[i] = 0;
            //unque_ptr<unsigned short> inDegrees=new unsigned short[vertexList.size()];

            for(auto e : edgesList)
            {
                inDegrees[e->GetV1().GetNumber()]++;
            }

            queue<Vertex*> queue;// = new Queue<Vertex>();
            for (int i = 0; i < vertexList.size(); i++)
            {
                if (inDegrees[i] == 0)
                    queue.push(vertexList[i]);
            }
            while (queue.size() != 0)
            {
                auto curVertex = queue.front();
                queue.pop();
                visitor.Visit(*curVertex);
                for(auto& edge : EmanatingEdges(*curVertex))
                {
                    inDegrees[edge->GetV1().GetNumber()]--;
                    if (inDegrees[edge->GetV1().GetNumber()] == 0)
                        queue.push(&(edge->GetV1()));
                }
            }
            delete[] inDegrees;
        }

        bool IsCyclic() override
        {
            CountingVisitor cv;// = new CountingVisitor();
            TopologicalOrderSort(cv);
            if (cv.GetCount() < vertexList.size())
                return true;
            return false;
        }
        /*string ToString() override
        {
            string str = "G(" + NumberOfVertices + ")= {";
            foreach(Vertex v0 in vertexList)
            {
                foreach(Edge other in emanatingAdjacenyList[v0.number].Values)
                {
                    str = str + "(" + v0 + " --> " + other.V1 + "),";
                }
            }
            str = str + "}";
            return str;
        }*/

    protected:
        vector<EdgeMap> incidentAdjacenyList;
    };
}