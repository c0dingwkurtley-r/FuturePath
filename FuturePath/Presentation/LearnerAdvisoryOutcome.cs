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
    public partial class LearnerAdvisoryOutcome : Form
    {
        private FundingOptions _fundingForm;

        public LearnerAdvisoryOutcome()
        {
            InitializeComponent();
        }

        private void btnFunding_Click(object sender, EventArgs e)
        {
            if (_fundingForm == null || _fundingForm.IsDisposed)
            {
                _fundingForm = new FundingOptions(this);
            }

            _fundingForm.Show();
            this.Hide();
        }
    }
}
