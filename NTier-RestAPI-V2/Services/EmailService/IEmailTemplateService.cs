using System;

namespace Services.EmailService
{ 
    public interface IEmailTemplateService
    {
        Task<string> RenderTemplateAsync(string templateName, Dictionary<string, string> parameters);
    }
}