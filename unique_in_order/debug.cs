/*
	Note: I used to comment this out to perform unit testing,
	as I encountered an error due to having more than one entry point defined.
*/

// using System.Collections.Generic;
// using System.Linq;
// using NUnit.Framework;

// namespace unique_in_order;

// public static class Kata1
// {
    // public static IEnumerable<T> UniqueInOrder<T>(
		// this IEnumerable<T> iterable, 
		// IEqualityComparer<T> comparer = null!) 
    // {
        // ArgumentNullException.ThrowIfNull(iterable);
        // comparer ??= EqualityComparer<T>.Default;

        // using var enumerator = iterable.GetEnumerator();
        // if (!enumerator.MoveNext())
            // yield break;

        // T previous = enumerator.Current;
        // yield return previous;

        // while (enumerator.MoveNext())
        // {
            // T current = enumerator.Current;
            // if (!comparer.Equals(previous, current))
            // {
                // previous = current;
                // yield return current;
            // }
        // }
    // }
// }

// [TestFixture]
// public class STest
// {
	// [Test]
    // [Order(1)]
    // public void StringTest()
    // {
        // Assert.That(Kata1.UniqueInOrder("AAAABBBCCDAABBB"), Is.EqualTo("ABCDAB"));
    // }
// }

/* This class is excluded from this particular debugging session.
public class Program
{
    public static void Main(string[] args)
    {
        Kata1.UniqueInOrder("AAAABBBCCDAABBB");
    }
}
*/