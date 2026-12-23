/*
	Note: I used to comment this out to perform unit testing,
	as I encountered an error due to having more than one entry point defined.
*/

// using System;
// using System.Linq;

// namespace find_the_parity_outliner;

// public class Kata1
// {
    // public static int Find(int[] integers)
    // {
		// return integers.GroupBy(n => Math.Abs(n % 2)).Single(i => i.Count() == 1).First();
    // }
// }

// public class Program
// {
	// public static void Main(string[] args)
	// {
		// //var i = Kata1.Find(new int[]{2,6,8,-10,3}); // expected: 3
		// //var i = Kata1.Find(new int[]{206847684,1056521,7,17,1901,21104421,7,1,35521,1,7781}); // expected: 206847684
		// //var i = Kata1.Find(new int[]{ int.MaxValue, 0, 1 }); // expected: 0
		// var i = Kata1.Find(new int[]{ -5, 6, 6 }); // expected: -5
		// Console.WriteLine(i);
	// }
// }