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

namespace DVLD.Controls
{
    public partial class ctrlTests : UserControl
    {
        int _TestID = -1;
        int _TestAppointmentID = -1;
        clsTestAppointment _testAppointment;

        public clsTestAppointment SelectedTestAppointment { get { return _testAppointment; } }
        public int SelectedTestAppointmentID { get { return _TestAppointmentID; } }
        public int TestID 
        { 
            set 
            { 
                _TestID = value;

                if (_TestID != -1) { lblTestID.Text = _TestID.ToString(); }
                else { lblTestID.Text = "N/A"; }
            } 
            
        }



        public ctrlTests()
        {
            InitializeComponent();
        }

        private void _FillData()
        {
            lblDLAppID.Text = _testAppointment.LocalDrivingLicenseApplicationID.ToString();
            lblAppointmentDate.Text = _testAppointment.AppointmentDate.ToShortDateString();
            lblDLClass.Text = _testAppointment.LocalDrivingLicenseApplicationInfo.licenseClassInfo.ClassName;
            lblName.Text = _testAppointment.LocalDrivingLicenseApplicationInfo.ApplicantFullName;
            lblTestFees.Text = _testAppointment.PaidFees.ToString();

            clsTestType.enTestType TestType = (clsTestType.enTestType)_testAppointment.TestTypeID;

            lblTrial.Text = clsLocalDrivingLicenseApplication.GetTotalTrialsPerTestType(_testAppointment.LocalDrivingLicenseApplicationID, TestType).ToString();

            if (_TestID == -1) { lblTestID.Text = "N/A"; }
            else { lblTestID.Text = _TestID.ToString(); }
        }

        public void LoadTestAppointment(int id)
        {
            _TestAppointmentID = id;

            _testAppointment = clsTestAppointment.Find(id);

            

            _FillData();
        }
    }
}
