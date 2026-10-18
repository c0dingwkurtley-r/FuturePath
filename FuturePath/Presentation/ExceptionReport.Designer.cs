namespace FuturePath.Presentation
{
    partial class AdvisorExceptionReport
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.summaryReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exceptionReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.learnerSearchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnExceptionReportLogOut = new System.Windows.Forms.Button();
            this.rtbExceptionReport = new System.Windows.Forms.RichTextBox();
            this.lblExceptionReport = new System.Windows.Forms.Label();
            this.cmbGrade = new System.Windows.Forms.ComboBox();
            this.cmbEligibility = new System.Windows.Forms.ComboBox();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.summaryReportToolStripMenuItem,
            this.exceptionReportToolStripMenuItem,
            this.learnerSearchToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1271, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStripCA";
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
            this.learnerSearchToolStripMenuItem.Size = new System.Drawing.Size(116, 24);
            this.learnerSearchToolStripMenuItem.Text = "LearnerSearch";
            this.learnerSearchToolStripMenuItem.Click += new System.EventHandler(this.learnerSearchToolStripMenuItem_Click);
            // 
            // btnExceptionReportLogOut
            // 
            this.btnExceptionReportLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExceptionReportLogOut.Location = new System.Drawing.Point(24, 570);
            this.btnExceptionReportLogOut.Name = "btnExceptionReportLogOut";
            this.btnExceptionReportLogOut.Size = new System.Drawing.Size(106, 33);
            this.btnExceptionReportLogOut.TabIndex = 2;
            this.btnExceptionReportLogOut.Text = "Log Out";
            this.btnExceptionReportLogOut.UseVisualStyleBackColor = true;
            this.btnExceptionReportLogOut.Click += new System.EventHandler(this.btnExceptionReportLogOut_Click);
            // 
            // rtbExceptionReport
            // 
            this.rtbExceptionReport.Location = new System.Drawing.Point(247, 176);
            this.rtbExceptionReport.Name = "rtbExceptionReport";
            this.rtbExceptionReport.Size = new System.Drawing.Size(807, 401);
            this.rtbExceptionReport.TabIndex = 4;
            this.rtbExceptionReport.Text = "";
            // 
            // lblExceptionReport
            // 
            this.lblExceptionReport.AutoSize = true;
            this.lblExceptionReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExceptionReport.ForeColor = System.Drawing.Color.Transparent;
            this.lblExceptionReport.Location = new System.Drawing.Point(475, 73);
            this.lblExceptionReport.Name = "lblExceptionReport";
            this.lblExceptionReport.Size = new System.Drawing.Size(268, 38);
            this.lblExceptionReport.TabIndex = 5;
            this.lblExceptionReport.Text = "Exception Report";
            // 
            // cmbGrade
            // 
            this.cmbGrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGrade.FormattingEnabled = true;
            this.cmbGrade.Location = new System.Drawing.Point(247, 126);
            this.cmbGrade.Name = "cmbGrade";
            this.cmbGrade.Size = new System.Drawing.Size(121, 28);
            this.cmbGrade.TabIndex = 7;
            this.cmbGrade.Text = "Grade";
            // 
            // cmbEligibility
            // 
            this.cmbEligibility.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEligibility.FormattingEnabled = true;
            this.cmbEligibility.Location = new System.Drawing.Point(482, 126);
            this.cmbEligibility.Name = "cmbEligibility";
            this.cmbEligibility.Size = new System.Drawing.Size(121, 28);
            this.cmbEligibility.TabIndex = 8;
            this.cmbEligibility.Text = "Eligibility";
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApplyFilter.Location = new System.Drawing.Point(735, 126);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(106, 28);
            this.btnApplyFilter.TabIndex = 9;
            this.btnApplyFilter.Text = "Apply filter";
            this.btnApplyFilter.UseVisualStyleBackColor = true;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearFilter.Location = new System.Drawing.Point(932, 126);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(106, 28);
            this.btnClearFilter.TabIndex = 10;
            this.btnClearFilter.Text = "Clear filter";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            // 
            // AdvisorExceptionReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1271, 630);
            this.Controls.Add(this.btnClearFilter);
            this.Controls.Add(this.btnApplyFilter);
            this.Controls.Add(this.cmbEligibility);
            this.Controls.Add(this.cmbGrade);
            this.Controls.Add(this.lblExceptionReport);
            this.Controls.Add(this.rtbExceptionReport);
            this.Controls.Add(this.btnExceptionReportLogOut);
            this.Controls.Add(this.menuStrip1);
            this.Name = "AdvisorExceptionReport";
            this.Text = "AdvisorExceptionReport";
            this.Load += new System.EventHandler(this.AdvisorExceptionReport_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem summaryReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exceptionReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem learnerSearchToolStripMenuItem;
        private System.Windows.Forms.Button btnExceptionReportLogOut;
        private System.Windows.Forms.RichTextBox rtbExceptionReport;
        private System.Windows.Forms.Label lblExceptionReport;
        private System.Windows.Forms.ComboBox cmbGrade;
        private System.Windows.Forms.ComboBox cmbEligibility;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnClearFilter;
    }
}