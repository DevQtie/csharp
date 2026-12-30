using System;
using System.Text.RegularExpressions;

namespace ip_validation;

class Kata
{
	public static bool IsValidIp(string ipAddres)
	{
		string pattern = @"^(?:(?:25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])\.){3}(?:25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])$";
		return Regex.IsMatch(ipAddres, pattern);
	}
}