using Data_Access;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Bussines_Layer.clsLocalLicense;

namespace Bussines_Layer
{
    public class clsDetainLicense
    {
        enum enMode { AddNew, Update};
        enMode _Mode;

        public int DetainID {  get; set; }

        public int LicenseID {  get; set; }
        clsLocalLicense LicenseInfo { get; set; }

        public DateTime DetainDate { get; set; }

        public float FineFees { get; set; }

        public int CreatedByUserID {  get; set; }

        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedByUserID {  get; set; }
        public int ReleaseApplicationID {  get; set; }


        public clsDetainLicense()
        {
            DetainID = -1;
            LicenseID = -1;
            DetainDate = DateTime.Now;
            FineFees = 0;
            CreatedByUserID = -1;
            IsReleased = false;
            ReleaseDate = DateTime.Now;
            ReleasedByUserID = -1;
            ReleaseApplicationID = -1;

            _Mode = enMode.AddNew;

        }

        public clsDetainLicense(int detainID, int licenseID, DateTime detainDate, float fineFees, int createdByUserID,
                                  bool isReleased, DateTime releaseDate,int releasedByUserID, int releaseApplicationID)
        {
            this.DetainID = detainID;

            this.LicenseID = licenseID;

            this.DetainDate = detainDate;
            this.FineFees = fineFees;
            this.CreatedByUserID = createdByUserID;
            this.IsReleased = isReleased;
            this.ReleaseDate = releaseDate;
            this.ReleasedByUserID = releasedByUserID;
            this.ReleaseApplicationID = releaseApplicationID;


            this._Mode= enMode.Update;
        }



        public static clsDetainLicense Find(int detainID)
        {

            int licenseID = -1, releasedByUserID = -1, releaseApplicationID = -1, createdByUserID = -1;
            float fineFees = 0;

            bool isReleased = false;

            DateTime detainDate = DateTime.Now;
            DateTime releaseDate = DateTime.Now;


            if (DetainedLicensesData.GetByDetainID(detainID, ref licenseID, ref detainDate, ref fineFees, ref createdByUserID, ref isReleased,
                                                     ref releaseDate,ref releasedByUserID, ref releaseApplicationID))
            {
                return new clsDetainLicense(detainID, licenseID, detainDate, fineFees, createdByUserID, isReleased, releaseDate,
                                                            releasedByUserID, releaseApplicationID);
            }


            else { return null; }
        }

        public static clsDetainLicense FindByLicenseID(int licenseID)
        {

            int detainID = -1, releasedByUserID = -1, releaseApplicationID = -1, createdByUserID = -1;
            float fineFees = 0;

            bool isReleased = false;

            DateTime detainDate = DateTime.Now;
            DateTime releaseDate = DateTime.Now;

            if (DetainedLicensesData.GetByLicenseID(licenseID, ref detainID, ref detainDate, ref fineFees, ref createdByUserID, ref isReleased,
                                                     ref releaseDate, ref releasedByUserID, ref releaseApplicationID))
            {
                return new clsDetainLicense(detainID, licenseID, detainDate, fineFees, createdByUserID, isReleased, releaseDate,
                                                            releasedByUserID, releaseApplicationID);
            }


            else { return null; }
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return DetainedLicensesData.GetAllDetainedLicenses();
        }

        public static bool IsLicenseDetaind(int LicenseID)
        {
            return DetainedLicensesData.IsLicenseDetained(LicenseID);
        }
        private bool _DetainNewLicense()
        {

            this.DetainID = DetainedLicensesData.AddNew(this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID);


            return (this.LicenseID != -1);
        }

        private bool _UpdateDetainedLicense()
        {
            //call DataAccess Layer 

            return DetainedLicensesData.Update(this.DetainID, this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID);
        }


        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_DetainNewLicense())
                    {

                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateDetainedLicense();

            }

            return false;
        }



        public bool ReleaseDetainedLicense(int releasedByUserID, int ReleaseApplicationID)
        {
            return DetainedLicensesData.ReleaseDetainedLicense(this.DetainID, ReleaseApplicationID, releasedByUserID);
        }

    }
}
