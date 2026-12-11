using Microsoft.AspNetCore.Mvc;
using TalkifySite.Web.Helpers.FileResults;

namespace TalkifySite.Web.Extensions;

public static class JsonFileResultExtensions
{
    public static JsonFileResult<TValue> ToJsonFileResult<TValue>(this Controller controller, TValue value)
    {
        return new JsonFileResult<TValue>(value);
    }
}