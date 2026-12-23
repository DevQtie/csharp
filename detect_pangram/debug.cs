/*
	Note: I used to comment this out to perform unit testing,
	as I encountered an error due to having more than one entry point defined.
*/

// using System;

// namespace detect_pangram;

// public static class Kata1
// {
  // public static bool IsPangram(string str)
  // {
	// if (string.IsNullOrEmpty(str) || str.Length < 26)
		// return false;

	// int mask = 0;
	// const int allLettersMask = (1 << 26) - 1;

	// foreach (char c in str)
	// {
		// char lower = (char)(c | 32);

		// if (lower >= 'a' && lower <= 'z')
		// {
			// mask |= 1 << (lower - 'a');

			// if (mask == allLettersMask)
				// return true;
		// }
	// }

	// return false;
  // }
// }

// public class Program
// {
	// public static void Main(string[] args)
	// {
		// var b = Kata1.IsPangram("The quick brown fox jumps over the lazy dog.");
		// Console.WriteLine(b);
	// }
// }