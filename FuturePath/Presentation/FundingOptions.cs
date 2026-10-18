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
        private LearnerAdvisorySummary _summaryForm;
        public FundingOptions()
        {
            InitializeComponent();
        }

        public FundingOptions(LearnerAdvisoryOutcome prevForm, LearnerAdvisorySummary summaryForm)
        {
            InitializeComponent();
            _prevForm = prevForm;
            _summaryForm = summaryForm;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _prevForm.Show();
            this.Hide();
        }

        private void btnSummary_Click(object sender, EventArgs e)
        {
            if (_summaryForm == null || _summaryForm.IsDisposed)
            {
                _summaryForm = new LearnerAdvisorySummary(_prevForm);
            }

            _summaryForm.Show();
            this.Hide();
        }
    }
}
