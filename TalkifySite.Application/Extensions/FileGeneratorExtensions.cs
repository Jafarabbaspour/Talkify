using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using TalkifySite.Application.Statics;
using CsvHelper;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;

namespace TalkifySite.Application.Extensions;

public static class FileGeneratorExtensions
{
    public static byte[] GenerateExcel<T>(this IEnumerable<T> data)
    {
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Sheet1");

        // Get the properties of the generic type
        var properties = typeof(T).GetProperties();

        // Add headers to the worksheet using display name
        for (int i = 0; i < properties.Length; i++)
        {
            string header = GetPropertyName(properties[i]);
            worksheet.Cells[1, i + 1].Value = header;
        }

        // Add data rows to the worksheet
        int rowIndex = 2;
        foreach (var item in data)
        {
            for (int i = 0; i < properties.Length; i++)
            {
                worksheet.Cells[rowIndex, i + 1].Value = properties[i].GetValue(item);
            }
            rowIndex++;
        }

        worksheet.Cells.AutoFitColumns();
        worksheet.View.RightToLeft = true;

        return package.GetAsByteArray();
    }


    public static byte[] GeneratePdf<T>(this IEnumerable<T> data, string? fontPath = null)
    {
        fontPath ??= Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FileGeneratorStatics.PdfFont);

        using MemoryStream memoryStream = new MemoryStream();
        // Create a new PDF document
        Document document = new Document();
        var properties = typeof(T).GetProperties();

        // Create a new PDF writer
        PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
        float docWidth = 0;

        for (int i = 0; i <= properties.Length; i++)
        {
            docWidth += 100f;
        }

        if (docWidth < 14400 && docWidth > 595)
        {
            document.SetPageSize(new Rectangle(docWidth, 842));
        }

        if (docWidth >= 14400)
        {
            document.SetPageSize(new Rectangle(14400, 842));
        }

        document.Open();

        BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
        Font font = new Font(baseFont);

        PdfPTable table = new PdfPTable(typeof(T).GetProperties().Length);
        table.WidthPercentage = 100;
        table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;


        // Set table headers
        foreach (var property in properties)
        {
            string headerText = GetPropertyName(property);
            PdfPCell headerCell = new PdfPCell();
            Phrase phrase = new Phrase(headerText, font);
            phrase.Leading = 20f;
            headerCell.AddElement(phrase);
            headerCell.Padding = 5;
            headerCell.PaddingBottom = 20;
            table.AddCell(headerCell);
        }


        // set table rows
        foreach (var item in data)
        {
            foreach (var property in properties)
            {
                var cellValue = property.GetValue(item)?.ToString() ?? "";
                PdfPCell dataCell = new PdfPCell();

                Phrase phrase = new Phrase(cellValue, font);
                phrase.Leading = 20f;

                dataCell.AddElement(phrase);
                dataCell.Padding = 5;
                dataCell.PaddingBottom = 20;

                table.AddCell(dataCell);
            }
        }

        // Add the table to the document
        document.Add(table);

        document.Close();

        // Return the generated PDF file as a byte array
        return memoryStream.ToArray();
    }

    /// <summary>Excel for a table whose columns are only known at run time; numbers stay numbers</summary>
    public static byte[] GenerateExcel(IReadOnlyList<string> headers, IEnumerable<object?[]> rows)
    {
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Sheet1");

        for (var column = 0; column < headers.Count; column++)
            worksheet.Cells[1, column + 1].Value = headers[column];

        var rowIndex = 2;
        foreach (var row in rows)
        {
            for (var column = 0; column < row.Length; column++)
            {
                worksheet.Cells[rowIndex, column + 1].Value = row[column];
                if (row[column] is decimal)
                    worksheet.Cells[rowIndex, column + 1].Style.Numberformat.Format = "#,##0";
            }

            rowIndex++;
        }

        worksheet.Cells[1, 1, 1, headers.Count].Style.Font.Bold = true;
        worksheet.Cells.AutoFitColumns();
        worksheet.View.RightToLeft = true;

        return package.GetAsByteArray();
    }

    /// <summary>right-to-left PDF for a table whose columns are only known at run time</summary>
    public static byte[] GeneratePdf(string title, IReadOnlyList<string> headers, IEnumerable<string[]> rows,
        string fontPath)
    {
        using var stream = new MemoryStream();
        var document = new Document(PageSize.A4.Rotate(), 20, 20, 20, 20);
        PdfWriter.GetInstance(document, stream);
        document.Open();

        var baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
        var font = new Font(baseFont, 8);

        var table = new PdfPTable(headers.Count)
        {
            WidthPercentage = 100,
            RunDirection = PdfWriter.RUN_DIRECTION_RTL,
            HeaderRows = 2
        };

        // Persian text is only shaped inside a right-to-left cell
        PdfPCell Cell(string text) => new(new Phrase(text, font))
        {
            RunDirection = PdfWriter.RUN_DIRECTION_RTL,
            Padding = 4
        };

        var heading = Cell(title);
        heading.Colspan = headers.Count;
        table.AddCell(heading);

        foreach (var header in headers)
        {
            var cell = Cell(header);
            cell.BackgroundColor = new BaseColor(230, 230, 230);
            table.AddCell(cell);
        }

        foreach (var row in rows)
        foreach (var value in row)
            table.AddCell(Cell(value));

        document.Add(table);
        document.Close();

        return stream.ToArray();
    }

    public static byte[] GenerateCsv<T>(this IEnumerable<T> data)
    {
        using MemoryStream memoryStream = new();
        using var writer = new StreamWriter(memoryStream);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
        var properties = typeof(T).GetProperties();
        foreach (var propertyInfo in properties)
        {
            csv.WriteField(GetPropertyName(propertyInfo));
        }
        csv.NextRecord();
        
        foreach (T item in data)
        {
            foreach (var property in typeof(T).GetProperties())
            {
                csv.WriteField(property.GetValue(item)?.ToString()?.Replace("," , "-"));
            }
            csv.NextRecord();
        }
        
        writer.Flush();
        return memoryStream.ToArray();
    }
    
    private static string GetPropertyName(PropertyInfo property)
    {
        var displayNameAttribute = property.GetCustomAttribute<DisplayNameAttribute>();
        var displayAttribute = property.GetCustomAttribute<DisplayAttribute>();
        return displayNameAttribute?.DisplayName ?? displayAttribute?.GetName() ?? property.Name;
    }
}