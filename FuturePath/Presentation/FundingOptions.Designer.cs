namespace FuturePath.Presentation
{
    partial class FundingOptions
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
            this.fundingBack = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.funding = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(465, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(338, 51);
            this.label1.TabIndex = 0;
            this.label1.Text = "Funding Options";
            // 
            // fundingBack
            // 
            this.fundingBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fundingBack.Location = new System.Drawing.Point(12, 582);
            this.fundingBack.Name = "fundingBack";
            this.fundingBack.Size = new System.Drawing.Size(110, 36);
            this.fundingBack.TabIndex = 1;
            this.fundingBack.Text = "Back";
            this.fundingBack.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(1090, 585);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(169, 33);
            this.button1.TabIndex = 2;
            this.button1.Text = "View Summary";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // funding
            // 
            this.funding.Location = new System.Drawing.Point(110, 119);
            this.funding.Multiline = true;
            this.funding.Name = "funding";
            this.funding.Size = new System.Drawing.Size(1051, 407);
            this.funding.TabIndex = 3;
            // 
            // FundingOptions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1271, 630);
            this.Controls.Add(this.funding);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.fundingBack);
            this.Controls.Add(this.label1);
            this.Name = "FundingOptions";
            this.Text = "Funding Options";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button fundingBack;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox funding;
    }
}