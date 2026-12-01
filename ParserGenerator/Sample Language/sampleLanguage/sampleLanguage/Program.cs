using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Parser
{
    class Program
    {
        static void Main(string[] args)
        {
            FileStream file = new FileStream(@"J:\Google Drive\Software projects\ParserGenerator\ParserGenerator_v7\Sample Language\testFile.txt", FileMode.Open);
            StreamReader code = new StreamReader(file);
            Environment env = new Environment();
            try
            {
                Parser p = new Parser();
                p.Parse(code, env);
                env.emitter.Halt();
                List<Instruction> insts = env.emitter.Instructions;
                CodeEvaluator ev = new CodeEvaluator(insts, env.symTable);
                ev.Evaluate();
            }
            catch (ErrorException e)
            {
                System.Console.WriteLine("" + e.Message);
                ErrorReporter errs = env.ErrReporter;
                string[] errors = errs.GetErrorList();
                for (int i = 0; i < errors.Length; i++)
                    System.Console.WriteLine(errors[i]);
            }
            catch (Exception e)
            {
                System.Console.WriteLine("" + e.Message);
                ErrorReporter errs = env.ErrReporter;
                string[] errors = errs.GetErrorList();
                for (int i = 0; i < errors.Length; i++)
                    System.Console.WriteLine(errors[i]);
            }

            int cc = 1;
        }
    }

}
