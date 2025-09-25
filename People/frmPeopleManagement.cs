using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bussines_Layer;
using DVLD.Styles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace DVLD
{
    public partial class frmPeopleManagement : Form
    {

        private DataTable AllPeople;
        private DataTable FilteredPeople;
        private DataView DataViewFilter;
        public frmPeopleManagement()
        {
            InitializeComponent();
        }

        private void _Fill_cbFilter()
        {
            cbFilters.Items.Add("None");

            foreach (DataGridViewColumn clmn in dgvListPeople.Columns)
            {
                cbFilters.Items.Add(clmn.HeaderText);
            }
            cbFilters.SelectedIndex = 0;

        }

        

        private void _RefreshData()
        {

            AllPeople = clsPerson.GetAllPeople();
            AllPeople.Columns.Remove("ImagePath");
            AllPeople.Columns.Remove("NationalityCountryID");

            FilteredPeople = AllPeople.Copy();


            DataViewFilter = FilteredPeople.DefaultView;

            dgvListPeople.DataSource = AllPeople;
            lblRecordsCount.Text = dgvListPeople.Rows.Count.ToString();

            
            tbFindFilter.Visible = false;
        }

        private void frmPeopleManagement_Load(object sender, EventArgs e)
        {
            clsStyles.StyleDataGrid(ref dgvListPeople);
            _RefreshData();
            _Fill_cbFilter();


        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.Text != "None")
            {
                tbFindFilter.Visible = true;
                dgvListPeople.DataSource = DataViewFilter;
                lblRecordsCount.Text = dgvListPeople.Rows.Count.ToString();

            }
            else
             { 
                tbFindFilter.Visible = false;
                dgvListPeople.DataSource = AllPeople;
                lblRecordsCount.Text = dgvListPeople.Rows.Count.ToString();

            }


        }

        private void tbFindFilter_TextChanged(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(tbFindFilter.Text))
            {
                if(cbFilters.Text == "None")
                {
                    dgvListPeople.DataSource = AllPeople;
                }
                else if (cbFilters.Text == "PersonID")
                {
                    if (int.TryParse(tbFindFilter.Text, out int Tofilter))
                    {
                        DataViewFilter.RowFilter = $"{"PersonID"} = {Tofilter}";
                        dgvListPeople.DataSource = DataViewFilter;
                        lblRecordsCount.Text = dgvListPeople.Rows.Count.ToString();

                    }
                }
                else
                {
                    if (tbFindFilter.Text != string.Empty)
                    {
                        DataViewFilter.RowFilter = $"{cbFilters.Text}  like '{tbFindFilter.Text}%'";
                        dgvListPeople.DataSource = DataViewFilter;
                        lblRecordsCount.Text = dgvListPeople.Rows.Count.ToString();

                    }
                }
            }
            else
            {
                DataViewFilter.RowFilter = "";
                dgvListPeople.DataSource = AllPeople;
                lblRecordsCount.Text = dgvListPeople.Rows.Count.ToString();

            }
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson addEdit = new frmAddEditPerson();
            addEdit.ShowDialog();
            _RefreshData();

        }


        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson AddNew = new frmAddEditPerson();
            AddNew.ShowDialog();
            _RefreshData();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int ID = (int)dgvListPeople.CurrentRow.Cells[0].Value;

            frmAddEditPerson Update = new frmAddEditPerson(ID);
            Update.ShowDialog();
            _RefreshData();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to delete this person permanently?", "Delete Person", MessageBoxButtons.YesNo,MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsPerson.IsExistByID((int)dgvListPeople.CurrentRow.Cells[0].Value))
                {
                    if (clsPerson.DeletePerson((int)dgvListPeople.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("Deleted Successfully");
                    }
                    else
                        MessageBox.Show("This person related to other data", "Faild",  MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                    MessageBox.Show("deleting Failed becuase this person not found", "Faild",  MessageBoxButtons.OK, MessageBoxIcon.Error);


                _RefreshData() ;
            }
        }

        private void showDetailaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPesronDetails person = new frmPesronDetails((int)dgvListPeople.CurrentRow.Cells[0].Value);
            person.ShowDialog();
            _RefreshData();
        }

        private void tbFindFilter_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void tbFindFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilters.Text == "PersonID")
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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
