import Parser;

#include <iostream>

using namespace ParserUtilities;
using namespace std;

class PrintVisitor :public Visitor<Vertex> {
	void Visit(const Vertex& v) override
	{
		auto wv = (WeightedVertex<int>&)v;
		cout << "Vertex Number=" << v.GetNumber() <<"Key="<<wv.GetKey() << endl;
	}
	bool HasDone() const override
	{
		return false;
	}
};
int main()
{
	DiGraphAsList graph;
	int a = 0;
	auto& v1 = graph.AddVertex(a);
	auto& v2 = graph.AddVertex(a);
	auto& v3 = graph.AddVertex(a);
	auto& v4 = graph.AddVertex(a);
	auto& v5 = graph.AddVertex(a);
	auto& v6 = graph.AddVertex(a);
	auto& v7 = graph.AddVertex(a);
	auto& v8 = graph.AddVertex(a);


	auto& e1= graph.AddEdge(v1, v2, a);
	auto& e2 = graph.AddEdge(v2, v3, a);
	auto& e3 = graph.AddEdge(v1, v8, a);
	auto& e4 = graph.AddEdge(v3, v4, a);
	auto& e5 = graph.AddEdge(v8, v5, a);
	auto& e6 = graph.AddEdge(v4, v8, a);
	auto& e7 = graph.AddEdge(v5, v6, a);
	auto& e8 = graph.AddEdge(v1, v7, a);
	auto& e9 = graph.AddEdge(v6, v7, a);

	PrintVisitor visitor;

	cout << "TopologicalOrder:" << endl;

	graph.TopologicalOrderSort(visitor);

	cout << "DepthFirstOrder:" << endl;

	graph.DepthFirstTraversal(v1,visitor);

	cout << "BreadthOrder:" << endl;

	graph.BreadthFirstTraversal(v1,visitor);
}
