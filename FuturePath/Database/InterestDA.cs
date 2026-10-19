using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class InterestDA
    {
        private readonly string connStr;

        public InterestDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public List<string> ReadInterestQuestions()
        {
            string sql = "SELECT Question FROM InterestQuestion ORDER BY QuestionNum";
            List<string> questions = new List<string>();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        questions.Add(reader["Question"].ToString());
                    }
                }
            }

            return questions;
        }

        public int GetQuestionNumber(string question)
        {
            string sql = @"SELECT QuestionNum FROM InterestQuestion WHERE Question = @Question";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.Parameters.AddWithValue("@Question", question);
                conn.Open();

                object result = command.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
            }
        }
    }
}