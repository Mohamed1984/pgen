


 
using System; 
using System.Collections.Generic;  
using System.Text;
using ParserUtilities;

namespace Parser
{
	class N_type:NonTerminal 
    {
		//this property will be implemented in each nonterminal class
		public override NonTerminalTypes NonTerminalType
		{
			get{
			return NonTerminalTypes.NT_type;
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
        
		
		public VarType  typeName ;
		
		
		
		
	}
}



