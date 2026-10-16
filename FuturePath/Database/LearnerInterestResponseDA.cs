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
    public class LearnerInterestResponseDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public LearnerInterestResponseDA()
        {
            conn = new SqlConnection("Data Source=DESKTOP-0F7J2A9;Initial Catalog=FuturePath;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public bool SubmitInterestResponse(string email, List<LearnerInterestResponse> responses)
        {
            string sql = "INSERT INTO LearnerInterestResponse (Email, QuestionNum, Response) VALUES (@Email, @QuestionNum, @Response)";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                foreach (LearnerInterestResponse response in responses)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@QuestionNum", response.QuestionNum);
                    cmd.Parameters.AddWithValue("@Response", response.Response);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                return true;
            }
        }


    }
}
