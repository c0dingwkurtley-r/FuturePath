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
<<<<<<< HEAD
            conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=FuturePathDB;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
=======
            connection = new SqlConnection(connString);
>>>>>>> origin/main
        }

        public List<string> readFaculties()
        {
<<<<<<< HEAD
            string sql = "SELECT FacultyName FROM Faculty ORDER BY FacultyName";
            LinkedList<string> faculties = new LinkedList<string>();
=======
            List<string> faculties = new List<string>();
            string sql = "SELECT FacultyID, FacultyName FROM Faculties ORDER BY FacultyName";
>>>>>>> origin/main

            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                try
                {
<<<<<<< HEAD
                    
                    while (reader.Read())
                    {
                        string facultyDetails = reader["FacultyName"].ToString();
                        faculties.AddLast(facultyDetails);
=======
                    conn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            faculties.Add(reader["FacultyName"].ToString());
                        }
>>>>>>> origin/main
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
