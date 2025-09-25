using Bussines_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {

        int _LicenseID = -1;
        clsLocalLicense _License = new clsLocalLicense();

        public int LicenseID { get { return _LicenseID; } }
        public clsLocalLicense LicenseInfo { get { return _License; } }


        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }


        public void _ResetLicenseInfo()
        {
            lblClass.Text = "[N/A]";
            lblName.Text = "[N/A]";
            lblLicenseID.Text = "[N/A]";
            lblNationalNo.Text = "[N/A]";
            lblIssueDate.Text = "[N/A]";
            lblIsActive.Text = "[N/A]";


            lblNotes.Text = "[N/A]";

            lblGender.Text = "[N/A]";
            lblDateOfBirth.Text = "[N/A]";
            lblDriverID.Text = "[N/A]";
            lblExpirationDate.Text = "N/A";

            lblIssueReason.Text = "[N/A]";

            //To be Handled
            lblIsDetained.Text = "[N/A]";
            pictureBox1.Image = Properties.Resources.ImageNotFound;

        }


        private void _FillLicenseInfo()
        {


            lblClass.Text = clsLicenseClass.Find(_License.LicenseClass).ClassName;
            lblName.Text = _License.DriverInfo.PersonInfo.FullName;
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo.ToString();
            lblIssueDate.Text = _License.IssueDate.ToString("dd/MMM/yyyy");
            lblIsActive.Text = _License.IsActive?"Yes" : "No";


            lblNotes.Text = _License.Notes == string.Empty ? "No Notes" : _License.Notes;

            lblGender.Text = _License.DriverInfo.PersonInfo.GenderText;
            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToString("dd/MMM/yyyy");
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToString("dd/MMM/yyyy");

            lblIssueReason.Text = _License.IssueReasonText;

            lblIsDetained.Text = clsDetainLicense.IsLicenseDetaind(_LicenseID) ? "Yes": "No";


            if(_License.DriverInfo.PersonInfo.ImagePath == string.Empty)
            {
                if (_License.DriverInfo.PersonInfo.Gender == 0)
                {
                    pictureBox1.Image = Properties.Resources.profile;
                }
                else
                {
                    pictureBox1.Image = Properties.Resources.woman;

                }
            }

            else
            {
                pictureBox1.ImageLocation = _License.DriverInfo.PersonInfo.ImagePath;

            }
        }

        public bool LoadInfo(int licenseID)
        {
            _LicenseID = licenseID;

            _License = clsLocalLicense.Find(_LicenseID);

            if(_License == null)
            {
                _LicenseID = -1;
                MessageBox.Show($"No License found with id = { licenseID }." , "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _ResetLicenseInfo();
                return false;
            }

            _FillLicenseInfo();
            return true;

        }
    }
}
