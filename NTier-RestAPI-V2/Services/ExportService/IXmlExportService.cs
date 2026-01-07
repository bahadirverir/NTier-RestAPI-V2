using System.Dynamic;

namespace Services.ExportService
{ 
    public interface IXmlExportService
    {
        Task<byte[]> ExportXmlAsync(IEnumerable<ExpandoObject> data, string rootName, CancellationToken cancellationToken = default);
    }
}