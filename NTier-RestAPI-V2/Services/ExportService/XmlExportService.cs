using System.Dynamic;
using System.Text;
using System.Xml.Linq;

namespace Services.ExportService
{
    public class XmlExportService : IXmlExportService
    {
        public async Task<byte[]> ExportXmlAsync(IEnumerable<ExpandoObject> data, string rootName, CancellationToken cancellationToken = default)
        {
            return await Task.Run(() =>
            {
                // Root eleman ismini dışarıdan alıyoruz (Örn: "Departments")
                var root = new XElement(rootName);
                
                foreach (var item in data)
                {
                    // Her bir satır için tekil isim (Örn: "Department")
                    // Basitlik için rootName'in sonundaki 's' harfini siliyoruz veya sabit "Item" diyoruz.
                    var childName = rootName.EndsWith("s") ? rootName[..^1] : "Item"; 
                    var element = new XElement(childName);

                    var dict = (IDictionary<string, object>)item;
                    foreach (var key in dict.Keys)
                    {
                        var val = dict[key];
                        var s = val == null ? string.Empty : ConvertToString(val);
                        element.Add(new XElement(key, s));
                    }
                    root.Add(element);
                }

                var doc = new XDocument(root);
                return Encoding.UTF8.GetBytes(doc.ToString());
            }, cancellationToken);
        }

        private static string ConvertToString(object val)
        {
            if (val is DateTime dt) return dt.ToString("o");
            if (val is bool b) return b ? "true" : "false";
            return val.ToString();
        }
    }
}