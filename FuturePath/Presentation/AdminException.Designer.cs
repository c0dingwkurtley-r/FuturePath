namespace FuturePath.Presentation
{
    partial class AdminException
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
            this.msException = new System.Windows.Forms.MenuStrip();
            this.summaryReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exceptionReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.learnerSearchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.databaseMaintenanceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tbxException = new System.Windows.Forms.TextBox();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.cmbGrade = new System.Windows.Forms.ComboBox();
            this.cmbEligibility = new System.Windows.Forms.ComboBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.msException.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(454, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(353, 51);
            this.label1.TabIndex = 0;
            this.label1.Text = "Exception Report";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // msException
            // 
            this.msException.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.msException.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.summaryReportToolStripMenuItem,
            this.exceptionReportToolStripMenuItem,
            this.learnerSearchToolStripMenuItem,
            this.databaseMaintenanceToolStripMenuItem});
            this.msException.Location = new System.Drawing.Point(0, 0);
            this.msException.Name = "msException";
            this.msException.Size = new System.Drawing.Size(1271, 28);
            this.msException.TabIndex = 1;
            this.msException.Text = "menuStrip1";
            // 
            // summaryReportToolStripMenuItem
            // 
            this.summaryReportToolStripMenuItem.Name = "summaryReportToolStripMenuItem";
            this.summaryReportToolStripMenuItem.Size = new System.Drawing.Size(134, 24);
            this.summaryReportToolStripMenuItem.Text = "Summary Report";
            this.summaryReportToolStripMenuItem.Click += new System.EventHandler(this.summaryReportToolStripMenuItem_Click);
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
            // databaseMaintenanceToolStripMenuItem
            // 
            this.databaseMaintenanceToolStripMenuItem.Name = "databaseMaintenanceToolStripMenuItem";
            this.databaseMaintenanceToolStripMenuItem.Size = new System.Drawing.Size(175, 24);
            this.databaseMaintenanceToolStripMenuItem.Text = "Database Maintenance";
            this.databaseMaintenanceToolStripMenuItem.Click += new System.EventHandler(this.databaseMaintenanceToolStripMenuItem_Click);
            // 
            // tbxException
            // 
            this.tbxException.Location = new System.Drawing.Point(44, 154);
            this.tbxException.Multiline = true;
            this.tbxException.Name = "tbxException";
            this.tbxException.Size = new System.Drawing.Size(1187, 424);
            this.tbxException.TabIndex = 2;
            // 
            // btnLogOut
            // 
            this.btnLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.Location = new System.Drawing.Point(12, 584);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(133, 34);
            this.btnLogOut.TabIndex = 4;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = true;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // cmbGrade
            // 
            this.cmbGrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGrade.FormattingEnabled = true;
            this.cmbGrade.Location = new System.Drawing.Point(279, 120);
            this.cmbGrade.Name = "cmbGrade";
            this.cmbGrade.Size = new System.Drawing.Size(149, 28);
            this.cmbGrade.TabIndex = 5;
            this.cmbGrade.Text = "Grade";
            // 
            // cmbEligibility
            // 
            this.cmbEligibility.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEligibility.FormattingEnabled = true;
            this.cmbEligibility.Location = new System.Drawing.Point(616, 119);
            this.cmbEligibility.Name = "cmbEligibility";
            this.cmbEligibility.Size = new System.Drawing.Size(191, 28);
            this.cmbEligibility.TabIndex = 6;
            this.cmbEligibility.Text = "Eligibility";
            // 
            // btnFilter
            // 
            this.btnFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilter.Location = new System.Drawing.Point(983, 120);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(97, 28);
            this.btnFilter.TabIndex = 7;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearFilter.Location = new System.Drawing.Point(1086, 119);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(145, 28);
            this.btnClearFilter.TabIndex = 8;
            this.btnClearFilter.Text = "Clear Filter";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            // 
            // AdminException
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1271, 630);
            this.Controls.Add(this.btnClearFilter);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.cmbEligibility);
            this.Controls.Add(this.cmbGrade);
            this.Controls.Add(this.btnLogOut);
            this.Controls.Add(this.tbxException);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.msException);
            this.MainMenuStrip = this.msException;
            this.Name = "AdminException";
            this.Text = "AdminException";
            this.Load += new System.EventHandler(this.AdminException_Load);
            this.msException.ResumeLayout(false);
            this.msException.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip msException;
        private System.Windows.Forms.ToolStripMenuItem summaryReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exceptionReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem learnerSearchToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem databaseMaintenanceToolStripMenuItem;
        private System.Windows.Forms.TextBox tbxException;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.ComboBox cmbGrade;
        private System.Windows.Forms.ComboBox cmbEligibility;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnClearFilter;
    }
}