using DVLD.Detain_Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Detain_License
{
    public partial class frmDetainLicensesMenu : Form
    {
        public frmDetainLicensesMenu()
        {
            InitializeComponent();
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicense detainLicense = new frmDetainLicense();
            detainLicense.ShowDialog();
        }

        private void btnManageDetaindeLicense_Click(object sender, EventArgs e)
        {
            frmManageDetainedLicenses ManageDetainedLicenses = new frmManageDetainedLicenses();
            ManageDetainedLicenses.ShowDialog();
        }

        private void btnReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense releaseDetainedLicense = new frmReleaseDetainedLicense();
            releaseDetainedLicense.ShowDialog();
        }
    }
}
