// using System;
// using System.Text.RegularExpressions;

// namespace ip_validation;

// class Kata1
// {
	// public static bool IsValidIp(string ipAddres)
	// {
		// string pattern = @"^(?:(?:25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])\.){3}(?:25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])$";
		// return Regex.IsMatch(ipAddres, pattern);
	// }
// }

// public class Program
// {
	// public static void Main(string[] args)
	// {
		// // var b = Kata1.IsValidIp("0.0.0.0");
		// // var b = Kata1.IsValidIp("12.255.56.1");
		// // var b = Kata1.IsValidIp("137.255.156.100");
		// // var b = Kata1.IsValidIp("");
		// // var b = Kata1.IsValidIp("abc.def.ghi.jkl");
		// // var b = Kata1.IsValidIp("123.456.789.0");
		// // var b = Kata1.IsValidIp("12.34.56");
		// // var b = Kata1.IsValidIp("12.34.56.00");
		// // var b = Kata1.IsValidIp("12.34.56.7.8");
		// // var b = Kata1.IsValidIp("12.34.256.78");
		// // var b = Kata1.IsValidIp("1234.34.56");
		// // var b = Kata1.IsValidIp("pr12.34.56.78");
		// // var b = Kata1.IsValidIp("12.34.56.78sf");
		// // var b = Kata1.IsValidIp("12.34.56 .1");
		// // var b = Kata1.IsValidIp("12.34.56.-1");
		// // var b = Kata1.IsValidIp("123.045.067.089");
		// // var b = Kata1.IsValidIp("03.45.67.89");
		// Console.WriteLine(b);
	// }
// }