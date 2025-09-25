using DVLD.Styles;
using DVLD.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin.Controls;
using ReaLTaiizor.Forms;

namespace DVLD
{
    public partial class oldMain : Form
    {
        frmLogIn _Login;

        public oldMain(frmLogIn login)
        {
            InitializeComponent();
            _Login = login;
        }

        private void peapleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeopleManagement frmPeopleManagement = new frmPeopleManagement();
            frmPeopleManagement.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
        }

        private void uSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUsersManagement usersManagement = new frmUsersManagement();
            usersManagement.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserDetails CurrentUser = new frmShowUserDetails(GlobalSettings.LoggedInUser.UserID);
            CurrentUser.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword changePassword = new frmChangePassword(GlobalSettings.LoggedInUser.UserID);
            changePassword.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalSettings.LoggedInUser = null;
            _Login.Show();
            this.Close();
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            GlobalSettings.LoggedInUser = null;
            _Login.Show();
            this.Close();
        }

    }
}
