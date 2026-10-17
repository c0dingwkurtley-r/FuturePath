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
    public class FacultyDA
    {
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;
        private string connString = "";
        public FacultyDA()
        {
            connection = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=FuturePathDB;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public List<string> readFaculties()
        {
            List<string> faculties = new List<string>();
            string sql = "SELECT FacultyID, FacultyName FROM Faculties ORDER BY FacultyName";

            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                try
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            conn.Open();
                            string facultyDetails = reader["FacultyName"].ToString();
                            faculties.Add(facultyDetails);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error reading faculties: " + ex.Message, ex);
                }
            }

            return faculties;
        }
    }
}
