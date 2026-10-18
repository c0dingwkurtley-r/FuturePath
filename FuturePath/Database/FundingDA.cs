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

            string sql = @"SELECT DISTINCT fo.FundingOptionID,fo.FundingName,fo.FundingType,fo.Eligibility,fo.RequiredDocuments,fo.ClosingDate,fo.ContactInfo
            FROM FundingOption fo
            LEFT JOIN FundingFaculty ff
                ON fo.FundingOptionID = ff.FundingID
            LEFT JOIN FundingProgramme fp
                ON fo.FundingOptionID = fp.FundingID
            WHERE fo.IsActive = 1
                AND ((@Faculty IS NOT NULL AND ff.Faculty = @Faculty) OR (@DegreeID > 0 AND fp.DegreeID = @DegreeID))";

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
                                Convert.ToInt32(reader["FundingOptionID"]),
                                reader["FundingName"].ToString(),
                                reader["FundingType"].ToString(),
                                reader["Eligibility"].ToString(),
                                reader["RequiredDocuments"].ToString(),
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
