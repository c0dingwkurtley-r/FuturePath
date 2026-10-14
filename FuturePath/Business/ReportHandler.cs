using FuturePath.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FuturePath.Business
{
    public class ReportHandler
    {
        private AdvisorySessionDA advisorySession = new AdvisorySessionDA();
        private ExportReportDA exportReport = new ExportReportDA();
        private LearnerResultDA learnerResultDA = new LearnerResultDA();
        private string disclaimer = "DISCLAIMER: The requirements used for assessment are provided as examples only and do not represent the official requirements of the university.";
        private string connString = "";
        //Learner search
        public string getAdvisorySession(string email)
        {
            email = email.Trim().ToLower();
            // check the email
            if (email == "")
            {
                throw new ArgumentException("Please enter the learner's email.");
            }
            if (!email.Contains("@") ||
                !(email.EndsWith("gmail.com") || email.EndsWith("icloud.com") ||
                  email.EndsWith("outlook.com") || email.EndsWith("yahoo.com") ||
                  email.EndsWith("hotmail.com")))
            {
                throw new ArgumentException("Email must contain @ and end in gmail.com, icloud.com, outlook.com, yahoo.com or hotmail.com.");
            }

            string details = advisorySession.readSession(email);
            if (details == null)
            {
                return null;
            }
            
            string report = "Advisory Summary\n";
            report += "---------------------------------------------------------------\n";
            report += details + "\n";
            report += "Date generated: " + DateTime.Now.ToString("dd/MM/yyyy") + "\n";
            report += disclaimer;
            return report;
        }





        //Exception report
        public string generateExceptionReport()
        {
            return generateExceptionReport("");
        }

        // Method to fetch sessions table
        private DataTable fetchAllSessions()
        {
            DataTable dt = new DataTable();
            string sql = "SELECT Email, AdvisoryOutcome, FacultyName, PreferredProgramme FROM AdvisorySession"; 
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        try
                        {
                            conn.Open();
                            adapter.Fill(dt);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception("Error reading advisory sessions: " + ex.Message);
                        }
                    }
                }
            }
            return dt;
        }


        public string generateExceptionReport( string eligibility)
        {
            DataTable sessions = fetchAllSessions();
            string notEligibleList = "";
            string moreInfoList = "";
            int notEligibleCount = 0;
            int moreInfoCount = 0;

            if (sessions != null)
            {
                foreach (DataRow row in sessions.Rows)
                {
                    string outcome = row["AdvisoryOutcome"].ToString().ToLower();
                    bool isNotEligible = outcome.Contains("not currently eligible");
                    bool isMoreInfo = outcome.Contains("more information needed");

                    // Skip if not an exception
                    if (!isNotEligible && !isMoreInfo)
                    {
                        continue;
                    }

                    // Apply eligibility filter
                    if (eligibility == "Not Currently Eligible" && !isNotEligible)
                    {
                        continue;
                    }
                    if (eligibility == "More Information Needed" && !isMoreInfo)
                    {
                        continue;
                    }

                    string learnerName = row["Email"].ToString();
                    string line = "        " + learnerName + "\n";

                    if (isNotEligible)
                    {
                        notEligibleList += line;
                        notEligibleCount++;
                    }
                    else
                    {
                        moreInfoList += line;
                        moreInfoCount++;
                    }
                }
            }
            string report = "Learners Not Currently Eligible: Exception Report\n";
            report += "-------------------------------------------------------------------------------------\n";

            if (eligibility == "" || eligibility == "Not Currently Eligible")
            {
                report += "Not currently eligible:\n";
                report += notEligibleList + "\n";
                report += "Total not currently eligible: " + notEligibleCount + "\n";
            }

            if (eligibility == "" || eligibility == "More Information Needed")
            {
                report += "More information needed:\n";
                report += moreInfoList + "\n";
                report += "Total more information needed: " + moreInfoCount + "\n";
            }

            report += "Date generated: " + DateTime.Now.ToString("dd/MM/yyyy");

            return report;
        }

        
        //Summary report
        public string generateAdvisorySummary()
        {
            DataTable sessions = fetchAllSessions();
            int strong = 0;
            int possible = 0;
            int notEligible = 0;
            int totalRows = sessions.Rows.Count;

            //  Sotre the different faculties, how often the faculty is chosen
            string[] facultyNames = new string[totalRows];
            int[] facultyCounts = new int[totalRows];
            int facultySize = 0;

            string[] degreeNames = new string[totalRows];
            int[] degreeCounts = new int[totalRows];
            int degreeSize = 0;

            foreach (DataRow row in sessions.Rows)
            {
                // Count eligibility types
                string outcome = row["AdvisoryOutcome"]?.ToString()?.ToLowerInvariant() ?? "";
                if (outcome.Contains("strong match"))
                {
                    strong++;
                }
                else if (outcome.Contains("possible match"))
                {
                    possible++;
                }
                else if (outcome.Contains("not currently eligible"))
                {
                    notEligible++;
                }

                // Count faculty frequency using arrays
                string faculty = row["FacultyName"]?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(faculty))
                {
                    CountItem(facultyNames, facultyCounts, ref facultySize, faculty);
                }

                // Count degree frequency using arrays
                string degree = row["PreferredProgramme"]?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(degree))
                {
                    CountItem(degreeNames, degreeCounts, ref degreeSize, degree);
                }
            }

            string report = "Degree Interest and Eligibility Report\n";
            report += "---------------------------------------------------------\n";
            report += "Most selected faculties:\n";
            report += GetTopThree(facultyNames, facultyCounts, facultySize);
            report += "Most selected degrees:\n";
            report += GetTopThree(degreeNames, degreeCounts, degreeSize);
            report += "Number of learners classified as 'Strong match': " + strong + "\n";
            report += "Number of learners classified as 'Possible match': " + possible + "\n";
            report += "Number of learners classified as 'Not currently eligible': " + notEligible + "\n";
            report += "Date generated: " + DateTime.Now.ToString("dd/MM/yyyy");
            return report;
        }

        // Helper to increment count if item exists
        private void CountItem(string[] names, int[] counts, ref int size, string value)
        {
            for (int i = 0; i < size; i++)
            {
                if (names[i].Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    counts[i]++;
                    return;
                }
            }
            names[size] = value;
            counts[size] = 1;
            size++;
        }

        // Gets top 3 items without modifying original arrays
        private string GetTopThree(string[] names, int[] counts, int size)
        {
            if (size == 0) return "    No data available\n";

            bool[] used = new bool[size];
            string result = "";
            int limit = Math.Min(3, size);

            for (int rank = 1; rank <= limit; rank++)
            {
                int bestIdx = -1;
                int max = -1;

                for (int i = 0; i < size; i++)
                {
                    if (!used[i] && counts[i] > max)
                    {
                        max = counts[i];
                        bestIdx = i;
                    }
                }

                if (bestIdx == -1) break;

                used[bestIdx] = true;
                result += "    " + rank + ". " + names[bestIdx] + "\n";
            }

            return result;
        }
    }
}
