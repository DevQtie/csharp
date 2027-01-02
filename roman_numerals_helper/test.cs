using NUnit.Framework;

namespace roman_numerals_helper;

[TestFixture]
[Category("MainTest")]
public class ToRomanTests
{
	[Test, Description("toRoman(1) should return 'I'")]
	public void TestToRoman_001()
	{
		Assert.That(RomanNumerals.ToRoman(1), Is.EqualTo("I"));
	}

	[Test, Description("toRoman(2) should return 'II'")]
	public void TestToRoman_002()
	{
		Assert.That(RomanNumerals.ToRoman(2), Is.EqualTo("II"));
	}
}

[TestFixture]
[Category("MainTest")]
public class FromRomanTests
{
	[Test, Description("fromRoman('I') should return 1")]
	public void TestFromRoman_001()
	{
		Assert.That(RomanNumerals.FromRoman("I"), Is.EqualTo(1));
	}

	[Test, Description("fromRoman('II') should return 2")]
	public void TestFromRoman_002()
	{
		Assert.That(RomanNumerals.FromRoman("II"), Is.EqualTo(2));
	}
}