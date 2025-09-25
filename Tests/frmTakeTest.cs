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

namespace DVLD.Tests.Schedule_Tests.Take_Test
{
    public partial class frmTakeTest : Form
    {
        int _AppointmentID = -1;
        clsTestAppointment testAppointment;
        clsTest _Test;

        public frmTakeTest(int AppointmentID)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
        }


        private bool isVisible = true;
        private void BlinkTimer_Tick(object sender, EventArgs e)
        {
            isVisible = !isVisible;
            lblErrMesage.Visible = isVisible;
        }



        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlTests1.LoadTestAppointment(_AppointmentID);
            testAppointment = clsTestAppointment.Find(_AppointmentID);

            if (testAppointment.IsLocked) 
            { 
                btnSave.Enabled = false; 

                rbFailed.Enabled = false;
                rbPassed.Enabled = false;
                tbNotes.Enabled = false;

                lblErrMesage.Visible = true;
                BlinkTimer.Start();
            }
            else
            {
                btnSave.Enabled = true;

                rbFailed.Enabled = true;
                rbPassed.Enabled = true;

                rbPassed.Checked = false;
                rbFailed.Checked = true;


                tbNotes.Enabled = true;


                lblErrMesage.Visible = false;
                BlinkTimer.Stop();
            }
        }

        private void rbFailed_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFailed.Checked) { rbPassed.Checked = false; }
        }

        private void rbPassed_CheckedChanged(object sender, EventArgs e)
        {
            if(rbPassed.Checked) { rbFailed.Checked = false; }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnSave_Click(object sender, EventArgs e)
        {

            _Test = new clsTest();
            _Test.TestAppointmentID = _AppointmentID;
            _Test.TestResult = rbFailed.Checked? false : true;

            if (tbNotes.Text == string.Empty)
                _Test.Notes = null;

            else { _Test.Notes = tbNotes.Text; }

                
            _Test.CreatedByUserID = GlobalSettings.LoggedInUser.UserID;


            if(_Test.Save())
            {
                MessageBox.Show("Saved");
                ctrlTests1.TestID = _Test.TestID;
                clsTestAppointment.LockAppointment(_AppointmentID);
            }
            else
                MessageBox.Show("failed");

        }


        
    }
}
