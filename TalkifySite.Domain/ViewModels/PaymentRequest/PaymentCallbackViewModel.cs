using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public record PaymentCallbackViewModel
{
    public string Body { get; init; }
    public IHeaderDictionary Headers { get; init; }
    public IQueryCollection Query { get; init; }
    public IFormCollection? Form { get; set; }
    public decimal Price { get; set; }
    public Guid PaymentId { get; set; }


    public bool TryGetValue(string property, out string? value)
    {
        value = Query.TryGetValue(property, out var v)
            ? v.ToString()
            : null;

        if (!string.IsNullOrWhiteSpace(value)) return true;

        if (!string.IsNullOrWhiteSpace(Body))
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(Body);

                if (document.RootElement.ValueKind == JsonValueKind.Object &&
                    document.RootElement.TryGetProperty(property, out var p) &&
                    p.ValueKind == JsonValueKind.String)
                {
                    value = p.GetString();
                }
            }
            catch (JsonException)
            {
                // Body is not a valid Json so we skip it silently. do not delete the catch section it,s no useless.
            }
        }

        if (string.IsNullOrWhiteSpace(value) && Form is not null)
        {
            value = Form.TryGetValue(property, out var formValue)
                ? formValue.ToString()
                : null;
        }

        return !string.IsNullOrWhiteSpace(value);
    }
}