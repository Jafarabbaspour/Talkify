using System.Text.Json;
using GemShell.Domain.Enums.SmsProvider;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.SmsProvider;
using TalkifySite.Domain.Shared;
using Microsoft.Extensions.Logging;
using PARSGREEN.RESTful.SMS;

namespace TalkifySite.Application.Services.Implementations;

public class SmsService(
    ISmsProviderRepository smsProviderRepository,
    IHttpClientFactory httpClientFactory,
    ILogger<SmsService> logger) : ISmsService
{
    public const string HttpClientName = "Sms";

    public Task<Result> SendSmsAsync(string[] mobiles, string message) =>
        SendWithDefaultProviderAsync(provider => SendTextAsync(provider, mobiles, message));

    public Task<Result> SendSmsAsync(string mobile, string message) =>
        SendSmsAsync(new[] { mobile }, message);

    public Task<Result> SendOtpAsync(string mobile, string code, string message) =>
        SendWithDefaultProviderAsync(provider => (provider.SmsProviderType, provider.OtpTemplate) switch
        {
            (SmsProviderType.Kavenegar, { Length: > 0 } template) =>
                KavenegarAsync(provider, "verify/lookup",
                    new() { ["receptor"] = mobile, ["token"] = code, ["template"] = template }),
            (SmsProviderType.MeliPayamak, { Length: > 0 } bodyId) =>
                MeliPayamakAsync(provider, "BaseServiceNumber",
                    new() { ["to"] = mobile, ["text"] = code, ["bodyId"] = bodyId }),
            _ => SendTextAsync(provider, [mobile], message)
        });

    #region Helpers

    private async Task<Result> SendWithDefaultProviderAsync(Func<SmsProvider, Task> send)
    {
        var provider = await smsProviderRepository.FirstOrDefaultAsync(s => s.IsDefault);

        if (provider is null)
        {
            logger.LogError("Get default sms provider failed. message: " + ErrorMessages.NotFoundError);
            return Result.Failure(ErrorMessages.NotFoundError);
        }

        try
        {
            await send(provider);
            return Result.Success(SuccessMessages.SmsSentSuccessfully);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "sms sending failed. provider: {Provider}", provider.SmsProviderType);
            return Result.Failure(ErrorMessages.SmsDidNotSendError);
        }
    }

    private async Task SendTextAsync(SmsProvider provider, string[] mobiles, string message)
    {
        switch (provider.SmsProviderType)
        {
            case SmsProviderType.ParsGreen:
                ParsGreenSendSms(provider, mobiles, message);
                break;

            case SmsProviderType.Kavenegar:
                var form = new Dictionary<string, string>
                {
                    ["receptor"] = string.Join(',', mobiles),
                    ["message"] = message
                };
                if (!string.IsNullOrEmpty(provider.SenderNumber))
                    form["sender"] = provider.SenderNumber;

                await KavenegarAsync(provider, "sms/send", form);
                break;

            case SmsProviderType.MeliPayamak:
                // one request per number: the only form their REST sample shows
                foreach (var mobile in mobiles)
                    await MeliPayamakAsync(provider, "SendSMS",
                        new() { ["to"] = mobile, ["from"] = provider.SenderNumber ?? "", ["text"] = message });
                break;

            default:
                throw new NotSupportedException($"sms provider {provider.SmsProviderType} is not supported");
        }
    }

    private static void ParsGreenSendSms(SmsProvider provider, string[] mobiles, string textMessage)
    {
        var result = new Message(provider.ApiKey).SendSms(textMessage, mobiles);

        // not the whole response: it can repeat the message (a one-time code) and the receivers
        if (result is not { R_Success: true })
            throw new Exception("ParsGreen did not accept the message");
    }

    /// <summary>https://kavenegar.com/rest.html: success is return.status 200, errors come in the same shape.</summary>
    private async Task KavenegarAsync(SmsProvider provider, string method, Dictionary<string, string> form)
    {
        using var response = await httpClientFactory.CreateClient(HttpClientName).PostAsync(
            $"https://api.kavenegar.com/v1/{Uri.EscapeDataString(provider.ApiKey)}/{method}.json",
            new FormUrlEncodedContent(form));

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var status = json.RootElement.GetProperty("return").GetProperty("status").GetInt32();

        if (status != 200)
            throw new Exception($"Kavenegar did not accept the message, status {status}");
    }

    /// <summary>
    /// https://www.melipayamak.com/api/sendsimplesms2/ (form post) and the paths of their official C# client.
    /// Value is the send id (a long number) on success and a small or negative error code otherwise.
    /// </summary>
    private async Task MeliPayamakAsync(SmsProvider provider, string method, Dictionary<string, string> form)
    {
        form["username"] = provider.UserName ?? "";
        form["password"] = provider.ApiKey;

        using var response = await httpClientFactory.CreateClient(HttpClientName).PostAsync(
            $"https://rest.payamak-panel.com/api/SendSMS/{method}", new FormUrlEncodedContent(form));
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var value = json.RootElement.GetProperty("Value").GetString();

        // 1000: above every documented error code (the highest is 111)
        if (!long.TryParse(value, out var id) || id <= 1000)
            throw new Exception($"Melipayamak did not accept the message, code {value}");
    }

    #endregion
}
