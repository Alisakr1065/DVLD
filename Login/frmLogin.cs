using Bussines_Layer;
using DVLD.Styles;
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
    public partial class frmLogIn : Form
    {
        public frmLogIn()
        {
            InitializeComponent();
            //clsStyles.ApplyBlurRounded(panel1, 120);

        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tbUserName.Text) && !string.IsNullOrEmpty(tbPassword.Text))
            {

                clsUser user = clsUser.FindByUserNameAndPassword(tbUserName.Text, tbPassword.Text);


                if (user != null)
                {
                    if (chkRemeberMe.Checked)
                    {
                        GlobalSettings.RememberUserNameAndPassword(tbUserName.Text, tbPassword.Text);
                    }
                    else
                    {
                        GlobalSettings.RememberUserNameAndPassword("", "");

                    }
                    if (user.IsActive == false)
                    {
                        MessageBox.Show("Your account is not activated");
                        return;
                    }

                    GlobalSettings.LoggedInUser = user;
                    this.Hide();
                    frmMainScreen main = new frmMainScreen(this);
                    main.ShowDialog();

                }
                else
                {
                    MessageBox.Show("Please enter correct username/password");

                }
                return;
            }
            tbUserName.Focus();
            MessageBox.Show("Please enter username and password");
        }

        private void frmLogIn_Load(object sender, EventArgs e)
        {

            string username = "", password = "";

            if(GlobalSettings.GetLoginInfo(ref username, ref password))
            {
                tbPassword.Text = password;
                tbUserName.Text = username;
                chkRemeberMe.Checked = true;
            }
            else
            {
                tbPassword.Text = "";
                tbUserName.Text = "";
                chkRemeberMe.Checked = false;
            }


        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void foreverLabel1_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
            foreverLabel1.ForeColor = Color.Red;
        }

        private void foreverLabel1_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.IBeam;
            foreverLabel1.ForeColor = Color.LightGray;
        }

        private void frmLogIn_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
