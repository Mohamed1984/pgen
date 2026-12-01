export module Parser:Visitor;


import std;

using namespace std;

export namespace ParserUtilities
{
    template<typename T> class Visitor
    {
    public:
        virtual void Visit(T& obj) = 0;
        virtual bool HasDone() const = 0;
    };
}