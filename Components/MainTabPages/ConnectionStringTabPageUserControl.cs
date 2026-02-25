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
    public partial class ConnectionStringTabPageUserControl : BaseBranchContainerTabPageUserControl
    {
        public ConnectionStringTabPageUserControl()
        {
            this.Text = "Connection String";
            InitializeComponent();
        }

        public override void SetActiveBranch(ICompositeRegistryNode compositeRegistryNode)
        {
            base.SetActiveBranch(compositeRegistryNode);

            ReadAllConfigs();
        }

        protected override void Execute()
        {
            if (string.IsNullOrWhiteSpace(txtCatalogName.Text) ||
                string.IsNullOrWhiteSpace(txtServerName.Text) ||
                string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
                return;
            CommonConfigManager.Instance.SaveConfigs();
        }

        protected override void CancelOrReset()
        {
            base.CancelOrReset();
            ReadAllConfigs();
        }

        private void ReadAllConfigs()
        {
            var commonConfigFile = Path.Combine(base.currentRegistryNode.ExecutionPath, AddressManager.CommonConfigFileName);
            if (File.Exists(commonConfigFile))
            {
                CommonConfigManager.Instance.ReadAllConfigs(commonConfigFile);
                var connectionString = CommonConfigManager.Instance.ConnectionString;
                txtCatalogName.Text = connectionString?.InitialCatalog;
                txtServerName.Text = connectionString?.DataSource;
                txtUserName.Text = connectionString?.UserID;
                txtPassword.Text = connectionString?.Password;
            }
            else
            {
                txtCatalogName.Text = string.Empty;
                txtServerName.Text = string.Empty;
                txtUserName.Text = string.Empty;
                txtPassword.Text = string.Empty;
            }
        }
    }
}
