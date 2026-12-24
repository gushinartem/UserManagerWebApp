using System.Reflection.Metadata.Ecma335;
using System.Timers;

namespace UserManager.Helpers
{
    public static class TimeAgoHelper
    {
        public static string Format(DateTime? time)
        {
            if (time is null) return "-";

            var diff = DateTime.UtcNow - time.Value;
            if (diff.TotalMinutes < 1) return "less than a minute ago";
            if (diff.TotalHours < 1) return FormatTimeAgo((int)diff.TotalMinutes, "minute");
            if (diff.TotalDays < 1) return FormatTimeAgo((int)diff.TotalHours, "hour");
            if (diff.TotalDays < 7) return FormatTimeAgo((int)diff.TotalDays, "day");
            if (diff.TotalDays >= 7 && diff.TotalDays <= 30) return FormatTimeAgo(Math.Min((int)diff.TotalDays / 7, 4), "week");
            if (diff.TotalDays < 365) return FormatTimeAgo((int)Math.Min(diff.TotalDays / 30, 11), "month");

            return FormatTimeAgo((int)diff.TotalDays / 365, "year");
        }


        private static string FormatTimeAgo(int count , string unit)
        {
            return $"{count} {unit}{(count == 1 ? "" : "s")} ago";
        }
    }
}
