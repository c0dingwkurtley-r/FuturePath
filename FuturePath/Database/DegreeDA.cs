using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using FuturePath.Business;

namespace FuturePath.Database
{
    public class DegreeDA
    {
        // Only the connection STRING is shared. Each method opens and closes its own connection.
        private readonly string connStr;

        public DegreeDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public int GetDegreeID(string degreeName)
        {
            string sql = @"SELECT DegPID FROM DegreeProgramme WHERE DegreeName = @DegreeName";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DegreeName", degreeName);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return Convert.ToInt32(reader["DegPID"]);
                    }
                }
            }
            return 0;
        }

        public string GetDegreeName(int degreeID)
        {
            string sql = @"SELECT DegreeName FROM DegreeProgramme WHERE DegPID = @DegreeID";

            using (SqlConnection conn = new SqlConnection(connStr))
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
            }
            return null;
        }

        public List<InterestMapping> GetInterestMaps(string degreeName)
        {
            int degreeID = GetDegreeID(degreeName);
            string sql = @"SELECT InterestCatName FROM DegreeInterestMapping WHERE DegreeID = @DegreeID";
            List<InterestMapping> interestMaps = new List<InterestMapping>();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DegreeID", degreeID);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        interestMaps.Add(new InterestMapping(degreeID, reader["InterestCatName"].ToString()));
                    }
                }
            }
            return interestMaps;
        }

        public List<DegreeProgramme> ReadDegreeProgramme()
        {
            List<DegreeProgramme> programmes = new List<DegreeProgramme>();

            // NOTE: other methods use DegPID for this table's ID column. Check which is correct.
            string sql = @"SELECT DegreeId, DegreeName, Faculty FROM DegreeProgramme";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        programmes.Add(new DegreeProgramme(
                            Convert.ToInt32(reader["DegreeId"]),
                            reader["DegreeName"].ToString(),
                            reader["Faculty"].ToString()));
                    }
                }
            }
            return programmes;
        }

        public List<string> GetDegrees(string faculty)
        {
            List<string> degrees = new List<string>();
            bool all = faculty.Equals("All");

            string sql = all
                ? @"SELECT DegreeName FROM DegreeProgramme"
                : @"SELECT DegreeName FROM DegreeProgramme WHERE Faculty = @Faculty";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (!all)
                {
                    cmd.Parameters.AddWithValue("@Faculty", faculty);
                }
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        degrees.Add(reader["DegreeName"].ToString());
                    }
                }
            }
            return degrees;
        }

        public List<ProgrammeReq> GetProgrammeReqs(string degreeName)
        {
            int degreeID = GetDegreeID(degreeName);
            string sql = @"SELECT SubjectName, MinMark FROM ProgrammeReq WHERE DegPID = @DegreeID";
            List<ProgrammeReq> requirements = new List<ProgrammeReq>();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                // Parameter must be added BEFORE ExecuteReader
                cmd.Parameters.AddWithValue("@DegreeID", degreeID);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        requirements.Add(new ProgrammeReq(
                            degreeID,
                            reader["SubjectName"].ToString(),
                            Convert.ToInt16(reader["MinMark"])));
                    }
                }
            }
            return requirements;
        }

        public List<int> GetInterestDegrees(string interestCategory)
        {
            string sql = @"SELECT DegreeID FROM DegreeInterestMapping WHERE InterestCatName = @InterestCategory";
            List<int> degreeIDs = new List<int>();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@InterestCategory", interestCategory);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        degreeIDs.Add(Convert.ToInt32(reader["DegreeID"]));
                    }
                }
            }
            return degreeIDs;
        }
    }
}