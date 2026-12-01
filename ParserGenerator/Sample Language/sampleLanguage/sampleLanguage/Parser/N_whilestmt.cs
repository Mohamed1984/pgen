


 
using System; 
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class N_whilestmt:NonTerminal 
    {
		//this property will be implemented in each nonterminal class
		public override NonTerminalTypes NonTerminalType
		{
			get{
			return NonTerminalTypes.NT_whilestmt;
			}
		}
	
		public override ELEMENT_TYPE Type
        {
            get
            {
                return ELEMENT_TYPE.NONTERMINAL;
            }
        }
        //declare nonterminal attributes here
        
		
		public int  branchIndex ;
		
		public int  L1 ;
		
		
		public virtual void Evaluate1(Environment env){}
		
		
		
	}
}



