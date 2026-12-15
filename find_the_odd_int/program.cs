using System;
using System.Collections.Generic;

namespace find_the_odd_int;

public class Kata
{
	public static int find_it(int[] seq)
	{
        Dictionary<int, int> cnt = new Dictionary<int, int>();
		int rInt = 0;
        foreach (int num in seq)
        {
            if (cnt.ContainsKey(num))
                cnt[num]++;
            else
                cnt[num] = 1;
        }

        foreach (var pair in cnt)
        {
            int value = pair.Key;
            int frequency = pair.Value;
			
			bool isOdd = frequency % 2 != 0;
			
			if (isOdd)
			{
				rInt = value;
			}
        }
		return rInt;
	}
}