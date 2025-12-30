using System;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace CME.Utilities
{
    public static class EmailSender
    {
        private static IConfiguration _configuration;

        public static void Initialize(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static void SendEmail(string subject, string body)
        {
            string smtpServer = _configuration["EmailSettings:SmtpServer"];
            int smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
            string appPassword = _configuration["EmailSettings:AppPassword"];
            string fromEmail = _configuration["EmailSettings:SenderEmail"];
            string receiverEmails = _configuration["EmailSettings:ReceiverEmail"];

            using var mail = new MailMessage
            {
                From = new MailAddress(fromEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            // ✅ Properly handle multiple recipients
            foreach (var email in receiverEmails.Split(','))
            {
                mail.To.Add(email.Trim());
            }

            using var smtpClient = new SmtpClient
            {
                Host = smtpServer,
                Port = smtpPort,
                EnableSsl = true,                // REQUIRED for Gmail
                UseDefaultCredentials = false,   // REQUIRED
                Credentials = new NetworkCredential(fromEmail, appPassword),
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            try
            {
                smtpClient.Send(mail);
                Console.WriteLine("Email sent successfully!");
            }
            catch (SmtpException ex)
            {
                throw new Exception(
                    $"SMTP Error: {ex.StatusCode} - {ex.Message}", ex);
            }
        }
    }
}
