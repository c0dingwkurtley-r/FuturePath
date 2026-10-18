namespace FuturePath.Presentation
{
    partial class FacultyAndDegree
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
            this.pnlFacultyAndDegree = new System.Windows.Forms.Panel();
            this.lblDegreeError = new System.Windows.Forms.Label();
            this.lblFacultyError = new System.Windows.Forms.Label();
            this.cmbDegree = new System.Windows.Forms.ComboBox();
            this.cmbFaculty = new System.Windows.Forms.ComboBox();
            this.lblDegree = new System.Windows.Forms.Label();
            this.lblFaculty = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblSubmitConfirmationError = new System.Windows.Forms.Label();
            this.pnlFacultyAndDegree.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFacultyAndDegree
            // 
            this.pnlFacultyAndDegree.Controls.Add(this.lblDegreeError);
            this.pnlFacultyAndDegree.Controls.Add(this.lblFacultyError);
            this.pnlFacultyAndDegree.Controls.Add(this.cmbDegree);
            this.pnlFacultyAndDegree.Controls.Add(this.cmbFaculty);
            this.pnlFacultyAndDegree.Controls.Add(this.lblDegree);
            this.pnlFacultyAndDegree.Controls.Add(this.lblFaculty);
            this.pnlFacultyAndDegree.Location = new System.Drawing.Point(194, 142);
            this.pnlFacultyAndDegree.Name = "pnlFacultyAndDegree";
            this.pnlFacultyAndDegree.Size = new System.Drawing.Size(1042, 266);
            this.pnlFacultyAndDegree.TabIndex = 0;
            // 
            // lblDegreeError
            // 
            this.lblDegreeError.AutoSize = true;
            this.lblDegreeError.ForeColor = System.Drawing.Color.Red;
            this.lblDegreeError.Location = new System.Drawing.Point(612, 202);
            this.lblDegreeError.Name = "lblDegreeError";
            this.lblDegreeError.Size = new System.Drawing.Size(0, 25);
            this.lblDegreeError.TabIndex = 5;
            // 
            // lblFacultyError
            // 
            this.lblFacultyError.AutoSize = true;
            this.lblFacultyError.ForeColor = System.Drawing.Color.Red;
            this.lblFacultyError.Location = new System.Drawing.Point(612, 66);
            this.lblFacultyError.Name = "lblFacultyError";
            this.lblFacultyError.Size = new System.Drawing.Size(0, 25);
            this.lblFacultyError.TabIndex = 4;
            this.lblFacultyError.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // cmbDegree
            // 
            this.cmbDegree.FormattingEnabled = true;
            this.cmbDegree.Location = new System.Drawing.Point(274, 202);
            this.cmbDegree.Name = "cmbDegree";
            this.cmbDegree.Size = new System.Drawing.Size(306, 33);
            this.cmbDegree.TabIndex = 3;
            this.cmbDegree.Text = "Select degree...";
            // 
            // cmbFaculty
            // 
            this.cmbFaculty.FormattingEnabled = true;
            this.cmbFaculty.Location = new System.Drawing.Point(274, 62);
            this.cmbFaculty.Name = "cmbFaculty";
            this.cmbFaculty.Size = new System.Drawing.Size(306, 33);
            this.cmbFaculty.TabIndex = 2;
            this.cmbFaculty.Text = "Select faculty...";
            this.cmbFaculty.SelectedIndexChanged += new System.EventHandler(this.cmbFaculty_SelectedIndexChanged);
            // 
            // lblDegree
            // 
            this.lblDegree.AutoSize = true;
            this.lblDegree.Location = new System.Drawing.Point(128, 206);
            this.lblDegree.Name = "lblDegree";
            this.lblDegree.Size = new System.Drawing.Size(82, 25);
            this.lblDegree.TabIndex = 1;
            this.lblDegree.Text = "Degree:";
            // 
            // lblFaculty
            // 
            this.lblFaculty.AutoSize = true;
            this.lblFaculty.Location = new System.Drawing.Point(128, 66);
            this.lblFaculty.Name = "lblFaculty";
            this.lblFaculty.Size = new System.Drawing.Size(81, 25);
            this.lblFaculty.TabIndex = 0;
            this.lblFaculty.Text = "Faculty:";
            this.lblFaculty.Click += new System.EventHandler(this.lblFaculty_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.Location = new System.Drawing.Point(477, 21);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(402, 52);
            this.lblHeader.TabIndex = 1;
            this.lblHeader.Text = "Faculty and Degree";
            this.lblHeader.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.ForeColor = System.Drawing.Color.Black;
            this.btnSubmit.Location = new System.Drawing.Point(581, 414);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(111, 39);
            this.btnSubmit.TabIndex = 3;
            this.btnSubmit.Text = "SUBMIT";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnBack
            // 
            this.btnBack.ForeColor = System.Drawing.Color.Black;
            this.btnBack.Location = new System.Drawing.Point(31, 577);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(111, 39);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "BACK";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnNext
            // 
            this.btnNext.ForeColor = System.Drawing.Color.Black;
            this.btnNext.Location = new System.Drawing.Point(1139, 577);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(111, 39);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "NEXT";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // lblSubmitConfirmationError
            // 
            this.lblSubmitConfirmationError.AutoSize = true;
            this.lblSubmitConfirmationError.ForeColor = System.Drawing.Color.Red;
            this.lblSubmitConfirmationError.Location = new System.Drawing.Point(709, 421);
            this.lblSubmitConfirmationError.Name = "lblSubmitConfirmationError";
            this.lblSubmitConfirmationError.Size = new System.Drawing.Size(0, 25);
            this.lblSubmitConfirmationError.TabIndex = 6;
            // 
            // FacultyAndDegree
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1273, 638);
            this.Controls.Add(this.lblSubmitConfirmationError);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.pnlFacultyAndDegree);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FacultyAndDegree";
            this.Text = "FacultyAndDegree";
            this.Load += new System.EventHandler(this.FacultyAndDegree_Load);
            this.pnlFacultyAndDegree.ResumeLayout(false);
            this.pnlFacultyAndDegree.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlFacultyAndDegree;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblFaculty;
        private System.Windows.Forms.Label lblDegree;
        private System.Windows.Forms.ComboBox cmbDegree;
        private System.Windows.Forms.ComboBox cmbFaculty;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblFacultyError;
        private System.Windows.Forms.Label lblDegreeError;
        private System.Windows.Forms.Label lblSubmitConfirmationError;
    }
}