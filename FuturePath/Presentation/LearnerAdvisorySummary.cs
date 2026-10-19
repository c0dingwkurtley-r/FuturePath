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
using System.IO;
using FuturePath.Database;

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

        private void btnExport_Click(object sender, EventArgs e)
        {
            string email = _handler._advisorySession.Email;
            string export = _handler.generateAdvisorySummary();

            File.WriteAllText($"{email}.txt", export);
            ExportReportDA exportReportDA = new ExportReportDA();

            exportReportDA.SubmitReport(email);
            MessageBox.Show("Summary successfuly exported. You can find the textfile in bin/Debug folder.");
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Close();
        }
    }
}
