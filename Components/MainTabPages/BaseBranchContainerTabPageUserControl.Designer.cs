namespace Qack2.Components
{
    partial class BaseBranchContainerTabPageUserControl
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
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlInformation = new System.Windows.Forms.Panel();
            this.lblSelectedBranch = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lblTip = new System.Windows.Forms.Label();
            this.pnlBtnHolder = new System.Windows.Forms.Panel();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExecute = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlInformation.SuspendLayout();
            this.pnlBtnHolder.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlInformation);
            this.pnlMain.Controls.Add(this.pnlBtnHolder);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(549, 417);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlInformation
            // 
            this.pnlInformation.Controls.Add(this.lblSelectedBranch);
            this.pnlInformation.Controls.Add(this.lbl1);
            this.pnlInformation.Controls.Add(this.lblTip);
            this.pnlInformation.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInformation.Location = new System.Drawing.Point(0, 0);
            this.pnlInformation.Name = "pnlInformation";
            this.pnlInformation.Size = new System.Drawing.Size(549, 41);
            this.pnlInformation.TabIndex = 1;
            // 
            // lblSelectedBranch
            // 
            this.lblSelectedBranch.AutoSize = true;
            this.lblSelectedBranch.Location = new System.Drawing.Point(109, 4);
            this.lblSelectedBranch.Name = "lblSelectedBranch";
            this.lblSelectedBranch.Size = new System.Drawing.Size(107, 13);
            this.lblSelectedBranch.TabIndex = 2;
            this.lblSelectedBranch.Text = "Branch Number Here";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.Location = new System.Drawing.Point(3, 4);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(109, 13);
            this.lbl1.TabIndex = 1;
            this.lbl1.Text = "Selected Branch :";
            // 
            // lblTip
            // 
            this.lblTip.AutoSize = true;
            this.lblTip.ForeColor = System.Drawing.Color.Coral;
            this.lblTip.Location = new System.Drawing.Point(6, 21);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(0, 13);
            this.lblTip.TabIndex = 0;
            // 
            // pnlBtnHolder
            // 
            this.pnlBtnHolder.Controls.Add(this.btnReset);
            this.pnlBtnHolder.Controls.Add(this.btnExecute);
            this.pnlBtnHolder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBtnHolder.Location = new System.Drawing.Point(0, 370);
            this.pnlBtnHolder.Name = "pnlBtnHolder";
            this.pnlBtnHolder.Size = new System.Drawing.Size(549, 47);
            this.pnlBtnHolder.TabIndex = 0;
            // 
            // btnReset
            // 
            this.btnReset.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnReset.Location = new System.Drawing.Point(207, 0);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(171, 47);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "Cancel \\ Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnExecute
            // 
            this.btnExecute.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnExecute.Location = new System.Drawing.Point(378, 0);
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.Size = new System.Drawing.Size(171, 47);
            this.btnExecute.TabIndex = 0;
            this.btnExecute.Text = "Execute \\ Save";
            this.btnExecute.UseVisualStyleBackColor = true;
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            // 
            // BaseBranchContainerTabPageUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.Controls.Add(this.pnlMain);
            this.Name = "BaseBranchContainerTabPageUserControl";
            this.Size = new System.Drawing.Size(549, 417);
            this.pnlMain.ResumeLayout(false);
            this.pnlInformation.ResumeLayout(false);
            this.pnlInformation.PerformLayout();
            this.pnlBtnHolder.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExecute;
        private System.Windows.Forms.Panel pnlInformation;
        protected System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblSelectedBranch;
        private System.Windows.Forms.Label lbl1;
        protected System.Windows.Forms.Label lblTip;
        protected System.Windows.Forms.Panel pnlBtnHolder;
    }
}
