using System;
using System.IO;

namespace Parser
{
    class Program
    {
        static int Main(string[] args)
        {
            var env = new Environment();
            int exitCode = 0;
            try
            {
                new Parser().Parse(new StringReader(File.ReadAllText(args[0])), env);
            }
            catch (ErrorException e)
            {
                Console.WriteLine("Parsing failed: " + e.Message);
                exitCode = 1;
            }
            foreach (string line in env.Log)
                Console.WriteLine(line);
            return exitCode;
        }
    }
}
