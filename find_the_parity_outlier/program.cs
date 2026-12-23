using System;
using System.Linq;

namespace find_the_parity_outliner;

public class Kata
{
    public static int Find(int[] integers)
    {
		return integers.GroupBy(n => Math.Abs(n % 2)).Single(i => i.Count() == 1).First();
    }
}