using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Presentation.Infrastructure;
using Services.EmailService;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestEmailController : ControllerBase
    {
        private readonly IEmailSender _emailSender;
        public TestEmailController(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        [HttpGet("TestMail")]
        public IActionResult TestMail()
        {
            var message = new Message(new string[] {"bhdrverir@gmail.com"}, "Test Mail", "This is the content from our email", null );
            _emailSender.SendEmail(message);

            return Ok("Mail gönderildi!");
        }

        [HttpGet("TestMailAsync")]
        public async Task<IActionResult> TestMailAsync()
        {
            var message = new Message(new string[] {"bhdrverir@gmail.com"}, "Test Mail Async", "This is the content from Async our email", null );
            await _emailSender.SendEmailAsync(message);
            
            return Ok("Mail gönderildi!");
        }

        [SkipJsonValidation]
        [HttpPost("TestMailWithAttachments")]
        public async Task<IActionResult> TestMailWithAttachments([FromForm] IFormFileCollection files)
        {
            var message = new Message(
                new[] { "bhdrverir@gmail.com" },
                "Test Mail With Attachments",
                "This is the content from our email with attachments",
                files
            );

            await _emailSender.SendEmailAsync(message);
            return Ok("Mail gönderildi!");
        }
    }
}