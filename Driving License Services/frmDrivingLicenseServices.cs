using DVLD.Applications;
using DVLD.License.Issue_International_Driving_License;
using DVLD.Manage_Applications.Applications.Renew_Driving_License;
using DVLD.Manage_Applications.Applications.Replacement_for_Damaged_or_lost_License;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Driving_License_Services
{
    public partial class frmDrivingLicenseServices : Form
    {
        public frmDrivingLicenseServices()
        {
            InitializeComponent();
        }

        private void btnNewLocalDrivingLicense_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication localDrivingLicenseApplication = new frmAddUpdateLocalDrivingLicenseApplication();
            localDrivingLicenseApplication.ShowDialog();
        }

        private void btnNewInternationalDrivingLicense_Click(object sender, EventArgs e)
        {
            frmIssueInternationalDrivingLicense localDrivingLicenseApplication = new frmIssueInternationalDrivingLicense();
            localDrivingLicenseApplication.ShowDialog();
        }

        private void btnRenewDrivingLicense_Click(object sender, EventArgs e)
        {
            frmRenewDrivingLicense renewDrivingLicense = new frmRenewDrivingLicense();
            renewDrivingLicense.ShowDialog();
        }

        private void btnReplacementLostOrDamagedLicense_Click(object sender, EventArgs e)
        {
            frmReplacementForDamagedOrLostLicense frmReplacement = new frmReplacementForDamagedOrLostLicense();
            frmReplacement.ShowDialog();
        }
    }
}
