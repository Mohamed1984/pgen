export module Parser:Vertex;

import std;

using namespace std;

#define INT_MAX       2147483647

export namespace ParserUtilities
{
    class Vertex
    {
    private:
        int number = INT_MAX;

    public:
        int GetNumber() const
        {
            return number;
        }
        void SetNumber(int value)
        {
            number = value;
        }
        virtual Vertex* Clone()
        {
            return new Vertex();
        }

        bool operator==(const Vertex& other) const
        {
            return number == other.number;
        }
    };
}