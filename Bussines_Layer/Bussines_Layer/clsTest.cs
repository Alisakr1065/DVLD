using Data_Access;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines_Layer
{
    public class clsTest
    {
        enum enMode {AddNew, Update};
        enMode Mode;

        public int TestID { get; set; }

        public int TestAppointmentID { get; set; }
        public clsTestAppointment TestAppointmentInfo { get; set; }

        public bool TestResult { get; set; }
        public string Notes { get; set; }

        public int CreatedByUserID { get; set; }
        public clsUser UserInfo { get; set; }

        public clsTest()
        {
            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = string.Empty;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;

        }

        public clsTest(int testID, int testAppointmentID,bool testResult, string notes, int createdByUserID)
        {
            TestID = testID;

            TestAppointmentID = testAppointmentID;
            TestAppointmentInfo = clsTestAppointment.Find(testAppointmentID);

            TestResult = testResult;
            Notes = notes;

            CreatedByUserID = createdByUserID;
            UserInfo = clsUser.FindUser(createdByUserID);

            Mode = enMode.Update;

        }




        public static clsTest GetLastTestPerPersonAndLicenseClass(int PersonID, int LicenseClassID, clsTestType.enTestType TestType)
        {
            int testID = -1, testAppointmentID = -1, createdByUserID = -1;
            bool testResult = false;
            string notes = string.Empty;

            if (TestsData.GetLastTestPerPersonAndLicenseClass(PersonID,LicenseClassID,(int)TestType, ref testID, ref testAppointmentID, ref testResult, ref notes, ref createdByUserID))
                return new clsTest(testID, testAppointmentID, testResult, notes, createdByUserID);

            return null;
        }

        public static clsTest Find(int id)
        {
            int testAppointmentID = -1, createdByUserID = -1;
            bool testResult = false; 
            string notes = string.Empty;

            if(TestsData.Find(id,ref testAppointmentID, ref testResult, ref notes, ref createdByUserID))
                return new clsTest(id,testAppointmentID,testResult,notes,createdByUserID);

            return null;
        }

        public static int GetPassedTestCount(int LDLApplicationID)
        {
            return TestsData.GetPassedTestCount(LDLApplicationID);
        }

        private bool _AddNew()
        {
            TestID = TestsData.AddNew(this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
            return TestAppointmentID != -1;
        }

        private bool _Update()
        {
            return TestsData.Update(this.TestID,this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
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

        public static bool Delete(int id)
        {
            return TestsData.Delete(id);
        }
    }
}
