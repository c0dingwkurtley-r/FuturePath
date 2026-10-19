using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class LearnerResultDA
    {
        private readonly string connStr;

        public LearnerResultDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public bool SubmitLearnerResult(string email, List<LearnerResult> results)
        {
            // NOTE: this inserts into LearnerEmail, but the SELECTs below filter on Email.
            // Check the real column name in the LearnerSubject table.
            string sql = @"INSERT INTO LearnerSubject (LearnerEmail, Subject, Mark)
                           VALUES (@LearnerEmail, @Subject, @Mark)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // One transaction: all results save, or none do
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (LearnerResult result in results)
                            {
                                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@LearnerEmail", email);
                                    cmd.Parameters.AddWithValue("@Subject", result.Subject);
                                    cmd.Parameters.AddWithValue("@Mark", result.Mark);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("SubmitLearnerResult error: " + ex.Message);
                return false;
            }
        }

        public List<LearnerInterestResponse> GetLearnerInterestResponse(string email)
        {
            List<LearnerInterestResponse> responses = new List<LearnerInterestResponse>();

            // NOTE: LearnerInterestResponseDA reads QuestNum here, this one reads QuestionNum.
            // Also TOP 10 returns only the 10 most recent answers.
            string sql = @"SELECT TOP 10 QuestionNum, Response FROM LearnerInterestResponse
                           WHERE Email = @Email ORDER BY ResponseID DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        responses.Add(new LearnerInterestResponse(
                            Convert.ToInt16(reader["QuestionNum"]),
                            Convert.ToInt16(reader["Response"])));
                    }
                }
            }
            return responses;
        }

        public List<string> GetLearnerSubjects(string email)
        {
            List<string> subjects = new List<string>();
            string sql = @"SELECT DISTINCT Subject FROM LearnerSubject WHERE LearnerEmail = @Email";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                // Parameter must be added BEFORE ExecuteReader
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        subjects.Add(reader["Subject"].ToString());
                    }
                }
            }
            return subjects;
        }

        public List<LearnerResult> GetAllResults(string email)
        {
            List<LearnerResult> results = new List<LearnerResult>();
            string sql = @"SELECT Subject, Mark FROM LearnerSubject WHERE LearnerEmail = @Email";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new LearnerResult(
                            reader["Subject"].ToString(),
                            Convert.ToInt16(reader["Mark"])));
                    }
                }
            }
            return results;
        }
    }
}