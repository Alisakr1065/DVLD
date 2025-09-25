using Bussines_Layer;
using DVLD.Styles;
using DVLD.Tests.Schedule_Tests.Take_Test;
using DVLD.Tests.Vision_Test;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Tests.Schedule_Tests
{
    public partial class frmTestAppointment : Form
    {

        int _LDLAppID = -1;
        clsLocalDrivingLicenseApplication _LDLApp = new clsLocalDrivingLicenseApplication();
        clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;

        public frmTestAppointment(int LocalDrivingLicenseApplicationID, clsTestType.enTestType testType)
        {
            InitializeComponent();
            _LDLAppID = LocalDrivingLicenseApplicationID;
            _TestType = testType;
        }



        private void RefreshData()
        {
            if(_LDLAppID == -1)
            {
                MessageBox.Show("Not Found");
                this.Close();
                return;
            }



            _LDLApp = clsLocalDrivingLicenseApplication.FindByLDApplicationID(_LDLAppID);
            ctrlDrivingLicenseApplication1.LoadApplicationInfo(_LDLAppID);
            
            dgvAppointments.DataSource = clsTestAppointment.GetAppointmentPerLDLAppAndTestType(_LDLAppID, _TestType);

            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            switch(_TestType)
            {
                case clsTestType.enTestType.VisionTest:
                    lblTitle.Text = "Vision Test Appointment";
                    break;

                case clsTestType.enTestType.WrittenTest:
                    lblTitle.Text = "Written Test Appointment";
                    break;

                case clsTestType.enTestType.PracticalTest:
                    lblTitle.Text = "Practical Test Appointment";
                    break;
            }

        }

        private void frmVisionTestAppointment_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {

            // step1: check if there is an active Scheduled Test

            if (_LDLApp.IsThereAnActiveScheduledTest(_TestType))
            {
                MessageBox.Show("This Person already have an incomplete appointment, Can't Schedule another one");
                return;
            }


            // step2: check if the test was passed

            clsTest LastTest = _LDLApp.GetLastTestPerTestType(_TestType);

            if (LastTest == null)
            {
                frmScheduleTest frmTest1 = new frmScheduleTest(_LDLAppID,  _TestType);
                frmTest1.ShowDialog();
                RefreshData();
                return;
            }

            if (LastTest.TestResult == true)
            {
                MessageBox.Show("The Test was passed");
                return;
            }


            // step 3: Failed in the test and have to  Retake it


            frmScheduleTest frmTest2 = new frmScheduleTest(_LDLAppID, _TestType);
            frmTest2.ShowDialog();
            RefreshData();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmScheduleTest vTest =
                new frmScheduleTest(_LDLApp.LocalDrivingLicenseApplicationID, _TestType, (int)dgvAppointments.CurrentRow.Cells[0].Value);

            vTest.ShowDialog();
            RefreshData();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTakeTest takeTest = new frmTakeTest((int)dgvAppointments.CurrentRow.Cells[0].Value);
            takeTest.ShowDialog();
            RefreshData();

        }

        private void cmsAppointments_Opening(object sender, CancelEventArgs e)
        {
            
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
