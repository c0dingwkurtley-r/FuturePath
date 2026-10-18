using FuturePath;
using FuturePath.Business;
using FuturePath.Presentation;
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
    public partial class AdminLogin : Form
    {

        private InformationHandler infoHandler;
        private HomeScreen home;


        public AdminLogin()
        {
            InitializeComponent();
            infoHandler = new InformationHandler();
        }

        public AdminLogin(HomeScreen hs)
        {
            InitializeComponent();
            home = hs;
            infoHandler = new InformationHandler();
        }

        private void ClearErrorLabels()
        {
            lblEmailError.Text = string.Empty;
            lblPasswordError.Text = string.Empty;
            lblIDError.Text = string.Empty;
            lblSubmitConfirmation.Text = string.Empty;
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

            if (errors.ContainsKey("id"))
            {
                lblIDError.Text = errors["id"];
            }

            if (errors.ContainsKey("login"))
            {
                lblSubmitConfirmation.Text = errors["login"];
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearErrorLabels();
            string email = txtEmail.Text.Trim();
            string pw = txtPassword.Text;
            string id = txtID.Text.Trim();
            Dictionary<string, string> errors = infoHandler.LoginAdvisor(email, pw, id);
            if (errors.Count > 0)
            {
                ShowErrorLabels(errors);
            }
            else
            {
                AdminSummary summary = new AdminSummary();
                summary.Show();
                this.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            //back
            if (home != null)
            {
                home.Show();
                this.Hide();
            }
            else
            {
                home = new HomeScreen();
                home.Show();
                this.Hide();
            }
    }
    }
}
