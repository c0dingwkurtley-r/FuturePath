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
        private string connectionString = "";
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public ProgrammeReqDA()
        {
            connection = new SqlConnection(connectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }


        public void AddProgrammeReq(ProgrammeReq req)
        {
            // insert programme requirement
        }


        public void DeleteProgrammeReq(int degreeId, string subjectName)
        {
            //delete programe requirement
            
        }
        public List<ProgrammeReq> GetProgrammeReqs(int degreeId)
        {
            List<ProgrammeReq> programmeReqs = new List<ProgrammeReq>();
            string sql = "SELECT DegreeID, SubjectName, MinGrade FROM ProgrammeRequirements WHERE DegreeID = @DegreeID";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@DegreeID", degreeId);
                connection.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProgrammeReq req = new ProgrammeReq(DegreeID = reader.GetInt32(0),SubjectName = reader.GetString(1), MinGrade = reader.GetString(2));
                        programmeReqs.Add(req);
                    }
                }
                connection.Close();
            }
            return programmeReqs;
        }
    }
}
