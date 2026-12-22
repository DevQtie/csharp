using System.Collections.Generic;
using System;

namespace count_characters_in_your_string;

public class Kata
{
  public static Dictionary<char, int> Count(string str)
  {
	var cnt = new Dictionary<char, int>();
	foreach (char c in str)
	{
		if (cnt.TryGetValue(c, out int currCnt))
		{
			cnt[c] = currCnt + 1;
		}
		else
		{
			cnt[c] = 1;
		}
	}
	return cnt;
  }
}