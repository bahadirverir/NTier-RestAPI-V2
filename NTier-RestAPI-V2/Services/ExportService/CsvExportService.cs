using System.Dynamic;
using System.Text;

namespace Services.ExportService
{
    public class CsvExportService : ICsvExportService
    {
        public async Task<byte[]> ExportCsvAsync(IEnumerable<ExpandoObject> data, CancellationToken cancellationToken = default)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();
                var dataList = data.ToList();

                if (!dataList.Any()) return Array.Empty<byte>();

                // 1. Başlıkları (Header) ilk kayıttan alıyoruz
                // ExpandoObject IDictionary<string, object> olduğu için Keys bize sütun adlarını verir.
                var headers = ((IDictionary<string, object>)dataList[0]).Keys;
                sb.AppendLine(string.Join(",", headers));

                // 2. Satırları dönüyoruz
                foreach (var item in dataList)
                {
                    var dataRow = (IDictionary<string, object>)item;
                    var values = headers.Select(header =>
                    {
                        var val = dataRow.ContainsKey(header) ? dataRow[header] : null;
                        var s = val == null ? string.Empty : ConvertToString(val);
                        return EscapeCsv(s);
                    });

                    sb.AppendLine(string.Join(",", values));
                }

                return Encoding.UTF8.GetBytes(sb.ToString());
            }, cancellationToken);
        }

        private static string ConvertToString(object val)
        {
            if (val is DateTime dt) return dt.ToString("o");
            if (val is bool b) return b ? "true" : "false";
            return val.ToString();
        }

        private static string EscapeCsv(string s)
        {
            if (s.Contains('"') || s.Contains(',') || s.Contains('\n') || s.Contains('\r'))
            {
                s = s.Replace("\"", "\"\"");
                return $"\"{s}\"";
            }
            return s;
        }
    }
}