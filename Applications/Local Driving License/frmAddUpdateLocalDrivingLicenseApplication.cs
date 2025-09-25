using Bussines_Layer;
using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {

        enum enMode { AddNew, Update};
        private enMode Mode;

        int _LocalDrivingLicenseApplicationID = -1;

        clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();

        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }

        public frmAddUpdateLocalDrivingLicenseApplication(int ID)
        {
            InitializeComponent();

            if(ID != -1)
            {
                Mode = enMode.Update;
                _LocalDrivingLicenseApplicationID = ID;
            }
            Mode = enMode.Update;

        }


        private void _FillcbLicenseClassesList()
        {
            DataTable dt = clsLicenseClass.GetAllLicenseClasses();

            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    cbLicenseClassesList.Items.Add(dr["ClassName"]);
                }
            }
            cbLicenseClassesList.SelectedIndex = 0;
        }

        private void _FillApplicationInfoData()
        {
            _FillcbLicenseClassesList();

            if(Mode == enMode.AddNew)
            {
                lblTitle.Text = "New Local Driving License Application";

                lblDLApplicationID.Text = "[N/A]";
                lblApplicationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
                lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees.ToString("0.##");
                lblCreatedByUserName.Text = GlobalSettings.LoggedInUser.UserName;
                cbLicenseClassesList.SelectedIndex = 2;
            }
            else
            {

                LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLDApplicationID(_LocalDrivingLicenseApplicationID);

                ctrlPersonCardWithFilter1.FilterEnabled = false;

                if (LocalDrivingLicenseApplication == null)
                {
                    MessageBox.Show("No Local Driving License Application with ID = " + LocalDrivingLicenseApplication, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    this.Close();

                    return;
                }

                lblTitle.Text = "Update Local Driving License Application with ID = " + LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
                
                ctrlPersonCardWithFilter1.LoadPersonInfo(LocalDrivingLicenseApplication.ApplicantPersonID);

                lblDLApplicationID.Text = _LocalDrivingLicenseApplicationID.ToString();
                lblApplicationDate.Text = LocalDrivingLicenseApplication.ApplicationDate.ToShortDateString();
                lblApplicationFees.Text = LocalDrivingLicenseApplication.PaidFees.ToString("0.##");
                lblCreatedByUserName.Text = LocalDrivingLicenseApplication.UserInfo.UserName.ToString();
                cbLicenseClassesList.Text = clsLicenseClass.Find((LocalDrivingLicenseApplication.LicenseClassID)).ClassName;
            }

        }
        
        private void frmLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            tcApplicationInfo.SelectedIndex = 0;
            _FillApplicationInfoData();


        }

        private void _FillLDLApplicationData()
        {
            LocalDrivingLicenseApplication.LicenseClassID = clsLicenseClass.Find(cbLicenseClassesList.Text).LicenseClassID;
            LocalDrivingLicenseApplication.ApplicantPersonID = ctrlPersonCardWithFilter1.SelectedPersonInfo.PersonID;
            LocalDrivingLicenseApplication.ApplicationDate = DateTime.Now;
            LocalDrivingLicenseApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.NewDrivingLicense;
            LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
            LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;
            LocalDrivingLicenseApplication.PaidFees = Convert.ToSingle(lblApplicationFees.Text);
            LocalDrivingLicenseApplication.CreatedByUserID = GlobalSettings.LoggedInUser.UserID;


        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            _FillLDLApplicationData();
            int ActiveLDLApplicationID = LocalDrivingLicenseApplication.IsActiveApplication();


            if (ActiveLDLApplicationID != -1)
            {
                MessageBox.Show("The selected person already have an active application for the selected license class with id = " + ActiveLDLApplicationID);
                return;
            }


            int licenseid = LocalDrivingLicenseApplication.IsLicenseIssuedAndGetID(clsLicenseClass.Find(cbLicenseClassesList.Text).LicenseClassID);

            if (licenseid != -1)
            {
                MessageBox.Show("The selected person already have license class with id = " + licenseid);
                return;
            }

            if (LocalDrivingLicenseApplication.Save())
            {
                MessageBox.Show("Performed Successfully");

                Mode = enMode.Update;
                lblTitle.Text = "Update Local Driving License Application";
                lblDLApplicationID.Text = LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            }
            else { MessageBox.Show("Failed"); }
        }
        
        private void btnNEXT_Click(object sender, EventArgs e)
        {
            if(ctrlPersonCardWithFilter1.SelectedPersonInfo == null)
            {
                MessageBox.Show("Please Select Person First", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            tcApplicationInfo.SelectedIndex = 1;

        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _LocalDrivingLicenseApplicationID = obj;
        }
    }
}
