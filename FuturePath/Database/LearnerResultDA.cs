using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class LearnerResultDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;


        public LearnerResultDA()
        {
 
            conn = new SqlConnection("Data Source=DESKTOP-0F7J2A9;Initial Catalog=FuturePath;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();


        }

        public bool SubmitLearnerResult(string email, List<LearnerResult> results)
        {

            string sql = @"INSERT INTO LearnerSubject (LearnerEmail, Subject, Mark) VALUES (@result.LearnerEmail, @result.Subject, @result.Mark)";
            foreach (LearnerResult result in results)
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@LearnerEmail", email);
                    cmd.Parameters.AddWithValue("@Subject", result.Subject);
                    cmd.Parameters.AddWithValue("@Mark", result.Mark);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return true;

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataReader reader = new SqlDataReader(cmd))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    while (reader.Read())
                    {
                        string subject = reader["Subject"].ToString();
                        int mark = Convert.ToInt16(reader["Mark"]);
                        LearnerResult result = new LearnerResult(subject, mark);
                        results.Add(result);
                    }
                }
            }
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

        public List<string> GetLearnerSubjects(string email)
        {
            List<string> subjects = new List<string>();
            string sql = @"SELECT DISTINCT Subject FROM LearnerSubject WHERE Email = @Email";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    cmd.Parameters.AddWithValue("@Email", email);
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

            string sql = @"SELECT Subject, Mark FROM LearnerSubject WHERE Email = @Email";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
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

    }
}
