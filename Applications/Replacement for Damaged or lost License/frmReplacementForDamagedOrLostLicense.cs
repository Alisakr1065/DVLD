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
using static Bussines_Layer.clsApplication;

namespace DVLD.Manage_Applications.Applications.Replacement_for_Damaged_or_lost_License
{
    public partial class frmReplacementForDamagedOrLostLicense : Form
    {
        int _NewLicenseID = -1;

        clsApplication.enApplicationType _ApplicationType = clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;

        public frmReplacementForDamagedOrLostLicense()
        {
            InitializeComponent();
        }

        private void ctrlDriverLicenseWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;

            llShowLicensesHistory.Enabled = (SelectedLicenseID != -1);
            lblOldLicenseID.Text = SelectedLicenseID.ToString();

            if (SelectedLicenseID == -1)
            {
                btnIssueReplacement.Enabled = false;
                return;

            }



          if (!ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnIssueReplacement.Enabled = false;
                return;
            }

            else if (DateTime.Compare(ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.ExpirationDate, DateTime.Now) < 0)
            {
                MessageBox.Show($"This lisense is expired, Expiration Date was in ( " +
                    $"{ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.ExpirationDate.ToString("dd/MMM/yyyy")} ), You should Renew it", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnIssueReplacement.Enabled = false;
                return;
            }


            btnIssueReplacement.Enabled = true;
        }

        private void frmReplacementForDamagedOrLostLicense_Load(object sender, EventArgs e)
        {
            btnIssueReplacement.Enabled = false;
            llShowLicensesHistory.Enabled = false;
            llShowLicensesInfo.Enabled = false;
            rbDamagedLicense.Checked = true;
           
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblApplicationFees.Text = clsApplicationType.Find((int)_ApplicationType).Fees.ToString();
            lblCreatedByUser.Text = GlobalSettings.LoggedInUser.UserName;
        }
       
        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            clsLocalLicense ReplacedLicense = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.
                IssueReplacementForLicense(_ApplicationType, GlobalSettings.LoggedInUser.UserID);

            if (ReplacedLicense == null)
            {
                MessageBox.Show("Faild to Replace the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _NewLicenseID = ReplacedLicense.LicenseID;
            MessageBox.Show("Licensed Renewed Successfully with ID = " + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblRepLicAppID.Text = ReplacedLicense.ApplicationID.ToString();
            lblReplacedLicenseID.Text = _NewLicenseID.ToString();

            btnIssueReplacement.Enabled = false;
            ctrlDriverLicenseWithFilter1.FilterEnabled = false;

            llShowLicensesInfo.Enabled = true;
        }


        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDamagedLicense.Checked)
            {
                _ApplicationType = enApplicationType.ReplaceDamagedDrivingLicense;
                lblTitle.Text = "Replacement For Damaged License";
                pbTitle.Image = Properties.Resources.damaged;
            }
            else
            {
                _ApplicationType = enApplicationType.ReplaceLostDrivingLicense;
                lblTitle.Text = "Replacement For Lost License";
                pbTitle.Image = Properties.Resources.lost_or_stolen_of_credit_card_rgb_color_icon_2F2B5PJ;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory licenseHistory = new frmLicenseHistory(ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            licenseHistory.ShowDialog();
        }

        private void llShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDriverLicenseInfo licenesInfo = new frmDriverLicenseInfo(_NewLicenseID);
            licenesInfo.ShowDialog();
        }
    }
}
