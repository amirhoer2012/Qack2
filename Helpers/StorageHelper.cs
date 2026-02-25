using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

using Qack2.Constants;
using Qack2.Managers;

namespace Qack2.Helpers
{
    internal class StorageHelper
    {
        public static void Activate()
        {
            var currentExecutionPath = AppContext.BaseDirectory;

            var applicationFullName = AppDomain.CurrentDomain.FriendlyName;
            var applicationName = applicationFullName.Split('.')[0];
            var applicationConfigName = applicationFullName + ".config";

            var ApplicationPath = Path.Combine(currentExecutionPath, applicationFullName);
            var ApplicationConfigPath = Path.Combine(currentExecutionPath, applicationConfigName);

            var appDomainPath = AddressManager.Instance.GetOrCreateDirectory(DirectoriesEnum.Application);

            var appDomainAppPath = Path.Combine(appDomainPath, applicationFullName);
            var appDomainAppConfigPath = Path.Combine(appDomainPath, applicationConfigName);


            File.Copy(ApplicationPath, appDomainAppPath, true);
            File.Copy(ApplicationConfigPath, appDomainAppConfigPath, true);

            var registry = new RegistryTree(applicationName);
            registry.Command = $"powershell -Command \"Start-Process '{appDomainAppPath}' -Verb RunAs\"";
            WindowsRegistryHelper.CreateDirectoryRegistryTree(registry);
        }

        public static void Deactivate()
        {
            var applicationFullName = AppDomain.CurrentDomain.FriendlyName;
            var applicationName = applicationFullName.Split('.')[0];

            WindowsRegistryHelper.DeleteDirectoryRegistryTree(applicationName);
        }
    }

    [Serializable]
    public class RegistryTree
    {
        public RegistryTree(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Registry name is invalid.");

            this.Name = name;
            SubMenus = new List<RegistryTree>();
        }

        public string Path { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Command { get; set; }

        [XmlElement("SubMenu")]
        public List<RegistryTree> SubMenus { get; set; }
    }

}
