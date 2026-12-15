using Quartz;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Web.Jobs;

/// <summary>Every night at 01:30: makes the PDF of each official invoice still waiting.</summary>
[DisallowConcurrentExecution]
public class GenerateOfficialInvoicesJob(IOfficialInvoiceService invoices) : IJob
{
    public Task Execute(IJobExecutionContext context) => invoices.GeneratePendingAsync();
}
