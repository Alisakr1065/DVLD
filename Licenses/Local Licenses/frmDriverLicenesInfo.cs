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

namespace DVLD.Drivers.Driver_License_Info
{
    public partial class frmDriverLicenseInfo : Form
    {
        int _LicenseID = -1;
        clsLocalLicense _License;

        public frmDriverLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
        }

        private void frmDriverLicenesInfo_Load_1(object sender, EventArgs e)
        {
            _License = clsLocalLicense.Find(_LicenseID);

            if (_License == null)
            {
                MessageBox.Show("No license found with id = " + _LicenseID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }


            ctrlDriverLicenseInfo1.LoadInfo(_LicenseID);
        }
    }
}
