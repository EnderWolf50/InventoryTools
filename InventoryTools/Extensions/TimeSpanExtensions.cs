using System;

namespace InventoryTools.Extensions
{
    public static class TimespanExtensions
    {
        public static string ToHumanReadableString (this TimeSpan t)
        {
            if (t.TotalMinutes <= 1) {
                return Loc.F("{0} seconds", t.TotalSeconds);
            }
            if (t.TotalHours <= 1) {
                return Loc.F("{0} minutes", t.TotalMinutes);
            }
            if (t.TotalDays <= 1) {
                return Loc.F("{0} hours", t.TotalHours);
            }

            return Loc.F("{0} days", t.TotalDays);
        }
    }
}