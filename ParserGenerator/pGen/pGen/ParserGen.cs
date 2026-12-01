using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using ParserGenerator.Evaluation;
using System.IO;

namespace ParserGenerator
{
    class ParserGen
    {
        public ParserGen()
        {
            environment = new Parser.Environment();
            ev = new Evaluator(environment);
            gen = new CodeGenerator(ev, environment);
        }
        public void SetOutputLanguage(OutputLanguage outLang)
        {
            gen.SetOutputLanguage(outLang);
        }

        public void Parse(string filename)
        {
            Trace.WriteLine("Starting Syntax Analysis...");

            FileStream file = new FileStream(filename, FileMode.Open);
            StreamReader code = new StreamReader(file, Encoding.UTF8);

            Parser.Parser parser = new Parser.Parser();
            try
            {
                parser.Parse(code,environment);
            }
            catch (Parser.ErrorException ex)
            {
                throw new ParserGenerator.SyntaxAnalysisToolSet.ErrorException(SyntaxAnalysisToolSet.ErrorCause.GrammarFileSyntaxIncorrect);
            }

            Trace.WriteLine("Syntax Analysis Succeeded.");

            ev.Evaluate(PerformOrdinaryCyclicTest);

            Trace.WriteLine("Lexical & Parsing tables computed successfully.");

        }
        public CodeFileText[] GenerateCode()
        {
            gen.FormParseTree = FormParseTree;
            gen.FormRecursiveEvaluator = false;
            gen.FormRuntimeEvaluator = false;
            if (environment.AttributTransformationUsed == true)
            {
                gen.FormParseTree = true;
                if (ev.StrongACyclic == true)
                    gen.FormRecursiveEvaluator = true;
                else if (ev.ACyclic == true)
                    gen.FormRuntimeEvaluator = true;
            }

            //gen.FormRecursiveEvaluator = false;
            //gen.FormRuntimeEvaluator = true;

            return gen.GetCodeFiles();
        }

        public Parser.Environment Environment
        {
            get
            {
                return environment;
            }
        }

        #region options
        public bool PerformOrdinaryCyclicTest = false;
        public bool FormParseTree = false;

        #endregion

        //protected Parser.Parser parser;
        protected Evaluator ev;
        protected Parser.Environment environment;
        protected CodeGenerator gen;
    }
    class CodeFileText
    {
        public string code;
        public string fileName;
    }
}
