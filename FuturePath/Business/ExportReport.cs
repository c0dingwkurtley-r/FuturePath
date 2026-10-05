using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal class ExportReport
    {
        private ReportHandler reportHandler;

        public ExportReport()
        {
            reportHandler = new ReportHandler();

        }
        
        public string generateReport(string email)
        {
            string report = "";

            report += "========================================\n";
            report += "          ADVISORY OUTCOME REPORT\n";
            report += "========================================\n\n";

            // Student information
            report += "Student Name:       [Student Name]\n";
            report += "Email:              " + email + "\n";
            report += "Grade:              [Grade]\n";
            report += "Advisory Date:      [Advisory Session Date]\n\n";

            // Advisory summary
            report += "----------------------------------------\n";
            report += "ADVISORY SUMMARY\n";
            report += "----------------------------------------\n\n";

            report += reportHandler.generateAdvisorySummary();

            report += "\n\n";

            // Generation date
            report += "----------------------------------------\n";
            report += "Report Generated:   " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "\n";
            report += "----------------------------------------\n";

            return report;  
        }
    }
}
