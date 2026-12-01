



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P3_relexpr:  N_relexpr
	{
		//production elements
				public N_expr expr;
				public N_expr expr_1;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_relexpr relexpr = this;
						{
				
			}
										expr.Evaluate1(env);
										{
				
			}
										expr_1.Evaluate1(env);
							
			
			expr = null ;
			
			expr_1 = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_relexpr  relexpr  = this;

						 expr_1 = ( N_expr ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 expr = ( N_expr ) phraseStack.Pop();
			
			


						{
				
	Variable var1=env.symTable.LookUp(expr.var);
	Variable var2=env.symTable.LookUp(expr_1.var);
	if(var1.varType!=VarType.Number )
	{
		env.ErrReporter.AddError(expr.LineNo,ERROR_TYPE.SEMANTIC,"variable "+expr.var+" must have type number");
	}
	else if(var2.varType!=VarType.Number )
	{
		env.ErrReporter.AddError(expr.LineNo,ERROR_TYPE.SEMANTIC,"variable "+expr_1.var+" must have type number");
	}
	else
	{
		relexpr.var=env.emitter.NotEqual(expr.var,expr_1.var);
	}

			}
						
			
			
			
			
			return 3;
		}


		public override int GetPopNum()
        {
            return 3;
        }
	}
}



