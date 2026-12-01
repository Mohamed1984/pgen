export module Conversions;

import std;
using namespace std;

namespace UTFConversions
{
	export u32string to_u32string(string str)
	{
		u32string ret=u32string(str.size(),U'0');
		for (int i=0;i<str.size();i++)
		{
			ret[i] = str[i];
		}
		return ret;
	}

	export string to_string(u32string s)
	{
		string ret = string(s.size(), '0');

		for (int i = 0; i < s.size(); i++)
		{
			ret[i] = s[i];
		}
		return ret;
	}
}