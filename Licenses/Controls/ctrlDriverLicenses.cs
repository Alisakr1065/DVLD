using Bussines_Layer;
using DVLD.Drivers.Driver_License_Info;
using DVLD.Styles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        clsDriver _Driver;
        

        public clsDriver SelectedDriver { get { return _Driver; } }

        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        public void LoadInfo(int personID)
        {
            _Driver = clsDriver.FindByPersonID(personID);

            if(_Driver == null)
            {
                dgvLocalLicenses.Visible = false;
                dgvInternationalLicenses.Visible = false;

                lblNotFound.Visible = true;
                lblNotFound2.Visible = true;

                return;
            }

            DataTable dtLocalLicense = clsLocalLicense.GetAllDriverLicenses(_Driver.DriverID);
            DataTable dtInternationalLicense = clsInternationalLicense.GetAllDriverInternationalLicenses(_Driver.DriverID);

            if(dtLocalLicense.Rows.Count > 0)
            {

                dgvLocalLicenses.DataSource = dtLocalLicense;

                clsStyles.StyleDataGrid(ref dgvLocalLicenses);

                dgvLocalLicenses.Columns[0].Width = 100;
                dgvLocalLicenses.Columns[1].Width = 120;
                dgvLocalLicenses.Columns[2].Width = 200;
                dgvLocalLicenses.Columns[3].Width = 120;
                dgvLocalLicenses.Columns[4].Width = 120;
                dgvLocalLicenses.Columns[5].Width = 100;

                dgvLocalLicenses.Visible = true;
                lblNotFound.Visible = false;
            }

            else
            {
                dgvLocalLicenses.Visible = false;
                lblNotFound.Visible = true;
            }

            if (dtInternationalLicense.Rows.Count > 0)
            {
                dgvInternationalLicenses.DataSource = dtInternationalLicense;


                clsStyles.StyleDataGrid(ref dgvInternationalLicenses);

                dgvInternationalLicenses.Columns["InternationalLicenseID"].HeaderText = "Int.Lic ID";
                dgvInternationalLicenses.Columns["IssuedUsingLocalLicenseID"].HeaderText = "Local License ID";

                dgvInternationalLicenses.Columns[0].Width = 100;
                dgvInternationalLicenses.Columns[1].Width = 120;
                dgvInternationalLicenses.Columns[2].Width = 200;
                dgvInternationalLicenses.Columns[3].Width = 120;
                dgvInternationalLicenses.Columns[4].Width = 120;
                dgvInternationalLicenses.Columns[5].Width = 100;


                dgvInternationalLicenses.Visible = true;
                lblNotFound2.Visible = false;
            }

            else
            {
                dgvInternationalLicenses.Visible = false;
                lblNotFound2.Visible = true;
            }






            
            
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDriverLicenseInfo driverLicenesInfo = new frmDriverLicenseInfo((int)dgvLocalLicenses.CurrentRow.Cells[0].Value);
            driverLicenesInfo.ShowDialog();
        }
    }
}
