/*
	Note: I used to comment this out to perform unit testing,
	as I encountered an error due to having more than one entry point defined.
*/

// using System.Collections.Generic;
// using System;

// namespace count_characters_in_your_string;

// public class Kata1
// {
	// public static Dictionary<char, int> Count(string str)
	// {
		// var cnt = new Dictionary<char, int>();
		// foreach (char c in str)
		// {
			// if (cnt.TryGetValue(c, out int currCnt))
			// {
				// cnt[c] = currCnt + 1;
			// }
			// else
			// {
				// cnt[c] = 1;
			// }
		// }
		// return cnt;
	// }
// }

// public class Program
// {
    // public static void Main(string[] args)
    // {
		// var val = Kata1.Count("abacadad");
		// string output = "{" + string.Join(", ", val.Select(d => $"{d.Key}: {d.Value}")) + "}";
		// if (val.Count == 0) {
			// Console.WriteLine(output);
		// } else {
			// Console.WriteLine(output);
		// }
    // }
// }