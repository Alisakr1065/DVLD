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

namespace DVLD.Tests
{
    public partial class frmUpdateTestTypes : Form
    {
        int _id = -1;
        clsTestType _Test = new clsTestType();

        public frmUpdateTestTypes(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            _Test.Title = tbTitle.Text;
            _Test.Fees = float.Parse(tbFees.Text);

            if (_Test.UpdateTestType())
                MessageBox.Show("Saved Successfully");

            else
                MessageBox.Show("Failed");


        }

        private void frmUpdateTestTypes_Load(object sender, EventArgs e)
        {
            _Test = clsTestType.Find(_id);

            if (_Test != null)
            {
                lblID.Text = _Test.ID.ToString();
                tbTitle.Text = _Test.Title.ToString();
                tbDiscription.Text = _Test.Description.ToString();
                tbFees.Text = _Test.Fees.ToString();

            }
            else
                MessageBox.Show("Not Found");
        }
    }
}
