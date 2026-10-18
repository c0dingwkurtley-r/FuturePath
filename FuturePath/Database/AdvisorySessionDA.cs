using FuturePath.Business;
using FuturePath.Presentation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class AdvisorySessionDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public AdvisorySessionDA()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public bool SaveSession(AdvisorySession session)
        {
            try
            {
                conn.Open();

                string sql2 = @"SELECT RecID FROM RecommendationResult WHERE Email = @Email";
                
               int recId;

                using (SqlCommand cmd2 = new SqlCommand(sql2, conn))
                {
                    cmd2.Parameters.AddWithValue("@Email", session.Email);

                    object result = cmd2.ExecuteScalar();
            
                    recId = Convert.ToInt32(result);
        
                }

                string sql = @"INSERT INTO AdvisorySession (RecID, Email, PreferredProgramme, PreferredFaculty, Summary, FundingChoice, SessionTime) VALUES (@RecID, @Email, @PreferredProgramme, @PreferredFaculty, @Summary, @FundingChoice, @SessionTime)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RecID", recId);
                    cmd.Parameters.AddWithValue("@Email", session.Email);
                    cmd.Parameters.AddWithValue("@PreferredProgramme", (object)session.PreferredProgramme ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PreferredFaculty", (object)session.PreferredFaculty ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Summary", (object)session.AdvisoryOutcome ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FundingChoice", session.ShowFunding);
                    cmd.Parameters.AddWithValue("@SessionTime", session.SessionDate);

                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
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
            
            string sql = @"SELECT TOP 1 SesID, AdvisorEmail, Summary, SessionTime, PreferredProgramme, FundingInfo FROM AdvisorySession WHERE Email = @Email ORDER BY SessionTime DESC";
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
                            string AdvisoryOutcome = reader["Summary"].ToString();
                            string PreferredProgramme = preferredProgramme;
                            Learner learner = new UserAccountDA().GetLearner(email);

                            AdvisorySession session = new AdvisorySession(email, PreferredProgramme, faculty, AdvisoryOutcome, fundingInfo, Convert.ToDateTime(reader["SessionTime"]), learner);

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
        public void SaveRecResult(string email, string result)
        {
            string sql = @"INSERT INTO RecommendationResult (Email, Recommendation) VALUES (@Email, @Recommendation)";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Recommendation", result);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }



    }
}
