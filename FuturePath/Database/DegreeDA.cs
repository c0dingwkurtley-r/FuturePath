using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FuturePath.Business;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace FuturePath.Database
{
    public class DegreeDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public DegreeDA()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }
        public int GetDegreeID(string degreeName)
        {
            string sql = @"SELECT DegPID FROM DegreeProgramme WHERE DegreeName = @DegreeName";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DegreeName", degreeName);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return Convert.ToInt16(reader["DegPID"]);
                    }
                }
                conn.Close();
            }
            return 0;
        }
        public string GetDegreeName(int degreeID)
        {
            string sql = @"SELECT DegreeName FROM DegreeProgramme WHERE DegPID = @DegreeID";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DegreeID", degreeID);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return reader["DegreeName"].ToString();
                    }
                }
                conn.Close();
            }
            return null;
        }

        public List<InterestMapping> GetInterestMaps(string degreeName)
        {
            int degreeID = GetDegreeID(degreeName);
            string sql = @"SELECT InterestCatName FROM DegreeInterestMapping WHERE DegreeID = @DegreeID";

            List<InterestMapping> interestMaps = new List<InterestMapping>();

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DegreeID", degreeID);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        InterestMapping interestMap = new InterestMapping(degreeID, reader["InterestCatName"].ToString());
                        interestMaps.Add(interestMap);
                    }
                }
            }
            return interestMaps;
        }

        public List<DegreeProgramme> ReadDegreeProgramme()
        {
            List<DegreeProgramme> programmes = new List<DegreeProgramme>();

            string sql = @"SELECT DegreeId, DegreeName, Faculty FROM DegreeProgramme";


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

                        programmes.Add(programme);
                    }
                }
            }
            return programmes;
        }

        public List<string> GetDegrees(string faculty)
        {
            string sql;
            List<string> degrees = new List<string>();

            if (faculty.Equals("All"))
            {
                sql = @"SELECT DegreeName FROM DegreeProgramme";
            }
            else
            {
                sql = @"SELECT DegreeName FROM DegreeProgramme WHERE Faculty = @Faculty";
            }

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (faculty != "All")
                {
                    cmd.Parameters.AddWithValue("@Faculty", faculty);
                }
                conn.Open();

                try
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
                finally
                {
                    conn.Close();

                }
            }
            return degrees;
        }

        public List<ProgrammeReq> GetProgrammeReqs(string degreeName)
        {
            int degreeID = GetDegreeID(degreeName);
            string sql = @"SELECT SubjectName, MinMark FROM ProgrammeReq WHERE DegPID = @DegreeID";
            List<ProgrammeReq> requirements = new List<ProgrammeReq>();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    cmd.Parameters.AddWithValue("@DegreeID", degreeID);
                    while (reader.Read())
                    {
                        ProgrammeReq requirement = new ProgrammeReq(degreeID ,reader["SubjectName"].ToString(), Convert.ToInt16(reader["MinMark"]));
                        requirements.Add(requirement);
                    }
                }
            }
            return requirements;
        }
        public List<int> GetInterestDegrees(string interestCategory)
        {
            string sql = @"SELECT DegreeID FROM DegreeInterestMapping WHERE InterestCatName = @InterestCategory";
            List<int> degreeIDs = new List<int>();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@InterestCategory", interestCategory);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int degreeID = Convert.ToInt16(reader["DegreeID"]);
                        degreeIDs.Add(degreeID);
                    }
                }
                conn.Close();
            }
            return degreeIDs;
        }

    }
}
