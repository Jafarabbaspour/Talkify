using System.Net;
using System.Text.RegularExpressions;
using TalkifySite.Domain.Enums.Ticket;

namespace TalkifySite.Web.Helpers;

/// <summary>Words, badge colours and filter groups of a ticket in the user panel.</summary>
public static partial class TicketLabels
{
    /// <summary>(label, badge kind, chip group: open / wait / done).</summary>
    public static (string Label, string Kind, string Group) StatusOf(TicketStatus status) => status switch
    {
        TicketStatus.InProgress => ("در حال بررسی", "", "open"),
        TicketStatus.SupporterAnswered => ("پاسخ داده شد", "warning", "wait"),
        TicketStatus.PendingForUserAnswer => ("در انتظار پاسخ شما", "warning", "wait"),
        TicketStatus.Closed => ("بسته‌شده", "success", "done"),
        _ => ("نامشخص", "", "open")
    };

    /// <summary>Badge kind of a priority (seeded ids: 1 high, 2 medium, 3 low).</summary>
    public static string PriorityKind(short priorityId) => priorityId switch
    {
        1 => "danger",
        2 => "warning",
        _ => ""
    };

    /// <summary>Sort weight of a priority: higher means more urgent.</summary>
    public static int PriorityWeight(short priorityId) => priorityId is >= 1 and <= 3 ? 4 - priorityId : 0;

    public static string Number(int id) => $"TK-{id}";

    /// <summary>
    /// Plain text of a stored message. User text is stored sanitized (entities), support replies may be editor HTML:
    /// both become plain text here, and Razor encodes it again on output.
    /// </summary>
    public static string PlainText(string? stored)
    {
        if (string.IsNullOrEmpty(stored)) return string.Empty;
        var text = LineBreaks().Replace(stored, "\n");
        text = Tags().Replace(text, string.Empty);
        return WebUtility.HtmlDecode(text).Trim();
    }

    [GeneratedRegex(@"<br\s*/?>|</p>|</div>|</li>", RegexOptions.IgnoreCase)]
    private static partial Regex LineBreaks();

    [GeneratedRegex(@"<[^>]*>")]
    private static partial Regex Tags();
}
