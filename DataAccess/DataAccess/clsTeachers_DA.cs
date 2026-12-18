using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public static class clsTeachers_DA
    {
        public static bool GetTeacherInfoByTeacherID(int TeacherID, ref int User_ID, ref string FirstNamr,
           ref string LastName, ref string Subject, ref string Phone, ref string Email,ref string ImagePath)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "select * from Teachers where TeacherID = @TeacherID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TeacherID", TeacherID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    User_ID = (int)reader["User_ID"];
                    FirstNamr = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    Subject = (string)reader["Subject"];
                    Phone = (string)reader["Phone"];
                    Email = (string)reader["Email"];
                    ImagePath =  (DBNull.Value == reader["ImagePath"]) ? string.Empty :  (string)reader["ImagePath"];

                    reader.Close();
                }
                else { IsFound = false; }
            }
            catch (Exception) { IsFound = false; }
            finally { connection.Close(); }
            return IsFound;
        }
        public static int AddNewTeacher(int User_ID, string Firstname, string Lastname, string Subject,
            string Phone, string Email, string ImagePath)
        {
            int ID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "insert into Teachers (User_ID,FirstName,LastName,Subject,Phone,Email,ImagePath) " +
                "values (@User_ID,@FirstName,@LastName,@Subject,@Phone,@Email,@ImagePath) select SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@User_ID", User_ID);
            command.Parameters.AddWithValue("@FirstName", Firstname);
            command.Parameters.AddWithValue("@LastName", Lastname);
            command.Parameters.AddWithValue("@Subject", Subject);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@ImagePath", string.IsNullOrWhiteSpace(ImagePath) ? (object)DBNull.Value : ImagePath);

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
        public static bool UpdateTeacherByTeacherID(int TeacherID, string FirstName, string LastName, string Subject,
            string Phone, string Email, string ImagePath)
        {
            bool success = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "update Teachers set FirstName =  @FirstName , LastName = @LastName , Subject = @Subject ," +
                " Phone = @Phone , Email = @Email , ImagePath = @ImagePath where TeacherID=@TeacherID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TeacherID", TeacherID);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Subject", Subject);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);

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

        public static DataTable GetAllTeacherswithUsername()
        {
            DataTable dataTable = new DataTable();

            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = " select * from Teachers_Users_details";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dataTable.Load(reader);
                }
            }
            catch (Exception) { dataTable = null; }
            finally { connection.Close(); }
            return dataTable;
        }

        public static bool DeleteTeacherByTeacherID(int TeacherID)
        {
            bool success = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "delete from Teachers where TeacherID = @TeacherID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherID", TeacherID);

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

        public static int GetUserIDByTeacherID(int TeacherID)
        {
            int User_ID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "select Teachers.User_ID from Teachers where TeacherID = @TeacherID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TeacherID", TeacherID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    User_ID = Convert.ToInt32(result);
                }
            }
            catch (Exception) { User_ID = -1; }
            finally { connection.Close(); }
            return User_ID;
        }

        public static int GetTeacherIDbyUser_ID(int User_ID)
        {
            int TeacherID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "select Teachers.TeacherID from Teachers " +
                "  where Teachers.User_ID = @User_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@User_ID", User_ID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    TeacherID = Convert.ToInt32(result);
                }
            }
            catch (Exception) { TeacherID = -1; }
            finally { connection.Close(); }
            return TeacherID;
        }

        public static DataTable GetAllClasses()
        {
            DataTable dataTable = new DataTable();

            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "select * from Classes";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dataTable.Load(reader);
                }

                reader.Close();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return dataTable;
        }
        public static string GetNameTeacherByUser_ID(int UserId)
        {
            string Name = "";
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "select FirstName +'-'+ LastName as Name from Teachers where Teachers.User_ID = @User_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@User_ID", UserId);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    Name = result.ToString();
                }
            }
            catch (Exception) { Name = ""; }
            finally { connection.Close(); }
            return Name;
        }

        public static string GetImagePathByUser_ID(int UserId)
        {
            string ImagePath = "";
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "select ImagePath from Teachers where Teachers.User_ID = @User_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@User_ID", UserId);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    ImagePath = result.ToString();
                }
            }
            catch (Exception) { ImagePath = ""; }
            finally { connection.Close(); }
            return ImagePath;
        }
    }


}
