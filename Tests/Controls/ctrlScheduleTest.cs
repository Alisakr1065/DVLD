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
    public partial class ctrlScheduleTest : UserControl
    {


        int _LocalDrivingLicenseApplicationID = -1;
        int _AppointmentID = -1;

        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        clsTestAppointment _TestAppointment;

        enum enMode { AddNew, Update };
        enMode _Mode;

        clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;

        enum enCreationMode { FirstTimeSchedule, RetakeTestSchedule };
        enCreationMode _CreationMode;


        public clsTestType.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {

                    case clsTestType.enTestType.VisionTest:
                        {
                            gbScheduleTest.Text = "Vision Test";
                            break;
                        }

                    case clsTestType.enTestType.WrittenTest:
                        {
                            gbScheduleTest.Text = "Written Test";
                            break;
                        }
                    case clsTestType.enTestType.PracticalTest:
                        {
                            gbScheduleTest.Text = "Practical Test";
                            break;


                        }
                }
            }
        }




        public ctrlScheduleTest()
        {
            InitializeComponent();
        }



        private bool isVisible = true;
        private void BlinkTimer_Tick(object sender, EventArgs e)
        {
            isVisible = !isVisible;
            lblErrMesage.Visible = isVisible;
        }


        public void LoadScheduleTest(int LocalDrivingLicenseApplicationID, int AppointmentID = -1)
        {

            _Mode = AppointmentID != -1 ? enMode.Update : enMode.AddNew;

            _AppointmentID = AppointmentID;

            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLDApplicationID(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No L.D.L Application Found with id = " + LocalDrivingLicenseApplicationID, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            _CreationMode = _LocalDrivingLicenseApplication.HasAttendedTest(_TestTypeID) ? 
                enCreationMode.RetakeTestSchedule : enCreationMode.FirstTimeSchedule;

            if (_CreationMode == enCreationMode.RetakeTestSchedule)
            {
                lblTitle.Text = "Schedule Retake Test";
                lblTitle.Location = new Point(35, 38);

                gbRetakeTestInfo.Enabled = true;
                lblRTAppID.Text = "0";
                lblRetakeTestFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).Fees.ToString();
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblTitle.Text = "Schedule Test";
                lblRetakeTestFees.Text = "0";
                lblRTAppID.Text = "N/A";
            }





            lblDLAppID.Text = _LocalDrivingLicenseApplicationID.ToString();
            lblDLClass.Text = _LocalDrivingLicenseApplication.licenseClassInfo.ClassName;
            lblName.Text = _LocalDrivingLicenseApplication.ApplicantFullName;
            lblTrials.Text = _LocalDrivingLicenseApplication.GetTotalTrialsPerTestType(_TestTypeID).ToString();


            if (_Mode == enMode.AddNew)
            {
                //dtpScheduleDate.Enabled = true;
                dtpScheduleDate.MinDate = DateTime.Now;

                lblTestFees.Text = clsTestType.GetTestTypeFees(_TestTypeID).ToString();

                lblRTAppID.Text = "N/A";

                _TestAppointment = new clsTestAppointment();

            }


            // in Update Mode
            else
            {
                if (!_LoadTestAppointmentData()) { return; }
            }


            lblTotalFees.Text = (Convert.ToSingle(lblTestFees.Text) + Convert.ToSingle(lblRetakeTestFees.Text)).ToString();


            if (!_HandleActiveAppointmentConstraint()) { return; }

            if (!_HandleLockedAppointmentConstraint()) { return; }

            if (!_HandlePreviousTestConstraint()) { return; }

            
        }



        private bool _HandleActiveAppointmentConstraint()
        {
            if( _Mode == enMode.AddNew && _LocalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_TestTypeID))
            {
                lblErrMesage.Text = "Already have an active appointment";
                lblErrMesage.Visible = true;
                BlinkTimer.Start();


                dtpScheduleDate.Enabled = false;
                gbRetakeTestInfo.Enabled = false;

                btnSave.Enabled = false;


                return false;
            }
            lblErrMesage.Visible = false;
            BlinkTimer.Stop();

            return true;
        }
        private bool _HandleLockedAppointmentConstraint()
        {
            if(_TestAppointment.IsLocked)
            {
                lblErrMesage.Text = "This appointment is Locked";
                lblErrMesage.Visible = true;
                BlinkTimer.Start();

                dtpScheduleDate.Enabled = false;
                gbRetakeTestInfo.Enabled = false;

                btnSave.Enabled = false;

                return false;
            }
            lblErrMesage.Visible = false;
            BlinkTimer.Stop();

            return true;
        }
        private bool _HandlePreviousTestConstraint()
        {
            switch(_TestTypeID)
            {
                case clsTestType.enTestType.VisionTest:
                    
                    lblErrMesage.Visible = false;
                    BlinkTimer.Stop();
                    return true;

                case clsTestType.enTestType.WrittenTest:

                    if(!_LocalDrivingLicenseApplication.HasPassedTest(clsTestType.enTestType.VisionTest))
                    {
                        lblErrMesage.Text = "This applicant hasn’t passed the vision test";
                        lblErrMesage.Visible = true;
                        BlinkTimer.Start();

                        dtpScheduleDate.Enabled = false;
                        gbRetakeTestInfo.Enabled = false;

                        btnSave.Enabled = false;

                        return false;
                    }
                    else 
                    {
                        lblErrMesage.Visible = false;
                        BlinkTimer.Stop();

                        btnSave.Enabled = true;
                        dtpScheduleDate.Enabled = true;
                    }
                    return true;

                case clsTestType.enTestType.PracticalTest:

                    if (!_LocalDrivingLicenseApplication.HasPassedTest(clsTestType.enTestType.WrittenTest))
                    {
                        lblErrMesage.Text = "This applicant hasn’t passed the Written test";
                        lblErrMesage.Visible = true;
                        BlinkTimer.Start();

                        dtpScheduleDate.Enabled = false;
                        gbRetakeTestInfo.Enabled = false;

                        btnSave.Enabled = false;

                        return false;
                    }
                    else
                    {
                        lblErrMesage.Visible = false;
                        BlinkTimer.Stop();

                        btnSave.Enabled = true;
                        dtpScheduleDate.Enabled = true;
                    }
                    return true;
            }

            return true;
        }


        private bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointment.Find(_AppointmentID);

            if (_TestAppointment == null) 
            {
                MessageBox.Show("Test Appointment Not Found");
                return false;
            }

            lblTestFees.Text = clsTestType.GetTestTypeFees(_TestTypeID).ToString();

            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 0)
            {
                dtpScheduleDate.MinDate = DateTime.Now;
            }
            else { dtpScheduleDate.MinDate = _TestAppointment.AppointmentDate; }

            dtpScheduleDate.Value = _TestAppointment.AppointmentDate;

            if(_TestAppointment.RetakeTestApplicationID != -1)
            {
                gbRetakeTestInfo.Enabled = true;

                lblTitle.Text = "Schedule Retake Test";
                lblRTAppID.Text = _TestAppointment.RetakeTestApplicationID.ToString();

                lblRetakeTestFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).Fees.ToString();
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblRetakeTestFees.Text = "0";
                lblRTAppID.Text = "N/A";
            }

            return true;

        }


        private bool _HandleRetakeTestApplication()
        {
            
            if (_Mode == enMode.AddNew && _CreationMode == enCreationMode.RetakeTestSchedule)
            {
                clsApplication RetakeTest = new clsApplication();

                RetakeTest.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                RetakeTest.ApplicationDate = DateTime.Now;
                RetakeTest.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                RetakeTest.ApplicationStatus = clsApplication.enApplicationStatus.New;
                RetakeTest.LastStatusDate = DateTime.Now;
                RetakeTest.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).Fees;
                RetakeTest.CreatedByUserID = GlobalSettings.LoggedInUser.UserID;


                if(!RetakeTest.Save())
                {
                    MessageBox.Show("Cannot save retake test application");

                    return false;
                }
                lblRTAppID.Text = RetakeTest.ApplicationID.ToString();
                _TestAppointment.RetakeTestApplicationID = RetakeTest.ApplicationID;
            }

            return true;


        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeTestApplication())
                return;

            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = dtpScheduleDate.Value;
            _TestAppointment.PaidFees = clsTestType.GetTestTypeFees(_TestTypeID);
            _TestAppointment.CreatedByUserID = GlobalSettings.LoggedInUser.UserID;
            _TestAppointment.TestTypeID = (int)_TestTypeID;
            _TestAppointment.IsLocked = false;




            if (_TestAppointment.Save())
            {
                _Mode = enMode.Update;
                MessageBox.Show("Saved Successfully");
            }
            else
            {
                MessageBox.Show("Failed to save the data");

            }
        }



       
    }
}
