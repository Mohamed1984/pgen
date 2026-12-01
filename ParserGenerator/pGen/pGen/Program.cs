using System;
using System.Collections;
using System.Text;
using System.Globalization;
using System.IO;
using System.Diagnostics;
using ParserGenerator.SyntaxAnalysisToolSet;

namespace ParserGenerator
{
    class Program
    {
        static int Main(string[] args)
        {
            ParserGen parser=new ParserGen();
            parser.SetOutputLanguage(OutputLanguage.Cs);
            int exitCode = 0;
            try
            {
                int curArg = 0;
                printHeader();
                if (args.Length == 0)
                {
                    System.Console.WriteLine();
                    System.Console.WriteLine("Type pgen /? for help");
                    return 1;
                }
                //options

                string inputFileName = "";
                string outputFolderName = "output";
                bool PerformOrdinaryCyclicTest = true;
                bool FormParseTree = false;
                bool createLog = false;
                bool showHelp = false;
                bool showDetails = false;

                if (args.Length > curArg)
                {
                    if (args[curArg][0] != '/')
                    {
                        inputFileName = args[curArg];
                        curArg++;
                    }

                }

                if (args.Length > curArg && inputFileName.Length != 0)
                {
                    if (args[curArg][0] != '/')
                    {
                        outputFolderName = args[curArg];
                        curArg++;
                    }
                }

                OutputLanguage chosenLang = OutputLanguage.Cs;

                while (curArg < args.Length)
                {
                    if (args[curArg][0] != '/')
                    {
                        throw new ArgsException("Unknown Option:" + args[curArg]);
                    }
                    string option = args[curArg].Substring(1, args[curArg].Length - 1);
                    if (option.Equals("cyclic", StringComparison.InvariantCultureIgnoreCase))
                        PerformOrdinaryCyclicTest = true;
                    else if (option.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                        FormParseTree = true;
                    else if (option.Equals("log", StringComparison.InvariantCultureIgnoreCase))
                        createLog = true;
                    else if (option.Equals("?", StringComparison.InvariantCultureIgnoreCase))
                        showHelp = true;
                    else if (option.Equals("details", StringComparison.InvariantCultureIgnoreCase))
                        showDetails = true;
                    else if (option.Equals("cs", StringComparison.InvariantCultureIgnoreCase))
                        chosenLang = OutputLanguage.Cs;
                    else if (option.Equals("cpp", StringComparison.InvariantCultureIgnoreCase))
                        chosenLang = OutputLanguage.Cpp;
                    else
                        throw new ArgsException("Unknown Option:" + args[curArg]);
                    curArg++;
                }
                if (showHelp)
                {
                    printHelp();
                    return 0;
                }
                if (inputFileName.Length == 0 && args.Length > 1)
                    throw new ArgsException("You should specify input file name");

                Directory.CreateDirectory(outputFolderName);

                if (createLog)
                    Trace.Listeners.Add(new TextWriterTraceListener("parseLog.txt"));
                if (showDetails)
                    Trace.Listeners.Add(new TextWriterTraceListener(Console.Error));

                parser.PerformOrdinaryCyclicTest = PerformOrdinaryCyclicTest;
                parser.FormParseTree = FormParseTree;

                parser.SetOutputLanguage(chosenLang);

                parser.Parse(inputFileName);
                CodeFileText[] outputFiles = parser.GenerateCode();
                foreach (CodeFileText c in outputFiles)
                {
                    FileStream fnew = new FileStream("" + outputFolderName + "\\" + c.fileName, FileMode.Create);
                    StreamWriter wr = new StreamWriter(fnew);
                    wr.Write(c.code);
                    wr.Flush();
                    wr.Close();
                }

                Console.WriteLine("Code Generated Successfully");
            }
            catch (ErrorException e)
            {
                System.Console.WriteLine("Errors Found:");
                exitCode = 1;
            }
            catch (IOException ioe)
            {
                System.Console.WriteLine("Error during reading or writing to a file:" + ioe.Message);
                exitCode = 1;
            }
            catch (ArgsException ae)
            {
                Console.WriteLine("Invalid arguments:" + ae.Message);
                exitCode = 1;
            }
            /*catch (Exception e)
            {
                Console.WriteLine("Internal Error:  " + e.Message);
                Console.WriteLine("Please report this error to mohamed.hamdy1984@gmail.com");
            }*/
            finally
            {
                //write errors
                string[] errs = parser.Environment.ErrReporter.GetErrorList();
                foreach (string err in errs)
                {
                    Trace.WriteLine(err);
                }
                //write Warnings
                //errs = ParserGenerator.warReporter.GetErrorList();
                //foreach (string err in errs)
                //{
                //    Trace.WriteLine("" + "Warning:" + err);
                //}
                ////write infos
                //errs = ParserGenerator.infoReporter.GetErrorList();
                //foreach (string err in errs)
                //{
                //    Trace.WriteLine("Info:" + err);
                //}
                Trace.Flush();

            }

            return exitCode;
            /*
            FileStream file = new FileStream(@"F:\log.txt", FileMode.Create);
 
            Debug.Listeners.Add(new TextWriterTraceListener(file));
            Debug.Listeners.Add(new ConsoleTraceListener(false));
            ParserGenerator p = new ParserGenerator();
            p.PerformOrdinaryCyclicTest = false;
            
            
            CodeFileText[] output=null;
           
            try
            {
                p.Parse(@"F:\parser project\pGen\pGen\test.txt");
                
                output = p.GenerateCode();
                //System.IO.Directory.CreateDirectory("f:\\test\\pTest\\");
                foreach (CodeFileText c in output)
                {
                    FileStream fnew = new FileStream("f:\\test\\pTest\\" + c.fileName, FileMode.Create);
                    StreamWriter wr = new StreamWriter(fnew);
                    wr.Write(c.code);
                    wr.Close();
                    fnew.Close();
                }
                ArrayList errs = ParserGenerator.warReporter.getErrors();
                foreach (string err in errs)
                {
                    Debug.WriteLine(err);
                }
                errs = ParserGenerator.infoReporter.getErrors();
                foreach (string err in errs)
                {
                    Debug.WriteLine(err);
                }

                foreach (string key in p.sa.inlineTokens.Keys)
                {
                    Debug.WriteLine("" + key + "=" + p.sa.inlineTokens[key]);
                }
                Debug.Flush();
            }
            catch (ErrorException e)
            {
                System.Console.WriteLine("" + e.Cause);
            }
            catch (Exception e)
            {
                System.Console.WriteLine("" + e.Message);
                ArrayList errs=ParserGenerator.errReporter.getErrors();
                foreach(string err in errs)
                {
                    Debug.WriteLine(err);
                }
                Debug.Flush();
            }
            file.Close();
             * */


        }
        private static void printHeader()
        {
            System.Console.WriteLine("Parser Generator v 3.0.0");
            System.Console.WriteLine("Author : Mohamed Hamdy Merzban-Fayoum University");
            System.Console.WriteLine("All Rights Reserved.");
        }
        private static void printHelp()
        {
            System.Console.WriteLine();
            System.Console.WriteLine(@"Syntax : pgen inputFileName outputFolder /cs /cpp /cyclic /tree /log /details /?");
            System.Console.WriteLine();
            System.Console.WriteLine(@"inputFileName : name of the file that contains the grammar");
            System.Console.WriteLine(@"outputFolder  : name of the folder to place output files(output if no name is provided)");
            System.Console.WriteLine(@"/cyclic       : perform thorough cyclic test on semantic actions provided in the grammar(This may take long time)");
            System.Console.WriteLine(@"/tree         : construct a parse tree");
            System.Console.WriteLine(@"/log          : creates a log file(parseLog.txt)");
            System.Console.WriteLine(@"/details      : displays detailed information during parsing");
            System.Console.WriteLine(@"/cs           : generates C# (default)");
            System.Console.WriteLine(@"/cpp          : generates C++ modules");
            System.Console.WriteLine(@"/?            : displays help screen");



        }
        public static BooleanSwitch DebugFlag = new BooleanSwitch("mySwitch", "");
    }
    public class ArgsException : Exception
    {
        public ArgsException(string str)
            : base(str)
        {
        }
    }

}