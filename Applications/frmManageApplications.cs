using Bussines_Layer;
using DVLD.Applications.Application_Details;
using DVLD.Drivers.Driver_License_Info;
using DVLD.License;
using DVLD.License.Issue_International_Driving_License;
using DVLD.Licenses;
using DVLD.Styles;
using DVLD.Tests.Schedule_Tests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications
{
    public partial class frmManageApplications : Form
    {
        public frmManageApplications()
        {
            InitializeComponent();
        }

        clsLocalDrivingLicenseApplication localDrivingLicenseApplication;

        private DataTable _dtAllLDLApplications;
        private DataTable _dtAllINTLApplications;

        private void _FillcbFilters()
        {
            cbFilters.Items.Add("None");
            cbFilters.SelectedIndex = 0;

            foreach (DataColumn clmn in _dtAllLDLApplications.Columns)
            {
                cbFilters.Items.Add(clmn.ColumnName);
            }
        }

        private void _RefreshLocalLicensesData()
        {
            _dtAllLDLApplications = clsLocalDrivingLicenseApplication.GetAllDVLApplications();
            _dtAllLDLApplications.Columns[0].ColumnName = "LocalDrivingLicenseApplicationID";

            _FillcbFilters();


            dgvLDLApplications.DataSource = _dtAllLDLApplications;
            lblRecords_Count.Text = dgvLDLApplications.Rows.Count.ToString();


            tbFilter.Visible = false;
        }

        private void _FillcbINTAppFilters()
        {
            cbINTAppFilter.Items.Add("None");
            cbINTAppFilter.SelectedIndex = 0;

            foreach (DataColumn clmn in _dtAllINTLApplications.Columns)
            {
                cbINTAppFilter.Items.Add(clmn.ColumnName);
            }
        }

        private void _RefreshInternationalLicensesData()
        {
            _dtAllINTLApplications = clsInternationalLicense.GetAllInternationalLicenses();

            _dtAllINTLApplications.Columns["InternationalLicenseID"].ColumnName = "Int.Lic ID";
            _dtAllINTLApplications.Columns["IssuedUsingLocalLicenseID"].ColumnName = "LocalLicenseID";

            _FillcbINTAppFilters();

            dgvInternationalLicenses.DataSource = _dtAllINTLApplications;
            lblIntLicRecordsCount.Text = dgvInternationalLicenses.Rows.Count.ToString();
        }

        private void frmManageApplications_Load(object sender, EventArgs e)
        {

            _RefreshLocalLicensesData();
            _RefreshInternationalLicensesData();

            clsStyles.StyleDataGrid(ref dgvLDLApplications);
            clsStyles.StyleDataGrid(ref dgvInternationalLicenses);

            dgvLDLApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInternationalLicenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



        }


        private void cbFilters_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbFilters.Text == "None")
            {
                tbFilter.Visible = false;
                _dtAllLDLApplications.DefaultView.RowFilter = "";
                lblRecords_Count.Text = dgvLDLApplications.Rows.Count.ToString();

            }
            else
            {
                tbFilter.Visible = true;
            }
            tbFilter.Text = "";
            tbFilter.Focus();

        }
        private void tbFilter_TextChanged(object sender, EventArgs e)
        {


            if (tbFilter.Text.Trim() == "" || cbFilters.Text == "None")
            {
                _dtAllLDLApplications.DefaultView.RowFilter = "";
                lblRecords_Count.Text = dgvLDLApplications.Rows.Count.ToString();
                return;
            }

            else if (cbFilters.Text == "LocalDrivingLicenseApplicationID" || cbFilters.Text == "PassedTestCount")
            {
                _dtAllLDLApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", cbFilters.Text, tbFilter.Text.Trim());
                lblRecords_Count.Text = dgvLDLApplications.Rows.Count.ToString();


            }
            else
            {
                _dtAllLDLApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", cbFilters.Text, tbFilter.Text.Trim());
                lblRecords_Count.Text = _dtAllLDLApplications.Rows.Count.ToString();


            }

        }

        private void cbINTAppFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbINTAppFilter.Text == "None")
            {
                tbINTAppFilter.Visible = false;
                _dtAllINTLApplications.DefaultView.RowFilter = "";
                lblIntLicRecordsCount.Text = _dtAllINTLApplications.Rows.Count.ToString();

            }
            else
            {
                tbINTAppFilter.Visible = true;
            }
            tbINTAppFilter.Text = "";
            tbINTAppFilter.Focus();
        }
        private void tbINTAppFilter_TextChanged(object sender, EventArgs e)
        {
            if (tbINTAppFilter.Text.Trim() == "" || cbINTAppFilter.Text == "None")
            {
                _dtAllINTLApplications.DefaultView.RowFilter = "";
                lblIntLicRecordsCount.Text = _dtAllINTLApplications.Rows.Count.ToString();
                return;
            }

            else
            {
                _dtAllINTLApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", cbINTAppFilter.Text, tbINTAppFilter.Text.Trim());
                lblIntLicRecordsCount.Text = _dtAllINTLApplications.Rows.Count.ToString();


            }
            //else
            //{
            //    _dtAllINTLApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", cbINTAppFilter.Text, tbINTAppFilter.Text.Trim());
            //    lblIntLicRecordsCount.Text = _dtAllINTLApplications.Rows.Count.ToString();


            //}
        }
       

        private void LDLApplicationPage_Click(object sender, EventArgs e)
        {
            //_RefreshLocalLicenseData();
            //clsStyles.StyleDataGrid(ref dgvApplications);
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication localDrivingLicenseApplication = new frmAddUpdateLocalDrivingLicenseApplication();
            localDrivingLicenseApplication.ShowDialog();
            _RefreshLocalLicensesData();
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            localDrivingLicenseApplication  = clsLocalDrivingLicenseApplication.FindByLDApplicationID((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            clsLocalDrivingLicenseApplication.Cancel(localDrivingLicenseApplication.ApplicationID);
            _RefreshLocalLicensesData();
        }

        private void DeletetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to delete this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;


            if (clsLocalDrivingLicenseApplication.Delete((int)dgvLDLApplications.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Could not delete applicatoin, other data depends on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _RefreshLocalLicensesData();


        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication localDrivingLicenseApplication = new frmAddUpdateLocalDrivingLicenseApplication((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            localDrivingLicenseApplication.ShowDialog();
            _RefreshLocalLicensesData();
        }

        private void ApplicationDetailstoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationDetails app = new frmLocalDrivingLicenseApplicationDetails((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            app.ShowDialog();
        }

        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointment VisionTest = new frmTestAppointment((int)dgvLDLApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.VisionTest);
            VisionTest.ShowDialog();
            _RefreshLocalLicensesData();

        }

        private void writeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointment WrittenTest = new frmTestAppointment((int)dgvLDLApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.WrittenTest);
            WrittenTest.ShowDialog();
            _RefreshLocalLicensesData();
        }

        private void streetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointment PracticalTest = new frmTestAppointment((int)dgvLDLApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.PracticalTest);
            PracticalTest.ShowDialog();
            _RefreshLocalLicensesData();
        }

        private void issueLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDrivingLicense issueDrivingLicense = new frmIssueDrivingLicense((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            issueDrivingLicense.ShowDialog();
            _RefreshLocalLicensesData();
        }

        private void showLicensToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int applicationid = 
                clsLocalDrivingLicenseApplication.FindByLDApplicationID((int)dgvLDLApplications.CurrentRow.Cells[0].Value).ApplicationID;


            int licenseClassID = clsLicenseClass.Find((string)dgvLDLApplications.CurrentRow.Cells[1].Value).LicenseClassID;
            int licenseID = clsLocalLicense.FindByApplicationAndLicenseClass(applicationid, licenseClassID).LicenseID;

            frmDriverLicenseInfo issueDrivingLicense = new frmDriverLicenseInfo(licenseID);
            issueDrivingLicense.ShowDialog();
        }

        private void licenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

            clsLocalDrivingLicenseApplication selectedApp = clsLocalDrivingLicenseApplication.FindByLDApplicationID((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            if(selectedApp == null)
            {
                MessageBox.Show($"No Application found with id = {selectedApp.LocalDrivingLicenseApplicationID}.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmLicenseHistory licenseHistory = new frmLicenseHistory(selectedApp.ApplicantPersonID);
            licenseHistory.ShowDialog();
        }

        private void cms_Opening(object sender, CancelEventArgs e)
        {
            clsLocalDrivingLicenseApplication SelectedLDLApp =
                clsLocalDrivingLicenseApplication.FindByLDApplicationID((int)dgvLDLApplications.CurrentRow.Cells[0].Value);

            bool LicenseExists = SelectedLDLApp.IsLicenseIssued();
            int TotalPassedTests = clsTest.GetPassedTestCount(SelectedLDLApp.LocalDrivingLicenseApplicationID);


            //Enabled only if person passed all tests and Does not have license. 
            IssueLicenseFirstTime.Enabled = (TotalPassedTests == 3) && !LicenseExists;

            ShowLicense.Enabled = LicenseExists;
            Update.Enabled = !LicenseExists && (SelectedLDLApp.ApplicationStatus == clsApplication.enApplicationStatus.New);
            ScheduleTestsMenue.Enabled = !LicenseExists;

            //Enable/Disable Cancel Menue Item
            //We only canel the applications with status=new.
            Cancel.Enabled = (SelectedLDLApp.ApplicationStatus == clsApplication.enApplicationStatus.New);

            //Enable/Disable Delete Menue Item
            //We only allow delete in case the application status is new not complete or Cancelled.
            Delete.Enabled = (SelectedLDLApp.ApplicationStatus == clsApplication.enApplicationStatus.New);

            //Enable Disable Schedule menue and it's sub menue
            bool PassedVisionTest = SelectedLDLApp.HasPassedTest(clsTestType.enTestType.VisionTest); ;
            bool PassedWrittenTest = SelectedLDLApp.HasPassedTest(clsTestType.enTestType.WrittenTest);
            bool PassedStreetTest = SelectedLDLApp.HasPassedTest(clsTestType.enTestType.PracticalTest);

            ScheduleTestsMenue.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && (SelectedLDLApp.ApplicationStatus == clsApplication.enApplicationStatus.New);

            if (ScheduleTestsMenue.Enabled)
            {
                //To Allow Schdule vision test, Person must not passed the same test before.
                VisionTestMenuItem.Enabled = !PassedVisionTest;

                //To Allow Schdule written test, Person must pass the vision test and must not passed the same test before.
                WrittenTestMenuItem.Enabled = PassedVisionTest && !PassedWrittenTest;

                //To Allow Schdule steet test, Person must pass the vision * written tests, and must not passed the same test before.
                PracticalTestMenuItem.Enabled = PassedVisionTest && PassedWrittenTest && !PassedStreetTest;

            }



            //int licenseClassID = clsLicenseClass.Find((string)dgvApplications.CurrentRow.Cells[1].Value).LicenseClassID;

            //if(SelectedLDLApp.DoesLicenseIssued() != -1 || SelectedLDLApp.StatusText == "Completed")
            //{
            //    Update.Enabled = false;
            //    Delete.Enabled = false;
            //    Cancel.Enabled = false;

            //    VisionTestMenuItem.Enabled = false;
            //    WrittenTestMenuItem.Enabled = false;
            //    PracticalTestMenuItem.Enabled = false;


            //    IssueLicenseFirstTime.Enabled = false;

            //    ShowLicense.Enabled = true;
            //    LicenseHistory.Enabled = true;
            //    return;

            //}

            //int PassedTestCount = clsTest.GetPassedTestCount(SelectedLDLApp.LocalDrivingLicenseApplicationID);


            //Update.Enabled = true;
            //Delete.Enabled = true;
            //Cancel.Enabled = true;
            //IssueLicenseFirstTime.Enabled = false;
            //ShowLicense.Enabled = false;
            //LicenseHistory.Enabled = true;

            //switch (PassedTestCount)
            //{
            //    case 0:
            //        VisionTestMenuItem.Enabled = true;
            //        WrittenTestMenuItem.Enabled = false;
            //        PracticalTestMenuItem.Enabled = false;
            //        break;

            //    case 1:
            //        VisionTestMenuItem.Enabled = false;
            //        WrittenTestMenuItem.Enabled = true;
            //        PracticalTestMenuItem.Enabled = false;
            //        break;

            //    case 2:
            //        VisionTestMenuItem.Enabled = false;
            //        WrittenTestMenuItem.Enabled = false;
            //        PracticalTestMenuItem.Enabled = true;
            //        break;

            //    case 3:
            //        VisionTestMenuItem.Enabled = false;
            //        WrittenTestMenuItem.Enabled = false;
            //        PracticalTestMenuItem.Enabled = false;

            //        IssueLicenseFirstTime.Enabled = true;
            //        break;
            //}


        }

        private void btnAddNewInternationalLicense_Click(object sender, EventArgs e)
        {
            frmIssueInternationalDrivingLicense internationalDrivingLicense = new frmIssueInternationalDrivingLicense();
            internationalDrivingLicense.ShowDialog();
            _RefreshInternationalLicensesData();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsInternationalLicense SelectedLicense = clsInternationalLicense.Find((int)dgvInternationalLicenses.CurrentRow.Cells[0].Value);

            frmPesronDetails person = new frmPesronDetails(SelectedLicense.ApplicantPersonID);
            person.ShowDialog();
        }

        private void showLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsInternationalLicense SelectedLicense = clsInternationalLicense.Find((int)dgvInternationalLicenses.CurrentRow.Cells[0].Value);

            frmDriverInternationalLicenseInfo driverInternationalLicenseInfo = new frmDriverInternationalLicenseInfo(SelectedLicense.DriverID);
            driverInternationalLicenseInfo.ShowDialog();
        }

        private void showPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsInternationalLicense SelectedLicense = clsInternationalLicense.Find((int)dgvInternationalLicenses.CurrentRow.Cells[0].Value);

            frmLicenseHistory driverInternationalLicenseInfo = new frmLicenseHistory(SelectedLicense.ApplicantPersonID);
            driverInternationalLicenseInfo.ShowDialog();
        }

        private void tbINTAppFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }
            e.Handled = false;
        }
    }
}
