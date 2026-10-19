using FuturePath.Business;
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace FuturePath.Database
{
    public class UserAccountDA
    {
        // Only the connection STRING is shared. Each method creates its own
        // SqlConnection inside a using block, so it always closes.
        private readonly string connStr;

        public UserAccountDA()
        {
            connStr = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;
        }

        public bool AddLearner(Learner learner)
        {
            // NOTE: check the real column name in the Learner table.
            // SELECTs below use FirstName, so this should probably be FirstName too.
            string query = @"INSERT INTO Learner (FirstName, Surname, LearnerEmail, Password, School, Province, Grade)
                             VALUES (@Name, @Surname, @Email, @Password, @School, @Province, @Grade)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@Name", learner.Name);
                    command.Parameters.AddWithValue("@Surname", learner.Surname);
                    command.Parameters.AddWithValue("@Email", learner.Email);
                    command.Parameters.AddWithValue("@Password", learner.Password);
                    command.Parameters.AddWithValue("@School", (object)learner.SchoolName ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Province", (object)learner.Province ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Grade", learner.Grade);

                    conn.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        // Student login
        public Learner VerifyLogin(string email, string password)
        {
            string sql = @"SELECT FirstName, Surname, Password, LearnerEmail, Grade, School, Province
                           FROM Learner WHERE LearnerEmail = @Email";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null; // user not found

                    string storedPassword = reader["Password"].ToString().Trim();
                    if (storedPassword != password)
                        return null; // wrong password

                    string school = reader["School"] == DBNull.Value ? null : reader["School"].ToString();
                    string province = reader["Province"] == DBNull.Value ? null : reader["Province"].ToString();

                    return new Learner(
                        reader["FirstName"].ToString(),
                        reader["Surname"].ToString(),
                        reader["LearnerEmail"].ToString(),
                        password,
                        school,
                        province,
                        Convert.ToInt32(reader["Grade"]));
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
                    if (!reader.Read())
                        return false; // user not found

                    return reader["Password"].ToString().Trim() == password;
                }
            }
        }

        public bool FindLearner(string email)
        {
            string sql = "SELECT 1 FROM Learner WHERE LearnerEmail = @Email";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read();
                }
            }
        }

        public Learner GetLearner(string email)
        {
            string sql = @"SELECT FirstName, Surname, Password, LearnerEmail, Grade, School, Province
                           FROM Learner WHERE LearnerEmail = @Email";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null; // learner not found

                    string school = reader["School"] == DBNull.Value ? null : reader["School"].ToString();
                    string province = reader["Province"] == DBNull.Value ? null : reader["Province"].ToString();

                    return new Learner(
                        reader["FirstName"].ToString(),
                        reader["Surname"].ToString(),
                        reader["LearnerEmail"].ToString(),
                        reader["Password"].ToString().Trim(),
                        school,
                        province,
                        Convert.ToInt32(reader["Grade"]));
                }
            }
        }
    }
}