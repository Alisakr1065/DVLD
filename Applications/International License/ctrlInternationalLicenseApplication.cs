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
    public partial class ctrlInternationalLicenseApplication : UserControl
    {
        int _LocalLicenseID = -1;
        clsLocalLicense _LocalLicense;

        clsInternationalLicense _InternationalLicense;

        public clsInternationalLicense InternationalLicenseInfo 
        {
            get { return _InternationalLicense; }
            set {  _InternationalLicense = value; } 
        }
        public clsLocalLicense LocalLicenseInfo { get { return _LocalLicense; } }
        


        public ctrlInternationalLicenseApplication()
        {
            InitializeComponent();
        }

       private void _ResetData()
        {
            lblLocalLicenseID.Text = _LocalLicenseID.ToString();
            lblInternationalLicenseID.Text = "[N/A]";
            lblIntLicAppID.Text = "[N/A]";
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblIssueDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblExpirationDate.Text = ((DateTime.Now).AddYears(1)).ToString("dd/MMM/yyyy");
            lblFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees.ToString();
            lblCreatedByUser.Text = clsUser.FindUser(GlobalSettings.LoggedInUser.UserID).UserName.ToString();
        }
  
        private void _FillData()
        {
            if(_InternationalLicense != null)
            {
                lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
                lblIntLicAppID.Text = _InternationalLicense.ApplicationID.ToString();
                lblApplicationDate.Text = _InternationalLicense.ApplicationDate.ToString("dd/MMM/yyyy");
                lblIssueDate.Text = _InternationalLicense.IssueDate.ToString("dd/MMM/yyyy");
                lblExpirationDate.Text = _InternationalLicense.ExpirationDate.ToString("dd/MMM/yyyy");
                lblFees.Text = _InternationalLicense.PaidFees.ToString();
                lblCreatedByUser.Text = _InternationalLicense.UserInfo.UserName;
            }
        }

        public void LoadInfo(int LicenseId)
        {
            _LocalLicenseID = LicenseId;
            _LocalLicense = clsLocalLicense.Find(_LocalLicenseID);
            
            if (clsLocalLicense.DoesHaveAnInternationalLicense(_LocalLicenseID))
            {
                _InternationalLicense = clsInternationalLicense.FindByDriverID(_LocalLicense.LicenseID);
                _FillData();
                return;
            }

            _ResetData();

        }
    }
}
