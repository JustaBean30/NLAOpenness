using ClosedXML.Excel;
using TiaPortalOpenness.Application.CrossReferences;

namespace TiaPortalOpenness.Infrastructure.CrossReferences;

public sealed class ClosedXmlCrossReferenceExporter : ICrossReferenceExporter
{
    public Task ExportAsync(
        string filePath,
        IReadOnlyCollection<CrossReferenceRow> rows,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(rows);
        cancellationToken.ThrowIfCancellationRequested();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Cross References");

        string[] headers =
        [
            "Source Path", "Source Type", "Reference Object", "Reference Type",
            "Access", "Location", "Device", "Block"
        ];

        for (var column = 0; column < headers.Length; column++)
        {
            worksheet.Cell(1, column + 1).Value = headers[column];
        }

        var rowIndex = 2;
        foreach (var row in rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            worksheet.Cell(rowIndex, 1).Value = row.SourcePath;
            worksheet.Cell(rowIndex, 2).Value = row.SourceType;
            worksheet.Cell(rowIndex, 3).Value = row.ReferenceObject;
            worksheet.Cell(rowIndex, 4).Value = row.ReferenceType;
            worksheet.Cell(rowIndex, 5).Value = row.Access;
            worksheet.Cell(rowIndex, 6).Value = row.Location;
            worksheet.Cell(rowIndex, 7).Value = row.Device ?? string.Empty;
            worksheet.Cell(rowIndex, 8).Value = row.Block ?? string.Empty;
            rowIndex++;
        }

        var tableRange = worksheet.Range(1, 1, Math.Max(1, rowIndex - 1), headers.Length);
        tableRange.CreateTable("CrossReferenceTable");
        worksheet.SheetView.FreezeRows(1);
        worksheet.Columns().AdjustToContents();
        workbook.SaveAs(filePath);

        return Task.CompletedTask;
    }
}
