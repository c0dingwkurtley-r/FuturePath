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
            conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=FuturePathDB;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public LinkedList<string> readFaculties()
        {
            string sql = "SELECT FacultyName FROM Faculty ORDER BY FacultyName";
            LinkedList<string> faculties = new LinkedList<string>();

            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    
                    while (reader.Read())
                    {
                        string facultyDetails = reader["FacultyName"].ToString();
                        faculties.AddLast(facultyDetails);
                    }
                }
                conn.Close();
            }

            return faculties;
        }
    }
}
