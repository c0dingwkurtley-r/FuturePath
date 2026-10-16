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
    public class DegreeDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public DegreeDA()
        {
            conn = new SqlConnection("");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public List<InterestMapping> readDegreeInterestMap()
        {
            string sql = "SELECT * FROM DegreeInterestMap";

        }

        public List<DegreeProgramme> readDegreeProgramme()
        {
            string sql = "SELECT * FROM ProgrammeReq";
        }


    }
}
