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
    public partial class CALearnerSearch : Form
    {
        private ReportHandler reportHandler = new ReportHandler();
        public CALearnerSearch()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string emailInput = txtLearnerEmail.Text;

            string result = reportHandler.getAdvisorySession(emailInput);

            if (result != null)
            {
               
                rtbLearnerSearch.Text = result;
            }
            else
            {
                rtbLearnerSearch.Clear();
                MessageBox.Show("Learner not found");
            }

        }

        private void rtbLearnerSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLearnerEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLearnerSearchLogOut_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Close();
        }

        private void exceptionReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdvisorExceptionReport exceptionReportForm = new AdvisorExceptionReport();
            exceptionReportForm.Show();
            this.Close();

        }

        private void learnerSearchToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void summaryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SummaryReport SummaryReportForm = new SummaryReport();
            SummaryReportForm.Show();
            this.Close();
        }
    }
}
