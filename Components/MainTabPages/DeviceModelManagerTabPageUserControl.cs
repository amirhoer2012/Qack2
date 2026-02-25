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
using Qack2.Components.Delegates;
using Qack2.CompositeRegistries;

namespace Qack2.Components
{
    public partial class DeviceModelManagerTabPageUserControl : BaseBranchContainerTabPageUserControl
    {
        public DeviceModelManagerTabPageUserControl()
        {
            this.Text = "Device model manager";
            InitializeComponent();
        }


        private void btnFillOtherDbAddress_Click(object sender, EventArgs e)
        {

        }

        private void chDeviceName_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chDbAddress_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
