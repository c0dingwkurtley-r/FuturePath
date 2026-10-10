using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class LearnerInterestResponseDA
    {
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public LearnerInterestResponseDA()
        {
            //DB connection
        }

        public void submitInterestResponse(string email, string question, string response)
        {

        }


    }
}
