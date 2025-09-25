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

namespace DVLD.Users
{
    public partial class frmUsersManagement : Form
    {
        private DataTable AllUsers;
        private DataTable FilteredUsers;
        private DataView DataViewFilter;


        public frmUsersManagement()
        {
            InitializeComponent();
            clsStyles.StyleDataGrid(ref dgvListUsers);
        }


        private void frmUsersManagement_Load(object sender, EventArgs e)
        {
            _RefreshData();
        }
       
        private void _RefreshData()
        {

            AllUsers = clsUser.GetAllUsers();
            AllUsers.Columns.Remove("Password");

            FilteredUsers = AllUsers.Copy();

            DataViewFilter = FilteredUsers.DefaultView;

            dgvListUsers.DataSource = AllUsers;
            lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();

            _Fill_cbFilter();

            cbFilters.SelectedIndex = 0;
            tbFindFilter.Visible = false;
        }

        private void _Fill_cbFilter()
        {
            cbFilters.Items.Add("None");

            foreach (DataGridViewColumn clmn in dgvListUsers.Columns)
            {
                cbFilters.Items.Add(clmn.HeaderText);
            }
        }

        private void cbIsActiveFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbIsActiveFilter = (ComboBox)sender;

            if (cbIsActiveFilter.Text == "All")
            {
                dgvListUsers.DataSource = AllUsers;
                lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();

            }
            else if(cbIsActiveFilter.Text == "Active")
            {
                DataViewFilter.RowFilter = $"IsActive  = '{true}'";
                dgvListUsers.DataSource = DataViewFilter;
                lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();
            }
            else
            {
                DataViewFilter.RowFilter = $"IsActive  = '{false}'";
                dgvListUsers.DataSource = DataViewFilter;
                lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();
            }
        }


        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.Text != "None")
            {
                tbFindFilter.Visible = true;
                dgvListUsers.DataSource = DataViewFilter;
                lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();

                if (cbFilters.Text == "IsActive")
                {


                    ComboBox cbIsActiveFilter = new ComboBox();
                    cbIsActiveFilter.Name = "cbIsActiveFilter";

                    cbIsActiveFilter.Size = tbFindFilter.Size;
                    cbIsActiveFilter.Location = tbFindFilter.Location;

                    cbIsActiveFilter.Items.Add("All");
                    cbIsActiveFilter.Items.Add("Active");
                    cbIsActiveFilter.Items.Add("Not Active");
                    cbIsActiveFilter.SelectedIndex = 0;
                    cbIsActiveFilter.DropDownStyle = ComboBoxStyle.DropDownList;


                    this.Controls.Add(cbIsActiveFilter);

                    tbFindFilter.Visible = false;
                    cbIsActiveFilter.Visible = true;


                    cbIsActiveFilter.SelectedIndexChanged += cbIsActiveFilter_SelectedIndexChanged;
                }
            }
            
            else
            {
                tbFindFilter.Visible = false;
                dgvListUsers.DataSource = AllUsers;
                lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();

            }


        }

        private void _FilterWithint(string filter)
        {
            if (int.TryParse(tbFindFilter.Text, out int Tofilter))
            {
                DataViewFilter.RowFilter = $"{filter} = {Tofilter}";
                dgvListUsers.DataSource = DataViewFilter;
                lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();

            }
        }

        private void tbFindFilter_TextChanged(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(tbFindFilter.Text))
            {
                if (cbFilters.Text == "None")
                {
                    dgvListUsers.DataSource = AllUsers;
                }
                else if (cbFilters.Text == "UserID")
                {
                    _FilterWithint("UserID");
                }
                else if (cbFilters.Text == "PersonID")
                {
                    _FilterWithint("PersonID");
                }

                else
                {
                    if (tbFindFilter.Text != string.Empty)
                    {
                        DataViewFilter.RowFilter = $"{cbFilters.Text}  like '{tbFindFilter.Text}%'";
                        dgvListUsers.DataSource = DataViewFilter;
                        lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();

                    }
                }
            }
            else
            {
                DataViewFilter.RowFilter = "";
                dgvListUsers.DataSource = AllUsers;
                lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();

            }
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser AddNew = new frmAddUpdateUser();
            AddNew.ShowDialog();
            _RefreshData();
        }

        private void tbFindFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilters.Text == "UserID" || cbFilters.Text == "PersonID")
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                    return;
                }

            }
            e.Handled = false;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserDetails user = new frmShowUserDetails((int)dgvListUsers.CurrentRow.Cells[0].Value);
            user.ShowDialog();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser AddNew = new frmAddUpdateUser();
            AddNew.ShowDialog();
            _RefreshData();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser updateUser = new frmAddUpdateUser((int)dgvListUsers.CurrentRow.Cells[0].Value);
            updateUser.ShowDialog();
            _RefreshData();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clsUser.DeleteUser((int)dgvListUsers.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("Deleted Successfuly", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
                MessageBox.Show("Failed to Delete this user ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

            _RefreshData();

        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword changePassword = new frmChangePassword((int)dgvListUsers.CurrentRow.Cells[0].Value);
            changePassword.ShowDialog();
        }
    }
}
