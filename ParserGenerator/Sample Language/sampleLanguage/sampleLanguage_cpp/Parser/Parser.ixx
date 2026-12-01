



export module Parser;

export import :SyntaxAnalyzer;
import :DiGraph;

import std;

using namespace std;
using namespace ParserUtilities;

export namespace Parser
{

    
    template<std::ranges::forward_range InRng,EnvironmentBase Environment>
    requires std::is_same_v<char32_t, std::ranges::range_value_t<InRng>>
    class Parser final
    {
        public:
		void Parse(InRng& code, Environment& env)
        {
            N_Goal<Environment>& sret = *sa.AnalyzeSyntax(code,env);
            if (env.GetErrorFlag())
                throw ErrorException("Errors Occured during syntax analysis");
			
			
			
			
					}
        protected:
		SyntaxAnalyzer<InRng,Environment> sa;
    };
}
