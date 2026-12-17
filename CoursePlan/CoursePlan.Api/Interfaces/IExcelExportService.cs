namespace CoursePlan.Api.Interfaces;

public interface IExcelExportService
{
    Task<(byte[] Content, string FileName)> ExportCourseRegistrationsAsync(
        Guid courseId,
        CancellationToken cancellationToken = default);
}