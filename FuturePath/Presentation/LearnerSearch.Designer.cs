namespace FuturePath.Presentation
{
    partial class CALearnerSearch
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
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.summaryReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exceptionReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.learnerSearchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rtbLearnerSearch = new System.Windows.Forms.RichTextBox();
            this.lblLearnerSearch = new System.Windows.Forms.Label();
            this.btnLearnerSearchLogOut = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtLearnerEmail = new System.Windows.Forms.TextBox();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.summaryReportToolStripMenuItem,
            this.exceptionReportToolStripMenuItem,
            this.learnerSearchToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1271, 28);
            this.menuStrip2.TabIndex = 2;
            this.menuStrip2.Text = "menuStripCA";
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
            // rtbLearnerSearch
            // 
            this.rtbLearnerSearch.Location = new System.Drawing.Point(229, 176);
            this.rtbLearnerSearch.Name = "rtbLearnerSearch";
            this.rtbLearnerSearch.Size = new System.Drawing.Size(807, 401);
            this.rtbLearnerSearch.TabIndex = 5;
            this.rtbLearnerSearch.Text = "";
            this.rtbLearnerSearch.TextChanged += new System.EventHandler(this.rtbLearnerSearch_TextChanged);
            // 
            // lblLearnerSearch
            // 
            this.lblLearnerSearch.AutoSize = true;
            this.lblLearnerSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLearnerSearch.ForeColor = System.Drawing.Color.Transparent;
            this.lblLearnerSearch.Location = new System.Drawing.Point(462, 48);
            this.lblLearnerSearch.Name = "lblLearnerSearch";
            this.lblLearnerSearch.Size = new System.Drawing.Size(242, 38);
            this.lblLearnerSearch.TabIndex = 6;
            this.lblLearnerSearch.Text = "Learner Search";
            // 
            // btnLearnerSearchLogOut
            // 
            this.btnLearnerSearchLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLearnerSearchLogOut.Location = new System.Drawing.Point(12, 570);
            this.btnLearnerSearchLogOut.Name = "btnLearnerSearchLogOut";
            this.btnLearnerSearchLogOut.Size = new System.Drawing.Size(106, 33);
            this.btnLearnerSearchLogOut.TabIndex = 7;
            this.btnLearnerSearchLogOut.Text = "Log Out";
            this.btnLearnerSearchLogOut.UseVisualStyleBackColor = true;
            this.btnLearnerSearchLogOut.Click += new System.EventHandler(this.btnLearnerSearchLogOut_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(796, 115);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(106, 33);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtLearnerEmail
            // 
            this.txtLearnerEmail.Location = new System.Drawing.Point(469, 123);
            this.txtLearnerEmail.Name = "txtLearnerEmail";
            this.txtLearnerEmail.Size = new System.Drawing.Size(271, 22);
            this.txtLearnerEmail.TabIndex = 9;
            this.txtLearnerEmail.TextChanged += new System.EventHandler(this.txtLearnerEmail_TextChanged);
            // 
            // CALearnerSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1271, 630);
            this.Controls.Add(this.txtLearnerEmail);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnLearnerSearchLogOut);
            this.Controls.Add(this.lblLearnerSearch);
            this.Controls.Add(this.rtbLearnerSearch);
            this.Controls.Add(this.menuStrip2);
            this.Name = "CALearnerSearch";
            this.Text = "CALearnerSearch";
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem summaryReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exceptionReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem learnerSearchToolStripMenuItem;
        private System.Windows.Forms.RichTextBox rtbLearnerSearch;
        private System.Windows.Forms.Label lblLearnerSearch;
        private System.Windows.Forms.Button btnLearnerSearchLogOut;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtLearnerEmail;
    }
}