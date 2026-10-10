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
    }
}
