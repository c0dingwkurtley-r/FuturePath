using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class FundingDA
    {
        private readonly string connStr;

        public FundingDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public List<FundingOption> ReadFundingOption(string faculty, int degreeId)
        {
            List<FundingOption> fundingOptions = new List<FundingOption>();

            string sql = @"SELECT DISTINCT fo.FundingID, fo.FundingName, fo.FundingType, fo.EligibilityDescription,
                                  fo.RequiredDocs, fo.ClosingDate, fo.ContactInfo
                           FROM FundingOption fo
                           LEFT JOIN FundingFaculty ff
                               ON fo.FundingID = ff.FundingID
                           LEFT JOIN FundingProgramme fp
                               ON fo.FundingID = fp.FundingID
                           WHERE fo.ActiveStatus = 1
                               AND ((@Faculty IS NOT NULL AND ff.FacultyName = @Faculty)
                                    OR (@DegreeID > 0 AND fp.DegPID = @DegreeID))";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Faculty",
                    string.IsNullOrWhiteSpace(faculty) ? (object)DBNull.Value : faculty);
                cmd.Parameters.AddWithValue("@DegreeID", degreeId);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime closingDate = reader["ClosingDate"] != DBNull.Value ? Convert.ToDateTime(reader["ClosingDate"]) : DateTime.MinValue;
                        fundingOptions.Add(new FundingOption(
                            Convert.ToInt32(reader["FundingID"]),
                            reader["FundingName"].ToString(),
                            reader["FundingType"].ToString(),
                            reader["EligibilityDescription"].ToString(),
                            reader["RequiredDocs"].ToString(),
                            closingDate,
                            reader["ContactInfo"].ToString()));
                    }
                }
            }

            return fundingOptions;
        }
    }
}