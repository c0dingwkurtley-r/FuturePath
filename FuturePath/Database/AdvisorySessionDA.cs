using FuturePath.Presentation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class AdvisorySessionDA
    {
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public AdvisorySessionDA()
        {
            //DB connection
        }

        public void saveSession(string email, string advisoryOutcome, string preferredOutcome, string fundingInfo)
        {

        }

        public string readSession(string email)
        {

        }
    }
}
