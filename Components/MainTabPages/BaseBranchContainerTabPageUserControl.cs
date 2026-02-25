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

namespace Qack2.Components
{
    public partial class BaseBranchContainerTabPageUserControl : BaseUserControl, IHasBranchFunctions
    {
        public BaseBranchContainerTabPageUserControl()
        {
            InitializeComponent();
        }

        protected ICompositeRegistryNode currentRegistryNode;

        public virtual void SetActiveBranch(ICompositeRegistryNode compositeRegistryNode)
        {
            currentRegistryNode = compositeRegistryNode;
            lblSelectedBranch.Text = compositeRegistryNode.DisplayName;
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            InitExecutionProcess();
            Execute();
            AfterExecuteFunctions();
        }

        protected virtual void AfterExecuteFunctions()
        {
            MessageBox.Show("Finished...");
        }

        protected virtual void Execute()
        {
        }

        protected virtual void InitExecutionProcess()
        {
        }

        protected virtual void CancelOrReset()
        {
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            CancelOrReset();
        }
    }
}
