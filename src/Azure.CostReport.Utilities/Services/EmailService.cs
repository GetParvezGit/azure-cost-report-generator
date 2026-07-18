using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Azure.CostReport.Utilities.Contracts;
using Azure.CostReport.Utilities.Models;

namespace Azure.CostReport.Utilities.Services
{
    public class EmailService : IEmailService
    {
        private readonly ConfigurationParams _config;
        public EmailService(ConfigurationParams config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string startDate, string endDate, string? fileName, byte[]? fileContents)
        {
            var subject = $"Azure Cost Report Generated | {DateTime.UtcNow:yyyy-MM-dd}";
            var body = $@"Hello Team,<br><br><br>Please find attached the Azure Cost Report for the period from {startDate: yyyy-MM-dd} to {endDate: yyyy-MM-dd}.<br><br><br>Regards,<br>Cost Report Automation";

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_config.FromEmail!),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,

            };

            foreach (var email in _config.ToEmails!.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                mailMessage.To.Add(email.Trim());
            }

            if (!string.IsNullOrWhiteSpace(_config.CcEmails))
            {
                foreach (var email in _config.CcEmails.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    mailMessage.CC.Add(email.Trim());
                }
            }

            using var stream = new MemoryStream(fileContents!);
            using var attachment = new Attachment(stream, fileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

            mailMessage.Attachments.Add(attachment);

            using var smtpClient = new SmtpClient(_config.SmtpHost!, _config.SmtpPort)
            {
                Credentials = new NetworkCredential(_config.SmtpUsername!, _config.SmtpPassword!),
                EnableSsl = _config.EnableSsl
            };

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
