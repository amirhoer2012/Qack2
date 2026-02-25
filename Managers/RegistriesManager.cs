using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using Qack2.CompositeRegistries;
using Qack2.Constants;
using Qack2.Helpers;

namespace Qack2.Managers
{
    internal class RegistriesManager
    {
        private string RegistryExt = ".qack";

        public RegistriesManager()
        {
            cachedRegistries = new Dictionary<string, ICompositeRegistryNode>();
        }

        Dictionary<string, ICompositeRegistryNode> cachedRegistries;

        private static RegistriesManager instance;
        public static RegistriesManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new RegistriesManager();
                return instance;
            }
        }

        public void SaveCompositeRegistryNodes(IEnumerable<ICompositeRegistryNode> nodes)
        {
            foreach (var reg in nodes)
            {
                SaveCompositeIntoFile(reg);
            }
            cachedRegistries = nodes.ToDictionary(c => c.KeyName, c => c);
        }

        private void SaveCompositeIntoFile(
           ICompositeRegistryNode compositeRegistry,
           Type limitationType = null)
        {
            var registryDirectory = AddressManager.Instance.GetOrCreateDirectory(DirectoriesEnum.Registries);
            var compositePath = Path.Combine(registryDirectory, GetRegistryExt(compositeRegistry.KeyName));
            var serializeDirectories =
                   CompositeRegistrySerializer.Serialize(compositeRegistry);
            File.WriteAllText(compositePath, serializeDirectories);
        }

        public void ClearRegistries()
        {
            AddressManager.Instance.ClearDirectory(DirectoriesEnum.Registries);
            cachedRegistries = new Dictionary<string, ICompositeRegistryNode>();
        }

        private string GetRegistryExt(string regName)
        {
            return regName + RegistryExt;
        }

        public void ClearCache()
        {
            cachedRegistries = new Dictionary<string, ICompositeRegistryNode>();
        }

        public IEnumerable<ICompositeRegistryNode> TryLoadCachedDirectories()
        {
            if (cachedRegistries != null && cachedRegistries.Any())
                return cachedRegistries.Values;
            else
                return LoadDirectories();
        }

        public IEnumerable<ICompositeRegistryNode> LoadDirectories()
        {
            var registryDirectory = AddressManager.Instance.GetOrCreateDirectory(DirectoriesEnum.Registries);
            var directoryInfo = new DirectoryInfo(registryDirectory);
            var registryFiles = directoryInfo.GetFiles($"*{RegistryExt}");

            var result = new List<ICompositeRegistryNode>();

            foreach (var file in registryFiles)
            {
                var fileContent = File.ReadAllText(file.FullName);
                var obj = CompositeRegistrySerializer.Deserialize(fileContent);
                if (Directory.Exists(obj.ExecutionPath))
                {
                    result.Add(obj);
                }
            }

            cachedRegistries = result.ToDictionary(c => c.KeyName, c => c);
            return result;
        }

        public void LoadCachedFiles(ICompositeRegistryNode selectedRoot)
        {
            var cmsFiles = AddressManager.Instance.CmsFiles;
            if (selectedRoot.IsLeafNode)
                return;

            foreach (var cmsFile in cmsFiles)
            {
                var cmsFileAddress = Path.Combine(selectedRoot.ExecutionPath, cmsFile);
                var fileInfo = new FileInfo(cmsFileAddress);

                if (fileInfo.Exists)
                {
                    IconManager.Instance.SaveIcon(fileInfo);
                    var fileRegistry = CompositeFileRegistry.Builder.Instance(cmsFileAddress).Build();
                    selectedRoot.TryAddSubItem(fileRegistry);
                }
            }
        }
    }
}

