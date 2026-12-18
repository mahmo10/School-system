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
    public static class clsStudents_DA
    {
        public static bool GetStudentinfoByID(int StudentID, ref string FirstName, ref string MidName, ref string LastName,
          ref int ClassID, ref int Academic_Num, ref string Phone)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "select * from Students where StudentID = @StudentID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentID", StudentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    FirstName = (string)reader["FirstName"];
                    MidName = (string)reader["MidName"];
                    LastName = (string)reader["LastName"];
                    ClassID = (int)reader["Class_ID"];
                    Academic_Num = (int)reader["Academic_Num"];
                    Phone = (string)reader["Phone"];

                    reader.Close();
                }

                else { IsFound = false; }
            }
            catch (Exception) { IsFound = false; }
            finally { connection.Close(); }


            return IsFound;
        }
        public static int AddNewStudent(string FirstName, string MidName, string LastName, int Class_ID,
          int Academic_Num, string Phone)
        {
            int ID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "insert into Students (FirstName,MidName,LastName,Class_ID,Academic_Num,Phone) " +
                "values (@FirstName,@MidName,@LastName,@Class_ID,@Academic_Num,@Phone)select SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@MidName", string.IsNullOrWhiteSpace(MidName) ? (object)DBNull.Value : MidName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Class_ID", Class_ID);
            command.Parameters.AddWithValue("@Academic_Num", Academic_Num);
            command.Parameters.AddWithValue("@Phone", Phone);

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
        public static DataTable GetAllStudentswithclasses()
        {
            DataTable dataTable = new DataTable();

            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = " select * from Students_Classes_Details";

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
        public static bool Academic_Num_IsExist(int Academic_Num)
        {
            bool success = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "select Found = 1 from Students where Academic_Num = @Academic_Num";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Academic_Num", Academic_Num);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                success = result != null;
            }
            catch (Exception) { }
            finally { connection.Close(); }
            return success;
        }

        public static bool UpdateStudentByStudentID(int StudentID, string FirstName, string MidName, string LastName,
           int Class_ID, string Phone)
        {
            bool success = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "Update Students set FirstName=@FirstName,MidName=@MidName," +
                "LastName=@LastName,Class_ID=@Class_ID,Phone=@Phone where StudentID = @StudentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentID", StudentID);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@MidName", MidName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Class_ID", Class_ID);
            command.Parameters.AddWithValue("@Phone", Phone);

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

        public static bool DeleteStudentByStudentID(int StudentID)
        {
            bool success = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "delete from students where StudentID = @StudentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentID", StudentID);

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
