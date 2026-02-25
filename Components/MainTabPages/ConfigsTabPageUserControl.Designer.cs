namespace Qack2.Components
{
    partial class ConfigsTabPageUserControl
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
            this.dgConfigs = new System.Windows.Forms.DataGridView();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgConfigs)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.dgConfigs);
            this.pnlMain.Controls.SetChildIndex(this.dgConfigs, 0);
            // 
            // dgConfigs
            // 
            this.dgConfigs.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgConfigs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgConfigs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgConfigs.Location = new System.Drawing.Point(0, 41);
            this.dgConfigs.Name = "dgConfigs";
            this.dgConfigs.Size = new System.Drawing.Size(549, 329);
            this.dgConfigs.TabIndex = 2;
            // 
            // ConfigsTabPageUserControl
            // 
            this.Name = "ConfigsTabPageUserControl";
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgConfigs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgConfigs;
    }
}
