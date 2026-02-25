using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Qack2.Components;
using Qack2.Helpers;

namespace Qack2
{
    public partial class BaseForm : Form
    {
        public BaseForm()
        {
            InitializeComponent();
            InitializeTabControls();
        }

        private void InitializeTabControls()
        {
            var mainTabPage = new MainTabControl();
            var registryTabPage = new RegistryManagerTabPageUserControl();
            TabPage mainTab = TabControlHelper.MakeTabPage(mainTabPage);
            TabPage registryManagerTab = TabControlHelper.MakeTabPage(registryTabPage);
            
            this.MainTabControl.TabPages.Add(mainTab);
            this.MainTabControl.TabPages.Add(registryManagerTab);
        }

        private void activateCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StorageHelper.Activate();
        }

        private void deactivateContextMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StorageHelper.Deactivate();

        }
    }
}
