using TalkifySite.Application.Extensions;
using TalkifySite.Domain.ViewModels.SmsProvider;

namespace TalkifySite.Application.Mappers.SmsProvider;

public static class SmsProviderMapper
{
    public static AdminSideSmsProviderViewModel ToAdminSideSmsProviderViewModel(
        this Domain.Models.SmsProvider.SmsProvider model) =>
        new()
        {
            Id = model.Id,
            ApiKey = model.ApiKey,
            SmsProviderType = model.SmsProviderType,
            Title = model.Title,
            IsDefault = model.IsDefault
        };

    public static AdminSideUpdateSmsProviderViewModel ToAdminSideUpdateSmsProviderViewModel(
        this Domain.Models.SmsProvider.SmsProvider model) =>
        new()
        {
            Id = model.Id,
            ApiKey = model.ApiKey,
            SmsProviderType = model.SmsProviderType.GetEnumName(),
            Title = model.Title,
            Type = model.SmsProviderType,
            UserName = model.UserName,
            SenderNumber = model.SenderNumber,
            OtpTemplate = model.OtpTemplate,
            IsDefault = model.IsDefault
        };

    public static void ToSmsProvider(this AdminSideUpdateSmsProviderViewModel model,
        Domain.Models.SmsProvider.SmsProvider smsProvider)
    {
        smsProvider.ApiKey = model.ApiKey.Trim();
        smsProvider.Title = model.Title;
        smsProvider.UserName = model.UserName?.Trim();
        smsProvider.SenderNumber = model.SenderNumber?.Trim();
        smsProvider.OtpTemplate = model.OtpTemplate?.Trim();
        smsProvider.IsDefault = model.IsDefault;
    }

}