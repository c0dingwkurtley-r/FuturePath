using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class ExportReportDA
    {
        private string connectionString = "";    
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public ExportReportDA()
        {
            connection = new SqlConnection(connectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }
        public void SubmitReport(int sesId)
        {
           //method to submit report to the database
        }


    }
}
