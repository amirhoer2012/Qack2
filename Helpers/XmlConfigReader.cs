using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Qack2.Helpers
{
    internal class XmlConfigReader
    {
        internal static IEnumerable<ConfigModel> ReadConfig(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
                throw new ArgumentException("Config file not found.", nameof(filePath));

            XDocument doc = XDocument.Load(filePath);

            var result = doc.Descendants("add")
                            .Where(x => x.Attribute("key") != null &&
                                        x.Attribute("value") != null)
                            .Select(x => new ConfigModel(x.Attribute("key")?.Value, x.Attribute("value")?.Value));

            return result;
        }

        internal static void SaveConfig(
        string filePath,
        List<ConfigModel> updatedConfigs)
        {
            XDocument doc = XDocument.Load(filePath);

            var addElements = doc.Descendants("add");

            foreach (var element in addElements)
            {
                var keyAttr = element.Attribute("key");
                var valueAttr = element.Attribute("value");

                if (keyAttr == null || valueAttr == null)
                    continue;

                var updatedItem = updatedConfigs
                    .FirstOrDefault(x => x.Key == keyAttr.Value);

                if (updatedItem != null)
                {
                    valueAttr.Value = updatedItem.Value ?? string.Empty;
                }
            }

            doc.Save(filePath);
        }
    }
}
