using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TalkifySite.Domain.ViewModels.Setting;

namespace TalkifySite.Application.Extensions;

public sealed record InvoiceSeller(string Name, string? Phone, TaxDetailsViewModel Details, byte[]? Signature);

public sealed record InvoiceBuyer(string Name, string? Phone, TaxDetailsViewModel Details);

/// <summary>Amounts are in tomans, as stored; the invoice prints rials. Only a signed paper shows the seller's signature.</summary>
public sealed record InvoiceDocument(string Title, string? Number, DateTime Date, string Item, decimal Price,
    decimal Discount, decimal Tax, bool Signed = false, string NumberLabel = "شماره فاکتور");

/// <summary>One sales invoice layout for the pre-invoice, the payment receipt and the official invoice.</summary>
public static class InvoicePdf
{
    private const string Font = "IRANYekan";
    private const string Shade = "#EFEFEF";

    /// <summary>Once at startup: the invoice is set in the site's own font.</summary>
    public static void Configure(string webRootPath)
    {
        // free below 1M USD yearly revenue: https://www.questpdf.com/license
        QuestPDF.Settings.License = LicenseType.Community;
        foreach (var file in new[] { "IRANYekanRegular.ttf", "IRANYekanExtraBold.ttf" })
            FontManager.RegisterFontFromFile(Path.Combine(webRootPath, "talkify", "fonts", file));
    }

    public static byte[] Build(InvoiceDocument invoice, InvoiceSeller seller, InvoiceBuyer buyer) =>
        Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A4.Landscape());
            page.Margin(20);
            page.ContentFromRightToLeft();
            page.DefaultTextStyle(x => x.FontFamily(Font).FontSize(9));
            page.Content().Column(column =>
            {
                column.Item().AlignCenter().Text(seller.Name).ExtraBold().FontSize(16);
                column.Item().PaddingBottom(8).AlignCenter().Text(invoice.Title).ExtraBold().FontSize(13);

                column.Item().Element(x => Party(x, "فروشنده", Fields("فروشنده", seller.Name, seller.Phone, seller.Details,
                        ("شماره مالیاتی", seller.Details.TaxNumber)),
                    invoice.Number is null
                        ? [("تاریخ", Digits(invoice.Date.ToShamsi()))]
                        : [(invoice.NumberLabel, invoice.Number), ("تاریخ", Digits(invoice.Date.ToShamsi()))]));

                column.Item().PaddingTop(4).Element(x => Party(x, "خریدار",
                    Fields("خریدار", buyer.Name, buyer.Phone, buyer.Details, ("", null)),
                    [("شماره مالیاتی", buyer.Details.TaxNumber)]));

                column.Item().PaddingTop(4).Element(x => Lines(x, invoice, seller.Signature));
            });
        })).GeneratePdf();

    /// <summary>Two rows of four: name and codes first, then the address line.</summary>
    private static (string Label, string? Value)[] Fields(string role, string name, string? phone, TaxDetailsViewModel details,
        (string Label, string? Value) sixth) =>
    [
        (role, name), ("شناسه ملی", details.NationalId), ("کد اقتصادی", details.EconomicCode),
        ("شماره ثبت", details.RegistrationNumber), ("نشانی", details.Address), sixth,
        ("کد پستی", details.PostalCode), ("شماره تماس", phone is null ? null : Digits(phone))
    ];

    /// <summary>Right to left: the side label, the party's details in two rows of four, then the number box.</summary>
    private static void Party(IContainer container, string label, (string Label, string? Value)[] fields,
        (string Label, string? Value)[] side) =>
        container.MinHeight(58).Row(row =>
        {
            row.ConstantItem(28).Border(0.8f).Background(Shade).AlignCenter().AlignMiddle().RotateLeft().Text(label).ExtraBold();
            row.ConstantItem(3);
            row.RelativeItem().Border(0.8f).Padding(6).Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.RelativeColumn(2);
                    for (var i = 0; i < 3; i++) c.RelativeColumn();
                });
                foreach (var (name, value) in fields)
                    table.Cell().PaddingVertical(3).Text(name.Length == 0 ? "" : $"{name}: {Or(value)}");
            });
            row.ConstantItem(3);
            row.ConstantItem(190).Border(0.8f).Padding(6).Column(column =>
            {
                foreach (var (name, value) in side)
                    column.Item().PaddingVertical(3).Row(line =>
                    {
                        line.RelativeItem().Text($"{name}:");
                        // left to right, or a code like 7W8GB comes out reordered
                        line.RelativeItem().ContentFromLeftToRight().AlignLeft().Text(Or(value));
                    });
            });
        });

    private static void Lines(IContainer container, InvoiceDocument invoice, byte[]? signature) =>
        container.Table(table =>
        {
            var net = invoice.Price - invoice.Discount;
            var total = net + invoice.Tax;

            table.ColumnsDefinition(c =>
            {
                c.ConstantColumn(28);
                c.RelativeColumn(3);
                c.ConstantColumn(45);
                c.ConstantColumn(55);
                for (var i = 0; i < 5; i++) c.RelativeColumn(1.3f);
            });

            foreach (var header in new[] { "#", "شرح", "تعداد", "واحد", "مبلغ واحد (ریال)", "مبلغ (ریال)", "تخفیف (ریال)", "مالیات (ریال)", "مبلغ کل (ریال)" })
                table.Cell().Element(x => Cell(x, shaded: true)).Text(header);

            foreach (var value in new[]
                     {
                         Digits("1"), invoice.Item, Digits("1"), "اشتراک", Rial(invoice.Price), Rial(invoice.Price),
                         Rial(invoice.Discount), Rial(invoice.Tax), Rial(total)
                     })
                table.Cell().Element(x => Cell(x)).Text(value);

            table.Cell().ColumnSpan(5).Element(x => Cell(x)).Text("جمع کل").ExtraBold();
            foreach (var value in new[] { Rial(invoice.Price), Rial(invoice.Discount), Rial(invoice.Tax), Rial(total) })
                table.Cell().Element(x => Cell(x)).Text(value);

            table.Cell().ColumnSpan(5).Element(x => Cell(x, shaded: true)).Text("");
            table.Cell().ColumnSpan(3).Element(x => Cell(x, shaded: true)).Text("جمع کل پس از کسر تخفیف با احتساب مالیات و عوارض (ریال):").FontSize(7.5f);
            table.Cell().Element(x => Cell(x, shaded: true)).Text(Rial(total)).ExtraBold();

            table.Cell().ColumnSpan(5).Border(0.8f).Height(85).Padding(5).Text("توضیحات:");
            table.Cell().ColumnSpan(4).Border(0.8f).Height(85).Padding(5).Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("مهر و امضای فروشنده:");
                    // only the official invoice carries one
                    if (invoice.Signed && signature is not null)
                        column.Item().PaddingTop(3).Height(55).AlignCenter().Image(signature).FitArea();
                });
                row.RelativeItem().Text("مهر و امضای خریدار:");
            });
        });

    private static IContainer Cell(IContainer container, bool shaded = false) =>
        container.Border(0.8f).Background(shaded ? Shade : "#FFFFFF").PaddingVertical(5).PaddingHorizontal(4).AlignCenter().AlignMiddle();

    private static string Or(string? value) => string.IsNullOrWhiteSpace(value) ? "-" : value;

    private static string Rial(decimal tomans) => Digits(tomans.ConvertToRial().ToString("#,0", System.Globalization.CultureInfo.InvariantCulture));

    private static string Digits(string value) => string.Concat(value.Select(c => c is >= '0' and <= '9' ? (char)('۰' + (c - '0')) : c));
}
