using System;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class ExportReportDA
    {
        private readonly string connStr;

        public ExportReportDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        // Records an export report for the learner's most recent advisory session
        public void SubmitReport(string email)
        {
            string selectSql = @"SELECT TOP 1 SesID FROM AdvisorySession
                                 WHERE Email = @Email ORDER BY SessionTime DESC";
            string insertSql = @"INSERT INTO ExportReport (SesID) VALUES (@SesID)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    object result;
                    using (SqlCommand cmd = new SqlCommand(selectSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        result = cmd.ExecuteScalar();
                    }

                    if (result == null || result == DBNull.Value)
                        return; // no session for this learner, nothing to report

                    int sesId = Convert.ToInt32(result);

                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@SesID", sesId);
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Visible in Visual Studio's Output window (Console.WriteLine isn't in WinForms)
                System.Diagnostics.Debug.WriteLine("Error submitting report: " + ex.Message);
            }
        }
    }
}