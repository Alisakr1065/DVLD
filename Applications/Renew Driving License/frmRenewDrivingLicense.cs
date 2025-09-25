using Bussines_Layer;
using DVLD.Drivers.Driver_License_Info;
using DVLD.License;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Manage_Applications.Applications.Renew_Driving_License
{
    public partial class frmRenewDrivingLicense : Form
    {

        int _NewLicenseID = -1;
        public frmRenewDrivingLicense()
        {
            InitializeComponent();
        }

      
      
        private void ctrlDriverLicenseWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;

            if (SelectedLicenseID == -1)
                return;

            lblOldLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicensesHistory.Enabled = SelectedLicenseID != -1;

            int DefaultValidityLength = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.LicenseClassInfo.DefaultValidityLength;
            lblExpirationDate.Text = DateTime.Now.AddYears(DefaultValidityLength).ToString("dd/MMM/yyyy");

            lblLicenseFees.Text = clsLicenseClass.Find(ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.LicenseClass).ClassFees.ToString();

            lblTotalFees.Text = (Convert.ToSingle(lblLicenseFees.Text) + Convert.ToSingle(lblApplicationFees.Text)).ToString();
            tbNotes.Text = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.Notes;

            if (DateTime.Compare(ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.ExpirationDate, DateTime.Now) >= 0)
            {
                MessageBox.Show($"This lisense is not expired yet, Expiration Date = " +
                    $"{ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.ExpirationDate.ToString("dd/MMM/yyyy")}", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnRenewLicense.Enabled = false;
                return;
            }

            else if (!ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;
            }

            btnRenewLicense.Enabled = true;

        }

        private void frmRenewDrivingLicense_Load(object sender, EventArgs e)
        {
            
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblIssueDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");

            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).Fees.ToString();
            lblCreatedByUser.Text = GlobalSettings.LoggedInUser.UserName;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            clsLocalLicense NewLicense = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.
                RenewLicense(tbNotes.Text.Trim(), GlobalSettings.LoggedInUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _NewLicenseID = NewLicense.LicenseID;
            MessageBox.Show("Licensed Renewed Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblRenLicAppID.Text = NewLicense.ApplicationID.ToString();
            lblRenewedLicenseID.Text = _NewLicenseID.ToString();

            btnRenewLicense.Enabled = false;
            ctrlDriverLicenseWithFilter1.FilterEnabled = false;

            llShowLicensesInfo.Enabled = true;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDriverLicenseInfo licenesInfo = new frmDriverLicenseInfo(ctrlDriverLicenseWithFilter1.LicenseID);
            licenesInfo.ShowDialog();
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory licenseHistory = new frmLicenseHistory(ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            licenseHistory.ShowDialog();
        }
    }
}
