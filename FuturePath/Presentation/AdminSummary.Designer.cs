namespace FuturePath.Presentation
{
    partial class AdminSummary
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.msSummary = new System.Windows.Forms.MenuStrip();
            this.summaryReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exceptionReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.learnerSearchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataMaintenanceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tbxSummary = new System.Windows.Forms.TextBox();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.msSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(513, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 51);
            this.label1.TabIndex = 0;
            this.label1.Text = "Summary ";
            // 
            // msSummary
            // 
            this.msSummary.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.msSummary.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.summaryReportToolStripMenuItem,
            this.exceptionReportToolStripMenuItem,
            this.learnerSearchToolStripMenuItem,
            this.dataMaintenanceToolStripMenuItem});
            this.msSummary.Location = new System.Drawing.Point(0, 0);
            this.msSummary.Name = "msSummary";
            this.msSummary.Size = new System.Drawing.Size(1271, 28);
            this.msSummary.TabIndex = 1;
            this.msSummary.Text = "menuStrip1";
            // 
            // summaryReportToolStripMenuItem
            // 
            this.summaryReportToolStripMenuItem.Name = "summaryReportToolStripMenuItem";
            this.summaryReportToolStripMenuItem.Size = new System.Drawing.Size(134, 24);
            this.summaryReportToolStripMenuItem.Text = "Summary Report";
            // 
            // exceptionReportToolStripMenuItem
            // 
            this.exceptionReportToolStripMenuItem.Name = "exceptionReportToolStripMenuItem";
            this.exceptionReportToolStripMenuItem.Size = new System.Drawing.Size(137, 24);
            this.exceptionReportToolStripMenuItem.Text = "Exception Report";
            this.exceptionReportToolStripMenuItem.Click += new System.EventHandler(this.exceptionReportToolStripMenuItem_Click);
            // 
            // learnerSearchToolStripMenuItem
            // 
            this.learnerSearchToolStripMenuItem.Name = "learnerSearchToolStripMenuItem";
            this.learnerSearchToolStripMenuItem.Size = new System.Drawing.Size(120, 24);
            this.learnerSearchToolStripMenuItem.Text = "Learner Search";
            this.learnerSearchToolStripMenuItem.Click += new System.EventHandler(this.learnerSearchToolStripMenuItem_Click);
            // 
            // dataMaintenanceToolStripMenuItem
            // 
            this.dataMaintenanceToolStripMenuItem.Name = "dataMaintenanceToolStripMenuItem";
            this.dataMaintenanceToolStripMenuItem.Size = new System.Drawing.Size(144, 24);
            this.dataMaintenanceToolStripMenuItem.Text = "Data Maintenance";
            this.dataMaintenanceToolStripMenuItem.Click += new System.EventHandler(this.dataMaintenanceToolStripMenuItem_Click);
            // 
            // tbxSummary
            // 
            this.tbxSummary.Location = new System.Drawing.Point(44, 153);
            this.tbxSummary.Multiline = true;
            this.tbxSummary.Name = "tbxSummary";
            this.tbxSummary.ReadOnly = true;
            this.tbxSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbxSummary.Size = new System.Drawing.Size(1187, 425);
            this.tbxSummary.TabIndex = 2;
            // 
            // btnLogOut
            // 
            this.btnLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.Location = new System.Drawing.Point(12, 584);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(133, 34);
            this.btnLogOut.TabIndex = 3;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = true;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // AdminSummary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1271, 630);
            this.Controls.Add(this.btnLogOut);
            this.Controls.Add(this.tbxSummary);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.msSummary);
            this.MainMenuStrip = this.msSummary;
            this.Name = "AdminSummary";
            this.Text = "AdminSummary";
            this.Load += new System.EventHandler(this.AdminSummary_Load);
            this.msSummary.ResumeLayout(false);
            this.msSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip msSummary;
        private System.Windows.Forms.ToolStripMenuItem summaryReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exceptionReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem learnerSearchToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataMaintenanceToolStripMenuItem;
        private System.Windows.Forms.TextBox tbxSummary;
        private System.Windows.Forms.Button btnLogOut;
    }
}