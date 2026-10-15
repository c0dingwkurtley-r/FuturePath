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
    public class LearnerResultDA
    {
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        private string connString = "";

        public LearnerResultDA()
        {
            connectionn = new SqlConnection(connString);
        }

        public void submitLearnerResult(string email, string subject, int mark)
        {

        }


        public List<LearnerResult> getAllResults(string email)
        {
         
        }


        
    }
}
