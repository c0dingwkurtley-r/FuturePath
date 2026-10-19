using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class ProgrammeReqDA
    {
        private readonly string connStr;

        public ProgrammeReqDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public void AddProgrammeReq(ProgrammeReq req)
        {
         
            string sql = @"INSERT INTO ProgrammeRequirements (DegPID, SubjectName, MinMark)
                           VALUES (@DegreeID, @SubjectName, @MinMark)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
               
                cmd.Parameters.AddWithValue("@DegreeID", req.DegreeId);
                cmd.Parameters.AddWithValue("@SubjectName", req.SubjectName);
                cmd.Parameters.AddWithValue("@MinMark", req.Mark);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProgrammeReq(int degreeId, string subjectName)
        {
            string sql = @"DELETE FROM ProgrammeRequirements
                           WHERE DegreeID = @DegreeId AND SubjectName = @SubjectName";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DegreeId", degreeId);
                cmd.Parameters.AddWithValue("@SubjectName", subjectName);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<ProgrammeReq> GetProgrammeReqs(int degreeId)
        {
            List<ProgrammeReq> programmeReqs = new List<ProgrammeReq>();
            string sql = @"SELECT DegreeID, SubjectName, MinGrade
                           FROM ProgrammeRequirements WHERE DegreeID = @DegreeID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DegreeID", degreeId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        programmeReqs.Add(new ProgrammeReq(
                            Convert.ToInt32(reader["DegreeID"]),
                            reader["SubjectName"].ToString(),
                            Convert.ToInt32(reader["MinGrade"])));
                    }
                }
            }
            return programmeReqs;
        }
    }
}