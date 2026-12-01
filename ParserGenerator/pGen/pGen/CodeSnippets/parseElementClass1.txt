export module Parser:ParseElement;

namespace Parser
{
    enum ELEMENT_TYPE
    {
        TERMINAL, NONTERMINAL
    };

    class ParseElement
    {
    public:
        virtual ELEMENT_TYPE GetType()
        {
            return ELEMENT_TYPE::TERMINAL;

        }

        int LineNo;
    };
    
}