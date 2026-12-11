using System.Globalization;
using TalkifySite.Application.Extensions;
using TalkifySite.Domain.ViewModels.AdminDashboard;

namespace TalkifySite.Application.Tools;

/// <summary>Tehran days and Persian months. every range is [From, To) and holds whole days.</summary>
public static class DashboardCalendar
{
    public const int MaxCustomDays = 366;

    private static readonly PersianCalendar Persian = new();
    private static readonly TimeZoneInfo Tehran = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tehran");

    private static readonly string[] MonthNames =
    [
        "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
        "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
    ];

    // shortcut: CreatedDate is stored in server-local time and SQL groups it by that day,
    // so the server clock must be Tehran time; store UTC (or shift in SQL) if the server ever moves.
    public static DateTime Today => TimeZoneInfo.ConvertTime(DateTime.UtcNow, Tehran).Date;

    /// <summary>first day of the Persian month that is <paramref name="offset"/> months from the month of <paramref name="day"/></summary>
    public static DateTime MonthStart(DateTime day, int offset = 0)
    {
        var first = day.Date.AddDays(1 - Persian.GetDayOfMonth(day));
        return Persian.AddMonths(first, offset);
    }

    public static string MonthTitle(DateTime day) =>
        $"{MonthNames[Persian.GetMonth(day) - 1]} {Persian.GetYear(day)}";

    public static int DayOfMonth(DateTime day) => Persian.GetDayOfMonth(day);

    public static IEnumerable<DateTime> Days(DateTime from, DateTime to)
    {
        for (var day = from.Date; day < to; day = day.AddDays(1))
            yield return day;
    }

    /// <summary>null when a custom range is missing, unreadable, reversed or longer than <see cref="MaxCustomDays"/></summary>
    public static (DateTime From, DateTime To)? GetRange(AdminDashboardFilterViewModel filter, DateTime today)
    {
        var tomorrow = today.AddDays(1);

        switch (filter.Period)
        {
            case DashboardPeriod.Today:
                return (today, tomorrow);
            case DashboardPeriod.Yesterday:
                return (today.AddDays(-1), today);
            case DashboardPeriod.Last7Days:
                return (today.AddDays(-6), tomorrow);
            case DashboardPeriod.Last30Days:
                return (today.AddDays(-29), tomorrow);
            case DashboardPeriod.CurrentMonth:
                return (MonthStart(today), tomorrow);
            case DashboardPeriod.PreviousMonth:
                return (MonthStart(today, -1), MonthStart(today));
            case DashboardPeriod.Custom:
                if (Parse(filter.From) is not { } from || Parse(filter.To) is not { } to ||
                    from > to || (to - from).TotalDays >= MaxCustomDays)
                    return null;

                return (from, to.AddDays(1));
            default:
                return null;
        }
    }

    /// <summary>null when the text is not a real yyyy/MM/dd Persian date</summary>
    public static DateTime? Parse(string? persianDate)
    {
        var parts = persianDate?.ToEnglishNumbers().Split('/');

        if (parts is not { Length: 3 } ||
            !int.TryParse(parts[0], out var year) || year is < 1300 or > 1500 ||
            !int.TryParse(parts[1], out var month) || month is < 1 or > 12 ||
            !int.TryParse(parts[2], out var day) || day < 1 || day > Persian.GetDaysInMonth(year, month))
            return null;

        return Persian.ToDateTime(year, month, day, 0, 0, 0, 0);
    }
}
