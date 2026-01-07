using MimeKit;
using Microsoft.AspNetCore.Http;

namespace Services.EmailService
{ 
    public class Message
    {
        public List<MailboxAddress> To { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public IFormFileCollection Attachments { get; set; }

        public Message(IEnumerable<string> to, string subject, string content, IFormFileCollection attachments )
        {
            To = new List<MailboxAddress>();
            
            To.AddRange(to.Select(address => new MailboxAddress(address, address)));
            Subject = subject;
            Content = content;
            Attachments = attachments;
        }
    }
}
