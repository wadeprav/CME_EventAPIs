using System.Collections.Generic;
using System.IO;

namespace CME.Utilities
{
    public static class WhatsAppTemplateHelper
    {
        public static string LoadTemplate(string templatePath, Dictionary<string, string> placeholders)
        {
            if (!File.Exists(templatePath))
                throw new FileNotFoundException("WhatsApp template not found.", templatePath);

            var content = File.ReadAllText(templatePath);

            foreach (var item in placeholders)
            {
                content = content.Replace("{{" + item.Key + "}}", item.Value ?? string.Empty);
            }

            return content;
        }
    }
}
