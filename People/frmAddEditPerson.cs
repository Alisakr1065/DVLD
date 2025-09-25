using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.Properties;
using Bussines_Layer;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace DVLD
{
    public partial class frmAddEditPerson : Form
    {

        public delegate void DataBackEventHandler(object sender, int PersonID);

        public DataBackEventHandler DataBack;


        private int _personid = -1;
        clsPerson Person = new clsPerson();
        private enum enMode { AddNew, Update }
        private enMode _Mode;


        const string ProjectImagesPath = "H:\\Programming\\DataBase\\C# & Database Connectivity\\Project\\DVLD People Images";
        
        string ToDeleteImagePath = "";
        string DestFullPath = "";
        string SourceFullPath = "";


        public frmAddEditPerson(int personid)
        {
            InitializeComponent();

            _personid = personid;
            lblPersonID.Text = personid.ToString();
            _Mode = personid == -1 ? enMode.AddNew: enMode.Update;
        }

        public frmAddEditPerson()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }


        private bool ControlValidating(System.Windows.Forms.TextBox ctrl, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(ctrl.Text))
            {
                e.Cancel = true;
                ctrl.Focus();
                errValidation.SetError(ctrl, "This Field is required!");
                return false;
            }
            else
            {
                e.Cancel = false;
                errValidation.SetError(ctrl, string.Empty);
                return true;
            }
        }

        private void tbFirstName_Validating(object sender, CancelEventArgs e)
        {
            ControlValidating((System.Windows.Forms.TextBox)sender, e);
        }

        private void tbSecondName_Validating(object sender, CancelEventArgs e)
        {
            ControlValidating((System.Windows.Forms.TextBox)sender, e);

        }

        private void tbThirdName_Validating(object sender, CancelEventArgs e)
        {
            ControlValidating((System.Windows.Forms.TextBox)sender, e);

        }

        private void tbLastName_Validating(object sender, CancelEventArgs e)
        {
            ControlValidating((System.Windows.Forms.TextBox)sender, e);
        }

        private void tbNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if(ControlValidating((System.Windows.Forms.TextBox)sender, e))
            {
                if(clsPerson.IsExistByNatinalNo(tbNationalNo.Text))
                {
                    e.Cancel = true;
                    tbNationalNo.Focus();
                    errValidation.SetError(tbNationalNo, "This National No already exists!");
                }
            }

        }

        private void tbEmail_Validating(object sender, CancelEventArgs e)
        {
            if (!string.IsNullOrEmpty(tbEmail.Text))
            {
                string pattern = @"^[^@\s]+@[^@\s]+\.com$";
                
                if (!Regex.IsMatch(tbEmail.Text, pattern, RegexOptions.IgnoreCase))
                {
                    e.Cancel = true;
                    tbEmail.Focus();
                    errValidation.SetError(tbEmail, "Enter a valid email");
                }
                else
                {
                    errValidation.SetError(tbEmail, string.Empty);
                }
            }
            
        }
        

        private void _LoadMaleFemaleImage()
        {
            if(string.IsNullOrEmpty(pbImage.ImageLocation) || !File.Exists(pbImage.ImageLocation))
            {
                if (rbMale.Checked && !rbFemale.Checked)
                {
                    pbImage.Image = Properties.Resources.profile;
                }
                else
                {
                    pbImage.Image = Properties.Resources.woman;
                }
                pbImage.ImageLocation = null;
            }
            
            
        }

        private void _LoadDataFromPerson()
        {

            tbFirstName.Text = Person.FirstName;
            tbSecondName.Text = Person.SecondName;
            tbThirdName.Text = Person.ThirdName;
            tbLastName.Text = Person.LastName;
            tbNationalNo.Text = Person.NationalNo;
            dtDateofBirth.Value = Person.DateOfBirth;
            tbEmail.Text = Person.Email;
            tbPhone.Text = Person.Phone;
            tbAddress.Text = Person.Address;
            cbCountries.Text = clsCountry.Find(Person.CountryID).CountryName;
            rbMale.Checked = Person.Gender == 0;
            rbFemale.Checked = Person.Gender == 1;

            
            if (!string.IsNullOrEmpty(Person.ImagePath) && File.Exists(Person.ImagePath))
            {
                pbImage.ImageLocation = Person.ImagePath;

                ToDeleteImagePath = Person.ImagePath;

                lnkRemoveImage.Visible = true;

            }

            else
            {
                pbImage.ImageLocation = string.Empty;
                ToDeleteImagePath = null;
                lnkRemoveImage.Visible = false;

            }
        }

        private void _FillcbCountries()
        {
            foreach (DataRow Country in clsCountry.GetAllCountries().Rows)
            {
                cbCountries.Items.Add(Country["CountryName"]);
            }
        }

        private void _LoadData()
        {
            _FillcbCountries();
            dtDateofBirth.MaxDate = DateTime.Now.AddYears(-18);

            if(_Mode == enMode.AddNew)
            {
                lblAddEditPerson.Text = "Add New Person";
                cbCountries.SelectedItem = "Egypt";
                lnkRemoveImage.Visible = false;
                rbMale.Checked = true;
                rbFemale.Checked = false;
            }

            else
            {
                Person = clsPerson.FindPerson(_personid);
                _LoadDataFromPerson();
                lblAddEditPerson.Text = "Update Person of ID = " + Person.PersonID;
            }
            _LoadMaleFemaleImage();
        }

        private void AddEditPerson_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private  void _LoadPersonData()
        {

            Person.FirstName = tbFirstName.Text.ToString();
            Person.SecondName = tbSecondName.Text;
            Person.ThirdName = tbThirdName.Text;
            Person.LastName = tbLastName.Text;
            Person.NationalNo = tbNationalNo.Text;
            Person.DateOfBirth = dtDateofBirth.Value;
            Person.Email = tbEmail.Text;
            Person.Phone = tbPhone.Text;
            Person.Address = tbAddress.Text;
            Person.CountryID = clsCountry.Find(cbCountries.Text).ID;

            Person.Gender = (rbMale.Checked && !rbFemale.Checked) ? 0 : 1;
           

            if (pbImage.ImageLocation != null && !string.IsNullOrEmpty(pbImage.ImageLocation.ToString()))
                Person.ImagePath = pbImage.ImageLocation.ToString();

            else
                Person.ImagePath = "";
        }

        private void _CopySelectedImage()
        {
            if (!string.IsNullOrEmpty(ToDeleteImagePath) && File.Exists(ToDeleteImagePath))
            {
                if (ToDeleteImagePath.StartsWith(ProjectImagesPath, StringComparison.OrdinalIgnoreCase))
                {
                    File.Delete(ToDeleteImagePath);
                }
            }
            File.Copy(SourceFullPath, DestFullPath, true);
            
            pbImage.ImageLocation = DestFullPath;
            ToDeleteImagePath = DestFullPath;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _LoadPersonData();

            if (!string.IsNullOrEmpty(SourceFullPath) && !string.IsNullOrEmpty(DestFullPath))
            {
                _CopySelectedImage();
                Person.ImagePath = DestFullPath;
            }
            else if (!string.IsNullOrEmpty(pbImage.ImageLocation))
            {
                Person.ImagePath = pbImage.ImageLocation;
            }
            else
            {
                Person.ImagePath = "";
            }



            if (Person != null)
            {
                if (Person.Save())
                {
                    MessageBox.Show("Saved Successfully");

                    _Mode = enMode.Update;
                    lblAddEditPerson.Text = "Update Person of ID = " + Person.PersonID;
                    lblPersonID.Text = Person.PersonID.ToString();
                    DataBack?.Invoke(this, Person.PersonID);

                }
                else
                {
                    MessageBox.Show("Failed");

                }
            }
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMale.Checked && !rbFemale.Checked)
            {
                pbImage.Image = Properties.Resources.profile;
            }
            else
            {
                pbImage.Image = Properties.Resources.woman;
            }
        }

        private void lblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ofdOpenImage.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            ofdOpenImage.FilterIndex = 1;
            ofdOpenImage.RestoreDirectory = true;


            if(!string.IsNullOrEmpty(pbImage.ImageLocation) && File.Exists(pbImage.ImageLocation))
            {
                ToDeleteImagePath = pbImage.ImageLocation;
            }


            if (ofdOpenImage.ShowDialog() == DialogResult.OK)
            {


                SourceFullPath = ofdOpenImage.FileName;

                DestFullPath = Path.Combine(ProjectImagesPath, Guid.NewGuid().ToString() + Path.GetExtension(SourceFullPath));
                
                
                pbImage.ImageLocation = SourceFullPath;
                //_CopySelectedImage();
                //pbImage.ImageLocation = ImageFullPath;

                lnkRemoveImage.Visible = true;

            }
        }

        private void lnkRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(MessageBox.Show("Are you sure?","Confirm",MessageBoxButtons.OKCancel) == DialogResult.OK)
            {


                if (!string.IsNullOrEmpty(ToDeleteImagePath) &&
        ToDeleteImagePath.StartsWith(ProjectImagesPath, StringComparison.OrdinalIgnoreCase) && File.Exists(ToDeleteImagePath))
                {
                    File.Delete(ToDeleteImagePath);
                }
                pbImage.ImageLocation = null;


                _LoadMaleFemaleImage();
                lnkRemoveImage.Visible = false;

                ToDeleteImagePath = "";
                SourceFullPath = "";
                DestFullPath = "";
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
