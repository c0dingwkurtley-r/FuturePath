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
    public partial class SummaryReport : Form
    {
        public SummaryReport()
        {
            InitializeComponent();
        }

        private void SummaryReport_Load(object sender, EventArgs e)
        {
            try
            {
                ReportHandler reportHandler = new ReportHandler();

                rtbSummaryReport.Text = reportHandler.generateAdvisorySummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating summary report: " + ex.Message);
            }

        }

        private void exceptionReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdvisorExceptionReport AdvisorExceptionReportForm = new AdvisorExceptionReport();
            AdvisorExceptionReportForm.Show();
            this.Close();
        }

        private void learnerSearchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CALearnerSearch LearnerSearchForm = new CALearnerSearch();
            LearnerSearchForm.Show();
            this.Close();
        }

        private void btnSummaryReportLogOut_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Close();
        }
    }
}
