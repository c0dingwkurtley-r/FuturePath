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
        private string connString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\amkel\\OneDrive\\Documents\\2nd Year\\Second semester\\INF2011S\\CapStone\\FuturePath\\FuturePathDB.mdf\";Integrated Security=True"; 

        public string getAdvisorySession(string email)
        {
            email = email.Trim().ToLower();
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter the learner's email.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
         
            if (!email.Contains("@"))
            {
                MessageBox.Show("Email must contain @.",
                                "Invalid Email",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return null; 
            }

            
            if (!(email.EndsWith("gmail.com") || email.EndsWith("icloud.com") ||
                  email.EndsWith("outlook.com") || email.EndsWith("yahoo.com") ||
                  email.EndsWith("hotmail.com")))
            {
                MessageBox.Show("Email must end in gmail.com, icloud.com, outlook.com, yahoo.com or hotmail.com.",
                                "Invalid Email Domain",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return null;
            }
            string details = advisorySession.ReadSession(email);
            if (details == null)
            {
                return null;
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Advisory Summary");
            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine(details);
            sb.Append("Date generated: ").AppendLine(DateTime.Now.ToString("dd/MM/yyyy"));
            sb.Append(disclaimer);

            return sb.ToString();
        }

        public string generateExceptionReport()
        {
            return generateExceptionReport("");
        }

        // Filter through outcomes
        private DataTable fetchAllSessions(string filterEligibility = "")
        {
            DataTable dt = new DataTable();
            string sql = "SELECT Email, Summary, PreferredFaculty, PreferredProgramme FROM AdvisorySession";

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
            StringBuilder strongList = new StringBuilder();
            StringBuilder possibleList = new StringBuilder();
            StringBuilder notEligibleList = new StringBuilder();
            StringBuilder moreInfoList = new StringBuilder();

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
                    string line = "        " + learnerName;

                    if (summary.Contains("strong match"))
                    {
                        strongList.AppendLine(line);
                        strongCount++;
                    }
                    else if (summary.Contains("possible match"))
                    {
                        possibleList.AppendLine(line);
                        possibleCount++;
                    }
                    else if (summary.Contains("not currently eligible"))
                    {
                        notEligibleList.AppendLine(line);
                        notEligibleCount++;
                    }
                    else if (summary.Contains("more information needed"))
                    {
                        moreInfoList.AppendLine(line);
                        moreInfoCount++;
                    }
                }
            }

            StringBuilder report = new StringBuilder();
            report.AppendLine("Learners Eligibility Report");
            report.AppendLine("-------------------------------------------------------------------------------------");

            if (eligibility == "Strong Match")
            {
                report.AppendLine("Strong match:")
                      .Append(strongList)
                      .Append("Total strong match: ").AppendLine(strongCount.ToString());
            }
            else if (eligibility == "Possible Match")
            {
                report.AppendLine("Possible match:")
                      .Append(possibleList)
                      .Append("Total possible match: ").AppendLine(possibleCount.ToString());
            }
            else if (eligibility == "Not Currently Eligible")
            {
                report.AppendLine("Not currently eligible:")
                      .Append(notEligibleList)
                      .Append("Total not currently eligible: ").AppendLine(notEligibleCount.ToString());
            }
            else if (eligibility == "More Information Needed")
            {
                report.AppendLine("More information needed:")
                      .Append(moreInfoList)
                      .Append("Total more information needed: ").AppendLine(moreInfoCount.ToString());
            }
            else
            {
                report.AppendLine("Not currently eligible:")
                      .Append(notEligibleList)
                      .Append("Total not currently eligible: ").AppendLine(notEligibleCount.ToString())
                      .AppendLine()
                      .AppendLine("More information needed:")
                      .Append(moreInfoList)
                      .Append("Total more information needed: ").AppendLine(moreInfoCount.ToString());
            }

            report.Append("Date generated: ").Append(DateTime.Now.ToString("dd/MM/yyyy"));

            return report.ToString();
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

            StringBuilder report = new StringBuilder();
            report.AppendLine("Degree Interest and Eligibility Report");
            report.AppendLine("---------------------------------------------------------");
            report.AppendLine("Most selected faculties:");
            report.Append(GetTopThree(facultyNames, facultyCounts, facultySize));
            report.AppendLine("Most selected degrees:");
            report.Append(GetTopThree(degreeNames, degreeCounts, degreeSize));
            report.Append("Number of learners classified as 'Strong match': ").AppendLine(strong.ToString());
            report.Append("Number of learners classified as 'Possible match': ").AppendLine(possible.ToString());
            report.Append("Number of learners classified as 'Not currently eligible': ").AppendLine(notEligible.ToString());
            report.Append("Date generated: ").Append(DateTime.Now.ToString("dd/MM/yyyy"));

            return report.ToString();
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
