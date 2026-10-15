using FuturePath.Presentation;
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
    public class FundingDA
    {
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public FundingDA()
        {
            //DB connection
        }

        public List<FundingOption> ReadFundingOption(string faculty, int degreeId)
        {

        }

    }
}
