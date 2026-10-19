using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class SubjectDA
    {
        private readonly string connStr;

        public SubjectDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public List<string> ReadSubjects()
        {
            List<string> subjects = new List<string>();
            string sql = "SELECT SubjectName FROM Subject ORDER BY SubjectName";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        subjects.Add(reader["SubjectName"].ToString());
                    }
                }
            }

            return subjects;
        }
    }
}