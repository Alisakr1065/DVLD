using Data_Access;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines_Layer
{
    public class clsApplication
    {
        public enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 };

        public enum enApplicationType
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        };

        public enum enMode { AddNew, Update};

        public enMode Mode;


        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public DateTime  ApplicationDate { get; set; }

        public string ApplicantFullName { get { return clsPerson.FindPerson(ApplicantPersonID).FullName; } }

        public int ApplicationTypeID { get; set; }

        public clsApplicationType ApplicationTypeInfo { get; set; }

        public enApplicationStatus ApplicationStatus { get; set; }

        public string StatusText
        {
            get
            {

                switch (ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";
                    case enApplicationStatus.Cancelled:
                        return "Cancelled";
                    case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }

        }

        public DateTime  LastStatusDate { get; set; }
        public float PaidFees { get; set; }


        public int CreatedByUserID { get; set; }
        public clsUser UserInfo { get; set; }


        public clsApplication()
        {
            Mode = enMode.AddNew;

            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
        }


        public clsApplication(int applicationID, int applicantPersonID, DateTime applicationDate, DateTime lastStatusDate,
            int applicationTypeID, enApplicationStatus applicationStatus, float paidFees, int createdByUserID) 
        {


            ApplicationID = applicationID;
            ApplicantPersonID = applicantPersonID;
            
            ApplicationDate = applicationDate;

            ApplicationTypeID = applicationTypeID;
            ApplicationTypeInfo = clsApplicationType.Find(applicationTypeID);

            ApplicationStatus = applicationStatus;
            LastStatusDate = lastStatusDate;
            
            PaidFees = paidFees;

            CreatedByUserID = createdByUserID;
            UserInfo = clsUser.FindUser(createdByUserID);

            Mode = enMode.Update;
        }




        public static clsApplication FindBaseApplication(int ID)
        {
            int ApplicantPersonID = -1;
            DateTime ApplicationDate = DateTime.Now;
            DateTime LastStatusDate = DateTime.Now;
            int ApplicationTypeID = -1;
            short ApplicationStatus = -1;
            float  PaidFees = -1;
            int  CreatedByUserID = -1;

            if(GeneralApplicationsData.FindByApplicationID(ID, ref ApplicantPersonID, ref ApplicationDate, ref LastStatusDate,
                ref ApplicationTypeID, ref ApplicationStatus, ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplication(ID, ApplicantPersonID, ApplicationDate, LastStatusDate, ApplicationTypeID, (enApplicationStatus)ApplicationStatus, PaidFees, CreatedByUserID);
            }
            return null;
        }


        public static bool IsExistByID(int ID)
        {
            return GeneralApplicationsData.IsExistByID(ID);
        }


        private bool _AddNew()
        {
            ApplicationID = GeneralApplicationsData.AddNew(this.ApplicantPersonID, this.ApplicationDate, this.LastStatusDate, 
                this.ApplicationTypeID, (byte)this.ApplicationStatus,this.PaidFees, this.CreatedByUserID);

            return ApplicationID != -1;
        }

        private bool _Update()
        {
            return GeneralApplicationsData.Update(this.ApplicationID,this.ApplicantPersonID, this.ApplicationDate, this.LastStatusDate,
                this.ApplicationTypeID, (byte)this.ApplicationStatus, this.PaidFees, this.CreatedByUserID);
        }


        


        public static  bool Cancel(int ApplicationID)
        {
            return GeneralApplicationsData.UpdateStatus(ApplicationID, 2);
        }


        public bool SetComplete()
        {
            return GeneralApplicationsData.UpdateStatus(this.ApplicationID, 3);
        }


        public static bool Delete(int ID)
        {

           return GeneralApplicationsData.Delete(ID);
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
