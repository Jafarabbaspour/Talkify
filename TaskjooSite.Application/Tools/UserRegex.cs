using System.Text.RegularExpressions;
using TaskjooSite.Domain.Shared;

namespace TaskjooSite.Application.Tools;
public partial class UserRegex
{
    [GeneratedRegex(SiteRegex.MobileRegex)]
    public static partial Regex MobileRegex();
}