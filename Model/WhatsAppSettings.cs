using System.Collections.Generic;

namespace CME.Model
{
    public class WhatsAppSettings
    {
        public List<string> AdminMobileNumbers { get; set; }

        public WhatsAppSettings()
        {
            AdminMobileNumbers = new List<string>();
        }
    }
}
