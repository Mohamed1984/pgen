namespace Parser
{
    public class Environment : EnvironmentBase
    {
        public override bool ErrorFlag { get; set; }

        // Filled in by the action of the Goal production
        public double Result;
    }
}
