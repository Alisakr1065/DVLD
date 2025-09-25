using Bussines_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmShowUserDetails : Form
    {
        int _id = -1;
        clsUser user = new clsUser();


        public frmShowUserDetails(int id)
        {
            InitializeComponent();
            _id = id;


        }

        private void _RefreshCardData()
        {
            ctrlUserCard1.LoadCardData(_id);
        }

      

        private void frmShowUserDetails_Load(object sender, EventArgs e)
        {
            _RefreshCardData();
           

        }
    }
}
