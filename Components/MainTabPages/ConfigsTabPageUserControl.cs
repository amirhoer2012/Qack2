using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Qack2.Components.Contracts;
using Qack2.Components.Delegates;
using Qack2.CompositeRegistries;
using Qack2.Helpers;
using Qack2.Managers;

namespace Qack2.Components
{
    public partial class ConfigsTabPageUserControl : BaseBranchContainerTabPageUserControl
    {
        public ConfigsTabPageUserControl()
        {
            this.Text = "Configs";
            InitializeComponent();
        }

        public event OnBranchSelectedEventHandler TabSelected;

        public override void SetActiveBranch(ICompositeRegistryNode compositeRegistryNode)
        {
            base.SetActiveBranch(compositeRegistryNode);
            ReadAllConfigs();
        }

        private void ReadAllConfigs()
        {
            var commonConfigFile = Path.Combine(base.currentRegistryNode.ExecutionPath, AddressManager.CommonConfigFileName);
            if (File.Exists(commonConfigFile))
            {
                CommonConfigManager.Instance.ReadAllConfigs(commonConfigFile);
                dgConfigs.DataSource = null;
                dgConfigs.DataSource = CommonConfigManager.Instance.OtherConfigs;
            }
            else
            {
                dgConfigs.DataSource = null;
            }
        }

        protected override void Execute()
        {
            if (dgConfigs.DataSource == null)
                return;
            CommonConfigManager.Instance.SaveConfigs();
        }

        protected override void CancelOrReset()
        {
            base.CancelOrReset();
            ReadAllConfigs();
        }
    }
}
