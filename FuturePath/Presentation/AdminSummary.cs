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
    public partial class AdminSummary : Form
    {
        public AdminSummary()
        {
            InitializeComponent();
        }

        private void AdminSummary_Load(object sender, EventArgs e)
        {
            try
            {
                ReportHandler reportHandler = new ReportHandler();

                tbxSummary.Text = reportHandler.generateAdvisorySummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating summary report: " + ex.Message);
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Close();
        }

        private void dataMaintenanceToolStripMenuItem_Click(object sender, EventArgs e)
        {

            DBMaintain DBmaintainForm = new DBMaintain();
            DBmaintainForm.Show();
            this.Close();
        }

        private void exceptionReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminException exceptionReportForm = new AdminException();
            exceptionReportForm.Show();
            this.Close();
        }

        private void learnerSearchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LearnerSearch AdminLearnerSearchForm = new LearnerSearch();
            AdminLearnerSearchForm.Show();
            this.Close();
        }
    }
}
