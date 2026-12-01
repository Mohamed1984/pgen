

using System;

namespace Parser
{ 
	
	public enum TOKENS:ushort
	{
				Id=0,
				Ws=1,
				Number=2,
				NewLine=3,
				HexLetter=4,
				String=5,
				Code=6,
				Comment=7,
				_ERROR=8,
				_EOF=9,
				_0=10,
				_1=11,
				_2=12,
				_3=13,
				_4=14,
				_5=15,
				_6=16,
				_7=17,
				_8=18,
				_9=19,
				_10=20,
				_11=21,
				_12=22,
				_13=23,
				_14=24,
				_15=25,
				_16=26,
				_17=27,
				_18=28,
				_19=29,
				_20=30,
				_21=31,
				_22=32,
				_23=33,
				_24=34,
				_25=35,
				_26=36,
				_27=37,
				_28=38,
				_29=39,
				_30=40,
				_31=41,
				_32=42,
				_33=43,
			}

    public class Terminal : ParseElement
    {
        public int FileOffset { get; set; }

        public char[] LexVal { get; set; }

        public TOKENS TokenType { get; set; }
    }
}






