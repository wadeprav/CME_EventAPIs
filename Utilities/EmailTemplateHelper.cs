using System.Collections.Generic;
using System.IO;

namespace CME.Utilities
{
    public static class EmailTemplateHelper
    {
        public static string LoadTemplate(
            string templatePath,
            Dictionary<string, string> values)
        {
            var html = File.ReadAllText(templatePath);

            foreach (var item in values)
            {
                html = html.Replace($"{{{{{item.Key}}}}}", item.Value ?? string.Empty);
            }

            return html;
        }
    }
}
