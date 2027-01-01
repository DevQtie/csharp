using System;

namespace human_readable_time;

public static class TimeFormat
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
    }
}