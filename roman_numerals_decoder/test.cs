using System;
using NUnit.Framework;

namespace roman_numerals_decoder;

[TestFixture]
[Category("MainTest")]
public class RomanDecodeTests
{
    [TestCase(1, "I")]
    public void Test(int expected, string roman)
    {
        Assert.That(RomanDecode.Solution(roman), Is.EqualTo(expected));
    }
}