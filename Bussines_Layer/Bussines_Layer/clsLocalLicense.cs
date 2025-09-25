using Data_Access;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines_Layer
{
    public class clsLocalLicense
    {

       enum enMode { AddNew, Update };
        enMode _Mode;

        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 };


        public int LicenseID {  get; set; }
        public int ApplicationID {  get; set; }

        public int DriverID {  get; set; }
        public clsDriver DriverInfo { get; set; }

        public int LicenseClass {  get; set; }
        public clsLicenseClass LicenseClassInfo {  get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public float Fees { get; set; }
        public bool IsActive { get; set; }


        public enIssueReason IssueReason { get; set; }
        public string IssueReasonText
        {
            get
            {
                return clsLocalLicense.GetIssueReasonText(this.IssueReason);
            }
        }

        public int CreatedByUserID { get; set; }



        public clsDetainLicense DetainedInfo { get; set; }

        public clsLocalLicense()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IsActive = false;
            this.IssueDate = DateTime.Now;
            this.Notes = string.Empty;
            this.Fees = 0;
            this.ExpirationDate = DateTime.Now;
            this.CreatedByUserID = -1;
            this.IssueReason = 0;

            _Mode = enMode.AddNew;
        }
        
        public clsLocalLicense(int licenseID, int appliationID, int driverID, int licenseClassID, DateTime issueDate, DateTime expirationDate,
            string notes, float fees, bool isActive, enIssueReason issueReason, int createdByUserID)
        {
            this.LicenseID = licenseID;
            this.ApplicationID = appliationID;

            this.DriverID = driverID;
            this.DriverInfo = clsDriver.Find(driverID);

            this.LicenseClass = licenseClassID;
            LicenseClassInfo = clsLicenseClass.Find(licenseClassID);

            this.IssueDate = issueDate;
            this.Notes = notes;
            this.Fees = fees;
            this.IsActive = isActive;
            this.IssueReason = issueReason;
            this.CreatedByUserID = createdByUserID;

            this.ExpirationDate = expirationDate;

            this.DetainedInfo = clsDetainLicense.FindByLicenseID(licenseID);

            _Mode = enMode.Update;

        }


        public static string GetIssueReasonText(enIssueReason IssueReason)
        {

            switch (IssueReason)
            {
                case enIssueReason.FirstTime:
                    return "First Time";
                case enIssueReason.Renew:
                    return "Renew";
                case enIssueReason.DamagedReplacement:
                    return "Replacement for Damaged";
                case enIssueReason.LostReplacement:
                    return "Replacement for Lost";
                default:
                    return "First Time";
            }
        }


        public static clsLocalLicense Find(int ID)
        {

            int appliationID = -1, driverID = -1, licenseClassID = -1, createdByUserID = -1;
            float fees = 0;

            bool isActive = false;
            short issueReason = 1;

            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;

            string notes = string.Empty;

            if (LocalLicensesData.GetLicenseByID(ID, ref appliationID, ref driverID, ref licenseClassID, ref issueDate, ref expirationDate, ref notes, ref fees,
                                        ref isActive, ref issueReason, ref createdByUserID))
            {
                return new clsLocalLicense(ID, appliationID, driverID, licenseClassID, issueDate, expirationDate, notes, fees, isActive, (enIssueReason)issueReason, createdByUserID);
            }


            else { return null; }
        }

        public static clsLocalLicense FindByApplicationAndLicenseClass(int applicationID, int licenseClassID)
        {

            int licenseID = -1, driverID = -1, createdByUserID = -1;
            float fees = 0;

            bool isActive = false;
            short issueReason = 0;

            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;

            string notes = string.Empty;

            if (LocalLicensesData.GetLicenseByApplicationAndLicenseClass(applicationID, licenseClassID, ref licenseID, ref driverID, ref issueDate, ref expirationDate, ref notes, ref fees,
                                        ref isActive, ref issueReason, ref createdByUserID))
            {
                return new clsLocalLicense(licenseID, applicationID, driverID, licenseClassID, issueDate, expirationDate, notes, fees, isActive, (enIssueReason)issueReason, createdByUserID);
            }


            else { return null; }
        }

        public static DataTable GetAllDriverLicenses(int DriverID)
        {
            return LocalLicensesData.GetAllDriverLocalLicenses(DriverID);
        }



        private bool _AddNewLicense()
        {

            this.LicenseID = LocalLicensesData.AddNew(this.ApplicationID, this.DriverID, this.LicenseClass,
               this.IssueDate, this.ExpirationDate, this.Notes, this.Fees,
               this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);


            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            //call DataAccess Layer 

            return LocalLicensesData.Update(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClass,
               this.IssueDate, this.ExpirationDate, this.Notes, this.Fees,
               this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);
        }


        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
                    {

                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateLicense();

            }

            return false;
        }

        public static bool DoesHaveAnInternationalLicense(int LocalLicenseID)
        {
            return LocalLicensesData.DoesHaveAnInternationalLicense(LocalLicenseID);
        }


        public clsLocalLicense RenewLicense(string notes, int createdByUserID)
        {
            
            this.IsActive = false;

            if (!this.Save()) return null;

            clsApplication RenewalApplication = new clsApplication();
            RenewalApplication.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            RenewalApplication.ApplicantPersonID = this.DriverInfo.PersonID;
            RenewalApplication.ApplicationDate = DateTime.Now;
            RenewalApplication.LastStatusDate = DateTime.Now;
            RenewalApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicense;
            RenewalApplication.CreatedByUserID = createdByUserID;

            if(!RenewalApplication.Save()) return null;

            clsLocalLicense NewLicense = new clsLocalLicense();
            NewLicense.ApplicationID = RenewalApplication.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.IssueReason = clsLocalLicense.enIssueReason.Renew;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            NewLicense.Fees = this.LicenseClassInfo.ClassFees;
            NewLicense.Notes = notes;
            NewLicense.CreatedByUserID = createdByUserID;
            NewLicense.IsActive = true;

            if(!NewLicense.Save()) return null;

            return NewLicense;
        }
        public clsLocalLicense IssueReplacementForLicense(clsApplication.enApplicationType applicationType, int createdByUserID)
        {
            
            this.IsActive = false;

            if (!this.Save()) return null;

            clsApplication ReplacementApplication = new clsApplication();
            ReplacementApplication.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            ReplacementApplication.ApplicantPersonID = this.DriverInfo.PersonID;
            ReplacementApplication.ApplicationDate = DateTime.Now;
            ReplacementApplication.LastStatusDate = DateTime.Now;
            ReplacementApplication.ApplicationTypeID = (int)applicationType;
            ReplacementApplication.CreatedByUserID = createdByUserID;

            if(!ReplacementApplication.Save()) return null;

            clsLocalLicense NewLicense = new clsLocalLicense();
            NewLicense.ApplicationID = ReplacementApplication.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.IssueDate = DateTime.Now;

            NewLicense.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            NewLicense.Fees = this.LicenseClassInfo.ClassFees;
            NewLicense.Notes = this.Notes;
            NewLicense.CreatedByUserID = createdByUserID;
            NewLicense.IsActive = true;

            switch (applicationType)
            {
                case clsApplication.enApplicationType.ReplaceDamagedDrivingLicense:
                    NewLicense.IssueReason = clsLocalLicense.enIssueReason.DamagedReplacement;
                    break;

                case clsApplication.enApplicationType.ReplaceLostDrivingLicense:
                    NewLicense.IssueReason = clsLocalLicense.enIssueReason.LostReplacement;
                    break;

                default:
                    return null;
            }


            if (!NewLicense.Save()) return null;

            return NewLicense;
        }
        
        public int DetainLicense(float FineFees, int createdByUserID)
        {

            clsDetainLicense detainLicense = new clsDetainLicense();

            detainLicense.LicenseID = this.LicenseID;
            detainLicense.DetainDate = DateTime.Now;
            detainLicense.FineFees = FineFees;
            detainLicense.CreatedByUserID = createdByUserID;


            if (!detainLicense.Save()) return -1;

            return detainLicense.DetainID;
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int applicationID)
        {
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).Fees;
            Application.CreatedByUserID = ReleasedByUserID;

            if (!Application.Save())
            {
                applicationID = -1;
                return false;
            }

            applicationID = Application.ApplicationID;

            return this.DetainedInfo.ReleaseDetainedLicense(ReleasedByUserID, applicationID);
        }
    }
}
