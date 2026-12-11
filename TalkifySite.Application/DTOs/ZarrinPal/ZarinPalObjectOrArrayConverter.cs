using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TalkifySite.Application.DTOs.ZarrinPal;

/// <summary>
/// ZarinPal v4 sends "data" / "errors" as an object when filled and as an array when empty
/// (success: "errors": [], failure: "errors": { ... }).
/// </summary>
public class ZarinPalObjectOrArrayConverter<T> : JsonConverter<T?> where T : class
{
    public override bool CanWrite => false;

    public override T? ReadJson(JsonReader reader, Type objectType, T? existingValue, bool hasExistingValue,
        JsonSerializer serializer)
        => JToken.Load(reader) is JObject json ? json.ToObject<T>(serializer) : null;

    public override void WriteJson(JsonWriter writer, T? value, JsonSerializer serializer)
        => throw new NotSupportedException();
}
