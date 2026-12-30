using NUnit.Framework;

namespace break_camelcase;

public class Kata1
{
  public static string BreakCamelCase(string str)
  {
	string collector = "";
	foreach (var c in str)
	{
		if (char.IsUpper(c))
		{
			collector += " " + c.ToString();
		}
		else
		{
			collector += c.ToString();
		}
	}
	return collector;
  }
}

// public class Program
// {
	// public static void Main(string[] args)
	// {
		// // var str = Kata1.BreakCamelCase("camelCasing");
		// var str = Kata1.BreakCamelCase("1testMECase");
		// Console.WriteLine(str);
	// }
// }

[TestFixture]
[Category("DebugTest")]
public class Program
{
	private static IEnumerable<TestCaseData> testCases
	{
	  get
	  {
		yield return new TestCaseData("camelCasing").Returns("camel Casing");
		yield return new TestCaseData("1testMECase").Returns("1test M E Case");
		yield return new TestCaseData("camelCasingTest").Returns("camel Casing Test");
	  }
	}

	[Test, TestCaseSource(nameof(testCases))]
	public string Test(string str) => Kata1.BreakCamelCase(str);
}