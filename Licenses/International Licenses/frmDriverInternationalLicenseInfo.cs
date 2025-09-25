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

namespace DVLD.Licenses
{
    public partial class frmDriverInternationalLicenseInfo : Form
    {
        int _DriverID = -1;
        clsInternationalLicense _InternationalLicense;

        public frmDriverInternationalLicenseInfo(int DriverID)
        {
            InitializeComponent();
            _DriverID = DriverID;
        }

        private void frmDriverInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            _InternationalLicense = clsInternationalLicense.FindByDriverID(_DriverID);

            if ( _InternationalLicense == null )
            {
                MessageBox.Show("No licenses found for driver with id = " + _DriverID, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlInternationalLicenseInfo1.LoadInfo(_DriverID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
