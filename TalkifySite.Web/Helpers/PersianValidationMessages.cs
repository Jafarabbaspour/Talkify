using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace TalkifySite.Web.Helpers;

/// <summary>
/// Replaces the framework's English validation texts: they reach the page as data-val-* attributes
/// (shown by jQuery unobtrusive) and as ModelState errors after a post.
/// </summary>
public sealed class PersianValidationMessages : IValidationMetadataProvider
{
    private const string Invalid = "مقدار واردشده درست نیست.";
    private const string Required = "این فیلد الزامی است.";

    public static void Apply(MvcOptions options)
    {
        var messages = options.ModelBindingMessageProvider;
        messages.SetAttemptedValueIsInvalidAccessor((_, _) => Invalid);
        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => Invalid);
        messages.SetUnknownValueIsInvalidAccessor(_ => Invalid);
        messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => Invalid);
        messages.SetValueIsInvalidAccessor(_ => Invalid);
        messages.SetValueMustBeANumberAccessor(_ => "یک عدد وارد کنید.");
        messages.SetNonPropertyValueMustBeANumberAccessor(() => "یک عدد وارد کنید.");
        messages.SetValueMustNotBeNullAccessor(_ => Required);
        messages.SetMissingBindRequiredValueAccessor(_ => Required);
        messages.SetMissingKeyOrValueAccessor(() => Required);
        messages.SetMissingRequestBodyRequiredValueAccessor(() => Required);

        options.ModelMetadataDetailsProviders.Add(new PersianValidationMessages());
    }

    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        var attributes = context.ValidationMetadata.ValidatorMetadata;

        // MVC adds a "required" of its own, in English, to every non-nullable value that has none
        var type = context.Key.ModelType;
        if (context.Key.MetadataKind == ModelMetadataKind.Property && type.IsValueType &&
            Nullable.GetUnderlyingType(type) is null &&
            !attributes.OfType<RequiredAttribute>().Any())
            attributes.Add(new RequiredAttribute());

        foreach (var attribute in attributes.OfType<ValidationAttribute>())
        {
            if (attribute.ErrorMessage is not null || attribute.ErrorMessageResourceName is not null) continue;

            attribute.ErrorMessage = attribute switch
            {
                RequiredAttribute => Required,
                StringLengthAttribute { MinimumLength: > 0 } => "بین {2} تا {1} نویسه بنویسید.",
                StringLengthAttribute or MaxLengthAttribute => "حداکثر {1} نویسه بنویسید.",
                MinLengthAttribute => "دست‌کم {1} نویسه بنویسید.",
                RangeAttribute => "مقدار باید بین {1} و {2} باشد.",
                EmailAddressAttribute => "ایمیل درست نیست.",
                PhoneAttribute => "شماره درست نیست.",
                UrlAttribute => "نشانی درست نیست.",
                CompareAttribute => "دو مقدار یکسان نیست.",
                _ => Invalid
            };
        }
    }
}
