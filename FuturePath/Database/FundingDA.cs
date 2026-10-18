using FuturePath.Business;
using FuturePath.Presentation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class FundingDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public FundingDA()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();

        }

        public List<FundingOption> ReadFundingOption(string faculty, int degreeId)
        {
            List<FundingOption> fundingOptions = new List<FundingOption>();

            string sql = @"SELECT DISTINCT fo.FundingID,fo.FundingName,fo.FundingType,fo.EligibilityDescription,fo.RequiredDocs,fo.ClosingDate,fo.ContactInfo
            FROM FundingOption fo
            LEFT JOIN FundingFaculty ff
                ON fo.FundingID = ff.FundingID
            LEFT JOIN FundingProgramme fp
                ON fo.FundingID = fp.FundingID
            WHERE fo.IsActive = True
                AND ((@Faculty IS NOT NULL AND ff.FacultyName = @Faculty) OR (@DegreeID > 0 AND fp.DegPID = @DegreeID))";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Faculty",string.IsNullOrWhiteSpace(faculty) ? (object)DBNull.Value : faculty);
                cmd.Parameters.AddWithValue("@DegreeID", degreeId);

                conn.Open();

                try
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            FundingOption fundingOption = new FundingOption(
                                Convert.ToInt32(reader["FundingID"]),
                                reader["FundingName"].ToString(),
                                reader["FundingType"].ToString(),
                                reader["EligibilityDescription"].ToString(),
                                reader["RequiredDocs"].ToString(),
                                Convert.ToDateTime(reader["ClosingDate"]),
                                reader["ContactInfo"].ToString()
                            );

                            fundingOptions.Add(fundingOption);
                        }
                    }
                }
                finally
                {
                    conn.Close();
                }
            }

            return fundingOptions;
        }

    

    }
}
