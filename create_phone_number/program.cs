using System;
using System.Text.RegularExpressions;

namespace create_phone_number;

public class Kata
{
  public static string CreatePhoneNumber(int[] numbers)
  {
	string p = @"^(\d{3})(\d{3})(\d{4})";
	string str = string.Concat(numbers);
	
	return Regex.Replace(str, p, "($1) $2-$3");
  }
}