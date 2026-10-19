using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class LearnerInterestResponseDA
    {
        private readonly string connStr;

        public LearnerInterestResponseDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public bool SubmitInterestResponse(string email, List<LearnerInterestResponse> responses)
        {
            string sql = "INSERT INTO LearnerInterestResponse (Email, QuestionNum, Response) VALUES (@Email, @QuestionNum, @Response)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // One transaction: all answers save, or none do
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (LearnerInterestResponse response in responses)
                            {
                                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@Email", email);
                                    cmd.Parameters.AddWithValue("@QuestionNum", response.QuestionNum);
                                    cmd.Parameters.AddWithValue("@Response", response.Response);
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
                System.Diagnostics.Debug.WriteLine("SubmitInterestResponse error: " + ex.Message);
                return false;
            }
        }

        public List<LearnerInterestResponse> GetLearnerInterestResponse(string email)
        {
            List<LearnerInterestResponse> responses = new List<LearnerInterestResponse>();
            string sql = "SELECT QuestionNum, Response FROM LearnerInterestResponse WHERE Email = @Email";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int questNum = Convert.ToInt32(reader["QuestionNum"]);
                            int responseValue = Convert.ToInt32(reader["Response"]); // stored as integer [-1, 0, 1]

                            responses.Add(new LearnerInterestResponse(questNum, responseValue));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error reading learner interest responses: " + ex.Message, ex);
            }

            return responses;
        }

        public List<InterestQuestion> GetInterestQuestions()
        {
            List<InterestQuestion> questions = new List<InterestQuestion>();
            string sql = @"SELECT QuestionNum, Question, InterestCatName FROM InterestQuestion";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int questNum = Convert.ToInt32(reader["QuestionNum"]);
                            string quest = reader["Question"].ToString();
                            string interest = reader["InterestCatName"].ToString();

                            questions.Add(new InterestQuestion(questNum, quest, interest));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error reading interest questions: " + ex.Message, ex);
            }

            return questions;
        }
    }
}