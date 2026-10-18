using FuturePath.Business;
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
            conn = new SqlConnection("Data Source=DESKTOP-0F7J2A9;Initial Catalog=FuturePath;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public bool SaveSession(AdvisorySession session)
        {
            string sql = @"INSERT INTO AdvisorySession (Email, PreferredProgramme, PreferredFaculty, Summary, FundingChoice, SessionTime) VALUES (@Email, @PreferredProgramme, @PreferredFaculty, @Summary, @FundingChoice, @SessionTime)";
           
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", session.Email);
                cmd.Parameters.AddWithValue("@PreferredProgramme", session.PreferredProgramme);
                cmd.Parameters.AddWithValue("@PreferredFaculty", session.PreferredFaculty);
                cmd.Parameters.AddWithValue("@Summary", session.AdvisoryOutcome);
                cmd.Parameters.AddWithValue("@FundingChoice", session.ShowFunding);
                cmd.Parameters.AddWithValue("@SessionTime", session.SessionDate);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                return true;
            }
        }
        public bool UpdateSession(string email, string advisorySummary, bool fundingInfo)
        {
            string sql = @"UPDATE AdvisorySession SET Summary = @AdvisorySummary, FundingOption = @FundingOption WHERE Email = @Email";
            using(SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Summary", advisorySummary);
                cmd.Parameters.AddWithValue("@FundingOption", fundingInfo);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                return true;
            }
        }

        public string ReadSession(string email)
        {
            string sql = @"SELECT TOP 1 SesID, Email, AdvisorEmail, Summary, SessionTime, PreferredProgramme,FundingInfoFROM AdvisorySession WHERE Email = @Email ORDER BY SessionTime DESC";

            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.Parameters.AddWithValue("@Email", email);

                conn.Open();

                try
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string fundingInfo = reader["FundingInfo"] == DBNull.Value ? "No funding information requested" : reader["FundingInfo"].ToString();
                            var degreeDA = new DegreeDA();
                            string preferredProgramme = reader["PreferredProgramme"] == DBNull.Value ? "Not specified" : degreeDA.GetDegreeName(Convert.ToInt32(reader["PreferredProgramme"]));
                            string advisoryEmail = reader["AdvisorEmail"] == DBNull.Value ? "No Advisor consulted" : reader["AdvisorEmail"].ToString();

                            string sessionDetails =
                                $"Session ID: {reader["SesID"]},\n" +
                                $"Email: {reader["Email"]},\n" + $"Session Time: {reader["SessionTime"].ToString()},\n" +
                                $"Advisory Summary:\n{reader["Summary"]},\n" + $"Preferred Programme: {preferredProgramme},\n" +
                                $"Funding Information:\n{fundingInfo}";

                            return sessionDetails;
                        }
                    }
                }
                finally
                {
                    conn.Close();
                }
            }

            return "No advisory session found for this learner.";
        }
        public AdvisorySession GetAdvisorySession(string email)
        {
            string sql = @"SELECT TOP 1 SesID, Email, AdvisorEmail, Summary, SessionTime, PreferredProgramme, FundingInfo FROM AdvisorySession WHERE Email = @Email ORDER BY SessionTime DESC";
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.Parameters.AddWithValue("@Email", email);
                conn.Open();
                try
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var degreeDA = new DegreeDA();
                            string preferredProgramme = reader["PreferredProgramme"] == DBNull.Value ? "Not specified" : degreeDA.GetDegreeName(Convert.ToInt32(reader["PreferredProgramme"]));
                            string faculty = reader["PreferredFaculty"] == DBNull.Value ? "Not specified" : reader["PreferredFaculty"].ToString();
                            string advisoryEmail = reader["AdvisorEmail"] == DBNull.Value ? "No Advisor consulted" : reader["AdvisorEmail"].ToString();
                            bool fundingInfo = reader["FundingInfo"] != DBNull.Value && Convert.ToBoolean(reader["FundingInfo"]);
                            int sesId = Convert.ToInt32(reader["SesID"]);
                            string Email = reader["Email"].ToString();
                            string AdvisoryOutcome = reader["Summary"].ToString();
                            string PreferredProgramme = preferredProgramme;
                            

                            AdvisorySession session = new AdvisorySession(Email, PreferredProgramme, faculty, AdvisoryOutcome, fundingInfo, Convert.ToDateTime(reader["SessionTime"]));

                            return session;
                        }
                    }
                }
                finally
                {
                    conn.Close();
                }
            }
            return null;
        }



    }
}
