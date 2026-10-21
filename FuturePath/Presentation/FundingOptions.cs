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
    public partial class FundingOptions : Form
    {
        #region Variables
        private LearnerAdvisoryOutcome _prevForm;
        private LearnerAdvisorySummary _summaryForm;
        private AdvisoryHandler _handler;
        #endregion
        public FundingOptions()
        {
            InitializeComponent();
        }

        public FundingOptions(LearnerAdvisoryOutcome prevForm, LearnerAdvisorySummary summaryForm)
        {
            InitializeComponent();
            _prevForm = prevForm;
            _summaryForm = summaryForm;
            _handler = prevForm.Handler;
            _handler._advisorySession.ShowFunding = true;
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

        private void FundingOptions_Load(object sender, EventArgs e)
        {
            StringBuilder fundingOptions = new StringBuilder();
            List<string> options = _handler.getFundingOptions();

            if (options.Count > 0)
            {
                foreach (string option in options)
                {
                    fundingOptions.AppendLine(option);
                    fundingOptions.AppendLine("---------------------------------------------------------");
                }
            } else
            {
                fundingOptions.Append("No funding options available for your preferred choices.");
            }
            tbxFunding.Text = fundingOptions.ToString();
        }
    }
}
