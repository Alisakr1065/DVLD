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

namespace DVLD.Users
{
    public partial class frmChangePassword : Form
    {
        private int _UserID = -1;
        clsUser user = new clsUser();

        public frmChangePassword(int id)
        {
            InitializeComponent();

            _UserID = id;
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            _RefreshCardData();
        }

        private void _RefreshCardData()
        {
            ctrlUserCard1.LoadCardData(_UserID);
            user = ctrlUserCard1.SelectedUser;
            tbCurrentPassword.TabStop = true;
        }

        private void tbCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(tbCurrentPassword.Text) || tbCurrentPassword.Text != user.Password)
            {
                tbCurrentPassword.Focus();
                e.Cancel = true;
                errorProvider1.SetError(tbCurrentPassword,"Enter Current Password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbCurrentPassword, "");
            }
        }

        private void tbNewPassword_Validating(object sender, CancelEventArgs e)
        {
            
            if (string.IsNullOrEmpty(tbNewPassword.Text))
            {
                tbNewPassword.Focus();
                e.Cancel = true;
                errorProvider1.SetError(tbNewPassword, "This Field is required");
            }
            else if (tbNewPassword.Text == tbCurrentPassword.Text)
            {
                tbNewPassword.Focus();
                e.Cancel = true;
                errorProvider1.SetError(tbNewPassword, "You have entered the same password, Please Enter New one");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbNewPassword, "");
            }
        }

        private void tbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbConfirmPassword.Text) || tbNewPassword.Text != tbNewPassword.Text)
            {
                tbCurrentPassword.Focus();
                e.Cancel = true;
                errorProvider1.SetError(tbCurrentPassword, "Please Confirm the password you entered");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbCurrentPassword, "");
            }
        }

        private void _FillUserData()
        {
            if (user != null)
            {
                if(tbCurrentPassword.Text == user.Password)
                {
                    if(tbNewPassword.Text == tbConfirmPassword.Text)
                    {
                        user.Password = tbNewPassword.Text;
                    }
                }
            }
        }
        
        private void btnSave_Click(object sender, EventArgs e)
        {
            _FillUserData();

            if (user != null)
            {
                if(user.Save())
                {
                    MessageBox.Show("Saved Successfully");
                    this.Close();
                    return;
                }
                MessageBox.Show("Failed");

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
