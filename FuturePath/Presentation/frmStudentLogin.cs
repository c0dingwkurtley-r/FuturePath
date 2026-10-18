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
    public partial class frmStudentLogin : Form
    {
        private PersonalDetails personalDetails;
        private LearnerAdvisoryOutcome outcome;
        private HomeScreen home;
        private AcademicDetails academicDetails; //in case they have a account but no session? Still not sure
        private InformationHandler infoHandler;

        public frmStudentLogin()
        {
            InitializeComponent();
            infoHandler = new InformationHandler();
        }

        public frmStudentLogin(HomeScreen hs)
        {
            InitializeComponent();
            home = hs;
            infoHandler = new InformationHandler();
        }

        private void ClearErrorLabels()
        {
            lblEmailError.Text = string.Empty;
            lblPasswordError.Text = string.Empty;
            lblSubmitConfirmationError.Text = string.Empty;
        }

        private void ShowErrorLabels(Dictionary<string, string> errors)
        {
            if (errors.ContainsKey("email"))
            {
                lblEmailError.Text = errors["email"];
            }
            if (errors.ContainsKey("password"))
            {
                lblPasswordError.Text = errors["password"];
            }
            if (errors.ContainsKey("login"))
            {
                lblSubmitConfirmationError.Text = errors["login"];
            }
        }

        public frmStudentLogin(HomeScreen home)
        {
            InitializeComponent();
            _home = home;
        }

        private void btnStudentLogin_Click(object sender, EventArgs e)
        {
            ClearErrorLabels();
            string email = txtStudentEmail.Text.Trim();
            string pw = txtStudentPassword.Text;
            Dictionary<string, string> errors = infoHandler.LoginLearner(email, pw);
            if (errors.Count > 0)
            {
                ShowErrorLabels(errors);
            } else
            {
                if (infoHandler.Session != null)
                {
                    if (outcome == null || outcome.IsDisposed)
                    {
                        outcome = new LearnerAdvisoryOutcome(infoHandler.Session, null, infoHandler.Learner);
                    }
                    outcome.Show();
                }
                else {
                    
                    if (academicDetails == null || academicDetails.IsDisposed)
                    {
                        academicDetails = new AcademicDetails(infoHandler, null);
                    }
                    academicDetails.Show();
                }
                this.Hide();
            }

        }



        private void label3_Click(object sender, EventArgs e)
        {
            

        }

        private void frmStudentLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnStudentSignUp_Click(object sender, EventArgs e)
        {
            if (personalDetails == null || personalDetails.IsDisposed)
            {
                personalDetails = new PersonalDetails(this);
            }
            personalDetails.Show();
            this.Hide();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            if (home != null)
            {
                home.Show();
                this.Hide();
            }
        }
}
}
