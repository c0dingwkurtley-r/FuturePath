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
    public partial class FundingOptions : Form
    {
        private LearnerAdvisoryOutcome _prevForm;
        public FundingOptions()
        {
            InitializeComponent();
        }

        public FundingOptions(LearnerAdvisoryOutcome prevForm)
        {
            InitializeComponent();
            _prevForm = prevForm;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _prevForm.Show();
            this.Hide();
        }
    }
}
