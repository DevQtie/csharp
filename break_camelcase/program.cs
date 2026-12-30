using System;

namespace break_camelcase;

public class Kata
{
  public static string BreakCamelCase(string str)
  {
	string collector = "";
	foreach (var c in str)
	{
		if (char.IsUpper(c))
		{
			collector += " " + c.ToString();
		}
		else
		{
			collector += c.ToString();
		}
	}
	return collector;
  }
}