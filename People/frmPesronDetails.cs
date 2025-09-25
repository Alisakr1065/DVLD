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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD
{
    public partial class frmPesronDetails : Form
    {
        private int _PersonID = -1;
        clsPerson person = new clsPerson();

        public frmPesronDetails(int PersonID)
        {
            InitializeComponent();

            _PersonID = PersonID;
        }

        private void _RefreshPersonCardData()
        {
            ctrlPersonCard1.LoadPersonInfo(_PersonID);
        }

        private void frmPesronDetails_Load(object sender, EventArgs e)
        {
            _RefreshPersonCardData();
        }

    }
}
