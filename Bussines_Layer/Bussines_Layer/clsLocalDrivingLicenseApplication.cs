using Data_Access;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Bussines_Layer.clsApplication;
using static Bussines_Layer.clsCountry;
using static System.Net.Mime.MediaTypeNames;

namespace Bussines_Layer
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {

        enum enMode { AddNew, Update};
        enMode _Mode = enMode.AddNew;

        public int LocalDrivingLicenseApplicationID { get; set; }

        public int LicenseClassID { get; set; }
        public clsLicenseClass licenseClassInfo;

        public clsLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.LicenseClassID = -1;

            _Mode = enMode.AddNew;
        }

        public clsLocalDrivingLicenseApplication(int LDLApplicationID, int applicationID, int licenseClassID,
            int applicantPersonID, DateTime applicationDate, DateTime lastStatusDate,
            int applicationTypeID, enApplicationStatus applicationStatus, float paidFees, int createdByUserID)
        {
            this.LocalDrivingLicenseApplicationID = LDLApplicationID;
            this.ApplicationID = applicationID;
            this.LicenseClassID = licenseClassID;
            this.ApplicantPersonID = applicantPersonID;
            this.ApplicationDate = applicationDate;
            this.ApplicationDate = applicationDate;
            this.LastStatusDate = lastStatusDate;
            this.ApplicationTypeID = applicationTypeID;
            this.ApplicationStatus = applicationStatus;
            this.PaidFees = paidFees;
            this.CreatedByUserID = createdByUserID;

            this.UserInfo = clsUser.FindUser(createdByUserID);
            this.ApplicationTypeInfo = clsApplicationType.Find(applicationTypeID);
            this.licenseClassInfo = clsLicenseClass.Find(licenseClassID);

            _Mode = enMode.Update;
        }



        public static clsLocalDrivingLicenseApplication FindByLDApplicationID(int ID)
        {
            int ApplicationID = -1;
            int LicenseClassID = -1;
            clsApplication Application = null;

            if (LocalDrivingLicenseApplicationData.FindByLDApplicationID(ID, ref ApplicationID, ref LicenseClassID))
            {
                Application = clsApplication.FindBaseApplication(ApplicationID);
                if (Application != null)
                {
                     return new clsLocalDrivingLicenseApplication(ID, ApplicationID, LicenseClassID, Application.ApplicantPersonID, Application.ApplicationDate, Application.LastStatusDate,
                         Application.ApplicationTypeID, Application.ApplicationStatus, Application.PaidFees, Application.CreatedByUserID);

                }
            }
            return null;
        }


        public static DataTable GetAllDVLApplications()
        {
            return LocalDrivingLicenseApplicationData.GetAllApplications();
        }

        private bool _AddNewLDLApplication()
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationData.AddNew(this.ApplicationID, this.LicenseClassID);
            return this.LocalDrivingLicenseApplicationID != -1;
        }

        private bool _UpdateLDLApplication()
        {
            return LocalDrivingLicenseApplicationData.Update(this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
        }


        public static bool Delete(int id)
        {

            clsLocalDrivingLicenseApplication app = clsLocalDrivingLicenseApplication.FindByLDApplicationID(id);

            if (!LocalDrivingLicenseApplicationData.Delete(id))
                    return false;


            return clsApplication.Delete(app.ApplicationID);        
        }

        public bool Save()
        {
            base.Mode = (clsApplication.enMode)_Mode;

            if (!base.Save()) { return false; }

            switch (_Mode)
            {
                case enMode.AddNew:
                    if (this._AddNewLDLApplication())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else { return false; }

                case enMode.Update:
                    return this._UpdateLDLApplication();
            }

            return false;
        }


        public int IsActiveApplication()
        {
            int id = LocalDrivingLicenseApplicationData.IsActiveApplication(this.ApplicantPersonID, this.LicenseClassID);

            return id == -1 ? -1 : id;
        }

        public bool IsThereAnActiveScheduledTest( clsTestType.enTestType TypeID)
        {
            return LocalDrivingLicenseApplicationData.IsThereAnActiveScheduledTest(this.LocalDrivingLicenseApplicationID, (int)TypeID);
        }

        public clsTest GetLastTestPerTestType(clsTestType.enTestType TestTypeID)
        {
            return clsTest.GetLastTestPerPersonAndLicenseClass(this.ApplicantPersonID, this.LicenseClassID, TestTypeID);
        }

        public bool HasPassedTest(clsTestType.enTestType testTypeID)
        {
            return LocalDrivingLicenseApplicationData.HasPassedTest(this.LocalDrivingLicenseApplicationID, (int)testTypeID);
        }

        public bool HasAttendedTest(clsTestType.enTestType TestTypeID)
        {
            return LocalDrivingLicenseApplicationData.DoesAttendTheTest(this.LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public int GetTotalTrialsPerTestType(clsTestType.enTestType TestTypeID)
        {
            return LocalDrivingLicenseApplicationData.TotalTrialsPerTestType(this.LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public static int GetTotalTrialsPerTestType(int LocalDrivingLicenseApplicationID , clsTestType.enTestType TestTypeID)
        {
            return LocalDrivingLicenseApplicationData.TotalTrialsPerTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }


        public bool IsLicenseIssued()
        {
            return LocalDrivingLicenseApplicationData.DoesLicenseIssued(this.ApplicantPersonID, this.LicenseClassID);
        }

        public int IsLicenseIssuedAndGetID(int licenseClassID)
        {
            return LocalDrivingLicenseApplicationData.DoesLicenseIssuedAndGetID(this.ApplicantPersonID, licenseClassID);
        }


        public int IssueLocalDrivingLicenseForFirstTime(string notes, int createdByUserID)
        {


            clsDriver driver = clsDriver.FindByPersonID(this.ApplicantPersonID);

            if (driver == null)
            {
                driver = new clsDriver();

                driver.PersonID = this.ApplicantPersonID;
                driver.CreatedByUserID = createdByUserID;


                if (!driver.Save())
                    return -1;

            }

            clsLocalLicense License = new clsLocalLicense();

            License.ApplicationID = this.ApplicationID;
            License.DriverID = driver.DriverID;
            License.LicenseClass = this.LicenseClassID;
            License.Notes = notes;
            License.IssueReason = clsLocalLicense.enIssueReason.FirstTime;
            License.IsActive = true;
            License.Fees =this.licenseClassInfo.ClassFees;

            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(this.licenseClassInfo.DefaultValidityLength);
            License.CreatedByUserID = createdByUserID;


            if (License.Save())
            {
                //now we should set the application status to complete.
                this.SetComplete();

                return License.LicenseID;
            }

            else
                return -1;
        }



    }
}
