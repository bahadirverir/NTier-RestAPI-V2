using System.Dynamic;

namespace Services.ExportService
{
    public interface ICsvExportService
    {
        Task<byte[]> ExportCsvAsync(IEnumerable<ExpandoObject> data, CancellationToken cancellationToken = default);
    }
}