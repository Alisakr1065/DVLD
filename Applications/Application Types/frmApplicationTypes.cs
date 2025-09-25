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

namespace DVLD.Applications
{
    public partial class frmApplicationTypes : Form
    {
        public frmApplicationTypes()
        {
            InitializeComponent();
            clsStyles.StyleDataGrid(ref dgvApps);
            
        }

        private void _Refresh()
        {
            dgvApps.DataSource = clsApplicationType.GetAllApplications();
            dgvApps.Columns[0].Width = 150;
            dgvApps.Columns[1].Width = 270;
            dgvApps.Columns[2].Width = 150;
        }
        private void frmApplicationTypes_Load(object sender, EventArgs e)
        {

            _Refresh();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateApplicationType App = new frmUpdateApplicationType((int)dgvApps.CurrentRow.Cells[0].Value);
            App.ShowDialog();
            _Refresh();

        }
    }
}
