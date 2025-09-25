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

namespace DVLD.Applications.Application_Details
{
    public partial class frmLocalDrivingLicenseApplicationDetails : Form
    {
        int _LDAppID = -1;
        clsLocalDrivingLicenseApplication _LDApp = new clsLocalDrivingLicenseApplication();

        public frmLocalDrivingLicenseApplicationDetails(int id)
        {
            InitializeComponent();
            _LDAppID = id;
        }

        private void frmApplicationDetails_Load(object sender, EventArgs e)
        {
            if (_LDAppID == -1)
            {
                MessageBox.Show("this id is not exist");
                this.Close();
                return;
            }


            _LDApp = clsLocalDrivingLicenseApplication.FindByLDApplicationID(_LDAppID);
            if (_LDApp == null)
            {
                MessageBox.Show("this application is not exist");
                this.Close();
                return;
            }

            ctrlDrivingLicenseApplication1.LoadApplicationInfo(_LDAppID);
        }
    }
}
