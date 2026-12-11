using TalkifySite.Application.DTOs;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Application.Services.Interfaces;

public interface IEmailSenderService
{
     Task<Result> SendAsync(SendMailRequestDto mailRequest);
}