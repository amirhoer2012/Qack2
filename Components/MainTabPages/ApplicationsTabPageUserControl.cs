using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

using Qack2.CompositeRegistries;
using Qack2.Helpers;
using Qack2.Managers;

namespace Qack2.Components
{
    public partial class ApplicationsTabPageUserControl : BaseBranchContainerTabPageUserControl
    {
        Dictionary<string, int> iconDirectory;
        ImageList imageList;

        public ApplicationsTabPageUserControl()
        {
            this.Text = "Application";
            InitializeComponent();
        }

        public override void SetActiveBranch(ICompositeRegistryNode compositeRegistryNode)
        {
            base.SetActiveBranch(compositeRegistryNode);
            lstFiles.Items.Clear();

            RegistriesManager.Instance.LoadCachedFiles(compositeRegistryNode);
            imageList = IconManager.Instance.GetImages(out iconDirectory);
            lstFiles.SmallImageList = imageList;
            lstFiles.LargeImageList = imageList;
            FillApplications(compositeRegistryNode);
        }

        private void FillApplications(ICompositeRegistryNode compositeRegistryNode)
        {
            var listViewItems = new List<ListViewItem>();
            foreach (var subItem in compositeRegistryNode.SubItems)
            {
                if (subItem is CompositeFileRegistry)
                {
                    int iconIndex;
                    iconDirectory.TryGetValue(subItem.Name, out iconIndex);

                    var listViewItem = new ListViewItem()
                    {
                        Text = subItem.Name,
                        Tag = subItem,
                        ImageIndex = iconIndex
                    };
                    listViewItems.Add(listViewItem);
                }
            }
            if (listViewItems.Any())
            {
                lstFiles.Items.AddRange(listViewItems.ToArray());
            }
        }

        private void lstFiles_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                lstFiles.SelectedItems.Clear();
                foreach (ListViewItem item in lstFiles.Items)
                {
                    item.Checked = false;
                }
            }
        }

        private void lstFiles_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ListViewItem item = lstFiles.GetItemAt(e.X, e.Y);

            if (item != null)
            {
                var node = item.Tag as ICompositeRegistryNode;                                 
                CommandProcessorHelper.OpenDirectoryOrFile(new[] { node.ExecutionPath });
                ResetCheckedItems();
            }
        }

        protected override void Execute()
        {
            base.Execute();
            var selectedItems = lstFiles.CheckedItems;
            var executionPaths = new List<string>();
            foreach (ListViewItem item in selectedItems)
            {
                var executionPath = (item.Tag as ICompositeRegistryNode).ExecutionPath;
                executionPaths.Add(executionPath);
            }
            CommandProcessorHelper.OpenDirectoryOrFile(executionPaths);
            ResetCheckedItems();
        }

        private void ResetCheckedItems()
        {
            foreach (ListViewItem item in lstFiles.Items)
            {
                item.Checked = false;
            }
        }
    }
}
