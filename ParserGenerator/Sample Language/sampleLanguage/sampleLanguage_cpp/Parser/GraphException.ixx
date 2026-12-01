
export module Parser:GraphException;

import std;

using namespace std;

export namespace ParserUtilities
{

    class GraphException : exception
    {
    public:
        GraphException(string str) : exception(str.c_str())
        {
        }
    };
}

