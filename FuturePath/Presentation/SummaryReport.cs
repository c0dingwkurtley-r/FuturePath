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
    }
}
