using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FuturePath.Presentation
{
    public partial class PersonalDetails : Form

    {
        private InformationHandler infoHandler = new InformationHandler();
        private AcademicDetails academicDetails; //next form 
        private frmStudentLogin login;
        public PersonalDetails(frmStudentLogin prev)
        {
            InitializeComponent();
            login = prev;
        }

        private void lblHeader_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        //
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblFName_Click(object sender, EventArgs e)
        {

        }

        private void rbGr11_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (academicDetails == null || academicDetails.IsDisposed)
            {
                academicDetails = new AcademicDetails(infoHandler, this);
            }
            academicDetails.Show();
            this.Hide();

        }

        private void lblReqSName_Click(object sender, EventArgs e)
        {

        }

        private void lblSchool_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void rdoGr12_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblReqPassword_Click(object sender, EventArgs e)
        {

        }
        private void ClearErrorLabels()
        {
            lblEmailError.Text = string.Empty;  
            lblFNameError.Text = string.Empty;
            lblSNameError.Text = string.Empty;
            lblGradeError.Text = string.Empty;
            lblSchoolError.Text = string.Empty;
            lblPasswordError.Text = string.Empty;
            lblPasswordConfirmationError.Text = string.Empty;
            lblSubmitConfirmation.Text = string.Empty;


        }   

       private void ShowErrorLabels(Dictionary<string, string> errors)
        {
            foreach (var error in errors)
            {
                switch (error.Key)
                {
                    case "FirstName":
                        lblFNameError.Text = error.Value;
                        break;
                    case "Surname":
                        lblSNameError.Text = error.Value;
                        break;
                    case "Email":
                        lblEmailError.Text = error.Value;
                        break;
                    case "Grade":
                        lblGradeError.Text = error.Value;
                        break;
                    case "Password":
                        lblPasswordError.Text = error.Value;
                        break;
                    case "PasswordConfirmation":
                        lblPasswordConfirmationError.Text = error.Value;
                        break;
                    case "School":
                        lblSchoolError.Text = error.Value;
                        break;
                   
                }
            }
        }   

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            ClearErrorLabels(); // Clear previous error messages
            lblSubmitConfirmation.Text =""; // Clear previous confirmation message

            string firstName = txtFName.Text.Trim();
            string surname = txtSName.Text.Trim();
            string email = txtEmail.Text.Trim();
            int grade = rbGr11.Checked ? 11 : rbGr12.Checked ? 12 : 0; //0 if neither is selected
            string password = txtPassword.Text; //string or password wara wara
            string passwordConfirm = txtPasswordConfirmation.Text;
            string school = txtSchool.Text.Trim();
            string province = cmbProvince.SelectedItem?.ToString() ?? string.Empty;

            Dictionary<string, string> errors = infoHandler.CapturePersonalDetails(firstName, surname, email, grade, password, passwordConfirm, school, province);
            
            if (errors.Count > 0)
            {
                ShowErrorLabels(errors);
                if(errors.ContainsKey("Database")) //submit error
                {
                    lblSubmitConfirmation.ForeColor = Color.Red;
                    lblSubmitConfirmation.Text = errors["Database"];
                }
            }
            else
            {
                // Proceed to the next form or action
                lblSubmitConfirmation.ForeColor = Color.Chartreuse;
                lblSubmitConfirmation.Text = "Personal details submitted successfully. Please proceed.";
                btnNext.Enabled = true; // Enable the Next button
                btnSubmit.Enabled = false; // Disable the Submit button to prevent resubmission


            }
        }

        private void PersonalDetails_Load(object sender, EventArgs e)
        {
            String[] provinces = new string[] { "KwaZulu-Natal", "Eastern Cape", "Gauteng", "Free State", "Western Cape", "Limpopo", "Mpumalanga", "Northern Cape", "North West" };

            cmbProvince.Items.Clear();
            cmbProvince.Items.AddRange(provinces);

            cmbProvince.SelectedIndex = -1;
            cmbProvince.Text = "Select Province…";

            btnNext.Enabled = false;
        }
    }
}
