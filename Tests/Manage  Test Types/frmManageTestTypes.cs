using Bussines_Layer;
using DVLD.Applications;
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

namespace DVLD.Tests
{
    public partial class frmManageTestTypes : Form
    {
        public frmManageTestTypes()
        {
            InitializeComponent();
            clsStyles.StyleDataGrid(ref dgvTests);
            
        }

        

        private void _Refresh()
        {
            dgvTests.DataSource = clsTestType.GetAllTests();
            dgvTests.Columns[0].Width = 120;
            dgvTests.Columns[1].Width = 120;
            dgvTests.Columns[2].Width = 180;
            dgvTests.Columns[3].Width = 120;
        }

        private void frmManageTestTypes_Load(object sender, EventArgs e)
        {
            _Refresh();

        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateTestTypes App = new frmUpdateTestTypes((int)dgvTests.CurrentRow.Cells[0].Value);
            App.ShowDialog();
            _Refresh();
        }
    }
}
