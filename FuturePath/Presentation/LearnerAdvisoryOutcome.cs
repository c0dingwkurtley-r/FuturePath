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
    public partial class LearnerAdvisoryOutcome : Form
    {
        #region Varibles
        private FundingOptions _fundingForm;
        private LearnerAdvisorySummary _summaryForm;
        private FacultyAndDegree _facultyForm;
        private frmStudentLogin _loginForm;
        private AdvisoryHandler _handler;
        #endregion

        #region Properties
        public AdvisoryHandler Handler
        {
            get { return _handler; }
        }
        #endregion
        public LearnerAdvisoryOutcome()
        {
            InitializeComponent();
        }

        public LearnerAdvisoryOutcome(AdvisorySession session, FacultyAndDegree prev)
        {
            InitializeComponent();
            _handler = new AdvisoryHandler(session);
            _facultyForm = prev;
        }
        public LearnerAdvisoryOutcome(AdvisorySession session, frmStudentLogin prev)
        {
            InitializeComponent();
            _handler = new AdvisoryHandler(session);
            _loginForm = prev;
        }
        private void LearnerAdvisoryOutcome_Load(object sender, EventArgs e)
        {
            tbxOutcome.Text = _handler.generateAdvisoryOutcome();
            tbxAlternatives.Text = _handler.generateAlternatives();
            _handler.SaveRecResult();
            _handler.SaveSession();
        }

        private void btnFunding_Click(object sender, EventArgs e)
        {
            if (_fundingForm == null || _fundingForm.IsDisposed)
            {
                _fundingForm = new FundingOptions(this, _summaryForm);
            }
            _handler._advisorySession.ShowFunding = true;
            _fundingForm.Show();
            this.Hide();
        }

        private void btnSummary_Click(object sender, EventArgs e)
        {
            if (_summaryForm == null || _summaryForm.IsDisposed)
            {
                _summaryForm = new LearnerAdvisorySummary(this);
            }

            _summaryForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_facultyForm != null)
            {
                _facultyForm.Show();
                this.Hide();
            }
        }
    }
}
