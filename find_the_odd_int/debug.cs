/*
	Note: I used to comment this out to perform unit testing,
	as I encountered an error due to having more than one entry point defined.
*/

// using System;
// using System.Collections.Generic;

// namespace find_the_odd_int;

// public class Kata
// {
	// public static void find_it(int[] seq)
	// {
		// /*
			// Note: This represents my thought process and testing.
		// */
		
        // Dictionary<int, int> counts = new Dictionary<int, int>();
		// List<int> tempList = new List<int>();
        // foreach (int num in seq)
        // {
            // if (counts.ContainsKey(num))
                // counts[num]++;
            // else
                // counts[num] = 1;
        // }

        // int totalDuplicates = 0;
		// int totalUniqueNum = 0;

        // foreach (var pair in counts)
        // {
            // int value = pair.Key;
            // int frequency = pair.Value;

            // if (frequency > 1)
            // {
                // int duplicateCount = frequency - 1; 
                // totalDuplicates += duplicateCount;
				
                // int duplicateValueSum = value * duplicateCount;
				
                // Console.WriteLine($"Value {value}: Appears {frequency} times ({duplicateCount} duplicates). Sum of duplicate values: {duplicateValueSum}");
            // } else {
				// Console.WriteLine($"Value {value}: Appears {frequency} time");
			// }
			
			// bool isOdd = frequency % 2 != 0;
			
			// if (isOdd)
			// {
				// tempList.Add(value);
				// Console.WriteLine($"Odd item: {value}");
			// }
			// totalUniqueNum++;
        // }
		// Console.WriteLine($"Multiple odd items: {string.Join(", ", tempList)}");

        // Console.WriteLine($"\nTotal extra duplicate items in array: {totalDuplicates}");
		// Console.WriteLine($"total unique items in array: {totalUniqueNum}");
	// }
// }

// public class Program
// {
    // public static void Main(string[] args)
    // {
        // Kata.find_it(new[] { 2, 1, 0, 1, 0, 0, 2, 2, 3, 4, 0 });
    // }
// }