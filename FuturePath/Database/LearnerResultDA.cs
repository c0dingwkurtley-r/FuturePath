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
            conn = new SqlConnection("Data Source=DESKTOP-0J9K7F2;Initial Catalog=FuturePath;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
=======
            connectionn = new SqlConnection(connString);
>>>>>>> 27f02cec5af0f51357f61b947aaff10923254be6
        }

        public List<LearnerResult> getAllResults(string email)
        {
            List<LearnerResult> results = new List<LearnerResult>();
            sql = "SELECT Subject, Mark FROM LearnerSubject WHERE Email = @Email";

            using(SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using(SqlDataReader reader = new SqlDataReader(cmd))
                {
                    while (reader.Read())
                    {
                        string subject = reader["Subject"].ToString();
                        int mark = Convert.ToInt16(reader["Mark"]);
                        LearnerResult result = new LearnerResult(subject, mark);
                        results.Add(result);

                    }
                }

            }

            return results;
        }

        public bool submitLearnerResult(string email, string subject, int mark)
        {
            bool success = false;

            string sql = @"INSERT INTO LearnerSubject (LearnerEmail, Subject, Mark) VALUES (@email, @subject, @mark) ";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(@"LearnerEmail", email);
                cmd.Parameters.AddWithValue(@"Subject", subject);
                cmd.Parameters.AddWithValue(@"Mark", mark);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public List<LearnerResult> getAllResults(string email)
        {
         
        }


        
    }
}
