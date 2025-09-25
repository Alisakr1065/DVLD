using Data_Access;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines_Layer
{
    public class clsLicenseClass
    {
        public enum enLicenseClasses 
        { 
            SmallMotorcycle = 1, HeavyMotorcycleLicense = 2 , 
            OrdinaryDrivingLicense = 3, Commercial = 4, 
            Agricultural = 5, SmallAndMeduimBus = 6,
            TruckAndHeavyVehicle = 7
        }

        public int LicenseClassID {  get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public byte MinimumAllowedAge {  get; set; }
        public byte DefaultValidityLength {  get; set; }
        public float ClassFees {  get; set; }


        public clsLicenseClass()
        {
            LicenseClassID = -1;
            ClassName = string.Empty;
            ClassDescription = string.Empty;
            ClassFees = -1;
            MinimumAllowedAge = 0;
            DefaultValidityLength = 0;


        }

        public clsLicenseClass(int classID, string className, string classDescription, byte MinAge, byte ValidityLength, float Fees)
        {
            LicenseClassID = classID;
            ClassName = className;
            ClassDescription = classDescription;
            ClassFees = Fees;
            MinimumAllowedAge = MinAge;
            DefaultValidityLength = ValidityLength;
        }


        public static clsLicenseClass Find(int ID)
        {
            string className = "";
            string classDescription = "";
            byte minimumAllowedAge = 0;
            byte defaultValidityLength = 0;
            float classFees = 0;


            if( LicenseClassesData.Find(ID, ref className, ref classDescription, ref minimumAllowedAge, ref defaultValidityLength, ref classFees))
                return new clsLicenseClass(ID, className, classDescription, minimumAllowedAge, defaultValidityLength, classFees);

            return null;
        }
        public static clsLicenseClass Find(string Name)
        {
            int ID = -1;
            string classDescription = "";
            byte minimumAllowedAge = 0;
            byte defaultValidityLength = 0;
            float classFees = 0;


            if (LicenseClassesData.FindByName(Name, ref ID, ref classDescription, ref minimumAllowedAge, ref defaultValidityLength, ref classFees))
                return new clsLicenseClass(ID, Name, classDescription, minimumAllowedAge, defaultValidityLength, classFees);

            return null;
        }

        public static DataTable GetAllLicenseClasses()
        {
            return LicenseClassesData.GetAllLicenseClasses();
        }


    }
}
