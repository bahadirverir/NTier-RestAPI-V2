using Services.ExportService;

namespace WebApi.ServiceExtensions
{
    public static class ExportServiceExtensions
    {
        public static IServiceCollection ConfigureExportServices(this IServiceCollection services)
        {
            services.AddScoped<ICsvExportService, CsvExportService>();
            services.AddScoped<IXmlExportService, XmlExportService>();
            return services;
        }
    }
}
