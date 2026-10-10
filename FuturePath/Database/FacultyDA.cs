using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class FacultyDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public FacultyDA()
        {
            conn = new SqlConnection("");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public LinkedList<string> readFaculties()
        {
            string sql = "SELECT FacultyID, FacultyName FROM Faculties ORDER BY FacultyName";
            LinkedList<string> faculties = new LinkedList<string>();

            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    faculties.AddFirst("Faculty ID: \tFaculty Name");
                    while (reader.Read())
                    {
                        string facultyDetails = $"{reader["FacultyID"]},\t {reader["FacultyName"]}";
                        faculties.AddLast(facultyDetails);
                    }
                }
                conn.Close();
            }

            return faculties;
        }
    }
}
