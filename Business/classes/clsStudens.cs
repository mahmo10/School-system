using DataAccess;
using Microsoft.SqlServer.Server;
using System;
using System.Data;
using System.Dynamic;
using System.Runtime.InteropServices;

namespace Business
{
    public class clsStudent

    {
      public int StudentID { get; set; }
      public string FirstName { get; set; }
      public string MidName { get; set; }
      public string LastName { get; set; }
      public int ClassId { get; set; }
      public int Academic_Num { get; set; }
      public string Phone {  get; set; }

        enum enMode { AddNew,Update}
        enMode Mode = enMode.Update;

        public clsStudent()
        {
            this.StudentID = -1;
            this.FirstName = null;
            this.MidName = null;
            this.LastName = null;
            this.ClassId = -1;
            this.Academic_Num = -1;
            this.Phone = null;
            Mode = enMode.AddNew;
         }

        private int GetAcademic_Num()
        {
            int NewAcademic_Num = 0;
            Random rnd = new Random();
            NewAcademic_Num = rnd.Next(10000,99999);
            while(clsStudents_DA.Academic_Num_IsExist(NewAcademic_Num))
            {
                NewAcademic_Num = rnd.Next(10000, 99999);
            }
            return NewAcademic_Num;
        }
        private clsStudent(int StudentID,string FirstName,string MidName,string LastName,
            int ClassId,int Academic_Num,string Phone)
        { 
            this.StudentID = StudentID;
            this.FirstName = FirstName;
            this.MidName = MidName;
            this.LastName = LastName;
            this.ClassId = ClassId;
            this.Academic_Num = Academic_Num;
            this.Phone = Phone;
            Mode = enMode.Update;
        }

        public static clsStudent Find(int StudentID)
        {
            string FirstName = "", MidName = "", LastName = "", Phone = "";
            int Class_ID=-1, Academic_Num=-1;
            if(clsStudents_DA.GetStudentinfoByID(StudentID,ref FirstName,ref MidName,ref LastName,ref Class_ID
                ,ref Academic_Num,ref Phone))
            {
                return new clsStudent(StudentID,FirstName,MidName,LastName,Class_ID,Academic_Num,Phone);
            }

            return null;
        }

        private bool _AddNewStudent()
        {
            this.Academic_Num = GetAcademic_Num();
            this.StudentID = clsStudents_DA.AddNewStudent(this.FirstName, this.MidName, this.LastName, this.ClassId
                , this.Academic_Num, this.Phone);
            return (this.StudentID != -1);
        }

        private bool _UpdateStudent()
        {
            return clsStudents_DA.UpdateStudentByStudentID(this.StudentID, this.FirstName,
                this.MidName, this.LastName, this.ClassId, this.Phone);
        }
        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                if(_AddNewStudent())
                {
                        Mode = enMode.Update;
                        return true;
                }
                else
                {
                        return false;
                }

                case enMode.Update:
                    return _UpdateStudent();

            }

            return false;

        }
        public static DataTable GetAllStudents()
        {
            return clsStudents_DA.GetAllStudentswithclasses();
        }

        public static bool DeleteStudentsByStudentID(int StudentID)
        {
            return clsStudents_DA.DeleteStudentByStudentID(StudentID);
        }


    }
}
