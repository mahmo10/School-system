using DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class clsAttendances
    {
        public int AttendanceID { get; set; }
        public int Teacher_ID { get; set; }
        public int DateID { get; set; }
        private DataTable _Attendances_Dt {  get; set; }
        public clsAttendances (DataTable dataTable)
        {
            this._Attendances_Dt = dataTable;
        }

        private int _GetData_ID()
        {
            DateTime date = DateTime.Now.Date;
            return clsAttendances_DA.AddDate (date);
        }

        private int _GetTeacherID()
        {
           return clsTeachers_DA.GetTeacherIDbyUser_ID(clsGloabal.CurrentUser.UserId);
        }

        private void _Saverecords()
        {
            foreach (DataRow row in _Attendances_Dt.Rows)
            {
                this.AttendanceID = clsAttendances_DA.AddNewAttendance(Convert.ToInt32(row["StudentID"]),
                    this.Teacher_ID, Convert.ToBoolean(row["Status"]), this.DateID);
            }
        }

        private bool _SaveData()
        {
            if (this._Attendances_Dt != null && this._Attendances_Dt.Rows.Count > 0  )
            {
                this.DateID = _GetData_ID();
                this.Teacher_ID = _GetTeacherID();
                _Saverecords();
                return true;
            }
             return false;
           
        }

        public bool Save()
        {
            return _SaveData();
        }

        public static DataTable GetAllAttendancesDetails()
        {
            return clsAttendances_DA.GetAllAttendances();
        }

         
    }
}
