namespace FuturePath.Presentation
{
    partial class PersonalDetails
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlPersonalDetails = new System.Windows.Forms.Panel();
            this.lblSchoolError = new System.Windows.Forms.Label();
            this.lblProvinceError = new System.Windows.Forms.Label();
            this.lblGradeError = new System.Windows.Forms.Label();
            this.lblEmailError = new System.Windows.Forms.Label();
            this.lblSNameError = new System.Windows.Forms.Label();
            this.lblFNameError = new System.Windows.Forms.Label();
            this.grpGrades = new System.Windows.Forms.GroupBox();
            this.rdoGr12 = new System.Windows.Forms.RadioButton();
            this.rdoGr11 = new System.Windows.Forms.RadioButton();
            this.cmbProvince = new System.Windows.Forms.ComboBox();
            this.lblReqEmail = new System.Windows.Forms.Label();
            this.lblReqSName = new System.Windows.Forms.Label();
            this.lblReqFName = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtSchool = new System.Windows.Forms.TextBox();
            this.txtSName = new System.Windows.Forms.TextBox();
            this.txtFName = new System.Windows.Forms.TextBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.lblSchool = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblSName = new System.Windows.Forms.Label();
            this.lblFName = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblReqGrade = new System.Windows.Forms.Label();
            this.pnlPersonalDetails.SuspendLayout();
            this.grpGrades.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblHeader.AutoSize = true;
            this.lblHeader.Cursor = System.Windows.Forms.Cursors.HSplit;
            this.lblHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(501, 21);
            this.lblHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(337, 51);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Personal Details";
            this.lblHeader.Click += new System.EventHandler(this.lblHeader_Click);
            // 
            // pnlPersonalDetails
            // 
            this.pnlPersonalDetails.Controls.Add(this.lblReqGrade);
            this.pnlPersonalDetails.Controls.Add(this.lblSchoolError);
            this.pnlPersonalDetails.Controls.Add(this.lblProvinceError);
            this.pnlPersonalDetails.Controls.Add(this.lblGradeError);
            this.pnlPersonalDetails.Controls.Add(this.lblEmailError);
            this.pnlPersonalDetails.Controls.Add(this.lblSNameError);
            this.pnlPersonalDetails.Controls.Add(this.lblFNameError);
            this.pnlPersonalDetails.Controls.Add(this.grpGrades);
            this.pnlPersonalDetails.Controls.Add(this.cmbProvince);
            this.pnlPersonalDetails.Controls.Add(this.lblReqEmail);
            this.pnlPersonalDetails.Controls.Add(this.lblReqSName);
            this.pnlPersonalDetails.Controls.Add(this.lblReqFName);
            this.pnlPersonalDetails.Controls.Add(this.txtEmail);
            this.pnlPersonalDetails.Controls.Add(this.txtSchool);
            this.pnlPersonalDetails.Controls.Add(this.txtSName);
            this.pnlPersonalDetails.Controls.Add(this.txtFName);
            this.pnlPersonalDetails.Controls.Add(this.lblProvince);
            this.pnlPersonalDetails.Controls.Add(this.lblSchool);
            this.pnlPersonalDetails.Controls.Add(this.lblGrade);
            this.pnlPersonalDetails.Controls.Add(this.lblEmail);
            this.pnlPersonalDetails.Controls.Add(this.lblSName);
            this.pnlPersonalDetails.Controls.Add(this.lblFName);
            this.pnlPersonalDetails.Location = new System.Drawing.Point(36, 65);
            this.pnlPersonalDetails.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlPersonalDetails.Name = "pnlPersonalDetails";
            this.pnlPersonalDetails.Size = new System.Drawing.Size(1200, 477);
            this.pnlPersonalDetails.TabIndex = 1;
            this.pnlPersonalDetails.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblSchoolError
            // 
            this.lblSchoolError.AutoSize = true;
            this.lblSchoolError.ForeColor = System.Drawing.Color.Red;
            this.lblSchoolError.Location = new System.Drawing.Point(661, 375);
            this.lblSchoolError.Name = "lblSchoolError";
            this.lblSchoolError.Size = new System.Drawing.Size(0, 25);
            this.lblSchoolError.TabIndex = 23;
            // 
            // lblProvinceError
            // 
            this.lblProvinceError.AutoSize = true;
            this.lblProvinceError.ForeColor = System.Drawing.Color.Red;
            this.lblProvinceError.Location = new System.Drawing.Point(661, 439);
            this.lblProvinceError.Name = "lblProvinceError";
            this.lblProvinceError.Size = new System.Drawing.Size(0, 25);
            this.lblProvinceError.TabIndex = 22;
            // 
            // lblGradeError
            // 
            this.lblGradeError.AutoSize = true;
            this.lblGradeError.ForeColor = System.Drawing.Color.Red;
            this.lblGradeError.Location = new System.Drawing.Point(661, 291);
            this.lblGradeError.Name = "lblGradeError";
            this.lblGradeError.Size = new System.Drawing.Size(0, 25);
            this.lblGradeError.TabIndex = 21;
            // 
            // lblEmailError
            // 
            this.lblEmailError.AutoSize = true;
            this.lblEmailError.ForeColor = System.Drawing.Color.Red;
            this.lblEmailError.Location = new System.Drawing.Point(661, 207);
            this.lblEmailError.Name = "lblEmailError";
            this.lblEmailError.Size = new System.Drawing.Size(0, 25);
            this.lblEmailError.TabIndex = 20;
            // 
            // lblSNameError
            // 
            this.lblSNameError.AutoSize = true;
            this.lblSNameError.ForeColor = System.Drawing.Color.Red;
            this.lblSNameError.Location = new System.Drawing.Point(661, 123);
            this.lblSNameError.Name = "lblSNameError";
            this.lblSNameError.Size = new System.Drawing.Size(0, 25);
            this.lblSNameError.TabIndex = 19;
            // 
            // lblFNameError
            // 
            this.lblFNameError.AutoSize = true;
            this.lblFNameError.ForeColor = System.Drawing.Color.Red;
            this.lblFNameError.Location = new System.Drawing.Point(661, 39);
            this.lblFNameError.Name = "lblFNameError";
            this.lblFNameError.Size = new System.Drawing.Size(0, 25);
            this.lblFNameError.TabIndex = 18;
            this.lblFNameError.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // grpGrades
            // 
            this.grpGrades.Controls.Add(this.rdoGr12);
            this.grpGrades.Controls.Add(this.rdoGr11);
            this.grpGrades.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGrades.ForeColor = System.Drawing.Color.White;
            this.grpGrades.Location = new System.Drawing.Point(303, 261);
            this.grpGrades.Name = "grpGrades";
            this.grpGrades.Size = new System.Drawing.Size(340, 81);
            this.grpGrades.TabIndex = 17;
            this.grpGrades.TabStop = false;
            this.grpGrades.Text = "Select grade";
            // 
            // rdoGr12
            // 
            this.rdoGr12.AutoSize = true;
            this.rdoGr12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoGr12.Location = new System.Drawing.Point(200, 29);
            this.rdoGr12.Name = "rdoGr12";
            this.rdoGr12.Size = new System.Drawing.Size(114, 29);
            this.rdoGr12.TabIndex = 16;
            this.rdoGr12.TabStop = true;
            this.rdoGr12.Text = "Grade 12";
            this.rdoGr12.UseVisualStyleBackColor = true;
            // 
            // rdoGr11
            // 
            this.rdoGr11.AutoSize = true;
            this.rdoGr11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoGr11.Location = new System.Drawing.Point(31, 29);
            this.rdoGr11.Name = "rdoGr11";
            this.rdoGr11.Size = new System.Drawing.Size(114, 29);
            this.rdoGr11.TabIndex = 15;
            this.rdoGr11.TabStop = true;
            this.rdoGr11.Text = "Grade 11";
            this.rdoGr11.UseVisualStyleBackColor = true;
            this.rdoGr11.CheckedChanged += new System.EventHandler(this.rbGr11_CheckedChanged);
            // 
            // cmbProvince
            // 
            this.cmbProvince.FormattingEnabled = true;
            this.cmbProvince.Location = new System.Drawing.Point(303, 435);
            this.cmbProvince.Name = "cmbProvince";
            this.cmbProvince.Size = new System.Drawing.Size(340, 33);
            this.cmbProvince.TabIndex = 14;
            this.cmbProvince.Text = "Select Province...";
            // 
            // lblReqEmail
            // 
            this.lblReqEmail.AutoSize = true;
            this.lblReqEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReqEmail.ForeColor = System.Drawing.Color.Red;
            this.lblReqEmail.Location = new System.Drawing.Point(281, 207);
            this.lblReqEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReqEmail.Name = "lblReqEmail";
            this.lblReqEmail.Size = new System.Drawing.Size(20, 25);
            this.lblReqEmail.TabIndex = 13;
            this.lblReqEmail.Text = "*";
            this.lblReqEmail.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblReqSName
            // 
            this.lblReqSName.AutoSize = true;
            this.lblReqSName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReqSName.ForeColor = System.Drawing.Color.Red;
            this.lblReqSName.Location = new System.Drawing.Point(281, 123);
            this.lblReqSName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReqSName.Name = "lblReqSName";
            this.lblReqSName.Size = new System.Drawing.Size(20, 25);
            this.lblReqSName.TabIndex = 12;
            this.lblReqSName.Text = "*";
            this.lblReqSName.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblReqSName.Click += new System.EventHandler(this.lblReqSName_Click);
            // 
            // lblReqFName
            // 
            this.lblReqFName.AutoSize = true;
            this.lblReqFName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReqFName.ForeColor = System.Drawing.Color.Red;
            this.lblReqFName.Location = new System.Drawing.Point(281, 39);
            this.lblReqFName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReqFName.Name = "lblReqFName";
            this.lblReqFName.Size = new System.Drawing.Size(20, 25);
            this.lblReqFName.TabIndex = 11;
            this.lblReqFName.Text = "*";
            this.lblReqFName.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(303, 204);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(340, 30);
            this.txtEmail.TabIndex = 10;
            // 
            // txtSchool
            // 
            this.txtSchool.Location = new System.Drawing.Point(303, 372);
            this.txtSchool.Name = "txtSchool";
            this.txtSchool.Size = new System.Drawing.Size(340, 30);
            this.txtSchool.TabIndex = 9;
            // 
            // txtSName
            // 
            this.txtSName.Location = new System.Drawing.Point(303, 120);
            this.txtSName.Name = "txtSName";
            this.txtSName.Size = new System.Drawing.Size(340, 30);
            this.txtSName.TabIndex = 7;
            // 
            // txtFName
            // 
            this.txtFName.Location = new System.Drawing.Point(303, 36);
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(340, 30);
            this.txtFName.TabIndex = 6;
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Location = new System.Drawing.Point(34, 439);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(94, 25);
            this.lblProvince.TabIndex = 5;
            this.lblProvince.Text = "Province:";
            this.lblProvince.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblSchool
            // 
            this.lblSchool.AutoSize = true;
            this.lblSchool.Location = new System.Drawing.Point(34, 359);
            this.lblSchool.Name = "lblSchool";
            this.lblSchool.Size = new System.Drawing.Size(79, 25);
            this.lblSchool.TabIndex = 4;
            this.lblSchool.Text = "School:";
            this.lblSchool.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblSchool.Click += new System.EventHandler(this.lblSchool_Click);
            // 
            // lblGrade
            // 
            this.lblGrade.AutoSize = true;
            this.lblGrade.Location = new System.Drawing.Point(34, 279);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(72, 25);
            this.lblGrade.TabIndex = 3;
            this.lblGrade.Text = "Grade:";
            this.lblGrade.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblGrade.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(34, 199);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(66, 25);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email:";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblSName
            // 
            this.lblSName.AutoSize = true;
            this.lblSName.Location = new System.Drawing.Point(34, 119);
            this.lblSName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSName.Name = "lblSName";
            this.lblSName.Size = new System.Drawing.Size(98, 25);
            this.lblSName.TabIndex = 1;
            this.lblSName.Text = "Surname:";
            this.lblSName.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblFName
            // 
            this.lblFName.AutoSize = true;
            this.lblFName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFName.ForeColor = System.Drawing.Color.White;
            this.lblFName.Location = new System.Drawing.Point(34, 39);
            this.lblFName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFName.Name = "lblFName";
            this.lblFName.Size = new System.Drawing.Size(112, 25);
            this.lblFName.TabIndex = 0;
            this.lblFName.Text = "First Name:";
            this.lblFName.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblFName.Click += new System.EventHandler(this.lblFName_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.ForeColor = System.Drawing.Color.Black;
            this.btnSubmit.Location = new System.Drawing.Point(581, 550);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(111, 39);
            this.btnSubmit.TabIndex = 6;
            this.btnSubmit.Text = "SUBMIT";
            this.btnSubmit.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            this.btnNext.ForeColor = System.Drawing.Color.Black;
            this.btnNext.Location = new System.Drawing.Point(1139, 577);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(111, 39);
            this.btnNext.TabIndex = 7;
            this.btnNext.Text = "NEXT";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // lblReqGrade
            // 
            this.lblReqGrade.AutoSize = true;
            this.lblReqGrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReqGrade.ForeColor = System.Drawing.Color.Red;
            this.lblReqGrade.Location = new System.Drawing.Point(281, 279);
            this.lblReqGrade.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReqGrade.Name = "lblReqGrade";
            this.lblReqGrade.Size = new System.Drawing.Size(20, 25);
            this.lblReqGrade.TabIndex = 24;
            this.lblReqGrade.Text = "*";
            this.lblReqGrade.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblReqGrade.Click += new System.EventHandler(this.label1_Click_2);
            // 
            // PersonalDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1273, 638);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.pnlPersonalDetails);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "PersonalDetails";
            this.Text = "PersonalDetails";
            this.pnlPersonalDetails.ResumeLayout(false);
            this.pnlPersonalDetails.PerformLayout();
            this.grpGrades.ResumeLayout(false);
            this.grpGrades.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlPersonalDetails;
        private System.Windows.Forms.Label lblSName;
        private System.Windows.Forms.Label lblFName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.Label lblSchool;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.TextBox txtFName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSchool;
        private System.Windows.Forms.TextBox txtSName;
        private System.Windows.Forms.Label lblReqEmail;
        private System.Windows.Forms.Label lblReqSName;
        private System.Windows.Forms.Label lblReqFName;
        private System.Windows.Forms.ComboBox cmbProvince;
        private System.Windows.Forms.RadioButton rdoGr12;
        private System.Windows.Forms.RadioButton rdoGr11;
        private System.Windows.Forms.GroupBox grpGrades;
        private System.Windows.Forms.Label lblFNameError;
        private System.Windows.Forms.Label lblSchoolError;
        private System.Windows.Forms.Label lblProvinceError;
        private System.Windows.Forms.Label lblGradeError;
        private System.Windows.Forms.Label lblEmailError;
        private System.Windows.Forms.Label lblSNameError;
        private System.Windows.Forms.Label lblReqGrade;
    }
}