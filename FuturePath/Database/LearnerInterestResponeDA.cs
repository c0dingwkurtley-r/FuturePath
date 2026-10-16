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
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;
        private string connString = "";
        public LearnerInterestResponseDA()
        {
            connection = new SqlConnection(connString);
            
        }

        public void submitInterestResponse(string email, string question, string response)
        {
            
        }

        //retrieve all questionnaire response for a specific learner by email
        public List<LearnerInterestResponse> GetLearnerInterestResponse(string email)
        {
            List<LearnerInterestResponse> responses = new List<LearnerInterestResponse>();
            string sql = "SELECT QuestNum, Response FROM LearnerInterestResponse WHERE Email = @Email";

            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email );
                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int questNum = Convert.ToInt32(reader["QuestNum"]);
                            int responseValue = Convert.ToInt32(reader["Response"]);// stored as integer[ -1 0, 1]

                            responses.Add(new LearnerInterestResponse(questNum, responseValue));
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error reading learner interest responses: " + ex.Message, ex);
                }
            }

            return responses;
        }

        //retrieves all questionnaire questions along with their linked target interests
        public List<InterestQuestion> GetInterestQuestions()
        {
            List<InterestQuestion> questions = new List<InterestQuestion>();
            string sql = "SELECT QuestNum, Quest, InterestCatName FROM InterestQuestionnaire";

            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int questNum = (int)reader["QuestNum"];
                            string quest = reader["Quest"].ToString();
                            string interest = reader["InterestCatName"].ToString();
                            questions.Add(new InterestQuestion(questNum, quest, interest));
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error reading interest questions: " + ex.Message, ex);
                }
            }

            return questions;
        }




    }
}
