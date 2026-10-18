using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace FuturePath.Database
{
    public class UserAccountDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;


        public UserAccountDA()
        {
            conn = new SqlConnection("Data Source=DESKTOP-3J9K0F2;Initial Catalog=FuturePath;Integrated Security=True");
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }
        public bool AddLearner(string name, string surname, string email, string password, int grade)
        {
            try
            {
                conn.Open();
                string query = @"INSERT INTO Learners (Name, Surname, Email, Password, Grade) VALUES (@Name, @Surname, @Email, @Password, @Grade)";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Surname", surname);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);
                command.Parameters.AddWithValue("@Grade", grade);

                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    //Console.WriteLine("Learner added successfully.");
                    return true;
                }
                else
                {
                    //Console.WriteLine("Failed to add learner.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        public bool AddLearner(string name, string surname, string email, string password, string school, string province, int grade)
        {
            try
            {
                conn.Open();
                string query = @"INSERT INTO Learners (Name, Surname, Email, Password, School, Province, Grade) VALUES (@Name, @Surname, @Email, @Password, @School, @Province, @Grade)";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Surname", surname);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);
                command.Parameters.AddWithValue("@School", school);
                command.Parameters.AddWithValue("@Province", province);
                command.Parameters.AddWithValue("@Grade", grade);
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    //Console.WriteLine("Learner added successfully.");
                    return true;
                }
                else
                {
                    //Console.WriteLine("Failed to add learner.");
                    return false;

                }
                

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        public Learner VerifyLogin(string email, string password)
        {
            //student login
            string sql = @"SELECT FirstName, Surname, Password, LearnerEmail, Grade, School, Province FROM Learner WHERE Email = @Email";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string storedPassword = reader["Password"].ToString();
                        if (storedPassword == password)
                        {
                            string school = reader["School"] == DBNull.Value ? null : reader["School"].ToString();
                            string province = reader["Province"] == DBNull.Value ? null : reader["Province"].ToString();

                            return new Learner(reader["FirstName"].ToString(), reader["Surname"].ToString(), reader["LearnerEmail"].ToString(),password, school, province, Convert.ToInt32(reader["Grade"]));

                        }
                        else
                        {
                            return null;// wrong password
                        }
                    }
                    else
                    {
                        return null; //user not found
                    }
                }
            }

        }
        public bool VerifyLogin(string email, string id, string password)
        {
            //admin & advisor login
            string sql = @"SELECT Password FROM Admin WHERE Email = @Email AND ID = @ID UNION ALL SELECT Password FROM Advisor WHERE Email = @Email AND ID = @ID";
   
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string storedPassword = reader["Password"].ToString();
                        if (storedPassword == password)
                        {
                            return true;
                        }
                        else
                        {
                            return false;// wrong password
                        }
                    }
                    else
                    {
                        return false; //user not found
                    }
                }
            }

        }
        public bool FindLearner(string email)
        {
            string sql = @"SELECT FirstName, Surname, Password, LearnerEmail, Grade, School, Province FROM Learner WHERE Email = @Email";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        if (reader["LearnerEmail"].ToString() == email)
                        {
                            return true; // Learner exists
                        }

                    }
                    else
                    {
                        return false; // Learner does not exist
                    }

                }
                return false;
            }


        }

    }
}



    
    
    
