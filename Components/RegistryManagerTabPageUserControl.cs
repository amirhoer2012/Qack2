using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using Qack2.CompositeRegistries;
using Qack2.Helpers;
using Qack2.Managers;

namespace Qack2.Components
{
    public partial class RegistryManagerTabPageUserControl : BaseUserControl
    {
        public RegistryManagerTabPageUserControl()
        {
            base.Text = "Registry Manager";
            InitializeComponent();
            Reset();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var regManager = RegistriesManager.Instance;
            regManager.ClearRegistries();

            var registries = ReadAllCmsDirectories();

            lblProgress.Text = $"Writing backup value.";
            regManager.SaveCompositeRegistryNodes(registries);
            prbMain.Value = 0;
            lblProgress.Text = $"Waiting...";
        }

        private IEnumerable<ICompositeRegistryNode> ReadAllCmsDirectories()
        {
            var compositeRegistries = new List<ICompositeRegistryNode>();
            var rootDirectories = this.txtDirectory.Text.Split(',').Distinct();

            lblProgress.Text = $"Searching for commonConfig files in selected directories...";
            var rootDirectoriesCommonConfigsDict = GetAllCommonConfigFiles(rootDirectories);
            prbMain.Value = 50;

            var threshold = 45 / rootDirectoriesCommonConfigsDict.Count;
            foreach (var rootDirectory in rootDirectories)
            {
                var rootRegBuilder = CompositeDirectoryRegistry.Builder.Instance(rootDirectory);
                rootRegBuilder.ChangeKey(rootDirectory.Replace("\\", "_").Replace(":", ""));
                var currentRootDirectoryFileNames = rootDirectoriesCommonConfigsDict[rootDirectory];

                foreach (var fileName in currentRootDirectoryFileNames)
                {
                    var subRegBuilder = CompositeDirectoryRegistry.Builder.Instance(fileName);
                    rootRegBuilder.AddSubItem(subRegBuilder);
                }
                compositeRegistries.Add(rootRegBuilder.Build());
                prbMain.Value += threshold;
            }

            return compositeRegistries;
        }

        private Dictionary<string, List<string>> GetAllCommonConfigFiles(IEnumerable<string> rootDirectories)
        {
            var result = new Dictionary<string, List<string>>();

            var rootThreshold = 45 / rootDirectories.Count();
            foreach (var rootDirectory in rootDirectories)
            {
                if (!Directory.Exists(rootDirectory))
                    continue;

                List<string> directoryExecutionPaths = new List<string>();

                var foundOutputs = FileSearcher.FindInSubDirectories(rootDirectory, AddressManager.OutputName, SearchType.Directory);

                foreach (var output in foundOutputs)
                {
                    var subThreshold = rootThreshold / foundOutputs?.Count();
                    var foundConfigFilePaths = FileSearcher.FindInSubDirectories(output, AddressManager.CommonConfigFileName, SearchType.File, 1);
                    string foundConfigFilePath = null;

                    if (foundConfigFilePaths.Count == 1)
                    {
                        foundConfigFilePath = foundConfigFilePaths[0];
                    }
                    else
                    {
                        foreach (var commonConfigPath in foundConfigFilePaths)
                        {
                            var directoryName = Path.GetDirectoryName(commonConfigPath);

                            if (directoryName == AddressManager.OutputName ||
                                directoryName == AddressManager.BinName)
                            {
                                foundConfigFilePath = commonConfigPath;
                                break;
                            }
                        }
                    }
                    if (foundConfigFilePath != null && !directoryExecutionPaths.Contains(foundConfigFilePath))
                    {
                        directoryExecutionPaths.Add(Path.GetDirectoryName(foundConfigFilePath));
                    }
                    prbMain.Value += subThreshold ?? 0;
                }
                result.Add(rootDirectory, directoryExecutionPaths);
            }

            return result;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void Reset()
        {
            var developPath = Environment.GetEnvironmentVariable("DevelopPath");
            this.txtDirectory.Text = developPath ?? string.Empty;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowNewFolderButton = false;
            folderBrowserDialog1.ShowDialog();
            var selectedPath = folderBrowserDialog1.SelectedPath;
            if (Directory.Exists(selectedPath))
            {
                var otherDirectories = txtDirectory.Text.Split(',');
                if (!otherDirectories.Any(c => c == selectedPath))
                {
                    txtDirectory.Text = this.txtDirectory.Text + $",{selectedPath}";
                }
            }
        }

        private void btnRemoveRegistries_Click(object sender, EventArgs e)
        {
            prbMain.Value = 50;
            RegistriesManager.Instance.ClearRegistries();
            prbMain.Value = 0;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            RegistriesManager.Instance.ClearCache();
            var registries = RegistriesManager.Instance.TryLoadCachedDirectories();
        }
    }
}
