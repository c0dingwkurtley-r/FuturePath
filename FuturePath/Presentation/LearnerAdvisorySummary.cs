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
    public partial class LearnerAdvisorySummary : Form
    {
        LearnerAdvisoryOutcome _prevForm;
        AdvisoryHandler _handler;

        public LearnerAdvisorySummary()
        {
            InitializeComponent();
        }

        public LearnerAdvisorySummary(LearnerAdvisoryOutcome prevForm)
        {
            InitializeComponent();
            _prevForm = prevForm;
            _handler = prevForm.Handler;
        }

        private void AdvisorySummary_Load(object sender, EventArgs e)
        {
            tbxLearnerAdvisorySummary.Text = _handler.generateAdvisorySummary();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LearnerAdvisorySummary_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _prevForm.Show();
            this.Hide();
        }
    }
}
