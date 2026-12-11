using System.Text.RegularExpressions;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Application.Tools;
public partial class UserRegex
{
    [GeneratedRegex(SiteRegex.MobileRegex)]
    public static partial Regex MobileRegex();
}