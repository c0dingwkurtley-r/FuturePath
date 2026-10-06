using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class InterestDA
    {
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public InterestDA()
        {
            connection = new SqlConnection("");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public LinkedList<string> readInterestQuestion()
        {
            // Return an empty list to satisfy the method's return type.
            // Replace with real implementation when available.
            return new LinkedList<string>();
        }

    }
}
