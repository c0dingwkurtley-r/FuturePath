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
        private HomeScreen _home;

        public frmStudentLogin()
        {
            InitializeComponent();
        }

        public frmStudentLogin(HomeScreen home)
        {
            InitializeComponent();
            _home = home;
        }

        private void btnStudentLogin_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void frmStudentLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
