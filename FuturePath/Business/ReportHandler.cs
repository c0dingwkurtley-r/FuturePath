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

        public string getAdvisorySession(string email)
        {
            email = email.Trim().ToLower();
            if (string.IsNullOrEmpty(email))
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
            string details = advisorySession.ReadSession(email);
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

        public string generateExceptionReport()
        {
            return generateExceptionReport("");
        }

        // Filter through outcomes
        private DataTable fetchAllSessions(string filterEligibility = "")
        {
            DataTable dt = new DataTable();
            string sql = "SELECT Email, Summary, PreferredFaculty, PreferredProgram FROM AdvisorySession";

            if (filterEligibility == "Strong Match")
            {
                sql += " WHERE Summary LIKE '%Strong match%'";
            }
            else if (filterEligibility == "Possible Match")
            {
                sql += " WHERE Summary LIKE '%Possible match%'";
            }
            else if (filterEligibility == "Not Currently Eligible")
            {
                sql += " WHERE Summary LIKE '%Not Currently Eligible%'";
            }
            else if (filterEligibility == "More Information Needed")
            {
                sql += " WHERE Summary LIKE '%More Information Needed%'";
            }
            else if (filterEligibility == "")
            {
                // Default report
                sql += " WHERE Summary LIKE '%Not Currently Eligible%' OR Summary LIKE '%More Information Needed%'";
            }

           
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

        public string generateExceptionReport(string eligibility)
        {
            DataTable sessions = fetchAllSessions(eligibility);

            string strongList = "";
            string possibleList = "";
            string notEligibleList = "";
            string moreInfoList = "";

            int strongCount = 0;
            int possibleCount = 0;
            int notEligibleCount = 0;
            int moreInfoCount = 0;

            if (sessions != null)
            {
                foreach (DataRow row in sessions.Rows)
                {
                    string summary = row["Summary"]?.ToString()?.ToLower() ?? "";
                    string learnerName = row["Email"]?.ToString() ?? "";
                    string line = "        " + learnerName + "\n";

                    if (summary.Contains("strong match"))
                    {
                        strongList += line;
                        strongCount++;
                    }
                    else if (summary.Contains("possible match"))
                    {
                        possibleList += line;
                        possibleCount++;
                    }
                    else if (summary.Contains("not currently eligible"))
                    {
                        notEligibleList += line;
                        notEligibleCount++;
                    }
                    else if (summary.Contains("more information needed"))
                    {
                        moreInfoList += line;
                        moreInfoCount++;
                    }
                }
            }

            string report = "Learners Eligibility Report\n";
            report += "-------------------------------------------------------------------------------------\n";

            if (eligibility == "Strong Match")
            {
                report += "Strong match:\n" + strongList + "\nTotal strong match: " + strongCount + "\n";
            }
            else if (eligibility == "Possible Match")
            {
                report += "Possible match:\n" + possibleList + "\nTotal possible match: " + possibleCount + "\n";
            }
            else if (eligibility == "Not Currently Eligible")
            {
                report += "Not currently eligible:\n" + notEligibleList + "\nTotal not currently eligible: " + notEligibleCount + "\n";
            }
            else if (eligibility == "More Information Needed")
            {
                report += "More information needed:\n" + moreInfoList + "\nTotal more information needed: " + moreInfoCount + "\n";
            }
            else
            {
                
                report += "Not currently eligible:\n" + notEligibleList + "\nTotal not currently eligible: " + notEligibleCount + "\n\n";
                report += "More information needed:\n" + moreInfoList + "\nTotal more information needed: " + moreInfoCount + "\n";
            }

            report += "Date generated: " + DateTime.Now.ToString("dd/MM/yyyy");

            return report;
        }

       
        public string generateAdvisorySummary()
        {
            DataTable sessions = fetchAllSessions("ALL");
            int strong = 0;
            int possible = 0;
            int notEligible = 0;
            int totalRows = sessions.Rows.Count;

            string[] facultyNames = new string[totalRows];
            int[] facultyCounts = new int[totalRows];
            int facultySize = 0;

            string[] degreeNames = new string[totalRows];
            int[] degreeCounts = new int[totalRows];
            int degreeSize = 0;

            foreach (DataRow row in sessions.Rows)
            {
                string summary = row["Summary"]?.ToString()?.ToLowerInvariant() ?? "";
                if (summary.Contains("strong match"))
                {
                    strong++;
                }
                else if (summary.Contains("possible match"))
                {
                    possible++;
                }
                else if (summary.Contains("not currently eligible"))
                {
                    notEligible++;
                }

                string faculty = row["PreferredFaculty"]?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(faculty))
                {
                    CountItem(facultyNames, facultyCounts, ref facultySize, faculty);
                }

                string degree = row["PreferredProgram"]?.ToString()?.Trim() ?? "";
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
