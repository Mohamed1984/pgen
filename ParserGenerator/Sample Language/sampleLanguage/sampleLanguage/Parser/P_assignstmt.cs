



 
  
using System;  
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class P_assignstmt:  N_assignstmt
	{
		//production elements
				public Terminal id;
				public N_expr expr;
				
		//runtime evaluation functions
		

		//recursive evaluation functions
				public override void Evaluate1(Environment env)
		{
			N_assignstmt assignstmt = this;
						{
				

			}
										expr.Evaluate1(env);
							
			
			id = null ;
			
			expr = null ;
					}
		
		
		public override int OnParse(Stack<ParseElement> phraseStack,Environment env,NonTerminal baseNT )
		{
			N_assignstmt  assignstmt  = this;

						 Terminal  _1 = ( Terminal ) phraseStack.Pop();
						 expr = ( N_expr ) phraseStack.Pop();
						 Terminal  _0 = ( Terminal ) phraseStack.Pop();
						 id = ( Terminal ) phraseStack.Pop();
			
			

						{
				
	string varName=new string(id.LexVal);
	Variable var=env.symTable.LookUp(varName);
	if(var==null)
		env.symTable.Add(varName,new NumberVar());
	env.emitter.Copy(varName,expr.var);

			}
						
			
			
			
			
			return 4;
		}


		public override int GetPopNum()
        {
            return 4;
        }
	}
}



