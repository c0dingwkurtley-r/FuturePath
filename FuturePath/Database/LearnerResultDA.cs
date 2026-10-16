using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FuturePath.Business;

namespace FuturePath.Database
{
    public class LearnerResultDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        private string connString = "";

        public LearnerResultDA()
        {
<<<<<<< HEAD
            conn = new SqlConnection("Data Source=DESKTOP-0F7J2A9;Initial Catalog=FuturePath;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();

=======
            connectionn = new SqlConnection(connString);
>>>>>>> origin/main
        }

        public bool SubmitLearnerResult(string email, List<LearnerResult> results)
        {   

            string sql = @"INSERT INTO LearnerSubject (LearnerEmail, Subject, Mark) VALUES (@result.LearnerEmail, @result.Subject, @result.Mark)";
            foreach (LearnerResult result in results)
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@subject", result.Subject);
                    cmd.Parameters.AddWithValue("@mark", result.Mark);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return true;

        }

        public List<LearnerInterestResponse> GetLearnerInterestResponse(string email)
        {
            List<LearnerInterestResponse> responses = new List<LearnerInterestResponse>();

            string sql = @"SELECT TOP 10 QuestionNum, Response FROM LearnerInterestResponse WHERE Email = @email ORDER BY ResponseID DESC";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        LearnerInterestResponse response = new LearnerInterestResponse(Convert.ToInt16(reader["QuestionNum"]), Convert.ToInt16(reader["Response"]));
                        responses.Add(response);
                    }
                }
            }
            return responses;
        }

<<<<<<< HEAD
        public List<string> GetLearnerSubjects(string email)
        {
            List<string> subjects = new List<string>();
            string sql = @"SELECT DISTINCT Subject FROM LearnerSubject WHERE Email = @email";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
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

            string sql = @"SELECT Subject, Mark FROM LearnerSubject WHERE Email = @email";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        LearnerResult result = new LearnerResult(reader["Subject"].ToString(), Convert.ToInt16(reader["Mark"]));
                        results.Add(result);
                    }
                }
            }
            return results;
        }


=======

        public List<LearnerResult> getAllResults(string email)
        {
         
        }


        
>>>>>>> origin/main
    }
}
