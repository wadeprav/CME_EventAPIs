using CME.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace CME.Utilities
{
    public class WhatsAppNotificationService : IWhatsAppNotificationService
    {
        private readonly string _from;

        public WhatsAppNotificationService(IConfiguration config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            var accountSid = config["Twilio:AccountSid"];
            var authToken = config["Twilio:AuthToken"];
            _from = config["Twilio:WhatsAppFrom"];

            if (string.IsNullOrWhiteSpace(accountSid) ||
                string.IsNullOrWhiteSpace(authToken) ||
                string.IsNullOrWhiteSpace(_from))
            {
                throw new Exception(
                    "Twilio configuration missing | AccountSid, AuthToken, WhatsAppFrom are required."
                );
            }

            TwilioClient.Init(accountSid, authToken);
        }

        public async Task<string> SendMessageAsync(string mobileNumber, string message)
        {
            if (string.IsNullOrWhiteSpace(mobileNumber) || !mobileNumber.StartsWith("+"))
                throw new Exception("Invalid mobile number.");

            var response = await MessageResource.CreateAsync(
                from: new PhoneNumber(_from),
                to: new PhoneNumber("whatsapp:" + mobileNumber),
                body: message
            );

            if (response.ErrorCode != null)
                throw new Exception("Twilio Error: " + response.ErrorMessage);

            return response.Sid;
        }


    }
}
