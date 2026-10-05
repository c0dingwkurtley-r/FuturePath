using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class LearnerResultDA
    {
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public LearnerResultDA()
        {
            //DB connection
        }

        public void submitLearnerResult(string email, string subject, int mark)
        {

        }

    }
}
