using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Qack2.Components.Contracts;
using Qack2.CompositeRegistries;
using Qack2.Helpers;
using Qack2.Managers;

namespace Qack2.Components
{
    public partial class MainTabControl : BaseUserControl
    {
        public MainTabControl()
        {
            this.Text = "Main";
            InitializeComponent();
            InitializeTabControls();
        }

        private List<IHasBranchFunctions> BranchHolderControls { get; set; }

        private void InitializeTabControls()
        {
            BranchHolderControls = new List<IHasBranchFunctions>();

            var applicationControl = new ApplicationsTabPageUserControl();
            var configControl = new ConfigsTabPageUserControl();
            var connectionStringControl = new ConnectionStringTabPageUserControl();
            var deviceModelManageControl = new DeviceModelManagerTabPageUserControl();

            BranchHolderControls.Add(applicationControl);
            BranchHolderControls.Add(configControl);
            BranchHolderControls.Add(connectionStringControl);
            BranchHolderControls.Add(deviceModelManageControl);

            var applicationTab = TabControlHelper.MakeTabPage(applicationControl);
            var configTabs = TabControlHelper.MakeTabPage(configControl);
            var connectionStringTab = TabControlHelper.MakeTabPage(connectionStringControl);
            var deviceModelManagerTab = TabControlHelper.MakeTabPage(deviceModelManageControl);

            this.MainTab.TabPages.Add(applicationTab);
            this.MainTab.TabPages.Add(configTabs);
            this.MainTab.TabPages.Add(connectionStringTab);
            this.MainTab.TabPages.Add(deviceModelManagerTab);
        }

        public override void OnStart()
        {
            base.OnStart();
            lstDirectory.Nodes.Clear();
            var treeNodes = TreeNodeHelper.MakeTreeNodes();
            if (treeNodes != null && treeNodes.Any())
                lstDirectory.Nodes.AddRange(treeNodes.ToArray());
        }

        private void lstDirectory_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var selectedRegistry = e.Node.Tag as ICompositeRegistryNode;

            foreach (var branchContainerControl in BranchHolderControls)
                branchContainerControl.SetActiveBranch(selectedRegistry);
        }

        private void lstDirectory_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {

        }
    }
}
