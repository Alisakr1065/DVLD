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
    public partial class ctrlUserCard : UserControl
    {
        int _userid;
        clsUser _User = new clsUser();

        public ctrlUserCard()
        {
            InitializeComponent();
        }

        public int UserID{ get { return _userid; } }
        public clsUser SelectedUser { get { return _User; } }

        public void LoadCardData(int id)
        {
            _userid = id;
            _User = clsUser.FindUser(_userid);
            if(_User != null)
            {
                ctrlPersonCard1.LoadPersonInfo(_User.PersonID);
                lblUserName.Text = _User.UserName;
                lblPersonID.Text = _User.PersonID.ToString();
                lblIsActive.Text = _User.IsActive == true ? "Active" : "Not Active";
            }

        }
    }
}
