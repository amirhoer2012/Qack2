using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Qack2.Components;
using Qack2.Components.Contracts;

namespace Qack2.Helpers
{
    internal class TabControlHelper
    {
        public static TabPage MakeTabPage(BaseUserControl userControl)
        {
            TabPage mainTab = new TabPage(userControl.Text);
            mainTab.Enter += MainTab_Enter;

            userControl.Dock = DockStyle.Fill;
            userControl.Size = mainTab.Size;
            mainTab.Controls.Add(userControl);
            return mainTab;
        }

        private static void MainTab_Enter(object sender, EventArgs e)
        {
            var tabPage = sender as TabPage;
            foreach (var item in tabPage.Controls)
            {
                (item as IHasStartFunction)?.OnStart();
            }
        }
    }
}
