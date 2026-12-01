



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P1_expr:  N_expr
	{
		//production elements
				public N_expr expr_1;
				public N_expr expr_2;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_expr expr = this;
						{
				

			}
										expr_1.Evaluate1(env);
										{
				

			}
										expr_2.Evaluate1(env);
							
			
			expr_1 = null ;
			
			expr_2 = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_expr  expr  = this;

						 expr_2 = ( N_expr ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 expr_1 = ( N_expr ) phraseStack.Pop();
			
			


						{
				
	Variable var1=env.symTable.LookUp(expr_1.var);
	Variable var2=env.symTable.LookUp(expr_2.var);
	if(var1.varType!=VarType.Number )
	{
		env.ErrReporter.AddError(expr.LineNo,ERROR_TYPE.SEMANTIC,"variable "+expr_1.var+" must have type number");
	}
	else if(var2.varType!=VarType.Number )
	{
		env.ErrReporter.AddError(expr.LineNo,ERROR_TYPE.SEMANTIC,"variable "+expr_2.var+" must have type number");
	}
	else
	{
		expr.var=env.emitter.Minus(expr_1.var,expr_2.var);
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



