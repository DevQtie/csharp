using System;

namespace detect_pangram;

public static class Kata
{
  public static bool IsPangram(string str)
  {
	if (string.IsNullOrEmpty(str) || str.Length < 26)
		return false;

	int mask = 0;
	const int allLettersMask = (1 << 26) - 1;

	foreach (char c in str)
	{
		char lower = (char)(c | 32);

		if (lower >= 'a' && lower <= 'z')
		{
			mask |= 1 << (lower - 'a');

			if (mask == allLettersMask)
				return true;
		}
	}

	return false;
  }
}