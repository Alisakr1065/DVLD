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

namespace DVLD.Drivers
{
    public partial class frmListDrivers : Form
    {

        private DataTable AllDrivers;
        private DataTable FilteredDrivers;
        private DataView DataViewFilter;

        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            clsStyles.StyleDataGrid(ref dgvListDrivers);

            _RefreshData();
            _Fill_cbFilter();

            dgvListDrivers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListDrivers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void _Fill_cbFilter()
        {
            cbFilters.Items.Add("None");

            foreach (DataGridViewColumn clmn in dgvListDrivers.Columns)
            {
                cbFilters.Items.Add(clmn.HeaderText);
            }
            cbFilters.SelectedIndex = 0;

        }

        private void _RefreshData()
        {

            AllDrivers = clsDriver.GetAllDrivers();

            FilteredDrivers = AllDrivers.Copy();


            DataViewFilter = FilteredDrivers.DefaultView;

            dgvListDrivers.DataSource = AllDrivers;
            lblRecordsCount.Text = dgvListDrivers.Rows.Count.ToString();


            tbFindFilter.Visible = false;
        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.Text != "None")
            {
                tbFindFilter.Visible = true;
                dgvListDrivers.DataSource = DataViewFilter;
                lblRecordsCount.Text = dgvListDrivers.Rows.Count.ToString();

            }
            else
            {
                tbFindFilter.Visible = false;
                dgvListDrivers.DataSource = AllDrivers;
                lblRecordsCount.Text = dgvListDrivers.Rows.Count.ToString();

            }


        }

        private void tbFindFilter_TextChanged(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(tbFindFilter.Text))
            {
                if (cbFilters.Text == "None")
                {
                    dgvListDrivers.DataSource = AllDrivers;
                }
                else
                {
                    if (int.TryParse(tbFindFilter.Text, out int Tofilter))
                    {
                        DataViewFilter.RowFilter = $"{cbFilters.Text} = {Tofilter}";
                        dgvListDrivers.DataSource = DataViewFilter;
                        lblRecordsCount.Text = dgvListDrivers.Rows.Count.ToString();

                    }
                }
               
            }
            else
            {
                DataViewFilter.RowFilter = "";
                dgvListDrivers.DataSource = AllDrivers;
                lblRecordsCount.Text = dgvListDrivers.Rows.Count.ToString();

            }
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
    }
}
