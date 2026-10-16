using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class ProgrammeReqDA
    { 
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public ProgrammeReqDA()
        {
            conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=FuturePathDB;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }


        public void AddProgrammeReq(ProgrammeReq req)
        {
            string sql = "INSERT INTO ProgrammeRequirements (DegPID, SubjectName, MinMark) VALUES (@ProgrammeReq.degreeID, @ProgrammeReq.subjectName, @ProgrammeReq.mark)";

            using(SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ProgrammeReq.degreeID", req.DegreeId);
                cmd.Parameters.AddWithValue("@ProgrammeReq.subjectName", req.SubjectName);
                cmd.Parameters.AddWithValue("@ProgrammeReq.mark", req.Mark);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void DeleteProgrammeReq(int degreeId, string subjectName)
        {
            string sql = "DELETE FROM ProgrammeRequirements WHERE DegreeID = @degreeId AND SubjectName = @subjectName";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@degreeId", degreeId);
                cmd.Parameters.AddWithValue("@subjectName", subjectName);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }
        public List<ProgrammeReq> GetProgrammeReqs(string degreeName)
        {
            int degreeId = DegreeDA.GetDegreeID(degreeName);
            List<ProgrammeReq> programmeReqs = new List<ProgrammeReq>();
            string sql = "SELECT DegreeID, SubjectName, MinGrade FROM ProgrammeRequirements WHERE DegreeID = @DegreeID";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DegreeID", degreeId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProgrammeReq req = new ProgrammeReq(Convert.ToInt16(reader["DegreeID"]), reader["SubjectName"].ToString(), Convert.ToInt32(reader["MinGrade"]));
                        programmeReqs.Add(req);
                    }
                }
                conn.Close();
            }
            return programmeReqs;
        }
    }
}
