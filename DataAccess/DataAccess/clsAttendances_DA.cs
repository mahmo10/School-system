using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public static class clsAttendances_DA
    {
        public static int AddDate(DateTime date)
        {
            int ID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string query = "insert into Dates (Date) values (@date) select SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@date", date);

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

        public static int AddNewAttendance(int Student_ID,int Teacher_ID,bool Status,int Date_ID)
        {
            int ID= -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "insert into attendances (Student_ID,Teacher_ID,Status,Date_ID)" +
                "values (@Student_ID,@Teacher_ID,@Status,@Date_ID)select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Student_ID", Student_ID);
            command.Parameters.AddWithValue("@Teacher_ID", Teacher_ID);
            command.Parameters.AddWithValue("@Status", Status);
            command.Parameters.AddWithValue("@Date_ID", Date_ID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                { int.TryParse(result.ToString(), out ID); }
               
               
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return ID;
        }

        public static DataTable GetAllAttendances()
        {
            DataTable dataTable = new DataTable();

            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = " select * from Attendances_details";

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
    }
}
