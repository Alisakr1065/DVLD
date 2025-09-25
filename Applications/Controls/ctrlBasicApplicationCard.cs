using Bussines_Layer;
using DVLD.Applications;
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

namespace DVLD.Controls
{
    public partial class ctrlBasicApplicationCard : UserControl
    {
        int _applicationid = -1;
        clsApplication _Application = new clsApplication();


        public ctrlBasicApplicationCard()
        {
            InitializeComponent();
        }

        public clsApplication SelectedApplicationInfo { get { return _Application; } }

        public int ApplicationId { get { return _applicationid; } }

        private void ResetPersonInfo()
        {
            llViewPersonInfo.Enabled = false;

            lblApplicant.Text = "[????]";
            lblApplicationID.Text = "[????]";
            lblCreatedByUser.Text = "[????]";
            lblFees.Text = "[????]";
            lblDate.Text = "[????]";
            lblStatus.Text = "[????]";

            lblStatusDate.Text = "[????]";
            lblType.Text = "[????]";
        }

        public void LoadApplicationInfo(int id)
        {
            _applicationid = id;
            _Application = clsApplication.FindBaseApplication(id);

            if (_Application == null)
            {
                MessageBox.Show("Selcted Application not found");
                ResetPersonInfo();
                return;
            }
            _RefreshApplicationCardData(this, id);
        }


        private void _RefreshApplicationCardData(object sender, int id)
        {
            _applicationid = id;

            llViewPersonInfo.Enabled = true;

            lblApplicant.Text = _Application.ApplicantFullName.ToString();
            lblApplicationID.Text = _Application.ApplicationID.ToString();
            lblCreatedByUser.Text = _Application.UserInfo.UserName;
            lblFees.Text = _Application.PaidFees.ToString();
            lblDate.Text = _Application.ApplicationDate.ToShortDateString();
            lblStatus.Text = _Application.StatusText;

            lblStatusDate.Text = _Application.LastStatusDate.ToShortDateString();
            lblType.Text = _Application.ApplicationTypeInfo.Title;


        }


        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPesronDetails person = new frmPesronDetails(_Application.ApplicantPersonID);
            person.ShowDialog();
            LoadApplicationInfo(_Application.ApplicationID);
        }
    }
}
