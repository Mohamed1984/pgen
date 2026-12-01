


using System;
using System.Collections.Generic; 
using System.Collections; 
using System.Text;  
using System.IO;
using ParserUtilities;
using AttributeVertex = ParserUtilities.WeightedVertex<Parser.NonTerminal.EvaluateAttribute>;



namespace Parser
{
    class Parser 
    {

        public void Parse(TextReader code,Environment env)
        {
            N_Goal sret = sa.AnalyzeSyntax(code,env);
            if (env.ErrorFlag)
                throw new ErrorException("Errors Occured during syntax analysis");
			
			
			
			
			
		}
        protected SyntaxAnalyzer sa = new SyntaxAnalyzer();
    }
    public class ErrorException : Exception
    {
        public ErrorException(string errDesc)
            :
            base(errDesc)
        {
        }
    }



	}



