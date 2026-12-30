using System;
using System.Collections.Generic;

namespace roman_numerals_decoder;

public class RomanDecode
{
	public static int Solution(string roman)
	{
		Dictionary<char, int> RomanDict = new Dictionary<char, int>()
		{
			{'I', 1},
			{'V', 5},
			{'X', 10},
			{'L', 50},
			{'C', 100},
			{'D', 500},
			{'M', 1000},
		};
		
		int num = 0;
		for (int i = 0; i < roman.Length; i++)
		{
			if (i + 1 < roman.Length && RomanDict[roman[i]] < RomanDict[roman[i + 1]])
			{
				num -= RomanDict[roman[i]];
			}
			else
			{
				num += RomanDict[roman[i]];
			}
		}
		return num;
	}
}