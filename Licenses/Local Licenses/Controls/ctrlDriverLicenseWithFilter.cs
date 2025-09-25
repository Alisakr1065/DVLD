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

namespace DVLD.Controls
{
    public partial class ctrlDriverLicenseWithFilter : UserControl
    {

        public int LicenseID { set { tbLicenseID.Text = value.ToString(); } get { return ctrlDriverLicenseInfo1.LicenseID; } }

        public clsLocalLicense SelectedLicenseInfo { get { return ctrlDriverLicenseInfo1.LicenseInfo; } }

        

        public bool FilterEnabled { set { gbFilter.Enabled = value; } get { return gbFilter.Enabled; } }


        public ctrlDriverLicenseWithFilter()
        {
            InitializeComponent();
        }
        public event Action<int> OnLicenseSelected;

        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected;
            if (handler != null)
            {
                handler(LicenseID);
            }
        }
        

        public void LoadLicenseInfo(int licenseID)
        {
            tbLicenseID.Text = licenseID.ToString();
            ctrlDriverLicenseInfo1.LoadInfo(licenseID);

            if (OnLicenseSelected != null && FilterEnabled)
                // Raise the event with a parameter
                OnLicenseSelected(ctrlDriverLicenseInfo1.LicenseID);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tbLicenseID.Text))
            {
                if (!this.ValidateChildren())
                {
                    //Here we dont continue becuase the form is not valid
                    MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbLicenseID.Focus();
                    return;

                }

                LoadLicenseInfo(int.Parse(tbLicenseID.Text));
            }
        }

        private void ctrlDriverLicenseWithFilter_Load(object sender, EventArgs e)
        {
            tbLicenseID.Focus();
            
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnFind.PerformClick();
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }
            e.Handled = false;
        }
    }
}
