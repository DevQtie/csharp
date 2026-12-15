using System;
using NUnit.Framework;

namespace unique_in_order;

[TestFixture]
public class SolutionTest
{
    [Test]
    [Order(1)]
    public void EmptyTest()
    {
        Assert.That(Kata.UniqueInOrder(""), Is.EqualTo(""));
    }

    [Test]
    [Order(2)]
    public void StringTest()
    {
        Assert.That(Kata.UniqueInOrder("AAAABBBCCDAABBB"), Is.EqualTo("ABCDAB"));
    }

    [Test]
    [Order(3)]
    public void DoNotRelyOnDefaultValues()
    {
        Assert.That(Kata.UniqueInOrder(new int[]{0, 0, 1, 1, 2, 2, 1, 1, 0, 0}),
                    Is.EqualTo(new int[]{0, 1, 2, 1, 0}));
        Assert.That(Kata.UniqueInOrder(new bool[]{false, false, true, true, false, false}),
                    Is.EqualTo(new bool[]{false, true, false}));
    }

    [Test]
    [Order(4)]
    public void ShouldHandleNulls()
    {
        Assert.That(Kata.UniqueInOrder(new string[]{null, null, "", "", null, null, "abc", "def", null}),
            Is.EqualTo(new string[]{null, "", null, "abc", "def", null}));
    }
}