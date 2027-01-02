using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;

namespace roman_numerals_helper;

public class RomanNumerals
{
    private static readonly int[] Digits = 
        { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
        
    private static readonly string[] Numerals = 
        { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };
	
	private static Dictionary<string, int> RomanDict = Numerals.Zip(Digits, (numeral, digit) => new {
		numeral, digit })
		.ToDictionary(i => i.numeral, i => i.digit);
	
    public static string ToRoman(int n)
    {
		if (n < 1 || n > 3999)
            throw new ArgumentOutOfRangeException(nameof(n), "Value must be between 1 and 3,999.");
		
        var result = new StringBuilder();

        for (int i = 0; i < Digits.Length; i++)
        {
            while (n >= Digits[i])
            {
                result.Append(Numerals[i]);
                n -= Digits[i];
            }
        }

        return result.ToString();
    }

    public static int FromRoman(string romanNumeral)
    {
		if (romanNumeral.Contains("-"))
            throw new ArgumentOutOfRangeException(nameof(romanNumeral), "Value must be between 1 and 3,999.");
		
		int num = 0;
		for (int i = 0; i < romanNumeral.Length; i++)
		{
			if (i + 1 < romanNumeral.Length && RomanDict[romanNumeral[i].ToString()] < RomanDict[romanNumeral[i + 1].ToString()])
			{
				num -= RomanDict[romanNumeral[i].ToString()];
			}
			else
			{
				num += RomanDict[romanNumeral[i].ToString()];
			}
		}
		if (num > 3999)
            throw new ArgumentOutOfRangeException(nameof(num), "Value must be between 1 and 3,999.");
		
		return num;
    }
}