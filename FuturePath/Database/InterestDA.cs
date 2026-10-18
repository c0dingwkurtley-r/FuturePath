using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class InterestDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public InterestDA()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public List<string> ReadInterestQuestions()
        {
            string sql = "SELECT Question FROM InterestQuestion ORDER BY QuestionNum";
            List<string> questions = new List<string>();

            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                   ;
                    while (reader.Read())
                    {
                        string questionDetails = $"{reader["Question"]}";
                        questions.Add(questionDetails);
                    }
                    conn.Close();
                    return questions;
                }
            }
        }
        
        public int GetQuestionNumber(string question)
        {
            string sql = @"SELECT QuestionNum FROM InterestQuestion WHERE Question = @Question";
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.Parameters.AddWithValue("@Question", question);
                conn.Open();
                int questionNum = Convert.ToInt32(command.ExecuteScalar());
                conn.Close();
                return questionNum;
            }
        }

    }
}
