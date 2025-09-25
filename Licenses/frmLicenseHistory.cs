using Bussines_Layer;
using DVLD.Drivers.Driver_License_Info;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License
{
    public partial class frmLicenseHistory : Form
    {
        int _PersonID = -1;
        clsPerson _Person; 

        public frmLicenseHistory(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void frmLicenseHistory_Load(object sender, EventArgs e)
        {
            _Person = clsPerson.FindPerson(_PersonID);
            
            if (_Person == null)
            {
                MessageBox.Show("Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlPersonCard1.LoadPersonInfo(_Person.PersonID);
            ctrlDriverLicenses1.LoadInfo(_Person.PersonID);
            
        }

    }
}
