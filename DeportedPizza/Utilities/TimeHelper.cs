using System;

namespace DeportedPizza.Utilities
{
    public static class TimeHelper
    {
        public static DateTime GetArgentinaTime()
        {
            var targetTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Argentina Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, targetTimeZone);
        }
    }
}
