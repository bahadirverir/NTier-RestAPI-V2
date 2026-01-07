using Services.EmailService;

namespace WebApi.EmailTemplates
{
    public class EmailTemplateService : IEmailTemplateService
    {
        private readonly IWebHostEnvironment _env;

        public EmailTemplateService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> RenderTemplateAsync(
            string templateName,
            Dictionary<string, string> parameters)
        {
            var templatePath = Path.Combine(
                _env.ContentRootPath,
                "EmailTemplates",
                templateName);

            if (!File.Exists(templatePath))
                throw new FileNotFoundException($"Email template not found: {templateName}");

            var html = await File.ReadAllTextAsync(templatePath);

            foreach (var param in parameters)
            {
                html = html.Replace($"{{{{{param.Key}}}}}", param.Value);
            }

            return html;
        }
    }
}
