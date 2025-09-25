using Bussines_Layer;
using DVLD.Applications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Controls
{
    public partial class ctrlDrivingLicenseApplication : UserControl
    {
        public ctrlDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        int _LDLApplicationid = -1;
        clsLocalDrivingLicenseApplication _Application = new clsLocalDrivingLicenseApplication();

        public clsLocalDrivingLicenseApplication SelectedLocalDrivingLicenseApplication { get { return _Application; } }

        public int LDLApplicationId { get { return _LDLApplicationid; } }

        private void ResetPersonInfo()
        {
            llShowLicenceInfo.Enabled = false;

            lblLocalDrivingLicenseApplicationID.Text = "[????]";
            lblAppliedFor.Text = "[????]";
            lblPassedTests.Text = "0";
        }


        public void LoadApplicationInfo(int id)
        {
            _LDLApplicationid = id;
            _Application = clsLocalDrivingLicenseApplication.FindByLDApplicationID(id);

            if (_Application == null)
            {
                MessageBox.Show("Selcted Application not found");
                ResetPersonInfo();
                return;
            }
            _RefreshApplicationCardData(this, id);
            ctrlBasicApplicationCard1.LoadApplicationInfo(_Application.ApplicationID);
        }


        private void _RefreshApplicationCardData(object sender, int id)
        {
            _LDLApplicationid = id;

            llShowLicenceInfo.Enabled = true;

            lblLocalDrivingLicenseApplicationID.Text = _Application.LocalDrivingLicenseApplicationID.ToString();
            lblAppliedFor.Text = _Application.licenseClassInfo.ClassName.ToString();
            lblPassedTests.Text = clsTest.GetPassedTestCount(_Application.LocalDrivingLicenseApplicationID).ToString() + "/3";

        }


        private void llShowLicenceInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Not perfromed yet!");
        }
    }
}
