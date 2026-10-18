using FuturePath;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectForms
{
    public partial class AdminLogin : Form
    {
        private HomeScreen _home;

        public AdminLogin()
        {
            InitializeComponent();
        }

        public AdminLogin(HomeScreen home)
        {
            InitializeComponent();
            _home = home;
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            _home.Show();
            this.Hide();
        }
    }
}
