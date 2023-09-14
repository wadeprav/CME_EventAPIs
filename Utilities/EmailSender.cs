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
            // Read settings from IConfiguration
            string smtpServer = _configuration["EmailSettings:SmtpServer"];
            int smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
            string appPassword = _configuration["EmailSettings:AppPassword"];
            string fromEmail = _configuration["EmailSettings:SenderEmail"];
            string toEmail = _configuration["EmailSettings:ReceiverEmail"];
            //string subject = _configuration["EmailSettings:Subject"];

            MailMessage mail = new MailMessage(fromEmail, toEmail, subject, body);

            SmtpClient smtpClient = new SmtpClient(smtpServer);
            smtpClient.Port = smtpPort;
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = new NetworkCredential(fromEmail, appPassword);
            smtpClient.EnableSsl = true;

            try
            {
                smtpClient.Send(mail);
                Console.WriteLine("Email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
