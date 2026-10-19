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
    public partial class AdminException : Form
    {
        private ReportHandler reportHandler = new ReportHandler();
        public AdminException()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Close();
        }

        private void LoadReport(string eligibility)
        {
            string reportText = reportHandler.generateExceptionReport(eligibility);
            tbxException.Text = reportText;
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {

            cmbGrade.SelectedIndex = -1;
            cmbEligibility.SelectedIndex = -1;
            LoadReport("");
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string selectedGrade = cmbGrade.SelectedItem != null ? cmbGrade.SelectedItem.ToString() : "";
            string selectedEligibility = cmbEligibility.SelectedItem != null ? cmbEligibility.SelectedItem.ToString() : "";

            LoadReport(selectedEligibility);
        }

        private void AdminException_Load(object sender, EventArgs e)
        {
            cmbGrade.Items.Clear();
            cmbGrade.Items.Add("Grade 11");
            cmbGrade.Items.Add("Grade 12");
            cmbEligibility.Items.Clear();
            cmbEligibility.Items.Add("Not Currently Eligible");
            cmbEligibility.Items.Add("More Information Needed");
            LoadReport("");
        }

        private void exceptionReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminException AdminExceptionReportForm = new AdminException();
            AdminExceptionReportForm.Show();
            this.Close();
        }

        private void learnerSearchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LearnerSearch AdminLearnerSearchForm = new LearnerSearch();
            AdminLearnerSearchForm.Show();
            this.Close();
        }

        private void databaseMaintenanceToolStripMenuItem_Click(object sender, EventArgs e)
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
