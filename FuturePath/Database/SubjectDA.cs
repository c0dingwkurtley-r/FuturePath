using System;
using System.Collections.Generic;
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
            conn = new SqlConnection("");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public LinkedList<string> readSubjects()
        {
            LinkedList<string> subjects = new LinkedList<string>();
            string sql = "SELECT SubjectID, SubjectName FROM Subjects ORDER BY SubjectName";
            
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    subjects.AddFirst("Subject ID: \tSubject Name");
                    while (reader.Read())
                    {
                        string subjectDetails = $"{reader["SubjectID"]}:\t {reader["SubjectName"]}";
                        subjects.AddLast(subjectDetails);
                    }
                }
                conn.Close();
            }

            return subjects;
        }
    }
}
