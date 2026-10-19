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
    public partial class LearnerSearch : Form
    {
        private ReportHandler reportHandler = new ReportHandler();
        public LearnerSearch()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string emailInput = txtSearch.Text;

            string result = reportHandler.getAdvisorySession(emailInput);

            if (result != null)
            {

                tbxLearnerSearch.Text = result;
            }
            else
            {
                tbxLearnerSearch.Clear();
                MessageBox.Show("Learner not found");
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Close();
        }

        private void exceptionReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminException exceptionReportForm = new AdminException();
            exceptionReportForm.Show();
            this.Close();
        }

        private void dataMaintenanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DBMaintain DBmaintainForm = new DBMaintain();
            DBmaintainForm.Show();
            this.Close();
        }

        private void summaryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminSummary AdminSummaryForm = new AdminSummary();
            AdminSummaryForm.Show();
            this.Close();
        }
    }
}
