using System;
using System.IO;

namespace Parser
{
    class Program
    {
        // usage: attributes "<expression>;"
        static int Main(string[] args)
        {
            var env = new Environment();
            try
            {
                new Parser().Parse(new StringReader(args[0]), env);
                Console.WriteLine("Result = " + env.Result);
                return 0;
            }
            catch (ErrorException e)
            {
                Console.WriteLine("Parsing failed: " + e.Message);
                return 1;
            }
        }
    }
}
