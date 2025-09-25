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

namespace DVLD.Applications
{
    public partial class frmUpdateApplicationType : Form
    {
        int _id = -1;
        clsApplicationType _App = new clsApplicationType();
        public frmUpdateApplicationType(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private void frmUpdateApplicationType_Load(object sender, EventArgs e)
        {
            _App = clsApplicationType.Find(_id);

            if (_App != null)
            {
                lblID.Text = _App.ID.ToString();
                tbTitle.Text = _App.Title.ToString();
                tbFees.Text = _App.Fees.ToString();

            }
            else
                MessageBox.Show("Not Found");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            _App.Title = tbTitle.Text;
            _App.Fees = float.Parse(tbFees.Text);

            if(_App.UpdateApplicationType())
                MessageBox.Show("Saved Successfully");

            else
                MessageBox.Show("Failed");


        }
    }
}
