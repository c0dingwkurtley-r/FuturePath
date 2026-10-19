using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class FacultyDA
    {
        private readonly string connStr;

        public FacultyDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public List<string> ReadFaculties()
        {
            List<string> faculties = new List<string>();

            // NOTE: check the real table name (Faculties vs Faculty) in SQL Server Object Explorer.
            string sql = @"SELECT FacultyName FROM Faculty ORDER BY FacultyName";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand command = new SqlCommand(sql, conn))
                {
                    conn.Open(); // open BEFORE ExecuteReader, once, not inside the loop
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            faculties.Add(reader["FacultyName"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error reading faculties: " + ex.Message, ex);
            }

            return faculties;
        }
    }
}