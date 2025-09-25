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
    public partial class ctrlInternationalLicenseInfo : UserControl
    {
        public ctrlInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        public int _DriverID;
        public clsInternationalLicense _InternationalLicenseInfo;


        private void ResetData()
        {
            lblApplicationID.Text = "[N/A]";
            lblDriverID.Text = "[N/A]";
            lblName.Text = "[N/A]";
            lblInternationalLicenseID.Text = "[N/A]";
            lblLocalLicenseID.Text = "[N/A]";
            lblIssueDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblExpirationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblDateOfBirth.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblGender.Text = "[N/A]";
            lblIsActive.Text = "[N/A]";
            lblNationalNo.Text = "[N/A]";

        }

        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _InternationalLicenseInfo = clsInternationalLicense.FindByDriverID(_DriverID);
            
            
            ResetData();

            if (_InternationalLicenseInfo != null )
            {
                lblApplicationID.Text = _InternationalLicenseInfo.ApplicationID.ToString();
                lblDriverID.Text = _InternationalLicenseInfo.DriverID.ToString();
                lblName.Text = _InternationalLicenseInfo.ApplicantFullName;
                lblInternationalLicenseID.Text = _InternationalLicenseInfo.InternationalLicenseID.ToString();
                lblLocalLicenseID.Text = _InternationalLicenseInfo.IssuedUsingLocalLicenseID.ToString();
                lblIssueDate.Text = _InternationalLicenseInfo.IssueDate.ToString("dd/MMM/yyyy");
                lblExpirationDate.Text = _InternationalLicenseInfo.ExpirationDate.ToString("dd/MMM/yyyy");
                lblDateOfBirth.Text = _InternationalLicenseInfo.DriverInfo.PersonInfo.DateOfBirth.ToString("dd/MMM/yyyy");
                lblGender.Text = _InternationalLicenseInfo.DriverInfo.PersonInfo.GenderText;
                lblIsActive.Text = _InternationalLicenseInfo.IsActive.ToString();
                lblNationalNo.Text = _InternationalLicenseInfo.DriverInfo.PersonInfo.NationalNo;
            }


        }
    }
}
