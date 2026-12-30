using System;
using NUnit.Framework;
using System.Collections.Generic;

namespace break_camelcase;

[TestFixture]
[Category("MainTest")]
public class Sample_Tests
{
	private static IEnumerable<TestCaseData> testCases
	{
	  get
	  {
		yield return new TestCaseData("camelCasing").Returns("camel Casing");
		yield return new TestCaseData("camelCasingTest").Returns("camel Casing Test");
	  }
	}

	[Test, TestCaseSource(nameof(testCases))]
	public string Test(string str) => Kata.BreakCamelCase(str);
}