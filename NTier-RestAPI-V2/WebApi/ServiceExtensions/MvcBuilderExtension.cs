using WebApi.CsvFormatter;

namespace WebApi.ServiceExtensions
{
    public static class MvcBuilderExtension
    {
        public static IMvcBuilder AddCsvFormatter(this IMvcBuilder builder)
        {
            builder.AddMvcOptions(options =>
            {
                options.OutputFormatters.Add(new CsvOutputFormatter());
            });
            return builder;
        }
    }
}