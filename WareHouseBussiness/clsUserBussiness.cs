using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseDataAccess;

namespace WareHouseBussiness
{
    public class clsUserBussiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public UserSTDO STDO
        {
            get { return (new UserSTDO(this.UserID, this.UserName, this.Password, this.Permissions, this.IsActive)); }
        }

        public int UserID { set; get; }

        public string UserName { set; get; }

        public string Password { set; get; }

        public int Permissions { set; get; }

        public bool IsActive { set; get; }

       public clsUserBussiness(UserSTDO stdo , enMode mode = enMode.AddNew)
        {
            this.UserID = stdo.UserID;
            this.UserName = stdo.UserName;
            this.Password = stdo.Password;
            this.Permissions = stdo.Permissions;
            this.IsActive = stdo.IsActive;

            Mode = mode;
        }

       public clsUserBussiness()
        {
            STDO.UserName = this.UserName;
            STDO.Password = this.Password;
            STDO.Permissions = this.Permissions;
            STDO.IsActive = this.IsActive;
        }

        public static clsUserBussiness FindUserByID(int ID)
        {
            UserSTDO SDTO = clsUsersData.GetUserByID(ID);

            if (SDTO != null)
            //we return new object of that student with the right data
            {

                return new clsUserBussiness(SDTO, enMode.Update);
            }
            else
                return null;
        }

        public static clsUserBussiness FindUserByuserNameAndPassword(string username , string password)
        {
            UserSTDO SDTO = clsUsersData.GetUserByUserNameAndPassword(username , password);

            if (SDTO != null)
            //we return new object of that student with the right data
            {

                return new clsUserBussiness(SDTO, enMode.Update);
            }
            else
                return null;
        }

        private bool _AddNewUser()
        {
            this.UserID = clsUsersData.AddNewUser(STDO);
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUsersData.UpdateUser(STDO);
        }


        public static bool DeleteUser(int UserID)
        {

            return clsUsersData.DeleteUser(UserID);

        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateUser();

            }

            return false;
        }

        public static DataTable GetAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }




    }
}
