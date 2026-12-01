using System.Collections.Generic;

namespace Parser
{
    public class Environment : EnvironmentBase
    {
        public override bool ErrorFlag { get; set; }

        // Messages produced by the grammar actions
        public List<string> Log = new List<string>();
    }
}
