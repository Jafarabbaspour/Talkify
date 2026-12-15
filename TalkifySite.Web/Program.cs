using Serilog;
using TalkifySite.Web.Extensions;

try
{
    var builder = WebApplication.CreateBuilder(args);

    var app = builder
        .AddApplicationServices();

    app.UseApplicationPipelines();
    TalkifySite.Application.Extensions.InvoicePdf.Configure(app.Environment.WebRootPath);

    app.Run();
}
catch (Exception exception)
{
    Log.Error($"Stopped program because of exception \n exception is : {exception.Message}  \n stack trace : {exception.StackTrace}");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}

// for the integration tests
public partial class Program;
