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

namespace DVLD.Detain_Licenses
{
    public partial class frmReleaseDetainedLicense : Form
    {
        int _LicenseID = -1;

        public frmReleaseDetainedLicense()
        {
            InitializeComponent();
        }

        public frmReleaseDetainedLicense(int licenseID)
        {
            InitializeComponent();
            _LicenseID = licenseID;
        }

        private void _LoadData()
        {
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).Fees.ToString();
            lblCreatedByUser.Text = GlobalSettings.LoggedInUser.UserName;

            lblDetainID.Text = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.DetainedInfo.DetainID.ToString();
            lblLicenseID.Text = ctrlDriverLicenseWithFilter1.LicenseID.ToString();

            lblDetainDate.Text = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.DetainedInfo.DetainDate.ToString("dd/MMM/yyyy");
            lblFineFees.Text = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.DetainedInfo.FineFees.ToString();

            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblFineFees.Text)).ToString();
        }
        private void _ResetData()
        {
            lblDetainID.Text = "[N/A]";
            lblApplicationID.Text = "[N/A]";
            lblLicenseID.Text = "[N/A]";
            lblCreatedByUser.Text = "[N/A]";
            lblApplicationFees.Text = "[$$$$]";
            lblFineFees.Text = "[$$$$]";
            lblTotalFees.Text = "[$$$$]";
            lblDetainDate.Text = "[??/??/????]";
        }

        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {

            _ResetData();

            if (_LicenseID != -1)
            {
                ctrlDriverLicenseWithFilter1.LicenseID = _LicenseID;
                ctrlDriverLicenseWithFilter1.FilterEnabled = false;

                ctrlDriverLicenseWithFilter1.LoadLicenseInfo(_LicenseID);
                _LoadData();

                btnRelease.Enabled = true;
                llShowLicensesHistory.Enabled = true;
                llShowLicensesInfo.Enabled = true;
                return;
            }



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlDriverLicenseWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;

            llShowLicensesHistory.Enabled = (SelectedLicenseID != -1);
            llShowLicensesInfo.Enabled = (SelectedLicenseID != -1);
            lblLicenseID.Text = SelectedLicenseID.ToString();

            if (SelectedLicenseID == -1)
            {
                btnRelease.Enabled = false;
                _ResetData();

                return;

            }

            
            if (!clsDetainLicense.IsLicenseDetaind(SelectedLicenseID))
            {
                MessageBox.Show($"This lisense is not Detained, choose another one", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnRelease.Enabled = false;
                _ResetData();

                return;
            }


            _LoadData();

            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release this detained license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            int ApplicationID = -1;

            if (!ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.ReleaseDetainedLicense(GlobalSettings.LoggedInUser.UserID, ref ApplicationID))
            {
                MessageBox.Show("Faild to Release Detained the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show("Detained Licensed Released Successfully with Application ID = " + ApplicationID.ToString(), "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblApplicationID.Text = ApplicationID.ToString();

            btnRelease.Enabled = false;
            ctrlDriverLicenseWithFilter1.FilterEnabled = false;

            llShowLicensesInfo.Enabled = true;
        }

        private void llShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDriverLicenseInfo licenseInfo = new frmDriverLicenseInfo(ctrlDriverLicenseWithFilter1.LicenseID);
            licenseInfo.ShowDialog();
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory licenseHistory = new frmLicenseHistory(ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            licenseHistory.ShowDialog();
        }
    }
}
