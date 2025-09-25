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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Bussines_Layer.clsApplication;

namespace DVLD.Detain_Licenses
{
    public partial class frmDetainLicense : Form
    {
        public frmDetainLicense()
        {
            InitializeComponent();
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            btnDetain.Enabled = false;
            llShowLicensesHistory.Enabled = false;
            llShowLicensesInfo.Enabled = false;

            lblDetainDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblCreatedByUser.Text = GlobalSettings.LoggedInUser.UserName;
        }

        private void ctrlDriverLicenseWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;

            llShowLicensesHistory.Enabled = (SelectedLicenseID != -1);
            llShowLicensesInfo.Enabled = (SelectedLicenseID != -1);
            lblLicenseID.Text = SelectedLicenseID.ToString();

            if (SelectedLicenseID == -1)
            {
                btnDetain.Enabled = false;
                return;

            }


            

            if (DateTime.Compare(ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.ExpirationDate, DateTime.Now) < 0)
            {
                MessageBox.Show($"This lisense is expired, Expiration Date was in ( " +
                    $"{ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.ExpirationDate.ToString("dd/MMM/yyyy")} )", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnDetain.Enabled = false;
                return;
            }

            else if (clsDetainLicense.IsLicenseDetaind(SelectedLicenseID))
            {
                MessageBox.Show($"This lisense is Detained, choose another one", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnDetain.Enabled = false;
                return;
            }

            btnDetain.Enabled = true;
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(tbFineFees.Text.Trim()))
            {
                MessageBox.Show("Please enter Fine Fees?", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to detain this license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            int DetainID = ctrlDriverLicenseWithFilter1.SelectedLicenseInfo.
               DetainLicense(Convert.ToSingle(tbFineFees.Text), GlobalSettings.LoggedInUser.UserID);

            if (DetainID == -1)
            {
                MessageBox.Show("Faild to Detain the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show("Licensed Detained Successfully with ID = " + DetainID.ToString(), "License detained", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblDetainID.Text = DetainID.ToString();

            btnDetain.Enabled = false;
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

        private void tbFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbFineFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbFineFees, "Fees cannot be empty!");
                return;
            }
            else
            {
                errorProvider1.SetError(tbFineFees, null);

            }
            

       
            var pattern = @"^[0-9]*(?:\.[0-9]*)?$";

            var regex = new Regex(pattern);

             

            if (!regex.IsMatch(tbFineFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbFineFees, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(tbFineFees, null);
            }
            ;
        }

        private void tbFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                    e.Handled = true;
                    return;
            }

            e.Handled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    
}
