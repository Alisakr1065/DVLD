using Bussines_Layer;
using DVLD.Controls;
using DVLD.Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License.Issue_International_Driving_License
{
    public partial class frmIssueInternationalDrivingLicense : Form
    {
        clsInternationalLicense _InternationalLicense = new clsInternationalLicense();
        clsLocalLicense _LocalLicense;
        public frmIssueInternationalDrivingLicense()
        {
            InitializeComponent();
        }


        private void ctrlDriverLicenseWithFilter1_OnLicenseSelected(int obj)
        {

            llShowLicensesHistory.Enabled = obj != -1;
            llShowLicensesInfo.Enabled = false;


            _LocalLicense = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo;       

            if (_LocalLicense == null)
            {
                _ResetInterntionalLicense();
                return;
            }

            llShowLicensesHistory.Enabled = true;

            lblLocalLicenseID.Text = _LocalLicense.LicenseID.ToString();

            if (clsLocalLicense.DoesHaveAnInternationalLicense(ctrlDriverLicenseWithFilter1.LicenseID))
            {
                _InternationalLicense = clsInternationalLicense.FindByDriverID(_LocalLicense.DriverID);

                _FillInterntionalLicense();

                MessageBox.Show("Already have an international license", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                llShowLicensesInfo.Enabled = true;
            }

            else if (!_LocalLicense.IsActive || DateTime.Compare(_LocalLicense.ExpirationDate, DateTime.Now) < 0)
            {
                MessageBox.Show("This License is not active or expired", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                btnIssue.Enabled = false;
            }
            

            else
                btnIssue.Enabled = true;


        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory licenseHistory = new frmLicenseHistory(_InternationalLicense.ApplicantPersonID);
            licenseHistory.ShowDialog();
        }

        private void _FillInterntionalLicense()
        {
            lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblIntLicAppID.Text = _InternationalLicense.ApplicationID.ToString();
            lblApplicationDate.Text = _InternationalLicense.ApplicationDate.ToString("dd/MMM/yyyy");
            lblIssueDate.Text = _InternationalLicense.IssueDate.ToString("dd/MMM/yyyy");
            lblExpirationDate.Text = _InternationalLicense.ExpirationDate.ToString("dd/MMM/yyyy");


            btnIssue.Enabled = false;
            llShowLicensesInfo.Enabled = true;
        }
        private void _ResetInterntionalLicense()
        {
            lblLocalLicenseID.Text = "[N/A]";
            lblInternationalLicenseID.Text = "[N/A]";
            lblIntLicAppID.Text = "[N/A]";
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblIssueDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblExpirationDate.Text = ((DateTime.Now).AddYears(1)).ToString("dd/MMM/yyyy");
            lblFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees.ToString();
            lblCreatedByUser.Text = clsUser.FindUser(GlobalSettings.LoggedInUser.UserID).UserName.ToString();

            llShowLicensesHistory.Enabled = false;
            llShowLicensesInfo.Enabled = false;
            btnIssue.Enabled = false;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {


            _InternationalLicense = new clsInternationalLicense();
            //those are the information for the base application, because it inhirts from application, they are part of the sub class.

            _InternationalLicense.ApplicantPersonID = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            _InternationalLicense.ApplicationDate = DateTime.Now;
            _InternationalLicense.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            _InternationalLicense.LastStatusDate = DateTime.Now;
            _InternationalLicense.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees;
            _InternationalLicense.CreatedByUserID = GlobalSettings.LoggedInUser.UserID;


            _InternationalLicense.DriverID = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.DriverID;
            _InternationalLicense.IssuedUsingLocalLicenseID = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.LicenseID;
            _InternationalLicense.IssueDate = DateTime.Now;
            _InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);

            _InternationalLicense.CreatedByUserID = GlobalSettings.LoggedInUser.UserID;



            if(!_InternationalLicense.Save())
            {
                MessageBox.Show($"Failed to Issue International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            MessageBox.Show($"License issued successfully with id {_InternationalLicense.InternationalLicenseID}", "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _FillInterntionalLicense();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDriverInternationalLicenseInfo internationalLicenseInfo = 
                new frmDriverInternationalLicenseInfo(_InternationalLicense.DriverID);
            internationalLicenseInfo.ShowDialog();
        }

        private void frmIssueInternationalDrivingLicense_Load(object sender, EventArgs e)
        {

            _ResetInterntionalLicense();



        }



    }
    
}
