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
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;

        public InterestDA()
        {
            conn = new SqlConnection("");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public LinkedList<string> readInterestQuestion()
        {
            string sql = "SELECT QuestionNumber,InterestCatName, Question FROM InterestQuestion";

            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    questions.AddFirst("Question Number: \tInterest Category Name: \tQuestion");
                    LinkedList<string> questions = new LinkedList<string>();
                    while (reader.Read())
                    {
                        string questionDetails = $"{reader["QuestionNumber"]},\t {reader["InterestCatName"]},\n {reader["Question"]}";
                        questions.AddLast(questionDetails);
                    }
                    conn.Close();
                    return questions;
                }
            }
        }

    }
}
