using System;
using NUnit.Framework;

namespace human_readable_time;

public static class TimeFormat1
{
    public static string GetReadableTime(int seconds)
    {
		int max_time = 359999;
		int hour_in_sec = 3600;
		int minutes_in_sec = 60;
		int set_valid_t_args = seconds > max_time ? max_time : seconds;
        int h = set_valid_t_args / hour_in_sec;
		int m = (set_valid_t_args % hour_in_sec) / minutes_in_sec;
		int s = (set_valid_t_args % hour_in_sec) % minutes_in_sec;
		
		return $"{h:D2}:{m:D2}:{s:D2}";
		// return s.ToString();
    }
}

// public class Program
// {
	// public static void Main(string[] args)
	// {
		// var d = TimeFormat1.GetReadableTime(360000); //3600 3599 3540 359999 360000 3721
		// Console.WriteLine(d);
	// }
// }

[TestFixture]
[Category("DebugTest")]
public class Program
{
    private void DoTest(int seconds, String expected)
    {
        String actual = TimeFormat1.GetReadableTime(seconds);
        Assert.That(actual, Is.EqualTo(expected), "for " + seconds + " seconds");
    }

    [Test]
    public void SampleTests()
    {
        DoTest(     0, "00:00:00");
        DoTest(    59, "00:00:59");
        DoTest(    60, "00:01:00");
        DoTest(    90, "00:01:30");
        DoTest(  3599, "00:59:59");
        DoTest(  3600, "01:00:00");
        DoTest( 45296, "12:34:56");
        DoTest( 86399, "23:59:59");
        DoTest( 86400, "24:00:00");
        DoTest(359999, "99:59:59");
    }
}