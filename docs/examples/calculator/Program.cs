using System;
using System.IO;

namespace Parser
{
    class Program
    {
        static int Main(string[] args)
        {
            var env = new Environment();
            try
            {
                new Parser().Parse(new StringReader(File.ReadAllText(args[0])), env);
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
