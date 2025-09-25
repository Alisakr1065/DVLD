using Data_Access;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines_Layer
{
    public class clsTestAppointment
    {

        enum enMode { AddNew, Update};
        enMode Mode;

        public int TestAppointmentID { get; set; }
        
        
        public int TestTypeID { get; set; }
        public clsTestType TestTypeInfo { get; set; }


        public int LocalDrivingLicenseApplicationID { get; set; }
        public clsLocalDrivingLicenseApplication LocalDrivingLicenseApplicationInfo { get; set; }


        public DateTime AppointmentDate { get; set; }

        public float PaidFees { get; set; }

        public int CreatedByUserID { get; set; }
        public clsUser UserInfo { get; set; }


        public bool IsLocked { get; set; }


        public int RetakeTestApplicationID {  get; set; }
        public clsApplication RetakeTestApplicationInfo { get; set; }

        public clsTestAppointment()
        {
            this.TestAppointmentID = -1;
            this.TestTypeID = -1;
            this.LocalDrivingLicenseApplicationID = -1;
            this.AppointmentDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.IsLocked = false;

            RetakeTestApplicationID = -1;


            this.Mode = enMode.AddNew;
        }


        public clsTestAppointment(int testAppointmentID, int testTypeID, int localDrivingLicenseApplicationID,
            DateTime appointmentDate, float paidFees, int createdByUserID, bool isLocked, int retakeTestApplicationID)
        {
            TestAppointmentID = testAppointmentID;

            TestTypeID = testTypeID;
            TestTypeInfo = clsTestType.Find(testTypeID);

            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            LocalDrivingLicenseApplicationInfo = clsLocalDrivingLicenseApplication.FindByLDApplicationID(localDrivingLicenseApplicationID);

            AppointmentDate = appointmentDate;
            PaidFees = paidFees;

            CreatedByUserID = createdByUserID;
            UserInfo = clsUser.FindUser(createdByUserID);

            IsLocked = isLocked;


            RetakeTestApplicationID = retakeTestApplicationID;
            RetakeTestApplicationInfo = clsApplication.FindBaseApplication(retakeTestApplicationID);

            this.Mode = enMode.Update;

        }


        public static clsTestAppointment Find(int id)
        {
            int testTypeID = -1, localDrivingLicenseApplicationID = -1, createdByUserID = -1, retakeTestApplicationID = -1;
            DateTime appointmentDate = DateTime.Now;
            float paidFees = 0; 
            bool isLocked = false;

            if (TestAppointmentsData.Find(id, ref testTypeID, ref localDrivingLicenseApplicationID,
                 ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked, ref retakeTestApplicationID))
                return new clsTestAppointment(id, testTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees,  createdByUserID ,isLocked, retakeTestApplicationID);

            return null;
        }

        public static int FindActiveAppointmentID(int localDrivingLicenseApplicationID)
        {
            return TestAppointmentsData.FindActiveAppointmentID(localDrivingLicenseApplicationID);
        }

        //public static bool IsLocked(int id)
        //{
        //    return TestAppointmentsData.IsLocked(id);
        //}
        public static DataTable GetAllAppointments()
        {
            return TestAppointmentsData.GetAllAppointments();
        }

        public static DataTable GetAppointmentPerLDLAppAndTestType(int LDLAppID, clsTestType.enTestType testType)
        {
            return TestAppointmentsData.GetAppointmentPersLDLAppAndTestType(LDLAppID, (int)testType);
        }

       

        private bool _AddNew()
        {
            TestAppointmentID =  TestAppointmentsData.AddNew(this.TestTypeID, this.LocalDrivingLicenseApplicationID,
                this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.RetakeTestApplicationID);
            return TestAppointmentID != -1;
        }

        public static bool LockAppointment(int id)
        {
            return TestAppointmentsData.LockAppointment(id);
        }

        private bool _Update()
        {
            return TestAppointmentsData.Update(this.TestAppointmentID,this.TestTypeID, this.LocalDrivingLicenseApplicationID,
                this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
        }

        public static bool Delete(int id)
        {

            return TestAppointmentsData.Delete(id);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else { return false; }

                case enMode.Update:
                    return _Update();

            }
            return false;
        }

    }
}
