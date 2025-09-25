using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bussines_Layer;

namespace DVLD
{
    public partial class ctrlPersonCard : UserControl
    {
        int _personid = -1; 
        clsPerson _person = new clsPerson();

        public ctrlPersonCard()
        {
            InitializeComponent();
        }

        public clsPerson SelectedPersonInfo { get { return _person; } }
        public int PersonID{ get { return _personid; } }

        public void LoadPersonInfo(int id)
        {
            _personid = id;
            _person = clsPerson.FindPerson(id);

            if(_person == null)
            {
                MessageBox.Show("Selcted Person not found");
                ResetPersonInfo();
                return;
            }
            _RefreshPersonCardData(this,id);
        }
        public void LoadPersonInfo(string nationalno)
        {
            _person = clsPerson.FindPersonByNationalNo(nationalno);

            if (_person == null)
            {
                MessageBox.Show("Selcted Person not found");
                ResetPersonInfo();
                return;
            }

            _RefreshPersonCardData(this, _person.PersonID);
        }
       
        private void ResetPersonInfo()
        {
            lnkEditPerson.Enabled = false;
            lblPersonID.Text = "[????]";
            lblDateofBirth.Text = "[????]";
            lblName.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblPhone.Text = "[????]";
            lblEmail.Text = "[????]";

            lblGender.Text = "[????]";
            lblCountry.Text = "[????]";
            LoadImage();
        }
        
        private void LoadImage()
        {
           if(_person != null)
            {
                if(_person.ImagePath == string.Empty)
                {
                    if (_person.Gender == 0)
                        pbImage.Image = Properties.Resources.profile;

                    else
                        pbImage.Image= Properties.Resources.woman;

                    return;
                }
                pbImage.ImageLocation = _person.ImagePath;
            }
        }


        private void _RefreshPersonCardData(object sender,int id)
        {
            _personid = id;
            lnkEditPerson.Enabled = true;


            lblPersonID.Text = _person.PersonID.ToString();
            lblDateofBirth.Text = _person.DateOfBirth.ToString();
            lblName.Text = _person.FirstName + " " + _person.SecondName + " " + _person.ThirdName + " " + _person.LastName;
            lblNationalNo.Text = _person.NationalNo;
            lblPhone.Text = _person.Phone;
            lblEmail.Text = _person.Email;
            lblAddress.Text = _person.Address;

            lblGender.Text = _person.Gender == 0 ? "Male" : "Female";
            lblCountry.Text = clsCountry.Find(_person.CountryID).CountryName;
            LoadImage();
        }
        


        private void lnkEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPerson Update = new frmAddEditPerson(_person.PersonID);
            Update.ShowDialog();
            LoadPersonInfo(_person.PersonID);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
