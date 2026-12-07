using Microsoft.AspNetCore.Mvc;
using TaskjooSite.Web.Helpers.FileResults;

namespace TaskjooSite.Web.Extensions;

public static class JsonFileResultExtensions
{
    public static JsonFileResult<TValue> ToJsonFileResult<TValue>(this Controller controller, TValue value)
    {
        return new JsonFileResult<TValue>(value);
    }
}