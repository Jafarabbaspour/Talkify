using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.ViewModels.Finance;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Areas.Admin.Controllers;

/// <summary>
/// Read only financial reports: an admin role and the financial reports permission are both needed.
/// </summary>

[InvokePermission(PermissionName.FinancialReports)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class FinanceController(IFinancialReportService reportService, IWebHostEnvironment environment)
    : AdminBaseController
{
    private const int MaxExcelRows = 20_000;
    private const int MaxPdfRows = 2_000;

    [HttpGet]
    public Task<IActionResult> Index(FinanceFilterViewModel filter) => Report(FinanceReportType.Overview, filter);

    [HttpGet]
    public Task<IActionResult> Revenue(FinanceFilterViewModel filter) => Report(FinanceReportType.Revenue, filter);

    [HttpGet]
    public Task<IActionResult> Payments(FinanceFilterViewModel filter) => Report(FinanceReportType.Payments, filter);

    [HttpGet]
    public Task<IActionResult> Orders(FinanceFilterViewModel filter) => Report(FinanceReportType.Orders, filter);

    [HttpGet]
    public Task<IActionResult> Wallets(FinanceFilterViewModel filter) => Report(FinanceReportType.Wallets, filter);

    [HttpGet]
    public Task<IActionResult> WalletTransactions(FinanceFilterViewModel filter) =>
        Report(FinanceReportType.WalletTransactions, filter);

    [HttpGet]
    public Task<IActionResult> Adjustments(FinanceFilterViewModel filter) =>
        Report(FinanceReportType.Adjustments, filter);

    [HttpGet]
    public Task<IActionResult> Discounts(FinanceFilterViewModel filter) =>
        Report(FinanceReportType.Discounts, filter);

    [HttpGet]
    public Task<IActionResult> Audit(FinanceFilterViewModel filter) => Report(FinanceReportType.Audit, filter);

    [HttpGet]
    public async Task<IActionResult> Export(FinanceReportType report, FinanceFilterViewModel filter, int table = -1,
        bool pdf = false)
    {
        if (!Enum.IsDefined(report))
            return NotFound();

        var result = await reportService.GetExportTableAsync(report, filter, table,
            pdf ? MaxPdfRows : MaxExcelRows, HttpContext.RequestAborted);

        if (result.IsFailure)
            return BadRequest(result.Message);

        var data = result.Value;
        var name = $"finance-{report}-{DateTime.Now:yyyyMMdd-HHmm}";

        // CSV opens in Excel; a real .xlsx needs an EPPlus commercial licence, which is the owner's call
        if (!pdf)
            return File(Csv(data), "text/csv; charset=utf-8", name + ".csv");

        var font = Path.Combine(environment.WebRootPath, FileGeneratorStatics.PdfFont);

        return File(
            FileGeneratorExtensions.GeneratePdf(data.Title, data.Columns,
                data.Rows.Select(row => row.Cells.Select(Text).ToArray()), font),
            FileGeneratorStatics.PdfContentType, name + ".pdf");
    }

    [HttpGet]
    public async Task<IActionResult> Payment(Guid id) =>
        Detail(await reportService.GetPaymentAsync(id, HttpContext.RequestAborted));

    [HttpGet]
    public async Task<IActionResult> Transaction(int id) =>
        Detail(await reportService.GetTransactionAsync(id, HttpContext.RequestAborted));

    /// <summary>how a report cell reads on screen and in the PDF</summary>
    public static string Text(object? value) => value switch
    {
        null or "" => "—",
        decimal number => number.ToString("#,0.##"),
        int number => number.ToString("#,0"),
        DateTime date => date.ToShamsiDateTime(),
        _ => value.ToString()!
    };

    private static byte[] Csv(FinanceTable table)
    {
        // a cell that starts with = + - @ would run as a formula in Excel; a leading quote keeps it text
        static string Cell(string text)
        {
            if (text.Length > 0 && text[0] is '=' or '+' or '@' || text.StartsWith('-') && !decimal.TryParse(text, out _))
                text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        var lines = new List<string> { string.Join(',', table.Columns.Select(Cell)) };
        lines.AddRange(table.Rows.Select(row => string.Join(',', row.Cells.Select(c => Cell(c is decimal d ? d.ToString("0.##") : Text(c))))));
        return new System.Text.UTF8Encoding(true).GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(string.Join("\r\n", lines))).ToArray();
    }

    private async Task<IActionResult> Report(FinanceReportType type, FinanceFilterViewModel filter) =>
        View("Report", await reportService.GetAsync(type, filter, HttpContext.RequestAborted));

    private IActionResult Detail(TalkifySite.Domain.Shared.Result<FinanceDetailViewModel> result)
    {
        if (result.IsSuccess)
            return View("Detail", result.Value);

        ShowToasterErrorMessage(result.Message);
        return RedirectToAction(nameof(Index));
    }
}
