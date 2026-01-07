using Services.EmailService;
using WebApi.EmailTemplates;

namespace WebApi.ServiceExtensions
{ 
    public static class EmailServiceExtension
    {
        public static IServiceCollection ConfigureEmailService(this IServiceCollection services, 
            IConfiguration configuration)
        {
            var emailConfig = configuration
                .GetSection("EmailConfiguration")
                .Get<EmailConfiguration>()!;

            services.AddSingleton(emailConfig);

            services.AddScoped<IEmailSender, EmailSender>();
            services.AddScoped<IEmailTemplateService, EmailTemplateService>();
            
            return services;
        }
    }
}