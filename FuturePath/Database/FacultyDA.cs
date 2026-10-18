using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FuturePath.Business;
using System.Configuration;

namespace FuturePath.Database
{
    public class FacultyDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;
        public FacultyDA()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public List<string> ReadFaculties()
        {
            List<string> faculties = new List<string>();
            string sql = @"SELECT FacultyName FROM Faculties ORDER BY FacultyName";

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
