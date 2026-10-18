using FuturePath.Presentation;
using ProjectForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FuturePath
{
    public partial class HomeScreen : Form
    {
        private frmStudentLogin student;
        private AdvisorLogin advisor;
        private AdminLogin admin;
        public HomeScreen()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            if (student == null || student.IsDisposed)
            {
                student = new frmStudentLogin(this);
            }

            student.Show();
            this.Hide();
        }

        private void btnCareerAdvisor_Click(object sender, EventArgs e)
        {
            if (advisor == null || advisor.IsDisposed)
            {
                advisor = new AdvisorLogin(this);
            }

            advisor.Show();
            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            if (admin == null || admin.IsDisposed)
            {
                admin = new AdminLogin(this);
            }

            admin.Show();
            this.Hide();
        }
    }
}
