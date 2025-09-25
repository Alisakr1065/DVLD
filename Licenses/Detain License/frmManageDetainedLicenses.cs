using Bussines_Layer;
using DVLD.Drivers.Driver_License_Info;
using DVLD.Styles;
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
    public partial class frmManageDetainedLicenses : Form
    {
        public frmManageDetainedLicenses()
        {
            InitializeComponent();
        }

        private void _Refresh()
        {
            clsStyles.StyleDataGrid(ref dgvDetainedLicenses);
            dgvDetainedLicenses.DataSource = clsDetainLicense.GetAllDetainedLicenses();
            lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();

            dgvDetainedLicenses.Columns["ReleasedByUserID"].HeaderText = "Rel. By User ID";
            dgvDetainedLicenses.Columns["ReleasedByUserID"].Width = 110;

            dgvDetainedLicenses.Columns["ReleaseApplicationID"].HeaderText = "Rel. App ID";
            dgvDetainedLicenses.Columns["ReleaseApplicationID"].Width = 90;

            dgvDetainedLicenses.Columns["CreatedByUserID"].HeaderText = "Cer. By User ID";
            dgvDetainedLicenses.Columns["CreatedByUserID"].Width = 120;

            dgvDetainedLicenses.Columns["DetainDate"].HeaderText = "Detain Date";
            dgvDetainedLicenses.Columns["DetainDate"].Width = 140;

            dgvDetainedLicenses.Columns["FineFees"].HeaderText = "Fine Fees";
            dgvDetainedLicenses.Columns["FineFees"].Width = 100;

            dgvDetainedLicenses.Columns["LicenseID"].HeaderText = "License ID";
            dgvDetainedLicenses.Columns["LicenseID"].Width = 100;

            dgvDetainedLicenses.Columns["DetainID"].HeaderText = "Detain ID";
            dgvDetainedLicenses.Columns["DetainID"].Width = 100;



        }

        private void frmManageDetainedLicenses_Load(object sender, EventArgs e)
        {
            _Refresh();
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
        }

        private void parrotButton1_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPesronDetails person =
                new frmPesronDetails(clsLocalLicense.Find((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value).DriverInfo.PersonID);
            person.ShowDialog();
        }

        private void releaseThisDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            _Refresh();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDriverLicenseInfo licenseInfo = new frmDriverLicenseInfo((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);
            licenseInfo.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if ((bool)dgvDetainedLicenses.CurrentRow.Cells[5].Value)
            {
                releaseThisDetainedLicenseToolStripMenuItem.Enabled = false;
                return;
            }
            releaseThisDetainedLicenseToolStripMenuItem.Enabled = true;

        }
    }
}
