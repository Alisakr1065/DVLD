using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access;


namespace Bussines_Layer
{
    public class clsPerson
    {
        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        
        public string FullName { get { return this.FirstName + " " + this.SecondName + " " + this.ThirdName + " " + this.LastName; } }

        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }

        public int Gender { get; set; }
        public string GenderText
        { get
            {
                if (this.Gender == 0)
                    return "Male";

                return "Female";
            } 
        }

        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int CountryID { get; set; }
        public string ImagePath { get; set; }

        private enum enMode { AddNew, Update };

        enMode Mode { get; set; }

        public clsPerson()
        {
            PersonID = -1;
            NationalNo = string.Empty;
            FirstName = string.Empty;
            SecondName = string.Empty;
            ThirdName = string.Empty;
            LastName = string.Empty;
            Address = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            DateOfBirth = DateTime.Now;
            Gender = -1;
            CountryID = -1;
            ImagePath = string.Empty;

            Mode = enMode.AddNew;
        }

        private clsPerson(int userid, string nationalno, string firstname, string secondname, string thirdname, string lastname,
                           DateTime dateOfBirth, int gender, string address, string phone, string email,
                            int countryid, string imagepath)
        {
            PersonID = userid;
            NationalNo = nationalno;
            FirstName = firstname;
            SecondName = secondname;
            ThirdName = thirdname;
            LastName = lastname;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            Address = address;
            Phone = phone;
            Email = email;
            CountryID = countryid;
            ImagePath = imagepath != null ? imagepath : "";

            Mode = enMode.Update;
        }

        public static clsPerson FindPerson(int ID)
        {

            string firstname = string.Empty, lastname = string.Empty, secondname = string.Empty, thirdname = string.Empty,
                email = string.Empty, phone = string.Empty, address = string.Empty, imagepath = string.Empty, nationalno = string.Empty;

            DateTime dateOfBirth = DateTime.Now;

            int countryid = -1;
            int gender = -1;

            if (PeopleData.GetPersonByID(ID, ref nationalno, ref firstname, ref secondname, ref thirdname, ref lastname, ref dateOfBirth,
                                        ref gender, ref address, ref phone, ref email, ref countryid, ref imagepath))
            {
                return new clsPerson(ID, nationalno, firstname, secondname, thirdname, lastname, dateOfBirth, gender, address, phone, email, countryid, imagepath);
            }


            else { return null; }
        }

        public static clsPerson FindPersonByNationalNo(string nationalno)
        {

            string firstname = string.Empty, lastname = string.Empty, secondname = string.Empty, thirdname = string.Empty,
                email = string.Empty, phone = string.Empty, address = string.Empty, imagepath = string.Empty;

            DateTime dateOfBirth = DateTime.Now;

            int countryid = -1;
            int gender = -1;
            int personid = -1;

            if (PeopleData.GetPersonByNationalNo(nationalno, ref personid ,ref firstname, ref secondname, ref thirdname, ref lastname, ref dateOfBirth,
                                        ref gender, ref address, ref phone, ref email, ref countryid, ref imagepath))
            {
                return new clsPerson(personid, nationalno, firstname, secondname, thirdname, lastname, dateOfBirth, gender, address, phone, email, countryid, imagepath);
            }


            else { return null; }
        }

        public static bool IsExistByID(int ID)
        {
            return PeopleData.IsExistByID(ID);
        }
        
        public static bool IsExistByNatinalNo(string NatinalNo)
        {
            return PeopleData.IsExistByNationalNo(NatinalNo);
        }
        private bool _AddNewPerson()
        {
            PersonID = PeopleData.AddNew(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth,
                                       this.Gender, this.Address, this.Phone, this.Email, this.CountryID, this.ImagePath);

            return PersonID != -1;
        }

        private bool _UpdatePerson()
        {
            return PeopleData.Update(this.PersonID,this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth,
                                        this.Gender, this.Address, this.Phone, this.Email, this.CountryID, this.ImagePath);
        }

        public static bool DeletePerson(int ID)
        {
            if (!IsExistByID(ID)) { return false; }

            else { return PeopleData.Delete(ID); }
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else { return false; }

                case enMode.Update:
                    return _UpdatePerson();

                default:
                    return false;
            }
        }


        public static DataTable GetAllPeople()
        {
            return PeopleData.GetAllPeople();
        }

    }
}
