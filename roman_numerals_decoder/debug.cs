using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace roman_numerals_decoder;

public class RomanDecode1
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
			// {'I̅V̅', 4000}, // Roman numeral I̅V̅ for 4000 is not official yet
			// {'V̅', 5000},
			// {'X̅', 10000},
			// {'L̅', 50000},
			// {'C̅', 100000},
			// {'D̅', 500000},
			// {'M̅', 1000000}
			// TODO: Refactor code to support higher numbers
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

[TestFixture]
[Category("DebugTest")]
public class Program
{
    [TestCase(1, "I")]
    [TestCase(2, "II")]
    [TestCase(3, "III")]
    [TestCase(4, "IV")]
    [TestCase(5, "V")]
    [TestCase(6, "VI")]
    [TestCase(7, "VII")]
    [TestCase(8, "VIII")]
    [TestCase(9, "IX")]
    [TestCase(10, "X")]
    [TestCase(21, "XXI")]
    [TestCase(40, "XL")]
    [TestCase(50, "L")]
    [TestCase(59, "LIX")]
    [TestCase(90, "XC")]
    [TestCase(100, "C")]
    [TestCase(400, "CD")]
    [TestCase(500, "D")]
    [TestCase(1000, "M")]
    [TestCase(1666, "MDCLXVI")]
    [TestCase(1954, "MCMLIV")]
    [TestCase(1990, "MCMXC")]
    [TestCase(2000, "MM")]
    [TestCase(2008, "MMVIII")]
    [TestCase(2014, "MMXIV")]
    [TestCase(3000, "MMM")]
    public void Test(int expected, string roman)
    {
        Assert.That(RomanDecode1.Solution(roman), Is.EqualTo(expected));
    }
}