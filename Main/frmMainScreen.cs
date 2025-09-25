using DVLD.Applications;
using DVLD.Detain_License;
using DVLD.Drivers;
using DVLD.Driving_License_Services;
using DVLD.Tests;
using DVLD.Users;
using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmMainScreen : Form
    {
        frmLogIn _Login;

        public frmMainScreen(frmLogIn login)
        {
            InitializeComponent();
            _Login = login;
        }


        private void _HandleImageAndUserName()
        {
            lblUserName.Text = GlobalSettings.LoggedInUser.UserName;
            
            if(GlobalSettings.LoggedInUser.PersonInfo.ImagePath != null)
            {
                pbUserImage.ImageLocation = GlobalSettings.LoggedInUser.PersonInfo.ImagePath;
            }

            else
            {
                if (GlobalSettings.LoggedInUser.PersonInfo.Gender == 0)
                {
                    pbUserImage.Image = Properties.Resources.profile;
                }
                else
                {
                    pbUserImage.Image = Properties.Resources.woman;

                }
            }
        }

        private void frmMainScreen_Load(object sender, EventArgs e)
        {
            _HandleImageAndUserName();
        }




        bool menuAccSettingsExpand = false;
        private void menuTransitions_Tick(object sender, EventArgs e)
        {
            if(menuAccSettingsExpand == false)
            {
                pAccSettingsMenu.Height += 10;
                if(pAccSettingsMenu.Height >= 241)
                {
                    menuAccTransitions.Stop();
                    menuAccSettingsExpand = true;
                }
            }
            else
            {
                pAccSettingsMenu.Height -= 10;
                if(pAccSettingsMenu.Height <= 64)
                {
                    menuAccTransitions.Stop();
                    menuAccSettingsExpand = false;
                }
            }
        }



        bool menuApplicaitonExpand = false;
        private void menuAppTransitions_Tick(object sender, EventArgs e)
        {

            if (menuApplicaitonExpand == false)
            {
                panelApplications.Height += 10;
                if (panelApplications.Height >= 238)
                {
                    menuAppTransitions.Stop();
                    menuApplicaitonExpand = true;
                }
            }
            else
            {
                panelApplications.Height -= 10;
                if (panelApplications.Height <= 64)
                {
                    menuAppTransitions.Stop();
                    menuApplicaitonExpand = false;
                }
            }
        }
        

        bool sidebarExpand = true;
        private void sidebarTransitions_Tick(object sender, EventArgs e)
        {
            if(sidebarExpand)
            {
                panelSidebar.Width -= 10;
                if(panelSidebar.Width <= 72)
                {
                    sidebarExpand = false;
                    sidebarTransitions.Stop(); 
                }
            }
            else
            {
                panelSidebar.Width += 10;
                if (panelSidebar.Width >= 325)
                {
                    sidebarExpand = true;
                    sidebarTransitions.Stop();


                }
            }
        }


        private void btnApplications_Click(object sender, EventArgs e)
        {
            menuAppTransitions.Start();

            if(menuAccSettingsExpand == true)
            {
                menuAccTransitions.Start();

                pAccSettingsMenu.Height -= 10;
                if (pAccSettingsMenu.Height <= 64)
                {
                    menuAccTransitions.Stop();
                    menuAccSettingsExpand = false;
                }
            }

        }
        private void btnAccountSettings_Click(object sender, EventArgs e)
        {
            menuAccTransitions.Start();

            if (menuApplicaitonExpand == true)
            {
                menuAppTransitions.Start();

                panelApplications.Height -= 10;
                if (panelApplications.Height <= 64)
                {
                    menuAppTransitions.Stop();
                    menuApplicaitonExpand = false;
                }
            }
        }

        private void btnHam_Click(object sender, EventArgs e)
        {
            sidebarTransitions.Start();
        }


        private void _LoadForm(object form)
        {
            Form f = form as Form; 

            if(mainPanel.Controls.Count > 0)
                mainPanel.Controls.RemoveAt(0);

            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Add(f);
            this.mainPanel.Tag = f;
            f.Show();

        }

        private void btnPeople_Click(object sender, EventArgs e)
        {
            frmPeopleManagement People = new frmPeopleManagement();
            _LoadForm(People);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            frmUsersManagement Users = new frmUsersManagement();
            _LoadForm(Users);
        }


        private void btnAccountDetails_Click(object sender, EventArgs e)
        {
            frmShowUserDetails userdet = new frmShowUserDetails(GlobalSettings.LoggedInUser.UserID);
            _LoadForm(userdet);

        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword userdet = new frmChangePassword(GlobalSettings.LoggedInUser.UserID);
            _LoadForm(userdet);
        }

        private void btnSignout_Click(object sender, EventArgs e)
        {
            GlobalSettings.LoggedInUser = null;
            _Login.Show();
            this.Close();
        }


        private void btnHome_Click(object sender, EventArgs e)
        {
            if (mainPanel.Controls.Count > 0)
                mainPanel.Controls.RemoveAt(0);

            this.mainPanel.Controls.Add(pictureBox1);
            pictureBox1.Show();
        }

        private void btnApplicationTypes_Click(object sender, EventArgs e)
        {
            frmApplicationTypes Apps = new frmApplicationTypes();
            _LoadForm(Apps);
        }

        private void btnTestTypes_Click(object sender, EventArgs e)
        {
            frmManageTestTypes Test = new frmManageTestTypes();
            _LoadForm(Test);
        }

        private void btnManageApplications_Click(object sender, EventArgs e)
        {
            frmManageApplications Apps = new frmManageApplications();
            _LoadForm(Apps);
        }
       
        private void btnDrivers_Click(object sender, EventArgs e)
        {
            frmListDrivers drivers = new frmListDrivers();
            _LoadForm(drivers);
        }

        private void btnDrivingLicenseServises_Click(object sender, EventArgs e)
        {
            frmDrivingLicenseServices drivingLicenseServices = new frmDrivingLicenseServices();
            _LoadForm(drivingLicenseServices);
        }


        private void frmMainScreen_FormClosed(object sender, FormClosedEventArgs e)
        {
            GlobalSettings.LoggedInUser = null;
            _Login.Show();
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalSettings.LoggedInUser = null;
            _Login.Show();
            this.Close();
        }


        private void foreverLabel1_MouseEnter_1(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
            foreverLabel1.ForeColor = Color.Red;
        }

        private void foreverLabel1_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.IBeam;
            foreverLabel1.ForeColor = Color.LightGray;
        }

        private void btnDetainLicenses_Click(object sender, EventArgs e)
        {
            frmDetainLicensesMenu DetainLicenses = new frmDetainLicensesMenu();
            _LoadForm(DetainLicenses);
        }
    }
}
