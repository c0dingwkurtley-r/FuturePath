using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Database
{
    public class UserAccountDA
    {
        private SqlConnection connection;
        private DataSet dataset;
        private SqlDataAdapter adapter;


        public UserAccountDA()
        {
            //DB connection
        }
        public void addLearner(string name, string surname, string email, string password)
        {
            try
            {
                connection = new SqlConnection("Data Source=DESKTOP-3J9K0F2;Initial Catalog=FuturePath;Integrated Security=True");
                connection.Open();
                string query = "INSERT INTO Learners (Name, Surname, Email, Password) VALUES (@Name, @Surname, @Email, @Password)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Surname", surname);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);
             
      
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    Console.WriteLine("Learner added successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to add learner.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public void addLearner(string name, string surname, string email, string password, string school, string province, int grade)
        {
            try
            {
                connection = new SqlConnection("Data Source=DESKTOP-3J9K0F2;Initial Catalog=FuturePath;Integrated Security=True");
                connection.Open();
                string query = "INSERT INTO Learners (Name, Surname, Email, Password, School, Province, Grade) VALUES (@Name, @Surname, @Email, @Password, @School, @Province, @Grade)";
                SqlCommand command = new SqlCommand(query, connection);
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
                    Console.WriteLine("Learner added successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to add learner.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public void verifyLogin(string email, string password)
        {
            try
            {
                connection = new SqlConnection("Data Source=DESKTOP-3J9K0F2;Initial Catalog=FuturePath;Integrated Security=True");
                connection.Open();
                string query = "SELECT COUNT(*) FROM Learners WHERE Email = @Email AND Password = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);
                int count = (int)command.ExecuteScalar();
                if (count > 0)
                {
                    Console.WriteLine("Login successful.");
                }
                else
                {
                    Console.WriteLine("Invalid email or password.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
        public void verifyLogin(string email, string id, string password)
        {
            try
            {
                connection = new SqlConnection("Data Source=DESKTOP-3J9K0F2;Initial Catalog=FuturePath;Integrated Security=True");
                connection.Open();
                string query = "SELECT COUNT(*) FROM Learners WHERE Email = @Email AND ID = @ID AND Password = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@ID", id);
                command.Parameters.AddWithValue("@Password", password);
                int count = (int)command.ExecuteScalar();
                if (count > 0)
                {
                    Console.WriteLine("Login successful.");
                }
                else
                {
                    Console.WriteLine("Invalid email, ID, or password.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

    }
    
}
