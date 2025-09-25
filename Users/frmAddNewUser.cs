using Bussines_Layer;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmAddUpdateUser : Form
    {

        int _userid = -1;
        clsUser User = new clsUser();
        clsPerson Person = new clsPerson();

        private enum enMode {AddNew, Update};
        private enMode _Mode;

        public frmAddUpdateUser()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;

        }

        public frmAddUpdateUser(int userid)
        {
            InitializeComponent();

            _userid = userid;
            _Mode = enMode.Update;

        }
    
       
        private void _LoadUserData()
        {
            Person = ctrlPersonCardWithFilter1.SelectedPersonInfo;

            if (User != null)
            {
                User.PersonID = Person.PersonID != -1 ? Person.PersonID : -1;
                User.UserName = string.IsNullOrWhiteSpace(tbUserName.Text) ? tbUserName.Text : tbUserName.Text;
                User.Password = tbPassword.Text;
                User.IsActive = chkbIsActive.Checked;
            }
        }

        
        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {


            if(_Mode == enMode.AddNew)
            {
                lblAddUpdateUser.Text = "Add New User";

            }
            else
            {
                User = clsUser.FindUser(_userid);
                ctrlPersonCardWithFilter1.FilterEnabled = false;

                if (User == null)
                {
                    MessageBox.Show("No User with ID = " + User, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    this.Close();

                    return;
                }
                lblAddUpdateUser.Text = "Update User of ID = " + _userid;

                lblUserID.Text = User.UserID.ToString();
                tbUserName.Text = User.UserName;
                chkbIsActive.Checked = User.IsActive;
                tbPassword.Text = User.Password;
                tbConfirmPassword.Text = User.Password;

                ctrlPersonCardWithFilter1.LoadPersonInfo(User.PersonID);
                Person = ctrlPersonCardWithFilter1.SelectedPersonInfo;
            }
        }


        private void tbUserName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(tbUserName.Text))
            {
                tbUserName.Focus();
                e.Cancel = true;
                errorProvider1.SetError(tbUserName,"This Field is required!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbUserName, "");

            }
        }

        private void tbPassword_Validating(object sender, CancelEventArgs e)
        {
            
            if (string.IsNullOrEmpty(tbPassword.Text))
            {
                tbPassword.Focus();
                e.Cancel = true;
                errorProvider1.SetError(tbPassword, "This Field is required!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbPassword, "");

            }
        }

        private void tbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbConfirmPassword.Text))
            {
                tbConfirmPassword.Focus();
                e.Cancel = true;
                errorProvider1.SetError(tbConfirmPassword, "This Field is required!");
            }
            else if (tbConfirmPassword.Text != tbPassword.Text)
            {
                tbConfirmPassword.Focus();
                e.Cancel = true;
                errorProvider1.SetError(tbConfirmPassword, "confirm the password you entered!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbConfirmPassword, "");

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(1);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _LoadUserData();

            if (User != null)
            {
                if (User.Save())
                {
                    MessageBox.Show("Saved Successfully");

                    _Mode = enMode.Update;

                    lblAddUpdateUser.Text = "Update User of ID = " + User.UserID;
                    lblUserID.Text = User.UserID.ToString();
                }
                else
                {
                    MessageBox.Show("Failed");

                }
            }
        }
    }
}
