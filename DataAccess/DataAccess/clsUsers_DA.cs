using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public static class clsUsers_DA
    {
        public static bool GetUserInfoByUserID(int UserID, ref string UserName, ref string password, ref byte Role)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "select * from Users where UserID = @UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    UserName = (string)reader["Username"];
                    password = (string)reader["Password"];
                    Role = (byte)reader["Role"];
                }
                else { isFound = false; }

                reader.Close();
            }
            catch (Exception) { isFound = false; }
            finally { connection.Close(); }

            return isFound;
        }
        public static bool GetUserinfoByUsername_Password(ref int UserID, string UserName, string Password, ref byte Role)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "select UserID,Role from Users where UserName = @UserName and Password = @Password";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    UserID = (int)reader["UserID"];
                    Role = (byte)reader["Role"];
                }
                else { isFound = false; }

                reader.Close();
            }
            catch (Exception) { isFound = false; }
            finally { connection.Close(); }

            return isFound;
        }
        public static int AddNewUser(string username, string password, byte Role)
        {
            int ID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "insert into Users (Username,Password,Role) values (@Username,@Password,@Role) select SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Password", password);
            command.Parameters.AddWithValue("@Role", Role);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    int.TryParse(result.ToString(), out ID);
                }
            }
            catch (Exception)
            { }
            finally { connection.Close(); }

            return ID;
        }
        public static bool UpdateUserByUserID(int  UserID , string Username,string password,byte Role)
        {
            bool success= false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "update Users set Username =  @Username , password = @password , Role = @Role where UserID=@UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@Username", Username);
            command.Parameters.AddWithValue("@password", password);
            command.Parameters.AddWithValue("@Role",Role);

            try
            {
                connection.Open();

                int Rowaffected = command.ExecuteNonQuery();
                success = (Rowaffected > 0);
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return success;
        }
        public static bool DeleteUserByUserID(int UserID)
        {
            bool success = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "delete from Users where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                int Rowaffected = command.ExecuteNonQuery();
                success = (Rowaffected > 0);
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return success;
        }


    }
}
