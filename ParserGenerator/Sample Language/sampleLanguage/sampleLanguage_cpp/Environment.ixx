export module SampleLang:Env;


import std;

import :SymbolTable;

import Conversions;
import :CodeEmitter;
import :ErrorReporter;

using namespace std;

export namespace SampleLang
{
    export class Env
    {
    public:
        Env()
            :emitter(symTable)
        {
            
        }
        bool GetErrorFlag()
        {
            return errorFlag;
        }
        void SetErrorFlag(bool value)
        {
            errorFlag = value;
        }

        u32string NewNumVarName()
        {
            varCounter++;

            return u32string(U"v") + UTFConversions::to_u32string(std::to_string(varCounter));
        }

    public:
        Parser::CodeEmitter emitter;
        Parser::SymbolTable symTable;
        Parser::ErrorReporter ErrReporter;
    private:
        int varCounter = 0;
        bool errorFlag;
    };
}
