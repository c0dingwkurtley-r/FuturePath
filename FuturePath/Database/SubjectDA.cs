using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class SubjectDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public SubjectDA()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public List<string> ReadSubjects()
        {
            List<string> subjects = new List<string>();
            string sql ="SELECT SubjectName FROM Subjects ORDER BY SubjectName";
            
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    
                    while (reader.Read())
                    {
                        string subject = reader["SubjectName"].ToString();
                        subjects.Add(subject);
                    }
                }
                conn.Close();
            }

            return subjects;
        }
    }
}
