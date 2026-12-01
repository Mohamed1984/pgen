


export module Parser:Terminal;

export import :ParseElement;

namespace Parser
{

	enum TOKENS
	{
				ws=0,
				num=1,
				id=2,
				EOL=3,
				_ERROR=4,
				_EOF=5,
				_0=6,
				_1=7,
				_2=8,
				_3=9,
				_4=10,
				_5=11,
				_6=12,
				_7=13,
				_8=14,
				_9=15,
				_10=16,
				_11=17,
				_12=18,
				_13=19,
				_14=20,
				_15=21,
				_16=22,
				_17=23,
				_18=24,
				_19=25,
				_20=26,
				_21=27,
				_22=28,
				_23=29,
				_24=30,
			};

    class Terminal : public ParseElement
    {
    public:
		Terminal()
		{
			LexVal=0;
		}
        int FileOffset;

        const char32_t* LexVal;
        int LexValLength;

        TOKENS TokenType;
		virtual ~Terminal()
		{
			if((int)TokenType < 4)
				delete[] LexVal;
		}
    };
}

