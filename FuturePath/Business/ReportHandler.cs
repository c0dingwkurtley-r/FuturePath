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
using System.Configuration;

namespace FuturePath.Business
{
    public class ReportHandler
    {
        private AdvisorySessionDA advisorySession = new AdvisorySessionDA();
        private ExportReportDA exportReport = new ExportReportDA();
        private LearnerResultDA learnerResultDA = new LearnerResultDA();
        private string disclaimer = "DISCLAIMER: The requirements used for assessment are provided as examples only and do not represent the official requirements of the university.";
        private string connString = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;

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
            sb.AppendLine();
            sb.AppendLine(details);
            sb.AppendLine();
            sb.AppendLine("Date generated: " + DateTime.Now.ToString("dd/MM/yyyy"));
            sb.AppendLine();
            sb.AppendLine("DISCLAIMER: The requirements used for assessment are provided as examples only");
            sb.AppendLine("and do not represent the official requirements of the university.");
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
            string sql = @"SELECT s.Email,
                          s.Summary, s.PreferredFaculty,  s.PreferredProgramme AS DegPID,
                          dp.DegreeName AS PreferredProgramme, dp.MinGPA FROM AdvisorySession s LEFT JOIN DegreeProgramme dp ON s.PreferredProgramme = dp.DegPID";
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
            report.AppendLine("LEARNER ELIGIBILITY REPORT");
            report.AppendLine("========================================");
            report.AppendLine();
            if (eligibility == "Strong Match")
            {
                report.AppendLine("STRONG MATCH LEARNERS");
                report.AppendLine("---------------------");
                report.Append(strongList);
                report.AppendLine("Total strong match: " + strongCount);
            }
            else if (eligibility == "Possible Match")
            {
                report.AppendLine("POSSIBLE MATCH LEARNERS");
                report.AppendLine("-----------------------");
                report.Append(possibleList);
                report.AppendLine("Total possible match: " + possibleCount);
            }
            else if (eligibility == "Not Currently Eligible")
            {
                report.AppendLine("NOT CURRENTLY ELIGIBLE LEARNERS");
                report.AppendLine("-------------------------------");
                report.Append(notEligibleList);
                report.AppendLine("Total not currently eligible: " + notEligibleCount);
            }
            else if (eligibility == "More Information Needed")
            {
                report.AppendLine("LEARNERS REQUIRING MORE INFORMATION");
                report.AppendLine("-----------------------------------");
                report.Append(moreInfoList);
                report.AppendLine("Total requiring more information: " + moreInfoCount);
            }
            else
            {
                report.AppendLine("NOT CURRENTLY ELIGIBLE LEARNERS");
                report.AppendLine("-------------------------------");
                report.Append(notEligibleList);
                report.AppendLine("Total not currently eligible: " + notEligibleCount);
                report.AppendLine();
                report.AppendLine("LEARNERS REQUIRING MORE INFORMATION");
                report.AppendLine("-----------------------------------");
                report.Append(moreInfoList);
                report.AppendLine("Total requiring more information: " + moreInfoCount);
            }
            report.AppendLine();
            report.AppendLine("Date generated: " + DateTime.Now.ToString("dd/MM/yyyy"));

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

                string degree = row["PreferredProgramme"]?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(degree))
                {
                    CountItem(degreeNames, degreeCounts, ref degreeSize, degree);
                }
            }

            StringBuilder report = new StringBuilder();
            report.AppendLine("DEGREE INTEREST AND ELIGIBILITY REPORT");
            report.AppendLine("======================================");
            report.AppendLine();
            report.AppendLine("MOST SELECTED FACULTIES");
            report.AppendLine("-----------------------");
            report.Append(GetTopThree(facultyNames, facultyCounts, facultySize));
            report.AppendLine();
            report.AppendLine("MOST SELECTED DEGREES");
            report.AppendLine("---------------------");
            report.Append(GetTopThree(degreeNames, degreeCounts, degreeSize));
            report.AppendLine();
            report.AppendLine("LEARNER ELIGIBILITY SUMMARY");
            report.AppendLine("---------------------------");
            report.AppendLine("Strong match: " + strong);
            report.AppendLine("Possible match: " + possible);
            report.AppendLine("Not currently eligible: " + notEligible);
            report.AppendLine();
            report.AppendLine("Date generated: " + DateTime.Now.ToString("dd/MM/yyyy"));
            return report.ToString();
        }

        
        private void CountItem(string[] names, int[] counts, ref int size, string value)
        {
            string trimmedValue = value == null ? "" : value.Trim();
            for (int i = 0; i < size; i++)
            {
                if (names[i].Equals(trimmedValue, StringComparison.OrdinalIgnoreCase))
                {
                    counts[i]++;
                    return;
                }
            }
            names[size] = trimmedValue;
            counts[size] = 1;
            size++;
        }

      
        private string GetTopThree(string[] names, int[] counts, int size)
        {
            if (size == 0) return "No data available" + Environment.NewLine;

            bool[] used = new bool[size];
            StringBuilder result = new StringBuilder();
            int limit = Math.Min(3, size);
            int currentRank = 1;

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

                bool alreadyAdded = false;
                for (int j = 0; j < size; j++)
                {
                    if (used[j] && names[j].Equals(names[bestIdx], StringComparison.OrdinalIgnoreCase))
                    {
                        alreadyAdded = true;
                        break;
                    }
                }

         
                used[bestIdx] = true;

               
                if (alreadyAdded)
                {
                    rank--;
                    continue;
                }

                result.AppendLine(currentRank + ". " + names[bestIdx] );
                currentRank++;
            }

            if (result.Length == 0)
            {
                return "No data available" + Environment.NewLine;
            }

            return result.ToString();
        }
    }
}
