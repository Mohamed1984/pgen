export module Parser:EnvironmentBase;

import std;

namespace Parser
{
    template<typename T>
    concept EnvironmentBase= requires(T& env)
    {
        env.SetErrorFlag(true);
        {env.GetErrorFlag()}->std::same_as<bool>;
    };
}

