using System;
using System.Text.RegularExpressions;
using System.Linq;

namespace convert_string_to_camel_case;

public class Kata
{
  public static string ToCamelCase(string str)
  {
	// Regex
	string pattern = @"[_-]+";
	
	string[] matches = Regex.Split(str, pattern);
	
	string result = string.Join("", matches.Select(
		(m, index) => {
			if (index == 0) {
				return m;
			}
			return string.IsNullOrEmpty(m)
			? m
			: char.ToUpper(m[0]) + m.Substring(1);
		}));
		
	return result;
  }
}