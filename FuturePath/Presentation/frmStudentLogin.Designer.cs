namespace FuturePath.Presentation
{
    partial class frmStudentLogin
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
            this.btnStudentSignUp = new System.Windows.Forms.Button();
            this.btnStudentLogin = new System.Windows.Forms.Button();
            this.lblSignUp = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblMainHeading = new System.Windows.Forms.Label();
            this.btn = new System.Windows.Forms.Button();
            this.txtStudentEmail = new System.Windows.Forms.TextBox();
            this.txtStudentPassword = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblLine = new System.Windows.Forms.Label();
            this.lblEmailError = new System.Windows.Forms.Label();
            this.lblPasswordError = new System.Windows.Forms.Label();
            this.lblSubmitConfirmationError = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnStudentSignUp
            // 
            this.btnStudentSignUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentSignUp.Location = new System.Drawing.Point(1057, 569);
            this.btnStudentSignUp.Name = "btnStudentSignUp";
            this.btnStudentSignUp.Size = new System.Drawing.Size(178, 39);
            this.btnStudentSignUp.TabIndex = 0;
            this.btnStudentSignUp.Text = "Sign Up";
            this.btnStudentSignUp.UseVisualStyleBackColor = true;
            this.btnStudentSignUp.Click += new System.EventHandler(this.btnStudentSignUp_Click);
            // 
            // btnStudentLogin
            // 
            this.btnStudentLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentLogin.Location = new System.Drawing.Point(600, 456);
            this.btnStudentLogin.Name = "btnStudentLogin";
            this.btnStudentLogin.Size = new System.Drawing.Size(231, 53);
            this.btnStudentLogin.TabIndex = 1;
            this.btnStudentLogin.Text = "Log in";
            this.btnStudentLogin.UseVisualStyleBackColor = true;
            this.btnStudentLogin.Click += new System.EventHandler(this.btnStudentLogin_Click);
            // 
            // lblSignUp
            // 
            this.lblSignUp.AutoSize = true;
            this.lblSignUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSignUp.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lblSignUp.Location = new System.Drawing.Point(1014, 535);
            this.lblSignUp.Name = "lblSignUp";
            this.lblSignUp.Size = new System.Drawing.Size(221, 22);
            this.lblSignUp.TabIndex = 2;
            this.lblSignUp.Text = "Don\'t have an account?";
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lblHeader.Location = new System.Drawing.Point(433, 156);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(325, 36);
            this.lblHeader.TabIndex = 3;
            this.lblHeader.Text = "Student Login/ Sign Up";
            // 
            // lblMainHeading
            // 
            this.lblMainHeading.AutoSize = true;
            this.lblMainHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainHeading.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lblMainHeading.Location = new System.Drawing.Point(430, 90);
            this.lblMainHeading.Name = "lblMainHeading";
            this.lblMainHeading.Size = new System.Drawing.Size(267, 54);
            this.lblMainHeading.TabIndex = 4;
            this.lblMainHeading.Text = "Future Path";
            // 
            // btn
            // 
            this.btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn.Location = new System.Drawing.Point(12, 570);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(149, 38);
            this.btn.TabIndex = 5;
            this.btn.Text = "Back";
            this.btn.UseVisualStyleBackColor = true;
            this.btn.Click += new System.EventHandler(this.btn_Click);
            // 
            // txtStudentEmail
            // 
            this.txtStudentEmail.Location = new System.Drawing.Point(620, 302);
            this.txtStudentEmail.Name = "txtStudentEmail";
            this.txtStudentEmail.Size = new System.Drawing.Size(211, 22);
            this.txtStudentEmail.TabIndex = 6;
            // 
            // txtStudentPassword
            // 
            this.txtStudentPassword.Location = new System.Drawing.Point(620, 386);
            this.txtStudentPassword.Name = "txtStudentPassword";
            this.txtStudentPassword.PasswordChar = '*';
            this.txtStudentPassword.Size = new System.Drawing.Size(211, 22);
            this.txtStudentPassword.TabIndex = 7;
            this.txtStudentPassword.UseSystemPasswordChar = true;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblEmail.Location = new System.Drawing.Point(398, 298);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(115, 25);
            this.lblEmail.TabIndex = 8;
            this.lblEmail.Text = "Enter email:";
            this.lblEmail.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.SystemColors.Control;
            this.lblPassword.Location = new System.Drawing.Point(398, 382);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(153, 25);
            this.lblPassword.TabIndex = 9;
            this.lblPassword.Text = "Enter password:";
            // 
            // lblLine
            // 
            this.lblLine.AutoSize = true;
            this.lblLine.ForeColor = System.Drawing.SystemColors.Control;
            this.lblLine.Location = new System.Drawing.Point(419, 192);
            this.lblLine.Name = "lblLine";
            this.lblLine.Size = new System.Drawing.Size(504, 16);
            this.lblLine.TabIndex = 10;
            this.lblLine.Text = "_______________________________________________________________________";
            // 
            // lblEmailError
            // 
            this.lblEmailError.AutoSize = true;
            this.lblEmailError.ForeColor = System.Drawing.Color.Red;
            this.lblEmailError.Location = new System.Drawing.Point(849, 302);
            this.lblEmailError.Name = "lblEmailError";
            this.lblEmailError.Size = new System.Drawing.Size(0, 16);
            this.lblEmailError.TabIndex = 11;
            // 
            // lblPasswordError
            // 
            this.lblPasswordError.AutoSize = true;
            this.lblPasswordError.ForeColor = System.Drawing.Color.Red;
            this.lblPasswordError.Location = new System.Drawing.Point(849, 392);
            this.lblPasswordError.Name = "lblPasswordError";
            this.lblPasswordError.Size = new System.Drawing.Size(0, 16);
            this.lblPasswordError.TabIndex = 12;
            // 
            // lblSubmitConfirmationError
            // 
            this.lblSubmitConfirmationError.AutoSize = true;
            this.lblSubmitConfirmationError.ForeColor = System.Drawing.Color.Red;
            this.lblSubmitConfirmationError.Location = new System.Drawing.Point(849, 478);
            this.lblSubmitConfirmationError.Name = "lblSubmitConfirmationError";
            this.lblSubmitConfirmationError.Size = new System.Drawing.Size(0, 16);
            this.lblSubmitConfirmationError.TabIndex = 13;
            // 
            // frmStudentLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1271, 630);
            this.Controls.Add(this.lblSubmitConfirmationError);
            this.Controls.Add(this.lblPasswordError);
            this.Controls.Add(this.lblEmailError);
            this.Controls.Add(this.lblLine);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtStudentPassword);
            this.Controls.Add(this.txtStudentEmail);
            this.Controls.Add(this.btn);
            this.Controls.Add(this.lblMainHeading);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblSignUp);
            this.Controls.Add(this.btnStudentLogin);
            this.Controls.Add(this.btnStudentSignUp);
            this.Name = "frmStudentLogin";
            this.Text = "StudentLogin/SignUp";
            this.Load += new System.EventHandler(this.frmStudentLogin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStudentSignUp;
        private System.Windows.Forms.Button btnStudentLogin;
        private System.Windows.Forms.Label lblSignUp;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblMainHeading;
        private System.Windows.Forms.Button btn;
        private System.Windows.Forms.TextBox txtStudentEmail;
        private System.Windows.Forms.TextBox txtStudentPassword;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblLine;
        private System.Windows.Forms.Label lblEmailError;
        private System.Windows.Forms.Label lblPasswordError;
        private System.Windows.Forms.Label lblSubmitConfirmationError;
    }
}