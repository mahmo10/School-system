using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public  class clsUsers
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        public enum enRole { Supervisor = 1,Teacher = 2};
        public enRole Role { get; set; }

        protected enum enMode { AddNew,Update}
        protected enMode _Mode= enMode.AddNew;

        public clsUsers()
        {
            this.UserId = -1;
            this.UserName = null;
            this.Password = null;
            this.Role = enRole.Teacher;
            _Mode = enMode.AddNew;
        }
        
        protected clsUsers(int userId, string userName, string password, byte role)
        {
            UserId = userId;
            UserName = userName;
            Password = password;
            Role = (enRole)role;
            _Mode = enMode.Update;
            
        }
        private bool _AddNewUser()
        {
            this.UserId=clsUsers_DA.AddNewUser(this.UserName, this.Password,(byte)this.Role);
            return (this.UserId!=-1);
        }
        private bool _UpdateUser()
        {
            return clsUsers_DA.UpdateUserByUserID(this.UserId,this.UserName,this.Password,(byte)this.Role);
        }
        public virtual bool  Save()
        {
            switch (this._Mode)
            {
                case enMode.AddNew:

                    if (this._AddNewUser())
                    {

                        return true;
                    }
                    else { return false; }
                case enMode.Update:
                    return _UpdateUser();

            }
            return false;
        }
        public static clsUsers FindUserByUser_Password(string username, string password)
         {
            int UserID = -1; byte Role = 0;
            if (clsUsers_DA.GetUserinfoByUsername_Password(ref UserID,  username,  password, ref Role))
            {
                return new clsUsers(UserID, username, password, Role);
            }

            return null;
        }
        public static bool IsFound(string username, string password)
        {
            clsUsers user = clsUsers.FindUserByUser_Password(username, password);
            if (user != null)
            {
                clsGloabal.CurrentUser = user;
                return true;
            }
              return  false;
           
        }
        protected static bool DeleteUserByUserID(int UserID)
        {
            return clsUsers_DA.DeleteUserByUserID(UserID);
        }

    }

}
