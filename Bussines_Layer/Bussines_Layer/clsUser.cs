using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access;

namespace Bussines_Layer
{
    public class clsUser
    {
        private enum enMode { AddNew, Update };
        enMode Mode { get; set; }

        public int UserID { get; set; }

        public int PersonID { get; set; }
        public clsPerson PersonInfo { get; set; }

        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }


        public clsUser()
        {
            UserID = -1;
            PersonID = -1;
            IsActive = false;
            UserName = string.Empty;
            Password = string.Empty;

            Mode = enMode.AddNew;
        }

        private clsUser(int userid, int personid, string username, string password, bool isactive)
        {
            UserID = userid;
            PersonID= personid;
            UserName = username;
            Password = password;
            IsActive = isactive;

            PersonInfo = clsPerson.FindPerson(personid);

            Mode = enMode.Update;
        }

        public static clsUser FindUser(int ID)
        {

            string username = string.Empty, password = string.Empty;

            int personid = -1;
            bool isacitve = false;

            if (UsersData.GetUserByID(ID, ref personid, ref username, ref password, ref isacitve))
            {
                return new clsUser(ID, personid, username, password, isacitve);
            }


            else { return null; }
        }

        public static clsUser FindByUserNameAndPassword(string username, string password)
        {


            int personid = -1, userid = -1;
            bool isacitve = false;

            if (UsersData.GetUserByUserNameAndPassword(username, password, ref userid, ref personid , ref isacitve))
            {
                return new clsUser(userid, personid, username, password, isacitve);
            }


            else { return null; }
        }

        public static bool IsExistByID(int ID)
        {
            return UsersData.IsExistByID(ID);
        }

        private bool _AddNewUser()
        {
            UserID = UsersData.AddNew( this.PersonID,  this.UserName, this.Password, this.IsActive);

            return UserID != -1;
        }

        private bool _UpdateUser()
        {
            return UsersData.Update(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }

        public static bool DeleteUser(int ID)
        {
            if (!IsExistByID(ID)) { return false; }

            else { return UsersData.Delete(ID); }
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
                    else { return false; }

                case enMode.Update:
                    return _UpdateUser();

                default:
                    return false;
            }
        }


        public static DataTable GetAllUsers()
        {
            return UsersData.GetAllUsers();
        }

    }
}
