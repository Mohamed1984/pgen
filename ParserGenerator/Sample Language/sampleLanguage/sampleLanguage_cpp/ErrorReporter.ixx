export module SampleLang:ErrorReporter;

import std;

using namespace std;

export namespace Parser
{
    enum ERROR_TYPE
    {
        LEXICAL, SYNTAX, SEMANTIC
    };


    class ErrorReporter
    {
    public:
        void AddError(int lineNo, ERROR_TYPE type, string msg)
        {
            string err = "";
           
            err = "Line " +std::to_string(lineNo) + ":";
            switch (type)
            {
            case ERROR_TYPE::LEXICAL:
                err = err + "Lexical Error :";
                break;
            case ERROR_TYPE::SYNTAX:
                err = err + "Syntax Error :";
                break;
            }
            err = err + msg;
            errList.push_back(err);
        }
        const vector<string>& GetErrorList()
        {
            return errList;
        }
        int GetErrorCount()
        {
                return errList.size();
        }

        bool ErrorFlag = false;

        
    private:
        vector<string> errList;
    };
    
}
