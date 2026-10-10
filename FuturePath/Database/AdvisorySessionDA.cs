using FuturePath.Presentation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class AdvisorySessionDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public AdvisorySessionDA()
        {
            conn = new SqlConnection("");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public void saveSession(string email, string advisoryOutcome, string preferredOutcome, string fundingInfo)
        {
            string sql = "INSERT INTO AdvisorySession (Email, AdvisoryOutcome, PreferredOutcome, FundingInfo) VALUES (@Email, @AdvisoryOutcome, @PreferredOutcome, @FundingInfo)";
           
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@AdvisoryOutcome", advisoryOutcome);
                command.Parameters.AddWithValue("@PreferredOutcome", preferredOutcome);
                command.Parameters.AddWithValue("@FundingInfo", fundingInfo);

                conn.Open();
                command.ExecuteNonQuery();
                conn.Close();
            }
        }

        public string readSession(string email)
        {
            string sql = @"SELECT SessionID, Email, AdvisorEmail, AdvisoryOutcome,SessionDate, PreferredProgramme, FundingInfo FROM AdvisorySession WHERE Email = @Email ORDER BY SessionDate DESC";
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.Parameters.AddWithValue("@Email", email);
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string sessionDetails = $"Session ID: {reader["SessionID"]},\t Email: {reader["Email"]}, \t Advisors Email: {reader["AdvisorEmail"]},\n Advisory Outcome:\n {reader["AdvisoryOutcome"]},\n Session Date: {reader["SessionDate"]},\n Preferred Programme: {reader["PreferredProgramme"]}, \nFunding Information:\n {reader["FundingInfo"]}";
                        return sessionDetails;
                    }
                }
                conn.Close();
            }
        }
    }
}
