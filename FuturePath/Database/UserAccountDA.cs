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
using System.Configuration;

namespace FuturePath.Database
{
    public class UserAccountDA
    {
        private SqlConnection conn;
        private DataSet dataset;
        private SqlDataAdapter adapter;


        public UserAccountDA()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString);
            dataset = new DataSet();
            adapter = new SqlDataAdapter();
        }

        public bool AddLearner(Learner learner)
        {
            try
            {
                conn.Open();
                string query = @"INSERT INTO Learner (Name, Surname, LearnerEmail, Password, School, Province, Grade) VALUES (@Name, @Surname, @Email, @Password, @School, @Province, @Grade)";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Name", learner.Name);
                command.Parameters.AddWithValue("@Surname", learner.Surname);
                command.Parameters.AddWithValue("@Email", learner.Email);
                command.Parameters.AddWithValue("@Password", learner.Password);
                command.Parameters.AddWithValue("@School", learner.SchoolName);
                command.Parameters.AddWithValue("@Province", learner.Province);
                command.Parameters.AddWithValue("@Grade", learner.Grade);
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    //Learner added successfully
                    return true;
                }
                else
                {
                    //Failed to add learner
                    return false;

                }
                

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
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
            string sql = @"SELECT FirstName, Surname, Password, LearnerEmail, Grade, School, Province FROM Learner WHERE LearnerEmail = @Email";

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
        public bool VerifyLogin(string email, string id, string password, string role)
        {
            //admin & advisor login

            string sql;
            if(role.ToLower() == "admin")
            {
                sql = @"SELECT Password FROM Admin WHERE Email = @Email AND AdminID = @ID";
            }
            else if (role.ToLower() == "advisor")
            {
                sql = @"SELECT Password FROM Advisor WHERE Email = @Email AND AdvisorID = @ID";
            }
            else
            {
                throw new ArgumentException("Invalid role specified.");
            }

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
            string sql = @"SELECT FirstName, Surname, Password, LearnerEmail, Grade, School, Province FROM Learner WHERE LearnerEmail = @Email";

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
        public Learner GetLearner(string email)
        {
            string sql = @"SELECT FirstName, Surname, Password, LearnerEmail, Grade, School, Province FROM Learner WHERE LearnerEmail = @Email";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string school = reader["School"] == DBNull.Value ? null : reader["School"].ToString();
                        string province = reader["Province"] == DBNull.Value ? null : reader["Province"].ToString();
                        return new Learner(reader["FirstName"].ToString(), reader["Surname"].ToString(), reader["LearnerEmail"].ToString(), reader["Password"].ToString(), school, province, Convert.ToInt32(reader["Grade"]));
                    }
                    else
                    {
                        return null; // Learner not found
                    }
                }
            }
        }
    }
}



    
    
    
