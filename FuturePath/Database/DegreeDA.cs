using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FuturePath.Business;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class DegreeDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public DegreeDA()
        {
            conn = new SqlConnection("");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }
        public int GetDegreeID(string degreeName)
        {
            string sql = @"SELECT DegreeID from Degrees WHERE DegreeName = @degreeName";
            using(SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using(SqlDataReader reader = new SqlDataReader(cmd))
                {
                    int = Convert.ToInt16(reader[DegreeID]);

                }
            }
        }

        public List<InterestMapping> GetInterestMaps(string degreeName)
        {

            string sql = @"SELECT DegreeId, ";
        }

        public List<DegreeProgramme> ReadDegreeProgramme()
        {
            List<DegreeProgramme> programmes = new List<DegreeProgramme>();

            string sql = @"SELECT DegreeId, DegreeName, Faculty, IsActive
                   FROM DegreeProgramme";

           
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DegreeProgramme programme = new DegreeProgramme(
                        Convert.ToInt32(reader["DegreeId"]),
                        reader["DegreeName"].ToString(),
                        reader["Faculty"].ToString()
                        );

                        programme.IsActive = Convert.ToBoolean(reader["IsActive"]);

                        programmes.Add(programme);
                    }
                }
            }
            return programmes;
        }

        public List<string> GetDegrees(string faculty)
        {
            string sql = @"SELECT DegreeName from Degrees WHERE Faculty = @faculty";

            List<string
                > degrees;
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string degreeName = reader["DegreeName"].ToString();
                        degrees.Add(degreeName);
                    }
                }

            }
            return degrees;
        }
    }
}
