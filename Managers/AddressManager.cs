using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;

using Qack2.Constants;

namespace Qack2.Managers
{
    public class AddressManager
    {
        internal List<string> cmsFiles { get; private set; }

        public AddressManager()
        {
            var section = ConfigurationManager.GetSection("CmsFilesSection") as CmsFilesSection;
            cmsFiles = section.Files
                .Cast<CmsFileElement>()
                .Select(f => f.Value)
                .ToList();
        }

        private static AddressManager instance;
        public static AddressManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new AddressManager();
                return instance;
            }
        }

        public const string CommonConfigFileName = "Common.config";
        public const string OutputName = "Output";
        public const string BinName = "bin";

        #region AppData

        private string appDataDirectory =
          Path.Combine(
              Environment.GetFolderPath(
                  Environment.SpecialFolder.ApplicationData),
                  AppDomain.CurrentDomain.FriendlyName.Split('.')[0]);

        public string AppDataDirectory => appDataDirectory;

        public string GetOrCreateAppDataDirectory()
        {
            if (!Directory.Exists(AppDataDirectory))
                Directory.CreateDirectory(AppDataDirectory);
            return AppDataDirectory;
        }

        #endregion

        public IEnumerable<string> CmsFiles => cmsFiles;
       
        public string GetOrCreateDirectory(DirectoriesEnum directoryType)
        {
            var path = Path.Combine(appDataDirectory, directoryType.ToString());

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            return path;
        }

        public void ClearDirectory(DirectoriesEnum directoryType)
        {
            var path = Path.Combine(appDataDirectory, directoryType.ToString());

            if (Directory.Exists(path))
                Directory.Delete(path, true);
        }
    }
}
