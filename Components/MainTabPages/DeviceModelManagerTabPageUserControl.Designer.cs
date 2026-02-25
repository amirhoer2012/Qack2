namespace Qack2.Components
{
    partial class DeviceModelManagerTabPageUserControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAddNewTab = new System.Windows.Forms.Button();
            this.tbMain = new System.Windows.Forms.TabControl();
            this.pnlMain.SuspendLayout();
            this.pnlBtnHolder.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.tbMain);
            this.pnlMain.Controls.SetChildIndex(this.pnlBtnHolder, 0);
            this.pnlMain.Controls.SetChildIndex(this.tbMain, 0);
            // 
            // pnlBtnHolder
            // 
            this.pnlBtnHolder.Controls.Add(this.btnAddNewTab);
            this.pnlBtnHolder.Controls.SetChildIndex(this.btnAddNewTab, 0);
            // 
            // btnAddNewTab
            // 
            this.btnAddNewTab.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnAddNewTab.Location = new System.Drawing.Point(34, 2);
            this.btnAddNewTab.Name = "btnAddNewTab";
            this.btnAddNewTab.Size = new System.Drawing.Size(171, 43);
            this.btnAddNewTab.TabIndex = 2;
            this.btnAddNewTab.Text = "Add Database";
            this.btnAddNewTab.UseVisualStyleBackColor = true;
            // 
            // tbMain
            // 
            this.tbMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbMain.Location = new System.Drawing.Point(0, 41);
            this.tbMain.Name = "tbMain";
            this.tbMain.SelectedIndex = 0;
            this.tbMain.Size = new System.Drawing.Size(549, 329);
            this.tbMain.TabIndex = 2;
            // 
            // DeviceModelManagerTabPageUserControl
            // 
            this.Name = "DeviceModelManagerTabPageUserControl";
            this.pnlMain.ResumeLayout(false);
            this.pnlBtnHolder.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnAddNewTab;
        private System.Windows.Forms.TabControl tbMain;
    }
}
