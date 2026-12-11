using TalkifySite.Domain.Shared;

namespace TalkifySite.Application.Services.Interfaces;

public interface ISmsService
{
    Task<Result> SendSmsAsync(string[] mobile, string message); 
    Task<Result> SendSmsAsync(string mobile, string message); 

    /// <summary>Sends a one-time code by the panel's approved template; without one, sends the message as is.</summary>
    Task<Result> SendOtpAsync(string mobile, string code, string message);
}