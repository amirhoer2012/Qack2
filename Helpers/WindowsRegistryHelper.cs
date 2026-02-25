using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Win32;

namespace Qack2.Helpers
{
    internal class WindowsRegistryHelper
    {
        public static void CreateDirectoryRegistryTree(RegistryTree registry)
        {
            using (var directoryKey = Registry.ClassesRoot.OpenSubKey("Directory"))
            using (var backgroundKey = directoryKey?.OpenSubKey("Background"))
            using (var shellKey = backgroundKey?.OpenSubKey("shell", writable: true))
            {
                if (shellKey == null)
                {
                    throw new InvalidOperationException("Required registry path not found: ClassesRoot\\Directory\\Background\\shell");
                }
                AssignRegistry(shellKey, registry, "Directory");
            }
        }

        public static void DeleteDirectoryRegistryTree(string registry)
        {
            using (var hklr = Registry.ClassesRoot)
            {
                using (var directoryKey = Registry.ClassesRoot.OpenSubKey("Directory"))
                using (var backgroundKey = directoryKey?.OpenSubKey("Background"))
                using (var shellKey = backgroundKey?.OpenSubKey("shell", true))
                using (var contextMenu = backgroundKey?.OpenSubKey("ContextMenus", true))
                {
                    RemoveRegistryFrom(shellKey, registry);
                    RemoveRegistryFrom(contextMenu, registry);
                }
            }
        }

        private static void RemoveRegistryFrom(RegistryKey shellKey, string registryName)
        {
            using (var node = shellKey.OpenSubKey(registryName, writable: true))
            {
                if (node != null)
                {
                    shellKey.DeleteSubKeyTree(registryName);
                }
            }
        }

        private static void AssignRegistry(RegistryKey rootRegistry, RegistryTree addedRegistry, string contextType)
        {


            using (var addedRegistryKey = rootRegistry.CreateSubKey(addedRegistry.Name))
            {
                if (!string.IsNullOrWhiteSpace(addedRegistry.Icon))
                {
                    addedRegistryKey.SetValue("Icon", addedRegistry.Icon);
                }

                if (!string.IsNullOrWhiteSpace(addedRegistry.Icon))
                {
                    addedRegistryKey.SetValue("Icon", addedRegistry.Icon);
                }

                if (addedRegistry.SubMenus.Any())//if any sub node
                {
                    var contextMenuRegistry = Registry.ClassesRoot.OpenSubKey(contextType).OpenSubKey("Background", true)
                        .CreateSubKey("ContextMenus").CreateSubKey(addedRegistry.Name);

                    var startIndex = contextMenuRegistry.Name.IndexOf(contextType);

                    var directoryContextPath = contextMenuRegistry.Name.Substring(startIndex, contextMenuRegistry.Name.Length - startIndex);

                    addedRegistryKey.SetValue("ExtendedSubCommandsKey", directoryContextPath);

                    if (contextMenuRegistry.OpenSubKey("shell") != null)
                    {
                        contextMenuRegistry.DeleteSubKeyTree("shell");
                    }

                    var contextShell = contextMenuRegistry.CreateSubKey("shell");


                    foreach (var subMenu in addedRegistry.SubMenus)
                    {
                        AssignRegistry(contextShell, subMenu, contextType);
                    }
                }
                if (!string.IsNullOrWhiteSpace(addedRegistry.Command))//else has command
                {
                    var commandRegistryKey = addedRegistryKey.CreateSubKey("command");
                    commandRegistryKey.SetValue("", addedRegistry.Command);
                }
            }
        }
    }
}
