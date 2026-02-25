using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using Qack2.Constants;

namespace Qack2.Managers
{
    internal class IconManager
    {
        private static IconManager instance;
        public static IconManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new IconManager();
                return instance;
            }
        }

        public void SaveIcon(FileInfo file)
        {
            try
            {
                var iconPath = AddressManager.Instance.GetOrCreateDirectory(DirectoriesEnum.Icons);
                Icon icon = Icon.ExtractAssociatedIcon(file.FullName);
                iconPath = Path.Combine(iconPath, GetIconName(file.Name));

                if (!File.Exists(iconPath))
                {
                    using (Stream wr = new FileStream(iconPath, FileMode.OpenOrCreate))
                    {
                        icon.Save(wr);
                    }
                }
            }
            catch
            {
            }
        }

        public ImageList GetImages(out Dictionary<string, int> iconDict)
        {
            var iconPath = AddressManager.Instance.GetOrCreateDirectory(DirectoriesEnum.Icons);

            var imageList = new ImageList();
            iconDict = new Dictionary<string, int>();

            var iconDir = new DirectoryInfo(iconPath);
            var iconPaths = iconDir.GetFiles("*.icon").Select(c => c.FullName);
            var iconIndex = 0;
            foreach (var path in iconPaths)
            {
                var fileName = new FileInfo(path).Name.Replace(".icon", "");
                var icon = new Icon(path);
                iconDict.Add(fileName, iconIndex++);
                imageList.Images.Add(icon);
            }
            return imageList;
        }

        public string GetIconPath(FileInfo fileInfo)
        {
            return GetIconPath(fileInfo.Name);
        }

        public string GetIconPath(string fileName)
        {
            var iconPath = AddressManager.Instance.GetOrCreateDirectory(DirectoriesEnum.Icons);
            iconPath = Path.Combine(iconPath, GetIconName(fileName));
            if (File.Exists(iconPath))
                return iconPath;
            return null;
        }

        public void ClearIcons()
        {
            AddressManager.Instance.ClearDirectory(DirectoriesEnum.Icons);
        }

        private string GetIconName(string fileName)
        {
            return fileName + ".icon";
        }
    }
}
