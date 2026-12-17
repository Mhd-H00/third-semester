using ClosedXML.Excel;
using CoursePlan.Api.Data;
using CoursePlan.Api.Exceptions;
using CoursePlan.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoursePlan.Api.Services;

public class ExcelExportService : IExcelExportService
{
    private readonly CoursePlanDbContext _context;
    private readonly ILogger<ExcelExportService> _logger;

    public ExcelExportService(
        CoursePlanDbContext context,
        ILogger<ExcelExportService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(byte[] Content, string FileName)>
        ExportCourseRegistrationsAsync(
            Guid courseId,
            CancellationToken cancellationToken = default)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .Include(course => course.Owner)
            .SingleOrDefaultAsync(
                course => course.Id == courseId,
                cancellationToken);

        if (course is null)
        {
            throw new NotFoundException("Course not found.");
        }

        var registrations = await _context.Registrations
            .AsNoTracking()
            .Where(registration =>
                registration.CourseId == courseId &&
                registration.CancelledAtUtc == null)
            .OrderBy(registration =>
                registration.Participant.DisplayName)
            .Select(registration => new
            {
                ParticipantName =
                    registration.Participant.DisplayName,
                ParticipantEmail =
                    registration.Participant.Email,
                registration.RegisteredAtUtc,
                registration.RegistrationMethod
            })
            .ToListAsync(cancellationToken);

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Participants");

        worksheet.Style.Font.FontName = "Calibri";
        worksheet.Style.Font.FontSize = 11;

        worksheet.Range("A1:E1").Merge();
        worksheet.Cell("A1").Value = course.Title;

        var titleRange = worksheet.Range("A1:E1");

        titleRange.Style.Font.Bold = true;
        titleRange.Style.Font.FontSize = 18;
        titleRange.Style.Font.FontColor = XLColor.White;
        titleRange.Style.Fill.BackgroundColor =
            XLColor.FromHtml("#217346");

        titleRange.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center;

        worksheet.Row(1).Height = 35;

        worksheet.Cell("A3").Value = "Course code";
        worksheet.Cell("B3").Value = course.CourseCode;

        worksheet.Cell("A4").Value = "Instructor";
        worksheet.Cell("B4").Value = course.Owner.DisplayName;

        worksheet.Cell("A5").Value = "Location";
        worksheet.Cell("B5").Value = course.Location;

        worksheet.Cell("A6").Value = "Starts at (UTC)";
        worksheet.Cell("B6").Value = course.StartsAtUtc;

        worksheet.Cell("A7").Value = "Ends at (UTC)";
        worksheet.Cell("B7").Value = course.EndsAtUtc;

        worksheet.Cell("A8").Value = "Capacity";
        worksheet.Cell("B8").Value = (long)course.Capacity;

        worksheet.Cell("A9").Value = "Registered participants";
        worksheet.Cell("B9").Value = registrations.Count;

        worksheet.Cell("A10").Value = "Available spots";
        worksheet.Cell("B10").Value = Math.Max(
            0L,
            (long)course.Capacity - registrations.Count);

        worksheet.Cell("A11").Value = "Exported at (UTC)";
        worksheet.Cell("B11").Value = DateTime.UtcNow;

        worksheet.Range("A3:A11").Style.Font.Bold = true;

        worksheet.Cell("B6").Style.DateFormat.Format =
            "yyyy-mm-dd hh:mm";

        worksheet.Cell("B7").Style.DateFormat.Format =
            "yyyy-mm-dd hh:mm";

        worksheet.Cell("B11").Style.DateFormat.Format =
            "yyyy-mm-dd hh:mm";

        const int headerRow = 13;

        worksheet.Cell(headerRow, 1).Value = "No.";
        worksheet.Cell(headerRow, 2).Value = "Participant name";
        worksheet.Cell(headerRow, 3).Value = "Email";
        worksheet.Cell(headerRow, 4).Value = "Registered at (UTC)";
        worksheet.Cell(headerRow, 5).Value = "Registration method";

        var headerRange = worksheet.Range(
            headerRow,
            1,
            headerRow,
            5);

        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;

        headerRange.Style.Fill.BackgroundColor =
            XLColor.FromHtml("#217346");

        headerRange.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center;

        worksheet.Row(headerRow).Height = 25;

        var row = headerRow + 1;

        foreach (var registration in registrations)
        {
            cancellationToken.ThrowIfCancellationRequested();

            worksheet.Cell(row, 1).Value = row - headerRow;

            worksheet.Cell(row, 2).Value =
                registration.ParticipantName;

            worksheet.Cell(row, 3).Value =
                registration.ParticipantEmail;

            worksheet.Cell(row, 4).Value =
                registration.RegisteredAtUtc;

            worksheet.Cell(row, 4).Style.DateFormat.Format =
                "yyyy-mm-dd hh:mm";

            worksheet.Cell(row, 5).Value =
                registration.RegistrationMethod.ToString();

            if ((row - headerRow) % 2 == 0)
            {
                worksheet.Range(row, 1, row, 5)
                    .Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#EAF4EC");
            }

            row++;
        }

        if (registrations.Count > 0)
        {
            var participantRange = worksheet.Range(
                headerRow,
                1,
                row - 1,
                5);

            participantRange.SetAutoFilter();
        }
        else
        {
            worksheet.Range(row, 1, row, 5).Merge();

            worksheet.Cell(row, 1).Value =
                "No active participants are registered.";

            worksheet.Cell(row, 1).Style.Font.Italic = true;
        }

        worksheet.SheetView.FreezeRows(headerRow);

        worksheet.Column(1).Width = 27;
        worksheet.Column(2).Width = 35;
        worksheet.Column(3).Width = 40;
        worksheet.Column(4).Width = 25;
        worksheet.Column(5).Width = 25;

        cancellationToken.ThrowIfCancellationRequested();

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        var content = stream.ToArray();

        var fileName = $"{course.CourseCode}_Participants.xlsx";

        _logger.LogInformation(
            "Excel participant list exported for course {CourseId} with {ParticipantCount} active participants.",
            courseId,
            registrations.Count);

        return (content, fileName);
    }
}