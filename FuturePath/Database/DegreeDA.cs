using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public List<InterestMapping> ProgrammeReq readDegreeInterestMap()
        {
            string sql = "SELECT * FROM DegreeInterestMap";

        }

        public List<Programme> readDegreeProgramme()
        {
            string sql = "SELECT * FROM ProgrammeReq";
        }


    }
}
