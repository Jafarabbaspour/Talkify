using TaskjooSite.Application.DTOs;
using TaskjooSite.Domain.Shared;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IEmailSenderService
{
     Task<Result> SendAsync(SendMailRequestDto mailRequest);
}