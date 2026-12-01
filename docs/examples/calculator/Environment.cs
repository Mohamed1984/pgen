namespace Parser
{
    // Required by every generated parser: the class must be named Environment,
    // live in the Parser namespace and derive from the generated EnvironmentBase.
    public class Environment : EnvironmentBase
    {
        public override bool ErrorFlag { get; set; }
    }
}
