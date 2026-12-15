/*
	Note: I used to comment this out to perform unit testing,
	as I encountered an error due to having more than one entry point defined.
*/

// using System;
// using System.Text.RegularExpressions;
// using System.Linq;

// namespace convert_string_to_camel_case;

// public class Kata1
// {
  // public static void ToCamelCase(string str)
  // {
	// /*
		// Note: This represents my thought process and testing.
	// */
	
	// Console.WriteLine(str);
	// // Regex
	// string pattern = @"[_-]+";
	
	// string[] matches = Regex.Split(str, pattern);
	
	// string result = string.Join("", matches.Select(
		// (m, index) => {
			// if (index == 0) {
				// return m;
			// }
			// return string.IsNullOrEmpty(m)
			// ? m
			// : char.ToUpper(m[0]) + m.Substring(1);
		// }));

	// Console.WriteLine(result);
  // }
// }

// public class Program
// {
    // public static void Main(string[] args)
    // {
        // Kata1.ToCamelCase("Test1_-me_not_yes_no_test");
    // }
// }