namespace FuturePath.Presentation
{
    partial class SummaryReport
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
            this.menuStripCA = new System.Windows.Forms.MenuStrip();
            this.summaryReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exceptionReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.learnerSearchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSummaryReportLogOut = new System.Windows.Forms.Button();
            this.lblSummaryReport = new System.Windows.Forms.Label();
            this.rtbSummaryReport = new System.Windows.Forms.RichTextBox();
            this.menuStripCA.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripCA
            // 
            this.menuStripCA.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripCA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.summaryReportToolStripMenuItem,
            this.exceptionReportToolStripMenuItem,
            this.learnerSearchToolStripMenuItem});
            this.menuStripCA.Location = new System.Drawing.Point(0, 0);
            this.menuStripCA.Name = "menuStripCA";
            this.menuStripCA.Size = new System.Drawing.Size(1271, 28);
            this.menuStripCA.TabIndex = 0;
            this.menuStripCA.Text = "menuStrip1";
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
            this.learnerSearchToolStripMenuItem.Size = new System.Drawing.Size(116, 24);
            this.learnerSearchToolStripMenuItem.Text = "LearnerSearch";
            this.learnerSearchToolStripMenuItem.Click += new System.EventHandler(this.learnerSearchToolStripMenuItem_Click);
            // 
            // btnSummaryReportLogOut
            // 
            this.btnSummaryReportLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSummaryReportLogOut.Location = new System.Drawing.Point(25, 569);
            this.btnSummaryReportLogOut.Name = "btnSummaryReportLogOut";
            this.btnSummaryReportLogOut.Size = new System.Drawing.Size(106, 33);
            this.btnSummaryReportLogOut.TabIndex = 1;
            this.btnSummaryReportLogOut.Text = "Log Out";
            this.btnSummaryReportLogOut.UseVisualStyleBackColor = true;
            this.btnSummaryReportLogOut.Click += new System.EventHandler(this.btnSummaryReportLogOut_Click);
            // 
            // lblSummaryReport
            // 
            this.lblSummaryReport.AutoSize = true;
            this.lblSummaryReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryReport.ForeColor = System.Drawing.Color.Transparent;
            this.lblSummaryReport.Location = new System.Drawing.Point(461, 73);
            this.lblSummaryReport.Name = "lblSummaryReport";
            this.lblSummaryReport.Size = new System.Drawing.Size(264, 38);
            this.lblSummaryReport.TabIndex = 2;
            this.lblSummaryReport.Text = "Summary Report";
            // 
            // rtbSummaryReport
            // 
            this.rtbSummaryReport.Location = new System.Drawing.Point(222, 115);
            this.rtbSummaryReport.Name = "rtbSummaryReport";
            this.rtbSummaryReport.Size = new System.Drawing.Size(807, 401);
            this.rtbSummaryReport.TabIndex = 3;
            this.rtbSummaryReport.Text = "";
            // 
            // SummaryReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1271, 630);
            this.Controls.Add(this.rtbSummaryReport);
            this.Controls.Add(this.lblSummaryReport);
            this.Controls.Add(this.btnSummaryReportLogOut);
            this.Controls.Add(this.menuStripCA);
            this.Name = "SummaryReport";
            this.Text = "SummaryReport";
            this.Load += new System.EventHandler(this.SummaryReport_Load);
            this.menuStripCA.ResumeLayout(false);
            this.menuStripCA.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripCA;
        private System.Windows.Forms.ToolStripMenuItem summaryReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exceptionReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem learnerSearchToolStripMenuItem;
        private System.Windows.Forms.Button btnSummaryReportLogOut;
        private System.Windows.Forms.Label lblSummaryReport;
        private System.Windows.Forms.RichTextBox rtbSummaryReport;
    }
}