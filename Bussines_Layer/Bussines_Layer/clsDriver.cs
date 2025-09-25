using Data_Access;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines_Layer
{
    public class clsDriver
    {
        enum enMode { AddNew, Update};
        enMode _Mode;

        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public clsPerson PersonInfo { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }


        public clsDriver()
        {
            this.DriverID = -1;
            this.PersonID = -1;
            this.CreatedByUserID = -1;
            this.CreatedDate = DateTime.Now;

            _Mode = enMode.AddNew;
        }

        public clsDriver(int driverID, int personID, int createdByUserID, DateTime createdDate)
        {
            this.DriverID = driverID;

            this.PersonID = personID;
            this.PersonInfo = clsPerson.FindPerson(personID);

            this.CreatedByUserID = createdByUserID;
            this.CreatedDate = createdDate;

            _Mode = enMode.Update;

        }


        public static clsDriver Find(int ID)
        {

            int personid = -1, createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (DriversData.GetDriverByID(ID, ref personid, ref createdByUserID, ref createdDate))
            {
                return new clsDriver(ID, personid, createdByUserID, createdDate);
            }


            else { return null; }
        }

        public static clsDriver FindByPersonID(int personid)
        {

            int driverid = -1, createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (DriversData.GetDriverByPersonID(personid, ref driverid, ref createdByUserID, ref createdDate))
            {
                return new clsDriver(driverid, personid, createdByUserID, createdDate);
            }


            else { return null; }
        }
      

        public static bool IsExistByPersonID(int ID)
        {
            return DriversData.IsExistByPersonID(ID);
        }

        private  bool _AddNewDriver()
        {
            if (!clsDriver.IsExistByPersonID(this.PersonID))
            {
                DriverID = DriversData.AddNew(this.PersonID, this.CreatedByUserID);
                return DriverID != -1;
            }
            return false;
        }


        private bool _UpdateDriver()
        {
            return DriversData.Update(this.DriverID, this.PersonID, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if(this._AddNewDriver())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return this._UpdateDriver();
            }
            return false;
        }


        public static DataTable GetAllDrivers()
        {
            return DriversData.GetAllDrivers();
        }

    }
}
