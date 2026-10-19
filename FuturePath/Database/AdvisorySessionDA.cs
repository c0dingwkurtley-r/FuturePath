using FuturePath.Business;
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class AdvisorySessionDA
    {
        // Only the connection STRING is shared. Each method opens and closes its own connection.
        private readonly string connStr;

        public AdvisorySessionDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public bool SaveSession(AdvisorySession session)
        {
            // PreferredProgramme is an INT foreign key to DegreeProgramme.DegPID,
            // but the session object holds the degree NAME, so look up the ID.
            int degreeId = new DegreeDA().GetDegreeID(session.PreferredProgramme);
            if (degreeId == 0)
            {
                System.Diagnostics.Debug.WriteLine("SaveSession: degree not found: " + session.PreferredProgramme);
                return false;
            }

            // Newest recommendation for this learner (SaveRecResult adds a new row each time)
            string sql2 = @"SELECT TOP 1 RecID FROM RecommendationResult WHERE Email = @Email ORDER BY RecID DESC";

            string sql = @"INSERT INTO AdvisorySession (RecID, Email, PreferredProgramme, PreferredFaculty, Summary, FundingChoice, SessionTime)
                           VALUES (@RecID, @Email, @PreferredProgramme, @PreferredFaculty, @Summary, @FundingChoice, @SessionTime)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // RecID is nullable. If there is no recommendation yet, save NULL (0 would break the foreign key).
                    object recId = DBNull.Value;
                    using (SqlCommand cmd2 = new SqlCommand(sql2, conn))
                    {
                        cmd2.Parameters.AddWithValue("@Email", session.Email);
                        object result = cmd2.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            recId = Convert.ToInt32(result);
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@RecID", recId);
                        cmd.Parameters.AddWithValue("@Email", session.Email);
                        cmd.Parameters.AddWithValue("@PreferredProgramme", degreeId);
                        cmd.Parameters.AddWithValue("@PreferredFaculty", (object)session.PreferredFaculty ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Summary", (object)session.AdvisoryOutcome ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@FundingChoice", session.ShowFunding);
                        cmd.Parameters.AddWithValue("@SessionTime", session.SessionDate);

                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("SaveSession error: " + ex.Message);
                return false;
            }
        }

        // Updates the learner's most recent session
        public bool UpdateSession(string email, string advisorySummary, bool fundingInfo)
        {
            string sql = @"UPDATE AdvisorySession
                           SET Summary = @Summary, FundingChoice = @FundingChoice
                           WHERE SesID = (SELECT TOP 1 SesID FROM AdvisorySession
                                          WHERE Email = @Email ORDER BY SessionTime DESC)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Summary", (object)advisorySummary ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FundingChoice", fundingInfo);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public string ReadSession(string email)
        {
            string sql = @"SELECT TOP 1 SesID, Email, Summary, SessionTime, PreferredProgramme, FundingChoice
                           FROM AdvisorySession WHERE Email = @Email ORDER BY SessionTime DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        bool wantsFunding = reader["FundingChoice"] != DBNull.Value && Convert.ToBoolean(reader["FundingChoice"]);
                        string fundingInfo = wantsFunding
                            ? "Funding information requested"
                            : "No funding information requested";

                        string preferredProgramme = ProgrammeName(reader["PreferredProgramme"]);

                        return $"Session ID: {reader["SesID"]},\n" +
                               $"Email: {reader["Email"]},\n" +
                               $"Session Time: {reader["SessionTime"]},\n" +
                               $"Advisory Summary:\n{reader["Summary"]},\n" +
                               $"Preferred Programme: {preferredProgramme},\n" +
                               $"Funding Information:\n{fundingInfo}";
                    }
                }
            }

            return "No advisory session found for this learner.";
        }

        public AdvisorySession GetAdvisorySession(string email)
        {
            string sql = @"SELECT TOP 1 SesID, Summary, SessionTime, PreferredProgramme, PreferredFaculty, FundingChoice
                           FROM AdvisorySession WHERE Email = @Email ORDER BY SessionTime DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string preferredProgramme = ProgrammeName(reader["PreferredProgramme"]);

                        string faculty = reader["PreferredFaculty"] == DBNull.Value
                            ? "Not specified"
                            : reader["PreferredFaculty"].ToString();

                        bool fundingChoice = reader["FundingChoice"] != DBNull.Value && Convert.ToBoolean(reader["FundingChoice"]);
                        string advisoryOutcome = reader["Summary"] == DBNull.Value ? null : reader["Summary"].ToString();
                        DateTime sessionTime = Convert.ToDateTime(reader["SessionTime"]);
                        Learner learner = new UserAccountDA().GetLearner(email);

                        return new AdvisorySession(email, preferredProgramme, faculty, advisoryOutcome, fundingChoice, sessionTime, learner);
                    }
                }
            }
            return null;
        }

        // PreferredProgramme is an INT (degree ID). Returns the degree name, never null.
        private string ProgrammeName(object raw)
        {
            if (raw == null || raw == DBNull.Value)
                return "Not specified";

            return new DegreeDA().GetDegreeName(Convert.ToInt32(raw)) ?? "Not specified";
        }

        public void SaveRecResult(string email, string result)
        {
            string sql = @"INSERT INTO RecommendationResult (Email, Recommendation) VALUES (@Email, @Recommendation)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Recommendation", result);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}