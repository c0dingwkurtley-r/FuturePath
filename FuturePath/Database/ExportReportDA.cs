using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace FuturePath.Database
{
    public class ExportReportDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public ExportReportDA()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }
        public void SubmitReport(string email)//method to submit report to the database
        {
            
            string sql = @"SELECT SesID FROM AdvisorySession WHERE Email = @Email";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int sesId = Convert.ToInt32(reader["SesID"]);

                        string insertSql = @"INSERT INTO ExportReport (SesID) VALUES (@SesID)";
                        using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@SesID", sesId);
                            insertCmd.ExecuteNonQuery();
                        }


                    }

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
               Console.WriteLine("Error submitting report: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

        }
        


    }
}
