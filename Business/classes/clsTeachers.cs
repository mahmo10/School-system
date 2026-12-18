using DataAccess;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Policy;

namespace Business
{
    public class clsTeachers : clsUsers
    {
       public int TeacherID { get; set; }
       public string FirstName { get; set; }
       public string LastName { get; set; }
       public string Subject { get; set; }
       public string Phone { get; set; }
       public string Email { get; set; }
       public string ImagePath { get; set; }
        public clsTeachers()
        {
            base.UserId = -1;
            base.UserName = "";
            base.Password = "";
            base._Mode = enMode.AddNew;
            this.TeacherID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.Subject = "";
            this.Phone = "";
            this.Email ="";
            this.ImagePath = "";
        }

       private clsTeachers (int TeacherID,int User_ID,string FirstName,string LastName,string Subject,
           string Phone,string Email,string ImagePath,string Username,string Password,byte role) : base 
               (User_ID,Username,Password,role)
        {
            this.TeacherID = TeacherID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Subject = Subject;
            this.Phone = Phone;
            this.Email = Email;
            this.ImagePath= ImagePath;
            _Mode = enMode.Update;
        }

        private bool _AddNewTeacher()
        {
            this.TeacherID=clsTeachers_DA.AddNewTeacher(base.UserId,this.FirstName,
                this.LastName,this.Subject,this.Phone,this.Email,this.ImagePath);
            return (this.TeacherID != -1);
        }

        private bool _UpdateTeacher()
        {
            return clsTeachers_DA.UpdateTeacherByTeacherID(this.TeacherID, this.FirstName, this.LastName, this.Subject
                , this.Phone, this.Email, this.ImagePath);
        }

        public override bool Save()
        {
            if (!base.Save())
            { 
                return false;
            }

            switch (base._Mode)
            {
                case enMode.AddNew:
                    if (this._AddNewTeacher())
                    {
                        base._Mode = enMode.Update;
                        return true;
                    }
                    else { return false; }
                    case enMode.Update:
                    return _UpdateTeacher();
            }
            return false;
        }

        public static clsTeachers Find(int TeacherID)
        {
            int User_ID = -1;
            string FirstName = "", LastName = "", Subject = "", Phone = "", Email = "" , ImagePath="";

          if(clsTeachers_DA.GetTeacherInfoByTeacherID( TeacherID, ref User_ID, ref FirstName,ref LastName,ref Subject,
              ref Phone,ref Email,ref ImagePath))
            {
                string Username = "", Password = ""; byte Role = 0;

                if (clsUsers_DA.GetUserInfoByUserID(User_ID, ref Username, ref Password, ref Role))
                {
                    return new clsTeachers(TeacherID, User_ID, FirstName, LastName, Subject, 
                        Phone, Email, ImagePath,Username,Password,Role);
                }
            }
          return null;
        }

        public static string GetNameByUserId(int UserID)
        {
            return clsTeachers_DA.GetNameTeacherByUser_ID(UserID);
        }

        public static string GetImagePathByUserId(int UserID)
        {
            return clsTeachers_DA.GetImagePathByUser_ID(UserID);
        }

        public static bool DeleteTeacherByTeacherID(int TeacherID)
        {
            int UserID = clsTeachers_DA.GetUserIDByTeacherID(TeacherID);
            return clsTeachers_DA.DeleteTeacherByTeacherID(TeacherID) && clsUsers.DeleteUserByUserID(UserID);
                
        }

        public static DataTable GetAllTeacherswithUsername()
        {
            return clsTeachers_DA.GetAllTeacherswithUsername();
        }

    }
}
